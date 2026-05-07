using UnityEngine;

namespace MistikKiraathane.Buffs
{
    /// <summary>
    /// ScriptableObject data definition for a buff.
    /// Created at runtime by RuntimeDataInitializer, or as .asset files in the editor.
    /// </summary>
    [CreateAssetMenu(fileName = "NewBuff", menuName = "MistikKiraathane/BuffData")]
    public class BuffData : ScriptableObject
    {
        [Header("Identity")]
        public string id;
        public string displayName;
        [TextArea(2, 5)]
        public string description;

        [Header("Equip Requirements")]
        public int capacityCost;
        public Dice.DiceType minDiceType = Dice.DiceType.D6;
        public bool d20Only;

        [Header("Economy")]
        public int price;
        public BuffRarity rarity;

        [Header("Effect")]
        public BuffTiming timing;
        public string effectClassId;

        [Header("Stacking")]
        public bool canStack = false;

        /// <summary>
        /// Creates a BuffData instance programmatically.
        /// </summary>
        public static BuffData Create(string id, string displayName, string description,
            int capacityCost, int price, BuffRarity rarity, Dice.DiceType minDiceType,
            bool d20Only, BuffTiming timing, string effectClassId)
        {
            var data = CreateInstance<BuffData>();
            data.id = id;
            data.displayName = displayName;
            data.description = description;
            data.capacityCost = capacityCost;
            data.price = price;
            data.rarity = rarity;
            data.minDiceType = minDiceType;
            data.d20Only = d20Only;
            data.timing = timing;
            data.effectClassId = effectClassId;
            data.name = $"BuffData_{id}";
            return data;
        }

        /// <summary>
        /// Checks if a given dice type can equip this buff.
        /// </summary>
        public bool CanFitOnDice(Dice.DiceType diceType)
        {
            if (d20Only) return diceType == Dice.DiceType.D20;
            return (int)diceType >= (int)minDiceType;
        }
    }
}
