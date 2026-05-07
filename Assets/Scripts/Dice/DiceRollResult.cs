using System;
using System.Collections.Generic;

namespace MistikKiraathane.Dice
{
    /// <summary>
    /// Complete result of resolving one die roll through the DamageResolver pipeline.
    /// Every field is populated by DamageResolver for full transparency.
    /// </summary>
    [Serializable]
    public class DiceRollResult
    {
        // Die identity
        public string diceId;
        public string diceName;

        // Raw roll data
        public List<int> rawRolls = new List<int>();  // All raw rolls (1 normally, 2 for Duman Halkası)
        public int chosenRawRoll;                      // The raw roll value chosen
        public int effectiveMax;                        // Max value after Rakı Cesareti etc.

        // Value pipeline
        public int baseValue;           // = chosenRawRoll (or override from Hacivat/Yıldız Falı)
        public int finalBaseValue;      // = baseValue after overrides, before additives
        public int additiveBonus;       // Total flat bonuses
        public float multiplier;        // Total multiplier (starts at 1.0)
        public int penalty;             // Total penalties
        public int finalDamage;         // Final calculated damage for this die

        // Buff tracking
        public List<string> triggeredBuffs = new List<string>();  // Display names of buffs that activated
        public List<string> skippedBuffs = new List<string>();    // Display names of buffs that were skipped (sealed etc.)

        // Step-by-step log
        public List<Combat.DamageStep> logSteps = new List<Combat.DamageStep>();

        // Flags
        public bool isCritical;
        public bool isEcho;
        public bool usedFalcininKuresiReroll;

        public DiceRollResult()
        {
            rawRolls = new List<int>();
            triggeredBuffs = new List<string>();
            skippedBuffs = new List<string>();
            logSteps = new List<Combat.DamageStep>();
            multiplier = 1f;
        }

        /// <summary>
        /// Build a human-readable summary of this roll.
        /// </summary>
        public string GetSummary()
        {
            string echoTag = isEcho ? " [ECHO]" : "";
            string critTag = isCritical ? " [KRİTİK]" : "";
            return $"{diceName}{echoTag}{critTag}: Atış={chosenRawRoll} → Final={finalDamage}";
        }
    }
}
