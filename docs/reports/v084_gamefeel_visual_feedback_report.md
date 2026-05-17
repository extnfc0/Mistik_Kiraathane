# v0.8.4 Game Feel / Visual Feedback Report

**Branch:** studio/release-polish-v1  
**Date:** 2026-05-17  
**Scope:** Visual feedback polish for status clarity, turn outcome, market affordability.

---

## 1. Changes Applied

### 1a. Damage Progress Bar (`PlaytestStatusPanel.cs`)

**Before:** `Hedef:65  Hasar:50` — player must do mental math.

**After:** `[█████░░░░░] 50/65` — colored bar shows progress toward target.
- Bar fills proportionally: `value/max × width` blocks
- Color: **green** (`HexSuccess`) when damage ≥ target, **red** (`HexHP`) when below
- Label: `✓70` when hit (just shows surplus), `50/65` when below target
- Function: `BuildProgressBar(value, max, width)` — generic, replaces old `BuildHPBar(pct, width)`

Boss HP bar also updated to use `BuildProgressBar(bossHP, bossMaxHP, 10)` — consistent with damage bar.

### 1b. AP Mini-Bar (`PlaytestStatusPanel.cs`)

**Before:** `AP 6/8` — text only.

**After:** `AP 6/8 [██████░░]` — visual resource bar.
- Shows AP depletion at a glance
- Particularly useful after heavy rolling: instantly see remaining AP

### 1c. HP Urgency Warning (`PlaytestStatusPanel.cs`)

**Before:** HP=1 shows in orange color only.

**After:** HP=1 shows `❤1 ⚠` with warning symbol — unmissable even on quick glance.

### 1d. Turn Outcome in Controls Panel (`PlaytestTurnControlsPanel.cs`, `PlaytestUIRoot.cs`)

**Before:** No per-turn result shown in controls; player must read log.

**After:** During Market Phase, phase label shows two lines:
```
◆ MARKET FAZI
✓ T7 BAŞARILI — 60/53   ← green
```
or
```
◆ MARKET FAZI
✗ T7 KAÇIRDI — 40/53    ← red
```

**Implementation:**
- `PlaytestTurnControlsPanel.SetLastOutcome(bool hit, int dmg, int tgt, int turn)` stores last result
- Called from `PlaytestUIRoot.OnPhaseChanged(TurnEnd)` — captures `totalDamage` and `GetCurrentTargetScore()` before resolution clears turn state
- Displayed on next Market Phase `Refresh()`

### 1e. Market Affordability Summary (`PlaytestMarketPanel.cs`)

**Before:** Player opens market, must scan each item to see what they can afford.

**After:** Summary row at top of market:
```
◆120g  Karşılanabilir: 3 ürün  (En ucuz: 17g)    ← green if can afford
◆12g   Yetersiz altın           (En ucuz: 17g)    ← red if can't afford
```
Computed on every market refresh — shows current gold, affordable item count, cheapest available price.

---

## 2. What Was NOT Changed (Out of Scope)

- No animation/tween/coroutine systems added (Unity offline, too risky)
- No icon asset changes (PlaytestIconProvider unchanged)
- No layout or panel structure changes
- No font or size changes
- No changes to dice panel, inventory panel, GP panel, dice shop panel
- Drawer system unchanged
- Log system unchanged (ColorizeLine patterns were good from v0.6/v0.7)

---

## 3. Visual Verification Required (Unity offline)

Owner should verify in Play Mode:

| Check | Expected |
|---|---|
| Status bar line 2 | Shows `[████░░░░░░] 30/65` in red when rolling, `[████████████] ✓80` in green when hit |
| AP bar | Shows `AP 5/8 [█████░░░]` after 3 rolls |
| HP=1 state | Shows `❤1 ⚠` in orange |
| Boss HP bar | Shows `[████░░░░░░] 40/80` depleting as player rolls |
| Controls panel | After ending a turn, next Market Phase shows turn outcome below phase name |
| Market panel | Top of market shows gold + affordable item count |

---

## 4. Files Changed

```
Assets/Scripts/UI/Playtest/PlaytestStatusPanel.cs      ← damage bar, AP bar, HP warning, BuildProgressBar
Assets/Scripts/UI/Playtest/PlaytestTurnControlsPanel.cs ← SetLastOutcome, outcome in phase label
Assets/Scripts/UI/Playtest/PlaytestMarketPanel.cs      ← affordability summary row
Assets/Scripts/UI/Playtest/PlaytestUIRoot.cs           ← OnPhaseChanged captures turn outcome
```
