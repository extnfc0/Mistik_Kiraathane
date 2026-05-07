using MistikKiraathane.Dice;
using MistikKiraathane.Combat;
using MistikKiraathane.Core;

namespace MistikKiraathane.Buffs
{
    /// <summary>
    /// Buff #10: Hacivat'ın Gölgesi
    /// Copies the highest die result rolled earlier this turn.
    /// If no die has been rolled earlier, keep its own roll value.
    /// Copies finalBaseValue, not post-additive total damage.
    /// Timing: RollOverride
    /// </summary>
    public class BuffEffect_HacivatinGolgesi : BuffEffect
    {
        public override int OnRollOverride(DiceInstance dice, int currentBase, RollContext ctx,
            TurnState turnState, DamageLogEntry log)
        {
            int highestPrevious = turnState.GetHighestFinalBaseValue();

            if (highestPrevious <= 0 || turnState.rollResults.Count == 0)
            {
                log.AddStep(new DamageStep(
                    "Hacivat'ın Gölgesi", currentBase, currentBase,
                    "→ kendi", "Bu tur daha önce zar atılmadı — kendi değerini kullanıyor."
                ));
                return -1; // No override
            }

            if (highestPrevious > currentBase)
            {
                log.AddStep(new DamageStep(
                    "Hacivat'ın Gölgesi", currentBase, highestPrevious,
                    $"→ {highestPrevious}", $"Bu turdaki en yüksek değer kopyalandı: {highestPrevious}"
                ));
                return highestPrevious;
            }
            else
            {
                log.AddStep(new DamageStep(
                    "Hacivat'ın Gölgesi", currentBase, currentBase,
                    "→ kendi", $"Kendi değeri ({currentBase}) zaten en yüksek — değişiklik yok."
                ));
                return -1; // No override, own value is better
            }
        }
    }
}
