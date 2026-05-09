using MistikKiraathane.Dice;
using MistikKiraathane.Combat;

namespace MistikKiraathane.Buffs
{
    /// <summary>
    /// Bozuk Para (Common) — After rolling this die, refund 1 AP once per turn globally.
    /// The actual AP refund is handled in DiceManager.RollDice callback (once-per-turn global cap).
    /// This script is a no-op in the damage pipeline.
    /// Timing: PostRollAdditive (returns 0)
    /// </summary>
    public class BuffEffect_BozukPara : BuffEffect
    {
        public override int OnPostRollAdditive(DiceInstance dice, int rawRoll, int currentValue,
            RollContext ctx, DamageLogEntry log)
        {
            return 0; // AP refund handled in DiceManager
        }
    }
}
