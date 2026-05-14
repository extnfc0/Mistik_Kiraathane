using System;
using System.Collections.Generic;
using MistikKiraathane.Dice;
using MistikKiraathane.Buffs;
using MistikKiraathane.Boss;

namespace MistikKiraathane.Core
{
    /// <summary>
    /// Persistent state for the current run.
    /// Tracks health, gold, AP, dice, inventory, boss, and run metadata.
    /// </summary>
    [Serializable]
    public class RunState
    {
        // Resources
        public int health;
        public int gold;
        public int currentAP;
        public int maxAP;

        // Turn tracking
        public int currentTurn;
        public bool isRunActive;
        public bool runWon;

        // Reroll tracking — reset each turn, used for escalating reroll cost
        public int rerollCountThisTurn;

        // Market
        public int marketLevel;

        // Dice collection
        public List<DiceInstance> allDice = new List<DiceInstance>();

        // Buff inventory (unequipped buffs)
        public List<BuffInstance> inventory = new List<BuffInstance>();

        // Boss
        public BossInstance currentBoss;

        // Nazar Boncuğu tracking - have we blocked health loss this run?
        public bool nazarBoncuguUsedThisRun;

        // Random seed for reproducibility
        public int runSeed;

        // Global Passive system
        public List<GlobalPassiveInstance> ownedGlobalPassives = new List<GlobalPassiveInstance>();
        public int globalPassiveSlots = 3;
        public List<GlobalPassiveData> globalPassiveMarketOffers = new List<GlobalPassiveData>();

        public RunState()
        {
            health = GameConstants.StartingHealth;
            gold = GameConstants.StartingGold;
            currentAP = GameConstants.StartingAP;
            maxAP = GameConstants.MaxAP;
            currentTurn = 1;
            isRunActive = true;
            runWon = false;
            marketLevel = 1;
            rerollCountThisTurn = 0;
            allDice = new List<DiceInstance>();
            inventory = new List<BuffInstance>();
            currentBoss = null;
            nazarBoncuguUsedThisRun = false;
            ownedGlobalPassives = new List<GlobalPassiveInstance>();
            globalPassiveSlots = 3;
            globalPassiveMarketOffers = new List<GlobalPassiveData>();
        }

        /// <summary>
        /// Get the target score for the current turn.
        /// </summary>
        public int GetCurrentTargetScore()
        {
            return GameConstants.GetTargetScore(currentTurn);
        }

        /// <summary>
        /// Modify gold with bounds checking. Fires event.
        /// </summary>
        public void AddGold(int amount)
        {
            int old = gold;
            gold += amount;
            if (gold < 0) gold = 0;
            EventBus.FireGoldChanged(gold, gold - old);
        }

        /// <summary>
        /// Modify health. Fires event. Returns true if player died.
        /// </summary>
        public bool ModifyHealth(int delta)
        {
            int old = health;
            health += delta;
            if (health < 0) health = 0;
            EventBus.FireHealthChanged(health, health - old);
            return health <= 0;
        }

        /// <summary>
        /// Add AP at turn start, capped at maxAP.
        /// </summary>
        public void RefreshAP()
        {
            currentAP = Math.Min(currentAP + GameConstants.APPerTurn, maxAP);
            EventBus.FireAPChanged(currentAP, maxAP);
        }

        /// <summary>
        /// Spend AP. Returns false if insufficient.
        /// </summary>
        public bool SpendAP(int amount)
        {
            if (currentAP < amount) return false;
            currentAP -= amount;
            EventBus.FireAPChanged(currentAP, maxAP);
            return true;
        }

        /// <summary>
        /// Get all equipped buffs across all dice.
        /// </summary>
        public List<BuffInstance> GetAllEquippedBuffs()
        {
            var result = new List<BuffInstance>();
            foreach (var dice in allDice)
            {
                result.AddRange(dice.equippedBuffs);
            }
            return result;
        }

        /// <summary>
        /// Find a dice instance by its unique ID.
        /// </summary>
        public DiceInstance FindDice(string uniqueId)
        {
            return allDice.Find(d => d.uniqueId == uniqueId);
        }

        /// <summary>
        /// Find a buff instance by its unique ID in both inventory and equipped.
        /// </summary>
        public BuffInstance FindBuff(string uniqueId)
        {
            var inv = inventory.Find(b => b.uniqueId == uniqueId);
            if (inv != null) return inv;

            foreach (var dice in allDice)
            {
                var equipped = dice.equippedBuffs.Find(b => b.uniqueId == uniqueId);
                if (equipped != null) return equipped;
            }
            return null;
        }
    }
}
