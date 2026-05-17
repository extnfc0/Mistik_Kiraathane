# v0.9.3 Visual Reframe — Verification Checklist

**Date:** 2026-05-17  
**Branch:** studio/release-polish-v1  
**Status:** PENDING — Unity Play Mode required

---

## How to Verify

Enter Play Mode in Unity. The PlaytestUIRoot MonoBehaviour builds UI at runtime (no scene prefabs). All checks are done by playing through a run.

---

## Layout Checks

- [ ] Left rail is 200px wide, dark blue-purple background
- [ ] Dice column is 250px wide, between rail and main content
- [ ] Main content fills the rest of the screen
- [ ] Screen header is 42px, shows current screen title in yellow
- [ ] No overlap between columns at 1920×1080 and smaller resolutions

## Left Rail — Stat Display

- [ ] "MİSTİK KIRAATHANE" title shows in yellow at top
- [ ] Turn number and phase show correctly (T1 / MARKET FAZI etc.)
- [ ] HP shows red, turns urgent (⚠) at 1 HP
- [ ] AP shows bar and current/max values
- [ ] Gold shows correctly
- [ ] Damage progress bar fills as dice are rolled
- [ ] Boss HP bar appears when boss is active
- [ ] Boss warning line (⚠ PATRON!) appears on turn before boss turn

## Left Rail — Buttons

- [ ] [ATIS FAZI] button only enabled during MarketPhase
- [ ] [TUR BİTİR] button only enabled during RollPhase
- [ ] [GEÇ] button only enabled during RollPhase
- [ ] [YENİ RUN] always enabled
- [ ] [PATRON BAŞLAT] triggers boss activation

## Navigation

- [ ] Clicking nav buttons switches main content screen
- [ ] Active nav button shows blue highlight
- [ ] RollPhase auto-switches to OYUN screen
- [ ] MarketPhase auto-switches to MARKET screen
- [ ] All 6 screens switch without error

## Roll Screen (OYUN)

- [ ] Roll feedback region visible in top 25% of content area
- [ ] "— henüz atış yapılmadı —" shown before first roll
- [ ] After roll: feedback text updates with result
- [ ] After roll: color flash fires (green/gold/orange)
- [ ] After 1.3s: feedback text color returns to white
- [ ] Log panel in bottom 75% shows roll entries

## Dice Column

- [ ] All owned dice shown as rows
- [ ] Selecting a die shows face grid below
- [ ] Roll button works and respects AP
- [ ] After roll: die row shows "→ N hasar ✓" in green
- [ ] After new turn: roll result indicator clears

## Market Screen (MARKET)

- [ ] Market panel shows in left 62%
- [ ] Detail panel shows in right 38%
- [ ] [?] inspect button populates detail panel
- [ ] Buff purchase works correctly

## Inventory Screen (ENVANTER)

- [ ] Inventory panel in left 62%, detail in right 38%
- [ ] Buff selection highlights in inventory list
- [ ] Equip flow: select die (dice col) → select buff (inventory) → equip
- [ ] Detail panel shows selected buff info

## Global Passive Screen (KÜRESEL PASİF)

- [ ] GP panel in left 62%, detail in right 38%
- [ ] GP offers appear at Turn 2+
- [ ] Buy GP works
- [ ] Owned GPs listed correctly

## Dice Shop Screen (ZAR MARKETİ)

- [ ] Shop panel renders, dice available to buy
- [ ] Buying dice adds to dice column immediately

## Help Screen (YARDIM)

- [ ] Help text renders without errors

## Regression — Economy

- [ ] Gold curves unchanged from v0.4.2 baseline
- [ ] Boss trigger at correct turn (GameConstants.IsBossTurn)
- [ ] AP reset works per turn

---

## Known Risks

1. **PlaytestDiceShopPanel ShopWrap:** Internal panel creates its own anchoring; the 320px ShopWrap wrapper may need height adjustment if shop items overflow.
2. **Left rail LayoutElement heights:** Total preferred heights in StatsArea (~350px) must fit the rail minus NavBar (192px). At 1080p rail height ~972px: 972 - 192 = 780px available, ~350px used — comfortable margin.
3. **Multiple Refresh() calls per event:** Each EventBus event triggers RefreshAll which clears and rebuilds dice content via ClearChildren. Should be fast enough at prototype scale but watch for GC spikes.
