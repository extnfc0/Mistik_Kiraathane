using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using MistikKiraathane.Core;
using MistikKiraathane.Buffs;
using MistikKiraathane.Dice;

namespace MistikKiraathane.UI
{
    /// <summary>
    /// Bottom panel showing unequipped buffs in inventory.
    /// Allows selecting a buff and equipping it to the selected die.
    /// </summary>
    public class BuffInventoryUI : MonoBehaviour
    {
        [Header("References")]
        public Transform buffCardContainer;
        public GameObject buffCardPrefab;
        public Button equipButton;
        public TextMeshProUGUI equipButtonText;
        public TextMeshProUGUI selectedBuffInfoText;

        private GameManager _gm;
        private DicePanelUI _dicePanelUI;
        private List<BuffCardUI> _cards = new List<BuffCardUI>();
        private BuffInstance _selectedBuff;

        public void Initialize(GameManager gm, DicePanelUI dicePanelUI)
        {
            _gm = gm;
            _dicePanelUI = dicePanelUI;

            EventBus.OnBuffBought += (b) => RefreshInventory();
            EventBus.OnBuffEquipped += (b, d) => RefreshInventory();
            EventBus.OnBuffRemoved += (b, d) => RefreshInventory();
            EventBus.OnTurnStart += (t) => RefreshInventory();
            EventBus.OnRunStarted += RefreshInventory;

            EnsureProgrammaticUI();

            if (equipButton != null)
            {
                equipButton.onClick.AddListener(OnEquipClicked);
            }

            RefreshInventory();
        }

        private void EnsureProgrammaticUI()
        {
            var bg = gameObject.GetComponent<Image>();
            if (bg == null)
            {
                bg = gameObject.AddComponent<Image>();
                bg.color = new Color(0.15f, 0.15f, 0.15f, 0.95f); // Dark Gray
            }

            var layout = GetComponent<VerticalLayoutGroup>();
            if (layout == null)
            {
                layout = gameObject.AddComponent<VerticalLayoutGroup>();
                layout.spacing = 5;
                layout.padding = new RectOffset(10, 10, 10, 10);
                layout.childAlignment = TextAnchor.UpperCenter;
                layout.childControlWidth = true;
                layout.childControlHeight = false;
                layout.childForceExpandHeight = false;
                layout.childForceExpandWidth = false;
            }

            // Title
            var titleGo = transform.Find("TitleText")?.gameObject;
            if (titleGo == null)
            {
                titleGo = new GameObject("TitleText");
                titleGo.transform.SetParent(this.transform, false);
                var title = titleGo.AddComponent<TextMeshProUGUI>();
                title.text = "INVENTORY";
                title.fontSize = 20;
                title.color = Color.white;
                title.alignment = TextAlignmentOptions.Center;
                var titleRect = titleGo.GetComponent<RectTransform>();
                titleRect.sizeDelta = new Vector2(800, 30);
            }

            if (selectedBuffInfoText == null)
            {
                var txtGo = new GameObject("SelectedBuffInfoText");
                txtGo.transform.SetParent(this.transform, false);
                selectedBuffInfoText = txtGo.AddComponent<TextMeshProUGUI>();
                selectedBuffInfoText.fontSize = 16;
                selectedBuffInfoText.color = Color.white;
                selectedBuffInfoText.alignment = TextAlignmentOptions.Center;
                var rect = txtGo.GetComponent<RectTransform>();
                rect.sizeDelta = new Vector2(800, 30);
            }

            if (buffCardContainer == null)
            {
                var containerGo = new GameObject("BuffCardContainer");
                containerGo.transform.SetParent(this.transform, false);
                var containerLayout = containerGo.AddComponent<HorizontalLayoutGroup>();
                containerLayout.spacing = 10;
                containerLayout.childAlignment = TextAnchor.MiddleCenter;
                containerLayout.childControlWidth = false;
                containerLayout.childControlHeight = false;
                
                var rect = containerGo.GetComponent<RectTransform>();
                rect.sizeDelta = new Vector2(800, 100);
                
                var layoutElem = containerGo.AddComponent<LayoutElement>();
                layoutElem.minHeight = 100;
                layoutElem.preferredHeight = 100;

                buffCardContainer = containerGo.transform;
            }

            if (equipButton == null)
            {
                var btnGo = new GameObject("EquipButton");
                btnGo.transform.SetParent(this.transform, false);
                equipButton = btnGo.AddComponent<Button>();
                var img = btnGo.AddComponent<Image>();
                img.color = new Color(0.2f, 0.5f, 0.8f, 1f); // Blueish
                var rect = btnGo.GetComponent<RectTransform>();
                rect.sizeDelta = new Vector2(300, 40);

                var txtGo = new GameObject("Text");
                txtGo.transform.SetParent(btnGo.transform, false);
                equipButtonText = txtGo.AddComponent<TextMeshProUGUI>();
                equipButtonText.fontSize = 18;
                equipButtonText.color = Color.white;
                equipButtonText.alignment = TextAlignmentOptions.Center;
                var txtRect = txtGo.GetComponent<RectTransform>();
                txtRect.anchorMin = Vector2.zero;
                txtRect.anchorMax = Vector2.one;
                txtRect.sizeDelta = Vector2.zero;
            }
        }

