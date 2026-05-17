# Mistik Kiraathane

## v0.9.3 — Dice Roll Feedback
Date: 2026-05-17
Branch: studio/release-polish-v1
Status: Current — VISUAL REFRAME complete (Unity verification pending).

Three-column screen-based UI: persistent left info rail + dice column + 6 main screens. Post-roll color flash animation. Die rows show last roll result.

---

## v0.4.3 — Run Pacing, Survival & Recurring Boss Cycle
Date: 2026-05-15
Status: Superseded by v0.9.x release polish.

Transforms runs from fixed-length sprints into open-ended sessions with escalating recurring boss encounters.

Includes:
- AP raised: StartingAP 3→4, MaxAP 6→8, APPerTurn 3→4
- Target score curve replaced: smooth switch-table for T1-T17; exponential tail for T18+ (×1.18/turn)
- Boss turns every 8th turn (T8, T16, T24...): IsBossTurn(n) = n % 8 == 0
- BossManager recurring: ShouldActivateOnTurn uses IsBossTurn instead of one-time activateOnTurn check
- Boss goldReward 30→20; boss turn target score = midpoint(T±1) × 1.35
- Fixed Turn 10 run-end condition removed; runs are endless until death
- Boss turn fail: -2 health instead of -1
- Boss clear: +1 health if below max
- Boss activation telemetry: "⚔️ Boss turu: Tur N."
- EndRun loss message includes Tur: N

---

## v0.4.2 — Global Passive Balance Tuning
Date: 2026-05-15
Status: Superseded by v0.4.3.

Reduces early Global Passive snowball and restores early-game tension.

Includes:
- SingleDieStarter: +6 → +4
- LowFaceBoost: +3 → +2 (per roll)
- OddPreference: +5 → +4
- InventoryInvestor: max +5 → max +3
- Common GP prices raised: LowFaceBoost 35g, SingleDieStarter 38g, ThirdRollBonus 35g, RerollCoupon 35g
- Global Passive market gated: no offers on Turn 1; offers appear Turn 2+
- GP drawer Turn 1 UI: "Turn 2'de açılır."
- RerollCoupon behavior unchanged (-1 cost, min 1, no-stack with Rehin)
- No gameplay systems changed outside this patch

---

## v0.4.1.4 — Drawer Detail & Equip Flow Fix
Date: 2026-05-15
Status: Current milestone — UI PATCH.

Fixes three usability gaps in the drawer UI: detail card was hidden behind open drawers; buff detail was missing valid dice and equip instruction; equip flow had no buff-first guidance.

Includes:
- BuffDisplayHelper.GetValidDiceLabel(): "Any Die" / "D8+" / "D12+" / "D20 Only" from BuffData.minDiceType + d20Only
- BuffDisplayHelper.GetAttachInstruction(): Turkish step-by-step equip instruction per faceAttachRule
- PlaytestDetailPanel.ShowBuff(): two new lines — Geçerli Zar + Yerleştirme
- PlaytestDicePanel: compat hints on dice rows when buff selected (GetCompatHint uses CanFitOnDice, capacity, faceAttachRule)
- PlaytestUIRoot._drawerDetailPanel: second PlaytestDetailPanel in right 35% of drawer body; refreshed alongside main detailPanel
- BuildDrawerRoot(): body split into left 65% contentArea + right 35% drawerDetailRegion; LOG page full-width in bodyGo
- PlaytestInventoryPanel Durum: buff-first guidance ("Önce bir buff seçin." when nothing selected)

No gameplay logic changed.

---

## v0.4.1.3 — Playtest UI Drawer Layout
Date: 2026-05-15
Status: Current milestone — UI LAYOUT.

Replaces the always-visible stacked layout with a drawer/overlay system. Market, Inventory, Global Passives, Dice Shop, and Full Log now open as overlay drawers via bottom navigation buttons. Main screen shows only the dice panel, face grid, turn controls, detail card, and mini log.

Includes:
- DrawerPage enum (None/Market/Inventory/GlobalPassive/DiceShop/Log) in PlaytestUIRoot.cs
- BottomNav bar (full width, 50px) with 5 toggle buttons
- DrawerRoot overlay (0.25→1.0 x, above BottomNav/TopBar) with header title + [X] close button
- 5 drawer pages: each panel built once at startup inside its page; page shown/hidden via SetActive
- DiceShop page: 320px wrapper anchors shop content at the top of the drawer
- PlaytestLogPanel: maxLines constructor param (default 30); Build() fills parent entirely
- Mini log (maxLines=4) always visible in right column; full log (maxLines=200) in LOG drawer
- OnLogMessage appends to both log instances
- PlaytestDicePanel: removed 300px bottom clearance (DiceShop is no longer in left panel)
- Left panel expanded from 25% to 45% width; right panel from 35% to 55% width
- Center column removed entirely
- RefreshAll() only refreshes the active drawer panel; no unnecessary rebuilds
- CloseDrawer() called on new run
- qa_checklist.md: v0.4.1.3 drawer tests added
- roadmap.md: v0.4.1.3 entry added

