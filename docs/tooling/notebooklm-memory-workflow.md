# NotebookLM Memory Workflow — Mistik Kiraathane

> **Purpose**: Extreme token optimization for Claude Code sessions.
> NotebookLM holds long-term project memory. Claude Code reads only what changes.

---

## 1. NotebookLM Is the Project Memory

NotebookLM stores the *why* and *history* of design decisions — things that do not change every session and should not be re-read from scratch each time Claude Code opens.

Claude Code's role: read the current codebase state, ask NotebookLM for context that is not derivable from the source tree.

Rule: **If it is in git and it is code, read the file. If it is design history or a prior decision, query NotebookLM.**

---

## 2. Files to Upload to NotebookLM

Upload once; refresh when content changes meaningfully (not on every commit).

### Core design documents
- `Assets/Docs/design_notes.md` — overall game design and concept
- `Assets/Docs/face_system_design.md` — face/buff equip data model and tag rules
- `Assets/Docs/global_passive_design.md` — GP system design and slot rules
- `Assets/Docs/milestone_map.md` — milestone sequence and acceptance criteria

### Verification reports (upload after each verified release)
- `docs/reports/v043_verification.md` — v0.4.3 PASS report
- Future: `docs/reports/v05X_verification.md`, etc.

### Current state snapshot (re-upload when updated)
- `docs/current-state.md` — lightweight session primer; re-upload after each milestone

### Do NOT upload
- Any `.cs` source files (query the live codebase instead)
- `Packages/packages-lock.json` or any Unity-generated files
- `ProjectSettings/` files
- `CCGS/` or `production/` directories
- Any file containing credentials, API keys, or player data

---

## 3. Questions Claude Code Should Ask NotebookLM

Ask NotebookLM for context that spans multiple sessions or milestones. Do not re-derive this from scratch.

### Design history queries
- "What is the current buff rarity model and why was Uncommon introduced?"
- "What were the acceptance criteria for the face system at v0.3?"
- "Why is the GP market gated until Turn 2?"
- "What bugs were found at v0.4.2 and how were they resolved?"

### Balance history queries
- "What were the GP balance changes at v0.4.2 and what was the rationale?"
- "What is the reroll anti-stack rule and why does it exist?"
- "What is the target curve formula and when was it last tuned?"

### Architecture queries
- "How is the PlaytestUI structured — which panels handle which responsibilities?"
- "What is the drawer page architecture and which file is the entry point?"
- "What is the RunState model and which fields does TurnManager own?"

### Risk and known-bug queries
- "What open bugs exist as of the last verification report?"
- "Is GoldBossKill dead code or is it referenced somewhere I missed?"

---

## 4. Files Claude Code Must Read Directly

These change with every feature branch and must never be served from NotebookLM.

### Always read live
- Any `.cs` file being edited or reviewed in the current task
- `Assets/Scripts/Core/GameConstants.cs` — balance values change each patch
- `Assets/Scripts/Core/RunState.cs` — data model evolves with each milestone
- `Assets/Scripts/UI/Playtest/PlaytestUIRoot.cs` — entry point, changes with UI work
- Any `*.asset` or `*.prefab` file being modified

### Read on demand (not every session)
- Other `Assets/Scripts/Core/*.cs` files — read only when the task touches them
- `Assets/Scripts/UI/Playtest/*.cs` panel files — read only the panel relevant to the task

### Never read (stable, not relevant to code tasks)
- `docs/tooling/notebooklm-memory-workflow.md` (this file) — loaded once, referenced by workflow
- `Packages/packages-lock.json`
- `ProjectSettings/` files

---

## 5. Token-Saving Rules

1. **Session start**: read `docs/current-state.md` first (< 1500 words). Do not read full source tree unless the task requires it.
2. **History**: query NotebookLM instead of re-reading old milestone memory files or past verification reports.
3. **Code review**: read only the files the task touches. Do not glob `Assets/Scripts/**/*.cs` for orientation — ask NotebookLM for architecture context instead.
4. **Screenshots**: use `screenshot-game-view` only when pixel-level verification is required. Use text-dump reflection (`script-execute`) for UI state verification — it is faster and cheaper.
5. **Reflection over full reads**: when checking a runtime value, use `script-execute` to return a single string rather than reading large `.cs` files to reason about logic statically.
6. **No redundant reads**: do not re-read a file in the same session after editing it. `Edit`/`Write` tools track file state.
7. **Report size**: verification reports are for NotebookLM upload, not for repeated in-session reads. Write once, upload once, query via NotebookLM thereafter.

---

## 6. Security Rules

- **Never upload** credentials, API keys, OAuth tokens, or player data to NotebookLM.
- **Never upload** `CCGS/` or `production/` directories — these may contain proprietary pipeline configuration.
- **Never upload** Unity package cache files or lock files — they contain third-party package metadata with no design value.
- NotebookLM sources are treated as **read-only memory**. Do not use NotebookLM output as ground truth for code paths — always verify against the live codebase before acting.
- If a NotebookLM answer conflicts with what the source code says, **trust the source code** and flag the discrepancy.

---

## 7. Example Prompts by Role

### Game Lead (design + milestone decisions)
> "Based on the v0.4.3 verification report and the milestone map, what should v0.5 prioritize? Are there any unresolved MEDIUM bugs that should block playtest?"

> "The boss at T8 produces a 55% target spike. Given the design notes on player progression, is this intentional or should we tune the formula?"

### GameDev (implementation tasks)
> "I need to add a fourth GP slot. What is the current GP slot architecture, where is the slot count defined, and what UI panels need to change?"

> "I'm fixing the dead GoldBossKill constant. Which files reference it, and what is the correct value to use from BossData?"

### QA (verification tasks)
> "Prepare a verification checklist for v0.5. Include all systems verified at v0.4.3 plus any new systems added since. List the expected values for the turn curve and boss targets."

> "What is the expected state of the GP market at Turn 1 vs Turn 2? What text should be visible in the GlobalPassive drawer at each turn?"

---

## 8. Session-Start Rule

At the start of every Claude Code session on this project:

1. **Read `docs/current-state.md`** — confirms branch, commit, verified version, active systems, and next milestone. (~1 min, minimal tokens)
2. **Query NotebookLM** for any deeper history the task requires. (Do not read milestone memory files directly unless they are being updated.)
3. **Read only the source files the task touches.** Do not pre-read the full codebase.
4. **Check `git status`** to confirm no unexpected dirty files before starting work.

This sequence replaces the prior habit of reading all `memory/*.md` files at session start. The MEMORY.md index remains as a fallback when NotebookLM is unavailable.
