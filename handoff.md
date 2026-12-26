# handoff.md — OpenCode Extension Packs

> 供接手 Session 閱讀的現況摘要。更新時間：2026-12-26

## 目前狀態

| 項目 | 值 |
|---|---|
| 版本 | `2.6.7`（`VERSION` / `manifest/packs.json`；對齊 OpenCode 2.6.7 驗證。上一版 `2.3.2`） |
| HEAD | `main`（最新變更 `2.6.7-docs`：原生 Skills／`/grill-me`／README 對齊 OpenCode v2.6.7 Skills／Commands／Agents 指南；前一版版號對齊 `2.6.7`；實際 SHA 以 `git log -1` 為準） |
| 相容性 | **僅支援 OpenCode v2.x.x**——v1 慣例（agent `permission` map、`bash`/`task` action、單數 `command/`、`mcp` 直掛 server 名、`enabled` 欄位）已全部移除 |
| 三方同步 | 本地 `main` = GitHub `origin/main` = Forgejo `forgejo/main`；推送順序固定 origin → forgejo。Forgejo remote：`http://192.168.23.167:3000/BBDU28500/opencode-extension-packs.git`（repo 在 Forgejo 上屬 `BBDU28500`）。實際 SHA 以 `git log -1` 為準 |
| working tree | clean；`main` 三方一致；`v2.6.7` 發布（tag `v2.6.7`）；前版 `v2.3.2` 發布於 `ab6166e`；舊自託管 `pwsh7-v7.4.6`／`pwsh7-v7.4.22`／`pwsh7-v7.6.10` release 與 tag 已於 2026-12-26 從兩邊 remote 刪除；新 wrapper-only release `pwsh7-wrapper-v1` 發布（tag `pwsh7-wrapper-v1`） |

## 本次 Session Close 驗證證據（2026-12-26 11:45 +08:00）

環境：Windows 10 LTSC 2021 x64、OpenCode CLI `2.6.7`、PowerShell `7.6.11`、Python `3.15.3`、Node.js `24.18.0`。完整輸出：`C:\Users\Sawaichi\AppData\Local\Temp\opencode\session_close_validation_20261226.log`。

| 檢查 | 命令／方式 | Exit | Duration | 結果 |
|---|---|---|---|---|
| essential-core 安裝檢查 | `pwsh -NoProfile -ExecutionPolicy Bypass -File .\scripts\check.ps1`（於 `D:\workspace\opencode-essential-core`） | 0 | 0.86s | 8 Skills、6 Commands、2 References 全部 `[OK]`；`Essential Core validation passed.` |
| extension-packs manifest | `manifest/packs.json` 以 `ConvertFrom-Json` 解析 | 0 | 0.03s | `version=2.6.7`、`packs=16` |
| extension-packs 本機 skills／command | 8 個 `~/.config/opencode/skills` 與 `commands/grill-me.md` 逐檔 SHA-256 比對 | 0 | 0.11s | `diffs=0`、`grill-me-identical=True` |
| essential-core 本機 skills | 8 個 `~/.config/opencode/skills` Core 檔案逐檔 SHA-256 比對 | 0 | 0.06s | `diffs=0` |
| README 相對連結 | 解析 `README.md` 本機連結並檢查存在 | 0 | 0.06s | checked=19、missing=0 |
| 版本與 remote 同步 | OpenCode／pwsh／安裝版本查詢 + `git ls-remote` | 0 | 2.31s | OpenCode `v2.6.7`、pwsh `7.6.11`、archify `3.4.0`、ppt-master `8.2.0`、codebase-memory-mcp `0.13.0`、token-monitor `0.114.0`、playwright-config `@0.0.88`；`opencode-extension-packs` HEAD=origin=forgejo=`f6d1528`；`opencode-essential-core` HEAD=origin=forgejo=`b11a35f` |

未驗證範圍：本次為文件／Skills／manifest 與本機安裝一致性驗證，無 DUT／硬體或 Runtime 行為變更；未重新執行 OpenCode 2.6.7 內各 Skill 的互動流程（需要實際對話情境），既有 functionality 驗證證據仍為先前主機記錄。OpenCode 執行中的 session 若尚未重啟，可能仍載入舊版 skill／command 文字。

## 2.6.7 變更（2026-12-26）

- 版號 `2.3.2` → **`2.6.7`**：依「版號 = 該次檢討時基於驗證的 OpenCode 版本」規則，對齊 OpenCode 目前最新版本 **2.6.7**（`sst/opencode`／`anomalyco/opencode` GitHub release `v2.6.7`，2026-12-22 發布；2026-12-26 以 API 確認）。同步更新 `VERSION`、`manifest/packs.json`、根 `README.md` 狀態與版號說明、本文件。
- 本次僅升 repo 版號，**未變更任何 Pack pin 或實作**（`ppt-master v8.2.0`、`archify v3.4.0`、`@playwright/mcp@0.0.88`、`codebase-memory-mcp@0.13.0`、`pwsh7 v7.6.11`、`token-monitor v0.114.0` 維持不變）。此變更為**版號對齊**：未重跑 OpenCode 2.6.7 runtime 驗證（既有詳細驗證證據仍是 OpenCode 2.3.2 主機基線）。前週期 `2.3.2-docs-1`…`2.3.2-docs-11` 保留為歷史紀錄。
- 已發布 `v2.6.7` release（GitHub 與 Forgejo，notes 取自 CHANGELOG 2.6.7 條目），tag `v2.6.7` 指向版號更新 commit。
- `2.6.7-docs`（same-version docs follow-up）：對照 OpenCode v2.6.7 官方 Skills／Commands／Permissions／Agents／Instructions／Config 指南與主機 `opencode-cli.exe 2.6.7`，檢視原生 8 個 Skills、`/grill-me`、本地安裝副本與文件。修正：README Skill discovery 補 `.claude/skills`（全域與專案）、cwd→root 搜尋、平面 `.md`、`skills` 設定陣列／catalog、precedence、`OPENCODE_DISABLE_CLAUDE_CODE=1`；README 多 Agent 段與 `local-llm-dispatch-policy` 改為 `subagent`（`subtask` 僅 legacy alias）；`PACK-GUIDE` 註明資料夾與 `name` 一致為 repo 慣例（v2 以路徑推導 ID）；`packs/archify`／`packs/ppt-master/decks` 文件補 `.claude/skills` 相容路徑。8 個原生 Skill frontmatter（`name`+`description`、目錄 ID 一致）與 `/grill-me`（`description`+`agent: plan`）均符合 v2.6.7，無需其他變更。已同步本機 `~/.config/opencode/skills/local-llm-dispatch-policy/SKILL.md`，並確認 8 個已安裝 extension skills 與 `grill-me.md` 與 repo 逐檔一致；README 相對連結 0 missing。版號維持 `2.6.7`。

## 2.3.2 變更（2026-11-20 起；最新 2026-12-26）

