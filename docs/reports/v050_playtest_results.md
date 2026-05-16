# v0.5 Playtest Results

> **Template created**: 2026-05-16
> **Based on**: v0.5 Playtest Plan (`docs/reports/v050_playtest_plan.md`)
> **Build**: v0.4.3 PASS (commit `8217ddc`) — no code changes between plan and runs
> **Instructions**: Fill in this file during or immediately after each Play Mode run. One run = one column. Do not modify gameplay code between runs.

---

## How to Fill This In

1. Open Unity → load Playtest scene → enter Play Mode.
2. Confirm initial status bar: `Tur:1 | Faz:MarketPhase | Altın:30 | AP:8/8 | Can:3 | Hedef:8`
3. Keep this file open in a text editor alongside Unity.
4. Fill each metric as it happens — do not reconstruct from memory after the run ends.
5. After all 3 runs: fill §4 Aggregates, §5 Bug Log, §6 Balance Notes, §7 Verdict.
6. Upload this completed file to NotebookLM with label "v0.5 playtest results".
7. Update `docs/current-state.md` with the verdict and new HEAD commit.

---

## 1. Per-Run Results Table

| Metric | Run 1 (Baseline) | Run 2 (Economy Stress) | Run 3 (Hoard) |
|--------|-----------------|----------------------|---------------|
| Date / time | | | |
| Final turn reached | | | |
| Death cause | Boss fail / Score fail / Other | Boss fail / Score fail / Other | Boss fail / Score fail / Other |
| HP at T8 approach | | | |
| Gold at T4 | | | |
| Gold at T8 (if reached) | | | |
| Gold at death | | | |
| Boss T8 outcome | Kill / Fail / Not reached | Kill / Fail / Not reached | Kill / Fail / Not reached |
| Boss T16 outcome | Kill / Fail / Not reached | Kill / Fail / Not reached | Kill / Fail / Not reached |
| Buffs purchased total | | | |
| GP slots filled at end | 0 / 1 / 2 / 3 | 0 / 1 / 2 / 3 | 0 / 1 / 2 / 3 |
| Dice purchased | count + type (D8/D12/D20) | count + type (D8/D12/D20) | count + type (D8/D12/D20) |
| Rerolls used total | | | |
| Level-up purchased | Yes / No | Yes / No | Yes / No |
| AP starvation turns | | | |
| Face buffs equipped | | | |
| Face equip confusion | Yes / No — note: | Yes / No — note: | Yes / No — note: |
| [?] inspect used | Yes / No | Yes / No | Yes / No |
| GP drawer opened by T3 | Yes / No | Yes / No | Yes / No |
| UI confusion moments | | | |
| General feel note | | | |

---

## 2. Run Protocol Reminders

| Run | Strategy |
|-----|----------|
| Run 1 — Baseline | Play naturally. Buy at least one buff if gold allows. Check GP drawer at T2. Attempt T8 boss. |
| Run 2 — Economy stress | Spend gold aggressively. Buy dice if affordable. Use Reroll ≥2 times. Attempt Level Up if possible. Attempt T8 boss. |
| Run 3 — Hoard | No purchases until T4+. Equip at least one face buff. Observe no-buff early game. Attempt T8 boss. |

---

## 3. System Pass / Fail Checks

Fill after all 3 runs are complete.

| Check | Threshold | Result | PASS / FAIL |
|-------|-----------|--------|-------------|
| Runs reach T8 (first boss) | ≥ 2 of 3 runs | ___ of 3 | |
| Boss T8 feel | Meaningful challenge, not invisible wall | | |
| Boss T8 fail rate | ≤ 67% (≤ 2 of 3 fail) | ___ of 3 failed | |
| Gold at T4 | > 0g in all 3 runs | ___ / ___ / ___ | |
| Gold surplus | Some tradeoffs — can't buy everything | | |
| GP discovery | Player opens GP drawer, sees offers by T3 | | |
| AP starvation | 0 turns blocked by AP=0 | ___ turns total | |
| Face equip flow | Player equips 1 face buff without help | | |
| No runtime errors | Zero errors in Console | | |
| UI comprehension | Player reads HP, Gold, Target correctly | | |

---

## 4. Aggregate Summary

Fill after all 3 runs.

| Aggregate | Value |
|-----------|-------|
| Average turns survived | |
| Boss T8 fail rate | ___ / 3 |
| Average gold at T4 | |
| Average GP slots filled at death | |
| Total UI confusion moments | |
| Total AP starvation turns | |
| Total runtime errors | |

