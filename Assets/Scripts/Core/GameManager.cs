using System.Collections.Generic;
using UnityEngine;
using MistikKiraathane.Dice;
using MistikKiraathane.Buffs;
using MistikKiraathane.Combat;
using MistikKiraathane.Market;
using MistikKiraathane.Boss;

namespace MistikKiraathane.Core
{
    /// <summary>
    /// Lightweight orchestrator. Initializes RunState, creates starting dice,
    /// connects all managers. NOT a god class.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        [Header("Managers (auto-found or assigned)")]
        public TurnManager turnManager;
        public DiceManager diceManager;
        public MarketManager marketManager;
        public DiceShopManager diceShopManager;
        public BossManager bossManager;
        public GlobalPassiveManager globalPassiveManager;

        // Data (set by RuntimeDataInitializer)
        [HideInInspector] public List<DiceData> allDiceData = new List<DiceData>();
        [HideInInspector] public List<BuffData> allBuffData = new List<BuffData>();
        [HideInInspector] public BossData bossData;
        [HideInInspector] public List<MarketLevelData> marketLevelData = new List<MarketLevelData>();
        [HideInInspector] public List<GlobalPassiveData> allGlobalPassiveData = new List<GlobalPassiveData>();

        // Runtime
        public RunState CurrentRun { get; private set; }
        public DamageResolver Resolver { get; private set; }

        private void Awake()
        {
            // Optional: fallback find, but SceneBootstrapper should explicit inject
            if (turnManager == null) turnManager = GetComponent<TurnManager>();
            if (diceManager == null) diceManager = GetComponent<DiceManager>();
            if (marketManager == null) marketManager = GetComponent<MarketManager>();
            if (diceShopManager == null) diceShopManager = GetComponent<DiceShopManager>();
            if (bossManager == null) bossManager = GetComponent<BossManager>();
            if (globalPassiveManager == null) globalPassiveManager = GetComponent<GlobalPassiveManager>();
        }

        public void Initialize(TurnManager tm, DiceManager dm, MarketManager mm, DiceShopManager dsm, BossManager bm, GlobalPassiveManager gpm)
        {
            turnManager = tm;
            diceManager = dm;
            marketManager = mm;
            diceShopManager = dsm;
            bossManager = bm;
            globalPassiveManager = gpm;
        }

        /// <summary>
        /// Start a new run. Called by RuntimeDataInitializer after data is ready,
        /// or by the debug panel for restart.
        /// </summary>
        public void StartNewRun()
        {
            if (diceManager == null || turnManager == null || marketManager == null)
            {
                Debug.LogError("GameManager: StartNewRun called before managers were initialized!");
                return;
            }

            Resolver = new DamageResolver();
            CurrentRun = new RunState();
            CurrentRun.runSeed = UnityEngine.Random.Range(0, int.MaxValue);
            Debug.Log($"[RUN DEBUG] Seed: {CurrentRun.runSeed}");

            // Create starting die: 1x D6 (Kahve Zarı)
            DiceData d6Data = allDiceData.Find(d => d.diceType == DiceType.D6);
            if (d6Data != null)
            {
                var startDice = new DiceInstance(d6Data);
                CurrentRun.allDice.Add(startDice);
                Debug.Log($"[DICE DEBUG] StartNewRun created dice count: {CurrentRun.allDice.Count}");
                Debug.Log($"[DICE DEBUG] Owned die after new run: {startDice.diceData.displayName} / {startDice.uniqueId}");
            }
            else
            {
                Debug.LogError("D6 DiceData not found! Cannot create starting die.");
            }

            // Initialize managers
            globalPassiveManager.Initialize(CurrentRun, allGlobalPassiveData);
            diceManager.Initialize(CurrentRun, Resolver, globalPassiveManager);
            marketManager.Initialize(CurrentRun, allBuffData, marketLevelData, globalPassiveManager);
            diceShopManager.Initialize(CurrentRun, allDiceData, diceManager);
            bossManager.Initialize(CurrentRun, bossData);
            turnManager.Initialize(CurrentRun, Resolver, diceManager, marketManager, bossManager, globalPassiveManager);

            // Fire event for UI after managers are ready
            EventBus.FireDiceListChanged();

            EventBus.FireRunStarted();
            EventBus.FireLogMessage("═══════════════════════════════════════");
            EventBus.FireLogMessage("      MİSTİK KIRAATHANE — Yeni Run      ");
            EventBus.FireLogMessage("═══════════════════════════════════════");
            EventBus.FireLogMessage($"Can: {CurrentRun.health} | Altın: {CurrentRun.gold} | AP: {CurrentRun.currentAP}/{CurrentRun.maxAP}");
            EventBus.FireLogMessage($"Başlangıç zarı: {d6Data?.displayName ?? "?"}");
            EventBus.FireLogMessage($"Seed: {CurrentRun.runSeed}");

            // Start first turn
            turnManager.StartTurn();
        }

