# FII 2026 Deck Templates

本目錄是團隊自有的 FII 品牌 Deck 模板，隨 `ppt-master` Pack 一起提供，供團隊安裝
PPT Master Skill 後導入使用。它不是上游 `hugohe3/ppt-master` 的內容，也不是第三方
Plugin，因此直接收錄在本 Repository，方便所有成員取得一致的品牌模板。

## 內容（2026 三語系版）

| Deck ID | 語言 | 用途 |
|---|---|---|
| `fii_2026_zh_tw` | 繁體中文 | 企業內部報告、客戶提案、專案匯報、年度總結 |
| `fii_2026_zh_cn` | 简体中文 | 企业内部报告、客户提案、项目汇报、年度总结 |
| `fii_2026_en` | English | Internal reports, client proposals, project updates, annual summaries |

三個版本共用同一套視覺與版式（封面、目錄、內容、結尾），只差在語言與字型堆疊；
皆為 1280×720（`ppt169`）、主色 `#173367`。

## 退役版本（`_Archive/`）

`_Archive/fii_2026_bright/` 與 `_Archive/fii_2026_dark/` 是 2026 舊版（亮色／暗色），
已由上述三語系版本取代，**不再列入 `decks_index.json`**。保留僅供歷史追溯與舊簡報
對照；除非明確需要舊版，不要複製到已安裝 Skill。

## Workspace 結構

- `templates/design_spec.md`：Deck 的設計規範（色彩、字型、頁面容納表、素材）
- `templates/01_cover.svg`、`02_toc.svg`、`03_content.svg`、`04_ending.svg`：完整 SVG 原型與 slot 定義
- `images/`：背景圖與 FII 標誌

## 頁碼自動化（總頁數）

PowerPoint 只有「目前頁」`slidenum` 欄位，沒有「總頁數」欄位。本模板因此把目前頁匯出成
真正的 `slidenum` 欄位，總頁數 `/N` 則放在 `Title and Content` Layout 的
`layout-page-total`（`data-pptx-page-total="true"`）。三個地方會自動維護它：

| 情境 | 機制 |
|---|---|
| `svg_to_pptx.py` 匯出 | FII page-total patch 在匯出時把 `/N` 寫成實際頁數 |
| 既有 PPTX 或原始 upstream 腳本 | `python scripts/sync_page_totals.py <deck.pptx>`（本 Pack 鏡像：`tools/sync_page_totals.py`）；同步總頁數並把頁碼 placeholder 對齊到 `/N` 的 top/height |
| PowerPoint 內新增／刪除頁面 | `addins/FII_PageTotals.ppam` 在新增頁、儲存、放映前、視窗切換時更新 |

安裝增益集（Windows）：

```powershell
pwsh -NoProfile -ExecutionPolicy Bypass -File .\addins\install_page_totals.ps1
```

安裝後重啟 PowerPoint，新增一頁就會看到 `3/4` 變成 `4/5`，不需要進母片手改。
細節與移除方式見 [`addins/README.md`](../addins/README.md)；同步腳本用法見
[`tools/sync_page_totals.py`](../tools/sync_page_totals.py)。

## 消費者導入（多消費者層）

同一份 FII 版模可被不同 PPT-Master 消費者引用；採用「单一源 + 統一索引 + 每消費者薄增量」：
原生版模與註冊檔只存一份並放進 repo 簡報版模區（`packs/ppt-master/decks/`），各消費者層只放
它的載體與薄差異，不重複整份契約（契约本体留在 round-trip 工作区文件）。

| 消費者 | 載體（薄增量） | 位置 |
|---|---|---|
| `opencode` / `ppt-master` Skill | SVG 原型 + `design_spec.md` + `images/`（現況，不變） | `fii_2026_*/templates/`、`fii_2026_*/images/` |
| `dsh` / `dsh-ppt-master-wrapper` | 原生 PPTX + 註冊檔（`*.registry.md`） | `fii_2026_*/dsh/` |
| `hermes-agent` / `ppt-master`（預留） | 待建（載體與註冊檔仿 `dsh/` 槽） | 未來 `fii_2026_*/hermes/` |

統一索引：
- `decks_index.json` 是 opencode 消費者層的 discovery（`page_count` = SVG 原型槽數 = 4）。
- dsh 消費者層的 discovery 是各自 `dsh/<deck_id>.registry.md`（規格、設計 Tokens、頁碼規則、
  調用方式）；索引保持紧凑，不重複整份契约。

`_Archive/` 舊版不屬上述消費層，無註冊檔。

## 導入方式

安裝 PPT Master Skill 後，將需要的語系 Deck 複製到已安裝 Skill 的 `templates/decks/`
（或個人模板層 `templates/local/decks/`，見下方說明）：

### Windows PowerShell

