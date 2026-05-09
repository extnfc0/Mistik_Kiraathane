using MistikKiraathane.Dice;
using MistikKiraathane.Combat;
using MistikKiraathane.Core;
using System.Collections.Generic;

namespace MistikKiraathane.Buffs
{
    /// <summary>
    /// Abstract base class for all buff effects.
    /// Each buff has its own effect class implementing the relevant timing methods.
    /// DamageResolver calls these methods in deterministic pipeline order.
    /// </summary>
    public abstract class BuffEffect
    {
        /// <summary>
        /// The buff instance this effect belongs to.
        /// </summary>
        public BuffInstance Instance { get; set; }

        /// <summary>
        /// PreRoll: Modify the effective max range of the die before rolling.
        /// Returns the new effective max. Default: return currentMax unchanged.
        /// </summary>
        public virtual int OnPreRoll(DiceInstance dice, int currentMax, RollContext ctx, DamageLogEntry log)
        {
            return currentMax;
        }

        /// <summary>
        /// RollModifier: Modify the raw roll (e.g., advantage/disadvantage).
        /// Takes the list of raw rolls and effective max value.
        /// Returns the chosen raw roll value.
        /// Can add additional raw rolls to the rawRolls list.
        /// </summary>
        public virtual int OnRollModifier(DiceInstance dice, List<int> rawRolls, int effectiveMax,
            RollContext ctx, DamageLogEntry log)
        {
            return rawRolls.Count > 0 ? rawRolls[0] : 0;
        }

        /// <summary>
        /// RollOverride: Override the base value entirely (e.g., copy another die's result).
        /// Returns the new base value. Return -1 to not override.
        /// </summary>
        public virtual int OnRollOverride(DiceInstance dice, int currentBase, RollContext ctx,
            TurnState turnState, DamageLogEntry log)
        {
            return -1; // -1 means no override
        }

        /// <summary>
        /// PostRollAdditive: Add flat bonus damage after the base value is determined.
        /// Returns the additive bonus amount. Default: 0.
        /// </summary>
        public virtual int OnPostRollAdditive(DiceInstance dice, int rawRoll, int currentValue,
            RollContext ctx, DamageLogEntry log)
        {
            return 0;
        }

        /// <summary>
        /// NeighborModifier: Create pending modifiers for neighboring dice.
        /// Adds PendingModifiers to the turn state.
        /// Also returns self-penalty amount (negative = penalty). Default: 0.
        /// </summary>
        public virtual int OnNeighborModifier(DiceInstance dice, int currentValue,
            RollContext ctx, TurnState turnState, DamageLogEntry log)
        {
            return 0;
        }

        /// <summary>
        /// PostRollMultiplier: Apply multiplier to the current damage value.
        /// Returns the multiplied value. Default: return currentValue unchanged.
        /// </summary>
        public virtual int OnPostRollMultiplier(DiceInstance dice, int currentValue,
            RollContext ctx, TurnState turnState, DamageLogEntry log)
        {
            return currentValue;
        }

        /// <summary>
        /// CriticalTrigger: Check if this roll triggers a critical/echo effect.
        /// Returns true if an echo chain should start.
        /// </summary>
        public virtual bool OnCriticalTrigger(DiceInstance dice, int finalValue, int effectiveMax,
            RollContext ctx, TurnState turnState, DamageLogEntry log)
        {
            return false;
        }

        /// <summary>
        /// TurnEndGlobal: Apply a global multiplier to total turn damage at end of turn.
        /// Returns the multiplied total. Default: return totalDamage unchanged.
        /// </summary>
        public virtual int OnTurnEndGlobal(int totalDamage, TurnState turnState, DamageLogEntry log)
        {
            return totalDamage;
        }

        /// <summary>
        /// Defensive: Can block health loss. Returns true if health loss should be blocked.
        /// </summary>
        public virtual bool OnDefensive(BuffInstance buff, RunState runState)
        {
            return false;
        }

        /// <summary>
        /// Whether this buff needs player choice (Falcının Küresi).
        /// </summary>
        public virtual bool NeedsPlayerChoice => false;

        /// <summary>
        /// Called once at turn start for each equipped buff.
        /// Used for economy effects that trigger at turn start (e.g. Esnafin Defteri).
        /// Default: no-op.
        /// </summary>
        public virtual void OnTurnStartEconomy(RunState runState, TurnState turnState) { }

        /// <summary>
        /// Called once at turn end for each equipped buff.
        /// Used for economy effects that trigger at turn end (e.g. Kira Makbuzu, Kibrit Kutusu, Rehin Bileklik).
        /// passedTarget: true if the turn target score was met.
        /// Default: no-op.
        /// </summary>
        public virtual void OnTurnEndEconomy(RunState runState, TurnState turnState, bool passedTarget) { }

        /// <summary>
        /// Handle player choice result for Falcının Küresi.
        /// Returns the final chosen roll value.
        /// </summary>
        public virtual int OnPlayerChoiceResult(bool accepted, int currentRoll, int rerollValue,
            DiceInstance dice, RollContext ctx, DamageLogEntry log)
        {
            return currentRoll;
        }
    }
}
