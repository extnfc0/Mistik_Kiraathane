# Mistik Kiraathane — Buff Expansion Design
Version: v0.2 Design Milestone
Date: 2026-05-09

---

## 1. Purpose

v0.2 is a **design and documentation milestone only**.

No buff code is added in this milestone.
No gameplay systems are changed.
No market or economy values are altered.

The goal is to expand the buff pool conceptually from 15 to 25 buffs before the face system (v0.3) is implemented. This document defines the 10 new buff designs, proposes Uncommon as a new rarity tier, classifies all buffs by role, and prepares the expanded pool for future face-system integration.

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

Target after v0.2 expansion:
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

Uncommon **should** be added as a rarity tier in the v0.2 implementation pass. Code changes (adding `Uncommon` to `BuffRarity` enum, updating `MarketRoller` weights, adding `RuntimeDataInitializer` entries) are NOT part of this design milestone. They are listed in Section 10 as future implementation steps.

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
| Current effect | How it works in v0.1/v0.2 (no face system) |
| Future face effect | How it will work post-v0.3 |
| Price suggestion | Gold cost |
| Capacity suggestion | Equip capacity cost |
| Why it exists | Design intent |
| Risk | Implementation or balance risk |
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
Risk: Low. Triggers infrequently; only on max roll.
Milestone: v0.2.1

---

### Cay Tabagi
Rarity: Common
Role: Defensive / Conditional Numerical
Flavor: Fincan kirildiktan sonra tabak ne ise yarar? Her seyden biraz.
Current effect: If your current health is exactly 1 at the START of a turn, all rolls from this die gain +4 extra damage for that entire turn.
Future face effect: Passive die buff. Active when player health is critical, regardless of which face rolls.
Price: 18
Capacity: 4
Why it exists: Second defensive option alongside Nazar Boncugu but with a different model: not "prevent loss" but "punish for being at the edge." Adds emotional stakes to low-health turns.
Risk: Low. Conditional on a rare state. Does not prevent damage.
Milestone: v0.2.1

---

### Uzum Salkimi
Rarity: Common
Role: AP
Flavor: Tek tek kopulur, ama hepsini birden asmadan dusuremezsin.
Current effect: After rolling this die, refund 1 AP. This refund can only trigger once per turn across all Uzum Salkimi in inventory (multiple copies do not stack).
Future face effect: Passive die buff. AP refund on any roll from this die, once per turn.
Price: 20
Capacity: 5
Why it exists: First AP economy buff in the pool. Makes AP feel manageable rather than a hard wall. The once-per-turn cap prevents abuse.
Risk: Moderate. AP refund could allow one extra roll per turn reliably. Once-per-turn cap is the safety valve.
Milestone: v0.2.1

---

### Kibrit Kutusu
Rarity: Common
Role: Hybrid / Greed (has negative side effect)
Flavor: Bir tutsturur, sonra biter. Ama o an her seyden daha parlak.
Current effect: This die's roll gains +6. However, if the target score is NOT met this turn, lose 2 gold in addition to the normal failure consequence.
Future face effect: Attaches to any face. Bonus triggers only once per turn. Gold penalty applies at turn end if target missed.
Price: 14
Capacity: 3
Why it exists: Introduces greed/risk-reward to Common tier. The big bonus invites over-commitment. The gold penalty teaches economy respect. Cheaper because of the risk.
Risk: Significant. Gold penalty on failure can compound economic problems for struggling players. Intentional.
Milestone: v0.2.1

---

### 6.2 UNCOMMON (3 new)

---

### Kira Makbuzu
Rarity: Uncommon
Role: Economy
Flavor: Odendi mi? Odendi. Ama bir dahaki sefere ne olur, kim bilir.
Current effect: At the end of each turn (whether target is met or not), gain +3 gold.
Future face effect: Passive die buff. Gold generation is not face-dependent; income triggers on turn end.
Price: 22
Capacity: 6
Why it exists: First reliable per-turn income buff. Economy builds currently have no way to generate extra gold beyond turn rewards. This introduces that without being explosive.
Risk: Low. +3 gold per turn is meaningful but not dominant. Effect is unconditional, which is its primary value.
Milestone: v0.2.1

---

### Teneke Tabla
Rarity: Uncommon
Role: AP / Behavior-changing
Flavor: Agir ama dayanikli. Uzerinde her sey durur.
Current effect: Once per turn, the first die you roll costs 0 AP instead of 1. The saved AP is returned immediately.
Future face effect: Passive die buff on the equipped die. The first roll of the die that holds this buff each turn is free.
Price: 28
Capacity: 8
Why it exists: Second AP economy buff (alongside Uzum Salkimi) but with a different model. Uzum Salkimi refunds after rolling. Teneke Tabla prevents the cost before. Encourages deliberate roll ordering: which die rolls first becomes a strategic choice.
Risk: Moderate. One free roll per turn effectively extends AP by 1 each turn. With multiple dice, this adds up.
Milestone: v0.2.1

