using System;
using UnityEngine;
using MistikKiraathane.Core;
using MistikKiraathane.Buffs;

namespace MistikKiraathane.UI
{
    internal class PlaytestGlobalPassivePanel
    {
        private Transform _content;
        private GameManager _gm;
        private Action _onRefresh;
        private Action<GlobalPassiveData>     _onInspectOffer;
        private Action<GlobalPassiveInstance> _onInspectOwned;

        internal void Build(Transform parent, GameManager gm, Action onRefresh,
            Action<GlobalPassiveData> onInspectOffer, Action<GlobalPassiveInstance> onInspectOwned)
        {
            _gm             = gm;
            _onRefresh      = onRefresh;
            _onInspectOffer = onInspectOffer;
            _onInspectOwned = onInspectOwned;

            PlaytestUIHelpers.CreateText("GPTitle", parent,
                "■ KÜRESEL PASİF", PlaytestUIStyles.FontTitle, new Color(0.75f, 0.55f, 1f))
                .SetAnchorsOnParent(new Vector2(0f, 1f), new Vector2(1f, 1f),
                    new Vector2(4f, -30f), new Vector2(-4f, 0f));

            _content = PlaytestUIHelpers.CreateScrollArea("GPScroll", parent,
                new Vector2(0f, 0f), new Vector2(1f, 1f),
                new Vector2(0f, 0f), new Vector2(0f, -34f));
        }

        internal void Refresh()
        {
            if (_content == null) return;
            PlaytestUIHelpers.ClearChildren(_content);

            var gpm = _gm?.globalPassiveManager;
            var run = _gm?.CurrentRun;
            if (gpm == null || run == null)
            { PlaytestUIHelpers.AddEmptyRow(_content, "Yükleniyor..."); return; }

            bool isMarket  = _gm?.turnManager?.CurrentPhase == GamePhase.MarketPhase;
            int  ownedCount = run.ownedGlobalPassives.Count;
            int  maxSlots   = run.globalPassiveSlots;

            // Market offers
            var offers = run.globalPassiveMarketOffers;
            if (offers == null || offers.Count == 0)
            {
                string emptyMsg = run.currentTurn <= 1
                    ? "Turn 2'de açılır."
                    : "Pazar: teklif yok.";
                PlaytestUIHelpers.AddEmptyRow(_content, emptyMsg);
            }
            else
            {
                foreach (var offer in offers)
                {
                    bool alreadyOwned = run.ownedGlobalPassives.Exists(gp => gp.data.id == offer.id);
                    bool slotsFull    = ownedCount >= maxSlots;
                    bool canAfford    = run.gold >= offer.price;

                    var row = PlaytestUIHelpers.MakeHRow(_content,
                        new Color(0.10f, 0.10f, 0.18f), 44f);

                    string lbl = $"[{offer.rarity}] {offer.displayName}\n{offer.price}g";
                    PlaytestUIHelpers.AddLblCell(row.transform, lbl,
                        PlaytestUIStyles.FontMicro, PlaytestUIStyles.RarityColor(offer.rarity), -1f);

                    var capturedOffer = offer;
                    PlaytestUIHelpers.AddBtnCell(row.transform, "[?]", 32f,
                        () => _onInspectOffer?.Invoke(capturedOffer),
                        new Color(0.2f, 0.2f, 0.4f));

                    var buyBtn = PlaytestUIHelpers.AddBtnCell(row.transform,
                        $"[AL\n{offer.price}g]", 80f,
                        () => {
                            if (_gm.turnManager.CurrentPhase != GamePhase.MarketPhase)
                            { EventBus.FireLogMessage("Küresel Pasif: yalnızca Market Fazında satın alınabilir."); return; }
                            var err = _gm.globalPassiveManager.BuyGlobalPassive(capturedOffer);
                            if (err != null) EventBus.FireLogMessage(err);
                            _onRefresh?.Invoke();
                        },
                        PlaytestUIStyles.BtnBuyBuff);
                    buyBtn.interactable = isMarket && !alreadyOwned && !slotsFull && canAfford;
                }
            }

            // Owned section header
            var divRow = PlaytestUIHelpers.MakeHRow(_content, new Color(0f, 0f, 0f, 0f), 20f);
            PlaytestUIHelpers.AddLblCell(divRow.transform,
                $"SAHİP OLUNAN — {ownedCount}/{maxSlots}",
                PlaytestUIStyles.FontSmall, Color.gray, -1f);

            // Owned slots
            for (int i = 0; i < maxSlots; i++)
            {
                if (i < run.ownedGlobalPassives.Count)
                {
                    var gp  = run.ownedGlobalPassives[i];
                    var row = PlaytestUIHelpers.MakeHRow(_content,
                        new Color(0.12f, 0.10f, 0.20f), 34f);

                    string lbl = $"[{gp.data.rarity}] {gp.data.displayName}";
                    PlaytestUIHelpers.AddLblCell(row.transform, lbl,
                        PlaytestUIStyles.FontSmall, PlaytestUIStyles.RarityColor(gp.data.rarity), -1f);

                    var capturedGP = gp;
                    PlaytestUIHelpers.AddBtnCell(row.transform, "[?]", 32f,
                        () => _onInspectOwned?.Invoke(capturedGP),
                        new Color(0.2f, 0.2f, 0.4f));

                    int capturedIdx = i;
                    var sellBtn = PlaytestUIHelpers.AddBtnCell(row.transform,
                        $"[SAT\n{gp.SellValue}g]", 70f,
                        () => {
                            if (_gm.turnManager.CurrentPhase != GamePhase.MarketPhase)
                            { EventBus.FireLogMessage("Küresel Pasif: yalnızca Market Fazında satılabilir."); return; }
                            var err = _gm.globalPassiveManager.SellGlobalPassive(capturedIdx);
                            if (err != null) EventBus.FireLogMessage(err);
                            _onRefresh?.Invoke();
                        },
                        PlaytestUIStyles.BtnEndTurn);
                    sellBtn.interactable = isMarket;
                }
                else
                {
                    var row = PlaytestUIHelpers.MakeHRow(_content,
                        new Color(0.08f, 0.08f, 0.12f), 34f);
                    PlaytestUIHelpers.AddLblCell(row.transform, $"[Slot {i + 1}] BOŞ",
                        PlaytestUIStyles.FontSmall, Color.gray, -1f);
                }
            }
        }
    }
}
