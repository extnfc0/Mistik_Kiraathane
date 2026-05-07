# Mistik Kiraathane — MVP Milestone Map

> **Created:** 2026-05-07  
> **Project path:** `D:\UNITY\MistikKiraathane_1`  
> **Purpose:** Routing guide for future agents and developers. Every change should reference one milestone. Cross-milestone changes require explicit justification.

---

## 1. CURRENT PROJECT SUMMARY

### What Works
- Boot: `SceneBootstrapper` creates all managers and the Playtest UI at runtime. No scene assets required.
- Run start: `RuntimeDataInitializer.Start()` builds all 15 buffs, 4 dice types, 1 boss, 4 market levels, then fires `StartNewRun()`.
- Phase gating: `MarketPhase → RollPhase → TurnEnd → MarketPhase` loop runs correctly.
- Dice: 1 starting D6. Player can buy D6/D8/D12/D20 from the shop (max 5 dice).
- Market: 4 buff slots generated per turn. Buy/reroll/level-up all functional.
- Inventory & Equip: Unequipped buffs stored in `RunState.inventory`. Equip to a die via Playtest UI.
- Roll & AP: Rolling spends AP (`apCost` per die). AP refreshed each turn (+3/turn, max 6).
- Damage pipeline: `DamageResolver` processes a 13-step pipeline per die roll.
- Turn end: target score checked, health modified if failed, gold awarded, boss damage applied.
- Log: last 30 messages displayed in Playtest UI.
- Playtest UI: fully refactored into 10 panel files (`Assets/Scripts/UI/Playtest/`).

### What Is Temporary
- **Playtest UI** — the entire `Assets/Scripts/UI/Playtest/` folder is a debug interface. It bypasses the old complex UI system entirely. It is functional but not shippable art.
- **RuntimeDataInitializer** — creates all ScriptableObject data in code at runtime. Intended to be replaced by real `.asset` files later, but that migration is deferred.
- **Old UI scripts** — `Assets/Scripts/UI/` contains ~15 old layout UI files (`HUDController`, `MarketUI`, `DicePanelUI`, etc.) that are not wired up and not referenced by `SceneBootstrapper`. They exist but do nothing.

### What Has Not Been Verified
- Buff effect correctness, turn by turn, for all 15 buffs.
- DamageResolver pipeline under edge cases (0 dice, all AP spent, critical reroll chains).
- Boss (`ZabitaBaskini`) seal behavior per-turn across a full run.
- Run-over condition (turn 10 completion + boss defeat).
- SaveManager — exists (`Assets/Scripts/Save/SaveManager.cs`) but not integrated.
- `FalcininKuresiPanelUI.cs` — old UI for the player-choice prompt. Currently unused.

### What Must Not Be Touched Casually
- `DamageResolver.cs` — the pipeline is load-bearing. All 15 buff effects depend on step ordering.
- `BuffEffectFactory.cs` — maps string IDs to buff effect classes. Adding a buff requires a new entry here.
- `EventBus.cs` — clearing all events on boot is intentional. Adding subscriptions must be reversible.
- `RuntimeDataInitializer.cs` — changing values here changes balance for all runs. Any change must update milestone docs.
- `GameConstants.cs` — target scores, gold rewards, AP values. Balance-critical.
- `RunState.cs` — the source of truth for all runtime state. Modifying fields here affects save/load compatibility.

---

## 2. MILESTONE LIST

---

### M0 — Boot & Runtime Data

**Purpose:** Establish the scene from scratch at runtime. Create all managers, wire dependencies, build all game data, start the first run.

**Owned files:**
- `Assets/Scripts/Core/SceneBootstrapper.cs`
- `Assets/Scripts/Core/RuntimeDataInitializer.cs`
- `Assets/Scripts/Core/GameConstants.cs`
- `Assets/Scripts/Core/GamePhase.cs`

**Systems included:** Runtime boot sequence, manager creation, data injection, run start trigger.

**Systems explicitly NOT included:** Gameplay rules, UI rendering, buff logic, phase transitions.

**Acceptance criteria:**
- Pressing Play produces no compile or runtime errors.
- All managers exist on `[GameManager]` GameObject.
- `RuntimeDataInitializer.Start()` fires before any gameplay event.
- `EventBus.OnRunStarted` fires exactly once per Play press.
- Playtest UI appears within one frame.

**Manual Play Mode test checklist:**
- [ ] Press Play → no red console errors.
- [ ] Log shows "MİSTİK KIRAATHANE — Yeni Run" on first frame.
- [ ] Status bar shows health=3, gold=15, AP=6/6, turn=1.
- [ ] Dice shop shows all 4 dice types with correct names and costs.

**Common failure symptoms:**
- "NullReferenceException in GameManager" → manager initialization order broke.
- "allDiceData is empty" → RuntimeDataInitializer ran before GameManager.Initialize().
- "PlaytestUI not found" → SceneBootstrapper.BuildRuntimeScene() didn't fire.
- Blank screen → Canvas not created.

**Safe files to modify:** `RuntimeDataInitializer.cs` (balance values only), `GameConstants.cs` (balance values only).

**Files that should NOT be touched:** `SceneBootstrapper.cs` (wiring is fragile), `GamePhase.cs` (enum order matters).

**Dependencies:** None. This is the root milestone.

**Recommended next action:** Verify all 4 acceptance criteria before touching any other system.

---

### M1 — Core Run / Phase System

**Purpose:** Manage the turn lifecycle, phase transitions, target score checks, gold rewards, and run-over conditions.

**Owned files:**
- `Assets/Scripts/Core/TurnManager.cs`
- `Assets/Scripts/Core/RunState.cs`
- `Assets/Scripts/Core/TurnState.cs`
- `Assets/Scripts/Core/EventBus.cs`

**Systems included:** Phase gating (`MarketPhase → RollPhase → TurnEnd`), turn count, health loss on fail, gold award, run-over trigger.

**Systems explicitly NOT included:** Dice rolling, buff effects, market generation, UI display.

**Acceptance criteria:**
- `EnterRollPhase()` transitions phase and fires `OnPhaseChanged(RollPhase)`.
- `EndTurn()` checks target score, awards gold, and calls `StartTurn()` for next turn.
- Failing target score 3 times ends the run with `OnRunEnd(false)`.
- Turn counter increments correctly.
- Log shows correct per-turn gold messages.

