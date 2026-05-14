# Mistik Kiraathane

## v0.4 — Global Passive System Design
Date: 2026-05-15
Status: Current milestone — DESIGN ONLY. No gameplay code added.

Defines Global Passive as a second macro build layer above dice+buff.
Global Passives occupy their own slots, have their own market, and define run strategic identity.
No C# implementation in this milestone.

Includes:
- global_passive_design.md: full system design (14 locked rules, 13 hooks, 10 passive designs, data model, acceptance criteria, open questions)
- 10 Global Passive designs with full spec (4 Common, 3 Uncommon, 2 Rare, 1 Legendary)
- Recommended v0.4.1 implementation batch (8 safe, 2 delayed)
- roadmap.md updated: v0.4 replaced, v0.4.1 Planned added, Face Expansion deferred to Later

---

## v0.3.3.1 — Icon Layout Safety Patch
Date: 2026-05-14
Status: Current milestone — ICON LAYOUT FIX.

Reduces icon sizes and defers face grid icons to prevent UI clutter. No gameplay changes.

Includes:
- Market icons: 28px (was 36px)
- Inventory icons: 24px (was 36px)
- Dice row icons: 28px (was 36px)
- Face grid icons: deferred (text-only again)
- AddIconCell default size: 24f
- asset_manifest.md updated with deferral note

---

## v0.3.3 — Visual Placeholder & Asset Pipeline
Date: 2026-05-14
Status: Superseded by v0.3.3.1 — PLACEHOLDER ICON PIPELINE.

Adds runtime-generated placeholder icons to buff, dice, and face rows in Playtest UI. No gameplay math changed. No BuffData schema changed.

Includes:
- PlaytestIconProvider.cs (new): runtime Texture2D/Sprite generation; rarity/type color table; cache; fallback
- Market rows: buff icon at left (supplemental; text unchanged)
- Inventory rows: buff icon between select button and label
- Dice rows: dice icon between select button and info text
- Face grid: buff icon on occupied face rows
- PlaytestUIHelpers: AddIconCell() helper added
- Assets/Docs/asset_manifest.md: full placeholder pipeline documentation
- Assets/Art/Placeholders/ folder structure reserved for future PNGs
- QA checklist: v0.3.3 matrix (V1–V5, 37 test steps)

---

## v0.3.2 — Clarity & Readability Patch
Date: 2026-05-14
Status: Superseded by v0.3.3.

Structured buff display, readable equip flow, compatible-face highlight, log noise reduction. No gameplay math changed. No BuffData schema changed.

Includes:
- BuffDisplayHelper.cs (new): type, attach, trigger, effect, risk, restriction, compact-tag helpers
- Market rows: structured 3-line format with [Face]/[Passive] tags and one-line effect
- Inventory selected state: 5-line panel with Eylem + Durum status guidance
- Equip buttons: ZAR'A TAK / YUZE TAK / YUZDEN KALDIR
- Inventory rows: [Face: Any/Odd/Max...] instead of raw enum; [Passive] instead of ZAR LEVELI
- Face grid: compatible-face tint when face-aware buff selected; compact label (tags + state only)
- DamageLogEntry: +0 steps suppressed from rendered log
- PlaytestUIRoot: turn separator log line at turn start (turn > 1)
- QA checklist: v0.3.2 matrix (C1–C6, 42 test steps)

---

## v0.3.1.1 — Face System Log/Docs Cleanup
Date: 2026-05-14
Status: Superseded by v0.3.2.

Cleans up log and documentation issues found in v0.3.1 static verification.

Includes:
- DamageResolver: face-attached buffs that miss their face no longer populate triggeredBuffs; FireBuffTriggered deferred to confirmed-fire points
- BuffEffect_PeygamberDevesi: echo log message branches on face-aware vs die-level mode
- CHANGELOG.md, VERSION.md: corrected passive buff count from 14 to 19

No gameplay math changed. No balance changed.

---

## v0.3.1 — Face System Prototype Implementation
Date: 2026-05-14
Status: Superseded by v0.3.1.1.

Implements the face system designed in v0.3. Dice now have real face slots. Face-aware buffs attach to specific faces and trigger only when their face is rolled.

Includes:
- FaceTag enum and FaceAttachRule enum
- DieFaceSlot class with auto-assigned tags
- DiceInstance extended with face slots (auto-generated, defensive EnsureFacesInitialized)
- BuffData extended with isFaceAware and faceAttachRule
- BuffInstance extended with attachedFaceValue
- RollContext extended with rolledFace
- DamageResolver: face log per roll
- DiceManager: CanEquipBuffToFace, EquipBuffToFace, RemoveBuffFromFace; face-aware Kibrit/Ayna logic
- 6 face-aware buffs: Telve Buyusu, Cay Bardagi Kirigi, Iskambil As, Kibrit Kutusu, Ayna Kirigi, Peygamber Devesi
- 19 passive buffs unchanged
- PlaytestDicePanel: face grid with face selection
- PlaytestInventoryPanel: face equip/remove buttons
- QA checklist: v0.3.1 face system test matrix added

---

## v0.3 — Face System Prototype Design
Date: 2026-05-14
Status: Superseded by v0.3.1

This is a design and documentation milestone. The face system data model, equip flow, UI requirements, tag rules, buff conversion set, and acceptance criteria are defined in Assets/Docs/face_system_design.md. Implementation begins in v0.3.1.

