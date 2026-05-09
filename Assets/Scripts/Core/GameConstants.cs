using UnityEngine;

namespace MistikKiraathane.Core
{
    public static class GameConstants
    {
        // Starting values
        public const int StartingHealth = 3;
        public const int StartingGold = 30;
        public const int StartingAP = 3;
        public const int MaxAP = 6;
        public const int APPerTurn = 3;

        // Dice limits
        public const int MaxDiceCount = 5;

        // Target scores per turn (index 0 = turn 1)
        public static readonly int[] TargetScores = new int[]
        {
            8,   // Turn 1
            12,  // Turn 2
            16,  // Turn 3
            24,  // Turn 4
            35,  // Turn 5
            50,  // Turn 6
            70,  // Turn 7
            95,  // Turn 8
            125, // Turn 9
            160  // Turn 10
        };

        // Gold rewards
        public const int GoldEfficiencyBonus = 10;
        public const int GoldBossKill = 30;

        // Market defaults
        public const int MarketSlotCount = 4;
        public const int MaxMarketLevel = 4;

        // Boss defaults
        public const int BossActivationTurn = 3;

        // Combat log
        public const int MaxLogLines = 200;

        /// <summary>
        /// Returns the target score for a given turn number (1-indexed).
        /// Returns the last target if turn exceeds defined targets.
        /// </summary>
        public static int GetTargetScore(int turnNumber)
        {
            int index = turnNumber - 1;
            if (index < 0) return TargetScores[0];
            if (index >= TargetScores.Length) return TargetScores[TargetScores.Length - 1];
            return TargetScores[index];
        }

        /// <summary>
        /// Returns gold reward for the given turn (1-indexed).
        /// Temporary curve until act-based economy is implemented.
        /// </summary>
        public static int GetGoldRewardForTurn(int turnNumber)
        {
            if (turnNumber <= 1) return 15;
            if (turnNumber == 2) return 16;
            if (turnNumber == 3) return 18;
            if (turnNumber == 4) return 20;
            if (turnNumber == 5) return 24;
            return 30;
        }

        /// <summary>
        /// Returns market buff slot count for the given turn (1-indexed).
        /// Turns 1-16 = 3 slots (Act 1-2). Turn 17+ = 4 slots (Act 3+).
        /// Replace with act-based logic when the act system is implemented.
        /// </summary>
        public static int GetMarketSlotCountForTurn(int turnNumber)
        {
            return turnNumber >= 17 ? 4 : 3;
        }

        /// <summary>
        /// Returns the market price multiplier for the given turn.
        /// Turn 1-2 = x1.00. Each turn after adds +0.05, capped at x1.60.
        /// </summary>
        public static float GetMarketPriceMultiplierForTurn(int turnNumber)
        {
            return 1f + Mathf.Min(Mathf.Max(0, turnNumber - 2) * 0.05f, 0.60f);
        }

        /// <summary>
        /// Returns the scaled price for a buff at the given turn.
        /// Uses CeilToInt rounding; never returns below 1.
        /// </summary>
        public static int GetScaledPrice(int basePrice, int turnNumber)
        {
            float multiplier = GetMarketPriceMultiplierForTurn(turnNumber);
            return Mathf.Max(1, Mathf.CeilToInt(basePrice * multiplier));
        }
    }
}
