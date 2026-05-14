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
    /// Supports both die-level passive equip and face-level equip.
    /// Validates AP costs and delegates to DamageResolver for roll calculation.
    /// </summary>
    public class DiceManager : MonoBehaviour
    {
        private RunState _runState;
        private TurnState _turnState;
        private DamageResolver _resolver;
        private GlobalPassiveManager _globalPassiveManager;

        public event Action<DiceInstance, DiceRollResult> OnRollComplete;

        private bool _waitingForPlayerChoice;
        private Action<bool> _pendingChoiceCallback;

        public void Initialize(RunState runState, DamageResolver resolver,
            GlobalPassiveManager globalPassiveManager = null)
        {
            _runState = runState;
            _resolver = resolver;
            _globalPassiveManager = globalPassiveManager;
        }

        public void SetTurnState(TurnState turnState)
        {
            _turnState = turnState;
        }

        // ── Roll ─────────────────────────────────────────────────────────────

        public string CanRollDice(DiceInstance dice, bool isEcho = false)
        {
            if (dice == null) return "Zar bulunamadi.";
            if (dice.diceData == null) return "Zar verisi bulunamadi.";
            if (dice.isLockedThisTurn) return $"{dice.diceData.displayName} bu tur kilitli.";

            if (!isEcho)
            {
                if (_runState == null)
                {
                    Debug.LogWarning("[DICE DEBUG] CanRollDice called but _runState is null.");
                    return "Sistem hazir degil.";
                }

                int apCost = dice.diceData.apCost;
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

            return null;
        }

        public void RollDice(DiceInstance dice, bool isEcho = false)
        {
            string error = CanRollDice(dice, isEcho);
            if (error != null)
            {
                EventBus.FireLogMessage(error);
                return;
            }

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

            // Apply any pending next-roll modifier from Ayna Kirigi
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

            var ctx = new RollContext
            {
                diceInstance                 = dice,
                isEchoRoll                   = isEcho,
                isFreeRoll                   = isEcho,
                currentTurn                  = _turnState.turnNumber,
                currentAP                    = _runState.currentAP,
                playerHealth                 = _runState.health,
                effectiveMax                 = dice.diceData.maxValue,
                equippedBuffs                = new List<BuffInstance>(dice.equippedBuffs),
                sealedBuffIds                = _runState.currentBoss != null ? _runState.currentBoss.sealedBuffIds : new List<string>(),
                pendingModifiers             = new List<PendingModifier>(_turnState.pendingModifiers),
                bossState                    = _runState.currentBoss,
                previousRollsThisTurn        = new List<DiceRollResult>(_turnState.rollResults),
                rolledDiceCountBeforeThisRoll = _turnState.rollCount,
                allDice                      = _runState.allDice
            };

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
                    var request = new PlayerChoiceRequest
                    {
                        diceId       = dice.uniqueId,
                        diceName     = dice.diceData.displayName,
                        rollValue    = rollVal,
                        effectiveMax = maxVal,
                        buffName     = "Falcinin Kuresi",
                        callback     = respond
                    };
                    EventBus.FirePlayerChoiceRequested(request);
                };
            }

            _resolver.ResolveAsync(ctx, _turnState, (result) =>
            {
                dice.hasBeenRolledThisTurn   = true;
                dice.rollOrderThisTurn       = _turnState.rollCount;
                dice.lastRollFinalDamage     = result.finalDamage;
                dice.lastRollFinalBaseValue  = result.finalBaseValue;

                _turnState.RecordRoll(result);
                _turnState.AddDamage(result.finalDamage);

                // Global passive on-after-roll hook
                if (_globalPassiveManager != null)
                {
                    int gpBonus = _globalPassiveManager.ApplyOnAfterRoll(
                        result.chosenRawRoll, isEcho, _turnState, _runState);
                    if (gpBonus != 0)
                        _turnState.AddDamage(gpBonus);
                }

                // Bozuk Para: AP refund once per turn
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

                // Kibrit Kutusu: mark used only if the buff actually fired this roll.
                // Face-aware: fires only when attached face was rolled.
                if (!_turnState.kibritKutusuUsedThisTurn)
                {
                    foreach (var b in dice.equippedBuffs)
                    {
                        if (b.buffData.effectClassId == "KibritKutusu" && !b.isSealedThisTurn && !b.isSpent)
                        {
                            bool fired = b.attachedFaceValue == -1
                                || b.attachedFaceValue == result.chosenRawRoll;
                            if (fired)
                            {
                                _turnState.kibritKutusuUsedThisTurn = true;
                                break;
                            }
                        }
                    }
                }

                // Ayna Kirigi: generate pending modifier for next die.
                // Face-aware: fires only when attached face was rolled.
                // Parity is determined by attached face value (face-aware) or rolled value (die-level).
                foreach (var b in dice.equippedBuffs)
                {
                    if (b.buffData.effectClassId == "AynaKirigi" && !b.isSealedThisTurn && !b.isSpent)
                    {
                        bool faceAttached = b.attachedFaceValue != -1;
                        bool faceMatch    = !faceAttached || b.attachedFaceValue == result.chosenRawRoll;
                        if (!faceMatch) continue;

                        int parityRef = faceAttached ? b.attachedFaceValue : result.chosenRawRoll;
                        if (parityRef % 2 == 0)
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

                if (_turnState.echoChainActive)
                {
                    _turnState.echoChainActive = false;
                    PerformEchoRolls();
                }
            }, playerChoiceCb);
        }

        private void PerformEchoRolls()
        {
            EventBus.FireLogMessage("=== ECHO ZINCIRI BASLADI ===");

            foreach (var dice in _runState.allDice)
            {
                var echoCTX = new RollContext
                {
                    diceInstance                 = dice,
                    isEchoRoll                   = true,
                    isFreeRoll                   = true,
                    currentTurn                  = _turnState.turnNumber,
                    currentAP                    = _runState.currentAP,
                    equippedBuffs                = new List<BuffInstance>(dice.equippedBuffs),
                    sealedBuffIds                = _runState.currentBoss != null ? _runState.currentBoss.sealedBuffIds : new List<string>(),
                    pendingModifiers             = new List<PendingModifier>(_turnState.pendingModifiers),
                    bossState                    = _runState.currentBoss,
                    previousRollsThisTurn        = new List<DiceRollResult>(_turnState.rollResults),
                    rolledDiceCountBeforeThisRoll = _turnState.rollCount,
                    allDice                      = _runState.allDice
                };

                _resolver.ResolveAsync(echoCTX, _turnState, (echoResult) =>
                {
                    dice.lastRollFinalDamage += echoResult.finalDamage;
                    _turnState.RecordRoll(echoResult);
                    _turnState.AddDamage(echoResult.finalDamage);
                    EventBus.FireDiceRolled(dice, echoResult);
                });
            }

            EventBus.FireLogMessage($"=== ECHO ZINCIRI BITTI. Toplam tur hasari: {_turnState.totalDamage} ===");
        }

        // ── Buy / Sell ────────────────────────────────────────────────────────

        public string BuyDice(DiceData diceData)
        {
            if (_runState.allDice.Count >= GameConstants.MaxDiceCount)
                return $"Maksimum zar sayisina ulasildi ({GameConstants.MaxDiceCount}).";

            if (_runState.gold < diceData.purchaseCost)
                return $"Yetersiz altin. {diceData.displayName} icin {diceData.purchaseCost} Altin gerekli, mevcut: {_runState.gold}";

            _runState.AddGold(-diceData.purchaseCost);
            var newDice = new DiceInstance(diceData);
            _runState.allDice.Add(newDice);

            Debug.Log($"[DICE DEBUG] Bought die: {diceData.displayName}");
            Debug.Log($"[DICE DEBUG] Total owned dice after purchase: {_runState.allDice.Count}");

            EventBus.FireLogMessage($"{diceData.displayName} satin alindi! (-{diceData.purchaseCost} Altin)");
            EventBus.FireDiceBought(newDice);
            EventBus.FireDiceListChanged();
            return null;
        }

        // ── Die-level buff equip (passive buffs) ─────────────────────────────

        /// <summary>
        /// Equips a passive buff onto a die at the die level.
        /// Face-aware buffs are blocked here with an explanation.
        /// </summary>
        public string EquipBuff(BuffInstance buff, DiceInstance dice)
        {
            if (buff != null && buff.buffData.isFaceAware)
            {
                string msg = $"{buff.buffData.displayName} must be attached to a face, not a die.";
                EventBus.FireLogMessage(msg);
                return msg;
            }

            string error = dice.CanEquipBuff(buff);
            if (error != null)
            {
                EventBus.FireLogMessage(error);
                return error;
            }

            _runState.inventory.Remove(buff);
            dice.EquipBuff(buff);

            EventBus.FireLogMessage($"{buff.buffData.displayName} -> {dice.diceData.displayName} zarına takıldı. Kapasite: {dice.currentUsedCapacity}/{dice.diceData.capacity}");
            EventBus.FireBuffEquipped(buff, dice);
            return null;
        }

        /// <summary>
        /// Removes a die-level buff and returns it to inventory.
        /// </summary>
        public string RemoveBuff(BuffInstance buff, DiceInstance dice)
        {
            if (!dice.RemoveBuff(buff))
                return "Buff bu zardan cikarilmadi.";

            _runState.inventory.Add(buff);

            EventBus.FireLogMessage($"{buff.buffData.displayName} <- {dice.diceData.displayName} zarından çıkarıldı. Kapasite: {dice.currentUsedCapacity}/{dice.diceData.capacity}");
            EventBus.FireBuffRemoved(buff, dice);
            return null;
        }

        // ── Face-level buff equip ─────────────────────────────────────────────

        /// <summary>
        /// Validates all 8 conditions for attaching a buff to a specific face.
        /// Returns null if valid, or an error string explaining the failure.
        /// </summary>
        public string CanEquipBuffToFace(BuffInstance buff, DiceInstance dice, DieFaceSlot face)
        {
            if (buff == null)  return "No buff selected.";
            if (dice == null)  return "No die selected.";
            if (face == null)  return "No face selected.";

            if (!buff.buffData.isFaceAware)
                return $"{buff.buffData.displayName} is passive and attaches to die, not face.";

            // Die-level checks (capacity, die type, already-equipped)
            string baseError = dice.CanEquipBuff(buff);
            if (baseError != null) return baseError;

            if (face.isLocked)
                return $"Face {face.faceValue} is locked: {face.lockedReason ?? "locked face"}.";

            if (face.attachedBuff != null)
                return $"Face {face.faceValue} is already occupied by {face.attachedBuff.buffData.displayName}.";

            string tagError = CheckFaceTagRequirement(buff.buffData, face);
            if (tagError != null) return tagError;

            return null;
        }

        /// <summary>
        /// Attaches a face-aware buff from inventory onto a specific die face.
        /// Returns null on success, error string on failure.
        /// </summary>
        public string EquipBuffToFace(BuffInstance buff, DiceInstance dice, DieFaceSlot face)
        {
            string error = CanEquipBuffToFace(buff, dice, face);
            if (error != null)
            {
                EventBus.FireLogMessage($"Cannot equip to face: {error}");
                return error;
            }

            // Remove from inventory
            _runState.inventory.Remove(buff);

            // Set face slot
            face.attachedBuff    = buff;
            buff.attachedFaceValue = face.faceValue;

            // Register with die (handles capacity + equippedBuffs list)
            dice.EquipBuff(buff);

            EventBus.FireLogMessage($"{buff.buffData.displayName} -> {dice.diceData.displayName} face [{face.faceValue}] ({face.TagsToDisplayString()}). Cap: {dice.currentUsedCapacity}/{dice.diceData.capacity}");
            EventBus.FireBuffEquipped(buff, dice);
            return null;
        }

        /// <summary>
        /// Removes the buff attached to a specific face and returns it to inventory.
        /// Returns null on success, error string on failure.
        /// </summary>
        public string RemoveBuffFromFace(DiceInstance dice, DieFaceSlot face)
        {
            if (dice == null) return "No die selected.";
            if (face == null) return "No face selected.";
            if (face.attachedBuff == null) return $"Face {face.faceValue} has no buff to remove.";

            var buff = face.attachedBuff;

            // Clear face slot
            face.attachedBuff    = null;
            buff.attachedFaceValue = -1;

            // Unregister from die
            dice.RemoveBuff(buff);

            // Return to inventory
            _runState.inventory.Add(buff);

            EventBus.FireLogMessage($"{buff.buffData.displayName} <- {dice.diceData.displayName} face [{face.faceValue}] removed. Cap: {dice.currentUsedCapacity}/{dice.diceData.capacity}");
            EventBus.FireBuffRemoved(buff, dice);
            return null;
        }

        // ── Helpers ───────────────────────────────────────────────────────────

        private string CheckFaceTagRequirement(BuffData buffData, DieFaceSlot face)
        {
            switch (buffData.faceAttachRule)
            {
                case FaceAttachRule.OddFaceOnly:
                    if (!face.HasTag(FaceTag.Odd))
                        return $"Cannot equip: {buffData.displayName} requires an Odd face.";
                    break;
                case FaceAttachRule.EvenFaceOnly:
                    if (!face.HasTag(FaceTag.Even))
                        return $"Cannot equip: {buffData.displayName} requires an Even face.";
                    break;
                case FaceAttachRule.MaxFaceOnly:
                    if (!face.HasTag(FaceTag.Max))
                        return $"Cannot equip: {buffData.displayName} requires the Max face.";
                    break;
                case FaceAttachRule.LowFaceOnly:
                    if (!face.HasTag(FaceTag.Low))
                        return $"Cannot equip: {buffData.displayName} requires a Low face.";
                    break;
                case FaceAttachRule.HighFaceOnly:
                    if (!face.HasTag(FaceTag.High))
                        return $"Cannot equip: {buffData.displayName} requires a High face.";
                    break;
                case FaceAttachRule.AnyFace:
                default:
                    break;
            }
            return null;
        }
    }
}
