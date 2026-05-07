using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using MistikKiraathane.Core;
using MistikKiraathane.Dice;
using MistikKiraathane.Buffs;

namespace MistikKiraathane.UI
{
    /// <summary>
    /// Left panel displaying all dice as cards.
    /// Dynamically creates/updates DiceCardUI instances.
    /// </summary>
    public class DicePanelUI : MonoBehaviour
    {
        [Header("References")]
        public Transform diceCardContainer;
        public GameObject diceCardPrefab;
        public TextMeshProUGUI diceCountText; // Debug count text
        private TextMeshProUGUI _noDiceText;

        private GameManager _gm;
        private List<DiceCardUI> _cards = new List<DiceCardUI>();

        public DiceCardUI SelectedDiceCard { get; private set; }
        public DiceInstance SelectedDice => SelectedDiceCard?.DiceInst;

        public void Initialize(GameManager gm)
        {
            _gm = gm;
            EventBus.OnBuffRemoved += (b, d) => RefreshDice();
            
            EventBus.OnDiceListChanged += RefreshDice;
            EventBus.OnRunStarted += RefreshDice;
            EventBus.OnPhaseChanged += (p) => RefreshDice();
            EventBus.OnAPChanged += (v, m) => RefreshDice();

            EnsureProgrammaticUI();
            RefreshDice();
        }

        public void RefreshDice()
        {
            Debug.Log("[DICE DEBUG] DicePanel Refresh called");

            // Clear existing — DestroyImmediate so stale disabled cards don't occupy the container
            // for a frame after RefreshDice() is triggered by a phase change.
            foreach (var card in _cards)
            {
                if (card != null && card.gameObject != null)
                    DestroyImmediate(card.gameObject);
            }
            _cards.Clear();

            EnsureProgrammaticUI();

            if (_gm?.CurrentRun == null)
            {
                Debug.Log("[DICE DEBUG] CurrentRun is null. Skipping refresh.");
                return;
            }

            int count = _gm.CurrentRun.allDice.Count;
            Debug.Log($"[DICE DEBUG] Owned dice count from data: {count}");
            
            if (diceCountText != null) diceCountText.text = $"Dice Count: {count}";
            if (_noDiceText != null) _noDiceText.gameObject.SetActive(count == 0);

            if (diceCardPrefab == null)
            {
                diceCardPrefab = CreateProgrammaticDicePrefab();
            }

            foreach (var dice in _gm.CurrentRun.allDice)
            {
                Debug.Log($"[DICE DEBUG] Creating dice card: {dice.diceData.displayName} / {dice.uniqueId}");
                var go = Instantiate(diceCardPrefab, diceCardContainer);
                go.SetActive(true);
                var card = go.GetComponent<DiceCardUI>();
                card.Setup(dice, _gm, this);
                _cards.Add(card);
            }
        }

        public void SelectDice(DiceCardUI card)
        {
            SelectedDiceCard = card;
            foreach (var c in _cards)
            {
                c.SetSelected(c == card);
            }
        }