**Manual Play Mode test checklist:**
- [ ] Enter Roll Phase → ROLL buttons become active, market/shop/equip become disabled.
- [ ] End Turn without rolling → log shows "0/8 Başarısız!" on turn 1.
- [ ] End Turn without rolling 3× → log shows "Run sona erdi."
- [ ] After ending turn → turn counter increments and market refreshes.
- [ ] Gold increases by 15 after each turn end.

**Common failure symptoms:**
- Phase buttons enabled in wrong phase → M1 SetPhase or M10 Refresh.
- Turn counter stuck → TurnManager.EndTurn() not calling StartTurn().
- Gold not updating → EventBus.OnGoldChanged not firing.
- Run never ends → EndRun() condition wrong.

**Safe files to modify:** `TurnState.cs` (add state fields only), `RunState.cs` (add fields only, never remove).

**Files that should NOT be touched:** `EventBus.cs` (subscription pattern is architecture-wide), `TurnManager.EndTurn()` (pipeline order matters).

**Dependencies:** M0.

**Recommended next action:** Run the 5-step phase test checklist above before adding any content.

---

### M2 — Dice & AP System

**Purpose:** Own all dice purchasing, rolling, AP spending, and buff equipping/removing on dice.

**Owned files:**
- `Assets/Scripts/Dice/DiceData.cs`
- `Assets/Scripts/Dice/DiceType.cs`
- `Assets/Scripts/Dice/DiceInstance.cs`
- `Assets/Scripts/Dice/DiceRollResult.cs`
- `Assets/Scripts/Dice/DiceManager.cs`
- `Assets/Scripts/Market/DiceShopManager.cs`

**Systems included:** Dice purchase (BuyDice), roll execution (RollDice), AP cost check (CanRollDice), buff equip/remove on dice, capacity enforcement.

**Systems explicitly NOT included:** Damage calculation (M5), market buff purchasing (M3), buff effects (M6-M8).

**Acceptance criteria:**
- Buying a D8 costs 35g and adds it to `RunState.allDice`.
- Cannot buy dice when at MaxDiceCount (5).
- Cannot buy dice in RollPhase.
- Rolling a D6 (1 AP) reduces AP by 1 and fires `OnDiceRolled`.
- Cannot roll if AP < die's apCost.
- Equipping a buff updates `dice.currentUsedCapacity` correctly.
- Cannot equip buff exceeding die capacity.

**Manual Play Mode test checklist:**
- [ ] Status shows "Mevcut Zarlar: 1 / 5" at start.
- [ ] Buy D8 (costs 35g) → gold decreases, dice count shows 2/5.
- [ ] Try to buy when gold < cost → button is greyed out.
- [ ] Enter Roll Phase → buy buttons disabled.
- [ ] Roll D6 → AP drops from 6 to 5.
- [ ] Roll again until 0 AP → Roll buttons grey out.

**Common failure symptoms:**
- AP not decreasing → DiceManager.RollDice() not calling SpendAP.
- Dice count wrong → allDice list mutation bug.
- Buy button always greyed → phase check wrong.
- Capacity overflow allowed → equip validation missing.

**Safe files to modify:** `DiceData.cs` (add data fields only), `DiceInstance.cs` (add state fields only).

**Files that should NOT be touched:** `DiceManager.RollDice()` — calls DamageResolver; changing it breaks M5.

**Dependencies:** M0, M1.

**Recommended next action:** Verify all dice buy/roll/AP tests before verifying buff effects.

---

### M3 — Market & Economy System

**Purpose:** Generate market slots each turn, control rarity weights by level, handle buff purchases, reroll, and level-up.

**Owned files:**
- `Assets/Scripts/Market/MarketManager.cs`
- `Assets/Scripts/Market/MarketSlot.cs`
- `Assets/Scripts/Market/MarketRoller.cs`
- `Assets/Scripts/Market/MarketLevelData.cs`

**Systems included:** Slot generation per turn, rarity weight tables, BuyBuff, RerollMarket, LevelUpMarket, gold cost enforcement.

**Systems explicitly NOT included:** Buff effect logic (M6-M8), inventory storage (M4), UI display (M10).

**Acceptance criteria:**
- 4 slots generated at turn start.
- Rarity distribution matches `MarketLevelData` weights for current level.
- BuyBuff moves buff from slot to `RunState.inventory` and deducts gold.
- RerollMarket costs the configured amount and regenerates all slots.
- LevelUpMarket costs configured amount and increments `RunState.marketLevel`.
- Market actions locked outside MarketPhase.

**Manual Play Mode test checklist:**
- [ ] 4 market slots visible at turn start.
- [ ] Buy a buff → gold decreases, slot shows [SATILDI].
- [ ] Reroll market → all unsold slots refresh with new buffs.
- [ ] Level Up market → MktLvl in status bar increments.
- [ ] Enter Roll Phase → [AL] buttons and Reroll/Level Up greyed out.

**Common failure symptoms:**
- Wrong number of market slots → MarketSlotCount constant or GenerateMarket logic.
- Slot stays active after buying → isSold not set.
- Reroll costs wrong amount → MarketLevelData rerollCost wrong.
- Market doesn't refresh after turn end → OnMarketRefreshed not firing.

**Safe files to modify:** `MarketLevelData.cs` (balance values), `MarketRoller.cs` (rarity weight tables).

**Files that should NOT be touched:** `MarketManager.BuyBuff()` — interacts with RunState inventory directly.

**Dependencies:** M0, M1, M2.

**Recommended next action:** Verify market at each of the 4 levels before tuning economy.

---

### M4 — Inventory & Equip System

**Purpose:** Manage unequipped buffs in inventory, allow equipping to dice, allow removing from dice back to inventory.

**Owned files:**
- `Assets/Scripts/Buffs/BuffData.cs`
- `Assets/Scripts/Buffs/BuffInstance.cs`
- `Assets/Scripts/Buffs/BuffRarity.cs`
- `Assets/Scripts/Buffs/BuffTiming.cs`

**Systems included:** Buff data definition, buff instance lifecycle, inventory add/remove, equip/unequip to/from dice (via DiceManager).

**Systems explicitly NOT included:** Buff effects at roll time (M5/M6-M8), market slot generation (M3), UI display (M10).

**Acceptance criteria:**
- After buying a buff it appears in the inventory list.
- Selecting die + buff + clicking Equip moves buff from inventory to dice.equippedBuffs.
- Equipped buff appears in dice row display.
- Equip fails if capacity would be exceeded.
- Equip locked in RollPhase.

