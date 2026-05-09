# Mistik Kiraathane — Buff Expansion Design
Version: v0.2.2 Implementation Complete
Date: 2026-05-09

Revision notes:
- v0.2 created the initial 10-buff expansion design.
- v0.2.1 reviewed all 10 designs and made revisions before implementation.
- v0.2.2 implemented all 10 approved buffs (Zar Sandigi still delayed).
- Uncommon rarity added to BuffRarity enum and market weights.
- All 10 BuffEffect_*.cs scripts written and registered in BuffEffectFactory.
- New economy hooks added to BuffEffect base class and TurnManager.
- DiceManager extended for Teneke Tabla, Bozuk Para, Kibrit Kutusu, Ayna Kirigi.

---

## 1. Purpose

v0.2 and v0.2.1 are **design and documentation milestones only**.

No buff code is added in these milestones.
No gameplay systems are changed.
No market or economy values are altered.

The goal is to expand the buff pool conceptually from 15 to 25 buffs before the face system (v0.3) is implemented. This document defines the 10 new buff designs, proposes Uncommon as a new rarity tier, classifies all buffs by role, and prepares the expanded pool for future face-system integration.

v0.2.1 reviewed all 10 designs before implementation begins and resolved the following:
- Renamed Uzum Salkimi to Bozuk Para for stronger object identity.
- Narrowed Cay Tabagi from "all rolls" to "first roll" at low health.
- Raised Kibrit Kutusu gold penalty from -2 to -5 to make the greed risk meaningful.
- Added stacking rules to Kira Makbuzu to prevent explosive gold generation.
- Clarified Teneke Tabla as AP cost reduction (-1) rather than full free roll.
- Changed Domino Sonu from a multiplier to an additive bonus to prevent runaway damage.
- Marked Zar Sandigi as DELAYED until boss and defensive systems are more robust.
- Added Rehin Bileklik as a safer Rare replacement candidate for the first implementation batch.
- Clarified that Esnafin Defteri counts only unequipped inventory buffs; added no-stack rule.

Why now:
- The current 15-buff pool causes visible market repetition.
- Good or desired buffs appear too frequently in 3-slot markets.
- This makes the economy feel more generous than intended without touching gold/price values again.
- A larger pool naturally dilutes the market without another economy nerf.
- The face system (v0.3) needs a richer buff library to be meaningful.

---

## 2. Current Buff Pool Diagnosis

The existing 15 buffs function correctly as prototype content.

Problems:
- **Pool is too small.** With 15 buffs and 3-4 market slots per turn, the same desirable buffs appear too often. Players regularly see the top-tier options.
- **No rarity granularity.** The jump from Common to Rare is too sharp. There is no middle tier for buffs that are slightly more build-defining than a simple +2 flat bonus but less dramatic than a x1.5 multiplier or a roll-override mechanic.
- **Too mathematical.** Most existing buffs are numerical modifiers or direct multipliers. Only a few (Tavla Pionu, Okeyin Laneti, Peygamber Devesi) have meaningful interaction flavor. The pool lacks object identity.
- **No AP interaction.** Zero existing buffs interact with the AP economy. Players treat AP as a static resource.
- **No gold income buffs.** Zero existing buffs generate extra gold. Economy decisions are limited to "buy or don't buy."
- **All Legendaries are late-game locked (D12/D20 only).** There is no pathway for Legendary interaction until a D12 or D20 is owned. This delays build identity.

Target after expansion:
- 25 total buffs.
- Stronger object identity in every new buff.
- At least 2 AP-interacting buffs.
- At least 2 economy-generating buffs.
- At least 1 more defensive option.
- At least 2 explicitly face-system-ready buffs.

---

## 3. Rarity Structure

### Current rarity tiers

| Tier | Count | Role |
|---|---|---|
| Common | 4 | Entry-level, simple, cheap |
| Rare | 6 | More powerful, D8+ required |
| Legendary | 5 | High-impact, D12/D20 required |

