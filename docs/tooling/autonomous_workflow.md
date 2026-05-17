# Autonomous Studio Workflow — OVER ROLL

> **Version**: 2.0 (2026-05-18)
> **Applies to**: Claude Code CLI / Desktop App, branch `studio/release-polish-v1`
> **Owner**: Read this once. This is the operating model, not background reading.
> **Breaking change from v1.0**: STRICT SOURCE ACCESS MODE is now mandatory. Source fallback on NotebookLM failure is no longer permitted.

---

## 0. What This Document Is

This is the operating model for running autonomous development sessions on OVER ROLL. It defines:
- How sessions start
- What tools to use in what order
- When to stop
- How to hand off cleanly
- How to resume cleanly

It is not generic AI advice. It is a workflow spec for this specific project.

---

## 1. Session Start Order

Every autonomous session must follow these steps before doing any work:

### Step 1 — NotebookLM pre-flight (mandatory, always first)

```
get_health → authenticated: true
ask_question("What is the current OVER ROLL sprint status and next task?")
```

If `authenticated: false` or `ask_question` fails:
- Kill stale MCP Chrome processes (see §2.3)
- Retry once
- If still failing: write `BLOCKED_NOTEBOOKLM.md` and **stop**. Do not fall back to source reading.

### Step 2 — Read handoff (mandatory if it exists)

```
Read docs/reports/AUTONOMOUS_HANDOFF.md
```

If the handoff was written by a previous session, follow its "next steps" section. Do not ignore it.

### Step 3 — Producer declares allowed file list

Before any agent reads any source file, the Producer must explicitly list which files are permitted for this session and why. Post this list as the session's **file budget declaration**:

```
FILE BUDGET: <tiny|medium|large>
ALLOWED FILES:
  - path/to/file.cs — reason
  - path/to/other.cs — reason
JUSTIFICATION (large only): <one sentence>
```

No file may be read that is not on this list. Agents must not self-authorize file reads.

### Step 4 — Read only declared files

Agents read only the files in the declared list. If a task requires additional files, the Producer must update the list first.

---

## 2. STRICT SOURCE ACCESS MODE

This section defines mandatory constraints on all source file access during autonomous sessions.

### 2.1 NotebookLM is the primary knowledge source

NotebookLM must be queried before any source file is opened for non-trivial context. "Non-trivial" means anything beyond a single targeted symbol lookup.

**The rule**: If you need to understand a system, ask NotebookLM first. Read source only to verify or implement what NotebookLM confirmed.

### 2.2 Repo files are locked by default

No source file (`.cs`, `.md`, `.json`, `.asset`) is readable without explicit Producer authorization. The Producer declares the file list before any agent reads anything.

**Exceptions (self-authorized, no Producer list required):**
- `git log`, `git status`, `git diff` — shell commands, not file reads
- `docs/current-state.md` — always readable at session start
- `docs/reports/AUTONOMOUS_HANDOFF.md` — always readable at session start

### 2.3 No broad scans

Forbidden:
- `Glob("**/*.cs")` or any wildcard spanning more than one directory
- `Grep` across the entire repo without a specific symbol target
- Spawning an Explore agent to "look around"
- Reading a file to "understand the codebase structure"

Permitted:
- `Glob` with a specific known path pattern (e.g., `Assets/Scripts/UI/Playtest/*.cs`)
- `Grep` for a named symbol in a named directory
- `Read` a file that is on the declared list

### 2.4 No duplicate reads across agents

Each declared file may be read by exactly one agent per session. If multiple agents need the same file, one reads it and passes the relevant excerpt in the task brief. The Producer is responsible for ensuring no two agents are given the same file to read.

### 2.5 File budget limits

| Task size | Max files | Notes |
|-----------|-----------|-------|
| Tiny fix (1-2 line change, dead code removal, doc update) | 3 | No justification needed |
| Medium task (feature addition, panel change, balance patch) | 6 | No justification needed |
| Large UI milestone (multi-panel architectural change) | 10 | Written justification required in budget declaration |

Exceeding the budget requires Producer to pause, re-evaluate scope, and either split into sub-tasks or write a justification before proceeding.

### 2.6 NotebookLM failure = stop

