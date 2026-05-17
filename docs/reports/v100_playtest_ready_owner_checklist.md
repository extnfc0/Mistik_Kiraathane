# OVER ROLL — v1.0 Playtest-Ready Owner Checklist

**Date:** 2026-05-17
**Branch:** studio/release-polish-v1
**Tag:** v0.9.9
**Purpose:** Owner final go/no-go before merging to main.
**Instructions:** Work through each section top to bottom. Mark PASS or FAIL.
Sign off at the bottom. The entire session should take one sitting
(approximately 20–30 minutes). Do not skip sections.

---

## Section 1 — Setup

### Item 1.1 — Enter Play Mode without compile errors

**How to trigger it:**
1. Open Unity with the project loaded on branch `studio/release-polish-v1`.
2. Click the Play button in the Editor toolbar.
3. Watch the Console window for the first 10 seconds.

**What to look for:**
The Console shows zero red Error lines and zero Exception lines during
startup. The game canvas appears on screen.

**Pass criteria:** Console is free of Error and Exception entries immediately
after Play Mode starts.

- [ ] PASS
- [ ] FAIL

---

### Item 1.2 — Playtest UI canvas renders (not a blank screen)

**How to trigger it:**
1. While in Play Mode from Item 1.1, look at the Game view.

**What to look for:**
Three distinct vertical regions are visible: a dark left rail (approx. 200px
wide), a dice column (approx. 250px wide), and a larger main content area
to the right. The left rail shows the text "OVER ROLL" in lavender at the
top and six nav buttons at the bottom.

**Pass criteria:** All three columns are visible with no overlapping or
zero-width panels.

- [ ] PASS
- [ ] FAIL

---

## Section 2 — Boss Balance

### Item 2.1 — T8 boss target score is 65, not 82

**How to trigger it:**
1. Click "↺  NEW RUN" in the left rail to start a fresh run.
2. Advance through turns using "▶  START ROLL" then "✓  END TURN" until
   the turn counter in the left rail reads "TURN 8".
3. Look at the "TGT" value displayed next to the turn number in the left
   rail.

**What to look for:**
The TGT label beside "TURN 8" reads **65**. It must not read 82 or any
other value.

**Pass criteria:** TGT = 65 on Turn 8. Any other value is a failure.

- [ ] PASS
- [ ] FAIL

---

### Item 2.2 — Boss incoming warning fires at Turn 7

**How to trigger it:**
1. Continuing from Item 2.1 (or start a new run and advance to Turn 7).
2. At the moment Turn 7 begins (after clicking END TURN on Turn 6), watch
   the log panel in the PLAY screen.

**What to look for:**
A log line appears that reads:
`[Warn] Boss incoming next turn! (T8)`

This line is generated automatically by `OnTurnStarted` in PlaytestUIRoot
when `IsBossTurn(turnNumber + 1)` is true.

**Pass criteria:** The exact warning log line is present in the log panel
at Turn 7 start, without any manual action by the owner.

- [ ] PASS
- [ ] FAIL

---

### Item 2.3 — Boss activates automatically at Turn 8 (no button press needed)

**How to trigger it:**
1. Advance to Turn 8 by clicking "✓  END TURN" on Turn 7.
2. Do not click the "★  FIGHT BOSS" button.
3. Observe the phase badge and boss banner in the left rail.

**What to look for:**
- The phase badge in the left rail changes to "★  BOSS TURN" (dark red
  background, `BadgeBoss` color).
- The boss banner (a dark red card below the damage bar) becomes visible
  showing boss HP (e.g. "80 / 80 HP").
- A log line appears: `=== TURN 8 — ★ BOSS TURN! ===`
- A second log line appears: `⚔️ [BossName] activated! HP: [N]`

These are all produced by `TurnManager.StartTurn()` calling
`_bossManager.ShouldActivateOnTurn(8)` automatically.

**Pass criteria:** Boss activates without the owner clicking "★  FIGHT BOSS".
Phase badge and boss banner both update.

- [ ] PASS
- [ ] FAIL

---

## Section 3 — HUD / Status Panel

### Item 3.1 — Damage progress bar fills toward target as rolls land

**How to trigger it:**
1. Start a fresh run. Click "▶  START ROLL" to enter Roll Phase.
2. Click any die in the Dice Column to select it, then click "ROLL" on
   that die.
3. Watch the damage progress bar in the left rail (below the Gold resource
   row, above the outcome line).

