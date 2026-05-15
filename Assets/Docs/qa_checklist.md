# Mistik Kiraathane — M11 QA Checklist

> **Created:** 2026-05-07  
> **Purpose:** Manual test record for the MVP. Run before and after any change.  
> **How to use:** Open Unity, press Play, work through each section. Mark P (pass) or F (fail). If fail, open a bug report (Section 10) before fixing anything.  
> **Reference:** `Assets/Docs/milestone_map.md` for file ownership per symptom.

---

## KNOWN STARTING VALUES (do not change without updating this doc)

| Field | Value | Source |
|-------|-------|--------|
| Starting health | 3 | `GameConstants.StartingHealth` |
| Starting gold | 30 | `GameConstants.StartingGold` |
| AP at turn start | 8/8 | StartingAP=4 + APPerTurn=4, capped at MaxAP=8 |
| Turn 1 target score | 8 | `GameConstants.GetTargetScore(1)` |
| Turn 2 target score | 12 | `GameConstants.GetTargetScore(2)` |
| Turn 8 target score | ~82 | `GetBossTargetScore(8)` = (53+68)/2 × 1.35 |
| Gold per turn | +15 (T1) to +30 (T6+) | `GameConstants.GetGoldRewardForTurn()` |
| Efficiency bonus | +10 | `GameConstants.GoldEfficiencyBonus` (1-roll success) |
| Max dice | 5 | `GameConstants.MaxDiceCount` |
| Market slots | 3 (T1-16) / 4 (T17+) | `GameConstants.GetMarketSlotCountForTurn()` |
| Boss turns | T8, T16, T24... | `GameConstants.IsBossTurn(n)` = n % 8 == 0 |

---

## 1. BASIC LOOP TEST

> Run this first on every session. If any step fails, stop and file a bug report before continuing.

**Test date:** ___________  **Tester:** ___________  **Unity version:** 6000.4.5f1

| # | Action | Expected Result | P/F | Notes |
|---|--------|-----------------|-----|-------|
| 1 | Press Play | No red console errors. UI appears within 1 second. | | |
| 2 | Check status bar | Shows: `Tur:1 \| Faz:MarketPhase \| Altın:15 \| AP:6/6` and `Can:3 \| Hedef:8 \| Hasar:0 \| MktLvl:1` | | |
| 3 | Check dice panel | Shows 1× Kahve Zarı. Info: `AP:1 \| Cap:0/10 \| Buff yok`. Roll button shows `[ROLL KAPALI]`. | | |
| 4 | Check market panel | Shows 4 buff slots. Each has name, rarity tag, price, capacity cost, description, [AL] button. | | |
| 5 | Check dice shop | Shows `Mevcut Zarlar: 1 / 5`. 4 buy buttons visible with names and prices. | | |
| 6 | Check log panel | Shows run-start log lines: "MİSTİK KIRAATHANE — Yeni Run", starting stats, "Market Fazı başladı." | | |
| 7 | Buy a market buff | Click [AL] on the cheapest affordable buff. Gold decreases by buff price. Slot shows [SATILDI]. | | |
| 8 | Check inventory | Bought buff appears in ■ ENVANTER panel. | | |
| 9 | Select die | Click [SEÇ] on Kahve Zarı row. Row highlights green. Selection text shows "Seçili Zar: Kahve Zarı". | | |
| 10 | Select buff | Click [SEÇ] on inventory buff row. Row highlights. Selection text shows "Seçili Buff: \<name\>". Equip button activates. | | |
| 11 | Equip buff | Click [ EQUIP: SEÇİLİ BUFF → SEÇİLİ ZAR ]. Buff disappears from inventory. Dice info line shows buff name. Die Cap updates. | | |
| 12 | Enter Roll Phase | Click [ ENTER ROLL PHASE ]. Phase changes to RollPhase. Log: "[Faz] Atış Fazına geçildi." | | |
| 13 | Check phase gates | [AL] / Reroll / LevelUp / Shop buy buttons ALL greyed. Equip button greyed. Roll button now shows `[ROLL 1AP]` and is clickable. | | |
| 14 | Roll die | Click `[ROLL 1AP]`. AP drops from 6 to 5. Log shows roll result. Status bar Hasar increases. | | |
| 15 | Check log | Log shows roll value (e.g. "Kahve Zarı: 4"). Hasar in status bar equals roll result. | | |
| 16 | End Turn | Click [ END TURN ]. Log shows "Tur sonu toplam hasar: X". Pass (✅) or fail (❌) vs target 8. | | |
| 17 | Turn pass check | If damage ≥ 8: log shows "✅ Başarılı!". Gold increases by +15 (or +25 if efficiency bonus). Health unchanged. | | |
| 18 | Turn fail check | If damage < 8: log shows "❌ Başarısız!". Health drops by 1. Gold still increases by +15. | | |
| 19 | Next turn starts | Turn counter becomes 2. Phase returns to MarketPhase. New market slots generated. AP refreshes. | | |

**Section result:** _____ / 19 passed

---

## 2. PHASE GATING TEST

**Test date:** ___________

### MarketPhase — allowed actions

| # | Action | Expected | P/F | Notes |
|---|--------|----------|-----|-------|
| 1 | Buy market buff | [AL] buttons active (if gold ≥ price) | | |
| 2 | Reroll market | [REROLL] button active | | |
| 3 | Level Up market | [LEVEL UP] button active | | |
| 4 | Buy dice from shop | Shop buy buttons active (if gold ≥ price and dice < 5) | | |
| 5 | Select die | [SEÇ] buttons respond | | |
| 6 | Select buff | [SEÇ] in inventory responds | | |
| 7 | Equip buff | Equip button active when die + buff both selected | | |
| 8 | Enter Roll Phase | [ ENTER ROLL PHASE ] button active | | |

### MarketPhase — blocked actions

| # | Action | Expected | P/F | Notes |
|---|--------|----------|-----|-------|
| 9 | Roll button | Shows `[ROLL KAPALI]`, not clickable | | |
| 10 | END TURN button | Greyed, not clickable | | |
| 11 | PASS TURN button | Greyed, not clickable | | |

### RollPhase — allowed actions

| # | Action | Expected | P/F | Notes |
|---|--------|----------|-----|-------|
| 12 | Roll die (sufficient AP) | `[ROLL XAP]` button clickable, fires roll | | |
| 13 | END TURN | Button active, resolves turn | | |
| 14 | PASS TURN | Button active, fires EndTurn with 0 damage | | |

### RollPhase — blocked actions

| # | Action | Expected | P/F | Notes |
|---|--------|----------|-----|-------|
| 15 | Buy market buff | [AL] buttons greyed | | |
| 16 | Reroll / Level Up | Buttons greyed | | |
| 17 | Buy dice | Shop buy buttons greyed | | |
| 18 | Equip button | Greyed, not clickable | | |
| 19 | ENTER ROLL PHASE | Greyed, not clickable | | |

### Turn end → MarketPhase return

| # | Action | Expected | P/F | Notes |
|---|--------|----------|-----|-------|
| 20 | After END TURN | Phase returns to MarketPhase | | |
| 21 | After return | Market/equip/shop buttons re-activate | | |
| 22 | After return | Roll button deactivates (`[ROLL KAPALI]`) | | |

**Section result:** _____ / 22 passed

---

## 3. DICE & AP TEST

**Test date:** ___________

### Purchase tests

| # | Action | Expected | P/F | Notes |
|---|--------|----------|-----|-------|
| 1 | Buy D8 (Nargile Zarı, 35g) | Gold −35. Dice count: 2/5. D8 appears in dice panel. | | |
| 2 | Buy D12 (Rakı Zarı, 60g) | Gold −60. Dice count: 3/5. D12 appears in dice panel. | | |
| 3 | Buy D20 (Efendi Zarı, 100g) | Gold −100. Dice count: 4/5. D20 appears in dice panel. | | |
| 4 | Buy one more die | Dice count: 5/5. | | |
| 5 | Try to buy 6th die | All shop buy buttons greyed (MaxDiceCount=5 enforced). | | |
| 6 | Try to buy when gold < cost | Specific button greyed for that die type. Others may be active. | | |
| 7 | Try to buy in RollPhase | All shop buy buttons greyed regardless of gold. | | |

