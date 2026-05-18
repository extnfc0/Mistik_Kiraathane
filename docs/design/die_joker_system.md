# Die Joker System — OVER ROLL Design Document

**Status:** Draft v1.0 | 2026-05-18  
**Author:** Producer / Game Designer  
**Milestone:** v1.1 Content Factory

---

## 1. System Overview

Die Jokers are persistent modifiers socketed directly into a die. Unlike Face Buffs, which activate when a specific face is rolled, a Die Joker modifies how the entire die behaves — changing its output, bending the rules for that die, or creating powerful synergies with the die's face buffs.

Each die in OVER ROLL has one Joker slot. The player sockets exactly zero or one Joker per die. Jokers are acquired from the shop, appear at the same tier as high-end buffs, and remain attached until replaced.

**Core promise:** Every die becomes a mini-build. The Joker defines the die's identity; the face buffs fill in the details.

---

## 2. Face Buff vs. Die Joker

| Dimension | Face Buff | Die Joker |
|---|---|---|
| Attachment point | Specific face slot | The die itself |
| Trigger condition | When that exact face is rolled | When die-level event fires |
| Occupies face capacity | Yes (1 slot) | No — uses Joker slot |
| Power level | Moderate | High (1 per die) |
| Can stack? | Multiple per die (different faces) | No (1 per die, no stacking) |
| Rarity ceiling | Rare | Legendary |
| Example | "+3 DMG on face 4 (Max)" | "First roll each turn: +2 AP" |

---

## 3. Joker Slot Rules

- **Default:** Every die starts with exactly 1 Joker slot.
- **Future (large dice):** D20 or special dice may unlock a second slot as an upgrade, but this is out of scope for v1.1.
- **Replacement:** Socketing a new Joker over an existing one removes the old one permanently (cannot be retrieved).
- **No stacking:** Two Jokers of the same name cannot be on the same die. Two Jokers of the same name on different dice are allowed but must not create loops.
- **No slot sharing:** A Joker cannot occupy a face slot. Face slots and the Joker slot are separate resources.

---

## 4. Trigger Types

| Trigger | Description |
|---|---|
| `OnRoll` | Fires every time this die is rolled |
| `OnFirstRoll` | Fires only on the first roll of this die in a turn |
| `OnLastAP` | Fires when this die roll is made with the last available AP |
| `OnEven` | Fires when this die lands on an even value |
| `OnOdd` | Fires when this die lands on an odd value |
| `OnLowRoll` | Fires when rolled value ≤ die's lower quartile (e.g., ≤2 on D6) |
| `OnHighRoll` | Fires when rolled value ≥ die's upper quartile (e.g., ≥5 on D6) |
| `OnBossTurn` | Fires when the current turn is a boss turn |
| `OnShopBuy` | Fires when any item is purchased from the shop |
| `OnTurnStart` | Fires at the start of the turn (if die is in inventory) |
| `OnTurnEnd` | Fires at the end of the turn (if die is in inventory) |
| `OnTargetHit` | Fires when accumulated damage meets or exceeds the current target |
| `OnTargetMiss` | Fires at turn end when target was NOT met |
| `OnReroll` | Fires when this die is rerolled (not its first roll) |
| `OnEquip` | Fires once when the Joker is first socketed into a die |
| `OnFaceRoll` | Fires when a specific face tag condition is met on this die |

---

## 5. Effect Types

| Category | Effects |
|---|---|
| **Damage** | +X DMG flat, +X% DMG, multiply DMG for this roll |
| **AP** | +X AP (once-per-turn limit mandatory), refund AP cost of this die (once) |
| **Gold** | +X gold (hard cap: max once per turn per Joker) |
| **Reroll** | Grant one free reroll of this die (once per turn) |
| **Shop** | Discount next shop item by X%, reveal extra item |
| **Face manipulation** | Temporarily elevate face value by +X for this roll |
| **Dice scaling** | Add +X to all rolls with this die for N turns |
| **Boss interaction** | +X DMG on boss turns only, shield X boss damage |
| **Risk/reward** | Double damage OR lose X gold on roll |
| **Conversion** | Convert gold to DMG this roll, convert rerolls to AP |
| **Copy/Echo** | Echo the highest face buff on this die once (strict: not recursive, not self) |

