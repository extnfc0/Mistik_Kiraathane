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
        // Turn 1 base = 20, +2 per additional turn. Centralized here for future act-based override.
        public const int GoldRewardBase = 20;
        public const int GoldRewardStep = 2;
        public const int GoldEfficiencyBonus = 10;  // Single roll success bonus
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
        /// Returns gold reward for the given turn number (1-indexed).
        /// Turn 1 = 20, Turn 2 = 22, Turn 3 = 24, etc.
        /// Replace this method with act-based logic when the act system is implemented.
        /// </summary>
        public static int GetGoldRewardForTurn(int turnNumber)
        {
            return GoldRewardBase + (turnNumber - 1) * GoldRewardStep;
        }
    }
}