**Manual Play Mode test checklist:**
- [ ] Buy a buff → appears in ■ ENVANTER panel.
- [ ] Select die → die row shows "< SEÇİLİ".
- [ ] Select buff → buff row shows "< SEÇİLİ", selection text updates.
- [ ] Click Equip → buff disappears from inventory, appears in dice row.
- [ ] Equipped buff shown in dice info line.
- [ ] Enter Roll Phase → Equip button greyed out.

**Common failure symptoms:**
- Buff bought but not visible in inventory → EventBus.OnBuffBought not firing or UI not subscribed.
- Equip button always disabled → phase check or null selection check wrong.
- Buff stays in inventory after equip → DiceManager.EquipBuff not removing from RunState.inventory.
- Capacity shown wrong → currentUsedCapacity calc bug.

**Safe files to modify:** `BuffData.cs` (add data fields only), `BuffInstance.cs` (add state fields only).

**Files that should NOT be touched:** `BuffRarity.cs`, `BuffTiming.cs` — enums used across the entire buff pipeline.

**Dependencies:** M0, M1, M2, M3.

**Recommended next action:** Verify inventory/equip flow for all 15 buffs before testing their effects.

---

### M5 — DamageResolver Pipeline

**Purpose:** Execute the deterministic 13-step damage calculation pipeline for each die roll. This is the mathematical core of the game.

**Owned files:**
- `Assets/Scripts/Combat/DamageResolver.cs`
- `Assets/Scripts/Combat/DamageStep.cs`
- `Assets/Scripts/Combat/DamageLogEntry.cs`
- `Assets/Scripts/Combat/PendingModifier.cs`
- `Assets/Scripts/Combat/RollContext.cs`
- `Assets/Scripts/Combat/TurnContext.cs`
- `Assets/Scripts/Buffs/BuffEffect.cs`
- `Assets/Scripts/Buffs/BuffEffectFactory.cs`

**Pipeline steps (in order):**
1. Boss seal check — skip if buff sealed
2. PreRoll — Rakı Cesareti max increase
3. Raw roll — `Random.Range(1, effectiveMax+1)`
4. Advantage roll — Duman Halkası (roll twice, pick higher)
5. Player choice — Falcının Küresi (accept/reroll via callback)
6. Roll override/copy — Hacivat'ın Gölgesi, Yıldız Falı
7. Additive — Telve Büyüsü, Çay Bardağı Kırığı
8. Pending neighbor modifiers applied to this die
9. Neighbor effects generated — Tavla Pionu, Okeyin Laneti
10. Multipliers — Kehribar Tespih, Mangal Közü
11. Critical triggers — Peygamber Devesi
12. Add to turn total
13. Turn-end globals (separate call) — Çift Altı Büyüsü, Cinli Nargile

**Systems included:** Roll pipeline, effect dispatch, roll result logging, neighbor modifier passing, turn-end global dispatch.

**Systems explicitly NOT included:** Specific buff implementations (M6-M8), boss mechanics (M9), UI display (M10).

**Acceptance criteria:**
- A bare D6 roll (no buffs) produces a result in 1–6 range and adds it to totalDamage.
- Log shows the roll result after rolling.
- AP decreases correctly.
- Roll with Telve Büyüsü adds +2 to result.
- Roll context `rollCount` increments each roll.

**Manual Play Mode test checklist:**
- [ ] Roll D6 with no buffs → log shows a value 1–6, totalDamage updates.
- [ ] Roll twice → AP decreases by 2, totalDamage accumulates.
- [ ] Status bar Hasar increases after each roll.
- [ ] End Turn → log shows correct totalDamage and pass/fail.

**Common failure symptoms:**
- Roll shows 0 damage → DamageResolver not called or pipeline shorted.
- AP decreases but damage doesn't → totalDamage not being written to TurnState.
- Log shows no roll result → DiceRollResult not built correctly.
- Neighbor modifiers applied wrong order → steps 8/9 swapped.

**Safe files to modify:** `DamageLogEntry.cs` (add log fields only), `RollContext.cs` (add context fields only).

**Files that should NOT be touched:** `DamageResolver.cs` — modifying step order or skipping steps breaks all buff effects simultaneously. Any change requires re-testing all 15 buffs.

**Dependencies:** M0, M1, M2, M4.

**Recommended next action:** Verify bare roll (no buffs) works correctly before testing any buff effects.

---

### M6 — Common Buff Pack

**Purpose:** Verify and fix the 4 Common rarity buff effects.

**Owned files:**
- `Assets/Scripts/Buffs/BuffEffect_TelveBuyusu.cs` — +2 additive (PostRollAdditive, step 7)
- `Assets/Scripts/Buffs/BuffEffect_CayBardagiKirigi.cs` — +3 if raw roll is odd (PostRollAdditive, step 7)
- `Assets/Scripts/Buffs/BuffEffect_TavlaPionu.cs` — +1 to neighbor die (NeighborModifier, step 9)
- `Assets/Scripts/Buffs/BuffEffect_NazarBoncugu.cs` — block first health loss this run (Defensive, turn-end)

**Prices:** 30g, 30g, 45g, 40g  
**Capacity costs:** 3, 3, 5, 4

**Systems included:** Only the 4 Common buff effect files and their interaction with DamageResolver steps 7, 8/9, and defensive check.

**Systems explicitly NOT included:** Rare/Legendary buffs, boss behavior, market generation.

**Acceptance criteria:**
- Telve Büyüsü: roll result increases by exactly 2.
- Çay Bardağı Kırığı: +3 only when raw roll is odd; 0 bonus on even.
- Tavla Pionu: neighbor die's result shows +1 in log.
- Nazar Boncuğu: first health loss blocked, used flag set, subsequent losses applied normally.

**Manual Play Mode test checklist:**
- [ ] Equip Telve Büyüsü to D6 → roll → confirm log shows +2 bonus.
- [ ] Equip Çay Bardağı Kırığı → roll several times → +3 only on odd raw values.
- [ ] Equip Tavla Pionu with 2 dice → neighbor shows +1.
- [ ] Fail target 3 turns without Nazar → 3 health lost. With Nazar → first loss blocked.

**Common failure symptoms:**
- No bonus shown → BuffEffectFactory not mapping "TelveBuyusu" key correctly.
- Odd/even check inverted → CayBardagiKirigi mod check backwards.
- Neighbor bonus wrong die → Tavla Pionu neighbor index wrong.
- Nazar fires twice → nazarBoncuguUsedThisRun flag not set on first use.