        public void RefreshInventory()
        {
            foreach (var card in _cards)
            {
                if (card != null && card.gameObject != null)
                    DestroyImmediate(card.gameObject);
            }
            _cards.Clear();

            if (_gm?.CurrentRun == null) return;

            if (buffCardPrefab == null)
            {
                buffCardPrefab = CreateProgrammaticBuffPrefab();
            }

            foreach (var buff in _gm.CurrentRun.inventory)
            {
                var go = Instantiate(buffCardPrefab, buffCardContainer);
                go.SetActive(true);
                var card = go.GetComponent<BuffCardUI>();
                card.Setup(buff, OnBuffSelected);
                _cards.Add(card);
            }

            UpdateEquipButton();
        }

        private void OnBuffSelected(BuffInstance buff)
        {
            _selectedBuff = buff;
            foreach (var c in _cards)
            {
                c.SetSelected(c.Buff == buff);
            }
            UpdateEquipButton();
        }

        private void OnEquipClicked()
        {
            if (_selectedBuff == null || _dicePanelUI.SelectedDice == null)
            {
                EventBus.FireLogMessage("Select a buff and a die first.");
                return;
            }

            string error = _gm.diceManager.EquipBuff(_selectedBuff, _dicePanelUI.SelectedDice);
            if (error != null)
            {
                EventBus.FireLogMessage(error);
            }
            else
            {
                _selectedBuff = null;
            }
        }

        private void UpdateEquipButton()
        {
            if (equipButton == null) return;

            bool canEquip = _selectedBuff != null && _dicePanelUI.SelectedDice != null;
            equipButton.interactable = canEquip;

            string text = "Attach to Die";
            if (_selectedBuff != null && _dicePanelUI.SelectedDice != null)
            {
                text = $"{_selectedBuff.buffData.displayName} → {_dicePanelUI.SelectedDice.diceData.displayName}";
            }
            SetText(equipButtonText, text);

            if (selectedBuffInfoText != null)
            {
                if (_selectedBuff != null)
                {
                    SetText(selectedBuffInfoText,
                        $"{_selectedBuff.buffData.displayName} | Capacity: {_selectedBuff.buffData.capacityCost} | {_selectedBuff.buffData.description}");
                }
                else
                {
                    SetText(selectedBuffInfoText, "Select a buff from Inventory, then select a die.");
                }
            }
        }

        private void SetText(TextMeshProUGUI tmp, string text)
        {
            if (tmp != null) tmp.text = text;
        }

        private GameObject CreateProgrammaticBuffPrefab()
        {
            var go = new GameObject("BuffCardPrefab");
            go.SetActive(false);
            
            var rect = go.AddComponent<RectTransform>();
            rect.sizeDelta = new Vector2(180, 80);
            
            var bg = go.AddComponent<Image>();
            bg.color = new Color(0.3f, 0.3f, 0.3f, 1f);
            
            var layout = go.AddComponent<VerticalLayoutGroup>();
            layout.spacing = 2;
            layout.childAlignment = TextAnchor.MiddleCenter;
            layout.childForceExpandHeight = false;
            layout.childForceExpandWidth = false;

            var cardUI = go.AddComponent<BuffCardUI>();
            cardUI.background = bg;

            var txtGo = new GameObject("Name");
            txtGo.transform.SetParent(go.transform, false);
            var txt = txtGo.AddComponent<TextMeshProUGUI>();
            txt.fontSize = 16;
            txt.color = Color.white;
            txt.alignment = TextAlignmentOptions.Center;
            var nameRect = txtGo.GetComponent<RectTransform>();
            nameRect.sizeDelta = new Vector2(160, 20);
            cardUI.nameText = txt;

            var rarityGo = new GameObject("Rarity");
            rarityGo.transform.SetParent(go.transform, false);
            cardUI.rarityStripe = rarityGo.AddComponent<Image>();
            cardUI.rarityStripe.rectTransform.sizeDelta = new Vector2(180, 5);

            var selGo = new GameObject("Selection");
            selGo.transform.SetParent(go.transform, false);
            cardUI.selectionBorder = selGo.AddComponent<Image>();
            cardUI.selectionBorder.color = Color.yellow;
            cardUI.selectionBorder.rectTransform.sizeDelta = new Vector2(190, 90);
            selGo.SetActive(false);

            return go;
        }
    }
}
