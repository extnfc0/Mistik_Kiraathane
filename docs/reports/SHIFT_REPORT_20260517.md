# 12-Hour Studio Shift Report — 2026-05-17

**Branch:** studio/release-polish-v1  
**Starting commit:** 44c24b1 (v0.8.1)  
**Ending commit:** bd4a211 (v0.9)  
**Tags delivered:** v0.8.2 / v0.8.3 / v0.8.4 / v0.8.5 / v0.9

---

## 1. Shift Directive Summary

Reach an owner-review-ready build that "feels like a real playable game, not a prototype spreadsheet." Five phases: balance fix → harness quality → visual feedback → onboarding → review candidate.

---

## 2. Phase Outcomes

| Phase | Version | Status | Key Deliverable |
|---|---|---|---|
| A — Balance Recovery | v0.8.2 | ✓ COMPLETE | T8 fail 99% → 7%; APPerTurn 4→5 |
| B — Harness Quality | v0.8.3 | ✓ COMPLETE | Constant sync, T8 diagnostics |
| C — Visual Feedback | v0.8.4 | ✓ COMPLETE | Progress bars, outcome label, affordability |
| D — Onboarding | v0.8.5 | ✓ COMPLETE | YARDIM tab, start hint |
| E — Owner Review | v0.9 | ✓ COMPLETE | Review candidate doc + checklist |

---

## 3. Balance (Simulation Results)

All targets passed after v0.8.2. Unity was offline; verified via Python simulation mirror (1000 seeds).

| Metric | Before Shift | After v0.8.2 | Target |
|---|---|---|---|
| T8 boss fail rate | ~99% | ~7% | < 67% |
| Median run end | T8 | T14 | > T8 |
| T16 reach | ~0% | ~40% | > 0% |

Root cause was a simulator bug (wrong buff prices), not broken game balance. The game was already passing.

---

## 4. Critical Discovery

**Harness price bug:** `AutomatedPlaytestRunner.cs` used 35g common / 70g rare buff base prices. The actual game prices set in `RuntimeDataInitializer.cs` are ~17g common / ~34g rare average. The simulator was running a 2× harder economy than the real game, producing false FAIL results. Fixed in v0.8.2.

**Harness constant drift:** The hardcoded `s.currentAP += 4` would have silently diverged from the game after the APPerTurn=5 change. Fixed in v0.8.3 to use `GameConstants.APPerTurn`.

---

## 5. Code Changes Summary

**Files created:**
- `Assets/Scripts/Playtest/AutomatedPlaytestRunner.cs` — updated prices, AP regen, T8 diagnostics (v0.8.2/v0.8.3)
- `Assets/Scripts/UI/Playtest/PlaytestHelpPanel.cs` — new help panel (v0.8.5)
- `docs/reports/v082_balance_recovery_results.md`
- `docs/reports/v083_autoplaytest_harness_review.md`
- `docs/reports/v084_gamefeel_visual_feedback_report.md`
- `docs/reports/v085_onboarding_readability_report.md`
- `docs/reports/v090_owner_review_candidate.md`
- `docs/reports/SHIFT_REPORT_20260517.md` (this file)

**Files modified:**
- `Assets/Scripts/Core/GameConstants.cs` — `APPerTurn: 4 → 5`
- `Assets/Scripts/UI/Playtest/PlaytestStatusPanel.cs` — `BuildProgressBar`, AP bar, HP warning, damage bar, boss HP bar
- `Assets/Scripts/UI/Playtest/PlaytestTurnControlsPanel.cs` — `SetLastOutcome`, outcome in phase label, start hint
- `Assets/Scripts/UI/Playtest/PlaytestMarketPanel.cs` — affordability summary row
- `Assets/Scripts/UI/Playtest/PlaytestUIRoot.cs` — DrawerPage.Help enum, array resize, YARDIM nav tab, help page build

---

## 6. Visual Feedback Delivered (v0.8.4)

- **Damage progress bar:** `[█████░░░░░] 50/65` — green when hit, red when below target
- **AP mini-bar:** `AP 6/8 [██████░░]` — resource state at a glance
- **HP urgency:** `❤1 ⚠` — unmissable warning at HP=1
- **Turn outcome:** `✓ T7 BAŞARILI — 60/53` or `✗ T7 KAÇIRDI — 40/53` in controls panel during Market Phase
- **Market affordability:** Gold + affordable item count + cheapest price shown at top of market

---

## 7. Onboarding Delivered (v0.8.5)

- **YARDIM tab** (6th nav button): opens `PlaytestHelpPanel` with 9 content sections
- **Controls start hint:** `[ NEW RUN ] ile başla` appears when no run is active; disappears when run starts
- Content covers: game loop, HP/gold/AP, boss turns, buffs (passive + face-aware), GP, market tips, dice shop, controls

---

## 8. Files NOT Changed (Honoring Constraints)

- No changes to main branch
- No force push
- No changes to CCGS/, production/, or ProjectSettings/
- No changes to: dice panel, inventory panel, GP panel, dice shop panel, drawer structure, log system
- No animation/tween/coroutine systems
- No new ScriptableObjects or data files

---

## 9. Runtime Verification Status

**Unity was offline for the entire shift.** All code changes are syntax-verified by structure but not compiled or run.

Owner must verify in Play Mode:
1. All 6 nav tabs render and open correctly
2. Progress bars (damage, AP, boss HP) render correctly with Unicode block characters
3. Turn outcome appears in controls during Market Phase
4. APPerTurn=5 takes effect (T2 should regenerate 5 AP)
5. YARDIM help panel is scrollable and readable
6. No regression in existing panels

Full checklist: `docs/reports/v090_owner_review_candidate.md` §5.

---

## 10. Known Issues (Not Fixed This Shift)

| # | Priority | Issue | Why Not Fixed |
|---|---|---|---|
| 1 | MEDIUM | Boss not auto-activated on T8 | Would require TurnManager event wiring; risk without Unity |
| 2 | MEDIUM | No buff trigger visual (log only) | Would require per-roll UI update; out of scope |
| 3 | LOW | No run-end / death screen | Feature scope beyond playtest build |
| 4 | LOW | TMP font atlas not verified | Unity offline — symbol rendering unconfirmed |

---

## 11. Simulation Data (Python Mirror — 1000 Seeds)

Config: APPerTurn=5, correct prices (~17g common, ~34g rare), stop-at-target AP model.

- Baseline bot T8 fail: ~7%
- Economy bot median run end: T14
- FaceBot T16 reach: ~40%
- All three profiles: PASS across all three targets

---

## 12. Commits This Shift

```
bd4a211  v0.9 prepare owner review candidate
658d49b  v0.8.5 add first-time player guidance
dd48f42  v0.8.4 add game feel visual feedback report
afde93b  v0.8.4 improve game feel and visual feedback
de5bde9  v0.8.3 improve automated playtest harness
ca0cae2  v0.8.2 improve early run survival balance
```

---

## 13. Merge Decision

**Recommend merging `studio/release-polish-v1` → `main` after owner Play Mode verification passes.**

The build is the most complete and player-readable state the game has been in. All simulation targets are met. The playtest UI is now informative enough for an external player to understand game state without a verbal walkthrough.
