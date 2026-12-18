# Usage guide

[Português (Brasil)](../uso.md) · **English** · [Español](../es/uso.md)

> Translation of the Portuguese reference [docs/uso.md](../uso.md). If they
> differ, the Portuguese version and the implemented behavior prevail.

**Functional reference version:** `v0.1.2`, the first functional version accepted
as stable by the maintainer on 2026-10-30 on Ubuntu 24.04.5/GNOME X11 and Ubuntu
26.04/GNOME Wayland. Acceptance is manual and limited to exercised flows;
Windows/macOS, other compositors and the complete matrix remain pending.
See the [evidence record](plano-e2e-grafico-uv.md). The F0 report is historical;
this acceptance does not change backend limitations described below.

## Optional first use

Run `pixelpointer setup` in a graphical session for the first-use window.
This is explicit: it does not appear automatically with the daemon or replace
existing commands. Opening, closing or pressing Esc does not register the app,
request capture or start a daemon. “Fechar” is initially selected.

- “Verificar ambiente” runs the existing diagnostic; details remain in the terminal.
- “Registrar aplicativo no desktop” is offered only on Linux and preserves conflicts.
- “Solicitar captura de tela” is offered only on Linux/Wayland and opens the
  existing `grant` flow, requiring window and portal confirmation. “Solicitação
  finalizada” does not mean permission was granted; check command output and
  the desktop decision.
- “Iniciar daemon” is offered only without an active daemon. The window closes
  and the daemon stays in the foreground, like the existing `daemon` command.

Choose by click or Tab/arrows and Enter. It does not change PATH, profiles,
autostart or settings or write a first-use marker. Registration and permission
requests happen only after your explicit choice. Closing setup does not stop
an existing daemon. Run from a terminal to see diagnostic details and errors.
On-screen command labels remain Portuguese, like other native app messages.

## Version And Hotkeys In The Menu

With the daemon running and the tray available, open **Sobre e atalhos** in
the PixelPointer icon menu. The submenu shows the full executable version and
the six default global hotkeys, Ctrl+1 through Ctrl+6, without running commands
or requesting permissions. The desktop may remap these combinations; this list
does not confirm active bindings or feature availability on the platform.
Without a tray, use `pixelpointer --version` and the command table below.

## Commands

