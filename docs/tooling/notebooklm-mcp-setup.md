# NotebookLM MCP Setup — Mistik Kiraathane

> **Platform**: Windows 11 + Claude Code CLI / Desktop App
> **Package**: `notebooklm-mcp` v2.0.0 (npx, no global install required)
> **Status**: Config created locally. **Auth requires one manual step** — see §4.

---

## 1. What This Sets Up

`notebooklm-mcp` is a Model Context Protocol server that lets Claude Code query a NotebookLM notebook directly using tools like `ask_question`, `add_notebook`, and `select_notebook`. It automates the NotebookLM web UI via a persistent headless Chrome profile, so auth only needs to happen once.

For Mistik Kiraathane, this means Claude Code can ask questions like:
> "What were the GP balance changes at v0.4.2 and why?"

…and get an answer from the project's NotebookLM notebook, instead of re-reading all milestone memory files from scratch every session.

---

## 2. Package Chosen

**Method: `npx notebooklm-mcp` (no global install)**

| Option | Why chosen / rejected |
|--------|----------------------|
| `npx notebooklm-mcp` ✅ | Node v24 already installed; npx resolves the package on first run; no PATH changes needed |
| `npm install -g notebooklm-mcp` | Works but requires global npm write; npx is cleaner for tooling |
| `uv`-based install | `uv` is not installed on this machine |

Verified working:
```
npx notebooklm-mcp  →  NotebookLM MCP Server v2.0.0 ✅ MCP Server connected via stdio
```

---

## 3. Install Commands

No install needed — npx fetches the package automatically. But to pre-cache it:

```bash
npx notebooklm-mcp --version
```

To install globally (optional, makes startup faster):

```bash
npm install -g notebooklm-mcp
```

If using global install, change `.mcp.json` `command` from `npx` to `notebooklm-mcp` and replace `args` with `[]`.

---

## 4. Auth Steps (Required — One-Time Manual Step)

`notebooklm-mcp` uses a persistent Chrome profile to hold your Google session. Auth opens a real browser window — it cannot be done headlessly or autonomously.

### Step 1 — Confirm `.mcp.json` is in place

The file `D:\UNITY\MistikKiraathane_1\.mcp.json` must exist with this content
(it is gitignored — recreate it locally if lost):

```json
{
  "mcpServers": {
    "notebooklm": {
      "command": "npx",
      "args": ["-y", "notebooklm-mcp"],
      "type": "stdio"
    }
  }
}
```

### Step 2 — Restart Claude Code

After creating `.mcp.json`, restart the Claude Code CLI or desktop app so it picks up the new MCP server. You should see `notebooklm` appear in the active MCP server list.

### Step 3 — Run `setup_auth` via Claude Code

In a Claude Code session, type:

```
! npx notebooklm-mcp
```

Then ask Claude Code to call the `setup_auth` tool. This opens a visible Chrome window to `notebooklm.google.com`. Log in with the Google account that owns the Mistik Kiraathane project notebook. Close the window after login completes — the session is saved to the Chrome profile automatically.

Alternatively, if the notebooklm MCP server is active in Claude Code, say:
> "Call setup_auth on the notebooklm MCP server."

### Step 4 — Verify auth

After auth, ask Claude Code:
> "Call get_health on notebooklm."

Expected response includes `auth_status: "authenticated"` or equivalent.

**Chrome profile location (where auth is stored):**
```
C:\Users\emir_\AppData\Local\notebooklm-mcp\Data\chrome_profile\
```

This directory is local-only and must never be committed.

---

## 5. Claude Code Config Location

### Project-level MCP server config
```
D:\UNITY\MistikKiraathane_1\.mcp.json   ← gitignored, local only
```

### Project-level Claude Code settings
```
D:\UNITY\MistikKiraathane_1\.claude\settings.local.json
```

`settings.local.json` already has `"enableAllProjectMcpServers": true`, so `.mcp.json` servers are loaded automatically — no manual entry in `enabledMcpjsonServers` is needed.

### notebooklm-mcp data directories (local, never commit)
```
C:\Users\emir_\AppData\Local\notebooklm-mcp\Data\
  chrome_profile\        ← Google auth session
  library.json           ← registered notebooks (notebook URLs, IDs)

C:\Users\emir_\AppData\Roaming\notebooklm-mcp\Config\
  (server config overrides, if any)
```

---

## 6. How to Query the Mistik Kiraathane Project Memory Notebook

### Step A — Register the notebook (one-time, after auth)

Get the URL of your NotebookLM notebook (looks like `https://notebooklm.google.com/notebook/abc123`).

Ask Claude Code:
> "Call add_notebook on notebooklm with name='Mistik Kiraathane' and url='YOUR_NOTEBOOK_URL'."

Then set it as the active default:
> "Call select_notebook on notebooklm with the id returned by add_notebook."

### Step B — Query in any session

Once a notebook is registered and selected, ask Claude Code:
> "Call ask_question on notebooklm: 'What were the GP balance changes at v0.4.2?'"

Or in natural language during a session:
> "Query notebooklm: what is the current buff rarity model and why was Uncommon introduced?"

### Available tools (20 total)

