# Mistik Kiraathane Roadmap

---

## v0.1 — Core Loop Playtest Build
**Status: Done**

Includes:
- Runtime boot
- Modular Playtest UI
- Dice / market / inventory / equip
- AP / phase gating
- Roll / end turn loop
- Log
- Docs: milestone map, QA checklist

---

## v0.1.1 — Design Notes + Roadmap Lock
**Status: Current documentation milestone**

Goals:
- Lock design decisions from user answers
- Create design_notes.md
- Create roadmap.md
- Update CHANGELOG.md and VERSION.md
- No gameplay code changes

---

## v0.1.2 — Economy Quick Patch
**Status: Done**

Goals:
- Starting gold adjustment
- Buff price reduction (~40% from current feel)
- Dice price adjustment (separate from buff prices)
- Turn gold reward adjustment
- Boss reward updated to +30 gold
- First market guaranteed cheap / common buff
- Reroll starts at 1 gold per act, increases by +1 per reroll within act

---

## v0.1.3 — Economy Access & Scaling Patch
**Status: Done**

Goals:
- Gold reward curve reduced and capped (Turn 1=15, Turn 6+=30)
- Dynamic market slot count: 3 slots in Turns 1-16, 4 slots in Turn 17+
- Turn 1 market guarantee adapted to 3-slot layout
- Market buff prices scale per turn (x1.00 to x1.60 cap)
- Scaled price stored per MarketSlot; base BuffData prices unchanged
- Dice prices and reroll scaling unchanged
- Temporary measure until act-based economy in v0.2.1

---

## v0.2 — Buff Expansion Design
**Status: Done**

Goals:
- Decide whether Uncommon rarity is officially added (recommendation: yes)
- Expand buff pool design to 25 total (15 existing + 10 new)
- New buff breakdown: 4 Common, 3 Uncommon, 2 Rare, 1 Legendary
- Define buff type distribution: Numerical / Behavior / Hybrid / Economy / AP / Defensive / Face-ready
- Prepare all buffs for future face system integration

Completed in this milestone:
- Created Assets/Docs/buff_expansion_design.md
- All 15 existing buffs classified by role and face direction
- 10 new buffs fully designed with current and future face effects
- Proposed Uncommon rarity tier with market weight recommendations
- Face-system trigger types documented for each new buff
- Implementation steps outlined for v0.2.2

Design reviewed and revised in v0.2.1.

---

## v0.2.1 — Buff Expansion Design Revision
**Status: Done — documentation only**

Goals:
- Review all 10 proposed buffs from v0.2 for balance and feasibility
- Revise mechanics where needed before implementation
- Update buff_expansion_design.md with final designs

Completed in this milestone:
- Renamed Uzum Salkimi to Bozuk Para
- Revised Cay Tabagi: first roll only (not all rolls)
- Revised Kibrit Kutusu: gold penalty increased from -2 to -5 on failed turn
- Revised Teneke Tabla: first roll costs 1 less AP (not 0 AP)
- Revised Domino Sonu: additive +3 per prior die, max +9 (not a multiplier)
- Added stack rules for Kira Makbuzu (+3 first, +1 extras, max +6)
- Added inventory-only rule for Esnafin Defteri (unequipped buffs only, no stack)
- Marked Zar Sandigi as DELAYED; added Rehin Bileklik as replacement Rare candidate

No gameplay code changed.

---

## v0.2.2 — Buff Implementation
**Status: Done**

Completed:
- Added BuffRarity.Uncommon to enum
- Implemented 10 new buffs (Zar Sandigi still delayed): Iskambil As, Cay Tabagi, Bozuk Para, Kibrit Kutusu, Kira Makbuzu, Teneke Tabla, Ayna Kirigi, Domino Sonu, Rehin Bileklik, Esnafin Defteri
- Created 10 BuffEffect_*.cs scripts
- Added new hooks: OnTurnStartEconomy, OnTurnEndEconomy on BuffEffect base class
- Added DiceManager hooks for Teneke Tabla (AP cost), Bozuk Para (AP refund), Kibrit Kutusu (penalty flag), Ayna Kirigi (pending modifier)
- Updated market rarity weights (Common/Uncommon/Rare/Legendary per level)
- Updated RuntimeDataInitializer with all new BuffData entries
- Updated QA checklist with new buff test matrix

