# Content Taxonomy — OVER ROLL Card System

**Status:** v1.0 | 2026-05-18  
**Milestone:** v1.1 Content Factory

---

## 1. Card Types

| Type | Description | Max per run | Source |
|---|---|---|---|
| **Face Buff** | Attaches to a specific face slot on a die. Triggers when that face is rolled. Occupies 1 face slot capacity. | Limited by die capacity | Shop |
| **Die Joker** | Attaches to the die itself (Joker slot). Modifies die-level behavior. Does not occupy face slots. | 1 per die | Shop |
| **Economy Joker** | Subtype of Die Joker. Primarily affects gold, shop discounts, or market interactions. | 1 per die | Shop |
| **Boss Joker** | Subtype of Die Joker. Primarily fires on boss turns. Effects scale with boss difficulty. | 1 per die | Shop (rare) |
| **Risk/Curse Joker** | Subtype of Die Joker. Has a mandatory negative condition or drawback. Higher ceiling than standard Jokers. | 1 per die | Shop / Event |
| **Dice Upgrade** | (Future type) Permanently upgrades the die itself (capacity, sides, AP cost). Not in v1.1 scope. | 1 per die | Planned |

---

## 2. Rarities

| Rarity | Color | Shop frequency | Notes |
|---|---|---|---|
| **Common** | White/Gray | High (50%) | Reliable, straightforward effects. No conditions. |
| **Uncommon** | Green | Medium (30%) | Moderate synergy requirement. 1 condition. |
| **Rare** | Blue | Low (15%) | Strong conditional. Requires build commitment. |
| **Legendary** | Gold | Very rare (4%) | Build-defining. Hard limits required. Max 1 per run advisable. |
| **Cursed** | Red/Dark | Situational (1%) | Mandatory negative. No cost or discounted. High upside. |

---

## 3. Trigger Categories

### Roll Triggers
| Trigger | Description | Loop risk |
|---|---|---|
| `OnRoll` | Every roll of this die | Low |
| `OnFirstRoll` | Only the first roll of this die in a turn | Low |
| `OnReroll` | When this die is rerolled (not first) | Medium — no reroll grants allowed |
| `OnEven` | Rolled value is even | Low |
| `OnOdd` | Rolled value is odd | Low |
| `OnLowRoll` | Rolled value ≤ lower quartile | Low |
| `OnHighRoll` | Rolled value ≥ upper quartile | Low |
| `OnFaceRoll` | Rolled face matches specific tag condition | Low |

### AP / Turn Triggers
| Trigger | Description | Loop risk |
|---|---|---|
| `OnLastAP` | This roll was made with last AP | High — AP refund here = infinite loop |
| `OnTurnStart` | Beginning of player turn | Medium — gold/AP grants need cap |
| `OnTurnEnd` | End of player turn | Low |

### Outcome Triggers
| Trigger | Description | Loop risk |
|---|---|---|
| `OnTargetHit` | Damage total met or exceeded target | Low |
| `OnTargetMiss` | Turn ended with target not met | Low |
| `OnBossTurn` | Current turn is a boss turn (turn 8, 16…) | Low |

### Shop / Economy Triggers
| Trigger | Description | Loop risk |
|---|---|---|
| `OnShopBuy` | Any item purchased from the shop | High — gold refund here must be capped |

### Meta Triggers
| Trigger | Description | Loop risk |
|---|---|---|
| `OnEquip` | Joker socketed for the first time | None (one-time) |

---

## 4. Effect Categories

