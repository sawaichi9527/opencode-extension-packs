# Codebase Memory MCP Compatibility

## Upstream Contract

- Release: `v0.13.0`
- Package: `codebase-memory-mcp@0.13.0`
- Runtime requirement: Node.js 18 or newer
- Client: OpenCode local MCP configuration
- Upstream server: `DeusData/codebase-memory-mcp`

## Supported Platforms

- macOS (Apple Silicon, Intel)
- Linux (x86_64, ARM64)
- Windows (x86_64)

## Installation Checks

1. Confirm Node.js 18 or newer and npm/npx are available.
2. Confirm the active `opencode.jsonc` contains a `codebase-memory-mcp` entry under `mcp.servers`.
3. Confirm the package version matches the upstream release.
4. On 0.13.0, keep `"timeout": 30000` on the server entry: the Windows cold start measured ~7.7 s to answer `initialize` (0.12.1: ~8.2 s), and the OpenCode default (5000 ms) kills the process with exit code 255.
5. Restart OpenCode completely.
6. Verify the server starts and the 17 tools are visible via `/mcps`.
7. For UI variant, confirm `localhost:9749` is accessible.

### Verified on Host (Windows 10 LTSC 2021, 2026-12-26)

- Updated the native binary with the official `v0.13.0` `install.ps1 --skip-config` (download of
  `codebase-memory-mcp-windows-amd64.zip` 50,189,003 bytes, checksum verified by the installer).
- `codebase-memory-mcp.exe --version` → `codebase-memory-mcp 0.13.0`; installed binary 352,054,272
  bytes, SHA-256 `CFF0F3E761B3AC63200447F3673BE7F087DE87393C0E671978B22EFB3ECC68DD`.
- MCP stdio probe: `initialize` answered in **7,714 ms**; `tools/list` returned **17** tools
  (`index_repository`, `search_graph`, `query_graph`, `trace_path`, `get_code_snippet`,
  `get_file_outline`, `get_graph_schema`, `compare_graphs`, `get_architecture`, `search_code`,
  `list_projects`, `delete_project`, `index_status`, `check_index_coverage`, `detect_changes`,
  `manage_adr`, `ingest_traces`), server `codebase-memory-mcp` `0.13.0`, no error.
- Host `opencode.jsonc` keeps the explicit binary path and `"timeout": 30000` (still required
  because 7.7 s > OpenCode's 5000 ms default). Existing index was retained; re-index to benefit
  from 0.13.0 accuracy improvements.

## Security Boundaries

- Codebase Memory MCP runs entirely locally — no code leaves the machine.
- No API key or hosted service is required.
- The SQLite database is stored at `~/.cache/codebase-memory-mcp/`.
- The graph UI (if enabled) is served on localhost only.

## Troubleshooting

### MCP server does not start

Check Node.js version, the exact package name/version, `npx` versus `npx.cmd`, and the active `opencode.jsonc`. Restart OpenCode after configuration changes.

### UI not accessible

The graph UI ships with the default runtime set; no environment variable is required. If `CBM_VARIANT=ui` is still set from an older guide, remove it and restart OpenCode.

### Indexing is slow

First-time indexing downloads the native executable and assets. Subsequent indexing uses cached binaries. Check `~/.cache/codebase-memory-mcp/` for cached files.