---

### Ayna Kirigi
Rarity: Uncommon
Role: Behavior-changing / Face-ready / Has negative side effect
Flavor: Kirik bir ayna yedi yil ugursuzluk getirir. Ya yedi yil sonra?
Current effect: When this die rolls an even number: the next die rolled this turn gains +5 bonus. When this die rolls an odd number: the next die rolled this turn receives -1 penalty.
Future face effect: Attaches to Even faces with +5 forward bonus effect. Attaches to Odd faces with -1 forward penalty effect. Roll order determines which future die is affected.
Price: 25
Capacity: 7
Why it exists: First buff with distinct positive and negative effects based on even/odd outcome. Encourages strategic roll ordering: put Ayna Kirigi on a die you roll early, try to land even. Face-ready from the ground up.
Risk: Moderate. Odd penalty is a real downside. Players must manage roll order. This is intentional.
Milestone: v0.2.1

---

### 6.3 RARE (2 new)

---

### Domino Sonu
Rarity: Rare
Role: Behavior-changing / Scaling
Flavor: Her domino bir sonrakini dusurmek icin varolur.
Current effect: Multiply this die's roll result by the number of dice rolled SO FAR in the current roll action (including this die). Minimum multiplier: x1. Maximum multiplier: x3.
Future face effect: Passive die buff. Multiplier still based on roll order position this turn.
Price: 36
Capacity: 11
Why it exists: Rewards owning and rolling many dice. Scaling multiplier differentiates it from Mangal Kozu (which is binary: x2 if 3+ total). Domino Sonu rewards being the LAST die rolled in a large collection.
Risk: High with 3+ dice. Can produce large values if a high-max die is rolled last. Capped at x3 intentionally.
Milestone: v0.2.1

---

### Zar Sandigi
Rarity: Rare
Role: AP / Greed / Risk-reward
Flavor: Icinde ne oldugu belirsiz. Ama her zaman bir seyin bedeli vardir.
Current effect: Once per turn, you may voluntarily lose 1 health to gain +2 AP for that turn. This choice must be made at the START of the turn before any rolls.
Future face effect: Passive die buff. The choice is triggered by equipping the die, available at turn start.
Price: 40
Capacity: 12
Why it exists: Core greed mechanic. Trading health for AP is a risk-reward decision that maps directly to the "gambler, not wizard" player fantasy. Health is the most critical resource; AP is the most useful turn resource. This buff asks players to gamble one for the other.
Risk: Very high. Health loss can be run-ending. This is the intended cost. Must not stack (one use per turn regardless of copies owned).
Milestone: v0.2.1

---

### 6.4 LEGENDARY (1 new)

---

### Esnafin Defteri
Rarity: Legendary
Role: Economy / Greed / Scaling
Flavor: Alacaklar, verecekler, bir gun kapanacak defterler. O gune kadar kazan.
Current effect: At the START of each turn, gain +2 gold for each buff currently in your inventory (including this one). Maximum bonus: +14 gold (capped at 7 buffs counted).
Future face effect: Passive die buff. Income scaling is inventory-based, not face-dependent. Can be placed on any die.
Price: 60
Capacity: 20
Why it exists: Economy Legendary for a long-run snowball build. Rewards investing heavily in buffs across the run. The earlier you buy it, the more value it generates. Creates a legitimate economy build identity.
Risk: Becomes very strong in long runs with 7+ buffs. The +14 gold/turn cap is the primary safety valve. Must not stack (multiple copies do not multiply the count).
Milestone: v0.2.1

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

### New 10 Buffs

