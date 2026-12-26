# PowerShell 7.6.11 template — global AGENTS.md snippet

Copy the block below into the **global** OpenCode instructions file:

```text
%USERPROFILE%\.config\opencode\AGENTS.md      (Windows)
~/.config/opencode/AGENTS.md                  (WSL / Linux / macOS)
```

OpenCode loads that file for **every session and every working directory**, so the rule applies to all projects on the host — not just one repository. If a project-level `AGENTS.md` still shows `powershell ...` examples, the global rule wins; fix the project copy as well.

---

# OpenCode 全域規則（%USERPROFILE%\.config\opencode\AGENTS.md）

## 適用範圍（全域）

本檔是 OpenCode 的**全域 instructions**，路徑固定在 `%USERPROFILE%\.config\opencode\AGENTS.md`；OpenCode 啟動時不依工作目錄載入它，因此：

- 適用於**所有 session、所有 repo／工作目錄**（本機 Windows 10/11 主機）。
- 與專案層（`<repo>\AGENTS.md`）規則**同時載入**；若專案層有舊寫法（例如範例仍寫 `powershell ...`）與本檔衝突，**以本檔為準**，並請順手在該專案的文件中改正。
- 新增專案或 clone 新 repo 時不需額外設定即生效。

## PowerShell：一律使用 PowerShell 7.6.11，禁止內建 powershell.exe 5.1

**規則**：本機任何 PowerShell 操作（執行腳本、查詢、管線、產出檔案）預設一律使用**官方 PowerShell 7.6.11（MSI 安裝）**；**不得**使用 Windows 內建 `powershell.exe`（Windows PowerShell 5.1）。

- 禁止形式（任何路徑寫法皆同）：`powershell ...`、`powershell.exe ...`、`%SystemRoot%\System32\WindowsPowerShell\v1.0\powershell.exe ...`
- 正確形式（opencode shell 已由 `opencode.jsonc` 的 `shell` 指向 UTF-8 wrapper，一般直接寫指令即可）：

```powershell
# 一般（PATH 上有 pwsh 時）
pwsh -NoProfile -ExecutionPolicy Bypass -File <script.ps1> [args]

# 明確指定官方 MSI 預設安裝路徑（PATH 不確定時）
& "$env:ProgramFiles\PowerShell\7\pwsh.exe" -NoProfile -ExecutionPolicy Bypass -File <script.ps1> [args]
```

- 文件、註解、交接說明中的指令範例，一律寫 `pwsh`，**不要**再寫 `powershell`。

**理由（實測）**：內建 5.1 是 .NET Framework 4.5 且 zh-TW 預設 Big5；執行「UTF-8 無 BOM + 含中文」的 `.ps1` 會解析失敗，例如本機 `tests\validate.ps1`：

```text
At tests\validate.ps1:107 char:73
The string is missing the terminator: ".
CategoryInfo: ParserError
```

同一支腳本以 `pwsh` 執行即 29 通過 / 0 失敗（exit 0）。PowerShell 7.6.11（LTS，.NET 10.0 LTS）提供 UTF-8 主控台與現代語法。

**驗證 PowerShell 7.6.11 生效**：

```powershell
pwsh -NoProfile -Command '$PSVersionTable.PSVersion.ToString(); [Console]::OutputEncoding.WebName'
# 預期：7.6.11 / utf-8
```

**例外處理**：僅在 PowerShell 7 無法執行、只能用原生 Windows PowerShell 5.1 的情況（例如僅支援 5.1 的舊式模組或行為）才可例外調用原生 5.1；**先說明原因與影響並取得使用者同意**，不得默默退回 5.1。能改寫成 PowerShell 7 相容者（例如改以 `pwsh` 執行同一支腳本、或修正腳本編碼/語法）優先。

## 安裝來源

- **Windows 版本要求**：Windows 10/11 內建只有 PowerShell 5.1 → **必須**安裝官方 PowerShell 7.6.11（LTS）替代；若主機上的 `pwsh` **不存在或版本低於 7.6.11**，同樣要**安裝/升級為 7.6.11**。目前不採用 `7.7.x`（STS，且 7.7.1 未提供 MSI）。
- **安裝模式（半手動）**：OpenCode 提供官方 GitHub Releases 連結；使用者手動下載並安裝最新 PowerShell 版本（目前建議 `PowerShell-7.6.11-win-x64.msi` LTS）；安裝完成後由 OpenCode 接手後續 UTF-8 wrapper 與路徑串接部署流程。
- **官方下載**：[PowerShell/PowerShell releases](https://github.com/PowerShell/PowerShell/releases/tag/v7.6.11) 的 `PowerShell-7.6.11-win-x64.msi`（手動下載安裝；本 repo 不託管 PowerShell 安裝檔）。
- Pack 文件：`packs/pwsh7/README.md`（本 repository）；可直接複製的全域規則模板：`packs/pwsh7/templates/global-AGENTS.md`
- 實體：`C:\Program Files\PowerShell\7\pwsh.exe`（官方 MSI 預設安裝路徑）
- UTF-8 wrapper（仍需保留：7.6.11 在 Big5 主控台 `-NoProfile` 預設仍為 big5）：`%USERPROFILE%\.config\opencode\pwsh-utf8-wrapper.exe`（`opencode.jsonc` 的 `shell` 指向此檔；release `pwsh7-wrapper-v1`）
- 路徑解析順序：官方 MSI 預設路徑 `%ProgramFiles%\PowerShell\7\pwsh.exe` → PATH 上的 `pwsh`（舊 `%USERPROFILE%\.config\opencode\pwsh7\` 可攜路徑已退役）
