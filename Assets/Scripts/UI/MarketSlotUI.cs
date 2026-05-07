using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using MistikKiraathane.Market;
using MistikKiraathane.Buffs;

namespace MistikKiraathane.UI
{
    /// <summary>
    /// Single market slot showing buff info and buy button.
    /// </summary>
    public class MarketSlotUI : MonoBehaviour
    {
        [Header("Text")]
        public TextMeshProUGUI nameText;
        public TextMeshProUGUI priceText;
        public TextMeshProUGUI capacityText;
        public TextMeshProUGUI rarityText;
        public TextMeshProUGUI descText;

        [Header("Visual")]
        public Image background;
        public Image rarityStripe;

        [Header("Button")]
        public Button buyButton;
        public TextMeshProUGUI buyButtonText;

        public void Setup(MarketSlot slot, Action onBuy)
        {
            if (slot.isSold)
            {
                SetText(nameText, "SATILDI");
                SetText(priceText, "");
                SetText(capacityText, "");
                SetText(rarityText, "");
                SetText(descText, "");
                if (buyButton != null)
                {
                    buyButton.interactable = false;
                    SetText(buyButtonText, "—");
                }
                if (background != null)
                    background.color = new Color(0.2f, 0.15f, 0.1f, 0.5f);
                return;
            }

            if (slot.buffData == null)
            {
                SetText(nameText, "Boş Slot");
                if (buyButton != null) buyButton.interactable = false;
                return;
            }

            var data = slot.buffData;
            SetText(nameText, data.displayName);
            SetText(priceText, $"{data.price} Altın");
            SetText(capacityText, $"Kapasite: {data.capacityCost}");

            string rarStr = data.rarity switch
            {
                BuffRarity.Common => "Yaygın",
                BuffRarity.Rare => "Nadir",
                BuffRarity.Legendary => "Efsanevi",
                _ => ""
            };

            string fitStr = data.d20Only ? " (D20)" : $" (D{(int)data.minDiceType}+)";
            SetText(rarityText, rarStr + fitStr);
            SetText(descText, data.description);

            Color rarCol = BuffCardUI.GetRarityColor(data.rarity);
            if (rarityStripe != null) rarityStripe.color = rarCol;
            if (nameText != null) nameText.color = rarCol;

            if (buyButton != null)
            {
                buyButton.onClick.RemoveAllListeners();
                buyButton.onClick.AddListener(() => onBuy?.Invoke());
                buyButton.interactable = true;
                SetText(buyButtonText, "Satın Al");
            }

            if (background != null)
            {
                Color bgCol = data.rarity switch
                {
                    BuffRarity.Common => new Color(0.18f, 0.25f, 0.18f, 0.9f),
                    BuffRarity.Rare => new Color(0.15f, 0.2f, 0.3f, 0.9f),
                    BuffRarity.Legendary => new Color(0.3f, 0.22f, 0.1f, 0.9f),
                    _ => new Color(0.2f, 0.15f, 0.1f, 0.9f)
                };
                background.color = bgCol;
            }
        }

        private void SetText(TextMeshProUGUI tmp, string text)
        {
            if (tmp != null) tmp.text = text;
        }
    }
}
