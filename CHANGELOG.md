# Changelog

## v0.9.3 — Dice Roll Feedback & Animation
Date: 2026-05-17
Branch: studio/release-polish-v1

### Added
- `PlaytestDicePanel`: die rows now show `→ N hasar ✓` (green) after roll via `hasBeenRolledThisTurn` + `lastRollFinalDamage`; clears at turn start
- `docs/reports/v093_dice_animation_report.md`: animation design rationale and verification checklist
- `docs/reports/v093_visual_reframe_verification.md`: full Play Mode verification checklist for v0.9.2 layout

No gameplay changes.

---

## v0.9.2 — Three-Column Screen-Based UI Reframe
Date: 2026-05-17
Branch: studio/release-polish-v1

### Changed
- `PlaytestUIRoot`: complete rewrite — three-column layout (200px left rail + 250px dice col + main content), screen-based navigation replacing drawer overlay, 6 screens (Roll/Market/Inventory/GlobalPassive/DiceShop/Help), dice roll animation coroutine
- `PlaytestLeftRailPanel` (new): persistent left info rail with stats, nav buttons, action buttons, boss HP bar
- `PlaytestUIStyles`: added `FontStat`, `BgRail`, `BgHeader`, `BgFeedback`, `BtnNavActive`, `BtnNavInactive`

### Added
- `docs/reports/v092_visual_reframe_plan.md`: three-column architecture plan

No gameplay changes.

---

## v0.9 — Status Panel Compile Fix + Owner Review Candidate
Date: 2026-05-17
Branch: studio/release-polish-v1

### Fixed
- `PlaytestStatusPanel`: `TextAlignmentOptions.MiddleLeft` → `Left`, `MiddleCenter` → `Center` (TMP compat)
- `PlaytestStatusPanel`: `currentBoss?.maxHP` → `currentBoss?.bossData?.maxHP` (correct field path)

---

## v0.8.5 — First-Time Player Guidance
Date: 2026-05-17

### Added
- Contextual hint text for new players in key UI screens
- Help screen content

---

## v0.8.4 — Game Feel Visual Feedback
Date: 2026-05-17

### Changed
- Color pass on roll log, phase labels, boss indicators
- Roll log entries: triggered buff indicator `★`
- UI report: `v084_game_feel_report.md`

---

## v0.8 — Owner Review Vertical Slice
Date: 2026-05-17

### Changed
- Boss T8 target 82 → 65 (spike fix from v0.5.1)
- UI color pass: stronger backgrounds, improved contrast
- Roll log colorization

---

## v0.4.3 — Run Pacing, Survival & Recurring Boss Cycle
Date: 2026-05-15

### Changed
- GameConstants: StartingAP 3→4, MaxAP 6→8, APPerTurn 3→4. Players start with more action headroom and can accumulate more AP across turns.
- GameConstants: TargetScores[] array removed. Replaced with three methods: `GetNormalTargetScore(turn)` (smooth switch-table + exponential tail), `GetBossTargetScore(turn)` (midpoint×1.35 interpolation), `GetTargetScore(turn)` (dispatches by IsBossTurn).
- GameConstants: `IsBossTurn(turn)` added — true for every 8th turn (T8, T16, T24, ...).
- GameConstants: BossActivationTurn updated from 3 to 8 (informational constant; actual schedule driven by IsBossTurn).
- BossManager.ShouldActivateOnTurn(): changed from "no boss exists AND turn >= activateOnTurn" to "no active boss AND IsBossTurn(turn)". Boss now recurs every 8th turn throughout the run.
- RuntimeDataInitializer: BossData activateOnTurn 3→8, goldReward 30→20.
- TurnManager.EndTurn(): removed the fixed run-end condition (turn > 10 + boss defeated). Runs are now endless — the only run-end is death (health ≤ 0).
- TurnManager.EndTurn(): health loss on target miss changed from fixed -1 to -2 when `IsBossActive` (-1 otherwise). Boss turns are more punishing.
- TurnManager.EndTurn(): boss defeat now triggers "Boss temizlendi!" log line and heals +1 health if below max.
- TurnManager.StartTurn(): when boss activates, logs "⚔️ Boss turu: Tur N." telemetry line.
- TurnManager.EndRun(false): loss message now includes `Tur: {currentTurn}`.

