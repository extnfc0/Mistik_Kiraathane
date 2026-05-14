# Global Passive System Design

**Version:** v0.4 (design milestone)
**Date:** 2026-05-15
**Status:** Design document only. No gameplay code added. Implementation begins in v0.4.1.

---

## 1. Purpose

v0.4 is a design and documentation milestone only.
No GlobalPassive classes, manager, UI, or hook integrations are added in this version.
The goal is to define the Global Passive system completely before any line of code is written.

### Why Global Passives

The face system (v0.3.1) made dice physical — each face is a real slot that can hold a buff.
That creates local, roll-level decisions.

Global Passives operate one layer higher.
They define the run's strategic identity: how the player is trying to win, not just what bonus fires on a given roll.

Buffs and face attachments are **micro modifications**.
Global Passives are **macro run rules**.

A player may have:
- 5 dice with 8 face-attached buffs between them
- And 3 Global Passives that define whether they are building toward a single-die strategy, an odd-face synergy chain, or an AP-recycling engine

The two layers reinforce each other without overlap.

---

## 2. Definition

### Global Passive

A Global Passive is a run-level passive effect.

Properties:
- Not attached to a die or face.
- Does not consume die capacity.
- Occupies a Global Passive slot (separate from die inventory).
- Can modify roll patterns, AP gain/cost, economy, market behavior, face trigger events, risk mechanics, or boss interaction.
- Creates build direction for the run.
- Can be sold during MarketPhase for 50% of purchase price, rounded down.

### Comparison to Buffs

| | Buff / Face Buff | Global Passive |
|---|---|---|
| Attachment | Die or face | Run-level slot |
| Capacity cost | Yes | No |
| Slot cost | Die capacity | Global Passive slot |
| Effect scope | Single roll / die | Entire run / turn |
| Build role | Local modifier | Build identity |
| Sell rule | Not sellable | Sellable at 50% |

No Global Passive should directly duplicate a buff effect 1:1.
If overlap exists, the global version must be broader or trigger differently.

---

## 3. Locked Rules

These rules are locked for implementation. Do not change without documenting a reason.

| Rule | Value |
|---|---|
| Starting Global Passive slots | 3 |
| Global Passive market offers per MarketPhase | 2 |
| Market position | Separate section within MarketPhase |
| Buy rule | Into any empty slot; player cannot exceed slot count |
| Full slot behavior | Buy button disabled; reason shown: "No empty Global Passive slot." |
| Sell rule | 50% of purchase price, rounded down. No minimum enforced beyond this. |
| Rarity names | Common / Uncommon / Rare / Legendary (same as buffs) |
| Capacity cost | None |
| Duplicates | Not allowed unless the passive explicitly marks isStackable = true |
| Default stacking | Most passives do not stack |
| Separate from vouchers | Yes — Global Passives are NOT permanent upgrades |
| Separate from build-level system | Yes — Global Passives are NOT the planet/build-level system |
| Global Passive market reroll | Not defined for v0.4.1; deferred to later milestone |

---

## 4. Rarity and Pricing

### Proposed Price Bands

| Rarity | Price Range |
|---|---|
| Common | 25–35 gold |
| Uncommon | 40–55 gold |
| Rare | 65–85 gold |
| Legendary | 100+ gold |

### Design Goals

- A player can buy one Common Global Passive early by saving 2–3 turns.
- Buying any Global Passive competes directly with buying a new die or a Rare buff.
- Legendary Global Passives are late-run purchases only.
- The player should feel the opportunity cost of a Global Passive slot vs. die upgrades.
- Early market (Level 1) may guarantee at least one Common offer.

### Proposed Market Weights

These are design proposals. Weights may be adjusted during implementation.

| Rarity | Level 1 | Level 2 | Level 3 | Level 4 |
|---|---|---|---|---|
| Common | 75 | 50 | 30 | 15 |
| Uncommon | 20 | 30 | 35 | 30 |
| Rare | 5 | 18 | 28 | 40 |
| Legendary | 0 | 2 | 7 | 15 |

---

## 5. Trigger and Hook Types

### Full Hook Catalog

These are all hooks the Global Passive system may eventually use.

| Hook | When it fires |
|---|---|
| OnTurnStart | Start of every turn, before market opens |
| OnTurnEnd | End of turn, after damage resolution |
| OnBeforeRoll | Before a specific die is rolled |
| OnAfterRoll | After a specific die roll resolves |
| OnFaceTriggered | When a face-attached buff triggers |
| OnMarketOpen | When MarketPhase begins |
| OnRerollCost | When market reroll cost is calculated |
| OnBuffPurchased | When a buff is bought from market |
| OnDicePurchased | When a die is bought from shop |
| OnTargetMet | When turn damage meets or exceeds target |
| OnTargetFailed | When turn damage fails target |
| OnBossStart | When boss activates |
| OnBossEnd | When boss is defeated |