---

## 6. Rarity Model

| Rarity | Joker power | Shop cost | Notes |
|---|---|---|---|
| Common | Mild, reliable | 30–40g | Bread-and-butter archetypes |
| Uncommon | Moderate synergy | 45–60g | Requires 1–2 matching face buffs |
| Rare | Strong, conditional | 65–85g | Meaningful build commitment |
| Legendary | Build-defining | 100–130g | Max 1 per run recommended |
| Cursed | High risk / high reward | Variable or free | Negative side effect mandatory |

---

## 7. Balance Limits

- **AP refund Jokers:** Once per turn, no exceptions.
- **Gold Jokers:** Once per turn, max +3 gold per fire.
- **Damage multipliers:** Max 2× on a single die, must have conditions.
- **Free reroll Jokers:** Once per turn per Joker; reroll cannot trigger the same Joker again.
- **Shop Jokers:** Discount max 25%; reveal extra item max once per shop visit.
- **Echo/Copy effects:** Copies one effect once per trigger, never copies another Joker, never copies itself.
- **Scaling Jokers:** Must have turn duration cap (max 3 turns of scaling at once).
- **Boss Jokers:** Boss-specific bonuses capped at 2× normal damage; cannot one-shot bosses.

---

## 8. Anti-Infinite-Loop Rules

These rules are non-negotiable and must be enforced in implementation:

1. **No AP → Roll → AP loop:** Any Joker that grants AP must have a once-per-turn guard. AP cannot be granted from a roll triggered by granted AP.
2. **No Reroll → Trigger → Reroll loop:** OnReroll Jokers cannot grant rerolls. Reroll grants are locked to `OnFirstRoll` or `OnTurnStart`.
3. **No Gold → Shop → Gold loop:** Gold-granting Jokers cannot fire on `OnShopBuy` for gold.
4. **No self-trigger:** A Joker cannot list itself as a valid target for copy/echo effects.
5. **No recursive face buff activation:** Echo effects may copy a face buff's numeric bonus only, not its trigger logic.
6. **Cooldown flag:** Every Joker that could potentially loop must carry a boolean `firedThisTurn` flag reset at `OnTurnStart`.

---

## 9. Global Passive → Die Joker Conversion Table

| Global Passive | Decision | Conversion |
|---|---|---|
| Keskin Göz (+4 DMG on high rolls) | Convert | Die Joker: `OnHighRoll` → +4 DMG, Uncommon |
| Kumarbaz (+2 DMG, -1 AP cost on first roll) | Convert | Die Joker: `OnFirstRoll` → +2 DMG + AP refund (once), Rare |
| Hoca'nın Dersi (extra face buff slot) | Deprecate → design note | Too complex to convert cleanly; keep as design inspiration |
| Sabır (bonus at turn end if target not met) | Convert | Die Joker: `OnTargetMiss` → +3 gold or +1 AP next turn (once), Uncommon |
| Servet (gold per turn) | Convert → Economy Joker | `OnTurnStart` → +2 gold (once per turn, max 3 turns), Common |
| Atılgan (damage on reroll) | Convert | Die Joker: `OnReroll` → +5 DMG, Uncommon |
| Hesaplı (shop discount) | Convert → Economy Joker | `OnShopBuy` → 15% discount once per shop visit, Rare |
| Ustanın Tokadı (boss damage bonus) | Convert → Boss Joker | `OnBossTurn` → +8 DMG, cost AP -1 on boss turns, Rare |
| Global Passive Manager | Deprecate system | Delete PlaytestGlobalPassivePanel + GPM hooks in v1.2+ |
| GP Market (Turn 2 gate) | Remove | No replacement; Die Joker shop uses standard market slots |

