using System;
using System.Collections.Generic;
using UnityEngine;
using MistikKiraathane.Dice;
using MistikKiraathane.Buffs;
using MistikKiraathane.Core;

namespace MistikKiraathane.Combat
{
    /// <summary>
    /// The heart of the damage calculation system.
    /// Processes each die roll through a deterministic 13-step pipeline.
    /// All buff effects are called in strict timing order.
    /// Produces a DiceRollResult with full transparency for the combat log.
    ///
    /// PIPELINE ORDER:
    /// 1.  Boss seal check
    /// 2.  PreRoll modifiers (Raki Cesareti max increase)
    /// 3.  Raw roll
    /// 4.  Duman Halkasi advantage roll
    /// 5.  Falcinin Kuresi choice request (async callback)
    /// 6.  Roll override/copy (Hacivatın Golgesi, Yildiz Fali)
    /// 7.  Additive effects — face-aware buffs check rolled face here
    /// 8.  Pending neighbor modifiers applied to this die
    /// 9.  Neighbor effects generated (Tavla Pionu, Okeyin Laneti)
    /// 10. Multipliers (Kehribar Tespih, Mangal Kozu)
    /// 11. Critical/echo triggers (Peygamber Devesi) — face-aware check here
    /// 12. Add to turn total
    /// 13. Turn-end globals — called separately at turn end
    /// </summary>
    public class DamageResolver
    {
        private Dictionary<string, BuffEffect> _effectCache = new Dictionary<string, BuffEffect>();

        public BuffEffect GetEffect(BuffInstance buff)
        {
            if (_effectCache.TryGetValue(buff.uniqueId, out var effect))
                return effect;

            effect = BuffEffectFactory.CreateAndBind(buff);
            if (effect != null)
                _effectCache[buff.uniqueId] = effect;
            return effect;
        }

        public void ClearCache()
        {
            _effectCache.Clear();
        }

