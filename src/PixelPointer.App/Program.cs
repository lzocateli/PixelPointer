using System.Collections.Concurrent;
using System.Diagnostics;
using System.Runtime.InteropServices;
using PixelPointer.App;
using PixelPointer.App.Capture;
using PixelPointer.App.Hotkeys;
using PixelPointer.App.Linux;
using PixelPointer.App.MacOS;
using PixelPointer.App.Overlay;
using PixelPointer.App.Recording;
using PixelPointer.App.Updates;
using PixelPointer.App.Windows;
using SDL;
using SkiaSharp;
using static SDL.SDL3;

// Versão inicial, derivada do spike da F0 (docs/f0-relatorio.md): zoom e desenho com atalhos globais e IPC.
// A estrutura definitiva em projetos Core/Rendering/Platform chega na F2 (docs/plano-implementacao.md).
// Main é síncrono de propósito: o SDL precisa da thread principal (exigência do macOS), e um laço de janela rodando
// na continuação de um await ocuparia a thread de leitura do D-Bus, impedindo qualquer resposta dos portais.
NativeLibraries.Register();
var command = args.Length > 0 ? args[0] : "help";
string? Option(string name) => Array.IndexOf(args, name) is var i and >= 0 && i + 1 < args.Length ? args[i + 1] : null;

try
{
    return command switch
    {
        "probe" => ProbeAsync().GetAwaiter().GetResult(),
        "capture" => CaptureAsync(Option("--out") ?? "pixelpointer-capture.png").GetAwaiter().GetResult(),
        "overlay" => Overlay(Option("--image"), OverlayModes.FromCommand(Option("--mode"))),
        "daemon" => Daemon(),
        "zoom" or "draw" or "timer" or "snip" => SendOrRun(command),
        "record" or "livezoom" => SendToDaemon(command),
        "status" => Status(),
        "update" => UpdateCommand.Run(args[1..], () => IpcChannel.SendControlCommandAsync("status").GetAwaiter().GetResult() == "running"),
        "quit" => Quit(),
        "install-desktop-file" => InstallDesktopFile(),
        "uninstall-desktop-file" => InstallDesktopFile(remove: true),
        "grant" => Grant(args.Contains("--auto")),
        "setup" => Setup(),
        "selftest" => SelfTest(),
        "--version" => PrintVersion(),
        "help" or "--help" or "-h" => Help(Console.Out),
        _ => UnknownCommand(command),
    };
}
catch (Exception ex) when (ex is InvalidOperationException or NotSupportedException or OperationCanceledException
    or IOException or UnauthorizedAccessException)
{
    Console.Error.WriteLine($"erro: {ex.Message}");
    return 1;
}

static int PrintVersion()
{
    Console.WriteLine(AppInfo.Version);
    return 0;
}

static int SelfTest()
{
    // Usado pelo smoke dos pacotes: prova que libSkiaSharp e SDL3 carregam do diretório do executável.
    using var surface = SKSurface.Create(new SKImageInfo(64, 64));
    surface.Canvas.Clear(SKColors.OrangeRed);
    using var png = surface.Snapshot().Encode(SKEncodedImageFormat.Png, 100);
    SDL_SetHint(SDL_HINT_VIDEO_DRIVER, "dummy");
    SDL_SetHint(SDL_HINT_NO_SIGNAL_HANDLERS, "1");
    if (png is null || png.Size == 0 || !SDL_Init(SDL_InitFlags.SDL_INIT_VIDEO))
    {
        Console.Error.WriteLine($"selftest falhou: {SDL_GetError()}");
        return 1;
    }

    var v = SDL_GetVersion();
    Console.WriteLine($"ok: SkiaSharp PNG {png.Size} bytes; SDL {v / 1000000}.{v / 1000 % 1000}.{v % 1000} ({SDL_GetCurrentVideoDriver()})");
    SDL_Quit();
    return 0;
}

static int UnknownCommand(string command)
{
    Console.Error.WriteLine($"Comando desconhecido: {command}");
    Help(Console.Error);
    return 2;
}

