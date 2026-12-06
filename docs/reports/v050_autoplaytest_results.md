# v0.5 Automated Playtest Results

> **Generated**: 2026-05-16
> **Codebase**: v0.4.3 PASS (commit `8217ddc`)
> **Simulation**: 30 total runs — 10 per bot profile (Baseline, Economy, FaceBot)
> **Method**: Pure C# Roslyn simulation executed via Unity MCP `script-execute` — GameConstants formulas, no MonoBehaviour dependencies
> **Random seed**: 42 (reproducible)

---

## 1. Simulation Checklist

| Item | Status |
|------|--------|
| NotebookLM queried for project context | YES — session `ebddf196` used for project history before simulation design |
| Harness created | YES — `Assets/Scripts/Playtest/AutomatedPlaytestRunner.cs` |
| Unity Play Mode run (script-execute) | YES — executed in Editor Play Mode via Unity MCP `script-execute` |
| Number of simulated runs | **30** (10 Baseline + 10 Economy + 10 FaceBot) |
| All metric verdicts classified | YES — see §4 |
| Balance patch recommendation | YES — see §6 |

---

## 2. Simulation Method

### Damage model (per roll)

```
rawRoll      = uniform random in [1, effectiveDiceMax]
flatBonus    = commonBuffs × 2.0 + rareBuffs × 1.0
rollDamage   = rawRoll + flatBonus
totalDamage  = Σ rollDamage  (while AP > 0 and totalDamage < target)
```

**AP model:** T1 opens at 8/8 (min(4+4, 8) = 8). Each turn end: `ap = min(ap_remaining + 4, 8)`.
Bot rolls until `totalDamage >= target` OR `ap = 0` (stop-at-target — preserves AP carryover).
This mirrors optimal play: stop rolling once target is met to bank AP for next turn.

**Boss model:** Activates every T8. HP = 80. Cumulative damage each active turn. Defeat: +20g, +1 HP if HP < 3.
**Miss penalty:** bossActive = −2 HP, else −1 HP.
**Gold:** `GetGoldRewardForTurn(turn)` + 10g efficiency bonus (single-roll success).

### Bot profiles

| Profile | Dice | Buff priority | GP | Notes |
|---------|------|---------------|-----|-------|
| Baseline | Buy D8 after ≥2 common buffs (30g) | 1 common buff/turn when affordable | T2+, 50% chance | Balanced strategy |
| Economy | Buy D8 immediately (30g), then D12 (50g) | Prefer rare (70g) then common | T2+, 50% chance | Prioritizes dice over buffs |
| FaceBot | No dice purchase | Buy as many common buffs as possible each turn | T2+, 50% chance | Maximize buff count |

### Price model

Common buff: `35g × GetMarketPriceMultiplierForTurn(turn)`
Rare buff: `70g × GetMarketPriceMultiplierForTurn(turn)`
GP slot: 20g flat

---

## 3. Per-Bot Results

### Baseline (10 runs)

| Metric | Value |
|--------|-------|
| Median death turn | **T8** |
| T8 boss reach rate | **90%** (9/10 runs) |
| T8 boss kill rate | **0%** (0/10 kills) |
| T8 boss fail rate | **100%** |
| Avg common buffs bought | 2.2 |
| Avg rare buffs bought | 0.0 |
| Avg GP slots filled | 2.7 / 3 |
| AP starvation runs | 0 |
| Avg gold at death | 14g |
| Death causes | BossFail=9, ScoreFail=1 |

### Economy (10 runs)

| Metric | Value |
|--------|-------|
| Median death turn | **T7** |
| T8 boss reach rate | **20%** (2/10 runs) |
| T8 boss kill rate | **0%** (0/10 kills) |
| T8 boss fail rate | **100%** |
| Avg common buffs bought | 1.2 |
| Avg rare buffs bought | 0.0 |
| Avg GP slots filled | 2.7 / 3 |
| AP starvation runs | 0 |
| Avg gold at death | 23g |
| Death causes | ScoreFail=8, BossFail=2 |

**Why Economy underperforms:** The 30g D8 purchase early depletes gold before buffs can be bought. Rare buffs at 70g are rarely affordable (70g > typical cash-on-hand). Economy bot ends up with fewer total buffs than Baseline and FaceBot despite having better dice — buff count matters more than dice size at this stage of the economy.

### FaceBot (10 runs)

