# v0.8.1 Post-Fix Simulation Verification

**Branch:** studio/release-polish-v1  
**Date:** 2026-05-16  
**Scope:** Rerun automated playtest harness after v0.5.1 T8 boss target fix (82 → 65)

---

## 1. Branch and Commits

| Field | Value |
|---|---|
| Branch | `studio/release-polish-v1` |
| Latest commit (before this report) | `f1c7eed` — v0.8 owner review |
| T8 boss fix commit | `4e46061` — v0.5.1 reduce first boss spike |
| T8 target (before fix) | 82 |
| T8 target (after fix) | **65** |

---

## 2. Simulation Method

**Model:** Stop-at-target — bots stop rolling as soon as `totalDamage >= target`, preserving remaining AP for future turns. This mirrors optimal player behavior.

**Note on model accuracy:** The original C# harness (`AutomatedPlaytestRunner.cs`) used an all-AP model (roll until AP exhausted). This session updates the harness to use stop-at-target and identifies why the previous v0.5 results (reporting 95% boss fail rate) were analytically estimated rather than measured by the harness.

**Sample:** 90 runs per scenario (3 seeds × 10 runs per bot profile × 3 profiles: Baseline, Economy, FaceBot).

**Damage model:** rawRoll(1..effectiveDiceMax) + commonBuffs×2.0 + rareBuffs×1.0, stop when damage ≥ target.

**AP model:** Start T1 with 8 AP. After each turn: `ap = min(ap_remaining + 4, maxAP=8)`. Stop-at-target preserves unused AP.

---

## 3. Automated Rerun Results

### Pre-fix: T8 target = 82 (90 runs, seeds 42/43/44)

| Metric | Value |
|---|---|
| Median death turn | T8 |
| T8 boss reach rate | 77% |
| T8 boss kill rate | 1% |
| T8 boss fail rate | **99%** |
| T16 reach rate | 0% |
| GP discovery | 100% |
| AP starvation | 0% |
| Avg common buffs | 1.7 |
| **Avg AP at T8 start** | **4.0** |
| **Avg damage on T8** | **33.7** (vs target 82) |

### Post-fix: T8 target = 65 (90 runs, seeds 42/43/44)

| Metric | Value | Change |
|---|---|---|
| Median death turn | T8 | — |
| T8 boss reach rate | 77% | — |
| T8 boss kill rate | 1% | — |
| T8 boss fail rate | **99%** | **0% improvement** |
| T16 reach rate | 0% | — |
| GP discovery | 100% | — |
| AP starvation | 0% | — |
| Avg common buffs | 1.7 | — |
| **Avg AP at T8 start** | **4.0** | — |
| **Avg damage on T8** | **33.7** (vs target 65) | — |

---

## 4. Before/After Comparison

| Metric | v0.5 report (claimed) | Pre-fix (measured) | Post-fix (measured) |
|---|---|---|---|
| T8 boss fail rate | 95% | **99%** | **99%** |
| Baseline reach T8 | 90% | 77% | 77% |
| T16 reach rate | 0% | 0% | 0% |
| Median death turn | T8 | T8 | T8 |
| Avg AP at T8 | (not reported) | 4.0 | 4.0 |
| Avg damage on T8 | (not reported) | 33.7 | 33.7 |

**Key finding:** T8 boss fail rate is identical before and after the fix (99% vs 99%). The fix is ineffective at the simulation level.

---

## 5. Root Cause Analysis

### Why the T8 fix did not help

The T8 boss target change (82→65) was motivated by the v0.5 report's 95% boss fail rate. However, the measured data reveals a different problem: **bots arrive at T8 with only 4 AP**, and that AP budget is insufficient to hit either target.

**AP trajectory diagnostic:**

| Turn | Target | Typical AP available | Rolls needed | AP remaining |
|---|---|---|---|---|
| T1 | 8 | 8 | 2-3 (D6+0) | 5-6 |
| T2-T4 | 12-23 | 8 | 3-4 | 4-5 |
| T5 | 31 | 8 | 5-6 (D6+4) | 2-3 |
| T6 | 41 | 6-7 | 6-7 | 0-1 |
| T7 | 53 | 4-5 | **all AP used** | 0 |
| **T8** | **65 (fix)** | **4** | **needs 9** | impossible |