**What to look for:**
- Before any roll, the bar is empty (filled = 0).
- After each roll, the orange fill (`ColDamage`, hex #FF8844) extends
  further toward the right.
- The label above the bar updates to show "DMG  [current] / [target]".
- If damage reaches or exceeds target, the bar fill turns green
  (`ColSuccess`, hex #44FF88) and the label shows "✓ DMG [N] / [N]".

**Pass criteria:** The fill width visibly increases with each roll and
color changes to green on target met.

- [ ] PASS
- [ ] FAIL

---

### Item 3.2 — AP value decreases per roll

**How to trigger it:**
1. Note the AP value shown in the left rail (format: "X / Y") at the
   start of Roll Phase.
2. Click a die and roll it.
3. Read the AP value again immediately after.

**What to look for:**
The current AP number decreases by the cost of that roll. The label
uses cyan color (`ColAP`, hex #44DDDD).

**Pass criteria:** AP number is lower after a roll than it was before.
The cyan color is applied.

- [ ] PASS
- [ ] FAIL

---

### Item 3.3 — HP urgency warning triggers at HP = 1

**How to trigger it:**
1. Start a run.
2. Miss target score on Turn 1 and Turn 2 (skip rolling, click
   "⊘  SKIP" both turns) to lose 2 HP and reach HP = 1.
3. Observe the HP value in the left rail.

**What to look for:**
At HP = 1, the HP value displays as bold text with an exclamation mark
(e.g. **"1 !"**) and the color changes from the standard red (`ColHP`
#FF5555) to a brighter, more saturated red (`new Color(1f, 0.2f, 0.2f)`).
At HP = 2 or higher, the text is plain (no "!") and uses the standard
ColHP red.

**Pass criteria:** At HP = 1, the "!" appears and color is visibly
brighter/more urgent than at HP = 2.

- [ ] PASS
- [ ] FAIL

---

### Item 3.4 — Turn outcome label appears after turn ends

**How to trigger it:**
1. During Roll Phase, roll enough to meet the target score, then click
   "✓  END TURN".
2. The turn advances and Market Phase begins. Look below the damage bar
   in the left rail for the outcome line.

**What to look for:**
A single-line label appears showing one of:
- `✓ T[N] HIT  [damage]/[target]` in green (`ColSuccess` #44FF88) for
  a hit, or
- `✗ T[N] MISS  [damage]/[target]` in red (`ColBoss` #FF4444) for a miss.

The outcome line is only shown during Market Phase. It disappears when
Roll Phase begins again.

**Pass criteria:** The correct symbol (✓ or ✗) and damage/target values
appear in the left rail during Market Phase after every turn.

- [ ] PASS
- [ ] FAIL

---

## Section 4 — Visual Identity

### Item 4.1 — Three-column layout: no overlap between columns

**How to trigger it:**
1. While in Play Mode, look at the Game view at any screen.

**What to look for:**
- Left Rail: dark navy-purple background (`BgRail` #0F0F22), fixed at the
  left edge.
- Dice Column: same `BgRail` color, immediately to the right of the left
  rail, no gap wider than 2px.
- Main Content: transparent background, fills the remaining width.
- No panel bleeds into another's space.

**Pass criteria:** The three regions are visually distinct with no content
from one column overlapping another at any screen.

- [ ] PASS
- [ ] FAIL

---

### Item 4.2 — Semantic colors are readable: HP red, AP cyan, Gold gold, Damage orange

**How to trigger it:**
1. Start a run and enter Roll Phase so all resource values are populated.
2. Look at the resource rows in the left rail.

**What to look for:**
- HP icon/value is clearly red (hex #FF5555).
- AP icon/value is clearly cyan (hex #44DDDD).
- Gold icon/value is clearly gold/yellow (hex #FFD700).
- The damage progress bar fill is clearly orange (hex #FF8844) when below
  target.
All four are distinguishable from each other without ambiguity.

**Pass criteria:** All four resource colors are identifiable as semantically
distinct at a glance.

- [ ] PASS
- [ ] FAIL

---

### Item 4.3 — No debug/spreadsheet aesthetic — dark framed cards are present

**How to trigger it:**
1. Navigate to the MARKET screen by clicking the "MARKET" nav button.
2. Look at the market offer list.

**What to look for:**
Each offer is displayed as a dark card with a visible border. Cards are
not plain white rows, HTML tables, or flat spreadsheet rows. The background
is dark blue-purple (`BgCard` #141428). Item names use rarity-tinted colors
(white for Common, green for Uncommon, blue for Rare, gold for Legendary).
The overall palette is dark and styled, not utilitarian grey or white.

**Pass criteria:** Market offers are rendered as styled dark cards with
colored borders and rarity-colored text. No plain white or grey row style
is visible.

- [ ] PASS
- [ ] FAIL

---

## Section 5 — Navigation and Screens

### Item 5.1 — Active nav tab is visually distinct from inactive tabs

**How to trigger it:**
1. Click the "MARKET" nav button in the left rail.
2. Compare the MARKET button background to the other five nav buttons.

**What to look for:**
The active tab (MARKET in this case) has a noticeably brighter, more
saturated blue-purple background (`BtnNavActive` #4444AA approx). All
inactive tabs have a darker, muted background (`BtnNavInactive` #1A1A38
approx). The difference is visible without close inspection.

**Pass criteria:** The active nav button is clearly distinguishable from
inactive buttons by background color alone.

- [ ] PASS
- [ ] FAIL

---

### Item 5.2 — All six screens open cleanly with correct header titles

**How to trigger it:**
1. Click each of the six nav buttons in turn: PLAY, MARKET, INVENTORY,
   PASSIVES, DICE SHOP, HELP.
2. After each click, read the header title in the main content area.

**What to look for:**
Each screen shows the correct header title in the top bar:
- PLAY   → "▶  ROLL PHASE"
- MARKET → "◆  MARKET"
- INVENTORY → "■  INVENTORY"
- PASSIVES → "◈  PASSIVES"
- DICE SHOP → "⬡  DICE SHOP"
- HELP → "?  HOW TO PLAY"

No screen is blank or shows another screen's content.

**Pass criteria:** All six screens open and display the correct header
title with no visual artifacts, overlapping content, or blank panels.

- [ ] PASS
- [ ] FAIL

---

## Section 6 — Market

### Item 6.1 — Unaffordable items are visually distinguished from affordable ones

**How to trigger it:**
1. Navigate to the MARKET screen.
2. Spend most of your starting gold so at least one item costs more than
   your current gold (or start a new run immediately and enter the market
   before earning gold).
3. Compare card borders and price badge colors between affordable and
   unaffordable items.

**What to look for:**
- Affordable items: `BorderNormal` (#2A2A50) border; price badge has a
  gold background (`BtnGold`) with gold text (`ColGold` #FFD700).
- Unaffordable items: dark red border (`0.20, 0.10, 0.10`) — visibly
  redder than the normal border; price badge has a dark red background
  with `ColBoss` (#FF4444) text.

**Pass criteria:** Unaffordable item cards have a visibly red-tinted border
and price badge compared to affordable items. The distinction requires no
inspection tooltip.

- [ ] PASS
- [ ] FAIL

---

### Item 6.2 — Affordability summary card is present and accurate

**How to trigger it:**
1. Navigate to the MARKET screen during Market Phase.
2. Look at the first card in the market list (above the offer cards).

**What to look for:**
A summary card displays:
- Current gold in yellow (e.g. "◆ 30g")
- Followed by one of three status strings:
  - "[N] items affordable" in green (`ColSuccess`) if the player can
    afford at least one item, or
  - "Not enough gold (min [X]g)" in red (`ColBoss`) if no items are
    affordable, or
  - "No items for sale" in muted color if the market is empty.

**Pass criteria:** The summary card is present at the top of the market
list and the status string matches the player's actual gold vs. the
cheapest available item price.

- [ ] PASS
- [ ] FAIL

---

## Section 7 — Roll Feedback

### Item 7.1 — Roll log entries appear in the log panel

**How to trigger it:**
1. Navigate to the PLAY screen.
2. Click a die in the Dice Column to select it and click "ROLL".
3. Watch the lower 72% of the main content area (the log panel).

**What to look for:**
A new log line appears in the log panel formatted as:
`[Roll] [DiceName]: [rawRoll]+[bonus] → [finalDamage]`
followed optionally by buff names in parentheses if buffs triggered.

**Pass criteria:** A [Roll] log line appears in the log panel immediately
after every roll action.

- [ ] PASS
- [ ] FAIL

---

### Item 7.2 — Post-roll color flash: gold for buff trigger, orange for boss, green for normal

**How to trigger it:**
1. Roll a die during a normal (non-boss) turn with no buff triggering.
   Observe the color of the large feedback text in the "SON ATIŞ" area
   (top 28% of the PLAY screen).
2. If a buff triggers on any roll, observe the feedback text color.
3. On Turn 8 (boss active), roll and observe the feedback text color.

**What to look for:**
- Normal roll (no buff, no boss): feedback text flashes green
  (`0.3f, 1f, 0.6f`) then fades to white over 0.8 seconds.
- Buff triggered: feedback text flashes gold (`1f, 0.85f, 0.2f`) then
  fades to white.
- Boss active (any roll during boss turn): feedback text flashes orange
  (`1f, 0.5f, 0.15f`) then fades to white.

**Pass criteria:** The flash color matches the roll condition on at least
one observed roll of each type (or all three types that occur during the
session).

- [ ] PASS
- [ ] FAIL

---

### Item 7.3 — Roll feedback text shows correct prefix symbol

**How to trigger it:**
1. Roll a die during a normal turn (no buffs, no boss). Read the prefix
   character before the dice name in the "SON ATIŞ" area.
2. Trigger a buff roll (if possible). Read the prefix.
3. Roll during the boss turn. Read the prefix.

**What to look for:**
- Normal roll: prefix is "▶"
- Buff triggered: prefix is "★"
- Boss active: prefix is "⚡"

**Pass criteria:** At least one roll is observed and the prefix matches
the condition described above.

- [ ] PASS
- [ ] FAIL

---

## Section 8 — Console Health

### Item 8.1 — Zero errors during a complete Turn 1 through Turn 8 run

**How to trigger it:**
1. Start a new run with "↺  NEW RUN".
2. Play through Turn 1 to Turn 8 by entering Roll Phase, rolling at least
   once per turn, and ending each turn.
3. Let boss auto-activate on Turn 8. Roll at least once. End Turn 8.
4. After Turn 8 resolves, look at the Unity Console window.

**What to look for:**
The Console contains zero red Error lines and zero Exception lines from
the moment Play Mode started through the end of Turn 8. Warning lines
(yellow) are acceptable if they are not exceptions.

**Pass criteria:** Console error count = 0 after a full Turn 1 → Turn 8
session.

- [ ] PASS
- [ ] FAIL

---

## Section 9 — Overall Verdict

### Item 9.1 — Visual identity matches "mystical kahvehane" — not a debug UI

**How to trigger it:**
1. Step back and look at the full Game view in Play Mode for 30 seconds
   across at least three different screens (PLAY, MARKET, and one other).

**What to look for:**
The UI reads as a designed game interface with:
- A consistent dark blue-purple color scheme (not grey/white developer panels)
- Rarity-colored text on card items (not monochrome debug rows)
- Styled resource indicators with icon glyphs (❤ ⬡ ◆)
- Framed card containers with visible colored borders
- A screen title bar with an accent stripe

It must not resemble an IMGUI debug panel, a Unity default UI skin, or a
spreadsheet-style list.

**Pass criteria:** The interface presents as a purposefully styled game UI
that aligns with the mystical/kahvehane aesthetic target. This is a
subjective judgment by the owner — mark PASS only if you would be
comfortable showing this screen to a new player as a first impression.

- [ ] PASS
- [ ] FAIL

---

## Sign-off

Complete section counts:

| Section | Items | PASS | FAIL |
|---|---|---|---|
| 1 — Setup | 2 | | |
| 2 — Boss Balance | 3 | | |
| 3 — HUD / Status | 4 | | |
| 4 — Visual Identity | 3 | | |
| 5 — Navigation | 2 | | |
| 6 — Market | 2 | | |
| 7 — Roll Feedback | 3 | | |
| 8 — Console Health | 1 | | |
| 9 — Overall Verdict | 1 | | |
| **TOTAL** | **21** | | |

### Decision

- [ ] **APPROVED FOR MERGE TO MAIN** — All blocking items pass, visual identity
  accepted. Signed: ___________________ Date: ___________________

- [ ] **REJECTED** — Reason: ___________________________________________
  Items failed: ___________________________________________________
  Return to: studio/release-polish-v1 for fixes before re-review.

---

*Checklist written by QA agent on 2026-05-17. All items are grounded in
PlaytestUIRoot.cs, PlaytestLeftRailPanel.cs, PlaytestStatusPanel.cs,
PlaytestMarketPanel.cs, PlaytestUIStyles.cs, GameConstants.cs,
BossManager.cs, and TurnManager.cs as read on that date.*
