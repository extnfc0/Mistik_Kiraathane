using MistikKiraathane.Dice;
using MistikKiraathane.Combat;
using MistikKiraathane.Core;

namespace MistikKiraathane.Buffs
{
    /// <summary>
    /// Rehin Bileklik (Rare) — Reroll costs 1 less (min 1). If turn fails, lose 5 extra gold. Does not stack.
    /// The reroll discount is applied in MarketManager.CurrentRerollCost.
    /// The failure penalty fires once per turn via OnTurnEndEconomy.
    /// Timing: Utility (economy only)
    /// </summary>
    public class BuffEffect_RehinBileklik : BuffEffect
    {
        public override void OnTurnEndEconomy(RunState runState, TurnState turnState, bool passedTarget)
        {
            if (passedTarget) return;
            if (turnState.rehinBileklikPenaltyAppliedThisTurn) return;

            turnState.rehinBileklikPenaltyAppliedThisTurn = true;
            runState.AddGold(-5);
            EventBus.FireLogMessage("Rehin Bileklik: failed turn, -5 gold");
        }
    }
}