**Safe files to modify:** Each individual `BuffEffect_*.cs` file (isolated changes only).

**Files that should NOT be touched:** `DamageResolver.cs`, `BuffEffectFactory.cs` (except to add new entries).

**Dependencies:** M0–M5.

**Recommended next action:** Test each buff in isolation on a fresh run before testing interactions.

---

### M7 — Rare Buff Pack

**Purpose:** Verify and fix the 5 Rare rarity buff effects, plus HacivatinGolgesi (coded as Rare despite Legendary comment — see known issue below).

**Owned files:**
- `Assets/Scripts/Buffs/BuffEffect_DumanHalkasi.cs` — roll twice, pick higher (RollModifier, step 4)
- `Assets/Scripts/Buffs/BuffEffect_KehribarTespih.cs` — ×1.5 multiplier rounded up (PostRollMultiplier, step 10)
- `Assets/Scripts/Buffs/BuffEffect_OkeyinLaneti.cs` — ±2 to neighbors, -1 to self (NeighborModifier, step 9)
- `Assets/Scripts/Buffs/BuffEffect_MangalKozu.cs` — ×2 if 3+ dice rolled this turn (PostRollMultiplier, step 10)
- `Assets/Scripts/Buffs/BuffEffect_RakiCesareti.cs` — raise effective max by 50% (PreRoll, step 2)
- `Assets/Scripts/Buffs/BuffEffect_HacivatinGolgesi.cs` — copy highest roll this turn (RollOverride, step 6)

> **Known issue:** `HacivatinGolgesi` is listed under `// LEGENDARY` in RuntimeDataInitializer but created with `BuffRarity.Rare`. It appears in the Rare market pool. Confirm whether this is intentional before changing.

**Prices:** 70g, 80g, 90g, 100g, 110g, 120g  
**Capacity costs:** 7, 8, 9, 10, 11, 12

**Systems included:** Only the 6 Rare buff effect files and their DamageResolver step interactions.

**Systems explicitly NOT included:** Common/Legendary buff files, market rarity weights, boss behavior.

**Acceptance criteria:**
- Duman Halkası: log shows two rolls, higher value used.
- Kehribar Tespih: result is `ceil(rawRoll * 1.5)`.
- Okeyin Laneti: both neighbors +2, die itself -1 vs no buff.
- Mangal Közü: ×2 only when rollCount >= 3 this turn.
- Rakı Cesareti: raw roll can exceed base max (e.g. D6 can roll 1–9).
- HacivatinGolgesi: die result equals the highest roll made so far this turn.

**Common failure symptoms:**
- Duman Halkası uses lower roll → comparison sign flipped.
- Kehribar Tespih rounds down → ceiling vs floor error.
- Mangal Közü always active → rollCount check reads wrong field.
- Rakı Cesareti has no visible effect → effectiveMax not updated.
- HacivatinGolgesi copies 0 → highest roll cache empty at step 6.

**Safe files to modify:** Each individual `BuffEffect_*.cs` file (isolated changes only).

**Files that should NOT be touched:** `DamageResolver.cs`.

**Dependencies:** M0–M5, M6 (establish baseline patterns).

**Recommended next action:** Test Duman Halkası and Mangal Közü first — they interact with rollCount state.

---

### M8 — Legendary Buff Pack

**Purpose:** Verify and fix the 5 Legendary rarity buff effects. These are the most complex effects and interact with the pipeline in the most unusual ways.

**Owned files:**
- `Assets/Scripts/Buffs/BuffEffect_FalcininKuresi.cs` — player choice accept/reroll (Utility, step 5)
- `Assets/Scripts/Buffs/BuffEffect_PeygamberDevesi.cs` — critical hit triggers re-roll all dice at 0 AP (CriticalTrigger, step 11)
- `Assets/Scripts/Buffs/BuffEffect_YildizFali.cs` — override result to 25 flat (RollOverride, step 6). D20 only.
- `Assets/Scripts/Buffs/BuffEffect_CiftAltiBuyusu.cs` — ×3 if 2+ dice matched value (TurnEndGlobal, step 13). D20 only.
- `Assets/Scripts/Buffs/BuffEffect_CinliNargile.cs` — ×2 to total damage at turn end (TurnEndGlobal, step 13). D20 only.

> **Note:** FalcininKuresiPanelUI.cs (old UI) and FalcininKuresi require a UI callback mechanism. The old panel UI is unused. The Playtest UI does not currently surface the player choice dialog. This is an unverified path.

**Prices:** 140g, 150g, 180g, 200g, 250g  
**Capacity costs:** 14, 15, 18, 20, 25

**Systems included:** Only the 5 Legendary buff effect files and their DamageResolver step interactions.

**Systems explicitly NOT included:** Other buff packs, boss behavior, UI panels (except FalcininKuresi which needs a choice mechanism).

**Acceptance criteria:**
- Yıldız Falı: roll result always reads as 25 regardless of die value.
- Çift Altı Büyüsü: total ×3 only when 2+ dice share identical raw results.
- Cinli Nargile: total damage exactly doubled at turn end.
- Peygamber Devesi: on max roll (e.g. D6=6), all dice re-roll at 0 AP cost.
- Falcının Küresi: player choice surfaced (NOTE: requires UI work if using Playtest UI).

**Common failure symptoms:**
- Yıldız Falı shows actual roll → override not applied at step 6.
- Çift Altı Büyüsü fires every turn → match detection bug.
- Cinli Nargile doubles instead of applying to total → applied per-die not to total.
- Peygamber Devesi loop infinite → re-roll triggers another critical which re-triggers.
- Falcının Küresi has no effect → callback never resolved.

**Safe files to modify:** Each individual `BuffEffect_*.cs` file (isolated changes only).

**Files that should NOT be touched:** `DamageResolver.cs`, `FalcininKuresiPanelUI.cs` (do not re-activate old UI panel).

**Dependencies:** M0–M5, M6, M7.

**Recommended next action:** Test Yıldız Falı and Cinli Nargile first (no interaction with other buffs). Test Falcının Küresi last (requires UI work).

---

### M9 — Boss System: Zabıta Baskını

**Purpose:** Verify and fix the single boss encounter: Zabıta Baskını. Boss activates at turn 3, seals one buff per turn, absorbs damage, is defeated at 0 HP, awards bonus gold.

