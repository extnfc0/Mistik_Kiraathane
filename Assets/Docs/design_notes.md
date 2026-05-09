# Mistik Kiraathane — Design Notes
Version: v0.1.1
Date: 2026-05-09

---

## 1. Game Identity

Mistik Kiraathane is a Turkish kahvehane / mahalle themed dice-builder roguelike.

Core pillars:
- Run-based build escalation: each run is a series of acts; the player builds a dice configuration that scales toward a boss.
- Physical dice-face object attachment: buffs are not spells or stats — they are physical objects attached to die faces. A Nazar Boncugu sits on face 6. Cay Bardagi Kirigi sits on face 3.
- The player is a gambler, not a wizard. Builds should feel like calculated risk, not clean optimization.
- Economy decisions matter: when to buy, when to sell, when to go into debt.

Enemies and themes:
- Zabita, dayilar, kabadayilar, mahalle baskisi, mafyalar.
- The world is a neighborhood with pressure. Not high fantasy, not wizard magic.
- Tone: 60% dark / 40% comedic.

Story stance:
- Story stays light and surface-level for now.
- Mechanics are the priority over lore during prototype phases.
- Thematic flavor lives in buff names and act names, not in cutscenes.

Player fantasy target: "I put Telve Buyusu on face 4 and Nazar on face 6 and now the Zabita is getting demolished by a teacup and a bead. Yes."

---

## 2. Current v0.1 Diagnosis

What works technically:
- Boot, data init, modular Playtest UI, dice/market/inventory/equip, AP, phase gating, roll/end turn loop, log.
- Zabita boss is present but rough.

What does not feel right yet:
- The game still feels like a number-calculation prototype, not a dice-builder.
- Rolling dice feels like number generation, not event-triggering.
- Buying buffs feels like "buy what I can afford" not "build a strategy."
- AP feels like a hard wall constraint, not a strategic resource.
- Build identity does not emerge strongly enough in a single run.
- Economy is too tight: first turn rarely guarantees a meaningful purchase.
- Boss is hard to reach in a good state because build setup is too slow.

v0.1 is a playable proof of concept. The loop works. The feel needs work.

---

## 2.1 v0.1.2 Economy Implementation Note

v0.1.2 implemented turn-based scaling for gold rewards and reroll costs as a temporary measure.
The full act-based economy (gold curve resets per act, reroll resets per act) will replace these in v0.2.1.
Formulas are centralized in GameConstants.GetGoldRewardForTurn so the swap will be a single-file change.

---

## 2.2 v0.1.3 Economy Access Patch Note

v0.1.3 is a temporary economy access patch applied before the full act-based economy system.

Changes made:
- Gold reward curve is reduced and capped. Early turns pay less; the curve tops out at 30.
- Market slot count is now dynamic and turn-dependent. Early game (Turns 1-16) shows 3 buff slots. Later game (Turn 17+) shows 4 buff slots. This mirrors the planned act structure (Act 1-2 = 3 slots, Act 3+ = 4 slots) without requiring the act system to exist yet.
- Market buff prices scale with turn number, capped at a x1.60 multiplier. Base BuffData prices are not modified; the scaled price is stored per slot in MarketSlot.slotPrice.
- All dynamic helpers are centralized in GameConstants: GetGoldRewardForTurn, GetMarketSlotCountForTurn, GetMarketPriceMultiplierForTurn, GetScaledPrice.

When the act system (v0.2.1) is implemented, these methods will be replaced with act-aware versions. The call sites remain the same.

---

## 3. Economy Direction

Problems:
- Starting gold is too low for a meaningful first purchase.
- Buff prices are too high relative to early gold rewards.
- Turn gold reward curve feels flat and insufficient.
- Boss reward of +20 is not impactful enough.
- Reroll cost is not escalating, removing all tension from repeated rolls.

Locked directions:
- Both prices AND gold rewards should be adjusted together, not independently.
- Starting gold should increase. First turn should guarantee at least one meaningful buff purchase.
- First market should guarantee at least one cheap/common buff available.
- Buff prices should drop approximately 40% from current feel.
- Dice prices should be balanced separately from buff prices.
- Turn gold reward feels low and should increase, especially in later acts.
- Boss reward increases from +20 to +30 gold.
- Reroll starts at 1 gold per act and increases by +1 per reroll within that act. Resets each act.
- Market level-up should be a strategic choice, not a mandatory tax.
- Market level does NOT reset between acts. This creates a strategic tradeoff: higher level means rarer pool, fewer common options.

Desired future economy mechanics:
- Debt / interest system.
- Buff selling.
- Unused buff selling.
- Dice selling.
- Dice selling should be an active economy strategy, not only a mistake-correction tool.

---

## 4. Run / Act Structure

Structure:
- Each act: 7 normal turns + 1 boss turn.
- Boss at act end.
- Acts are linear, not map-based. No branching paths.

Act transition rules:
- Health refreshes.
- AP refills.
- Market level remains (does not reset).
- Act gold reward curve resets.
- Debt/interest does NOT reset if implemented.

