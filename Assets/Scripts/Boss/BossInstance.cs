using System;
using System.Collections.Generic;

namespace MistikKiraathane.Boss
{
    /// <summary>
    /// Runtime instance of a boss encounter.
    /// Tracks current HP, sealed buffs, and defeat state.
    /// </summary>
    [Serializable]
    public class BossInstance
    {
        public BossData bossData;
        public int currentHP;
        public bool isActive;
        public bool isDefeated;
        public List<string> sealedBuffIds = new List<string>();

        public BossInstance(BossData data)
        {
            bossData = data;
            currentHP = data.maxHP;
            isActive = false;
            isDefeated = false;
            sealedBuffIds = new List<string>();
        }

        /// <summary>
        /// How many buffs should be sealed this turn.
        /// </summary>
        public int GetCurrentSealCount()
        {
            if (!isActive || isDefeated) return 0;
            if (currentHP < bossData.enhancedSealThreshold)
                return bossData.enhancedSealCount;
            return bossData.sealCount;
        }

        /// <summary>
        /// Apply damage to the boss. Returns true if boss was defeated.
        /// </summary>
        public bool TakeDamage(int damage)
        {
            if (!isActive || isDefeated) return false;
            currentHP -= damage;
            if (currentHP <= 0)
            {
                currentHP = 0;
                isDefeated = true;
                isActive = false;
                return true;
            }
            return false;
        }

        /// <summary>
        /// Clear sealed buff list at end of turn.
        /// </summary>
        public void ClearSeals()
        {
            sealedBuffIds.Clear();
        }
    }
}
