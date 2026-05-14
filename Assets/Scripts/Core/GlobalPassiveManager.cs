using System;
using System.Collections.Generic;
using UnityEngine;
using MistikKiraathane.Buffs;

namespace MistikKiraathane.Core
{
    /// <summary>
    /// Manages Global Passives: market generation, buy/sell, and hook dispatch.
    /// All 8 v0.4.1 passive effects are implemented here as a switch on effectClassId.
    /// </summary>
    public class GlobalPassiveManager : MonoBehaviour
    {
        private RunState _runState;
        private List<GlobalPassiveData> _allGPData;
        private int _nonEchoRollsThisTurn;

        public void Initialize(RunState runState, List<GlobalPassiveData> allGPData)
        {
            _runState             = runState;
            _allGPData            = allGPData;
            _nonEchoRollsThisTurn = 0;
        }

        // ── Market ─────────────────────────────────────────────────────────────

        /// <summary>
        /// Generate 2 GP market offers for the current turn.
        /// Already-owned GPs and duplicates are excluded.
        /// </summary>
        public void GenerateMarketOffers(int marketLevel)
        {
            _runState.globalPassiveMarketOffers.Clear();

            var excluded = new HashSet<string>();
            foreach (var owned in _runState.ownedGlobalPassives)
                excluded.Add(owned.data.id);

            for (int i = 0; i < 2; i++)
            {
                var offer = RollOffer(marketLevel, excluded);
                if (offer != null)
                {
                    _runState.globalPassiveMarketOffers.Add(offer);
                    excluded.Add(offer.id);
                }
            }
        }

        /// <summary>
        /// Purchase a Global Passive. Returns null on success or error message.
        /// </summary>
        public string BuyGlobalPassive(GlobalPassiveData data)
        {
            if (_runState.ownedGlobalPassives.Count >= _runState.globalPassiveSlots)
                return $"Küresel Pasif slotları dolu ({_runState.globalPassiveSlots}/{_runState.globalPassiveSlots}).";
            if (_runState.gold < data.price)
                return $"Yetersiz altın. {data.displayName} için {data.price} altın gerekli, mevcut: {_runState.gold}";
            if (_runState.ownedGlobalPassives.Exists(gp => gp.data.id == data.id))
                return $"{data.displayName} zaten sahipsiniz.";

            _runState.AddGold(-data.price);
            _runState.ownedGlobalPassives.Add(new GlobalPassiveInstance(data, data.price));
            EventBus.FireLogMessage($"{data.displayName} satın alındı! (-{data.price} Altın) [Küresel Pasif]");
            EventBus.FireMarketRefreshed();
            return null;
        }

        /// <summary>
        /// Sell a Global Passive at 50% of purchase price. Returns null on success or error.
        /// </summary>
        public string SellGlobalPassive(int index)
        {
            if (index < 0 || index >= _runState.ownedGlobalPassives.Count)
                return "Geçersiz Küresel Pasif slotu.";

            var gp        = _runState.ownedGlobalPassives[index];
            int sellValue = gp.SellValue;
            _runState.ownedGlobalPassives.RemoveAt(index);
            _runState.AddGold(sellValue);
            EventBus.FireLogMessage($"{gp.data.displayName} satıldı. (+{sellValue} Altın) [Küresel Pasif]");
            EventBus.FireMarketRefreshed();
            return null;
        }

        /// <summary>
        /// True if the player owns Reroll Coupon — checked by MarketManager.
        /// </summary>
        public bool HasRerollCoupon()
        {
            return _runState.ownedGlobalPassives.Exists(gp => gp.data.effectClassId == "RerollCoupon");
        }

        // ── Hooks ──────────────────────────────────────────────────────────────

        /// <summary>
        /// Called at turn start. Resets roll counter. Applies OnTurnStart effects (InventoryInvestor).
        /// </summary>
        public void ApplyOnTurnStart(TurnState turnState, RunState runState)
        {
            _nonEchoRollsThisTurn = 0;

            foreach (var gp in runState.ownedGlobalPassives)
            {
                if (gp.data.effectClassId != "InventoryInvestor") continue;

                int unequipped = runState.inventory.Count;
                int gpGold     = Math.Min(unequipped / 2, 5);
                if (gpGold > 0)
                {
                    runState.AddGold(gpGold);
                    EventBus.FireLogMessage($"Envanter Yatırımcısı: +{gpGold} altın ({unequipped} envanter buff'ı)");
                }
            }
        }

