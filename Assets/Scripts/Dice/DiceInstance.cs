using System;
using System.Collections.Generic;
using MistikKiraathane.Buffs;

namespace MistikKiraathane.Dice
{
    /// <summary>
    /// Runtime instance of a die. Each die the player owns is a DiceInstance.
    /// Contains equipped buffs, capacity tracking, and per-turn state.
    /// </summary>
    [Serializable]
    public class DiceInstance
    {
        public string uniqueId;
        public DiceData diceData;
        public List<BuffInstance> equippedBuffs = new List<BuffInstance>();
        public int currentUsedCapacity;
        public bool isLockedThisTurn;
        public bool hasBeenRolledThisTurn;
        public int rollOrderThisTurn = -1; // -1 = not rolled this turn

        // The final damage this die produced this turn
        public int lastRollFinalDamage;
        public int lastRollFinalBaseValue;

        public DiceInstance(DiceData data)
        {
            uniqueId = Guid.NewGuid().ToString();
            diceData = data;
            equippedBuffs = new List<BuffInstance>();
            currentUsedCapacity = 0;
            isLockedThisTurn = false;
            hasBeenRolledThisTurn = false;
        }

        /// <summary>
        /// Remaining capacity on this die.
        /// </summary>
        public int RemainingCapacity => diceData.capacity - currentUsedCapacity;

        /// <summary>
        /// Checks if a buff can be equipped on this die.
        /// Returns an error message if not, null if OK.
        /// </summary>
        public string CanEquipBuff(BuffInstance buff)
        {
            if (buff == null)
                return "Buff bulunamadı.";

            if (buff.isEquipped)
                return $"{buff.buffData.displayName} zaten başka bir zara takılı.";

            if (!buff.buffData.CanFitOnDice(diceData.diceType))
            {
                if (buff.buffData.d20Only)
                    return $"{buff.buffData.displayName} sadece D20 zarına takılabilir.";
                return $"{buff.buffData.displayName} en az {buff.buffData.minDiceType} zarı gerektirir.";
            }

            if (currentUsedCapacity + buff.buffData.capacityCost > diceData.capacity)
                return $"Bu buff bu zara sığmıyor: {currentUsedCapacity + buff.buffData.capacityCost}/{diceData.capacity} kapasite";

            return null; // OK to equip
        }

        /// <summary>
        /// Equips a buff onto this die. Returns true if successful.
        /// </summary>
        public bool EquipBuff(BuffInstance buff)
        {
            string error = CanEquipBuff(buff);
            if (error != null) return false;

            equippedBuffs.Add(buff);
            currentUsedCapacity += buff.buffData.capacityCost;
            buff.equippedDiceId = uniqueId;
            buff.isEquipped = true;
            return true;
        }

        /// <summary>
        /// Removes a buff from this die. Returns the buff to inventory.
        /// </summary>
        public bool RemoveBuff(BuffInstance buff)
        {
            if (!equippedBuffs.Contains(buff)) return false;

            equippedBuffs.Remove(buff);
            currentUsedCapacity -= buff.buffData.capacityCost;
            if (currentUsedCapacity < 0) currentUsedCapacity = 0;
            buff.equippedDiceId = null;
            buff.isEquipped = false;
            return true;
        }

        /// <summary>
        /// Resets per-turn state for this die.
        /// </summary>
        public void ResetTurnState()
        {
            isLockedThisTurn = false;
            hasBeenRolledThisTurn = false;
            rollOrderThisTurn = -1;
            lastRollFinalDamage = 0;
            lastRollFinalBaseValue = 0;

            foreach (var buff in equippedBuffs)
            {
                buff.isSealedThisTurn = false;
            }
        }
    }
}
