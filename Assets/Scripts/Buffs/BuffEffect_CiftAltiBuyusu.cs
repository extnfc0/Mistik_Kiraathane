using MistikKiraathane.Dice;
using MistikKiraathane.Combat;
using MistikKiraathane.Core;

namespace MistikKiraathane.Buffs
{
    /// <summary>
    /// Buff #14: Çift Altı Büyüsü
    /// If 2 or more dice produce equal finalBaseValue in the same turn,
    /// multiply the total turn damage by x3.
    /// Multiple copies must not stack (only applied once).
    /// D20 only.
    /// Timing: TurnEndGlobal
    /// </summary>
    public class BuffEffect_CiftAltiBuyusu : BuffEffect
    {
        public override int OnTurnEndGlobal(int totalDamage, TurnState turnState, DamageLogEntry log)
        {
            // Check for duplicate prevention
            if (turnState.ciftAltiBuyusuApplied)
            {
                log.AddStep(new DamageStep(
                    "Çift Altı Büyüsü", totalDamage, totalDamage,
                    "×1 (already applied)", "Multiple copies don't stack."
                ));
                return totalDamage;
            }

            if (turnState.HasDuplicateFinalBaseValues())
            {
                int newTotal = totalDamage * 3;
                turnState.ciftAltiBuyusuApplied = true;
                log.AddStep(new DamageStep(
                    "Çift Altı Büyüsü", totalDamage, newTotal,
                    "×3", $"Two dice matched base value this turn — total dmg ×3!"
                ));
                EventBus.FireLogMessage($"✨ Çift Altı Büyüsü triggered! Total dmg ×3: {totalDamage} → {newTotal}");
                return newTotal;
            }
            else
            {
                log.AddStep(new DamageStep(
                    "Çift Altı Büyüsü", totalDamage, totalDamage,
                    "×1", "No matching base values — no effect."
                ));
                return totalDamage;
            }
        }
    }
}
