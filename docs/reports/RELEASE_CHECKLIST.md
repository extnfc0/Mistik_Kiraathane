# Mistik Kiraathane — Release Checklist

> **Purpose**: Gate criteria before any public release or external playtest.
> **Usage**: Work through each section in order. A section is PASS only when all items are checked.
> **Owner review**: Required on all OWNER items. Autonomous agent can handle AGENT items.

---

## How to Use This Checklist

- Mark items ✅ PASS, ❌ FAIL, or ⬜ NOT CHECKED
- Every FAIL must have a linked issue or inline fix note
- Do not mark a section PASS if any item is ❌
- Sections can be done in parallel except where marked **[SEQUENTIAL]**

---

## Section 1 — Gameplay Systems

### 1.1 Core Turn Loop

| # | Check | Who | Status |
|---|-------|-----|--------|
| 1.1.1 | Turn counter advances correctly T1→T2→… | AGENT | ⬜ |
| 1.1.2 | Phase sequence: MarketPhase → RollPhase → (repeat) | AGENT | ⬜ |
| 1.1.3 | Target score curve: T1=8, T2=12, T3=17, T4=23, T5=31, T6=41, T7=53 | AGENT | ⬜ |
| 1.1.4 | Run ends only when HP reaches 0 (no early termination) | AGENT | ⬜ |
| 1.1.5 | [NEW GAME] / restart resets all state cleanly | OWNER | ⬜ |

### 1.2 AP System

| # | Check | Who | Status |
|---|-------|-----|--------|
| 1.2.1 | T1 opens with 8/8 AP | AGENT | ⬜ |
| 1.2.2 | AP carryover: `min(prev + 4, 8)` each turn | AGENT | ⬜ |
| 1.2.3 | Rolling a die costs exactly 1 AP | AGENT | ⬜ |
| 1.2.4 | AP starvation never occurs with default dice and normal play | AGENT | ⬜ |
| 1.2.5 | AP bar displays current/max correctly in status bar | OWNER | ⬜ |

### 1.3 Economy

| # | Check | Who | Status |
|---|-------|-----|--------|
| 1.3.1 | Starting gold = 30g | AGENT | ⬜ |
| 1.3.2 | Gold reward per turn: `GetGoldRewardForTurn(turn)` returns correct values | AGENT | ⬜ |
| 1.3.3 | Efficiency bonus (+10g) on single-roll success | AGENT | ⬜ |
| 1.3.4 | Gold never goes negative from a valid purchase | AGENT | ⬜ |
| 1.3.5 | Player never feels gold-flooded early turns (T1–T4) | OWNER | ⬜ |
| 1.3.6 | Player never feels gold-starved to the point of 0 purchases by T4 | OWNER | ⬜ |

### 1.4 Boss Cycle

| # | Check | Who | Status |
|---|-------|-----|--------|
| 1.4.1 | Boss activates on T8, T16, T24, … | AGENT | ⬜ |
| 1.4.2 | Boss target = correct value (T8: see current balance doc) | AGENT | ⬜ |
| 1.4.3 | Boss HP = 80 on activation | AGENT | ⬜ |
| 1.4.4 | Boss takes cumulative damage across turns | AGENT | ⬜ |
| 1.4.5 | Boss fail = −2 HP | AGENT | ⬜ |
| 1.4.6 | Boss kill = +20g, +1 HP if HP < 3 | AGENT | ⬜ |
| 1.4.7 | Boss kill rate with 2+ common buffs is 40–70% (not a guaranteed wall) | OWNER | ⬜ |
| 1.4.8 | Second boss (T16) activates only if first is defeated or run is ongoing | AGENT | ⬜ |

### 1.5 Market and Buffs

| # | Check | Who | Status |
|---|-------|-----|--------|
| 1.5.1 | Market slots: 3 per turn (T1–T16) | AGENT | ⬜ |
| 1.5.2 | Buff offers refresh each Market Phase | AGENT | ⬜ |
| 1.5.3 | Reroll cost: 1g base, increases by 2g per reroll this turn | AGENT | ⬜ |
| 1.5.4 | Reroll discount: max −1g from Rehin OR Coupon (not additive) | AGENT | ⬜ |
| 1.5.5 | [AL] button disabled correctly when insufficient gold or wrong phase | AGENT | ⬜ |
| 1.5.6 | Level Up costs correct amount and raises market level | AGENT | ⬜ |
| 1.5.7 | Purchased buff appears in inventory immediately | OWNER | ⬜ |

### 1.6 Face System

