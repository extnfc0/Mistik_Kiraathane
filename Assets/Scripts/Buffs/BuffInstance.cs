using System;

namespace MistikKiraathane.Buffs
{
    /// <summary>
    /// Runtime instance of a buff. Each buff the player owns is a BuffInstance.
    /// Can be in inventory (unequipped) or equipped on a specific die.
    /// attachedFaceValue: -1 means die-level (passive), >= 1 means face-attached.
    /// </summary>
    [Serializable]
    public class BuffInstance
    {
        public string uniqueId;
        public BuffData buffData;
        public string equippedDiceId;
        public bool isEquipped;
        public bool isSealedThisTurn;
        public bool isSpent;
        public int temporaryState;

        /// <summary>
        /// -1: die-level passive. Any value >= 1: face value this buff is attached to.
        /// Set by DiceManager.EquipBuffToFace / RemoveBuffFromFace.
        /// </summary>
        public int attachedFaceValue = -1;

        public BuffInstance(BuffData data)
        {
            uniqueId         = Guid.NewGuid().ToString();
            buffData         = data;
            equippedDiceId   = null;
            isEquipped       = false;
            isSealedThisTurn = false;
            isSpent          = false;
            temporaryState   = 0;
            attachedFaceValue = -1;
        }

        public bool CanActivate()
        {
            if (isSealedThisTurn) return false;
            if (isSpent) return false;
            return true;
        }
    }
}