| Metric | Value |
|--------|-------|
| Median death turn | **T8** |
| T8 boss reach rate | **90%** (9/10 runs) |
| T8 boss kill rate | **10%** (1/10 kill) |
| T8 boss fail rate | **89%** |
| Avg common buffs bought | 2.8 |
| Avg rare buffs bought | 0.0 |
| Avg GP slots filled | 2.4 / 3 |
| AP starvation runs | 0 |
| Avg gold at death | 26g |
| Death causes | ScoreFail=2, BossFail=8 |

**FaceBot is the strongest profile** despite using only the base D6. Maximizing common buff count (2.8 avg) produces higher floor damage than early dice investment.

---

## 4. Cross-Bot Summary

| Metric | Value | Verdict |
|--------|-------|---------|
| Median death turn (all bots) | **T8** | — |
| T8 boss fail rate | **95%** | **FAIL** (threshold: ≤67% PASS, ≤85% WARNING, >85% FAIL) |
| T16 reach rate | **0%** | **WARNING** |
| GP discovery rate | **97%** | **PASS** (threshold: ≥67%) |
| AP starvation rate | **0%** | **PASS** |
| Gold-broke before T4 | **0%** | **PASS** |

---

## 5. System Verdicts

| System | Verdict | Evidence |
|--------|---------|---------|
| Run arc (reaching T8) | **PASS** | 90% of Baseline/FaceBot runs reach T8 — threshold ≥67% |
| Boss spike (T8 fail rate) | **FAIL** | 95% fail rate — wall at T8 is too hard |
| Economy | **PASS** | No gold-broke before T4; avg 14–26g at death |
| AP system | **PASS** | 0 runs with AP starvation |
| Build emergence | **PASS** | 2.2–2.8 common buffs avg; builds do form |
| GP discovery | **PASS** | 97% of runs open GP market |
| T16 reach | **WARNING** | 0% reach T16 — no run survives past T8 boss |

**Overall verdict: v0.5 CONDITIONAL PASS — one FAIL (boss spike), one WARNING (T16 reach)**

The run arc, economy, AP, and GP systems all behave correctly. The single blocker is the T7→T8 boss target jump (53→82, +55%) producing a 95% kill-fail rate.

---

## 6. Root Cause Analysis — Boss Spike

At T8, the bot damage profile is:
- **D6 + 2 common buffs**: avg per roll = 3.5 + 4.0 = 7.5 damage. With 8 AP max = 60 avg, peak = 84.
- **D6 + 3 common buffs**: avg per roll = 3.5 + 6.0 = 9.5 damage. With 8 AP = 76 avg, peak = 100.
- Target = 82. Boss HP = 80.

To hit 82 with D6 + 2 buffs: need above-average rolls on most of 8 rolls. Success probability ≈ 20–35%.
To hit 82 with D6 + 3 buffs: avg = 76, needs slightly above average. Success probability ≈ 40–55%.

The simulation shows FaceBot (avg 2.8 buffs) achieves a 11% kill rate, consistent with the math. The boss is beatable with 3+ common buffs and a favorable roll, but not reliably.

**The inter-turn target jump is the issue, not a bug:**
- T7 target = 53 (normal turn) → T8 boss target = 82 (+55%)
- Typical inter-turn growth: ~30–35%
- Boss multiplier at T8: GameConstants uses midpoint(T7,T9) × 1.35 = midpoint(53, ?) × 1.35
- This 55% spike is intended as a challenge wall — but 95% fail rate is too severe for prototype balance

---

## 7. Recommended v0.5.1 Patch

### Diagnosis

The T8 boss fail rate of 95% (FAIL threshold: >85%) means:
- Boss is not fun — it is a guaranteed loss for almost every run
- Players never see what lies beyond T8
- Economy, AP, GP are all balanced correctly — do not touch these

### Recommended change (single file, one constant)

**Reduce T8 boss target: 82 → 65**

- File: `Assets/Scripts/Core/GameConstants.cs`
- Method: `GetBossTargetScore(int turn)` — add explicit case for turn=8 returning 65
- Or modify `GetBossTargetScore` formula to use a lower multiplier for the first boss only

**Why 65:**
- T7 = 53, T9 (next normal) ≈ 65 (estimated from formula)
- Setting T8 boss at 65 aligns it with the next normal turn target — still a challenge but not a wall
- D6 + 2 common buffs: avg 7.5 × 8 = 60, peak = 84 → success probability ≈ 55% (acceptable first-boss feel)
- D6 + 3 common buffs: avg 9.5 × 8 = 76 → boss kill probability ≈ 75% (well-prepared player wins)

