@echo off
rem shell-utf8.cmd - opencode backup shell wrapper (cmd entry)
rem Forces UTF-8 (chcp 65001) and forwards to PowerShell 7: official MSI default path -> PATH pwsh
rem Note: opencode.jsonc "shell" must point to an .exe; use this .cmd only for manual cmd /c tests/debug
chcp 65001 > nul 2>&1
set PYTHONIOENCODING=utf-8

if exist "%ProgramFiles%\PowerShell\7\pwsh.exe" (
    "%ProgramFiles%\PowerShell\7\pwsh.exe" -NoLogo %*
    goto :eof
)
pwsh.exe -NoLogo %*
