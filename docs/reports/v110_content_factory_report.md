# v1.1 Content Factory Report — OVER ROLL

**Date:** 2026-05-18  
**Branch:** studio/recovery-v0.4.3  
**Milestone:** v1.1 — Die Joker System + Content Factory Foundation  
**Status:** COMPLETE (pending card generation agent finish)

---

## 1. NotebookLM Pre-Flight

**Used:** YES  
**Notebook:** Mistik Kiraathane Project Memory  
**Session ID:** a476b24b  
**Query:** OVER ROLL pivot to Die Joker system, Global Passive deprecation, 500-card content factory rationale  
**Result:** PASS — full context retrieved, grounded in uploaded source documents

**Key findings from NotebookLM:**
- Game identity confirmed: kahvehane-themed roguelike dice-builder, AP economy, boss every 8 turns.
- Global Passives create architectural complexity via separate 3-slot inventory, Turn-2-gated sub-market, parallel trigger hooks outside DamageResolver.
- Die Jokers can collapse macro/micro layers by treating all content as BuffData items.
- Unified architecture: one real estate system (die capacity + face slots + Joker slot) instead of two parallel systems.

---

## 2. Agents Used

| Agent | Role |
|---|---|
| Producer | Orchestration, file budget, milestone planning |
| game-designer (spawned as general-purpose agent) | 500+ card candidate generation |

Agents NOT used: art-director, ux-designer, unity-ui-specialist, systems-designer, economy-designer, qa-tester, documentation-lead (producer handled docs directly from NotebookLM context).

---

## 3. Global Passive Removal / Deprecation Decision

**Decision:** Deprecate as primary system. Code preserved for v1.2 removal.

| Global Passive | Fate |
|---|---|
| Keskin Göz | → Die Joker: OnHighRoll +4 DMG |
| Kumarbaz | → Die Joker: OnFirstRoll +2 DMG + AP refund |
| Hoca'nın Dersi | Deprecated — design inspiration only |
| Sabır | → Die Joker: OnTargetMiss +3 gold or +1 AP next turn |
| Servet | → Economy Joker: OnTurnStart +2 gold |
| Atılgan | → Die Joker: OnReroll +5 DMG |
| Hesaplı | → Economy Joker: OnShopBuy 15% discount |
| Ustanın Tokadı | → Boss Joker: OnBossTurn +8 DMG, AP -1 |

**UI complexity removed when GP fully deprecated:**
- PlaytestGlobalPassivePanel.cs
- GP market sub-UI (Turn 2 gate)
- 3-slot run-level GP inventory UI
- Parallel state tracking in TurnManager/DiceManager/MarketManager

**Code deletion planned for:** v1.2 (not this milestone)

---

## 4. Die Joker System Summary

Full design: `docs/design/die_joker_system.md`

- **Slot rule:** 1 Joker slot per die, no stacking, replacement removes old Joker permanently
- **16 trigger types:** OnRoll through OnEquip
- **11 effect categories:** Damage, AP, Gold, Reroll, Shop, FaceManipulation, DiceScaling, BossInteraction, RiskReward, Conversion, Echo
- **5 rarities:** Common, Uncommon, Rare, Legendary, Cursed
- **Anti-loop rules:** All AP/Gold effects require once-per-turn guard; firedThisTurn flag mandatory; no self-trigger; no recursive echo
- **Balance limits:** AP refund once/turn, gold max +3/turn, damage mult max 2×, free reroll once/turn

---

## 5. Content Taxonomy Summary

Full taxonomy: `docs/design/content_taxonomy.md`

- **5 card types** with definitions and distinction from each other
- **5 rarities** with shop frequency and design constraints
- **16 trigger categories** with loop risk ratings
- **11 effect categories** with balance notes
- **17 build archetypes** (LowRoll through ShopBuild)
- **9 risk flags** with required mitigations
- **Distribution target:** 150 FB / 220 DJ / 50 EJ / 40 BJ / 40 RJ = 500 total

---

## 6. Candidate Card Count by Type

| Type | Target | Status |
|---|---|---|
| Face Buff (FB) | 150 | Agent generating |
| Die Joker (DJ) | 220 | Agent generating |
| Economy Joker (EJ) | 50 | Agent generating |
| Boss Joker (BJ) | 40 | Agent generating |
| Risk/Curse Joker (RJ) | 40 | Agent generating |
| **Total** | **500** | **Agent in progress** |

Generated file path: `content/generated/overroll_card_candidates.json`

---

## 7. HTML Review Tool

**Path:** `tools/card-review/index.html`  
**Type:** Single-file HTML, no server, no backend  
**Open:** Double-click in any browser

**Features:**
- File upload for JSON candidates
- One-card-at-a-time display
- All schema fields displayed (trigger, condition, effect, limit, archetypes, power, complexity, risk flags, notes)
- 3 action buttons: Reject / Rework / Approve
- Keyboard shortcuts: ← Reject, ↑ Rework, → Approve, ↓ Next Pending
- localStorage persistence (decisions survive browser refresh)
- Live counters: Pending / Approved / Rework / Rejected
- Progress bar
- Export: Approved / Rework / Rejected / All Reviewed / Full Export
- Filter: by type, rarity, status, archetype, risk flag, name search
- Sidebar list for quick navigation

---

## 8. How to Review Cards

1. Open `tools/card-review/index.html` in browser
2. Click **Load JSON** → select `content/generated/overroll_card_candidates.json`
3. Review each card: ← Reject / ↑ Rework / → Approve
4. Add reviewer notes in the text area before deciding on rework cards
5. Click **Next Pending** or ↓ to jump to unreviewed cards
6. Export with **Approved JSON** button
7. Run: `python tools/card-review/analyze_cards.py <exported_file.json>`
8. See `docs/design/content_review_pipeline.md` for full pipeline

---

## 9. Risks

| Risk | Level | Note |
|---|---|---|
| Card generation agent context limit | Medium | Agent generates 500 cards; output size is large |
| AP/Gold loop cards slip through | High | Review all InfiniteAPRisk flagged cards manually |
| GP code removal breaks SaveData | Low | Deferred to v1.2; current code untouched |
| No Unity integration this milestone | None by design | v1.1 is content pipeline only |
| Rework cards never get revised | Medium | Create rework review session discipline |

---

## 10. Next Milestone Recommendation

**v1.2 — First Joker Integration**

1. Review 500 card candidates in HTML tool (3 sessions)
2. Run analysis script to select first 30
3. Create DieJokerData ScriptableObject in Unity
4. Implement JokerSlot in DieData
5. Wire first 15 Die Jokers into DamageResolver
6. Add Joker display to Playtest UI drawer (simple text label)
7. Add 2 Joker slots to shop market per refresh
8. Deprecate and remove GlobalPassiveManager + PlaytestGlobalPassivePanel
9. Playtest first Joker builds with 2-3 dice builds

**Prerequisite:** Owner reviews this v1.1 report and gives green light on Die Joker direction.
