# Template Registry — FII_PPT_Template_繁體中文

> 登錄：2026-11-23 · 公司內部版模（繁體中文版） · 消費者：dsh / dsh-ppt-master-wrapper · 用途：引用此版模生成新的 PPTX（Edit Native PPTX 路由）

## 檔資訊

| 項目 | 值 |
|---|---|
| 登錄名 | `FII_PPT_Template_繁體中文` |
| Deck（repo） | `fii_2026_zh_tw` |
| 檔（repo 消費者槽） | `packs/ppt-master/decks/fii_2026_zh_tw/dsh/FII_PPT_Template_繁體中文.pptx` |
| SHA-256 | `d853143d2d13fc04e32ace738ea936e77082e85c642528c444c895cfa03d6ee6`（與 repo 檔一致） |
| 大小 | 4,085,551 bytes |
| 版模來源 | 公司內部版模 · 繁體中文版 · WPS 製檔 |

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
| 1 | 2 | 0 | 0 | 0 | 0 | 封面標題（封面頁） |
| 2 | 5 | 0 | 0 | 0 | 0 | 目錄頁：1. 項目概述… |
| 3 | 7 | 0 | 0 | 0 | 1 | 主標題示例 |
| 4 | 5 | 3 | 0 | 0 | 1 | 頁碼說明頁（1.） |
| 5 | 1 | 0 | 0 | 0 | 0 | 分享 · 合作 · 共荣（結尾頁） |

- Media 檔：7（ppt/media）
- 頁 4 含 3 張圖片（影像版面頁）；同一頁亦為「頁碼設置說明頁」
- 頁 1–5 均留有版模示例/指導文字（封面標題、目錄條目、主標題示例、頁碼說明、分享結語），屬版模放置位說明，**不會成為輸出內容**

## 頁碼規則

| 項目 | 值 |
|---|---|
| 所在頁碼 | `‹#›`（slidenum 欄位），自動隨頁序產生 |
| 總頁碼 | `/N` 為靜態文字；PPT/OOXML 無「總頁數」自動欄位，須一次手動設置 |
| 位置 | 僅版式「標題和內容」（slideLayout3.xml）頁腳 p:sp；slides 無獨立頁碼欄位 |
| 字樣 | `‹#›` 與 `/N`：sz=1000 · 色 `#173367` · 字體 思源黑體 CN Normal（latin/ea） |
| 調整 | 檢視 → 幻燈片母版（第 3 版式「標題和內容」）手動改 N（版模第 4 頁亦有此說明） |

## 調用方式（dsh / dsh-ppt-master-wrapper 消費者）

1. 複製 `dsh/FII_PPT_Template_繁體中文.pptx` 到已安裝 Skill 的 `templates/`（或個人模板層），或直接以 repo 檔導入
2. 導入 round-trip 工作區：`python "<SKILL_DIR>/scripts/pptx_to_svg.py" "<此檔>" -o "projects/fii_tpl_tc_<YYYYMMDD>" --roundtrip --inheritance-mode both`
3. 依 `authoring_summary.json` 做頁計畫（選用/重排/填內容），確認後編輯、导出
4. 原設計存活（母版/版式/未改頁 byte-for-byte 还原）

**狀態**：repo 消費者槽已建（2026-11-23）；round-trip 工作區於首次調用導入。
