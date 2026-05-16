# v0.5 Playtest Results

> **Template created**: 2026-05-16
> **Based on**: v0.5 Playtest Plan (`docs/reports/v050_playtest_plan.md`)
> **Build**: v0.4.3 PASS (commit `8217ddc`) — no code changes between plan and runs
> **Instructions**: Fill in this file during or immediately after each Play Mode run. One run = one column. Do not modify gameplay code between runs.

---

## Automated Pre-Playtest Data Collection

> **Collected**: 2026-05-16 via Unity MCP / Roslyn runtime reflection (Play Mode active)
> **Method**: scene traversal, runtime field inspection, GameConstants method invocation
> **No gameplay code was modified. No gameplay actions were taken.**

### T1 Initial State — Runtime Confirmed

| Field | Value | Source |
|-------|-------|--------|
| Turn | 1 | RunState.currentTurn (runtime) |
| Phase | MarketPhase | TurnManager._currentPhase (runtime) |
| HP | 3 | RunState.health = GameConstants.StartingHealth (runtime) |
| Gold | 30 | RunState.gold = GameConstants.StartingGold (runtime) |
| AP | 8/8 | RunState.currentAP=8, maxAP=8 (runtime) |
| Target score | 8 | TurnState.targetScore (runtime) |
| Market level | 1 | RunState.marketLevel (runtime) |
| GP slots | 3 | RunState.globalPassiveSlots (runtime) |
| GP market offers at T1 | **0** | RunState.globalPassiveMarketOffers.Count (runtime) |
| isRunActive | True | RunState.isRunActive (runtime) |

**AP note**: StartingAP = 4, but T1 shows 8/8 because `StartTurn()` calls `RefreshAP()` first:  
`currentAP = min(4 + APPerTurn(4), MaxAP(8)) = 8`. This is by design — the player always starts a turn with refreshed AP.

**Status bar format confirmed**: `Tur:1 | Faz:MarketPhase | Altın:30 | AP:8/8 | Can:3 | Hedef:8`

### Target Score Curve — Runtime Confirmed (GameConstants.GetTargetScore)

| Turn | Target | Type | Gold Reward |
|------|--------|------|-------------|
| T1 | 8 | Normal | +15g |
| T2 | 12 | Normal | +16g |
| T3 | 17 | Normal | +18g |
| T4 | 23 | Normal | +20g |
| T5 | 31 | Normal | +24g |
| T6 | 41 | Normal | +30g |
| T7 | 53 | Normal | +30g |
| **T8** | **82** | **BOSS** | +30g |
| T9 | 68 | Normal | +30g |
| T10 | 86 | Normal | +30g |
| T11 | 107 | Normal | +30g |
| T12 | 132 | Normal | +30g |
| T13 | 160 | Normal | +30g |
| T14 | 192 | Normal | +30g |
| T15 | 228 | Normal | +30g |
| **T16** | **335** | **BOSS** | +30g |

T8 boss formula (runtime verified): `round((T7_target + T9_target) / 2 × 1.35)` = `round((53+68)/2 × 1.35)` = **82**  
T16 boss formula: `round((228+268)/2 × 1.35)` = **335**  
Efficiency bonus: **+10g** if target reached on first roll of the turn.

**T7→T8 spike**: 53 → 82 = **+55%** — largest inter-turn jump in T1–T16. Needs human evaluation.

### Boss Data — Runtime Confirmed (BossData_ZabitaBaskini)

| Field | Value |
|-------|-------|
| id | ZabitaBaskini |
| displayName | Zabıta Baskını |
| activateOnTurn | 8 (every 8th turn: T8, T16, T24…) |
| Boss HP (maxHP) | 80 |
| sealCount | 1 |
| enhancedSealThreshold | 40 |
| enhancedSealCount | 2 |
| goldReward | **20g** (GoldBossKill=30 in GameConstants is dead code) |
| IsBossTurn formula | `turn > 0 && turn % 8 == 0` |

Boss fail penalty: **−2 HP** (source: TurnManager.EndTurn)  
Boss kill reward: **+20g** + **+1 HP** if HP < maxHP (source: TurnManager.EndTurn)