Playtest mode: endless for now. Player keeps going through acts until run ends.
Future full run option: "Finish at Act 6 or continue endless."

Act 1 boss: Zabita Baskini.

Possible act themes (draft, not locked):
- Act 1: Mahalle Kahvesi — the starting kahvehane.
- Act 2: Nezarethane / Hapishane.
- Act 3: Arka Oda — deeper kahvehane layer.
- Act 6: Yeralti Kiraathanesi.
- Endless: The true Mistik Kiraathane is revealed or returned to.

---

## 5. Boss Direction

Boss concept:
- Bosses are act-end build checks. They test whether the player's current build is strong enough.
- Boss encounter is a single-turn bar mechanic.
  - Boss HP = 50. Player has 6 AP. Player spends all AP and rolls. If boss HP remains after all AP is used, player fails.
- Boss failure should be harsh. Potentially run-ending. Exception: special defensive/can-protection face buffs may save the run.

Zabita Baskini (Act 1 boss):
- Buff-sealing mechanic is good and should stay.
- Sealed buff must be clearly visible to the player at all times.
- Boss HP bar is not required yet, but the outcome must be clear.

Rewards:
- Boss reward: +30 gold (updated from +20).
- Future bosses may lock dice faces or apply run-wide restrictions.

---

## 6. Dice Direction

Current state:
- Dice differences are felt (D4 vs D6 vs D8 vs D12).
- But dice still feel like number ranges, not build objects.

Direction:
- Dice should become physical build objects through the face system.
- D20 is a late-game / endless-mode goal. Currently too far/expensive to feel meaningful.
- D20 target: player experiences it around Act 5 end / Act 6 middle.
- Possible D20 access helpers:
  - Act 4 boss reward gives 50% dice shop discount.
  - Act 5 Turn 1 skip or special reward that grants access to D20.
- Multiple copies of the same die currently do not feel meaningful. The face system should fix this.
- Max dice count may be reduced in a future balance pass.
- Dice shop remains separate from the buff market.
- Dice upgrades are not desired. Buying new dice is the preferred progression model.
- Dice selling is desired and should become an active strategy.

---

## 7. AP Direction

Current state:
- AP feels too restrictive and more like a hard cap than a resource.
- Base AP should be slightly more generous.

Direction:
- AP should become a strategic resource through buffs and face mechanics.
- Planned AP-related mechanics:
  - AP refund faces: rolling a certain face returns AP.
  - AP cost reduction buffs.
  - AP cost increase buffs (as a tradeoff for power).
  - Greed options: grant bonus AP for a gold/health cost.
  - Max AP changes via buffs or act events.
- AP should support two viable build styles:
  - One big combo die build (spend all AP on one die, maximize its output).
  - Multi-dice roll build (spread AP across multiple dice for redundancy and range).

---

## 8. Face System — Locked Direction

**This is the core future identity of the game.**

Locked decision: Face system is the main future differentiator. Model 1 is confirmed.

### Model 1: Each die face is a real slot.

- A D6 has 6 faces. Each face is a distinct slot.
- Normal rule: each face can hold a maximum of 1 buff.
- Special buffs can break this rule (attach to multiple faces, or count as 0 capacity, etc.).
- The same buff can appear on multiple faces of the same die.
- The same buff can appear on different dice in the player's collection.
- D20 having 20 visible, manageable face slots is acceptable. Late-game complexity is expected and welcome.

### Example (D6):

```
D6:
[1] Telve Buyusu
[2] empty
[3] Cay Bardagi Kirigi
[4] empty
[5] empty
[6] Nazar Boncugu
```

When this die is rolled and lands on 3, Cay Bardagi Kirigi triggers (if it is a face-trigger buff). When it lands on 6, Nazar Boncugu triggers.

---

## 9. Face Buff Trigger Types

Three main trigger categories:

### A) Face-trigger buff
- Activates only when the attached face is the rolled result.
- Example: Telve Buyusu on face 3 triggers only when the die shows 3.

### B) Relation-trigger buff
- Activates based on the rolled result's relationship to other faces.
- Examples:
  - Neighbor face: triggers when an adjacent face (numerically or physically) rolls.
  - Opposite face: triggers when the face on the opposite side of the die rolls.
  - Non-roll trigger: triggers when this face does NOT roll (missed face bonus).
  - Adjacent roll: triggers when a face adjacent to this one rolls.

### C) Passive die buff
- Active regardless of which face is rolled, as long as the buff is attached to this die.
- Should be rarer, more expensive, or limited in attachment slots.

### Additional attachment targeting:
- Some buffs attach to exact faces (face 3, face 6).
- Some buffs attach to face groups / tags:
  - Odd: all odd-numbered faces.
  - Even: all even-numbered faces.
  - Low: lower half of the face range.
  - High: upper half of the face range.
  - Max: only the highest face.
- Some buffs may span multiple faces under special conditions (e.g., a buff that attaches to "all even faces" as a single purchase).

---

## 10. Capacity Direction

