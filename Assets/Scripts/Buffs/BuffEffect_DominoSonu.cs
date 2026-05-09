using MistikKiraathane.Dice;
using MistikKiraathane.Combat;

namespace MistikKiraathane.Buffs
{
    /// <summary>
    /// Domino Sonu (Rare) — +3 for each die rolled before this die this turn, max +9.
    /// Uses ctx.rolledDiceCountBeforeThisRoll which is set by DiceManager.
    /// Timing: PostRollAdditive
    /// </summary>
    public class BuffEffect_DominoSonu : BuffEffect
    {
        public override int OnPostRollAdditive(DiceInstance dice, int rawRoll, int currentValue,
            RollContext ctx, DamageLogEntry log)
        {
            int bonus = System.Math.Min(ctx.rolledDiceCountBeforeThisRoll * 3, 9);
            if (bonus > 0)
            {
                log.AddStep(new DamageStep(
                    "Domino Sonu", currentValue, currentValue + bonus,
                    $"+{bonus}", $"Domino Sonu: +{bonus} from roll order ({ctx.rolledDiceCountBeforeThisRoll} prior dice)"));
            }
            return bonus;
        }
    }
}
