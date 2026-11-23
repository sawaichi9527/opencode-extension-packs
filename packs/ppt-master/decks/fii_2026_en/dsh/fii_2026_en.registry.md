# Template Registry — FII_PPT_Template_English

> 登錄：2026-11-23 · 公司內部版模（英文版） · 消費者：dsh / dsh-ppt-master-wrapper · 用途：引用此版模生成新的 PPTX（Edit Native PPTX 路由）

## 檔資訊

| 項目 | 值 |
|---|---|
| 登錄名 | `FII_PPT_Template_English` |
| Deck（repo） | `fii_2026_en` |
| 檔（repo 消費者槽） | `packs/ppt-master/decks/fii_2026_en/dsh/FII_PPT_Template_English.pptx` |
| SHA-256 | `daebd6003ab07683ce93510529c3de974b991c1096cb30b5e440fb17d45660c9`（與 repo 檔一致） |
| 大小 | 3,996,893 bytes |
| 版模來源 | 公司內部版模 · 英文版 · WPS 製檔 |
| 語系 | en-US（rPr `lang="en-US"` / `altLang="zh-CN"`） |

## 規格

| 項目 | 值 |
|---|---|
| 頁面尺寸 | 13.33 × 7.50 in（寬屏 12192000 × 6858000 EMU） |
| 頁數 | 5 |
| 母版（Masters） | 1（主題 `WPS`） |
| 版式（Layouts） | 4：标题幻灯片、自定义版式、标题和内容、节标题 |

## 設計 Tokens（theme1：WPS）

| Token | 值 |
|---|---|
| 前景 dk1 | `#000000` |
| 背景 lt1 | `#FFFFFF` |
| dk2 | `#44546A` |
| lt2 | `#E7E6E6` |
| accent1 | `#4874CB`（藍） |
| accent2 | `#EE822F`（橙） |
| accent3 | `#F2BA02`（黃） |
| accent4 | `#75BD42`（綠） |
| accent5 | `#30C0B4`（青） |
| accent6 | `#E54C5E`（紅） |
| 連結色 | `#0026E5` |
| 字體（major/minor） | Latin `Arial` · 東亞 `微软雅黑` |

另有副主題 `theme2.xml`（Office，字體 等线 Light），未掛主用。

## 頁面 Inventory（5 頁，皆無講稿注記）

| Slide | 文字形體 | 圖片 | 表格 | 圖表 | 置位符 | 首段文字 |
|---|---|---|---|---|---|---|
| 1 | 2 | 0 | 0 | 0 | 0 | 空（版式頁） |
| 2 | 5 | 0 | 0 | 0 | 0 | 空（版式頁） |
| 3 | 6 | 0 | 0 | 0 | 1 | `Main Title-Font Size 30-36 pt` |
| 4 | 5 | 3 | 0 | 0 | 1 | `Main Title-Font Size 30-36 pt` |
| 5 | 1 | 0 | 0 | 0 | 0 | 空（版式頁） |

- Media 檔：7（ppt/media）
- 頁 4 含 3 張圖片（影像版面頁）
- 3–4 頁留有版模指導文字（如標題字號 30–36pt），屬版模放置位說明，**不會成為輸出內容**

## 頁碼規則

| 項目 | 值 |
|---|---|
| 所在页码 | `‹#›`（slidenum 欄位），自動隨頁序產生 |
| 总页码 | `/N` 為靜態文字；PPT/OOXML 無「總頁數」自動欄位，須一次手動設置 |
| 位置 | 僅版式「标题和内容」（slideLayout3.xml）頁腳 p:sp；slides 無獨立页码欄位 |
| 字樣 | `‹#›` 与 `/N`：sz=1000 · 色 `#173367` · 字體 思源黑体 CN Normal（latin/ea） |
| 调整 | 视图 → 幻灯片母版（第 3 版式「标题和内容」）手动改 N（版模第 4 頁亦具此說明） |

## 調用方式（dsh / dsh-ppt-master-wrapper 消費者）

1. 複製 `dsh/FII_PPT_Template_English.pptx` 到已安裝 Skill 的 `templates/`（或個人模板層），或直接以 repo 檔導入
2. 導入 round-trip 工作區：`python "<SKILL_DIR>/scripts/pptx_to_svg.py" "<此檔>" -o "projects/fii_tpl_en_<YYYYMMDD>" --roundtrip --inheritance-mode both`
3. 依 `authoring_summary.json` 做頁計畫（選用/重排/填內容），確認後編輯、导出
4. 原設計存活（母版/版式/未改頁 byte-for-byte 还原）

**狀態**：repo 消費者槽已建（2026-11-23）；round-trip 工作區於首次調用導入。
