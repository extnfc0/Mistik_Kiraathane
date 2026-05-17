using UnityEngine;

namespace MistikKiraathane.Core
{
    public static class GameConstants
    {
        // Starting values
        public const int StartingHealth = 3;
        public const int StartingGold = 30;
        public const int StartingAP = 4;
        public const int MaxAP = 8;
        public const int APPerTurn = 5;

        // Dice limits
        public const int MaxDiceCount = 5;

        // Gold rewards
        public const int GoldEfficiencyBonus = 10;
        // Boss kill gold reward is driven by BossData.goldReward (currently 20g). No constant needed.

        // Market defaults
        public const int MarketSlotCount = 4;
        public const int MaxMarketLevel = 4;

        // Boss defaults (informational; schedule is driven by IsBossTurn)
        public const int BossActivationTurn = 8;

        // Combat log
        public const int MaxLogLines = 200;

        /// <summary>
        /// True for every 8th turn (Turn 8, 16, 24 ...).
        /// </summary>
        public static bool IsBossTurn(int turn)
        {
            return turn > 0 && turn % 8 == 0;
        }

        /// <summary>
        /// Base target score for non-boss turns.
        /// Also used by GetBossTargetScore to interpolate adjacent turns.
        /// </summary>
        public static int GetNormalTargetScore(int turnNumber)
        {
            switch (turnNumber)
            {
                case 1:  return 8;
                case 2:  return 12;
                case 3:  return 17;
                case 4:  return 23;
                case 5:  return 31;
                case 6:  return 41;
                case 7:  return 53;
                case 8:  return 61;   // fallback; this turn is a boss turn
                case 9:  return 68;
                case 10: return 86;
                case 11: return 107;
                case 12: return 132;
                case 13: return 160;
                case 14: return 192;
                case 15: return 228;
                case 16: return 248;  // fallback; this turn is a boss turn
                case 17: return 268;
                default:
                    if (turnNumber <= 0) return 8;
                    return Mathf.RoundToInt(268f * Mathf.Pow(1.18f, turnNumber - 17));
            }
        }

        /// <summary>
        /// Boss target score: 35% above the midpoint of adjacent normal turns.
        /// First boss (T8) uses a reduced target — simulation showed 95% fail rate at the formula value.
        /// </summary>
        public static int GetBossTargetScore(int turnNumber)
        {
            if (turnNumber == 8) return 65;
            float mid = (GetNormalTargetScore(turnNumber - 1) + GetNormalTargetScore(turnNumber + 1)) / 2f;
            return Mathf.RoundToInt(mid * 1.35f);
        }

        /// <summary>
        /// Target score for any turn. Boss turns use GetBossTargetScore.
        /// </summary>
        public static int GetTargetScore(int turnNumber)
        {
            return IsBossTurn(turnNumber)
                ? GetBossTargetScore(turnNumber)
                : GetNormalTargetScore(turnNumber);
        }

        /// <summary>
        /// Gold reward for the given turn (1-indexed).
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
        /// Market buff slot count for the given turn (1-indexed).
        /// Turns 1-16 = 3 slots. Turn 17+ = 4 slots.
        /// </summary>
        public static int GetMarketSlotCountForTurn(int turnNumber)
        {
            return turnNumber >= 17 ? 4 : 3;
        }

        /// <summary>
        /// Market price multiplier for the given turn.
        /// Turn 1-2 = x1.00; each turn after adds +0.05, capped at x1.60.
        /// </summary>
        public static float GetMarketPriceMultiplierForTurn(int turnNumber)
        {
            return 1f + Mathf.Min(Mathf.Max(0, turnNumber - 2) * 0.05f, 0.60f);
        }

        /// <summary>
        /// Scaled price for a buff at the given turn.
        /// </summary>
        public static int GetScaledPrice(int basePrice, int turnNumber)
        {
            float multiplier = GetMarketPriceMultiplierForTurn(turnNumber);
            return Mathf.Max(1, Mathf.CeilToInt(basePrice * multiplier));
        }
    }
}