        /// <summary>
        /// Resolve a single die roll through the full pipeline.
        /// playerChoiceCallback: called when Falcinin Kuresi needs player input.
        /// If null, Falcinin Kuresi auto-accepts.
        /// </summary>
        public void ResolveAsync(RollContext ctx, TurnState turnState, Action<DiceRollResult> onComplete,
            Action<int, int, Action<bool>> playerChoiceCallback = null)
        {
            var dice = ctx.diceInstance;
            var result = new DiceRollResult();
            result.diceId   = dice.uniqueId;
            result.diceName = dice.diceData.displayName;
            result.isEcho   = ctx.isEchoRoll;

            var log = new DamageLogEntry(dice.uniqueId, dice.diceData.displayName,
                ctx.currentTurn, ctx.isEchoRoll);

            string echoTag = ctx.isEchoRoll ? " [ECHO]" : "";
            int apCost = ctx.isEchoRoll ? 0 : dice.diceData.apCost;
            EventBus.FireLogMessage($"{dice.diceData.displayName}{echoTag} atiliyor. AP: {ctx.currentAP} -> {ctx.currentAP - apCost}");

            var preRollBuffs     = new List<BuffEffect>();
            var rollModBuffs     = new List<BuffEffect>();
            var rollOverrideBuffs = new List<BuffEffect>();
            var additiveBuffs    = new List<BuffEffect>();
            var neighborBuffs    = new List<BuffEffect>();
            var multiplierBuffs  = new List<BuffEffect>();
            var criticalBuffs    = new List<BuffEffect>();
            var utilityBuffs     = new List<BuffEffect>();

            foreach (var buff in ctx.equippedBuffs)
            {
                // Step 1: Boss seal check
                if (ctx.sealedBuffIds != null && ctx.sealedBuffIds.Contains(buff.uniqueId))
                {
                    result.skippedBuffs.Add(buff.buffData.displayName);
                    log.AddStep(new DamageStep(buff.buffData.displayName, 0, 0,
                        "MUHURLU", $"{buff.buffData.displayName} muhurlu oldugu icin calismadi."));
                    EventBus.FireBuffSkipped(buff, "Muhurlu");
                    continue;
                }

                if (buff.isSpent)
                {
                    result.skippedBuffs.Add(buff.buffData.displayName);
                    continue;
                }

                var effect = GetEffect(buff);
                if (effect == null) continue;

                switch (buff.buffData.timing)
                {
                    case BuffTiming.PreRoll:          preRollBuffs.Add(effect);      break;
                    case BuffTiming.RollModifier:     rollModBuffs.Add(effect);      break;
                    case BuffTiming.RollOverride:     rollOverrideBuffs.Add(effect); break;
                    case BuffTiming.PostRollAdditive: additiveBuffs.Add(effect);     break;
                    case BuffTiming.NeighborModifier: neighborBuffs.Add(effect);     break;
                    case BuffTiming.PostRollMultiplier: multiplierBuffs.Add(effect); break;
                    case BuffTiming.CriticalTrigger:  criticalBuffs.Add(effect);     break;
                    case BuffTiming.Utility:          utilityBuffs.Add(effect);      break;
                }

                if (!(buff.buffData.isFaceAware && buff.attachedFaceValue != -1))
                {
                    result.triggeredBuffs.Add(buff.buffData.displayName);
                    EventBus.FireBuffTriggered(buff);
                }
            }

            // ====== Step 2: PreRoll modifiers ======
            int effectiveMax = dice.diceData.maxValue;
            foreach (var effect in preRollBuffs)
                effectiveMax = effect.OnPreRoll(dice, effectiveMax, ctx, log);
            result.effectiveMax = effectiveMax;
            ctx.effectiveMax = effectiveMax;

            // ====== Step 3: Raw roll ======
            int rawRoll = UnityEngine.Random.Range(1, effectiveMax + 1);
            var rawRolls = new List<int> { rawRoll };

            // ====== Step 4: Advantage roll (Duman Halkasi) ======
            int chosenRawRoll = rawRoll;
            foreach (var effect in rollModBuffs)
                chosenRawRoll = effect.OnRollModifier(dice, rawRolls, effectiveMax, ctx, log);
            result.rawRolls      = rawRolls;
            result.chosenRawRoll = chosenRawRoll;

            // ====== Step 5: Falcinin Kuresi ======
            int baseValue = chosenRawRoll;
            bool hasFalcininKuresi = false;
            BuffEffect falcininEffect = null;

            foreach (var effect in utilityBuffs)
            {
                if (effect.NeedsPlayerChoice && !turnState.falcininKuresiUsedThisTurn)
                {
                    hasFalcininKuresi = true;
                    falcininEffect = effect;
                    break;
                }
            }

            Action resumeResolve = () =>
            {
                // Identify and log the rolled face slot
                dice.EnsureFacesInitialized();
                ctx.rolledFace = dice.GetFace(chosenRawRoll);

                if (ctx.rolledFace != null)
                {
                    string faceInfo = ctx.rolledFace.attachedBuff != null
                        ? $"Face buff: {ctx.rolledFace.attachedBuff.buffData.displayName}"
                        : "Face empty.";
                    EventBus.FireLogMessage($"{dice.diceData.displayName} rolled face [{chosenRawRoll}]. {faceInfo}");
                }

                // ====== Step 6: Roll override ======
                result.baseValue = baseValue;
                foreach (var effect in rollOverrideBuffs)
                {
                    int overrideVal = effect.OnRollOverride(dice, baseValue, ctx, turnState, log);
                    if (overrideVal >= 0)
                        baseValue = overrideVal;
                }
                result.finalBaseValue = baseValue;

                // ====== Step 7: Additive effects ======
                int currentValue = baseValue;
                int totalAdditive = 0;
                foreach (var effect in additiveBuffs)
                {
                    int bonus = effect.OnPostRollAdditive(dice, chosenRawRoll, currentValue, ctx, log);
                    totalAdditive += bonus;
                    currentValue  += bonus;
                    if (effect.Instance.buffData.isFaceAware && effect.Instance.attachedFaceValue != -1 && bonus != 0)
                    {
                        result.triggeredBuffs.Add(effect.Instance.buffData.displayName);
                        EventBus.FireBuffTriggered(effect.Instance);
                        turnState.faceAttachedBuffIdsTriggeredThisTurn.Add(effect.Instance.buffData.effectClassId);
                    }
                }
                result.additiveBonus = totalAdditive;

                // ====== Step 8: Apply pending neighbor modifiers TO this die ======
                var pendingForThis = turnState.GetPendingModifiersForDice(dice.uniqueId);
                foreach (var pending in pendingForThis)
                {
                    currentValue += pending.bonusAmount;
                    pending.applied = true;
                    log.AddStep(new DamageStep(
                        pending.sourceName, currentValue - pending.bonusAmount, currentValue,
                        $"+{pending.bonusAmount}", $"Komsu etkisi uygulandi: +{pending.bonusAmount}"
                    ));
                    totalAdditive += pending.bonusAmount;
                }

                // ====== Step 9: Neighbor modifiers FROM this die ======
                int selfPenalty = 0;
                foreach (var effect in neighborBuffs)
                    selfPenalty += effect.OnNeighborModifier(dice, currentValue, ctx, turnState, log);

                if (selfPenalty < 0)
                {
                    int before = currentValue;
                    currentValue = Math.Max(0, currentValue + selfPenalty);
                    result.penalty = before - currentValue;
                }

                // ====== Step 10: Multipliers ======
                foreach (var effect in multiplierBuffs)
                    currentValue = effect.OnPostRollMultiplier(dice, currentValue, ctx, turnState, log);

                if (currentValue < 0) currentValue = 0;
                result.finalDamage = currentValue;

                // ====== Step 11: Critical/echo triggers (Peygamber Devesi) ======
                bool triggerEcho = false;
                result.isCritical = (chosenRawRoll == effectiveMax);

                foreach (var effect in criticalBuffs)
                {
                    bool fired = effect.OnCriticalTrigger(dice, chosenRawRoll, effectiveMax, ctx, turnState, log);
                    if (fired)
                    {
                        triggerEcho = true;
                        if (effect.Instance.buffData.isFaceAware && effect.Instance.attachedFaceValue != -1)
                        {
                            result.triggeredBuffs.Add(effect.Instance.buffData.displayName);
                            EventBus.FireBuffTriggered(effect.Instance);
                            turnState.faceAttachedBuffIdsTriggeredThisTurn.Add(effect.Instance.buffData.effectClassId);
                        }
                    }
                }

                // ====== Step 12: Finalize ======
                log.finalDamage = result.finalDamage;
                result.logSteps = log.steps;

                foreach (var line in log.GetLogLines())
                    EventBus.FireLogMessage(line);

                if (triggerEcho)
                    turnState.echoChainActive = true;

                onComplete?.Invoke(result);
            };

            if (hasFalcininKuresi && playerChoiceCallback != null)
            {
                turnState.falcininKuresiUsedThisTurn = true;
                int rerollValue = UnityEngine.Random.Range(1, effectiveMax + 1);

                playerChoiceCallback(baseValue, effectiveMax, (accepted) =>
                {
                    baseValue = falcininEffect.OnPlayerChoiceResult(
                        accepted, baseValue, rerollValue, dice, ctx, log);
                    if (!accepted)
                    {
                        result.usedFalcininKuresiReroll = true;
                        rawRolls.Add(rerollValue);
                        result.chosenRawRoll = baseValue;
                    }
                    resumeResolve();
                });
                return;
            }
            else if (hasFalcininKuresi && playerChoiceCallback == null)
            {
                turnState.falcininKuresiUsedThisTurn = true;
                log.AddStep(new DamageStep("Falcinin Kuresi", baseValue, baseValue,
                    "Otomatik kabul", "Oyuncu secimi yok — deger kabul edildi."));
            }

            resumeResolve();
        }

