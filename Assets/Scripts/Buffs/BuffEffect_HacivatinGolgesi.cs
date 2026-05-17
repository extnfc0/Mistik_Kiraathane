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
                    "→ self", "No dice rolled yet this turn — using own value."
                ));
                return -1; // No override
            }

            if (highestPrevious > currentBase)
            {
                log.AddStep(new DamageStep(
                    "Hacivat'ın Gölgesi", currentBase, highestPrevious,
                    $"→ {highestPrevious}", $"Copied highest value this turn: {highestPrevious}"
                ));
                return highestPrevious;
            }
            else
            {
                log.AddStep(new DamageStep(
                    "Hacivat'ın Gölgesi", currentBase, currentBase,
                    "→ self", $"Own value ({currentBase}) is already highest — no change."
                ));
                return -1; // No override, own value is better
            }
        }
    }
}