**Owned files:**
- `Assets/Scripts/Boss/BossData.cs`
- `Assets/Scripts/Boss/BossInstance.cs`
- `Assets/Scripts/Boss/BossModifier.cs`
- `Assets/Scripts/Boss/BossModifier_ZabitaBaskini.cs`
- `Assets/Scripts/Boss/BossManager.cs`

**Boss configuration** (from RuntimeDataInitializer):
- ID: ZabitaBaskini, DisplayName: Zabıta Baskını
- maxHP: 80, activationTurn: 3, arg1: 1, arg2: 40, arg3: 2, arg4: 20

**Systems included:** Boss activation, seal buff manipulation per turn, damage absorption, defeat condition, gold award on defeat.

**Systems explicitly NOT included:** Buff effects (M6-M8), DamageResolver pipeline (M5), UI display (M10).

**Acceptance criteria:**
- Boss appears in log at turn 3.
- One buff sealed per turn (indicated in log or dice display).
- Total damage applied to boss HP each turn.
- Boss defeated at 0 HP → `GoldBossKill` gold awarded.
- After defeat, sealing stops and game continues.

**Manual Play Mode test checklist:**
- [ ] Press Play → START BOSS debug button → log shows boss activation.
- [ ] Enter Roll Phase → Roll → End Turn → log shows boss HP decreasing.
- [ ] Roll enough damage to defeat boss → log shows defeat and gold reward.
- [ ] After boss defeat → seals no longer applied next turn.

**Common failure symptoms:**
- Boss seals wrong buff → BossModifier_ZabitaBaskini seal selection logic wrong.
- Boss HP goes negative → HP floor missing.
- Gold not awarded on defeat → FireGoldChanged not called on defeat.
- Seals persist after boss defeat → sealedBuffs not cleared on defeat.

**Safe files to modify:** `BossModifier_ZabitaBaskini.cs` (seal logic only), `BossData.cs` (balance values only).

**Files that should NOT be touched:** `BossManager.cs` (do not change activation/damage flow without updating M1 tests).

**Dependencies:** M0–M5.

**Recommended next action:** Use START BOSS debug button to verify activation before testing seal behavior per-turn.

---

### M10 — Playtest UI

**Purpose:** The functional debug interface. Displays all game state and provides controls for all game actions. Not a shippable UI.

**Owned files:**
- `Assets/Scripts/UI/Playtest/PlaytestUIRoot.cs` — MonoBehaviour root, event subscriptions, selected state
- `Assets/Scripts/UI/Playtest/PlaytestStatusPanel.cs` — top status bar
- `Assets/Scripts/UI/Playtest/PlaytestDicePanel.cs` — owned dice + roll buttons
- `Assets/Scripts/UI/Playtest/PlaytestDiceShopPanel.cs` — dice shop
- `Assets/Scripts/UI/Playtest/PlaytestMarketPanel.cs` — market slots
- `Assets/Scripts/UI/Playtest/PlaytestInventoryPanel.cs` — inventory + equip
- `Assets/Scripts/UI/Playtest/PlaytestTurnControlsPanel.cs` — phase buttons
- `Assets/Scripts/UI/Playtest/PlaytestLogPanel.cs` — scrollable log
- `Assets/Scripts/UI/Playtest/PlaytestUIHelpers.cs` — static UI builder helpers
- `Assets/Scripts/UI/Playtest/PlaytestUIStyles.cs` — shared style constants
- `Assets/Scripts/UI/PlaytestUI.cs` — 5-line compatibility shim (`PlaytestUI : PlaytestUIRoot`)

**Inactive UI files (do NOT re-activate):**
- `Assets/Scripts/UI/HUDController.cs`, `DicePanelUI.cs`, `MarketUI.cs`, `BuffInventoryUI.cs`, `TurnPanelUI.cs`, `BossUI.cs`, `DiceShopUI.cs`, `DebugPanelUI.cs`, `LogPanelUI.cs`, `BuffCardUI.cs`, `MarketSlotUI.cs`, `TooltipUI.cs`, `EndRunPanelUI.cs`, `DiceCardUI.cs`, `FalcininKuresiPanelUI.cs`

**Systems included:** UI display only. No gameplay logic. All game actions delegated to manager methods.

**Systems explicitly NOT included:** Any gameplay rule, any manager, any event logic.

**Acceptance criteria:**
- All 5 layout regions visible on Play.
- Status bar displays correct values.
- Phase gating correct on all buttons.
- Dice rows show equipped buffs.
- Log shows messages in real time.
- RefreshAll() triggered by every relevant EventBus event (no stale display).

**Manual Play Mode test checklist:**
- [ ] Full 19-step basic loop (see Section 6).
- [ ] Log scrolls when > 30 lines.
- [ ] Selection text clears on New Run.
- [ ] After equip, dice row shows buff name immediately.

**Common failure symptoms:**
- UI invisible → SceneBootstrapper EnsureUI failed or Canvas missing.
- Panel shows stale data → RefreshAll not subscribed to relevant event.
- Compile error after change → only modify files in `Assets/Scripts/UI/Playtest/`.
- Phase button wrong state → Refresh() in TurnControlsPanel.
- Selection not clearing → OnNewRun not resetting _selectedDice/_selectedBuff.

**Safe files to modify:** Any file in `Assets/Scripts/UI/Playtest/`. Each panel is isolated.

**Files that should NOT be touched:** `SceneBootstrapper.cs` (do not change EnsureUI<PlaytestUI>), inactive UI files in `Assets/Scripts/UI/`.

**Dependencies:** M0–M1 minimum. Can display without M2-M9 but most panels will show empty state.

**Recommended next action:** If any panel shows wrong data, fix that panel file only. Do not touch gameplay logic.

---

### M11 — QA / Test Harness

**Purpose:** Create and maintain a documented test checklist for the complete basic loop. Prevent regression from future changes.

**Owned files:** None yet. Will own test scripts or documented checklists.

**Systems included:** A repeatable set of manual or automated tests covering M0–M10.

**Acceptance criteria:**
- A complete 19-step basic loop checklist exists and passes.
- A per-buff verification table exists (all 15 buffs, expected behavior, pass/fail).
- A bug routing guide is maintained (see Section 4).

**Dependencies:** M0–M10 must be in a known-good state.

**Recommended next action:** Create the checklist document before making any further content changes.

---

### M12 — Future UI Polish

**Purpose:** Replace the Playtest UI with shippable art. This is explicitly deferred until all gameplay is verified.

