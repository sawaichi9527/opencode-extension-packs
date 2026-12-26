using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
class Program {
    // Windows 命令列引號規則（CommandLineToArgvW 反向）：將單一 argv 元素重新 quote，
    // 讓子程序再解析後能取得完全相同的 argv。雙引號、空白、反斜線全保真。
    static string QuoteForCommandLine(string arg) {
        if (arg.Length == 0) return "\"\"";
        bool needQuote = false;
        foreach (char c in arg) {
            if (c == ' ' || c == '\t' || c == '"') { needQuote = true; break; }
        }
        if (!needQuote) return arg;
        var sb = new StringBuilder();
        sb.Append('"');
        int backslashes = 0;
        foreach (char c in arg) {
            if (c == '\\') { backslashes++; continue; }
            if (c == '"') {
                sb.Append('\\', backslashes * 2 + 1);
                sb.Append('"');
                backslashes = 0;
                continue;
            }
            sb.Append('\\', backslashes);
            backslashes = 0;
            sb.Append(c);
        }
        if (backslashes > 0) sb.Append('\\', backslashes * 2);
        sb.Append('"');
        return sb.ToString();
    }
    static int Main(string[] args) {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;
        // chcp 65001
        try {
            var chcp = Process.Start(new ProcessStartInfo("chcp", "65001") { UseShellExecute = false, CreateNoWindow = true });
            chcp.WaitForExit();
        } catch {}
        // 路徑解析：官方 MSI 預設安裝路徑 → PATH 上的 pwsh（已退役 %USERPROFILE%\.config\opencode\pwsh7\ 可攜路徑）
        string exe = null;
        string programFiles = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles);
        if (!string.IsNullOrEmpty(programFiles)) {
            string msiExe = Path.Combine(programFiles, @"PowerShell\7\pwsh.exe");
            if (File.Exists(msiExe)) exe = msiExe;
        }
        if (exe == null) exe = "pwsh";
        var parts = new List<string>();
        foreach (string a in args) parts.Add(QuoteForCommandLine(a));
        string arguments = string.Join(" ", parts);
        try {
            ProcessStartInfo psi = new ProcessStartInfo(exe, arguments);
            psi.UseShellExecute = false;
            var p = Process.Start(psi);
            p.WaitForExit();
            return p.ExitCode;
        } catch (System.ComponentModel.Win32Exception) {
            Console.Error.WriteLine("pwsh-utf8-wrapper: cannot start '" + exe + "'. Install official PowerShell 7 (e.g. PowerShell-7.6.11-win-x64.msi from https://github.com/PowerShell/PowerShell/releases) or make 'pwsh' available on PATH.");
            return 9009;
        }
    }
}
