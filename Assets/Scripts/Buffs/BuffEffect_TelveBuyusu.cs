using MistikKiraathane.Dice;
using MistikKiraathane.Combat;

namespace MistikKiraathane.Buffs
{
    /// <summary>
    /// Buff #1: Telve Büyüsü
    /// Adds +2 to this die roll value.
    /// Timing: PostRollAdditive
    /// </summary>
    public class BuffEffect_TelveBuyusu : BuffEffect
    {
        public override int OnPostRollAdditive(DiceInstance dice, int rawRoll, int currentValue,
            RollContext ctx, DamageLogEntry log)
        {
            int bonus = 2;
            log.AddStep(new DamageStep(
                "Telve Büyüsü", currentValue, currentValue + bonus,
                $"+{bonus}", "Zar değerine +2 eklendi."
            ));
            return bonus;
        }
    }
}