**Owned files:** Will replace `Assets/Scripts/UI/Playtest/` and the inactive UI files in `Assets/Scripts/UI/`.

**Systems explicitly NOT included:** Any gameplay logic.

**Dependencies:** M0–M11 must all pass.

**Recommended next action:** Do not start until all buff effects and boss behavior are verified.

---

### M13 — Future Content Expansion

**Purpose:** Add new buffs, dice types, bosses, or game modes beyond the current MVP set.

**Owned files:** New files only. Must not modify existing gameplay scripts without milestone justification.

**Dependencies:** M0–M12.

**Recommended next action:** Do not start until M12 is complete.

---

## 3. FILE OWNERSHIP MAP

| File | Primary Milestone | Secondary Milestone | Notes |
|------|------------------|---------------------|-------|
| `Core/SceneBootstrapper.cs` | M0 | — | Do not modify without full boot test |
| `Core/RuntimeDataInitializer.cs` | M0 | — | Balance values only; changing values changes run balance |
| `Core/GameConstants.cs` | M0 | M1, M2 | All numeric balance lives here |
| `Core/GamePhase.cs` | M0 | M1 | Enum order affects phase transitions |
| `Core/TurnManager.cs` | M1 | M5 | Calls DamageResolver at turn end |
| `Core/RunState.cs` | M1 | M2, M3, M4 | Source of truth for all runtime state |
| `Core/TurnState.cs` | M1 | M5 | Per-turn roll context |
| `Core/EventBus.cs` | M1 | M0, M10 | Global event bus — do not add stale subscriptions |
| `Dice/DiceType.cs` | M2 | — | Enum; changing breaks serialization |
| `Dice/DiceData.cs` | M2 | M0 | Data class; add fields only |
| `Dice/DiceInstance.cs` | M2 | M4, M5 | Runtime state per die |
| `Dice/DiceRollResult.cs` | M2 | M5 | Output of DamageResolver per roll |
| `Dice/DiceManager.cs` | M2 | M5 | Calls DamageResolver.Resolve() |
| `Market/DiceShopManager.cs` | M2 | M3 | Delegates to DiceManager.BuyDice |
| `Market/MarketManager.cs` | M3 | M1 | Called by TurnManager.StartTurn() |
| `Market/MarketSlot.cs` | M3 | — | Data class |
| `Market/MarketRoller.cs` | M3 | — | Rarity weight tables |
| `Market/MarketLevelData.cs` | M3 | M0 | Created by RuntimeDataInitializer |
| `Buffs/BuffData.cs` | M4 | M0 | Created by RuntimeDataInitializer |
| `Buffs/BuffInstance.cs` | M4 | M5, M6, M7, M8 | Runtime buff state |
| `Buffs/BuffRarity.cs` | M4 | M3, M6, M7, M8 | Enum; do not reorder |
| `Buffs/BuffTiming.cs` | M4 | M5 | Enum; pipeline step routing depends on this |
| `Combat/DamageResolver.cs` | M5 | M6, M7, M8, M9 | Do not touch without re-testing all buff packs |
| `Combat/DamageStep.cs` | M5 | — | Data class |
| `Combat/DamageLogEntry.cs` | M5 | — | Log data class |
| `Combat/PendingModifier.cs` | M5 | M6, M7 | Neighbor modifier payload |
| `Combat/RollContext.cs` | M5 | M6, M7, M8 | Per-roll context passed to effects |
| `Combat/TurnContext.cs` | M5 | M8 | Turn-wide context for globals |
| `Buffs/BuffEffect.cs` | M5 | M6, M7, M8 | Abstract base class |
| `Buffs/BuffEffectFactory.cs` | M5 | M6, M7, M8 | Maps string IDs → effect classes; add entries only |
| `Buffs/BuffEffect_TelveBuyusu.cs` | M6 | M5 | Common |
| `Buffs/BuffEffect_CayBardagiKirigi.cs` | M6 | M5 | Common |
| `Buffs/BuffEffect_TavlaPionu.cs` | M6 | M5 | Common; neighbor modifier |
| `Buffs/BuffEffect_NazarBoncugu.cs` | M6 | M1 | Common; uses RunState.nazarBoncuguUsedThisRun |
| `Buffs/BuffEffect_DumanHalkasi.cs` | M7 | M5 | Rare |
| `Buffs/BuffEffect_KehribarTespih.cs` | M7 | M5 | Rare |
| `Buffs/BuffEffect_OkeyinLaneti.cs` | M7 | M5 | Rare; neighbor modifier |
| `Buffs/BuffEffect_MangalKozu.cs` | M7 | M5 | Rare; reads rollCount from context |
| `Buffs/BuffEffect_RakiCesareti.cs` | M7 | M5 | Rare; modifies effectiveMax |
| `Buffs/BuffEffect_HacivatinGolgesi.cs` | M7 | M5 | **Coded as Rare, commented as Legendary** — verify intent |
| `Buffs/BuffEffect_FalcininKuresi.cs` | M8 | M5, M10 | Legendary; needs player-choice UI |
| `Buffs/BuffEffect_PeygamberDevesi.cs` | M8 | M5 | Legendary; re-roll all at 0 AP |
| `Buffs/BuffEffect_YildizFali.cs` | M8 | M5 | Legendary; D20 only |
| `Buffs/BuffEffect_CiftAltiBuyusu.cs` | M8 | M5 | Legendary; D20 only; TurnEndGlobal |
| `Buffs/BuffEffect_CinliNargile.cs` | M8 | M5 | Legendary; D20 only; TurnEndGlobal |
| `Boss/BossData.cs` | M9 | M0 | Created by RuntimeDataInitializer |
| `Boss/BossInstance.cs` | M9 | M1 | Runtime boss state |
| `Boss/BossModifier.cs` | M9 | — | Abstract base |
| `Boss/BossModifier_ZabitaBaskini.cs` | M9 | M5 | Seal logic; interacts with DamageResolver step 1 |
| `Boss/BossManager.cs` | M9 | M1 | Called from TurnManager |
| `UI/Playtest/PlaytestUIRoot.cs` | M10 | — | Root; owns EventBus subscriptions |
| `UI/Playtest/PlaytestStatusPanel.cs` | M10 | — | Isolated panel |
| `UI/Playtest/PlaytestDicePanel.cs` | M10 | — | Isolated panel |
| `UI/Playtest/PlaytestDiceShopPanel.cs` | M10 | — | Isolated panel |
| `UI/Playtest/PlaytestMarketPanel.cs` | M10 | — | Isolated panel |
| `UI/Playtest/PlaytestInventoryPanel.cs` | M10 | — | Isolated panel |
| `UI/Playtest/PlaytestTurnControlsPanel.cs` | M10 | — | Isolated panel |
| `UI/Playtest/PlaytestLogPanel.cs` | M10 | — | Isolated panel |
| `UI/Playtest/PlaytestUIHelpers.cs` | M10 | — | Shared helpers |
| `UI/Playtest/PlaytestUIStyles.cs` | M10 | — | Shared constants |
| `UI/PlaytestUI.cs` | M10 | — | 5-line shim; do not add logic here |
| `UI/HUDController.cs` | M12 | — | Inactive; do not activate |
| `UI/MarketUI.cs` | M12 | — | Inactive; do not activate |
| `UI/DicePanelUI.cs` | M12 | — | Inactive; do not activate |
| `UI/BuffInventoryUI.cs` | M12 | — | Inactive; do not activate |
| `UI/TurnPanelUI.cs` | M12 | — | Inactive; do not activate |
| `UI/BossUI.cs` | M12 | — | Inactive; do not activate |
| `UI/DiceShopUI.cs` | M12 | — | Inactive; do not activate |
| `UI/DebugPanelUI.cs` | M12 | — | Inactive; do not activate |
| `UI/LogPanelUI.cs` | M12 | — | Inactive; do not activate |
| `UI/BuffCardUI.cs` | M12 | — | Inactive; do not activate |
| `UI/MarketSlotUI.cs` | M12 | — | Inactive; do not activate |
| `UI/TooltipUI.cs` | M12 | — | Inactive; do not activate |
| `UI/EndRunPanelUI.cs` | M12 | — | Inactive; do not activate |
| `UI/DiceCardUI.cs` | M12 | — | Inactive; do not activate |
| `UI/FalcininKuresiPanelUI.cs` | M12 | M8 | Inactive; needed for Falcının Küresi eventually |
| `Save/SaveManager.cs` | — | — | Exists but not integrated; treat as inert |