        private void EnsureProgrammaticUI()
        {
            var bg = gameObject.GetComponent<Image>();
            if (bg == null)
            {
                bg = gameObject.AddComponent<Image>();
                bg.color = new Color(0.1f, 0.1f, 0.1f, 0.95f); // Dark Gray
            }

            var layout = GetComponent<VerticalLayoutGroup>();
            if (layout == null)
            {
                layout = gameObject.AddComponent<VerticalLayoutGroup>();
                layout.spacing = 10;
                layout.padding = new RectOffset(10, 10, 10, 10);
                layout.childAlignment = TextAnchor.UpperCenter;
                layout.childControlWidth = true;
                layout.childControlHeight = false;
                layout.childForceExpandHeight = false;
                layout.childForceExpandWidth = false;
            }

            // Title
            var titleGo = transform.Find("DiceTitle")?.gameObject;
            if (titleGo == null)
            {
                titleGo = new GameObject("DiceTitle");
                titleGo.transform.SetParent(this.transform, false);
                var title = titleGo.AddComponent<TextMeshProUGUI>();
                title.text = "ZARLAR";
                title.fontSize = 20;
                title.color = Color.white;
                title.alignment = TextAlignmentOptions.Center;
                var titleRect = titleGo.GetComponent<RectTransform>();
                titleRect.sizeDelta = new Vector2(280, 30);
            }

            if (diceCountText == null)
            {
                var countGo = new GameObject("DiceCountText");
                countGo.transform.SetParent(this.transform, false);
                diceCountText = countGo.AddComponent<TextMeshProUGUI>();
                diceCountText.fontSize = 14;
                diceCountText.color = Color.gray;
                diceCountText.alignment = TextAlignmentOptions.Center;
                var rect = countGo.GetComponent<RectTransform>();
                rect.sizeDelta = new Vector2(280, 20);
            }

            if (_noDiceText == null)
            {
                var noGo = new GameObject("NoDiceText");
                noGo.transform.SetParent(this.transform, false);
                _noDiceText = noGo.AddComponent<TextMeshProUGUI>();
                _noDiceText.text = "Zar bulunamadı";
                _noDiceText.fontSize = 16;
                _noDiceText.color = Color.white;
                _noDiceText.alignment = TextAlignmentOptions.Center;
                _noDiceText.gameObject.SetActive(false);
            }

            if (diceCardContainer == null)
            {
                var containerGo = new GameObject("DiceCardContainer");
                containerGo.transform.SetParent(this.transform, false);
                var containerLayout = containerGo.AddComponent<VerticalLayoutGroup>();
                containerLayout.spacing = 10;
                containerLayout.childAlignment = TextAnchor.UpperCenter;
                containerLayout.childControlWidth = true;
                containerLayout.childControlHeight = false;
                containerLayout.childForceExpandHeight = false;
                
                var rect = containerGo.GetComponent<RectTransform>();
                rect.sizeDelta = new Vector2(280, 800);
                
                var layoutElem = containerGo.AddComponent<LayoutElement>();
                layoutElem.preferredHeight = 800;

                diceCardContainer = containerGo.transform;
            }
        }

        private GameObject CreateProgrammaticDicePrefab()
        {
            var go = new GameObject("DiceCardPrefab");
            go.SetActive(false);
            
            var rect = go.AddComponent<RectTransform>();
            rect.sizeDelta = new Vector2(250, 200);
            
            var bg = go.AddComponent<Image>();
            bg.color = new Color(0.1f, 0.1f, 0.15f, 1f);
            
            var layout = go.AddComponent<VerticalLayoutGroup>();
            layout.spacing = 2;
            layout.childAlignment = TextAnchor.UpperCenter;
            layout.childForceExpandHeight = false;
            layout.childForceExpandWidth = false;

            var cardUI = go.AddComponent<DiceCardUI>();
            cardUI.background = bg;

            cardUI.nameText = CreateTextChild(go, "Name", 20, Color.yellow);
            cardUI.rangeText = CreateTextChild(go, "Range", 14, Color.white);
            cardUI.apCostText = CreateTextChild(go, "AP", 14, Color.green);
            cardUI.capacityText = CreateTextChild(go, "Cap", 14, Color.cyan);
            cardUI.equippedBuffsText = CreateTextChild(go, "Buffs", 12, Color.white);
            cardUI.lastRollText = CreateTextChild(go, "LastRoll", 14, Color.red);

            var btnGo = new GameObject("RollButton");
            btnGo.transform.SetParent(go.transform, false);
            var btnRect = btnGo.AddComponent<RectTransform>();
            btnRect.sizeDelta = new Vector2(200, 30);
            var btnBg = btnGo.AddComponent<Image>();
            btnBg.color = new Color(0.2f, 0.4f, 0.2f, 1f);
            cardUI.rollButton = btnGo.AddComponent<Button>();
            
            cardUI.rollButtonText = CreateTextChild(btnGo, "BtnText", 16, Color.white);

            var selGo = new GameObject("Selection");
            selGo.transform.SetParent(go.transform, false);
            cardUI.selectionBorder = selGo.AddComponent<Image>();
            cardUI.selectionBorder.color = Color.yellow;
            cardUI.selectionBorder.rectTransform.sizeDelta = new Vector2(260, 210);
            selGo.SetActive(false);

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
            rect.sizeDelta = new Vector2(240, size + 4);
            return txt;
        }
    }
}
