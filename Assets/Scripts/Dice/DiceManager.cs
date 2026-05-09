using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MistikKiraathane.Core;
using MistikKiraathane.Buffs;
using MistikKiraathane.Combat;

namespace MistikKiraathane.Dice
{
    /// <summary>
    /// Manages all dice operations: rolling, buying, equipping/removing buffs.
    /// Validates AP costs and delegates to DamageResolver for roll calculation.
    /// </summary>
    public class DiceManager : MonoBehaviour
    {
        private RunState _runState;
        private TurnState _turnState;
        private DamageResolver _resolver;

        // Callback for when rolling is complete (including async Falcının Küresi)
        public event Action<DiceInstance, DiceRollResult> OnRollComplete;

        // For Falcının Küresi async handling
        private bool _waitingForPlayerChoice;
        private Action<bool> _pendingChoiceCallback;

        public void Initialize(RunState runState, DamageResolver resolver)
        {
            _runState = runState;
            _resolver = resolver;
        }

        public void SetTurnState(TurnState turnState)
        {
            _turnState = turnState;
        }

        /// <summary>
        /// Check if a die can be rolled (AP check, lock check).
        /// Returns error message or null if OK.
        /// </summary>
        public string CanRollDice(DiceInstance dice, bool isEcho = false)
        {
            if (dice == null) return "Zar bulunamadı.";
            if (dice.diceData == null) return "Zar verisi bulunamadı.";
            if (dice.isLockedThisTurn) return $"{dice.diceData.displayName} bu tur kilitli.";

            if (!isEcho)
            {
                if (_runState == null)
                {
                    Debug.LogWarning("[DICE DEBUG] CanRollDice called but _runState is null.");
                    return "Sistem hazir degil.";
                }

                int apCost = dice.diceData.apCost;
                // Check Teneke Tabla discount (check-only, does not set flag)
                if (_turnState != null && !_turnState.tenekeTablaUsedDiceIds.Contains(dice.uniqueId))
                {
                    foreach (var b in dice.equippedBuffs)
                    {
                        if (b.buffData.effectClassId == "TenekeTabla" && !b.isSealedThisTurn && !b.isSpent)
                        { apCost = Math.Max(0, apCost - 1); break; }
                    }
                }
                if (_runState.currentAP < apCost)
                    return $"AP yetersiz. {dice.diceData.displayName} icin {apCost} AP gerekir, mevcut AP: {_runState.currentAP}";
            }

            return null; // OK
        }