### v0.4.1 Safe Subset

First implementation should use only this subset to minimize risk:

- **OnTurnStart** — safe; fires once per turn before any action
- **OnTurnEnd** — safe; fires once after damage resolution
- **OnAfterRoll** — safe; fires per roll with roll context
- **OnMarketOpen** — safe; fires once, no combat interaction
- **OnRerollCost** — safe; cost modifier only
- **OnTargetFailed** — safe; fires once at end of failed turn

Deferred to later milestones:
- OnBeforeRoll, OnFaceTriggered, OnBuffPurchased, OnDicePurchased, OnTargetMet, OnBossStart, OnBossEnd

---

## 6. UI Requirements

### Global Passive Slots Panel

Displayed during MarketPhase alongside the existing market.
Does not replace or crowd dice, inventory, or face grid panels.

Slot display per slot:
```
[Slot 1] Common  Single Die Starter
         +6 to solo-die turns
         [SELL 15g]

[Slot 2] EMPTY
[Slot 3] EMPTY
```

### Global Passive Market Section

Shown as a subsection of the market panel or as a separate narrow panel:
```
= GLOBAL PASSIVES =

[1] Single Die Starter    Common   30g   +6 if only one die rolled
[2] Odd Preference        Uncommon 45g   First odd face each turn +5

[AL 30g]  [AL 45g]
```

Rules:
- If all 3 slots are full, both buy buttons are disabled.
- Reason text: "No empty Global Passive slot."
- If gold insufficient, button disabled.
- Sell button on each slot is always active during MarketPhase.
- PlaytestIconProvider can supply placeholder icons later without UI code changes.

---

## 7. Data Model Proposal

Conceptual only. No C# code written yet.

### GlobalPassiveData

```
id              : string
displayName     : string
rarity          : BuffRarity (reuse existing enum)
price           : int
description     : string
isStackable     : bool
maxStacks       : int
effectClassId   : string
```

### GlobalPassiveInstance

```
data            : GlobalPassiveData
purchasePrice   : int   (locked at purchase; used for sell calculation)
currentStacks   : int   (1 for non-stackable)
```

### RunState additions

```
ownedGlobalPassives         : List<GlobalPassiveInstance>
globalPassiveSlots          : int = 3
globalPassiveMarketOffers   : List<GlobalPassiveData>
```

### GlobalPassiveManager responsibilities

```
GenerateOffers()            : populate globalPassiveMarketOffers (2 items)
BuyPassive(offerIndex)      : validate slot, deduct gold, add to owned list
SellPassive(instance)       : return 50% price, remove from owned list
HasPassive(id)              : bool
CountPassive(id)            : int (for stackable passives)
ApplyOnTurnStart(context)   : iterate owned, call each effect's hook
ApplyOnTurnEnd(context)     : iterate owned, call each effect's hook
ApplyOnAfterRoll(context)   : iterate owned, call each effect's hook
ApplyOnMarketOpen(context)  : iterate owned, call each effect's hook
ApplyOnRerollCost(ref cost) : iterate owned, allow cost modification
ApplyOnTargetFailed(context): iterate owned, call each effect's hook
```

---

## 8. First 10 Global Passive Designs

### Distribution

- 4 Common
- 3 Uncommon
- 2 Rare
- 1 Legendary

### Coverage

| Category | Covered by |
|---|---|
| Single-die build | A — Single Die Starter |
| Multi-dice build | B — Third Roll Bonus |
| Low-face support | C — Low Face Boost |
| Odd/even support | E — Odd Preference, F — Even Refund |
| Economy/reroll | D — Reroll Coupon, G — Inventory Investor |
| AP recovery | F — Even Refund |
| Risk/greed | I — Final Roll Gambit |
| Face-trigger synergy | H — Face Collector, J — First Face Echo |
| Defensive/boss | I (partial — gold loss on miss) |

---

### A — Single Die Starter

