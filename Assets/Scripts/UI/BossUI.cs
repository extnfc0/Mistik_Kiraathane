using UnityEngine;
using UnityEngine.UI;
using TMPro;
using MistikKiraathane.Core;
using MistikKiraathane.Boss;

namespace MistikKiraathane.UI
{
    /// <summary>
    /// Boss display: name, HP bar, active manipulation info, sealed buffs list.
    /// </summary>
    public class BossUI : MonoBehaviour
    {
        [Header("References")]
        public GameObject bossPanel;
        public TextMeshProUGUI bossNameText;
        public TextMeshProUGUI bossHPText;
        public Slider bossHPBar;
        public Image hpBarFill;
        public TextMeshProUGUI manipulationText;
        public TextMeshProUGUI sealedBuffsText;

        private GameManager _gm;

        public void Initialize(GameManager gm)
        {
            _gm = gm;

            EnsureProgrammaticUI();

            EventBus.OnBossActivated += OnBossActivated;
            EventBus.OnBossDefeated += OnBossDefeated;
            EventBus.OnBossDamaged += (d) => UpdateBossHP();
            EventBus.OnTurnStart += (t) => UpdateSealedBuffs();
            EventBus.OnRunStarted += () => { if (bossPanel != null) bossPanel.SetActive(false); };

            if (bossPanel != null)
                bossPanel.SetActive(false);
        }

        private void EnsureProgrammaticUI()
        {
            if (bossPanel != null) return;

            bossPanel = new GameObject("BossPanel");
            bossPanel.transform.SetParent(this.transform, false);

            var rect = bossPanel.AddComponent<RectTransform>();
            rect.sizeDelta = new Vector2(600, 150);
            rect.anchorMin = new Vector2(0.5f, 1);
            rect.anchorMax = new Vector2(0.5f, 1);
            rect.pivot = new Vector2(0.5f, 1);
            rect.anchoredPosition = new Vector2(0, -100);

            var bg = bossPanel.AddComponent<Image>();
            bg.color = new Color(0.1f, 0, 0, 0.9f); // Dark red bg

            var layout = bossPanel.AddComponent<VerticalLayoutGroup>();
            layout.spacing = 5;
            layout.childAlignment = TextAnchor.UpperCenter;

            bossNameText = CreateTextChild(bossPanel.transform, "BossName", 24, Color.red);
            bossHPText = CreateTextChild(bossPanel.transform, "BossHPText", 18, Color.white);
            manipulationText = CreateTextChild(bossPanel.transform, "ManipulationText", 16, Color.yellow);
            sealedBuffsText = CreateTextChild(bossPanel.transform, "SealedBuffsText", 14, new Color(0.8f, 0.4f, 0.8f));

            // Create a simple HP Bar fill image instead of full slider for programmatic fallback
            var hpBarGo = new GameObject("HPBarBg");
            hpBarGo.transform.SetParent(bossPanel.transform, false);
            var hpBarBgRect = hpBarGo.AddComponent<RectTransform>();
            hpBarBgRect.sizeDelta = new Vector2(400, 20);
            var hpBgImg = hpBarGo.AddComponent<Image>();
            hpBgImg.color = new Color(0.2f, 0.2f, 0.2f, 1f);

            var fillGo = new GameObject("HPBarFill");
            fillGo.transform.SetParent(hpBarGo.transform, false);
            var fillRect = fillGo.AddComponent<RectTransform>();
            fillRect.anchorMin = new Vector2(0, 0);
            fillRect.anchorMax = new Vector2(1, 1);
            fillRect.pivot = new Vector2(0, 0.5f);
            fillRect.sizeDelta = Vector2.zero;
            hpBarFill = fillGo.AddComponent<Image>();
            hpBarFill.color = Color.red;

            // Optional: To make it act like a slider visually without actual Slider component:
            // We just scale the width of hpBarFill based on HP in UpdateBossHP.
            // But we already have the `Slider` variable in the class. We'll skip the Slider
            // and just use hpBarFill scaling.
        }

        private TextMeshProUGUI CreateTextChild(Transform parent, string name, int size, Color color)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var txt = go.AddComponent<TextMeshProUGUI>();
            txt.fontSize = size;
            txt.color = color;
            txt.alignment = TextAlignmentOptions.Center;
            
            var rect = go.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(580, size + 4);
            return txt;
        }

        private void OnBossActivated()
        {
            if (bossPanel != null) bossPanel.SetActive(true);
            UpdateAll();
        }

        private void OnBossDefeated()
        {
            UpdateBossHP();
            SetText(manipulationText, "Yenildi!");
            SetText(sealedBuffsText, "");
            if (hpBarFill != null) hpBarFill.color = Color.gray;
        }

        private void UpdateAll()
        {
            if (_gm?.CurrentRun?.currentBoss == null) return;
            var boss = _gm.CurrentRun.currentBoss;

            SetText(bossNameText, boss.bossData.displayName);
            UpdateBossHP();
            UpdateManipulationInfo();
            UpdateSealedBuffs();
        }

        private void UpdateBossHP()
        {
            if (_gm?.CurrentRun?.currentBoss == null) return;
            var boss = _gm.CurrentRun.currentBoss;

            SetText(bossHPText, $"HP: {boss.currentHP}/{boss.bossData.maxHP}");

            if (bossHPBar != null)
            {
                bossHPBar.maxValue = boss.bossData.maxHP;
                bossHPBar.value = boss.currentHP;
            }

            // Color changes based on HP
            if (hpBarFill != null)
            {
                if (boss.isDefeated)
                    hpBarFill.color = Color.gray;
                else if (boss.currentHP < boss.bossData.enhancedSealThreshold)
                    hpBarFill.color = new Color(0.9f, 0.2f, 0.1f); // Angry red
                else
                    hpBarFill.color = new Color(0.8f, 0.2f, 0.2f); // Dark red

                // Manually scale the fill if we are using programmatic UI without Slider
                if (bossHPBar == null)
                {
                    float pct = (float)boss.currentHP / boss.bossData.maxHP;
                    hpBarFill.rectTransform.anchorMax = new Vector2(pct, 1);
                }
            }
        }

        private void UpdateManipulationInfo()
        {
            if (_gm?.CurrentRun?.currentBoss == null) return;
            var boss = _gm.CurrentRun.currentBoss;

            if (boss.isDefeated)
            {
                SetText(manipulationText, "Yenildi!");
                return;
            }

            int sealCount = boss.GetCurrentSealCount();
            bool enhanced = boss.currentHP < boss.bossData.enhancedSealThreshold;

            string info = $"Her tur {sealCount} buff mühürlenir.";
            if (enhanced)
            {
                info += $"\n⚠️ HP {boss.bossData.enhancedSealThreshold} altında — güçlenmiş mühürleme!";
            }
            SetText(manipulationText, info);
        }

        private void UpdateSealedBuffs()
        {
            if (_gm?.CurrentRun?.currentBoss == null) return;
            var boss = _gm.CurrentRun.currentBoss;

            if (boss.sealedBuffIds == null || boss.sealedBuffIds.Count == 0)
            {
                SetText(sealedBuffsText, "Mühürlü buff yok.");
                return;
            }

            string text = "Mühürlü: ";
            foreach (var id in boss.sealedBuffIds)
            {
                var buff = _gm.CurrentRun.FindBuff(id);
                if (buff != null)
                    text += buff.buffData.displayName + ", ";
            }
            text = text.TrimEnd(',', ' ');
            SetText(sealedBuffsText, text);
        }

        private void SetText(TextMeshProUGUI tmp, string text)
        {
            if (tmp != null) tmp.text = text;
        }
    }
}
