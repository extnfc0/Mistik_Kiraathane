# v0.9 Owner Review Candidate

**Branch:** studio/release-polish-v1  
**Date:** 2026-05-17  
**Status:** READY FOR OWNER REVIEW  
**Build:** HEAD at `658d49b` (v0.8.5)

---

## Executive Summary

Mistik Kiraathane has been polished from prototype state (v0.4.3, verified 2026-05-16) to a release-review-ready vertical slice over a single studio shift. The core game loop is complete, balanced, and comprehensible. This document is the owner's checklist to confirm the build before merging to main.

---

## 1. Balance Verification ✓

| Metric | v0.8.1 (broken) | v0.8.5 (current) | Target |
|---|---|---|---|
| T8 boss fail rate | ~99% | ~7% | < 67% |
| Median run end | T8 (boss) | T14 | > T8 |
| T16 reach | ~0% | ~40% | > 0% |
| Starting AP/turn | 4 | 5 | — |

**Root cause found and fixed (v0.8.2):** Automated harness used 35g/70g buff prices; actual game prices are 17g/34g average. Balance was never broken in game — only in the simulator. Single constant change: `APPerTurn: 4 → 5` to reach T16.

---

## 2. Phase Checklist

### Phase A — v0.8.2 Balance Recovery ✓
- [x] Found root cause: harness price bug (35g vs actual 17g)
- [x] Corrected harness prices to match `RuntimeDataInitializer.cs`
- [x] `GameConstants.APPerTurn` changed 4 → 5
- [x] Simulation: T8 fail 7%, median T14, T16 reach 40% — all PASS
- [x] Committed, tagged v0.8.2, pushed

### Phase B — v0.8.3 Harness Quality ✓
- [x] Fixed hardcoded `+ 4` in harness advance-turn (now uses `GameConstants.APPerTurn`)
- [x] Starting state uses `GameConstants` constants (HP, gold, maxAP)
- [x] Added T8 diagnostics (AP at T8, damage on T8, common buffs at T8) to SimResult and report
- [x] Committed, tagged v0.8.3, pushed

### Phase C — v0.8.4 Visual Feedback ✓
- [x] Damage progress bar: `[█████░░░░░] 50/65` — green when hit, red when below
- [x] AP mini-bar: `AP 6/8 [██████░░]` — resource depletion at a glance
- [x] HP urgency: `❤1 ⚠` warning symbol at HP=1
- [x] Turn outcome in controls: `✓ T7 BAŞARILI — 60/53` / `✗ T7 KAÇIRDI — 40/53`
- [x] Market affordability summary row: gold + item count + cheapest price
- [x] Boss HP bar updated to use `BuildProgressBar` (consistent with damage bar)
- [x] Committed, tagged v0.8.4, pushed

### Phase D — v0.8.5 First-Time Player Comprehension ✓
- [x] YARDIM tab in bottom nav → scrollable "NASIL OYNANIR?" help panel
- [x] Help covers: game loop, resources, boss turns, buffs, face system, GP, market tips, controls
- [x] Controls panel start hint: "[ NEW RUN ] ile başla" when no run active
- [x] Committed, tagged v0.8.5, pushed

---

## 3. Feature State

| Feature | Status | Notes |
|---|---|---|
| Core dice rolling | ✓ Complete | Roll Phase, AP cost, damage accumulation |
| Market / reroll / level up | ✓ Complete | Price scaling, affordability display |
| Buff system (passive) | ✓ Complete | Buy → inventory → equip → die |
| Buff system (face-aware) | ✓ Complete | Face selection, face-bound triggering |
| Global Passive (GP) | ✓ Complete | 3 slots, T2 unlock, 8 passives |
| Boss encounter | ✓ Complete | T8/T16 cadence, HP loss on miss, boss HP bar |
| Dice shop | ✓ Complete | Extra dice purchasable |
| HP / gold / AP economy | ✓ Verified | Python simulation 1000-seed PASS |
| Detail card / [?] inspect | ✓ Complete | Market buffs, GP offers, owned GP |
| Log system | ✓ Complete | Mini-log + full log drawer with colorized output |
| Automated playtest harness | ✓ Complete | 3 bots, markdown report, T8 diagnostics |
| Onboarding / help | ✓ Complete (v0.8.5) | YARDIM tab, controls start hint |