**Alternative if 65 feels too easy:**
- Set T8 boss to 70 — still a significant spike but ~45% kill rate with 2 buffs

**Do NOT apply this patch until after first human playtest session.** Simulation data informs the direction; human feel data confirms the number.

### Do NOT change

- AP model (0% starvation — correct as-is)
- Gold per turn (economy PASS — no changes needed)
- Common buff prices (builds forming with 2–3 buffs — price curve is working)
- GP market gate (97% discovery — gate at T2 is not hurting discoverability in simulation)
- Rare buff price (rare buffs are unaffordable for current bot strategies — this may be correct; needs human data)

---

## 8. Bugs Found During Simulation

No new runtime bugs found. Simulation confirms known pre-existing issues only:

| Severity | Bug | Runtime impact |
|----------|-----|----------------|
| MEDIUM | `GameConstants.GoldBossKill = 30` is dead code — actual boss kill reward is `BossData.goldReward = 20` | None; simulation used the correct 20g |
| LOW | `MarketLevelData.slotCount = 4` is orphaned — never read by `MarketManager.GenerateMarket()` | None; slot count determined by `GetMarketSlotCountForTurn()` |

---

## 9. Files Changed

| File | Change |
|------|--------|
| `Assets/Scripts/Playtest/AutomatedPlaytestRunner.cs` | Created — full 3-bot simulation harness (MonoBehaviour, ContextMenu trigger, WriteReport) |
| `docs/reports/v050_autoplaytest_results.md` | Created — this report |

**Not changed:** DamageResolver, TurnManager, RunState, BossManager, any core game logic, any ProjectSettings.

---

## 10. What the Owner Should Verify Visually

The simulation cannot evaluate these — human judgment required:

1. **T8 boss arrival feel**: Does the boss appear as a meaningful in-game event? Is it communicated clearly?
2. **GP market discoverability**: Does the Global drawer tab catch the eye at T2 without prompting?
3. **Face equip UX**: Is the buff-first → die → face equip flow clear without written instructions?
4. **Status bar comprehension**: Can a player unfamiliar with the game read HP, Gold, Target values correctly on first look?
5. **Reroll button value perception**: Does "REROLL 1g" feel like a meaningful choice or a freebie?
6. **Log drawer readability**: Are turn-log entries in the correct order and readable within 3 seconds?
7. **Rare buff pricing feel**: 70g is almost never reachable early — does this feel like a "later game" goal or a broken item?

---

## 11. Commit and Push Record

| Item | Value |
|------|-------|
| Harness commit | TBD — committed as "add v0.5 automated playtest harness" |
| Results commit | TBD — committed as "add v0.5 automated playtest results" |
| Push result | TBD |

---

*Simulation executed in Unity Play Mode via unity-mcp-cli script-execute. All GameConstants formula values (GetTargetScore, IsBossTurn, GetGoldRewardForTurn, GetMarketPriceMultiplierForTurn) reflect live compiled values from the v0.4.3 codebase.*

---

## Erratum (added after review)

The success probabilities quoted in section 6 ("Root Cause Analysis") and section 7 ("Why 65") were hand estimates and do not match this report's own damage model. Computed exactly (die roll + 2.0 per common buff on each of 8 rolls; rare buffs and global passives ignored):

| Build (d6) | Mean over 8 rolls | Max | P(>= 82) | P(>= 70) | P(>= 65) |
|---|---|---|---|---|---|
| 2 common buffs | 60 | 80 | 0.0% | 2.4% | 17.9% |
| 3 common buffs | 76 | 96 | 13.0% | 90.9% | 99.3% |
| 4 common buffs | 92 | 112 | 98.6% | 100% | 100% |

- With 2 buffs the target of 82 cannot be reached at all (section 6 says "peak = 84" and 20-35%).
- With 3 buffs the chance is about 13%, not 40-55%. This agrees with the simulated FaceBot kill rate (10%).
- A target of 65 would be beaten almost always with 3 buffs (99.3%) and rarely with 2 (17.9%), not the 75% and 55% quoted in section 7.

The simulation tables (sections 3-5) are unaffected. The finding is that the boss behaves as a threshold on buff count (3 buffs: about 1 in 8, 4 buffs: nearly certain), so the choice of a new target should be tested against that cliff, not against the section 7 estimates.
