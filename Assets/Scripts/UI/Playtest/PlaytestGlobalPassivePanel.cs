using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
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

            PlaytestUIHelpers.CreateScreenHeader(parent, "◈  KÜRESEL PASİF")
                .SetAnchorsOnParent(new Vector2(0f, 1f), new Vector2(1f, 1f),
                    new Vector2(0f, -36f), new Vector2(0f, 0f));

            _content = PlaytestUIHelpers.CreateScrollArea("GPScroll", parent,
                new Vector2(0f, 0f), new Vector2(1f, 1f),
                new Vector2(0f, 0f), new Vector2(0f, -38f));
        }

        internal void Refresh()
        {
            if (_content == null) return;
            PlaytestUIHelpers.ClearChildren(_content);

            var gpm = _gm?.globalPassiveManager;
            var run = _gm?.CurrentRun;
            if (gpm == null || run == null)
            { PlaytestUIHelpers.AddEmptyRow(_content, "Yükleniyor..."); return; }

            bool isMarket   = _gm?.turnManager?.CurrentPhase == GamePhase.MarketPhase;
            int  ownedCount = run.ownedGlobalPassives.Count;
            int  maxSlots   = run.globalPassiveSlots;

            // ── Market Offers Section ──────────────────────────────────────
            var (_, offersBody) = PlaytestUIHelpers.CreateCard(_content,
                PlaytestUIStyles.BgCard, PlaytestUIStyles.BorderNormal);

            var offersHdr = new GameObject("OffersHdr");
            offersHdr.transform.SetParent(offersBody, false);
            var offersHdrT = offersHdr.AddComponent<TextMeshProUGUI>();
            offersHdrT.text      = "TEKLİFLER";
            offersHdrT.fontSize  = PlaytestUIStyles.FontSmall;
            offersHdrT.color     = PlaytestUIStyles.TextSecondary;
            offersHdrT.fontStyle = FontStyles.Bold;
            offersHdrT.raycastTarget = false;
            var offersHdrLE = offersHdr.AddComponent<LayoutElement>();
            offersHdrLE.preferredHeight = 16f;
            offersHdrLE.minHeight       = 16f;

            PlaytestUIHelpers.CreateDivider(offersBody);

            var offers = run.globalPassiveMarketOffers;
            if (offers == null || offers.Count == 0)
            {
                string emptyMsg = run.currentTurn <= 1
                    ? "Tur 2'de açılır."
                    : "Pazar: teklif yok.";
                var emptyGo = new GameObject("Empty");
                emptyGo.transform.SetParent(offersBody, false);
                var emptyT = emptyGo.AddComponent<TextMeshProUGUI>();
                emptyT.text      = emptyMsg;
                emptyT.fontSize  = PlaytestUIStyles.FontMicro;
                emptyT.color     = PlaytestUIStyles.TextDisabled;
                emptyT.raycastTarget = false;
                var emptyLE = emptyGo.AddComponent<LayoutElement>();
                emptyLE.preferredHeight = 22f;
                emptyLE.minHeight       = 22f;
            }
            else
            {
                foreach (var offer in offers)
                {
                    bool alreadyOwned = run.ownedGlobalPassives.Exists(gp => gp.data.id == offer.id);
                    bool slotsFull    = ownedCount >= maxSlots;
                    bool canAfford    = run.gold >= offer.price;

                    var offerRow = new GameObject("OfferRow");
                    offerRow.transform.SetParent(offersBody, false);
                    var offerHLG = offerRow.AddComponent<HorizontalLayoutGroup>();
                    offerHLG.spacing = 5f;
                    offerHLG.childControlWidth    = false;
                    offerHLG.childControlHeight   = true;
                    offerHLG.childForceExpandWidth  = false;
                    offerHLG.childForceExpandHeight = true;
                    var offerLE = offerRow.AddComponent<LayoutElement>();
                    offerLE.preferredHeight = 26f;
                    offerLE.minHeight       = 26f;

                    // Rarity badge
                    PlaytestUIHelpers.CreateBadge(offerRow.transform,
                        PlaytestUIStyles.RarityLabel(offer.rarity),
                        PlaytestUIStyles.RarityBadgeBg(offer.rarity),
                        PlaytestUIStyles.RarityColor(offer.rarity), 10f);

                    // Name
                    var nameGo = new GameObject("Name");
                    nameGo.transform.SetParent(offerRow.transform, false);
                    var nameT = nameGo.AddComponent<TextMeshProUGUI>();
                    nameT.text      = offer.displayName;
                    nameT.fontSize  = PlaytestUIStyles.FontSmall;
                    nameT.color     = PlaytestUIStyles.RarityColor(offer.rarity);
                    nameT.fontStyle = FontStyles.Bold;
                    nameT.raycastTarget = false;
                    nameGo.AddComponent<LayoutElement>().flexibleWidth = 1f;

                    // Inspect
                    var capturedOffer = offer;
                    AddRowBtn(offerRow.transform, "[?]", 28f,
                        () => _onInspectOffer?.Invoke(capturedOffer),
                        new Color(0.15f, 0.15f, 0.30f, 1f));

                    // Price badge + buy
                    PlaytestUIHelpers.CreateBadge(offerRow.transform,
                        $"◆ {offer.price}g",
                        canAfford ? PlaytestUIStyles.BtnGold : new Color(0.25f, 0.08f, 0.08f, 1f),
                        canAfford ? PlaytestUIStyles.ColGold  : PlaytestUIStyles.ColBoss,
                        11f);

                    var buyBtn = AddRowBtn(offerRow.transform, "AL", 40f,
                        () => {
                            if (_gm.turnManager.CurrentPhase != GamePhase.MarketPhase)
                            { EventBus.FireLogMessage("Küresel Pasif: yalnızca Market Fazında satın alınabilir."); return; }
                            var err = _gm.globalPassiveManager.BuyGlobalPassive(capturedOffer);
                            if (err != null) EventBus.FireLogMessage(err);
                            _onRefresh?.Invoke();
                        },
                        alreadyOwned || slotsFull || !canAfford
                            ? new Color(0.12f, 0.12f, 0.12f, 1f) : PlaytestUIStyles.BtnSuccess);
                    buyBtn.interactable = isMarket && !alreadyOwned && !slotsFull && canAfford;
                }
            }

            PlaytestUIHelpers.AddSpacer(_content, 6f);

            // ── Owned slots section ────────────────────────────────────────
            var (_, slotsBody) = PlaytestUIHelpers.CreateCard(_content,
                PlaytestUIStyles.BgCard, PlaytestUIStyles.BorderNormal);

            var slotsHdr = new GameObject("SlotsHdr");
            slotsHdr.transform.SetParent(slotsBody, false);
            var slotsHdrT = slotsHdr.AddComponent<TextMeshProUGUI>();
            slotsHdrT.text      = $"SAHİP OLUNAN  —  {ownedCount} / {maxSlots}";
            slotsHdrT.fontSize  = PlaytestUIStyles.FontSmall;
            slotsHdrT.color     = PlaytestUIStyles.TextSecondary;
            slotsHdrT.fontStyle = FontStyles.Bold;
            slotsHdrT.raycastTarget = false;
            var slotsHdrLE = slotsHdr.AddComponent<LayoutElement>();
            slotsHdrLE.preferredHeight = 16f;
            slotsHdrLE.minHeight       = 16f;

            PlaytestUIHelpers.CreateDivider(slotsBody);

            for (int i = 0; i < maxSlots; i++)
            {
                var slotRow = new GameObject($"Slot{i}");
                slotRow.transform.SetParent(slotsBody, false);
                var slotHLG = slotRow.AddComponent<HorizontalLayoutGroup>();
                slotHLG.spacing = 5f;
                slotHLG.childControlWidth    = false;
                slotHLG.childControlHeight   = true;
                slotHLG.childForceExpandWidth  = false;
                slotHLG.childForceExpandHeight = true;
                var slotLE = slotRow.AddComponent<LayoutElement>();
                slotLE.preferredHeight = 24f;
                slotLE.minHeight       = 24f;

                if (i < run.ownedGlobalPassives.Count)
                {
                    var gp     = run.ownedGlobalPassives[i];
                    int capIdx = i;

                    // Slot index badge
                    PlaytestUIHelpers.CreateBadge(slotRow.transform, $"{i+1}",
                        PlaytestUIStyles.BorderAccent, PlaytestUIStyles.ColAP, 11f);
                    PlaytestUIHelpers.CreateBadge(slotRow.transform,
                        PlaytestUIStyles.RarityLabel(gp.data.rarity),
                        PlaytestUIStyles.RarityBadgeBg(gp.data.rarity),
                        PlaytestUIStyles.RarityColor(gp.data.rarity), 10f);

                    var nameGo = new GameObject("Name");
                    nameGo.transform.SetParent(slotRow.transform, false);
                    var nameT = nameGo.AddComponent<TextMeshProUGUI>();
                    nameT.text      = gp.data.displayName;
                    nameT.fontSize  = PlaytestUIStyles.FontSmall;
                    nameT.color     = PlaytestUIStyles.RarityColor(gp.data.rarity);
                    nameT.raycastTarget = false;
                    nameGo.AddComponent<LayoutElement>().flexibleWidth = 1f;

                    var capturedGP = gp;
                    AddRowBtn(slotRow.transform, "[?]", 28f,
                        () => _onInspectOwned?.Invoke(capturedGP),
                        new Color(0.15f, 0.15f, 0.30f, 1f));

                    var sellBtn = AddRowBtn(slotRow.transform, $"SAT {gp.SellValue}g", 60f,
                        () => {
                            if (_gm.turnManager.CurrentPhase != GamePhase.MarketPhase)
                            { EventBus.FireLogMessage("Küresel Pasif: yalnızca Market Fazında satılabilir."); return; }
                            var err = _gm.globalPassiveManager.SellGlobalPassive(capIdx);
                            if (err != null) EventBus.FireLogMessage(err);
                            _onRefresh?.Invoke();
                        },
                        PlaytestUIStyles.BtnDanger);
                    sellBtn.interactable = isMarket;
                }
                else
                {
                    PlaytestUIHelpers.CreateBadge(slotRow.transform, $"{i+1}",
                        PlaytestUIStyles.BtnMuted, PlaytestUIStyles.TextDisabled, 11f);
                    var emptyGo = new GameObject("Empty");
                    emptyGo.transform.SetParent(slotRow.transform, false);
                    var emptyT = emptyGo.AddComponent<TextMeshProUGUI>();
                    emptyT.text      = "— boş slot —";
                    emptyT.fontSize  = PlaytestUIStyles.FontMicro;
                    emptyT.color     = PlaytestUIStyles.TextDisabled;
                    emptyT.raycastTarget = false;
                    emptyGo.AddComponent<LayoutElement>().flexibleWidth = 1f;
                }
            }
        }

        private static UnityEngine.UI.Button AddRowBtn(Transform parent, string label,
            float width, Action onClick, Color bg)
        {
            var go = new GameObject("Btn");
            go.transform.SetParent(parent, false);
            go.AddComponent<UnityEngine.UI.Image>().color = bg;
            var btn = go.AddComponent<UnityEngine.UI.Button>();
            btn.onClick.AddListener(() => onClick?.Invoke());
            var le = go.AddComponent<LayoutElement>();
            le.preferredWidth = width;
            le.minWidth       = width;
            le.flexibleWidth  = 0f;
            PlaytestUIHelpers.AttachBtnLabel(go.transform, label, PlaytestUIStyles.FontMicro);
            return btn;
        }
    }
}
