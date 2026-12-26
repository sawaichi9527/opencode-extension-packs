# OpenCode Extension Packs

提供依角色、工具與專案需求**選擇安裝**的 OpenCode 擴充能力。本 Repository 與 `opencode-essential-core` 分離，避免新安裝 OpenCode 時一次加入大量不需要的雲端服務、MCP 或特定測試工具。

內容以 OpenCode v2 原生 `SKILL.md` 與 Markdown Custom Commands 為主，不要求 Claude Code／Codex Plugin、跨 Agent Hook 或模式狀態管理。外部外掛只記錄來源、固定版本與安裝指導，不 fork、不 vendored 進本 Repository。

> 狀態：`v2.3.2`（基於 OpenCode 2.3.2 驗證），**僅支援 OpenCode v2.x.x**（v1 相容已移除）。共 16 個 Pack：Default 1、Recommended 5、Optional 10。

## 目錄結構

```text
manifest/packs.json     套件清單：version、schemaVersion、tier、kind、sourcePath、audience、外部 pin
skills/                 原生 Skill（8）
commands/               Markdown Custom Command（1）
packs/                  外部整合與工具的文件（不改第三方原始碼）
docs/PACK-GUIDE.md      新增 Pack 的撰寫最低要求
UPSTREAM.md             上游來源與刪減原則
VERSION / CHANGELOG.md / handoff.md
```

## 分層安裝

Extension Packs 不採全部默認安裝，套件由 `manifest/packs.json` 分成三層：

| Tier | 行為 | 定位 |
|---|---|---|
| `default` | 可由團隊安裝流程直接安裝 | 所有成員通常都需要的低依賴能力 |
| `recommended` | 列出並由使用者確認 | 常見但依角色或工作流程而異 |
| `optional` | 列出但不預選 | 外部 plugin、額外依賴、雲端服務或特殊用途 |

