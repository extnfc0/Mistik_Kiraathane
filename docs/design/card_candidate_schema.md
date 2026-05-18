# Card Candidate Schema — OVER ROLL Content Factory

**Status:** v1.0 | 2026-05-18  
**Milestone:** v1.1 Content Factory

---

## Overview

Every generated card candidate is a JSON object in the `overroll_card_candidates.json` array. This schema is used by:
- The content generation pipeline
- The HTML card review tool (`tools/card-review/index.html`)
- The analysis script (`tools/card-review/analyze_cards.py`)
- Future Unity integration pipeline

---

## Full Field Reference

```json
{
  "id": "string — unique identifier, format: FB_001 / DJ_001 / EJ_001 / BJ_001 / RJ_001",

  "name": "string — player-facing English card name, max 4 words",

  "type": "string — enum: FaceBuff | DieJoker | EconomyJoker | BossJoker | RiskJoker",

  "subtype": "string — optional subtype, e.g. 'Odd', 'High', 'Reroll', 'Economy', 'Boss', 'Curse'",

  "rarity": "string — enum: Common | Uncommon | Rare | Legendary | Cursed",

  "shortText": "string — player-facing card text, max 15 words, plain English",

  "longText": "string — extended flavor/rules text if needed, max 30 words",

  "trigger": "string — from taxonomy trigger list: OnRoll | OnFirstRoll | OnReroll | OnEven | OnOdd | OnLowRoll | OnHighRoll | OnFaceRoll | OnLastAP | OnTurnStart | OnTurnEnd | OnTargetHit | OnTargetMiss | OnBossTurn | OnShopBuy | OnEquip",

  "condition": "string — additional condition beyond trigger, or 'None'",

  "effect": {
    "type": "string — enum: Damage | AP | Gold | Reroll | Shop | FaceManipulation | DiceScaling | BossInteraction | RiskReward | Conversion | Echo",
    "value": "number or string — effect magnitude (e.g. 5 or '2x' or '+10%')",
    "unit": "string — DMG | AP | Gold | Reroll | Percent | Turns",
    "secondary": "object or null — second effect if card is dual-effect: { type, value, unit }"
  },

  "limit": "string — anti-loop constraint, e.g. 'Once per turn' | 'First time only' | 'Once per boss turn' | 'Max 3 stacks' | 'None'",

  "validDice": "array of strings — dice this card can attach to: ['D6','D8','D12','D20'] or ['Any']",

  "validFaces": "array of strings — face tags required for attachment (Face Buffs only): ['Odd','Even','Min','Max','Low','High','Any'] or ['N/A'] for Jokers",

  "tags": ["array of strings — searchable tags for filtering, e.g. 'damage', 'ap', 'first-roll', 'high-roll'"],

  "buildArchetypes": ["array of strings — from taxonomy archetype list, e.g. 'HighRoll', 'APEngine'"],

  "synergyTags": ["array of strings — card names or tag categories that synergize well"],

  "antiSynergyTags": ["array of strings — card names or tag categories that conflict"],

  "estimatedPower": "integer 1-5 — 1=weak, 3=balanced, 5=overpowered without limits",

  "complexity": "integer 1-5 — 1=simple constant, 5=multi-condition state tracking",

  "triggerFrequency": "string — enum: Always | Often | Sometimes | Rarely | Once",

  "riskFlags": ["array of strings — from risk flag list, or empty array"],

  "balanceNotes": "string — designer note on why power/limits are set as they are",

  "implementationNotes": "string — technical notes for the programmer, or 'Standard'",

  "reviewStatus": "string — enum: pending | approved | rework | rejected",

  "reviewerNotes": "string — reviewer comment after review, or empty string"
}
```

---

## ID Format

| Type | Prefix | Example |
|---|---|---|
| Face Buff | `FB_` | `FB_001` |
| Die Joker | `DJ_` | `DJ_001` |
| Economy Joker | `EJ_` | `EJ_001` |
| Boss Joker | `BJ_` | `BJ_001` |
| Risk/Curse Joker | `RJ_` | `RJ_001` |

IDs are sequential within each type prefix.

---

## Validation Rules

A card candidate is valid if:
1. `id` is unique in the file.
2. `type` is one of the 5 allowed types.
3. `rarity` is one of the 5 allowed rarities.
4. `trigger` is from the approved trigger list.
5. `estimatedPower` is between 1 and 5.
6. `complexity` is between 1 and 5.
7. `riskFlags` is present (even if empty array).
8. `reviewStatus` is `pending` on generation.
9. Cards with `estimatedPower >= 4` must have a non-None `limit`.
10. Cards with any `InfiniteAPRisk` flag must have `limit` containing "once per turn".

---

## Minimal Example

```json
{
  "id": "DJ_001",
  "name": "Steady Hand",
  "type": "DieJoker",
  "subtype": "Damage",
  "rarity": "Common",
  "shortText": "+2 DMG every time you roll this die.",
  "longText": "",
  "trigger": "OnRoll",
  "condition": "None",
  "effect": { "type": "Damage", "value": 2, "unit": "DMG", "secondary": null },
  "limit": "None",
  "validDice": ["Any"],
  "validFaces": ["N/A"],
  "tags": ["damage", "always-on", "simple"],
  "buildArchetypes": ["ManyDice", "HighRoll"],
  "synergyTags": ["damage-face-buffs"],
  "antiSynergyTags": [],
  "estimatedPower": 2,
  "complexity": 1,
  "triggerFrequency": "Always",
  "riskFlags": [],
  "balanceNotes": "Always-on +2 DMG is reliable but not dominant. Fine as Common.",
  "implementationNotes": "Standard OnRoll hook in DamageResolver.",
  "reviewStatus": "pending",
  "reviewerNotes": ""
}
```