| Field | Value |
|---|---|
| Name | Single Die Starter |
| Rarity | Common |
| Role | Single-die build |
| Price | 38g (v0.4.2 — was 30g) |
| Effect | If you roll exactly one die this turn, that die's final result gains +4. (v0.4.2 — was +6) |
| Trigger | OnTurnEnd (after all rolls counted) |
| Limit | Once per turn. Does not apply if 2+ dice were rolled. |
| Stacking | No |
| Why it exists | Rewards players who invest deep into one powerful die rather than spreading across many. |
| Risk | D20 late-game gets the +6 too; fixed value keeps it manageable without a cap. |
| Implementation difficulty | Low. Count rolls in TurnContext, apply at turn end. |
| Recommended milestone | v0.4.1 |

---

### B — Third Roll Bonus

| Field | Value |
|---|---|
| Name | Third Roll Bonus |
| Rarity | Common |
| Role | Multi-dice build |
| Price | 35g (v0.4.2 — was 30g) |
| Effect | The third die rolled in a turn gains +5 to its final result. |
| Trigger | OnAfterRoll (check if rollCount == 3 this turn) |
| Limit | Once per turn. Fires on the third roll only. |
| Stacking | No |
| Why it exists | Rewards running 3+ dice without requiring specific die types. |
| Risk | Requires tracking roll order count per turn. TurnContext already tracks rollCount. |
| Implementation difficulty | Low. |
| Recommended milestone | v0.4.1 |

---

### C — Low Face Boost

| Field | Value |
|---|---|
| Name | Low Face Boost |
| Rarity | Common |
| Role | Low-face build |
| Price | 35g (v0.4.2 — was 28g) |
| Effect | Whenever a die rolls a natural 1 or 2 this turn, add +2 to that roll's result. (v0.4.2 — was +3) |
| Trigger | OnAfterRoll |
| Limit | Fires per qualifying roll. No per-turn cap. |
| Stacking | No |
| Why it exists | Gives low-roll outcomes a floor, supporting low-face buff strategies. |
| Risk | Low. If multiple dice roll 1–2, each gets +3. That is the intended behavior. |
| Implementation difficulty | Low. Check rolledFace.faceValue or raw roll value. |
| Recommended milestone | v0.4.1 |

---

### D — Reroll Coupon

| Field | Value |
|---|---|
| Name | Reroll Coupon |
| Rarity | Common |
| Role | Economy / market |
| Price | 35g (v0.4.2 — was 32g) |
| Effect | The first market reroll each turn costs 1 less gold. Minimum cost remains 1. Does not stack with Rehin Bileklik — only one -1 discount applies total. |
| Trigger | OnRerollCost |
| Limit | Once per turn (first reroll only). |
| Stacking | No |
| Why it exists | Rewards players who use rerolls actively. Alternative to Rehin Bileklik; does not double-discount when combined. |
| Risk | Low. Combined with Rehin Bileklik the discount is still only -1 total (no-stack rule). Floor of 1 prevents free rerolls. |
| Implementation difficulty | Low. Hook into reroll cost calculation. |
| Recommended milestone | v0.4.1 |

---

### E — Odd Preference

| Field | Value |
|---|---|
| Name | Odd Preference |
| Rarity | Uncommon |
| Role | Face pattern / odd-face build |
| Price | 45g |
| Effect | The first time a die rolls an odd value this turn, that roll gains +4. (v0.4.2 — was +5) |
| Trigger | OnAfterRoll |
| Limit | Once per turn. Only the first odd roll each turn benefits. |
| Stacking | No |
| Why it exists | Synergizes with odd-face-attached buffs (Cay Bardagi Kirigi, etc.) and rewards building odd-face dice. |
| Risk | Clear and testable. Checking roll value % 2 != 0 is straightforward. |
| Implementation difficulty | Low. |
| Recommended milestone | v0.4.1 |

---

### F — Even Refund

| Field | Value |
|---|---|
| Name | Even Refund |
| Rarity | Uncommon |
| Role | AP economy / even-face build |
| Price | 50g |
| Effect | The first time a die rolls an even value this turn, refund +1 AP. |
| Trigger | OnAfterRoll |
| Limit | Once per turn. Only the first even roll each turn triggers the refund. |
| Stacking | No |
| Why it exists | Synergizes with even-face strategies. Gives AP-economy identity to even builds. |
| Risk | AP refund must not exceed MaxAP. Use same cap logic as Bozuk Para buff. |
| Implementation difficulty | Low. |
| Recommended milestone | v0.4.1 |

---

### G — Inventory Investor

