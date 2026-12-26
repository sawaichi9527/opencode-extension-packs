# Codebase Memory MCP

This pack is **Optional**. It is listed for user selection and is not installed by default.

Codebase Memory MCP is an upstream MCP server that indexes codebases into a persistent knowledge graph for structural code analysis. It is not an OpenCode Skill and is not vendored by this repository.

## Official Source

- Repository: <https://github.com/DeusData/codebase-memory-mcp>
- Release: `v0.13.0`
- npm package: `codebase-memory-mcp@0.13.0`
- License: MIT

## What Changed in 0.13.0

- Stabilisation and accuracy release (336 PRs since 0.12.1): `CALLS` edge precision 84.4% → 87.7%
  on the upstream 120-repo benchmark (wrong call edges about −25%), fewer crashes, steadier large
  repositories. 0.13.0 is the current pin; re-index existing projects to pick up the improvements.

## Features

- 162 languages via tree-sitter AST analysis
- Hybrid LSP semantic type resolution for Python, TypeScript, JavaScript, Go, Rust, etc.
- 17 MCP tools: index_repository, search_graph, query_graph, trace_path, get_code_snippet,
  get_file_outline, get_graph_schema, compare_graphs, get_architecture, search_code,
  list_projects, delete_project, index_status, check_index_coverage, detect_changes,
  manage_adr, ingest_traces
- Persistent SQLite-backed knowledge graph at `~/.cache/codebase-memory-mcp/`
- Bundled 3D graph UI at `localhost:9749` (the old `CBM_VARIANT=ui` opt-in is obsolete upstream)

## OpenCode Installation

### Standard (headless)

Add the server under `mcp.servers` in `opencode.jsonc` (OpenCode v2 shape) without replacing other MCP servers:

```json
{
  "mcp": {
    "servers": {
      "codebase-memory-mcp": {
        "type": "local",
        "command": [
          "npx",
          "-y",
          "codebase-memory-mcp@0.13.0"
        ],
        "timeout": 30000
      }
    }
  }
}
```

> **Windows cold start (measured on 0.13.0):** the server needed **7.7 s** to answer `initialize`
> (0.12.1 measured ~8.2 s; allocator + activation). OpenCode's default MCP timeout is 5000 ms, so
> it kills the process (exit code 255) and shows the server as failed. Keep `"timeout": 30000` on
> this entry — the value is milliseconds. The host runs the native binary from
> `%LOCALAPPDATA%\Programs\codebase-memory-mcp\codebase-memory-mcp.exe`; re-run the upstream
> `install.ps1 --skip-config` to update it in place.

Servers connect automatically in v2; to keep one configured but disconnected, set `"disabled": true` (v2 does not use an `enabled` field).

### Graph UI

The graph UI ships with the default runtime set — no extra environment variable is required. If an older guide told you to set `CBM_VARIANT=ui`, remove it; upstream marked that opt-in as obsolete.

On Windows, use `npx.cmd` instead of `npx` if the OpenCode runtime cannot resolve the command.

## Verification

1. Restart OpenCode after configuration changes.
2. Run `/mcps` to verify the server appears with 17 tools.
3. Open `http://localhost:9749` in a browser to view the graph UI.
4. Index a project by saying "Index this project" in a conversation.

## Indexing a Project

Once installed, the server provides tools for code intelligence:

- `index_repository` — Index a repository into the knowledge graph
- `search_graph` — Search for functions, classes, routes, and variables
- `trace_call_path` — Trace callers and callees through the code graph
- `get_architecture` — Get high-level architecture overview
- `detect_changes` — Map git diff to affected symbols and blast radius

## Update Policy

Review the upstream release and compatibility notes before changing the pinned package version in `manifest/packs.json`. Validate the MCP server after every version change.
