using MistikKiraathane.Dice;
using MistikKiraathane.Combat;
using MistikKiraathane.Core;

namespace MistikKiraathane.Buffs
{
    /// <summary>
    /// Peygamber Devesi — Critical (max) roll triggers echo chain for 0 AP.
    /// Face-aware: must be attached to Max face. Echo triggers only when Max face rolls.
    /// Die-level (legacy): triggers when rawRoll equals effectiveMax.
    /// Echo chains are limited to 1 per turn.
    /// Timing: CriticalTrigger
    /// </summary>
    public class BuffEffect_PeygamberDevesi : BuffEffect
    {
        public override bool OnCriticalTrigger(DiceInstance dice, int finalValue, int effectiveMax,
            RollContext ctx, TurnState turnState, DamageLogEntry log)
        {
            // Face-aware: only trigger when attached max face is rolled
            if (Instance.attachedFaceValue != -1)
            {
                if (Instance.attachedFaceValue != finalValue)
                {
                    log.AddStep(new DamageStep(
                        "Peygamber Devesi", finalValue, finalValue,
                        "Face miss", $"Max face [{Instance.attachedFaceValue}] not rolled (rolled {finalValue}) — echo not triggered."));
                    return false;
                }
            }
            else
            {
                // Die-level legacy: must equal effective max
                if (finalValue < effectiveMax)
                {
                    log.AddStep(new DamageStep(
                        "Peygamber Devesi", finalValue, finalValue,
                        "Not critical", $"Value ({finalValue}) != max ({effectiveMax}) — echo not triggered."));
                    return false;
                }
            }

            if (turnState.echoChainUsedThisTurn)
            {
                log.AddStep(new DamageStep(
                    "Peygamber Devesi", finalValue, finalValue,
                    "Echo already used", "Echo chain already triggered this turn — blocked."));
                return false;
            }

            turnState.echoChainUsedThisTurn = true;

            string triggerDesc = Instance.attachedFaceValue != -1
                ? $"Max face [{Instance.attachedFaceValue}] rolled — echo triggered. All dice echo at 0 AP."
                : $"Value ({finalValue}) = max ({effectiveMax}) — all dice echo at 0 AP.";
            log.AddStep(new DamageStep(
                "Peygamber Devesi", finalValue, finalValue,
                "CRITICAL! Echo triggered!", triggerDesc));

            string fireMsg = Instance.attachedFaceValue != -1
                ? $"CRITICAL! {dice.diceData.displayName} max face [{Instance.attachedFaceValue}] rolled! All dice will echo!"
                : $"CRITICAL! {dice.diceData.displayName} max rolled ({effectiveMax})! All dice will echo!";
            EventBus.FireLogMessage(fireMsg);
            return true;
        }
    }
}
