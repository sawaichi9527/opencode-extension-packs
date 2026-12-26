# pwsh7 — PowerShell 7.6.11 LTS for Windows 10/11 (UTF-8)

Requires official **PowerShell 7.6.11 LTS** on Windows 10/11 opencode hosts instead of the built-in Windows PowerShell 5.1, which lacks UTF-8 support and modern syntax.

## Installation mode — semi-manual (半手動安裝)

This pack is **semi-manual** (`manifest/packs.json`: `"installMode": "semi-manual"`):

1. **OpenCode provides** the official [PowerShell/PowerShell releases](https://github.com/PowerShell/PowerShell/releases) link, the pinned MSI asset + SHA-256, manual install steps, and this wrapper/path-wiring guide.
2. **The user manually** downloads and installs the latest PowerShell version from that official GitHub link (today: `PowerShell-7.6.11-win-x64.msi` LTS; `7.7.1` has no MSI) with UAC elevation.
3. **OpenCode then takes over** the remaining deployment: downloading or compiling the UTF-8 wrapper, wiring the `opencode.jsonc` `shell` entry, confirming PATH resolves to `C:\Program Files\PowerShell\7\pwsh.exe`, and running the version / UTF-8 / CJK verification checks.

## Source (official upstream, no PowerShell packages hosted in this repo)

- **Upstream releases**: https://github.com/PowerShell/PowerShell/releases
- **Pinned LTS release**: https://github.com/PowerShell/PowerShell/releases/tag/v7.6.11 (published 2026-12-08)
  - **Recommended asset (x64)**: `PowerShell-7.6.11-win-x64.msi`
    - Size: 118,083,584 bytes
    - SHA-256: `630c66f5d33cc658b30a3d1df597da9a02324a8704f4a912d20a99a09ab9db87` (also listed in the release's `hashes.sha256`)
  - Other architectures: `PowerShell-7.6.11-win-x86.msi`, `PowerShell-7.6.11-win-arm64.msi`; portable zip is also available.
- **Upstream check (2026-12-26)**: GitHub's `latest` badge points at **`v7.7.1`** (STS, .NET 11), which ships **zip only — no MSI**. The 7.6 line is the current LTS and is supported until **2028-11-14**. Stay on **7.6.11 LTS** and do not pick `7.7.1` just because it is marked latest.
- **Retired**: this repo previously packaged and re-hosted the upstream PowerShell archive (`pwsh7-v7.4.6`, `pwsh7-v7.4.22`, `pwsh7-v7.6.10` releases with `pwsh7-<version>-win-x64.zip`). Those release files and tags were deleted on GitHub and Forgejo. Download PowerShell only from the official upstream link above. The only binary still published by this repo is the small UTF-8 wrapper (`pwsh7-wrapper-v1`).

## Why

Windows 10 (and 11) `powershell.exe` = 5.1 (.NET Framework 4.5, frozen since 2016, Big5 default on zh-TW locales). `opencode`'s `shell` tool and `llama.cpp` multilingual output require UTF-8. PowerShell 7.6.11 (LTS, .NET 10.0 LTS) provides `??` / `?.` / ternary / `ForEach-Object -Parallel` and UTF-8 `Console.OutputEncoding`.

Windows 11 still ships only 5.1 built-in — this pack applies to both Windows 10 and 11.

## Mandate — replace built-in Windows PowerShell 5.1 (Windows 10/11)

This pack is **not** an optional convenience on Windows opencode hosts: the built-in `powershell.exe` must not be used for local operations.

| System | Built-in PowerShell | Requirement |
|---|---|---|
| Windows 10 | 5.1 only | **MUST** install official PowerShell **7.6.11 LTS** (MSI) to replace it |
| Windows 11 | 5.1 only | If `pwsh` is **missing or older than 7.6.11**, **MUST** install/upgrade to 7.6.11 |

- Forbidden invocations: `powershell ...`, `powershell.exe ...`, `%SystemRoot%\System32\WindowsPowerShell\v1.0\powershell.exe ...`
- Use `pwsh -NoProfile -ExecutionPolicy Bypass -File <script>` instead; documentation and script comments must show `pwsh`, never `powershell`.
- Verify after install:

```powershell
pwsh -NoProfile -Command '$PSVersionTable.PSVersion.ToString(); [Console]::OutputEncoding.WebName'
# Expected: 7.6.11 / utf-8
```

- Make the rule apply to every project on the host by installing the global spec: copy [`templates/global-AGENTS.md`](templates/global-AGENTS.md) into `%USERPROFILE%\.config\opencode\AGENTS.md`. OpenCode loads that file for all sessions and working directories, so a project-level `AGENTS.md` that still shows `powershell ...` examples is overridden by it (fix the project copy as well).
- **Exception**: native Windows PowerShell 5.1 may be invoked **only** when PowerShell 7 cannot execute the task and only native 5.1 can handle it (for example a 5.1-only legacy module or behaviour). State the reason and impact first and get the user's consent; never silently fall back to 5.1. Prefer rewriting the script/command to be PowerShell 7 compatible.

## Install PowerShell 7.6.11 (semi-manual step 1 — user, manual, official MSI)

1. Download `PowerShell-7.6.11-win-x64.msi` from the official release page:
   https://github.com/PowerShell/PowerShell/releases/download/v7.6.11/PowerShell-7.6.11-win-x64.msi
   Confirm `Get-FileHash .\PowerShell-7.6.11-win-x64.msi -Algorithm SHA256` equals `630c66f5d33cc658b30a3d1df597da9a02324a8704f4a912d20a99a09ab9db87` (or the value in upstream `hashes.sha256`).
2. Run the MSI manually (double-click → follow the wizard; accept the UAC elevation prompt), or:

```powershell
msiexec /i .\PowerShell-7.6.11-win-x64.msi
```

3. Verify the default install path and version:

```powershell
& "$env:ProgramFiles\PowerShell\7\pwsh.exe" -NoProfile -Command '$PSVersionTable.PSVersion.ToString()'
# Expected: 7.6.11
```

4. This repo does not host or mirror PowerShell archives. Do not install `7.7.1` (no MSI) for this pack; the pinned line is 7.6 LTS.

## UTF-8 wrapper (semi-manual step 2 — OpenCode takes over after the user's install; kept — still required on 7.6.11)

Measured on an MSI-installed **7.6.11** in a zh-TW default Big5 console (`chcp 950`):

| Launch | `[Console]::OutputEncoding` |
|---|---|
| `pwsh 7.6.11 -NoProfile` | `950 / big5` (not UTF-8) |
| `pwsh 7.6.11` with a profile that sets UTF-8 | `65001 / utf-8` (depends on a manual profile) |

PowerShell 7.6.11 does **not** default to UTF-8 on a Big5 console, so the wrapper is still needed. Retire the wrapper only if a future PowerShell release proves UTF-8 by default without a profile; record that finding back in this repo (README + CHANGELOG + handoff).

- **Release**: https://github.com/sawaichi9527/opencode-extension-packs/releases/tag/pwsh7-wrapper-v1
  - Assets: `pwsh-utf8-wrapper.exe` (5,632 bytes, SHA-256 `53B7E50FD5B0CA017006F47AEB6A271211ABAED842734C8627991AF412894B97`) + `.sha256`
  - This is the only binary this repo publishes; it is a small wrapper, not a PowerShell package.

```powershell
# Download the prebuilt wrapper (only asset published by this repo)
Invoke-WebRequest -Uri "https://github.com/sawaichi9527/opencode-extension-packs/releases/download/pwsh7-wrapper-v1/pwsh-utf8-wrapper.exe" -OutFile "$env:USERPROFILE\.config\opencode\pwsh-utf8-wrapper.exe"
# Verify: SHA256 must be 53B7E50FD5B0CA017006F47AEB6A271211ABAED842734C8627991AF412894B97
Get-FileHash "$env:USERPROFILE\.config\opencode\pwsh-utf8-wrapper.exe" -Algorithm SHA256
```

- Or compile from source with any Windows 10/11 built-in csc (no download needed):

```powershell
& "$env:WINDIR\Microsoft.NET\Framework\v4.0.30319\csc.exe" /nologo /optimize+ /codepage:65001 /out:"$env:USERPROFILE\.config\opencode\pwsh-utf8-wrapper.exe" .\packs\pwsh7\pwsh-utf8-wrapper.cs
```

- Wrapper path resolution order (nothing hard-coded to one user):
  1. `%ProgramFiles%\PowerShell\7\pwsh.exe` (official MSI default path)
  2. `pwsh` on PATH
  - If neither can be started, the wrapper prints a message to stderr and exits with code `9009`.
  - The old portable lookup `%USERPROFILE%\.config\opencode\pwsh7\pwsh.exe` is retired and no longer used.

Configure `opencode.jsonc` (global `~/.config/opencode/opencode.jsonc`) — use forward slashes:

```jsonc
{
  "$schema": "https://opencode.ai/config.json",
  "shell": "C:/Users/<you>/.config/opencode/pwsh-utf8-wrapper.exe"
}
```

Restart OpenCode and verify:

```powershell
Write-Host '測試中文 UTF-8：測試通過'; $PSVersionTable.PSVersion; [Console]::OutputEncoding.EncodingName
# Expected: profile loaded UTF8 / 7.6.11 / Unicode (UTF-8) / Chinese displayed correctly
```

## Files in this pack

| File | Purpose |
|---|---|
| `pwsh-utf8-wrapper.cs` | Wrapper source (forces `chcp 65001` + UTF-8 console, forwards argv to PowerShell 7; resolves MSI path then PATH `pwsh`) |
| `shell-utf8.cmd` | cmd-entry fallback wrapper for manual/debug invocation (`cmd /c`), not for `opencode.jsonc` (`shell` must be an `.exe`) |
| `templates/global-AGENTS.md` | Ready-to-copy global spec for `%USERPROFILE%\.config\opencode\AGENTS.md` — mandates PowerShell 7.6.11 for every session/project on the host, with the native-5.1-only exception |
| `pwsh-utf8-wrapper.exe` | Release asset (`pwsh7-wrapper-v1`) — rebuilt prebuilt exe, skip compiling |
| `DSH.md` | Secondary supplement — DSH (DeepSeek Harness) host deployment: wrapper seam split (interactive terminal → wrapper; non-interactive pwsh tool → direct MSI exe), config snippet, verification evidence |

## Other hosts — DSH (secondary supplement)

OpenCode remains the **primary** host for this pack (the `"shell"` wiring above). The DSH
(DeepSeek Harness) host deployment is recorded as a **parallel secondary supplement**:
[`DSH.md`](DSH.md). Headline: the wrapper applies to DSH's **interactive-terminal** seam only
(the twin of the `"shell"` entry); DSH's non-interactive `pwsh` tool seam already pins UTF-8
per command, so it points directly at the MSI exe.

## LTS upgrade policy

- Follow the **LTS** line, not the STS/stable line: 7.6 is supported until **2028-11-14**; 7.4 ended support on 2026-11-10. Adopt an STS release (7.7, 7.9, …) only when a required fix or feature is unavailable in the LTS line, and record the reason in the CHANGELOG.
- **When a new LTS line ships** (the next even-minor LTS after 7.6), start an upgrade evaluation; do **not** wait for the current LTS to reach end-of-support.
- Start the concrete upgrade work at least **90 days before** the current LTS end-of-support date, and re-check the Microsoft lifecycle table (`PowerShell Support Lifecycle`) at that time.
- Each upgrade is **documentation/pin only**: pick the new LTS version, confirm the official MSI asset exists (do not adopt a release without an MSI), update the version/manual-install link/hash in this README, `manifest/packs.json`, `templates/global-AGENTS.md`, the root README and the host's `AGENTS.md`, then re-verify `pwsh` version, UTF-8/CJK output and the wrapper. No PowerShell archive is repackaged or republished.
- If the wrapper itself changes, rebuild it from `pwsh-utf8-wrapper.cs`, verify it first (UTF-8/CJK output, quoted/backslash argument fidelity, exit codes, MSI-path then PATH resolution, missing-PowerShell error, OpenCode smoke test), and only then publish a wrapper-only release (`pwsh7-wrapper-vN`) with the new exe + `.sha256` on GitHub and Forgejo. Never publish an unverified wrapper.
- Record the decision and dates in `handoff.md` so the next maintainer knows which LTS line is current and when the next evaluation is due.

## Notes

- 7.6.11 replaces the built-in 5.1 side-by-side (`powershell.exe` vs `pwsh.exe`, separate `PSModulePath`/`PROFILE`).
- Optional per-profile UTF-8 hardening (does not replace the wrapper for `-NoProfile`/OpenCode): create `%USERPROFILE%\Documents\PowerShell\Microsoft.PowerShell_profile.ps1` containing `[Console]::OutputEncoding = [System.Text.Encoding]::UTF8`.
- Global agent spec lives at `%USERPROFILE%\.config\opencode\AGENTS.md`: mandates PowerShell 7.6.11 for all PowerShell operations on Windows 10/11 opencode hosts and allows native 5.1 only as a consented exception when PowerShell 7 cannot execute. Install it from [`templates/global-AGENTS.md`](templates/global-AGENTS.md).