### What to Delete (v1.2)
- `PlaytestGlobalPassivePanel.cs`
- `GlobalPassiveManager.cs` hooks in `TurnManager`, `DiceManager`, `MarketManager`
- GP market sub-UI and Turn 2 gate logic

### What to Keep as Design Inspiration Only
- `Assets/Docs/global_passive_design.md` → archive, do not delete, reference for Joker content ideas

---

## 10. Examples

### Example A — Common Die Joker
**Name:** Steady Hand  
**Rarity:** Common  
**Trigger:** `OnRoll`  
**Effect:** +2 DMG flat  
**Limit:** Always active, no restriction  
**Archetype:** Any / filler  
**Notes:** Simple, reliable, no loop risk

---

### Example B — Uncommon Die Joker
**Name:** First Blood  
**Rarity:** Uncommon  
**Trigger:** `OnFirstRoll`  
**Effect:** +5 DMG, refund 1 AP  
**Limit:** Once per turn  
**Archetype:** First Roll, AP Engine  
**Notes:** Strong opener; AP refund has once-per-turn guard

---

### Example C — Rare Die Joker
**Name:** Snake Eyes Pact  
**Rarity:** Rare  
**Trigger:** `OnLowRoll`  
**Effect:** +12 DMG  
**Limit:** Only if this die rolled its minimum value (face 1 on D6)  
**Archetype:** Low Roll  
**Notes:** High risk, high reward; only fires on 1/N sides

---

### Example D — Economy Joker
**Name:** Market Sense  
**Rarity:** Uncommon  
**Trigger:** `OnShopBuy`  
**Effect:** +2 gold refund  
**Limit:** Once per shop visit, not per purchase  
**Archetype:** Gold Economy  
**Notes:** `OnShopBuy` gold refund has hard cap; cannot chain

---

### Example E — Boss Joker
**Name:** Zabıta Slayer  
**Rarity:** Rare  
**Trigger:** `OnBossTurn`  
**Effect:** +10 DMG, this die's AP cost reduced by 1  
**Limit:** DMG bonus capped at ×2 normal damage; AP reduction once per boss turn  
**Archetype:** Boss Slayer  
**Notes:** Strong but only on 1 of 8 turns; does not trivialize

---

### Example F — Cursed Die Joker
**Name:** Blood Dice  
**Rarity:** Cursed  
**Trigger:** `OnRoll`  
**Effect:** +8 DMG  
**Condition:** Costs 2 gold per roll  
**Limit:** Gold payment mandatory; if gold < 2, effect does not fire  
**Archetype:** Risk/Curse, Gold Economy  
**Notes:** Powerful but drains economy; player must manage

---

## 11. Implementation Risks

| Risk | Severity | Mitigation |
|---|---|---|
| Infinite AP loop | Critical | `firedThisTurn` guard on all AP Jokers |
| Two Jokers creating emergent loop | High | Playtesting; cross-Joker interaction table |
| Joker slot UI not designed yet | Medium | Use placeholder socket indicator in Playtest UI |
| GP removal breaks existing runs | Low | GP system stays in code until v1.2 |
| Players confused by Joker vs. face buff | Medium | Clear taxonomy in UI tooltip |
| Economy Jokers trivializing shop | Medium | Gold cap per turn enforced in GameConstants |

---

## 12. First Integration Plan (v1.2 scope, not v1.1)

1. Add `JokerSlot jokerSlot` field to `DieData` ScriptableObject.
2. Create `DieJokerData : ScriptableObject` with trigger, effect, limit, rarity fields.
3. Extend `DamageResolver` to check joker triggers at correct pipeline points.
4. Add `firedThisTurn` reset to `TurnManager.OnTurnStart`.
5. Create 15–20 Joker ScriptableObjects from the approved card pool.
6. Add simple Joker display in Playtest UI drawer (die row → show socketed Joker name).
7. Add Joker offers to shop (2 Joker slots per market refresh, alongside face buffs).
8. Deprecate GP Market slot after integration test passes.

**v1.1 scope (this milestone):** Design only. No Unity code changes.