### AP tests

| # | Action | Expected | P/F | Notes |
|---|--------|----------|-----|-------|
| 8 | Roll D6 (1 AP cost) | AP drops by 1. Status bar shows AP:5/6. | | |
| 9 | Roll D8 (2 AP cost) | AP drops by 2. | | |
| 10 | Roll D12 (3 AP cost) | AP drops by 3. | | |
| 11 | Roll D20 (4 AP cost) | AP drops by 4. | | |
| 12 | Roll until AP = 0 | All roll buttons grey out (shows `[AP YETERSİZ]`). | | |
| 13 | AP at turn start | After EndTurn→new turn: AP = min(prev+3, 6). If was 0 → becomes 3. If was 5 → becomes 6. | | |
| 14 | Efficiency bonus | Roll exactly once and get damage ≥ target → gold +25 (+15 base +10 bonus). | | |

**Section result:** _____ / 14 passed

---

## 4. MARKET TEST

**Test date:** ___________

### Slot and purchase tests

| # | Action | Expected | P/F | Notes |
|---|--------|----------|-----|-------|
| 1 | Count market slots at turn start | Exactly 4 slots visible, each with a buff. | | |
| 2 | Verify each slot has: name, rarity, price, capacity, description | All 4 slots show complete info. | | |
| 3 | Buy a buff | Slot changes to [SATILDI] (grey). Gold decreases by exact price. | | |
| 4 | Sold slot [AL] button | [AL] button replaced by [SATILDI] label, not clickable. | | |
| 5 | Try to buy with insufficient gold | [AL] button greyed for that slot only. | | |

### Reroll test

| # | Action | Expected | P/F | Notes |
|---|--------|----------|-----|-------|
| 6 | Note current buff names | Write them down to verify reroll changes them. | | |
| 7 | Reroll market | All unsold slots regenerate with new buffs. Gold decreases by reroll cost (default Level 1: 20g). | | |
| 8 | Sold slot after reroll | Sold slots remain [SATILDI] after reroll (already-bought slot not regenerated). | | |

### Level up test

| # | Action | Expected | P/F | Notes |
|---|--------|----------|-----|-------|
| 9 | Level Up market | MktLvl in status bar increments from 1 to 2. Gold decreases by level-up cost. | | |
| 10 | Level 2 reroll cost | Reroll button text changes to show Level 2 cost (35g). | | |
| 11 | Level up to max (4) | [LEVEL UP] button disappears when MktLvl = 4. | | |

### RollPhase lock test

| # | Action | Expected | P/F | Notes |
|---|--------|----------|-----|-------|
| 12 | Enter Roll Phase | All [AL] buttons, Reroll, Level Up grey out immediately. | | |
| 13 | End turn → MarketPhase | All market buttons reactivate. New slots generated. | | |

**Section result:** _____ / 13 passed

---

## 5. INVENTORY & EQUIP TEST

**Test date:** ___________

| # | Action | Expected | P/F | Notes |
|---|--------|----------|-----|-------|
| 1 | Buy a buff | Buff appears in ■ ENVANTER list immediately. | | |
| 2 | Buy second buff | Second buff appears below first in inventory list. | | |
| 3 | Selection text before selection | "Seçili Zar: (yok) / Seçili Buff: (yok)" | | |
| 4 | Select die | Click [SEÇ] on dice row. Die row goes green. Selection text updates: "Seçili Zar: Kahve Zarı". | | |
| 5 | Select a different die | Previous die deselects. New die shows "< SEÇİLİ". | | |
| 6 | Select buff | Click [SEÇ] on inventory row. Row highlights. Selection text updates: "Seçili Buff: \<name\>". | | |
| 7 | Select a different buff | Previous buff deselects. New buff shows "< SEÇİLİ". | | |
| 8 | Equip button state — no die selected | Equip button greyed (die required). | | |
| 9 | Equip button state — no buff selected | Equip button greyed (buff required). | | |
| 10 | Equip button state — both selected + MarketPhase | Equip button active (green). | | |
| 11 | Equip buff to die | Click Equip. Buff disappears from inventory. Dice row info line shows buff name. | | |
| 12 | Capacity update after equip | Die Cap display increases by buff's capacityCost. (e.g. Telve Büyüsü: Cap:3/10 after equip to D6) | | |
| 13 | Equip second buff if capacity allows | Second buff equips. Cap increases again. | | |
| 14 | Equip beyond capacity | Attempt to equip buff whose cap cost would exceed remaining capacity. Equip fails. Log shows error. | | |
| 15 | Equip button disabled in RollPhase | After entering Roll Phase, Equip button greys out even with die + buff selected. | | |
| 16 | New Run resets selection | Press NEW RUN. Selection text resets: "(yok) / (yok)". Equip button greys. | | |

**Section result:** _____ / 16 passed

---

## 6. DAMAGE BASELINE TEST

> Tests bare rolls with no buffs equipped. Establishes the pipeline floor.

**Test date:** ___________

| # | Action | Expected | P/F | Notes |
|---|--------|----------|-----|-------|
| 1 | New run, no buffs equipped | Kahve Zarı shows "Buff yok". | | |
| 2 | Enter Roll Phase | Roll button activates. | | |
| 3 | Roll D6 | Log shows a value between 1 and 6 (inclusive). | | |
| 4 | Hasar in status bar | Equals the logged roll value. | | |
| 5 | Roll again (AP permitting) | Log shows new roll. Hasar accumulates (sum of both rolls). | | |
| 6 | AP cost verified | Each D6 roll costs exactly 1 AP. | | |
| 7 | End turn — pass | Roll ≥ 8 total → "✅ Başarılı! X/8". Gold +15 (or +25 if single roll). Health unchanged. | | |
| 8 | End turn — fail | Roll < 8 total → "❌ Başarısız! X/8". Health drops 1 (from 3 to 2). Gold +15. | | |
| 9 | Roll D8 bare | Buy D8, equip no buffs, enter Roll Phase, roll → value between 1–8. | | |
| 10 | Roll D12 bare | Roll → value between 1–12. | | |
| 11 | Roll D20 bare | Roll → value between 1–20. | | |
| 12 | Turn damage resets each turn | After EndTurn → new turn → Hasar resets to 0. | | |

**Section result:** _____ / 12 passed

---

## 7. BUFF TEST MATRIX

> **Do not test yet.** Fill in PASS/FAIL column after M6, M7, M8 verification milestones.  
> Setup column describes minimum conditions to trigger the effect.  
> Each buff should be tested in isolation (fresh run, one buff equipped, no other buffs).

