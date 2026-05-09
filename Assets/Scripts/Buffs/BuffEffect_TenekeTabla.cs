using MistikKiraathane.Dice;
using MistikKiraathane.Combat;

namespace MistikKiraathane.Buffs
{
    /// <summary>
    /// Teneke Tabla (Uncommon) — First roll from this die each turn costs 1 less AP (min 0).
    /// The actual AP cost reduction is handled in DiceManager.RollDice and CanRollDice.
    /// This script is a no-op in the damage pipeline.
    /// Timing: PreRoll (returns currentMax unchanged)
    /// </summary>
    public class BuffEffect_TenekeTabla : BuffEffect
    {
        public override int OnPreRoll(DiceInstance dice, int currentMax, RollContext ctx, DamageLogEntry log)
        {
            return currentMax; // cost reduction handled in DiceManager
        }
    }
}
