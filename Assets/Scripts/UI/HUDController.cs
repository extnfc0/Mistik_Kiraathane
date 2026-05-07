using UnityEngine;
using UnityEngine.UI;
using TMPro;
using MistikKiraathane.Core;

namespace MistikKiraathane.UI
{
    /// <summary>
    /// Top HUD bar showing Turn, Gold, AP, Health, Market Level, Target Score, Turn Damage.
    /// </summary>
    public class HUDController : MonoBehaviour
    {
        [Header("Text References")]
        public TextMeshProUGUI turnText;
        public TextMeshProUGUI goldText;
        public TextMeshProUGUI apText;
        public TextMeshProUGUI healthText;
        public TextMeshProUGUI marketLevelText;
        public TextMeshProUGUI targetScoreText;
        public TextMeshProUGUI turnDamageText;
        public TextMeshProUGUI phaseText;

        private GameManager _gm;

        public void Initialize(GameManager gm)
        {
            _gm = gm;
            
            EnsureProgrammaticUI();
            
            SubscribeEvents();
            UpdateAll();
        }

        private void EnsureProgrammaticUI()
        {
            var layout = GetComponent<HorizontalLayoutGroup>();
            if (layout == null)
            {
                layout = gameObject.AddComponent<HorizontalLayoutGroup>();
                layout.spacing = 20;
                layout.childAlignment = TextAnchor.MiddleCenter;
                layout.childControlWidth = false;
                layout.childControlHeight = true;
                layout.childForceExpandWidth = false;
            }

            if (turnText == null) turnText = CreateText("TurnText");
            if (goldText == null) goldText = CreateText("GoldText", Color.yellow);
            if (apText == null) apText = CreateText("APText", Color.green);
            if (healthText == null) healthText = CreateText("HealthText", Color.red);
            if (marketLevelText == null) marketLevelText = CreateText("MarketLevelText", Color.cyan);
            if (targetScoreText == null) targetScoreText = CreateText("TargetScoreText");
            if (turnDamageText == null) turnDamageText = CreateText("TurnDamageText", new Color(1f, 0.5f, 0f));
            if (phaseText == null) phaseText = CreateText("PhaseText", Color.magenta);
        }

        private TextMeshProUGUI CreateText(string name, Color? color = null)
        {
            var go = new GameObject(name);
            go.transform.SetParent(this.transform, false);
            var txt = go.AddComponent<TextMeshProUGUI>();
            txt.fontSize = 24;
            txt.color = color ?? Color.white;
            txt.alignment = TextAlignmentOptions.Center;
            txt.enableAutoSizing = true;
            txt.fontSizeMin = 14;
            txt.fontSizeMax = 24;
            
            var rect = go.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(180, 50);
            return txt;
        }

        private void SubscribeEvents()
        {
            EventBus.OnGoldChanged += (v, d) => UpdateGold();
            EventBus.OnAPChanged += (v, m) => UpdateAP();
            EventBus.OnHealthChanged += (v, d) => UpdateHealth();
            EventBus.OnTurnStart += (t) => UpdateAll();
            EventBus.OnPhaseChanged += (p) => UpdatePhase(p);
            EventBus.OnDiceRolled += (d, r) => UpdateTurnDamage();
            EventBus.OnMarketLevelUp += (l) => UpdateMarketLevel();
        }

        public void UpdateAll()
        {
            if (_gm?.CurrentRun == null) return;
            var run = _gm.CurrentRun;
            var turn = _gm.turnManager?.CurrentTurnState;

            SetText(turnText, $"Tur: {run.currentTurn}");
            UpdateGold();
            UpdateAP();
            UpdateHealth();
            UpdateMarketLevel();
            UpdateTargetScore();
            UpdateTurnDamage();
        }

        private void UpdateGold()
        {
            if (_gm?.CurrentRun == null) return;
            SetText(goldText, $"Altın: {_gm.CurrentRun.gold}");
        }

        private void UpdateAP()
        {
            if (_gm?.CurrentRun == null) return;
            SetText(apText, $"AP: {_gm.CurrentRun.currentAP}/{_gm.CurrentRun.maxAP}");
        }

        private void UpdateHealth()
        {
            if (_gm?.CurrentRun == null) return;
            SetText(healthText, $"Can: {_gm.CurrentRun.health}");
            if (healthText != null)
            {
                healthText.color = _gm.CurrentRun.health <= 1 ? Color.red : new Color(0.96f, 0.78f, 0.26f);
            }
        }

        private void UpdateMarketLevel()
        {
            if (_gm?.CurrentRun == null) return;
            SetText(marketLevelText, $"Market Svye: {_gm.CurrentRun.marketLevel}");
        }

        private void UpdateTargetScore()
        {
            if (_gm?.CurrentRun == null) return;
            SetText(targetScoreText, $"Hedef: {_gm.CurrentRun.GetCurrentTargetScore()}");
        }

        private void UpdateTurnDamage()
        {
            if (_gm?.CurrentRun == null) return;
            var turn = _gm.turnManager?.CurrentTurnState;
            int damage = turn?.totalDamage ?? 0;
            int target = turn?.targetScore ?? _gm.CurrentRun.GetCurrentTargetScore();
            SetText(turnDamageText, $"Hasar: {damage}/{target}");

            if (turnDamageText != null)
            {
                turnDamageText.color = damage >= target ? Color.green : new Color(0.96f, 0.78f, 0.26f);
            }
        }

        private void UpdatePhase(GamePhase phase)
        {
            string phaseName = phase switch
            {
                GamePhase.MarketPhase => "Market Fazı",
                GamePhase.BuffManagement => "Buff Yönetimi",
                GamePhase.RollPhase => "Atış Fazı",
                GamePhase.TurnEnd => "Tur Sonu",
                GamePhase.RunOver => "Run Bitti",
                _ => ""
            };
            SetText(phaseText, phaseName);
        }

        private void SetText(TextMeshProUGUI tmp, string text)
        {
            if (tmp != null) tmp.text = text;
        }
    }
}
