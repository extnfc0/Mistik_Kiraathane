using MistikKiraathane.Dice;
using MistikKiraathane.Combat;

namespace MistikKiraathane.Buffs
{
    /// <summary>
    /// Telve Buyusu — +2 to this die roll.
    /// Face-aware: if attached to a specific face, triggers only when that face is rolled.
    /// Die-level (legacy): triggers on every roll from this die.
    /// Timing: PostRollAdditive
    /// </summary>
    public class BuffEffect_TelveBuyusu : BuffEffect
    {
        public override int OnPostRollAdditive(DiceInstance dice, int rawRoll, int currentValue,
            RollContext ctx, DamageLogEntry log)
        {
            // Face-aware mode: only trigger when attached face is rolled
            if (Instance.attachedFaceValue != -1 && Instance.attachedFaceValue != rawRoll)
            {
                log.AddStep(new DamageStep(
                    "Telve Buyusu", currentValue, currentValue,
                    "+0", $"Face [{Instance.attachedFaceValue}] not rolled (rolled {rawRoll}) — no trigger."));
                return 0;
            }

            const int bonus = 2;
            log.AddStep(new DamageStep(
                "Telve Buyusu", currentValue, currentValue + bonus,
                $"+{bonus}", Instance.attachedFaceValue != -1
                    ? $"Face [{rawRoll}] triggered: +2."
                    : "Die roll +2."));
            return bonus;
        }
    }
}
