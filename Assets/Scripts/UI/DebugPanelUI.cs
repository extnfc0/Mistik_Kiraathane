using UnityEngine;
using UnityEngine.UI;
using TMPro;
using MistikKiraathane.Core;
using MistikKiraathane.Dice;
using MistikKiraathane.Buffs;

namespace MistikKiraathane.UI
{
    /// <summary>
    /// Full debug panel with all required debug buttons.
    /// </summary>
    public class DebugPanelUI : MonoBehaviour
    {
        [Header("Panel")]
        public GameObject debugPanel;
        public Button toggleButton;
        public TextMeshProUGUI toggleButtonText;

        [Header("Debug Buttons")]
        public Button addGoldButton;
        public Button fullAPButton;
        public Button fullHealthButton;
        public Button giveCommonBuffButton;
        public Button giveRareBuffButton;
        public Button giveLegendaryBuffButton;
        public Button addD8Button;
        public Button addD12Button;
        public Button addD20Button;
        public Button startBossButton;
        public Button setBossHP1Button;
        public Button newRunButton;
        public Button showSeedButton;

        [Header("Info")]
        public TextMeshProUGUI seedText;

        private GameManager _gm;
        private bool _isOpen = false;

        public void Initialize(GameManager gm)
        {
            _gm = gm;

            EnsureProgrammaticUI();

            // Toggle
            if (toggleButton != null)
            {
                toggleButton.onClick.AddListener(TogglePanel);
                SetText(toggleButtonText, "Debug ▼");
            }

            // Wire all buttons
            if (addGoldButton != null)
                addGoldButton.onClick.AddListener(() => _gm.DebugAddGold(100));
            if (fullAPButton != null)
                fullAPButton.onClick.AddListener(() => _gm.DebugFullAP());
            if (fullHealthButton != null)
                fullHealthButton.onClick.AddListener(() => _gm.DebugFullHealth());
            if (giveCommonBuffButton != null)
                giveCommonBuffButton.onClick.AddListener(() => _gm.DebugGiveBuff(BuffRarity.Common));
            if (giveRareBuffButton != null)
                giveRareBuffButton.onClick.AddListener(() => _gm.DebugGiveBuff(BuffRarity.Rare));
            if (giveLegendaryBuffButton != null)
                giveLegendaryBuffButton.onClick.AddListener(() => _gm.DebugGiveBuff(BuffRarity.Legendary));
            if (addD8Button != null)
                addD8Button.onClick.AddListener(() => _gm.DebugAddDice(DiceType.D8));
            if (addD12Button != null)
                addD12Button.onClick.AddListener(() => _gm.DebugAddDice(DiceType.D12));
            if (addD20Button != null)
                addD20Button.onClick.AddListener(() => _gm.DebugAddDice(DiceType.D20));
            if (startBossButton != null)
                startBossButton.onClick.AddListener(() => _gm.DebugStartBoss());
            if (setBossHP1Button != null)
                setBossHP1Button.onClick.AddListener(() => _gm.DebugSetBossHP1());
            if (newRunButton != null)
                newRunButton.onClick.AddListener(() => _gm.StartNewRun());
            if (showSeedButton != null)
                showSeedButton.onClick.AddListener(ShowSeed);

            if (debugPanel != null)
                debugPanel.SetActive(false);
        }