| Buff Name | Rarity | Setup Required | Expected Effect | Test Steps | Expected Log Evidence | PASS/FAIL | Notes | If Fail → Milestone |
|-----------|--------|----------------|-----------------|------------|-----------------------|-----------|-------|---------------------|
| **Telve Büyüsü** | Common | Equip to any die | +2 to roll result (additive, step 7) | 1. Equip to D6. 2. Roll. 3. Compare raw vs final. | "Telve Büyüsü: +2" or final ≥ raw+2 | | | M6 |
| **Çay Bardağı Kırığı** | Common | Equip to any die | +3 if raw roll is ODD; 0 if EVEN | 1. Roll until you see odd raw. Check +3. 2. Roll until even. Check +0. | "+3" on odd, no bonus on even | | | M6 |
| **Tavla Pionu** | Common | Equip to die with a neighbor die | +1 to adjacent die's result | 1. Have 2+ dice. 2. Equip to die A. 3. Roll die A then die B. 4. Die B gets +1. | "+1 neighbor bonus" visible | | | M6 |
| **Nazar Boncuğu** | Common | Equip to any die | Blocks first health loss this run | 1. Equip. 2. Fail target score. 3. Check health. First loss blocked. 4. Fail again — health drops. | "🛡️ Can kaybı engellendi!" on first fail | | Check once per run only | M6 |
| **Duman Halkası** | Rare | Equip to any die | Roll twice, use higher | 1. Equip to D6. 2. Roll. 3. Log shows 2 rolls. Final = higher. | Two roll values logged, higher chosen | | | M7 |
| **Kehribar Tespih** | Rare | Equip to any die | ×1.5 multiplier, rounded up | 1. Equip to D6. 2. Roll. 3. Verify final = ceil(raw × 1.5). e.g. raw=3 → 5, raw=4 → 6. | Multiplier application visible | | | M7 |
| **Okeyin Laneti** | Rare | Equip to middle die of 3+ dice | Left+right neighbors +2; self −1 | 1. Have 3 dice. 2. Equip to middle. 3. Roll all. 4. Neighbors each +2, middle die −1. | "+2" logged for neighbors, "−1" for self | | | M7 |
| **Mangal Közü** | Rare | Equip to any die; roll 3+ dice in one turn | ×2 only when rollCount ≥ 3 | 1. Equip to a die. 2. Roll 3 dice in same turn. 3. Third+ roll gets ×2. 2 rolls: no bonus. | "×2 Mangal Közü" logged only on 3rd+ roll | | | M7 |
| **Rakı Cesareti** | Rare | Equip to any die | Effective max +50% (D6 → max 9) | 1. Equip to D6. 2. Roll many times. 3. At least some rolls should exceed 6. | Roll values above base max observed | | Statistical test | M7 |
| **Hacivat'ın Gölgesi** | **Rare** *(coded Rare; see note)* | Need a previous roll this turn with a higher value | Copies highest roll made so far this turn | 1. Roll another die first (e.g. D8 rolls 7). 2. Roll Hacivat die. 3. Hacivat result = 7. | Result equals previously highest value | | **Bug check: rarity shows as Rare not Legendary** | M7 |
| **Falcının Küresi** | Legendary | Equip to any die | See roll result; accept or reroll | 1. Equip. 2. Roll. 3. UI should prompt accept/reject. | Player choice dialog appears | | **NOT surfaced in Playtest UI** — will likely do nothing until M8 wires UI | M8 |
| **Peygamber Devesi** | Legendary | Equip to any die; need max roll (e.g. D6=6) | Critical hit → all dice reroll at 0 AP | 1. Equip to D6. 2. Roll until result = 6 (max). 3. All other dice should auto-reroll free. | "Kritik! Peygamber Devesi..." or similar | | Rare trigger; may need many attempts | M8 |
| **Yıldız Falı** | Legendary | Equip to D20 (D20 only) | Roll result always = 25, ignores actual roll | 1. Buy D20. 2. Equip Yıldız Falı. 3. Roll. 4. Result always 25. | Roll result = 25 every time | | D20 only; verify rejection on other dice | M8 |
| **Çift Altı Büyüsü** | Legendary | Equip to D20; need 2+ dice to roll same raw value | ×3 total turn damage if 2+ dice match | 1. Have 2+ dice. 2. Equip to D20. 3. Roll until two dice match raw value. 4. Total ×3. | "×3 Çift Altı Büyüsü" at turn end | | D20 only; statistical; hard to force | M8 |
| **Cinli Nargile** | Legendary | Equip to D20 (D20 only) | Total turn damage ×2 at turn end | 1. Buy D20. 2. Equip Cinli Nargile. 3. Roll some dice. 4. End Turn. 5. Total is doubled. | "×2 Cinli Nargile" at turn end | | D20 only | M8 |

> **Note on Hacivat'ın Gölgesi:** Created with `BuffRarity.Rare` in `RuntimeDataInitializer.cs` despite being listed under the `// LEGENDARY` comment. Appears in Rare market pool. Verify whether this is intentional before M7 testing.

---

## 7B. v0.2.2 NEW BUFF TEST MATRIX

> Test each buff in isolation: fresh run, one buff equipped, no other buffs unless specified.
> Log evidence column: exact string expected in the combat log panel.

| Buff | Rarity | Setup | Action | Expected Result | Log Evidence | PASS/FAIL | Notes |
|------|--------|-------|--------|-----------------|--------------|-----------|-------|
| **Iskambil As** | Common | Equip to D6 | Roll until result = 6 (max) | +5 bonus applied | "Iskambil As: Max roll: +5" | | Max = 6 on D6 bare; roll < 6 should give +0 |
| **Cay Tabagi** | Common | Health must be exactly 1 (take 2 damage). Equip to D6. | First roll from that die | +4 bonus | "Cay Tabagi: Low health first roll +4" | | At health 2 or 3: no bonus. Second roll same die: no bonus |
| **Bozuk Para** | Common | Equip to D6. Start turn with low AP (e.g. 1 AP). | Roll D6 | AP refunded by +1 after roll. AP must not exceed max | "Bozuk Para: +1 AP refunded" | | Only fires once per turn globally across all Bozuk Para copies |
| **Kibrit Kutusu** | Common | Equip to D6 | Roll D6 | +6 to roll result | "Kibrit Kutusu: +6" | | Pass turn: no penalty. Fail turn score: -5 gold penalty |
| **Kibrit Kutusu penalty** | Common | Equip. Roll. Ensure target NOT met. End turn. | End turn (fail) | -5 gold lost at turn end | "Kibrit Kutusu: target missed, -5 gold" | | Penalty fires only once even if 2 copies equipped |
| **Kira Makbuzu** | Uncommon | Equip 1 copy to D6 | End turn | +3 gold at turn end | "Kira Makbuzu: +3 gold (total this turn: 3)" | | |
| **Kira Makbuzu stacking** | Uncommon | Equip 2 copies (need 2 dice) | End turn | +4 gold total (+3 first, +1 second) | Two log lines: +3 then +1 | | Third copy: +5 total. Cap at +6. |
| **Teneke Tabla** | Uncommon | Equip to D8 (2 AP cost) | First roll from D8 | AP cost shown as 1 (reduced from 2) | "Teneke Tabla: roll cost -1 AP" | | Second roll same die: no discount. D6 (1 AP): costs 0 AP first roll. D20 (4 AP): costs 3 AP. |
| **Ayna Kirigi** | Uncommon | Equip to first die. Have second die to roll. | Roll first die (even raw) then roll second | Second die gets +5 | "Ayna Kirigi: next die +5" then "Ayna Kirigi applied: +5" | | Odd raw roll: second die gets -1 |
| **Domino Sonu** | Rare | Equip to D6. Buy a second die. | Roll second die FIRST, then roll D6 with Domino Sonu | Domino Sonu die gets +3 | "Domino Sonu: +3 from roll order (1 prior dice)" | | First die rolled: +0. Second: +3. Third: +6. Fourth+: +9 cap. |
| **Rehin Bileklik** | Rare | Equip to any die | Open market, check reroll cost | Reroll cost reduced by 1 (min 1) | Reroll button shows discounted cost | | Does not stack: 2 copies = same -1 discount |
| **Rehin Bileklik penalty** | Rare | Equip. Fail turn target. | End turn (fail) | -5 gold at turn end | "Rehin Bileklik: failed turn, -5 gold" | | Only fires once per turn |
| **Esnafin Defteri** | Legendary | Equip to D6. Keep 2 buffs unequipped in inventory. | Start next turn | +4 gold at turn start (2 unequipped x2) | "Esnafin Defteri: +4 gold from 2 unequipped buffs" | | Cap: 7 unequipped buffs = +14. 8+ still +14. No-stack: second copy gives no extra. |

**Delayed buff:**

| Buff | Status | Reason |
|------|--------|--------|
| Zar Sandigi | DELAYED — not in game | Health-AP trade too risky without health visibility. Will revisit in v0.5. |

**Regression after v0.2.2:**

| # | Check | Expected |
|---|-------|----------|
| 1 | All 15 existing buffs still work | No regressions in Telve, Duman, Kehribar, etc. |
| 2 | Uncommon buffs appear in market | [Uncommon] tag shown in green in market panel |
| 3 | Market Level 1 never shows Legendary | Run many turns at Level 1, confirm no Legendary |
| 4 | Market Level 4 shows all 4 rarities | Level up market, confirm Uncommon/Rare/Legendary visible |
| 5 | Gold curve unchanged | Turn 1 = +15 gold reward, not affected by Kira Makbuzu |
| 6 | Reroll cost baseline unchanged | Without Rehin Bileklik: Level 1 reroll = 1g base |

---

## 8. BOSS TEST MATRIX

**Zabıta Baskını** — HP: 80, Activates: Turn 3, Seals: 1 buff (2 when HP < 40)

**Test date:** ___________

