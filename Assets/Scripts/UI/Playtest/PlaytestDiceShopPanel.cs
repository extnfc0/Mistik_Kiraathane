using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using MistikKiraathane.Core;

namespace MistikKiraathane.UI
{
    internal class PlaytestDiceShopPanel
    {
        private TextMeshProUGUI   _diceCountText;
        private Button[]          _shopBuyBtns;
        private TextMeshProUGUI[] _shopBuyLabels;
        private GameManager       _gm;
        private Action            _onRefresh;

        internal void Build(Transform parent, GameManager gm, Action onRefresh)
        {
            _gm        = gm;
            _onRefresh = onRefresh;

            // Full area fill with VLG
            var bg = parent.gameObject.GetComponent<Image>() ?? parent.gameObject.AddComponent<Image>();
            bg.color = PlaytestUIStyles.BgCard;

            var vlg = parent.gameObject.GetComponent<VerticalLayoutGroup>() ??
                      parent.gameObject.AddComponent<VerticalLayoutGroup>();
            vlg.padding              = new RectOffset(6, 6, 6, 6);
            vlg.spacing              = 5f;
            vlg.childControlWidth    = true;
            vlg.childControlHeight   = false;
            vlg.childForceExpandWidth  = true;
            vlg.childForceExpandHeight = false;

            // Header row
            var hdrGo = new GameObject("DiceShopHdr");
            hdrGo.transform.SetParent(parent, false);
            hdrGo.AddComponent<Image>().color = PlaytestUIStyles.BorderAccent;
            var hdrHLG = hdrGo.AddComponent<HorizontalLayoutGroup>();
            hdrHLG.padding = new RectOffset(8, 8, 4, 4);
            hdrHLG.spacing = 8f;
            hdrHLG.childControlWidth    = false;
            hdrHLG.childControlHeight   = true;
            hdrHLG.childForceExpandWidth  = false;
            hdrHLG.childForceExpandHeight = true;
            var hdrLE = hdrGo.AddComponent<LayoutElement>();
            hdrLE.preferredHeight = 28f;
            hdrLE.minHeight       = 28f;

            var titleGo = new GameObject("T");
            titleGo.transform.SetParent(hdrGo.transform, false);
            var titleT = titleGo.AddComponent<TextMeshProUGUI>();
            titleT.text      = "⬡  ZAR MARKETİ";
            titleT.fontSize  = PlaytestUIStyles.FontSmall;
            titleT.color     = Color.white;
            titleT.fontStyle = FontStyles.Bold;
            titleT.raycastTarget = false;
            titleGo.AddComponent<LayoutElement>().flexibleWidth = 1f;

            _diceCountText = new GameObject("Count").AddComponent<TextMeshProUGUI>();
            _diceCountText.transform.SetParent(hdrGo.transform, false);
            _diceCountText.text      = "? / 5";
            _diceCountText.fontSize  = PlaytestUIStyles.FontMicro;
            _diceCountText.color     = PlaytestUIStyles.TextSecondary;
            _diceCountText.raycastTarget = false;
            _diceCountText.alignment = TextAlignmentOptions.MidlineRight;
            _diceCountText.gameObject.AddComponent<LayoutElement>().preferredWidth = 40f;

            // Buy buttons (4 dice)
            _shopBuyBtns   = new Button[4];
            _shopBuyLabels = new TextMeshProUGUI[4];
            string[] placeholders = {
                "D6 / Kahve Zarı / 20g",
                "D8 / Nargile Zarı / 35g",
                "D12 / Rakı Zarı / 60g",
                "D20 / Efendi Zarı / 100g"
            };
            for (int i = 0; i < 4; i++)
            {
                int ci = i;

                var cardFrame = new GameObject($"DiceCard{i}");
                cardFrame.transform.SetParent(parent, false);
                cardFrame.AddComponent<Image>().color = PlaytestUIStyles.BorderNormal;
                var cardLE = cardFrame.AddComponent<LayoutElement>();
                cardLE.preferredHeight = 46f;
                cardLE.minHeight       = 46f;
                var cardHLG = cardFrame.AddComponent<HorizontalLayoutGroup>();
                cardHLG.padding = new RectOffset(1, 1, 1, 1);
                cardHLG.childControlWidth    = true;
                cardHLG.childControlHeight   = true;
                cardHLG.childForceExpandWidth  = true;
                cardHLG.childForceExpandHeight = true;

                var cardBody = new GameObject("Body");
                cardBody.transform.SetParent(cardFrame.transform, false);
                cardBody.AddComponent<Image>().color = PlaytestUIStyles.BgCardHover;
                var bodyHLG = cardBody.AddComponent<HorizontalLayoutGroup>();
                bodyHLG.padding = new RectOffset(8, 8, 4, 4);
                bodyHLG.spacing = 6f;
                bodyHLG.childControlWidth    = false;
                bodyHLG.childControlHeight   = true;
                bodyHLG.childForceExpandWidth  = false;
                bodyHLG.childForceExpandHeight = true;

                var lbl = new GameObject("Lbl");
                lbl.transform.SetParent(cardBody.transform, false);
                var lblT = lbl.AddComponent<TextMeshProUGUI>();
                lblT.text      = placeholders[i];
                lblT.fontSize  = PlaytestUIStyles.FontSmall;
                lblT.color     = PlaytestUIStyles.TextPrimary;
                lblT.raycastTarget = false;
                lbl.AddComponent<LayoutElement>().flexibleWidth = 1f;
                _shopBuyLabels[i] = lblT;

                var buyGo = new GameObject("BuyBtn");
                buyGo.transform.SetParent(cardBody.transform, false);
                buyGo.AddComponent<Image>().color = PlaytestUIStyles.BtnPrimary;
                var buyBtn = buyGo.AddComponent<Button>();
                buyBtn.onClick.AddListener(() => BuyDice(ci));
                var buyLE = buyGo.AddComponent<LayoutElement>();
                buyLE.preferredWidth = 54f;
                buyLE.minWidth       = 54f;
                PlaytestUIHelpers.AttachBtnLabel(buyGo.transform, "SATIN AL", PlaytestUIStyles.FontMicro);

                _shopBuyBtns[i] = buyBtn;
            }
        }