static int Help(TextWriter writer)
{
    writer.WriteLine("""
        pixelpointer <comando>
          probe                    ambiente: SO, sessão, SDL, monitores, portais, AOT
          capture [--out arq.png]  captura a tela e mede a latência
          overlay [--image arq] [--mode zoom|draw|timer|snip]
                                   captura (ou usa a imagem) e abre a sobreposição
          daemon                   registra Ctrl+1/2/3/4/5/6; Esc fecha só a janela e Ctrl+C encerra
          zoom | draw | timer | snip
                                   envia o comando ao daemon (ou executa direto); zoom abre a lupa
          record                   inicia ou encerra a gravação GIF no daemon (Linux e Windows)
          livezoom                 liga ou desliga o Live Zoom no daemon (Windows, macOS, X11 e Wayland)
          status                   informa se o daemon está em execução
          quit                     encerra o daemon e a sobreposição ativa
          install-desktop-file     instala a entrada de menu e o ícone do app (Linux)
          uninstall-desktop-file   remove entrada e ícone idênticos aos instalados (Linux)
          grant                    pede permissão de captura via portal (Linux)
          setup                    primeiro uso com ações explícitas, sem autorização automática
          selftest                 valida as bibliotecas nativas sem tela (Skia e SDL com driver dummy)
          update [status|check|install|apply|auto-check on|off|auto-install on|off]
                                   atualizações opt-in; 'pixelpointer update help' detalha
          --version | --help

        Na lupa (zoom): roda/setas = ampliação, Shift+roda ou - = = tamanho, F = zoom em tela cheia.
        Na sobreposição: roda/setas = zoom, clique = desenhar, R G B Y O P = cor,
        Shift+cor = marca-texto, X/Shift+X = desfoque/desfoque forte, T = texto (Esc termina),
        arrastar com Shift = linha, Ctrl = retângulo, Ctrl+Shift = seta, Tab = elipse,
        Ctrl+roda = espessura, Ctrl+Z = desfazer, E = apagar, W/K = quadro branco/preto,
        Ctrl+S = salvar PNG, Ctrl+C = copiar imagem, botão direito/Esc = sair.
        Destino do Ctrl+S: Imagens/Screenshots no Windows, preferência de capturas ou
        Área de Trabalho no macOS, PICTURES/Screenshots conforme XDG no Linux.
        O caminho final é informado na janela; arquivos existentes são preservados.
        Configurações opcionais em settings.json (o probe mostra o caminho), lidas a cada
        sobreposição: {"version": 1, "pen": {"color": "red", "width": 6}, "zoom": {"initial": 2},
        "rendering": {"gpu": false}}. Com gpu true, usa OpenGL e volta à CPU se indisponível.
        Arquivo inválido é ignorado com aviso e nunca é regravado.
        """);
    return 0;
}

static async Task<int> ProbeAsync()
{
    Console.WriteLine($"SO .............. {RuntimeInformation.OSDescription} ({RuntimeInformation.OSArchitecture})");
    Console.WriteLine($"Runtime ......... {RuntimeInformation.FrameworkDescription}");
    Console.WriteLine($"Native AOT ...... {!File.Exists(Path.Combine(AppContext.BaseDirectory, "pixelpointer.dll"))}");
    Console.WriteLine($"Sessão .......... {SessionInfo.Describe()}");
    if (SessionInfo.IsX11)
    {
        Console.WriteLine($"Compositor X11 .. {(X11Capabilities.HasCompositingManager() ? "presente" : "ausente")}");
    }

    Console.WriteLine($"Skia ............ SkiaSharp {typeof(SKBitmap).Assembly.GetName().Version}");
    var settings = SettingsStore.Load();
    Console.WriteLine($"Configurações .. {settings.Status switch
    {
        SettingsStatus.Loaded => "carregadas",
        SettingsStatus.Missing => "ausentes; usando os padrões",
        _ => $"ignoradas ({settings.Error}); usando os padrões",
    }}{(settings.Path is null ? string.Empty : $" em {settings.Path}")}");

    // SDL antes de qualquer await, para rodar na thread principal.
    InitSdl();
    var v = SDL_GetVersion();
    Console.WriteLine($"SDL ............. {v / 1000000}.{v / 1000 % 1000}.{v % 1000}, driver de vídeo {SDL_GetCurrentVideoDriver()}");
    using (var displays = SDL_GetDisplays())
    {
        for (var i = 0; displays is not null && i < displays.Count; i++)
        {
            var id = displays[i];
            var bounds = GetDisplayBounds(id);
            Console.WriteLine($"Monitor {i} ....... {SDL_GetDisplayName(id)}: {bounds.w}x{bounds.h} em ({bounds.x},{bounds.y}), escala {SDL_GetDisplayContentScale(id):0.##}");
        }
    }

    SDL_Quit();

    if (OperatingSystem.IsLinux())
    {
        using var portal = await PortalClient.ConnectAsync();
        var registry = await portal.TryRegisterAppIdAsync();
        Console.WriteLine(registry.Status switch
        {
            AppIdRegistrationStatus.Registered => $"Registro app id . ok ({PortalClient.AppId})",
            AppIdRegistrationStatus.RegistryUnavailable => $"Registro app id . Registry indisponível ({registry.Detail})",
            _ => $"Registro app id . falhou ({registry.Detail})",
        });
        foreach (var name in new[] { "Screenshot", "ScreenCast", "GlobalShortcuts", "RemoteDesktop", "InputCapture" })
        {
            var version = await portal.GetVersionAsync($"org.freedesktop.portal.{name}");
            Console.WriteLine($"Portal {name,-16} {(version == 0 ? "ausente" : $"v{version}")}");
        }
    }

    return 0;
}