### Proposed new rarity tiers (v0.2 onwards)

| Tier | Role |
|---|---|
| Common | Entry-level. Simple, clear effect. Cheap. |
| Uncommon | Slightly build-defining. Moderate price and capacity. Available from D6. |
| Rare | Strong mechanics. D8 minimum typical. |
| Legendary | Game-warping. D12/D20 typical. |

### Uncommon — rationale

Uncommon sits between Common and Rare and solves two problems:

**Problem 1 — Sharp rarity jump.** Common buffs (+2 flat, +3 if odd) feel disposable. Rare buffs (x1.5 multiplier, roll-override) feel like major upgrades. There is nothing in between that offers a moderate behavioral change without being fully build-defining.

**Problem 2 — Market level relevance.** At Market Level 1 (80% Common, 20% Rare), Rare buffs feel like windfalls. Adding Uncommon creates a smooth gradient. At Level 1, Uncommon buffs appear rarely. At Level 2-3, they become the expected offering.

Uncommon buffs should:
- Cost 20-30 gold (between Common 15-20 and Rare 26-40 ranges).
- Require moderate capacity (6-8 range).
- Be available on D6 by default.
- Offer one clear behavioral or economy effect.
- Not require multiple rolls or conditional chains to be useful.
- Not be strong enough to define a full run strategy alone.

### Recommendation

Uncommon **should** be added as a rarity tier in the v0.2.2 implementation pass. Code changes (adding `Uncommon` to `BuffRarity` enum, updating `MarketRoller` weights, adding `RuntimeDataInitializer` entries) are NOT part of this design milestone. They are listed in Section 10 as future implementation steps.

---

## 4. Buff Role Categories

The following categories define buff design intent. A single buff can belong to more than one category.

### A) Numerical
Direct damage/score modification. Additive or multiplicative. Simple to understand and test. Should form the largest share of Common buffs.
Examples: flat +N bonus, x1.5 multiplier.

### B) Behavior-changing
Changes how the dice system, AP economy, market, or risk structure works. Does not necessarily deal more damage directly but alters decision-making. Should be less common than Numerical; most Rare and Legendary buffs fall here.
Examples: roll twice take higher, copy highest roll, player choice on result.

### C) Hybrid
Has both a numerical effect and a behavioral condition. The condition gates or modifies the number.
Examples: +3 if odd, x2 if 3+ dice rolled.

### D) Economy
Affects gold income, market costs, reroll pricing, or future debt/interest mechanics. Currently underrepresented. Should appear at Uncommon and above.
Examples: +3 gold per turn, refund on buff purchase, income scaling.

### E) AP
Affects AP cost, AP refund, starting AP, or maximum AP. Currently absent. Should appear at Common-Uncommon to make AP feel like a managed resource.
Examples: first roll free, refund 1 AP after roll, spend health for AP.

### F) Defensive
Affects health loss, blocks failure damage, reduces boss impact. Should remain rare to preserve difficulty; cannot be purely passive infinite shields.
Examples: block first health loss, survive on 1 health, bonus at low health.

### G) Face-ready
Designed with a specific future face slot in mind. In the current non-face system the buff works as a simple effect. After v0.3, the effect becomes face-conditional.
Examples: bonus triggers only on Max face, effect only on Even faces.

---

## 5. New Buff Design Rules

**Naming:**
- Buff names must feel like physical objects from a kahvehane, neighborhood, or Turkish everyday life.
- No high-fantasy spell names, wizard terms, or generic RPG vocabulary.
- Tone is 60% dark, 40% comedic. Names can hint at misfortune, neighborhood drama, or absurdity.
- Use ASCII-friendly names without Turkish diacritics where possible.

**Flavor text:**
- One or two short lines. First person or observational.
- Should hint at the mechanical feel without describing it literally.

**Mechanical text:**
- Must be unambiguous.
- Written as the game would display it.
- Should be testable in the current v0.1/v0.2 non-face system.

**Each buff entry includes:**