### Economy — Runtime Confirmed

**Reroll cost** (MarketLevel 1, no discount):

| Reroll # | Cost |
|----------|------|
| 1st | 1g |
| 2nd | 3g |
| 3rd | 5g |
| 4th | 7g |
| 5th | 9g |

Formula: `MarketLevelData.rerollCost + (rerollCountThisTurn × 2)`, min 1g  
Discount: max −1g from Rehin Zarı OR RerollCoupon (not both). No stacking.

**Level-up costs by market level:**

| Level | levelUpCost | rerollCost | Rarity pool |
|-------|-------------|------------|-------------|
| 1 (start) | 0 | 1g | 70% Common / 15% Uncommon / 15% Rare / 0% Legendary |
| 2 | 15g | 2g | 45% / 25% / 25% / 5% |
| 3 | 25g | 3g | 25% / 30% / 30% / 15% |
| 4 | 40g | 4g | 10% / 25% / 40% / 25% |

**Market price multiplier**: T1–T2 ×1.00, then +0.05 per turn, capped at ×1.60 (T14+).  
**Market buff slots**: 3 slots T1–T16, 4 slots T17+.

### Dice Shop — Runtime Confirmed (DiceData)

| Dice | ID | AP Cost | Range | Capacity | Price |
|------|----|---------|-------|----------|-------|
| Kahve Zarı | D6 | 1 AP | 1–6 | 10 | 15g |
| Nargile Zarı | D8 | 2 AP | 1–8 | 15 | 30g |
| Rakı Zarı | D12 | 3 AP | 1–12 | 22 | 50g |
| Efendi Zarı | D20 | 4 AP | 1–20 | 30 | 90g |

### GP Market Gate — Runtime + Source Confirmed

- **T1**: 0 GP offers (confirmed live: `globalPassiveMarketOffers.Count = 0`)
- **T2+**: 2 GP offers generated each turn
- Source: `TurnManager.StartTurn()` line 92: `if (_runState.currentTurn >= 2) GenerateMarketOffers(...)`

### Console Errors — None Found

No gameplay errors in console during collection. Warnings found (all pre-existing, non-blocking):
- **TMP font fallback** for Unicode \\u0627 in object `[Title]` — cosmetic, pre-existing LOW risk
- **NuGet package warnings** for `Microsoft.CodeAnalysis.Analyzers` — from MCP package infrastructure, not game code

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

> Rows marked **MANUAL_REQUIRED** must be filled by the human player during/after each run.
> Objective starting conditions are pre-filled from automated collection above.

