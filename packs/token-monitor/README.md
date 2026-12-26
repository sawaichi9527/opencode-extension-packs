# Token Monitor

This pack is **Optional**. It is listed for user selection and is not installed by default.

Token Monitor is an upstream **desktop widget** (Electron) that tracks token usage, cost, and
provider limits across 38+ AI coding tools, including OpenCode, Claude Code, Codex, Cursor, GitHub
Copilot, and DeepSeek Harness. It is a standalone third-party application — not an OpenCode plugin,
Skill, Command, or MCP server — and it is not source code maintained by this repository.

Token Monitor only reads the usage files those tools already write (for OpenCode:
`~/.local/share/opencode/opencode.db`). It never writes to OpenCode or changes its configuration,
so there is no OpenCode version constraint on this pack. See
[Relationship to OpenCode](#relationship-to-opencode).

## Official Source

- Repository: <https://github.com/Javis603/token-monitor>
- Release: `v0.114.0`
- License: MIT
- Author: Javis (`@Javis603`)
- Upstream documentation: <https://github.com/Javis603/token-monitor#readme>
- Bundled scan engine: [tokscale](https://github.com/junhoyeo/tokscale) (MIT), pinned to a
  downstream build — see [Scan engine](#scan-engine)

This repository does not fork, vendor, repackage, or host Token Monitor or its binaries. Download
the executables from the official GitHub Releases page and verify them as described below.

## Installation mode — fully manual (完全手動安裝)

This pack is **fully manual** (`manifest/packs.json`: `"installMode": "manual"`). The user
downloads, verifies, installs, and updates Token Monitor themselves from the official upstream
GitHub Releases. OpenCode and this repository never download, execute, or deploy the installer or
app on the user's behalf, and never modify `opencode.jsonc` or any OpenCode configuration; this
pack only documents prerequisites, installation steps, and verification checklists.

## Relationship to OpenCode

`2.0.12` removed the `token-usage` pack because upstream TokenScope depended on OpenCode v1 (its
singular `command/` directory and v1 API). Token Monitor has **no integration surface with OpenCode
at all**: it scans data files on disk with its own bundled binary. The OpenCode v1/v2 split
therefore does not apply, and this pack adds nothing to `opencode.jsonc` or the skills directory.

## Verified Platforms

The team has actually run Token Monitor on the platforms below. Each row states which installation
route was exercised; the detailed evidence lives in [compatibility.md](compatibility.md).

| Platform | Verified version | Route exercised |
|---|---|---|
| Windows 10 Enterprise LTSC 1809 (build `17763.9245`), x64 | team-reported, 2026-09-24 | Portable `.exe` downloaded from GitHub Releases and run **without installing**; launched and behaved normally |
| Windows 10 IoT Enterprise LTSC 2021 (build `19044` / 21H2), x64, no WSL | `v0.60.0` | Portable, NSIS installer, and headless agent, all end to end |
| Ubuntu 26.04.1 LTS (x86_64), GNOME Wayland, glibc 2.43 | `v0.61.0` | AppImage integrated with AppImageLauncher — on **two machines**, one of which also serves as an LM Studio inference backend |
| Ubuntu desktop (x86_64), X11, glibc | `v0.60.0`, `v0.61.0` | AppImage, both directly through FUSE and via `--appimage-extract` |
| Windows 10 IoT Enterprise LTSC 2021 (build `19044` / 21H2), x64 | `v0.114.0` (host-verified, 2026-12-26) | User (maintainer) manually upgraded beforehand from upstream `v0.114.0` (2026-12-25); verified: registry `DisplayVersion 0.114.0`, `Token Monitor.exe` `FileVersion 0.114.0` / `ProductVersion 0.114.0.0`, app processes running, bundled `tokscale 4.27.1` reports OpenCode ~22.2K messages |

Windows 11 and macOS are supported upstream but have **not** been verified by the team, and no ARM64
Windows build has been verified. Treat an unlisted route as unverified.

> `v0.114.0` (upstream 2026-12-25) is the current pin. The host was manually upgraded by the
> maintainer ahead of this pack update and verified on 2026-12-26 (registry, executable version,
> running process, bundled engine output; see compatibility.md). Artifact hashes and screenshots
> remain recorded for earlier versions only.

## Tool-specific prerequisites

A tracked tool is only visible once its own data source exists. The non-obvious one:

### LM Studio needs its own server logging

Token Monitor has no LM Studio API integration — it derives LM Studio usage by parsing LM Studio's
server logs under `~/.lmstudio/server-logs/**/*.log` (`$LM_STUDIO_HOME` is honoured). If server
logging is **not enabled in LM Studio**, that directory stays empty and the tool reports no LM Studio
usage at all. Enable logging in LM Studio, issue a request, then rescan; because the source is a log,
the history you can query is limited to the period LM Studio actually logged.

Only final-response usage from the Chat Completions and Responses APIs is recorded; prompts and
responses are not stored, and local inference is priced at `$0`.

## Prerequisites (Windows 10 / 11)

| Requirement | GUI (portable / installer) | Headless agent |
|---|---|---|
| Administrator rights | Not required (per-user install) | Not required |
| VC++ 2015-2022 x64 Redistributable | **Required** | Required |
| Node.js | **Not required** | **Required, 22.15.0 or newer** |
| Python | Not required | Not required |
| WSL | **Not required** | Not required |
| winget / Microsoft Store | Not required | Not required |
| PowerShell | Only for the commands in this document; on Windows hosts use PowerShell 7.6.11 (official MSI) via the `pwsh7` pack, never the built-in 5.1 (native 5.1 only as a consented exception when PowerShell 7 cannot execute) | Same |

The VC++ 2015-2022 x64 Redistributable is the only hard prerequisite of the GUI install. Electron
itself statically links the C runtime — `Token Monitor.exe`, `ffmpeg.dll`, `libGLESv2.dll`, and
`vk_swiftshader.dll` import no `VCRUNTIME140.dll`/`MSVCP140.dll` — but the bundled `tokscale.exe`
does. The `api-ms-win-crt-*.dll` Universal CRT is a Windows 10/11 OS component and needs no install.

Verify before installing:

```powershell
(Get-ItemProperty 'HKLM:\SOFTWARE\Microsoft\VisualStudio\14.0\VC\Runtimes\x64' -ErrorAction SilentlyContinue).Installed -eq 1
Test-Path "$env:SystemRoot\System32\VCRUNTIME140.dll"
```

If either check fails, install Microsoft Visual C++ 2015-2022 Redistributable (x64) first.

### Prerequisites (Linux x64)

| Requirement | GUI (AppImage) | Headless agent |
|---|---|---|
| `libfuse2` | Optional — only to run the AppImage directly; otherwise use `--appimage-extract` | Not required |
| Node.js | Not required | Required, 22.15.0 or newer |
| Python / WSL / VC++ Redistributable | Not required | Not required |

Linux is published as a single x64 `.AppImage` (no installer). macOS ships a signed, notarized `.dmg`.

## Installation (Windows 10 / 11)

### 1. Download

```powershell
$v = "0.114.0"
$d = "$env:TEMP\token-monitor"; New-Item -ItemType Directory -Force $d | Out-Null
$base = "https://github.com/Javis603/token-monitor/releases/download/v$v"
curl.exe -L --retry 5 --retry-delay 3 -o "$d\Token-Monitor-Setup-$v.exe" "$base/Token-Monitor-Setup-$v.exe"
curl.exe -L --retry 5 --retry-delay 3 -o "$d\Token-Monitor-$v.exe"       "$base/Token-Monitor-$v.exe"
curl.exe -L --retry 5 --retry-delay 3 -o "$d\latest.yml"                 "$base/latest.yml"
```

Use `curl.exe` rather than `Invoke-WebRequest`: the release assets redirect to
`release-assets.githubusercontent.com`, where the download is slow enough that a Node `fetch` with a
short timeout aborts.

### 2. Verify

`latest.yml` carries the publisher's `sha512` for the installer — the same value `electron-updater`
checks when updating. Compare it, and confirm the Authenticode signature:

```powershell
(Get-AuthenticodeSignature "$d\Token-Monitor-Setup-$v.exe").Status      # must be Valid
$expected = (Select-String -Path "$d\latest.yml" -Pattern 'sha512: (\S+)').Matches.Groups[1].Value
$actual = [Convert]::ToBase64String(
  [System.Security.Cryptography.SHA512]::Create().ComputeHash(
    [System.IO.File]::ReadAllBytes("$d\Token-Monitor-Setup-$v.exe")))
$actual -eq $expected                                                   # must be True
```

Both executables are signed by **SignPath Foundation** with a DigiCert timestamp, matching the
`publisherName` the app verifies updates against. Downloading with `curl.exe` leaves no
Mark-of-the-Web, so SmartScreen does not prompt on first run.

### 3. Install — pick one

**A. Portable (no install).** Run the portable executable directly:

```powershell
& "$d\Token-Monitor-$v.exe"
```

No registry writes, no shortcuts. Application data still goes to `%APPDATA%\Token Monitor\`.

**B. Installer (recommended).** Interactive wizard, or `/S` for a silent install:

```powershell
& "$d\Token-Monitor-Setup-$v.exe"
& "$d\Token-Monitor-Setup-$v.exe" /S
```

The installer forces a **per-user** installation (`customInstallMode` sets `$isForceCurrentInstall`),
so there is no UAC prompt and no administrator requirement. It then grants read/execute on its own
install directory to `S-1-15-2-2`:

```text
icacls "$INSTDIR" /grant "*S-1-15-2-2:(OI)(CI)(RX)"
```

That works around Chromium AppContainer GPU/renderer failures on machines carrying explicit
AppContainer ACEs (upstream issue #487). The `icacls` exit code is only logged, so a locked-down or
non-English image cannot fail the install over it. `icacls` prints the localized display name of
that SID, which is why the check below reads the SDDL instead of grepping the output.

### 4. Install paths

| What | Path |
|---|---|
| Install directory (installer) | `%LOCALAPPDATA%\Programs\Token Monitor\` |
| Uninstaller | `%LOCALAPPDATA%\Programs\Token Monitor\Uninstall Token Monitor.exe` |
| Uninstall registry key | `HKCU\Software\Microsoft\Windows\CurrentVersion\Uninstall\481e6f3e-6ba8-5e6e-ab41-400c1e2a3de3` |
| Start Menu shortcut | `%APPDATA%\Microsoft\Windows\Start Menu\Programs\Token Monitor.lnk` |
| Desktop shortcut | `%USERPROFILE%\Desktop\Token Monitor.lnk` |
| Application data | `%APPDATA%\Token Monitor\` |
| Scan-engine cache | `%APPDATA%\tokscale\cache\` |
| Autostart entry | **Not created.** Enable in-app: Settings → General → launch at login |

The uninstall registry key is derived from the app id (`com.javis.tokenmonitor`); re-read it from
the registry if the app id ever changes.

`%APPDATA%\Token Monitor\` holds `settings.json`, `credentials.json` (plaintext — see
[Security Boundaries](compatibility.md#security-boundaries)), `collector-anchor.json`, `daily-history-archive.json`,
`session-usage-archive.sqlite`, and `exchange-rates.json`. The scan engine caches pricing metadata
and a message index under `%APPDATA%\tokscale\cache\` (roughly 8 MB). Unlike the installer payload,
these are created on first run and are shared by the portable and installed builds.

### 5. Verify after install

```powershell
& "$env:LOCALAPPDATA\Programs\Token Monitor\Token Monitor.exe"
```

The widget must appear and show a non-zero token count for `OpenCode`. To compare it against the raw
scan, run the bundled engine directly:

```powershell
$tok = "$env:LOCALAPPDATA\Programs\Token Monitor\resources\app.asar.unpacked\node_modules\@tokscale\cli-win32-x64-msvc\bin\tokscale.exe"
& $tok clients
& $tok --json --client opencode --group-by client,workspace,session,model --today
```

The first launch is slower than later ones: the scan engine fetches pricing data from LiteLLM,
OpenRouter, and models.dev, and falls back to its cache when that fetch fails. Cold start measured
about 30 s; once the one-hour pricing cache is warm, a `--today` scan takes about 0.2 s.

### 6. Uninstall

```powershell
& "$env:LOCALAPPDATA\Programs\Token Monitor\Uninstall Token Monitor.exe" /currentuser
```

Uninstalling removes the program and shortcuts but **leaves** `%APPDATA%\Token Monitor\` and
`%APPDATA%\tokscale\cache\`. Delete both by hand for a full removal.

## Installation (Linux x64)

### 1. Download and verify

```bash
v=0.114.0
d=~/token-monitor; mkdir -p "$d"; cd "$d"
base="https://github.com/Javis603/token-monitor/releases/download/v$v"
curl -L --retry 5 --retry-delay 3 -O "$base/latest-linux.yml"
curl -L --retry 5 --retry-delay 3 -O "$base/Token-Monitor-$v.AppImage"

expected=$(sed -n 's/^sha512:[[:space:]]*//p' latest-linux.yml | head -1)
actual=$(openssl dgst -sha512 -binary "Token-Monitor-$v.AppImage" | base64 -w0)
[ "$expected" = "$actual" ] && echo "sha512 match"
```

`latest-linux.yml` carries the publisher's `sha512` for the AppImage — the same value
`electron-updater` checks when updating.

### 2. Run

```bash
chmod +x Token-Monitor-0.114.0.AppImage
./Token-Monitor-0.114.0.AppImage          # requires libfuse2 (libfuse.so.2)
```

Without `libfuse2`, unpack and run the extracted tree instead (see
[compatibility.md](compatibility.md#linux-notes)):

```bash
./Token-Monitor-0.114.0.AppImage --appimage-extract
./squashfs-root/AppRun
```

On a Wayland desktop, if the window behaves oddly (for example it cannot be resized with the mouse), force the X11/XWayland backend:

```bash
./Token-Monitor-0.114.0.AppImage --ozone-platform=x11
# or: ELECTRON_OZONE_PLATFORM_HINT=x11 ./Token-Monitor-0.114.0.AppImage
```

An X11 session already uses X11, so the flag is unnecessary there.

### 2b. Install via AppImageLauncher (Ubuntu desktop, Wayland verified)

On a desktop host the recommended Linux path is AppImageLauncher: keep the AppImage in
`~/Applications/`, let AppImageLauncher integrate it, and start it from the app menu. Because
AppImageLauncher runs the **real** AppImage through FUSE, `APPIMAGE` stays visible and the in-app
updater (and the "download updates automatically" toggle) works — unlike a permanently extracted
tree (see [compatibility.md](compatibility.md#linux-notes)).

```bash
sudo apt-get install -y libfuse2t64    # Ubuntu 24.04+/26.04; provides libfuse.so.2
```

`libfuse2` is required: the AppImage runtime `dlopen`s `libfuse.so.2` and does **not** fall back on
its own, so without it the launcher AppImageLauncher generates cannot start the app.

1. Download and verify as in step 1, copy to `~/Applications/`, and `chmod +x` it.
2. In Files, double-click the AppImage and choose **Integrate and run** (not "Run once"); on the CLI
   this is `ail-cli integrate ~/Applications/Token-Monitor-0.114.0.AppImage`.
3. AppImageLauncher keeps the file under `~/Applications/` (appending a content hash to the name),
   writes `~/.local/share/applications/appimagekit_*-Token_Monitor.desktop`, and adds `--no-sandbox`
   to `Exec=` (the FUSE image's `chrome-sandbox` cannot be setuid root).

Verified on Ubuntu 26.04.1 LTS (x86_64, GNOME Wayland, glibc 2.43) with AppImageLauncher
3.0.0-beta-2; see
[compatibility.md](compatibility.md#ubuntu-desktop-wayland-appimagelauncher-evidence).

> The generated `.desktop` is managed by AppImageLauncher and may be overwritten on re-integration
> (for example after an in-app update); re-apply the icon fix below if that happens.

### 2c. If the app menu / dock shows a gear icon

Two independent causes; full runbook in
[../linux-flatpak-deploy/README.md](../linux-flatpak-deploy/README.md):

- **App menu (grid):** `.desktop` `Icon=` does not resolve — point it at an absolute path to a copy:
  `~/.local/share/icons/hicolor/1024x1024/apps/token-monitor.png`.
- **Dock while running:** `StartupWMClass` does not match the real window class — set
  `StartupWMClass=token-monitor`.

Restart the app. On **Wayland** the dock icon updates immediately, but the app-menu icon is cached by
GNOME Shell and only refreshes after a re-login/reboot (on X11 `Alt+F2` → `r` reloads the shell). On
Wayland `wmctrl -lx` cannot see the native window; `token-monitor` is still the correct value.

### 3. Verify after install

The widget must appear and show a non-zero token count for `OpenCode`. To compare against the raw
scan, run the bundled engine (glibc hosts use the `gnu` build):

```bash
tok=squashfs-root/resources/app.asar.unpacked/node_modules/@tokscale/cli-linux-x64-gnu/bin/tokscale
"$tok" clients
"$tok" --json --client opencode --group-by client,workspace,session,model --today
```

App data lives in `~/.config/Token Monitor/` (`settings.json`, `collector-anchor.json`,
`session-usage-archive.sqlite`, …); the engine caches pricing metadata and its index under
`~/.config/tokscale/`.

### 4. Uninstall

There is no installer: delete the AppImage (or the extracted tree), and for a full removal also
`~/.config/Token Monitor/` and `~/.config/tokscale/`.

## Headless agent (optional)

Only needed on a machine without a desktop session. Requires Node.js 22.15.0 or newer (the scan
engine uses `zlib.zstdDecompressSync` to read DeepSeek Harness sessions).

```powershell
git clone --depth 1 https://github.com/Javis603/token-monitor.git
cd token-monitor
npm ci --omit=dev
npm run agent:once -- --dry-run --clients=opencode
```

`--omit=dev` is enough and skips the ~100 MB Electron download; the scan engine is a production
dependency. npm's script policy does not run koffi's install script, which is fine here — koffi is
only used by the GUI's window effects.

Known gotcha: `npm run ensure:tokscale` downloads the pinned scan-engine binary with Node `fetch`
and a fixed **60-second** timeout, which aborts on slower links (`This operation was aborted`).
Download it with `curl.exe`, verify SHA256
`d9fa18103c277e35d2cabb61c852adc795439a5c8010c7ea9a468a592a0fc1da`, place it at
`node_modules\@tokscale\cli-win32-x64-msvc\bin\tokscale.exe`, then re-run
`npm run ensure:tokscale` — it reports `already matches` and skips the download.

## Scan engine

Token Monitor bundles its scan engine (`@tokscale/cli` / `@tokscale/cli-win32-x64-msvc`) inside the
app rather than using a system npm install. The installed `v0.114.0` on the host bundles **4.27.1**
(`package.json` version 4.27.1, package metadata pointing at `junhoyeo/tokscale`). Earlier evidence
for `v0.60.0` / `v0.61.0` recorded a downstream fork, `Javis603/tokscale` @ `06a9f162`
(`token-monitor-06a9f162`, `win32-x64` SHA256 `d9fa1810…`), bundled at 4.17.0. Either way, never
substitute a separately installed tokscale for the bundled binary when reconciling usage: older
plain npm builds read only OpenCode's legacy `storage/message/` layout and report zero usage on
OpenCode 1.2+.

The `v0.61.0` Linux AppImage was recorded as bundling both `gnu` and `musl` builds of its 4.17.0
engine (`@tokscale/cli-linux-x64-gnu` / `-musl`); on glibc distributions the `gnu` build is
selected and supports the full `client,workspace,session,model` grouping. See
[compatibility.md](compatibility.md#linux-notes).

## Update Policy

- The pinned version lives in the `release` field of `manifest/packs.json` and in this document;
  update both together.
- Upstream releases very frequently (for example `v0.61.0` → `v0.114.0` across several weeks). Re-read
  [compatibility.md](compatibility.md) before moving the pin.
- This pack tracks release tags only, never upstream commits.

## Boundaries

- This pack documents source, prerequisites, and installation. It downloads nothing, installs
  nothing, and does not modify `opencode.jsonc` or any OpenCode configuration.
- Token Monitor stores provider credentials in plaintext; see [compatibility.md](compatibility.md).
- Platforms the team has not verified yet are listed in [compatibility.md](compatibility.md).