| Command | Purpose |
| --- | --- |
| `pixelpointer daemon` | Keeps running, registers the global hotkeys (Ctrl+1 magnifier, Ctrl+2 draw, Ctrl+3 timer, Ctrl+4 Live Zoom, Ctrl+5 recording, Ctrl+6 snip) and the local command channel; Ctrl+C or SIGTERM stops it |
| `pixelpointer zoom` | Opens the magnifier now: a circle that follows the cursor and magnifies the frozen screen under it; wheel/arrows change magnification, Shift+wheel or `-`/`=` change its size, F switches to full-screen zoom, click draws, right-click returns to the magnifier and Esc exits; with the `daemon` running, sends the command to it |
| `pixelpointer draw` | Opens draw mode without zoom; same rule as `zoom` |
| `pixelpointer timer` | Opens the break timer (10 min) over the dimmed screen; arrows or wheel adjust the minutes and restart, R/G/B/Y/O/P change the color, Esc or right click exit; same rule as `zoom` |
| `pixelpointer livezoom` | With the `daemon` running, turns Live Zoom on or off (also Ctrl+4 or the tray): on Windows, the full-screen magnifier follows the cursor while mouse and keyboard keep working. Stopping the daemon restores the screen. On X11 and macOS, it is a window magnifier (one third of the screen), marked with a cross, with the magnified region following the cursor; it hides during zoom, drawing, timer and snip. On macOS, ScreenCaptureKit excludes PixelPointer windows and captures only the main display; Screen Recording permission is required. On Wayland, support is best effort: it uses ScreenCast and follows the cursor only when the portal provides cursor metadata; one monitor is required, and on GNOME the ScreenCast session stays open (with the sharing indicator) until it is turned off, as with recording. The Sway E2E checks controlled rejection when metadata is absent; visual acceptance on GNOME was done manually in 1.1.0 |
| `pixelpointer record` | With the `daemon` running, starts or saves a GIF recording (8 frames/s, up to 1280 px wide, 5 min limit, fixed 252-color palette) in the screenshots folder; also through Ctrl+5 or the tray. On X11 and Windows, records only the display under the cursor at startup and keeps that display until saving, even if the cursor changes displays; annotations opened on it are included. On Wayland, recording uses a ScreenCast session kept open until saving, includes the cursor when the portal allows it and asks for the monitor (or reuses the saved authorization); the sharing indicator stays on while recording |
| `pixelpointer snip` | Snip: on X11 and Windows, opens on the display under the cursor when activated; on Wayland, the compositor chooses the window display. Drag an area of the capture to copy it as PNG (without annotations); hold Shift on release to save it to the screenshots folder; Esc or right click cancel; same rule as `zoom` |
| `pixelpointer status` | Reports whether the daemon is running, without opening an overlay |
| `pixelpointer quit` | Stops the daemon and any active overlay |
| `pixelpointer overlay [--image file.png] [--mode zoom\|draw\|timer\|snip]` | Opens the overlay on a new capture or on an image |
| `pixelpointer capture [--out file.png]` | Captures the screen and reports the latency |
| `pixelpointer probe` | Diagnostics: OS, session, monitors, portal versions |
| `pixelpointer install-desktop-file` | Linux: installs the `.desktop` file with the app id `io.github.lzocateli.PixelPointer` |
| `pixelpointer uninstall-desktop-file` | Linux: removes per-user resources only when unchanged; preserves modified files |
| `pixelpointer grant` | Linux: requests portal capture permission from a focused window |
| `pixelpointer setup` | Optional first use with explicit diagnostics, desktop registration, capture request and daemon start actions |
| `pixelpointer selftest` | Checks the native libraries without a display (used by package tests) |
| `pixelpointer update [status\|check\|install\|apply\|auto-check on\|off\|auto-install on\|off]` | Opt-in updates; see [Updating](#updating) |
| `pixelpointer --version` / `--help` | Version and help |

Overlay keys: mouse wheel or arrows to zoom, click and drag to draw,
Shift/Ctrl/Ctrl+Shift/Tab when you start dragging for a straight
line/rectangle/arrow/ellipse, R/G/B/Y/O/P for colors, Shift+color for a
translucent highlighter, X/Shift+X for blur/strong blur, T for text, Ctrl+wheel for pen width,
Ctrl+Z to undo, E to erase, W/K for whiteboard/blackboard, Ctrl+S to save a PNG
to the user's screenshots folder, Ctrl+C to copy the image to the clipboard, Esc
or right click to exit.

Ctrl+C copies the visible image, with annotations, as PNG. The copy remains
available while the `daemon` is running; in an overlay opened without the
daemon, it is lost when PixelPointer exits.

Shapes follow ZoomIt: hold the key when you start dragging; the shape follows
the mouse until you release the button and uses the current color and width.
Blur acts on the capture and on existing annotations; blurred rectangles and
ellipses are filled, which helps hide data. Transparent drawing has no capture
to blur. A color key returns to the normal pen.

Text starts at the pointer position with the current color; its size follows the
pen width (Ctrl+wheel before pressing T). While typing, keys become text: Enter
adds a line, Backspace deletes, Esc or a click finishes. Ctrl+Z after finishing
removes the whole text.

## Diagnosing Keys, Mouse and Saving

When `pixelpointer daemon` runs in a terminal, PixelPointer prints diagnostic
events with an increasing sequence number and local timestamp, for example:

```text
[DIAG #000123 2026-11-04T08:04:23.659-03:00] INPUT key-down key=S modifiers=SDL_KMOD_LCTRL
[DIAG #000124 2026-11-04T08:04:23.701-03:00] SNAPSHOT saved
```

The log includes received global shortcuts, command dispatch or discard,
overlay start/end, key down/up while the overlay is active, mouse buttons and
wheel, window focus/visibility, and Ctrl+S stages/errors. It does not record
individual mouse movement or typing outside the overlay, write a log file, or
send events over the network. Key names are logged, including in text mode; do
not type passwords, tokens or other sensitive content while the log is visible.
The sequence resets when the daemon starts. Global hotkeys appear as received
commands with their shortcut identifier, not as system-wide keyboard capture.
`DISPLAY` context logs the global cursor position and the bounds of the monitor
under it and the window's monitor when opening the overlay and before/after Ctrl+S.

### Steps to Diagnose Ctrl+S and Hotkeys

Use a window without sensitive content and run the exact binary under test. On
Linux, from the repository root, for example:

```bash
./artifacts/package/linux-x64/pixelpointer quit
./artifacts/package/linux-x64/pixelpointer daemon
```

If `quit` says no daemon is running, continue. Keep the second command in the
foreground to watch its log. In another window:

1. Press `Ctrl+2`; confirm `COMMAND received ... id=draw` and
   `OVERLAY start mode=Draw`.
2. Draw a stroke with the left mouse button and release it. Confirm
   `mouse-button-down` and `mouse-button-up` in the log.
3. Press `Ctrl+S` once and wait for `Salvo:`. Confirm `key-down key=S`,
   `SNAPSHOT start` and `SNAPSHOT saved`; if it fails, note the `SNAPSHOT failed`
   line.
4. Press `Esc` and wait for `OVERLAY finish mode=Draw reason=closed` and the
   `--- sessão draw ---` summary.
5. Press `Ctrl+1`, wait for `OVERLAY start mode=Zoom`, press `Esc` and wait for
   it to end. Repeat with `Ctrl+3` for Timer.
6. Stop the daemon with `pixelpointer quit` from another terminal; do not press
   `Ctrl+C` until the steps are complete.

Send the `[DIAG ...]` lines with the result of each step and any visible error.
If the global command is missing, investigate the desktop hotkey binding. If it
is received but not dispatched, look for `COMMAND discarded`. If `SNAPSHOT
start` has neither `saved` nor `failed`, provide the excerpt from the `S` key
through the end of the session.

## Where Ctrl+S saves

| System | Destination |
| --- | --- |
| Windows | The user's special **Pictures** folder plus `Screenshots`, honoring redirects such as OneDrive |
| macOS | The `location` preference in `com.apple.screencapture`; if absent, the user's Desktop |
| Linux (X11 and Wayland) | XDG User Directories `PICTURES` folder plus `Screenshots` |

On Linux, the setting is read from `$XDG_CONFIG_HOME/user-dirs.dirs` or, when
`XDG_CONFIG_HOME` is unset, `~/.config/user-dirs.dirs`. For example,
`XDG_PICTURES_DIR="$HOME/Pictures"` resolves to `~/Pictures/Screenshots`. If the
Pictures folder is missing or disabled, configure it in the desktop preferences
or with the distribution's XDG tool before saving. There is no universal
destination shared by other screenshot tools.

The setting is checked on every Ctrl+S. The app creates the destination when
needed, uses unique names and never overwrites existing captures. On Linux and
macOS, new PNGs are readable and writable only by the user (0600). The final path
or error appears in the overlay and, when available, in the terminal. On error,
the app does not silently save to the working directory or another folder.

The PNG contains the screen and overlay annotations, without the cursor or save
message. In transparent X11 draw mode, Ctrl+S briefly hides the overlay, waits
for the compositor to update the screen, then captures the composited image
through the Screenshot portal and crops only the monitor containing the overlay,
with the strokes aligned. This includes windows such as VS Code instead of only
the desktop background. The portal may request authorization on the first
capture; run `pixelpointer grant` to authorize it before drawing. If the portal
is unavailable or authorization is denied, saving reports an error instead of
producing an incomplete image. Live transparency remains active while drawing.
In zoom mode, the PNG contains the frozen capture with annotations; W/K
explicitly export a white or black board.

## Settings

The `settings.json` file is optional; without it, the defaults below apply. The
application only reads the file, on every overlay, and never creates or rewrites
it. `pixelpointer probe` shows the effective path and whether the file was loaded.

| System | Path |
| --- | --- |
| Windows | `%APPDATA%\PixelPointer\settings.json` |
| macOS | `~/Library/Application Support/PixelPointer/settings.json` |
| Linux | `$XDG_CONFIG_HOME/pixelpointer/settings.json` or `~/.config/pixelpointer/settings.json` |

```json
{
  "version": 1,
  "pen": { "color": "red", "width": 6 },
  "zoom": { "initial": 2 }
}
```

| Field | Values | Default |
| --- | --- | --- |
| `version` | `1` | `1` |
| `pen.color` | `red`, `green`, `blue`, `yellow`, `orange`, `pink` | `red` |
| `pen.width` | 1 to 60 | 6 |
| `zoom.initial` | 1 to 16, magnification of the magnifier (Ctrl+1) and Live Zoom (Ctrl+4) when they open; both use at least 1.25 | 2 |
| `rendering.gpu` | `true` or `false`; draws with OpenGL | `false` |

Omitted fields use the default; `//` comments and trailing commas are accepted.
An unknown field, an out-of-range value, malformed JSON, a file larger than
64 KiB or one that is not UTF-8 invalidates the whole file: the overlay opens with
the defaults and the reason is shown in the terminal and by `probe`. Keys still
change color and width during the session without writing to the file.

`rendering.gpu` is experimental and off by default. When on, the overlay tries
OpenGL and falls back to CPU rendering, with a terminal notice, if the OpenGL
window or context cannot be created. Transparent X11 drawing and
`SDL_RENDER_DRIVER=software` stay on the CPU. The `quadros` line in the terminal
reports the path used.

## Permissions per system

### Linux on Wayland (GNOME, KDE, Hyprland)

Wayland does not let a program see other programs' screen or keyboard;
PixelPointer uses the desktop's XDG portals.
Draw mode uses the capture authorized by the portal and remains frozen;
transparent live content is not implemented by this backend.

1. `pixelpointer install-desktop-file`: without the `.desktop` file the desktop
   cannot associate permissions and hotkeys with PixelPointer. The `.deb`
   package already installs it.
2. `pixelpointer grant` (GNOME): opens a PixelPointer window; press Enter and
   click **Allow**. GNOME only shows this dialog to the focused application,
   so it cannot be requested from the terminal.
3. `pixelpointer daemon`: the first time, the desktop shows the proposed hotkeys
   (Ctrl+1 and Ctrl+2) for you to confirm or change. Afterwards binding is
   immediate.

If the desktop has no GlobalShortcuts portal (Sway, GNOME older than 48), create
desktop shortcuts that run the command:

| Desktop | Setting |
| --- | --- |
| GNOME | Settings → Keyboard → Custom Shortcuts: command `pixelpointer zoom`, shortcut Ctrl+1 |
| KDE Plasma | System Settings → Shortcuts → Add Command: `pixelpointer zoom` |
| Sway | `bindsym Ctrl+1 exec pixelpointer zoom` in `~/.config/sway/config` |

With the `daemon` running, `pixelpointer zoom` only sends the command through
the local socket (`$XDG_RUNTIME_DIR/pixelpointer.sock`) and exits in milliseconds.

**Hyprland.** The Hyprland portal registers the shortcuts but does not bind
keys to them. The `daemon` therefore creates the Ctrl+1…Ctrl+6 binds at runtime,
through Hyprland's IPC socket, with the `global` dispatcher, without changing
your configuration files. The binds are recreated on every config reload and
removed when the daemon exits. A key you already use in Hyprland is kept, and
the daemon reports which one was left out. To bind the keys yourself, set
`PIXELPOINTER_HYPRLAND_BINDS=0` and use, for example,
`hl.bind("SUPER + ALT + 1", hl.dsp.global("io.github.lzocateli.PixelPointer:zoom"))`
in the Lua config or
`bind = SUPER ALT, 1, global, io.github.lzocateli.PixelPointer:zoom` in
`hyprland.conf`. The ids are `zoom`, `draw`, `timer`, `livezoom`, `record` and
`snip`; `hyprctl globalshortcuts` lists the registered ones.

**ScreenCast capture.** Outside GNOME, with a single monitor, each Ctrl+1/Ctrl+2 opens a
ScreenCast portal session, reads one frame through PipeWire (the system
`libpipewire-0.3`) and closes the session; the screen-sharing indicator appears
only during that capture. The first time, the desktop asks you to choose and
authorize the monitor. The *restore token* returned by the portal is stored in
`$XDG_STATE_HOME/pixelpointer/screencast-restore-token` (or
`~/.local/state/...`) with mode 0600 and avoids repeating the dialog; delete the
file to revoke it. Cancelling the dialog cancels the overlay. With more than one
monitor, without PipeWire or without the ScreenCast portal, capture uses the
Screenshot portal. On wlroots compositors (Sway, Hyprland), a frame only arrives
after something changes on screen; otherwise capture uses Screenshot after 2 s.
The terminal reports the path used and the time spent in the portal and on the
first frame.

On GNOME (`XDG_CURRENT_DESKTOP` containing `GNOME`), capture always uses the
Screenshot portal, authorized once through `pixelpointer grant`: on GNOME 46 the
sharing indicator stayed stuck after short ScreenCast captures, even with no
active session. Screenshot latency is higher.

With multiple monitors, ScreenCast is not silently used to capture only one:
Screenshot is selected. Its D-Bus failures are reported as controlled capture
errors, without an unhandled exception. If no capture path is available for
that scenario, capture fails; this is not validated multi-monitor support
across all desktops.

The source name tracks the last successful capture: after ScreenCast recovers
from fallback, diagnostics report ScreenCast again. Failed fallback does not
report a completed source, and cancellation does not trigger another capture
to bypass refusal.

**Stage diagnostics.** The `portal` and `primeiro quadro` totals are preserved:
`portal` covers session creation, portal selection/start and authorization
persistence; `primeiro quadro` includes opening the PipeWire remote and
reading/converting the frame. The message also reports stage durations:

| Field | Stage |
| --- | --- |
| `sessao` | Create the ScreenCast session |
| `fontes` | Select capture sources |
| `inicio` | Start the session; includes consent waiting if the portal shows a dialog |
| `persistencia` | Attempt to save authorization for the next capture |
| `remoto` | Open the PipeWire connection |
| `leitura` | Obtain and convert the first frame |
| `restore solicitado` | `sim`/`nao`: previous authorization was provided; its contents are never displayed |

Millisecond values are rounded independently; stage sums can differ from
the displayed totals.

`restore solicitado sim` does not prove that the portal reused authorization
or skipped the dialog. These measurements exclude initial capability queries,
authorization reading, session closure and overlay presentation; they are not
complete hotkey-to-visible-frame latency. Do not compare a capture with a
dialog to one without a dialog as equivalent scenarios. Diagnostics do not
change consent, backend, timeout or fallback and expose no tokens or screen content.

**Capability queries.** Capture attempts to read `version`,
`AvailableSourceTypes` and `AvailableCursorModes` with one `Properties.GetAll`
call. Values are not cached between captures. If `GetAll` fails, is unsupported
or returns missing properties/unexpected types, the connection uses the
previous `Get` reads with their order and early exits; a new connection tries
`GetAll` again. The first incompatible probe costs one extra call but is not
repeated on that connection. Permissions, consent, cursor, persistence and
capture fallback remain unchanged.

`ScreenCast capacidades: ... ms; consulta GetAll` indicates grouped reading;
`consulta Get` indicates individual-read compatibility. This separate timing
is outside the legacy totals and is not complete hotkey latency. Fewer queries
alone do not prove a noticeable improvement or your desktop's performance target.

### Linux on X11

Global hotkeys use XGrabKey and need no permission. If another app already
registered Ctrl+1 or Ctrl+2, the daemon reports the conflict and does not claim
that hotkey is available. In draw mode, an X11 compositor enables transparent
annotations over current content. When saving with Ctrl+S, the app hides the
overlay, captures the background with `XGetImage` and crops only the overlay's
monitor before composing annotations. This flow does not call the Screenshot
portal or require `pixelpointer grant`. Without a compositor, the app warns and
uses a frozen capture, not live transparency.

### Running in the background and exiting

Esc or closing the overlay ends only the visual session; the daemon remains
active. Use `pixelpointer status` to check it and `pixelpointer quit` to stop it,
including while an overlay is open. The tray menu offers **Zoom**, **Desenhar**
and **Sair** when SDL and the desktop provide a tray. Ctrl+C or SIGTERM also
stops the daemon. If the tray is unavailable, use `status` and `quit`; GNOME may
require a tray extension.

`Tray registrada` means the backend registered the tray, not that the panel
actually displays it. The daemon should remain running after this message.
When started from a terminal, `pixelpointer daemon` runs in the foreground and
occupies that terminal; Ctrl+C stops it. On Linux, append `&` to release the
prompt:

```bash
pixelpointer daemon &
```

The process may still write to that terminal or stop when its window closes.
To run without a terminal, install the desktop entry and launch
**PixelPointer** from the applications menu. This does not enable autostart.

### macOS

On the first capture or when starting Live Zoom, macOS asks for the **Screen
Recording** permission in System Settings → Privacy & Security. Version 1 is not signed with a Developer
ID, so macOS may ask again after each update. Native global hotkeys arrive in a
later version; until then, bind `pixelpointer zoom`, `pixelpointer draw` or
`pixelpointer livezoom` to a system shortcut (Shortcuts/Automator) or a launcher
such as Raycast. Live Zoom is also available from the tray.

### Windows

No extra permissions. Ctrl+1 and Ctrl+2 are registered with `RegisterHotKey`;
if another program already uses the combination, the `daemon` reports it.

## Verifying downloads

```bash
sha256sum --check --ignore-missing SHA256SUMS
gh attestation verify pixelpointer-linux-x64.tar.gz --repo lzocateli/PixelPointer
gh attestation verify pixelpointer-linux-x64.tar.gz --repo lzocateli/PixelPointer \
  --predicate-type https://spdx.dev/Document/v2.2
```

## Updating

PixelPointer only contacts the network when you ask it to or after you enable
automatic checking; it sends no telemetry or personal identifiers.

| Installation | How to update |
| --- | --- |
| `install.sh` or `install.ps1` in the user's directory | `pixelpointer update install` or optional automatic installation |
| `install.sh --global` or `install.ps1` in an elevated session | Run the installer again with the same privileges |
| `.deb` | Download the new `.deb` from the release and run `sudo apt install ./pixelpointer-<rid>.deb` |
| Homebrew | `brew upgrade pixelpointer` |
| winget | `winget upgrade lzocateli.PixelPointer` |
| Portable copy or unknown origin | Reinstall with `install.sh`/`install.ps1` or update the same way you installed it |

The commands work from any directory and need HTTPS access to `api.github.com`
and `github.com`:

```bash
pixelpointer update status            # version, detected origin, preferences and prepared update
pixelpointer update check             # query the latest stable release now
pixelpointer update install           # download, validate, prepare and apply (or defer until the daemon exits)
pixelpointer update apply             # apply an already prepared update while the daemon is stopped
pixelpointer update auto-check on     # automatic checking in the daemon (default: off)
pixelpointer update auto-install on   # automatic installation; requires auto-check on (default: off)
```

Expected result of `update install` on a user installation: download, Sigstore
verification and `selftest` messages, followed by
`PixelPointer atualizado para X.Y.Z` and exit code 0. With the daemon running,
the message says the swap will happen when it exits. Errors return 1; invalid
usage, 2. Application messages are in Brazilian Portuguese.

- **Origin:** `install.sh` and `install.ps1` write `install-receipt.json` next to
  the executable. The updater only replaces an installation with this receipt,
  user scope, writable by the current user, not writable by group or others,
  outside the `.deb`, Homebrew and winget directories, and with a process that is
  not elevated. Otherwise it notifies and shows the channel's command.
  Installations made before this feature have no receipt: run the installer once
  more.
- **Validation:** the tag comes from `releases/latest` (stable only); the package
  is downloaded from the tag path and must match the published size, the SHA-256
  in `SHA256SUMS` and a Sigstore provenance attestation verified by the
  application itself: Fulcio chain, SCT, Rekor SET and inclusion proof, DSSE
  signature and the identity of this repository's `gw-github-assets.yml`
  workflow on `main` or a `v*` tag. No remote script runs and `gh` is not used.
- **Staging and swap:** files are placed in `<parent>/.pixelpointer.update`, on
  the same volume as the installation, and the new version runs `--version` and
  `selftest` before the swap. On Linux and macOS the swap is an atomic rename; on
  Windows, the new version completes the swap after the previous process exits.
  If the check fails after the swap, the previous version is restored.
- **When it applies:** immediately with `update install` or `update apply` if the
  daemon is not running; with the daemon, when you exit from the tray, with
  `pixelpointer quit` or Ctrl+C. Logout and `SIGTERM` do not apply it. Nothing is
  restarted automatically; the next daemon start reports the result.
- **Automatic:** with automatic checking, the daemon checks 5 minutes after it
  starts and then every 24 hours (or 1 hour after a failure). With automatic
  installation, it also downloads and prepares the version without interrupting
  overlays, recording or Live Zoom. Disabling checking also disables
  installation. The tray's **Atualizações** (Updates) submenu shows the status,
  both options and **Verificar agora** (Check now); **Instalar automaticamente**
  (Install automatically) is unavailable when the origin does not allow it.
- **Preferences:** `update.json`, next to `settings.json`; `pixelpointer update
  status` shows the path. The application writes this file with an atomic swap
  and never overwrites an invalid file or one changed by another process.

Limitations: only the stable channel is queried; GitHub's anonymous API limits
requests per IP (HTTP 403 or 429 results in "tente mais tarde", try again later);
Sigstore trust material (Fulcio, Rekor v1 and the CT log) is embedded in the
binary, so a rotation of those keys, a move of the attestation to Rekor v2 or a
change in the release workflow identity makes verification fail closed until
you update with the installer. The swap was validated end to end only on Linux
x64; Windows and macOS have not been validated yet.

## Uninstalling

| Installed with | Removal |
| --- | --- |
| `install.sh` | `rm -rf ~/.local/lib/pixelpointer ~/.local/bin/pixelpointer` (or the `--prefix` used) |
| `install.ps1` | delete `%LOCALAPPDATA%\Programs\pixelpointer` |
| `.deb` | `sudo apt remove pixelpointer` |
| Homebrew | `brew uninstall pixelpointer` |
| winget | `winget uninstall lzocateli.PixelPointer` |

If the daemon is running, stop it first with `pixelpointer quit`. Then remove it
using the same method used to install it:

| Installed with | Command or action |
| --- | --- |
| `install.sh` (Linux/macOS, default prefix) | On Linux, run `pixelpointer uninstall-desktop-file` if you registered the app menu entry; then run `rm -f -- "$HOME/.local/bin/pixelpointer"` and `rm -r -- "$HOME/.local/lib/pixelpointer"` |
| `install.sh --prefix <dir>` | Remove `<dir>/bin/pixelpointer` and `<dir>/lib/pixelpointer`, replacing `<dir>` with the installation prefix |
| `install.sh --global` | Run `sudo rm -f -- /usr/local/bin/pixelpointer` and `sudo rm -r -- /usr/local/lib/pixelpointer`; on Linux, first remove the desktop entry with the installed binary |
| `install.ps1` | In PowerShell, run `Remove-Item -LiteralPath "$env:LOCALAPPDATA\Programs\pixelpointer" -Recurse` |
| `.deb` | `sudo apt remove pixelpointer` |
| Homebrew | `brew uninstall pixelpointer` |
| winget | `winget uninstall lzocateli.PixelPointer` |

If you manually added the PowerShell startup line to your profile, remove that
line from `$PROFILE.CurrentUserAllHosts`. On Linux, remove the desktop
integration before the executable with `pixelpointer uninstall-desktop-file`,
using the same `XDG_DATA_HOME`; the command preserves modified files. Uninstalling
does not delete PNG captures. The `.deb` package separately manages resources
installed under `/usr/share`. If you used the updater, also remove the
`.pixelpointer.update` directory next to the application directory, if present,
and optionally the `update.json` shown by `pixelpointer update status`. On GNOME, bound hotkeys can be removed in Settings;
the capture permission with:

```bash
gdbus call --session --dest org.freedesktop.impl.portal.PermissionStore \
  --object-path /org/freedesktop/impl/portal/PermissionStore \
  --method org.freedesktop.impl.portal.PermissionStore.DeletePermission \
  screenshot screenshot io.github.lzocateli.PixelPointer
```

## Troubleshooting

| Symptom | Likely cause and fix |
| --- | --- |
| `erro: O portal recusou a solicitação (código 2)` | The portal ended the interaction without success; this code alone does not identify the cause. On GNOME, test `grant` with the same executable/package used by the daemon and confirm the dialog. If it persists, record the sequence and relevant `SNAPSHOT` diagnostics, without captured content or tokens |
| `aviso: registro do app id falhou` | Missing `.desktop` file: run `pixelpointer install-desktop-file` |
| App ID Registry registration failed | Check `pixelpointer probe`; an unavailable Registry is reported as a portal limitation, not as a reason to reinstall the desktop entry |
| Hotkeys unavailable on Wayland | Desktop without the GlobalShortcuts portal: use a desktop shortcut (table above) |
| The window opens but gets no keyboard input | Compositor without an activation token; click the window once |
| Tray registered, but no icon appears in GNOME | Confirm `pixelpointer status` responds and the daemon has not crashed. Panel visibility depends on StatusNotifier/AppIndicator support; use the CLI if unavailable. The app does not install extensions. |
| Ctrl+S reports an invalid or inaccessible destination | Check the screenshots-folder setting and permissions; the app does not save to a fallback location |
| Daemon aborts after tray registration with `_dbus_check_is_valid_utf8` | Use a package rebuilt with the SDL 3.5.0 tray-text lifetime fix; an aborted daemon also releases its hotkeys |
| `selftest falhou` on Linux | glibc older than 2.34 or missing `libfontconfig`: use Ubuntu 22.04, Debian 12, RHEL 9 or newer and install `libfontconfig1` |
| ~0.5 s delay when opening on Wayland | Cost of the Screenshot portal; continuous PipeWire capture is planned for F2 |

Program messages are currently in Portuguese. To report a problem, include the
output of `pixelpointer probe` and follow [support](../../.github/SUPPORT.md).

### Recovering after a daemon abort

A native abort can leave the socket on disk even though the process and X11
grabs have ended. For safety, the next daemon refuses that path and does not
remove it automatically. Run `pixelpointer status` and check your processes with
the system monitor. Only after confirming that no daemon is active and that the
path belongs to your user, remove **only** `$XDG_RUNTIME_DIR/pixelpointer.sock`
(when `XDG_RUNTIME_DIR` is set) or
`~/.cache/pixelpointer/run/pixelpointer.sock` (fallback). Do not remove
directories or sockets belonging to other apps. Restart using the corrected
package.

## Current limitations

- Live Zoom (Ctrl+4) exists on Windows, macOS (main display) and X11 (window magnifier). Wayland is best effort and depends on portal cursor metadata: GNOME provides it and was validated; the tested Sway/wlr portal advertises `AvailableCursorModes=0x3` and does not provide it. DemoType (Ctrl+7) does not exist yet and
  recording (Ctrl+5) is GIF only and not yet available on macOS. See the
  [plan](../plano-implementacao.md).
- With several monitors, on X11 and Windows the overlay opens on the cursor's
  monitor; on Wayland the compositor picks the window's monitor. The macOS lens
  and its capture cover only the main display.
- macOS has no native global hotkeys and no signature in version 1.

## Manual X11 acceptance test

Use a **real X11 session**, not `SDL_VIDEODRIVER=dummy`, with test content that
contains no personal data. The test requires the locally built Native AOT
`linux-x64` binary (build the matching RID for another architecture). From the
repository root, build and validate in containers:

```bash
pwsh ./tools/scripts/Invoke-Validation.ps1 -Aot -Engine podman
pwsh ./tools/scripts/Publish-Aot.ps1 -Rid linux-x64 -Engine podman
pwsh ./tools/scripts/Test-AotPackage.ps1 -Rid linux-x64 -Engine podman
```

Expected: build and tests pass and the package is valid. These commands create
local artifacts; they do not install the app on the host or validate graphics.
Docker can replace Podman by setting `-Engine docker`.

In the user's graphical session, from the repository root, use the generated
package without `sudo`:

```bash
./artifacts/publish/linux-x64/pixelpointer probe
./artifacts/publish/linux-x64/pixelpointer daemon
```

1. **Diagnostics:** `probe` should identify X11 and report whether a compositor
  is present. Ctrl+S and X11 hotkeys need no portal permission.
  Missing Registry must not recommend reinstalling the desktop
  entry; real registration errors must remain distinguishable.
2. **Hotkeys and capture:** press Ctrl+1, annotate a known image, zoom and close
  with Esc. The daemon should remain active. Compare with
  `./artifacts/publish/linux-x64/pixelpointer zoom` in another terminal. Repeat
  Ctrl+1 and Ctrl+2 with all four CapsLock/NumLock combinations.
3. **Live drawing:** with a compositor, show a clock or animation and press
  Ctrl+2. Content should continue moving under the strokes, without an opaque
  background. W/K should change only explicitly selected boards. Without a
  compositor, expect a warning and frozen capture, not transparency.
4. **PNG:** in transparent X11 draw mode, leave a test window visible on the
  cursor's monitor, press Ctrl+S twice and check that each PNG contains only that
  monitor, the window content and aligned strokes. In zoom, the PNG should
  contain the frozen capture and strokes. Check the message, two distinct files
  and the XDG destination. No portal request should occur.
  With an unwritable destination, expect an overlay error and no
  file in another folder. Use an unprivileged user for this test.
5. **Tray and exit:** open and close Zoom/Desenhar from the tray. Choose **Sair**
  with and without an overlay open. If the tray is unavailable, confirm the
  warning and run `./artifacts/publish/linux-x64/pixelpointer quit` in another
  terminal. Check `status` before and after; after exit it should return 1 and
  no daemon should remain.
6. **Single instance and restart:** with the daemon active, run `daemon` from
  another terminal. It should fail without affecting the first instance. Stop
  and restart the first; hotkeys should return without stale grabs.
7. **Menu without a terminal:** stop the daemon, run `install-desktop-file` with
  the same binary and open **PixelPointer** from the applications menu. Check
  the icon, Ctrl+S feedback and exit through tray/CLI, without a terminal. If an
  existing entry conflicts, preserve it and review the message; do not delete
  files to force installation. Undo only this integration with
  `uninstall-desktop-file` from the same binary.
8. **Conflicts and monitors:** in a test session, reserve Ctrl+1 for another app
  before starting the daemon; confirm the conflict and that Ctrl+2 still works
  if available. Repeat capture, stroke alignment and saving across monitors
  with different scales/resolutions and negative positions.

Record OS, architecture, desktop/compositor, PixelPointer version, scale,
monitors and each step's result. Do not publish sensitive captures, tokens or
full logs. Compositor, tray, physical hotkeys and multiple monitors require
manual acceptance; SDL dummy does not validate them.
