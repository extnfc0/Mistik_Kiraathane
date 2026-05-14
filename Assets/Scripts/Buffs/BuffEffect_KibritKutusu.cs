using MistikKiraathane.Dice;
using MistikKiraathane.Combat;
using MistikKiraathane.Core;

namespace MistikKiraathane.Buffs
{
    /// <summary>
    /// Kibrit Kutusu — +6. If turn target missed, -5 gold.
    /// Face-aware: if attached to a face, +6 fires only when that face rolls.
    /// The gold penalty (OnTurnEndEconomy) checks kibritKutusuUsedThisTurn,
    /// which DiceManager sets only when the buff actually fires.
    /// Die-level (legacy): +6 on every roll from this die.
    /// Timing: PostRollAdditive
    /// </summary>
    public class BuffEffect_KibritKutusu : BuffEffect
    {
        public override int OnPostRollAdditive(DiceInstance dice, int rawRoll, int currentValue,
            RollContext ctx, DamageLogEntry log)
        {
            if (Instance.attachedFaceValue != -1)
            {
                // Face-aware: only trigger when attached face is rolled
                if (Instance.attachedFaceValue != rawRoll)
                {
                    log.AddStep(new DamageStep(
                        "Kibrit Kutusu", currentValue, currentValue,
                        "+0", $"Face [{Instance.attachedFaceValue}] not rolled (rolled {rawRoll}) — no trigger."));
                    return 0;
                }

                log.AddStep(new DamageStep(
                    "Kibrit Kutusu", currentValue, currentValue + 6,
                    "+6", $"Face [{rawRoll}] triggered: +6."));
                return 6;
            }

            // Die-level legacy behavior
            log.AddStep(new DamageStep(
                "Kibrit Kutusu", currentValue, currentValue + 6,
                "+6", "Kibrit Kutusu: +6."));
            return 6;
        }

        public override void OnTurnEndEconomy(RunState runState, TurnState turnState, bool passedTarget)
        {
            if (!turnState.kibritKutusuUsedThisTurn) return;
            if (passedTarget) return;
            if (turnState.kibritKutusuPenaltyAppliedThisTurn) return;

            turnState.kibritKutusuPenaltyAppliedThisTurn = true;
            runState.AddGold(-5);
            EventBus.FireLogMessage("Kibrit Kutusu: target missed, -5 gold.");
        }
    }
}
