# OpenCode Extension Packs

> 狀態：**`v2.6.7`**（以 OpenCode 2.6.7 驗證），**僅支援 OpenCode v2.x.x**（v1 相容已移除）。共 **16 個 Pack**：Default 1、Recommended 5、Optional 10。
>
> 本頁面於 2026-12-26 依目前機制重寫；前一版首頁已退役保存於 [`docs/_archive/README-2026-12-26.md`](docs/_archive/README-2026-12-26.md)。

本 Repository 提供依角色、工具與專案需求**選擇安裝**的 OpenCode v2 擴充能力，與 `opencode-essential-core` 分離，避免新安裝 OpenCode 時一次加入大量不需要的雲端服務、MCP 或特定測試工具。

- 原生能力以 OpenCode v2 `SKILL.md` 與 Markdown Custom Commands 為主，不依賴 Claude Code／Codex Plugin、跨 Agent Hook 或模式狀態管理。
- 外部整合（external skill／MCP／tool）不 fork、不 vendored，只記錄官方來源、固定版本、安裝指引與相容性驗證文件。
- 所有可安裝項目的清單、tier、來源與 pin 以 [`manifest/packs.json`](manifest/packs.json) 為準。

## 目前機制狀態

| 機制 | 現況 |
|---|---|
| 版本規則 | repo 版號＝該次檢討時基於驗證的 OpenCode 版本（目前 `2.6.7`）；文件／pin 更新不升 OpenCode 版號時維持目前版號並以 CHANGELOG `2.6.7-docs-N`（2.3.2 週期為 `2.3.2-docs-N`）記錄 |
| 原生能力 | 8 個 `skills/` Skill、1 個 `commands/grill-me.md` Command |
| 分層 | `default`（直接安裝）／`recommended`（列出並確認）／`optional`（列出但不預選）；Extension Packs 不自行建立背景排程，也不在未確認時安裝 Optional |
| 原生委派 | 使用 OpenCode v2 內建多 Agent 分派（`primary`／`subagent`、`permissions` 的 `subagent` 規則）；已移除重複的 `hybrid-workflow` Pack 與 `/other-working-flow` |
| 安裝模式 | 一般 Pack 由使用者選擇安裝；`token-monitor` 標記**完全手動安裝**（`manual`）、`pwsh7` 標記**半手動安裝**（`semi-manual`） |
| 外部整合 pin | `ppt-master@v8.2.0`、`archify@v3.4.0`、`@playwright/mcp@0.0.88`、`codebase-memory-mcp@0.13.0`、`v0.114.0` Token Monitor、官方 PowerShell `v7.6.11` LTS（pwsh7） |
| 更新檢查 | Essential Core 的 `/teamwork-update-check` 讀取本 repo manifest／版本比對本機狀態，列出差異與相容性摘要，經使用者確認才升級；不會自動改寫 `opencode.jsonc` |
| 版本控制現況 | 本機、GitHub `origin/main`、Forgejo `forgejo/main` 同步；詳細狀態、證據與待辦見 [`handoff.md`](handoff.md) |

## 目錄結構

```text
manifest/packs.json      套件清單：version、schemaVersion、tier、kind、sourcePath、sourceRepo、release/package、installMode、audience、文件路徑
skills/                  原生 Skill（8）
commands/                原生 Markdown Custom Command（1：grill-me.md）
packs/                   外部整合、tooling 與部署 runbook 的文件／相容性資料（不 vendored 第三方原始碼）
docs/PACK-GUIDE.md       新增 Skill／Command 的撰寫最低要求
docs/_archive/           已退役文件（目前：README-2026-12-26.md 舊首頁）
UPSTREAM.md              上游來源與刪減原則
VERSION / CHANGELOG.md / handoff.md
```

## Pack 清單

### Default（1）

| Pack | 類型 | 用途 |
|---|---|---|
| `/grill-me` | command | 使用 Plan Agent 一次一題釐清需求、術語、範圍、Acceptance Criteria 與驗證證據，確認共同理解前不實作 |

### Recommended（5）

| Pack | 類型 | 用途 |
|---|---|---|
| `swqa-automation` | skill | Python、UART/TTY、PCAP、API、CLI、Device 等 SWQA 自動化結構與規則 |
| `test-failure-triage` | skill | 分層分析 Python、UART、封包、環境、Timing 與 DUT 造成的測試失敗 |
| `file-toolkit` | skill | 文件、影音與 Python 工具能力檢查 |
| `browser-automation` | skill | 瀏覽器自動化的安全起始規則（與 Playwright MCP 配對） |
| `lean-code-review` | skill | 審查目前 Git diff 的過度設計與不必要複雜度 |