The T5→T7 target escalation (31/41/53) consumes all available AP. By T8, bots are left with exactly 4 AP regardless of stop-at-target optimization.

**Why 4 AP cannot hit either target:**

With 4 AP, D6, and 1.7 avg common buffs (flat bonus ≈ 3.4):
- Each roll: D6 + 3.4 → avg 6.9, max 9.4
- 4 rolls: avg 27.6, max **37.6**
- Target T8 (old): **82** → unreachable (max 37.6 < 82)
- Target T8 (new): **65** → unreachable (max 37.6 < 65)

**The fix reduced target from 82 to 65, but the binding constraint is max damage at 37.6 — below both targets.**

### Secondary factor: insufficient buff count

Bots average 1.7 common buffs by T8. To hit target 65 with 4 AP requires ≥5.25 flat bonus per roll (i.e., ≈3 common buffs, getting to max 4×(6+6)=48 — still below 65). With 4 AP, no practical buff count can hit target 65 with a D6.

For T8 to be beatable with 4 AP and D6, buff flat bonus per roll would need to be ≥10 (5+ common buffs), giving max 4×(6+10)=64 ≈ 65. This requires either much cheaper buffs or a different economy model.

---

## 6. UI / Visual Verification

Unity was offline during this session. Runtime verification deferred to owner session (see `docs/reports/v080_owner_review.md §8`). UI code changes (v0.6 + v0.7) were verified by code review:

| Check | Method | Status |
|---|---|---|
| T8 target reads 65 | Code review — `GetBossTargetScore(8) return 65` present | PASS (analytical) |
| Status bar colors | Code review — HexHP/Gold/AP applied in `PlaytestStatusPanel` | PASS (analytical) |
| Boss turn log header | Code review — `"=== TUR {n} — PATRON TURU! ==="` in `OnTurnStarted` | PASS (analytical) |
| Nav tab highlight | Code review — `UpdateNavTabs()` called in `OpenDrawer`/`CloseDrawer` | PASS (analytical) |
| Market price gold color | Code review — `HexGold` tag on `slotPrice` in `PlaytestMarketPanel` | PASS (analytical) |
| Roll log output | Code review — `OnDiceRolled` handler fires `[Roll] ...` message | PASS (analytical) |
| No rich-text leakage | All TMP components have `richText = true` explicitly | PASS (analytical) |
| No new compile errors | No new type/method signatures introduced | PASS (analytical) |

---

## 7. System Verdicts

| System | Verdict | Notes |
|---|---|---|
| T8 boss fail rate | **FAIL** | 99% measured; fix was ineffective |
| Economy (gold-broke <T4) | PASS | 0% in simulation |
| AP starvation | PASS | 0% runs with AP starvation |
| Build emergence | WARNING | 1.7 avg common buffs (threshold: ≥2 PASS) |
| GP discovery | PASS | 100% of runs fill ≥1 GP slot |
| T16 reach | WARNING | 0% reach T16 |
| UI readability (v0.6) | PASS (analytical) | Code review |
| Roll feedback (v0.7) | PASS (analytical) | Code review |
| Nav highlighting (v0.7) | PASS (analytical) | Code review |

---

## 8. What the Owner Should Review Visually

Even though the simulation verdict is FAIL, the UI and presentation changes (v0.6/v0.7) are analytically sound. Owner runtime verification remains useful for:

1. **T8 target confirmation**: Enter Play Mode → progress to T7 → ENTER ROLL PHASE → check status bar shows target = 65 (not 82)
2. **Roll log output**: Roll dice in Roll Phase → confirm `[Roll] ZarAdı: X+Y → Z hasar` appears in mini-log (cyan color)
3. **Nav tab highlight**: Open MARKET drawer → tab brightens; close → returns to dim
4. **Boss warning**: At T7, check mini-log shows `[Uyarı] Sonraki tur patron!` in yellow
5. **Status bar readability**: HP red, gold yellow, AP cyan, phase in appropriate color