static int CountDisplays()
{
    using var displays = SDL_GetDisplays();
    return displays?.Count ?? 0;
}

static unsafe SDL_Rect GetDisplayBounds(SDL_DisplayID id)
{
    SDL_Rect bounds;
    SDL_GetDisplayBounds(id, &bounds);
    return bounds;
}

static async Task<int> CaptureAsync(string output)
{
    using var portal = SessionInfo.IsWayland ? ConnectPortal() : null;
    var displays = 1;
    if (portal is not null)
    {
        InitSdl();
        displays = CountDisplays();
        SDL_Quit();
    }

    var capture = ScreenCaptureFactory.Create(portal, displays);
    var watch = Stopwatch.StartNew();
    using var bitmap = await capture.CaptureAsync(CancellationToken.None);
    var elapsed = watch.Elapsed.TotalMilliseconds;
    using (var file = File.Create(output))
    {
        bitmap.Encode(file, SKEncodedImageFormat.Png, 100);
    }

    Console.WriteLine($"{capture.Name}: {bitmap.Width}x{bitmap.Height} em {elapsed:0} ms -> {Path.GetFullPath(output)}");
    return 0;
}

static int Overlay(string? image, OverlayMode mode)
{
    using var portal = image is null && SessionInfo.IsWayland ? ConnectPortal() : null;
    InitSdl();
    try
    {
        RunOverlay(portal, new HotkeyCommand(mode switch { OverlayMode.Draw => "draw", OverlayMode.Timer => "timer", OverlayMode.Snip => "snip", _ => "zoom" }, Source: "cli"), image,
            Stopwatch.StartNew(), CancellationToken.None);
        return 0;
    }
    finally
    {
        SDL_Quit();
    }
}

