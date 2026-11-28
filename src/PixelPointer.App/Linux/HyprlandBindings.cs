using System.Net.Sockets;
using System.Text;
using System.Text.Json;

namespace PixelPointer.App.Linux;

/// <summary>
/// Liga as teclas aos atalhos do portal GlobalShortcuts no Hyprland. O portal do Hyprland
/// registra os atalhos sem associar teclas (ignora preferred_trigger); quem associa é um bind
/// com o dispatcher <c>global</c>. Os binds são criados em tempo de execução pelo socket IPC,
/// sem tocar nos arquivos do usuário, refeitos a cada recarga da configuração e removidos ao sair.
/// Teclas que o usuário já usa são preservadas.
/// </summary>
internal sealed class HyprlandBindings : IDisposable
{
    internal const string OptOutVariable = "PIXELPOINTER_HYPRLAND_BINDS";
    internal const string DescriptionPrefix = "PixelPointer: ";
    private const int CtrlModMask = 4;

    internal enum ConfigMode
    {
        Lua,
        Legacy,
    }

    internal sealed record Shortcut(string Id, string Description, char Key);

    internal sealed record ExistingBind(int ModMask, string Key, string Submap, string Description);

    private readonly string _socketPath;
    private readonly string _eventSocketPath;
    private readonly string _appId;
    private readonly IReadOnlyList<Shortcut> _shortcuts;
    private readonly object _gate = new();
    private readonly CancellationTokenSource _stop = new();
    private readonly HashSet<char> _applied = [];
    private ConfigMode? _mode;
    private Socket? _events;
    private bool _disposed;

    private HyprlandBindings(string socketDirectory, string appId, IReadOnlyList<Shortcut> shortcuts)
    {
        _socketPath = Path.Combine(socketDirectory, ".socket.sock");
        _eventSocketPath = Path.Combine(socketDirectory, ".socket2.sock");
        _appId = appId;
        _shortcuts = shortcuts;
    }

    /// <summary>Verdadeiro numa sessão Hyprland ativa, salvo se o usuário desativou com PIXELPOINTER_HYPRLAND_BINDS=0.</summary>
    internal static bool ShouldApply(string? currentDesktop, string? instanceSignature, string? optOut) =>
        !string.IsNullOrEmpty(instanceSignature)
        && currentDesktop?.Split(':').Any(name => name.Equals("Hyprland", StringComparison.OrdinalIgnoreCase)) == true
        && optOut is not ("0" or "false" or "off" or "no");

    /// <summary>Inicia os binds automáticos se a sessão for Hyprland; devolve null e o motivo caso contrário.</summary>
    internal static HyprlandBindings? TryStart(string appId, IReadOnlyList<Shortcut> shortcuts, out string status)
    {
        var signature = Environment.GetEnvironmentVariable("HYPRLAND_INSTANCE_SIGNATURE");
        if (!ShouldApply(Environment.GetEnvironmentVariable("XDG_CURRENT_DESKTOP"), signature,
                Environment.GetEnvironmentVariable(OptOutVariable)))
        {
            status = "";
            return null;
        }

        var directory = ResolveSocketDirectory(Environment.GetEnvironmentVariable("XDG_RUNTIME_DIR"), signature!, File.Exists);
        if (directory is null)
        {
            status = "Hyprland: socket IPC não encontrado; associe as teclas com o dispatcher global no config.";
            return null;
        }

        var bindings = new HyprlandBindings(directory, appId, shortcuts);
        try
        {
            status = bindings.Apply();
        }
        catch (Exception ex) when (ex is SocketException or IOException or JsonException or InvalidOperationException)
        {
            bindings.Dispose();
            status = $"Hyprland: binds automáticos indisponíveis ({ex.Message}).";
            return null;
        }

        bindings.WatchReloads();
        return bindings;
    }

    internal static string? ResolveSocketDirectory(string? runtimeDirectory, string signature, Func<string, bool> exists)
    {
        // Hyprland 0.40+ usa $XDG_RUNTIME_DIR/hypr; versões anteriores, /tmp/hypr.
        string?[] candidates =
        [
            string.IsNullOrEmpty(runtimeDirectory) ? null : Path.Combine(runtimeDirectory, "hypr", signature),
            Path.Combine("/tmp", "hypr", signature),
        ];
        return candidates.FirstOrDefault(dir => dir is not null && exists(Path.Combine(dir, ".socket.sock")));
    }

    internal static string LuaKeys(char key) => $"CTRL + {key}";