### Optional（10）

| Pack | 類型 | 用途 |
|---|---|---|
| `forgejo-integration` | skill | 本地 Git + Forgejo + 可選 Forgejo MCP |
| `github-integration` | skill | 本地 Git + GitHub CLI/API 基本協作 |
| `local-llm-dispatch-policy` | skill | 本地算力調用與升級原則（Orchestrator ＋ heavy-Builder、線性 dispatch、3-strike、雲端接手） |
| PPT Master | external-skill | 簡報生成工作流（含團隊 FII 2026 三語系 Deck 版模與 page-total 工具） |
| Archify | external-skill | 架構／流程／時序／資料流／狀態／ERD／Class／Tree／Timeline／Waterfall 圖生成，以及一頁式 explainer |
| Playwright MCP | external-mcp | 瀏覽器自動化 MCP |
| Codebase Memory MCP | external-mcp | 程式碼記憶與檢索 MCP |
| `pwsh7` | tooling（半手動安裝） | 官方 PowerShell 7.6.11 LTS（使用者手動下載安裝上游 win-x64 MSI；Windows 主機**強制**替代內建 5.1；安裝完成後由 OpenCode 接手 UTF-8 wrapper 與路徑串接；DSH（DeepSeek Harness）主機並行次要佈署見 [`packs/pwsh7/DSH.md`](packs/pwsh7/DSH.md)） |
| `linux-flatpak-deploy` | tooling | Ubuntu desktop 的 flatpak／AppImage 部署與除錯 runbook（文件型，非 OpenCode 可安裝能力） |
| Token Monitor | external-tool（完全手動安裝） | 桌面 widget（Windows／Linux）：追蹤 OpenCode 等 38+ AI coding tool 的 token／成本／額度（不變更 OpenCode 設定；使用者全程手動下載、安裝與更新） |

## 外部整合（External Packs）

外部整合只記錄來源、固定版本與安裝／驗證指導；不 fork、不 vendored。升級前依各 Pack 的 Update Policy 與 `compatibility.md` 重新驗證。