static int Daemon()
{
    using var cancellation = new CancellationTokenSource();
    // Só um encerramento pedido pelo usuário (Sair, 'quit', Ctrl+C) aplica uma atualização preparada; logout não.
    var naturalExit = false;
    void RequestQuit()
    {
        naturalExit = true;
        cancellation.Cancel();
    }

    void Stop(PosixSignalContext context)
    {
        DiagnosticLog.Write("DAEMON", $"stopping signal={context.Signal}");
        context.Cancel = true;
        if (context.Signal == PosixSignal.SIGINT)
        {
            naturalExit = true;
        }

        cancellation.Cancel();
    }

    // SIGTERM chega no logout e via systemd; SIGINT é o Ctrl+C; SIGHUP, ao fechar o terminal.
    using var sigint = PosixSignalRegistration.Create(PosixSignal.SIGINT, Stop);
    using var sigterm = PosixSignalRegistration.Create(PosixSignal.SIGTERM, Stop);
    using var sighup = PosixSignalRegistration.Create(PosixSignal.SIGHUP, Stop);

    using var portal = SessionInfo.IsWayland ? ConnectPortal() : null;
    using var queue = new BlockingCollection<(HotkeyCommand Command, Stopwatch Received)>();
    void Enqueue(HotkeyCommand c)
    {
        var shortcut = c.Source == "global-hotkey"
            ? HotkeyDefaults.Shortcuts.FirstOrDefault(item => item.Id == c.Id).Trigger
            : null;
        DiagnosticLog.Write("COMMAND",
            $"received id={c.Id} source={c.Source}{(string.IsNullOrEmpty(shortcut) ? string.Empty : $" shortcut={shortcut}")}");
        if (!queue.TryAdd((c, Stopwatch.StartNew())))
        {
            DiagnosticLog.Write("COMMAND", $"rejected id={c.Id} source={c.Source} reason=queue-closed");
        }
    }

    var ipc = IpcChannel.ServeAsync(Enqueue, () => "running", RequestQuit, cancellation.Token);
    if (ipc.IsCompleted)
    {
        ipc.GetAwaiter().GetResult();
    }

    Console.WriteLine("IPC ............. ativo");
    DiagnosticLog.Write("DAEMON", "started");
    if (UpdateService.OnDaemonStart() is { } updateNotice)
    {
        Console.WriteLine($"Atualização ...... {updateNotice}");
    }

    try
    {
        using IHotkeyService? hotkeys = OperatingSystem.IsWindows() ? new Win32Hotkeys()
            : OperatingSystem.IsLinux() ? (portal is not null ? new PortalHotkeys(portal) : new X11Hotkeys())
            : null;
        if (hotkeys is null)
        {
            Console.WriteLine("Atalhos ......... ainda não implementados nesta plataforma; use o comando 'zoom'.");
        }
        else
        {
            try
            {
                Console.WriteLine($"Atalhos ......... {hotkeys.Name}: {hotkeys.StartAsync(Enqueue, cancellation.Token).GetAwaiter().GetResult()}");
            }
            catch (Exception ex) when (HotkeyStartup.IsRecoverable(ex))
            {
                Console.WriteLine(ex is Tmds.DBus.Protocol.DBusErrorReplyException
                    ? "Atalhos ......... indisponíveis (o portal recusou a solicitação)."
                    : $"Atalhos ......... indisponíveis ({ex.Message})");
                if (ex is Tmds.DBus.Protocol.DBusErrorReplyException)
                {
                    Console.WriteLine("Execute 'pixelpointer install-desktop-file' no Linux e reinicie o daemon; confirme os diálogos do desktop. Sem atalhos globais, use 'pixelpointer zoom' ou 'pixelpointer draw'.");
                }
            }
        }

        using var updates = new UpdateWorker();
        var updateStatusVersion = updates.StatusVersion;
        Console.WriteLine($"Atualizações .... {(updates.Preferences.CheckAutomatically ? "verificação automática ativada" : "verificação automática desativada")}; {updates.Status}");

        InitSdl();
        using var tray = TrayController.TryCreate(Enqueue, RequestQuit, updates, out var trayUnavailableReason);
        Console.WriteLine(tray is null
            ? $"Tray ............. indisponível ({trayUnavailableReason}); use 'pixelpointer status' e 'pixelpointer quit'."
            : "Tray ............. registrada (Lupa, Desenhar, Timer, Live Zoom, Recorte, Gravar, Sobre e atalhos, Atualizações, Sair); a visibilidade depende do desktop.");

        ScreenRecorder? recorder = null;
        LiveZoom? liveZoom = null;
        ILiveLens? lens = null;
        void ToggleLiveZoom()
        {
            if (liveZoom is not null || lens is not null)
            {
                liveZoom?.Dispose();
                lens?.Dispose();
                liveZoom = null;
                lens = null;
                Console.WriteLine("Live Zoom encerrado.");
                return;
            }

            var level = LoadSettings().InitialZoom;
            if (OperatingSystem.IsLinux() && SessionInfo.IsX11)
            {
                lens = X11LiveLens.Start(level);
                Console.WriteLine($"Live Zoom (lupa em janela) ativo em {lens.Level:0.##}x; repita Ctrl+4 para encerrar.");
                return;
            }

            if (OperatingSystem.IsMacOS())
            {
                lens = MacOSLiveLens.Start(level);
                Console.WriteLine($"Live Zoom (lupa em janela) ativo em {lens.Level:0.##}x; repita Ctrl+4 para encerrar.");
                return;
            }

            if (OperatingSystem.IsLinux() && SessionInfo.IsWayland)
            {
                lens = WaylandLiveLens.Start(level, portal
                    ?? throw new InvalidOperationException("Wayland exige o portal de captura."));
                Console.WriteLine("Live Zoom (Wayland) iniciado; a sessão ScreenCast fica ativa até encerrar com Ctrl+4.");
                return;
            }

            liveZoom = LiveZoom.Start(level);
            Console.WriteLine($"Live Zoom ativo em {liveZoom.Level:0.##}x; repita Ctrl+4 para encerrar.");
        }
        void ToggleRecording()
        {
            if (recorder is not null)
            {
                var (path, frames, duration) = recorder.Stop();
                recorder = null;
                Console.WriteLine($"Gravação salva: {path} ({frames} quadros, {duration.TotalSeconds:0} s)");
            }
            else
            {
                recorder = ScreenRecorder.Start(ScreenCaptureFactory.CreateRecordingSource(portal), SnapshotStorage.GetDirectory());
                Console.WriteLine($"Gravando em {recorder.Path}; repita Ctrl+5 para salvar (limite {ScreenRecorder.MaxDuration.TotalMinutes:0} min).");
            }
        }

        while (!cancellation.IsCancellationRequested)
        {
            if (ipc.IsCompleted)
            {
                ipc.GetAwaiter().GetResult();
                throw new InvalidOperationException("O serviço IPC encerrou inesperadamente.");
            }

            if (updates.StatusVersion != updateStatusVersion)
            {
                updateStatusVersion = updates.StatusVersion;
                Console.WriteLine($"Atualizações .... {updates.Status}");
                tray?.RefreshUpdates();
            }

            if (!queue.TryTake(out var item))
            {
                if (lens is not null)
                {
                    try
                    {
                        lens.Tick();
                    }
                    catch (Exception ex) when (ex is InvalidOperationException or IOException
                        or UnauthorizedAccessException or DllNotFoundException or TimeoutException or NotSupportedException)
                    {
                        Console.Error.WriteLine($"Live Zoom encerrado: {ex.Message}");
                        lens.Dispose();
                        lens = null;
                    }
                }
                else
                {
                    PumpSdlEvents();
                }

                continue;
            }

            try
            {
                if (item.Command.Id == "record")
                {
                    ToggleRecording();
                    continue;
                }

                if (item.Command.Id == "livezoom")
                {
                    ToggleLiveZoom();
                    continue;
                }

                lens?.Suspend();
                try
                {
                    DiagnosticLog.Write("COMMAND", $"dispatch id={item.Command.Id} source={item.Command.Source}");
                    RunOverlay(portal, item.Command, null, item.Received, cancellation.Token);
                }
                finally
                {
                    lens?.Resume();
                }
            }
            catch (OperationCanceledException) when (cancellation.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex) when (ex is InvalidOperationException or OperationCanceledException
                or IOException or UnauthorizedAccessException or NotSupportedException or TimeoutException
                or DllNotFoundException or Tmds.DBus.Protocol.DBusErrorReplyException)
            {
                Console.Error.WriteLine($"erro: {ex.Message}");
            }

            // Comandos recebidos durante a sessão não reabrem a sobreposição.
            while (queue.TryTake(out var discarded))
            {
                DiagnosticLog.Write("COMMAND",
                    $"discarded id={discarded.Command.Id} source={discarded.Command.Source} reason=overlay-active");
            }
        }

        if (recorder is not null)
        {
            ToggleRecording();
        }

        liveZoom?.Dispose();
        lens?.Dispose();
    }
    finally
    {
        cancellation.Cancel();
        SDL_Quit();
        ipc.GetAwaiter().GetResult();
    }

    if (naturalExit)
    {
        ApplyPreparedUpdateOnExit();
    }

    return 0;
}