If NotebookLM fails and cannot be recovered:
1. Write `BLOCKED_NOTEBOOKLM.md` with failure details
2. Do not read source files as a substitute for NotebookLM context
3. Stop the session
4. The next session starts with NotebookLM recovery (see §2.7)

**Why**: Source-based context accumulates fast and degrades precision. NotebookLM is the designed primary knowledge layer. Bypassing it produces drift.

### 2.7 Chrome lock recovery (before writing BLOCKED)

Before writing BLOCKED, attempt Chrome lock recovery:

```powershell
Get-WmiObject Win32_Process -Filter "name='chrome.exe'" | Where-Object { $_.CommandLine -like "*notebooklm-mcp*" } | ForEach-Object { Stop-Process -Id $_.ProcessId -Force -ErrorAction SilentlyContinue }
```

Then retry `ask_question`. Only write BLOCKED if this also fails.

---

## 3. NotebookLM Usage Rules

### When to use

- At session start (mandatory — see §1)
- Before reading any doc longer than 300 lines
- When you need cross-milestone context ("what changed between v0.3 and v0.4.2 regarding GP balance?")
- When you need design intent ("why did we gate GP at T2?")

### When NOT to use

- To check live code state — use `script-execute` or `Grep` instead
- When NotebookLM was just queried and the answer is in context
- For questions about current git state — use `git log` or `git status`

### What NotebookLM does NOT know

NotebookLM only knows what was uploaded to it. Its knowledge lags the codebase. When it conflicts with source code:
- Trust the source code
- Note the discrepancy in the session
- Upload the missing docs after the session

### Session ID reuse

Reuse the session ID within a single session for follow-up questions. Start a fresh session at the beginning of each new Claude Code session.

---

## 4. Source-Reading Rules

### Priority order for understanding a system

1. `NotebookLM ask_question` — highest priority, zero file cost, session-aware
2. `script-execute` reflection — live compiled code, zero context cost
3. `Grep` for a specific symbol or pattern — fast, targeted (must be on allowed list)
4. `Read` a specific file section (offset + limit) — use when you need exact code (must be on allowed list)
5. `Read` an entire file — only for small files (<200 lines), must be on allowed list

### Never read speculatively

Do not read a file to "see what's in it." Have a specific question first. Read to answer that question.

### Use script-execute for runtime verification

Instead of reading 10 source files to understand a value chain:

```json
{
  "csharpCode": "using MistikKiraathane.Core; public class Script { public static object Main() { return GameConstants.GetTargetScore(8); } }",
  "className": "Script",
  "methodName": "Main"
}
```

---

## 5. Token / Context Guardrails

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

### Context hygiene

- Do not re-read files already in context
- Do not spawn agents for tasks you can do directly
- Do not write long intermediate analysis docs — work from conversation context
- If you realize a file is large, use `offset` + `limit` to read only the relevant section

---

## 6. Stop Conditions

Stop the current session and write a handoff if ANY of the following is true:

| Condition | Action |
|-----------|--------|
| Context ≥ 80% | Wrap up, commit clean state, write handoff |
| Rate or token limit likely | Finish current atomic task, write handoff |
| Unity compile error not resolved in 2 attempts | Document error, write handoff, do NOT commit broken code |
| Unity MCP (`unity-mcp-cli`) unavailable | Note failure, switch to docs-only tasks, write handoff |
| **NotebookLM unavailable** | **Attempt Chrome lock recovery (§2.7). If still failing: write BLOCKED_NOTEBOOKLM.md and STOP. Do not read source files as fallback.** |
| Hard blocker in game logic not resolvable without owner input | Document blocker, write handoff |
| File budget exceeded without justification | Pause, split task or write justification, do not proceed |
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
8. The exact copy-paste next prompt

---

## 7. Session Report Requirements

Every session that completes non-trivial work must produce a final report covering:

| Field | Required |
|-------|----------|
| NotebookLM query success (yes/no + session ID) | Mandatory |
| Allowed files declared (Producer list) | Mandatory |
| Files actually read (by which agent) | Mandatory |
| File budget declared vs used | Mandatory |
| Budget exceeded? | Mandatory (yes/no + justification if yes) |
| Agents used | Mandatory |
| Commit hash | Mandatory |
| Push result | Mandatory |

