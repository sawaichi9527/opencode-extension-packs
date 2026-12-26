# Changelog

## 2.6.7-docs-1 — DSH host deployment supplement for the pwsh7 pack (secondary to OpenCode wiring)

- Added `packs/pwsh7/DSH.md`: a **secondary supplement** recording the DSH (DeepSeek Harness) host deployment of the same MSI 7.6.11 + `pwsh7-wrapper-v1` stack. OpenCode remains the primary host (this pack's README `"shell"` wiring); the DSH record is parallel, measured 2026-12-26 on a Windows 10 zh-TW (Big5) machine, DSH profile overlay with `patchReload: live`.
- Key finding — the wrapper applies to **only one** of DSH's two PowerShell seams: (a) the non-interactive `pwsh` tool (`pwsh-sandbox` → `dsh-pwsh-local`; piped stdio, `pwsh -NoLogo -NoProfile -NonInteractive -Command <ENCODING_PREAMBLE + cmd>`) needs **no** wrapper — DSH pins UTF-8 per command via `ENCODING_PREAMBLE`, and .NET's redirected-stdout default is UTF-8 (measured: the child `pwsh` reports `utf-8` in a pipe context; this repo's 950/big5 measurement occurs only on a real console) → `pwshPath` points directly at the MSI exe, which is also DSH's own first default resolution candidate; (b) the interactive terminal (`dsh-api-terminal-controller` → PTY; the DSH twin of opencode's `"shell"` entry) **does** need the wrapper — a real Big5 console gives 7.6.11 `-NoProfile` OutputEncoding 950 while the browser terminal emulator decodes UTF-8; the wrapper's `chcp 65001` + UTF-8, handle inheritance (PTY-safe), faithful argv forwarding, and exit-code passthrough are the fix → `shell.path` points at the wrapper.
- `packs/pwsh7/README.md`: added the `DSH.md` row to "Files in this pack" and an "Other hosts — DSH (secondary supplement)" pointer section. Root `README.md` pwsh7 row and `manifest/packs.json` pwsh7 description now cross-reference the DSH supplement. `handoff.md` records the seam split under the deployment-experience section.
- Verification (2026-12-26, reference DSH host): wrapper standalone suite (version/MSI PSHOME/utf-8; CJK; argv fidelity ordinal-equal incl. quotes/backslashes/trailing backslash; exit-42 passthrough; no chcp stdout pollution); `dsh --dump-config` shows both overrides; `patchReload: live` hot-applies without restart; a new tool call runs `C:\Program Files\PowerShell\7\pwsh.exe` 7.6.11 with CJK/utf-8 correct; `where.exe pwsh` resolves to the MSI path. Version stays `2.6.7` (docs-only supplement; no pin or pack implementation change).

## 2.6.7-docs — Align native skill/command docs with OpenCode v2.6.7 Skills/Commands/Agents guidance

- Audited the 8 native Extension Packs skills, `/grill-me` command, locally installed copies (`~/.config/opencode/skills/*`, `~/.config/opencode/commands/grill-me.md`) and repository guidance against OpenCode v2.6.7 docs (Skills, Commands, Permissions, Agents, Instructions, Config) and the host's `opencode-cli.exe` v2.6.7.
- `README.md`: Skill discovery now lists all v2 sources — native `~/.config/opencode/skills/` and project `.opencode/skills/`, compatibility `.agents/skills/` and `.claude/skills/` (global + project), project directories searched from cwd upward to the filesystem root; noted flat `<source>/<name>.md` skills, `opencode.jsonc` `skills` array (relative/`~/`/absolute/HTTP catalog URLs), precedence order (built-in → `.claude/skills` → `.agents/skills` → global native → project `.opencode/skills` → `skills` config), path-derived Skill IDs, and `OPENCODE_DISABLE_CLAUDE_CODE=1`. Multi-agent section now shows the preferred `agent`／`subagent` command fields and labels `subtask` as a legacy alias.
- `skills/local-llm-dispatch-policy/SKILL.md`: wording updated from `command subtask` to `command subagent` (`subtask` legacy alias) so it matches v2.6.7 Commands/Agents docs; all 8 native skills already have valid `name` + `description` frontmatter, path-derived directory IDs, and no stale platform mechanisms (two carry the accepted-but-uninterpreted `license: MIT` portability field).
- `/grill-me` command (`commands/grill-me.md`): verified as v2.6.7-compliant — frontmatter `description` + `agent: plan`, `$ARGUMENTS` usage, no deprecated `subtask`/`template` frontmatter; unchanged.
- `docs/PACK-GUIDE.md`: rule 1 clarifies folder-name = frontmatter `name` is a repo convention; OpenCode v2 derives Skill IDs from paths and does not enforce name/directory equality.
- `packs/archify/README.md` and `packs/ppt-master/decks/README.md`: added the compatibility `~/.claude/skills/<skill>` path alongside native/`.agents` install paths.
- Local sync/verification: refreshed the locally installed `~/.config/opencode/skills/local-llm-dispatch-policy/SKILL.md`; verified all 8 installed extension skills and `~/.config/opencode/commands/grill-me.md` are byte-identical to the repo after sync; README relative links still resolve (0 missing). Docs-only alignment; repo version stays `2.6.7`.

## 2.6.7 — Version aligned with OpenCode 2.6.7

- Bumped the repository version from `2.3.2` to **`2.6.7`**, aligning the repo version with the current OpenCode release (`sst/opencode` / `anomalyco/opencode` release `v2.6.7`, published 2026-12-22; checked via GitHub Releases on 2026-12-26). Updated `VERSION`, `manifest/packs.json`, the root `README.md` status/version notes, and `handoff.md`.
- This bump is a **version alignment only**: no OpenCode 2.6.7 runtime re-validation was performed in this change (the existing detailed validation evidence remains from the 2.3.2 host baseline), and no pack pins or pack implementations changed: `ppt-master` `v8.2.0`, `archify` `v3.4.0`, `@playwright/mcp@0.0.88`, `codebase-memory-mcp@0.13.0`, `pwsh7` `v7.6.11` LTS (official MSI + wrapper `pwsh7-wrapper-v1`, semi-manual), `token-monitor` `v0.114.0` (fully manual). The `2.3.2-docs-1`…`2.3.2-docs-11` entries below are retained as history for the previous version cycle.
- Published release `v2.6.7` on GitHub and Forgejo (notes from this entry); tag `v2.6.7` points at the version-bump commit.

## 2.3.2-docs-11 — Retire old homepage README; rebuild homepage for current mechanisms

- Moved the previous repository homepage `README.md` to `docs/_archive/README-2026-12-26.md` (git mv, history preserved) and wrote a new `README.md` from the current mechanism state rather than editing the old text.
- New homepage summarizes: `v2.3.2` / OpenCode v2-only / 16 packs (Default 1, Recommended 5, Optional 10); directory structure including `docs/_archive/`; full Default/Recommended/Optional pack catalog; External Packs pin table (`ppt-master v8.2.0`, `archify v3.4.0`, `@playwright/mcp@0.0.88`, `codebase-memory-mcp@0.13.0`, `pwsh7 v7.6.11`, `token-monitor v0.114.0`); installation-mode labels (`token-monitor` fully manual / `pwsh7` semi-manual); MCP notes (17/25 tools, cold-start timeout); FII 2026 decks and page-total helpers; Skill discovery directories and `/grill-me` global/project install paths in both PowerShell and bash; Ubuntu desktop notes (heading anchor preserved for the `linux-flatpak-deploy` link); `/teamwork-update-check`; versioning/update flow; native v2 delegation; Essential Core relationship; related docs and licensing.
- The archived old README remains linked from the new homepage and the "related docs" section. Version stays `2.3.2`.

## 2.3.2-docs-10 — External/optional pack pins refreshed from host-verified upgrades; install-mode labels

- **PPT Master `v6.10.0` → `v8.2.0`** (2026-12-25, skill-only `ppt-master-skill-v8.2.0.zip` 22,568,789 bytes, SHA-256 `7b46498a164aaa60853ea66abfe11e1e5aa9d98afdc400635211b24bdff07f3d`). Host update: installed the release archive into `%USERPROFILE%\.agents\skills\ppt-master` while preserving `templates/local/decks/` (team FII decks), installed `requirements.txt` (Python 3.15.3 on the host — **outside upstream's documented 3.10–3.14 range**; validation note only), and re-applied the team page-total patch. Verified: `init smoke --format ppt169` created the project under the scratch working folder; `scaffold-spec` / `scaffold-lock` passed; `svg_to_pptx.py --help` / `source_to_md.py --help` exit 0; FII templates 4/4 fully passed for `zh_tw`, `zh_cn`, `en`; export log `Page totals: synced 1 part(s) to /4` and exported layout text `/4`; `sync_page_totals.py` aligned 1 placeholder and is idempotent. Upgraded docs cover v8.x changes: v8.0 rebuilt the workflow (Quick Mode default, constraint-first Guided Mode, `svg_slide.py`, `quick-verify`, `--draft`/`--publish-draft`, `inspect-reference`), v8.1 composition studies / local compositions / photo layouts, v8.2 two-route streamlining + `grant_defense` deck + stricter font-stack checks.
- **FII deck font-stack fix for the v8.2 checker:** `zh_tw` / `zh_cn` prototypes had redundant same-script CJK fallbacks (`"Microsoft JhengHei", "Noto Sans TC", Arial, sans-serif` / `"Microsoft YaHei", "Noto Sans SC", Arial, sans-serif`). Trimmed to one CJK + one Latin face (`"Microsoft JhengHei", Arial, sans-serif` / `"Microsoft YaHei", Arial, sans-serif`) across the 8 SVGs and both `design_spec.md` files; the installed local deck copies were synced. All three FII decks now pass the v8.2 template checker 4/4 (before the fix `zh_tw`/`zh_cn` were 0% fully passed with font-stack warnings).
- **Archify `v3.2.0` → `v3.4.0`** (2026-12-18, `archify.zip` 6,710,629 bytes, SHA-256 `559015d0ad1e863ad381d6fe42c0b7362a966a5d3ac41b161681603213dfa799`). Host update: installed to `%USERPROFILE%\.agents\skills\archify` and updated `.agents/.skill-lock.json` to ref `v3.4.0` / tree `d30c4c1501229edfcdd598c1d9f96044c2c4e65e`. Verified with Node v24.18.0: `doctor` all `[ok]`; `demo` generated an HTML; `check` → `ok: true`, 0 errors / 0 warnings; `validate lifecycle examples/agent-run.lifecycle.json` → `ok` (9 artifact checks, 0 errors / 0 warnings). Docs note 3.3/3.4 changes (automatic layout, Code Analysis/Story, Direct Edit, presets, `.pptx`/`.excalidraw` export, new `updateManifestUrl` `https://archify.si/...`).
- **Playwright MCP `@playwright/mcp@0.0.86` → `@playwright/mcp@0.0.88`** (npm `0.0.88`, GitHub `v0.0.88`, 2026-12-17). Host `opencode.jsonc` updated; `npx.cmd -y @playwright/mcp@0.0.88 --version` → `Version 0.0.88`; MCP stdio probe initialized (Playwright `1.67.0-alpha-2026-12-17`) and listed 25 tools. Patch release: session-isolation/reliability fixes only, no new tools/options.
- **Codebase Memory MCP `codebase-memory-mcp@0.12.1` → `0.13.0`** (GitHub `v0.13.0`, npm `0.13.0`, 2026-12-09). Host updated with the official `v0.13.0` `install.ps1 --skip-config` (archive checksum verified; agent config untouched); `--version` → `codebase-memory-mcp 0.13.0`, binary SHA-256 `CFF0F3E761B3AC63200447F3673BE7F087DE87393C0E671978B22EFB3ECC68DD`. MCP stdio probe: `initialize` 7,714 ms (still needs `"timeout": 30000`), `tools/list` returned 17 tools. Stabilisation/accuracy release (CALLS precision 84.4% → 87.7%); existing index retained, re-index recommended. Docs also corrected tool list/count from 15 to actual 17 (e.g. `trace_path`, `get_graph_schema`, `ingest_traces`).
- **Token Monitor `v0.94.0` → `v0.114.0`** (upstream 2026-12-25). Already manually pre-upgraded by the maintainer; host verified 2026-12-26: uninstall entry `DisplayName` `Token Monitor 0.114.0` / `DisplayVersion 0.114.0`, executable `FileVersion 0.114.0` / `ProductVersion 0.114.0.0`, running processes present, bundled `tokscale 4.27.1` reports OpenCode ~22.2K messages. No artifact hash/screenshot captured for this version; earlier evidence remains for `v0.60.0`/`v0.61.0`.
- **Installation mode labels added:** `manifest/packs.json` gains `installMode` — `token-monitor` = `"manual"` (**完全手動安裝**: user downloads/verifies/installs/updates; OpenCode/repo never installs it or changes config) and `pwsh7` = `"semi-manual"` (**半手動安裝**: OpenCode provides the official GitHub link, the user manually downloads/installs the latest PowerShell, then OpenCode takes over the UTF-8 wrapper, PATH, and `opencode.jsonc` shell wiring). Root README, both pack READMEs, `templates/global-AGENTS.md`, and the host global `AGENTS.md` carry the same labels.
- **`pwsh7` stays at `v7.6.11` LTS** (no newer 7.6 LTS; `v7.7.1` is STS with no MSI). Version stays **`2.3.2`** (OpenCode release unchanged; tooling/pin/docs only).

## 2.3.2-docs-9 — pwsh7 retires self-hosted PowerShell packages; installs upstream 7.6.11 MSI

- **Retired the self-hosted PowerShell downloads in this repo.** `packs/pwsh7/README.md`, the root README, the manifest and `packs/pwsh7/templates/global-AGENTS.md` now point Windows 10/11 users to the official [PowerShell/PowerShell releases](https://github.com/PowerShell/PowerShell/releases) and a **manual install of `PowerShell-7.6.11-win-x64.msi`** (118,083,584 bytes, SHA-256 `630c66f5d33cc658b30a3d1df597da9a02324a8704f4a912d20a99a09ab9db87`; verify against upstream `hashes.sha256`). The repo no longer packages or re-hosts any PowerShell archive; the old `pwsh7-v7.4.6` / `pwsh7-v7.4.22` / `pwsh7-v7.6.10` releases and tags were deleted on GitHub and Forgejo to reclaim space.
- **Pinned `v7.6.11`** (7.6 LTS servicing release, published 2026-12-08, supported until **2028-11-14**). GitHub's `latest` badge points at **`v7.7.1`**, which ships zip only and **no MSI**, so the docs explicitly tell users not to pick it. `manifest/packs.json` gains `sourceRepo` + `release: "v7.6.11"`.
- **Mandate kept, exception clarified.** Windows 10/11 built-in PowerShell 5.1 must not be used; official PowerShell 7.6.11 replaces it. Native 5.1 is allowed only when PowerShell 7 cannot execute and only native 5.1 can handle the task — explain the reason and impact first and get user consent, never silently fall back. The wording is synced into `packs/pwsh7/templates/global-AGENTS.md` and the host's global `AGENTS.md` (feedback back into the repo).
- **UTF-8 wrapper kept and rebuilt.** Measured on MSI-installed 7.6.11 in a zh-TW Big5 console (`chcp 950`): `pwsh -NoProfile` reports `[Console]::OutputEncoding` = `950 / big5`; only a manually created profile yields `65001 / utf-8`. So 7.6.11 still needs the wrapper (retire it only if a future release is natively UTF-8 without a profile, and record that finding in the repo). `pwsh-utf8-wrapper.cs` / `shell-utf8.cmd` now resolve the official MSI default path `%ProgramFiles%\PowerShell\7\pwsh.exe` first, then `pwsh` on PATH; the portable `%USERPROFILE%\.config\opencode\pwsh7` lookup is removed. New wrapper: 5,632 bytes, SHA-256 `53B7E50FD5B0CA017006F47AEB6A271211ABAED842734C8627991AF412894B97`, published only after validation as the wrapper-only release **`pwsh7-wrapper-v1`** (GitHub + Forgejo) with `pwsh-utf8-wrapper.exe` + `.sha256`.
- **Host cleanup:** removed the portable 7.6.10 directory (`%USERPROFILE%\.config\opencode\pwsh7`) and its PATH entry, replaced the wrapper exe, and updated the global `AGENTS.md` so default invocation resolves to PowerShell 7.6.11; `opencode.jsonc`'s `shell` stays on the wrapper.
- Version stays **`2.3.2`** (OpenCode release unchanged; tooling/docs change only).

## 2.3.2-docs-8 — Hermes slot guide for future hermes-agent / ppt-master templates

- Added `packs/ppt-master/decks/HERMES_SLOT_GUIDE.md`, a standalone instruction doc for a
  future hermes-agent / ppt-master consumer layer: how to add a `hermes/` slot to an existing
  FII deck (situation A) or add a whole new hermes-only deck (situation B), the naming /
  registry rules (`hermes/<deck_id>.registry.md`, deck-id-aligned like `dsh/`), the page-number
  reminders (native PPTX 5 slides vs `decks_index.json` `page_count=4`), the pre-push
  verification checklist (SHA-256 / sizes, commit, push, remote API check), and the
  "do not" list (keep `decks_index.json` opencode fields intact; never copy content into the
  still-uncreated `hermes/` slot).
- `decks/README.md` hermes subsection now links to the guide so a future hermes-agent finds
  it instead of only a one-line reserved note.
- Version stays `2.3.2` (docs-only entry).

## 2.3.2-docs-7 — dsh / hermes consumer slots for the FII decks

- Added per-consumer thin deltas to the three FII deck workspaces (`fii_2026_zh_tw`,
  `fii_2026_zh_cn`, `fii_2026_en`): each now has a `dsh/` slot holding the source native PPTX
  (`FII_PPT_Template_*.pptx`, SHA-256 recorded in each registry) plus a dsh consumer registry
  (`<deck_id>.registry.md`) covering spec, design tokens, page-number rule, and the
  Edit Native PPTX round-trip call path for dsh / dsh-ppt-master-wrapper users.
- The native PPTX are the same 5-slide source files the team works from; `decks_index.json`
  stays byte-identical because its `page_count=4` means the opencode SVG prototype slot count,
  which is unchanged. dsh discovery lives in each `dsh/<deck_id>.registry.md` instead.
- Documented the multi-consumer layout in `decks/README.md`: the existing opencode layer is
  untouched, the dsh `dsh/` slot is new, and `hermes/` is reserved for a future
  hermes-agent / ppt-master consumer layer (not yet created; README marks it reserved).
  Added a dsh install snippet and the 5-slide / `page_count=4` semantic warning.
- Version stays `2.3.2` (docs-only entry).

## 2.3.2-docs-6 — Automatic total page numbers for the FII decks

- **Root cause confirmed.** PowerPoint exposes only a current-page `slidenum` field; it has no total-slides field (unlike Word's `NUMPAGES`). Upstream PPT Master `v6.10.0` has no total-page feature either, so `/N` was previously a literal that never changed after a slide was added.
- **Export now writes the real total.** The team `svg_to_pptx.py` carries a page-total patch: after layout construction it rewrites every shape named `*page-total*` (the FII `layout-page-total` shape) to `/` + the exported page count. A `/N` placeholder therefore becomes `/4` (or `/6`, `/12`, …) without author input.
- **Portable CLI sync.** Added `packs/ppt-master/tools/sync_page_totals.py` (also installed as `scripts/sync_page_totals.py`). It accepts an SVG project directory or an existing `.pptx`, with `--total` and `--dry-run`. AI workflows can run it after any post-edit export, including when the upstream unpatched exporter is used.
- **PowerPoint add-in.** Added `packs/ppt-master/addins/FII_PageTotals.ppam` plus `install_page_totals.ps1`. The `.ppam` hooks `Auto_Open`, `PresentationOpen`, `PresentationNewSlide`, `PresentationBeforeSave`, `SlideShowBegin`, and `WindowActivate`; adding a slide changes `3/4` to `4/5` immediately, and deleting one is caught on save/activate. Installed and verified on this host with PowerPoint COM (add slide → `/5`; delete + save → `/4`).
- **Footer alignment (horizontal + vertical).** The current page ends at x=1236 and the layout total starts at x=1237. The page-number slot now uses `1120 689.9 117 20.53`, so a slide created from the layout inherits the same top and height as `/N`; the previous 30.73 px, vertically centred slot made PowerPoint-inserted slides render the numerator about 4 px off the denominator. Verified with PowerPoint renders and by repairing a pre-fix deck with `sync_page_totals.py` (placeholder top/height then matches the total exactly).
- **Repair path for existing decks.** `sync_page_totals.py` now also aligns every slide-number placeholder to the page-total shape (`top`, `height`, `MSO_ANCHOR.TOP`), so decks exported before the geometry fix can be repaired in place without re-exporting or losing edits.
- **Templates.** All three decks now mark the total with `data-pptx-page-total="true"` and document the export-patch / sync-script / add-in paths in `design_spec.md`, `decks/README.md`, and the Pack README. Template checker remains 4/4 for each language.

## 2.3.2-docs-5 — FII deck fixes from review feedback

- **TOC rule is now editable.** In all three FII decks the vertical rule under the agenda items changed from a Layout atom to a Slide-local decoration (`data-pptx-role="decoration"`), so it exports as a selectable Freeform shape instead of being baked into the background/layout.
- **Content type scale corrected.** The content prototype's page title moved from 24 px to **32 px**, keeping body at 18 px; the Design Spec now records the deck scale (cover 72, agenda 58.67, content title 32, body 18, page number 13.33, ending 58.67 px). Exported content titles are 24 pt, not the previous 18 pt.
- **Page numbering now uses a real slide-number field.** The current page is exported as a PowerPoint `slidenum` field (`<a:fld type="slidenum">`), so it follows the slide order automatically. The total (`/N`) is static text on the `Title and Content` layout (`layout-page-total`); PowerPoint has no total-pages field, so after adding or removing slides update `/N` once in **View > Slide Master**. The page-number carrier ends at x=1236 and the layout total starts at x=1237, so `3/4` renders as one continuous unit.
- **English ending matches the source template.** The EN ending prototype uses the source frame (`57.97 310.37 689.6 67.86`) and 48 px type without letter-spacing, so the closing line is `Share · Collaborate · Thrive` rather than `Thank you`.
- Regenerated all three demo decks; each passes the lockless final checker 4/4 and exports with `status=passed`, `warning_categories=0`.

## 2.3.2-docs-4 — FII 2026 deck templates rebuilt as three language variants

- Rebuilt the team FII deck templates from the official `FII_PPT_Template_繁體中文.pptx`, `FII_PPT_Template_简体中文.pptx`, and `FII_PPT_Template_English.pptx` sources (each: 5 slides, 1 Master, 4 Layouts, 1280×720).
- Replaced `fii_2026_bright` / `fii_2026_dark` with **`fii_2026_zh_tw`**, **`fii_2026_zh_cn`**, and **`fii_2026_en`**. Each workspace is a `fidelity` Deck with four prototypes — cover, agenda, content, ending — authored from the new visual system (white ground, navy `#173367`, FII red `#D00034`, full-bleed AI illustration on cover/ending) and canonical `{{...}}` placeholders. Reused assets: `image1.png` (cover), `image2.png` (FII logo), `image3.png` (agenda/content background), `image4.png` (ending); the PowerPoint usage-screenshot assets `image5`–`image7` were excluded as sample-only.
- Moved the retired `fii_2026_bright` and `fii_2026_dark` workspaces to `packs/ppt-master/decks/_Archive/` with a retirement README; removed both from `decks_index.json` and added the three language IDs. Updated the pack README, deck import guide, compatibility checklist and root README.
- Validation: `svg_quality_checker.py --template-mode --canonical-authoring --format ppt169` reports 4/4 fully passed for each of the three workspaces; each deck was registered into the local `templates/local/decks/decks_index.json`. No review PPTX was generated (single Master, not requested).
- Version stays `2.3.2`.

## 2.3.2-docs-3 — Token Monitor pin moved to v0.94.0

- Moved the `token-monitor` pin from `v0.61.0` to **`v0.94.0`** (upstream release 2026-11-19). Updated `manifest/packs.json`, the README pin table and note, `packs/token-monitor/README.md` (release, download commands, update-policy example) and `packs/token-monitor/compatibility.md` (upstream contract).
- Recorded the verification status: **`v0.94.0` was manually verified by the maintainer** on 2026-11-20 (maintainer-reported; no artifact hashes or screenshots captured). The existing detailed evidence remains for `v0.60.0` / `v0.61.0` (Windows 10 LTSC 2021 portable/NSIS/headless, Ubuntu X11 and Ubuntu 26.04.1 Wayland via AppImageLauncher).
- Upstream 0.94.0 highlights for later verification: multiple quota accounts (25+ providers, including DeepSeek/Kimi/Z.ai/Qoder), cross-device quota accounts, Alibaba Token Plan via Bailian CLI, Home activity trend tooltips, and collector fixes that stop SQLite scans from triggering themselves.
- No new release artifact is produced by this repository (Token Monitor is downloaded from upstream). Version stays `2.3.2`.

## 2.3.2-docs-2 — pwsh7 moved to PowerShell 7.6.10 LTS; LTS upgrade policy recorded

- Moved `pwsh7` from PowerShell **7.4.22** to **7.6.10 LTS** (.NET 10.0 LTS). The 7.4 LTS line reached end-of-support on **2026-11-10**, so staying on 7.4.22 would have left the host without security fixes; 7.6 LTS is supported until **2028-11-14**. The newer `7.7.0` stable (STS, .NET 11) was deliberately **not** adopted: it is not an LTS release, changes `New-Guid` to UUID v7 by default and alters CSV/`Format-*` semantics, and ships without an MSI.
- Packaged archive is byte-identical to upstream `PowerShell-7.6.10-win-x64.zip`: 109,626,781 bytes, SHA-256 `7d871531806eb1646264e4bbabd9f0c30c23355591bc756bb9909448c29ae166`, MD5 `05a216c2b9b6fcae0b673333485a4dd4`. The UTF-8 wrapper binary is unchanged (5,120 bytes, SHA-256 `906AA017…`).
- Verified on the Windows 10 LTSC 2021 host: `pwsh --version` → `PowerShell 7.6.10`, `[Console]::OutputEncoding.WebName` → `utf-8`, CJK and emoji output intact through `pwsh-utf8-wrapper.exe`.
- Updated `manifest/packs.json`, `README.md`, `packs/pwsh7/README.md`, `packs/pwsh7/templates/global-AGENTS.md` and the host's global `AGENTS.md`. Added an **LTS upgrade policy** to `packs/pwsh7/README.md`: stay on LTS, begin evaluating when a new LTS line ships, start concrete work at least 90 days before the current LTS end-of-support, and repeat the full verify/repack/release/test cycle.
- Published the `pwsh7-v7.6.10` release with the same five assets (zip, `.sha256`, `.md5`, `.txt`, `pwsh-utf8-wrapper.exe`).
- Version stays `2.3.2` (OpenCode release unchanged; self-hosted tooling/assets refresh only).

## 2.3.2-docs — MCP pins refreshed; pwsh7 moved to PowerShell 7.4.22

- Refreshed `playwright-mcp` pin from `@playwright/mcp@0.0.82` to **`0.0.86`** (npm `latest`, verified with `npx -y @playwright/mcp@0.0.86 --version` → `Version 0.0.86`). Updated the manifest, the README pin table and both pack documents; the active `opencode.jsonc` pin was updated on the validation host.
- Refreshed `codebase-memory-mcp` pin from `0.11.0` to **`0.12.1`** (upstream release 2026-10-16; `codebase-memory-mcp-windows-amd64.zip` SHA-256 `4e4e0f16b45233af5c757a1fcbe3c3b16e9056375b1fbe2ce020b6de75dedcc0`). The Windows binary was replaced and reports `codebase-memory-mcp 0.12.1`; updated manifest, README and compatibility documents.
- Documented the 0.12.1 cold-start requirement: the Windows server needs ~8.2 s to answer `initialize`, which exceeds OpenCode's default 5000 ms MCP timeout and makes the process exit with code 255 (UI shows the server as failed). The `codebase-memory-mcp` entry now carries `"timeout": 30000`; `packs/codebase-memory-mcp/README.md` and `compatibility.md` record the value and the measured startup time.
- Reinstalled the Windows binary through the upstream `install.ps1` / `codebase-memory-mcp install` flow (default `%LOCALAPPDATA%\Programs\codebase-memory-mcp`), because a plain file copy leaves the 0.12.1 activation state inconsistent (`daemon.start_failed component=participant`). `mcp list` now reports both `codebase-memory-mcp` and `playwright` as connected.
- Moved `pwsh7` from PowerShell **7.4.6** to **7.4.22**, the newest `7.4` LTS servicing release (upstream 2026-10-25), instead of the newer `7.7.0` stable to stay inside the LTS line. The packaged archive is byte-identical to upstream `PowerShell-7.4.22-win-x64.zip`: 115,207,909 bytes, SHA-256 `5f89f51860a1a3b07937945663afd7cbd44387361ff9985f5758939cb9bd6359`, MD5 `3d1e01b6ebd39993ebb4b70e08c3c772`. The UTF-8 wrapper binary is unchanged (5,120 bytes, SHA-256 `906AA017…`) because the wrapper source did not change.
- Published the `pwsh7-v7.4.22` release with the same five assets as `pwsh7-v7.4.6`: `pwsh7-7.4.22-win-x64.zip`, `.sha256`, `.md5`, `.txt`, and `pwsh-utf8-wrapper.exe`.
- Documented the local validation: `pwsh --version` → `PowerShell 7.4.22`, `[Console]::OutputEncoding.WebName` → `utf-8`, CJK output intact through the wrapper; `codebase-memory-mcp --version` → `0.12.1`.
- Version stays `2.3.2` (OpenCode release unchanged; this entry refreshes external pins and self-hosted release assets only).

## 2.3.2 — Version aligned with OpenCode 2.3.2; Archify 3.2.0 and PPT Master 6.10.0 pins

- Bumped the repository version to `2.3.2`, the OpenCode release this pack was reviewed against; updated `VERSION`, `manifest/packs.json`, the README status line and `handoff.md`.
- Moved the `archify` pin from `v2.16.0` to **`v3.2.0`** (`archify.zip`, SHA-256 `70e210265c59f24dcbdf2a502ff671104b5454e7ee7d3554aecd86bad32384f5`). This is a major upgrade: 3.0 redesigns the viewer, adds Lifecycle v2 and verified delivery, and **removes guided/story views and ordinary share-card exports**; existing schema-v1 inputs remain supported. 3.1 adds ERD, class, tree, timeline and waterfall (ten types total) with Live motion default-on; 3.2 adds one-page explainers. Documented the upgrade notes and new `doctor` / `demo` / `check` verification path in `packs/archify/` and updated the manifest description.
- Moved the `ppt-master` pin from `v6.6.0` to **`v6.10.0`** (`ppt-master-skill-v6.10.0.zip`, SHA-256 `7f62efff8f55d6ab668a9a79285c4a2f13c23f8a49ec2783b501ad01bb9d4913`). Documented the behaviour changes that matter for Skill-only installs: projects are created in the working folder since 6.7.2, personal templates moved to the Git-ignored `templates/local/` layer in 6.10.0, and the OpenAI/Volcengine image backend defaults changed. Updated `packs/ppt-master/README.md`, `compatibility.md` and the deck import note.
- Validation basis (Windows desktop host, OpenCode 2.3.2): Archify `doctor` passed all 25 renderer/runtime checks, `demo` produced an 825,776-byte HTML, `check` reported `ok: true` with zero composition errors, and `validate` passed for `timeline` and `explainer`. PPT Master `project_manager.py init smoke --format ppt169` created `projects/smoke_ppt169_<date>` in the working folder, `scaffold-spec`/`scaffold-lock` succeeded, `validate` correctly rejected the unfilled `[fill]` placeholders, and `svg_to_pptx.py` / `source_to_md.py` loaded on Python 3.14.6 with `python-pptx 1.0.2`.
- Both upstream archives were verified against the published release digests before installation; the local `.agents/.skill-lock.json` entries for `archify` and `archify-review` were refreshed to the `v3.2.0` tree SHAs (`39069dd1…` and `23ddf7ab…`).

## 2.0.16-docs-4 — Token Monitor: two more verified platforms, LM Studio logging prerequisite, pwsh7 release mirrored to Forgejo

- Added two team-reported Token Monitor verification data points (2026-09-24, app version not captured): the **portable `.exe`** from GitHub Releases run with no installation on **Windows 10 Enterprise LTSC 1809 (build `17763.9245`), x64**, and a **second Ubuntu 26.04.1 LTS** machine brought up through the same **AppImageLauncher** route. Recorded in `packs/token-monitor/compatibility.md` as reports rather than measurements, with a new Verification Status row for the 1809 host and a two-machine note on the Wayland row.
- Documented a tracked-client prerequisite surfaced by that second Ubuntu machine, which also runs **LM Studio** as its inference backend: Token Monitor derives LM Studio usage by parsing LM Studio's own server logs (`~/.lmstudio/server-logs/**/*.log`, `$LM_STUDIO_HOME` honoured), so **with server logging disabled in LM Studio there is nothing to parse and the tool reports no usage**. Added a new README section (Tool-specific prerequisites) plus a compatibility.md troubleshooting entry; only final-response usage from the Chat Completions and Responses APIs is recorded, prompts/responses are not stored, and local inference is priced at `$0`.
- Added a consolidated **Verified Platforms** table to `packs/token-monitor/README.md` so the four verified platform/route combinations (and the unverified Windows 11 / macOS / Windows ARM64) are visible before the install sections rather than only in `compatibility.md`.
- Mirrored the **`pwsh7-v7.4.6` release to Forgejo**, which previously existed on GitHub only: same name, same body, and all five assets (`pwsh-utf8-wrapper.exe` 5,120; `pwsh7-7.4.6-win-x64.zip` 111,172,647; `.md5` 59; `.sha256` 91; `.txt` 348 bytes), with the tag `a39efd6` already identical on both remotes. Source assets were hash-verified before upload (zip SHA256 `44D6870B…`, MD5 `A618D8B1…`, wrapper SHA256 `906AA017…`). The download links in `packs/pwsh7/README.md` still point at GitHub; Forgejo is a mirror. The release body was also corrected on **both** remotes: it contained three literal `` `n `` sequences where newlines were intended (the original GitHub body had them), now real newlines — `823` → `820` bytes, still byte-identical between the two remotes.
- Corrected `handoff.md`: the claim that the Ubuntu desktop workstation "can push to both GitHub `origin` and Forgejo `forgejo`" was wrong — that machine cannot reach Forgejo, which is why its 2026-09-23 Token Monitor commits reached GitHub only (`origin/main` = `fdee7f1`) while Forgejo stalled at `a61758f`. The gap was closed from a host with Forgejo access, and the handoff now states that "three-way in sync" must be checked with `git ls-remote forgejo refs/heads/main` rather than assumed.
- Version stays `2.0.16` (docs-only; does not change the OpenCode validation version).

## 2.0.16-docs-3 — Ubuntu 26.04.1 + Wayland + AppImageLauncher route for Token Monitor

- Documented the app-menu/desktop **AppImageLauncher** route for Token Monitor, verified on **Ubuntu 26.04.1 LTS (Resolute Raccoon), x86_64, GNOME Wayland, glibc 2.43** with **AppImageLauncher 3.0.0-beta-2**: the AppImage stays in `~/Applications/`, is integrated ("Integrate and run"), and runs as the **real AppImage through FUSE**. `libfuse2t64` is a prerequisite — the runtime `dlopen`s `libfuse.so.2` and does not fall back on its own. Because `APPIMAGE` stays visible, the in-app updater is active: `settings.json` `appUpdate.lastCheckedAt` moved from `null` to `2026-09-23T15:18:28Z`, which a permanently extracted tree cannot do.
- Recorded AppImageLauncher specifics: it renames the integrated file to `<name>_<hash>.AppImage` and appends `--no-sandbox` to the generated `Exec=` (the FUSE image's `chrome-sandbox` cannot be setuid root); that `.desktop` is AppImageLauncher-managed and may be overwritten on re-integration, so the icon fix must be re-applied.
- Extended the gear-icon runbook (問題 3b) for **Wayland**: `wmctrl -lx` cannot see native Wayland windows (the class `token-monitor` is still the correct `StartupWMClass`), the **dock icon updates immediately** after restarting the app, but the **app-menu (grid) icon only refreshes after a re-login/reboot** because GNOME Shell caches it and Wayland cannot `Alt+F2` → `r`. Also recorded the `APPIMAGELAUNCHER_DISABLE=1` CLI smoke-test bypass (binfmt bypass prints a misleading `launching AppImage directly: /usr/bin/AppImageLauncher` line while still running the AppImage).
- Evidence: `sha512` match (`155094683`), FUSE mount `/tmp/.mount_Token-*/token-monitor`, native Wayland (`--ozone-platform=wayland`), bundled `@tokscale/cli-linux-x64-gnu` `clients` → OpenCode `messages: 131`, `collector-anchor.json` today `11,957,528` tokens / `$0.1244`, `session-usage-archive.sqlite` 41 rows.
- Updated `packs/token-monitor/README.md` (new 2b AppImageLauncher section, 2c icon note), `packs/token-monitor/compatibility.md` (Verification Status row, AppImageLauncher evidence section, Linux Installation Checks), `packs/linux-flatpak-deploy/README.md` (問題 3b-3 Wayland supplement), the main `README.md` (external-integration note, Ubuntu desktop table) and `handoff.md`. Version stays `2.0.16` (docs-only; does not change the OpenCode validation version).

## 2.0.16-docs-2 — AppImage 免 FUSE 啟動路徑修正（extract-and-run vs 純解壓樹）

- Corrected the FUSE-less AppImage guidance after the opencode session measured it on the same Ubuntu 24.04.5 desktop: the right escape hatch is the runtime's **`APPIMAGE_EXTRACT_AND_RUN=1`**, not a permanent `--appimage-extract` + `squashfs-root/AppRun` tree.
- Why it matters: `src/shared/appUpdater.js:27` `appUpdateInstallSupport()` requires `env.APPIMAGE` on Linux, and `src/electron/renderer/appUpdatePresentation.js:39` derives `disabled = !supported` / `checked = supported && preferenceEnabled`. A permanently extracted tree never sets `APPIMAGE`, so the settings-page **"download updates automatically" toggle is greyed out and cannot be enabled** (note: `自動下載需要使用 AppImage 版本。`) and the manual check fails (`App update check failed: Update metadata missing or invalid`, via `electron-updater`'s `AppImageUpdater.isUpdaterActive()`). `APPIMAGE_EXTRACT_AND_RUN=1` stays FUSE-free **and** keeps `APPIMAGE`, so the check succeeds (`Update for version 0.61.0 is not available …`) and the toggle becomes available; `settings.json` `appUpdate.lastCheckedAt` moved from `null` to a real timestamp. Same gate affects `startAtLogin` (`src/electron/linuxAutostart.js:15`).
- Updated `packs/linux-flatpak-deploy/README.md` (new 問題 4 section, corrected the dsh-vs-opencode AppImage row and conclusions, added a repeatable-command line and an experience bullet), its `compatibility.md` (verification rows + root-cause evidence), `packs/token-monitor/compatibility.md` (Linux Notes rewritten: prefer extract-and-run over a permanent extracted tree), the main `README.md` (external-integration note and the Ubuntu desktop table), and `handoff.md`. Version stays `2.0.16` (docs-only corrections).

## 2.0.16-docs — Linux flatpak/AppImage desktop deploy runbook added

- Added `linux-flatpak-deploy` tooling pack ([packs/linux-flatpak-deploy/](packs/linux-flatpak-deploy/README.md), [compatibility.md](packs/linux-flatpak-deploy/compatibility.md)): a deployment/troubleshooting runbook (not an installable OpenCode capability) capturing the full chain done on 2026-09-23 via dsh (DeepSeek Harness, local session) on Ubuntu 24.04.5 desktop (GNOME X11, Flatpak 1.14.6): flathub `no summary found` fix → Gear Lever install → AppImage/Gear Lever icon fixes. Version stays `2.0.16` (pure docs addition; does not change the OpenCode validation version).
- Root causes and fixes recorded: (1) flathub summary path is set by the remote base URL — flatpak 1.14 appends `summary.idx`, so `flathub.org/summary.idx` returns 404 while `dl.flathub.org/repo/summary.idx` returns 200; `.flatpakrepo` fixes the base to `/repo/` (note `--force-toggle` is **not** a valid `remote-add` flag, and `--if-not-exists` is a no-op when the remote already exists — delete first); (2) Gear Lever missing from the menu because `XDG_DATA_DIRS` lacked the flatpak exports dirs — added to `/etc/environment` then logout/relogin (PAM reads it at login; `Alt+F2:r` does not); (3) Token Monitor AppImage gear icon in two layers — grid icon from `.desktop` `Icon=` pointing to a non-existent path (fixed with an absolute path to a copy in `~/.local/share/icons`), and dock icon from `StartupWMClass=Token Monitor` not matching the actual window class `token-monitor` (found via `wmctrl -lx`, then aligned).
- Added a dsh vs opencode deployment comparison: dsh runs locally on-host with a sandbox that sets `no_new_privs=1` (blocks sudo and home flatpak-path writes, so privileged/home edits are done by the user in their own terminal); opencode ran remotely from another computer. Both reach a working desktop; they differ in topology and permission model. The opencode session's Ubuntu AppImage verification is already recorded in `packs/token-monitor/compatibility.md`; this runbook covers the parts it did not (Gear Lever install, `XDG_DATA_DIRS`, AppImage dock `StartupWMClass`).
- Updated README (pack count 15→16, Optional 9→10, Essential Core relationship tree + external-integration note), `manifest/packs.json` (new optional `tooling` pack), and `handoff.md` (directory structure, recent-changes item 8, new deployment-experience section).

## 2.0.16 - Token Monitor pin v0.61.0; Linux usage notes

- Moved the `token-monitor` pin from `v0.60.0` to `v0.61.0` after re-verifying on Ubuntu desktop (x64, X11, glibc): the AppImage `sha512` matches `latest-linux.yml`, it launches directly through FUSE, the widget window renders (`340x650`), and the bundled engine reports 651 OpenCode messages. Windows re-verification for `v0.61.0` is still pending (Windows evidence remains from `v0.60.0`). Updated `packs/token-monitor/README.md` and `compatibility.md`, the README pin table, and `handoff.md`.
- Bumped the version to `2.0.16`.
- Documented the Linux desktop behaviour of Token Monitor: the window is frameless, so resizing uses the GNOME `Alt+F8` shortcut (`Ctrl` + `+`/`-`/`0` zooms the UI), and `--ozone-platform=x11` forces XWayland on Wayland desktops. Added to the README external-packs note and the pack's Linux install section.

## 2.0.15 - pwsh7 is mandatory on Windows hosts; Token Monitor registered as an external-tool pack

- Turned `pwsh7` from an optional convenience into a **mandatory replacement** for the built-in Windows PowerShell 5.1: Windows 10 ships only 5.1 and must use the packaged pwsh7 (7.4.6); Windows 11 also ships only 5.1, so a missing `pwsh` **or** a version lower than the pack version (7.4.6) must likewise be replaced with the pack version. Added the requirement table, the forbidden invocation forms, and the `7.4.6 / utf-8` verification command to `packs/pwsh7/README.md`.
- Added `packs/pwsh7/templates/global-AGENTS.md`: a ready-to-copy global spec for `%USERPROFILE%\.config\opencode\AGENTS.md` that states the rule applies to every session and every repository on the host, that it wins over conflicting project-level `AGENTS.md` text, and that a 5.1-only module is the only exception (requires explicit user consent). Referenced from the pack README file table, the pack notes, and the README external-packs section.
- Documented the real-world failure that motivated the rule: Windows PowerShell 5.1 (zh-TW Big5) cannot parse a UTF-8-no-BOM script containing CJK (`ParserError: The string is missing the terminator`), while pwsh7 runs the same script cleanly.
- Updated the manifest `pwsh7` description to state the mandate (Windows 10/11, including "older than 7.4.6"), and bumped `VERSION` plus manifest version to `2.0.15`.
- Registered `token-monitor` as a new `external-tool` pack (`packs/token-monitor/`), pinning `Javis603/token-monitor@v0.60.0`. Token Monitor is a standalone Electron desktop widget that reads local usage files and never configures OpenCode, so unlike the removed `token-usage` pack it is unaffected by the OpenCode v1/v2 split. This is the first pack of kind `external-tool`, kept distinct from `tooling` (which describes a self-hosted artifact, as with `pwsh7`).
- Added `packs/token-monitor/README.md` with the complete Windows 10/11 deployment flow: prerequisites, download and integrity verification, portable and NSIS installation, every install path, post-install verification, uninstall, and the optional headless agent. Recorded the one hard prerequisite — the VC++ 2015-2022 x64 Redistributable — after measuring the CRT imports of every PE file in the install directory: Electron itself statically links the CRT, but the bundled `tokscale.exe` imports `VCRUNTIME140.dll`.
- Added `packs/token-monitor/compatibility.md` with the verification matrix and its raw evidence: artifact `sha512`/Authenticode checks, scan-engine reach (the bundled pinned fork reported 261 OpenCode messages where the system npm `tokscale@4.10.0` reported 0), reconciliation of the agent record against `opencode.db` (`session_v2` schema), the installer footprint (per-user, `S-1-15-2-2` ACL grant, HKCU uninstall key, no autostart entry), and scan latency (30.1 s cold / 0.2 s warm).
- Validated Token Monitor on **Ubuntu desktop (x64, X11, glibc)**: the AppImage `sha512` matches `latest-linux.yml`; the extracted `AppRun` launches the Electron widget (`xwininfo` window `340x650`); the bundled `@tokscale/cli-linux-x64-gnu` engine reports 615 OpenCode messages against `~/.local/share/opencode/opencode.db`; `collector-anchor.json` shows non-zero usage; WSL is reported as absent. Added a Linux prerequisites table, a Linux x64 install section, and Linux notes (no `libfuse2` needed with `--appimage-extract`; the `gnu` engine supports the full grouping while `musl` does not) to `packs/token-monitor/README.md` and `compatibility.md`, and updated the README external-packs note, the manifest `audience`, and `handoff.md`. Windows 10 IoT Enterprise LTSC 2021 (no WSL) and Ubuntu desktop are now both verified; macOS remains upstream-supported but unverified by the team.
- Updated the README pack tables (15 packs: Default 1 / Recommended 5 / Optional 9), the external-packs table and its notes, and the Essential Core relationship tree; appended the `token-monitor` entry to `manifest/packs.json`; refreshed `handoff.md` (status, structure, pins, pending Ubuntu verification).

## 2.0.14 - Skill discovery directories documented; version aligned with OpenCode 2.0.14

- Documented the actual OpenCode v2 skill discovery directories and marked both as valid: the native global `~/.config/opencode/skills/` and the compatibility global `~/.agents/skills/` (where `npx skills add -g -a opencode` actually installs) are both searched, and the same applies to the project `.opencode/skills/` and `.agents/skills/`. Updated the README install section and the `packs/ppt-master/decks/README.md` import note accordingly.
- Bumped the version to `2.0.14` (the OpenCode release this pack was reviewed against; the interim `2.0.13-dev` label was never released).

## 2.0.12 - OpenCode v2-only realignment and token-usage removal

- Adopted the Essential Core versioning scheme: the version now equals the OpenCode release this pack was validated against (2.0.12); a plain OpenCode release does not bump this pack by itself.
- Removed the `token-usage` pack and deleted `packs/token-usage/`: upstream TokenScope targets OpenCode v1 (its accuracy contracts were verified against OpenCode v1.17.18) and its install guide uses the legacy singular `command/` directory, so it does not fit the OpenCode v2.x.x windowed release. The historical `0.0.1` changelog entry is kept as-is.
- Fixed README command install paths from the legacy singular `command/` directories to `commands/` (all six occurrences), matching `docs/PACK-GUIDE.md` rule 8.
- Converted the three hybrid-workflow agent templates from the v1 `permission` map (`task`, `bash`) to the v2 `permissions` rule list with `action`/`resource`/`effect` (`subagent`, `shell`), per the v2 Permissions and Agents documentation.
- Rewrote the `playwright-mcp` and `codebase-memory-mcp` install guides to the v2 `mcp.servers` configuration shape; removed `enabled` fields (v2 connects automatically and uses `disabled` instead) and changed `/mcp` to `/mcps`.
- Corrected `codebase-memory-mcp` docs against the current upstream README: 162 languages, `trace_call_path` tool name, graph UI bundled by default (`CBM_VARIANT=ui` is obsolete upstream).
- Refreshed external pins: `ppt-master` `v6.4.0` → `v6.6.0`, `@playwright/mcp` `0.0.81` → `0.0.82`. `archify` (`v2.16.0`) and `codebase-memory-mcp` (`0.11.0`) were already current at review time.
- Kept `pwsh7` on PowerShell 7.4.6: the packaged zip, published hashes, and wrapper exe are bound to that release; upstream latest (7.6.6) is recorded in `packs/pwsh7/README.md` as a pending upgrade requiring asset re-packaging.
- Replaced the v1 tool name `bash` with `shell` in `packs/pwsh7/README.md` prose.
- Aligned all eight Skill `description` fields with `docs/PACK-GUIDE.md` rule 2: six descriptions only stated purpose and now also state an explicit trigger situation ("當使用者…時載入"); `test-failure-triage` and `lean-code-review` already complied and were left unchanged. The `github-integration` and `forgejo-integration` descriptions were then expanded to name the concrete remote operations (clone／fetch／pull／push, remote setup, repository creation) instead of the generic "operate the remote" wording.
- Removed the `hybrid-workflow` Pack and the `/other-working-flow` command: OpenCode v2 already ships a native multi-agent dispatch framework (primary/subagent agent types, the Task tool, description-based auto-invocation and `@` mentions, child sessions, `subagent` permission gating, and command-level `agent`/`subtask` dispatch), so the Pack duplicated built-in behavior and ran against `docs/PACK-GUIDE.md` rule 7. Deleted `skills/hybrid-workflow/`, `commands/other-working-flow.md`, and `packs/other/hybrid-workflow/`; removed the manifest entry and replaced the README section with native-delegation guidance plus a delegation-permission snippet that reproduces the old "confirm before delegating" behavior. The now-unused `Workflow Pack` section was also dropped from `docs/PACK-GUIDE.md`; historical changelog entries are kept.
- Added the `local-llm-dispatch-policy` Skill summarising the local-compute dispatch rules formerly covered by the removed `hybrid-workflow`/`other-working-flow`: one request one decision and linear dispatch, the Orchestrator + heavy-Builder split, the 3-strike hand-off, and the c1/c2 escalation (goal-scoped cloud fallback when the Orchestrator is local; direct takeover when it is cloud). It only states dispatch principles and relies on the native v2 subagent/`permissions` framework.
- Corrected the README native-delegation example from the v1 `permission` map (`task`) to the v2 `permissions` rule list (`subagent`) and renamed its example agent to `heavy-builder`.
- Reclassified `local-llm-dispatch-policy` (skill) and `pwsh7` (tooling) from `recommended` to `optional`: both depend on a specific local setup (configured local LLM providers; the packaged PowerShell 7.4.6 wrapper), so they are listed but not confirmed by default. README tier tables, the status line, and the Essential Core relationship tree were updated accordingly (14 packs: Default 1 / Recommended 5 / Optional 8).
- Expanded the `/grill-me` command with the upstream `grill-me` concepts that were previously missing: stop and verify by prototype when a question cannot be settled by talking (ungrillable), the user owns scope and is expected to push back, and the interview ends when nothing is left silently assumed rather than after a fixed number of questions. The no-file rule now also names plan/spec files. The adapted concepts are recorded in `UPSTREAM.md`.
- Updated `handoff.md` status (HEAD, three-way sync state) and bumped `VERSION` plus manifest version to 2.0.12.

## 0.2.6 - pwsh-utf8-wrapper quote-preserving fix

- Fixed a quote-preservation bug in `pwsh7/pwsh-utf8-wrapper.cs`: the old string-based rebuild dropped embedded double quotes, corrupting arguments passed to `pwsh` by `opencode` (e.g. `-Command "..."`).
- Rebuilt `pwsh-utf8-wrapper.exe` from the fixed source; release asset is now 5,120 bytes with SHA256 `906AA017CDE4F36DB2BC5D3C38C976E76035E0E40703DB30D81F4F5F7F9FB8F0`.
- Replaced the two deprecated 4,608-byte wrapper assets (`pwsh-utf8-wrapper.exe` and `pwsh-utf8-wrapper-v2.exe`) in the `pwsh7-v7.4.6` release with the single fixed prebuilt exe.
- Updated `packs/pwsh7/README.md` with the new asset hash and resolution note.
- Updated the README status marker and the Optional Pack summary to `v0.2.6`.
- Bumped manifest version to 0.2.6.

## 0.2.5 - archify external skill pack registration

- Registered the upstream `archify` external skill pack in `manifest/packs.json` with the `external-skill` kind and `optional` tier.
- Pointed documentation and compatibility to `packs/archify/README.md` and `packs/archify/compatibility.md`.
- Pinned `archify` to release `v2.16.0` from the official `tt-a1i/archify` source.
- Updated the README status marker and the Optional Pack summary to `v0.2.5`.
- Bumped manifest version to 0.2.5.

## 0.2.4 - pwsh7 pack registration and External release pin refresh

- Registered the self-hosted `pwsh7` pack in `manifest/packs.json` (Prebuilt `pwsh7/pwsh-utf8-wrapper.exe` + PowerShell 7.4.6 deployment guidance for Windows UTF-8 shells).
- Wired `pwsh7` Kind to `tooling` and pointed documentation to `packs/pwsh7/README.md`.
- Updated the `ppt-master` pin from `v4.5.0` to `v6.4.0`.
- Updated the `playwright-mcp` package pin from `@playwright/mcp@0.0.79` to `@playwright/mcp@0.0.81`.
- Pinned `codebase-memory-mcp` to `codebase-memory-mcp@0.11.0` and aligned the pack documentation.
- Updated the README status marker and the Optional Pack summary to `v0.2.4`.
- Bumped manifest version to 0.2.4.

## 0.2.3 - codebase-memory-mcp pack registration

- Registered the upstream `codebase-memory-mcp` external MCP pack via the `external-mcp` kind.
- Pointed documentation and compatibility to `packs/codebase-memory-mcp/README.md` and `compatibility.md`.
- Bumped manifest version to 0.2.3.

## 0.2.2 - FII 2026 ppt-master decks

- Bundled team-owned FII 2026 deck templates (`fii_2026_bright` and `fii_2026_dark`) under `packs/ppt-master/decks/`.
- Documented how to copy the decks into an installed PPT Master Skill and merge the deck index.
- Added deck index and deck README consistent with the PPT Master deck workspace contract.

## 0.2.1 - hybrid-workflow naming

- Renamed the Skill from `other-hybrid-workflow` to `hybrid-workflow`.
- Kept `other` as the manifest category and `recommended` as the installation tier.
- Updated the Skill path to `skills/hybrid-workflow` while retaining Pack documentation under `packs/other/hybrid-workflow`.

## 0.2.0 - Generic and team-specific hybrid backends

- Added generic `workflow_local_builder` for users whose local hardware is unknown.
- Documented `workflow_local_builder_aeon` as the team 28500 `DGX Spark/aeon` preset.
- Renamed `workflow_cheap_builder` to `workflow_cloud_cheap_builder`.
- Added setup guidance to ask users to select an existing local or cloud provider/model.
- Added `/grill-me` as an OpenCode-native Markdown Custom Command using the Plan Agent.
- Added `test-failure-triage` for Python, UART／TTY, PCAP, environment, timing, and DUT failure analysis.
- Refocused `swqa-automation` on Python, raw Console evidence, packet capture, and traceable Verdicts without making Web UI the default.
- Preserved large raw artifacts while limiting conversation context to relevant ranges, filters, frames, and error sections.
- Separated failure Root Cause investigation from `lean-code-review` diff simplification.
- Adapted selected concepts from `mattpocock/skills` and `obra/superpowers` without installing their upstream Skills or plugins.
- Explicitly excluded OpenSpec-tw, SpecTest, and the full Superpowers methodology from repository dependencies.

## 0.1.0 - hybrid-workflow baseline

- Added the `hybrid-workflow` workflow in the `other` category.
- Added optional `workflow_local_builder`, `workflow_local_builder_aeon`, and `workflow_cloud_cheap_builder` backend guidance.
- Preserved OpenCode native Plan and Build routing unless the user confirms delegation.
- Standardized namespaced workflow Agent IDs to avoid menu confusion with built-in agents.
- Defined single-task, single-dispatch, linear Builder execution.

## 0.0.1 - Versioned baseline

- Added the first versioned Extension Packs baseline.
- Added `manifest/packs.json` with Default, Recommended, and Optional tiers.
- Promoted `file-toolkit` and `browser-automation` to Recommended packs with audience metadata.
- Added Optional PPT Master and Playwright MCP integrations with official-source installation and compatibility guidance.
- Added the Optional Token Usage / Observability pack for upstream TokenScope installation guidance.
- Documented that external plugins are installed from their original repositories or npm packages and are not vendored here.

## 0.1.1 - OpenCode lean review baseline

- Added `lean-code-review` as an OpenCode-native, on-demand Skill.
- Adapted small-team coding principles from `andrej-karpathy-skills` and selected Ponytail review concepts.
- Explicitly excluded Ponytail plugin runtime, hooks, mode state, benchmarks, and cross-agent adapters.
- Documented that the review does not replace correctness, security, or SWQA test validation.

## 0.1.0 - Initial planning baseline

- Split optional capabilities from OpenCode Essential Core.
- Added initial SWQA, Forgejo, GitHub, file toolkit, and browser automation packs.
- Excluded cloud-specific packs until a real use case is confirmed.