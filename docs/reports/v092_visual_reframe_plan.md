# v0.9.2 Visual Reframe — Architecture Plan

**Branch:** studio/release-polish-v1  
**Date:** 2026-05-17  
**Scope:** Transform PlaytestUI from drawer-based debug dashboard into a screen-based, commercial-style game UI.

---

## 1. Chosen Architecture

**Option A — Refactor PlaytestUIRoot into a three-column screen-based layout.**

All existing panel logic (PlaytestMarketPanel, PlaytestInventoryPanel, etc.) is reused unchanged.
PlaytestUIRoot is rewritten with a new layout and screen-switching controller.
PlaytestTurnControlsPanel is replaced by the left rail.

---

## 2. Screen Map

```
[Left Rail 200px | Dice Column 250px | Main Content (fills rest)]
```

### Left Rail (persistent, 200px fixed)
- Game title badge
- Turn number + phase label
- Last-turn outcome line (✓/✗, Market Phase only)
- HP / AP / Gold stats (large, color-coded)
- Damage progress bar + target
- Boss HP bar / boss warning
- Action buttons: [ATIS FAZI] [TUR BİTİR] [GEÇ] [YENİ RUN] [PATRON BAŞLAT]
- Navigation buttons: [OYUN] [MARKET] [ENVANTER] [GLOBAL] [ZAR] [YARDIM]

### Dice Column (persistent, 250px fixed)
- PlaytestDicePanel — always visible
- Shows dice list + roll buttons + face grid when die selected
- Die rows updated to show last roll result (lastRollFinalDamage) when rolled

### Main Content Screens (switch by phase/nav)
| Screen | Auto-opens on | Content |
|---|---|---|
| OYUN (Roll) | RollPhase | Damage progress (top) · Roll feedback text · Mini log |
| MARKET | MarketPhase | PlaytestMarketPanel (60%) + PlaytestDetailPanel (40%) |
| ENVANTER | Manual | PlaytestInventoryPanel (60%) + PlaytestDetailPanel (40%) |
| KÜRESEL PASİF | Manual | PlaytestGlobalPassivePanel (60%) + PlaytestDetailPanel (40%) |
| ZAR MARKETİ | Manual | PlaytestDiceShopPanel |
| YARDIM | Manual | PlaytestHelpPanel |

---

## 3. Panels Reused Unchanged

- PlaytestMarketPanel ← no change
- PlaytestInventoryPanel ← no change
- PlaytestGlobalPassivePanel ← no change
- PlaytestDiceShopPanel ← no change (ShopWrap added in UIRoot)
- PlaytestHelpPanel ← no change
- PlaytestDetailPanel ← no change (three instances: market, inv, gp screens)
- PlaytestLogPanel ← no change (one instance in Roll screen)
- PlaytestHelpPanel ← no change

---

## 4. New / Replaced Files

| File | Change |
|---|---|
| PlaytestLeftRailPanel.cs | NEW — persistent left info rail |
| PlaytestUIRoot.cs | REWRITE — 3-column layout, screen system, dice animation |
| PlaytestUIStyles.cs | ADD — BgRail, BgHeader, FontStat, nav button colors |
| PlaytestDicePanel.cs | MINOR — show lastRollFinalDamage on rolled dice rows |
| PlaytestTurnControlsPanel.cs | KEPT (unused) — controls moved to left rail |

---

## 5. Dice Animation Plan

**Approach:** Post-roll color flash coroutine in PlaytestUIRoot (MonoBehaviour).

1. `OnDiceRolled` fires → update `_rollFeedbackText` with result summary
2. `StartCoroutine(FlashRollFeedback(result))` → bright color → fade to white over 1s
3. Roll screen shows: `▶ DiceName: raw+bonus = damage` (triggered buff: `★` prefix)
4. Color scheme: triggered buff = gold flash, boss active = orange flash, normal = green flash

**No pre-roll animation** — roll math is synchronous; delaying would change game feel.

---

## 6. Visual Style Changes

- Stronger panel backgrounds (BgRail darker, BgHeader with blue tint)
- FontStat = 20f for HP/Gold stats (larger than current FontNormal=16f)
- Nav buttons: active = blue highlight, inactive = dark
- Dividers between left rail sections
- Roll feedback area: dedicated UI region, not buried in log
- Dice rows: show "→ N hasar" when rolled this turn

---

## 7. What Is NOT Changed

- All roll math, buff system, boss logic, economy
- All existing panel class internals (only layout parents change)
- Buff equip flow (dice always visible = equip always possible)
- Balance constants (APPerTurn, boss targets, prices)
- Help text content
- Log colorization