| # | Check | Who | Status |
|---|-------|-----|--------|
| 1.6.1 | Buff-first equip flow: select buff → select die → select face | OWNER | ⬜ |
| 1.6.2 | Face constraints respected (Any/Odd/Even/High/Low) | AGENT | ⬜ |
| 1.6.3 | [ZAR'A TAK] / [YUZE TAK] / [YUZDEN KALDIR] all function correctly | OWNER | ⬜ |
| 1.6.4 | Equipped buff shows on die face in inventory | OWNER | ⬜ |
| 1.6.5 | Incompatible buff-face combos are rejected (not silently ignored) | AGENT | ⬜ |

### 1.7 Global Passive System

| # | Check | Who | Status |
|---|-------|-----|--------|
| 1.7.1 | GP market shows 0 offers at T1 | AGENT | ⬜ |
| 1.7.2 | GP market shows 2 offers at T2+ | AGENT | ⬜ |
| 1.7.3 | Max 3 GP slots per run | AGENT | ⬜ |
| 1.7.4 | All 8 GP effects fire correctly at the right hook | AGENT | ⬜ |
| 1.7.5 | GP market tab is discoverable without prompting | OWNER | ⬜ |

### 1.8 Dice Shop

| # | Check | Who | Status |
|---|-------|-----|--------|
| 1.8.1 | 4 dice purchasable: D6/15g, D8/30g, D12/50g, D20/90g | AGENT | ⬜ |
| 1.8.2 | Max 5 dice per run | AGENT | ⬜ |
| 1.8.3 | Purchased die appears in roll list immediately | OWNER | ⬜ |
| 1.8.4 | Dice shop locked outside Market Phase | AGENT | ⬜ |

---

## Section 2 — UI Readability

| # | Check | Who | Status |
|---|-------|-----|--------|
| 2.1 | Status bar: Tur, Faz, Altın, AP, Can, Hedef, Hasar, MktLvl — all visible and correct | OWNER | ⬜ |
| 2.2 | HP (Can) value is instantly readable without cross-referencing | OWNER | ⬜ |
| 2.3 | Target score (Hedef) value is visible before the roll phase begins | OWNER | ⬜ |
| 2.4 | Current gold (Altın) displayed with unit (g) — no ambiguity | OWNER | ⬜ |
| 2.5 | Turn number (Tur) is visible at all times | OWNER | ⬜ |
| 2.6 | Phase label (Faz) changes are visible and correct | OWNER | ⬜ |
| 2.7 | All 5 drawer tabs are labeled and distinct | OWNER | ⬜ |
| 2.8 | [?] inspect buttons are visible and tappable | OWNER | ⬜ |
| 2.9 | Detail card content is readable (font size ≥ 11pt equivalent) | OWNER | ⬜ |
| 2.10 | Buttons disabled state is visually distinct (not just grayed text) | OWNER | ⬜ |
| 2.11 | Rarity colors (Common/Rare) are distinguishable at a glance | OWNER | ⬜ |
| 2.12 | Sold items ([SATILDI]) are clearly marked and cannot be re-purchased | OWNER | ⬜ |

---

## Section 3 — Visual Clarity

| # | Check | Who | Status |
|---|-------|-----|--------|
| 3.1 | Background art does not obscure any UI text or buttons | OWNER | ⬜ |
| 3.2 | Dice icons distinguish D6 / D8 / D12 / D20 at a glance | OWNER | ⬜ |
| 3.3 | Buff icons are distinct from each other (no identical-looking pairs) | OWNER | ⬜ |
| 3.4 | Boss phase is visually distinct from non-boss turns | OWNER | ⬜ |
| 3.5 | HP changes (loss and gain) are visually communicated | OWNER | ⬜ |
| 3.6 | Market refresh (reroll) is visually communicated | OWNER | ⬜ |
| 3.7 | Font contrast: all text passes AA contrast on its background | OWNER | ⬜ |
| 3.8 | No clipping, overlapping, or truncated UI elements at 1920×1080 | OWNER | ⬜ |
| 3.9 | No clipping or layout breakage at 1280×720 | OWNER | ⬜ |

---

## Section 4 — Animation and Feedback

| # | Check | Who | Status |
|---|-------|-----|--------|
| 4.1 | Roll result is shown immediately (no noticeable delay) | OWNER | ⬜ |
| 4.2 | Damage total accumulates visibly turn to turn (not just end-of-turn jump) | OWNER | ⬜ |
| 4.3 | HP loss is communicated with a clear visual or audio cue | OWNER | ⬜ |
| 4.4 | Boss activation is communicated (not a silent stat change) | OWNER | ⬜ |
| 4.5 | Boss defeat is communicated with a distinct event | OWNER | ⬜ |
| 4.6 | Gold gain events are visible in the log or UI | OWNER | ⬜ |
| 4.7 | Buff purchase confirmation is communicated | OWNER | ⬜ |
| 4.8 | No UI freezes or hitch longer than 200ms during normal play | OWNER | ⬜ |
| 4.9 | Run-end screen (HP=0) is clearly a game-over state, not a bug | OWNER | ⬜ |

*Note: Animations and audio are out of scope for the current prototype. Items 4.1–4.9 apply to text/log feedback as a substitute.*

---

## Section 5 — Tutorial / Onboarding Clarity

| # | Check | Who | Status |
|---|-------|-----|--------|
| 5.1 | A first-time player can determine what to do on T1 without instruction | OWNER | ⬜ |
| 5.2 | Market phase purpose is clear without reading docs | OWNER | ⬜ |
| 5.3 | Roll phase purpose is clear without reading docs | OWNER | ⬜ |
| 5.4 | "Hedef" (target score) is understood as a goal to beat, not a leaderboard | OWNER | ⬜ |
| 5.5 | The GP tab is discovered within 2 turns without prompting | OWNER | ⬜ |
| 5.6 | The face equip flow can be completed without external help | OWNER | ⬜ |
| 5.7 | Reroll button purpose is self-evident | OWNER | ⬜ |
| 5.8 | Log drawer entries are understandable in Turkish or have clear intent | OWNER | ⬜ |
| 5.9 | The player understands they will face a boss on T8 before it happens | OWNER | ⬜ |
| 5.10 | Dice purchase value proposition is clear (why buy a bigger die?) | OWNER | ⬜ |

---

## Section 6 — Bug Stability

| # | Check | Who | Status |
|---|-------|-----|--------|
| 6.1 | Zero BLOCKER bugs open | AGENT | ⬜ |
| 6.2 | Zero HIGH bugs open | AGENT | ⬜ |
| 6.3 | All MEDIUM bugs documented with severity and no-runtime-impact confirmation | AGENT | ⬜ |
| 6.4 | Unity Console: zero Errors during normal T1–T16 gameplay | OWNER | ⬜ |
| 6.5 | Unity Console: zero Exceptions during normal T1–T16 gameplay | OWNER | ⬜ |
| 6.6 | TMP font warning present but confirmed cosmetic only | AGENT | ⬜ |
| 6.7 | No NullReferenceExceptions in the Console during run start | OWNER | ⬜ |
| 6.8 | Run restarts cleanly (no stale state from previous run) | OWNER | ⬜ |
| 6.9 | No infinite loop or hang detected in T1–T32 automated simulation | AGENT | ⬜ |
| 6.10 | `GoldBossKill = 30` dead constant removed or renamed before release | AGENT | ⬜ |

---

## Section 7 — Owner-Review Readiness

*Items the autonomous agent cannot verify — owner must sign off.*

| # | Check | Who | Status |
|---|-------|-----|--------|
| 7.1 | Owner has played at least 3 full runs end-to-end in the current build | OWNER | ⬜ |
| 7.2 | T8 boss feels like a meaningful challenge (not a wall, not trivial) | OWNER | ⬜ |
| 7.3 | Face equip UX is intuitive enough for an external player without coaching | OWNER | ⬜ |
| 7.4 | The overall arc (T1–T8) feels like a complete game loop | OWNER | ⬜ |
| 7.5 | GP market feels like a meaningful strategic layer | OWNER | ⬜ |
| 7.6 | Turkish copy is consistent and readable | OWNER | ⬜ |
| 7.7 | No feature feels clearly unfinished in a way that would embarrass in external playtest | OWNER | ⬜ |
| 7.8 | Screenshot / recording of run looks presentable for sharing | OWNER | ⬜ |

---

## Section 8 — Release-Candidate Readiness

*[SEQUENTIAL] — complete all sections 1–7 first.*

| # | Check | Who | Status |
|---|-------|-----|--------|
| 8.1 | All Section 1–7 items are ✅ PASS or explicitly accepted as known deferred | AGENT | ⬜ |
| 8.2 | `docs/current-state.md` updated with HEAD commit and final verdict | AGENT | ⬜ |
| 8.3 | All new docs uploaded to NotebookLM project memory | AGENT | ⬜ |
| 8.4 | No uncommitted code changes | AGENT | ⬜ |
| 8.5 | Branch pushed and PR (or merge) reviewed | AGENT | ⬜ |
| 8.6 | Build exported (if applicable for this release type) | OWNER | ⬜ |
| 8.7 | Owner has given final go/no-go | OWNER | ⬜ |

---

## Deferred Features (Do Not Check Until Designed)

These are explicitly out of scope for the current release gate. Do not add to any checklist section above until a design doc exists:

- Win condition (`EndRun(true)`)
- Uncommon rarity tier
- New Global Passives (beyond 8)
- Save/load system
- Sound / music
- Animated UI transitions
- Multiplayer / async
- Tutorial system (formal)

---

*This checklist was generated 2026-05-16. Update Section 1.4.2 (boss target) when v0.5.1 patch is applied.*