Includes:
- face_system_design.md: full face system design document
- DieFaceSlot and FaceTag data model defined conceptually
- Face tag rules and Low/Mid/High ranges for all die types
- Attachment validation checklist (8 checks)
- Three trigger type categories: face-trigger, relation-trigger, passive die buff
- First face-aware buff conversion set: Telve Buyusu, Cay Bardagi Kirigi, Iskambil As, Kibrit Kutusu, Ayna Kirigi, Peygamber Devesi
- 14 buffs documented as remaining passive for now
- Double-trigger prevention rule documented
- New equip flow defined (select die -> select face -> select buff)
- Playtest UI face grid format defined
- Roll log format with face info defined
- 17 acceptance criteria for v0.3.1 defined
- roadmap.md updated with v0.3 complete and v0.3.1 planned

No gameplay code changed in this milestone.

---

## v0.2.2 — Buff Expansion Implementation
Date: 2026-05-09
Status: Superseded by v0.3.

Implements 10 new buffs designed in v0.2 / v0.2.1. Adds Uncommon rarity.

Includes:
- BuffRarity.Uncommon added
- 10 new buff scripts (Iskambil As, Cay Tabagi, Bozuk Para, Kibrit Kutusu, Kira Makbuzu, Teneke Tabla, Ayna Kirigi, Domino Sonu, Rehin Bileklik, Esnafin Defteri)
- New economy buff hooks (OnTurnStartEconomy, OnTurnEndEconomy) on BuffEffect base class
- DiceManager hooks for Teneke Tabla AP discount, Bozuk Para AP refund, Kibrit Kutusu penalty tracking, Ayna Kirigi pending modifier
- Market weights updated for Uncommon across all 4 levels
- Rehin Bileklik reroll discount in MarketManager
- QA checklist extended with new buff test matrix
- Zar Sandigi remains delayed

---

## v0.2.1 — Buff Expansion Design Revision
Date: 2026-05-09
Status: Superseded by v0.2.2

This is a documentation and design review milestone.
No buff scripts were added. No market or economy values were changed.
Implementation of the 9 approved buffs begins in v0.2.2.

Includes:
- Renamed Uzum Salkimi to Bozuk Para
- Cay Tabagi revised: first roll only
- Kibrit Kutusu revised: -5 gold penalty (was -2)
- Teneke Tabla revised: -1 AP cost on first roll (was 0 AP)
- Domino Sonu revised: additive +3 per prior die, max +9 (was multiplier)
- Kira Makbuzu: stack rule added (+3 first, +1 extras, max +6)
- Esnafin Defteri: inventory-only rule added (unequipped buffs only, no stack)
- Zar Sandigi marked DELAYED
- Rehin Bileklik added as replacement Rare candidate

---

## v0.2 — Buff Expansion Design
Date: 2026-05-09
Status: Superseded by v0.2.1

This is a documentation and design milestone.
No buff scripts were added. No market or economy values were changed.
Design reviewed and revised in v0.2.1. Implementation begins in v0.2.2.

Includes:
- buff_expansion_design.md: full buff expansion document
- 10 new buff designs (4 Common, 3 Uncommon, 2 Rare, 1 Legendary)
- Uncommon rarity proposed and documented
- All 15 existing buffs classified and prepared for face-system
- Buff role categories defined (Numerical, Behavior, Hybrid, Economy, AP, Defensive, Face-ready)
- Market weight proposals with Uncommon included
- Face-system trigger type classification for all new buffs

---

## v0.1.3 — Economy Access & Scaling Patch
Date: 2026-05-09
Status: Current build

Includes everything from v0.1.2, plus:
- Gold reward curve reduced and capped (Turn 1=15 through Turn 6+=30)
- Market shows 3 buff slots (Turns 1-16) or 4 buff slots (Turn 17+)
- Turn 1 market guarantee: 2 Common buffs, 1 affordable buff (3-slot)
- Market buff prices scale with turn, capped at x1.60 multiplier
- Scaled price stored per slot; base BuffData prices unchanged
- Dice prices unchanged, reroll scaling unchanged

---

## v0.1.2 — Economy Quick Patch
Date: 2026-05-09
Status: Superseded

Includes everything from v0.1.1, plus:
- Starting gold = 30
- Turn gold reward scales (Turn 1 = 20, +2/turn); temporary until act system
- Boss reward = 30 gold
- Dice prices: D6=15, D8=30, D12=50, D20=90
- Buff prices reduced (Common 15-20, Rare 26-40, Legendary 45-65)
- Market level-up costs: 15 / 25 / 40
- Reroll cost escalates per use within a turn, resets each turn
- Turn 1 market guarantees 2 Common buffs and 1 affordable buff

---

## v0.1.1 — Design Notes + Roadmap Lock
Date: 2026-05-09
Status: Documentation milestone

Includes everything from v0.1, plus:
- Assets/Docs/design_notes.md: full locked design document
- Assets/Docs/roadmap.md: versioned milestone roadmap
- CHANGELOG.md and VERSION.md updated

No gameplay code changed in this milestone.

---

## v0.1 — Core Loop Playtest Build
Date: 2026-05-08
Status: Playable prototype

Includes:
- Runtime boot
- Runtime data initialization
- Modular Playtest UI
- 4 dice types
- Buff buying
- Buff equip system
- Market
- Dice shop
- AP system
- Phase gating
- Roll / End Turn loop
- Combat log
- QA checklist
- Milestone map

Not fully verified yet:
- All 15 buff effects
- Zabita boss
- Legendary special flows
- Falcinin Kuresi choice UI
- Full balance
- Final UI polish