        internal void Refresh()
        {
            var run       = _gm?.CurrentRun;
            int diceCount = run?.allDice.Count ?? 0;
            if (_diceCountText != null)
                _diceCountText.text = $"{diceCount} / {GameConstants.MaxDiceCount}";

            if (_shopBuyBtns == null) return;
            var  allDiceData = _gm?.allDiceData;
            bool isMarket    = _gm?.turnManager?.CurrentPhase == GamePhase.MarketPhase;
            bool notFull     = diceCount < GameConstants.MaxDiceCount;

            for (int i = 0; i < _shopBuyBtns.Length; i++)
            {
                var btn = _shopBuyBtns[i];
                if (btn == null) continue;
                if (allDiceData == null || i >= allDiceData.Count || run == null)
                { btn.interactable = false; continue; }
                var  d         = allDiceData[i];
                bool canAfford = run.gold >= d.purchaseCost;
                // Update the card body label
                if (_shopBuyLabels != null && i < _shopBuyLabels.Length && _shopBuyLabels[i] != null)
                    _shopBuyLabels[i].text = $"{d.displayName}  ·  {d.diceType}  ·  {d.purchaseCost}g";
                btn.interactable = isMarket && canAfford && notFull;

                // Color the buy button by affordability
                var btnImg = btn.GetComponent<Image>();
                if (btnImg != null)
                    btnImg.color = (isMarket && canAfford && notFull)
                        ? PlaytestUIStyles.BtnSuccess
                        : PlaytestUIStyles.BtnMuted;
            }
        }

        private void BuyDice(int index)
        {
            var allDiceData = _gm?.allDiceData;
            if (allDiceData == null || index >= allDiceData.Count) return;
            var err = _gm.diceManager.BuyDice(allDiceData[index]);
            if (err != null) EventBus.FireLogMessage(err);
            _onRefresh?.Invoke();
        }
    }
}