```powershell
$decks = "$env:USERPROFILE\.config\opencode\skills\ppt-master\templates\decks"
New-Item -ItemType Directory -Force $decks | Out-Null
Copy-Item ".\decks\fii_2026_zh_tw" $decks -Recurse -Force
Copy-Item ".\decks\fii_2026_zh_cn" $decks -Recurse -Force
Copy-Item ".\decks\fii_2026_en" $decks -Recurse -Force
Copy-Item ".\decks\decks_index.json" $decks -Force
```

### WSL / Ubuntu / macOS

```bash
decks="$HOME/.config/opencode/skills/ppt-master/templates/decks"
mkdir -p "$decks"
cp -r ./decks/fii_2026_zh_tw "$decks/"
cp -r ./decks/fii_2026_zh_cn "$decks/"
cp -r ./decks/fii_2026_en "$decks/"
cp ./decks/decks_index.json "$decks/"
```

若已安裝 Skill 的 `templates/decks/decks_index.json` 已有其他 Deck 記錄，請以 JSON
合併方式加入這三筆，不要直接覆蓋。

> 6.10.0 起另支援 Git-ignored 的個人模板層 `templates/local/<kind>/`（含
> `templates/local/decks/`），內建層與個人層會在記憶體中合併。Skill-only 安裝（非 Git
> checkout）可把團隊 Deck 複製到 `templates/decks/`，或放進 `templates/local/decks/`。
> v8.2.0 仍維持此合併行為；更新 Skill 目錄時請保留 `templates/local/`（團隊 FII Deck 所在）。

> 路徑提醒：已安裝的 Skill 可能在原生 `~/.config/opencode/skills/ppt-master/`，或相容
> `~/.agents/skills/ppt-master/`（`npx skills add -g -a opencode` 的實際落點）或
> `~/.claude/skills/ppt-master/`。上例使用原生路徑，
> 若是用 `npx skills add` 安裝，請把 `decks` 變數改為 `"$HOME/.agents/skills/ppt-master/templates/decks"`。

### dsh / dsh-ppt-master-wrapper 導入

安裝 `dsh-ppt-master-wrapper` Skill 後，將需要的語系原生 PPTX 複製到已安裝 Skill 的
`templates/`（或個人模板層），並以 **Edit Native PPTX** 路由導入 round-trip 工作區：

```powershell
$skill = "$env:USERPROFILE\.dsh\profiles\web\node_modules\dsh-ppt-master-wrapper\skills\ppt-master"
Copy-Item ".\decks\fii_2026_zh_tw\dsh\FII_PPT_Template_繁體中文.pptx" "$skill\templates" -Force
```

導入 round-trip：

```text
python "<SKILL_DIR>/scripts/pptx_to_svg.py" "<已複製的 PPTX>" -o "projects/fii_tpl_<語系>_<YYYYMMDD>" --roundtrip --inheritance-mode both
```

每語系 `dsh/` 槽內有：原生 PPTX（`FII_PPT_Template_*.pptx`，SHA-256 見註冊檔）+ 註冊檔
`<deck_id>.registry.md`（規格、設計 Tokens、頁碼規則、調用方式）。註冊檔即 dsh 側的
discovery（對應 opencode 的 `decks_index.json`），契约本体留在 round-trip 工作区文件。

> 頁數提醒：原生 PPTX 實為 **5 頁**（封面、目录、內容×2、結尾）；`decks_index.json` 的
> `page_count=4` 是 opencode 的 SVG 原型槽數（封面/目录/內容/結尾 4 張），兩者意義不同，
> 不要誤用。总頁數 `/N` 須一次手動設置（檢視 → 幻灯片母版，第 3 版式「标题和内容」），
> 詳見各註冊檔「頁碼規則」。

### hermes-agent / ppt-master（預留）

未来新增 `hermes-agent`/`ppt-master` 引用時，會在每個 Deck 建立 `hermes/` 槽（載體格式與註冊檔
仿 `dsh/` 槽），並同步更新本 README 與註冊檔。目前該槽位尚未建立，勿複製開放內容到未建立的槽。
**hermes-agent 補充說明見 [`HERMES_SLOT_GUIDE.md`](./HERMES_SLOT_GUIDE.md)**：情境 A（既有 FII
Deck 補建 hermes 槽）與情境 B（全新 hermes 版模）步驟、命名/註冊規則、頁碼提醒、驗證 checklist
與「不要做」清单都在該檔，新版模照它補建。

## 註冊

`decks_index.json` 是 **opencode 消費層** 的 discovery 來源（格式與 PPT Master
`templates/decks/decks_index.json` 一致）。新增或修改 Deck 時必須同步更新此索引。
dsh 消費層的 discovery 在各自 `dsh/<deck_id>.registry.md`，新增語系時同步建立註冊檔。
`_Archive/` 內的舊版不註冊。
