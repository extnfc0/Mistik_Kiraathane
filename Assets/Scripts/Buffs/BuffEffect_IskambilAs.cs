using MistikKiraathane.Dice;
using MistikKiraathane.Combat;

namespace MistikKiraathane.Buffs
{
    /// <summary>
    /// Iskambil As — +5 on max roll.
    /// Face-aware: must be attached to the Max face. Triggers only when Max face rolls.
    /// Die-level (legacy): triggers when rawRoll equals effectiveMax.
    /// Timing: PostRollAdditive
    /// </summary>
    public class BuffEffect_IskambilAs : BuffEffect
    {
        public override int OnPostRollAdditive(DiceInstance dice, int rawRoll, int currentValue,
            RollContext ctx, DamageLogEntry log)
        {
            if (Instance.attachedFaceValue != -1)
            {
                // Face-aware: only trigger when attached max face is rolled
                if (Instance.attachedFaceValue != rawRoll)
                {
                    log.AddStep(new DamageStep(
                        "Iskambil As", currentValue, currentValue,
                        "+0", $"Max face [{Instance.attachedFaceValue}] not rolled (rolled {rawRoll}) — no trigger."));
                    return 0;
                }

                log.AddStep(new DamageStep(
                    "Iskambil As", currentValue, currentValue + 5,
                    "+5", $"Max face [{rawRoll}] rolled: +5."));
                return 5;
            }

            // Die-level legacy behavior
            if (rawRoll == ctx.effectiveMax)
            {
                log.AddStep(new DamageStep(
                    "Iskambil As", currentValue, currentValue + 5,
                    "+5", "Max roll: +5."));
                return 5;
            }

            return 0;
        }
    }
}
