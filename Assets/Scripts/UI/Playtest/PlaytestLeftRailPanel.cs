using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using MistikKiraathane.Core;

namespace MistikKiraathane.UI
{
    internal enum GameScreen { Roll, Market, Inventory, GlobalPassive, DiceShop, Help }

    internal class PlaytestLeftRailPanel
    {
        private TextMeshProUGUI _turnPhaseText;
        private TextMeshProUGUI _outcomeText;
        private TextMeshProUGUI _hpText;
        private TextMeshProUGUI _apText;
        private TextMeshProUGUI _goldText;
        private TextMeshProUGUI _damageText;
        private TextMeshProUGUI _bossText;
        private Button _enterRollBtn;
        private Button _endTurnBtn;
        private Button _passTurnBtn;
        private Image[] _navImages;
        private readonly GameScreen[] _navScreens = {
            GameScreen.Roll, GameScreen.Market, GameScreen.Inventory,
            GameScreen.GlobalPassive, GameScreen.DiceShop, GameScreen.Help
        };
        private GameManager _gm;

        internal void Build(Transform parent, GameManager gm,
            Action<GameScreen> onSwitch,
            Action onEnterRoll, Action onEndTurn, Action onPassTurn,
            Action onNewRun, Action onStartBoss)
        {
            _gm = gm;

            // Nav bar at bottom (fixed 192px)
            var navBar = PlaytestUIHelpers.CreateRegion("NavBar", parent,
                new Vector2(0f, 0f), new Vector2(1f, 0f),
                new Vector2(0f, 0f), new Vector2(0f, 192f),
                new Color(0.04f, 0.04f, 0.10f, 1f));
            var navVLG = navBar.AddComponent<VerticalLayoutGroup>();
            navVLG.padding = new RectOffset(3, 3, 3, 3);
            navVLG.spacing = 3f;
            navVLG.childControlWidth    = true;
            navVLG.childControlHeight   = false;
            navVLG.childForceExpandWidth  = true;
            navVLG.childForceExpandHeight = false;

            string[] navLabels = { "OYUN", "MARKET", "ENVANTER", "GLOBAL PASİF", "ZAR MARKETİ", "YARDIM" };
            _navImages = new Image[6];
            for (int i = 0; i < 6; i++)
            {
                int ci = i;
                _navImages[i] = AddNavBtn(navBar.transform, navLabels[i],
                    () => onSwitch(_navScreens[ci]), 28f);
            }

            // Stats + controls area (fills above nav bar)
            var statsArea = PlaytestUIHelpers.CreateRegion("StatsArea", parent,
                new Vector2(0f, 0f), new Vector2(1f, 1f),
                new Vector2(0f, 194f), new Vector2(0f, 0f),
                new Color(0f, 0f, 0f, 0f));
            var statsVLG = statsArea.AddComponent<VerticalLayoutGroup>();
            statsVLG.padding = new RectOffset(4, 4, 6, 4);
            statsVLG.spacing = 3f;
            statsVLG.childControlWidth    = true;
            statsVLG.childControlHeight   = false;
            statsVLG.childForceExpandWidth  = true;
            statsVLG.childForceExpandHeight = false;

            // Title
            AddStatLabel(statsArea.transform, "MİSTİK\nKIRAATHANE", PlaytestUIStyles.FontTitle,
                Color.yellow, 46f, bold: true);
            AddDivider(statsArea.transform);

            // Turn + Phase
            _turnPhaseText = AddStatLabel(statsArea.transform, "— beklemede —",
                PlaytestUIStyles.FontNormal, new Color(0.6f, 0.8f, 1f), 48f);
            _turnPhaseText.richText = true;

            // Outcome
            _outcomeText = AddStatLabel(statsArea.transform, "", PlaytestUIStyles.FontSmall,
                Color.gray, 22f);
            _outcomeText.richText = true;
            AddDivider(statsArea.transform);

            // HP
            _hpText = AddStatLabel(statsArea.transform, "❤  —", PlaytestUIStyles.FontStat,
                new Color(1f, 0.4f, 0.4f), 34f, bold: true);
            _hpText.richText = true;

            // AP
            _apText = AddStatLabel(statsArea.transform, "AP  — / —", PlaytestUIStyles.FontSmall,
                new Color(0.5f, 1f, 0.87f), 28f);
            _apText.richText = true;

            // Gold
            _goldText = AddStatLabel(statsArea.transform, "◆  —g", PlaytestUIStyles.FontStat,
                new Color(1f, 0.85f, 0f), 34f, bold: true);

            // Damage bar
            _damageText = AddStatLabel(statsArea.transform, "[░░░░░░░░] 0/0",
                PlaytestUIStyles.FontSmall, Color.white, 28f);
            _damageText.richText = true;

            // Boss
            _bossText = AddStatLabel(statsArea.transform, "", PlaytestUIStyles.FontSmall,
                new Color(1f, 0.55f, 0.2f), 28f);
            _bossText.richText = true;
            AddDivider(statsArea.transform);

            // Control buttons
            _enterRollBtn = AddCtrlBtn(statsArea.transform, "▶ ATIS FAZI",
                onEnterRoll, PlaytestUIStyles.BtnEnterRoll, 38f);
            _endTurnBtn   = AddCtrlBtn(statsArea.transform, "✓ TUR BİTİR",
                onEndTurn, PlaytestUIStyles.BtnEndTurn, 38f);
            _passTurnBtn  = AddCtrlBtn(statsArea.transform, "⊘ GEÇ",
                onPassTurn, PlaytestUIStyles.BtnPassTurn, 30f);
            AddCtrlBtn(statsArea.transform, "↺ YENİ RUN",
                onNewRun, PlaytestUIStyles.BtnNewRun, 30f);
            AddCtrlBtn(statsArea.transform, "★ PATRON BAŞLAT",
                onStartBoss, PlaytestUIStyles.BtnStartBoss, 30f);
        }