| # | Action | Expected | P/F | Notes |
|---|--------|----------|-----|-------|
| 1 | Click [ START BOSS ] debug button | Log shows: "⚔️ Zabıta Baskını başladı! HP: 80" | | Tests debug activation path |
| 2 | Continue to turn 3 without debug | At start of turn 3, boss activates automatically. Log shows activation. | | Tests automatic activation |
| 3 | HP visible in log | Boss HP logged on activation. | | Check if HP also needs to show in status bar |
| 4 | Roll and End Turn after boss active | Log shows boss absorbing damage. HP should decrease by total turn damage. | | |
| 5 | Deal < 80 total damage to boss | Log shows boss HP > 0 after turn. Boss remains active. | | |
| 6 | Verify seal: 1 buff sealed at start of turn | Log or visual indication shows 1 buff sealed. Sealed buff skipped in DamageResolver step 1. | | |
| 7 | Equip 2 buffs, verify only 1 sealed | With boss HP ≥ 40: exactly 1 buff sealed per turn. | | |
| 8 | Reduce boss HP below 40 | Log or behavior indicates HP < 40. Seals increase from 1 to 2 buffs. | | Requires significant damage |
| 9 | Verify 2 buffs sealed when HP < 40 | With 2+ buffs equipped: 2 are sealed. Sealed buffs skipped in pipeline. | | |
| 10 | Sealed buff effect | Rolling die with sealed buff should NOT apply that buff's effect. | | |
| 11 | Deal total ≥ 80 damage to boss across turns | Boss HP reaches 0. Log shows defeat message. | | May take many turns |
| 12 | Boss defeat gold award | On defeat: log shows `+20 Altın` (GoldBossKill = 20). Gold increases. | | |
| 13 | Seals after defeat | Turn after defeat: no seals applied. All buffs fire normally. | | |
| 14 | New Run after boss active | Press NEW RUN. Boss state resets. Boss not active on new Turn 1. | | |

**Section result:** _____ / 14 passed

---

## v0.4.2 — Global Passive Balance Tuning

> Added: 2026-05-15. Run after v0.4.2 patch is applied.

| # | Check | Method | Expected | P/F |
|---|-------|--------|----------|-----|
| 1 | Turn 1 GP market locked | Start new run, open Global drawer on Turn 1 | Shows "Turn 2'de açılır." — no buy buttons for GP offers | |
| 2 | Turn 2 GP market opens | Advance to Turn 2, open Global drawer | Shows 2 GP offers with buy buttons | |
| 3 | SingleDieStarter bonus | Buy SingleDieStarter, roll exactly 1 die, End Turn | Log shows "+4 hasar (tek atış turu)" — NOT +6 | |
| 4 | SingleDieStarter inactive | Buy SingleDieStarter, roll 2+ dice, End Turn | No "+4 hasar" in log | |
| 5 | LowFaceBoost bonus | Buy LowFaceBoost, roll a 1 or 2 | Log shows "+2 hasar (atış 1/2)" — NOT +3 | |
| 6 | LowFaceBoost per-roll | Roll two dice, both show 1 or 2 | Both trigger: two "+2 hasar" lines in log | |
| 7 | OddPreference bonus | Buy OddPreference, first roll is odd | Log shows "+4 hasar" — NOT +5 | |
| 8 | OddPreference once-per-turn | OddPreference active, roll odd twice | Only first odd roll gives +4; second gives nothing | |
| 9 | InventoryInvestor cap | Buy InventoryInvestor, hold 6+ unequipped buffs | Turn start log shows "+3 altın" (cap) — NOT +5 | |
| 10 | InventoryInvestor partial | Buy InventoryInvestor, hold 4 unequipped buffs | Turn start log shows "+2 altın" | |
| 11 | Common GP prices | Open Global drawer Turn 2, observe offer prices | Common offers priced 35g or 38g (not 28–32g) | |
| 12 | RerollCoupon no free reroll | Buy RerollCoupon, reroll market | Reroll costs min 1g — never 0g | |
| 13 | Rehin + Coupon no stack | Equip RehinBileklik AND own RerollCoupon, reroll | First reroll costs 1 less total (not 2 less); min 1g | |
| 14 | No other gameplay changed | Run full turn with face buffs, multiple dice | Face system, buff effects, target scores, gold rewards all unchanged | |

**Section result:** _____ / 14 passed

---

## 9. REGRESSION TEST

> Run this short checklist after ANY change to the codebase, however small.  
> If all 10 pass, the change is safe. If any fail, revert before investigating.

**Run after every change:**

| # | Check | Method | Expected | P/F |
|---|-------|--------|----------|-----|
| 1 | Compile: 0 errors | Check Unity Console after save | Console shows no red errors | |
| 2 | Compile: 0 critical warnings | Check Unity Console | No CS* errors in console | |
| 3 | Play: no runtime errors | Press Play, wait 3 seconds | No red NullReferenceException | |
| 4 | UI visible | Press Play | Playtest UI layout appears with all 5 regions | |
| 5 | Status bar correct | Press Play | Shows Tur:1, Faz:MarketPhase, Altın:15, AP:6/6, Can:3 | |
| 6 | Market shows 4 buffs | Press Play | 4 slots visible with buff info | |
| 7 | Phase gate: RollPhase | Enter Roll Phase | Roll button activates. [AL] buttons deactivate. | |
| 8 | Roll fires | Enter Roll Phase, click roll | AP decreases. Log shows result. | |
| 9 | End Turn fires | Click End Turn | Log shows damage total. Turn counter increments. | |
| 10 | Log works | Perform any action | Log panel shows message(s) within 1 second | |

> **Decision rule:** 10/10 = safe to merge. Any fail = revert and investigate. Do not ship a partial regression.

---

## 10. BUG REPORT TEMPLATE

> Copy and fill this out for every bug found during testing. File before fixing.

