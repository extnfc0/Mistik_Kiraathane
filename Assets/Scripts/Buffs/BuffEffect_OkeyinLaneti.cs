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
                        "+2 → sağ", $"Sağ komşu {rightNeighbor.diceData.displayName} zarına +2 bekliyor."));
                }
                else
                {
                    log.AddStep(new DamageStep("Okeyin Laneti", currentValue, currentValue,
                        "+2 → sağ (boşa)", $"Sağ komşu {rightNeighbor.diceData.displayName} zaten atıldı."));
                }
            }
            else
            {
                log.AddStep(new DamageStep("Okeyin Laneti", currentValue, currentValue,
                    "+2 → sağ (yok)", "Sağ komşu yok — etki boşa gitti."));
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
                        "+2 → sol", $"Sol komşu {leftNeighbor.diceData.displayName} zarına +2 bekliyor."));
                }
                else
                {
                    log.AddStep(new DamageStep("Okeyin Laneti", currentValue, currentValue,
                        "+2 → sol (boşa)", $"Sol komşu {leftNeighbor.diceData.displayName} zaten atıldı."));
                }
            }
            else
            {
                log.AddStep(new DamageStep("Okeyin Laneti", currentValue, currentValue,
                    "+2 → sol (yok)", "Sol komşu yok — etki boşa gitti."));
            }

            // Self penalty: -1
            int penalty = -1;
            int afterPenalty = System.Math.Max(0, currentValue + penalty);
            int actualPenalty = currentValue - afterPenalty;
            log.AddStep(new DamageStep("Okeyin Laneti (Ceza)", currentValue, afterPenalty,
                $"-{actualPenalty}", $"Bu zarın hasarı -{actualPenalty}. (0'ın altına düşemez)"));

            return penalty; // negative = penalty
        }
    }
}
