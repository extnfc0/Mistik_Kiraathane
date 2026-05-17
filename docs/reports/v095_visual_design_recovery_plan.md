# v0.9.5 Visual Design Recovery Plan

**Date:** 2026-05-17  
**Branch:** studio/release-polish-v1  
**Status:** Pre-implementation  

---

## 1. Failure Analysis

v0.9.4 passed all 40+ functional checks but was rejected on visual quality. Root cause: the three-column layout was implemented with the same debug-panel aesthetic as the original PlaytestUI. Every screen is a grid of colored rows and label cells — the "HTML table" look. No visual hierarchy, no card depth, no game identity.

Specific failures:
- **Left rail:** Looks like a server monitoring dashboard. Raw label strings ("HP: 3/3", "AP: 8/8") in a stack with no visual weight or grouping.
- **Market:** Flat HRow rows with icon, text blob, and buttons. Indistinguishable from a spreadsheet.
- **Dice column:** Cramped 80px rows. Die identity invisible — just a label with embedded stats.
- **Detail panel:** Single text block in an empty box. Feels like a tooltip, not an inspector.
- **Roll screen:** Feedback text at top, log below. No central focus, no die spotlight, no target display.
- **Global Passive / DiceShop / Help:** Inherited the same row-table aesthetic.

---

## 2. Target Visual Identity — Mistik Kiraathane

**Mood:** Kahvehane/mystical. A secret game parlour. Warm candlelight against deep darkness.  
**Palette:**
- Background: `#080814` (near-black, deep navy)
- Panel surface: `#0F0F22` (dark blue-gray)
- Card surface: `#141428` (slightly lighter)
- Border: `#2A2A50` (muted indigo)
- Accent (selected/active): `#4444AA` (medium indigo)
- Gold / currency: `#FFD700`
- AP (action): `#44DDCC` (teal)
- HP: `#FF5555` (red)
- Damage: `#FF8844` (orange)
- Success: `#44FF88` (green)
- Warning/boss: `#FF4444` (danger red)
- Text primary: `#DDDDEE`
- Text secondary: `#7777AA`
- Text disabled: `#444466`

**Panel style:** Framed cards with a subtle border. Sections grouped inside cards. Empty space used as breathing room, not filled with more rows.

**Typography hierarchy:**
- Screen header: 20px bold, accent color or gold
- Card title: 17px bold, primary text
- Stat value: 22px bold, resource color (HP=red, AP=teal, gold=yellow)
- Stat label: 13px, secondary text
- Body: 15px, primary text
- Hint/disabled: 13px italic, disabled text

---

## 3. Screen Redesign Map

### Left Rail (HUD)
Replace debug stack with a proper game HUD:
- **Phase badge** at top: large pill badge showing current phase name (MARKET FAZI / ATIŞ FAZI) in phase color
- **Turn block:** "TUR N" in secondary text, target score as large number with `/TGT` label
- **Resource cluster:** Three resource rows with large icon + large value + small label:
  - ❤ HP value (red, 22px)
  - AP bar visual + value (teal)
  - ◆ Gold value (gold)
- **Damage progress:** Full-width progress bar with fraction label, color shifts as damage fills
- **Boss warning banner:** Only visible on boss turns — red background, "PATRON!" text, boss HP
- **Nav section (bottom):** 6 nav buttons with selected underline/accent
- **Action cluster (above nav):** 3-5 action buttons grouped as a block

### Market Screen
Replace row table with card grid:
- **Section title:** "MARKET — Tur N" with reroll/level-up actions in header row
- **Offer cards (vertical stack):** Each item is a card block:
  - Top row: rarity badge (color + label) + item name (bold)
  - Middle row: effect text (secondary color, 15px, wrapping)
  - Bottom row: price badge (gold icon + price) + [AL] button
  - On hover/selected: card border brightens
- **Empty slot:** Dashed border card with "Satıldı" label

### Dice Column (Loadout)
Replace HRow rows with die cards:
- Each die is a card:
  - Header: die name bold + AP cost badge (`1 AP`)
  - Subline: capacity bar (filled faces / max)
  - Buff line: equipped buffs list (or "Buff yok")
  - Roll result line (appears after roll): `→ 4 hasar` in success green
  - Footer: [ROLL xAP] button full-width
- Selected die: card border brightens to accent

### Detail Panel
Add contextual empty state + proper card layout:
- **Empty state:** Icon + "Bir öğe seçin" hint + 2–3 shortcut hints
- **Card inspector:** Item name (bold header), rarity badge, divider, effect (readable paragraph), valid dice list, price badge, action hint line

### Roll Screen
Central focus layout:
- **Target block (top third):** Large "TGT: 8" and "DMG: 4" display, progress bar
- **Die spotlight (middle):** Last rolled die name + result flash + feedback text
- **Log (bottom third):** Scrolling roll history

### Boss Visual State
- BgRail and BgHeader shift to danger palette when `IsBossTurn(currentTurn)`
- Phase badge changes to red "PATRON TURU"
- Boss HP bar appears in left rail below damage bar

### Help Screen
- Section cards for: Nasıl Oynanır, Fazlar, Ekonomi, Zarlar
- Each section: card with title row + bulleted body text

---

## 4. Component Redesign List

**PlaytestUIStyles.cs additions:**
- Full palette constants (BgBase, BgPanel, BgCard, BorderNormal, BorderAccent, etc.)
- Phase color lookup `PhaseColor(GamePhase)`
- Boss danger colors

**PlaytestUIHelpers.cs additions:**
- `CreateCard(parent, color, border)` — framed panel with border image
- `CreateBadge(parent, text, bg, fg)` — pill/rounded label
- `CreateResourceRow(parent, icon, value, label, color)` — stat display row
- `CreateProgressBar(parent, width, height)` — returns fill + frame RTs
- `CreateScreenHeader(parent, text)` — large section title
- `CreateSectionCard(parent, title, height)` — card with title + content area
- `CreatePhaseBadge(parent, text, color)` — phase pill

---

## 5. Implementation Sequence

| # | File | Commit | Tag |
|---|------|--------|-----|
| 1 | This plan doc | v0.9.5 plan | — |
| 2 | PlaytestUIStyles.cs, PlaytestUIHelpers.cs | v0.9.6 style system | — |
| 3 | PlaytestLeftRailPanel.cs | v0.9.6 left rail | — |
| 4 | PlaytestMarketPanel.cs | v0.9.7 market cards | — |
| 5 | PlaytestDicePanel.cs | v0.9.7 dice loadout | — |
| 6 | PlaytestDetailPanel.cs | v0.9.7 detail card | — |
| 7 | PlaytestUIRoot.cs (roll screen, boss state) | v0.9.8 roll+boss | — |
| 8 | PlaytestGlobalPassivePanel.cs, PlaytestDiceShopPanel.cs, Help | v0.9.8 remaining | — |
| 9 | Play Mode visual verification | — | v0.9.9 |

---

## 6. Success Criteria

- Left rail looks like a game HUD, not a debug monitor
- Market offers look like purchasable product cards
- Dice column looks like loadout slots, not a status table
- Roll screen has a clear central focal point
- No screen feels like a HTML table or admin panel
- All functional checks from v0.9.4 continue to pass