        /// <summary>
        /// Roll a die. Spends AP, resolves damage through the pipeline.
        /// Returns the roll result, or null if the roll was blocked.
        /// </summary>
        public void RollDice(DiceInstance dice, bool isEcho = false)
        {
            string error = CanRollDice(dice, isEcho);
            if (error != null)
            {
                EventBus.FireLogMessage(error);
                return;
            }

            // Spend AP (Teneke Tabla may reduce cost by 1 for first roll from this die)
            if (!isEcho)
            {
                int effectiveAPCost = dice.diceData.apCost;
                if (_turnState != null && !_turnState.tenekeTablaUsedDiceIds.Contains(dice.uniqueId))
                {
                    foreach (var b in dice.equippedBuffs)
                    {
                        if (b.buffData.effectClassId == "TenekeTabla" && !b.isSealedThisTurn && !b.isSpent)
                        {
                            effectiveAPCost = Math.Max(0, effectiveAPCost - 1);
                            _turnState.tenekeTablaUsedDiceIds.Add(dice.uniqueId);
                            EventBus.FireLogMessage("Teneke Tabla: roll cost -1 AP");
                            break;
                        }
                    }
                }
                if (!_runState.SpendAP(effectiveAPCost))
                {
                    EventBus.FireLogMessage("AP harcama basarisiz.");
                    return;
                }
            }

            // Convert Ayna Kirigi pending modifier to a real pending modifier for this die
            if (_turnState.pendingNextRollBonus != 0)
            {
                _turnState.pendingModifiers.Add(new PendingModifier(
                    dice.uniqueId, _turnState.pendingNextRollBonus,
                    _turnState.pendingNextRollSource, "AynaKirigi"
                ));
                int pendingDisplay = _turnState.pendingNextRollBonus;
                EventBus.FireLogMessage($"Ayna Kirigi applied: {(pendingDisplay >= 0 ? "+" : "")}{pendingDisplay}");
                _turnState.pendingNextRollBonus = 0;
                _turnState.pendingNextRollSource = "";
            }

            // Build roll context
            var ctx = new RollContext
            {
                diceInstance = dice,
                isEchoRoll = isEcho,
                isFreeRoll = isEcho,
                currentTurn = _turnState.turnNumber,
                currentAP = _runState.currentAP,
                playerHealth = _runState.health,
                effectiveMax = dice.diceData.maxValue,
                equippedBuffs = new List<BuffInstance>(dice.equippedBuffs),
                sealedBuffIds = _runState.currentBoss != null ? _runState.currentBoss.sealedBuffIds : new List<string>(),
                pendingModifiers = new List<PendingModifier>(_turnState.pendingModifiers),
                bossState = _runState.currentBoss,
                previousRollsThisTurn = new List<DiceRollResult>(_turnState.rollResults),
                rolledDiceCountBeforeThisRoll = _turnState.rollCount,
                allDice = _runState.allDice
            };

            // Check for Falcının Küresi — use event-based callback
            Action<int, int, Action<bool>> playerChoiceCb = null;
            bool hasFalcininKuresi = false;

            foreach (var buff in dice.equippedBuffs)
            {
                if (buff.buffData.effectClassId == "FalcininKuresi" &&
                    !buff.isSealedThisTurn && !buff.isSpent &&
                    !_turnState.falcininKuresiUsedThisTurn)
                {
                    hasFalcininKuresi = true;
                    break;
                }
            }

            if (hasFalcininKuresi)
            {
                playerChoiceCb = (rollVal, maxVal, respond) =>
                {
                    // Fire event for UI to handle
                    var request = new PlayerChoiceRequest
                    {
                        diceId = dice.uniqueId,
                        diceName = dice.diceData.displayName,
                        rollValue = rollVal,
                        effectiveMax = maxVal,
                        buffName = "Falcının Küresi",
                        callback = respond
                    };
                    EventBus.FirePlayerChoiceRequested(request);
                };
            }

            // Resolve damage with async callback
            _resolver.ResolveAsync(ctx, _turnState, (result) => 
            {
                // Mark die as rolled
                dice.hasBeenRolledThisTurn = true;
                dice.rollOrderThisTurn = _turnState.rollCount;
                dice.lastRollFinalDamage = result.finalDamage;
                dice.lastRollFinalBaseValue = result.finalBaseValue;

                // Record roll and add damage
                _turnState.RecordRoll(result);
                _turnState.AddDamage(result.finalDamage);

                // Bozuk Para: refund 1 AP once per turn globally
                if (!_turnState.bozukParaTriggeredThisTurn)
                {
                    foreach (var b in dice.equippedBuffs)
                    {
                        if (b.buffData.effectClassId == "BozukPara" && !b.isSealedThisTurn && !b.isSpent)
                        {
                            int newAP = Math.Min(_runState.currentAP + 1, _runState.maxAP);
                            if (newAP > _runState.currentAP)
                            {
                                _runState.currentAP = newAP;
                                EventBus.FireAPChanged(_runState.currentAP, _runState.maxAP);
                            }
                            _turnState.bozukParaTriggeredThisTurn = true;
                            EventBus.FireLogMessage("Bozuk Para: +1 AP refunded");
                            break;
                        }
                    }
                }

                // Kibrit Kutusu: mark as used this turn for end-of-turn penalty check
                if (!_turnState.kibritKutusuUsedThisTurn)
                {
                    foreach (var b in dice.equippedBuffs)
                    {
                        if (b.buffData.effectClassId == "KibritKutusu" && !b.isSealedThisTurn && !b.isSpent)
                        { _turnState.kibritKutusuUsedThisTurn = true; break; }
                    }
                }

                // Ayna Kirigi: generate pending modifier for next die based on even/odd
                foreach (var b in dice.equippedBuffs)
                {
                    if (b.buffData.effectClassId == "AynaKirigi" && !b.isSealedThisTurn && !b.isSpent)
                    {
                        if (result.chosenRawRoll % 2 == 0)
                        {
                            _turnState.pendingNextRollBonus += 5;
                            _turnState.pendingNextRollSource = "Ayna Kirigi";
                            EventBus.FireLogMessage("Ayna Kirigi: next die +5");
                        }
                        else
                        {
                            _turnState.pendingNextRollBonus -= 1;
                            _turnState.pendingNextRollSource = "Ayna Kirigi";
                            EventBus.FireLogMessage("Ayna Kirigi: next die -1");
                        }
                    }
                }

                EventBus.FireLogMessage($"Tur hasari: {_turnState.totalDamage}/{_turnState.targetScore}");
                EventBus.FireDiceRolled(dice, result);
                OnRollComplete?.Invoke(dice, result);

                // Check if echo chain was triggered
                if (_turnState.echoChainActive)
                {
                    _turnState.echoChainActive = false;
                    PerformEchoRolls();
                }
            }, playerChoiceCb);
        }

