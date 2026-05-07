using UnityEngine;
using UnityEngine.UI;
using TMPro;
using MistikKiraathane.Core;
using MistikKiraathane.Dice;
using MistikKiraathane.Buffs;

namespace MistikKiraathane.UI
{
    /// <summary>
    /// Single dice card showing name, range, AP cost, capacity, equipped buffs, and roll button.
    /// </summary>
    public class DiceCardUI : MonoBehaviour
    {
        [Header("Text")]
        public TextMeshProUGUI nameText;
        public TextMeshProUGUI rangeText;
        public TextMeshProUGUI apCostText;
        public TextMeshProUGUI capacityText;
        public TextMeshProUGUI equippedBuffsText;
        public TextMeshProUGUI lastRollText;

        [Header("Buttons")]
        public Button rollButton;
        public TextMeshProUGUI rollButtonText;

        [Header("Visual")]
        public Image background;
        public Image selectionBorder;

        public DiceInstance DiceInst { get; private set; }
        private GameManager _gm;
        private DicePanelUI _panel;
        private Transform _buffRowsContainer;
        private System.Collections.Generic.List<GameObject> _buffRows = new System.Collections.Generic.List<GameObject>();

        public void Setup(DiceInstance dice, GameManager gm, DicePanelUI panel)
        {
            DiceInst = dice;
            _gm = gm;
            _panel = panel;

            Debug.Log($"[DICE DEBUG] DiceCard initialized: {dice.diceData.displayName} / {dice.uniqueId}");

            // Name
            SetText(nameText, dice.diceData.displayName);

            // Range
            SetText(rangeText, $"Aralık: {dice.diceData.minValue}–{dice.diceData.maxValue}");

            // AP cost
            SetText(apCostText, $"AP: {dice.diceData.apCost}");

            // Capacity
            SetText(capacityText, $"Kapasite: {dice.currentUsedCapacity}/{dice.diceData.capacity}");

            // Programmatic Per-Buff Remove Buttons
            if (_buffRowsContainer == null)
            {
                var containerGo = new GameObject("BuffRowsContainer");
                containerGo.transform.SetParent(this.transform, false);
                var layout = containerGo.AddComponent<VerticalLayoutGroup>();
                layout.spacing = 2;
                layout.childAlignment = TextAnchor.UpperCenter;
                layout.childControlHeight = true;
                layout.childControlWidth = true;

                var rect = containerGo.GetComponent<RectTransform>();
                rect.sizeDelta = new Vector2(180, 80);
                rect.anchorMin = new Vector2(0.5f, 0); // Bottom center
                rect.anchorMax = new Vector2(0.5f, 0);
                rect.pivot = new Vector2(0.5f, 0);
                rect.anchoredPosition = new Vector2(0, 40); // Above roll button

                // Exclude from parent VLG flow so it doesn't push roll button out of card bounds
                var layoutElem = containerGo.AddComponent<LayoutElement>();
                layoutElem.ignoreLayout = true;

                _buffRowsContainer = containerGo.transform;
            }

            // Clear existing rows
            foreach (var row in _buffRows)
            {
                if (row != null) Destroy(row);
            }
            _buffRows.Clear();

            // Hide old text if we use rows
            if (equippedBuffsText != null) equippedBuffsText.gameObject.SetActive(false);

            if (dice.equippedBuffs.Count == 0)
            {
                var emptyRow = new GameObject("EmptyRow");
                emptyRow.transform.SetParent(_buffRowsContainer, false);
                var txt = emptyRow.AddComponent<TextMeshProUGUI>();
                txt.text = "(boş)";
                txt.fontSize = 12;
                txt.color = Color.white;
                txt.alignment = TextAlignmentOptions.Center;
                _buffRows.Add(emptyRow);
            }
            else
            {
                foreach (var b in dice.equippedBuffs)
                {
                    var rowGo = new GameObject("BuffRow");
                    rowGo.transform.SetParent(_buffRowsContainer, false);
                    var layout = rowGo.AddComponent<HorizontalLayoutGroup>();
                    layout.spacing = 5;
                    layout.childAlignment = TextAnchor.MiddleLeft;
                    layout.childControlWidth = false;

                    // Name text
                    var txtGo = new GameObject("Name");
                    txtGo.transform.SetParent(rowGo.transform, false);
                    var txt = txtGo.AddComponent<TextMeshProUGUI>();
                    string sealTag = b.isSealedThisTurn ? " [MÜHÜRLÜ]" : "";
                    string spentTag = b.isSpent ? " [HARCANDI]" : "";
                    txt.text = $"• {b.buffData.displayName} ({b.buffData.capacityCost}){sealTag}{spentTag}";
                    txt.fontSize = 12;
                    txt.color = Color.white;
                    var txtRect = txtGo.GetComponent<RectTransform>();
                    txtRect.sizeDelta = new Vector2(140, 20);

                    // Remove button
                    var btnGo = new GameObject("RemoveBtn");
                    btnGo.transform.SetParent(rowGo.transform, false);
                    var removeButton = btnGo.AddComponent<Button>();
                    var img = btnGo.AddComponent<Image>();
                    img.color = new Color(0.8f, 0.2f, 0.2f, 1f);
                    var btnRect = btnGo.GetComponent<RectTransform>();
                    btnRect.sizeDelta = new Vector2(20, 20);

                    var xTxtGo = new GameObject("X");
                    xTxtGo.transform.SetParent(btnGo.transform, false);
                    var xTxt = xTxtGo.AddComponent<TextMeshProUGUI>();
                    xTxt.text = "X";
                    xTxt.fontSize = 14;
                    xTxt.color = Color.white;
                    xTxt.alignment = TextAlignmentOptions.Center;
                    var xRect = xTxtGo.GetComponent<RectTransform>();
                    xRect.anchorMin = Vector2.zero;
                    xRect.anchorMax = Vector2.one;
                    xRect.sizeDelta = Vector2.zero;

                    BuffInstance buffToRem = b;
                    removeButton.onClick.AddListener(() => {
                        EventBus.FireLogMessage($"{buffToRem.buffData.displayName}, {dice.diceData.displayName} üzerinden çıkarıldı.");
                        _gm.diceManager.RemoveBuff(buffToRem, dice);
                    });

                    _buffRows.Add(rowGo);
                }
            }

            // Last roll
            if (dice.hasBeenRolledThisTurn)
            {
                SetText(lastRollText, $"Son atış: {dice.lastRollFinalDamage}");
            }
            else
            {
                SetText(lastRollText, "");
            }

            // Roll button
            if (rollButton != null)
            {
                rollButton.onClick.RemoveAllListeners();
                rollButton.onClick.AddListener(OnRollClicked);

                if (_gm != null && _gm.diceManager != null && _gm.turnManager != null)
                {
                    bool canRoll = _gm.diceManager.CanRollDice(dice) == null;
                    bool isRollPhase = _gm.turnManager.CurrentPhase == GamePhase.RollPhase;
                    rollButton.interactable = canRoll && isRollPhase;

                    Debug.Log($"[ROLL DEBUG] Refresh roll button for {dice.diceData.displayName}. " +
                              $"Phase: {_gm.turnManager.CurrentPhase}, AP: {_gm.CurrentRun.currentAP}, " +
                              $"Cost: {dice.diceData.apCost}, CanRoll: {canRoll}, Interactable: {rollButton.interactable}");
                }
                else
                {
                    Debug.LogWarning($"[DICE DEBUG] DiceCard rendered for {dice.diceData.displayName} but DiceManager/TurnManager was not ready.");
                    rollButton.interactable = false;
                }
                
                SetText(rollButtonText, $"At ({dice.diceData.apCost} AP)");
            }

            // Selection
            if (selectionBorder != null)
                selectionBorder.gameObject.SetActive(false);

            // Click to select
            var btn = GetComponent<Button>();
            if (btn == null) btn = gameObject.AddComponent<Button>();
            btn.onClick.RemoveAllListeners();
            btn.onClick.AddListener(() => _panel.SelectDice(this));
        }

        private void OnRollClicked()
        {
            if (DiceInst == null || _gm == null) return;
            _gm.diceManager.RollDice(DiceInst);
        }

        public void SetSelected(bool selected)
        {
            if (selectionBorder != null)
                selectionBorder.gameObject.SetActive(selected);
            if (background != null)
            {
                var c = background.color;
                c.a = selected ? 1f : 0.7f;
                background.color = c;
            }
        }

        private void SetText(TextMeshProUGUI tmp, string text)
        {
            if (tmp != null) tmp.text = text;
        }
    }
}