| Tool | Purpose |
|------|---------|
| `ask_question` | Main query tool — sends a question to the active notebook via Gemini 2.5 |
| `add_notebook` | Register a notebook URL in the local library |
| `select_notebook` | Set the active default notebook |
| `list_notebooks` | Show all registered notebooks |
| `get_notebook` | Get metadata for one notebook |
| `add_source` | Ingest a new source into a notebook |
| `setup_auth` | Open browser for first-time Google login |
| `re_auth` | Switch Google account or fix broken auth |
| `get_health` | Check server and auth status |
| `list_sessions` / `close_session` | Manage browser sessions |

---

## 7. Security Rules

| Rule | Detail |
|------|--------|
| `.mcp.json` is gitignored | Contains no secrets, but gitignoring is correct — local paths differ per machine |
| Chrome profile must never be committed | Contains Google session cookies — treat like a password file |
| `library.json` must never be committed | Contains notebook URLs which may be private |
| No API keys required | `notebooklm-mcp` uses browser auth, not an API key |
| Do NOT upload to NotebookLM | Secrets, `.env` files, credentials, `CCGS/`, `production/`, player data |
| NotebookLM answers are read-only memory | Always verify against live source code before acting on a NotebookLM answer |
| If NotebookLM answer conflicts with source code | Trust the source code — update the NotebookLM source and note the discrepancy |

---

## 8. Files That Must Never Be Committed

```
.mcp.json                                              ← gitignored ✓
C:\Users\emir_\AppData\Local\notebooklm-mcp\Data\     ← local data, not in repo
C:\Users\emir_\AppData\Roaming\notebooklm-mcp\        ← local config, not in repo
```

Verify `.mcp.json` is gitignored:
```bash
git check-ignore -v .mcp.json
# Expected: .gitignore:XX:.mcp.json   .mcp.json
```

---

## 9. Troubleshooting

### "0 notebooks" after setup_auth

Auth succeeded but no notebook registered. Run `add_notebook` with the notebook URL.

### Browser opens but login fails / loops

Run `re_auth` to clear the broken session. If that fails:
1. Delete `C:\Users\emir_\AppData\Local\notebooklm-mcp\Data\chrome_profile\`
2. Run `setup_auth` again.

### npx takes too long on first run

npx downloads the package cache on first use. Install globally to avoid:
```bash
npm install -g notebooklm-mcp
```

### MCP server not appearing in Claude Code

1. Confirm `.mcp.json` exists at `D:\UNITY\MistikKiraathane_1\.mcp.json`
2. Confirm `"enableAllProjectMcpServers": true` in `.claude\settings.local.json`
3. Restart Claude Code fully (not just a new session tab)

### `ask_question` returns "notebook not found"

The active notebook was not set. Run `list_notebooks` to see registered notebooks, then `select_notebook` with the correct id.

### Auth expires between sessions

The Chrome profile is persistent — auth normally survives restarts. If it expires, run `re_auth`.

---

## 10. Fallback Workflow (If MCP Cannot Be Configured)

If the notebooklm MCP server cannot be set up (auth blocked, package unavailable, no browser access):

**Manual NotebookLM workflow:**

1. Open `https://notebooklm.google.com` in a browser.
2. Open the Mistik Kiraathane project memory notebook.
3. Ask your question in the NotebookLM chat interface.
4. Copy the answer.
5. Paste it into the Claude Code session as context before starting the task:
   > "Here is NotebookLM context: [paste here]. Now, [your actual task]."

This adds ~200–400 tokens per query but requires no tooling setup. Use it as the default until MCP auth is completed.

**When to use the fallback:**
- First session before auth is done
- If the Chrome profile is corrupted
- On a machine where notebooklm-mcp cannot run (e.g., restricted environment)

---

## 11. Current Status (as of 2026-05-16)

| Item | Status |
|------|--------|
| `notebooklm-mcp` v2.0.0 installed | ✅ Available via npx |
| Server starts and connects via stdio | ✅ Verified |
| `.mcp.json` created locally | ✅ Created (gitignored) |
| Google auth completed | ⏳ **Requires manual step — see §4** |
| Mistik Kiraathane notebook registered | ⏳ After auth + user provides notebook URL |
| Direct `ask_question` query verified | ⏳ After notebook registered |

**Next action for the user**: follow §4 Steps 2–4 to complete auth, then §6 Step A to register the notebook.

---

## 12. Verified Working Setup (2026-05-16)

Full end-to-end verification completed in-session on 2026-05-16.

| Item | Status |
|------|--------|
| `setup_auth` completed | ✅ Auth succeeded (54 s, cookies persisted) |
| Notebook registered | ✅ "Mistik Kiraathane Project Memory" (`mistik-kiraathane-project-memo`) |
| Notebook selected as default | ✅ `select_notebook` confirmed |
| `ask_question` verified | ✅ Direct query returned grounded v0.4.3 + v0.5 summary |
| Session ID | `ebddf196` (live at time of verification) |

### Security reminders

- **Do NOT commit cookies or auth data.** The Chrome profile at `C:\Users\emir_\AppData\Local\notebooklm-mcp\Data\chrome_profile\` contains Google session cookies — treat like a password file. It is local-only and never in the repo.
- **`.mcp.json` stays local and gitignored.** Confirm with `git check-ignore -v .mcp.json` if unsure. Never stage or commit it.

### Usage rule

> **Ask NotebookLM before reading large docs.**
> If a question can be answered by the project memory notebook (design decisions, milestone specs, balance history), call `ask_question` first rather than reading all milestone `.md` files into context. This saves tokens and keeps answers grounded on the full source set.
