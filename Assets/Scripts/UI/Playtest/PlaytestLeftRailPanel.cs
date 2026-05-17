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
        // Phase badge
        private TextMeshProUGUI _phaseBadgeText;
        private Image           _phaseBadgeImage;

        // Turn / target cluster
        private TextMeshProUGUI _turnText;
        private TextMeshProUGUI _targetText;

        // Resource rows
        private TextMeshProUGUI _hpValue;
        private TextMeshProUGUI _apValue;
        private TextMeshProUGUI _goldValue;

        // Damage progress
        private TextMeshProUGUI _damageLabel;
        private Image           _damageFill;

        // Boss banner
        private GameObject      _bossBanner;
        private TextMeshProUGUI _bossText;
        private Image           _bossBannerFill;

        // Outcome line
        private TextMeshProUGUI _outcomeText;

        // Buttons
        private Button _enterRollBtn;
        private Button _endTurnBtn;
        private Button _passTurnBtn;

        // Nav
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

            // ── Nav bar (bottom, fixed 198px) ──────────────────────────────
            var navBar = PlaytestUIHelpers.CreateRegion("NavBar", parent,
                new Vector2(0f, 0f), new Vector2(1f, 0f),
                new Vector2(0f, 0f), new Vector2(0f, 198f),
                new Color(0.04f, 0.03f, 0.10f, 1f));
            var navVLG = navBar.AddComponent<VerticalLayoutGroup>();
            navVLG.padding = new RectOffset(4, 4, 4, 4);
            navVLG.spacing = 3f;
            navVLG.childControlWidth    = true;
            navVLG.childControlHeight   = false;
            navVLG.childForceExpandWidth  = true;
            navVLG.childForceExpandHeight = false;

            string[] navLabels  = { "OYUN", "MARKET", "ENVANTER", "GLOBAL PASİF", "ZAR MARKETİ", "YARDIM" };
            _navImages = new Image[6];
            for (int i = 0; i < 6; i++)
            {
                int ci = i;
                _navImages[i] = AddNavBtn(navBar.transform, navLabels[i],
                    () => onSwitch(_navScreens[ci]));
            }

            // ── HUD area (fills above nav bar) ─────────────────────────────
            var hud = PlaytestUIHelpers.CreateRegion("HUD", parent,
                new Vector2(0f, 0f), new Vector2(1f, 1f),
                new Vector2(0f, 202f), new Vector2(0f, 0f),
                new Color(0f, 0f, 0f, 0f));
            var hudVLG = hud.AddComponent<VerticalLayoutGroup>();
            hudVLG.padding = new RectOffset(6, 6, 8, 4);
            hudVLG.spacing = 5f;
            hudVLG.childControlWidth    = true;
            hudVLG.childControlHeight   = false;
            hudVLG.childForceExpandWidth  = true;
            hudVLG.childForceExpandHeight = false;

            // ── Title ──────────────────────────────────────────────────────
            var titleGo = new GameObject("Title");
            titleGo.transform.SetParent(hud.transform, false);
            var titleT = titleGo.AddComponent<TextMeshProUGUI>();
            titleT.text      = "<b>MİSTİK\nKIRAATHANE</b>";
            titleT.fontSize  = PlaytestUIStyles.FontTitle;
            titleT.color     = new Color(0.85f, 0.75f, 1f, 1f);
            titleT.richText  = true;
            titleT.raycastTarget = false;
            titleT.alignment = TextAlignmentOptions.Center;
            var titleLE = titleGo.AddComponent<LayoutElement>();
            titleLE.preferredHeight = 44f;
            titleLE.minHeight       = 44f;

            PlaytestUIHelpers.CreateDivider(hud.transform);

            // ── Phase badge ────────────────────────────────────────────────
            var phaseBadgeGo = new GameObject("PhaseBadge");
            phaseBadgeGo.transform.SetParent(hud.transform, false);
            _phaseBadgeImage = phaseBadgeGo.AddComponent<Image>();
            _phaseBadgeImage.color = PlaytestUIStyles.BadgeRoll;
            var pbLE = phaseBadgeGo.AddComponent<LayoutElement>();
            pbLE.preferredHeight = 30f;
            pbLE.minHeight       = 30f;
            var pbHLG = phaseBadgeGo.AddComponent<HorizontalLayoutGroup>();
            pbHLG.padding = new RectOffset(6, 6, 4, 4);
            pbHLG.childControlWidth  = true;
            pbHLG.childControlHeight = true;
            pbHLG.childForceExpandWidth  = true;
            pbHLG.childForceExpandHeight = true;
            var pbTGo = new GameObject("T");
            pbTGo.transform.SetParent(phaseBadgeGo.transform, false);
            _phaseBadgeText = pbTGo.AddComponent<TextMeshProUGUI>();
            _phaseBadgeText.text      = "BEKLEMEDE";
            _phaseBadgeText.fontSize  = PlaytestUIStyles.FontSmall;
            _phaseBadgeText.color     = Color.white;
            _phaseBadgeText.fontStyle = FontStyles.Bold;
            _phaseBadgeText.alignment = TextAlignmentOptions.Center;
            _phaseBadgeText.raycastTarget = false;

            // ── Turn / Target row ──────────────────────────────────────────
            var turnRow = new GameObject("TurnRow");
            turnRow.transform.SetParent(hud.transform, false);
            var trHLG = turnRow.AddComponent<HorizontalLayoutGroup>();
            trHLG.spacing = 4f;
            trHLG.padding = new RectOffset(0, 0, 0, 0);
            trHLG.childControlWidth    = false;
            trHLG.childControlHeight   = true;
            trHLG.childForceExpandWidth  = false;
            trHLG.childForceExpandHeight = true;
            var trLE = turnRow.AddComponent<LayoutElement>();
            trLE.preferredHeight = 30f;
            trLE.minHeight       = 30f;

            var turnGo = new GameObject("Turn");
            turnGo.transform.SetParent(turnRow.transform, false);
            _turnText = turnGo.AddComponent<TextMeshProUGUI>();
            _turnText.text      = "TUR —";
            _turnText.fontSize  = PlaytestUIStyles.FontStat;
            _turnText.color     = PlaytestUIStyles.TextPrimary;
            _turnText.fontStyle = FontStyles.Bold;
            _turnText.richText  = true;
            _turnText.raycastTarget = false;
            var turnLe = turnGo.AddComponent<LayoutElement>();
            turnLe.flexibleWidth = 1f;

            var tgtGo = new GameObject("Target");
            tgtGo.transform.SetParent(turnRow.transform, false);
            _targetText = tgtGo.AddComponent<TextMeshProUGUI>();
            _targetText.text      = "Hdf —";
            _targetText.fontSize  = PlaytestUIStyles.FontSmall;
            _targetText.color     = PlaytestUIStyles.TextSecondary;
            _targetText.richText  = true;
            _targetText.raycastTarget = false;
            _targetText.alignment = TextAlignmentOptions.MidlineRight;
            var tgtLE = tgtGo.AddComponent<LayoutElement>();
            tgtLE.preferredWidth = 54f;
            tgtLE.minWidth       = 54f;

            PlaytestUIHelpers.CreateDivider(hud.transform);

            // ── HP resource row ────────────────────────────────────────────
            _hpValue = PlaytestUIHelpers.CreateResourceRow(hud.transform,
                "❤", "—", "CAN", PlaytestUIStyles.ColHP, 20f);

            // ── AP resource row ────────────────────────────────────────────
            _apValue = PlaytestUIHelpers.CreateResourceRow(hud.transform,
                "⬡", "— / —", "AKSİYON", PlaytestUIStyles.ColAP, 17f);

            // ── Gold resource row ──────────────────────────────────────────
            _goldValue = PlaytestUIHelpers.CreateResourceRow(hud.transform,
                "◆", "—g", "ALTIN", PlaytestUIStyles.ColGold, 20f);

            PlaytestUIHelpers.CreateDivider(hud.transform);

            // ── Damage progress label ──────────────────────────────────────
            var dmgLblGo = new GameObject("DmgLbl");
            dmgLblGo.transform.SetParent(hud.transform, false);
            _damageLabel = dmgLblGo.AddComponent<TextMeshProUGUI>();
            _damageLabel.text      = "HASAR  0 / 0";
            _damageLabel.fontSize  = PlaytestUIStyles.FontMicro;
            _damageLabel.color     = PlaytestUIStyles.TextSecondary;
            _damageLabel.richText  = true;
            _damageLabel.raycastTarget = false;
            var dmgLblLE = dmgLblGo.AddComponent<LayoutElement>();
            dmgLblLE.preferredHeight = 16f;
            dmgLblLE.minHeight       = 16f;

            // Damage progress bar
            var (_, dmgFill) = PlaytestUIHelpers.CreateProgressBar(hud.transform,
                new Color(0.12f, 0.12f, 0.22f, 1f),
                PlaytestUIStyles.ColDamage, 12f);
            _damageFill = dmgFill;

            // ── Outcome line ───────────────────────────────────────────────
            var outcomeGo = new GameObject("Outcome");
            outcomeGo.transform.SetParent(hud.transform, false);
            _outcomeText = outcomeGo.AddComponent<TextMeshProUGUI>();
            _outcomeText.text      = "";
            _outcomeText.fontSize  = PlaytestUIStyles.FontMicro;
            _outcomeText.color     = PlaytestUIStyles.TextSecondary;
            _outcomeText.richText  = true;
            _outcomeText.raycastTarget = false;
            _outcomeText.alignment = TextAlignmentOptions.Center;
            var outLE = outcomeGo.AddComponent<LayoutElement>();
            outLE.preferredHeight = 18f;
            outLE.minHeight       = 18f;

            // ── Boss banner (hidden until boss turn) ───────────────────────
            _bossBanner = new GameObject("BossBanner");
            _bossBanner.transform.SetParent(hud.transform, false);
            var bbImg = _bossBanner.AddComponent<Image>();
            bbImg.color = PlaytestUIStyles.BgBossCard;
            var bbLE = _bossBanner.AddComponent<LayoutElement>();
            bbLE.preferredHeight = 44f;
            bbLE.minHeight       = 44f;
            var bbVLG = _bossBanner.AddComponent<VerticalLayoutGroup>();
            bbVLG.padding = new RectOffset(6, 6, 4, 4);
            bbVLG.spacing = 2f;
            bbVLG.childControlWidth    = true;
            bbVLG.childControlHeight   = true;
            bbVLG.childForceExpandWidth  = true;
            bbVLG.childForceExpandHeight = false;

            var bossLbl = new GameObject("BossLbl");
            bossLbl.transform.SetParent(_bossBanner.transform, false);
            var bossLblT = bossLbl.AddComponent<TextMeshProUGUI>();
            bossLblT.text      = "★  PATRON TURU";
            bossLblT.fontSize  = PlaytestUIStyles.FontSmall;
            bossLblT.color     = PlaytestUIStyles.ColBoss;
            bossLblT.fontStyle = FontStyles.Bold;
            bossLblT.alignment = TextAlignmentOptions.Center;
            bossLblT.raycastTarget = false;

            var bossValGo = new GameObject("BossVal");
            bossValGo.transform.SetParent(_bossBanner.transform, false);
            _bossText = bossValGo.AddComponent<TextMeshProUGUI>();
            _bossText.text      = "";
            _bossText.fontSize  = PlaytestUIStyles.FontMicro;
            _bossText.color     = PlaytestUIStyles.TextSecondary;
            _bossText.alignment = TextAlignmentOptions.Center;
            _bossText.raycastTarget = false;

            var (_, bossFill) = PlaytestUIHelpers.CreateProgressBar(_bossBanner.transform,
                new Color(0.25f, 0.06f, 0.06f, 1f), PlaytestUIStyles.ColBoss, 8f);
            _bossBannerFill = bossFill;
            _bossBanner.SetActive(false);

            PlaytestUIHelpers.CreateDivider(hud.transform);

            // ── Action buttons ─────────────────────────────────────────────
            _enterRollBtn = PlaytestUIHelpers.CreateActionButton(hud.transform,
                "▶  ATIŞ FAZINA GEÇ", onEnterRoll, PlaytestUIStyles.BtnSuccess, 36f, 14f);
            _endTurnBtn = PlaytestUIHelpers.CreateActionButton(hud.transform,
                "✓  TUR BİTİR", onEndTurn, PlaytestUIStyles.BtnDanger, 36f, 14f);
            _passTurnBtn = PlaytestUIHelpers.CreateActionButton(hud.transform,
                "⊘  GEÇ", onPassTurn, PlaytestUIStyles.BtnWarning, 28f, 13f);
            PlaytestUIHelpers.CreateActionButton(hud.transform,
                "↺  YENİ RUN", onNewRun, PlaytestUIStyles.BtnMuted, 28f, 13f);
            PlaytestUIHelpers.CreateActionButton(hud.transform,
                "★  PATRON BAŞLAT", onStartBoss, PlaytestUIStyles.BtnBoss, 28f, 13f);
        }

        internal void Refresh(bool lastHit, int lastDmg, int lastTgt, int lastTurnN)
        {
            var run   = _gm?.CurrentRun;
            var phase = _gm?.turnManager?.CurrentPhase;
            bool active = run?.isRunActive == true;
            bool boss   = _gm?.bossManager?.IsBossActive == true;
            bool inRoll = phase == GamePhase.RollPhase  && active;
            bool inMkt  = phase == GamePhase.MarketPhase && active;

            // ── Phase badge ────────────────────────────────────────────────
            if (_phaseBadgeText != null && _phaseBadgeImage != null)
            {
                if (!active)
                {
                    _phaseBadgeText.text   = "BEKLEMEDE";
                    _phaseBadgeImage.color = PlaytestUIStyles.BtnMuted;
                }
                else if (boss)
                {
                    _phaseBadgeText.text   = "★  PATRON TURU";
                    _phaseBadgeImage.color = PlaytestUIStyles.BadgeBoss;
                }
                else if (inRoll)
                {
                    _phaseBadgeText.text   = "▶  ATIŞ FAZI";
                    _phaseBadgeImage.color = PlaytestUIStyles.BadgeRoll;
                }
                else
                {
                    _phaseBadgeText.text   = "◆  MARKET FAZI";
                    _phaseBadgeImage.color = PlaytestUIStyles.BadgeMarket;
                }
            }

            // ── Turn / Target ──────────────────────────────────────────────
            if (_turnText != null)
            {
                bool isBoss = active && GameConstants.IsBossTurn(run.currentTurn);
                string bossTag = isBoss ? $"  <color={PlaytestUIStyles.HexBoss}>★</color>" : "";
                _turnText.text = active ? $"TUR {run.currentTurn}{bossTag}" : "TUR —";
            }
            if (_targetText != null && run != null && active)
            {
                int tgt = run.GetCurrentTargetScore();
                _targetText.text  = $"<color={PlaytestUIStyles.HexMuted}>Hdf </color><b>{tgt}</b>";
            }

            // ── HP ─────────────────────────────────────────────────────────
            if (_hpValue != null)
            {
                if (!active || run == null) { _hpValue.text = "—"; }
                else
                {
                    bool urgent = run.health <= 1;
                    _hpValue.text  = urgent ? $"<b>{run.health} !</b>" : $"{run.health}";
                    _hpValue.color = urgent ? new Color(1f, 0.2f, 0.2f) : PlaytestUIStyles.ColHP;
                }
            }

            // ── AP ─────────────────────────────────────────────────────────
            if (_apValue != null && run != null && active)
                _apValue.text = $"{run.currentAP} / {run.maxAP}";

            // ── Gold ───────────────────────────────────────────────────────
            if (_goldValue != null && run != null && active)
                _goldValue.text = $"{run.gold}g";

            // ── Damage progress ────────────────────────────────────────────
            if (run != null && active)
            {
                int dmg = _gm?.turnManager?.CurrentTurnState?.totalDamage ?? 0;
                int tgt = run.GetCurrentTargetScore();
                bool hit = dmg >= tgt && tgt > 0;
                if (_damageLabel != null)
                {
                    string lbl = hit
                        ? $"<color={PlaytestUIStyles.HexSuccess}>✓ HASAR  {dmg} / {tgt}</color>"
                        : $"<color={PlaytestUIStyles.HexMuted}>HASAR</color>  <b>{dmg}</b> / {tgt}";
                    _damageLabel.text = lbl;
                }
                if (_damageFill != null)
                {
                    float pct = tgt > 0 ? Mathf.Clamp01((float)dmg / tgt) : 0f;
                    _damageFill.fillAmount = pct;
                    _damageFill.color      = hit ? PlaytestUIStyles.ColSuccess : PlaytestUIStyles.ColDamage;
                }
            }

            // ── Outcome line ───────────────────────────────────────────────
            if (_outcomeText != null)
            {
                if (inMkt && lastTurnN > 0)
                {
                    string col = lastHit ? PlaytestUIStyles.HexSuccess : PlaytestUIStyles.HexBoss;
                    string sym = lastHit ? "✓" : "✗";
                    string word = lastHit ? "BAŞARILI" : "KAÇIRDI";
                    _outcomeText.text = $"<color={col}>{sym} T{lastTurnN} {word}  {lastDmg}/{lastTgt}</color>";
                }
                else
                    _outcomeText.text = "";
            }

            // ── Boss banner ────────────────────────────────────────────────
            if (_bossBanner != null)
            {
                bool showBoss = boss && run != null;
                _bossBanner.SetActive(showBoss);
                if (showBoss)
                {
                    int bHP  = run.currentBoss?.currentHP ?? 0;
                    int bMax = run.currentBoss?.bossData?.maxHP ?? 80;
                    if (_bossText != null)
                        _bossText.text = $"{bHP} / {bMax} HP";
                    if (_bossBannerFill != null)
                        _bossBannerFill.fillAmount = bMax > 0 ? Mathf.Clamp01((float)bHP / bMax) : 0f;
                }
            }

            // ── Button states ──────────────────────────────────────────────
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

        private static Image AddNavBtn(Transform parent, string label, Action onClick)
        {
            var go = new GameObject("NB_" + label);
            go.transform.SetParent(parent, false);
            var img = go.AddComponent<Image>();
            img.color = PlaytestUIStyles.BtnNavInactive;
            var btn = go.AddComponent<Button>();
            btn.onClick.AddListener(() => onClick?.Invoke());
            var le = go.AddComponent<LayoutElement>();
            le.preferredHeight = 28f;
            le.minHeight       = 28f;
            PlaytestUIHelpers.AttachBtnLabel(go.transform, label, PlaytestUIStyles.FontMicro);
            return img;
        }
    }
}