static void ApplyPreparedUpdateOnExit()
{
    try
    {
        if (InstallOriginDetector.Detect().CanSelfUpdate && InstallOriginDetector.ApplicationDirectory is { } directory
            && UpdateInstaller.FindStaged(directory) is not null)
        {
            Console.WriteLine($"Atualização ...... {UpdateService.ApplyStaged()}");
        }
    }
    catch (Exception ex) when (UpdateService.IsUpdateFailure(ex))
    {
        Console.Error.WriteLine($"Atualização não aplicada; a versão atual foi preservada: {ex.Message}");
    }
}

static int SendToDaemon(string command)
{
    if (IpcChannel.TrySendAsync(command).GetAwaiter().GetResult())
    {
        return 0;
    }

    Console.Error.WriteLine($"O comando '{command}' exige o daemon em execução: inicie 'pixelpointer daemon'.");
    return 1;
}

static int SendOrRun(string command) =>
    IpcChannel.TrySendAsync(command).GetAwaiter().GetResult()
        ? 0
        : Overlay(null, OverlayModes.FromCommand(command));

static int Status()
{
    var status = IpcChannel.SendControlCommandAsync("status").GetAwaiter().GetResult();
    if (status == "running")
    {
        Console.WriteLine("Daemon em execução.");
        return 0;
    }

    Console.Error.WriteLine("Daemon não está em execução.");
    return 1;
}