| Field | Value |
|---|---|
| Name | Inventory Investor |
| Rarity | Uncommon |
| Role | Economy |
| Price | 50g |
| Effect | At turn start, gain +1 gold for every 2 unequipped buffs in inventory. Maximum +3 gold per turn. (v0.4.2 — was +5) |
| Trigger | OnTurnStart |
| Limit | Non-stackable. |
| Stacking | No |
| Why it exists | Global version of Esnafin Defteri buff (which gives +2/buff). Overlap is intentional but smaller and global. Having both gives strong economy but requires actually holding unequipped buffs. |
| Risk | Intentional overlap with Esnafin Defteri. Document so QA can verify they do not multiply. They should add, not multiply. |
| Implementation difficulty | Low. Count inventory buffs where equippedToDie == null. |
| Recommended milestone | v0.4.1 |

---

### H — Face Collector

| Field | Value |
|---|---|
| Name | Face Collector |
| Rarity | Rare |
| Role | Face-trigger synergy |
| Price | 75g |
| Effect | If 3 or more distinct face-attached buffs trigger in one turn, gain +15 bonus damage at turn end. |
| Trigger | OnTurnEnd |
| Limit | Once per turn. |
| Stacking | No |
| Why it exists | Rewards building wide face coverage across multiple dice. Encourages buying face-aware buffs and spreading attachments. |
| Risk | Requires tracking how many distinct face-attached buffs fired this turn. TurnContext or a new counter in GlobalPassiveManager. +15 at turn end is meaningful but not game-breaking at Rare price. |
| Implementation difficulty | Medium. Needs a distinct-trigger counter; avoid counting the same buff twice. |
| Recommended milestone | v0.4.1 (may delay if counter tracking adds too much risk) |

---

### I — Final Roll Gambit

| Field | Value |
|---|---|
| Name | Final Roll Gambit |
| Rarity | Rare |
| Role | Risk / roll order |
| Price | 80g |
| Effect | If a roll is made with exactly 0 AP remaining after paying the roll cost, that roll gains +10. If the turn target is then missed, lose 5 gold. |
| Trigger | OnAfterRoll (check post-roll AP == 0), OnTargetFailed |
| Limit | Once per turn. |
| Stacking | No |
| Why it exists | Rewards precise AP spending and creates a meaningful risk decision on the final roll. |
| Risk | AP timing requires care. "0 AP after paying" must be evaluated correctly before any AP refunds (Bozuk Para, Even Refund). May need to delay if AP interaction order is unclear. |
| Implementation difficulty | Medium. Requires careful AP state capture at roll time. |
| Recommended milestone | v0.4.1 if AP timing is clean; otherwise v0.4.2 |

---

### J — First Face Echo

| Field | Value |
|---|---|
| Name | First Face Echo |
| Rarity | Legendary |
| Role | Build-defining / face synergy |
| Price | 110g |
| Effect | The first face-attached buff that adds flat damage this turn triggers a second time (echo). Echo does not re-trigger AP refund, gold, or echo effects. |
| Trigger | OnFaceTriggered |
| Limit | Once per turn. Echo fires only for the first qualifying additive-damage face buff. |
| Stacking | No |
| Why it exists | Makes face-heavy builds dramatically more powerful without breaking AP/economy. Forces filter logic to exclude non-damage effects. |
| Risk | Needs strict effect-type filtering. OnFaceTriggered hook is in the deferred subset for v0.4.1. High implementation risk — should be delayed. |
| Implementation difficulty | High. Requires hook not in first batch and effect classification by type. |
| Recommended milestone | v0.4.2 or later |

---

## 9. Recommended First Implementation Batch

### Implement in v0.4.1 (8 passives)

| Passive | Reason safe |
|---|---|
| A — Single Die Starter | Turn-end counter check only; no per-roll state |
| B — Third Roll Bonus | rollCount already tracked in TurnContext |
| C — Low Face Boost | Roll value check; fires per roll |
| D — Reroll Coupon | Hook into existing reroll cost path |
| E — Odd Preference | Single flag check per roll |
| F — Even Refund | Same as Odd but AP refund; existing AP cap logic reusable |
| G — Inventory Investor | Inventory count at turn start; simplest economy hook |
| H — Face Collector | Distinct-trigger counter is new but isolated to GlobalPassiveManager |

### Delay to v0.4.2 or later (2 passives)

| Passive | Reason delayed |
|---|---|
| I — Final Roll Gambit | AP timing interaction with refund effects (Bozuk Para, Even Refund) needs explicit ordering |
| J — First Face Echo | Requires OnFaceTriggered hook (deferred subset) and strict effect classification |

---

## 10. Market and Economy Impact

Global Passives compete directly with buff and dice purchases.
This tension is intentional and is part of the design.

### Economy Model

