using UnityEngine;

namespace MistikKiraathane.Market
{
    /// <summary>
    /// ScriptableObject data for a market level configuration.
    /// Defines rarity weights and costs for each market level.
    /// </summary>
    [CreateAssetMenu(fileName = "NewMarketLevel", menuName = "MistikKiraathane/MarketLevelData")]
    public class MarketLevelData : ScriptableObject
    {
        [Header("Level")]
        public int level;
        public int slotCount = 4;

        [Header("Rarity Weights (must sum to 100)")]
        [Range(0, 100)] public int commonChance;
        [Range(0, 100)] public int uncommonChance;
        [Range(0, 100)] public int rareChance;
        [Range(0, 100)] public int legendaryChance;

        [Header("Costs")]
        public int rerollCost;
        public int levelUpCost; // 0 for starting level (no cost to reach it)

        public static MarketLevelData Create(int level, int commonChance, int uncommonChance,
            int rareChance, int legendaryChance, int rerollCost, int levelUpCost)
        {
            var data = CreateInstance<MarketLevelData>();
            data.level = level;
            data.slotCount = 4;
            data.commonChance = commonChance;
            data.uncommonChance = uncommonChance;
            data.rareChance = rareChance;
            data.legendaryChance = legendaryChance;
            data.rerollCost = rerollCost;
            data.levelUpCost = levelUpCost;
            data.name = $"MarketLevel_{level}";
            return data;
        }
    }
}