| Category | Effects | Notes |
|---|---|---|
| **Damage** | +X flat, +X%, +X per tag, ×multiplier | Multipliers need conditions |
| **AP** | +X AP, refund AP cost | MUST be once-per-turn |
| **Gold** | +X gold, refund purchase price | MUST have per-turn cap |
| **Reroll** | Grant free reroll | Once per turn; cannot chain |
| **Shop** | Discount %, reveal extra item, unlock offer | Capped at 25% discount |
| **Face manipulation** | Temp +X to face value, swap face tag | Duration-limited |
| **Dice scaling** | +X to all rolls of this die for N turns | Cap at 3 turns |
| **Boss interaction** | +X on boss turn, shield boss damage | Cap at ×2 normal DMG |
| **Risk/reward** | Conditional gain with mandatory downside | Downside must be real |
| **Conversion** | Gold → DMG, Reroll → AP | Once per turn |
| **Copy/Echo** | Copy one face buff's numeric bonus (once) | Never recursive, never self |

---

## 5. Build Archetypes

| Archetype | Core strategy | Key triggers | Risk level |
|---|---|---|---|
| **Low Roll** | Maximize value from low face results | OnLowRoll | Medium |
| **High Roll** | Maximize value from high face results | OnHighRoll | Low |
| **Odd** | Prefer odd-value faces | OnOdd | Low |
| **Even** | Prefer even-value faces | OnEven | Low |
| **Single Die** | Build around one powerful die | OnRoll, OnFirstRoll | Medium |
| **Many Dice** | Many cheap dice, high roll volume | OnRoll | Medium |
| **Boss Slayer** | Burst on boss turns | OnBossTurn | Low |
| **Gold Economy** | Maximize gold generation and shop efficiency | OnTurnStart, OnShopBuy | High |
| **AP Engine** | Generate or convert AP to extend rolls | OnFirstRoll, OnLastAP | Very High |
| **Reroll Control** | Chain rerolls to find ideal values | OnReroll | High |
| **Face Collector** | Stack many face buffs per die | OnFaceRoll | Low |
| **Risk/Curse** | Accept drawbacks for ceiling power | Mixed | Very High |
| **First Roll** | Front-load power onto the opening roll | OnFirstRoll | Low |
| **Last AP** | Reward spending final AP unit | OnLastAP | High |
| **Same Value** | Bonus when multiple dice show same value | OnRoll (cross-die) | Medium |
| **Different Dice** | Bonus for diversity in rolled values | OnRoll (cross-die) | Low |
| **Shop Build** | Economy and shop manipulation | OnShopBuy, OnTurnStart | High |

---

## 6. Risk Flags

| Flag | Meaning | Required mitigation |
|---|---|---|
| `InfiniteAPRisk` | Could create AP → roll → AP loop | `firedThisTurn` guard mandatory |
| `InfiniteGoldRisk` | Could create gold → buy → gold loop | Hard per-turn gold cap |
| `RerollAbuseRisk` | Reroll chain possible | Reroll grants locked to `OnFirstRoll` / `OnTurnStart` only |
| `BossTrivializationRisk` | Could trivialize boss turns | Cap at ×2 normal damage |
| `SelfTriggerRisk` | Effect could trigger the card itself | Explicit self-trigger guard required |
| `TooComplex` | Effect requires too many conditions to track | Simplify or reject |
| `UIBurden` | Effect requires UI state not currently available | Defer to future UI milestone |
| `EconomyBreak` | Breaks minimum gold cost rules | Enforce `minGold` floor from GameConstants |
| `ScalingTooFast` | Power grows unbounded over turns | Hard cap on scaling duration/magnitude |

---

## 7. Content Distribution Targets

| Type | Count | % of pool |
|---|---|---|
| Face Buff | 150 | 30% |
| Die Joker | 220 | 44% |
| Economy Joker | 50 | 10% |
| Boss Joker | 40 | 8% |
| Risk/Curse Joker | 40 | 8% |
| **Total** | **500** | **100%** |

### Rarity Distribution (approximate, across all types)
| Rarity | Target % |
|---|---|
| Common | 35% |
| Uncommon | 35% |
| Rare | 20% |
| Legendary | 7% |
| Cursed | 3% |

### Archetype Coverage Goal
Every archetype from Section 5 must have at minimum:
- 3 Common cards
- 2 Uncommon cards
- 1 Rare card
