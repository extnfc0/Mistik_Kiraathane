using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using MistikKiraathane.Buffs;

namespace MistikKiraathane.UI
{
    /// <summary>
    /// Single buff card display used in inventory and market.
    /// Shows name, price, capacity, rarity color, description.
    /// </summary>
    public class BuffCardUI : MonoBehaviour
    {
        [Header("Text")]
        public TextMeshProUGUI nameText;
        public TextMeshProUGUI priceText;
        public TextMeshProUGUI capacityText;
        public TextMeshProUGUI descText;

        [Header("Visual")]
        public Image background;
        public Image rarityStripe;
        public Image selectionBorder;

        public BuffInstance Buff { get; private set; }
        private Action<BuffInstance> _onSelected;

        // Rarity colors
        private static readonly Color CommonColor = new Color(0.4f, 0.8f, 0.45f);    // Green
        private static readonly Color RareColor = new Color(0.3f, 0.5f, 0.9f);       // Blue
        private static readonly Color LegendaryColor = new Color(0.9f, 0.7f, 0.1f);  // Gold

        public void Setup(BuffInstance buff, Action<BuffInstance> onSelected)
        {
            Buff = buff;
            _onSelected = onSelected;

            SetText(nameText, buff.buffData.displayName);
            SetText(priceText, $"{buff.buffData.price} Altın");
            SetText(capacityText, $"Kap: {buff.buffData.capacityCost}");
            SetText(descText, buff.buffData.description);

            Color rarityCol = GetRarityColor(buff.buffData.rarity);
            if (rarityStripe != null) rarityStripe.color = rarityCol;
            if (nameText != null) nameText.color = rarityCol;

            if (selectionBorder != null) selectionBorder.gameObject.SetActive(false);

            var btn = GetComponent<Button>();
            if (btn == null) btn = gameObject.AddComponent<Button>();
            btn.onClick.RemoveAllListeners();
            btn.onClick.AddListener(() => _onSelected?.Invoke(Buff));
        }

        /// <summary>
        /// Setup for market display (uses BuffData directly, not BuffInstance).
        /// </summary>
        public void SetupForMarket(BuffData data)
        {
            SetText(nameText, data.displayName);
            SetText(priceText, $"{data.price} Altın");
            SetText(capacityText, $"Kap: {data.capacityCost}");
            SetText(descText, data.description);

            Color rarityCol = GetRarityColor(data.rarity);
            if (rarityStripe != null) rarityStripe.color = rarityCol;
            if (nameText != null) nameText.color = rarityCol;
        }

        public void SetSelected(bool selected)
        {
            if (selectionBorder != null)
                selectionBorder.gameObject.SetActive(selected);
        }

        public static Color GetRarityColor(BuffRarity rarity)
        {
            return rarity switch
            {
                BuffRarity.Common => CommonColor,
                BuffRarity.Rare => RareColor,
                BuffRarity.Legendary => LegendaryColor,
                _ => Color.white
            };
        }

        private void SetText(TextMeshProUGUI tmp, string text)
        {
            if (tmp != null) tmp.text = text;
        }
    }
}
