# OVER ROLL — Current State

> **Updated**: 2026-05-17
> **Keep under 1500 words. Re-upload to NotebookLM after each milestone.**

---

## Repo State

| Field | Value |
|-------|-------|
| Project name | OVER ROLL (formerly Mistik Kiraathane) |
| Branch | `studio/release-polish-v1` |
| HEAD commit | `11ee983` — "add producer studio orchestration agent" |
| Latest game tag | `v0.9.9` — Visual Design Recovery, MCP verified PASS |
| Owner gate | PENDING — owner sign-off required before v1.0 |
| Unity version | 6000.4.5f1 |
| Active scene | Playtest scene (PlaytestUI) |

### Persistent Dirty Files (do not commit)
- `Packages/packages-lock.json` — Unity auto-modified
- `ProjectSettings/ShaderGraphSettings.asset` — Unity auto-modified
- `Assets/ss_inventory.png`, `Assets/ss_inventory_fresh.png` — diagnostic temp files

### Off-Limits Directories
- `CCGS/` — do not commit, do not delete
- `production/` — do not commit, do not delete

---

## Implemented Systems

### Core Loop
- **Turn progression**: T1–T7 non-boss turns with target curve 8 / 12 / 17 / 23 / 31 / 41 / 53. Formula produces smooth ~30–35% inter-turn growth.
- **Boss cycle**: Boss spawns every 8 turns (T8, T16, …). Boss fail = −2 HP. Boss kill = +20g, +1 HP if HP < 3. Boss target at T8 = **65** (patched v0.5.1; was 82).
- **AP system**: Base **5 AP** per turn (patched v0.8.2; was 4), caps at 8. Carryover accumulates: `min(prev + 5, 8)`. Dice consume AP on roll.
- **HP system**: Starts at 3. Runs end only when HP reaches 0 (no win condition yet — intentional).

### Economy
- **Gold**: Earned per turn, boss kill reward (+20g via `BossData.goldReward`). `GameConstants.GoldBossKill = 30` is dead code — known, no runtime impact, cleanup complete at T2.
- **Market**: Buff offers refresh each Market Phase. [REROLL] costs 1g. [LEVEL UP] costs 15g. Reroll anti-stack: either Rehin Zari OR Coupon gives max −1 cost reduction, not additive.
- **Dice Shop**: 4 dice purchasable. Max 5 dice per run.

### Buff and Face Systems
- **Buffs**: Common and Rare rarities. Passive and Face-typed buffs. Each buff has price, Cap, and tag constraints for equip validation.
- **Face system**: Buffs can be equipped to specific die faces (Any Face, Odd, Even, High, Low). Equip flow is buff-first: select buff → select die → select face.
- **Inventory**: Unequipped purchased buffs sit in inventory. Action buttons drive the equip workflow.

### Global Passive System
- 3 GP slots per run.
- GP market offers 2 offers per refresh.
- GP market **gated until Turn 2** (T1 shows 0 offers — by design, v0.4.2 balance).
- 8 Global Passives implemented with hooks in TurnManager, DiceManager, MarketManager.

### UI Architecture — Three-Column Screen-Based Layout
- **Layout**: Full-screen three-column design. Left column = dice panel. Center column = HUD + roll controls. Right column = controls, detail card, log.
- **Dark palette**: Dark background (approximately #1A1A2E), card surfaces (#16213E), gold accent (#E8C547), red accent (#C94040). No Unity default grey.
- **PlaytestUI entry point**: `PlaytestUIRoot.cs` (5-line shim, delegates to panel classes).
- **10 panel files** under `Assets/Scripts/UI/Playtest/`.
- **5 drawer pages**: Market, Inventory, GlobalPassive, DiceShop, Log.
- **2 Detail panels**: one in main right column, one inside drawer body.
- **Status bar (HUD)**: shows Turn, Phase, Gold, AP, HP, Target, Damage, MktLvl.
- **[?] inspect buttons** on buff/dice rows trigger detail card.
- **Roll animation**: coroutine-based dice roll animation added in v0.9.2.

### Product Rename — OVER ROLL (v1.0 Phase 1 Complete)
- All player-facing UI strings, log messages, and DamageStep descriptions migrated to English across 51 files.
- ScriptableObject display names deferred to Phase 2 (requires Unity editor open).
- Namespace `MistikKiraathane` frozen — Phase 3 rename deferred indefinitely.
- Plan doc: `docs/reports/v100_over_roll_transition_plan.md`.

---

## Current Risks and Open Bugs

| Severity | Issue | Status |
|----------|-------|--------|
| MEDIUM | Mid-roll flash (visual stutter during dice roll animation) | T3 — in progress |
| LOW | No win path: `EndRun(true)` exists but is never called. Runs end HP→0 only. | Intentional for current scope |
| LOW | TMP font fallback warning in console. Cosmetic. | Deferred |

**Resolved since last state doc:**
- `GameConstants.GoldBossKill = 30` dead code — cleanup complete (T2 DONE).
- T7→T8 boss spike (95% bot fail rate) — patched to target 65 at v0.5.1, MCP verified.
- T8 target was 82; now 65 — analytically and MCP-verified PASS.

**No BLOCKER or HIGH bugs open.**

---

## Next Milestone: v1.0 Playtest-Ready

**Goal**: Owner approves v0.9.9 visual design, then ship the first human playtest build.

### Acceptance criteria
1. Owner sign-off on v0.9.9 dark palette + card layout (gate currently PENDING).
2. Mid-roll flash bug resolved (T3 task in progress).
3. Phase 2 of OVER ROLL rename complete: ScriptableObject display names migrated in editor.
4. Run a minimum of 3 full human playtests (HP→0 end condition) and record: turns survived, gold at death, boss encounter outcome (kill/fail), GP slots filled.
5. No new regressions introduced during T3/Phase 2 work.

### What is not in scope for v1.0
- Win condition implementation (EndRun true path) — defer to v1.1.
- Namespace rename (MistikKiraathane → OverRoll) — Phase 3, deferred indefinitely.
- New game content (buffs, passives, dice) — post-playtest balance only.

---

## Tooling

- **NotebookLM**: project long-term memory. Upload design docs and verification reports after each milestone. See `docs/tooling/notebooklm-memory-workflow.md`. MANDATORY pre-flight before any multi-file milestone work.
- **Claude Code**: active session work. Read `docs/current-state.md` at session start, query NotebookLM for history, read source files only as needed.
- **PlaytestUI**: primary in-editor debug interface. No separate test harness required.
- **MCP / script-execute**: runtime reflection for verification. Avoids large source reads.
- **Studio agents**: 12 agents installed at `.claude/agents/`. Restart Claude Code to activate after any agent changes.
