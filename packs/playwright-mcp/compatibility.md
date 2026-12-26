# Playwright MCP Compatibility

## Upstream Contract

- Release: `v0.0.88`
- Package: `@playwright/mcp@0.0.88`
- Runtime requirement: Node.js 18 or newer
- Client: OpenCode local MCP configuration
- Upstream server: `microsoft/playwright-mcp`

## Installation Checks

1. Confirm Node.js 18 or newer and npm/npx are available.
2. Confirm the active `opencode.jsonc` contains a `playwright` entry under `mcp.servers`.
3. Confirm the package version is pinned to `0.0.88`.
4. Restart OpenCode completely.
5. Verify the server starts and the browser tools are visible.
6. Use a non-sensitive test page before attempting a real workflow.

## Verified on Host (Windows 10 LTSC 2021, Node.js v24.18.0, 2026-12-26)

- `npx.cmd -y @playwright/mcp@0.0.88 --version` → `Version 0.0.88` (exit 0).
- MCP stdio probe with `npx.cmd -y @playwright/mcp@0.0.88 --headless`: `initialize` answered in
  ~4.0 s via npx (server info `Playwright` `1.67.0-alpha-2026-12-17`), `tools/list` returned 25
  `browser_*` tools, no error.
- Host `opencode.jsonc` `mcp.servers.playwright.command` updated to
  `["npx.cmd", "-y", "@playwright/mcp@0.0.88"]`; OpenCode restart is required for the running app
  to pick up the new pin.

## Security Boundaries

- Playwright MCP is not a security boundary.
- Do not use real user passwords, MFA secrets, or personal data in generic team examples.
- Persistent browser profiles may retain logged-in state; prefer `--isolated` for test sessions.
- Avoid `--allow-unrestricted-file-access`, broad host allowlists, or remote browser endpoints unless explicitly required and reviewed.
- Confirm before navigation that submits, purchases, publishes, deletes, changes permissions, or uploads data.

## Troubleshooting

### MCP server does not start

Check Node.js, the exact package name/version, `npx` versus `npx.cmd`, and the active `opencode.jsonc`. Restart OpenCode after configuration changes.

### Browser executable is missing

Follow the upstream Playwright installation guidance for the required browser. Do not silently switch to an unpinned package version.
