# v0.9.3 Dice Animation Report

**Date:** 2026-05-17  
**Branch:** studio/release-polish-v1

---

## What Was Implemented

### Roll Feedback Flash (PlaytestUIRoot)

A post-roll coroutine `FlashRollFeedback(DiceRollResult)` fires each time `EventBus.OnDiceRolled` is raised.

**Color scheme:**
- Buff triggered: gold `(1, 0.85, 0.2)`
- Boss active, no trigger: orange `(1, 0.5, 0.15)`
- Normal roll: green `(0.3, 1, 0.6)`

**Timing:**
1. Immediately: `_rollFeedbackText.color = flash`
2. Hold 0.5 s at peak
3. Lerp back to white over 0.8 s (per-frame, `Time.deltaTime`)

**Roll screen feedback region:** Top 25% of main content area, `BgFeedback` background. Shows last roll as:
```
★  ZarAdı: rawRoll+bonus = FINAL hasar (TriggeredBuff, ...)
```

### Die Row Last-Roll Indicator (PlaytestDicePanel)

After a die is rolled, its row in the dice column shows:
```
→ N hasar ✓   (green, richText color tag)
```

Driven by `DiceInstance.hasBeenRolledThisTurn` + `lastRollFinalDamage`, both of which are reset by `DiceInstance.ResetForNewTurn()` at turn start.

---

## Design Rationale

- **No pre-roll animation:** Roll math is synchronous — there's no moment between "button pressed" and "result known" to show spinning dice. A fake delay would break game feel.
- **Post-roll flash:** Gives clear visual feedback of what was rolled without blocking input.
- **Die row indicator:** Player can see which dice have been used without scanning the log.

---

## What Was Not Implemented

- Particle effects or sprite animation (out of scope for prototype phase)
- Sound effects (no audio system yet)
- Per-face highlight on rolled face

---

## Verification Checklist

- [ ] Roll in RollPhase → feedback text updates immediately
- [ ] Flash fires green for normal roll
- [ ] Flash fires gold when a buff triggers
- [ ] Flash fires orange during boss turn
- [ ] Die row shows "→ N hasar ✓" after roll
- [ ] Die row clears at next turn start
- [ ] Multiple rolls in same turn accumulate in log; feedback text shows most recent