| Metric | Run 1 (Baseline) | Run 2 (Economy Stress) | Run 3 (Hoard) |
|--------|-----------------|----------------------|---------------|
| Date / time | MANUAL_REQUIRED | MANUAL_REQUIRED | MANUAL_REQUIRED |
| Initial HP | 3 | 3 | 3 |
| Initial Gold | 30g | 30g | 30g |
| Initial AP | 8/8 | 8/8 | 8/8 |
| T1 target | 8 | 8 | 8 |
| Final turn reached | MANUAL_REQUIRED | MANUAL_REQUIRED | MANUAL_REQUIRED |
| Death cause | MANUAL_REQUIRED (Boss fail / Score fail / Other) | MANUAL_REQUIRED | MANUAL_REQUIRED |
| HP at T8 approach | MANUAL_REQUIRED | MANUAL_REQUIRED | MANUAL_REQUIRED |
| Gold at T4 | MANUAL_REQUIRED | MANUAL_REQUIRED | MANUAL_REQUIRED |
| Gold at T8 (if reached) | MANUAL_REQUIRED | MANUAL_REQUIRED | MANUAL_REQUIRED |
| Gold at death | MANUAL_REQUIRED | MANUAL_REQUIRED | MANUAL_REQUIRED |
| Boss T8 outcome | MANUAL_REQUIRED (Kill / Fail / Not reached) | MANUAL_REQUIRED | MANUAL_REQUIRED |
| Boss T16 outcome | MANUAL_REQUIRED (Kill / Fail / Not reached) | MANUAL_REQUIRED | MANUAL_REQUIRED |
| Buffs purchased total | MANUAL_REQUIRED | MANUAL_REQUIRED | MANUAL_REQUIRED |
| GP slots filled at end | MANUAL_REQUIRED (0 / 1 / 2 / 3) | MANUAL_REQUIRED | MANUAL_REQUIRED |
| Dice purchased | MANUAL_REQUIRED (count + type) | MANUAL_REQUIRED | MANUAL_REQUIRED |
| Rerolls used total | MANUAL_REQUIRED | MANUAL_REQUIRED | MANUAL_REQUIRED |
| Level-up purchased | MANUAL_REQUIRED (Yes / No) | MANUAL_REQUIRED | MANUAL_REQUIRED |
| AP starvation turns | MANUAL_REQUIRED | MANUAL_REQUIRED | MANUAL_REQUIRED |
| Face buffs equipped | MANUAL_REQUIRED | MANUAL_REQUIRED | MANUAL_REQUIRED |
| Face equip confusion | MANUAL_REQUIRED (Yes / No + note) | MANUAL_REQUIRED | MANUAL_REQUIRED |
| [?] inspect used | MANUAL_REQUIRED (Yes / No) | MANUAL_REQUIRED | MANUAL_REQUIRED |
| GP drawer opened by T3 | MANUAL_REQUIRED (Yes / No) | MANUAL_REQUIRED | MANUAL_REQUIRED |
| UI confusion moments | MANUAL_REQUIRED | MANUAL_REQUIRED | MANUAL_REQUIRED |
| General feel note | MANUAL_REQUIRED | MANUAL_REQUIRED | MANUAL_REQUIRED |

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
| Boss T8 feel | Meaningful challenge, not invisible wall | MANUAL_REQUIRED | |
| Boss T8 fail rate | ≤ 67% (≤ 2 of 3 fail) | ___ of 3 failed | |
| Gold at T4 | > 0g in all 3 runs | ___ / ___ / ___ | |
| Gold surplus | Some tradeoffs — can't buy everything | MANUAL_REQUIRED | |
| GP discovery | Player opens GP drawer, sees offers by T3 | MANUAL_REQUIRED | |
| AP starvation | 0 turns blocked by AP=0 | ___ turns total | |
| Face equip flow | Player equips 1 face buff without help | MANUAL_REQUIRED | |
| No runtime errors | Zero errors in Console | Pre-play: 0 errors ✓ | Pending run |
| UI comprehension | Player reads HP, Gold, Target correctly | MANUAL_REQUIRED | |

---

## 4. Aggregate Summary

Fill after all 3 runs.

| Aggregate | Value |
|-----------|-------|
| Average turns survived | MANUAL_REQUIRED |
| Boss T8 fail rate | ___ / 3 |
| Average gold at T4 | MANUAL_REQUIRED |
| Average GP slots filled at death | MANUAL_REQUIRED |
| Total UI confusion moments | MANUAL_REQUIRED |
| Total AP starvation turns | MANUAL_REQUIRED |
| Total runtime errors during runs | MANUAL_REQUIRED |

---

## 5. Bug Log

Record any runtime errors, unexpected behavior, or UI glitches observed during runs. Do not fix anything mid-session — note it here and continue the run.

| Run # | Turn | Description | Severity | Console error? |
|-------|------|-------------|----------|----------------|
| Pre-play | — | TMP font fallback: Unicode \\u0627 not in LiberationSans SDF, replaced with ■ in object `[Title]`. Probably Turkish/Arabic character in title text. | LOW | Warning only |
| | | | | |
| | | | | |

**Known pre-existing issues (do not log these as new bugs):**
- `GameConstants.GoldBossKill = 30` is dead code — actual boss kill reward is 20g (from `BossData.goldReward`). No runtime impact.
- TMP font fallback warning (logged above). Cosmetic.

