using UnityEngine;

namespace MistikKiraathane.Dice
{
    /// <summary>
    /// ScriptableObject data definition for a dice type.
    /// Created at runtime by RuntimeDataInitializer, or as .asset files in the editor.
    /// </summary>
    [CreateAssetMenu(fileName = "NewDice", menuName = "MistikKiraathane/DiceData")]
    public class DiceData : ScriptableObject
    {
        [Header("Identity")]
        public string id;
        public string displayName;

        [Header("Dice Properties")]
        public DiceType diceType;
        public int minValue = 1;
        public int maxValue;

        [Header("Game Values")]
        public int capacity;
        public int apCost;
        public int purchaseCost;

        /// <summary>
        /// Average roll value for display/tooltip purposes.
        /// </summary>
        public float AverageValue => (minValue + maxValue) / 2f;

        /// <summary>
        /// Creates a DiceData instance programmatically.
        /// </summary>
        public static DiceData Create(string id, string displayName, DiceType type,
            int maxValue, int capacity, int apCost, int purchaseCost)
        {
            var data = CreateInstance<DiceData>();
            data.id = id;
            data.displayName = displayName;
            data.diceType = type;
            data.minValue = 1;
            data.maxValue = maxValue;
            data.capacity = capacity;
            data.apCost = apCost;
            data.purchaseCost = purchaseCost;
            data.name = $"DiceData_{id}";
            return data;
        }
    }
}