---

## 4. BUG ROUTING GUIDE

> When you see this symptom → inspect this milestone first.

| Symptom | Primary Milestone | Secondary | Notes |
|---------|-------------------|-----------|-------|
| Blank screen / UI invisible | M10 | M0 | Check SceneBootstrapper, EnsureUI, Canvas |
| Compile error after UI change | M10 | — | Only M10 files should be modified for UI |
| Compile error after game logic change | The affected milestone | — | Identify which system file changed |
| Status bar shows stale or wrong values | M10 (PlaytestStatusPanel) | M1, M2 | Check EventBus subscription in PlaytestUIRoot |
| Roll button disabled in RollPhase | M10 (PlaytestDicePanel) | M2 (CanRollDice) | Check phase + AP check |
| Roll button enabled in MarketPhase | M10 (PlaytestDicePanel) | M2 | Phase check in BuildDiceRow |
| AP not decreasing after roll | M2 (DiceManager) | M5 (DamageResolver) | Check SpendAP call path |
| Damage not accumulating | M5 (DamageResolver) | M2 | Check TurnState.totalDamage |
| Buff bought but not visible in inventory | M10 (PlaytestInventoryPanel) | M4 | Check OnBuffBought event subscription |
| Buff visible in inventory but Equip fails | M4 (DiceManager.EquipBuff) | M10 | Check capacity check and MarketPhase gate |
| Equipped buff not shown in dice row | M10 (PlaytestDicePanel) | M4 | Check equippedBuffs in BuildDiceRow |
| Market has wrong number of slots | M3 (MarketManager) | M10 | Check GenerateMarket / MarketSlotCount |
| Market slot shows wrong buff | M3 (MarketRoller) | — | Check rarity weight table |
| Market buttons active in RollPhase | M10 (PlaytestMarketPanel) | M1 | Phase gate in Refresh |
| Reroll cost wrong | M3 (MarketLevelData) | M0 | Check RuntimeDataInitializer |
| Gold not updating after purchase | M3/M4 (BuyBuff/BuyDice) | M1 | Check FireGoldChanged call |
| Phase buttons wrong state | M10 (PlaytestTurnControlsPanel) | M1 | Check Refresh() in TurnControlsPanel |
| Enter Roll Phase button disabled in MarketPhase | M10 | M1 | runActive check |
| End Turn / Pass Turn active in MarketPhase | M10 | M1 | inRoll check wrong |
| Turn counter not incrementing | M1 (TurnManager.EndTurn) | — | Check currentTurn++ |
| Health not decreasing on fail | M1 (TurnManager.EndTurn) | M6 (Nazar) | Check ModifyHealth / Nazar block |
| Run never ends after 3 health loss | M1 (TurnManager.EndRun) | — | Check died return value |
| Log shows no messages | M10 (PlaytestLogPanel) | M0 | Check OnLogMessage subscription |
| Log shows duplicate messages | M0 (EventBus.ClearAll) | M10 | Double subscription on restart |
| New Run duplicates events | M0 (EventBus.ClearAll) | M10 | ClearAll must fire before new subscriptions |
| New Run doesn't reset selection | M10 (PlaytestUIRoot.OnNewRun) | — | _selectedDice/_selectedBuff reset |
| Damage calculation wrong | M5 (DamageResolver) | Relevant buff pack | Re-test full pipeline |
| Buff effect not triggering | Relevant buff pack M6/M7/M8 | M5 (step order) | Check BuffEffectFactory mapping |
| Buff effect fires on wrong timing | M5 (DamageResolver step) | Relevant buff | Check BuffTiming enum |
| Boss not appearing at turn 3 | M9 (BossManager) | M1 (ShouldActivateOnTurn) | Check activationTurn |
| Boss seals wrong buff | M9 (BossModifier_ZabitaBaskini) | — | Seal selection logic |
| Boss HP not decreasing | M9 (BossManager.ApplyDamage) | M1 | Check ApplyDamage call in TurnManager |
| Boss defeat gold not awarded | M9 (BossManager) | M1 | Check FireGoldChanged on defeat |
| HacivatinGolgesi appears in Common pool | M0 (RuntimeDataInitializer) | M3 | BuffRarity.Rare vs Legendary discrepancy |

---

## 5. CHANGE SAFETY RULES

These rules apply to all future changes by any agent or developer.

1. **Never rewrite the whole project for a local bug.** Identify the milestone that owns the broken behavior. Modify only that milestone's files.

