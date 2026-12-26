# Playwright MCP

This pack is **Optional**. It is listed for user selection and is not installed by default.

Playwright MCP is an upstream MCP server for controlled browser automation. It is not an OpenCode Skill and is not vendored by this repository.

## Official Source

- Repository: <https://github.com/microsoft/playwright-mcp>
- Release: `v0.0.88`
- npm package: `@playwright/mcp@0.0.88`
- License: Apache-2.0

## OpenCode Installation

Add the server under `mcp.servers` in `opencode.jsonc` (OpenCode v2 shape) without replacing other MCP servers:

```json
{
  "mcp": {
    "servers": {
      "playwright": {
        "type": "local",
        "command": [
          "npx",
          "-y",
          "@playwright/mcp@0.0.88"
        ]
      }
    }
  }
}
```

Servers connect automatically in v2; to keep one configured but disconnected, set `"disabled": true` (v2 does not use an `enabled` field).

On Windows, use `npx.cmd` instead of `npx` if the OpenCode runtime cannot resolve the command. Keep the package version pinned for reproducible member environments.

Restart OpenCode, then verify that the Playwright MCP tools are available. Use the `browser-automation` Skill for safe interaction rules; installing this MCP server alone does not authorize login, submission, deletion, publishing, or other side-effectful actions.

## Changes in 0.0.88

- Patch release focused on session isolation and reliability; no new MCP tools or options.
- Preserves the named isolated context during crash recovery, separates HTTP/SSE client output
  directories, and resolves dangling symlinks before the file-access check.

## Update Policy

Review the upstream release and compatibility notes before changing the pinned package version in `manifest/packs.json`. Validate the MCP server after every version change.
