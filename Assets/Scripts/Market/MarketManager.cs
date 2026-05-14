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
        private GlobalPassiveManager _globalPassiveManager;

        public List<MarketSlot> CurrentSlots => _currentSlots;
        public MarketLevelData CurrentLevelData => GetCurrentLevelData();

        // Dynamic reroll cost: base + (rerollCount * 2); single -1 discount from Rehin OR Coupon (no stack); min 1.
        public int CurrentRerollCost
        {
            get
            {
                int cost = GetCurrentLevelData().rerollCost + (_runState.rerollCountThisTurn * 2);

                bool hasRehinDiscount = false;
                foreach (var d in _runState.allDice)
                {
                    foreach (var b in d.equippedBuffs)
                    {
                        if (b.buffData.effectClassId == "RehinBileklik" && !b.isSealedThisTurn && !b.isSpent)
                        { hasRehinDiscount = true; break; }
                    }
                    if (hasRehinDiscount) break;
                }

                // Coupon only applies to first reroll of the turn; does not stack with Rehin
                bool hasCouponDiscount = _globalPassiveManager != null
                    && _globalPassiveManager.HasRerollCoupon()
                    && _runState.rerollCountThisTurn == 0;

                int discount = (hasRehinDiscount || hasCouponDiscount) ? 1 : 0;
                return Mathf.Max(1, cost - discount);
            }
        }

        public void Initialize(RunState runState, List<BuffData> allBuffs, List<MarketLevelData> marketLevels,
            GlobalPassiveManager globalPassiveManager = null)
        {
            _runState = runState;
            _roller = new MarketRoller(allBuffs);
            _marketLevels = marketLevels;
            _globalPassiveManager = globalPassiveManager;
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
        /// Generate a fresh market. Slot count and prices are turn-dependent.
        /// </summary>
        public void GenerateMarket()
        {
            Debug.Log("[MARKET DEBUG] GenerateMarket called");
            _currentSlots.Clear();
            var levelData = GetCurrentLevelData();
            int slotCount = GameConstants.GetMarketSlotCountForTurn(_runState.currentTurn);

            for (int i = 0; i < slotCount; i++)
            {
                var slot = new MarketSlot(i);
                slot.buffData = _roller.RollBuff(levelData);
                _currentSlots.Add(slot);
                Debug.Log($"[MARKET DEBUG] Slot {i}: {(slot.buffData != null ? slot.buffData.displayName : "null")} / {slot.buffData?.rarity} / {slot.buffData?.price}");
            }

            if (_runState.currentTurn == 1)
                ApplyFirstMarketGuarantee();

            ApplyPriceScaling();

            Debug.Log($"[MARKET DEBUG] Generated slots count: {_currentSlots.Count}");
            EventBus.FireMarketRefreshed();
            EventBus.FireLogMessage($"Market yenilendi. (Seviye {_runState.marketLevel})");
        }

        private void ApplyPriceScaling()
        {
            int turn = _runState.currentTurn;
            foreach (var slot in _currentSlots)
                slot.slotPrice = slot.buffData != null
                    ? GameConstants.GetScaledPrice(slot.buffData.price, turn)
                    : 0;
        }

        private void ApplyFirstMarketGuarantee()
        {
            // Ensure at least 2 Common buffs
            int commonCount = _currentSlots.FindAll(s => s.buffData?.rarity == BuffRarity.Common).Count;
            for (int i = 0; commonCount < 2 && i < _currentSlots.Count; i++)
            {
                if (_currentSlots[i].buffData?.rarity != BuffRarity.Common)
                {
                    var common = _roller.GetRandomBuffByRarity(BuffRarity.Common);
                    if (common != null)
                    {
                        _currentSlots[i].buffData = common;
                        commonCount++;
                    }
                }
            }

            // Ensure at least 1 affordable buff (price <= current gold)
            bool hasAffordable = _currentSlots.Exists(s =>
                s.buffData != null && s.buffData.price <= _runState.gold);
            if (!hasAffordable)
            {
                var cheapest = _roller.GetCheapestBuffByRarity(BuffRarity.Common);
                if (cheapest != null)
                {
                    int worstIdx = 0;
                    int maxPrice = 0;
                    for (int i = 0; i < _currentSlots.Count; i++)
                    {
                        if (_currentSlots[i].buffData != null && _currentSlots[i].buffData.price > maxPrice)
                        {
                            maxPrice = _currentSlots[i].buffData.price;
                            worstIdx = i;
                        }
                    }
                    _currentSlots[worstIdx].buffData = cheapest;
                }
            }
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

            if (_runState.gold < slot.slotPrice)
                return $"Yetersiz altın. {slot.buffData.displayName} için {slot.slotPrice} Altın gerekli, mevcut: {_runState.gold}";

            // Purchase
            _runState.AddGold(-slot.slotPrice);
            var buffInstance = new BuffInstance(slot.buffData);
            _runState.inventory.Add(buffInstance);
            slot.isSold = true;

            EventBus.FireLogMessage($"{slot.buffData.displayName} satın alındı! (-{slot.slotPrice} Altın)");
            EventBus.FireBuffBought(buffInstance);
            return null;
        }

        /// <summary>
        /// Reroll the entire market. Cost escalates per reroll within the same turn.
        /// Returns error message or null if successful.
        /// </summary>
        public string RerollMarket()
        {
            int cost = CurrentRerollCost;
            if (_runState.gold < cost)
                return $"Yetersiz altın. Reroll için {cost} Altın gerekli, mevcut: {_runState.gold}";

            _runState.AddGold(-cost);
            _runState.rerollCountThisTurn++;
            EventBus.FireLogMessage($"Market yeniden atıldı. (-{cost} Altın)");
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
