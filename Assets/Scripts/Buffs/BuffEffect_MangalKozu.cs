using MistikKiraathane.Dice;
using MistikKiraathane.Combat;
using MistikKiraathane.Core;

namespace MistikKiraathane.Buffs
{
    /// <summary>
    /// Buff #8: Mangal Közü
    /// If 3 or more dice have been rolled this turn, this die's damage is multiplied by x2.
    /// Works if rolledDiceCountBeforeThisRoll + 1 >= 3 (including this roll).
    /// Timing: PostRollMultiplier
    /// </summary>
    public class BuffEffect_MangalKozu : BuffEffect
    {
        public override int OnPostRollMultiplier(DiceInstance dice, int currentValue,
            RollContext ctx, TurnState turnState, DamageLogEntry log)
        {
            // Count dice rolled this turn including the current one
            int totalRolled = ctx.rolledDiceCountBeforeThisRoll + 1;

            if (totalRolled >= 3)
            {
                int newValue = currentValue * 2;
                log.AddStep(new DamageStep(
                    "Mangal Közü", currentValue, newValue,
                    "×2", $"{totalRolled} dice rolled this turn (≥3) — dmg ×2."
                ));
                return newValue;
            }
            else
            {
                log.AddStep(new DamageStep(
                    "Mangal Közü", currentValue, currentValue,
                    "×1", $"{totalRolled} dice rolled this turn (<3) — no effect."
                ));
                return currentValue;
            }
        }
    }
}