---

## v0.2.3 — Act / Economy Progression
**Status: Planned**

Goals:
- Endless mode act loop
- 7 normal turns + 1 boss turn per act
- Act counter display
- Act transition: health refresh, AP refill, market level persists, economy curve resets
- Reroll cost escalates within act (resets each act)
- Boss reward and act reward flow

---

## v0.3 — Face System Prototype Design
**Status: Design document created — implementation pending**

Goals:
- Define face data model (DieFaceSlot, FaceTag, DiceInstance extension)
- Define face tags and Low/Mid/High ranges per die type
- Define face equip flow (select die -> select face -> select buff)
- Define Playtest UI face grid requirements
- Define first face-aware buff conversion set (6 buffs)
- No gameplay code changed

Completed in this milestone:
- Created Assets/Docs/face_system_design.md
- Locked face slot counts (D6=6, D8=8, D12=12, D20=20)
- Defined DieFaceSlot fields and FaceTag enum
- Defined tag assignment rules and range tables
- Defined attachment validation checklist (8 checks)
- Defined three trigger types: face-trigger, relation-trigger, passive die buff
- Selected 6 buffs for first face-aware conversion
- Defined 14 buffs to remain passive for now
- Defined double-trigger prevention rule
- Defined Playtest UI face grid format
- Defined roll log format with face info
- Listed v0.3.1 backend implementation scope
- Defined 17 acceptance criteria for v0.3.1

---

## v0.3.2 — Clarity & Readability Patch
**Status: Done**

Goals:
- Structured buff display helper (type, attach rule, trigger, effect, risk labels)
- Market row compact structured format
- Inventory selected state panel (5 lines: die, face, buff, action, status)
- Equip button clarity: ZAR'A TAK / YUZE TAK / YUZDEN KALDIR
- Compatible-face visual highlight in face grid
- Roll log noise reduction (+0 steps suppressed)
- Turn separator in log
- QA checklist v0.3.2 matrix added

No gameplay math changed. No BuffData schema changed.

---

## v0.3.1 — Face System Prototype Implementation
**Status: Done**

Implemented:
- FaceTag enum (Odd, Even, Low, Mid, High, Max, Min)
- FaceAttachRule enum (AnyFace, OddFaceOnly, EvenFaceOnly, MaxFaceOnly, LowFaceOnly, HighFaceOnly)
- DieFaceSlot class (faceValue, tags, attachedBuff, isLocked, lockedReason; auto-generates tags)
- DiceInstance: faces list, GenerateFaces(), EnsureFacesInitialized(), GetFace()
- BuffData: isFaceAware, faceAttachRule fields; updated Create() factory
- BuffInstance: attachedFaceValue field (-1 = die-level, >= 1 = face-attached)
- RollContext: rolledFace field (set by DamageResolver after raw roll)
- DamageResolver: sets ctx.rolledFace, logs rolled face and face buff info
- DiceManager: CanEquipBuffToFace (8-check validation), EquipBuffToFace, RemoveBuffFromFace; face-aware Kibrit/Ayna logic
- 6 buffs converted to face-aware: Telve Buyusu, Cay Bardagi Kirigi, Iskambil As, Kibrit Kutusu, Ayna Kirigi, Peygamber Devesi
- Passive buffs (14) remain die-level; old equip flow preserved
- RuntimeDataInitializer: isFaceAware + faceAttachRule set for all 6 converted buffs
- PlaytestDicePanel: face grid below selected die, face selection
- PlaytestInventoryPanel: face equip button, remove from face button, 3-line selection display
- PlaytestUIRoot: selectedFace state, SelectFace callback, face equip/remove callbacks

---

## v0.3.3 — Visual Placeholder & Asset Pipeline
**Status: Done**

Goals:
- Add lightweight placeholder icon pipeline for buffs, dice, and faces.
- Improve recognition in Playtest UI without changing gameplay.
- Document the visual asset strategy for future real-art replacement.

