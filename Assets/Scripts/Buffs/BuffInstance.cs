using System;

namespace MistikKiraathane.Buffs
{
    /// <summary>
    /// Runtime instance of a buff. Each buff the player owns is a BuffInstance.
    /// Can be in inventory (unequipped) or equipped on a specific die.
    /// </summary>
    [Serializable]
    public class BuffInstance
    {
        public string uniqueId;
        public BuffData buffData;
        public string equippedDiceId; // null if in inventory
        public bool isEquipped;
        public bool isSealedThisTurn;
        public bool isSpent; // For one-time use buffs like Nazar Boncuğu
        public int temporaryState; // Generic state for buff-specific tracking

        public BuffInstance(BuffData data)
        {
            uniqueId = Guid.NewGuid().ToString();
            buffData = data;
            equippedDiceId = null;
            isEquipped = false;
            isSealedThisTurn = false;
            isSpent = false;
            temporaryState = 0;
        }

        /// <summary>
        /// Whether this buff can activate (not sealed, not spent for one-time buffs).
        /// </summary>
        public bool CanActivate()
        {
            if (isSealedThisTurn) return false;
            if (isSpent) return false;
            return true;
        }
    }
}