### Unchanged
- All buff effects, face system, economy values, market prices, GP balance (v0.4.2 intact).
- Reroll cost formula (v0.4.1.1 intact).
- Boss data: maxHP 80, sealedBuffCount 1, damageThreshold 40, sealDuration 2. Only activateOnTurn and goldReward changed.
- NazarBoncuğu defensive health block still applies to boss-turn fails as well.

---

## v0.4.2 — Global Passive Balance Tuning
Date: 2026-05-15

### Changed
- SingleDieStarter: bonus reduced from +6 to +4. Log message updated.
- LowFaceBoost: per-roll bonus reduced from +3 to +2. Log message and description updated.
- OddPreference: bonus reduced from +5 to +4. Log message and description updated.
- InventoryInvestor: gold cap reduced from +5 to +3 (formula: min(unequipped/2, 3)). Description updated.
- Common Global Passive prices increased: LowFaceBoost 28→35g, SingleDieStarter 30→38g, ThirdRollBonus 30→35g, RerollCoupon 32→35g.
- Global Passive market offers now gated: no GP offers are generated on Turn 1. Turn 2+ generates 2 offers as before. GP drawer shows "Turn 2'de açılır." on Turn 1 instead of "Pazar: teklif yok."
- RerollCoupon behavior is unchanged: -1 cost, minimum 1, does not stack with Rehin Bileklik. No free rerolls.

### Unchanged
- Reroll cost formula: base + rerollCount×2 (v0.4.1.1 nerf intact).
- Rehin Bileklik + RerollCoupon no-stack rule (single -1 discount total, min 1) intact.
- All gameplay systems: face system, buff effects, dice, AP, target scores, gold rewards.
- Uncommon and Rare GP prices (EvenRefund 50g, InventoryInvestor 50g, FaceCollector 75g) unchanged.
- ThirdRollBonus effect (+5) unchanged; price only adjusted.

---

## v0.4.1.4 — Drawer Detail & Equip Flow Fix
Date: 2026-05-15

### Added
- PlaytestDetailPanel.ShowBuff() now displays two new lines: "Geçerli Zar" (valid dice types) and "Yerleştirme" (step-by-step equip instruction). Powered by new BuffDisplayHelper helpers.
- BuffDisplayHelper.GetValidDiceLabel(): returns "Any Die", "D8+", "D12+", or "D20 Only" based on BuffData.minDiceType and d20Only.
- BuffDisplayHelper.GetAttachInstruction(): returns a Turkish step-by-step equip instruction tailored to isFaceAware and faceAttachRule.
- PlaytestDicePanel: dice rows now display a compat hint when a buff is selected (e.g. "[Zar: Uygun ✓]", "[D20 Gerekli]", "[Kapasite Dolu]", "[Yüz Seçin]", "[Yüz: Uygun ✓]", "[Yanlış Yüz Tipi]"). Powered by new GetCompatHint() static method using BuffData.CanFitOnDice().
- PlaytestUIRoot: second PlaytestDetailPanel instance (_drawerDetailPanel) built in the right 35% of the drawer body. Receives same Refresh() data as the always-visible main detail panel.

### Changed
- PlaytestUIRoot.BuildDrawerRoot(): contentArea split into left 65% for drawer pages and right 35% for _drawerDetailPanel. LOG page built in full-width bodyGo so it covers the split when open.
- PlaytestUIRoot.RefreshAll(): also refreshes _drawerDetailPanel.
- PlaytestInventoryPanel.RefreshSelection(): Durum guidance now buff-first. When no buff is selected: "Önce bir buff seçin." When buff selected but no die: "Uygun bir zar seçin." (passive) or "Uygun bir zar ve yüz seçin." (face-aware). Removed the "Bir zar ve buff secin." case (both null now falls into buff-null branch).

### Unchanged
- All gameplay logic (combat, economy, buffs, face system, global passives, boss).
- PlaytestDetailPanel priority order: inspectedMarketBuff > selectedBuff > inspectedOwnedGP > inspectedGPOffer > selectedFace > selectedDice > empty.

---

## v0.4.1.3 — Playtest UI Drawer Layout
Date: 2026-05-15

