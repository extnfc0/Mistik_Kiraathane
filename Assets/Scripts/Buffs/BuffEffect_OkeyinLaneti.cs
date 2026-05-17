using MistikKiraathane.Dice;
using MistikKiraathane.Combat;
using MistikKiraathane.Core;

namespace MistikKiraathane.Buffs
{
    /// <summary>
    /// Buff #7: Okeyin Laneti
    /// Adds +2 to left and right neighboring dice.
    /// This die's damage gets -1 (penalty).
    /// If no neighbor exists, that neighbor effect is wasted.
    /// Self penalty cannot reduce damage below 0.
    /// Timing: NeighborModifier + Penalty
    /// </summary>
    public class BuffEffect_OkeyinLaneti : BuffEffect
    {
        public override int OnNeighborModifier(DiceInstance dice, int currentValue,
            RollContext ctx, TurnState turnState, DamageLogEntry log)
        {
            int myIndex = -1;
            for (int i = 0; i < ctx.allDice.Count; i++)
            {
                if (ctx.allDice[i].uniqueId == dice.uniqueId)
                {
                    myIndex = i;
                    break;
                }
            }

            if (myIndex < 0) return 0;

            // Apply +2 to right neighbor
            if (myIndex + 1 < ctx.allDice.Count)
            {
                var rightNeighbor = ctx.allDice[myIndex + 1];
                if (!rightNeighbor.hasBeenRolledThisTurn)
                {
                    turnState.pendingModifiers.Add(new PendingModifier(
                        rightNeighbor.uniqueId, 2, "Okeyin Laneti", Instance.uniqueId));
                    log.AddStep(new DamageStep("Okeyin Laneti", currentValue, currentValue,
                        "+2 → right", $"+2 pending on right neighbor {rightNeighbor.diceData.displayName}."));
                }
                else
                {
                    log.AddStep(new DamageStep("Okeyin Laneti", currentValue, currentValue,
                        "+2 → right (wasted)", $"Right neighbor {rightNeighbor.diceData.displayName} already rolled."));
                }
            }
            else
            {
                log.AddStep(new DamageStep("Okeyin Laneti", currentValue, currentValue,
                    "+2 → right (none)", "No right neighbor — effect wasted."));
            }

            // Apply +2 to left neighbor
            if (myIndex - 1 >= 0)
            {
                var leftNeighbor = ctx.allDice[myIndex - 1];
                if (!leftNeighbor.hasBeenRolledThisTurn)
                {
                    turnState.pendingModifiers.Add(new PendingModifier(
                        leftNeighbor.uniqueId, 2, "Okeyin Laneti", Instance.uniqueId));
                    log.AddStep(new DamageStep("Okeyin Laneti", currentValue, currentValue,
                        "+2 → left", $"+2 pending on left neighbor {leftNeighbor.diceData.displayName}."));
                }
                else
                {
                    log.AddStep(new DamageStep("Okeyin Laneti", currentValue, currentValue,
                        "+2 → left (wasted)", $"Left neighbor {leftNeighbor.diceData.displayName} already rolled."));
                }
            }
            else
            {
                log.AddStep(new DamageStep("Okeyin Laneti", currentValue, currentValue,
                    "+2 → left (none)", "No left neighbor — effect wasted."));
            }

            // Self penalty: -1
            int penalty = -1;
            int afterPenalty = System.Math.Max(0, currentValue + penalty);
            int actualPenalty = currentValue - afterPenalty;
            log.AddStep(new DamageStep("Okeyin Laneti (Ceza)", currentValue, afterPenalty,
                $"-{actualPenalty}", $"This die's dmg -{actualPenalty}. (can't go below 0)"));

            return penalty; // negative = penalty
        }
    }
}
