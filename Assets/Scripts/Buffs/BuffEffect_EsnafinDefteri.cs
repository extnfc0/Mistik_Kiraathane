using System;
using MistikKiraathane.Dice;
using MistikKiraathane.Combat;
using MistikKiraathane.Core;

namespace MistikKiraathane.Buffs
{
    /// <summary>
    /// Esnafin Defteri (Legendary) — At turn start, gain +2 gold per unequipped inventory buff, max +14.
    /// Only equipped copies activate. Only counts buffs in inventory (unequipped). No-stack.
    /// Timing: Utility (OnTurnStartEconomy only)
    /// </summary>
    public class BuffEffect_EsnafinDefteri : BuffEffect
    {
        public override void OnTurnStartEconomy(RunState runState, TurnState turnState)
        {
            if (turnState.esnafinDeferiFiredThisTurn) return;
            turnState.esnafinDeferiFiredThisTurn = true;

            int unequippedCount = runState.inventory.Count;
            int bonus = Math.Min(unequippedCount * 2, 14);

            if (bonus <= 0)
            {
                EventBus.FireLogMessage("Esnafin Defteri: no unequipped buffs — no bonus");
                return;
            }

            runState.AddGold(bonus);
            EventBus.FireLogMessage($"Esnafin Defteri: +{bonus} gold from {unequippedCount} unequipped buffs");
        }
    }
}