使用者可執行 Core 提供的 `/teamwork-update-check`（詳見[更新檢查](#更新檢查)），讀取本 Repository 的 manifest 與版本，查看新增或變更後再選擇要套用的 Packs。Extension Packs 不會自行建立背景排程，也不會在未確認時安裝 Optional Pack。

## Pack 清單

### Default

| Pack | 類型 | 用途 |
|---|---|---|
| `/grill-me` | command | 使用 Plan Agent 一次一題釐清需求、術語、範圍、Acceptance Criteria 與驗證證據，確認共同理解前不實作 |

### Recommended

| Pack | 類型 | 用途 |
|---|---|---|
| `swqa-automation` | skill | Python、UART/TTY、PCAP、API、CLI、Device 等 SWQA 自動化結構與規則 |
| `test-failure-triage` | skill | 分層分析 Python、UART、封包、環境、Timing 與 DUT 造成的測試失敗 |
| `file-toolkit` | skill | 文件、影音與 Python 工具能力檢查 |
| `browser-automation` | skill | 瀏覽器自動化的安全起始規則 |
| `lean-code-review` | skill | 審查目前 Git diff 的過度設計與不必要複雜度 |

### Optional

| Pack | 類型 | 用途 |
|---|---|---|
| `forgejo-integration` | skill | 本地 Git + Forgejo + 可選 Forgejo MCP |
| `github-integration` | skill | 本地 Git + GitHub CLI/API 基本協作 |
| `local-llm-dispatch-policy` | skill | 本地算力調用與升級原則（Orchestrator ＋ heavy-Builder、線性 dispatch、3-strike、雲端接手） |
| PPT Master | external-skill | 簡報生成（含 FII 2026 deck 版模） |
| Archify | external-skill | 架構／流程／時序／資料流／狀態／ERD／Class／Tree／Timeline／Waterfall 圖生成，以及一頁式 explainer（3.x） |
| Playwright MCP | external-mcp | 瀏覽器自動化 MCP |
| Codebase Memory MCP | external-mcp | 程式碼記憶與檢索 MCP |
| `pwsh7` | tooling（半手動安裝） | 官方 PowerShell 7.6.11 LTS（使用者手動下載安裝上游 win-x64 MSI；Windows 主機**強制**替代內建 5.1；安裝後由 OpenCode 接手 UTF-8 wrapper 與路徑串接） |
| `linux-flatpak-deploy` | tooling | Ubuntu desktop flatpak/AppImage 部署 runbook：flathub summary 修復、Gear Lever 安裝、選單/dock 圖示修正（XDG_DATA_DIRS／絕對路徑 Icon=／StartupWMClass）、AppImageLauncher（FUSE）＋Wayland 補充 |
| Token Monitor | external-tool（完全手動安裝） | 桌面 widget（Windows／Linux）：追蹤 OpenCode 等 38+ AI coding tool 的 token／成本／額度（不變更 OpenCode 設定；全程由使用者手動下載、安裝與更新） |

各 Pack 的固定版本與來源見下節；完整清單與版本以 `manifest/packs.json` 為準。

## 外部整合（External Packs）

外部外掛不 fork、不 vendored，只記錄來源、固定版本與安裝指導；安裝前依各 Pack 的 compatibility 文件驗證：

| Pack | 類型 | 來源 | Pin | 文件 |
|---|---|---|---|---|
| PPT Master | external-skill | [hugohe3/ppt-master](https://github.com/hugohe3/ppt-master) | `v8.2.0` | [packs/ppt-master/](packs/ppt-master/README.md) |
| Archify | external-skill | [tt-a1i/archify](https://github.com/tt-a1i/archify) | `v3.4.0` | [packs/archify/](packs/archify/README.md) |
| Playwright MCP | external-mcp | [microsoft/playwright-mcp](https://github.com/microsoft/playwright-mcp) | `@playwright/mcp@0.0.88` | [packs/playwright-mcp/](packs/playwright-mcp/README.md) |
| Codebase Memory MCP | external-mcp | [DeusData/codebase-memory-mcp](https://github.com/DeusData/codebase-memory-mcp) | `codebase-memory-mcp@0.13.0` | [packs/codebase-memory-mcp/](packs/codebase-memory-mcp/README.md) |
| pwsh7 | tooling（半手動安裝；官方 MSI + wrapper） | [PowerShell/PowerShell](https://github.com/PowerShell/PowerShell/releases) | `v7.6.11`（LTS，win-x64 MSI） | [packs/pwsh7/](packs/pwsh7/README.md) |
| Token Monitor | external-tool（完全手動安裝） | [Javis603/token-monitor](https://github.com/Javis603/token-monitor) | `v0.114.0` | [packs/token-monitor/](packs/token-monitor/README.md) |

**安裝模式標記（依 pack 性質區分）**

| Pack | 模式 | 責任分工 |
|---|---|---|
| `token-monitor` | **完全手動安裝**（`manifest`：`installMode: manual`） | 使用者自行從官方 GitHub Releases 下載、驗證、安裝與更新；OpenCode／本 repo 不代為下載、執行安裝或寫入設定，只提供文件與驗證清單 |
| `pwsh7` | **半手動安裝**（`manifest`：`installMode: semi-manual`） | OpenCode 提供官方 GitHub Releases 連結與安裝說明；**使用者手動下載並安裝**最新 PowerShell 版本（目前建議 `PowerShell-7.6.11-win-x64.msi` LTS）後，**OpenCode 再接手**後續 UTF-8 wrapper 下載／編譯、PATH 與 `opencode.jsonc` `shell` 路徑串接、驗證部署流程 |

- 兩個 external-mcp 依 v2 `mcp.servers` 格式設定，安裝後以 `/mcps` 驗證（詳見各 Pack 文件）。
- `browser-automation` Skill 與 Playwright MCP 是配對組合：MCP 提供瀏覽器能力，Skill 提供安全規則（登入、提交、刪除、發布前必須確認）。
- `pwsh7` 是**半手動安裝**且在 Windows 主機上是**強制替代**而非可選便利：Windows 10/11 內建只有 PowerShell 5.1，OpenCode 提供[官方 PowerShell releases](https://github.com/PowerShell/PowerShell/releases) 連結，由**使用者手動下載並安裝** `PowerShell-7.6.11-win-x64.msi`（LTS，支援至 2028-11-14；若 `pwsh` 不存在或版本低於 7.6.11 也必須安裝/升級，GitHub `latest` 目前指向無 MSI 的 `7.7.1`，不要下載它）；使用者安裝完成後，OpenCode 再接手後續 UTF-8 wrapper 下載／編譯、PATH 與 `opencode.jsonc` `shell` 路徑串接與驗證。本 repo **不再託管 PowerShell 安裝檔**（舊打包 release 已刪除），只保留小型 UTF-8 wrapper（release `pwsh7-wrapper-v1`；7.6.11 在 Big5 主控台 `-NoProfile` 預設仍非 UTF-8，故仍需 wrapper）。**例外**：僅當 PowerShell 7 無法執行、只能用原生 5.1 時，先說明原因與影響並取得使用者同意後才可例外調用原生 5.1。全域規則模板見 [`packs/pwsh7/templates/global-AGENTS.md`](packs/pwsh7/templates/global-AGENTS.md)（複製到 `%USERPROFILE%\.config\opencode\AGENTS.md`，對所有 session 與專案生效）。
- `token-monitor` 是 `external-tool`：第三方桌面應用程式，與 OpenCode 之間**沒有整合介面**（只讀取本機用量資料檔），因此不像已移除的 `token-usage` pack 受 OpenCode v1／v2 差異影響。Windows 10/11 與 Ubuntu desktop 的完整部署流程、安裝路徑與前置條件見 [packs/token-monitor/README.md](packs/token-monitor/README.md)；Ubuntu desktop（x64, X11, glibc）曾於 `v0.61.0` 驗證，Windows 10 LTSC 亦曾於 2026-09-23 透過 App 內建 updater 更新至 `v0.61.0`。目前 pin 為 **`v0.114.0`**（2026-12-25 上游發布），由維護者手動預先升級，2026-12-26 於 Windows 主機確認（registry `DisplayVersion 0.114.0`、`Token Monitor.exe` `FileVersion`/`ProductVersion` `0.114.0`、程序運行中；安裝檔日期 2026-12-25）；此 pack 為**完全手動安裝**，使用者自行下載安裝與更新。詳見該 pack 的 compatibility 文件。**在無 root／FUSE 不可用的受限主機上，AppImage 無法直接掛載執行：請用 runtime 內建的 `APPIMAGE_EXTRACT_AND_RUN=1`（免 FUSE，且保留 `APPIMAGE`，內建更新與「自動下載更新」開關才可用），不要用會停用更新器的純解壓樹 `--appimage-extract`**——見〈Ubuntu desktop（實測注意事項）〉與 [packs/token-monitor/compatibility.md](packs/token-monitor/compatibility.md)。**在一般桌面主機則建議走 AppImageLauncher**（AppImage 置於 `~/Applications/`，雙擊「整合並執行」）：它以 FUSE 執行**真** AppImage，`APPIMAGE` 可見、內建更新器可用，前置為 `libfuse2t64`；已於 Ubuntu 26.04.1（GNOME Wayland）驗證。
- Token Monitor（Linux 桌面）：視窗為**無邊框**，調整大小用 GNOME 的 `Alt+F8`（方向鍵調整、`Enter` 確認；移動為 `Alt+F7`）；**字體縮放**為 `Ctrl` + `+`／`-`／`0`（放大／縮小／重設）。Wayland 桌面若視窗行為異常，可用 `--ozone-platform=x11` 強制以 XWayland 執行（X11 工作階段無需此 flag；Ubuntu 26.04.1 + AppImageLauncher 已實測**原生 Wayland** 下調整大小／dock／浮動泡泡正常，無需此 flag）。
- `linux-flatpak-deploy` 是**部署 / 除錯 runbook**（非可透過 OpenCode 安裝的能力 Pack）：收錄在 Ubuntu desktop 上「flatpak/flathub 修復 → Gear Lever 安裝 → AppImage／Gear Lever 圖示修正」全鏈經驗，含 AppImageLauncher（FUSE）＋Wayland 補充，並列 dsh（本機本地 session）與 opencode（遠端）兩種佈署方式對照，見 [packs/linux-flatpak-deploy/README.md](packs/linux-flatpak-deploy/README.md)。
- Pin 與 `manifest/packs.json` 同步更新；升級流程見各 Pack 的 Update Policy。

## 安裝

### 安裝 Skill

OpenCode v2 原生 Skill 以 `npx skills add` 安裝；建議直接指定子目錄，避免 Repository 根目錄影響 Skill 搜尋：

```powershell
$env:DISABLE_TELEMETRY = "1"
npx skills add `
  https://github.com/sawaichi9527/opencode-extension-packs/tree/main/skills/swqa-automation `
  -g -a opencode --copy -y
```

也可手動複製到全域或專案目錄。OpenCode v2 會自動搜尋下列位置：

```text
~/.config/opencode/skills/       # 全域（原生）
~/.agents/skills/                # 全域（相容；npx skills add -g 的實際落點）
<project>/.opencode/skills/      # 單一專案
<project>/.agents/skills/        # 單一專案（相容）
```

`npx skills add -g -a opencode` 實際會安裝到 **`~/.agents/skills/`**（相容目錄），與手動複製到 **`~/.config/opencode/skills/`**（原生目錄）都會被 OpenCode 載入；同名 Skill 以後註冊者為準，請避免兩處同名。

### 安裝 Command（`/grill-me`）

OpenCode Custom Command 不使用 `npx skills add`。將 `commands/grill-me.md` 複製到 Command 目錄：

```powershell
# Windows PowerShell
New-Item -ItemType Directory -Force "$HOME\.config\opencode\commands" | Out-Null
Copy-Item ".\commands\grill-me.md" "$HOME\.config\opencode\commands\grill-me.md" -Force
```

```bash
# WSL / Ubuntu / macOS
mkdir -p ~/.config/opencode/commands
cp ./commands/grill-me.md ~/.config/opencode/commands/grill-me.md
```

只希望某個專案使用時，複製到 `<project>/.opencode/commands/grill-me.md`。重新啟動 OpenCode 後執行 `/grill-me <想釐清的功能或計畫>`。

`/grill-me` 固定使用 OpenCode Plan Agent，只做訪談與共同理解摘要，不會自行建立程式碼、`CONTEXT.md`、ADR、plan 檔或其他規格框架。若本 Session 已讀取且檔案未變更，會沿用既有專案資訊，避免重複載入相同 Context。遇到無法靠討論回答、需要先看到東西才能決定的問題時，會停止追問並建議先做最小原型或實驗確認後再回來。

### 安裝外部整合

依各 Pack 的 `packs/<id>/README.md` 安裝；MCP 安裝後以 `/mcps` 驗證。

### Ubuntu desktop（實測注意事項）

Linux 桌面（x64、X11／Wayland、glibc）安裝外部 Pack 時的實測經驗。**受限主機的權限模型會改變可用的安裝路徑**，先確認再照文件操作：

| 情境 | 症狀 | 處理 |
|---|---|---|
| 未安裝 `libfuse2` | AppImage 無法直接執行 | 用 runtime 內建的 **`APPIMAGE_EXTRACT_AND_RUN=1`**（免 FUSE；啟動時解壓到 `/tmp`、退出即清除）。Ubuntu 24.04 的套件名為 **`libfuse2t64`** |
| `sudo` 不可用 | `sudo: The "no new privileges" flag is set, which prevents sudo from running as root.` | 無法安裝系統套件；改走免 root 的 extract-and-run（見上列） |
| 自備使用者版 `libfuse.so.2` 仍失敗 | `fusermount: mount failed: Operation not permitted` | `NoNewPrivs: 1` 會使 setuid helper（`fusermount`）失效，FUSE 掛載不可用；這正是 extract-and-run 的適用情境 |
| 用 `--appimage-extract` 純解壓樹啟動 | 更新檢查失敗（`Update metadata missing or invalid`）、設定頁「自動下載更新」**灰色不可勾** | 純解壓樹讓 app 看不到 `APPIMAGE`，內建更新器被停用；**改用 extract-and-run 即可恢復**（詳見 [packs/token-monitor/compatibility.md](packs/token-monitor/compatibility.md) 的 Linux Notes） |
| GTK4 應用擷取畫面全黑 | X11 擷取不到 GL surface | 以 `GSK_RENDERER=cairo`（必要時加 `LIBGL_ALWAYS_SOFTWARE=1`）強制軟體渲染後再擷取；Electron 應用（如 Token Monitor）不受影響 |
| 桌面主機想走 AppImageLauncher（Ubuntu 26.04.1 實測） | 產生的捷徑無法啟動 AppImage | 需先 `sudo apt-get install -y libfuse2t64`：runtime 會 `dlopen("libfuse.so.2")`，**不會自動 fallback**。整合後 AppImage 會被改名為 `<name>_<hash>.AppImage`，`Exec=` 會被加上 `--no-sandbox` |
| Wayland 下選單 (grid) 圖示仍是齒輪（dock 已正常） | `Icon=` 相對名不解析／`StartupWMClass` 不匹配，且 GNOME Shell 快取 grid 圖示 | 改 `Icon=` **絕對路徑** + `StartupWMClass=token-monitor`；dock **立即**生效，**grid 需重新登入／重開機**（Wayland 無法 `Alt+F2` → `r`）。`wmctrl -lx` 在 Wayland 看不到原生視窗 |

Flatpak／Gear Lever／AppImage 圖示修正的完整步驟與坑點（含 **dsh（本機本地 session）vs opencode（遠端）** 兩種佈署對照）見 [`packs/linux-flatpak-deploy/`](packs/linux-flatpak-deploy/README.md)；AppImageLauncher（FUSE）＋Wayland 的補充見同文件〈問題 3b-3〉。

受限主機的判斷方式：

```bash
grep NoNewPrivs /proc/self/status   # NoNewPrivs: 1 → sudo／setuid 提權失效
unshare -U true                     # user namespace 是否可用（bubblewrap 類工具的前提）
ldconfig -p | grep libfuse.so.2     # FUSE 2 函式庫是否存在
```

### 主機環境經驗：Flatpak user 模式（opencode 場次）

> 本節是 **opencode（遠端、受限主機 `NoNewPrivs: 1`）** 場次的 user-mode 實測。system mode 的完整 runbook——flathub summary 修復、Gear Lever 安裝、`XDG_DATA_DIRS` 選單、AppImage 圖示 `Icon=`／`StartupWMClass` 修正——見 [`packs/linux-flatpak-deploy/`](packs/linux-flatpak-deploy/README.md)（含 dsh vs opencode 佈署對照）。標準安裝（有 root）建議 `sudo apt install flatpak` 搭配系統層 remote。

| 項目 | 實測結果 |
|---|---|
| 前提 | `bubblewrap 0.9.0` 已安裝、unprivileged user namespace 與 mount namespace 可用（`unshare -U`／`unshare -rm` 均成功）；但 `NoNewPrivs: 1` 使 `sudo` 不可用 |
| 安裝方式 | 由 Ubuntu deb 解出 `flatpak` 與 `libostree-1-1` 至 `~/.local/flatpak-env/`，以 `~/.local/bin/flatpak` 包裝檔帶入 `LD_LIBRARY_PATH`／`XDG_DATA_DIRS`／`GI_TYPELIB_PATH`。**只能 `--user`**（`/var/lib/flatpak` 不存在），`--system` 會失敗 |
| 驗證 | `flatpak --version` → `1.14.6`；`flatpak --user remote-add flathub …` 成功；`remote-ls flathub` 可讀索引；`remote-info` 可讀 `Download`／`Runtime`；`install --no-deps` 完成並出現在 `flatpak --user list` |
| 下載速度 | flathub CDN 實測約 **25 MB/s**（同機 GitHub Releases 僅 50–90 KB/s）。Gear Lever `4.6.2`（app 11.6 MB ＋ `org.gnome.Platform//50` 419.7 MB ＋ GL／codecs／theme）共 **67 秒**完成 |
| 已知限制 | 無 `xdg-desktop-portal` → `org.freedesktop.portal.Flatpak was not provided by any .service files`（核心功能不受影響，需 portal 的功能如部分檔案選擇器可能不可用）；GTK4 應用擷取畫面需 `GSK_RENDERER=cairo` |

### 更新檢查

已安裝的使用者執行 Core 的 `/teamwork-update-check`，會以本 manifest（`main` 分支的 raw 網址）作為比對來源，與本機 `~/.config/opencode/teamwork-install-state.json` 記錄的 skill／plugin 固定版本比較。若有版本更新，會列出「目前版本 → 最新版本」與相容性摘要，詢問使用者確認後才升級；不會在未確認時自動改寫 `opencode.jsonc` 或安裝套件。

## 運作說明

### 多 Agent 委派（OpenCode v2 原生）

OpenCode v2 已內建多 Agent 分派框架：可自訂 `primary`／`subagent` agent（`.opencode/agents/*.md` 或 `~/.config/opencode/agents/`），由 primary 依 `description` 自動呼叫或由使用者 `@` 指名，並以 `permissions` 的 `subagent` 規則控制可呼叫對象；Command 也可用 `agent`／`subtask` 直接觸發 subagent。

原 `hybrid-workflow` Pack 與 `/other-working-flow` command 已於 2026-09-22 移除（OpenCode v2 原生已涵蓋，見 CHANGELOG）。若要保留「委派前詢問」的行為，在 `opencode.jsonc` 設定：

```jsonc
{
  "$schema": "https://opencode.ai/config.json",
  "permissions": [
    { "action": "subagent", "resource": "*", "effect": "allow" },
    { "action": "subagent", "resource": "heavy-builder", "effect": "ask" }
  ]
}
```

v2 使用 `permissions` 規則清單與 `subagent` action（v1 的 `permission` map 與 `task` 已移除）；規則依序、後者覆蓋前者，因此 `heavy-builder` 需確認、其餘維持允許。將 `"ask"` 改為 `"deny"` 即可完全停用自動委派（使用者仍可透過 `@` 指名）。

### 本地 LLM 調用原則（`local-llm-dispatch-policy`）

規範本地算力模型（prefill 慢、TTFT 慢、不具併發能力）的調用與升級原則，只涵蓋三種情境，且不重造 OpenCode v2 原生多 Agent 框架：

| 角色 | 說明 |
|---|---|
| Orchestrator | 負責拆解、派遣與升級判斷；算力位置可為**本地**（light-weight LLM provider（fast））或**雲端模型** |
| heavy-Builder | **本地** heavy-duty LLM provider（slow）；只做「理解→實做→驗證」 |

- **情境 a**：本地單一模型、單一任務，不派遣 subagent。
- **情境 b**：Orchestrator 線性派遣（一次一個子任務）給 heavy-Builder；3-strike 後重拆一次，再失敗則升級。
- **c1／c2**：依 Orchestrator 的算力位置升級——本地時暫停並建議切換雲端（同意後於本次任務目標內沿用該雲端模型），雲端時直接接手。

heavy-Builder 需為 OpenCode v2 原生 subagent（`mode: subagent`），範例：

```md
---
description: heavy-Builder：本地重型執行者。只做「理解→實做→驗證」，同一子任務最多嘗試 3 次，失敗即回報，不再次派遣。
mode: subagent
model: <heavy-provider>/<heavy-model>
steps: 15
permissions:
  - action: subagent
    resource: "*"
    effect: deny
  - action: edit
    resource: "*"
    effect: allow
  - action: shell
    resource: "*"
    effect: ask
---

你只處理被派遣的單一子任務，不擴大範圍、不重新規劃、不再派遣其他 subagent。

流程：
1. 理解需求與驗收條件。
2. 以最小變更實作。
3. 執行可重現的驗證，保留原始輸出（指令、輸出、exit code）。

嘗試上限：同一子任務最多嘗試 3 次；每次失敗都記錄失敗原因與目前證據。

回傳格式（成功）：結論、變更內容、驗證指令與原始輸出、殘留風險。
回傳格式（3-strike 失敗）：失敗、已嘗試內容與原因、目前證據。
```

### `test-failure-triage` 的定位

測試失敗時，先判定問題位於：

```text
Requirement / Expected Result
→ Python Harness / Fixture
→ UART Transport / Parser
→ Packet Capture / Protocol
→ Environment / Timing
→ DUT / Firmware
```

它要求保存完整 Traceback、原始 UART TX/RX、PCAP/PCAPNG、關鍵 Frame 與測試報告，再以單一假設和最小實驗確認 Root Cause。完整原始檔保存為 Artifact，分析時優先讀取相關時間範圍、Filter、Frame 與錯誤區段，不把大型 Log 或整份 PCAP 全部塞入對話。

預設先調查與報告，不直接修改測試期待值，也不以增加 Retry/Timeout、Skip 或刪除 Assertion 隱藏失敗。只有其他可控制層級已有合理證據時，才把問題歸類為 DUT/Firmware。

### `lean-code-review` 的定位

這個 Skill 只有在使用者明確要求 OpenCode 檢查程式碼是否過度設計時才載入：

```text
檢查這次修改是否過度設計
Review current diff for unnecessary complexity
哪些新增程式碼可以刪除或改用既有功能
```

預設只讀取目前 Git diff、提出建議，不直接套用修改，也不取代 Correctness、Security 或 SWQA 測試驗證。若實際測試失敗的 Root Cause 尚未確認，先使用 `test-failure-triage`，不從 Diff 猜測原因。

### FII 2026 ppt-master 版模

`ppt-master` Pack 隨附團隊自有的 FII 2026 Deck 版模（三語系），安裝 PPT Master Skill 後可直接導入：

| Deck | 語言 | 用途 |
|---|---|---|
| `fii_2026_zh_tw` | 繁體中文 | 企業內部報告、客戶簡報、專案提案、年度總結 |
| `fii_2026_zh_cn` | 简体中文 | 企业内部报告、客户提案、项目汇报、年度总结 |
| `fii_2026_en` | English | Internal reports, client proposals, project updates, annual summaries |

三個版本共用同一套視覺與四頁原型（封面、目錄、內容、結尾），主色 `#173367`。舊版
`fii_2026_bright` 與 `fii_2026_dark` 已退役，移至 [`packs/ppt-master/decks/_Archive/`](packs/ppt-master/decks/_Archive/)
且不再註冊。導入指令與索引合併說明見 [packs/ppt-master/decks/](packs/ppt-master/decks/README.md)。

## Manifest 與版本

`manifest/packs.json` 是套件清單的來源，包含 repository 版本、schema 版本、Default Pack 清單、Pack 的 ID／tier／kind／audience／來源路徑，以及外部 plugin 的來源 repository、固定版本與相容性文件。

新增或修改 Pack 時，必須同步更新 `VERSION`、manifest、CHANGELOG 與相關安裝文件；版號規則（版號 = 該次檢討時基於驗證的 OpenCode 版本）與目前同步狀態見 [handoff.md](handoff.md)。

## 與 Essential Core 的關係

```text
Essential Core
├── 環境檢查
├── OpenCode Project Init
├── AGENTS.md 共用規則
├── Session Start / Close
├── Fresh Validation Evidence
├── Git Basic
└── 手動 /teamwork-update-check 更新檢查

Extension Packs
├── Default: grill-me
├── Recommended: Lean Review / SWQA / Failure Triage / File Toolkit / Browser Automation
├── Optional: Forgejo / GitHub / Local LLM Dispatch / pwsh7
└── Optional: PPT Master（含 FII 2026 deck） / Archify / Playwright MCP / Codebase Memory MCP / linux-flatpak-deploy / Token Monitor
```

## 授權與來源

本專案依 MIT License 發布。上游來源與刪減原則請參閱 [UPSTREAM.md](UPSTREAM.md)。
