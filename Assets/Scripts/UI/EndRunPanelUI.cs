using UnityEngine;
using UnityEngine.UI;
using TMPro;
using MistikKiraathane.Core;

namespace MistikKiraathane.UI
{
    /// <summary>
    /// End-of-run panel showing victory or defeat, run stats, and restart button.
    /// </summary>
    public class EndRunPanelUI : MonoBehaviour
    {
        [Header("References")]
        public GameObject endRunPanel;
        public TextMeshProUGUI titleText;
        public TextMeshProUGUI statsText;
        public Button restartButton;
        public TextMeshProUGUI restartButtonText;

        private GameManager _gm;

        public void Initialize(GameManager gm)
        {
            _gm = gm;

            EventBus.OnRunEnd += OnRunEnd;
            EventBus.OnRunStarted += () => { if (endRunPanel != null) endRunPanel.SetActive(false); };

            if (restartButton != null)
                restartButton.onClick.AddListener(OnRestartClicked);

            if (endRunPanel != null)
                endRunPanel.SetActive(false);
        }

        private void OnRunEnd(bool won)
        {
            if (endRunPanel != null) endRunPanel.SetActive(true);

            if (won)
            {
                SetText(titleText, "TEBRİKLER!");
                if (titleText != null) titleText.color = new Color(0.96f, 0.78f, 0.26f); // Gold
            }
            else
            {
                SetText(titleText, "RUN SONA ERDİ");
                if (titleText != null) titleText.color = new Color(0.9f, 0.2f, 0.2f); // Red
            }

            // Stats
            if (_gm?.CurrentRun != null)
            {
                var run = _gm.CurrentRun;
                string stats = $"Tur: {run.currentTurn}\n" +
                               $"Kalan Can: {run.health}\n" +
                               $"Son Altın: {run.gold}\n" +
                               $"Zar Sayısı: {run.allDice.Count}\n" +
                               $"Envanter Buff: {run.inventory.Count}\n" +
                               $"Takılı Buff: {run.GetAllEquippedBuffs().Count}";

                if (run.currentBoss != null)
                {
                    if (run.currentBoss.isDefeated)
                        stats += "\nBoss: Yenildi ✓";
                    else
                        stats += $"\nBoss HP: {run.currentBoss.currentHP}/{run.currentBoss.bossData.maxHP}";
                }

                SetText(statsText, stats);
            }

            SetText(restartButtonText, "Yeni Run Başlat");
        }

        private void OnRestartClicked()
        {
            _gm?.StartNewRun();
        }

        private void SetText(TextMeshProUGUI tmp, string text)
        {
            if (tmp != null) tmp.text = text;
        }
    }
}