| Field | Description |
|---|---|
| Name | ASCII-friendly display name |
| Rarity | Common / Uncommon / Rare / Legendary |
| Role | From Section 4 categories |
| Flavor | Short thematic line |
| Current effect | How it works in v0.2.2 (no face system) |
| Future face effect | How it will work post-v0.3 |
| Price suggestion | Gold cost |
| Capacity suggestion | Equip capacity cost |
| Why it exists | Design intent |
| Risk | Implementation or balance risk |
| Implementation status | Approved / Approved with notes / DELAYED |
| Milestone | When to implement |

---

## 6. Proposed 10 New Buffs

### 6.1 COMMON (4 new)

---

### Iskambil As
Rarity: Common
Role: Numerical / Face-ready
Flavor: Herkes once bir as gelmesini diler. Bazen gelir.
Current effect: If this die rolls its maximum face value this roll, add +5 to the result.
Future face effect: Attaches to the Max face only. Triggers only when that specific face rolls. Other faces have no effect.
Price: 16
Capacity: 3
Why it exists: Rewards high rolls naturally. Introduces players to face-specific thinking before v0.3 ships. Simple enough to be Common.
Risk: Low. Triggers infrequently; only on max roll. The +5 value may be tuned later but is acceptable at this stage.
Implementation status: APPROVED
Milestone: v0.2.2

---

### Cay Tabagi
Rarity: Common
Role: Defensive / Conditional Numerical
Flavor: Fincan kirildiktan sonra tabak ne ise yarar? Her seyden biraz.
Current effect: If your current health is exactly 1, the FIRST roll from this die each turn gains +4 damage.
Future face effect: Passive die buff. If health is exactly 1 and the attached face rolls, gain +8 damage.
Price: 18
Capacity: 4
Why it exists: Last-stand mechanic. Not "prevent loss" but "punish for being at the edge." Adds emotional stakes to low-health turns.
Risk: Low to moderate. Limited to first roll only, preventing the "free +4 to everything" problem of the original design.
Implementation status: APPROVED (revised from "all rolls" to "first roll")
Milestone: v0.2.2

---

### Bozuk Para
Rarity: Common
Role: AP
Flavor: Cebin dibinde bulunur. Her zaman bir isin cikacagi bilinen sey.
Current effect: After rolling this die, refund 1 AP. This refund can only trigger once per turn across all Bozuk Para copies in inventory (multiple copies do not stack).
Future face effect: Passive die buff. AP refund on any roll from this die, once per turn. Conservative alternative: face-trigger version refunds only when the attached face rolls.
Price: 20
Capacity: 5
Why it exists: First AP economy buff in the pool. Makes AP feel manageable rather than a hard wall. The once-per-turn global cap prevents abuse.
Risk: Moderate. AP refund can allow one extra roll per turn reliably. Once-per-turn cap is the safety valve.
Implementation status: APPROVED (renamed from Uzum Salkimi)
Milestone: v0.2.2

---

### Kibrit Kutusu
Rarity: Common
Role: Hybrid / Greed (has negative side effect)
Flavor: Bir tutsturur, sonra biter. Ama o an her seyden daha parlak.
Current effect: This die's roll gains +6. If the target score is NOT met this turn, lose 5 gold in addition to the normal failure consequence.
Future face effect: Attaches to any face. Bonus triggers only when attached face rolls (once per turn). Failure gold penalty applies at turn end if target missed after the bonus was used.
Price: 14
Capacity: 3
Why it exists: Greed tutorial at Common tier. Strong immediate boost, real but not devastating downside. The -5 gold penalty is large enough to feel meaningful without being immediately run-ending.
Risk: Can punish struggling players hard. Intentional. Players must decide if the risk is worth it at their current economy state.
Implementation status: APPROVED (gold penalty raised from -2 to -5)
Milestone: v0.2.2

---

### 6.2 UNCOMMON (3 new)

---

