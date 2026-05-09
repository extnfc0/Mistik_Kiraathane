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
    /// PIPELINE ORDER (corrected):
    /// 1. Boss seal check
    /// 2. PreRoll modifiers (Rakı Cesareti max increase)
    /// 3. Raw roll (Random.Range using effective max)
    /// 4. Duman Halkası advantage roll (roll twice, pick higher)
    /// 5. Falcının Küresi choice request (via callback)
    /// 6. Roll override/copy (Hacivat'ın Gölgesi, Yıldız Falı)
    /// 7. Additive effects (Telve Büyüsü, Çay Bardağı Kırığı)
    /// 8. Pending neighbor modifiers applied to this die
    /// 9. Neighbor effects generated (Tavla Pionu, Okeyin Laneti)
    /// 10. Multipliers (Kehribar Tespih, Mangal Közü)
    /// 11. Critical/echo triggers (Peygamber Devesi)
    /// 12. Add to turn total
    /// 13. Turn-end globals (Çift Altı Büyüsü, Cinli Nargile) — called separately at turn end
    /// </summary>
    public class DamageResolver
    {
        // Cache of buff effects keyed by BuffInstance.uniqueId
        private Dictionary<string, BuffEffect> _effectCache = new Dictionary<string, BuffEffect>();

        /// <summary>
        /// Get or create the BuffEffect for a given BuffInstance.
        /// </summary>
        public BuffEffect GetEffect(BuffInstance buff)
        {
            if (_effectCache.TryGetValue(buff.uniqueId, out var effect))
                return effect;

            effect = BuffEffectFactory.CreateAndBind(buff);
            if (effect != null)
                _effectCache[buff.uniqueId] = effect;
            return effect;
        }

        /// <summary>
        /// Clear the effect cache (call on new run).
        /// </summary>
        public void ClearCache()
        {
            _effectCache.Clear();
        }

        /// <summary>
        /// Resolve a single die roll through the full pipeline.
        /// Returns the complete DiceRollResult.
        ///
        /// playerChoiceCallback: If non-null, called when Falcının Küresi needs player input.
        /// The callback receives (currentRoll, effectiveMax, Action&lt;bool&gt; respond).
        /// If null, Falcının Küresi auto-accepts.
        /// </summary>
        public void ResolveAsync(RollContext ctx, TurnState turnState, Action<DiceRollResult> onComplete,
            Action<int, int, Action<bool>> playerChoiceCallback = null)
        {
            var dice = ctx.diceInstance;
            var result = new DiceRollResult();
            result.diceId = dice.uniqueId;
            result.diceName = dice.diceData.displayName;
            result.isEcho = ctx.isEchoRoll;

            var log = new DamageLogEntry(dice.uniqueId, dice.diceData.displayName,
                ctx.currentTurn, ctx.isEchoRoll);

            string echoTag = ctx.isEchoRoll ? " [ECHO]" : "";
            int apCost = ctx.isEchoRoll ? 0 : dice.diceData.apCost;
            EventBus.FireLogMessage($"{dice.diceData.displayName}{echoTag} atılıyor. AP: {ctx.currentAP} → {ctx.currentAP - apCost}");

            // Separate buffs by timing, filtering sealed
            var preRollBuffs = new List<BuffEffect>();
            var rollModBuffs = new List<BuffEffect>();
            var rollOverrideBuffs = new List<BuffEffect>();
            var additiveBuffs = new List<BuffEffect>();
            var neighborBuffs = new List<BuffEffect>();
            var multiplierBuffs = new List<BuffEffect>();
            var criticalBuffs = new List<BuffEffect>();
            var utilityBuffs = new List<BuffEffect>();

            foreach (var buff in ctx.equippedBuffs)
            {
                // Step 1: Boss seal check
                if (ctx.sealedBuffIds != null && ctx.sealedBuffIds.Contains(buff.uniqueId))
                {
                    result.skippedBuffs.Add(buff.buffData.displayName);
                    log.AddStep(new DamageStep(buff.buffData.displayName, 0, 0,
                        "MÜHÜRLÜ", $"{buff.buffData.displayName} mühürlü olduğu için çalışmadı."));
                    EventBus.FireBuffSkipped(buff, "Mühürlü");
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
                    case BuffTiming.PreRoll:
                        preRollBuffs.Add(effect);
                        break;
                    case BuffTiming.RollModifier:
                        rollModBuffs.Add(effect);
                        break;
                    case BuffTiming.RollOverride:
                        rollOverrideBuffs.Add(effect);
                        break;
                    case BuffTiming.PostRollAdditive:
                        additiveBuffs.Add(effect);
                        break;
                    case BuffTiming.NeighborModifier:
                        neighborBuffs.Add(effect);
                        break;
                    case BuffTiming.PostRollMultiplier:
                        multiplierBuffs.Add(effect);
                        break;
                    case BuffTiming.CriticalTrigger:
                        criticalBuffs.Add(effect);
                        break;
                    case BuffTiming.Utility:
                        utilityBuffs.Add(effect);
                        break;
                    // Defensive, Economy, TurnEndGlobal handled separately
                }

                result.triggeredBuffs.Add(buff.buffData.displayName);
                EventBus.FireBuffTriggered(buff);
            }

            // ====== Step 2: PreRoll modifiers (Rakı Cesareti) ======
            int effectiveMax = dice.diceData.maxValue;
            foreach (var effect in preRollBuffs)
            {
                effectiveMax = effect.OnPreRoll(dice, effectiveMax, ctx, log);
            }
            result.effectiveMax = effectiveMax;
            ctx.effectiveMax = effectiveMax; // allow post-roll buff effects to read effective max

            // ====== Step 3: Raw roll ======
            int rawRoll = UnityEngine.Random.Range(1, effectiveMax + 1);
            var rawRolls = new List<int> { rawRoll };

            // ====== Step 4: Duman Halkası advantage roll ======
            int chosenRawRoll = rawRoll;
            foreach (var effect in rollModBuffs)
            {
                chosenRawRoll = effect.OnRollModifier(dice, rawRolls, effectiveMax, ctx, log);
            }
            result.rawRolls = rawRolls;
            result.chosenRawRoll = chosenRawRoll;

            // ====== Step 5: Falcının Küresi ======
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
                // ====== Step 6: Roll override/copy (Hacivat'ın Gölgesi, Yıldız Falı) ======
                result.baseValue = baseValue;
                foreach (var effect in rollOverrideBuffs)
                {
                    int overrideVal = effect.OnRollOverride(dice, baseValue, ctx, turnState, log);
                    if (overrideVal >= 0) // -1 means no override
                    {
                        baseValue = overrideVal;
                    }
                }
                result.finalBaseValue = baseValue;

                // ====== Step 7: Additive effects ======
                int currentValue = baseValue;
                int totalAdditive = 0;
                foreach (var effect in additiveBuffs)
                {
                    int bonus = effect.OnPostRollAdditive(dice, chosenRawRoll, currentValue, ctx, log);
                    totalAdditive += bonus;
                    currentValue += bonus;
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
                        $"+{pending.bonusAmount}", $"Komşu etkisi uygulandı: +{pending.bonusAmount}"
                    ));
                    totalAdditive += pending.bonusAmount;
                }

                // ====== Step 9: Generate neighbor modifiers FROM this die ======
                int selfPenalty = 0;
                foreach (var effect in neighborBuffs)
                {
                    int penalty = effect.OnNeighborModifier(dice, currentValue, ctx, turnState, log);
                    selfPenalty += penalty; // negative = penalty
                }

                // Apply self penalty
                if (selfPenalty < 0)
                {
                    int before = currentValue;
                    currentValue = Math.Max(0, currentValue + selfPenalty);
                    result.penalty = before - currentValue;
                }

                // ====== Step 10: Multipliers (Kehribar Tespih, Mangal Közü) ======
                foreach (var effect in multiplierBuffs)
                {
                    currentValue = effect.OnPostRollMultiplier(dice, currentValue, ctx, turnState, log);
                }

                // Ensure non-negative
                if (currentValue < 0) currentValue = 0;
                result.finalDamage = currentValue;

                // ====== Step 11: Critical/echo triggers (Peygamber Devesi) ======
                bool triggerEcho = false;
                result.isCritical = (chosenRawRoll == effectiveMax);

                foreach (var effect in criticalBuffs)
                {
                    if (effect.OnCriticalTrigger(dice, chosenRawRoll, effectiveMax, ctx, turnState, log))
                    {
                        triggerEcho = true;
                    }
                }

                // ====== Step 12: Finalize ======
                log.finalDamage = result.finalDamage;
                result.logSteps = log.steps;

                // Log all steps
                foreach (var line in log.GetLogLines())
                {
                    EventBus.FireLogMessage(line);
                }

                if (triggerEcho)
                {
                    turnState.echoChainActive = true;
                }

                onComplete?.Invoke(result);
            };

            if (hasFalcininKuresi && playerChoiceCallback != null)
            {
                turnState.falcininKuresiUsedThisTurn = true;
                // Pre-generate the reroll value in case player rejects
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
                return; // End early, wait for callback
            }
            else if (hasFalcininKuresi && playerChoiceCallback == null)
            {
                // No callback provided — auto-accept
                turnState.falcininKuresiUsedThisTurn = true;
                log.AddStep(new DamageStep("Falcının Küresi", baseValue, baseValue,
                    "Otomatik kabul", "Oyuncu seçimi yok — değer kabul edildi."));
            }

            resumeResolve();

        }



        /// <summary>
        /// Apply turn-end global effects (Çift Altı Büyüsü, Cinli Nargile).
        /// Called once at the end of the turn AFTER all dice have been rolled.
        /// Modifies totalDamage in place and returns the new total.
        /// </summary>
        public int ApplyTurnEndGlobals(int totalDamage, TurnState turnState, List<DiceInstance> allDice)
        {
            var log = new DamageLogEntry("TURN_END", "Tur Sonu", turnState.turnNumber, false);
            int modified = totalDamage;

            // Collect all TurnEndGlobal buffs from all dice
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

            // Log turn-end effects
            if (modified != totalDamage)
            {
                foreach (var line in log.GetLogLines())
                {
                    EventBus.FireLogMessage(line);
                }
            }

            return modified;
        }

        /// <summary>
        /// Check defensive buffs to see if health loss should be blocked.
        /// Returns true if health loss is blocked.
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

            // Also check inventory (Nazar Boncuğu doesn't need to be equipped per spec,
            // but spec says "equipped" — we'll check equipped only)
            return false;
        }
    }
}