| Pack | 類型 | 來源 | Pin | 文件 |
|---|---|---|---|---|
| PPT Master | external-skill | [hugohe3/ppt-master](https://github.com/hugohe3/ppt-master) | `v8.2.0` | [packs/ppt-master/](packs/ppt-master/README.md) |
| Archify | external-skill | [tt-a1i/archify](https://github.com/tt-a1i/archify) | `v3.4.0` | [packs/archify/](packs/archify/README.md) |
| Playwright MCP | external-mcp | [microsoft/playwright-mcp](https://github.com/microsoft/playwright-mcp) | `@playwright/mcp@0.0.88` | [packs/playwright-mcp/](packs/playwright-mcp/README.md) |
| Codebase Memory MCP | external-mcp | [DeusData/codebase-memory-mcp](https://github.com/DeusData/codebase-memory-mcp) | `codebase-memory-mcp@0.13.0` | [packs/codebase-memory-mcp/](packs/codebase-memory-mcp/README.md) |
| pwsh7 | tooling（半手動安裝；官方 MSI + wrapper） | [PowerShell/PowerShell](https://github.com/PowerShell/PowerShell/releases) | `v7.6.11`（LTS，win-x64 MSI） | [packs/pwsh7/](packs/pwsh7/README.md) |
| Token Monitor | external-tool（完全手動安裝） | [Javis603/token-monitor](https://github.com/Javis603/token-monitor) | `v0.114.0` | [packs/token-monitor/](packs/token-monitor/README.md) |

### 安裝模式

| Pack | `manifest` 標記 | 責任分工 |
|---|---|---|
| `token-monitor` | **完全手動安裝**（`installMode: "manual"`） | 使用者自行從官方 GitHub Releases 下載、驗證、安裝與更新；OpenCode／本 repo 不代為下載、執行安裝或寫入 `opencode.jsonc`，只提供文件與驗證清單 |
| `pwsh7` | **半手動安裝**（`installMode: "semi-manual"`） | OpenCode 提供官方 GitHub Releases 連結與安裝說明 → **使用者手動下載並安裝**最新 PowerShell（目前建議 `PowerShell-7.6.11-win-x64.msi` LTS）→ OpenCode 接手後續 UTF-8 wrapper 下載／編譯、PATH 與 `opencode.jsonc` `shell` 路徑串接、驗證部署 |

### 注意事項

- **MCP 設定**：Playwright MCP／Codebase Memory MCP 以 OpenCode v2 `mcp.servers` 格式設定；安裝或改版後重新啟動 OpenCode，再以 `/mcps` 驗證工具清單（Playwright 0.0.88 實測 25 tools；Codebase Memory 0.13.0 實測 17 tools、Windows `initialize` 冷啟動約 7.7 秒，故保留 `"timeout": 30000`）。
- **`browser-automation` 與 Playwright MCP 配對**：MCP 提供瀏覽器能力，Skill 提供安全規則（登入、提交、刪除、發布前必須確認）。
- **`pwsh7`（半手動）**：Windows 10/11 內建只有 Windows PowerShell 5.1，必須替換為官方 PowerShell 7.6.11 LTS：使用者從 [官方 releases](https://github.com/PowerShell/PowerShell/releases) 手動下載安裝 `PowerShell-7.6.11-win-x64.msi`（GitHub `latest` 目前是無 MSI 的 `7.7.1`，不要下載它）；安裝完成後由 OpenCode 接手 wrapper 與路徑串接。本 repo **不託管 PowerShell 安裝檔**（舊打包 release 與 tag 已刪除），只保留小型 UTF-8 wrapper（[`pwsh7-wrapper-v1`](https://github.com/sawaichi9527/opencode-extension-packs/releases/tag/pwsh7-wrapper-v1)；7.6.11 在 Big5 主控台以 `-NoProfile` 啟動預設仍非 UTF-8，故仍需 wrapper）。**例外**：僅當 PowerShell 7 無法執行、只能用原生 5.1 時，先說明原因與影響並取得使用者同意後才可例外調用原生 5.1。全域規則模板見 [`packs/pwsh7/templates/global-AGENTS.md`](packs/pwsh7/templates/global-AGENTS.md)（可複製到 `%USERPROFILE%\.config\opencode\AGENTS.md`，對所有 session 與專案生效）。
- **`token-monitor`（完全手動）**：第三方桌面應用程式，與 OpenCode 沒有整合介面（只讀取本機用量資料檔），不受 OpenCode v1／v2 差異影響。目前 pin `v0.114.0`（主機手動驗證：registry `DisplayVersion 0.114.0`、exe `FileVersion`/`ProductVersion` `0.114.0`、程式運行中）。Windows／Ubuntu desktop 部署、AppImageLauncher、Wayland 圖示與限制見 [packs/token-monitor/README.md](packs/token-monitor/README.md) 與 [compatibility.md](packs/token-monitor/compatibility.md)。
- **`linux-flatpak-deploy`**：部署／除錯 runbook（非可透過 OpenCode 安裝的能力 Pack），收錄 flathub summary 修復、Gear Lever、AppImage 圖示校正、Wayland 補充與 dsh vs opencode 佈署對照，見 [packs/linux-flatpak-deploy/README.md](packs/linux-flatpak-deploy/README.md)。
- **FII 2026 版模**：`ppt-master` Pack 隨附團隊三語系 Deck 版模（`fii_2026_zh_tw`／`zh_cn`／`en`），共用視覺與四頁原型（封面、目錄、內容、結尾，主色 `#173367`）；舊 `fii_2026_bright`／`fii_2026_dark` 已退役至 [`packs/ppt-master/decks/_Archive/`](packs/ppt-master/decks/_Archive/)。總頁數 `/N` 由 page-total export patch／`sync_page_totals.py`／`FII_PageTotals.ppam` 維護；匯入與 page-total 說明見 [packs/ppt-master/decks/README.md](packs/ppt-master/decks/README.md) 與 [packs/ppt-master/patches/page-total-export.md](packs/ppt-master/patches/page-total-export.md)。
- **已移除／已退役**：`token-usage`（只適用 OpenCode v1）、`hybrid-workflow` 與 `/other-working-flow`（v2 原生已涵蓋）、FII `bright`／`dark` 版模、`pwsh7` 自託管 PowerShell 下載資產；歷史記錄保留於 [`CHANGELOG.md`](CHANGELOG.md) 與 [`handoff.md`](handoff.md)。

## 安裝

### 安裝 Skill

OpenCode v2 以 `npx skills add` 安裝原生 Skill；建議直接指定子目錄，避免 Repository 根目錄影響 Skill 搜尋：

```powershell
$env:DISABLE_TELEMETRY = "1"
npx skills add `
  https://github.com/sawaichi9527/opencode-extension-packs/tree/main/skills/swqa-automation `
  -g -a opencode --copy -y
```

也可手動複製到全域或專案目錄。OpenCode v2 會自動搜尋（專案目錄由目前工作目錄往上逐層搜尋到檔案系統根）：

```text
~/.config/opencode/skills/       # 全域（原生）
~/.agents/skills/                # 全域（相容；npx skills add -g 的實際落點）
~/.claude/skills/                # 全域（相容；可由 OPENCODE_DISABLE_CLAUDE_CODE=1 停用）
<project>/.opencode/skills/      # 專案（原生；由遠到近逐層）
<project>/.agents/skills/        # 專案（相容）
<project>/.claude/skills/        # 專案（相容）
```

`npx skills add -g -a opencode` 實際安裝到 **`~/.agents/skills/`**，與手動複製到 **`~/.config/opencode/skills/`** 都會被載入。Skill 也可是平面 `<source>/<name>.md`，或以 `opencode.jsonc` 的 `skills` 陣列加入相對路徑／`~/`／絕對路徑／HTTP catalog。優先序（低→高）：內建 → `.claude/skills` → `.agents/skills` → `~/.config/opencode/skills/` → 專案 `.opencode/skills/` → 設定 `skills` 陣列；同名 Skill ID（由路徑推導）以後註冊者為準，請避免兩處同名。外部 Skill（PPT Master、Archify）依各自 Pack 文件安裝（`npx skills add <upstream>` 或官方 release archive），並保留 `templates/local/` 等個人層。

### 安裝 Command（`/grill-me`）

Command 不使用 `npx skills add`，直接複製 `commands/grill-me.md`：

```powershell
# 全域：~/.config/opencode/commands/
New-Item -ItemType Directory -Force "$HOME\.config\opencode\commands" | Out-Null
Copy-Item ".\commands\grill-me.md" "$HOME\.config\opencode\commands\grill-me.md" -Force

# 單一專案：<project>/.opencode/commands/
New-Item -ItemType Directory -Force "<project>\.opencode\commands" | Out-Null
Copy-Item ".\commands\grill-me.md" "<project>\.opencode\commands\grill-me.md" -Force
```

```bash
# WSL / Ubuntu / macOS（全域）
mkdir -p ~/.config/opencode/commands
cp ./commands/grill-me.md ~/.config/opencode/commands/grill-me.md

# WSL / Ubuntu / macOS（單一專案）
mkdir -p <project>/.opencode/commands
cp ./commands/grill-me.md <project>/.opencode/commands/grill-me.md
```

重新啟動 OpenCode 後執行 `/grill-me <想釐清的功能或計畫>`。`/grill-me` 固定使用 Plan Agent，只做訪談與共同理解摘要，不建立程式碼、`CONTEXT.md`、ADR、plan 檔或其他規格框架；遇到無法靠討論回答的問題會停止追問並建議先做最小原型或實驗確認。

### 安裝外部整合

依各 Pack 的 `packs/<id>/README.md` 安裝；MCP 安裝後以 `/mcps` 驗證。`token-monitor` 為完全手動安裝、`pwsh7` 為半手動安裝，流程見上方「安裝模式」與各自 Pack 文件；外部 Skill 的更新前驗證需求見其 compatibility 文件。

### Ubuntu desktop（實測注意事項）

Linux 桌面（x64、X11／Wayland、glibc）安裝外部 Pack 時的實測摘要；**受限主機的權限模型會改變可用安裝路徑**，先確認再操作。完整 runbook 見 [`packs/linux-flatpak-deploy/README.md`](packs/linux-flatpak-deploy/README.md)。

| 情境 | 症狀 | 處理 |
|---|---|---|
| 未安裝 `libfuse2`／`sudo` 不可用 | AppImage 無法直接執行；`NoNewPrivs: 1` 使 `sudo` 與 setuid helper（`fusermount`）失效 | 使用 runtime 內建的 **`APPIMAGE_EXTRACT_AND_RUN=1`**（免 FUSE 且保留 `APPIMAGE`，內建更新與「自動下載更新」開關可用）；Ubuntu 24.04+ 套件名為 `libfuse2t64`。**不要**用會停用更新器的純解壓樹 `--appimage-extract` |
| 一般桌面主機（有 `sudo`、FUSE 可用） | 想整合到桌面選單／dock | 安裝 `libfuse2t64` 後走 **AppImageLauncher**（AppImage 置於 `~/Applications/`，選「Integrate and run」）；`Exec=` 會加 `--no-sandbox`，改名為 `<name>_<hash>.AppImage` |
| App menu／dock 仍顯示齒輪圖示 | `.desktop` 的 `Icon=` 相對名稱不解析；`StartupWMClass` 與實際視窗 class 不符 | `Icon=` 改絕對路徑（`~/.local/share/icons/...`）；`StartupWMClass=token-monitor`；Wayland 下 dock 立即生效，app-menu 圖示需重新登入／重開機 |
| GTK4 應用擷取畫面全黑 | X11 擷取不到 GL surface | 以 `GSK_RENDERER=cairo`（必要時加 `LIBGL_ALWAYS_SOFTWARE=1`）強制軟體渲染；Electron 應用不受影響 |

受限主機判斷：`grep NoNewPrivs /proc/self/status`（`NoNewPrivs: 1` → `sudo`／setuid 提權失效）、`unshare -U true`、`ldconfig -p | grep libfuse.so.2`。Token Monitor 的 Linux 細節見 [packs/token-monitor/compatibility.md](packs/token-monitor/compatibility.md#linux-notes)。

### 更新檢查

已安裝的使用者執行 Essential Core 的 `/teamwork-update-check`，以本 repo `main` 分支 manifest raw 網址作為比對來源，與本機 `~/.config/opencode/teamwork-install-state.json` 的固定版本比較。若有更新，會列出「目前版本 → 最新版本」與相容性摘要，經使用者確認才升級；不會在未確認時自動改寫 `opencode.jsonc` 或安裝套件。Extension Packs 不自行建立背景排程，也不會在未確認時安裝 Optional Pack。

## 運作與維護

### 版號與更新流程

- `manifest/packs.json` 包含 repository 版本、schema 版本、Default Pack 清單，以及各 Pack 的 `id`、`tier`、`kind`、`sourcePath`、`audience`、`sourceRepo`、`release`／`package`、`installMode` 與文件路徑。
- 新增或修改 Pack 時，同步更新 `manifest/packs.json`、相關 README／compatibility、`CHANGELOG.md`、`handoff.md`；`VERSION` 僅在對齊新的 OpenCode 驗證版本時變更（目前 `2.6.7`）。
- 外部整合升級前先讀上游 release notes，變更 pin 後重新執行該 Pack 的驗證清單，並把證據記入 `CHANGELOG.md`／`handoff.md`。

### 原生多 Agent 委派

OpenCode v2 已內建多 Agent 分派：`primary`／`subagent` agent（`.opencode/agents/*.md` 或 `~/.config/opencode/agents/`），由 primary 依 `description` 自動呼叫或由使用者 `@` 指名，並以 `permissions` 清單的 `subagent` 規則控制（v1 的 `permission` map 與 `task` action 已移除）。Command 也可以 `agent`／`subagent` 觸發（`subtask` 僅為 legacy alias）。若想保留「委派前確認」行為，可設定：

```jsonc
{
  "$schema": "https://opencode.ai/config.json",
  "permissions": [
    { "action": "subagent", "resource": "*", "effect": "allow" },
    { "action": "subagent", "resource": "heavy-builder", "effect": "ask" }
  ]
}
```

規則依序套用、後者覆蓋前者；`ask` 改 `deny` 即可停用自動委派（仍可由使用者 `@` 指名）。

### 與 Essential Core 的關係

```text
Essential Core
├── 環境檢查
├── OpenCode Project Init
├── AGENTS.md 共用規則
├── Session Start / Close
├── Fresh Validation Evidence
├── Git Basic
└── 手動 /teamwork-update-check 更新檢查

Extension Packs（本 repo）
├── Default: grill-me
├── Recommended: Lean Review / SWQA / Failure Triage / File Toolkit / Browser Automation
├── Optional: Forgejo / GitHub / Local LLM Dispatch / pwsh7
├── Optional: PPT Master（含 FII 2026 decks） / Archify / Playwright MCP / Codebase Memory MCP
└── Optional: linux-flatpak-deploy / Token Monitor
```

## 相關文件

- [`handoff.md`](handoff.md) — 目前狀態、驗證證據、pin 與待辦（接手 session 優先閱讀）
- [`CHANGELOG.md`](CHANGELOG.md) — 版本與 docs-N 變更記錄
- [`docs/PACK-GUIDE.md`](docs/PACK-GUIDE.md) — 新增 Skill／Command 的撰寫最低要求
- [`UPSTREAM.md`](UPSTREAM.md) — 上游來源與刪減原則
- [`docs/_archive/README-2026-12-26.md`](docs/_archive/README-2026-12-26.md) — 退役的舊版首頁

## 授權與來源

本專案依 MIT License 發布；各外部整合依其上游授權（PPT Master、Archify、Token Monitor 為 MIT；Playwright MCP 為 Apache-2.0；Playwright MCP 與 Codebase Memory MCP 依其上游文件）。上游來源與刪減原則見 [`UPSTREAM.md`](UPSTREAM.md)。