### Kira Makbuzu
Rarity: Uncommon
Role: Economy
Flavor: Odendi mi? Odendi. Ama bir dahaki sefere ne olur, kim bilir.
Current effect: At the end of each turn (whether target is met or not), gain +3 gold. Additional Kira Makbuzu copies in inventory each add +1 gold per turn. Maximum total from all copies: +6 gold per turn.
Future face effect: Passive die buff. Gold generation is not face-dependent; income triggers on turn end.
Price: 22
Capacity: 6
Why it exists: First reliable per-turn income buff. Economy builds currently have no way to generate extra gold beyond turn rewards. The stacking cap prevents explosive income scaling while still rewarding owning multiple copies.
Risk: Low. +3 gold unconditional per turn is meaningful but not dominant. Cap at +6 total is the safety valve.
Implementation status: APPROVED (stacking rule and +6 cap added)
Milestone: v0.2.2

---

### Teneke Tabla
Rarity: Uncommon
Role: AP / Behavior-changing
Flavor: Agir ama dayanikli. Uzerinde her sey durur.
Current effect: Once per turn, the first roll made by the die holding Teneke Tabla costs 1 less AP. Minimum cost after reduction: 0.
Examples: D6 cost 1 becomes 0. D8 cost 2 becomes 1. D12 cost 3 becomes 2. D20 cost 4 becomes 3.
Future face effect: Passive die buff. First roll of the die holding this buff each turn costs 1 less AP.
Price: 28
Capacity: 8
Why it exists: AP management buff that encourages deliberate roll ordering. Which die rolls first becomes a strategic choice. Unlike Bozuk Para (refund after), Teneke Tabla reduces the cost upfront. Importantly, it does NOT make big dice free — it reduces cost by 1.
Risk: Moderate. Saves 1 AP per turn reliably. With high-cost dice (D12/D20), the reduction is proportionally smaller. This is safer than the original "first roll costs 0" design.
Implementation status: APPROVED (revised from "costs 0" to "costs 1 less")
Milestone: v0.2.2

---

### Ayna Kirigi
Rarity: Uncommon
Role: Behavior-changing / Face-ready / Has negative side effect
Flavor: Kirik bir ayna yedi yil ugursuzluk getirir. Ya yedi yil sonra?
Current effect: When this die rolls an even number: the next die rolled this turn gains +5 bonus. When this die rolls an odd number: the next die rolled this turn receives -1 penalty.
Future face effect: Even-tagged faces carry the +5 forward bonus effect. Odd-tagged faces carry the -1 forward penalty. Roll order determines which die is affected.
Price: 25
Capacity: 7
Why it exists: First buff with distinct positive and negative effects based on even/odd outcome. Encourages strategic roll ordering. Face-ready from the ground up.
Risk: Moderate. Odd penalty is a real downside. Players must manage roll order. This is intentional.
Implementation note: Log messages must be explicit: "Ayna Kirigi: next die +5" and "Ayna Kirigi: next die -1" so players are never surprised.
Implementation status: APPROVED
Milestone: v0.2.2

---

### 6.3 RARE (2 new)

---

### Domino Sonu
Rarity: Rare
Role: Behavior-changing / Scaling
Flavor: Her domino bir sonrakini dusurmek icin varolur.
Current effect: This die gains +3 damage for each die rolled before it this turn. Maximum bonus: +9.
Detail: Rolled first this turn = +0. Rolled second = +3. Rolled third = +6. Rolled fourth or later = +9 (cap).
Future face effect: Passive die buff. Roll-order bonus is preserved. Still rewards being rolled late in the turn.
Price: 36
Capacity: 11
Why it exists: Multi-dice synergy that rewards owning and sequencing a large dice collection. Different from Mangal Kozu (binary x2 if 3+ total): Domino Sonu is additive and rewards deliberate late positioning.
Risk: Still strong in multi-dice builds (up to +9 is significant). Safer than the original x3 multiplier design, which could produce runaway values on high-max dice.
Implementation status: APPROVED (revised from x(roll-count) multiplier to +3 per prior die, max +9)
Milestone: v0.2.2