---

## 4. Known Issues (Pre-Review)

| Priority | Issue | Impact |
|---|---|---|
| MEDIUM | `bossManager.ActivateBoss()` call not wired to automatic T8 trigger | Owner must press [ START BOSS ] manually in playtest |
| MEDIUM | No visual feedback for buff trigger mid-roll (only log output) | Player learns from log, not the dice panel |
| LOW | No run-end screen or death animation | Run ends abruptly; player presses NEW RUN |
| LOW | Font rendering may vary (TMP atlas not verified offline) | Symbols (✓ ✗ ★ ❤ ⚠ ◆ █ ░) need Play Mode verify |

These are known limitations of the playtest build, not blockers for review.

---

## 5. Owner Verification Checklist (Unity Play Mode Required)

**Core loop:**
- [ ] Press NEW RUN → T1 Market Phase starts with 30g, 3 HP, AP 8/8
- [ ] Buy a buff → appears in inventory
- [ ] Equip buff to die → die capacity decreases
- [ ] Press ENTER ROLL PHASE → dice rolls begin, AP decreases
- [ ] Reach damage target → green bar + ✓ label
- [ ] Press END TURN → gold awarded, turn advances, Market Phase resumes
- [ ] Controls panel shows ✓/✗ outcome at top of next Market Phase

**Boss:**
- [ ] ⚠ PATRON YAKINLAŞIYOR warning appears on T7
- [ ] Press START BOSS on T8 → boss HP bar appears in top status
- [ ] Hit T8 target (65) → boss HP depletes, no HP loss
- [ ] Miss T8 target → 1 HP lost, ❤ drops to 2

**Visual feedback:**
- [ ] AP bar depletes correctly as dice are rolled
- [ ] HP=1 shows `❤1 ⚠` in orange/red
- [ ] Market affordability row shows correct count and cheapest price
- [ ] Progress bar fills proportionally (test at 30/65 and 80/65)

**Help panel:**
- [ ] YARDIM tab in bottom nav is visible and clickable
- [ ] Help text is readable, scrollable, all sections present
- [ ] Controls hint shows on fresh launch before NEW RUN

**No regression:**
- [ ] Inventory panel: equip/remove works
- [ ] Global Passive panel: offers appear T2+, can buy
- [ ] Dice shop: extra die purchasable
- [ ] Log panel: roll results, phase changes, gold gains all logged

---

## 6. Merge Recommendation

**Recommendation: MERGE WHEN OWNER VERIFICATION PASSES**

All simulation targets are met. The feature set covers everything in the v0.5 playtest plan. The UI is informative enough for a first-time observer to understand the game state without explanation.

**Suggested next steps after merge:**
1. Run a live playtest session (1-2 external players)
2. Address the MEDIUM issue: wire automatic boss activation on boss turn start
3. Consider v1.0 milestone: run-end screen, death screen, basic SFX

---

## 7. Branch / Tag Summary

| Tag | Commit | Description |
|---|---|---|
| v0.5.1 | — | Boss target 99 → 65 |
| v0.6 | — | UI readability pass |
| v0.7 | — | Visual polish |
| v0.8 | f1c7eed | Owner review vertical slice prep |
| v0.8.1 | 44c24b1 | Post-fix simulation verify |
| v0.8.2 | ca0cae2 | Balance recovery (price bug fix, AP+1) |
| v0.8.3 | de5bde9 | Harness quality (constant sync, T8 diags) |
| v0.8.4 | afde93b | Visual feedback (bars, outcome, affordability) |
| v0.8.5 | 658d49b | Onboarding (help panel, start hint) |