        /// <summary>
        /// Called after each non-echo roll. Returns bonus damage to add to turn total.
        /// </summary>
        public int ApplyOnAfterRoll(int rawRoll, bool isEcho, TurnState turnState, RunState runState)
        {
            if (isEcho) return 0;
            _nonEchoRollsThisTurn++;

            int totalBonus = 0;

            foreach (var gp in runState.ownedGlobalPassives)
            {
                switch (gp.data.effectClassId)
                {
                    case "ThirdRollBonus":
                        if (_nonEchoRollsThisTurn == 3 && !turnState.thirdRollBonusUsedThisTurn)
                        {
                            turnState.thirdRollBonusUsedThisTurn = true;
                            totalBonus += 5;
                            EventBus.FireLogMessage("Üçüncü Atış Bonusu: +5 hasar");
                        }
                        break;

                    case "LowFaceBoost":
                        if (rawRoll <= 2)
                        {
                            totalBonus += 3;
                            EventBus.FireLogMessage($"Düşük Yüz Güçlendirmesi: +3 hasar (atış {rawRoll})");
                        }
                        break;

                    case "OddPreference":
                        if (rawRoll % 2 != 0 && !turnState.oddPreferenceUsedThisTurn)
                        {
                            turnState.oddPreferenceUsedThisTurn = true;
                            totalBonus += 5;
                            EventBus.FireLogMessage($"Tek Tercih: +5 hasar (atış {rawRoll})");
                        }
                        break;

                    case "EvenRefund":
                        if (rawRoll % 2 == 0 && !turnState.evenRefundUsedThisTurn)
                        {
                            turnState.evenRefundUsedThisTurn = true;
                            int newAP = Math.Min(runState.currentAP + 1, runState.maxAP);
                            if (newAP > runState.currentAP)
                            {
                                runState.currentAP = newAP;
                                EventBus.FireAPChanged(runState.currentAP, runState.maxAP);
                            }
                            EventBus.FireLogMessage($"Çift İade: +1 AP iade edildi (atış {rawRoll})");
                        }
                        break;
                }
            }

            return totalBonus;
        }

        /// <summary>
        /// Called at turn end before target check. Returns bonus damage to add to turn total.
        /// </summary>
        public int ApplyOnTurnEnd(TurnState turnState, RunState runState)
        {
            int totalBonus = 0;

            foreach (var gp in runState.ownedGlobalPassives)
            {
                switch (gp.data.effectClassId)
                {
                    case "SingleDieStarter":
                        if (_nonEchoRollsThisTurn == 1)
                        {
                            totalBonus += 6;
                            EventBus.FireLogMessage("Tek Zar Başlangıcı: +6 hasar (tek atış turu)");
                        }
                        break;

                    case "FaceCollector":
                        int faceCount = turnState.faceAttachedBuffIdsTriggeredThisTurn.Count;
                        if (faceCount >= 3)
                        {
                            totalBonus += 15;
                            EventBus.FireLogMessage($"Yüz Koleksiyoncusu: +15 hasar ({faceCount} farklı yüz buff'ı ateşlendi)");
                        }
                        break;
                }
            }

            return totalBonus;
        }

        // ── Internal market roll ────────────────────────────────────────────────

        private GlobalPassiveData RollOffer(int marketLevel, HashSet<string> excludeIds)
        {
            var (common, uncommon, rare, legendary) = GetWeightsForLevel(marketLevel);
            BuffRarity rarity = RollRarity(common, uncommon, rare, legendary);

            var candidates = _allGPData.FindAll(g => g.rarity == rarity && !excludeIds.Contains(g.id));
            if (candidates.Count == 0)
                candidates = _allGPData.FindAll(g => !excludeIds.Contains(g.id));
            if (candidates.Count == 0)
                return null;

            return candidates[UnityEngine.Random.Range(0, candidates.Count)];
        }

        private (int common, int uncommon, int rare, int legendary) GetWeightsForLevel(int level)
        {
            switch (level)
            {
                case 1:  return (75, 20,  5,  0);
                case 2:  return (50, 30, 18,  2);
                case 3:  return (30, 35, 28,  7);
                case 4:  return (15, 30, 40, 15);
                default: return (75, 20,  5,  0);
            }
        }

        private BuffRarity RollRarity(int common, int uncommon, int rare, int legendary)
        {
            int total = common + uncommon + rare + legendary;
            if (total <= 0) return BuffRarity.Common;
            int roll = UnityEngine.Random.Range(0, total);
            if (roll < common) return BuffRarity.Common;
            roll -= common;
            if (roll < uncommon) return BuffRarity.Uncommon;
            roll -= uncommon;
            if (roll < rare) return BuffRarity.Rare;
            return BuffRarity.Legendary;
        }
    }
}
