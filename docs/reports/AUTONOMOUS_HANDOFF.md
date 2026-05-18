# OVER ROLL — Autonomous Handoff Document

Last updated: 2026-05-18  
Purpose: Allows any future session or agent to pick up without re-reading full history.

---

## Game Identity

**OVER ROLL** is a roguelike dice-builder. Players roll dice (D6, D8, D12, D20) using an AP economy to beat escalating damage targets. A boss cycle fires every 8 turns (Zabıta Baskını). Build-making centers on combining Face Buffs (attached to die faces) and Die Jokers (socketed into the die itself).

---

## Strategic Direction (as of v1.1)

**Owner decision:** Pivot from Global Passives to Die-Attached Jokers.  
**Core loop:** Dice + Face Buffs + Die Jokers + Shop + Boss Cycle.  
**UI work:** BLOCKED until owner go-ahead after v1.2 integration.  
**Content priority:** 500-card content factory → select first 30 → integrate.

---

## What Was Just Done (v1.1)

1. **Die Joker system designed** (`docs/design/die_joker_system.md`)
2. **Content taxonomy defined** (`docs/design/content_taxonomy.md`)
3. **Card schema defined** (`docs/design/card_candidate_schema.md`)
4. **500+ card candidates generated** (`content/generated/overroll_card_candidates.json`)
5. **HTML review tool created** (`tools/card-review/index.html`)
6. **Analysis script created** (`tools/card-review/analyze_cards.py`)
7. **Review pipeline documented** (`docs/design/content_review_pipeline.md`)
8. **Full report created** (`docs/reports/v110_content_factory_report.md`)

---

## What Must NOT Be Done Without Owner Gate

- Delete GlobalPassiveManager code
- Merge to main
- Tag a release
- Begin UI redesign work
- Integrate Jokers into Unity (v1.2 scope)

---

## Immediate Next Steps for v1.2

1. Owner reviews `docs/reports/v110_content_factory_report.md`
2. Studio reviews 500 card candidates in HTML tool
3. Run `analyze_cards.py` on approved pool
4. Select first 30 cards (balanced set)
5. Create `DieJokerData : ScriptableObject` in Unity
6. Add `JokerSlot` to `DieData`
7. Wire 15 Jokers into DamageResolver
8. Remove GlobalPassiveManager
9. Add Joker slot to Playtest UI drawer (text-only display)
10. Playtest session with new Joker builds

---

## Key Files Reference

| What | Where |
|---|---|
| Die Joker design | `docs/design/die_joker_system.md` |
| Taxonomy | `docs/design/content_taxonomy.md` |
| Card schema | `docs/design/card_candidate_schema.md` |
| Review pipeline | `docs/design/content_review_pipeline.md` |
| Card candidates | `content/generated/overroll_card_candidates.json` |
| Review tool | `tools/card-review/index.html` |
| Analysis script | `tools/card-review/analyze_cards.py` |
| v1.1 report | `docs/reports/v110_content_factory_report.md` |
| Existing GP design | `Assets/Docs/global_passive_design.md` (archive) |
| Existing buff design | `Assets/Docs/buff_expansion_design.md` |
| Existing face design | `Assets/Docs/face_system_design.md` |

---

## Anti-Loop Rules (enforced in all card design)

- AP effects: `firedThisTurn` guard, once per turn
- Gold effects: per-turn cap, max +3 per fire
- Reroll grants: only from `OnFirstRoll` or `OnTurnStart`
- Echo/Copy: never self, never recursive, numeric bonus only
- OnReroll cards: cannot grant rerolls
- OnLastAP cards: cannot grant AP (infinite loop)

---

## Source Budget Policy

Producer declares file reads. Current budget for v1.2 planning:
- `Assets/Scripts/Gameplay/GameConstants.cs`
- `Assets/Scripts/Data/RuntimeDataInitializer.cs`
- One buff/GP data ScriptableObject if needed
- No broad repo sweeps
