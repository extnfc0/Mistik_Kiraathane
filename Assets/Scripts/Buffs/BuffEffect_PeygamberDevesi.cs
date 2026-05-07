using MistikKiraathane.Dice;
using MistikKiraathane.Combat;
using MistikKiraathane.Core;

namespace MistikKiraathane.Buffs
{
    /// <summary>
    /// Buff #12: Peygamber Devesi
    /// If the roll is critical (equals die's effective max value), all dice
    /// on the board are triggered again for 0 AP (echo roll).
    /// Echo chains are limited to 1 per turn (no infinite loops).
    /// Critical max value is the max after Rakı Cesareti.
    /// Timing: CriticalTrigger
    /// </summary>
    public class BuffEffect_PeygamberDevesi : BuffEffect
    {
        public override bool OnCriticalTrigger(DiceInstance dice, int finalValue, int effectiveMax,
            RollContext ctx, TurnState turnState, DamageLogEntry log)
        {
            // Check for critical: roll equals effective max
            if (finalValue < effectiveMax)
            {
                log.AddStep(new DamageStep(
                    "Peygamber Devesi", finalValue, finalValue,
                    "Kritik değil", $"Değer ({finalValue}) ≠ maks ({effectiveMax}) — echo tetiklenmedi."
                ));
                return false;
            }

            // Check if echo has already been used this turn
            if (turnState.echoChainUsedThisTurn)
            {
                log.AddStep(new DamageStep(
                    "Peygamber Devesi", finalValue, finalValue,
                    "Echo zaten kullanıldı", "Bu tur zaten bir echo zinciri tetiklendi — sonsuz döngü engellendi."
                ));
                return false;
            }

            // Trigger echo chain
            turnState.echoChainUsedThisTurn = true;
            log.AddStep(new DamageStep(
                "Peygamber Devesi", finalValue, finalValue,
                "KRİTİK! Echo tetiklendi!", $"Değer ({finalValue}) = maks ({effectiveMax}) — tüm zarlar yeniden atılacak (0 AP)."
            ));

            EventBus.FireLogMessage($"⚡ KRİTİK! {dice.diceData.displayName} maksimum attı ({effectiveMax})! Tüm zarlar echo atışı yapacak!");
            return true;
        }
    }
}
