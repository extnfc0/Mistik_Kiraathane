using MistikKiraathane.Dice;
using MistikKiraathane.Combat;

namespace MistikKiraathane.Buffs
{
    /// <summary>
    /// Cay Bardagi Kirigi — Odd roll: +3. Even roll: +0.
    /// Face-aware: must be attached to an Odd face. Triggers only when that face is rolled.
    /// Die-level (legacy): checks raw roll parity on every roll from this die.
    /// Timing: PostRollAdditive
    /// </summary>
    public class BuffEffect_CayBardagiKirigi : BuffEffect
    {
        public override int OnPostRollAdditive(DiceInstance dice, int rawRoll, int currentValue,
            RollContext ctx, DamageLogEntry log)
        {
            if (Instance.attachedFaceValue != -1)
            {
                // Face-aware: only trigger when attached odd face is rolled
                if (Instance.attachedFaceValue != rawRoll)
                {
                    log.AddStep(new DamageStep(
                        "Cay Bardagi Kirigi", currentValue, currentValue,
                        "+0", $"Face [{Instance.attachedFaceValue}] not rolled (rolled {rawRoll}) — no trigger."));
                    return 0;
                }

                const int bonus = 3;
                log.AddStep(new DamageStep(
                    "Cay Bardagi Kirigi", currentValue, currentValue + bonus,
                    $"+{bonus}", $"Attached odd face [{rawRoll}] rolled: +3."));
                return bonus;
            }

            // Die-level legacy behavior
            if (rawRoll % 2 != 0)
            {
                const int bonus = 3;
                log.AddStep(new DamageStep(
                    "Cay Bardagi Kirigi", currentValue, currentValue + bonus,
                    $"+{bonus}", $"Raw roll {rawRoll} is odd: +3."));
                return bonus;
            }

            log.AddStep(new DamageStep(
                "Cay Bardagi Kirigi", currentValue, currentValue,
                "+0", $"Raw roll {rawRoll} is even — no effect."));
            return 0;
        }
    }
}
