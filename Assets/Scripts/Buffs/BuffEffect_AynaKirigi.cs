using MistikKiraathane.Dice;
using MistikKiraathane.Combat;

namespace MistikKiraathane.Buffs
{
    /// <summary>
    /// Ayna Kirigi (Uncommon) — Even roll: next die +5. Odd roll: next die -1.
    /// The pending modifier is generated in DiceManager.RollDice callback after resolving.
    /// It is converted to a real PendingModifier before the next die's ResolveAsync call.
    /// This script is a no-op in the damage pipeline.
    /// Timing: PostRollAdditive (returns 0)
    /// </summary>
    public class BuffEffect_AynaKirigi : BuffEffect
    {
        public override int OnPostRollAdditive(DiceInstance dice, int rawRoll, int currentValue,
            RollContext ctx, DamageLogEntry log)
        {
            return 0; // pending modifier logic handled in DiceManager
        }
    }
}