Completed:
- Created PlaytestIconProvider.cs: runtime Sprite generation from solid-color Texture2D.
- Icons keyed by (rarity, isFaceAware, hasRisk) for buffs; by maxValue for dice.
- All icons cached; no regeneration per frame.
- Fallback icons always return valid Sprite (never null).
- Market rows: buff icon displayed at left of each slot.
- Inventory rows: buff icon displayed between [SEC] button and label.
- Dice rows: dice icon displayed between [SEC] button and info text.
- Face grid: buff icon displayed on occupied face rows.
- Added AddIconCell() helper to PlaytestUIHelpers.
- Created Assets/Docs/asset_manifest.md: full placeholder pipeline documentation.
- Created Assets/Art/Placeholders/ folder structure (empty, reserved for future PNGs).
- Updated QA checklist with v0.3.3 test matrix (V1–V5).

No gameplay math changed. No BuffData schema changed. No economy values changed.
Text-only fallback preserved in all panels.

---

## v0.4 — Global Passive System Design
**Status: Design document created — implementation pending**

Goals:
- Define Global Passive as a second build layer above dice+buff.
- Lock slot rules, market rules, rarity, pricing, and sell behavior.
- Design first 10 Global Passives with mechanical coverage.
- Define data model and hook types for v0.4.1 implementation.
- No gameplay code added in this milestone.

Completed:
- Created Assets/Docs/global_passive_design.md.
- Locked 14 design rules (slots, market, sell, rarity, duplicates, etc.).
- Defined full hook catalog (13 hooks); scoped first implementation to 6 safe hooks.
- Proposed rarity price bands and market weights per level.
- Designed 10 Global Passives: 4 Common, 3 Uncommon, 2 Rare, 1 Legendary.
- Recommended first implementation batch (8 passives) and 2 delayed.
- Defined data model: GlobalPassiveData, GlobalPassiveInstance, GlobalPassiveManager.
- Listed 15 v0.4.1 implementation tasks and 13 acceptance criteria.
- Documented 8 open questions.

No gameplay code changed.

---

## v0.4.1 — Global Passive Prototype Implementation
**Status: Done**

Implemented:
- GlobalPassiveData, GlobalPassiveInstance, GlobalPassiveManager (new files).
- 3 GP slots; 2 market offers per turn; buy/sell at 50% sell price.
- Hook integration: ApplyOnTurnStart (TurnManager), ApplyOnAfterRoll (DiceManager), ApplyOnTurnEnd (TurnManager).
- Reroll Coupon: free first reroll via MarketManager.CurrentRerollCost check.
- FaceCollector: tracks unique face-attached buff triggers via new TurnState.faceAttachedBuffIdsTriggeredThisTurn.
- PlaytestGlobalPassivePanel: compact center-column panel (y=0.30..0.50).
- Layout adjusted: Market (0.50..1.0), GP Panel (0.30..0.50), Inventory (0..0.30).
- 8 passives live: SingleDieStarter, ThirdRollBonus, LowFaceBoost, RerollCoupon, OddPreference, EvenRefund, InventoryInvestor, FaceCollector.

Delayed to v0.4.2+:
- Final Roll Gambit (Rare, 80g): AP timing risk.
- First Face Echo (Legendary, 110g): OnFaceTriggered hook not in pipeline.

---

## v0.4.1.1 — Market Reroll Nerf
**Status: Done**

Implemented:
- Reroll cost formula changed to `base + (rerollCount × 2)`.
- Rehin Bileklik + Reroll Coupon no longer stack: single combined -1 discount, min cost 1.
- Description strings updated for both items.
- global_passive_design.md Reroll Coupon entry updated.

---

## v0.4.2 — Global Passive Balance Tuning
**Status: Done**

Implemented:
- SingleDieStarter: +6 → +4.
- LowFaceBoost: +3 → +2 per roll.
- OddPreference: +5 → +4.
- InventoryInvestor: cap +5 → +3.
- Common GP prices increased (LowFaceBoost 35g, SingleDieStarter 38g, ThirdRollBonus 35g, RerollCoupon 35g).
- Global Passive market gated until Turn 2.
- RerollCoupon behavior unchanged.
- No non-balance code changed.

---

## v0.4.1.4 — Drawer Detail & Equip Flow Fix
**Status: Done**