2. **Never modify `DamageResolver.cs` while fixing UI layout.** If the display is wrong, the problem is in M10. DamageResolver is M5 and is never the cause of display-only bugs.

3. **Never modify Playtest UI files while fixing buff math.** Buff math is M5-M8. If a buff calculates wrong but displays correctly, do not touch M10 files.

4. **Never change `RuntimeDataInitializer.cs` values without updating this document.** Balance values (health, gold, AP, target scores, buff prices, boss HP) are documented here. A change without a doc update makes this map incorrect.

5. **Never change `GameConstants.cs` without updating this document.** Same reason.

6. **Never add new gameplay content (buffs, dice, bosses) before existing acceptance tests pass.** Verify M6 before adding a new Common buff. Verify M9 before adding a new boss.

7. **Never re-activate old UI scripts** (`HUDController`, `MarketUI`, `DicePanelUI`, etc.) without a full M12 planning milestone. These are not compatible with the current boot architecture.

8. **Every fix must state: which files were modified, which milestone was affected, and whether the basic loop still passes** (Section 6 checklist).

9. **Every fix must preserve the 19-step basic loop.** If any step breaks, revert the change before moving on.

10. **Never modify `EventBus.cs` structure without checking all subscribers.** Adding a new event is safe. Removing or renaming existing events breaks all listeners silently.

11. **Never change `BuffRarity.cs` or `BuffTiming.cs` enum values.** These enums are used for serialization and pipeline routing. Reordering them without a full migration breaks every buff in the project.

12. **Never change `RunState.cs` field names.** Field names are used for save/load compatibility (when SaveManager is integrated). Adding fields is safe; renaming or removing is not.

---

## 6. BASIC LOOP BASELINE

> **DO NOT BREAK THIS BASELINE.** Every change must leave this flow working end-to-end.

```
Press Play
 └→ SceneBootstrapper creates managers and PlaytestUI
 └→ RuntimeDataInitializer.Start() builds data and calls StartNewRun()
 └→ Playtest UI appears

See status bar
 └→ Tur:1 | Faz:MarketPhase | Altın:15 | AP:6/6
 └→ Can:3 | Hedef:8 | Hasar:0 | MktLvl:1

See owned dice
 └→ 1× Kahve Zarı (D6) | AP:1 | Cap:0/10 | Buff yok
 └→ Roll button shows [ROLL KAPALI]

See 4 market buffs
 └→ Each slot shows name, rarity, price, capacity, description
 └→ [AL] buttons enabled if gold ≥ price

Buy a buff
 └→ Gold decreases by buff price
 └→ Slot shows [SATILDI]
 └→ OnBuffBought fires → UI refreshes

See buff in inventory
 └→ ■ ENVANTER panel shows the buff row
 └→ Selection text: "Seçili Zar: (yok) / Seçili Buff: (yok)"

Select die
 └→ Click [SEÇ] on dice row
 └→ Die row highlights green
 └→ Selection text: "Seçili Zar: Kahve Zarı"

Select buff
 └→ Click [SEÇ] on inventory row
 └→ Buff row highlights
 └→ Selection text: "Seçili Buff: <buff name>"
 └→ Equip button becomes enabled

Equip buff to die
 └→ Click [ EQUIP: SEÇİLİ BUFF → SEÇİLİ ZAR ]
 └→ Buff disappears from inventory
 └→ Dice row shows buff name in info line

Enter Roll Phase
 └→ Click [ ENTER ROLL PHASE ]
 └→ Market [AL] / Reroll / LevelUp buttons grey out
 └→ Dice Shop buttons grey out
 └→ Equip button greys out
 └→ Roll button activates: [ROLL 1AP]

Roll die
 └→ Click [ROLL 1AP]
 └→ AP decreases by 1
 └→ Log shows roll result and any buff bonuses
 └→ Status bar Hasar updates

AP decreases visibly
 └→ Status bar: AP:5/6 after first roll
 └→ Roll button greys out when AP = 0

Log updates in real time
 └→ Each event logged immediately
 └→ Scrollable

End Turn
 └→ Click [ END TURN ]
 └→ Log shows: "Tur sonu toplam hasar: X"
 └→ Log shows pass (✅) or fail (❌) vs target (8 on turn 1)
 └→ Gold awarded (+15 tur ödülü, optionally +10 efficiency)
 └→ Health modified if failed

Target / Gold / Health resolves
 └→ Status bar updates with new gold/health
 └→ Turn counter increments

Next Market Phase starts
 └→ Faz: MarketPhase
 └→ Market refreshes with new buff slots
 └→ Roll button deactivates
 └→ Market/Equip/Shop buttons reactivate
 └→ AP refreshes (AP:6/6 or partial)
```

---

## 7. NEXT RECOMMENDED MILESTONES

### Priority 1: M11 — QA Checklist

**Why now:** The basic loop works and the UI is stable. Before adding any new content or fixing any buff, we need a written pass/fail record of what currently works. Without M11, every future fix is flying blind — we can break things and not know it. The milestone map (this document) is the planning layer; M11 is the execution record.

**Deliverable:** A test results table for all 15 buffs (equip, roll, effect visible), the basic loop, and phase transitions. Should take 1-2 focused play sessions to complete.

### Priority 2: M6 — Common Buff Pack Verification

**Why next:** The 4 Common buffs (Telve Büyüsü, Çay Bardağı Kırığı, Tavla Pionu, Nazar Boncuğu) are the cheapest and most frequently encountered. They are the easiest to verify and represent the baseline for understanding how the DamageResolver pipeline behaves with real buff effects. Verifying M6 before M7/M8 ensures the pipeline foundation is correct.

**Approach:** Test each buff in isolation. Start with Telve Büyüsü (+2 flat) as the simplest possible effect. Then Çay Bardağı Kırığı (odd/even check). Then Nazar Boncuğu (fail 3 turns, verify first block then no block).

### Priority 3: M9 — Boss System Verification

**Why:** The boss activates automatically at turn 3, meaning it cannot be avoided during normal play testing of M7/M8. Verifying M9 before diving into Rare/Legendary buffs means the seal behavior is understood and won't be confused with buff calculation bugs. Use the START BOSS debug button to test it in isolation before relying on the turn 3 trigger.

**Approach:** Verify activation at turn 3, verify HP reduction per turn, verify defeat condition, then verify seal behavior does not break normal rolling.

---

*End of milestone_map.md*
