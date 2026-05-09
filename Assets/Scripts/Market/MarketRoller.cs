using System.Collections.Generic;
using UnityEngine;
using MistikKiraathane.Buffs;

namespace MistikKiraathane.Market
{
    /// <summary>
    /// Generates random buff offerings based on market level rarity weights.
    /// </summary>
    public class MarketRoller
    {
        private List<BuffData> _allBuffs;

        public MarketRoller(List<BuffData> allBuffs)
        {
            _allBuffs = allBuffs;
        }

        /// <summary>
        /// Roll a random buff based on rarity weights from the market level.
        /// </summary>
        public BuffData RollBuff(MarketLevelData levelData)
        {
            BuffRarity rarity = RollRarity(levelData);
            return GetRandomBuffByRarity(rarity);
        }

        /// <summary>
        /// Determine rarity based on weighted random from market level data.
        /// Order: Common → Uncommon → Rare → Legendary.
        /// </summary>
        private BuffRarity RollRarity(MarketLevelData levelData)
        {
            int roll = Random.Range(0, 100);
            if (roll < levelData.commonChance)
                return BuffRarity.Common;
            if (roll < levelData.commonChance + levelData.uncommonChance)
                return BuffRarity.Uncommon;
            if (roll < levelData.commonChance + levelData.uncommonChance + levelData.rareChance)
                return BuffRarity.Rare;
            return BuffRarity.Legendary;
        }

        /// <summary>
        /// Get a random buff of the specified rarity.
        /// Falls back to any buff if no buff of the target rarity exists.
        /// </summary>
        public BuffData GetRandomBuffByRarity(BuffRarity rarity)
        {
            var candidates = _allBuffs.FindAll(b => b.rarity == rarity);
            if (candidates.Count == 0)
            {
                // Fallback: pick any buff
                candidates = _allBuffs;
            }
            if (candidates.Count == 0) return null;

            return candidates[Random.Range(0, candidates.Count)];
        }

        /// <summary>
        /// Returns the cheapest buff of the given rarity. Used for first-market affordability guarantee.
        /// </summary>
        public BuffData GetCheapestBuffByRarity(BuffRarity rarity)
        {
            var candidates = _allBuffs.FindAll(b => b.rarity == rarity);
            if (candidates.Count == 0) return null;
            BuffData cheapest = candidates[0];
            foreach (var b in candidates)
                if (b.price < cheapest.price) cheapest = b;
            return cheapest;
        }
    }
}