- A Common Global Passive (28–32g) competes with a Common or Uncommon buff.
- An Uncommon Global Passive (45–55g) competes with a Rare buff or a D8 purchase.
- A Rare Global Passive (65–85g) competes with a D12 or a Legendary buff.
- A Legendary Global Passive (100g+) is only reachable if the player specifically saves for it.

### Market Simplicity

Showing 2 Global Passive offers per turn is deliberate.
Two choices keep cognitive load low while still creating meaningful decisions.
A separate reroll for the Global Passive market is not included in v0.4.1.
The market refreshes naturally at the start of each new turn.

### Early Game

The Global Passive market Level 1 may guarantee one Common offer per turn.
This mirrors the buff market guarantee logic already in MarketManager.
This should be documented as a design goal and implemented in v0.4.1.

---

## 11. Relationship to Future Systems

Global Passives are one of three planned macro layers above the dice+buff layer.

| System | Scope | When |
|---|---|---|
| Buff / Face Buff | Per-roll, per-die | Now |
| **Global Passive** | Per-run strategy | v0.4 |
| Permanent Upgrade | Across runs, meta progression | Later |
| Build-Level Upgrade | Level-up pattern (single die, low face, etc.) | Later |

Global Passives must not become a prototype for Permanent Upgrades.
They are run-specific only. Each run starts with zero Global Passives.
No Global Passive persists between runs.

The Permanent Upgrade and Build-Level systems may share similar data structures later,
but their economies, unlock conditions, and design goals are different.

---

## 12. v0.4.1 Implementation Task List

Tasks for the implementation milestone. No code is written in v0.4.

- [ ] Add `GlobalPassiveData` class (ScriptableObject or programmatic Create pattern)
- [ ] Add `GlobalPassiveInstance` class
- [ ] Add `GlobalPassiveManager` with buy/sell/generate/hook methods
- [ ] Extend `RunState` with `ownedGlobalPassives`, `globalPassiveSlots`, `globalPassiveMarketOffers`
- [ ] Add safe hook calls to `TurnManager` (OnTurnStart, OnTurnEnd)
- [ ] Add `OnAfterRoll` call in `DamageResolver`
- [ ] Add `OnRerollCost` call in `MarketManager`
- [ ] Add `OnTargetFailed` call at turn end resolution
- [ ] Add `RuntimeDataInitializer` entries for first 8 Global Passives
- [ ] Add Global Passive slots panel to Playtest UI
- [ ] Add Global Passive market section to Playtest UI
- [ ] Add buy/sell callbacks to `PlaytestUIRoot`
- [ ] Implement first 8 Global Passive effect classes
- [ ] Update QA checklist with Global Passive test matrix
- [ ] Update CHANGELOG.md and VERSION.md

---

## 13. Acceptance Criteria for v0.4.1

The implementation milestone is complete when all of these pass:

1. Compile errors: 0
2. Runtime errors: 0
3. 3 Global Passive slots visible in Playtest UI
4. 2 Global Passive market offers visible during MarketPhase
5. Player can buy a Global Passive into an empty slot
6. Player cannot buy if all 3 slots are full; reason shown
7. Player can sell a Global Passive for 50% of purchase price (rounded down)
8. All 8 first-batch passive effects trigger correctly per their design
9. Roll/end turn/market loop unchanged
10. Buff equip, face equip, die purchase all still work
11. Dice panel, inventory panel, market panel still readable alongside new panels
12. No regression in DamageResolver output for runs with no Global Passives
13. Icon pipeline can be extended to Global Passives without UI code changes

---

## 14. Open Questions

These are unresolved design questions. Document answers before or during v0.4.1.

| Question | Current assumption |
|---|---|
| Should the Global Passive market have its own reroll? | No reroll in v0.4.1. Deferred. |
| Should boss kill rewards offer a Global Passive? | Not in v0.4.1. Deferred. |
| Should duplicates ever be allowed (isStackable = true)? | One stackable passive is not yet designed. Default no. |
| Should Legendary Global Passives be excluded from Level 1 market? | Yes (weight = 0 at Level 1 already). |
| Should Global Passive slots be expandable? | Not in v0.4.1. Slot count fixed at 3. |
| Should placeholder icons apply to Global Passives immediately? | PlaytestIconProvider can support it; not required for v0.4.1. |
| What happens if player sells a passive mid-turn? | Sell only allowed during MarketPhase, so no mid-turn issue. |
| Does Final Roll Gambit interact with Even Refund before or after AP check? | Resolution order must be defined before implementing either. |