### Changed
- Moved Market, Inventory, Global Passives, Dice Shop, and Full Log into overlay drawer pages. They are no longer visible on the main screen by default.
- Added bottom navigation bar (full width, 50px) with toggle buttons: MARKET, ENVANTER, GLOBAL, ZAR MARKETİ, LOG.
- Added DrawerRoot overlay with dark background, header title, and [X] close button. Drawer renders on top of the main UI and covers the center+right area.
- Added DrawerPage enum (None/Market/Inventory/GlobalPassive/DiceShop/Log). Only one drawer page is active at a time. Clicking the same button again closes the drawer.
- PlaytestLogPanel: added `maxLines` constructor param (default 30). Build() now fills its parent region entirely instead of using a hardcoded 35% anchor.
- Mini log (maxLines=4) built in right column — always visible. Full log (maxLines=200) built in LOG drawer. OnLogMessage appends to both.
- PlaytestDicePanel: removed 300px bottom offset that was reserved for DiceShop in the same parent. Scroll area now fills full parent height.
- Left panel expanded to 45% screen width. Right panel expanded to 55%. Center column eliminated.
- RefreshAll() skips hidden drawer panels; only refreshes the active drawer page.
- CloseDrawer() called on new run.

### Unchanged
- All gameplay logic (combat, economy, buffs, face system, global passives, boss).
- All panel Build() / Refresh() method signatures for drawer panels.
- Inspect [?] callbacks — still update the always-visible DetailPanel.
- Buy / sell / equip / reroll / roll actions still work from within drawers.

---

## v0.4.1.2 — Detail Card / Inspector UI Patch
Date: 2026-05-15

### Added
- PlaytestDetailPanel.cs: new panel class. Builds a scrollable text card in the right column (anchors 0.35..0.65). Refresh() accepts inspected market buff, inspected GP offer, inspected owned GP, selected die, selected face, and selected inventory buff. Priority order: inspectedMarketBuff > selectedBuff > inspectedOwnedGP > inspectedGPOffer > selectedFace > selectedDice > empty. ShowBuff uses BuffDisplayHelper for type/trigger/attach/risk/restriction fields plus full description. ShowDie lists all face slots with their tags and attached buff. ShowFace shows tags, state, and attached buff summary. ShowGP shows rarity, price, sell value (if owned), and full description.

### Changed
- PlaytestTurnControlsPanel.cs: CtrlSection anchor min-Y changed from 0.60 to 0.65 (top 35% of right panel).
- PlaytestLogPanel.cs: LogSection anchor max-Y changed from 0.60 to 0.35 (bottom 35% of right panel).
- PlaytestUIRoot.cs: added _inspectedMarketBuff, _inspectedGPOffer, _inspectedOwnedGP fields; added _detailPanel; added InspectMarketBuff / InspectGPOffer / InspectOwnedGP callbacks; OnRunStarted clears all inspect state; RefreshAll passes all six params to _detailPanel.Refresh(); BuildUI creates detailRegion (0.35..0.65) in right panel; market and GP panel Build calls updated with new callbacks.
- PlaytestMarketPanel.cs: Build signature adds Action<BuffData> onInspect param. Row label reduced to 2 lines (rarity/name/tags + price/cap; shortEffect removed). Row height reduced from 130f to 80f. [?] inspect button (32px, dark blue) added per buff row.
- PlaytestGlobalPassivePanel.cs: Build signature adds Action<GlobalPassiveData> onInspectOffer and Action<GlobalPassiveInstance> onInspectOwned params. Offer row label reduced (description removed; only rarity/name + price). [?] inspect button added to offer rows and owned slot rows.
- PlaytestInventoryPanel.cs: inventory row label reduced to 1 line (rarity/name/cap/attach tag; shortEffect removed). Row height reduced from 100f to 60f.

### Unchanged
- All gameplay code (combat, economy, passives, face system, boss).
- BuffDisplayHelper (all existing methods used, no changes).
- PlaytestDicePanel, PlaytestDiceShopPanel, PlaytestStatusPanel (not touched).

---

## v0.4.1.1 — Market Reroll Nerf
Date: 2026-05-15