No gameplay logic changed.

---

## v0.4.1.2 — Detail Card / Inspector UI Patch
Date: 2026-05-15
Status: Current milestone — UI PATCH.

Adds a shared detail card to the right panel. Clicking [?] on any market buff, GP offer, or owned GP shows its full description, stats, and risk info. Selecting a die, face, or inventory buff also populates the detail panel automatically.

Includes:
- PlaytestDetailPanel.cs (new): scrollable detail card; priority-ordered display logic
- Right panel split into 3 sections: Controls (65..100%), Detail (35..65%), Log (0..35%)
- [?] inspect buttons on market buff rows, GP offer rows, GP owned slot rows
- Market rows: simplified to 2 lines (removed shortEffect from row)
- Inventory rows: simplified to 1 line (removed shortEffect from row)
- GP offer rows: description removed from row (now in detail panel)
- Inspect state cleared on new run
- qa_checklist.md: v0.4.1.2 inspection test section added
- roadmap.md: v0.4.1.1 and v0.4.1.2 entries added

No gameplay code changed. No balance changed.

---

## v0.4.1.1 — Market Reroll Nerf
Date: 2026-05-15
Status: Current milestone — BALANCE PATCH.

Nerfs repeated rerolls within a turn and closes the Rehin + Coupon double-discount.

Includes:
- Reroll cost formula: `base + (rerollCount × 2)` (was `base + rerollCount`)
- Rehin Bileklik + Reroll Coupon no longer stack: single -1 discount total, min 1
- Description text updated for both items
- global_passive_design.md: Reroll Coupon entry updated (no-stack rule, risk row)
- qa_checklist.md: v0.4.1.1 test section added

---

## v0.4.1 — Global Passive Prototype Implementation
Date: 2026-05-15
Status: Current milestone — IMPLEMENTATION.

Implements the Global Passive system designed in v0.4. Adds 8 of 10 designed passives.
Final Roll Gambit and First Face Echo remain delayed.

Includes:
- GlobalPassiveData.cs (new): plain C# data class with Create() factory
- GlobalPassiveInstance.cs (new): runtime instance with SellValue property
- GlobalPassiveManager.cs (new): MonoBehaviour; market generation, buy/sell, 3 hook methods, 8 passive effects via switch
- PlaytestGlobalPassivePanel.cs (new): GP market offers + owned slots UI
- RunState.cs: ownedGlobalPassives, globalPassiveSlots (3), globalPassiveMarketOffers fields
- TurnState.cs: thirdRollBonusUsedThisTurn, oddPreferenceUsedThisTurn, evenRefundUsedThisTurn, rerollCouponUsedThisTurn, faceAttachedBuffIdsTriggeredThisTurn (HashSet) fields
- DamageResolver.cs: Steps 7 and 11 now populate faceAttachedBuffIdsTriggeredThisTurn for FaceCollector
- TurnManager.cs: GPM ref; ApplyOnTurnStart + GenerateMarketOffers at turn start; ApplyOnTurnEnd before target check
- MarketManager.cs: GPM ref; Reroll Coupon check in CurrentRerollCost (first reroll free when rerollCount==0)
- DiceManager.cs: GPM ref; ApplyOnAfterRoll hook after each non-echo roll
- GameManager.cs: globalPassiveManager field; allGlobalPassiveData field; Initialize updated
- SceneBootstrapper.cs: GlobalPassiveManager added as component; Initialize updated
- RuntimeDataInitializer.cs: CreateGlobalPassiveData() for all 8 passives
- PlaytestUIRoot.cs: layout adjusted (Market 0.50..1.0, GP Panel 0.30..0.50, Inventory 0..0.30)
- qa_checklist.md: v0.4.1 test matrix (GP1–GP5, 23 test steps)
- roadmap.md: v0.4.1 marked Done

8 Passives implemented:
- SingleDieStarter (Common, 30g): +6 if only 1 roll in turn
- ThirdRollBonus (Common, 30g): +5 on 3rd roll of turn
- LowFaceBoost (Common, 28g): +3 per roll of 1 or 2
- RerollCoupon (Common, 32g): first reroll per turn is free
- OddPreference (Uncommon, 45g): +5 on first odd roll of turn
- EvenRefund (Uncommon, 50g): +1 AP on first even roll of turn
- InventoryInvestor (Uncommon, 50g): +1g per 2 inventory buffs at turn start, max +5
- FaceCollector (Rare, 75g): +15 if 3+ distinct face-attached buffs fire this turn

Delayed to v0.4.2+:
- Final Roll Gambit (Rare, 80g): AP timing risk
- First Face Echo (Legendary, 110g): OnFaceTriggered hook not yet in pipeline

---

## v0.4 — Global Passive System Design
Date: 2026-05-15
Status: Superseded by v0.4.1.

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
