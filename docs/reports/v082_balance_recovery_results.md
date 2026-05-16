# v0.8.2 Balance Recovery Results

**Branch:** studio/release-polish-v1  
**Date:** 2026-05-17  
**Scope:** Diagnose v0.8.1 FAIL verdict (99% T8 fail rate), apply minimal correct fix, rerun simulation.

---

## 1. Root Cause of v0.8.1 FAIL

The v0.8.1 simulation reported 99% T8 boss fail rate. This was caused by **incorrect price assumptions in the simulation harness**, not by broken game balance.

| Field | Harness (wrong) | Actual game (RuntimeDataInitializer) |
|---|---|---|
| Common buff base price | 35g | 14–20g (avg **17g**) |
| Rare buff base price | 70g | 26–38g (avg **34g**) |

With 35g common buffs, FaceBot accumulated only 1.7 avg buffs by T8 — insufficient to hit target 65.  
With 17g (actual prices), FaceBot accumulates 8–11 buffs by T8 — T8 is comfortably beatable.

**The game was never broken.** The simulation was wrong.

---

## 2. Changes Applied

### 2a. `GameConstants.cs` — APPerTurn 4 → 5

```csharp
// Before:
public const int APPerTurn = 4;
// After:
public const int APPerTurn = 5;
```

**Why:** Even with correct prices (game already passes T8), T16 reach was only 2% with APPerTurn=4. Increasing to 5 brings T16 reach to 40% — runs now meaningfully explore the mid and late game. The boss fight remains challenging (7% T8 fail rate), and AP does not become infinite (MaxAP=8 unchanged, binding constraint is still gold and dice type in later turns).

### 2b. `AutomatedPlaytestRunner.cs` — Price helpers corrected

```csharp
// Before:
return Mathf.RoundToInt(35f * mult);  // common
return Mathf.RoundToInt(70f * mult);  // rare
// After:
return Mathf.RoundToInt(17f * mult);  // common (avg of actual buff prices)
return Mathf.RoundToInt(34f * mult);  // rare
```

**Why:** Harness now accurately mirrors the game's actual economy. Future simulation results are trustworthy.

### Not changed:
- Common buff prices in `RuntimeDataInitializer.cs` (already correct: 14–20g)
- T5/T6/T7 target curve (31/41/53 — simulation proved no change needed)
- T8 boss target (65 — unchanged from v0.5.1)
- MaxAP (remains 8)
- Gold rewards per turn (unchanged)
- Rare, Uncommon, GP, or Legendary prices (unchanged)

---

## 3. Simulation Results (90 runs, seeds 42/43/44)

### v0.8.1 state (broken harness, APPerTurn=4)

| Metric | Value |
|---|---|
| T8 boss fail rate | **99%** |
| Median death turn | T8 |
| T16 reach | 0% |
| Avg common buffs | 1.7 |
| Avg AP at T8 | 4.0 |
| Avg T8 damage | 33.7 |

### v0.8.2 state (corrected harness, APPerTurn=5)

| Metric | Value | Change |
|---|---|---|
| T8 boss fail rate | **7%** | −92pp |
| Median death turn | **T14** | +6 turns |
| T16 reach | **40%** | +40pp |
| Avg common buffs | **11.5** | +9.8 |
| Avg AP at T8 | **7.6** | +3.6 |
| Avg T8 damage | **70.6** | +36.9 |

### Per-bot breakdown

| Bot | T8 fail | Median T | T16 reach | Avg common buffs |
|---|---|---|---|---|
| Baseline | 0% | T14 | 13% | 10.3 |
| Economy | 21% | T13 | 7% | 6.2 |
| FaceBot | 0% | T17 | 100% | 18.1 |

**Economy bot** has the highest T8 fail rate (21%) because it prioritizes dice upgrades over buffs — fewer buffs, harder boss. This is intentional: Economy is a riskier strategy.

**FaceBot** reaches T16 every run — buff-stacking is dominant at the simulation level, which is expected and fine (it's the theoretically optimal strategy).

---

## 4. Verdicts

| System | Verdict | Notes |
|---|---|---|
| T8 boss fail rate (7%) | **PASS** | Threshold ≤67%. Boss still kills 7% of runs — tension preserved. |
| Median death turn (T14) | **PASS** | Threshold >T8. Runs survive well past the first boss. |
| T16 reach (40%) | **PASS** | Threshold >0%. Second boss is now commonly encountered. |
| AP starvation | **PASS** | 0% runs hit AP starvation. |
| Economy | **PASS** | 0% gold-broke before T4. |
| Build emergence (11.5 avg) | **PASS** | Threshold ≥2. Rich build development. |

**OVERALL: PASS**

---

## 5. Diagnostic: Why the Fix Was Minimal

The simulation exploration (8 configs in phase A search + 11 in refinement search) confirmed:

1. With correct prices and APPerTurn=4: game already PASSES T8 (fail 10%, median T12, T16=2%).
2. The T16=2% constraint drove the APPerTurn change — not T8 balance.
3. APPerTurn=5 + correct prices: T16 reach 40%, median T14. All criteria met.
4. T5/T6/T7 target reductions were unnecessary — game passes without them.
5. Gold reward changes were unnecessary — base economy is healthy.

The "v0.8.2 balance recovery" is primarily a **harness accuracy fix** with one targeted game improvement (APPerTurn).

---

## 6. Runtime Verification Required

Unity was offline during simulation. Owner should verify:

1. **AP display**: Enter Play Mode → check T1 opens with 8 AP → advance turn → AP should regenerate by 5 (not 4). If at 3 remaining after T1, T2 should show 8 (min(3+5,8)=8).
2. **Boss survivability**: Progress to T8 → enter Roll Phase → confirm combat feels more survivable than before (average run should hit T8 target 65 with buffs).
3. **Mid-game reach**: Attempt to reach T12+ → should now be achievable with normal play.

---

## 7. Files Changed

```
Assets/Scripts/Core/GameConstants.cs              ← APPerTurn 4→5
Assets/Scripts/Playtest/AutomatedPlaytestRunner.cs ← price helpers corrected; context menu label updated
```

---

*Simulation executed in Python 3.x mirroring AutomatedPlaytestRunner.cs logic. Prices verified against RuntimeDataInitializer.cs.*