static int Quit()
{
    var response = IpcChannel.SendControlCommandAsync("quit").GetAwaiter().GetResult();
    if (response == "quitting")
    {
        Console.WriteLine("Encerrando daemon.");
        return 0;
    }

    Console.Error.WriteLine("Daemon não está em execução.");
    return 1;
}

static void RunOverlay(
    PortalClient? portal,
    HotkeyCommand command,
    string? image,
    Stopwatch received,
    CancellationToken cancellationToken)
{
    var mode = OverlayModes.FromCommand(command.Id);
    var snipMonitor = mode == OverlayMode.Snip ? CursorMonitor.Select() : null;
    var hasX11Compositor = SessionInfo.IsX11 && X11Capabilities.HasCompositingManager();
    var transparentDraw = image is null && mode == OverlayMode.Draw && hasX11Compositor;
    if (image is null && mode == OverlayMode.Draw && SessionInfo.IsX11 && !hasX11Compositor)
    {
        Console.Error.WriteLine("informação: sem compositor X11; o desenho usará uma captura congelada, não transparência ao vivo.");
    }

    var capture = transparentDraw ? null : ScreenCaptureFactory.Create(portal, portal is null ? 1 : CountDisplays());
    if (mode == OverlayMode.Snip && snipMonitor is not null && image is null && capture is not null)
    {
        capture = new MonitorScreenCapture(capture, snipMonitor);
    }
    var captureStart = received.Elapsed.TotalMilliseconds;
    using var bitmap = image is not null
        ? SKBitmap.Decode(image) ?? throw new InvalidOperationException($"Imagem inválida: {image}")
        : capture?.CaptureAsync(cancellationToken).GetAwaiter().GetResult();
    var captureMs = capture is null ? 0 : received.Elapsed.TotalMilliseconds - captureStart;

    if (command.ActivationToken is { } token)
    {
        // Com o token do xdg-activation o compositor Wayland entrega o foco à janela nova.
        Environment.SetEnvironmentVariable("XDG_ACTIVATION_TOKEN", token);
    }

    IScreenCapture? snapshotCapture = transparentDraw
        ? new X11ScreenCapture()
        : null;
    var metrics = new OverlaySession(bitmap, mode, transparentDraw, LoadSettings(), snapshotCapture,
        snipMonitor?.Bounds).Run(cancellationToken);
    Console.WriteLine($"""
        --- sessão {command.Id} ---
        captura ......... {(transparentDraw ? "X11 transparente" : image is null ? capture!.Name : "arquivo")}: {bitmap?.Width ?? metrics.PixelWidth}x{bitmap?.Height ?? metrics.PixelHeight} em {captureMs:0} ms
        janela .......... {metrics.VideoDriver} / renderer {metrics.Renderer}, {metrics.PixelWidth}x{metrics.PixelHeight} px, densidade {metrics.PixelDensity:0.##}
        1º quadro ....... {metrics.WindowToFirstFrameMs:0} ms após criar a janela; {captureMs + metrics.WindowToFirstFrameMs:0} ms após o comando
        quadros ......... {metrics.Frames}, média {metrics.AverageFrameMs:0.0} ms, p95 {metrics.P95FrameMs:0.0} ms (Skia {(metrics.Gpu ? "OpenGL" : "CPU + upload")})
        caneta .......... {metrics.PenEvents} eventos, pressão máx. {metrics.MaxPressure:0.00}
        """);
}

static PixelPointer.Core.Settings.AppSettings LoadSettings()
{
    var result = SettingsStore.Load();
    if (result.Status == SettingsStatus.Invalid)
    {
        Console.Error.WriteLine($"aviso: configurações ignoradas ({(result.Path is null ? string.Empty : $"{result.Path}: ")}{result.Error}); usando os padrões.");
    }

    return result.Settings;
}