---

### Zar Sandigi
Rarity: Rare
Role: AP / Greed / Risk-reward
Flavor: Icinde ne oldugu belirsiz. Ama her zaman bir seyin bedeli vardir.
Current effect: Once per turn, you may voluntarily lose 1 health to gain +2 AP for that turn. This choice must be made at the START of the turn before any rolls. Does not stack; one use per turn regardless of copies owned.
Future face effect: Passive die buff. Available at turn start.
Price: 40
Capacity: 12
Why it exists: Core greed mechanic. Trading health for AP maps directly to the gambler player fantasy. Health is the most critical resource; AP is the most useful turn resource.
Risk: Very high. Health loss can compound into run failure. Must not ship until boss failure and defensive buff interactions are thoroughly tested.
Implementation status: **DELAYED** — Do not implement before boss and defensive systems are stable. See Rehin Bileklik below as a safer first-batch Rare alternative.
Milestone: v0.3 or later

---

### Rehin Bileklik
Rarity: Rare
Role: Economy / Greed
Flavor: Kolunda durdukca sana ait degil. Ama masadan kalkana kadar is gorur.
Current effect: Reroll costs 1 less gold while this buff is equipped (minimum reroll cost: 1). If the turn fails, lose 5 extra gold.
Future face effect: Passive die buff. The reroll discount applies whenever this die is in your equipped set. The gold penalty applies at turn end if the turn is failed.
Price: 38
Capacity: 10
Why it exists: Adds market-economy greed identity without touching health, AP, or boss interactions. Makes the reroll economy more efficient, then punishes overuse via a turn-failure gold penalty. Fits the "gambler" player fantasy without the health-risking danger of Zar Sandigi.
Risk: Moderate. Reroll discount could make repeated market rerolling too comfortable. The failure gold penalty offsets this. Must not stack with itself (only one active discount at a time).
Implementation status: RECOMMENDED REPLACEMENT — Implement in place of Zar Sandigi in the first buff implementation batch.
Milestone: v0.2.2

---

### 6.4 LEGENDARY (1 new)

---

### Esnafin Defteri
Rarity: Legendary
Role: Economy / Greed / Scaling
Flavor: Alacaklar, verecekler, bir gun kapanacak defterler. O gune kadar kazan.
Current effect: At the START of each turn, gain +2 gold for each buff currently sitting in your INVENTORY but NOT equipped to a die. Maximum bonus: +14 gold (capped at 7 unequipped buffs counted). Multiple copies of Esnafin Defteri do not multiply the count; only one copy provides income.
Future face effect: Passive die buff. Income scaling remains inventory-based.
Price: 60
Capacity: 20
Why it exists: Economy Legendary that creates a genuine strategic tradeoff: equip buffs for power, or leave them unequipped for income. This makes every equipment decision meaningful. Rewards building a large inventory but punishes equipping everything.
Risk: Becomes very strong if the player has 7 unequipped buffs. The +14 gold/turn cap is the primary safety valve. No-stacking rule prevents doubling via copies.
Implementation status: APPROVED (inventory-only rule and no-stacking rule added)
Milestone: v0.2.2

---

## 7. Updated 25-Buff Pool Table

### Existing 15 Buffs