### Changed
- Reroll cost scaling increased: formula changed from `base + rerollCount` to `base + (rerollCount × 2)`. First reroll unchanged; second and beyond are now significantly more expensive.
- Reroll Coupon and Rehin Bileklik no longer stack. When both are active, only one -1 discount applies. Combined minimum cost remains 1.
- Rehin Bileklik description updated: "Does not stack with other reroll discounts."
- Reroll Coupon description updated: "Does not stack with other reroll discounts."

### Unchanged
- Base reroll costs per market level.
- Gold curve, dice prices, buff effects.
- Face system, dice shop, boss system.

---

## v0.4.1 — Global Passive Prototype Implementation
Date: 2026-05-15

### Added
- GlobalPassiveData.cs: plain C# data class. Fields: id, displayName, description, rarity, price, effectClassId. Static Create() factory matching BuffData pattern.
- GlobalPassiveInstance.cs: runtime instance. Fields: data, purchasePrice. Property: SellValue = purchasePrice / 2.
- GlobalPassiveManager.cs: MonoBehaviour. Holds GP pool, market offers, buy/sell logic, 3 hook dispatch methods (ApplyOnTurnStart, ApplyOnAfterRoll, ApplyOnTurnEnd). All 8 passive effects implemented as switch on effectClassId.
- PlaytestGlobalPassivePanel.cs: compact Playtest UI panel. Shows 2 GP market offers with buy buttons; owned 3-slot section with sell buttons. Phase-gated (MarketPhase only).
- 8 Global Passive designs created in RuntimeDataInitializer: SingleDieStarter, ThirdRollBonus, LowFaceBoost, RerollCoupon (Common); OddPreference, EvenRefund, InventoryInvestor (Uncommon); FaceCollector (Rare).
- qa_checklist.md: v0.4.1 test matrix appended (sections GP1–GP5, 23 test steps).

### Changed
- RunState.cs: added ownedGlobalPassives (List<GlobalPassiveInstance>), globalPassiveSlots (int, default 3), globalPassiveMarketOffers (List<GlobalPassiveData>).
- TurnState.cs: added thirdRollBonusUsedThisTurn, oddPreferenceUsedThisTurn, evenRefundUsedThisTurn, rerollCouponUsedThisTurn (bool flags); faceAttachedBuffIdsTriggeredThisTurn (HashSet<string>).
- DamageResolver.cs: Steps 7 and 11 now add face-attached buff effectClassId to turnState.faceAttachedBuffIdsTriggeredThisTurn when a face-attached buff fires. Used by FaceCollector.
- TurnManager.cs: added _globalPassiveManager field. Initialize signature updated (+GlobalPassiveManager param). StartTurn() calls ApplyOnTurnStart then GenerateMarketOffers after buff market. EndTurn() calls ApplyOnTurnEnd before the damage log and target check.
- MarketManager.cs: added _globalPassiveManager field. Initialize signature updated (+GlobalPassiveManager param). CurrentRerollCost: when player has RerollCoupon and rerollCount==0, returns 0 (free first reroll).
- DiceManager.cs: added _globalPassiveManager field. Initialize signature updated (+GlobalPassiveManager param). RollDice callback calls ApplyOnAfterRoll after RecordRoll; bonus damage added to turn total.
- GameManager.cs: added globalPassiveManager field; allGlobalPassiveData field. Initialize signature updated (+GlobalPassiveManager param). StartNewRun() initializes GPM before other managers.
- SceneBootstrapper.cs: adds GlobalPassiveManager as component; Initialize call updated.
- RuntimeDataInitializer.cs: added CreateGlobalPassiveData() called in Start(); creates 8 GP entries.
- PlaytestUIRoot.cs: center column split into 3 regions: Market (y=0.50..1.0), GP Panel (y=0.30..0.50), Inventory (y=0..0.30). GP panel wired into RefreshAll().
- roadmap.md: v0.4.1 entry updated to Done.

### Delayed (to v0.4.2+)
- Final Roll Gambit (Rare, 80g): requires careful AP timing interaction.
- First Face Echo (Legendary, 110g): requires OnFaceTriggered hook not in current pipeline.

### Unchanged
- All BuffData schemas and buff effect scripts.
- DamageResolver pipeline architecture.
- Face equip logic, dice shop, boss system.
- All economy values, dice prices, market buff weights.