- Capacity stays as part of the face system.
- Capacity is total die capacity, not per-face capacity (for now).
- Since each face already holds max 1 buff, capacity is a second balancing layer on top.
- Capacity should be high enough that normal builds are not blocked.
- Capacity should prevent absurdly broken builds (stacking many powerful passive buffs).
- Special buffs may have high capacity costs to limit their stacking.

---

## 11. Attachment Types

Attachment type is separate from rarity. A common buff can be Cursed. A legendary buff can be Polished. These are behavior modifiers, not power tiers.

| Type | Behavior |
|------|----------|
| Normal | Can be removed for a fee. Standard behavior. |
| Cursed / Lanetli | Cannot be removed. Strong or cheap, but permanent risk. |
| Polished / Cilali | Can be moved or removed cheaply. Flexible. |
| Golden / Altin | Has high resale value. Economy-focused. |
| Sticky / Yapiskan | Cheap to attach, expensive to remove. Commitment trap. |

---

## 12. Buff Direction

Target buff distribution (future state):
- 50% numerical (damage multipliers, AP adjustments, gold gains)
- 30% behavior-changing (trigger changes, relation effects, conditional effects)
- 20% hybrid (numerical with a behavior condition)

Current problems:
- Existing buffs are too mathematical and not thematic enough.
- Common buff count is too low.
- Buff pool must expand before final balance passes.

First expansion target: 15 existing + 10 new = 25 buffs total.
New buff breakdown:
- 4 Common
- 3 Uncommon (proposed new rarity tier — see Open Questions)
- 2 Rare
- 1 Legendary

Other buff mechanics:
- Buffs may have negative side effects.
- Some buffs can affect max health.
- Some buffs can affect AP.
- Some buffs can affect economy (gold per turn, market prices, reroll cost).
- One-turn buffs can exist (single-use, high impact).
- Buffs do NOT level up.
- Buffs do NOT merge into new buffs. Linked / combo buffs are allowed (two separate buffs that interact), but merging is not.
- Set bonuses / theme bonuses are possible: owning 3 kahvehane-themed buffs may grant a bonus.
- Buff descriptions have two layers:
  - Flavor text on the card face.
  - Mechanical effect on hover / click / detail view.

---

## 13. Buff Removal and Selling

- Free buff removal is not desired. Wrong attachment decisions should have a cost.
- Normal buffs can be removed for a fee (gold or AP cost).
- Cursed buffs cannot be removed under any circumstances.
- Polished buffs can be moved or removed cheaply.
- Golden buffs increase resale value significantly.
- Dice can be sold with attached buffs included.
- Dice sale value should include a partial refund of attached buff value.
- Selling dice with good buffs should be a meaningful active economy strategy, not just a loss-cut tool.

---

## 14. Greed Mechanics

Greed is a confirmed design direction and core to the player fantasy.
The player should think: "one more, maybe I can make this work."

### Immediate greed targets:
- Debt / interest: take gold now, pay back more later. Debt does not reset on act transition.
- Cursed buffs: powerful buffs that cannot be removed.
- Market gambling: escalating reroll cost within an act.
- Boss deals: accept a disadvantage in exchange for a reward (more gold, a buff, AP).

### Less immediate:
- Risky extra rolls (roll one more time beyond the normal turn limit, at a cost).

---

## 15. Debug / Developer Tools Direction

Current state:
- Player-facing debug buttons like "Start Boss" exist in the Playtest UI but are not ideal for a production build.

Direction:
- Developer test debug should be a popup console, not always-visible buttons.
- Final build must hide developer debug tools from players.
- Debug console is click-to-open.

Developer debug tools to support (not all required immediately):
- Set AP (direct override)
- Give specific buff
- Give specific die
- Force next roll result
- Set up test scenario
- Set gold
- Set turn and act
- Start boss
- Debug log viewer

The system architecture should allow all of these to be added later, even if only a subset is implemented first.

---

## 16. Documentation and Workflow Rules

- Every update milestone gets a version number, a git tag, and a changelog entry.
- CHANGELOG.md is updated like a dev diary: dated, versioned, descriptive.
- VERSION.md reflects current build state.
- Work proceeds node-by-node, milestone-by-milestone. No rewriting the whole project to fix a local issue.
- Workflow: Notepad / discussion -> approval -> prompt -> implementation.
- Playtest reports are user-driven. AI produces targeted implementation prompts only after user approval.
- Do not attempt multiple milestones in a single session.

---

## 17. Open Questions

The following decisions are not yet locked and require explicit resolution before implementation:

1. Should Uncommon rarity be officially added as a rarity tier? (This affects data structures and market logic.)
2. Exact boss fail consequence: immediate run loss, or can certain protection buffs/faces prevent loss?
3. Face prototype scope: D6-only prototype first, or attempt all dice in one pass?
4. Exact starting gold value after economy patch.
5. Exact buff price table for all rarities.
6. Exact dice price table for all die types.
7. Exact base AP cap and AP gain values.
8. Which greed mechanic comes first: debt, cursed buffs, market gambling, or boss deal?
9. When to introduce D20 access discount / reward (Act 4 boss reward or another method)?
