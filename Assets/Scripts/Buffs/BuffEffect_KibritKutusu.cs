using MistikKiraathane.Dice;
using MistikKiraathane.Combat;
using MistikKiraathane.Core;

namespace MistikKiraathane.Buffs
{
    /// <summary>
    /// Kibrit Kutusu (Common) — This die gains +6. If the turn target is not met, lose 5 extra gold.
    /// The +6 fires in PostRollAdditive. The penalty fires at turn end via OnTurnEndEconomy.
    /// The "used this turn" flag is set in DiceManager.RollDice callback.
    /// Timing: PostRollAdditive
    /// </summary>
    public class BuffEffect_KibritKutusu : BuffEffect
    {
        public override int OnPostRollAdditive(DiceInstance dice, int rawRoll, int currentValue,
            RollContext ctx, DamageLogEntry log)
        {
            log.AddStep(new DamageStep(
                "Kibrit Kutusu", currentValue, currentValue + 6,
                "+6", "Kibrit Kutusu: +6"));
            return 6;
        }

        public override void OnTurnEndEconomy(RunState runState, TurnState turnState, bool passedTarget)
        {
            if (!turnState.kibritKutusuUsedThisTurn) return;
            if (passedTarget) return;
            if (turnState.kibritKutusuPenaltyAppliedThisTurn) return;

            turnState.kibritKutusuPenaltyAppliedThisTurn = true;
            runState.AddGold(-5);
            EventBus.FireLogMessage("Kibrit Kutusu: target missed, -5 gold");
        }
    }
}
