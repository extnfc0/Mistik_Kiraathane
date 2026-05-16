# v0.5 First Real Playtest Plan

> **Created**: 2026-05-16
> **Based on**: v0.4.3 PASS (verified 2026-05-16, commit `8217ddc`)
> **No code changes required** — run v0.4.3 as-is.

---

## 1. Playtest Goals

This is the first structured playtest of Mistik Kiraathane. The primary goal is **data collection, not fun validation**. We are not trying to make the game feel great yet; we are measuring whether the systems we built behave as intended when a human plays them.

### Primary goals
1. **Confirm the run arc** — do runs last long enough to reach the first boss (T8)?
2. **Stress the economy** — is 30g starting gold enough? Do players ever feel gold-starved or gold-flooded?
3. **Validate the boss spike** — does T7→T8 (53→82, +55%) feel like a wall or a challenge?
4. **Measure GP engagement** — are players discovering and using the Global Passive market?
5. **Surface UI confusion** — are there moments where the player does not know what to do next?

### Secondary goals
6. Observe reroll usage patterns — is 1g reroll trivially cheap or appropriately used?
7. Observe dice shop engagement — are players buying second dice before T8?
8. Identify AP starvation moments — are there turns where a player cannot roll?
9. Catch any runtime errors not found in static verification.

---

## 2. Metrics to Collect

Record these for every run. One row per run in the data sheet.

### Per-Run Record Sheet

| Metric | Record |
|--------|--------|
| Run # | 1 / 2 / 3 |
| Final turn reached | Integer (T1 = 1) |
| Death cause | Boss fail / Score fail / Other |
| HP at death | 0 (always) — note HP at T8 approach |
| Gold at T4 | Gold value from status bar |
| Gold at T8 (if reached) | Gold value from status bar |
| Gold at death | Gold value from status bar |
| Boss T8 outcome | Kill / Fail / Not reached |
| Boss T16 outcome | Kill / Fail / Not reached |
| Buffs purchased total | Count |
| GP slots filled at end | 0 / 1 / 2 / 3 |
| Dice purchased | Count and which dice (D8/D12/D20) |
| Rerolls used total | Count |
| Level-up purchased | Yes / No |
| AP starvation turns | Count of turns where player could not roll (AP=0) |
| Face buffs equipped | Count |
| Face equip confusion moment | Yes / No (note what confused) |
| UI moments of confusion | Free text — what was confusing, which screen |
| General feel note | 1-2 sentences |

### Aggregate Targets (collect across all 3 runs)

- Average turns survived
- Boss T8 fail rate (X of 3 runs)
- Average gold at T4
- Average GP slots filled at death
- Total UI confusion moments

---

## 3. Three-Run Test Protocol

Run all 3 sessions back-to-back in the same Unity Play Mode instance (or restart between runs using [NEW RUN]). Use the PlaytestUI — do not modify any code between runs.

### Pre-session setup (once)
1. Open Unity, load Playtest scene.
2. Enter Play Mode. Confirm status bar: `Tur:1 | Faz:MarketPhase | Altın:30 | AP:8/8 | Can:3 | Hedef:8`
3. Open the Log drawer and screenshot the initial state for the record.
4. Have the data sheet open and ready to fill in real time.

### Run 1 — Baseline (play naturally)
- Play as a first-time player would. Make reasonable decisions.
- Do NOT try to die fast or survive as long as possible.
- Purchase at least one buff from the market if gold allows.
- Check the GP market at T2 (open Global drawer, confirm 2 offers appear).
- Attempt the T8 boss.
- Record all metrics at death.

### Run 2 — Economy stress (spend aggressively)
- Spend gold as fast as possible each market phase.
- Buy dice if available and affordable.
- Use Reroll at least twice.
- Attempt at least one Level Up if gold allows.
- Attempt the T8 boss.
- Record all metrics at death.

### Run 3 — Hoard (save gold, minimal purchases)
- Do not buy anything until T4 or later.
- Observe how the game plays with no buffs / upgrades in early turns.
- Test the face equip flow: purchase one face buff and equip it.
- Attempt the T8 boss.
- Record all metrics at death.

### Between runs
- Note any UI moment that required re-reading or caused a pause of > 5 seconds.
- Record whether the [?] inspect button was used and whether the detail card was helpful.
- Note any moment where the player asked "what does this do?" or "how do I do X?"

---

## 4. Pass / Fail Criteria

### System-level PASS/FAIL