---

## v0.4 — Global Passive System Design
Date: 2026-05-15

### Added
- global_passive_design.md: full Global Passive system design document.
- Defined Global Passive as a second build layer: run-level slots, no capacity cost, separate market.
- Locked 14 design rules (slots=3, 2 market offers, sell at 50%, rarity, no-stack default, etc.).
- Defined full hook catalog (13 types); scoped v0.4.1 safe subset to 6 hooks.
- Proposed rarity price bands (Common 25-35g through Legendary 100g+) and market weights per level.
- Designed 10 Global Passives: Single Die Starter, Third Roll Bonus, Low Face Boost, Reroll Coupon (Common); Odd Preference, Even Refund, Inventory Investor (Uncommon); Face Collector, Final Roll Gambit (Rare); First Face Echo (Legendary).
- Recommended first implementation batch: 8 passives for v0.4.1; 2 delayed.
- Defined GlobalPassiveData, GlobalPassiveInstance, GlobalPassiveManager data model (conceptual).
- Listed 15 v0.4.1 implementation tasks and 13 acceptance criteria.
- Documented 8 open design questions.

### Changed
- roadmap.md: v0.4 updated from Face System Expansion to Global Passive System Design. v0.4.1 Planned entry added. Face System Expansion moved to Later section.

### Unchanged
- All gameplay code.
- All buff, dice, face, economy, and UI systems.

---

## v0.3.3.1 — Icon Layout Safety Patch
Date: 2026-05-14

### Changed
- Market buff icons: reduced from 36px to 28px.
- Inventory buff icons: reduced from 36px to 24px.
- Dice row icons: reduced from 36px to 28px.
- Face grid icons: deferred (removed from occupied face rows). Face rows are text-only again.
- AddIconCell default size set to 24f.

### Unchanged
- Icon pipeline (PlaytestIconProvider) intact.
- Market and inventory icons remain.
- All gameplay math, buff effects, economy, face equip logic unchanged.

---

## v0.3.3 — Visual Placeholder & Asset Pipeline
Date: 2026-05-14

### Added
- PlaytestIconProvider.cs: static runtime icon provider. Generates solid-color Texture2D Sprites at runtime. No binary assets. No Inspector setup required.
- Buff icons keyed by (rarity, isFaceAware, hasRisk): Common=gray, Uncommon=green, Rare=blue, Legendary=gold; risk=red shift, face-aware=teal shift.
- Dice icons keyed by maxValue: D6=slate-blue, D8=teal, D12=purple, D20=gold.
- Fallback icons (GetFallbackBuffIcon, GetFallbackDiceIcon) always return a valid Sprite.
- AddIconCell() helper in PlaytestUIHelpers: adds a fixed-size Image cell to HorizontalLayoutGroup rows.
- Assets/Docs/asset_manifest.md: full placeholder pipeline documentation, buff table, dice table, replacement rules.
- Assets/Art/Placeholders/ folder structure (Buffs/, Dice/, UI/) reserved for future PNG assets.
- QA checklist: v0.3.3 test matrix (V1–V5, 37 test steps).

### Changed
- PlaytestMarketPanel: each buff slot row shows buff icon at left (supplemental; text unchanged).
- PlaytestInventoryPanel: each inventory row shows buff icon between select button and label (supplemental).
- PlaytestDicePanel: each dice row shows dice icon between select button and info text; occupied face rows show buff icon next to buff name.

### Unchanged
- All BuffData fields and Create() factory.
- RuntimeDataInitializer gameplay data.
- DamageResolver pipeline.
- DiceManager equip/remove validation.
- All BuffEffect scripts.
- Economy, gold curve, market logic, face equip logic.

---

## v0.3.2 — Clarity & Readability Patch
Date: 2026-05-14

### Added
- BuffDisplayHelper.cs: static helper with GetTypeLabel, GetAttachLabel, GetTriggerLabel, GetShortEffect, GetRiskLabel, GetRestrictionLabel, GetCompactTags. No BuffData schema changes.

