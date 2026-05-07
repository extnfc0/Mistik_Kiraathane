using MistikKiraathane.Dice;
using MistikKiraathane.Combat;

namespace MistikKiraathane.Buffs
{
    /// <summary>
    /// Buff #2: Çay Bardağı Kırığı
    /// If the raw roll is odd, add +3 bonus damage. If even, no effect.
    /// Uses raw roll (before any modifications) for odd/even check.
    /// Timing: PostRollAdditive
    /// </summary>
    public class BuffEffect_CayBardagiKirigi : BuffEffect
    {
        public override int OnPostRollAdditive(DiceInstance dice, int rawRoll, int currentValue,
            RollContext ctx, DamageLogEntry log)
        {
            if (rawRoll % 2 != 0) // Odd
            {
                int bonus = 3;
                log.AddStep(new DamageStep(
                    "Çay Bardağı Kırığı", currentValue, currentValue + bonus,
                    $"+{bonus}", $"Ham atış {rawRoll} tek sayı — +3 ekstra hasar."
                ));
                return bonus;
            }
            else
            {
                log.AddStep(new DamageStep(
                    "Çay Bardağı Kırığı", currentValue, currentValue,
                    "+0", $"Ham atış {rawRoll} çift sayı — etki yok."
                ));
                return 0;
            }
        }
    }
}
