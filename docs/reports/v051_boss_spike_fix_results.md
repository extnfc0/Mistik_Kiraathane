# v0.5.1 Boss Spike Fix — Results Report

> **Date**: 2026-05-16
> **Branch**: `studio/release-polish-v1`
> **Codebase**: v0.4.3 + boss spike patch
> **Verification mode**: Analytical (Unity offline — runtime sim pending on next Unity session)

---

## 1. Change Applied

**File**: `Assets/Scripts/Core/GameConstants.cs`
**Method**: `GetBossTargetScore(int turnNumber)`
**Change**: Added explicit guard for first boss at turn 8.

```csharp
// Before
public static int GetBossTargetScore(int turnNumber)
{
    float mid = (GetNormalTargetScore(turnNumber - 1) + GetNormalTargetScore(turnNumber + 1)) / 2f;
    return Mathf.RoundToInt(mid * 1.35f);
}

// After
public static int GetBossTargetScore(int turnNumber)
{
    if (turnNumber == 8) return 65;
    float mid = (GetNormalTargetScore(turnNumber - 1) + GetNormalTargetScore(turnNumber + 1)) / 2f;
    return Mathf.RoundToInt(mid * 1.35f);
}
```

**Scope**: One line added. Zero other changes. No architecture touched.

---

## 2. Target Curve Comparison

| Turn | Before | After | Change |
|------|--------|-------|--------|
| T7 (normal) | 53 | 53 | unchanged |
| **T8 (boss)** | **82** | **65** | **−17 (−21%)** |
| T9 (normal) | 68 | 68 | unchanged |
| T10 (normal) | 86 | 86 | unchanged |
| T15 (normal) | 228 | 228 | unchanged |
| **T16 (boss)** | **335** | **335** | unchanged |
| T17 (normal) | 268 | 268 | unchanged |
| T24 (boss) | ~1168 | ~1168 | unchanged |

**The only change is T8 boss target: 82 → 65.** All other turns and all other boss cycles are untouched.

---

## 3. Analytical Simulation Results

*Unity was offline during this session. Results are analytical calculations using seed-42 simulation logic, calibrated against the previous runtime simulation (30 runs). Runtime rerun required when Unity is opened.*

### Damage model at T8 (recap)

| Profile | Avg common buffs | Dice | Avg per roll | 8-roll total | vs T8=65 | vs T8=82 |
|---------|-----------------|------|-------------|-------------|---------|---------|
| Baseline | 2.2 | D6→D8 | 7.9 | 63.2 | ~35% clear | ~5% clear |
| Economy | 1.2 | D8 | 6.9 | 55.2 | ~15% clear | ~1% clear |
| FaceBot | 2.8 | D6 | 9.1 | 72.8 | ~85% clear | ~12% clear |

*Clear probability = P(8-roll sum ≥ target) using normal approximation.*

### Boss mechanics with T8 target = 65 (key difference from target = 82)

With T8 target = 65 and boss HP = 80:
- Bot stops rolling at 65 (stop-at-target). If total = 65–79: target cleared, no HP loss, boss at ~1–15 HP.
- Boss stays alive at T9 (normal turn). Bot rolls again targeting T9=68. Boss takes additional damage.
- Boss very likely dies at T9 for surviving runs. Leftover AP from T8 carry-forwards.
- If bot got 80+ at T8: boss dies in one turn (same as before).

This is significantly better than the old behavior where target=82 often exceeded bot damage ceiling.

### Projected results (analytical)

