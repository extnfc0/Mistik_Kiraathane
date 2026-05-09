using MistikKiraathane.Dice;
using MistikKiraathane.Combat;

namespace MistikKiraathane.Buffs
{
    /// <summary>
    /// Iskambil As (Common) — If this die rolls its maximum value, add +5.
    /// Uses ctx.effectiveMax (set by DamageResolver after PreRoll step).
    /// Timing: PostRollAdditive
    /// </summary>
    public class BuffEffect_IskambilAs : BuffEffect
    {
        public override int OnPostRollAdditive(DiceInstance dice, int rawRoll, int currentValue,
            RollContext ctx, DamageLogEntry log)
        {
            if (rawRoll == ctx.effectiveMax)
            {
                log.AddStep(new DamageStep(
                    "Iskambil As", currentValue, currentValue + 5,
                    "+5", "Max roll: +5"));
                return 5;
            }
            return 0;
        }
    }
}