    internal static string LegacyKeys(char key) => $"CTRL,{key}";

    internal static string LuaString(string value) =>
        "\"" + value.Replace("\\", "\\\\", StringComparison.Ordinal).Replace("\"", "\\\"", StringComparison.Ordinal)
            .Replace("\n", "\\n", StringComparison.Ordinal) + "\"";

    internal static string LuaBindCommand(string appId, Shortcut shortcut) =>
        $"eval hl.bind({LuaString(LuaKeys(shortcut.Key))}, hl.dsp.global({LuaString($"{appId}:{shortcut.Id}")}), "
        + $"{{ description = {LuaString(DescriptionPrefix + shortcut.Description)} }})";

    internal static string LegacyBindCommand(string appId, Shortcut shortcut) =>
        $"keyword bindd {LegacyKeys(shortcut.Key)},{DescriptionPrefix}{shortcut.Description.Replace(",", " ", StringComparison.Ordinal)},global,{appId}:{shortcut.Id}";

    internal static string UnbindCommand(ConfigMode mode, char key) => mode == ConfigMode.Lua
        ? $"eval hl.unbind({LuaString(LuaKeys(key))})"
        : $"keyword unbind {LegacyKeys(key)}";

    internal static IReadOnlyList<ExistingBind> ParseBinds(string json)
    {
        using var document = JsonDocument.Parse(json);
        if (document.RootElement.ValueKind != JsonValueKind.Array)
        {
            throw new InvalidOperationException("resposta inesperada de j/binds");
        }

        var result = new List<ExistingBind>();
        foreach (var item in document.RootElement.EnumerateArray())
        {
            result.Add(new ExistingBind(
                item.TryGetProperty("modmask", out var mod) && mod.TryGetInt32(out var mask) ? mask : -1,
                item.TryGetProperty("key", out var key) ? key.GetString() ?? "" : "",
                item.TryGetProperty("submap", out var submap) ? submap.GetString() ?? "" : "",
                item.TryGetProperty("description", out var description) ? description.GetString() ?? "" : ""));
        }

        return result;
    }

    /// <summary>O bind de Ctrl+tecla no mapa principal, se existir.</summary>
    internal static ExistingBind? FindCtrlBind(IReadOnlyList<ExistingBind> binds, char key) =>
        binds.FirstOrDefault(b => b.ModMask == CtrlModMask && b.Submap.Length == 0
            && b.Key.Equals(key.ToString(), StringComparison.OrdinalIgnoreCase));

    internal static bool IsOurs(ExistingBind bind) => bind.Description.StartsWith(DescriptionPrefix, StringComparison.Ordinal);

    internal static bool IsOk(string reply) => reply.Trim().Equals("ok", StringComparison.OrdinalIgnoreCase);

    /// <summary>Cria os binds que faltam e devolve um resumo para o console.</summary>
    private string Apply()
    {
        lock (_gate)
        {
            if (_disposed)
            {
                return "Hyprland: daemon encerrando";
            }

            var binds = ParseBinds(Request("j/binds"));
            var bound = new List<string>();
            var skipped = new List<string>();
            foreach (var shortcut in _shortcuts)
            {
                var existing = FindCtrlBind(binds, shortcut.Key);
                if (existing is not null)
                {
                    if (IsOurs(existing))
                    {
                        _applied.Add(shortcut.Key);
                        bound.Add($"{shortcut.Id}=CTRL+{shortcut.Key}");
                    }
                    else
                    {
                        _applied.Remove(shortcut.Key);
                        skipped.Add($"CTRL+{shortcut.Key}");
                    }

                    continue;
                }

                if (Bind(shortcut))
                {
                    _applied.Add(shortcut.Key);
                    bound.Add($"{shortcut.Id}=CTRL+{shortcut.Key}");
                }
                else
                {
                    skipped.Add($"CTRL+{shortcut.Key}");
                }
            }

            var summary = bound.Count == 0 ? "Hyprland: nenhuma tecla associada" : $"Hyprland: {string.Join(", ", bound)}";
            DiagnosticLog.Write("HYPRLAND", $"mode={_mode} bound={bound.Count} skipped={string.Join(",", skipped)}");
            return skipped.Count == 0
                ? summary
                : $"{summary}; {string.Join(", ", skipped)} já em uso no Hyprland (mantido o bind do usuário)";
        }
    }

