using System.Collections.Generic;
using UnityEngine;
using MistikKiraathane.Core;
using MistikKiraathane.Buffs;

namespace MistikKiraathane.Market
{
    /// <summary>
    /// Manages the market: generating offerings, buying buffs, rerolling, and leveling up.
    /// </summary>
    public class MarketManager : MonoBehaviour
    {
        private RunState _runState;
        private MarketRoller _roller;
        private List<MarketLevelData> _marketLevels;
        private List<MarketSlot> _currentSlots = new List<MarketSlot>();

        public List<MarketSlot> CurrentSlots => _currentSlots;
        public MarketLevelData CurrentLevelData => GetCurrentLevelData();

        public void Initialize(RunState runState, List<BuffData> allBuffs, List<MarketLevelData> marketLevels)
        {
            _runState = runState;
            _roller = new MarketRoller(allBuffs);
            _marketLevels = marketLevels;
        }

        private MarketLevelData GetCurrentLevelData()
        {
            foreach (var lvl in _marketLevels)
            {
                if (lvl.level == _runState.marketLevel)
                    return lvl;
            }
            return _marketLevels[0];
        }

        /// <summary>
        /// Generate a fresh market with 4 slots.
        /// </summary>
        public void GenerateMarket()
        {
            Debug.Log("[MARKET DEBUG] GenerateMarket called");
            _currentSlots.Clear();
            var levelData = GetCurrentLevelData();

            for (int i = 0; i < levelData.slotCount; i++)
            {
                var slot = new MarketSlot(i);
                slot.buffData = _roller.RollBuff(levelData);
                _currentSlots.Add(slot);
                Debug.Log($"[MARKET DEBUG] Slot {i}: {(slot.buffData != null ? slot.buffData.displayName : "null")} / {slot.buffData?.rarity} / {slot.buffData?.price}");
            }

            Debug.Log($"[MARKET DEBUG] Generated slots count: {_currentSlots.Count}");
            EventBus.FireMarketRefreshed();
            EventBus.FireLogMessage($"Market yenilendi. (Seviye {_runState.marketLevel})");
        }

        /// <summary>
        /// Buy a buff from a market slot.
        /// Returns error message or null if successful.
        /// </summary>
        public string BuyBuff(int slotIndex)
        {
            if (slotIndex < 0 || slotIndex >= _currentSlots.Count)
                return "Geçersiz market slotu.";

            var slot = _currentSlots[slotIndex];
            if (slot.isSold)
                return "Bu slot zaten satıldı.";

            if (slot.buffData == null)
                return "Bu slotta buff yok.";

            if (_runState.gold < slot.buffData.price)
                return $"Yetersiz altın. {slot.buffData.displayName} için {slot.buffData.price} Altın gerekli, mevcut: {_runState.gold}";

            // Purchase
            _runState.AddGold(-slot.buffData.price);
            var buffInstance = new BuffInstance(slot.buffData);
            _runState.inventory.Add(buffInstance);
            slot.isSold = true;

            EventBus.FireLogMessage($"{slot.buffData.displayName} satın alındı! (-{slot.buffData.price} Altın)");
            EventBus.FireBuffBought(buffInstance);
            return null;
        }

        /// <summary>
        /// Reroll the entire market. Costs gold.
        /// Returns error message or null if successful.
        /// </summary>
        public string RerollMarket()
        {
            var levelData = GetCurrentLevelData();
            if (_runState.gold < levelData.rerollCost)
                return $"Yetersiz altın. Reroll için {levelData.rerollCost} Altın gerekli, mevcut: {_runState.gold}";

            _runState.AddGold(-levelData.rerollCost);
            EventBus.FireLogMessage($"Market yeniden atıldı. (-{levelData.rerollCost} Altın)");
            GenerateMarket();
            return null;
        }

        /// <summary>
        /// Level up the market. Costs gold.
        /// Returns error message or null if successful.
        /// </summary>
        public string LevelUpMarket()
        {
            if (_runState.marketLevel >= GameConstants.MaxMarketLevel)
                return $"Market zaten maksimum seviyede ({GameConstants.MaxMarketLevel}).";

            // Find next level data
            MarketLevelData nextLevel = null;
            foreach (var lvl in _marketLevels)
            {
                if (lvl.level == _runState.marketLevel + 1)
                {
                    nextLevel = lvl;
                    break;
                }
            }

            if (nextLevel == null)
                return "Sonraki market seviyesi bulunamadı.";

            if (_runState.gold < nextLevel.levelUpCost)
                return $"Yetersiz altın. Seviye atlama için {nextLevel.levelUpCost} Altın gerekli, mevcut: {_runState.gold}";

            _runState.AddGold(-nextLevel.levelUpCost);
            _runState.marketLevel++;
            EventBus.FireLogMessage($"Market seviyesi yükseltildi! Seviye {_runState.marketLevel} (-{nextLevel.levelUpCost} Altın)");
            EventBus.FireMarketLevelUp(_runState.marketLevel);

            // Regenerate market with new level
            GenerateMarket();
            return null;
        }
    }
}