static unsafe void PumpSdlEvents()
{
    SDL_Event trayEvent;
    SDL_WaitEventTimeout(&trayEvent, 50);
    while (SDL_PollEvent(&trayEvent))
    {
    }
}

static PortalClient ConnectPortal()
{
    var portal = PortalClient.ConnectAsync().GetAwaiter().GetResult();
    // O registro precisa ser a primeira chamada de portal desta conexão.
    var registration = portal.TryRegisterAppIdAsync().GetAwaiter().GetResult();
    if (registration.Status == AppIdRegistrationStatus.Failed)
    {
        Console.Error.WriteLine($"aviso: o registro do app id falhou ({registration.Detail}); verifique a entrada desktop.");
    }
    else if (registration.Status == AppIdRegistrationStatus.RegistryUnavailable)
    {
        Console.Error.WriteLine($"informação: o portal Registry não está disponível ({registration.Detail}); permissões podem não ser associadas ao app id.");
    }

    return portal;
}

static void InitSdl()
{
    SDL_SetAppMetadata("PixelPointer", AppInfo.Version, PortalClient.AppId);
    // Sem isto o SDL captura SIGINT/SIGTERM e o Ctrl+C do daemon deixa de funcionar.
    SDL_SetHint(SDL_HINT_NO_SIGNAL_HANDLERS, "1");
    if (!SDL_Init(SDL_InitFlags.SDL_INIT_VIDEO))
    {
        throw new InvalidOperationException($"SDL_Init: {SDL_GetError()}");
    }
}

static int Setup()
{
    var status = "Não iniciado";
    while (true)
    {
        var running = IpcChannel.SendControlCommandAsync("status").GetAwaiter().GetResult() == "running";
        var policy = new SetupPolicy(OperatingSystem.IsLinux(), SessionInfo.IsWayland, running);
        SetupAction action;
        InitSdl();
        try { action = SetupWindow.Run(policy, SessionInfo.Describe(), status); }
        finally { SDL_Quit(); }
        if (!policy.IsAvailable(action)) { continue; }
        try
        {
            switch (action)
            {
                case SetupAction.Close: return 0;
                case SetupAction.Diagnose:
                    status = ProbeAsync().GetAwaiter().GetResult() == 0 ? "Diagnóstico concluído" : "Falha de diagnóstico";
                    break;
                case SetupAction.RegisterDesktop:
                    status = InstallDesktopFile() == 0 ? "Registro concluído" : "Registro não concluído";
                    break;
                case SetupAction.RequestCapture:
                    status = Grant(false) == 0 ? "Solicitação finalizada" : "Solicitação indisponível";
                    break;
                case SetupAction.StartDaemon:
                    return Daemon();
            }
        }
        catch (Exception error) when (error is InvalidOperationException or NotSupportedException or OperationCanceledException
            or IOException or UnauthorizedAccessException)
        {
            Console.Error.WriteLine($"erro: {error.Message}");
            status = "Ação não concluída";
        }
    }
}

static int Grant(bool auto)
{
    if (!OperatingSystem.IsLinux())
    {
        Console.Error.WriteLine("A solicitação de permissão via portal está disponível somente no Linux.");
        return 2;
    }

    using var portal = ConnectPortal();
    InitSdl();
    try
    {
        Console.WriteLine($"Permissão de captura: {PermissionWindow.Run(portal, auto)}");
        return 0;
    }
    finally
    {
        SDL_Quit();
    }
}

static int InstallDesktopFile(bool remove = false)
{
    if (!OperatingSystem.IsLinux())
    {
        Console.Error.WriteLine("Somente Linux.");
        return 2;
    }

    var executable = Environment.ProcessPath;
    if (string.IsNullOrWhiteSpace(executable) || executable.Any(char.IsControl))
    {
        Console.Error.WriteLine("Não foi possível determinar um caminho seguro para iniciar o daemon pelo desktop.");
        return 1;
    }

    DesktopIntegration.Apply(DesktopIntegration.GetDataDirectory(), executable,
        Path.Combine(AppContext.BaseDirectory, "pixelpointer.svg"), remove);
    return 0;
}
