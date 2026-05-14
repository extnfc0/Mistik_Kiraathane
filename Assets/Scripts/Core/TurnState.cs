using System;
using System.Collections.Generic;
using MistikKiraathane.Dice;
using MistikKiraathane.Combat;

namespace MistikKiraathane.Core
{
    /// <summary>
    /// Per-turn transient state. Reset at the start of each turn.
    /// Tracks roll results, pending modifiers, echo state, and turn damage.
    /// </summary>
    [Serializable]
    public class TurnState
    {
        public int turnNumber;
        public int targetScore;
        public int totalDamage;

        // Roll tracking
        public List<DiceRollResult> rollResults = new List<DiceRollResult>();
        public List<string> diceRolledThisTurn = new List<string>(); // dice uniqueIds in order
        public int rollCount; // how many dice have been rolled this turn

        // Neighbor modifier tracking
        public List<PendingModifier> pendingModifiers = new List<PendingModifier>();

        // Echo chain tracking
        public bool echoChainActive;
        public bool echoChainUsedThisTurn; // Peygamber Devesi can only trigger 1 echo per turn

        // Falcının Küresi tracking
        public bool falcininKuresiUsedThisTurn;

        // Whether Çift Altı Büyüsü has been applied this turn (no stacking)
        public bool ciftAltiBuyusuApplied;

        // Whether Cinli Nargile has been applied this turn (no stacking)
        public bool cinliNargileApplied;

        // Bozuk Para: AP refund fires only once per turn globally
        public bool bozukParaTriggeredThisTurn;

        // Kibrit Kutusu: tracks whether the buff fired during a roll this turn
        public bool kibritKutusuUsedThisTurn;
        // Kibrit Kutusu: ensures the failed-turn gold penalty fires only once
        public bool kibritKutusuPenaltyAppliedThisTurn;

        // Rehin Bileklik: ensures the failed-turn gold penalty fires only once
        public bool rehinBileklikPenaltyAppliedThisTurn;

        // Kira Makbuzu: cumulative gold added this turn (for stack cap)
        public int kiraMakbuzuGoldThisTurn;

        // Esnafin Defteri: fires only once per turn (no-stack rule)
        public bool esnafinDeferiFiredThisTurn;

        // Ayna Kirigi: pending bonus/penalty applied to the next die rolled
        public int pendingNextRollBonus;
        public string pendingNextRollSource;

        // Teneke Tabla: tracks which dice have already used their 1-AP discount this turn
        public List<string> tenekeTablaUsedDiceIds;

        // Global Passive per-turn flags
        public bool thirdRollBonusUsedThisTurn;
        public bool oddPreferenceUsedThisTurn;
        public bool evenRefundUsedThisTurn;
        public bool rerollCouponUsedThisTurn;
        // Face-attached buff effectClassIds that fired this turn — for FaceCollector
        public HashSet<string> faceAttachedBuffIdsTriggeredThisTurn;

        public TurnState(int turnNumber, int targetScore)
        {
            this.turnNumber = turnNumber;
            this.targetScore = targetScore;
            totalDamage = 0;
            rollResults = new List<DiceRollResult>();
            diceRolledThisTurn = new List<string>();
            rollCount = 0;
            pendingModifiers = new List<PendingModifier>();
            echoChainActive = false;
            echoChainUsedThisTurn = false;
            falcininKuresiUsedThisTurn = false;
            ciftAltiBuyusuApplied = false;
            cinliNargileApplied = false;
            bozukParaTriggeredThisTurn = false;
            kibritKutusuUsedThisTurn = false;
            kibritKutusuPenaltyAppliedThisTurn = false;
            rehinBileklikPenaltyAppliedThisTurn = false;
            kiraMakbuzuGoldThisTurn = 0;
            esnafinDeferiFiredThisTurn = false;
            pendingNextRollBonus = 0;
            pendingNextRollSource = "";
            tenekeTablaUsedDiceIds = new List<string>();
            thirdRollBonusUsedThisTurn = false;
            oddPreferenceUsedThisTurn = false;
            evenRefundUsedThisTurn = false;
            rerollCouponUsedThisTurn = false;
            faceAttachedBuffIdsTriggeredThisTurn = new HashSet<string>();
        }

        /// <summary>
        /// Add damage from a single die roll to the turn total.
        /// </summary>
        public void AddDamage(int damage)
        {
            totalDamage += damage;
        }

        /// <summary>
        /// Record a die roll result.
        /// </summary>
        public void RecordRoll(DiceRollResult result)
        {
            rollResults.Add(result);
            if (!diceRolledThisTurn.Contains(result.diceId))
            {
                diceRolledThisTurn.Add(result.diceId);
            }
            rollCount++;
        }

        /// <summary>
        /// Get the highest finalBaseValue among all rolls this turn.
        /// Used by Hacivat'ın Gölgesi.
        /// </summary>
        public int GetHighestFinalBaseValue()
        {
            int highest = 0;
            foreach (var r in rollResults)
            {
                if (r.finalBaseValue > highest)
                    highest = r.finalBaseValue;
            }
            return highest;
        }

        /// <summary>
        /// Check if any two dice produced equal finalBaseValue this turn.
        /// Used by Çift Altı Büyüsü.
        /// </summary>
        public bool HasDuplicateFinalBaseValues()
        {
            var values = new HashSet<int>();
            foreach (var r in rollResults)
            {
                if (!values.Add(r.finalBaseValue))
                    return true;
            }
            return false;
        }

        /// <summary>
        /// Get pending modifiers targeting a specific die.
        /// </summary>
        public List<PendingModifier> GetPendingModifiersForDice(string diceId)
        {
            return pendingModifiers.FindAll(p => p.targetDiceId == diceId && !p.applied);
        }
    }
}
