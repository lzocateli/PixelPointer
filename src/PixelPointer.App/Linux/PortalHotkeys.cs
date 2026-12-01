using PixelPointer.App.Hotkeys;

namespace PixelPointer.App.Linux;

/// <summary>Atalhos globais pelo portal org.freedesktop.portal.GlobalShortcuts (Wayland).</summary>
internal sealed class PortalHotkeys(PortalClient portal) : IHotkeyService
{
    private IDisposable? _watch;
    private HyprlandBindings? _hyprland;

    public string Name => "xdg-desktop-portal GlobalShortcuts";

    public async Task<string> StartAsync(Action<HotkeyCommand> onActivated, CancellationToken cancellationToken)
    {
        if (await portal.GetVersionAsync("org.freedesktop.portal.GlobalShortcuts").ConfigureAwait(false) == 0)
        {
            throw new NotSupportedException("O desktop não oferece o portal GlobalShortcuts; use 'pixelpointer zoom' num atalho do desktop.");
        }

        _watch = await portal.WatchShortcutActivatedAsync(
            (id, token) => onActivated(new HotkeyCommand(id, token, "global-hotkey"))).ConfigureAwait(false);
        var session = await portal.CreateShortcutSessionAsync(cancellationToken).ConfigureAwait(false);
        var bound = await portal.BindShortcutsAsync(session,
            [.. HotkeyDefaults.Shortcuts.Select(s => (s.Id, s.Description, s.Trigger))], cancellationToken).ConfigureAwait(false);
        var status = bound.Count == 0 ? "nenhum atalho vinculado" : string.Join(", ", bound.Select(b => $"{b.Id}={b.Trigger}"));

        // O portal do Hyprland ignora o preferred_trigger: as teclas são associadas por bind global.
        _hyprland = HyprlandBindings.TryStart(PortalClient.AppId,
            [.. HotkeyDefaults.Shortcuts.Select(s => new HyprlandBindings.Shortcut(s.Id, s.Description, s.Key))],
            out var hyprlandStatus);
        return hyprlandStatus.Length == 0 ? status : $"{status}; {hyprlandStatus}";
    }

    public void Dispose()
    {
        _hyprland?.Dispose();
        _watch?.Dispose();
    }
}