This report goes in the session's final AUTONOMOUS_HANDOFF.md update or STUDIO_PROGRESS.md entry.

---

## 8. Commit Rules

### Commit only coherent completed work

A commit should represent one logical unit:
- A feature is implemented AND compiles AND (if verifiable) verified
- A balance patch is applied AND the constant is correct
- A doc update is complete and accurate

Do not commit "WIP" or "partial" states to the working branch.

### Commit message format

```
<verb> <subject>

<optional body — one sentence explaining why, not what>

Co-Authored-By: Claude Sonnet 4.6 <noreply@anthropic.com>
```

Verbs: `add`, `fix`, `update`, `remove`, `verify`, `tune`, `refactor`, `enforce`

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

---

## 9. Handoff Rules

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
8. Session report (§7 fields)
9. Exact next prompt (copy-paste block)
10. Current milestone / Next milestone
```

---

## 10. Branch Rules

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

## 11. Cloud / Remote Session Rules

### What works the same

- File reads, writes, edits
- Git operations (add, commit, push)
- Unity MCP (`unity-mcp-cli`) if Unity is running on the same machine
- NotebookLM MCP (browser-automated; Chrome must be running on the same machine)

### What does NOT work autonomously

- Fully autonomous background continuation — each session needs a new user prompt
- Auto-resume after context limit — the next session reads the handoff to resume
- Browser-based auth on headless cloud — NotebookLM MCP requires a visible Chrome window for first-time auth

### Correct mental model

> Each session is a discrete unit of work. The handoff is the link between sessions.
> Workflow: Read handoff → Declare file budget → Do atomic work → Write handoff → Stop.

---

## 12. Resume Procedure

To resume from a previous session:

1. Open Claude Code on the project
2. NotebookLM pre-flight (§1, Step 1)
3. Read `docs/reports/AUTONOMOUS_HANDOFF.md`
4. Reproduce the Producer's file budget declaration from the handoff
5. Proceed from the handoff's "exact next prompt"

If the handoff's "exact next prompt" is missing or unclear:
1. Read `docs/current-state.md`
2. Read `docs/reports/STUDIO_PROGRESS.md`
3. Ask NotebookLM for current milestone state
4. Do NOT guess — ask the owner what the next task is

---

## 13. Tool Priority Reference

| Goal | Preferred tool | Fallback |
|------|----------------|---------|
| Cross-milestone context | `NotebookLM ask_question` | None — required |
| Understand system state | `script-execute` (runtime reflection) | `Grep` then `Read` (if on allowed list) |
| Find a symbol or pattern | `Grep` (named dir only) | `Read` section (if on allowed list) |
| Find files by name | `Glob` (specific path) | — |
| Unity Editor state | `editor-application-get-state` | — |
| Unity console errors | `console-get-logs` | — |
| Write output file | `Write` tool | — |
| Edit existing file | `Edit` tool (targeted diff) | `Write` (full rewrite) |
| Run shell commands | `PowerShell` (Windows) | `Bash` for POSIX scripts |

---

## 14. Quick Reference — Hard Guardrails

```
NEVER:
  - Commit to main directly
  - Force push
  - Stage Packages/packages-lock.json
  - Stage ProjectSettings/ShaderGraphSettings.asset
  - Commit CCGS/ or production/
  - Read a source file not on the Producer's declared list
  - Scan the repo broadly (wildcard Glob, whole-repo Grep)
  - Let two agents read the same file in the same session
  - Continue working after NotebookLM fails (Chrome lock recovery excepted)
  - Exceed the file budget without written justification
  - Modify DamageResolver without a design doc
  - Modify TurnManager phase flow without a design doc
  - Modify RunState schema without a design doc
  - Apply balance changes before playtest data confirms the direction

ALWAYS:
  - Run NotebookLM pre-flight before any non-trivial work
  - Declare the file budget before any agent reads source
  - Read AUTONOMOUS_HANDOFF.md at session start
  - Write handoff before stopping
  - Commit only coherent completed work
  - Push working branch after every commit session
  - Stop at context ≥80%
  - Include §7 session report fields in final handoff or progress entry
```