---

## 5. Bug Log

Record any runtime errors, unexpected behavior, or UI glitches observed during runs. Do not fix anything mid-session — note it here and continue the run.

| Run # | Turn | Description | Severity (HIGH / MEDIUM / LOW) | Console error? |
|-------|------|-------------|-------------------------------|----------------|
| | | | | |
| | | | | |
| | | | | |

**Known pre-existing issues (do not log these as new bugs):**
- `GameConstants.GoldBossKill = 30` is dead code — actual boss kill reward is 20g (from `BossData.goldReward`). No runtime impact.
- TMP font fallback warning in Console. Cosmetic only.

---

## 6. Balance Notes

Fill during and after runs. Only record patterns seen across 2+ runs — single-run anomalies go in the Bug Log, not here.

### Economy
<!-- Gold-at-T4 trend, gold-scarce vs gold-flooded moments, reroll usage patterns -->


### Boss Spike (T7→T8: 53→82, +55%)
<!-- Did T8 feel like a wall or a challenge? Was HP 3 at approach or already damaged? -->


### AP Flow
<!-- Any turns where AP felt scarce? Any turns with leftover AP? Which dice were bought and when? -->


### GP Engagement
<!-- Did players discover the GP drawer? Which passives were purchased? Did the T2 gate feel abrupt? -->


### Reroll Usage
<!-- How often was Reroll used? Did 1g feel trivially cheap or appropriately weighted? -->


### Face Equip Flow
<!-- Any confusion navigating buff-first equip (buff → die → face)? Was the Inventory drawer intuitive? -->


---

## 7. Post-Playtest Action Checklist

### Data quality
- [ ] All 3 runs completed (HP reached 0 on each)
- [ ] Per-run table filled for all rows
- [ ] UI confusion moments noted with screen name and description
- [ ] At least one screenshot taken at T4 and at death for each run

### System checks
- [ ] T8 boss was reached in at least 2 of 3 runs
- [ ] GP market opened and observed at T2 in at least 1 run
- [ ] Face buff equip attempted at least once
- [ ] Log drawer checked — entries readable and correct
- [ ] Detail panel ([?] button) used at least once

### Verdict
- [ ] Boss T8 fail rate recorded: ___ / 3
- [ ] Gold at T4 recorded for all 3 runs: ___ / ___ / ___
- [ ] AP starvation turns recorded: ___ total
- [ ] UI confusion moments recorded: ___ total
- [ ] Final verdict determined (see §8)

### Post-playtest actions
- [ ] This file uploaded to NotebookLM with label "v0.5 playtest results"
- [ ] `docs/current-state.md` updated with v0.5 verdict
- [ ] If balance changes required: create `docs/reports/v050_balance_patch.md` before touching any code
- [ ] If PASS: begin v0.6 design discussion

---

## 8. Final Verdict

### Result

> **Verdict**: _(fill after all runs and checks complete)_

| Verdict | Condition |
|---------|-----------|
| v0.5 PASS — proceed to v0.6 design | All system checks PASS |
| v0.5 CONDITIONAL PASS — fix before v0.6 | 1–2 non-blocking checks FAIL |
| v0.5 PARTIAL FAIL — tune boss target before next session | Boss T8 fail rate = 3/3 |
| v0.5 FAIL — fix bug, re-run | Any runtime error blocking gameplay |
| v0.5 FAIL — economy broken, rebalance | Gold hits 0 before T4 in any run |

### Balance changes approved after this session

Only record changes that the data clearly supports (pattern across 2+ runs). Do not tune before seeing data.

| Change | Trigger condition | Status |
|--------|------------------|--------|
| Reduce T8 boss target 10–15% (82 → ~70–74) | Boss T8 fail rate > 67% (all 3 runs fail) | Pending data |
| Increase base gold-per-turn by 2–3g | Gold at T4 = 0g in all 3 runs | Pending data |
| Increase AP cap (4→5 per turn or cap 8→10) | AP starvation turns > 0 | Pending data |
| Add face equip step text to Inventory drawer | Face equip confusion in 2+ of 3 runs | Pending data |

### Notes

<!-- Free text — anything not captured by the structured fields above -->


---

*No gameplay code was modified to create this document. All balance references are from v0.4.3 verified codebase.*