Implemented:
- BuffDisplayHelper: GetValidDiceLabel() and GetAttachInstruction() added.
- PlaytestDetailPanel.ShowBuff(): Geçerli Zar + Yerleştirme lines added.
- PlaytestDicePanel: GetCompatHint() per dice row when buff selected.
- PlaytestUIRoot: _drawerDetailPanel (second detail panel) in right 35% of drawer body.
- BuildDrawerRoot(): contentArea (left 65%) + drawerDetailRegion (right 35%); LOG page full-width.
- PlaytestInventoryPanel: Durum reordered to buff-first guidance.

No gameplay changes.

---

## v0.4.1.3 — Playtest UI Drawer Layout
**Status: Done**

Implemented:
- DrawerPage enum + BottomNav bar (5 toggle buttons).
- DrawerRoot overlay with header + [X] close button.
- Market, Inventory, Global Passives, Dice Shop, Full Log moved into drawer pages.
- DicePanel 300px clearance removed; full height restored.
- Left panel: 25%→45%; right panel: 35%→55%. Center column removed.
- Mini log (4 lines) always visible; full log (200 lines) in LOG drawer.
- PlaytestLogPanel: maxLines param; Build() fills parent region.
- No gameplay changes.

---

## v0.4.1.2 — Detail Card / Inspector UI Patch
**Status: Done**

Implemented:
- PlaytestDetailPanel.cs (new): scrollable detail card in the right panel (y=0.35..0.65).
- Right panel split from 2 sections to 3: Controls (0.65..1.0), Detail (0.35..0.65), Log (0..0.35).
- Detail priority: inspected market buff > selected inventory buff > inspected owned GP > inspected GP offer > selected face > selected die > empty.
- [?] inspect buttons added to market buff rows, GP offer rows, GP owned slot rows.
- Market rows simplified from 3 lines to 2 lines (shortEffect removed; visible in detail panel).
- Inventory rows simplified from 2 lines to 1 line (shortEffect removed).
- GP offer rows simplified (description removed; visible in detail panel).
- Inspect state (market buff, GP offer, owned GP) cleared on new run.
- No gameplay changes.

---

## v0.4.3 — Run Pacing, Survival & Recurring Boss Cycle
**Status: Done**

Implemented:
- AP raised: StartingAP 3→4, MaxAP 6→8, APPerTurn 3→4.
- TargetScores[] array removed. Replaced with GetNormalTargetScore (switch T1-T17 + exponential tail for T18+), GetBossTargetScore (midpoint × 1.35), GetTargetScore (dispatch).
- IsBossTurn(turn) added: true for turn % 8 == 0.
- BossManager.ShouldActivateOnTurn: recurring check via IsBossTurn instead of one-time activateOnTurn threshold.
- RuntimeDataInitializer: BossData activateOnTurn 3→8, goldReward 30→20.
- TurnManager: fixed Turn 10 run-end removed (endless mode). Boss fail: -2 health (vs -1 on normal turns). Boss clear: "Boss temizlendi!" + heal +1. Boss activation telemetry log. EndRun loss message includes turn number.

---

## v0.5 — Boss + Greed Systems
**Status: Planned**

Goals:
- Boss as single-turn act-end bar mechanic
- Zabita Baskini clarity and polish
- Sealed buff visibility
- Boss failure handling (potentially run-ending; protection buffs may save run)
- Greed prototype: debt / interest, cursed buffs, market gambling (escalating rerolls), boss deal

---

## Later (No version assigned yet)

- Face System Expansion: extend to D8/D12/D20; attachment types (Normal, Cursed, Polished, Golden, Sticky); sell/remove rules; more face-aware buffs (formerly planned as v0.4, deferred in favor of Global Passives)
- Final UI replacement (replace Playtest UI with production UI)
- Full balance pass
- Real art and audio
- Save system
- More bosses (per act)
- More acts (toward Act 6 + endless)
- Endless mode scaling
- D20 access reward / discount system
- Buff combo / set bonus system
- Debt reset and carry mechanics
- Permanent Upgrade system (cross-run meta progression)
- Build-Level Upgrade system (level-up play patterns: single die, low face, etc.)