| Name | Rarity | Role | Current Effect Summary | Face Direction | Price | Cap | Notes |
|---|---|---|---|---|---|---|---|
| Telve Buyusu | Common | Numerical | +2 to die roll | Passive die buff | 15 | 3 | Too simple; could gain face flavor later |
| Cay Bardagi Kirigi | Common | Hybrid | +3 if odd roll, 0 if even | Even/Odd face-trigger | 15 | 3 | Already face-ready by design |
| Tavla Pionu | Common | Behavior / Relation | +1 to neighboring die | Relation-trigger (neighbor) | 18 | 5 | Face-ready: neighbor relation built in |
| Nazar Boncugu | Common | Defensive | Block first health loss (one-time) | Passive die buff | 20 | 4 | Good defensive anchor; no redesign needed |
| Duman Halkasi | Rare | Behavior | Roll twice, take higher | Passive die buff | 26 | 7 | Strong; min D8; no redesign needed |
| Kehribar Tespih | Rare | Numerical | x1.5 multiplier, round up | Passive die buff | 30 | 8 | Pure math; consider face-specific version later |
| Okeyin Laneti | Rare | Hybrid / Relation | +2 to both neighbors, -1 self penalty | Relation-trigger (both neighbors) | 32 | 9 | Face-ready: relation-trigger model |
| Mangal Kozu | Rare | Hybrid / Conditional | x2 if 3+ dice rolled this turn | Passive die buff | 35 | 10 | Good multi-dice synergy |
| Raki Cesareti | Rare | Behavior | Die max +50% | Passive die buff | 38 | 11 | Strong range expansion; no redesign needed |
| Hacivatin Golgesi | Rare | Behavior | Copy highest roll this turn | Relation-trigger (global) | 40 | 12 | Face-ready: relation-trigger model; min D12 |
| Falcinin Kuresi | Legendary | Behavior | See result; accept or reroll once | Passive die buff | 45 | 14 | Utility Legendary; no redesign needed |
| Peygamber Devesi | Legendary | Behavior | On max roll, all dice echo for 0 AP | Face-trigger (Max face) | 50 | 15 | Already naturally face-trigger; no redesign |
| Yildiz Fali | Legendary | Behavior | Fixed base 25, ignores roll | Passive die buff; D20 only | 55 | 18 | D20 only; needs redesign if face system limits this |
| Cift Alti Buyusu | Legendary | Hybrid / TurnEnd | x3 total if 2+ dice share base value | TurnEnd global; D20 only | 60 | 20 | TurnEnd global; D20 only |
| Cinli Nargile | Legendary | Numerical / TurnEnd | x2 total turn damage at turn end | TurnEnd global; D20 only | 65 | 25 | TurnEnd global; D20 only |

### New 10 Buffs (v0.2.1 revised)

| Name | Rarity | Role | Current Effect Summary | Status | Price | Cap | Notes |
|---|---|---|---|---|---|---|---|
| Iskambil As | Common | Numerical / Face-ready | +5 if max roll | Approved | 16 | 3 | Max face design |
| Cay Tabagi | Common | Defensive / Conditional | +4 on FIRST roll if health=1 | Approved (revised) | 18 | 4 | "All rolls" narrowed to "first roll" |
| Bozuk Para | Common | AP | Refund 1 AP after roll (once/turn global) | Approved (renamed) | 20 | 5 | Renamed from Uzum Salkimi |
| Kibrit Kutusu | Common | Hybrid / Greed | +6 to roll; -5 gold if turn failed | Approved (revised) | 14 | 3 | Gold penalty raised from -2 to -5 |
| Kira Makbuzu | Uncommon | Economy | +3 gold/turn; extras +1 each; max +6 total | Approved (revised) | 22 | 6 | Stack cap added |
| Teneke Tabla | Uncommon | AP / Behavior | First roll costs 1 less AP (min 0) | Approved (revised) | 28 | 8 | No longer "free" — AP cost -1 |
| Ayna Kirigi | Uncommon | Behavior / Face-ready | Even: next die +5; Odd: next die -1 | Approved | 25 | 7 | Negative side effect; face-ready |
| Domino Sonu | Rare | Behavior / Scaling | +3 per prior die rolled, max +9 | Approved (revised) | 36 | 11 | Changed from multiplier to additive |
| Zar Sandigi | Rare | AP / Greed | Lose 1 health, gain +2 AP (turn start) | **DELAYED** | 40 | 12 | Too risky before boss system stable |
| Esnafin Defteri | Legendary | Economy / Greed | +2/turn per unequipped buff; max +14; no stack | Approved (revised) | 60 | 20 | Inventory-only; no copy stack |