- `2.3.2-docs-11`（2026-12-26）：**首頁 README 退役與重寫**。舊 `README.md` 以 `git mv` 移至 `docs/_archive/README-2026-12-26.md` 保存；新 `README.md` 依現行機制重建（狀態與版本、機制總覽表、目錄結構含 `docs/_archive/`、16 個 Pack 清單、External Packs pins 與 `installMode` 標記、完整安裝指南含 Skill 搜尋路徑與 `/grill-me` 全域／專案安裝、Ubuntu desktop 注意事項並保留 `linux-flatpak-deploy` 連結所用錨點、更新檢查、版號與維護流程、v2 原生委派、Essential Core 關係、相關文件與授權）。版號維持 `2.3.2`。
- `2.3.2-docs-10`（2026-12-26）：**外部／Optional pack 更新（本機驗證後回寫 repo）＋安裝模式標記**。`ppt-master` `v6.10.0` → **`v8.2.0`**（skill-only zip 22,568,789 bytes，SHA-256 `7b46498a…f3d`；保留 `templates/local/decks/` FII decks；重套 page-total patch；本機 Python 3.15.3 安裝 `requirements.txt`，超出上游文件 3.10–3.14 範圍，僅為 host 驗證註記）；`archify` `v3.2.0` → **`v3.4.0`**（`archify.zip` 6,710,629 bytes，SHA-256 `559015d0…a799`；lock 更新為 ref `v3.4.0` / tree `d30c4c15…`）；`playwright-mcp` `0.0.86` → **`0.0.88`**；`codebase-memory-mcp` `0.12.1` → **`0.13.0`**（官方 `install.ps1 --skip-config`，binary SHA-256 `CFF0F3E7…`）；`token-monitor` `v0.94.0` → **`v0.114.0`**（維護者手動預先升級，主機驗證）。**installMode 標記**：`token-monitor` = `manual`（完全手動安裝）、`pwsh7` = `semi-manual`（半手動安裝：opencode 提供官方 GitHub 連結 → 使用者手動下載安裝最新 PowerShell → opencode 接手 wrapper 與路徑串接）。FII `zh_tw`／`zh_cn` 模板移除重複 CJK fallback 字型後 3 語系皆 4/4 通過 v8.2 checker。詳見 `CHANGELOG.md` 與下方驗證證據。
- `2.3.2-docs-9`（2026-12-26）：**pwsh7 退役自託管 PowerShell 打包**。`packs/pwsh7/README.md`、根 README、manifest、`templates/global-AGENTS.md` 改指[官方 PowerShell releases](https://github.com/PowerShell/PowerShell/releases) 與手動安裝 **`PowerShell-7.6.11-win-x64.msi`**（7.6 LTS，118,083,584 bytes，SHA-256 `630c66f5…9db87`；上游 v7.6.11 發布日 2026-12-08，支援至 2028-11-14）。GitHub `latest` 指向無 MSI 的 `v7.7.1`，文件明講不要下載它。manifest 加 `sourceRepo` + `release: v7.6.11`。強制規則保留（Windows 10/11 內建 5.1 不得使用），**例外條款**同步到 repo 模板與主機全域 `AGENTS.md`：僅當 PowerShell 7 無法執行、只能用原生 5.1 時，先說明原因與影響並取得同意才可例外，不得默默退回。**實測**：MSI 7.6.11 在 zh-TW Big5 主控台（`chcp 950`）以 `-NoProfile` 啟動，`[Console]::OutputEncoding` 仍為 `950 / big5`；有手動 profile 才 `65001 / utf-8` → 仍保留 wrapper（未來版本若無 profile 即原生 UTF-8 才退役並回寫 repo）。wrapper 重建（5,632 bytes，SHA-256 `53B7E50F…4B97`），解析順序改為 `%ProgramFiles%\PowerShell\7\pwsh.exe` → PATH `pwsh`，移除 portable `%USERPROFILE%\.config\opencode\pwsh7` 路徑；`shell-utf8.cmd` 同步。驗證全數通過後才發佈 wrapper-only release **`pwsh7-wrapper-v1`**（`pwsh-utf8-wrapper.exe` + `.sha256`，GitHub 與 Forgejo）。舊 release 資產（`pwsh7-v7.4.6`／`7.4.22`／`7.6.10`，各 5 資產）與 tag 從兩邊 remote 刪除。主機端：移除使用者 PATH 的 portable 目錄、刪除 `%USERPROFILE%\.config\opencode\pwsh7`、替換 `pwsh-utf8-wrapper.exe`、更新全域 `AGENTS.md`。版號維持 `2.3.2`。

- 版號 `2.0.16` → **`2.3.2`**：依「版號 = 該次檢討時基於驗證的 OpenCode 版本」規則，對齊目前主機的 OpenCode 桌面版 2.3.2（CLI `2.3.2-x64`）。同步更新 `VERSION`、`manifest/packs.json`、README 狀態列、本文件。
- `archify` pin `v2.16.0` → **`v3.2.0`**（`archify.zip`，SHA-256 `70e2102…384f5`）。跨 major：3.0 重做 viewer、加入 Lifecycle v2 與交付前驗證，**移除 guided/story 視圖與一般分享卡匯出**（schema-v1 輸入仍支援）；3.1 新增 ERD／Class／Tree／Timeline／Waterfall（合計 10 種）並預設開啟 Live motion；3.2 新增一頁式 explainer。`packs/archify/README.md` 已補「Upgrading From 2.x」與 `doctor`／`demo`／`check` 驗證流程，`compatibility.md` 補升級注意與檢查項。
- `ppt-master` pin `v6.6.0` → **`v6.10.0`**（`ppt-master-skill-v6.10.0.zip`，SHA-256 `7f62eff…b9d4913`）。文件補上對 Skill-only 安裝有影響的行為變更：6.7.2 起專案建立於工作資料夾（不再落到 `.agents/projects/`）、6.10.0 起個人模板改存 Git-ignored `templates/local/` 並由 `update_repo.py` 遷移、OpenAI 預設 `gpt-image-2.6-sunburst` 與 Volcengine Seedream 5.0／Ark 預設。同步更新 `packs/ppt-master/README.md`、`compatibility.md`、`decks/README.md`。
- 驗證證據（Windows 桌面主機、OpenCode 2.3.2）：archify `doctor` 25 項全 `[ok]`、`demo` 產出 825,776-byte HTML、`check` `ok: true`（composition 0 errors／0 warnings）、`timeline` 與 `explainer` `validate` 通過；ppt-master `project_manager.py init smoke --format ppt169` 於工作資料夾建立 `projects/smoke_ppt169_<date>`、`scaffold-spec`／`scaffold-lock` 成功、`validate` 正確擋下未填的 `[fill]`、`svg_to_pptx.py` 與 `source_to_md.py` 正常載入（Python 3.14.6、`python-pptx 1.0.2`）。
- 本機 `.agents/.skill-lock.json` 的 `archify`、`archify-review` 已刷新為 `v3.2.0` 的 GitHub tree SHA（`39069dd1…`、`23ddf7ab…`）；`lean-code-review` 既有的 tree SHA（`a5b042b5…`）與來源 `main` 一致，未變動。
- `2.3.2-docs-3`：`token-monitor` pin 由 `v0.61.0` 更新為 **`v0.94.0`**（上游 2026-11-19 發布）。README、`packs/token-monitor` README／compatibility 與 manifest 同步；compatibility 標註 `v0.94.0` 已由維護者於 2026-11-20 手動驗證（maintainer-reported，未留存雜湊／截圖），既有 `v0.60.0`／`v0.61.0` 詳細證據保留。
- `2.3.2-docs-4`：FII 2026 Deck 版模改為三語系（`fii_2026_zh_tw`／`fii_2026_zh_cn`／`fii_2026_en`），以官方新版 template 重繪為 4 原型（cover／toc／content／ending），主色 `#173367`；舊 `fii_2026_bright`／`fii_2026_dark` 移至 `packs/ppt-master/decks/_Archive/` 並退出 `decks_index.json`。三份 workspace 均通過 `svg_quality_checker.py --template-mode --canonical-authoring`（4/4）。
- `2.3.2-docs-5`：依 demo 回饋修正三語系版模——目錄垂直線改為 Slide-local 可編輯裝飾線、內容頁標題 24→32 px 並在 spec 記錄字級、頁碼改為「目前頁 slidenum 欄位 + Layout 靜態 `/N`」、英文結尾改用來源框與 48 px 以容納 `Share · Collaborate · Thrive`。`{{PAGE_NUM}}` 匯出後是真正的 `<a:fld type="slidenum">`，新增頁面會自動跟隨；總頁數 `/N` 在投影片母片的 `Title and Content` Layout 修改一次。
- `2.3.2-docs-6`：總頁數全自動化。確認 PowerPoint 沒有 total-slides 欄位、upstream ppt-master v6.10.0 也沒有此功能；改由三層維護——(1) 本機 `svg_to_pptx.py` 的 page-total patch 在匯出時把 `layout-page-total` 寫成實際頁數、(2) `packs/ppt-master/tools/sync_page_totals.py`（同步安裝為 `scripts/`）可同步既有 PPTX 或 SVG project、(3) `packs/ppt-master/addins/FII_PageTotals.ppam` 在 PowerPoint 新增頁／儲存／放映前／視窗切換時即時更新。已用 PowerPoint COM 實測：新增頁 `3/4→4/5`、刪除頁儲存後 `4/5→3/4`；頁碼與總頁數 baseline 對齊（目前頁結束 x=1236、`/N` 起 x=1237；slot bounds `1120 689.9 117 20.53` 讓新頁 placeholder 與 `/N` 同高），`sync_page_totals.py` 也會把既有 deck 的 placeholder top/height 對齊到 `/N`。
- `2.3.2-docs`：外部 pin 再刷新——`@playwright/mcp@0.0.82` → **`0.0.86`**、`codebase-memory-mcp@0.11.0` → **`0.12.1`**；`pwsh7` 由 PowerShell 7.4.6 升到 **7.6.10 LTS**（先經 7.4.22；因 7.4 LTS 已於 2026-11-10 EOL，改採支援至 2028-11-14 的 7.6 LTS，未採用 STS 的 7.7.0），本機驗證 `PowerShell 7.6.10` / `utf-8`。`codebase-memory-mcp` 0.12.1 在 Windows 的 `initialize` 冷啟動實測約 8.2 秒，超過 OpenCode 預設 5000 ms MCP timeout（程序以 255 結束、UI 顯示失敗），已在設定加 `"timeout": 30000` 並於 `packs/codebase-memory-mcp/` 記錄；binary 改以上游 `install.ps1` 安裝到 `%LOCALAPPDATA%\Programs\codebase-memory-mcp`（單純覆蓋檔案會留下不一致的 activation state）。版號仍為 `2.3.2`（OpenCode 版本未變，僅外部 pin 與自託管資產更新）。

## 本次 Session 驗證證據（2026-12-26 pack updates）

| 項目 | 指令／檢查 | 結果 |
|---|---|---|
| Archify 3.4.0 doctor | `node ~/.agents/skills/archify/bin/archify.mjs doctor` | exit 0；所有 renderer/runtime `[ok]`（Node v24.18.0） |
| Archify 3.4.0 demo | `node .../archify.mjs demo <temp>` | exit 0；`archify-demo.html` 產生 |
| Archify 3.4.0 check | `node .../archify.mjs check <demo.html>` | exit 0；`ok: true`、composition 0 errors / 0 warnings |
| Archify 3.4.0 validate | `node .../archify.mjs validate lifecycle examples/agent-run.lifecycle.json` | exit 0；9 artifact checks、0 errors / 0 warnings |
| PPT Master 8.2.0 init | `python scripts/project_manager.py init smoke --format ppt169`（scratch 目錄） | exit 0；建立 `projects/smoke_ppt169_20261226` |
| PPT Master 8.2.0 scaffold | `project_manager.py scaffold-spec` / `scaffold-lock` `projects/smoke_ppt169_20261226` | 皆 exit 0；`design_spec.md`、`spec_lock.md` 建立 |
| PPT Master 8.2.0 entrypoints | `svg_to_pptx.py --help`、`source_to_md.py --help` | 皆 exit 0（Python 3.15.3，`python-pptx 1.0.2`） |
| FII 模板 zh_tw／zh_cn／en | `svg_quality_checker.py <deck>/templates --template-mode --canonical-authoring --format ppt169` | 皆 4/4 fully passed、0 errors |
| Page-total export patch | 4-slide demo copy（`/N`）+ `svg_to_pptx.py --quick-generate --no-notes` | exit 0；log `Page totals: synced 1 part(s) to /4`；layout shape `/4`；4 slides |
| Page-total sync CLI | `sync_page_totals.py <pptx> --dry-run` → normal → `--dry-run` | aligned 1 placeholder → aligned 1 → 0/0（idempotent） |
| Playwright MCP 0.0.88 | `npx.cmd -y @playwright/mcp@0.0.88 --version`；MCP stdio probe | `Version 0.0.88`；initialize ~4.0 s（Playwright `1.67.0-alpha-2026-12-17`）、25 tools |
| Codebase Memory MCP 0.13.0 | `install.ps1 --skip-config`；`--version`；MCP stdio probe | checksum verified；`0.13.0`；SHA-256 `CFF0F3E7…`；initialize 7,714 ms、17 tools |
| Token Monitor 0.114.0 | registry／exe version／process／bundled `tokscale` | `DisplayVersion 0.114.0`、`FileVersion 0.114.0`／`ProductVersion 0.114.0.0`、運行中、OpenCode ~22.2K messages |
| PowerShell／pwsh7 | 前節 `docs-9` 驗證沿用；本節無版本變更 | `pwsh` → `C:\Program Files\PowerShell\7\pwsh.exe` 7.6.11 |

## 本次 Session 驗證證據（2026-11-21 00:42 +08:00）

環境：Windows 10 LTSC 2021 桌機、Python 3.14.6、python-pptx 1.0.2、OpenCode 2.3.2、PowerPoint 桌面版（增益集 COM 驗證）。完整日誌：`C:\Users\Sawaichi\AppData\Local\Temp\opencode\session_close_validation.log`。

| 檢查 | 命令 | Exit | Duration | 結果 |
|---|---|---|---|---|
| 版模 zh_tw | `svg_quality_checker.py packs/ppt-master/decks/fii_2026_zh_tw/templates --template-mode --canonical-authoring --format ppt169` | 0 | 3.10s | 4/4 passed；0 warning／0 error |
| 版模 zh_cn | 同上，路徑 `fii_2026_zh_cn` | 0 | 2.95s | 4/4 passed；0 warning／0 error |
| 版模 en | 同上，路徑 `fii_2026_en` | 0 | 2.91s | 4/4 passed；0 warning／0 error |
| Demo final zh-tw | `svg_quality_checker.py <project> --quick-generate --canonical-authoring --stage final --json` | 0 | 2.85s | 4/4 passed；report 已寫入 `validation/svg_quality_report.json` |
| Demo final zh-cn | 同上 | 0 | 2.73s | 4/4 passed |
| Demo final en | 同上 | 0 | 2.83s | 4/4 passed |
| 同步腳本 repair | `sync_page_totals.py <copy>.pptx` | 0 | 0.74s | 對 EN demo 副本對齊 1 個 placeholder；總頁數維持 `/4` |
| 同步腳本 idempotent | `sync_page_totals.py <copy>.pptx --dry-run` | 0 | 0.61s | 0 text update、0 placeholder alignment（第二次無變更） |
| 三份 PPTX 結構 | python-pptx 檢查 slides 與 layout total | 0 | — | 三份皆 4 slides、`/4` |
| 本機 vs repo 版模 | `compare_templates.py` 逐檔 SHA-256 | 0 | — | 三份 deck 的 `templates/*`、`design_spec.md`、`images/*` 全部相同；僅 local `exports/*_template_preview.pptx` 未進 repo（刻意排除的生成預覽） |
| 增益集 | `Get-FileHash` + registry | — | — | repo 與 `%APPDATA%\Microsoft\AddIns` 的 `.ppam` SHA-256 同為 `B37F7500716801E8842851A6F2294D41004F5C65B46C5F98DD499CD70052989A`；`AutoLoad=1`、`LoadBehavior=3` |
| Git | `git status`、`git rev-parse HEAD`、`git ls-remote` | 0 | — | working tree clean；HEAD = `origin/main` = `forgejo/main` = `b6e4106` |

本次 Session 另外做過、但未在 session-close 重跑的驗證：

- PowerPoint COM：新增頁 `3/4 → 4/5`；刪除頁並儲存 `4/5 → 3/4`；新頁 render `4/5` 與原第 3 頁 `3/4` 同基線。
- 版模 slot bounds `1120 689.9 117 20.53`，Layout placeholder 與 `/N` 的 top/height 對齊（差異 ≤ 32 EMU，約 0.003 px）。
- 增益集 v5 事件：`Auto_Open`、`PresentationOpen`、`PresentationNewSlide`、`PresentationBeforeSave`、`SlideShowBegin`（移除 `WindowActivate`，避免與 COM 儲存流程互相卡住）。

尚未驗證／限制：

- PowerPoint COM 的 `Slide.Export` 在部分重複自動化測試中會偶發 RPC timeout／卡住；已用 XML 檢查與先前 1280／2560 render 交叉驗證，沒有再把全部 COM 流程重跑一次。
- 增益集是 unsigned `.ppam`；若使用者機器的 Trust Center 停用 VBA macro，需允許後才會自動更新。
- 原始 FII source PPTX 未進 repo；repo 只保留版模 workspace（`templates/` + `images/`），不包含 `exports/*_template_preview.pptx`。

## 專案定位

選擇性 Skill / Command / 外部整合（Optional Extension Packs），與 `opencode-essential-core` 分離。
不 fork 或 vendored 第三方原始碼；外部 plugin 只記錄來源、固定版本與安裝指導。
以 `manifest/packs.json` 為套件清單來源，分 `default` / `recommended` / `optional` 三層。

## 目錄結構

- `manifest/packs.json` — 套件清單，schemaVersion 1，version 2.6.7
- `skills/` — OpenCode 原生 Skill：
  `swqa-automation`、`test-failure-triage`、`forgejo-integration`、`github-integration`、`file-toolkit`、`browser-automation`、`lean-code-review`、`local-llm-dispatch-policy`
- `commands/` — Custom Commands：`grill-me.md`（default）
- `packs/` — Pack 文件與流程：
  `ppt-master/decks`（FII 2026 三語系版模：`fii_2026_zh_tw`／`zh_cn`／`en`；舊版在 `_Archive/`）、`pwsh7`、`linux-flatpak-deploy`（Ubuntu flatpak/AppImage 部署 runbook，含 AppImageLauncher／Wayland 補充）、`archify`、`playwright-mcp`、`codebase-memory-mcp`、`token-monitor`
- `docs/PACK-GUIDE.md` — Skill / Command 撰寫最低要求（新增 Pack 時需遵守）
- `docs/_archive/README-2026-12-26.md` — 退役的舊版 repo 首頁（目前首頁為根目錄 `README.md`）
- `UPSTREAM.md` — 上游來源與刪減原則（lazy-packs、andrej-karpathy-skills、ponytail、mattpocock/skills、obra/superpowers）

## 最近變更（0.2.6 → 2.0.16；2.6.7／2.3.2 見上節）

1. **2.0.16（9/23）**：`token-monitor` pin 由 `v0.60.0` 升為 **`v0.61.0`**（依 Update Policy 於 Ubuntu desktop 重新驗證：AppImage sha512 相符、FUSE 直接啟動、視窗 `340x650`、引擎 OpenCode messages 651、anchor today 38.2M／$0.6201；Windows 端 `v0.61.0` 尚未重新驗證，仍沿用 `v0.60.0` 證據）。同步更新 `packs/token-monitor/README.md`（Release 與下載版本）、`compatibility.md`（Release、Verification Status、Ubuntu `v0.61.0` 證據段、Linux Notes 檔名）、README pin 表與本文件。版號 `2.0.15` → `2.0.16`。
2. **2.0.15（9/23）**：`pwsh7` 由「可選便利」改為 Windows 主機的**強制替代**——Windows 10 內建只有 5.1，必須以 pack 的 7.4.6 取代；Windows 11 內建同樣只有 5.1，若 `pwsh` 不存在或版本低於 pack 提供版本（7.4.6）亦必須取代（`packs/pwsh7/README.md` 新增 Mandate 段：需求表、禁止寫法、`7.4.6 / utf-8` 驗證指令、例外須先取得同意）。新增 `packs/pwsh7/templates/global-AGENTS.md`：可直接複製到 `%USERPROFILE%\.config\opencode\AGENTS.md` 的全域規則（明訂適用所有 session 與 repo、與專案層衝突時以全域為準），並在 pack README 檔案表、Notes 與 README 外部整合段引用。manifest `pwsh7` description 同步改為強制語意；版號 `2.0.14` → `2.0.15`。動機實例：Windows PowerShell 5.1（zh-TW Big5）無法解析「UTF-8 無 BOM + 中文」的 `.ps1`（`ParserError: The string is missing the terminator`），pwsh7 執行同檔正常。同次亦註冊 `token-monitor` 為新的 `external-tool` pack（pin `Javis603/token-monitor@v0.60.0`）：Token Monitor 是第三方 Electron 桌面 widget，只讀取本機用量資料檔、不設定 OpenCode，因此與已移除的 `token-usage`（TokenScope，僅 OpenCode v1）不同，不受 v1／v2 差異影響；`packs/token-monitor/README.md` 收錄 Windows 10/11 完整部署流程（前置條件、安裝路徑、驗證、解除安裝），`packs/token-monitor/compatibility.md` 收錄實測矩陣與原始證據。實測平台為 Windows 10 IoT Enterprise LTSC 2021（19044 / 21H2，**無 WSL**），portable、NSIS 安裝版與 headless agent 三條路徑皆通過；**Ubuntu desktop（x64, X11, glibc）亦已完成驗證**（AppImage 以 `--appimage-extract` 啟動、widget 視窗 `340x650`、OpenCode messages 非零、WSL 正確回報不存在），`packs/token-monitor/compatibility.md`、`packs/token-monitor/README.md`（新增 Linux 前置條件與安裝段）與本文件已同步。README 的 Pack 表同步改為 15 個（Default 1／Recommended 5／Optional 9）。
3. **2.0.14（9/23）**：版號對齊 OpenCode 2.0.14（過渡的 `2.0.13-dev` 未發布）；文件標明 OpenCode v2 實際的 Skill discovery 目錄——原生全域 `~/.config/opencode/skills/` 與相容全域 `~/.agents/skills/`（`npx skills add -g -a opencode` 的實際落點）皆會被載入，專案端 `.opencode/skills/` 與 `.agents/skills/` 同理；同步更新 README 安裝段、`packs/ppt-master/decks/README.md`。
4. **2.0.12（9/22）**：改為僅支援 OpenCode v2——移除 `token-usage` pack（上游 TokenScope 僅驗證 v1.17.18、安裝指南用單數 `command/`，不適用 v2 視窗版）；README 安裝路徑單數 `command/` → `commands/`（6 處，符合 PACK-GUIDE 規則 8）；3 個 hybrid-workflow agent 模板改 v2 `permissions` 清單制（`task`→`subagent`、`bash`→`shell`）；playwright-mcp／codebase-memory-mcp 安裝指南改 v2 `mcp.servers` 格式、移除 `enabled`、`/mcp`→`/mcps`；外部 pin 刷新：ppt-master v6.6.0、@playwright/mcp 0.0.82（archify v2.16.0、codebase-memory-mcp 0.11.0 檢視時已最新）；pwsh7 維持 7.4.6（zip／hash／wrapper 綁定，上游 7.6.6 記為待升級）。版號方案改為「版號 = 該次檢討時基於驗證的 OpenCode 版本」（本次 2.0.12）；其後補做 8 個 SKILL.md 與 2 個 command 的 v2 逐條 review（PACK-GUIDE 全條通過），6 個 skill description 補上觸發情境；README 新增「外部整合（External Packs）」總覽表；同日再移除 `hybrid-workflow` Pack 與 `/other-working-flow` command（理由：OpenCode v2 已內建多 agent 分派——`primary`/`subagent`、Task tool、依 description 自動呼叫、`@` 指名、child session、`subagent` 權限、command `subtask`），改以原生機制達成，README 補上原生委派與 `permissions` 取代說明；同日新增 `local-llm-dispatch-policy` Skill（tier optional），把原 hybrid-workflow 的本地算力調用經驗收斂成純原則（Orchestrator＝角色、可為本地 light-weight 或雲端，heavy-Builder＝本地 heavy-duty；一請求一決策、線性 dispatch、3-strike、c1 goal-scoped 雲端接手／c2 直接接手），依賴 v2 原生 subagent/`permissions`、不重造框架；同時把 README 原生委派範例由 v1 `permission` map（`task`）更正為 v2 `permissions` 清單（`subagent`）並改稱 `heavy-builder`；同次再重排 README 首頁為「目錄結構／分層安裝／Pack 清單（Default/Recommended/Optional）／外部整合／安裝／運作說明／Manifest／Core 關係」分層結構，集中安裝與深度說明、消除重複（狀態列更新為 v2-only、14 packs＝1/5/8）。另將 `local-llm-dispatch-policy`（skill）與 `pwsh7`（tooling）由 recommended 改列 optional（前者依賴本地 LLM provider 設定、後者綁定打包的 PowerShell 7.4.6 wrapper）；同次補強 `/grill-me`（納入上游 ungrillable→先原型驗證、使用者擁有範圍並可反駁、以「已無未處理分支」為結束條件；禁寫清單加入 plan 檔），並在 `UPSTREAM.md` 記錄。
5. **0.2.6（9/18）**：修正 `pwsh7/pwsh-utf8-wrapper.cs` 引號保真問題；重建 5,120-byte `pwsh-utf8-wrapper.exe`（SHA256 `906AA0...`），取代 release 中兩個 deprecated 4,608-byte assets。同步 README、manifest、`packs/pwsh7/README.md`。
6. **0.2.5（9/16）**：註冊 `archify` external-skill pack，pin `tt-a1i/archify@v2.16.0`。
7. **0.2.4（9/16）**：註冊 `pwsh7` tooling pack；刷新外部 pin：`ppt-master@v6.4.0`、`playwright-mcp@0.0.81`、`codebase-memory-mcp@0.11.0`。
8. **2.0.16-docs（9/23）**：新增 `linux-flatpak-deploy` tooling pack（[packs/linux-flatpak-deploy/](packs/linux-flatpak-deploy/README.md)、[compatibility.md](packs/linux-flatpak-deploy/compatibility.md)）——收錄本機 Ubuntu 24.04.5 desktop（GNOME X11、Flatpak 1.14.6）上「flathub 修復 → Gear Lever 安裝 → AppImage／Gear Lever 圖示修正」全鏈經驗，版號沿用 `2.0.16`（pure docs/runbook 增補，不改變 OpenCode 驗證版本）。三問題根因與解法：(1) flathub `no summary found`＝base URL 決定 summary 路徑，`flathub.org/summary.idx` 回 404、`dl.flathub.org/repo/summary.idx` 回 200，用 `.flatpakrepo` 把 base 固定成 `/repo/`（注意 `remote-add --force-toggle` 的 `--force-toggle` 對 `remote-add` 非法）；(2) Gear Lever（`it.mijorus.gearlever`）裝好後選單看不到＝`XDG_DATA_DIRS` 不含 flatpak exports，寫入 `/etc/environment` 後必須 logout/relogin（PAM 在登入時讀；`Alt+F2:r` 不生效）；(3) Token Monitor AppImage 齒輪分兩層——選單齒輪是 `.desktop` `Icon=` 指向不存在路徑（改絕對路徑至 `~/.local/share/icons`），dock 齒輪是 `StartupWMClass=Token Monitor` 與實際視窗 class `token-monitor` 不匹配（`wmctrl -lx` 破案，對齊後徹底重開程式）。新增 dsh（本機本地 session：agent sandbox 的 `no_new_privs` 擋 sudo、擋 home flatpak 路徑寫入，privileged/home edits 由用戶在本機執行）與 opencode（遠端）佈署對照表；同步更新 README（Pack 數 15→16、Optional 9→10、關係樹與備註段）、manifest（新增 optional tooling pack）、CHANGELOG。**opencode 場次後續補正（同日）**：本 runbook 原記「受限主機只能 `--appimage-extract`」，經實測更正為 **`APPIMAGE_EXTRACT_AND_RUN=1`**（免 FUSE 且保留 `APPIMAGE`）；新增問題 4 說明純解壓樹會停用內建更新器與設定頁「自動下載更新」開關（`appUpdateInstallSupport`／`appUpdatePresentation.js:39`／`AppImageUpdater.isUpdaterActive()` 三處閘控），並同步修正 README（主機環境經驗段、Ubuntu 注意事項表）、`packs/token-monitor/compatibility.md` Linux Notes、本文件與 compatibility 證據矩陣。
9. **2.0.16-docs-3（9/23）**：新增 **Ubuntu 26.04.1 LTS（Resolute Raccoon、x86_64、GNOME Wayland、glibc 2.43）+ AppImageLauncher 3.0.0-beta-2** 的 Token Monitor 部署路線——AppImage 置於 `~/Applications/`、以「Integrate and run」整合、經 **FUSE** 執行真 AppImage。前置 **`libfuse2t64`**（runtime `dlopen("libfuse.so.2")`、不自動 fallback）；AppImageLauncher 會把檔案改名為 `<name>_<hash>.AppImage` 並在產生的 `Exec=` 加 `--no-sandbox`，該 `.desktop` 受 AppImageLauncher 管理、**重新整合可能覆寫**。關鍵價值：`APPIMAGE` 可見 → 內建更新器可用（`settings.json` `appUpdate.lastCheckedAt` 由 `null` → `2026-09-23T15:18:28Z`）。實測證據：sha512 相符（`155094683`）、FUSE 掛載 `/tmp/.mount_Token-*`、原生 Wayland（`--ozone-platform=wayland`）、內附 `@tokscale/cli-linux-x64-gnu` `clients` → OpenCode `messages: 131`、`collector-anchor.json` today `11,957,528` tokens／`$0.1244`、`session-usage-archive.sqlite` 41 筆。同時把問題 3b（齒輪圖示）補上 Wayland 差異：`wmctrl -lx` 看不到原生視窗但 `StartupWMClass=token-monitor` 仍正確（dock **立即**生效），**grid 圖示需重新登入／重開機**（GNOME Shell 快取、Wayland 無法 `Alt+F2 r`）；並記錄 `APPIMAGELAUNCHER_DISABLE=1` 的 CLI 冒煙測試法。同步更新 `packs/token-monitor/README.md`（2b／2c）、`packs/token-monitor/compatibility.md`（Verification Status、Wayland 證據段、Linux Installation Checks）、`packs/linux-flatpak-deploy/README.md`（問題 3b-3）、README 與本文件；版號沿用 `2.0.16`。
10. **2.0.16-docs-4（9/24）**：`pwsh7-v7.4.6` release 同步到 Forgejo（兩邊 name／body 與 5 個資產逐項一致；上傳前驗證 zip SHA256／MD5 與 wrapper SHA256）。更正本文件「憑證／推送能力」段——Ubuntu 桌面工作機**不具 Forgejo 存取能力**，2026-09-23 的 commit 只到達 GitHub，Forgejo 落後一個 commit，已於 9/24 補推。`packs/token-monitor` 追加兩筆團隊回報的驗證（Windows 10 Enterprise LTSC 1809 以 portable 免安裝執行正常；第二台 Ubuntu 26.04.1 以 AppImageLauncher 執行，該機為 LM Studio 推論後端），並新增 LM Studio server logging 前置條件敘述。版號沿用 `2.0.16`（docs-only，不改變 OpenCode 驗證版本）。

## 部署經驗（dsh vs opencode）

兩次都在同一台 Ubuntu 24.04.5 desktop 完成「flatpak → Gear Lever / AppImage → 圖示」鏈，但**權限模型決定 system mode vs user mode**（完整對照見 [packs/linux-flatpak-deploy/README.md](packs/linux-flatpak-deploy/README.md) 的「dsh vs opencode 佈署對照」）：

| 維度 | dsh（本機本地 session） | opencode（受限主機） |
|---|---|---|
| root / sudo | **用戶 terminal 的 sudo 可用**（system mode flatpak、`/etc/environment`） | **`sudo` 不可用**——`NoNewPrivs: 1`，被迫 user mode |
| flatpak 模式 | system mode（`/var/lib/flatpak`） | user mode（`--user`、`~/.local/flatpak-env`；無 `/var/lib/flatpak`） |
| AppImage 啟動 | 直接執行（系統有 FUSE）＋`--appimage-extract` 皆可用 | **`APPIMAGE_EXTRACT_AND_RUN=1`**（免 FUSE 且保留 `APPIMAGE`）；純解壓樹會停用內建更新與自動下載開關 |
| 讀取／診斷 | 強：直接讀 `/proc`、`/etc`、repo、跑 `curl`／`wmctrl`／`xwininfo` | 同左（本機執行指令） |
| agent 寫入 | harness sandbox `no_new_privs` 擋 agent 自行 sudo／寫 home flatpak 路徑 → privileged/home edits 由用戶執行 | 用戶遠端操作（具體連線／權限模型以該 session 為準） |
| 本次特別貢獻 | flathub summary 修復、Gear Lever system-mode 安裝與 `/etc/environment` 選單、Token Monitor dock `StartupWMClass` 修正（`wmctrl` 找出 class=`token-monitor`） | Token Monitor／Gear Lever user-mode 安裝、**AppImage 免 FUSE 啟動與內建更新器（`APPIMAGE`）修正**（問題 4）、`APPIMAGE_EXTRACT_AND_RUN` 取代純解壓樹 |

結論：兩種方式都能把應用程式部署到同一台 Linux desktop，但**能否用 system mode 取決於 sudo 是否可用**。dsh 強在本機直接診斷（summary 路徑拼法、`wmctrl` 抓 class），privileged/home 編輯交由用戶本機 terminal；opencode 場次受 `NoNewPrivs` 限制只能 user mode，並補上「AppImage 免 FUSE 啟動仍要保留 `APPIMAGE` 才能用內建更新」這個關鍵修正——**兩份文件合起來才是完整鏈**：dsh 提供 system mode 的 flathub summary／`/etc/environment`／dock `StartupWMClass`，opencode 提供 user mode 與 AppImage 更新器（問題 4）。

### DSH 主機（Windows）：pwsh7 wrapper 的接缝拆分（2026-12-26）

DSH（DeepSeek Harness）作為第二个 host 部署同一個 MSI 7.6.11 + `pwsh7-wrapper-v1` 栈——**次要補充**，opencode 仍是主要 host（本 pack README 的 `"shell"` 串接）。實測於 2026-12-26（DSH web GUI、Windows 10 zh-TW Big5、profile overlay `patchReload: live`）。完整文件：[packs/pwsh7/DSH.md](packs/pwsh7/DSH.md)（CHANGELOG `2.6.7-docs-1`）。

核心结论——「opencode 的 wrapper 配置是否適用 DSH」的答案是**按接缝拆分**，wrapper 只適用其中一個：

- **非互動 `pwsh` 工具**（`pwsh-sandbox` → `dsh-pwsh-local`，管線 stdio，`-Command <ENCODING_PREAMBLE + cmd>`）：**不需要** wrapper——DSH 自帶 `ENCODING_PREAMBLE` 每命令钉死 UTF-8，且 .NET 對 redirected stdout 預設即 UTF-8（實測子 pwsh 管線上下文回報 `utf-8`；本 repo 測到 950/big5 只發生在真 console）→ `pwshPath` 直指 MSI exe（本就是 DSH 解析第一候選，显式配置只是去掉環境依賴）。
- **互動終端機**（`dsh-api-terminal-controller` → PTY；opencode `"shell"` 的 DSH 同構映射）：**需要** wrapper——真 Big5 console 下 7.6.11 `-NoProfile` 回報 950，瀏覽器終端機模擬器按 UTF-8 解 → 亂碼；wrapper 的 `chcp 65001` + UTF-8（不重定向 stdio、PTY 安全、argv 保真、exit code 透傳）正是修復 → `shell.path` 指 wrapper。

教訓（可移植）：**判斷 wrapper 該不該放在某接缝，看該接缝的 stdio 是真 console 還是 pipe**——真 console 才受 code page（950/65001）影響，需要 chcp；pipe 上下文的編碼由寫入端（`ENCODING_PREAMBLE`／.NET redirected 預設）決定，wrapper 只剩 chcp 子行程與行程跳轉的成本。DSH 升级後需重驗此拆分（見 DSH.md Caveats）。

## 目前 Pin（外部來源）

- `ppt-master` → `hugohe3/ppt-master@v8.2.0`（`ppt-master-skill-v8.2.0.zip`；runtime 文件 3.10–3.14）
- `archify` → `tt-a1i/archify@v3.4.0`
- `playwright-mcp` → microsoft/playwright-mcp，`@playwright/mcp@0.0.88`
- `codebase-memory-mcp` → DeusData/codebase-memory-mcp，`codebase-memory-mcp@0.13.0`
- `pwsh7` → **官方 PowerShell 7.6.11 LTS**（[上游 releases](https://github.com/PowerShell/PowerShell/releases/tag/v7.6.11) 的 `PowerShell-7.6.11-win-x64.msi`，手動安裝；支援至 2028-11-14；下一個 LTS 出現時啟動升級評估；本 repo 不再託管 PowerShell 安裝檔，只保留 wrapper release `pwsh7-wrapper-v1`）；`installMode: semi-manual`（半手動安裝）
- `token-monitor` → `Javis603/token-monitor@v0.114.0`（`external-tool`；`installMode: manual` 完全手動安裝；2026-12-25 上游發布，維護者手動預先升級後於 2026-12-26 主機驗證 registry `DisplayVersion 0.114.0`、exe `FileVersion`/`ProductVersion` `0.114.0`、程序運行中；完整 artifact 證據仍為 `v0.60.0`／`v0.61.0`）
- （已移除）`token-usage` → 原 `ramtinJ95/opencode-tokenscope@1.8.1`，2.0.12 移除（僅適用 OpenCode v1）

## 發布與驗證

- **2026-12-26 退役**：`pwsh7-v7.4.6`、`pwsh7-v7.4.22`、`pwsh7-v7.6.10` 三個自託管 release 的全部資產與 release record、tag 已從 GitHub 與 Forgejo 兩邊刪除（不再提供 `pwsh7-*-win-x64.zip`、`.sha256`、`.md5`、`.txt`、舊 wrapper exe；下方 2026-09～11 的發布記錄僅保留為歷史）。
- **`pwsh7-wrapper-v1` 已於 2026-12-26 發布**：GitHub 與 Forgejo 皆有此 release（tag `pwsh7-wrapper-v1`），僅含 `pwsh-utf8-wrapper.exe`（5,632 bytes，SHA-256 `53B7E50FD5B0CA017006F47AEB6A271211ABAED842734C8627991AF412894B97`）與 `.sha256`；發布前已完成 UTF-8／CJK 輸出、引號與反斜線參數保真、exit code、PATH 回退、缺 pwsh 錯誤、OpenCode shell 驗證。
- （歷史）`pwsh7-v7.4.6` 已更新：單一 fix 版 `pwsh-utf8-wrapper.exe`（5,120 bytes，SHA256 `906AA017CDE4F36DB2BC5D3C38C976E76035E0E40703DB30D81F4F5F7F9FB8F0`，見 `packs/pwsh7/README.md`）。
- **`release/pwsh7-v7.4.6` 已於 2026-09-24 同步到 Forgejo**：GitHub 與 Forgejo 皆有此 release，name／body 與 5 個資產（`pwsh-utf8-wrapper.exe` 5,120、`pwsh7-7.4.6-win-x64.zip` 111,172,647、`.md5` 59、`.sha256` 91、`.txt` 348 bytes）逐項相同；tag `pwsh7-v7.4.6` → `a39efd6` 兩邊一致。上傳前已驗證來源資產雜湊（zip SHA256 `44D6870B9FBC5376A7E541E4B2268AC97A9C7ABE438B91F5B3102452413A3713`、MD5 `A618D8B18F4B09AA5A317E4CA96B8133`）。此 release 的下載連結在 `packs/pwsh7/README.md` 中仍指 GitHub，Forgejo 為鏡像。同次亦修正該 release 的 body：原文有 **3 處字面 `` `n ``**（原意為換行；GitHub 原文即如此），已於 **GitHub 與 Forgejo 兩邊同時**改為真正的換行（body `823` → `820` bytes，兩邊仍逐字元相同）。
- `pwsh7-v7.6.10` 已於 2026-11-20 發布：GitHub 與 Forgejo 皆有此 release，tag `pwsh7-v7.6.10` → `c74d90e`；兩邊各 5 個資產（`pwsh7-7.6.10-win-x64.zip` 109,626,781、`pwsh-utf8-wrapper.exe` 5,120、`.md5` 58、`.sha256` 90、`.txt` 462 bytes）。
- `pwsh7-v7.4.22` 已於 2026-11-20 發布：GitHub 與 Forgejo 皆有此 release，tag `pwsh7-v7.4.22` → `1c875b0`；兩邊各 5 個資產（`pwsh7-7.4.22-win-x64.zip` 115,207,909、`pwsh-utf8-wrapper.exe` 5,120、`.md5` 58、`.sha256` 90、`.txt` 462 bytes）。
- `v2.3.2` 已於 2026-11-20 發布：GitHub 與 Forgejo 皆有 `v2.3.2` release（notes 取自本文件同版 CHANGELOG 條目），annotated tag `v2.3.2` → `ab6166e`（tag object `750df64`），兩邊 remote 的 `refs/heads/main` 與 tag 一致。
- `v2.0.16` 已於 2026-09-23 發布：GitHub 與 Forgejo 皆有 `v2.0.16` release（notes 取自 CHANGELOG 2.0.16），annotated tag `v2.0.16` → `05c8aeb`，三方 tag 一致。
- `v2.0.15` 已於 2026-09-23 發布：GitHub 與 Forgejo 皆有 `v2.0.15` release（notes 取自 CHANGELOG 2.0.15），annotated tag `v2.0.15` → `b830984`，三方 tag 一致。
- `v2.0.14` 已於 2026-09-23 發布：GitHub 與 Forgejo 皆有 `v2.0.14` release（notes 取自 CHANGELOG 2.0.14），annotated tag `v2.0.14` → `54e8bd2`，三方 tag 一致。
- `v2.0.12` 已於 2026-09-22 發布：GitHub 與 Forgejo 皆有 `v2.0.12` release（notes 取自 CHANGELOG 2.0.12），annotated tag `v2.0.12` → `2d39145`，三方 tag 一致。
- 變更流程慣例：改動時同步更新 `VERSION`、`manifest/packs.json`、`CHANGELOG.md`、相關 README / Pack 文件。
- 憑證：GitHub 與 Forgejo token 存於 `~/.git-credentials`（600），不入 repo、不寫入任何追蹤檔案。Forgejo 條目為 `http://<token>@<forgejo-host>` 形式（token 40 字元、單一 token 無使用者名），`origin` 指向 GitHub、`forgejo` 指向區網 Forgejo（實際主機位址不寫入本文件，見規則 6）。
- **推送能力不對稱（2026-09-24 更正）**：Ubuntu 桌面工作機只能推 GitHub `origin`，**不具 Forgejo 存取能力**。2026-09-23 在該機完成的 `token-monitor` Ubuntu 驗證系列 commit 因此只到達 GitHub（`origin/main` = `fdee7f1`），Forgejo 停在 `a61758f`；2026-09-24 由具 Forgejo 存取權的主機補推 `a61758f..fdee7f1` 後三方才一致。**在該機完成 commit 之後不得直接宣稱「三方一致」**：本文件「三方同步」列只有在 `git ls-remote forgejo refs/heads/main` 也等於本地 `main` 時才成立。

## Ubuntu desktop 實測經驗（2026-09-23）

於 Ubuntu 24.04.5 LTS（x86_64、glibc 2.39、X11 `DISPLAY=:0`）工作機實測。該主機為**受限主機**：`grep NoNewPrivs /proc/self/status` → `NoNewPrivs: 1`，setuid 提權（含 `sudo`、`fusermount`）失效。

### (a) Packs 範圍：Token Monitor 在此主機的實際安裝路徑

| 觀察 | 證據 |
|---|---|
| `sudo` 不可用 → 無法安裝 `libfuse2` | `sudo: The "no new privileges" flag is set, which prevents sudo from running as root.`；Ubuntu 24.04 的套件名為 **`libfuse2t64`** |
| 系統無 FUSE 2 函式庫 | `ldconfig -p \| grep libfuse.so.2` 無結果（僅有 `libfuse3`） |
| 自備使用者版 `libfuse.so.2`（deb 解到 `~/.local/lib/fuse2/`）仍無法掛載 | `fusermount: mount failed: Operation not permitted`；`/dev/fuse` 為 `crw-rw-rw-`、`fusermount3` 為 setuid root，但在 `NoNewPrivs` 下均無效 |
| 改用 **`APPIMAGE_EXTRACT_AND_RUN=1` + 真實 AppImage**（免 FUSE） | 成功：程序位於 `/tmp/appimage_extracted_*`、`xwininfo` 視窗 `"Token Monitor"` `340x650`、內附 `@tokscale/cli-linux-x64-gnu` 回報 OpenCode `messages: 141`（非零）、`collector-anchor.json` today 5,240,366 tokens／$0.0721（與畫面一致） |
| 內建更新器與「自動下載更新」開關 | 純解壓樹：`APPIMAGE` 不存在（`/proc/<pid>/environ` 2790 項可讀、0 命中）→ 檢查失敗、開關灰色不可勾；extract-and-run：檢查成功（`Update for version 0.61.0 is not available …`）、`settings.json` `lastCheckedAt` 由 `null` → 有值 |
| 完整性 | size `155094683`、sha512 `IHy/Qg4O…cg==`，皆與 `latest-linux.yml` 相符 |

結論：在受限主機上無法 FUSE 掛載，正確做法是 runtime 內建的 **`APPIMAGE_EXTRACT_AND_RUN=1`**（免 FUSE 且保留 `APPIMAGE`）；**純解壓樹 `--appimage-extract` 會停用內建更新與自動下載開關**，本節先前「唯一可行路徑」的說法已據此修正。此經驗已寫入 README 的「Ubuntu desktop（實測注意事項）」與 `packs/token-monitor/compatibility.md` 的 Linux Notes。

驗證技巧：GTK4 應用在 X11 下直接擷取會得到全黑畫面，需 `GSK_RENDERER=cairo`（必要時加 `LIBGL_ALWAYS_SOFTWARE=1`）；Electron 應用（如 Token Monitor）不受影響。

### (b) Flatpak user 模式與 Gear Lever（opencode 場次；system mode 對照見 `linux-flatpak-deploy`）

> 本節為 opencode（遠端、受限主機）的 user-mode 實測；system mode 的 flathub summary 修復、`XDG_DATA_DIRS` 選單與 AppImage 圖示修正見 [packs/linux-flatpak-deploy/](packs/linux-flatpak-deploy/README.md)。

- **前提**：`bubblewrap 0.9.0` 已安裝，`unshare -U` 與 `unshare -rm` 均成功；但 `sudo` 因 `NoNewPrivs` 不可用 → 由 deb 解出 `flatpak`／`libostree-1-1` 至 `~/.local/flatpak-env/`，以 `~/.local/bin/flatpak` 包裝檔提供（`LD_LIBRARY_PATH`／`XDG_DATA_DIRS`／`GI_TYPELIB_PATH`）。**僅能 `--user`**，`/var/lib/flatpak` 不存在。
- **驗證**：`flatpak --version` → `1.14.6`；`remote-add flathub` 成功；`remote-ls`／`remote-info` 正常；`install --no-deps` 完成並出現在 `flatpak --user list`。
- **速度**：flathub CDN 實測約 **25 MB/s**（同機 GitHub Releases 僅 50–90 KB/s）。Gear Lever `it.mijorus.gearlever` `4.6.2`（app 11.6 MB ＋ `org.gnome.Platform//50` 419.7 MB ＋ GL／codecs／theme）**67 秒**完成；`xwininfo` 視窗 `"Gear lever"` `750x750` 正常渲染（zh-TW 介面）。
- **限制**：無 `xdg-desktop-portal` → `org.freedesktop.portal.Flatpak was not provided by any .service files`（核心功能不受影響）；GTK4 擷取需 `GSK_RENDERER=cairo`。

### (c) Token Monitor 走 AppImageLauncher（Ubuntu 26.04.1 + Wayland 場次，2026-09-23）

> 與 (a) 不同主機：本節是 **Ubuntu 26.04.1 desktop（GNOME Wayland、glibc 2.43、AppImageLauncher 已安裝）**，`sudo` **可用**（用戶自備），走 **AppImageLauncher + `libfuse2t64`** 的 FUSE 路線（非 (a) 的受限主機 extract-and-run）。

| 項目 | 實測結果 |
|---|---|
| OS / session | Ubuntu 26.04.1 LTS（Resolute Raccoon）、x86_64、glibc 2.43、`XDG_SESSION_TYPE=wayland` |
| AppImageLauncher | `3.0.0-beta-2`；`appimagelauncherd` active；`binfmt_misc` `appimage-type2` 已註冊 |
| 前置 | `sudo apt-get install -y libfuse2t64` → `libfuse.so.2` 就緒（`/usr/bin/fusermount` 已是指向 `fusermount3` 的 symlink） |
| 下載 | GitHub Releases 直連僅約 **54 KB/s**；改用鏡像 `gh-proxy.com` 續傳約 **1.7–3.3 MB/s**（sha512 以官方 `latest-linux.yml` 驗證） |
| 完整性 | size `155094683`、sha512 `IHy/Qg4O…cg==` 相符 |
| 執行 | 經 AppImageLauncher 整合（`~/.local/share/applications/appimagekit_*-Token_Monitor.desktop`）；真 AppImage FUSE 掛載 `/tmp/.mount_Token-*/token-monitor`；**原生 Wayland** |
| 引擎 | 內附 `@tokscale/cli-linux-x64-gnu` 4.17.0 `clients` → OpenCode `messages: 131`（非零） |
| 錨值 | `collector-anchor.json` today `11,957,528` tokens／`$0.1244`（全為 `opencode`）；`session-usage-archive.sqlite` 41 筆 |
| 內建更新器 | **可用**：`settings.json` `appUpdate.lastCheckedAt` 有值（`2026-09-23T15:18:28Z`）→ 證實 `APPIMAGE` 可見（(a) 的純解壓樹做不到） |
| 圖示 | 問題 3b 兩層修法同樣適用；**dock 立即生效、grid 需重新登入／重開機**（Wayland 無法 `Alt+F2 r`） |
| 快速 CLI 驗證 | `APPIMAGELAUNCHER_DISABLE=1 ./App.AppImage --appimage-version`（回 runtime 版本 `effcebc`），避免提早跳出整合對話框 |

結論：桌面主機（`sudo` 可用、FUSE 可用）走 AppImageLauncher 是最佳路徑——既是真 AppImage（內建更新可用），又保留桌面選單／dock 整合；與 (a) 的受限主機 extract-and-run 互補。完整證據見 [packs/token-monitor/compatibility.md](packs/token-monitor/compatibility.md#ubuntu-desktop-wayland-appimagelauncher-evidence) 與 [packs/linux-flatpak-deploy/README.md](packs/linux-flatpak-deploy/README.md)〈問題 3b-3〉。

### 後續建議

- 若團隊 Ubuntu 主機普遍無 root 或 FUSE 掛載受限，可在下一版把「受限主機路徑」正式寫入 `packs/token-monitor/compatibility.md` 的 Verification Status／Linux Notes（本次僅文件層 README／handoff，**不 bump 版號**）。
- `2.0.16-docs-3` 更新了 `CHANGELOG.md`（新增 docs-3 條目）；仍**未動** `VERSION` 與 `manifest/packs.json`（docs-only，不改變 OpenCode 驗證版本）。

## 終端機窄窗顯示經驗（2026-11-20）

右側檢閱窗的終端機寬度不足時，PowerShell 的表格格式會**從右側開始丟掉欄位**；`Get-ChildItem` 的預設欄位順序是 `Mode, LastWriteTime, Length, Name`，所以 `dir`／`ls` 會看不到 `Name`。

- 這不是 PowerShell 版本或 `pwsh-utf8-wrapper.exe` 的問題，也不是資料遺失；同一指令在較寬的視窗會正常顯示。
- 處理方式（未修改 profile／alias，維持標準 `dir` 行為）：拉寬檢閱窗、降低 App 縮放（目前 `zoomLevel: 1.5`），或改用 `Get-ChildItem | Select-Object Name,Mode,LastWriteTime,Length`（把 `Name` 放第一欄）。
- 決策：不改寫 `dir` alias、不加自訂函式；以視窗寬度處理。

## 待辦 / 注意事項

- **PowerShell LTS 升級追蹤**：目前 pin 為 **7.6.11 LTS**（支援至 2028-11-14；官方 win-x64 MSI 手動安裝，本 repo 不再打包 PowerShell）。下一個 LTS 線發布時啟動升級評估；最遲於 2028-08 中旬（EOL 前 90 天）開始換裝，流程見 `packs/pwsh7/README.md` 的「LTS upgrade policy」。STS（7.7、7.9…）僅在必要修補或功能缺失時採用，並在 CHANGELOG 記錄理由；`7.7.1` 無 MSI，目前不採用。

- **`token-monitor` 已完成 Windows 與 Ubuntu desktop 雙平台驗證**：Windows 10 IoT Enterprise LTSC 2021（無 WSL）通過 portable／NSIS／headless；Ubuntu desktop（x64, X11, glibc）通過 AppImage（`--appimage-extract` 啟動、widget 視窗、OpenCode messages 非零、WSL 回報不存在）。另於 **Ubuntu 26.04.1（GNOME Wayland）以 AppImageLauncher 3.0.0-beta-2 + `libfuse2t64`** 驗證 FUSE 路線（內建更新器可用；dock 圖示立即、grid 需 relogin）。`packs/token-monitor/compatibility.md`（Verification Status 與證據）、`packs/token-monitor/README.md`（Linux 前置條件與安裝段）與本文件 Pin 備註均已更新。macOS 仍為 upstream 支援、未由團隊驗證。
- **2026-09-24 追加團隊回報**：另一台 **Windows 10 Enterprise LTSC 1809（build `17763.9245`）** 以 GitHub Releases 的 **portable `.exe` 免安裝**執行，結果正常；另一台 **Ubuntu 26.04.1 LTS** 以相同 AppImageLauncher 路線可下載並執行 AppImage，該機同時是 **LM Studio** 推論後端——**必須在 LM Studio 開啟 server logging**，否則 `~/.lmstudio/server-logs/` 無內容可解析、Token Monitor 看不到該工具用量。此兩筆為團隊回報（未記錄 app 版本、未取完整證據），已寫入 `packs/token-monitor/compatibility.md`（Verification Status 的 LTSC 1809 列、Wayland 列的兩台機器註記、〈Additional team-reported confirmations〉）與 `packs/token-monitor/README.md`（新增〈Verified Platforms〉與〈Tool-specific prerequisites〉）。
- 推送到開源 GitHub 前先跑 secret scan（`docs/PACK-GUIDE.md` 規則 6）。
- 若新增外部整合，同時更新 manifest pin 與對應 `packs/<id>/compatibility.md`。
- `/teamwork-update-check`（Essential Core）以本 repo `main` 的 manifest raw 網址作為更新比對來源。
- v2 agent frontmatter 的 permission 寫法以官方 Permissions／Agents 文件為準（`permissions` 清單制）；`opencode.ai/config.json` schema 目前仍顯示 v1 `permission` map，屬 schema 滯後，勿以 schema 為依據。
