using System.Collections.Generic;
using MistikKiraathane.Dice;
using MistikKiraathane.Combat;

namespace MistikKiraathane.Buffs
{
    /// <summary>
    /// Buff #5: Duman Halkası
    /// Roll the die twice and use the higher result.
    /// Both rolls use the effective max value.
    /// AP cost does not change.
    /// Timing: RollModifier (during raw roll stage)
    /// </summary>
    public class BuffEffect_DumanHalkasi : BuffEffect
    {
        public override int OnRollModifier(DiceInstance dice, List<int> rawRolls, int effectiveMax,
            RollContext ctx, DamageLogEntry log)
        {
            // Generate a second roll
            int secondRoll = UnityEngine.Random.Range(1, effectiveMax + 1);
            rawRolls.Add(secondRoll);

            int firstRoll = rawRolls[0];
            int chosen = firstRoll > secondRoll ? firstRoll : secondRoll;

            log.AddStep(new DamageStep(
                "Duman Halkası", firstRoll, chosen,
                $"max({firstRoll}, {secondRoll})",
                $"İki atış yapıldı: {firstRoll} ve {secondRoll}. {chosen} seçildi."
            ));

            return chosen;
        }
    }
}
