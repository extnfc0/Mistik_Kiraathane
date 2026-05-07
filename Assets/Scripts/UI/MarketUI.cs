using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using MistikKiraathane.Core;
using MistikKiraathane.Market;
using MistikKiraathane.Buffs;

namespace MistikKiraathane.UI
{
    /// <summary>
    /// Right panel showing 4 market slots with buy buttons, reroll, and level up.
    /// </summary>
    public class MarketUI : MonoBehaviour
    {
        [Header("Slot Container")]
        public Transform slotContainer;
        public GameObject marketSlotPrefab;

        [Header("Buttons")]
        public Button rerollButton;
        public TextMeshProUGUI rerollButtonText;
        public Button levelUpButton;
        public TextMeshProUGUI levelUpButtonText;

        [Header("Info")]
        public TextMeshProUGUI marketLevelInfoText;

        private GameManager _gm;
        private List<MarketSlotUI> _slots = new List<MarketSlotUI>();

        public void Initialize(GameManager gm)
        {
            _gm = gm;

            EventBus.OnMarketRefreshed += RefreshSlots;
            EventBus.OnMarketLevelUp += (l) => UpdateButtons();
            EventBus.OnGoldChanged += (v, d) => UpdateButtons();
            EventBus.OnRunStarted += RefreshSlots;

            EnsureProgrammaticUI();

            if (rerollButton != null)
                rerollButton.onClick.AddListener(OnRerollClicked);
            if (levelUpButton != null)
                levelUpButton.onClick.AddListener(OnLevelUpClicked);

            RefreshSlots();
        }

        private void EnsureProgrammaticUI()
        {
            var bg = gameObject.GetComponent<Image>();
            if (bg == null)
            {
                bg = gameObject.AddComponent<Image>();
                bg.color = new Color(0.12f, 0.12f, 0.12f, 0.9f); // Dark Gray
            }

            var layout = GetComponent<VerticalLayoutGroup>();
            if (layout == null)
            {
                layout = gameObject.AddComponent<VerticalLayoutGroup>();
                layout.spacing = 15;
                layout.padding = new RectOffset(20, 20, 20, 20);
                layout.childAlignment = TextAnchor.UpperCenter;
                layout.childControlWidth = true;
                layout.childControlHeight = false;
                layout.childForceExpandHeight = false;
                layout.childForceExpandWidth = false;
            }

            // Title
            var titleGo = transform.Find("MarketTitle")?.gameObject;
            if (titleGo == null)
            {
                titleGo = new GameObject("MarketTitle");
                titleGo.transform.SetParent(this.transform, false);
                var title = titleGo.AddComponent<TextMeshProUGUI>();
                title.text = "MARKET";
                title.fontSize = 24;
                title.color = Color.yellow;
                title.alignment = TextAlignmentOptions.Center;
                var titleRect = titleGo.GetComponent<RectTransform>();
                titleRect.sizeDelta = new Vector2(400, 35);
            }

            if (marketLevelInfoText == null)
            {
                var txtGo = new GameObject("MarketLevelInfoText");
                txtGo.transform.SetParent(this.transform, false);
                marketLevelInfoText = txtGo.AddComponent<TextMeshProUGUI>();
                marketLevelInfoText.fontSize = 16;
                marketLevelInfoText.color = Color.white;
                marketLevelInfoText.alignment = TextAlignmentOptions.Center;
                var rect = txtGo.GetComponent<RectTransform>();
                rect.sizeDelta = new Vector2(400, 30);
            }

            if (slotContainer == null)
            {
                var containerGo = new GameObject("SlotContainer");
                containerGo.transform.SetParent(this.transform, false);
                var containerLayout = containerGo.AddComponent<GridLayoutGroup>();
                containerLayout.cellSize = new Vector2(200, 160);
                containerLayout.spacing = new Vector2(10, 10);
                containerLayout.childAlignment = TextAnchor.MiddleCenter;
                
                var rect = containerGo.GetComponent<RectTransform>();
                rect.sizeDelta = new Vector2(420, 340);
                
                var layoutElem = containerGo.AddComponent<LayoutElement>();
                layoutElem.minHeight = 170;
                layoutElem.preferredHeight = 350;

                slotContainer = containerGo.transform;
            }

            if (rerollButton == null)
            {
                var btnGo = new GameObject("RerollButton");
                btnGo.transform.SetParent(this.transform, false);
                rerollButton = btnGo.AddComponent<Button>();
                var img = btnGo.AddComponent<Image>();
                img.color = new Color(0.8f, 0.5f, 0.2f, 1f); // Orangeish
                var rect = btnGo.GetComponent<RectTransform>();
                rect.sizeDelta = new Vector2(250, 40);

                var txtGo = new GameObject("Text");
                txtGo.transform.SetParent(btnGo.transform, false);
                rerollButtonText = txtGo.AddComponent<TextMeshProUGUI>();
                rerollButtonText.fontSize = 18;
                rerollButtonText.color = Color.white;
                rerollButtonText.alignment = TextAlignmentOptions.Center;
                var txtRect = txtGo.GetComponent<RectTransform>();
                txtRect.anchorMin = Vector2.zero;
                txtRect.anchorMax = Vector2.one;
                txtRect.sizeDelta = Vector2.zero;
            }

            if (levelUpButton == null)
            {
                var btnGo = new GameObject("LevelUpButton");
                btnGo.transform.SetParent(this.transform, false);
                levelUpButton = btnGo.AddComponent<Button>();
                var img = btnGo.AddComponent<Image>();
                img.color = new Color(0.5f, 0.2f, 0.8f, 1f); // Purpleish
                var rect = btnGo.GetComponent<RectTransform>();
                rect.sizeDelta = new Vector2(250, 40);

                var txtGo = new GameObject("Text");
                txtGo.transform.SetParent(btnGo.transform, false);
                levelUpButtonText = txtGo.AddComponent<TextMeshProUGUI>();
                levelUpButtonText.fontSize = 18;
                levelUpButtonText.color = Color.white;
                levelUpButtonText.alignment = TextAlignmentOptions.Center;
                var txtRect = txtGo.GetComponent<RectTransform>();
                txtRect.anchorMin = Vector2.zero;
                txtRect.anchorMax = Vector2.one;
                txtRect.sizeDelta = Vector2.zero;
            }
        }