**Replacement candidate (if Zar Sandigi remains delayed):**

| Name | Rarity | Role | Current Effect Summary | Status | Price | Cap | Notes |
|---|---|---|---|---|---|---|---|
| Rehin Bileklik | Rare | Economy / Greed | Reroll -1 gold; -5 gold if turn failed | Recommended replacement | 38 | 10 | Safer first-batch Rare |

---

## 8. Market and Economy Impact

### Pool size effect

Expanding from 15 to 25 buffs reduces market repetition without touching gold values or prices.

With 15 buffs and 3 market slots:
- Probability of seeing any specific buff on any given turn: roughly 1 in 5 per slot.
- Desirable buffs feel reliably available.

With 25 buffs and 3 market slots:
- Probability drops. Niche or situational buffs dilute slots more often.
- Not every market visit is an auto-buy. Players must decide whether to wait or reroll.
- This adds tension to reroll decisions without touching reroll costs.

Economy values (gold curve, prices, dice costs) from v0.1.3 remain unchanged.

### Future market rarity weights with Uncommon

These weights are proposed only. They require code changes not included in this milestone.

Current system (no Uncommon):

| Level | Common | Rare | Legendary |
|---|---|---|---|
| 1 | 80 | 20 | 0 |
| 2 | 60 | 35 | 5 |
| 3 | 35 | 45 | 20 |
| 4 | 10 | 60 | 30 |

Proposed weights with Uncommon added:

| Level | Common | Uncommon | Rare | Legendary |
|---|---|---|---|---|
| 1 | 70 | 15 | 15 | 0 |
| 2 | 45 | 25 | 25 | 5 |
| 3 | 25 | 30 | 30 | 15 |
| 4 | 10 | 25 | 40 | 25 |

Notes:
- Level 1 keeps Legendary at 0 to preserve early scarcity.
- Uncommon appears early but at a low rate; players should see 1-2 Uncommons in the first 4 turns on average.
- At Level 3-4, Uncommon stays relevant rather than becoming obsolete.
- These weights need playtesting before being finalized.

---

## 9. Face-System Preparation

The three future face trigger types are:

**face-trigger:** The buff activates ONLY when the specific face it is attached to is the rolled result. Example: a buff on face 6 only triggers when the die shows 6.

**relation-trigger:** The buff activates based on the rolled result's relationship to other faces or other dice. Examples: neighbor trigger (activates when an adjacent die rolls), opposite trigger, global-highest copy.

**passive die buff:** Active regardless of which face rolls, as long as the buff is attached to this die. Simplest type; most current buffs are this model.

### New buff face trigger classification

| Name | Trigger Type | Reason |
|---|---|---|
| Iskambil As | face-trigger | Max face only; clean single-face attachment |
| Cay Tabagi | passive die buff | Health-based condition, not face-dependent |
| Bozuk Para | passive die buff | AP refund on any roll from this die |
| Kibrit Kutusu | face-trigger | Becomes single-face attachment; once-per-turn trigger |
| Kira Makbuzu | passive die buff | Income is turn-end, not roll-dependent |
| Teneke Tabla | passive die buff | Applies to first roll decision, not specific face |
| Ayna Kirigi | face-trigger | Even faces apply +5 bonus; Odd faces apply -1 penalty |
| Domino Sonu | passive die buff | Additive bonus based on roll count, not face value |
| Zar Sandigi | passive die buff | Health/AP trade is at turn start — DELAYED |
| Rehin Bileklik | passive die buff | Reroll discount is die-attached, not face-specific |
| Esnafin Defteri | passive die buff | Income scaling is inventory-based |

### Surviving the v0.3 transition

Each approved buff is designed so its current v0.2.2 effect is a simplified version of its v0.3 face-system effect.

