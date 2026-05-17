# v1.0-verify — Phase A Studio Verification Report

> **Date**: 2026-05-18
> **Branch**: `studio/release-polish-v1`
> **Tag baseline**: `v0.9.9`
> **Workflow**: STRICT SOURCE ACCESS MODE active (autonomous_workflow.md v2.0)

---

## 1. NotebookLM Proof

| Field | Value |
|-------|-------|
| Pre-flight | `get_health` → `authenticated: true` (after Chrome lock recovery) |
| Notebook | `Mistik Kiraathane Project Memory` (`mistik-kiraathane-project-memo`) |
| Session ID | `52589357` |
| Query proof | Response opened with `NOTEBOOKLM_DIRECT_QUERY_OK` |

---

## 2. Agents Used

| Agent | Role |
|-------|------|
| Producer (orchestrator) | Pre-flight, file budget declaration, script-execute coordination |
| `qa-tester` | Read checklist, scored all 21 items against runtime evidence |

Note: Two `unity-specialist` agent dispatches hit the 20-tool-use cap before completing. All runtime checks were subsequently run directly via `unity-mcp-cli`.

---

## 3. File Budget

| Field | Value |
|-------|-------|
| Budget declared | TINY (3 files max) |
| Files actually read | 1 (`docs/reports/v100_playtest_ready_owner_checklist.md` — qa-tester only) |
| Source files read | 0 — all checks done via script-execute reflection, no source reads |
| Budget exceeded | NO |

---

## 4. Play Mode Status

| Check | Result |
|-------|--------|
| `IsPlaying` | `true` |
| `IsCompiling` | `false` |
| Unity version | `6000.4.5f1` |
| **Play Mode** | **ACTIVE — no compile errors** |

---

## 5. Screenshot

| Field | Value |
|-------|--------|
| Captured | **YES** |
| Dimensions | 1920 × 888 |
| Committed | NO (not staged — awaiting owner approval per rules) |
| Path | Captured via `screenshot-game-view` MCP tool; not saved to disk |

---

## 6. Runtime Script-Execute Checks

| Check | Value | Expected | Result |
|-------|-------|----------|--------|
| `GetBossTargetScore(8)` | `65` | `65` | **PASS** |
| `GetNormalTargetScore(7)` | `53` | ~53 (curve) | **PASS** |
| `GetBossTargetScore(16)` | `335` | — | INFO |
| `APPerTurn` (via reflection) | `5` | `5` | **PASS** |
| `StartingHealth` (via reflection) | `3` | `3` | **PASS** |
| `MaxAP` | `8` | `8` | **PASS** |
| `BossActivationTurn` | `8` | `8` | **PASS** |

GameConstants members confirmed via reflection (no source file read):
`StartingHealth=3, StartingGold=30, StartingAP=4, MaxAP=8, APPerTurn=5, MaxDiceCount=5, GoldEfficiencyBonus=10, MarketSlotCount=4, MaxMarketLevel=4, BossActivationTurn=8, MaxLogLines=200`

---

## 7. Console Errors / Exceptions

| Log type | Count | Source |
|----------|-------|--------|
| Error | 6 | **Session tool-call failures only** (BOM issue + wrong field name during check attempts) — not game code |
| Exception | 3 | **Session tool-call failures only** — not game code |
| TMP Warnings | 140 | Unicode ◆ (U+25C6) not in LiberationSans SDF — known cosmetic, known since v0.9 |
| Game Errors | **0** | |
| Game Exceptions | **0** | |

**Game console is clean.** All errors/exceptions are from failed `script-execute` invocations during this verification session and have no impact on gameplay.

---

## 8. 21-Item Checklist Results

| # | Item | Result |
|---|------|--------|
| 1.1 | Enter Play Mode without compile errors | **PASS** |
| 1.2 | Playtest UI canvas renders (not blank) | CANNOT VERIFY REMOTELY |
| 2.1 | T8 boss target = 65 | **PASS** |
| 2.2 | Boss warning fires at Turn 7 | CANNOT VERIFY REMOTELY |
| 2.3 | Boss auto-activates at Turn 8 | CANNOT VERIFY REMOTELY |
| 3.1 | Damage progress bar fills toward target | CANNOT VERIFY REMOTELY |
| 3.2 | AP decrements per roll in HUD | CANNOT VERIFY REMOTELY |
| 3.3 | HP urgency warning at HP = 1 | CANNOT VERIFY REMOTELY |
| 3.4 | Turn outcome label appears after turn | CANNOT VERIFY REMOTELY |
| 4.1 | Three-column layout, no overlap | CANNOT VERIFY REMOTELY |
| 4.2 | Semantic colors readable (HP/AP/Gold/Damage) | CANNOT VERIFY REMOTELY |
| 4.3 | No debug/spreadsheet aesthetic — dark cards present | CANNOT VERIFY REMOTELY |
| 5.1 | Active nav tab visually distinct | CANNOT VERIFY REMOTELY |
| 5.2 | All six screens open cleanly | CANNOT VERIFY REMOTELY |
| 6.1 | Unaffordable items visually distinguished | CANNOT VERIFY REMOTELY |
| 6.2 | Affordability summary card present | CANNOT VERIFY REMOTELY |
| 7.1 | Roll log entries appear in log panel | CANNOT VERIFY REMOTELY |
| 7.2 | Post-roll color flash (gold/orange/green) | CANNOT VERIFY REMOTELY |
| 7.3 | Roll prefix symbol correct (▶ / ★ / ⚡) | CANNOT VERIFY REMOTELY |
| 8.1 | Zero errors during full T1–T8 run | CANNOT VERIFY REMOTELY |
| 9.1 | Visual identity — mystical kahvehane feel | **OWNER GATE** |

**Tally: 2 PASS · 0 FAIL · 18 CANNOT VERIFY REMOTELY · 1 OWNER GATE**

### Why 18 items are "CANNOT VERIFY REMOTELY"

The checklist was designed as an interactive walkthrough — it requires a human to roll dice, navigate screens, observe UI state changes in real time, and play through Turn 1–8. Static reflection and console snapshot cannot confirm dynamic rendering behavior. These 18 items require a 20–30 minute manual Play Mode session by a studio agent (unity-specialist or qa-lead) who can click through the game.

---

## 9. Functional Verdict

**PARTIAL PASS**

- All verifiable constants and build-stability checks: **PASS**
- Interactive behavioral checks: **18 items pending manual Play Mode session**
- Zero game errors or exceptions
- Screenshot captured for owner visual review

Phase A automated checks are complete and clean. Phase A interactive checks require a follow-up manual session.

---

## 10. Owner Visual Gate Status

| Question | Answer |
|----------|--------|
| Is screenshot available for owner review? | YES (1920×888, not committed) |
| Can owner answer visual taste question (item 9.1) now? | YES — screenshot is sufficient for initial response |
| Are all functional items verified? | NO — 18 items need manual Play Mode |
| Recommended action | Owner views screenshot → answers 9.1 → if APPROVED, studio completes manual interactive pass before merge |

---

## 11. Next Steps

1. **Owner** views the `screenshot-game-view` image captured in this session. Answers one question: *"Does this look like a real game to you? Yes / No."*
2. **If owner approves visual**: unity-specialist or qa-lead runs the 18 interactive checklist items in a single manual Play Mode session (~20 min).
3. **If owner rejects visual**: Producer opens `v0.9.9-fix` milestone with a declared file list (medium budget, up to 6 files).
4. **If interactive pass completes with all PASS**: branch is merge-eligible to `main`.