| Check | PASS | FAIL |
|-------|------|------|
| Runs reach T8 (first boss) | ≥ 2 of 3 runs | < 2 of 3 runs reach T8 |
| T8 boss feel | Boss feels like a meaningful challenge | Boss feels arbitrary or invisible |
| Boss T8 fail rate | ≤ 67% (≤ 2 of 3) | > 67% (3 of 3 fail T8) |
| Gold at T4 | > 0g in all 3 runs (not broke) | Any run hits 0g before T4 |
| Gold surplus (not flooded) | Can't afford everything — some tradeoffs | Can buy everything with gold to spare every turn |
| GP discovery | Player opens GP drawer and sees offers by T3 | Player never opens GP drawer |
| AP starvation | 0 turns with AP=0 across all 3 runs | Any turn where roll is blocked by AP=0 |
| Face equip flow | Player successfully equips 1 face buff without help | Player cannot figure out equip flow |
| No runtime errors | Zero errors in Console | Any error that blocks gameplay |
| UI comprehension | Player understands the status bar values | Player cannot read HP, Gold, or Target |

### Verdict scale

| Result | Verdict |
|--------|---------|
| All checks PASS | **v0.5 PASS — proceed to v0.6 design** |
| 1–2 checks FAIL (non-blocking) | **v0.5 CONDITIONAL PASS — fix before v0.6** |
| Boss T8 fail rate = 3/3 | **v0.5 PARTIAL FAIL — tune boss target before next session** |
| Any runtime error blocking gameplay | **v0.5 FAIL — fix bug, re-run** |
| Gold hits 0 before T4 in any run | **v0.5 FAIL — economy broken, rebalance** |

---

## 5. Balance Changes to Consider After Data

Do not make any of these changes before the playtest. Only apply after reviewing the data.

### If boss T8 fail rate > 67% (all 3 runs fail)
- Reduce T8 boss target by 10–15% (82 → ~70–74).
- Do not touch the non-boss turn curve.

### If gold at T4 is consistently 0 in all runs
- Increase base gold-per-turn by 2–3g.
- Or reduce Common buff prices by 3–5g across the board.

### If AP starvation occurs
- Increase base AP per turn from 4 to 5, or increase cap from 8 to 10.
- Profile which turn caused starvation before adjusting.

### If reroll is never used
- 1g may be too cheap to feel meaningful, OR players do not understand the button.
- If UI confusion: add a tooltip. If price issue: raise to 2–3g.

### If GP market is never discovered
- Move GP tab to a more prominent position, OR add a first-time hint in the Log.
- Do not change the T2 gate — that is balance, not discoverability.

### If face equip flow causes confusion in 2+ of 3 runs
- Add step text to the Inventory drawer: "1. Select buff. 2. [ZAR'A TAK] or [YUZE TAK]. 3. Select die. 4. Select face."
- This is a UI copy change, not a code change.

### Do NOT adjust based on feel alone
- One bad run is not a data point. Require pattern across 2–3 runs before any change.
- Do not tune the T1–T7 target curve — it was verified correct at v0.4.3.

---

## 6. What NOT to Implement Yet

The following ideas are explicitly deferred until after v0.5 playtest data is collected and reviewed.

| Deferred Feature | Reason |
|------------------|--------|
| Win condition (`EndRun(true)`) | Need run-length data first — the current HP→0 loop may be sufficient for prototype |
| New buff types or rarities | Balance existing 8 buffs before expanding the pool |
| Uncommon rarity tier | Proposed at v0.2 design; still needs a design gate from playtest data |
| T3 boss or mid-boss variant | Boss cycle tuning depends on T8 data first |
| Animated UI transitions | No value until core readability is validated |
| Sound / music | Out of scope for prototype playtests |
| Save / load system | Not needed while running from Unity Play Mode |
| Multiplayer / async | Far out of scope |
| New Global Passives (beyond 8) | Pool is sufficient for 3-run playtest |
| Full dice-face editor | Current face system covers needed test cases |

---

## 7. Owner Review Checklist

Complete this checklist after all 3 runs are finished and the data sheet is filled in.

### Data quality
- [ ] All 3 runs completed (HP reached 0 on each)
- [ ] Per-run record sheet filled for all rows
- [ ] UI confusion moments noted with screen and description
- [ ] At least one screenshot taken at T4 and at death for each run

### System checks
- [ ] T8 boss was reached in at least 2 of 3 runs
- [ ] GP market was opened and observed at T2 in at least 1 run
- [ ] Face buff equip was attempted at least once
- [ ] Log drawer was checked — log entries are readable and correct
- [ ] Detail panel ([?] button) was used at least once

### Verdict
- [ ] Boss T8 fail rate recorded: ___ / 3
- [ ] Gold at T4 recorded for all 3 runs: ___ / ___ / ___
- [ ] AP starvation turns recorded: ___ total across 3 runs
- [ ] UI confusion moments recorded: ___ total
- [ ] Final verdict determined (PASS / CONDITIONAL PASS / FAIL): ___

### Post-playtest actions
- [ ] Data sheet uploaded to NotebookLM with label "v0.5 playtest results"
- [ ] `docs/current-state.md` updated with new HEAD commit and v0.5 verdict
- [ ] If balance changes required: create `docs/reports/v050_balance_patch.md` before touching code
- [ ] If PASS: begin v0.6 design discussion

---

*No code was modified to create this document. All balance values reference v0.4.3 verified codebase.*
