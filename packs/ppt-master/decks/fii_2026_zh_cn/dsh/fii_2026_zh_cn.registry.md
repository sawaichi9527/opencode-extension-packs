# Template Registry — FII_PPT_Template_简体中文

> 登錄：2026-11-23 · 公司內部版模（简体中文版） · 消費者：dsh / dsh-ppt-master-wrapper · 用途：引用此版模生成新的 PPTX（Edit Native PPTX 路由）

## 檔資訊

| 項目 | 值 |
|---|---|
| 登錄名 | `FII_PPT_Template_简体中文` |
| Deck（repo） | `fii_2026_zh_cn` |
| 檔（repo 消費者槽） | `packs/ppt-master/decks/fii_2026_zh_cn/dsh/FII_PPT_Template_简体中文.pptx` |
| SHA-256 | `0ac9ed75efed39bd559482dcf97a959f21e56a3482a906059bc471e34c18e4db`（與 repo 檔一致） |
| 大小 | 4,095,797 bytes |
| 版模來源 | 公司內部版模 · 简体中文版 · WPS 製檔 |

## 規格

| 項目 | 值 |
|---|---|
| 页面尺寸 | 13.33 × 7.50 in（宽屏 12192000 × 6858000 EMU） |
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
| 1 | 2 | 0 | 0 | 0 | 0 | 封面标题（封面頁） |
| 2 | 5 | 0 | 0 | 0 | 0 | 目录页：1. 项目概述… |
| 3 | 7 | 0 | 0 | 0 | 1 | 主标题示例 |
| 4 | 5 | 3 | 0 | 0 | 1 | 页码说明页（1.） |
| 5 | 1 | 0 | 0 | 0 | 0 | 分享 · 合作 · 共荣（结尾页） |

- Media 檔：7（ppt/media）
- 頁 4 含 3 張圖片（影像版面頁）；同一頁亦為「頁碼設置說明頁」
- 頁 1–5 均留有版模示例/指導文字（封面标题、目录条目、主标题示例、页码说明、分享结语），屬版模放置位說明，**不會成為輸出內容**

## 页号规则（頁碼）

| 項目 | 值 |
|---|---|
| 所在页码 | `‹#›`（slidenum 欄位），自動隨頁序產生 |
| 总页码 | `/N` 為靜態文字；PPT/OOXML 無「總頁數」自動欄位，須一次手動設置 |
| 位置 | 僅版式「标题和内容」（slideLayout3.xml）页脚 p:sp；slides 无独立页码栏位 |
| 字樣 | `‹#›` 与 `/N`：sz=1000 · 色 `#173367` · 字體 思源黑体 CN Normal（latin/ea） |
| 调整 | 视图 → 幻灯片母版（第 3 版式「标题和内容」）手动改 N（版模第 4 页也有此說明） |

## 調用方式（dsh / dsh-ppt-master-wrapper 消費者）

1. 複製 `dsh/FII_PPT_Template_简体中文.pptx` 到已安裝 Skill 的 `templates/`（或個人模板層），或直接以 repo 檔導入
2. 導入 round-trip 工作區：`python "<SKILL_DIR>/scripts/pptx_to_svg.py" "<此檔>" -o "projects/fii_tpl_sc_<YYYYMMDD>" --roundtrip --inheritance-mode both`
3. 依 `authoring_summary.json` 做頁計畫（選用/重排/填內容），確認後編輯、导出
4. 原設計存活（母版/版式/未改頁 byte-for-byte 还原）

**狀態**：repo 消費者槽已建（2026-11-23）；round-trip 工作區於首次調用導入。