        private void RefreshSlots()
        {
            Debug.Log("[MARKET DEBUG] MarketUI RefreshSlots called");

            // Clear existing immediately so stale slots don't linger for a frame
            foreach (var s in _slots)
            {
                if (s != null && s.gameObject != null)
                    DestroyImmediate(s.gameObject);
            }
            _slots.Clear();

            if (_gm?.marketManager == null) return;

            if (marketSlotPrefab == null)
            {
                marketSlotPrefab = CreateProgrammaticSlotPrefab();
            }

            var slots = _gm.marketManager.CurrentSlots;
            Debug.Log($"[MARKET DEBUG] Market slots from manager: {slots.Count}");

            if (slots.Count == 0)
            {
                // TODO: Show "Market boş" text if needed, but the list logic is enough
            }

            if (marketSlotPrefab == null)
            {
                marketSlotPrefab = CreateProgrammaticSlotPrefab();
            }

            for (int i = 0; i < slots.Count; i++)
            {
                var slot = slots[i];
                Debug.Log($"[MARKET DEBUG] Creating MarketSlotUI for: {(slot.buffData != null ? slot.buffData.displayName : "null")}");
                var go = Instantiate(marketSlotPrefab, slotContainer);
                go.SetActive(true);
                var slotUI = go.GetComponent<MarketSlotUI>();
                int idx = i; // capture for closure
                slotUI.Setup(slots[i], () => OnBuyClicked(idx));
                _slots.Add(slotUI);
            }

            UpdateButtons();
        }

        private void OnBuyClicked(int slotIndex)
        {
            string error = _gm.marketManager.BuyBuff(slotIndex);
            if (error != null)
            {
                EventBus.FireLogMessage(error);
            }
            else
            {
                RefreshSlots();
            }
        }

        private void OnRerollClicked()
        {
            string error = _gm.marketManager.RerollMarket();
            if (error != null)
            {
                EventBus.FireLogMessage(error);
            }
        }