```
═══════════════════════════════════════════
BUG REPORT
Date:
Tester:
QA Section:        (e.g. "Section 5 — Inventory / Equip, Step 14")
═══════════════════════════════════════════

Bug:
  (One-line description of the wrong behavior)

Milestone:
  (Which milestone owns this? e.g. M4, M6, M10)

Steps to reproduce:
  1.
  2.
  3.

Expected:
  (What should happen)

Actual:
  (What actually happened)

Console errors:
  (Paste any red console lines here, or "None")

Files likely involved:

---

## v0.3.2 — Clarity & Readability Test Matrix

> Run after any UI or log change. Confirm gameplay behavior is unchanged.

### C1. Market Row Readability

| # | Action | Expected | P/F |
|---|--------|----------|-----|
| C1.1 | Open market | Every buff row shows `[Face]` or `[Passive]` tag. | |
| C1.2 | Inspect face-aware buff row | Shows readable attach rule: `[Any Face]`, `[Odd Face]`, `[Max Face]`, etc. No raw enum names. | |
| C1.3 | Inspect Kibrit Kutusu row | Shows `[RISK]` tag. | |
| C1.4 | Inspect Rehin Bileklik row | Shows `[RISK]` tag. | |
| C1.5 | Inspect D20 legendary buffs | Shows `[D20]` tag. | |
| C1.6 | Inspect any buff row | No text reads "AnyFace", "OddFaceOnly", "MaxFaceOnly", or "ZAR LEVELI". | |
| C1.7 | Inspect any buff row | No "Etki:" prefix visible. Effect is one line only. | |
| C1.8 | Buy a buff | Buy button still works. Gold decrements correctly. | |

**Section result:** _____ / 8 passed

---

### C2. Inventory Selected State Panel

| # | Action | Expected | P/F |
|---|--------|----------|-----|
| C2.1 | No die/buff selected | Status line shows "Bir zar ve buff secin." | |
| C2.2 | Select die only | Status shows "Bir buff secin." | |
| C2.3 | Select passive buff + die | Eylem shows "ZAR'A TAK". Status shows "Gecerli — ZAR'A TAK kullan." | |
| C2.4 | Select face-aware buff, no face | Status shows "Sol panelden bir yuz secin." | |
| C2.5 | Select face-aware buff + incompatible face | Status shows "Gecersiz — Buff [X] gerektirir." | |
| C2.6 | Select face-aware buff + occupied face | Status shows "Gecersiz — Yuz dolu." | |
| C2.7 | Select face-aware buff + valid face | Status shows "Gecerli — YUZE TAK kullan." | |
| C2.8 | Select any die | Die row shows capacity as `[Cap: X/Y]`. | |
| C2.9 | Not in market phase | Status shows "Market fazinda degil." | |

**Section result:** _____ / 9 passed

---

### C3. Equip Button Labels

| # | Action | Expected | P/F |
|---|--------|----------|-----|
| C3.1 | View inventory panel buttons | Buttons read `[ ZAR'A TAK ]`, `[ YUZE TAK ]`, `[ YUZDEN KALDIR ]`. | |
| C3.2 | Passive buff equip | `[ ZAR'A TAK ]` enabled for passive + die selected. Equips correctly. | |
| C3.3 | Face-aware buff equip | `[ YUZE TAK ]` enabled for face-aware + die + face selected. Equips correctly. | |
| C3.4 | Remove from face | `[ YUZDEN KALDIR ]` enabled when face has buff. Removes correctly. | |

**Section result:** _____ / 4 passed

---

### C4. Face Grid Compatible-Face Highlight

| # | Action | Expected | P/F |
|---|--------|----------|-----|
| C4.1 | Select Cay Bardagi Kirigi (OddFaceOnly) | Odd faces get teal tint. Even faces get darker tint. | |
| C4.2 | Select Iskambil As (MaxFaceOnly) | Max face gets teal tint. All others darker. | |
| C4.3 | Select Kibrit Kutusu (AnyFace) | All unlocked faces get teal tint. | |
| C4.4 | Select Telve Buyusu (AnyFace) | All unlocked faces get teal tint. | |
| C4.5 | Select a passive buff | No compatibility tinting. All faces neutral color. | |
| C4.6 | No buff selected | No compatibility tinting. | |
| C4.7 | Face grid label | Button shows `[3]`, text shows `Odd Mid` then state. No duplicate `[3]` in text. | |
| C4.8 | Face selection | Clicking a face still selects it correctly. Equip flow unchanged. | |

**Section result:** _____ / 8 passed

---

### C5. Roll Log Noise

| # | Action | Expected | P/F |
|---|--------|----------|-----|
| C5.1 | Roll die with 1 face-aware buff (face miss) | Log shows NO "+0" step for the buff miss. | |
| C5.2 | Roll die with 3 face-aware buffs, 2 miss | Log shows at most 4 lines for this roll (face line, separator, triggered buff, final damage). | |
| C5.3 | Roll die with face-aware buff that triggers | Triggered buff step still appears in log. | |
| C5.4 | Roll die with passive buff | Passive buff step still appears in log (passive buffs always apply). | |
| C5.5 | Final damage line | "Final hasar: N" line still appears after each roll. | |
| C5.6 | Turn 2 start | Log shows `=== TUR 2 ===` separator before market phase. | |
| C5.7 | Turn 3 start | Log shows `=== TUR 3 ===` separator. | |

**Section result:** _____ / 7 passed

---

### C6. Gameplay Regression (run after C1–C5)

| # | Action | Expected | P/F |
|---|--------|----------|-----|
| C6.1 | Buy buff -> equip passive -> roll | Buff bonus applies correctly. Damage math unchanged. | |
| C6.2 | Buy face-aware buff -> attach to face -> roll correct face | Buff triggers. Correct bonus applied. | |
| C6.3 | Roll wrong face for face-aware buff | Buff does NOT trigger. No bonus. No economy penalty. | |
| C6.4 | Kibrit Kutusu face-attached, turn fails | -5 gold penalty only fires if buff triggered. | |
| C6.5 | All 4 market actions | Buy, Reroll, Level Up all still work. Phase gating unchanged. | |
| C6.6 | End turn | Turn passes/fails correctly vs target. Gold/health update correctly. | |

**Section result:** _____ / 6 passed
  (e.g. Assets/Scripts/Buffs/BuffEffect_TelveBuyusu.cs)

Do NOT touch:
  (List files that must not be modified while fixing this bug,
   e.g. "DamageResolver.cs — do not change pipeline step order")

Confirmed reproducible:  Yes / No / Intermittent
Severity:              Blocker / Major / Minor / Cosmetic
Status:                Open / In Progress / Fixed / Closed
═══════════════════════════════════════════
```

---

## APPENDIX: TEST RUN LOG

> Record each test session here for tracking over time.

| Date | Tester | Sections Tested | Failures Found | Status |
|------|--------|-----------------|----------------|--------|
| | | | | |
| | | | | |
| | | | | |

---

## v0.3.1 — Face System Test Matrix

> Run after implementing v0.3.1. All rows must pass before tagging.

### Face Data

| # | Test | Expected | P/F |
|---|------|----------|-----|
| F1 | New D6 die created | Has exactly 6 face slots. faceValue 1-6. | |
| F2 | New D8 die created | Has exactly 8 face slots. faceValue 1-8. | |
| F3 | New D12 die created | Has exactly 12 face slots. faceValue 1-12. | |
| F4 | New D20 die created | Has exactly 20 face slots. faceValue 1-20. | |
| F5 | D6 face 1 tags | Has Min, Odd, Low. | |
| F6 | D6 face 6 tags | Has Max, Even, High. | |
| F7 | D6 face 3 tags | Has Odd, Mid. | |
| F8 | D20 face 7 tags | Has Odd, Low. | |
| F9 | D20 face 14 tags | Has Even, High. | |
| F10 | D20 face 20 tags | Has Max, Even, High. | |

### UI: Face Grid

| # | Test | Expected | P/F |
|---|------|----------|-----|
| U1 | Select a die in Market Phase | Face grid appears below dice rows in left panel. | |
| U2 | Face grid shows correct count | D6 shows 6 face rows. D20 shows 20 face rows. | |
| U3 | Face row content | Shows face value, tags, and BOSH or buff name. | |
| U4 | Select a face | Clicking [F] row highlights it. Selected face shows in inventory panel. | |
| U5 | Deselect die | Selecting a different die resets selected face. | |
| U6 | Inventory panel selection line | Shows Zar / Yuz / Buff correctly. | |

### Equip: Face-Aware Buffs

| # | Test | Expected | P/F |
|---|------|----------|-----|
| E1 | Buy Telve Buyusu, select die, select any face, click FACE EQUIP | Buff appears on face row. Face shows buff name. | |
| E2 | Buy Cay Bardagi Kirigi, try to equip to Even face | Blocked. Log says "requires an Odd face." | |
| E3 | Buy Cay Bardagi Kirigi, equip to Odd face | Succeeds. Face shows buff. | |
| E4 | Buy Iskambil As, try to equip to non-Max face | Blocked. Log says "requires the Max face." | |
| E5 | Buy Iskambil As, equip to Max face | Succeeds. | |
| E6 | Try to equip a second buff to already-occupied face | Blocked. Log says "already occupied." | |
| E7 | Try to equip face-aware buff via die-level equip button | Blocked. Log says "must be attached to a face." | |
| E8 | Try to equip passive buff via face equip button | Blocked. Log says "is passive." | |
| E9 | Equip two face-aware buffs to different faces of same die | Both succeed. Capacity updates correctly. | |
| E10 | Remove from selected face | Buff returns to inventory. Face shows BOSH. | |

### Roll: Face Trigger

| # | Test | Expected | P/F |
|---|------|----------|-----|
| R1 | Telve Buyusu on face 3, roll and get 3 | Log shows "Face buff: Telve Buyusu". +2 applied. | |
| R2 | Telve Buyusu on face 3, roll and get 5 | Log shows "Face empty." or "Face [3] not rolled". No +2. | |
| R3 | Cay Bardagi Kirigi on face 1, roll 1 | +3 applied. | |
| R4 | Cay Bardagi Kirigi on face 1, roll a different value | No +3. | |
| R5 | Iskambil As on Max face, roll max | +5 applied. | |
| R6 | Iskambil As on Max face, roll non-max | No +5. | |
| R7 | Kibrit Kutusu on face 4, roll 4 | +6 applied. kibritKutusuUsedThisTurn set. | |
| R8 | Kibrit Kutusu on face 4, roll non-4, fail turn | No gold penalty (buff did not fire). | |
| R9 | Kibrit Kutusu on face 4, roll 4, fail turn | -5 gold penalty applied at turn end. | |
| R10 | Ayna Kirigi on Even face, roll that face | Next die +5 pending. | |
| R11 | Ayna Kirigi on Odd face, roll that face | Next die -1 pending. | |
| R12 | Ayna Kirigi on Even face, roll different face | No modifier generated. | |
| R13 | Peygamber Devesi on Max face, roll max | Echo chain triggers. | |
| R14 | Peygamber Devesi on Max face, roll non-max | No echo. | |
| R15 | Roll log entry | "ZAR rolled face [N]. Face buff: X." or "Face empty." visible in log. | |

### Passive Buff Regression

| # | Test | Expected | P/F |
|---|------|----------|-----|
| P1 | Buy Bozuk Para, equip to die (die-level) | Uses old passive equip button. Succeeds. | |
| P2 | Bozuk Para equipped die-level, roll it | +1 AP refunded once per turn. | |
| P3 | Kira Makbuzu, TenekeTabla equipped die-level | Still work as before. | |
| P4 | Domino Sonu, Rehin Bileklik equipped | Still work as before. | |
| P5 | DumanHalkasi, KehribarTespih equipped | Still work as before. | |
| P6 | TavlaPionu neighbor modifier | Still generates pending modifiers. | |

### General Regression

| # | Test | Expected | P/F |
|---|------|----------|-----|
| G1 | Press Play | 0 compile errors, 0 runtime errors. | |
| G2 | Full basic loop | Market -> equip -> roll -> end turn works. | |
| G3 | Market still works | Buy, reroll, level up function. | |
| G4 | Uncommon rarity | Shows in market, equips correctly. | |
| G5 | Gold/AP/health | Not changed by face system. | |

---

---

## v0.3.3 — Visual Placeholder & Asset Pipeline Test Matrix

> Run after implementing v0.3.3. Verify icons appear and nothing regresses.
> Icons are supplemental; text readability must be preserved.

### V1. Market Icon Display

| # | Action | Expected | P/F |
|---|--------|----------|-----|
| V1.1 | Open game in MarketPhase | Every buff row in market shows a small colored square icon at the left. | |
| V1.2 | Inspect Common buff icon | Icon is gray/dark (Common color). | |
| V1.3 | Inspect Uncommon buff icon | Icon is green-ish. | |
| V1.4 | Inspect Rare buff icon | Icon is blue-ish. | |
| V1.5 | Inspect Legendary buff icon | Icon is gold/amber. | |
| V1.6 | Inspect Kibrit Kutusu icon | Icon has red-orange shift (risk modifier). | |
| V1.7 | Inspect face-aware buff icon | Icon has slight teal/blue shift vs passive of same rarity. | |
| V1.8 | Text still visible | Buff name, rarity, price, cap, effect text all present to the right of icon. | |
| V1.9 | Buy button unchanged | [AL Xg] button still works. Gold decrements correctly. | |

**Section result:** _____ / 9 passed

---

### V2. Inventory Icon Display

| # | Action | Expected | P/F |
|---|--------|----------|-----|
| V2.1 | Buy buff, check inventory | Buff row shows icon between [SEC] button and text label. | |
| V2.2 | Icon color matches rarity | Same color scheme as market icons. | |
| V2.3 | Select buff | Row highlights. Selection state unchanged. Equip flow unchanged. | |
| V2.4 | Text still visible | Rarity, name, cap, attach tag, effect line all present. | |
| V2.5 | Equip passive buff | [ ZAR'A TAK ] equips correctly. | |
| V2.6 | Equip to face | [ YUZE TAK ] equips correctly. | |

**Section result:** _____ / 6 passed

---

### V3. Dice Row Icon Display

| # | Action | Expected | P/F |
|---|--------|----------|-----|
| V3.1 | Check dice panel | Each dice row shows a small colored square icon between [SEC] button and info text. | |
| V3.2 | D6 icon color | Slate blue. | |
| V3.3 | D8 icon color (if owned) | Teal/dark green. | |
| V3.4 | D12 icon color (if owned) | Purple. | |
| V3.5 | D20 icon color (if owned) | Gold/amber. | |
| V3.6 | Dice info text still visible | AP, Cap, equipped buff names all present. | |
| V3.7 | Roll button unchanged | [ROLL XAP] still fires roll. AP decrements. | |
| V3.8 | Die selection unchanged | [SEC] still highlights row. Face grid appears below. | |

**Section result:** _____ / 8 passed

---

### V4. Face Grid Icon Display

| # | Action | Expected | P/F |
|---|--------|----------|-----|
| V4.1 | Select die, view face grid | Face grid appears. Empty faces have no icon (or icon absent). | |
| V4.2 | Equip a face-aware buff to a face | That face row now shows a small colored icon next to the buff name. | |
| V4.3 | Icon color for face buff | Matches buff's rarity+faceAware color. | |
| V4.4 | Face row still readable | Face value button, tags, buff name text all still present. | |
| V4.5 | Face selection unchanged | Clicking face still selects it. Equip flow unchanged. | |
| V4.6 | Compatible-face highlight | Teal/dark tint still works when face-aware buff selected. | |
| V4.7 | D20 face grid usable | All 20 face rows readable with icons on occupied faces. | |

**Section result:** _____ / 7 passed

---

### V5. Fallback & Stability

| # | Action | Expected | P/F |
|---|--------|----------|-----|
| V5.1 | No red errors on Play | Console shows 0 red errors. | |
| V5.2 | No runtime NullReferenceException | Play through market → equip → roll → end turn. No exceptions. | |
| V5.3 | Icon generation not laggy | First UI refresh takes < 1s. Subsequent refreshes are fast. | |
| V5.4 | Refresh/reroll market | Reroll market several times. Icons appear consistently. No errors. | |
| V5.5 | New Run | Press NEW RUN. UI refreshes. Icons still appear correctly. | |
| V5.6 | Gameplay math unchanged | Roll results, damage totals, gold rewards identical to pre-v0.3.3. | |
| V5.7 | asset_manifest.md exists | File present at Assets/Docs/asset_manifest.md. | |

**Section result:** _____ / 7 passed

---

---

## v0.4.1 — Global Passive System Test Matrix

### GP1 — Startup & Panel Presence

| # | Action | Expected | P/F |
|---|--------|----------|-----|
| GP1.1 | Press Play | No red errors. GP Panel visible between Market and Inventory panels. | |
| GP1.2 | GP Panel visible | Shows "■ KÜRESEL PASİF" title. Shows "SAHİP OLUNAN — 0/3". Shows 3 empty slot rows. | |
| GP1.3 | GP Panel offers at turn 1 | Two offer rows visible. Each shows rarity, name, price, description, and [AL Xg] button. | |

**Section result:** _____ / 3 passed

---

### GP2 — Buy & Slot Tracking

| # | Action | Expected | P/F |
|---|--------|----------|-----|
| GP2.1 | Buy first GP offer (enough gold) | Gold deducted. Owned section shows passive. Log: "[name] satın alındı!" | |
| GP2.2 | Buy same GP again | Error message. Not added twice. Gold unchanged. | |
| GP2.3 | Fill all 3 slots | 3/3 displayed. 4th buy attempt → error "slotlar dolu". | |
| GP2.4 | New offers on next turn | GP market offers regenerated each turn. Already-owned GPs not re-offered. | |

**Section result:** _____ / 4 passed

---

### GP3 — Sell

| # | Action | Expected | P/F |
|---|--------|----------|-----|
| GP3.1 | Sell owned GP during MarketPhase | Slot cleared. Gold += sellValue (purchasePrice / 2). Log: "satıldı (+Xg)". | |
| GP3.2 | Sell during RollPhase | Error logged. Sell blocked. | |

**Section result:** _____ / 2 passed

---

### GP4 — Passive Effects

| # | Action | Expected | P/F |
|---|--------|----------|-----|
| GP4.1 | SingleDieStarter: roll exactly 1 die, end turn | Log: "Tek Zar Başlangıcı: +6 hasar". Damage total +6. | |
| GP4.2 | SingleDieStarter: roll 2+ dice | No +6 bonus at turn end. | |
| GP4.3 | ThirdRollBonus: roll 3 dice | Log: "Üçüncü Atış Bonusu: +5 hasar" after 3rd roll. Only fires once per turn. | |
| GP4.4 | LowFaceBoost: roll 1 or 2 | Log: "Düşük Yüz Güçlendirmesi: +3 hasar". Fires every low roll. | |
| GP4.5 | RerollCoupon: reroll market | First reroll costs 0 gold. Second reroll costs normal price. | |
| GP4.6 | OddPreference: roll odd number | Log: "+5 hasar". Only once per turn (first odd roll). | |
| GP4.7 | EvenRefund: roll even number | Log: "+1 AP iade". Only once per turn (first even roll). | |
| GP4.8 | InventoryInvestor: have 4 unequipped buffs | Turn start: +2 gold. Have 10 buffs → +5 gold (capped). | |
| GP4.9 | FaceCollector: trigger 3+ different face buffs | Turn end: Log "+15 hasar". Damage total +15. | |
| GP4.10 | FaceCollector: trigger only 2 face buffs | No bonus. | |

**Section result:** _____ / 10 passed

---

### GP5 — Regression

| # | Action | Expected | P/F |
|---|--------|----------|-----|
| GP5.1 | No GP owned: all gameplay unchanged | Damage, gold, AP identical to pre-v0.4.1. | |
| GP5.2 | Rehin Bileklik still works | Reroll cost still -1 (min 1) when Rehin equipped (separate from Coupon). | |
| GP5.3 | Buff effects unaffected | Face equip, dice shop, boss system, turn cycle all work normally. | |
| GP5.4 | New Run resets GP slots | After NEW RUN: 0/3 owned, new offers generated for turn 1. | |

**Section result:** _____ / 4 passed

---

---

## v0.4.1.1 — Market Reroll Nerf Test Matrix

### RR1 — Reroll Cost Scaling

| # | Action | Expected | P/F |
|---|--------|----------|-----|
| RR1.1 | Market Level 1, reroll 3 times (no discounts) | Costs: 1 → 3 → 5 | |
| RR1.2 | Market Level 3, reroll 3 times (no discounts) | Costs: 3 → 5 → 7 | |
| RR1.3 | Market Level 1, reroll once | Cost = 1. After rerolling, next cost shown = 3. | |

**Section result:** _____ / 3 passed

---

### RR2 — Discount Interaction (No Stack)

| # | Action | Expected | P/F |
|---|--------|----------|-----|
| RR2.1 | Reroll Coupon only, Level 1, first reroll | Cost = Max(1, 1 - 1) = 1. | |
| RR2.2 | Rehin Bileklik only, Level 1, first reroll | Cost = Max(1, 1 - 1) = 1. | |
| RR2.3 | Rehin + Coupon, Level 1, first reroll | Cost = 1 (single -1 discount, not -2). | |
| RR2.4 | Rehin + Coupon, Level 1, second reroll | Cost = Max(1, 3 - 1) = 2 (only Rehin applies; Coupon is first-reroll only). | |
| RR2.5 | Rehin only, second reroll, Level 1 | Cost = Max(1, 3 - 1) = 2. | |
| RR2.6 | Coupon only, second reroll | Cost = 3 (Coupon does not apply to 2nd reroll). | |

**Section result:** _____ / 6 passed

---

### RR3 — Reset and Regression

| # | Action | Expected | P/F |
|---|--------|----------|-----|
| RR3.1 | New turn resets reroll counter | After End Turn, first reroll next turn shows base cost again. | |
| RR3.2 | Other GP passives unaffected | SingleDieStarter, FaceCollector, OddPreference etc. behave as before. | |
| RR3.3 | Non-reroll economy unchanged | Gold curve, dice prices, buff buy prices all unchanged. | |

**Section result:** _____ / 3 passed

---

## v0.4.1.2 — Detail Card / Inspector UI Tests

### DC1 — Detail Panel Layout

| # | Action | Expected | P/F |
|---|--------|----------|-----|
| DC1.1 | Start game, enter Play mode | Right panel has 3 visible sections: Controls (top ~35%), Detail (middle ~30%), Log (bottom ~35%). | |
| DC1.2 | Check detail panel at startup | Detail panel shows placeholder "(Bir öğe seçin veya [?] ile inceleyin)" in gray. | |
| DC1.3 | Check controls section | All 5 buttons visible (Enter Roll Phase, End Turn, Pass Turn, New Run, Start Boss). | |
| DC1.4 | Check log section | Log section is smaller but still scrollable with previous log lines. | |

**Section result:** _____ / 4 passed

---

### DC2 — Market Buff Inspection

| # | Action | Expected | P/F |
|---|--------|----------|-----|
| DC2.1 | View market rows | Each row shows 2 lines (rarity+name+tags on line 1, price+cap on line 2). No shortEffect line in rows. | |
| DC2.2 | Check [?] button on market rows | Each non-sold buff row has a dark-blue [?] button. | |
| DC2.3 | Click [?] on any market buff | Detail panel shows: name, rarity, Tür, Tetik, Bağlantı, Cap, Fiyat, full Turkish description. | |
| DC2.4 | Click [?] on a different market buff | Detail panel updates to the new buff's info. | |
| DC2.5 | Click [?] on a Rare buff | Detail panel text uses Rare color (light blue). | |

**Section result:** _____ / 5 passed

---

### DC3 — Inventory Buff Inspection

| # | Action | Expected | P/F |
|---|--------|----------|-----|
| DC3.1 | Buy a buff, view inventory rows | Inventory rows show 1 line (rarity+name+cap+attach tag). Row height is compact (~60px). | |
| DC3.2 | Click [SEC] on an inventory buff | Detail panel shows that buff's full info (name, type, trigger, attach, cap, price, description). | |
| DC3.3 | Click [SEC] on a different buff | Detail panel updates to the newly selected buff. | |
| DC3.4 | Click [SEC] on a face-aware buff | Detail panel shows correct Bağlantı (e.g. "Odd Face", "Max Face") and Tür = "Face / Damage". | |

**Section result:** _____ / 4 passed

---

### DC4 — Die and Face Inspection

| # | Action | Expected | P/F |
|---|--------|----------|-----|
| DC4.1 | Click a die (no buff or GP inspected) | Detail panel shows die info: name, type, sides, min, capacity, price, and face slot list. | |
| DC4.2 | Verify face list in die detail | Each face line: [value] tags (Low/Mid/High/Odd/Even/Max) and state (boş / DOLU / KİLİTLİ). | |
| DC4.3 | Click a face slot | Detail panel shows face: value, tags, durum. | |
| DC4.4 | Click face with attached buff | Detail panel face view shows buff name, type label, and short effect. | |

**Section result:** _____ / 4 passed

---

### DC5 — Global Passive Inspection

| # | Action | Expected | P/F |
|---|--------|----------|-----|
| DC5.1 | View GP offer rows | Offer rows show 2 lines (rarity+name on line 1, price on line 2). No description in row. | |
| DC5.2 | Click [?] on a GP offer | Detail panel shows: name, rarity, Fiyat, full description. No sell value for offers. | |
| DC5.3 | Buy a GP; click [?] on owned GP slot | Detail panel shows: name, rarity, Fiyat, Satış value, full description. | |
| DC5.4 | Click [?] on market buff then click GP [?] | Detail panel switches cleanly to GP info; market buff inspect state is cleared. | |

**Section result:** _____ / 4 passed

---

### DC6 — Priority and State Clearing

| # | Action | Expected | P/F |
|---|--------|----------|-----|
| DC6.1 | Click [?] on market buff, then click [SEC] on inventory buff | Detail shows market buff (inspectedMarketBuff priority 1 beats selectedBuff priority 2). | |
| DC6.2 | Click [?] on a GP offer while market buff is inspected | Detail switches to GP; market buff inspect is cleared (only one inspect active at a time). | |
| DC6.3 | Click New Run | Inspect state clears; detail panel resets to placeholder text. | |
| DC6.4 | Full gameplay run with detail panel open | Roll, end turn, boss — all function as before; no regressions. | |

**Section result:** _____ / 4 passed

---

## v0.4.1.3 — Playtest UI Drawer Layout Tests

### DW1 — Main Screen Defaults

| # | Action | Expected | P/F |
|---|--------|----------|-----|
| DW1.1 | Start game, enter Play mode | Main screen shows: TopBar, Dice panel (left), Controls+Detail+MiniLog (right), BottomNav (bottom). | |
| DW1.2 | Market not visible | No Market panel visible by default. | |
| DW1.3 | Inventory not visible | No Inventory panel visible by default. | |
| DW1.4 | Global Passive not visible | No Global Passive panel visible by default. | |
| DW1.5 | Dice Shop not visible | No Dice Shop panel visible by default. | |
| DW1.6 | BottomNav visible | 5 buttons visible at bottom: MARKET, ENVANTER, GLOBAL, ZAR MARKETİ, LOG. | |
| DW1.7 | Mini log visible | Right column shows compact log (up to 4 lines). | |

**Section result:** _____ / 7 passed

---

### DW2 — Drawer Open/Close

| # | Action | Expected | P/F |
|---|--------|----------|-----|
| DW2.1 | Click MARKET button | Market drawer opens. Header shows "■ MARKET". | |
| DW2.2 | Click ENVANTER button | Inventory drawer opens. Market drawer closes. | |
| DW2.3 | Click GLOBAL button | Global Passive drawer opens. | |
| DW2.4 | Click ZAR MARKETİ button | Dice Shop drawer opens. | |
| DW2.5 | Click LOG button | Full log drawer opens, scrollable. | |
| DW2.6 | Click [X] button | Drawer closes. Main screen visible again. | |
| DW2.7 | Click same nav button while drawer open | Drawer closes (toggle). | |
| DW2.8 | Only one drawer open at a time | Opening new drawer auto-closes previous. | |
| DW2.9 | Click New Run | Drawer closes; main screen resets. | |

**Section result:** _____ / 9 passed

---

### DW3 — Actions from Drawers

| # | Action | Expected | P/F |
|---|--------|----------|-----|
| DW3.1 | Open Market drawer, buy a buff | Buff purchased, gold updated, market refreshes. | |
| DW3.2 | Reroll market from drawer | Reroll cost deducted, slots refresh. | |
| DW3.3 | Open Inventory drawer, click [SEC] on buff | Buff selected; Detail panel (main screen right col) updates. | |
| DW3.4 | Inventory drawer: equip buff to die | Buff equipped; die capacity updated. | |
| DW3.5 | Inventory drawer: equip buff to face | Face slot updated. | |
| DW3.6 | Inventory drawer: remove from face | Face slot cleared. | |
| DW3.7 | Open Global drawer, buy a GP | GP purchased; owned slots updated. | |
| DW3.8 | Global drawer: sell owned GP | GP removed; gold refunded. | |
| DW3.9 | Open Dice Shop drawer, buy a die | New die appears in dice list on main screen. | |
| DW3.10 | Roll dice from main screen while drawer open | Roll resolves; mini log updates; detail card stays. | |

**Section result:** _____ / 10 passed

---

### DW4 — Log Behavior

| # | Action | Expected | P/F |
|---|--------|----------|-----|
| DW4.1 | Events fire (buy, roll, end turn) | Mini log shows last 4 lines. | |
| DW4.2 | Open LOG drawer | Full log shows more history (up to 200 lines, scrollable). | |
| DW4.3 | Continue playing with LOG drawer open | New messages appear in both mini log and full log. | |
| DW4.4 | DicePanel full height | No dead 300px space at bottom of dice list after DiceShop removal from left panel. | |

**Section result:** _____ / 4 passed

---

### DW5 — Regression

| # | Action | Expected | P/F |
|---|--------|----------|-----|
| DW5.1 | Full turn: market → buy buff → equip → roll → end turn | All phases work. No compile or runtime errors. | |
| DW5.2 | Global Passive hooks fire | ThirdRollBonus, LowFaceBoost, etc. still apply during rolls. | |
| DW5.3 | Face-aware buffs trigger | Face-attached buffs fire only on correct face rolls. | |
| DW5.4 | Reroll cost formula correct | Reroll scaling (base + rerollCount×2) unchanged. | |
| DW5.5 | Detail card always visible | Inspect buttons inside any drawer update the always-visible detail card. | |

**Section result:** _____ / 5 passed

---

---

## v0.4.3 — Run Pacing, Survival & Recurring Boss Cycle Test Matrix

### PC1 — AP Values

| # | Action | Expected | P/F |
|---|--------|----------|-----|
| PC1.1 | Start game, check status bar | AP shows 4/8 (StartingAP=4, MaxAP=8). | |
| PC1.2 | Spend 3 AP (3 rolls at 1 AP each) | AP = 1/8. | |
| PC1.3 | End turn, next turn starts | AP refreshes by +4 (APPerTurn=4). E.g. 1 AP + 4 = 5/8. | |
| PC1.4 | AP never exceeds 8 | Roll until AP = 4, end turn. AP becomes 8/8, not 12. | |

**Section result:** _____ / 4 passed

---

### PC2 — Target Score Curve

| # | Action | Expected | P/F |
|---|--------|----------|-----|
| PC2.1 | Turn 1 target | Hedef Skor = 8. | |
| PC2.2 | Turn 2 target | Hedef Skor = 12. | |
| PC2.3 | Turn 7 target | Hedef Skor = 53. | |
| PC2.4 | Turn 9 target | Hedef Skor = 68. | |
| PC2.5 | Turn 17 target | Hedef Skor = 268. | |

**Section result:** _____ / 5 passed

---

### PC3 — Recurring Boss Cycle

| # | Action | Expected | P/F |
|---|--------|----------|-----|
| PC3.1 | Advance to Turn 8 | Log: "⚔️ Boss turu: Tur 8." Boss activated. HP = 80. | |
| PC3.2 | Turn 8 target score | Hedef Skor ≈ 82 (midpoint of T7=53 and T9=68, × 1.35). | |
| PC3.3 | Defeat boss on Turn 8 | Log: "Boss temizlendi!" Gold += 20. If health < 3: +1 health. | |
| PC3.4 | Turns 9–15 | No boss. Normal turns. ShouldActivateOnTurn returns false. | |
| PC3.5 | Advance to Turn 16 | New boss activates. Log: "⚔️ Boss turu: Tur 16." HP = 80. | |
| PC3.6 | Turn 16 target score | Higher than Turn 8 (scaled curve). | |
| PC3.7 | Boss survives Turn 8 (player doesn't defeat it) | Boss stays active on Turn 9. IsBossActive = true. | |

**Section result:** _____ / 7 passed

---

### PC4 — Fail Tolerance

| # | Action | Expected | P/F |
|---|--------|----------|-----|
| PC4.1 | Fail turn score, no boss active | Health -1. Log: "1 can kaybedildi." | |
| PC4.2 | Fail turn score, boss is active | Health -2. Log: "2 can kaybedildi." | |
| PC4.3 | NazarBoncugu: fail turn while boss active | Block fires. Log: "Can kaybı engellendi!". No health loss. | |
| PC4.4 | Health reaches 0 | Run ends. Log includes "Run sona erdi. Tur: N." | |

**Section result:** _____ / 4 passed

---

### PC5 — Endless Mode

| # | Action | Expected | P/F |
|---|--------|----------|-----|
| PC5.1 | Survive to Turn 11 | Run continues. No "Tüm turlar tamamlandı!" message. | |
| PC5.2 | Survive to Turn 17 | Run continues. Market slots expand to 4. | |
| PC5.3 | Run only ends on death | The only run-end condition is health ≤ 0. Winning a run is not possible via turn count. | |

**Section result:** _____ / 3 passed

---

### PC6 — Regression

| # | Action | Expected | P/F |
|---|--------|----------|-----|
| PC6.1 | GP market gate intact | No GP offers on Turn 1 (shows "Turn 2'de açılır."). | |
| PC6.2 | GP balance intact | SingleDieStarter +4, LowFaceBoost +2, OddPreference +4, InventoryInvestor cap +3. | |
| PC6.3 | Reroll scaling intact | Reroll cost = base + rerollCount×2. Rehin+Coupon no-stack. | |
| PC6.4 | Face system intact | Face-aware buffs equip, trigger, and remove correctly. | |
| PC6.5 | Gold curve intact | Turn 1 = +15g, Turn 6+ = +30g. Efficiency bonus = +10g. | |

**Section result:** _____ / 5 passed

---

*End of qa_checklist.md*