        /// <summary>
        /// Debug: Give the player gold.
        /// </summary>
        public void DebugAddGold(int amount)
        {
            CurrentRun.AddGold(amount);
            EventBus.FireLogMessage($"[DEBUG] +{amount} Altın");
        }

        /// <summary>
        /// Debug: Set AP to max.
        /// </summary>
        public void DebugFullAP()
        {
            CurrentRun.currentAP = CurrentRun.maxAP;
            EventBus.FireAPChanged(CurrentRun.currentAP, CurrentRun.maxAP);
            EventBus.FireLogMessage("[DEBUG] AP tam dolduruldu.");
        }

        /// <summary>
        /// Debug: Set health to max.
        /// </summary>
        public void DebugFullHealth()
        {
            CurrentRun.health = GameConstants.StartingHealth;
            EventBus.FireHealthChanged(CurrentRun.health, 0);
            EventBus.FireLogMessage("[DEBUG] Can tam dolduruldu.");
        }

        /// <summary>
        /// Debug: Give a random buff of specified rarity.
        /// </summary>
        public void DebugGiveBuff(BuffRarity rarity)
        {
            var candidates = allBuffData.FindAll(b => b.rarity == rarity);
            if (candidates.Count == 0)
            {
                EventBus.FireLogMessage($"[DEBUG] {rarity} rarity buff bulunamadı.");
                return;
            }
            var data = candidates[Random.Range(0, candidates.Count)];
            var instance = new BuffInstance(data);
            CurrentRun.inventory.Add(instance);
            EventBus.FireLogMessage($"[DEBUG] {data.displayName} ({rarity}) envantere eklendi.");
            EventBus.FireBuffBought(instance);
        }

        /// <summary>
        /// Debug: Add a die of specified type.
        /// </summary>
        public void DebugAddDice(DiceType type)
        {
            var data = allDiceData.Find(d => d.diceType == type);
            if (data == null)
            {
                EventBus.FireLogMessage($"[DEBUG] {type} zar verisi bulunamadı.");
                return;
            }
            if (CurrentRun.allDice.Count >= GameConstants.MaxDiceCount)
            {
                EventBus.FireLogMessage($"[DEBUG] Maksimum zar sayısına ulaşıldı.");
                return;
            }
            var dice = new DiceInstance(data);
            CurrentRun.allDice.Add(dice);
            Debug.Log($"[DICE DEBUG] Debug added die: {data.displayName}");
            Debug.Log($"[DICE DEBUG] Total owned dice after debug add: {CurrentRun.allDice.Count}");
            EventBus.FireLogMessage($"[DEBUG] {data.displayName} eklendi.");
            EventBus.FireDiceBought(dice);
            EventBus.FireDiceListChanged();
        }

        /// <summary>
        /// Debug: Start the boss immediately.
        /// </summary>
        public void DebugStartBoss()
        {
            bossManager.ActivateBoss();
        }

        /// <summary>
        /// Debug: Set boss HP to 1.
        /// </summary>
        public void DebugSetBossHP1()
        {
            bossManager.DebugSetBossHP(1);
        }
    }
}