### Changed
- Market rows: structured 3-line format. Line 1 shows rarity + compact tags ([Face]/[Passive], attach rule, [RISK], [D20]). Line 2 shows price and capacity. Line 3 shows one-line effect summary. "Etki:" prefix removed.
- Inventory selected state panel: expanded from 3 to 5 lines. Now shows die + capacity fill, face + state, buff + type label, action hint (Eylem), and reason/status (Durum).
- Inventory equip buttons: renamed to [ ZAR'A TAK ], [ YUZE TAK ], [ YUZDEN KALDIR ].
- Inventory row labels: [YÜZE TAK: AnyFace] → [Face: Any]; [ZAR LEVELI] → [Passive]. No raw enum names.
- Face grid: compatible-face highlight when face-aware buff is selected (teal = compatible, dark = incompatible, neutral when passive). Face label simplified — face value removed from text (shown in button only).
- DamageLogEntry.GetLogLines(): "+0" no-op steps suppressed from player-facing log output. Underlying DamageStep objects preserved.
- PlaytestUIRoot: turn separator "=== TUR N ===" fired at turn start for turn > 1.

### Unchanged
- BuffData fields and Create() factory.
- RuntimeDataInitializer.
- DamageResolver damage pipeline.
- DiceManager equip/remove validation.
- All BuffEffect scripts.
- Economy, dice prices, market logic.

---

## v0.3.1.1 — Face System Log/Docs Cleanup
Date: 2026-05-14

### Fixed
- CHANGELOG.md and VERSION.md: corrected passive buff count from 14 to 19 (25 total − 6 face-aware = 19 passive/die-level).
- DamageResolver: face-attached buffs that miss their face no longer appear in `triggeredBuffs`. Passive and die-level buffs are unaffected. `EventBus.FireBuffTriggered` now fires only when a face-attached buff actually applies an effect.
- BuffEffect_PeygamberDevesi: echo-triggered log message now branches on attachment mode. Face-aware mode: "Max face [N] rolled — echo triggered." Die-level mode: "Value (N) = max (M) — all dice echo at 0 AP." (unchanged).

### No gameplay math changed.
### No balance changed.

---

## v0.3.1 — Face System Prototype Implementation
Date: 2026-05-14

### Added
- FaceTag enum: Odd, Even, Low, Mid, High, Max, Min.
- FaceAttachRule enum: AnyFace, OddFaceOnly, EvenFaceOnly, MaxFaceOnly, LowFaceOnly, HighFaceOnly.
- DieFaceSlot class: faceValue, tags (auto-assigned from face value and die max), attachedBuff, isLocked, lockedReason.
- DiceInstance: List<DieFaceSlot> faces. Generated automatically in constructor. EnsureFacesInitialized() defensive method.
- BuffData: isFaceAware and faceAttachRule fields. Create() factory updated with optional parameters (backward compatible).
- BuffInstance: attachedFaceValue field (-1 = die-level passive, >= 1 = face-attached).
- RollContext: rolledFace field (DieFaceSlot). Set by DamageResolver after raw roll.
- DiceManager: CanEquipBuffToFace (8-check validation), EquipBuffToFace, RemoveBuffFromFace methods.
- DamageResolver: logs "ZAR rolled face [N]. Face buff: X." or "Face empty." per roll.
- PlaytestDicePanel: face grid for selected die (face boxes, face selection, tags, buff state).
- PlaytestInventoryPanel: face equip button, remove from face button, 3-line selection display (die / face / buff).
- PlaytestUIRoot: _selectedFace state, SelectFace callback, OnEquipToFaceClicked, OnRemoveFromFaceClicked.

### Changed
- 6 buffs converted to face-aware: Telve Buyusu, Cay Bardagi Kirigi, Iskambil As, Kibrit Kutusu, Ayna Kirigi, Peygamber Devesi.
- Face-aware buffs trigger only when their attached face is rolled. Die-level mode (attachedFaceValue == -1) preserves old behavior.
- Kibrit Kutusu: kibritKutusuUsedThisTurn set only when buff fires (face match check).
- Ayna Kirigi: pending modifier generated only when attached face rolls; parity based on attached face value.
- RuntimeDataInitializer: 6 buff Create() calls updated with isFaceAware and faceAttachRule.

### Unchanged
- 19 passive/die-level buffs: old equip flow preserved.
- Capacity system: face-attached buffs count via existing EquipBuff/RemoveBuff path.
- Economy values, dice prices, market logic, act system: untouched.
- DamageResolver pipeline architecture: unchanged; only added rolledFace context and face log.

---

## v0.3 — Face System Prototype Design
Date: 2026-05-14

### Added
- Created Assets/Docs/face_system_design.md.
- Locked face system data model direction (DieFaceSlot, FaceTag, DiceInstance extension).
- Defined face slot counts: D6=6, D8=8, D12=12, D20=20.
- Defined FaceTag enum: Odd, Even, Low, Mid, High, Max, Min.
- Defined Low/Mid/High range tables for all four die types.
- Defined attachment validation checklist (8 checks).
- Defined three trigger types: face-trigger, relation-trigger, passive die buff.
- Defined first face-aware buff conversion set (6 buffs): Telve Buyusu, Cay Bardagi Kirigi, Iskambil As, Kibrit Kutusu, Ayna Kirigi, Peygamber Devesi.
- Documented 14 buffs to remain passive/die-level for now.
- Defined double-trigger prevention rule for converted buffs.
- Defined new equip flow (select die -> select face -> select buff).
- Defined Playtest UI face grid format with example.
- Defined roll log format with rolled face and triggered buff info.
- Listed v0.3.1 backend implementation scope.
- Defined 17 acceptance criteria for v0.3.1.
- Listed 8 open design questions.
- Updated roadmap.md: v0.3 marked complete, v0.3.1 added as planned.

### No gameplay code changed.

---

## v0.2.2 — Buff Expansion Implementation
Date: 2026-05-09

### Added
- BuffRarity.Uncommon added to enum (between Common and Rare).
- 10 new buff scripts implemented:
  - Iskambil As (Common) — max roll +5
  - Cay Tabagi (Common) — at health 1, first roll from die +4
  - Bozuk Para (Common) — after rolling, refund 1 AP once per turn globally
  - Kibrit Kutusu (Common) — +6 to roll; if turn fails, -5 gold
  - Kira Makbuzu (Uncommon) — turn-end gold: +3 first copy, +1 extra, max +6
  - Teneke Tabla (Uncommon) — first roll from this die costs 1 less AP per turn
  - Ayna Kirigi (Uncommon) — even roll: next die +5; odd roll: next die -1
  - Domino Sonu (Rare) — +3 per prior die rolled this turn, max +9
  - Rehin Bileklik (Rare) — reroll -1 gold; if turn fails, -5 gold
  - Esnafin Defteri (Legendary) — turn start +2 gold per unequipped inventory buff, max +14, no-stack
- Added OnTurnStartEconomy and OnTurnEndEconomy hooks to BuffEffect base class.
- Added Teneke Tabla AP cost hook to DiceManager.RollDice and CanRollDice.
- Added Bozuk Para AP refund, Kibrit Kutusu flag, Ayna Kirigi pending logic to DiceManager.RollDice callback.
- Rehin Bileklik reroll discount applied in MarketManager.CurrentRerollCost.
- Market rarity weights updated for all 4 levels to include Uncommon.
- PlaytestUIStyles.RarityColor updated: Uncommon = light green.
- QA checklist updated with v0.2.2 new buff test matrix.
- 10 new BuffData entries added to RuntimeDataInitializer.
- New TurnState fields for per-turn buff tracking.
- RollContext extended with playerHealth and effectiveMax fields.

### Delayed
- Zar Sandigi remains delayed (health-AP trade risks without health visibility in UI).

---

## v0.2.1 — Buff Expansion Design Revision
Date: 2026-05-09

### Changed
- Renamed Uzum Salkimi to Bozuk Para throughout buff_expansion_design.md.
- Revised Cay Tabagi: bonus now applies on first roll only (was all rolls).
- Revised Kibrit Kutusu: gold penalty on failed turn increased from -2 to -5.
- Revised Teneke Tabla: first roll costs 1 less AP (was 0 AP, too powerful with D20).
- Revised Domino Sonu: changed from roll-count multiplier to additive +3 per prior die, max +9.
- Added stack rule for Kira Makbuzu: +3 first copy, +1 each additional, max +6 total per turn.
- Added inventory-only rule for Esnafin Defteri: counts unequipped buffs only; no stack benefit.
- Marked Zar Sandigi as DELAYED (health-AP trade too risky without health visibility in UI).
- Added Rehin Bileklik as replacement Rare candidate (gold loan mechanic, repay or lose health).
- Updated buff_expansion_design.md with all revisions; implementation target set to v0.2.2.
- Updated roadmap.md: v0.2.1 and v0.2.2 entries added; old v0.2.1 Act/Economy shifted to v0.2.3.

### No gameplay code changed.

---

## v0.2 — Buff Expansion Design
Date: 2026-05-09

### Added
- Created Assets/Docs/buff_expansion_design.md.
- Proposed 10 new buff designs (4 Common, 3 Uncommon, 2 Rare, 1 Legendary).
- Proposed Uncommon as a new rarity tier between Common and Rare.
- Classified all 15 existing buffs by role, face direction, and trigger type.
- Defined 7 buff role categories: Numerical, Behavior-changing, Hybrid, Economy, AP, Defensive, Face-ready.
- Documented future market rarity weights with Uncommon included.
- Outlined v0.2.1 implementation steps.
- Defined face-system trigger types: face-trigger, relation-trigger, passive die buff.
- Prepared 10 new buffs for v0.3 face-system transition.

### No gameplay code changed.

---

## v0.1.3 — Economy Access & Scaling Patch
Date: 2026-05-09

### Changed
- Turn gold reward curve reduced and capped: Turn 1=15, Turn 2=16, Turn 3=18, Turn 4=20, Turn 5=24, Turn 6+=30.
- Early market now shows 3 buff slots (Turns 1-16). Later market shows 4 buff slots (Turn 17+).
- Turn 1 market guarantee adapted to 3 slots: at least 2 Common buffs and at least 1 affordable buff.
- Market buff prices now scale with turn and cap at x1.60 (Turn 1-2: x1.00, +0.05 per turn from Turn 3, cap at x1.60).
- BuyBuff charges the scaled slot price, not the base BuffData price. Base prices remain unchanged.
- Dice prices unchanged (D6=15, D8=30, D12=50, D20=90).
- Reroll scaling unchanged.
- Boss reward unchanged at 30 gold.

### Notes
- Dynamic slot count and price scaling are centralized in GameConstants.
- This is a temporary measure until act-based economy is implemented in v0.2.1.

---

## v0.1.2 — Economy Quick Patch
Date: 2026-05-09

### Added/Changed
- Starting gold increased to 30.
- Turn gold reward now scales by turn: Turn 1 = 20, +2 per additional turn (formula centralized in GameConstants.GetGoldRewardForTurn).
- Boss reward increased to 30 gold.
- Dice prices adjusted: D6=15, D8=30, D12=50, D20=90.
- Buff prices reduced across all rarities (Common 15-20, Rare 26-40, Legendary 45-65).
- Market level-up costs reduced: Level 1->2 = 15, Level 2->3 = 25, Level 3->4 = 40.
- Reroll cost now escalates per use within a turn and resets each turn (base by market level: 1/2/3/4).
- Turn 1 market guarantees at least 2 Common buffs and at least 1 affordable buff.

### Notes
- Turn-based gold and reroll scaling is temporary (v0.1.2). Will be replaced with act-based logic in v0.2.1.
- No gameplay code outside economy and market was changed.

---

## v0.1.1 — Design Notes + Roadmap Lock
Date: 2026-05-09

### Added
- Assets/Docs/design_notes.md: full design document covering identity, economy, act structure, face system, boss, greed, AP, dice, buff, and workflow rules
- Assets/Docs/roadmap.md: versioned roadmap from v0.1 through v0.5 and beyond

### Changed
- CHANGELOG.md: added v0.1.1 entry
- VERSION.md: updated to v0.1.1

### No gameplay code changes in this milestone.

---

## v0.1 — Core Loop Playtest Build

### Added
- Runtime bootstrap system
- Runtime data initializer
- Playtest UI
- Dice system
- Market system
- Dice shop
- Inventory/equip flow
- AP and phase gating
- Roll/end turn loop
- Combat log
- Milestone map
- QA checklist

### Known unverified systems
- 15 buff effect correctness
- Zabıta boss behavior
- Legendary buff edge cases
- Full balance