- Iskambil As: Currently triggers on max roll automatically. In v0.3, it physically attaches to the Max face slot and only triggers when that face is rolled. Same outcome, different mechanism.
- Ayna Kirigi: Currently checks even/odd after roll. In v0.3, even-tagged faces carry the +5 effect, odd-tagged faces carry the -1 effect. The distinction becomes spatial on the die.
- All passive die buffs: Already designed as die-attached effects. Transition to v0.3 is minimal — they simply become formally attached to the die object rather than floating in inventory.

---

## 10. Implementation Plan (Future — v0.2.2)

The following steps are NOT part of this design milestone. They describe the upcoming v0.2.2 implementation pass.

First batch (implement all of these):
1. Add `Uncommon` to the `BuffRarity` enum in `BuffRarity.cs`.
2. Update `RuntimeDataInitializer.CreateBuffData()` with 9 new entries (10 minus delayed Zar Sandigi, or substitute Rehin Bileklik).
3. Implement 9 new `BuffEffect_*.cs` scripts.
4. Register 9 new effects in `BuffEffectFactory`.
5. Update `MarketRoller` to handle the Uncommon weight tier.
6. Update `MarketLevelData` (or `GameConstants`) to include Uncommon weights per level.
7. Update QA checklist with new buffs for loop verification.
8. Verify Playtest UI correctly displays Uncommon rarity (color, label).
9. Run full basic loop per new buff: buy, equip, roll, end turn, verify effect triggers.
10. Verify `MarketSlot.slotPrice` scales correctly for Uncommon (20-30g) with v0.1.3 price multiplier.

Special implementation notes:
- Bozuk Para: Global once-per-turn cap must be tracked in RunState or TurnState, not per-buff.
- Kira Makbuzu: Gold generation uses TurnEnd event. Cap at +6 total from all copies.
- Teneke Tabla: Reduce die's roll AP cost by 1 at PreRoll stage. Track "first roll of this die this turn."
- Domino Sonu: Additive bonus = (dice rolled before this roll) * 3, max 9. Source from TurnState.rolledDiceCount.
- Ayna Kirigi: Store forward modifier in TurnState.pendingModifiers (same system as Tavla Pionu).
- Esnafin Defteri: Count unequipped inventory buffs at turn start. Not equipped buffs. No stacking across copies.
- Rehin Bileklik: Track active discount and apply at reroll cost calculation in MarketManager. Gold penalty at TurnEnd if !passedTarget.

Delayed:
- Zar Sandigi: Do not implement until boss and defensive systems are stable.

---

## 11. Open Questions

The following decisions are not yet locked.

**Q1. Should Zar Sandigi ever ship?**
It should. The health-for-AP trade is a strong greed mechanic. But it needs boss/defensive interactions (Nazar Boncugu, Cay Tabagi) to be verified stable first. Target milestone: v0.3 or later.

**Q2. Should Rehin Bileklik be the permanent Rare #8, or just a placeholder?**
Rehin Bileklik stands on its own as a reroll-economy greed buff. It is not merely a filler. If Zar Sandigi eventually ships, the pool would have 11 new buffs (26 total). This is acceptable and does not need to be forced to exactly 10+15.

**Q3. Which 2-3 new buffs should be implemented first for testing?**
Suggestion: Bozuk Para (AP), Kira Makbuzu (economy), and Iskambil As (face-ready) are the lowest-risk starting points. All three have simple, testable current effects and no edge cases requiring new state tracking.

**Q4. Should Esnafin Defteri's inventory-only rule be shown clearly in the Playtest UI?**
Yes. The distinction between equipped and unequipped buffs must be visible so players can make informed decisions. This requires a Playtest UI note or tooltip.

**Q5. Should defensive buffs (Cay Tabagi) eventually be face-triggered in v0.3?**
Open. Face-triggered defensive bonuses would add skill expression but could feel punishing if the player cannot control which face rolls. Defer to v0.3 design pass.

**Q6. Is the +14 gold/turn cap on Esnafin Defteri low enough for late-game balance?**
Open. At Turn 6+ with gold rewards of 30/turn, an additional +14 gold per turn is significant (+46% income). May require a lower cap or a per-act reset rule in the act system.