        internal void Refresh(bool lastHit, int lastDmg, int lastTgt, int lastTurnN)
        {
            var run      = _gm?.CurrentRun;
            var phase    = _gm?.turnManager?.CurrentPhase;
            bool active  = run?.isRunActive == true;
            bool boss    = _gm?.bossManager?.IsBossActive == true;
            bool inRoll  = phase == GamePhase.RollPhase && active;
            bool inMkt   = phase == GamePhase.MarketPhase && active;

            // Turn + phase
            if (_turnPhaseText != null)
            {
                if (!active)
                {
                    _turnPhaseText.text  = "<size=80%>— beklemede —\n[ YENİ RUN ] ile başla</size>";
                    _turnPhaseText.color = new Color(0.5f, 0.5f, 0.5f);
                }
                else
                {
                    bool isBossTurn = GameConstants.IsBossTurn(run.currentTurn);
                    string turnMark = isBossTurn ? " <color=#FF7700>★</color>" : "";
                    string phaseStr = boss   ? "<color=#FF7700>PATRON TURU</color>"
                                   : inRoll  ? "<color=#44FF88>ATIS FAZI</color>"
                                   : inMkt   ? "<color=#FFD700>MARKET FAZI</color>"
                                   : phase.ToString();
                    _turnPhaseText.text  = $"<b>T{run.currentTurn}{turnMark}</b>\n{phaseStr}";
                    _turnPhaseText.color = Color.white;
                }
            }

            // Outcome (market phase only, after turn 1)
            if (_outcomeText != null)
            {
                if (inMkt && lastTurnN > 0)
                {
                    string col = lastHit ? PlaytestUIStyles.HexSuccess : PlaytestUIStyles.HexHP;
                    string sym = lastHit ? "✓" : "✗";
                    string word = lastHit ? "BAŞARILI" : "KAÇIRDI";
                    _outcomeText.text = $"<color={col}>{sym} T{lastTurnN} {word} — {lastDmg}/{lastTgt}</color>";
                }
                else
                    _outcomeText.text = "";
            }

            // HP
            if (_hpText != null)
            {
                if (run == null) { _hpText.text = "❤  —"; return; }
                bool urgent = run.health <= 1;
                _hpText.text  = urgent ? $"<b>❤  {run.health} ⚠</b>" : $"❤  {run.health}";
                _hpText.color = urgent ? new Color(1f, 0.25f, 0.25f) : new Color(1f, 0.45f, 0.45f);
            }

            // AP
            if (_apText != null && run != null)
            {
                string bar = BuildBar(run.currentAP, run.maxAP, 7);
                _apText.text = $"<color={PlaytestUIStyles.HexAP}>AP {run.currentAP}/{run.maxAP}  {bar}</color>";
            }

            // Gold
            if (_goldText != null && run != null)
                _goldText.text = $"◆  {run.gold}g";

            // Damage progress
            if (_damageText != null && run != null)
            {
                int dmg = _gm?.turnManager?.CurrentTurnState?.totalDamage ?? 0;
                int tgt = run.GetCurrentTargetScore();
                bool hit = dmg >= tgt;
                string bar = BuildBar(dmg, tgt, 8);
                string lbl = hit ? $"<color={PlaytestUIStyles.HexSuccess}>✓{dmg}</color>" : $"{dmg}/{tgt}";
                _damageText.text  = $"{bar}  {lbl}";
                _damageText.color = hit ? new Color(0.3f, 1f, 0.6f) : Color.white;
            }

            // Boss warning / boss HP
            if (_bossText != null)
            {
                if (boss && run != null)
                {
                    int bHP  = run.currentBoss?.currentHP ?? 0;
                    int bMax = run.currentBoss?.bossData?.maxHP ?? 80;
                    string bar = BuildBar(bHP, bMax, 7);
                    _bossText.text = $"★ PATRON\n{bar} {bHP}/{bMax}";
                }
                else if (active && run != null && GameConstants.IsBossTurn(run.currentTurn + 1))
                {
                    _bossText.text = $"<color={PlaytestUIStyles.HexBossWarn}>⚠ T{run.currentTurn + 1} PATRON!</color>";
                }
                else
                    _bossText.text = "";
            }

            // Button interactability
            if (_enterRollBtn != null) _enterRollBtn.interactable = inMkt;
            if (_endTurnBtn   != null) _endTurnBtn.interactable   = inRoll;
            if (_passTurnBtn  != null) _passTurnBtn.interactable  = inRoll;
        }