    private bool Bind(Shortcut shortcut)
    {
        if (_mode is null or ConfigMode.Lua)
        {
            var reply = Request(LuaBindCommand(_appId, shortcut));
            if (IsOk(reply))
            {
                _mode = ConfigMode.Lua;
                return true;
            }

            if (_mode == ConfigMode.Lua)
            {
                DiagnosticLog.Write("HYPRLAND", $"bind {shortcut.Id} recusado: {reply}");
                return false;
            }
        }

        var legacyReply = Request(LegacyBindCommand(_appId, shortcut));
        if (IsOk(legacyReply))
        {
            _mode = ConfigMode.Legacy;
            return true;
        }

        DiagnosticLog.Write("HYPRLAND", $"bind {shortcut.Id} recusado: {legacyReply}");
        return false;
    }

    private void Unbind(char key)
    {
        // Sem modo conhecido (binds herdados de outra execução), tenta Lua e depois o formato legado.
        if (_mode != ConfigMode.Legacy && IsOk(Request(UnbindCommand(ConfigMode.Lua, key))))
        {
            return;
        }

        if (_mode != ConfigMode.Lua)
        {
            Request(UnbindCommand(ConfigMode.Legacy, key));
        }
    }

    private void WatchReloads()
    {
        var socket = new Socket(AddressFamily.Unix, SocketType.Stream, ProtocolType.Unspecified);
        try
        {
            socket.Connect(new UnixDomainSocketEndPoint(_eventSocketPath));
        }
        catch (SocketException ex)
        {
            socket.Dispose();
            DiagnosticLog.Write("HYPRLAND", $"eventos indisponíveis: {ex.Message}");
            return;
        }

        _events = socket;
        _ = Task.Run(async () =>
        {
            var pending = new StringBuilder();
            var buffer = new byte[8192];
            try
            {
                while (!_stop.IsCancellationRequested)
                {
                    var read = await socket.ReceiveAsync(buffer, SocketFlags.None, _stop.Token).ConfigureAwait(false);
                    if (read == 0)
                    {
                        return;
                    }

                    pending.Append(Encoding.UTF8.GetString(buffer, 0, read));
                    var text = pending.ToString();
                    var lastNewline = text.LastIndexOf('\n');
                    if (lastNewline < 0)
                    {
                        continue;
                    }

                    pending.Clear().Append(text, lastNewline + 1, text.Length - lastNewline - 1);
                    if (text[..lastNewline].Split('\n').Any(line => line.StartsWith("configreloaded>>", StringComparison.Ordinal)))
                    {
                        // A recarga apaga os binds criados em tempo de execução: refaz os que faltam.
                        try
                        {
                            Console.WriteLine($"Atalhos ......... {Apply()} (após recarga do Hyprland)");
                        }
                        catch (Exception ex) when (ex is SocketException or IOException or JsonException or InvalidOperationException)
                        {
                            DiagnosticLog.Write("HYPRLAND", $"reaplicação falhou: {ex.Message}");
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is OperationCanceledException or ObjectDisposedException or SocketException)
            {
            }
        });
    }

    private string Request(string command)
    {
        using var socket = new Socket(AddressFamily.Unix, SocketType.Stream, ProtocolType.Unspecified)
        {
            ReceiveTimeout = 2000,
            SendTimeout = 2000,
        };
        socket.Connect(new UnixDomainSocketEndPoint(_socketPath));
        socket.Send(Encoding.UTF8.GetBytes(command));
        using var reply = new MemoryStream();
        var buffer = new byte[8192];
        int read;
        while ((read = socket.Receive(buffer)) > 0)
        {
            reply.Write(buffer, 0, read);
        }

        return Encoding.UTF8.GetString(reply.GetBuffer(), 0, (int)reply.Length);
    }

    /// <summary>Remove os binds criados pelo daemon, para não deixar Ctrl+N preso a um atalho morto.</summary>
    public void Dispose()
    {
        lock (_gate)
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            _stop.Cancel();
            _events?.Dispose();
            if (_applied.Count > 0)
            {
                try
                {
                    var binds = ParseBinds(Request("j/binds"));
                    foreach (var key in _applied)
                    {
                        if (FindCtrlBind(binds, key) is { } bind && IsOurs(bind))
                        {
                            Unbind(key);
                        }
                    }
                }
                catch (Exception ex) when (ex is SocketException or IOException or JsonException or InvalidOperationException)
                {
                    DiagnosticLog.Write("HYPRLAND", $"remoção dos binds falhou: {ex.Message}");
                }
            }

            _stop.Dispose();
        }
    }
}