        private void OnLevelUpClicked()
        {
            string error = _gm.marketManager.LevelUpMarket();
            if (error != null)
            {
                EventBus.FireLogMessage(error);
            }
        }

        private void UpdateButtons()
        {
            if (_gm?.CurrentRun == null || _gm.marketManager == null) return;

            var levelData = _gm.marketManager.CurrentLevelData;
            if (levelData == null) return;

            // Reroll button
            if (rerollButton != null)
            {
                rerollButton.interactable = _gm.CurrentRun.gold >= levelData.rerollCost;
                SetText(rerollButtonText, $"Yenile ({levelData.rerollCost} Altın)");
            }

            // Level Up button
            if (levelUpButton != null)
            {
                bool maxLevel = _gm.CurrentRun.marketLevel >= GameConstants.MaxMarketLevel;
                if (maxLevel)
                {
                    levelUpButton.interactable = false;
                    SetText(levelUpButtonText, "Maks Seviye");
                }
                else
                {
                    // Find next level cost
                    int nextCost = 0;
                    foreach (var lvl in _gm.marketLevelData)
                    {
                        if (lvl.level == _gm.CurrentRun.marketLevel + 1)
                        {
                            nextCost = lvl.levelUpCost;
                            break;
                        }
                    }
                    levelUpButton.interactable = _gm.CurrentRun.gold >= nextCost;
                    SetText(levelUpButtonText, $"Seviye At ({nextCost} Altın)");
                }
            }

            // Info text
            if (marketLevelInfoText != null)
            {
                var ld = levelData;
                SetText(marketLevelInfoText,
                    $"Svye {ld.level} — Yaygın:{ld.commonChance}% Nadir:{ld.rareChance}% Efsanevi:{ld.legendaryChance}%");
            }
        }

        private void SetText(TextMeshProUGUI tmp, string text)
        {
            if (tmp != null) tmp.text = text;
        }

        private GameObject CreateProgrammaticSlotPrefab()
        {
            var go = new GameObject("MarketSlotPrefab");
            go.SetActive(false);
            
            var rect = go.AddComponent<RectTransform>();
            rect.sizeDelta = new Vector2(200, 150);
            
            var bg = go.AddComponent<Image>();
            bg.color = new Color(0.2f, 0.2f, 0.2f, 1f);
            
            var layout = go.AddComponent<VerticalLayoutGroup>();
            layout.spacing = 2;
            layout.childAlignment = TextAnchor.MiddleCenter;
            layout.childControlWidth = true;
            layout.childControlHeight = false;
            layout.childForceExpandHeight = false;
            layout.childForceExpandWidth = false;

            var slotUI = go.AddComponent<MarketSlotUI>();
            slotUI.background = bg;

            slotUI.nameText = CreateTextChild(go, "Name", 18, Color.white);
            slotUI.priceText = CreateTextChild(go, "Price", 14, Color.yellow);
            slotUI.capacityText = CreateTextChild(go, "Cap", 12, Color.gray);
            slotUI.rarityText = CreateTextChild(go, "Rarity", 12, Color.cyan);
            slotUI.descText = CreateTextChild(go, "Desc", 12, Color.white);

            var btnGo = new GameObject("BuyButton");
            btnGo.transform.SetParent(go.transform, false);
            var btnRect = btnGo.AddComponent<RectTransform>();
            btnRect.sizeDelta = new Vector2(180, 30);
            var btnBg = btnGo.AddComponent<Image>();
            btnBg.color = new Color(0.2f, 0.6f, 0.2f, 1f);
            slotUI.buyButton = btnGo.AddComponent<Button>();
            
            slotUI.buyButtonText = CreateTextChild(btnGo, "BtnText", 14, Color.white);

            return go;
        }

        private TextMeshProUGUI CreateTextChild(GameObject parent, string name, float size, Color color)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent.transform, false);
            var txt = go.AddComponent<TextMeshProUGUI>();
            txt.fontSize = size;
            txt.color = color;
            txt.alignment = TextAlignmentOptions.Center;
            
            var rect = go.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(180, size + 4);
            return txt;
        }
    }
}