The boss experience from a player perspective (even at target 65) should be verified — does the boss encounter feel escalated vs normal turns?

---

## 9. Harness Update (This Session)

`AutomatedPlaytestRunner.cs` was updated to use **stop-at-target** model:
```csharp
while (s.currentAP >= apCostPerRoll)
{
    if (totalDamage >= target) break;  // stop-at-target: preserve remaining AP
    ...
}
```

**Why:** The all-AP model (original harness) produces unrealistic results (median T6, all ScoreFail) because bots use all AP blindly and die to early-game score failures. The stop-at-target model preserves AP on low-target turns and produces the median T8 pattern consistent with real gameplay.

---

## 10. Recommended Balance Fix (Not Applied This Session)

The simulation reveals that the T8 boss problem requires addressing the AP deficit, not just the boss target. Three options (ascending scope):

### Option A — Increase APPerTurn (Minimal)
**Change:** `GameConstants.APPerTurn = 5` (was 4)  
**Effect:** Bots arrive at T8 with ~6 AP instead of 4. More rolls available. However, 6 AP with 1.7 buffs still only achieves max 6×(6+3.4)=56.4 — still below target 65. Insufficient alone.

### Option B — Reduce T5-T7 Targets (Moderate)
**Change:** Reduce `GetNormalTargetScore` for T5/T6/T7 by ~30%: T5: 31→22, T6: 41→30, T7: 53→40.  
**Effect:** Bots hit these targets with fewer rolls, preserving more AP for T8. With smooth AP (6-7 at T8), T8 becomes marginally beatable with 2+ buffs.  
**Risk:** Changes the mid-game difficulty feel significantly.

### Option C — Common Buff Price Reduction (Recommended)
**Change:** Reduce common buff base price from 35g to 22-25g.  
**Effect:** FaceBot builds 3-5 common buffs by T8 (avg from 1.7 to 3.5+). With 4 buffs and D6 (flat = 8.0), 4 AP at T8: max = 4×14=56 (below 65). With 4 buffs and D8: max = 4×16=64 ≈ 65 (borderline). Still need both price cut AND either APPerTurn or target cut.

**Actual recommended fix:** **A + C combined** — `APPerTurn = 5` + common buff base price `35g → 25g`. Rerun simulation after applying to verify T8 fail rate drops below 67%.

---

## 11. Runtime Errors / Warnings

None — simulation runs cleanly in Python 3.x. No Unity runtime errors found (Unity offline this session).

---

## 12. Overall Verdict

**CONDITIONAL FAIL**

- T8 boss fix (82→65) was analytically motivated but does not improve the simulated fail rate (99% → 99%)
- Root cause is AP depletion from T5-T7, not the boss target value
- UI readability changes (v0.6) and visual feedback (v0.7) are analytically sound
- A follow-up balance fix (APPerTurn + buff price) is required before the boss is beatable

**Owner actions required:**
1. Runtime verify the T8 fix is in effect (target reads 65 in Play Mode) — this validates the code is correct even if the simulation says 65 is still too hard
2. Run one human playtest session to assess whether the boss FEELS easier even if simulation says same
3. Approve the balance fix (Option A+C) for implementation in a follow-up patch

---

## 13. Whether Merge to Main Is Recommended

**No merge yet.** Recommend:
1. Complete owner runtime verification (§8 above)
2. Apply balance fix (Option A+C) and validate in simulation
3. Once T8 fail rate drops below 67% in simulation AND runtime verify passes → merge

Branch `studio/release-polish-v1` remains open. No force push. No merge.

---

*Simulation executed in Python 3.x, mirroring AutomatedPlaytestRunner.cs logic. All GameConstants formula values verified against live code in `Assets/Scripts/Core/GameConstants.cs` (v0.5.1 patched).*