        internal void SetActiveScreen(GameScreen screen)
        {
            if (_navImages == null) return;
            for (int i = 0; i < _navImages.Length; i++)
            {
                if (_navImages[i] != null)
                    _navImages[i].color = _navScreens[i] == screen
                        ? PlaytestUIStyles.BtnNavActive
                        : PlaytestUIStyles.BtnNavInactive;
            }
        }

        private static string BuildBar(int val, int max, int w)
        {
            if (max <= 0) return "[" + new string('░', w) + "]";
            int f = Mathf.Clamp(val * w / max, 0, w);
            return "[" + new string('█', f) + new string('░', w - f) + "]";
        }

        private static TextMeshProUGUI AddStatLabel(Transform parent, string text,
            float size, Color color, float height, bool bold = false)
        {
            var go = new GameObject("SL");
            go.transform.SetParent(parent, false);
            var t = go.AddComponent<TextMeshProUGUI>();
            t.text          = bold ? $"<b>{text}</b>" : text;
            t.fontSize      = size;
            t.color         = color;
            t.richText      = true;
            t.raycastTarget = false;
            t.alignment     = TextAlignmentOptions.Left;
            var le = go.AddComponent<LayoutElement>();
            le.preferredHeight = height;
            le.minHeight       = height;
            return t;
        }

        private static void AddDivider(Transform parent)
        {
            var go = new GameObject("Div");
            go.transform.SetParent(parent, false);
            go.AddComponent<Image>().color = new Color(0.25f, 0.25f, 0.40f, 0.6f);
            var le = go.AddComponent<LayoutElement>();
            le.preferredHeight = 1f;
            le.minHeight       = 1f;
        }

        private static Button AddCtrlBtn(Transform parent, string label, Action onClick,
            Color bg, float height)
        {
            var go = new GameObject("CB");
            go.transform.SetParent(parent, false);
            go.AddComponent<Image>().color = bg;
            var btn = go.AddComponent<Button>();
            btn.onClick.AddListener(() => onClick?.Invoke());
            var le = go.AddComponent<LayoutElement>();
            le.preferredHeight = height;
            le.minHeight       = height;
            PlaytestUIHelpers.AttachBtnLabel(go.transform, label, PlaytestUIStyles.FontSmall);
            return btn;
        }

        private static Image AddNavBtn(Transform parent, string label, Action onClick, float height)
        {
            var go = new GameObject("NB_" + label);
            go.transform.SetParent(parent, false);
            var img = go.AddComponent<Image>();
            img.color = PlaytestUIStyles.BtnNavInactive;
            var btn = go.AddComponent<Button>();
            btn.onClick.AddListener(() => onClick?.Invoke());
            var le = go.AddComponent<LayoutElement>();
            le.preferredHeight = height;
            le.minHeight       = height;
            PlaytestUIHelpers.AttachBtnLabel(go.transform, label, PlaytestUIStyles.FontMicro);
            return img;
        }
    }
}