        private void EnsureProgrammaticUI()
        {
            if (debugPanel == null)
            {
                debugPanel = new GameObject("DebugPanelContainer");
                debugPanel.transform.SetParent(this.transform, false);
                var bg = debugPanel.AddComponent<Image>();
                bg.color = new Color(0, 0, 0, 0.9f);

                var rect = debugPanel.GetComponent<RectTransform>();
                rect.sizeDelta = new Vector2(200, 500);
                rect.anchorMin = new Vector2(0, 0);
                rect.anchorMax = new Vector2(0, 0);
                rect.pivot = new Vector2(0, 0);

                var layout = debugPanel.AddComponent<VerticalLayoutGroup>();
                layout.spacing = 5;
                layout.childAlignment = TextAnchor.UpperCenter;
                layout.childControlWidth = true;
                layout.childControlHeight = false;

                addGoldButton = CreateButton("AddGoldBtn", "+100 Altın", debugPanel.transform);
                fullAPButton = CreateButton("FullAPBtn", "AP Full", debugPanel.transform);
                fullHealthButton = CreateButton("FullHealthBtn", "Can Full", debugPanel.transform);
                giveCommonBuffButton = CreateButton("CommonBuffBtn", "Yaygın Buff", debugPanel.transform);
                giveRareBuffButton = CreateButton("RareBuffBtn", "Nadir Buff", debugPanel.transform);
                giveLegendaryBuffButton = CreateButton("LegendaryBuffBtn", "Efsane Buff", debugPanel.transform);
                addD8Button = CreateButton("AddD8Btn", "+D8", debugPanel.transform);
                addD12Button = CreateButton("AddD12Btn", "+D12", debugPanel.transform);
                addD20Button = CreateButton("AddD20Btn", "+D20", debugPanel.transform);
                startBossButton = CreateButton("StartBossBtn", "Boss Başlat", debugPanel.transform);
                setBossHP1Button = CreateButton("BossHP1Btn", "Boss HP=1", debugPanel.transform);
                newRunButton = CreateButton("NewRunBtn", "YENİ RUN", debugPanel.transform);
                showSeedButton = CreateButton("ShowSeedBtn", "Seed Göster", debugPanel.transform);

                var txtGo = new GameObject("SeedText");
                txtGo.transform.SetParent(debugPanel.transform, false);
                seedText = txtGo.AddComponent<TextMeshProUGUI>();
                seedText.fontSize = 14;
                seedText.color = Color.white;
                seedText.alignment = TextAlignmentOptions.Center;
                var layoutElem = debugPanel.AddComponent<LayoutElement>();
                layoutElem.minHeight = 400;
            }

            if (toggleButton == null)
            {
                toggleButton = CreateButton("DebugToggleBtn", "Debug ▼", this.transform);
                toggleButtonText = toggleButton.GetComponentInChildren<TextMeshProUGUI>();
            }

            var rootLayoutElem = gameObject.GetComponent<LayoutElement>();
            if (rootLayoutElem == null)
            {
                rootLayoutElem = gameObject.AddComponent<LayoutElement>();
                rootLayoutElem.minHeight = 40;
                rootLayoutElem.preferredHeight = -1; // let it expand if open
            }
        }

        private Button CreateButton(string name, string label, Transform parent)
        {
            var btnGo = new GameObject(name);
            btnGo.transform.SetParent(parent, false);
            
            var btn = btnGo.AddComponent<Button>();
            var img = btnGo.AddComponent<Image>();
            img.color = new Color(0.3f, 0.3f, 0.3f, 1f);
            
            var rect = btnGo.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(180, 30);

            var txtGo = new GameObject("Text");
            txtGo.transform.SetParent(btnGo.transform, false);
            var txt = txtGo.AddComponent<TextMeshProUGUI>();
            txt.text = label;
            txt.fontSize = 14;
            txt.color = Color.white;
            txt.alignment = TextAlignmentOptions.Center;
            
            var txtRect = txtGo.GetComponent<RectTransform>();
            txtRect.anchorMin = Vector2.zero;
            txtRect.anchorMax = Vector2.one;
            txtRect.sizeDelta = Vector2.zero;

            return btn;
        }

        private void TogglePanel()
        {
            _isOpen = !_isOpen;
            if (debugPanel != null) debugPanel.SetActive(_isOpen);
            SetText(toggleButtonText, _isOpen ? "Debug ▲" : "Debug ▼");
        }

        private void ShowSeed()
        {
            if (_gm?.CurrentRun == null) return;
            string seedMsg = $"Run Seed: {_gm.CurrentRun.runSeed}";
            SetText(seedText, seedMsg);
            EventBus.FireLogMessage($"[DEBUG] {seedMsg}");
        }

        private void SetText(TextMeshProUGUI tmp, string text)
        {
            if (tmp != null) tmp.text = text;
        }
    }
}
