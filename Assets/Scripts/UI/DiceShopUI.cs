using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using MistikKiraathane.Core;
using MistikKiraathane.Market;
using MistikKiraathane.Dice;

namespace MistikKiraathane.UI
{
    public class DiceShopUI : MonoBehaviour
    {
        private GameManager _gm;
        private List<GameObject> _diceButtons = new List<GameObject>();

        public void Initialize(GameManager gm)
        {
            _gm = gm;
            
            // Create layout
            var layout = GetComponent<VerticalLayoutGroup>();
            if (layout == null)
            {
                layout = gameObject.AddComponent<VerticalLayoutGroup>();
                layout.spacing = 5;
                layout.childAlignment = TextAnchor.UpperCenter;
                layout.childControlWidth = true;
                layout.childControlHeight = true;
            }

            EventBus.OnTurnStart += (t) => RefreshShop();
            EventBus.OnGoldChanged += (v, d) => RefreshShop();
            EventBus.OnRunStarted += RefreshShop;
            EventBus.OnDiceBought += (d) => RefreshShop();

            RefreshShop();
        }

        private void RefreshShop()
        {
            foreach (var go in _diceButtons)
            {
                Destroy(go);
            }
            _diceButtons.Clear();

            if (_gm == null || _gm.diceShopManager == null || _gm.diceShopManager.AvailableDice == null) return;

            int currentDiceCount = _gm.CurrentRun?.allDice?.Count ?? 0;
            int maxDiceCount = GameConstants.MaxDiceCount;

            // Title
            CreateText("Zar Dükkanı");
            
            // Dice Count
            CreateText($"Mevcut Zarlar: {currentDiceCount} / {maxDiceCount}", 16, Color.white);

            foreach (var diceData in _gm.diceShopManager.AvailableDice)
            {
                CreateDiceButton(diceData);
            }
        }

        private void CreateText(string text, int fontSize = 20, Color? color = null)
        {
            var txtGo = new GameObject("TitleText");
            txtGo.transform.SetParent(this.transform, false);
            var txt = txtGo.AddComponent<TextMeshProUGUI>();
            txt.text = text;
            txt.fontSize = fontSize;
            txt.color = color ?? Color.yellow;
            txt.alignment = TextAlignmentOptions.Center;
            
            var rect = txtGo.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(250, fontSize + 10);
            
            _diceButtons.Add(txtGo);
        }

        private void CreateDiceButton(DiceData diceData)
        {
            var btnGo = new GameObject("Buy" + diceData.name);
            btnGo.transform.SetParent(this.transform, false);
            
            var btn = btnGo.AddComponent<Button>();
            var img = btnGo.AddComponent<Image>();
            img.color = new Color(0.2f, 0.4f, 0.6f, 1f); // Blueish
            
            var txtGo = new GameObject("Text");
            txtGo.transform.SetParent(btnGo.transform, false);
            var txt = txtGo.AddComponent<TextMeshProUGUI>();
            txt.text = $"{diceData.displayName} Satın Al ({diceData.purchaseCost} Altın)";
            txt.fontSize = 16;
            txt.color = Color.white;
            txt.alignment = TextAlignmentOptions.Center;
            
            var txtRect = txtGo.GetComponent<RectTransform>();
            txtRect.anchorMin = Vector2.zero;
            txtRect.anchorMax = Vector2.one;
            txtRect.sizeDelta = Vector2.zero;
            
            var rect = btnGo.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(250, 40);

            // Check if can buy
            string error = _gm.diceShopManager.CanBuyDice(diceData);
            btn.interactable = (error == null);

            btn.onClick.AddListener(() =>
            {
                string buyError = _gm.diceShopManager.BuyDice(diceData);
                if (buyError != null)
                {
                    EventBus.FireLogMessage(buyError);
                }
            });

            _diceButtons.Add(btnGo);
        }
    }
}