| Name | Rarity | Role | Current Effect Summary | Face Direction | Price | Cap | Notes |
|---|---|---|---|---|---|---|---|
| Iskambil As | Common | Numerical / Face-ready | +5 if max roll | Face-trigger (Max face) | 16 | 3 | Natural Max face design |
| Cay Tabagi | Common | Defensive / Conditional | +4 damage all rolls if health=1 | Passive die buff | 18 | 4 | Last-stand mechanic |
| Uzum Salkimi | Common | AP | Refund 1 AP after roll (once/turn) | Passive die buff | 20 | 5 | First AP refund buff |
| Kibrit Kutusu | Common | Hybrid / Greed | +6 to roll; -2 gold if turn failed | Passive die buff | 14 | 3 | Greed risk at Common tier |
| Kira Makbuzu | Uncommon | Economy | +3 gold at turn end always | Passive die buff | 22 | 6 | Reliable income buff |
| Teneke Tabla | Uncommon | AP / Behavior | First roll each turn costs 0 AP | Passive die buff | 28 | 8 | AP saving, rewards ordering |
| Ayna Kirigi | Uncommon | Behavior / Face-ready | Even roll: next die +5; Odd roll: next die -1 | Even/Odd face-triggers | 25 | 7 | Has negative side effect; face-ready |
| Domino Sonu | Rare | Behavior / Scaling | x(roll count) multiplier, min x1, max x3 | Passive die buff | 36 | 11 | Multi-dice scaling |
| Zar Sandigi | Rare | AP / Greed | Lose 1 health to gain +2 AP once/turn | Passive die buff | 40 | 12 | Core greed mechanic |
| Esnafin Defteri | Legendary | Economy / Greed | +2 gold/turn per buff in inventory, max +14 | Passive die buff | 60 | 20 | Economy Legendary; snowball |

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
- Uncommon appears early but at a low rate; players should see 1-2 Uncommons in their first 4 turns on average.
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
| Uzum Salkimi | passive die buff | AP refund on any roll from this die |
| Kibrit Kutusu | face-trigger | Triggers on any face but only once per turn; becomes single-face attachment in face system |
| Kira Makbuzu | passive die buff | Income is turn-end, not roll-dependent |
| Teneke Tabla | passive die buff | Applies to first roll decision, not specific face |
| Ayna Kirigi | face-trigger | Even faces trigger +5 bonus; Odd faces trigger -1 penalty |
| Domino Sonu | passive die buff | Scaling based on roll count, not face value |
| Zar Sandigi | passive die buff | Health/AP trade is at turn start, not face-dependent |
| Esnafin Defteri | passive die buff | Income scaling is inventory-based |

### Surviving the v0.3 transition

Each new buff is designed so its current v0.2 effect is a simplified version of its v0.3 face-system effect.

- Iskambil As: Currently triggers on max roll automatically. In v0.3, it physically attaches to the Max face slot and only triggers when that face is rolled. Same outcome, different mechanism.
- Ayna Kirigi: Currently checks even/odd after roll. In v0.3, even-tagged faces carry the +5 effect, odd-tagged faces carry the -1 effect. The distinction becomes spatial on the die.
- All passive die buffs: Already designed as die-attached effects. Transition to v0.3 is minimal — they simply become formally attached to the die object rather than floating in inventory.

---

## 10. Implementation Plan (Future)

The following steps are NOT part of this milestone. They describe the upcoming v0.2.1 implementation pass.

1. Add `Uncommon` to the `BuffRarity` enum in `BuffRarity.cs`.
2. Update `RuntimeDataInitializer.CreateBuffData()` with 10 new `BuffData.Create(...)` entries.
3. Implement 10 new `BuffEffect_*.cs` scripts for each new buff.
4. Register 10 new effects in `BuffEffectFactory`.
5. Update `MarketRoller` to handle the Uncommon weight tier in rarity roll logic.
6. Update `MarketLevelData` (or `GameConstants`) to include Uncommon weights per level.
7. Update QA checklist with 10 new buffs for loop verification.
8. Verify Playtest UI correctly displays Uncommon rarity (color, label).
9. Run full basic loop: buy new buff, equip, roll, end turn, verify effect triggers.
10. Check that `MarketSlot.slotPrice` scales correctly for Uncommon price range (20-30g) with the v0.1.3 price multiplier.

---

## 11. Open Questions

The following decisions are not yet locked and should be resolved before v0.2.1 implementation begins.

**Q1. Should Uncommon be added before the face system?**
Recommendation: Yes. Adding Uncommon in v0.2.1 gives it 1-2 milestones of playtesting before the face system reshapes how buffs are displayed. This avoids rushing rarity redesign during v0.3.

**Q2. Should all 10 buffs be implemented before v0.3, or only a selected few?**
Recommendation: Implement all 10 in v0.2.1 as a batch. The face system requires a rich buff pool to feel meaningful. Partial implementation risks v0.3 shipping with too few buffs.

**Q3. Which 2-3 new buffs should be implemented first for testing?**
Suggestion: Uzum Salkimi (AP), Kira Makbuzu (economy), and Iskambil As (face-ready) are the lowest-risk starting points. All three have simple, testable current effects.

**Q4. Should economy buffs be delayed until the greed system (debt, interest) exists?**
Recommendation: No. Kira Makbuzu (+3 gold/turn) and Esnafin Defteri (per-buff income) are mild enough to ship before debt mechanics exist. They create the economic baseline that the greed system will later push against.

**Q5. Should Zar Sandigi (health for AP) be delayed until the boss system is more robust?**
Recommendation: Yes, consider delaying it to v0.2.2 or later. Health is already the primary fail condition. A buff that voluntarily reduces health should not ship until boss failure and defensive buff interactions are thoroughly tested.

**Q6. Should defensive buffs (Cay Tabagi, Zar Sandigi side effects) be face-triggered in v0.3 to limit their reach?**
Open. Making them face-triggered would create additional skill expression (you must roll the right face to activate the protection). But it could feel punishing in a run where the die rarely lands on the protective face. Needs discussion before v0.3.
