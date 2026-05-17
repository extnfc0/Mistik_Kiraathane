using MistikKiraathane.Dice;
using MistikKiraathane.Combat;
using MistikKiraathane.Core;

namespace MistikKiraathane.Buffs
{
    /// <summary>
    /// Buff #13: Yıldız Falı
    /// Ignores the die result; base damage becomes fixed 25.
    /// Works as a base damage override before additive/multiplier effects.
    /// D20 only.
    /// Timing: RollOverride
    /// </summary>
    public class BuffEffect_YildizFali : BuffEffect
    {
        public override int OnRollOverride(DiceInstance dice, int currentBase, RollContext ctx,
            TurnState turnState, DamageLogEntry log)
        {
            int fixedValue = 25;
            log.AddStep(new DamageStep(
                "Yıldız Falı", currentBase, fixedValue,
                $"→ {fixedValue}", $"Roll ignored. Base damage fixed at {fixedValue}."
            ));
            return fixedValue;
        }
    }
}