        /// <summary>
        /// Perform echo rolls for all dice (Peygamber Devesi trigger).
        /// Echo rolls cost 0 AP and do not trigger additional echo chains.
        /// </summary>
        private void PerformEchoRolls()
        {
            EventBus.FireLogMessage("=== ECHO ZINCIRI BAŞLADI ===");

            foreach (var dice in _runState.allDice)
            {
                // Echo all dice (they get re-rolled for free)
                var echoCTX = new RollContext
                {
                    diceInstance = dice,
                    isEchoRoll = true,
                    isFreeRoll = true,
                    currentTurn = _turnState.turnNumber,
                    currentAP = _runState.currentAP,
                    equippedBuffs = new List<BuffInstance>(dice.equippedBuffs),
                    sealedBuffIds = _runState.currentBoss != null ? _runState.currentBoss.sealedBuffIds : new List<string>(),
                    pendingModifiers = new List<PendingModifier>(_turnState.pendingModifiers),
                    bossState = _runState.currentBoss,
                    previousRollsThisTurn = new List<DiceRollResult>(_turnState.rollResults),
                    rolledDiceCountBeforeThisRoll = _turnState.rollCount,
                    allDice = _runState.allDice
                };

                _resolver.ResolveAsync(echoCTX, _turnState, (echoResult) => 
                {
                    dice.lastRollFinalDamage += echoResult.finalDamage;
                    _turnState.RecordRoll(echoResult);
                    _turnState.AddDamage(echoResult.finalDamage);

                    EventBus.FireDiceRolled(dice, echoResult);
                });
            }

            EventBus.FireLogMessage($"=== ECHO ZINCIRI BITTI. Toplam tur hasarı: {_turnState.totalDamage} ===");
        }

        /// <summary>
        /// Buy a new die. Validates gold and max dice count.
        /// Returns error message or null if successful.
        /// </summary>
        public string BuyDice(DiceData diceData)
        {
            if (_runState.allDice.Count >= GameConstants.MaxDiceCount)
                return $"Maksimum zar sayısına ulaşıldı ({GameConstants.MaxDiceCount}).";

            if (_runState.gold < diceData.purchaseCost)
                return $"Yetersiz altın. {diceData.displayName} için {diceData.purchaseCost} Altın gerekli, mevcut: {_runState.gold}";

            _runState.AddGold(-diceData.purchaseCost);
            var newDice = new DiceInstance(diceData);
            _runState.allDice.Add(newDice);

            Debug.Log($"[DICE DEBUG] Bought die: {diceData.displayName}");
            Debug.Log($"[DICE DEBUG] Total owned dice after purchase: {_runState.allDice.Count}");

            EventBus.FireLogMessage($"{diceData.displayName} satın alındı! (-{diceData.purchaseCost} Altın)");
            EventBus.FireDiceBought(newDice);
            EventBus.FireDiceListChanged();
            return null;
        }

        /// <summary>
        /// Equip a buff from inventory onto a die.
        /// Returns error message or null if successful.
        /// </summary>
        public string EquipBuff(BuffInstance buff, DiceInstance dice)
        {
            string error = dice.CanEquipBuff(buff);
            if (error != null)
            {
                EventBus.FireLogMessage(error);
                return error;
            }

            // Remove from inventory
            _runState.inventory.Remove(buff);

            // Equip
            dice.EquipBuff(buff);

            EventBus.FireLogMessage($"{buff.buffData.displayName} → {dice.diceData.displayName} zarına takıldı. Kapasite: {dice.currentUsedCapacity}/{dice.diceData.capacity}");
            EventBus.FireBuffEquipped(buff, dice);
            return null;
        }

        /// <summary>
        /// Remove a buff from a die and return it to inventory.
        /// </summary>
        public string RemoveBuff(BuffInstance buff, DiceInstance dice)
        {
            if (!dice.RemoveBuff(buff))
            {
                return "Buff bu zardan çıkarılamadı.";
            }

            _runState.inventory.Add(buff);

            EventBus.FireLogMessage($"{buff.buffData.displayName} ← {dice.diceData.displayName} zarından çıkarıldı. Kapasite: {dice.currentUsedCapacity}/{dice.diceData.capacity}");
            EventBus.FireBuffRemoved(buff, dice);
            return null;
        }
    }
}
