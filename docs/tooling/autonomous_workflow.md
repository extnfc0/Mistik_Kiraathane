# Autonomous Studio Workflow — Mistik Kiraathane

> **Version**: 1.0 (2026-05-16)
> **Applies to**: Claude Code CLI / Desktop App, branch `studio/release-polish-v1`
> **Owner**: Read this once. This is the operating model, not background reading.

---

## 0. What This Document Is

This is the operating model for running autonomous development sessions on Mistik Kiraathane. It defines:
- How sessions start
- What tools to use in what order
- When to stop
- How to hand off cleanly
- How to resume cleanly

It is not generic AI advice. It is a workflow spec for this specific project.

---

## 1. Session Start Order

Every autonomous session must follow these steps before doing any work:

### Step 1 — Read current state (mandatory)

```
Read docs/current-state.md
```

This tells you: verified version, HEAD commit, active systems, open bugs, next milestone. If this file is stale (HEAD commit doesn't match git log), flag it and update it before proceeding.

### Step 2 — Read the handoff (mandatory if it exists)

```
Read docs/reports/AUTONOMOUS_HANDOFF.md
```

If the handoff was written by a previous session, its "Exact Next Prompt" section tells you what to do. Follow it. Do not ignore it.

### Step 3 — Query NotebookLM (mandatory for any non-trivial task)

Before reading any large source docs, ask NotebookLM:

> "What is the current Mistik Kiraathane milestone state and what is the next recommended task?"

Use the registered notebook (`mistik-kiraathane-project-memo`). Session ID may be stale between runs — check with `get_health` if needed.

**Why NotebookLM first**: It synthesizes all milestone docs, design notes, and verification reports in one query. Reading individual `.md` files into context costs tokens for information NotebookLM already has indexed.

### Step 4 — Read only the files you actually need

Do not scan the whole repo. Do not read files "just in case." The files you need for a given task are usually:

| Task type | Files to read |
|-----------|---------------|
| Balance patch | The specific constant's file only (e.g., `GameConstants.cs`) |
| UI change | The specific panel file only (e.g., `PlaytestMarketPanel.cs`) |
| Verification | Use `script-execute` instead of reading source |
| Docs update | `current-state.md` only |
| New feature | Design doc first, then the 1-2 files where the feature attaches |

---

## 2. NotebookLM Usage Rules

### When to use

- At session start (mandatory)
- Before reading any doc longer than 300 lines
- When you need cross-milestone context ("what changed between v0.3 and v0.4.2 regarding GP balance?")
- When you need design intent ("why did we gate GP at T2?")

### When NOT to use

- To check live code state — use `script-execute` or `Grep` instead
- When NotebookLM was just queried and the answer is in context
- For questions about current git state — use `git log` or `git status`

### What NotebookLM does NOT know

NotebookLM only knows what was uploaded to it. Its knowledge lags the codebase. When it conflicts with source code:
- **Trust the source code**
- Note the discrepancy in the session
- Upload the missing docs after the session

### Session ID reuse

Reuse the session ID within a single session for follow-up questions. Start a fresh session at the beginning of each new Claude Code session (the old session may have expired).

Current active session: `ebddf196` (may be stale — call `get_health` to verify).

---

## 3. Source-Reading Rules

### Priority order for understanding a system

1. `script-execute` reflection — fastest, uses live compiled code, zero context cost
2. `Grep` for a specific symbol or pattern — fast, targeted
3. `Read` a specific file section (offset + limit) — use when you need exact code
4. `Read` an entire file — only for small files (<200 lines)
5. Spawn an `Explore` agent — for open-ended searches spanning many files

### Never read speculatively

Do not read a file to "see what's in it." Have a specific question first. Read to answer that question.

### Use script-execute for runtime verification

Instead of reading 10 source files to understand a value chain, use:

```json
{
  "csharpCode": "using MistikKiraathane.Core; public class Script { public static object Main() { return GameConstants.GetTargetScore(8); } }",
  "className": "Script",
  "methodName": "Main"
}
```

Write the JSON to a temp file (`docs/reports/_tmp_script.json`), pass with `--input-file`, delete after use.

---

## 4. Token / Context Guardrails

### Context thresholds

| Context level | Rule |
|---------------|------|
| < 70% | Normal work. Start milestones, read files, write code. |
| ≥ 70% | Do not start a new major milestone. Finish current atomic task only. |
| ≥ 80% | Stop feature work. Wrap current task. Commit if clean. Write handoff. |
| Rate limit warning | Finish current atomic task. Write handoff immediately. Stop. |

### What counts as "atomic"

An atomic task is one that leaves the codebase in a working state if stopped after it:
- Writing a single function
- Updating a single doc file
- Committing a coherent set of changes
- Running and recording a verification

Crossing file boundaries (e.g., changing a constant AND updating all callers AND updating docs) is multi-atomic. Split into separate commits.

### Context hygiene

- Do not re-read files already in context
- Do not spawn agents for tasks you can do directly
- Do not write long intermediate analysis docs — work from conversation context
- If you realize a file is large, use `offset` + `limit` to read only the relevant section

---

## 5. Stop Conditions

Stop the current session and write a handoff if ANY of the following is true:

| Condition | Action |
|-----------|--------|
| Context ≥ 80% | Wrap up, commit clean state, write handoff |
| Rate or token limit likely | Finish current atomic task, write handoff |
| Unity compile error not resolved in 2 attempts | Document error, write handoff, do NOT commit broken code |
| Unity MCP (`unity-mcp-cli`) unavailable | Note failure, switch to docs-only tasks, write handoff |
| NotebookLM unavailable | Continue with source-read fallback; note in handoff |
| Hard blocker in game logic not resolvable without owner input | Document blocker, write handoff |
| Hard guardrail about to be violated | Stop. Write why in handoff. Do not proceed. |

### What "write handoff" means

Update `docs/reports/AUTONOMOUS_HANDOFF.md` with:
1. Current branch and commit
2. What was completed
3. What is incomplete
4. Files changed (committed and uncommitted)
5. Known risks
6. What NOT to touch
7. Unity state needed to resume
8. **The exact copy-paste next prompt** — this is the most important field

---

## 6. Commit Rules

### Commit only coherent completed work

A commit should represent one logical unit:
- A feature is implemented AND compiles AND (if verifiable) verified
- A balance patch is applied AND the constant is correct
- A doc update is complete and accurate

Do not commit "WIP" or "partial" states to the working branch. Use the handoff doc to park incomplete work.

### Commit message format

```
<verb> <subject>

<optional body — one sentence explaining why, not what>

Co-Authored-By: Claude Sonnet 4.6 <noreply@anthropic.com>
```

Verbs: `add`, `fix`, `update`, `remove`, `verify`, `tune`, `refactor`

### Files never to stage

```
Packages/packages-lock.json
ProjectSettings/ShaderGraphSettings.asset
Library/
Temp/
Assets/*.png  (temp diagnostics)
CCGS/
production/
.mcp.json
```

Verify with `git status --short` before every `git add`. Stage only named files.

### Every cycle ends with one of these

- A clean commit on the working branch
- OR an uncommitted handoff report explaining exactly what is pending and why

Never leave a session mid-edit with no handoff.

---

## 7. Handoff Rules

### When to write a handoff

- Before stopping any session (even a clean one)
- After every milestone PASS
- When a blocker is hit

### Required handoff fields

```markdown
1. Current branch + commit
2. What was completed (bullet list)
3. What is incomplete (bullet list with reason)
4. Files changed (committed vs uncommitted)
5. Known risks
6. What NOT to touch
7. Unity open/closed state for resume
8. Exact next prompt (copy-paste block)
9. Current milestone / Next milestone
```

### Exact next prompt rules

The "exact next prompt" block must:
- Be copy-pasteable with no edits
- Include branch name
- Include the last known commit hash
- Include the last known milestone state
- Include the specific task to do next (not vague goals)
- Include the hard guardrails for that task

---

## 8. Branch Rules

### Working branch

All release-polish work goes to `studio/release-polish-v1`. Never commit directly to `main` during autonomous sessions.

### Branch lifecycle

```
main (stable, verified game code)
  └── studio/release-polish-v1  ← active autonomous work
```

When a milestone on the working branch is complete and verified:
1. Owner reviews
2. Owner merges to main (autonomous agent does NOT merge)
3. Update `docs/current-state.md` on main

### Force push

Never. Not under any circumstances.

---

## 9. Cloud / Remote Session Rules

Claude Code running on a cloud workstation or remote machine has the same capabilities as local, with these differences:

### What works the same

- File reads, writes, edits
- Git operations (add, commit, push)
- Unity MCP (`unity-mcp-cli`) if Unity is running on the same machine
- NotebookLM MCP (browser-automated; Chrome must be running on the same machine)

### What does NOT work autonomously

- **Fully autonomous background continuation**: Claude Code does not continue autonomously between sessions without a new user prompt. There is no background daemon mode.
- **Auto-resume after context limit**: When context fills, the session ends. The next session starts fresh — it reads the handoff to know where to continue.
- **Browser-based auth on headless cloud**: NotebookLM MCP requires a visible Chrome window for first-time auth. On a headless cloud machine, auth must be done with a GUI session first, then subsequent sessions can use the saved Chrome profile.

### Correct mental model for cloud

> Each session is a discrete unit of work. The handoff is the link between sessions.
> The workflow is: Read handoff → Do atomic work → Write handoff → Stop.
> Not: Run forever until done.

### Parking safely on a cloud machine

Before ending a cloud session:
1. Complete the current atomic task
2. Commit if the state is clean
3. Write the handoff (`docs/reports/AUTONOMOUS_HANDOFF.md`)
4. Push the branch
5. Close Claude Code

The next session (local or cloud) picks up by reading the handoff.

### Rate limits on cloud

If a rate limit or token cap is hit mid-task:
1. Do not retry the same large operation
2. If code was partially written: revert to last clean state (`git checkout -- <file>`)
3. Write the handoff describing exactly where the partial work stopped
4. Stop

---

## 10. Resume Procedure

To resume from a previous session:

1. Open Claude Code on the project (`D:\UNITY\MistikKiraathane_1`)
2. Paste the "Exact Next Prompt" from `docs/reports/AUTONOMOUS_HANDOFF.md`
3. The prompt is self-contained — it includes branch, commit, state, and task

If the handoff's "exact next prompt" is missing or unclear:
1. Read `docs/current-state.md`
2. Read `docs/reports/STUDIO_PROGRESS.md`
3. Ask NotebookLM for current milestone state
4. Do NOT guess — ask the owner what the next task is

---

## 11. Tool Priority Reference

| Goal | Preferred tool | Fallback |
|------|---------------|---------|
| Understand system state | `script-execute` (runtime reflection) | `Grep` then `Read` |
| Find a symbol or pattern | `Grep` | `Explore` agent |
| Find files by name | `Glob` | — |
| Cross-milestone context | `NotebookLM ask_question` | Read specific milestone doc |
| Unity Editor state | `editor-application-get-state` | — |
| Unity console errors | `console-get-logs` | — |
| Write output file | `Write` tool | — |
| Edit existing file | `Edit` tool (targeted diff) | `Write` (full rewrite) |
| Run shell commands | `PowerShell` (Windows) | `Bash` for POSIX scripts |

---

## 12. Quick Reference — Hard Guardrails

```
NEVER:
  - Commit to main directly
  - Force push
  - Stage Packages/packages-lock.json
  - Stage ProjectSettings/ShaderGraphSettings.asset
  - Commit CCGS/ or production/
  - Modify DamageResolver without a design doc
  - Modify TurnManager phase flow without a design doc
  - Modify RunState schema without a design doc
  - Apply balance changes before playtest data confirms the direction

ALWAYS:
  - Read AUTONOMOUS_HANDOFF.md at session start
  - Query NotebookLM before reading large docs
  - Write handoff before stopping
  - Commit only coherent completed work
  - Push working branch after every commit session
  - Stop at context ≥80%
```
