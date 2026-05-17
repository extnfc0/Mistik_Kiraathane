using System;
using System.Collections.Generic;
using MistikKiraathane.Buffs;

namespace MistikKiraathane.Dice
{
    /// <summary>
    /// Runtime instance of a die. Each die the player owns is a DiceInstance.
    /// Contains equipped buffs, face slots, capacity tracking, and per-turn state.
    /// Face slots are generated automatically from die max value on construction.
    /// </summary>
    [Serializable]
    public class DiceInstance
    {
        public string uniqueId;
        public DiceData diceData;
        public List<BuffInstance> equippedBuffs = new List<BuffInstance>();
        public List<DieFaceSlot> faces = new List<DieFaceSlot>();
        public int currentUsedCapacity;
        public bool isLockedThisTurn;
        public bool hasBeenRolledThisTurn;
        public int rollOrderThisTurn = -1;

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
            GenerateFaces();
        }

        public int RemainingCapacity => diceData.capacity - currentUsedCapacity;

        // ── Face slot management ──────────────────────────────────────────

        private void GenerateFaces()
        {
            faces = new List<DieFaceSlot>();
            int max = diceData.maxValue;
            for (int v = 1; v <= max; v++)
                faces.Add(new DieFaceSlot(v, max));
        }

        /// <summary>
        /// Defensive: ensures face slots exist (handles dice created before v0.3.1).
        /// </summary>
        public void EnsureFacesInitialized()
        {
            if (faces == null || faces.Count == 0)
                GenerateFaces();
        }

        /// <summary>
        /// Returns the face slot for a given face value, or null if not found.
        /// </summary>
        public DieFaceSlot GetFace(int value)
        {
            if (faces == null) return null;
            return faces.Find(f => f.faceValue == value);
        }

        // ── Buff equip / unequip ──────────────────────────────────────────

        /// <summary>
        /// Checks if a buff can be equipped on this die (die-level checks only).
        /// Returns an error message if not, null if OK.
        /// </summary>
        public string CanEquipBuff(BuffInstance buff)
        {
            if (buff == null)
                return "Buff bulunamadi.";

            if (buff.isEquipped)
                return $"{buff.buffData.displayName} is already equipped on another die.";

            if (!buff.buffData.CanFitOnDice(diceData.diceType))
            {
                if (buff.buffData.d20Only)
                    return $"{buff.buffData.displayName} can only be attached to a D20.";
                return $"{buff.buffData.displayName} requires at least a {buff.buffData.minDiceType} die.";
            }

            if (currentUsedCapacity + buff.buffData.capacityCost > diceData.capacity)
                return $"Not enough capacity on this die: {currentUsedCapacity + buff.buffData.capacityCost}/{diceData.capacity}";

            return null;
        }

        /// <summary>
        /// Equips a buff onto this die. Returns true if successful.
        /// Used for both die-level passive buffs and face-attached buffs.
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
        /// Removes a buff from this die. Returns the buff to inventory state.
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
                buff.isSealedThisTurn = false;
        }
    }
}