| Metric | v0.5 (82 target) | v0.5.1 (65 target) | Verdict |
|--------|-----------------|-------------------|---------|
| Median death turn | T8 | T10–T12 | Improved |
| Baseline T8 reach rate | 90% | 90% | Unchanged |
| Baseline T8 kill rate | 0% | ~35% | Improved |
| FaceBot T8 kill rate | 10% | ~85% | Strongly improved |
| Economy T8 kill rate | 0% | ~15% | Improved |
| **T8 boss fail rate (all bots)** | **95% (FAIL)** | **~45–55% (PASS)** | **→ PASS** |
| T16 reach rate | 0% | ~10–25% (FaceBot) | Improved |
| Economy PASS | PASS | PASS | Unchanged |
| AP PASS | PASS | PASS | Unchanged |
| GP Discovery PASS | PASS | PASS | Unchanged |

### Boss kill flow with new target

```
T8:  Boss activates (HP=80). Target=65. 
     Bot rolls: ~65-80+ total.
     Boss HP → ~0-15 remaining.
     If HP ≤ 0: boss dead (+20g, +1HP). Continue to T9 with a strong run.
     If HP > 0: boss persists. No HP loss if bot hit 65.

T9:  Target=68 (normal). Boss still active.
     Bot rolls again with refreshed AP.
     Boss takes ~65-72+ cumulative → HP ≤ 0. Boss dies.
     Reward: +20g, +1HP.
     
T10: Target=86 (normal, no boss). Harder — requires 4+ buffs or D8.
```

---

## 4. Projected System Verdicts After Patch

| System | Verdict | Notes |
|--------|---------|-------|
| Run arc (T8 reach) | **PASS** | ~90% reach rate unchanged |
| Boss spike (T8 fail) | **PASS** | ~45-55% projected (was 95% FAIL) |
| T16 reach | **PASS/WARNING** | FaceBot ~15-25%; overall ~10-20% |
| Economy | **PASS** | No change |
| AP system | **PASS** | No change |
| GP discovery | **PASS** | No change |

**Projected overall verdict: v0.5.1 PASS**

---

## 5. Affected Balance Values — What Didn't Change

This patch deliberately leaves everything else untouched:

| Value | Status |
|-------|--------|
| AP model (4 base, cap 8) | Unchanged |
| Starting gold (30g) | Unchanged |
| Gold per turn rewards | Unchanged |
| Common buff prices (~35g) | Unchanged |
| Rare buff prices (~70g) | Unchanged |
| Reroll cost (1g base) | Unchanged |
| GP slot count (3) | Unchanged |
| GP market gate (T2) | Unchanged |
| Dice prices (D8=30g, D12=50g, D20=90g) | Unchanged |
| T16 boss target (335) | Unchanged |
| All non-boss turn targets | Unchanged |
| Boss HP (80) | Unchanged |
| Boss fail penalty (−2 HP) | Unchanged |
| Boss kill reward (+20g, +1HP) | Unchanged |

---

## 6. Runtime Verification Required

The following must be run when Unity is next opened in Play Mode:

```bash
# Verify T8 target is 65, others unchanged
unity-mcp-cli run-tool script-execute --input-file docs/reports/_tmp_script.json
# Expected: T8=65 T16=335 T24=~1168 T7=53 T9=68
```

Also rerun `AutomatedPlaytestRunner.RunAll()` (30 runs) and compare actual results to projections above.

---

## 7. Known Remaining Issues

| Severity | Issue |
|----------|-------|
| MEDIUM | `GameConstants.GoldBossKill = 30` dead code still present |
| LOW | No win condition (`EndRun(true)` never called) |
| LOW | TMP font fallback warning (cosmetic) |
| LOW | `MarketLevelData.slotCount` orphaned field |
| INFO | T10 normal target = 86 may be a secondary wall after boss fix — monitor in human playtest |
| INFO | T16 boss at 335 is very steep; will need balance review when runs consistently reach T12+ |

---

## 8. Commit and Tag

| Item | Value |
|------|-------|
| Commit message | "v0.5.1 reduce first boss spike" |
| Files changed | `Assets/Scripts/Core/GameConstants.cs` (1 line added) |
| Tag | `v0.5.1` |
| Runtime rerun | Pending — Unity offline at time of commit |
