using MistikKiraathane.Dice;
using MistikKiraathane.Combat;

namespace MistikKiraathane.Buffs
{
    /// <summary>
    /// Cay Tabagi (Common) — If current health is exactly 1, the first roll from this die each turn gains +4.
    /// Uses ctx.playerHealth and dice.hasBeenRolledThisTurn (false = first roll).
    /// Timing: PostRollAdditive
    /// </summary>
    public class BuffEffect_CayTabagi : BuffEffect
    {
        public override int OnPostRollAdditive(DiceInstance dice, int rawRoll, int currentValue,
            RollContext ctx, DamageLogEntry log)
        {
            if (ctx.playerHealth == 1 && !dice.hasBeenRolledThisTurn)
            {
                log.AddStep(new DamageStep(
                    "Cay Tabagi", currentValue, currentValue + 4,
                    "+4", "Low health first roll +4"));
                return 4;
            }
            return 0;
        }
    }
}
