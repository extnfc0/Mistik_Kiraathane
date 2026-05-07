using MistikKiraathane.Dice;
using MistikKiraathane.Combat;
using MistikKiraathane.Core;

namespace MistikKiraathane.Buffs
{
    /// <summary>
    /// Buff #11: Falcının Küresi
    /// Allows the player to see the roll result and accept/reject it.
    /// If rejected, a second roll is made (must be accepted).
    /// Second roll does not spend AP.
    /// Once per turn.
    /// Timing: Utility (handled via PlayerChoiceRequest event)
    /// </summary>
    public class BuffEffect_FalcininKuresi : BuffEffect
    {
        public override bool NeedsPlayerChoice => true;

        public override int OnPlayerChoiceResult(bool accepted, int currentRoll, int rerollValue,
            DiceInstance dice, RollContext ctx, DamageLogEntry log)
        {
            if (accepted)
            {
                log.AddStep(new DamageStep(
                    "Falcının Küresi", currentRoll, currentRoll,
                    "Kabul", $"Oyuncu {currentRoll} değerini kabul etti."
                ));
                return currentRoll;
            }
            else
            {
                log.AddStep(new DamageStep(
                    "Falcının Küresi", currentRoll, rerollValue,
                    $"Yeniden At: {rerollValue}", $"Oyuncu {currentRoll} değerini reddetti. Yeni atış: {rerollValue}."
                ));
                return rerollValue;
            }
        }
    }
}
