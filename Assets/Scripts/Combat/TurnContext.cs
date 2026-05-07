using System;
using System.Collections.Generic;
using MistikKiraathane.Dice;

namespace MistikKiraathane.Combat
{
    /// <summary>
    /// Broader turn-level context for turn-end global effects.
    /// </summary>
    [Serializable]
    public class TurnContext
    {
        public int turnNumber;
        public int targetScore;
        public int totalDamage;
        public List<DiceRollResult> allRollResults;
        public int diceRolledCount;

        public TurnContext()
        {
            allRollResults = new List<DiceRollResult>();
        }
    }
}
