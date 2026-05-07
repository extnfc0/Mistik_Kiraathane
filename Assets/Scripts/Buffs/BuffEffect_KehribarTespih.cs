using MistikKiraathane.Dice;
using MistikKiraathane.Combat;
using MistikKiraathane.Core;

namespace MistikKiraathane.Buffs
{
    /// <summary>
    /// Buff #6: Kehribar Tespih
    /// Multiply the die result by x1.5 and round up.
    /// Timing: PostRollMultiplier
    /// </summary>
    public class BuffEffect_KehribarTespih : BuffEffect
    {
        public override int OnPostRollMultiplier(DiceInstance dice, int currentValue,
            RollContext ctx, TurnState turnState, DamageLogEntry log)
        {
            int newValue = UnityEngine.Mathf.CeilToInt(currentValue * 1.5f);
            log.AddStep(new DamageStep(
                "Kehribar Tespih", currentValue, newValue,
                "×1.5 ↑", $"×1.5, yukarı yuvarlandı. {currentValue} → {newValue}"
            ));
            return newValue;
        }
    }
}
