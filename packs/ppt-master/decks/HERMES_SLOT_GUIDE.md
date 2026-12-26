# Hermes Slot Guide — hermes-agent / ppt-master 組合版模

> 適用：未來新增給 `hermes-agent` / `ppt-master` 引用的版模（簡報版模區
> `packs/ppt-master/decks/`）。这份檔是 hermes-agent 側的「補充說明」：請先讀完
> [`decks/README.md`](./README.md) 的「消費者導入（多消費者層）」與「導入方式」，
> 再依本指南補建 hermes 消費層。

## 目的

让未来的 hermes-agent（或 hermes 的 ppt-master 路由）知道如何补充
`hermes/ppt-master` 組合版模，在不破坏現行 opencode / dsh 消費層的前提下扩展。

## 原則（单一源 + 統一索引 + 每消費者薄增量）

- 原生版模（PPTX / SVG 原型 / 設計規範）只存一份，落在 Deck 档案夹本体。
- opencode 消費層（現況，不變）：`templates/*.svg` + `images/` + `decks_index.json`
  （discovery；`page_count=4` = SVG 原型槽數）。
- dsh 消費層：`dsh/` 槽 = 原生 PPTX + `<deck_id>.registry.md`。
- hermes 消費層（本指南）：`hermes/` 槽 = hermes 載體 + `<deck_id>.registry.md`
  （hermes 調用版）。
- 契约本体（`authoring_summary.json`、設計規範、未改頁还原）留在 round-trip
  工作区文件；索引保持紧凑，**不重复整份契约**。

## 前置路由（hermes 側）

1. 读 hermes 的 ppt-master 环境/路由入口（例如 `ppt-master-env` 或等价路由档），确定
   生效 SKILL_DIR 与准备状态，再路由 Edit Native PPTX。
2. Windows 下使用 `python`（不是 `python3`）；确认 python ≥ 3.10。
3. 导入 round-trip 工作区：
   `python "<SKILL_DIR>/scripts/pptx_to_svg.py" "<原生 PPTX>" -o "projects/fii_<語系>_<YYYYMMDD>" --roundtrip --inheritance-mode both`

## 补建 hermes 槽 — 情境 A：既有 FII Deck

三个 FII Deck（`fii_2026_en / fii_2026_zh_cn / fii_2026_zh_tw`）已有 `dsh/` 槽。
若也要让 hermes-agent 可引用：

1. 建立 `decks/<deck_id>/hermes/`。
2. 放 hermes 載體：把该 deck 的原生 PPTX 复制一份到 `hermes/`（槽=獨立消費層載體，
   仿 `dsh/` 槽做法），SHA-256 / 大小应与 deck 本体一致。
3. 建立 `hermes/<deck_id>.registry.md`：仿 `dsh/<deck_id>.registry.md`（档資訊、規格、
   設計 Tokens、页面 Inventory、頁碼規則），仅「調用方式」改為 hermes 側 SKILL_DIR 与
   路由入口；注册档即 hermes 消费层的 discovery。
4. 同步更新 [`decks/README.md`](./README.md)：消费者导入表新增 hermes 行（載体、位置
   `fii_2026_*/hermes/`）、註冊 section 注明 hermes 側 discovery。
5. `CHANGELOG.md` 新增 docs 条目（版本仍维持当前版號、不因 docs 条目升版；当时为 `2.3.2`，段号递增 `docs-<n>`）。
6. 验证并推送（见下方 checklist）。

## 补建 hermes 槽 — 情境 B：全新 hermes 版模（新 Deck）

1. 建立 `decks/<deck_id>/` 本体：至少原生 PPTX + 规格（仿现有 FII deck）；若该 deck
   同时要供 opencode 消费，另建 `templates/*.svg` + `images/` + 并入 `decks_index.json`
   （`page_count=4` 仍指 SVG 原型槽數）。若只供 hermes 消费，不必触碰 `decks_index.json`。
2. 建立 `decks/<deck_id>/hermes/` 槽（情境 A 步骤 2–3）。
3. 同步 README（内容表、消费者导入表、註册 section）与 CHANGELOG。
4. 验证并推送。

## 命名与註册規則

| 項目 | 規則 |
|---|---|
| Deck ID | `<project>_<YYYY>_<lang>`（如 `fii_2026_zh_tw`） |
| 註冊檔 | `hermes/<deck_id>.registry.md`（deck-id 命名副，仿 `dsh/`） |
| opencode index | `decks_index.json`；`page_count` = SVG 原型槽數，**≠ 原生 PPTX 頁數** |
| 註冊檔欄位 | 档資訊（SHA-256、大小）、規格、設計 Tokens、頁面 Inventory、頁碼規則、調用方式（hermes 側） |
| 語系 | `zh_tw`（繁體）、`zh_cn`（简体）、`en`（English），註冊檔语系欄為 `zh-Hant` / `zh-Hans` / `en-US` |

## 頁碼規則提醒

- PPT/OOXML 沒有「總頁數」自動欄位：現况頁 `‹#›`（slidenum）自动随页序，
  总页数 `/N` 为静态文字，须一次手动设置（檢視 → 幻灯片母版，第 3 版式「标题和内容」）。
- 原生 PPTX 实为 **5 页**（封面、目录、内容×2、结尾）；`decks_index.json` 的
  `page_count=4` 是 opencode SVG 原型槽数，两者意义不同，不要误用。

## 验证 checklist（推送前）

1. SHA-256 / 文件大小对合（槽内 PPTX == deck 本体 == 本地源）。
2. `git add` 新槽 + 变更档；commit 使用 repo 既有 author，commit message 注明
   `docs-<n>`。
3. push `main`（使用 repo 的既有推送机制与 PAT）。
4. 远端验证：`raw.githubusercontent.com/.../main/.../hermes/<deck_id>.registry.md`
   应 HTTP 200；GitHub API contents listing 中 slot 文件的 `size` 与本机一致。

## 不要做的事

- 不改 `decks_index.json` 的 opencode 欄位（`page_count=4` 保持；它是 opencode 消費層索引）。
- 不把契约本体塞進索引；索引只做 discovery。
- 目前 `hermes/` 槽尚未建立：**勿複製开放内容到未建立的槽**，除非依情境 A/B 正式补建。
- 不删除或改写 `dsh/` 槽与 `_Archive/` 旧版（仅主要回归旧模板时参照 `_Archive/README.md`）。

**狀態**：此指南登録 2026-11-23，随 `docs-8` 推送进 repo；hermes 槽按情境 A/B 依此补建。
