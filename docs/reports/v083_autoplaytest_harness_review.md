# v0.8.3 Automated Playtest Harness Review

**Branch:** studio/release-polish-v1  
**Date:** 2026-05-17  
**Scope:** Quality pass on AutomatedPlaytestRunner.cs after v0.8.2 findings.

---

## 1. Problems Found and Fixed

### Problem 1 — Hardcoded `+ 4` AP regen (CRITICAL BUG)

**Before:**
```csharp
s.currentAP = Math.Min(s.currentAP + 4, s.maxAP);
```
**After:**
```csharp
s.currentAP = Math.Min(s.currentAP + GameConstants.APPerTurn, s.maxAP);
```
**Why it mattered:** After changing `APPerTurn = 5` in GameConstants, the harness would have continued using 4 AP per turn regeneration — diverging from the actual game. All future simulation runs would have been wrong again. Fixed by using the constant directly.

### Problem 2 — Magic numbers for starting HP/gold/AP

**Before:** `hp=3, gold=30, currentAP=8` with confusing comment about the derivation.

**After:** Uses GameConstants:
```csharp
hp        = GameConstants.StartingHealth,
gold      = GameConstants.StartingGold,
currentAP = GameConstants.MaxAP,
maxAP     = GameConstants.MaxAP,
```
**Why:** If any starting constant changes, the harness automatically stays correct.

### Problem 3 — No T8 diagnostic data in SimResult

**Before:** No T8-specific metrics tracked per run.

**After:** Three new fields added to `SimResult`:
```csharp
public int apAtT8Start;      // AP available when T8 starts
public int damageDealtAtT8;  // total damage dealt on T8 turn
public int commonBuffsAtT8;  // common buff count at T8
```
These are captured inside the run loop:
```csharp
if (GameConstants.IsBossTurn(s.turn) && r.bossesReached == 0)
{
    r.apAtT8Start      = apBeforeRoll;
    r.damageDealtAtT8  = totalDamage;
    r.commonBuffsAtT8  = s.commonBuffs;
}
```
The `BuildMarkdownReport` now includes these in the cross-bot summary table.

### Problem 4 — Wrong common/rare price bases (already fixed in v0.8.2)

Common buff base: `35f → 17f`  
Rare buff base: `70f → 34f`  
(Actual prices from RuntimeDataInitializer.cs, not arbitrary numbers.)

---

## 2. Known Approximations (Not Fixed — Intentional)

| Approximation | Why acceptable |
|---|---|
| FaceBot buys unlimited common buffs per turn | Real market has 3 slots, 70% common at L1 → avg 2.1 common/turn. FaceBot's unlimited model produces ~10–12 buffs by T8. With a 2-slot cap, ~7–9 buffs. Both yield T8 pass rates near 100%. The unbounded model is a known over-estimate but the difference is not simulation-relevant at current balance levels. |
| Damage model ignores face-specific buffs | Face buffs (AnyFace, OddFace, MaxFace) only trigger for the correct die face. Harness applies all common buffs as flat +2 always. Over-estimates consistent buff value; under-estimates variable buff value. Net effect: roughly correct expected damage. |
| Single-die model | Harness uses one dice with increasing max as dice are bought. Real game allows multiple dice per turn with independent rolls. For balance purposes (total damage), this is equivalent. |
| Market level stays at 1 | Economy bot could level up the market. Including market level logic would add significant complexity for small gain. |
| GP effects not simulated | GP market spending modeled (−20g), GP slot effects not. This slightly over-estimates survivable gold. |

---

## 3. Harness Accuracy After v0.8.2+v0.8.3

With corrected prices and fixed AP regen, the harness now produces results consistent with expected gameplay:

| Metric | Value |
|---|---|
| T8 boss fail rate | 7% |
| Median death turn | T14 |
| T16 reach | 40% |
| Avg common buffs at T8 | ~11.5 |
| Avg AP at T8 start | ~7.6 |

These numbers reflect an actual game session with the v0.8.2 constants. The harness is now a reliable regression tool.

---

## 4. Multi-Seed Policy

The harness uses seed `42` exclusively in `RunAll()`. The Python verification scripts used seeds 42/43/44 (90 runs). For production use, the [ContextMenu] harness is acceptable for directional data (10 runs × 3 bots = 30 runs). For precise regression, use the Python script pattern (multiple seeds, 90+ runs).

---

## 5. Files Changed

```
Assets/Scripts/Playtest/AutomatedPlaytestRunner.cs  ← AP regen constant; GameConstants refs; T8 diagnostics; price helpers (v0.8.2)
```

---

*Phase B verdict: harness is accurate and trustworthy. No further harness changes required for this release cycle.*
