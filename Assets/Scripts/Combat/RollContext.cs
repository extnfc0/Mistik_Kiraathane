using System;
using System.Collections.Generic;
using MistikKiraathane.Dice;
using MistikKiraathane.Buffs;
using MistikKiraathane.Boss;
using MistikKiraathane.Core;

namespace MistikKiraathane.Combat
{
    /// <summary>
    /// Input context for a single die roll through the DamageResolver.
    /// Contains everything the resolver needs to calculate damage.
    /// rolledFace is set by DamageResolver after the raw roll is determined.
    /// </summary>
    [Serializable]
    public class RollContext
    {
        public DiceInstance diceInstance;
        public bool isEchoRoll;
        public bool isFreeRoll;
        public int currentTurn;
        public int currentAP;
        public List<BuffInstance> equippedBuffs;
        public List<string> sealedBuffIds;
        public List<PendingModifier> pendingModifiers;
        public BossInstance bossState;
        public int randomSeed;
        public List<DiceRollResult> previousRollsThisTurn;
        public int rolledDiceCountBeforeThisRoll;
        public List<DiceInstance> allDice;
        public int playerHealth;
        public int effectiveMax;

        /// <summary>
        /// Set by DamageResolver after raw roll. Identifies which face was rolled.
        /// Null if face slots are not yet initialized on the die.
        /// </summary>
        public DieFaceSlot rolledFace;

        public RollContext()
        {
            equippedBuffs            = new List<BuffInstance>();
            sealedBuffIds            = new List<string>();
            pendingModifiers         = new List<PendingModifier>();
            previousRollsThisTurn    = new List<DiceRollResult>();
            allDice                  = new List<DiceInstance>();
        }
    }
}
