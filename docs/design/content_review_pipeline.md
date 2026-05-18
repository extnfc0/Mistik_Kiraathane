# Content Review Pipeline — OVER ROLL v1.1

**Status:** v1.0 | 2026-05-18  
**Milestone:** v1.1 Content Factory

---

## Overview

The content review pipeline is the process for evaluating 500+ generated card candidates and selecting a first integration set of ~30 cards for Unity implementation in v1.2.

---

## Step 1: Load Candidates into the HTML Review Tool

1. Open `tools/card-review/index.html` in any modern browser (Chrome, Firefox, Edge).
   - Double-click the file, or drag it into a browser window.
   - No server required. No internet required.
2. Click **Load JSON**.
3. Navigate to `content/generated/overroll_card_candidates.json` and open it.
4. All 500 cards load instantly. Decisions are saved in browser localStorage automatically.

---

## Step 2: Review Cards

### Keyboard Shortcuts
| Key | Action |
|---|---|
| `→` Arrow | **Approve** current card, advance to next |
| `↑` Arrow | **Rework** current card, advance to next |
| `←` Arrow | **Reject** current card, advance to next |
| `↓` Arrow | Jump to next **pending** card |

### Decision Guidelines

**Approve** if:
- Effect is clear and implementable in current engine.
- No unchecked infinite loop risk.
- estimatedPower 1–3 for Common/Uncommon, up to 4 with a clear limit for Rare/Legendary.
- Fits at least one build archetype cleanly.
- Text is player-readable in 15 words or fewer.

**Rework** if:
- Concept is good but effect text is unclear.
- Power is too high without a clear limit.
- Has a risk flag that needs addressing.
- Archetype fit is weak but fixable.

**Reject** if:
- Effect duplicates another card too closely.
- Requires a system not currently planned.
- Vague or unimplementable effect.
- Creates clear infinite loop with no apparent fix.
- Mentions systems that were deprecated.

### Filter-Assisted Review
Use the dropdown filters to review by type, rarity, or risk flag:
- Review all `InfiniteAPRisk` flagged cards first — they need careful limit checks.
- Review `Legendary` cards separately — verify each has a meaningful limit.
- Review `RiskJoker` types together to ensure drawbacks are real, not trivial.

### Adding Notes
The **Reviewer Notes** textarea under each card saves with your decision. Add notes for rework cards explaining what needs to change.

---

## Step 3: Export Reviewed Cards

After reviewing a session:

1. Click **Approved JSON** to export all approved cards.
2. Click **Rework JSON** to export cards that need revision.
3. Click **Rejected JSON** to export rejected cards (for audit trail).
4. Click **All Reviewed** to export all non-pending cards.

Exported files use the naming pattern: `overroll_cards_approved_YYYY-MM-DD.json`

Save exports to: `content/reviewed/`

---

## Step 4: Analyze the Approved Card Pool

Run the analysis script after each major review session:

```bash
python tools/card-review/analyze_cards.py content/reviewed/overroll_cards_approved_YYYY-MM-DD.json
```

The script outputs:
- Rarity distribution
- Type distribution
- Archetype coverage (flags missing archetypes)
- Power distribution
- Complexity distribution
- Risk flag count
- Top 30 candidates for Unity integration (balanced set)

### Target for integration readiness:
- At least 90 approved cards.
- All 17 build archetypes covered (≥3 cards each).
- No `InfiniteAPRisk` or `InfiniteGoldRisk` cards without confirmed limits.
- Power distribution: ~40% at level 2, ~30% at level 3, ≤15% at level 4.

---

## Step 5: Choose First 30 Cards for Unity Integration

The analysis script recommends a balanced first-30 set automatically using these rules:
- estimatedPower between 2 and 3
- complexity ≤ 2
- No risk flags
- Balanced across types (approx. 10 FaceBuff / 10 DieJoker / 4 EconJoker / 3 BossJoker / 3 RiskJoker)

### Manual override criteria:
- Prefer cards that use trigger types already wired in the engine (`OnRoll`, `OnFirstRoll`, `OnEven`, `OnOdd`).
- Prefer cards with `implementationNotes: "Standard"`.
- Include at least 2 cards per archetype in the first 30.
- Include at least 1 Legendary and 1 Cursed card to validate rarity systems.

---

## Step 6: Avoid Broken Builds

Before handing the first-30 list to the gameplay programmer:

1. Check for pair conflicts: Can any two cards from the list create an infinite loop when on the same die?
2. Check economy floor: Does any combination let the player reduce all costs to 0?
3. Check boss trivialization: Can any combination deal 100+ DMG on a boss turn without spend?
4. Run a paper simulation: Pick 3 dice, attach the most powerful cards from the list, simulate 8 turns mentally.

If any broken combination is found, replace the offending card with the next-best safe candidate.

---

## Review Cadence

| Session | Goal | Duration |
|---|---|---|
| Session 1 | Review all 500 pending by type (Face Buffs → Die Jokers → others) | 2-3 hours |
| Session 2 | Process rework cards, revise rejected if needed | 1 hour |
| Session 3 | Run analysis, select final first-30, hand off to programmer | 30 min |

---

## File Locations

| File | Purpose |
|---|---|
| `content/generated/overroll_card_candidates.json` | Source of truth: all 500 candidates |
| `content/reviewed/` | Session exports (create this directory) |
| `tools/card-review/index.html` | Review tool — open in browser |
| `tools/card-review/analyze_cards.py` | Analysis script |
| `docs/design/card_candidate_schema.md` | Field reference |
| `docs/design/die_joker_system.md` | Design rules |
| `docs/design/content_taxonomy.md` | Archetype/rarity/trigger reference |
