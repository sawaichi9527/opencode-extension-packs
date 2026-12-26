# DSH (DeepSeek Harness) host deployment — secondary supplement (次要補充)

> **Positioning**: OpenCode remains the **primary** host for this pack — the `"shell"` wiring in
> [`README.md`](README.md) is the canonical deployment. This document records the **parallel secondary
> supplement**: the same official MSI 7.6.11 + `pwsh7-wrapper-v1` stack deployed on a **DSH
> (DeepSeek Harness)** web host. Measured 2026-12-26 on a Windows 10 zh-TW (Big5, chcp 950) machine,
> DSH profile overlay with `patchReload: live`. Nothing here changes the OpenCode flow or the pack pins.

## Headline — the wrapper applies to only one of DSH's two PowerShell seams

DSH exposes two independent PowerShell call seams, and the source-level answer to "does the opencode
wrapper configuration apply to DSH?" is **split**:

| Seam | DSH component | Wrapper? | Why |
|---|---|---|---|
| **A. Non-interactive `pwsh` tool** | `pwsh-sandbox` → `@deepseek-ai/dsh-pwsh-local` executor; spawns `[exe, -NoLogo, -NoProfile, -NonInteractive, -Command, <ENCODING_PREAMBLE + command>]` with **piped** stdio | **No** — point `pwshPath` directly at the MSI exe | DSH already pins UTF-8 per command via its `ENCODING_PREAMBLE` (`[Console]::OutputEncoding = UTF8; $OutputEncoding = UTF8;`), and .NET's redirected-stdout default is UTF-8 anyway (measured: the child `pwsh` reports `utf-8` in a pipe context). The repo's "950/big5" measurement occurs **only on a real console**. A wrapper layer here would add a `chcp` subprocess and one process hop for zero benefit. The MSI exe is also DSH's own first default resolution candidate (`%ProgramFiles%\PowerShell\7\pwsh.exe`), so the explicit `pwshPath` is for determinism, not necessity |
| **B. Interactive terminal** | `@deepseek-ai/dsh-api-terminal-controller` → PTY (`spawnTerminal`), `[shell.path, ...shell.args]`; the DSH twin of opencode's `opencode.jsonc` `"shell"` entry | **Yes** — point `shell.path` at the wrapper | The console is real: MSI 7.6.11 `-NoProfile` on a zh-TW Big5 console reports `[Console]::OutputEncoding` = 950/big5 while the browser terminal emulator (xterm.js) decodes UTF-8 → mojibake. The wrapper's `chcp 65001` + UTF-8 is exactly the fix. The wrapper inherits stdio handles (no redirection → PTY-safe), forwards argv quote-faithfully, passes exit codes through, and resolves `%ProgramFiles%\PowerShell\7\pwsh.exe` → PATH `pwsh` → exit 9009 |

## Configuration (DSH profile patch layer)

DSH composes its plugin tree from bundle layers plus a user patch file
(`~/.dsh/profiles/<profile>/cordis.patch.yml`; later layers override earlier ones **by id**). The two
entries for a DSH host (forward slashes; wrapper at a stable path of your choice):

```yaml
# Seam A — non-interactive pwsh tool: direct MSI exe (DSH pins UTF-8 per command
# via its ENCODING_PREAMBLE; a wrapper layer here adds only a chcp subprocess + a hop).
- id: pwsh-sandbox
  config:
    pwshPath: C:/Program Files/PowerShell/7/pwsh.exe
# Seam B — interactive terminal (the DSH twin of opencode's "shell" entry): the wrapper.
- id: terminal-controller
  name: "@deepseek-ai/dsh-api-terminal-controller"
  config:
    shell:
      path: C:/path/to/pwsh-utf8-wrapper.exe
      name: PowerShell 7.6.11 (MSI, via pwsh-utf8-wrapper v1)
      args: [ "-NoLogo" ]
```

Notes:

- The wrapper exe is the same `pwsh7-wrapper-v1` release asset (SHA-256
  `53B7E50FD5B0CA017006F47AEB6A271211ABAED842734C8627991AF412894B97`) — download or rebuild it per the
  pack README; DSH adds no wrapper variant of its own.
- The configured terminal `args` pass through the wrapper untouched (the wrapper re-quotes every argv
  element per Windows command-line rules). `-NoLogo` is the conventional choice; a configured shell's
  args are used as-is.
- On DSH hosts the "always use PowerShell 7.6.11" mandate is enforced by these two config entries —
  DSH has no `AGENTS.md` mechanism equivalent to `templates/global-AGENTS.md`; the native-5.1-exception
  rule still applies to agent sessions on the host.

## Deployment steps (parallel to the pack's semi-manual flow)

1. **Step 1 is identical**: the user installs the official `PowerShell-7.6.11-win-x64.msi` from the
   upstream release (see README, "Install PowerShell 7.6.11"). Verify
   `& "$env:ProgramFiles\PowerShell\7\pwsh.exe" -NoProfile -Command '$PSVersionTable.PSVersion.ToString()'`
   → `7.6.11`.
2. Place the verified `pwsh-utf8-wrapper.exe` at a stable path (the reference deployment used
   `C:\workspace\bin\pwsh-utf8-wrapper.exe`; any stable path works — the wrapper resolves the MSI exe
   by `%ProgramFiles%`, not by its own location).
3. Add the two `cordis.patch.yml` entries above to the DSH profile.
4. Verify (see evidence below): composed config via `dsh --profile <profile> --dump-config`; a **new**
   interactive terminal reports 7.6.11; a non-interactive tool call runs the MSI exe.

## Verification evidence (2026-12-26, reference DSH host)

- **Wrapper standalone (piped context)**: version `7.6.11` + MSI `PSHOME` + `utf-8`; CJK output correct;
  argv fidelity ordinal-equal against direct invocation (spaces / embedded quotes / backslashes /
  trailing backslash); exit-code passthrough (`42`); no `chcp` stdout pollution in the pipe.
- **Composed config**: `dsh --profile web --dump-config` shows both overrides applied (profile layer
  wins over the bundle layer). The profile's `patchReload: "live"` hot-applies a config change that
  passes validation — **no restart needed**.
- **After hot reload**: a new non-interactive tool call runs `C:\Program Files\PowerShell\7\pwsh.exe`
  (process path verified), version `7.6.11`; `where.exe pwsh` resolves to the same path; CJK/utf-8
  correct.
- **Interactive terminal**: verify in a **newly opened** terminal — already-open terminals keep their
  old process (same trap as any shell-config change).

## Caveats

- Measured against DSH CLI 0.2.x internals (`dsh-pwsh-local` argv/`ENCODING_PREAMBLE`,
  `dsh-api-terminal-controller` PTY spawn). **Re-verify the seam split after a DSH upgrade** — if DSH
  ever changes its encoding mechanism or terminal spawn, re-run the four verification steps above.
- Keep the wrapper in sync with this repo's releases: when the wrapper source changes, rebuild and
  verify per the LTS upgrade policy, publish `pwsh7-wrapper-vN`, and update the DSH host's wrapper path
  the same way as the OpenCode host's.
- A dangling PATH entry pointing at a retired PowerShell directory (e.g. an old portable pack) is
  harmless — `where.exe` skips missing directories; clean it up when convenient.
- The retired portable-pack model (self-hosted `pwsh7-<version>` zips) no longer applies on DSH hosts
  either: point both seams at the MSI install + this repo's wrapper, never at a re-hosted archive.