        /// <summary>
        /// Apply turn-end global effects after all dice have been rolled.
        /// </summary>
        public int ApplyTurnEndGlobals(int totalDamage, TurnState turnState, List<DiceInstance> allDice)
        {
            var log = new DamageLogEntry("TURN_END", "Tur Sonu", turnState.turnNumber, false);
            int modified = totalDamage;

            foreach (var dice in allDice)
            {
                foreach (var buff in dice.equippedBuffs)
                {
                    if (buff.buffData.timing != BuffTiming.TurnEndGlobal) continue;
                    if (buff.isSealedThisTurn) continue;
                    if (buff.isSpent) continue;

                    var effect = GetEffect(buff);
                    if (effect == null) continue;

                    modified = effect.OnTurnEndGlobal(modified, turnState, log);
                }
            }

            if (modified != totalDamage)
            {
                foreach (var line in log.GetLogLines())
                    EventBus.FireLogMessage(line);
            }

            return modified;
        }

        /// <summary>
        /// Check defensive buffs to see if health loss should be blocked.
        /// </summary>
        public bool CheckDefensiveBuffs(RunState runState)
        {
            foreach (var dice in runState.allDice)
            {
                foreach (var buff in dice.equippedBuffs)
                {
                    if (buff.buffData.timing != BuffTiming.Defensive) continue;
                    if (buff.isSealedThisTurn) continue;
                    if (buff.isSpent) continue;

                    var effect = GetEffect(buff);
                    if (effect == null) continue;

                    if (effect.OnDefensive(buff, runState))
                        return true;
                }
            }
            return false;
        }
    }
}
