using MistikKiraathane.Dice;
using MistikKiraathane.Combat;
using MistikKiraathane.Core;

namespace MistikKiraathane.Buffs
{
    /// <summary>
    /// Buff #15: Cinli Nargile
    /// At the end of the turn, multiply total turn damage by x2.
    /// Multiple copies must not stack (only applied once).
    /// D20 only.
    /// Timing: TurnEndGlobal
    /// </summary>
    public class BuffEffect_CinliNargile : BuffEffect
    {
        public override int OnTurnEndGlobal(int totalDamage, TurnState turnState, DamageLogEntry log)
        {
            // Check for duplicate prevention
            if (turnState.cinliNargileApplied)
            {
                log.AddStep(new DamageStep(
                    "Cinli Nargile", totalDamage, totalDamage,
                    "×1 (already applied)", "Multiple copies don't stack."
                ));
                return totalDamage;
            }

            turnState.cinliNargileApplied = true;
            int newTotal = totalDamage * 2;
            log.AddStep(new DamageStep(
                "Cinli Nargile", totalDamage, newTotal,
                "×2", $"Turn-end total dmg ×2: {totalDamage} → {newTotal}"
            ));
            EventBus.FireLogMessage($"💨 Cinli Nargile triggered! Total dmg ×2: {totalDamage} → {newTotal}");
            return newTotal;
        }
    }
}
