using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using MistikKiraathane.Core;

namespace MistikKiraathane.UI
{
    internal class PlaytestDiceShopPanel
    {
        private TextMeshProUGUI _diceCountText;
        private Button[] _shopBuyBtns;
        private GameManager _gm;
        private Action _onRefresh;

        internal void Build(Transform parent, GameManager gm, Action onRefresh)
        {
            _gm        = gm;
            _onRefresh = onRefresh;

            // Bottom 300px of the left panel
            var shopRegion = PlaytestUIHelpers.CreateRegion("DiceShop", parent,
                new Vector2(0f, 0f), new Vector2(1f, 0f),
                new Vector2(0f, 0f), new Vector2(0f, 300f),
                PlaytestUIStyles.BgShop);

            PlaytestUIHelpers.CreateText("ShopTitle", shopRegion.transform,
                "■ ZAR MARKETİ", PlaytestUIStyles.FontNormal, Color.yellow)
                .SetAnchorsOnParent(new Vector2(0f, 1f), new Vector2(1f, 1f),
                    new Vector2(4f, -28f), new Vector2(-4f, 0f));

            _diceCountText = PlaytestUIHelpers.CreateText("DiceCount", shopRegion.transform,
                "Mevcut Zarlar: ? / 5", PlaytestUIStyles.FontSmall, Color.cyan);
            PlaytestUIHelpers.SetAnchors(_diceCountText.gameObject,
                new Vector2(0f, 1f), new Vector2(1f, 1f),
                new Vector2(4f, -56f), new Vector2(-4f, -30f));

            var shopBtnsGo = new GameObject("ShopBtns");
            shopBtnsGo.transform.SetParent(shopRegion.transform, false);
            var shopBtnsRT = shopBtnsGo.AddComponent<RectTransform>();
            shopBtnsRT.anchorMin = new Vector2(0f, 0f);
            shopBtnsRT.anchorMax = new Vector2(1f, 1f);
            shopBtnsRT.offsetMin = new Vector2(2f, 4f);
            shopBtnsRT.offsetMax = new Vector2(-2f, -58f);
            var shopVLG = shopBtnsGo.AddComponent<VerticalLayoutGroup>();
            shopVLG.spacing              = 4f;
            shopVLG.childControlWidth    = true;
            shopVLG.childControlHeight   = true;
            shopVLG.childForceExpandWidth  = true;
            shopVLG.childForceExpandHeight = false;

            // 4 buy buttons — text updated in Refresh once data is loaded
            _shopBuyBtns = new Button[4];
            string[] placeholders = {
                "D6 / Kahve Zarı / 20g",
                "D8 / Nargile Zarı / 35g",
                "D12 / Rakı Zarı / 60g",
                "D20 / Efendi Zarı / 100g"
            };
            for (int i = 0; i < 4; i++)
            {
                int ci = i;
                _shopBuyBtns[i] = PlaytestUIHelpers.AddCtrlBtn(shopBtnsGo.transform,
                    placeholders[i],
                    () => { BuyDice(ci); },
                    PlaytestUIStyles.BtnShopBuy, PlaytestUIStyles.RowShopBtn, PlaytestUIStyles.FontSmall);
            }
        }

        internal void Refresh()
        {
            var run       = _gm?.CurrentRun;
            int diceCount = run?.allDice.Count ?? 0;
            if (_diceCountText != null)
                _diceCountText.text = $"Mevcut Zarlar: {diceCount} / {GameConstants.MaxDiceCount}";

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
                var  lbl       = btn.GetComponentInChildren<TMPro.TextMeshProUGUI>();
                if (lbl != null) lbl.text = $"{d.displayName} | {d.diceType} | {d.purchaseCost}g";
                btn.interactable = isMarket && canAfford && notFull;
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