**Investigated finding — resolved (2026-05-16):**  
`MarketLevelData.slotCount = 4` is an orphaned field. `MarketManager.GenerateMarket()` uses `GameConstants.GetMarketSlotCountForTurn(turn)` exclusively — `slotCount` is never read at runtime. Runtime behavior is correct: **T1–T16 = 3 market buff slots, T17+ = 4 market buff slots**. No gameplay impact.

Future cleanup (LOW priority, after v0.5): remove `MarketLevelData.slotCount` field and its `data.slotCount = 4` initializer in `Create()`, or wire it up as the slot count authority if per-level variation is wanted later. Do not fix before v0.5 playtesting.

---

## 6. Balance Notes

Fill during and after runs. Only record patterns seen across 2+ runs — single-run anomalies go in the Bug Log, not here.

### Economy
<!-- Gold-at-T4 trend, gold-scarce vs gold-flooded moments, reroll usage patterns -->
_Reference_: T1 gold reward = +15g (total after T1 = 45g if unspent). T4 reward = +20g.


### Boss Spike (T7→T8: 53→82, +55%)
<!-- Did T8 feel like a wall or a challenge? Was HP 3 at approach or already damaged? -->
_Reference_: T8 boss target = 82. T7 normal = 53. Formula: round((53+68)/2 × 1.35) = 82.


### AP Flow
<!-- Any turns where AP felt scarce? Any turns with leftover AP? Which dice were bought and when? -->
_Reference_: D6 costs 1 AP/roll, D8 = 2 AP, D12 = 3 AP, D20 = 4 AP. T1 AP = 8 (4 start + 4 refresh). All-spent turn recovers to 4 next turn.


### GP Engagement
<!-- Did players discover the GP drawer? Which passives were purchased? Did the T2 gate feel abrupt? -->
_Reference_: GP drawer shows 0 offers at T1 (confirmed). 2 offers appear from T2 onward. 3 GP slots max.


### Reroll Usage
<!-- How often was Reroll used? Did 1g feel trivially cheap or appropriately weighted? -->
_Reference_: 1st reroll = 1g, 2nd = 3g, 3rd = 5g. Escalates fast. First reroll is very cheap.


### Face Equip Flow
<!-- Any confusion navigating buff-first equip (buff → die → face)? Was the Inventory drawer intuitive? -->
_Reference_: Equip flow is buff-first: select buff in Inventory → [ZAR'A TAK] or [YUZE TAK] → select die → select face.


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
- [x] Market slot count confirmed: 3 slots T1–T16, 4 slots T17+ (investigated 2026-05-16, no action needed)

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

## 9. Automated Collection Notes

> Added 2026-05-16. Methods used: Unity MCP `script-execute` (Roslyn), runtime reflection, `console-get-logs`, source code reads.

**What was collected automatically:**
- All GameConstants static values (verified match v0.4.3 spec)
- Full target score curve T1–T16 (runtime method invocation)
- RunState and TurnState at T1 (live runtime field reads)
- BossData_ZabitaBaskini all fields (resource find)
- MarketLevelData all 4 levels (resource find)
- DiceData all 4 dice (resource find)
- GP market T1 gate: 0 offers (live runtime read)
- Reroll cost formula and progression
- Console errors: 0 gameplay errors
- Console warnings: TMP font fallback (pre-existing LOW)

**What requires human play (MANUAL_REQUIRED):**
- All per-run metrics (turns survived, gold checkpoints, boss outcomes, purchases)
- AP starvation observations
- UI confusion moments and feel notes
- Boss fail/kill outcomes
- GP discovery timing
- Face equip flow success/failure
- Market slot count at runtime (4 vs 3 — verify in Run 1)

**Resolved (2026-05-16):**  
`MarketLevelData.slotCount` = 4 is an orphaned field — never read at runtime. `GameConstants.GetMarketSlotCountForTurn()` is the sole slot count authority: 3 slots T1–T16, 4 slots T17+. Logged as LOW priority cleanup in §5 Bug Log.

---

*Automated data collected 2026-05-16 in Play Mode (v0.4.3 build). No gameplay code was modified.*
