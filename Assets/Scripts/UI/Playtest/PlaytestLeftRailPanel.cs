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

            // ── Nav bar (bottom-anchored, fixed 204px) ─────────────────────
            // Has a 2px BorderAccent top separator line.
            var navBar = PlaytestUIHelpers.CreateRegion("NavBar", parent,
                new Vector2(0f, 0f), new Vector2(1f, 0f),
                new Vector2(0f, 0f), new Vector2(0f, 204f),
                PlaytestUIStyles.BgRail);

            // 2px BorderAccent top separator line
            var navTopLine = PlaytestUIHelpers.CreateRegion("NavTopLine", navBar.transform,
                new Vector2(0f, 1f), new Vector2(1f, 1f),
                new Vector2(0f, -2f), new Vector2(0f, 0f),
                PlaytestUIStyles.BorderAccent);

            var navVLG = navBar.AddComponent<VerticalLayoutGroup>();
            navVLG.padding = new RectOffset(4, 4, 6, 4); // top pad 6 to clear accent line
            navVLG.spacing = 3f;
            navVLG.childControlWidth    = true;
            navVLG.childControlHeight   = false;
            navVLG.childForceExpandWidth  = true;
            navVLG.childForceExpandHeight = false;

            string[] navLabels  = { "PLAY", "MARKET", "INVENTORY", "PASSIVES", "DICE SHOP", "HELP" };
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
                new Vector2(0f, 208f), new Vector2(0f, 0f),
                new Color(0f, 0f, 0f, 0f));
            var hudVLG = hud.AddComponent<VerticalLayoutGroup>();
            hudVLG.padding = new RectOffset(0, 0, 0, 0);
            hudVLG.spacing = 0f;
            hudVLG.childControlWidth    = true;
            hudVLG.childControlHeight   = false;
            hudVLG.childForceExpandWidth  = true;
            hudVLG.childForceExpandHeight = false;

            // ── ZONE 1: Identity (BgHeader, 80px, BorderNormal bottom) ─────
            var identityZone = new GameObject("IdentityZone");
            identityZone.transform.SetParent(hud.transform, false);
            identityZone.AddComponent<Image>().color = PlaytestUIStyles.BgHeader;
            var identityLE = identityZone.AddComponent<LayoutElement>();
            identityLE.preferredHeight = 80f;
            identityLE.minHeight       = 80f;
            var identityVLG = identityZone.AddComponent<VerticalLayoutGroup>();
            identityVLG.padding = new RectOffset(6, 6, 8, 6);
            identityVLG.spacing = 4f;
            identityVLG.childControlWidth    = true;
            identityVLG.childControlHeight   = false;
            identityVLG.childForceExpandWidth  = true;
            identityVLG.childForceExpandHeight = false;

            // Title: OVER ROLL in TextHeader color
            var titleGo = new GameObject("Title");
            titleGo.transform.SetParent(identityZone.transform, false);
            var titleT = titleGo.AddComponent<TextMeshProUGUI>();
            titleT.text      = "<b>OVER\nROLL</b>";
            titleT.fontSize  = PlaytestUIStyles.FontTitle;
            titleT.color     = PlaytestUIStyles.TextHeader;
            titleT.richText  = true;
            titleT.raycastTarget = false;
            titleT.alignment = TextAlignmentOptions.Center;
            var titleLE = titleGo.AddComponent<LayoutElement>();
            titleLE.preferredHeight = 40f;
            titleLE.minHeight       = 40f;

            // Phase badge inside identity zone
            var phaseBadgeGo = new GameObject("PhaseBadge");
            phaseBadgeGo.transform.SetParent(identityZone.transform, false);
            _phaseBadgeImage = phaseBadgeGo.AddComponent<Image>();
            _phaseBadgeImage.color = PlaytestUIStyles.BadgeRoll;
            var pbLE = phaseBadgeGo.AddComponent<LayoutElement>();
            pbLE.preferredHeight = 24f;
            pbLE.minHeight       = 24f;
            var pbHLG = phaseBadgeGo.AddComponent<HorizontalLayoutGroup>();
            pbHLG.padding = new RectOffset(6, 6, 3, 3);
            pbHLG.childControlWidth  = true;
            pbHLG.childControlHeight = true;
            pbHLG.childForceExpandWidth  = true;
            pbHLG.childForceExpandHeight = true;
            var pbTGo = new GameObject("T");
            pbTGo.transform.SetParent(phaseBadgeGo.transform, false);
            _phaseBadgeText = pbTGo.AddComponent<TextMeshProUGUI>();
            _phaseBadgeText.text      = "STANDBY";
            _phaseBadgeText.fontSize  = PlaytestUIStyles.FontSmall;
            _phaseBadgeText.color     = Color.white;
            _phaseBadgeText.fontStyle = FontStyles.Bold;
            _phaseBadgeText.alignment = TextAlignmentOptions.Center;
            _phaseBadgeText.raycastTarget = false;

            // DIVIDER 1: bottom border of identity zone (BorderNormal, 1px)
            PlaytestUIHelpers.CreateRegion("IdentityBottom", hud.transform,
                Vector2.zero, Vector2.zero, Vector2.zero, Vector2.zero,
                PlaytestUIStyles.BorderNormal);
            var div1 = new GameObject("Div1");
            div1.transform.SetParent(hud.transform, false);
            div1.AddComponent<Image>().color = PlaytestUIStyles.BorderNormal;
            var div1LE = div1.AddComponent<LayoutElement>();
            div1LE.preferredHeight = 1f;
            div1LE.minHeight       = 1f;

            // ── ZONE 2: Stats block (BgSurface, 78px) ─────────────────────
            var statsZone = new GameObject("StatsZone");
            statsZone.transform.SetParent(hud.transform, false);
            statsZone.AddComponent<Image>().color = PlaytestUIStyles.BgSurface;
            var statsLE = statsZone.AddComponent<LayoutElement>();
            statsLE.preferredHeight = 78f;
            statsLE.minHeight       = 78f;
            var statsVLG = statsZone.AddComponent<VerticalLayoutGroup>();
            statsVLG.padding = new RectOffset(8, 8, 8, 8);
            statsVLG.spacing = 3f;
            statsVLG.childControlWidth    = true;
            statsVLG.childControlHeight   = false;
            statsVLG.childForceExpandWidth  = true;
            statsVLG.childForceExpandHeight = false;

            // Turn / Target row
            var turnRow = new GameObject("TurnRow");
            turnRow.transform.SetParent(statsZone.transform, false);
            var trHLG = turnRow.AddComponent<HorizontalLayoutGroup>();
            trHLG.spacing = 4f;
            trHLG.padding = new RectOffset(0, 0, 0, 0);
            trHLG.childControlWidth    = false;
            trHLG.childControlHeight   = true;
            trHLG.childForceExpandWidth  = false;
            trHLG.childForceExpandHeight = true;
            var trLE = turnRow.AddComponent<LayoutElement>();
            trLE.preferredHeight = 20f;
            trLE.minHeight       = 20f;

            var turnGo = new GameObject("Turn");
            turnGo.transform.SetParent(turnRow.transform, false);
            _turnText = turnGo.AddComponent<TextMeshProUGUI>();
            _turnText.text      = "TURN —";
            _turnText.fontSize  = PlaytestUIStyles.FontSmall;
            _turnText.color     = PlaytestUIStyles.TextPrimary;
            _turnText.fontStyle = FontStyles.Bold;
            _turnText.richText  = true;
            _turnText.raycastTarget = false;
            var turnLe = turnGo.AddComponent<LayoutElement>();
            turnLe.flexibleWidth = 1f;

            var tgtGo = new GameObject("Target");
            tgtGo.transform.SetParent(turnRow.transform, false);
            _targetText = tgtGo.AddComponent<TextMeshProUGUI>();
            _targetText.text      = "TGT —";
            _targetText.fontSize  = PlaytestUIStyles.FontSmall;
            _targetText.color     = PlaytestUIStyles.TextSecondary;
            _targetText.richText  = true;
            _targetText.raycastTarget = false;
            _targetText.alignment = TextAlignmentOptions.MidlineRight;
            var tgtLE = tgtGo.AddComponent<LayoutElement>();
            tgtLE.preferredWidth = 54f;
            tgtLE.minWidth       = 54f;

            // HP row — label in TextSecondary, value in TextPrimary bold at FontTitle size
            _hpValue = BuildStatRow(statsZone.transform, "HP",
                PlaytestUIStyles.TextSecondary, PlaytestUIStyles.ColHP,
                PlaytestUIStyles.FontTitle);

            // Gold row — TextSecondary label, ColGold value at FontTitle size
            _goldValue = BuildStatRow(statsZone.transform, "GOLD",
                PlaytestUIStyles.TextSecondary, PlaytestUIStyles.ColGold,
                PlaytestUIStyles.FontTitle);

            // AP row — smaller
            _apValue = BuildStatRow(statsZone.transform, "AP",
                PlaytestUIStyles.TextSecondary, PlaytestUIStyles.ColAP,
                PlaytestUIStyles.FontSmall);

            // DIVIDER 2: below stats block
            var div2 = new GameObject("Div2");
            div2.transform.SetParent(hud.transform, false);
            div2.AddComponent<Image>().color = PlaytestUIStyles.BorderNormal;
            var div2LE = div2.AddComponent<LayoutElement>();
            div2LE.preferredHeight = 1f;
            div2LE.minHeight       = 1f;

            // ── Combat progress section ────────────────────────────────────
            var combatZone = new GameObject("CombatZone");
            combatZone.transform.SetParent(hud.transform, false);
            combatZone.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0f);
            var combatLE = combatZone.AddComponent<LayoutElement>();
            combatLE.preferredHeight = 56f;
            combatLE.minHeight       = 56f;
            var combatVLG = combatZone.AddComponent<VerticalLayoutGroup>();
            combatVLG.padding = new RectOffset(6, 6, 4, 4);
            combatVLG.spacing = 3f;
            combatVLG.childControlWidth    = true;
            combatVLG.childControlHeight   = false;
            combatVLG.childForceExpandWidth  = true;
            combatVLG.childForceExpandHeight = false;

            // Damage progress label
            var dmgLblGo = new GameObject("DmgLbl");
            dmgLblGo.transform.SetParent(combatZone.transform, false);
            _damageLabel = dmgLblGo.AddComponent<TextMeshProUGUI>();
            _damageLabel.text      = "DMG  0 / 0";
            _damageLabel.fontSize  = PlaytestUIStyles.FontMicro;
            _damageLabel.color     = PlaytestUIStyles.TextSecondary;
            _damageLabel.richText  = true;
            _damageLabel.raycastTarget = false;
            var dmgLblLE = dmgLblGo.AddComponent<LayoutElement>();
            dmgLblLE.preferredHeight = 16f;
            dmgLblLE.minHeight       = 16f;

            // Damage progress bar
            var (_, dmgFill) = PlaytestUIHelpers.CreateProgressBar(combatZone.transform,
                new Color(0.12f, 0.09f, 0.05f, 1f),
                PlaytestUIStyles.ColDamage, 12f);
            _damageFill = dmgFill;

            // Outcome line
            var outcomeGo = new GameObject("Outcome");
            outcomeGo.transform.SetParent(combatZone.transform, false);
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

            // Boss banner (hidden until boss turn)
            _bossBanner = new GameObject("BossBanner");
            _bossBanner.transform.SetParent(hud.transform, false);
            var bbImg = _bossBanner.AddComponent<Image>();
            bbImg.color = PlaytestUIStyles.BgHeader;
            var bbLE = _bossBanner.AddComponent<LayoutElement>();
            bbLE.preferredHeight = 52f;  // was 44
            bbLE.minHeight       = 52f;
            var bbVLG = _bossBanner.AddComponent<VerticalLayoutGroup>();
            bbVLG.padding = new RectOffset(6, 6, 4, 4);
            bbVLG.spacing = 2f;
            bbVLG.childControlWidth    = true;
            bbVLG.childControlHeight   = true;
            bbVLG.childForceExpandWidth  = true;
            bbVLG.childForceExpandHeight = false;
            // 2px BorderAccent border via outline image (use outline approach: parent border frame)
            // Simpler: set color to BorderAccent as a 2px thick outline — achieved via a wrapper
            var bbOutline = _bossBanner.GetComponent<Outline>() ?? _bossBanner.AddComponent<Outline>();
            bbOutline.effectColor    = PlaytestUIStyles.BorderAccent;
            bbOutline.effectDistance = new Vector2(2f, 2f);

            var bossLbl = new GameObject("BossLbl");
            bossLbl.transform.SetParent(_bossBanner.transform, false);
            var bossLblT = bossLbl.AddComponent<TextMeshProUGUI>();
            bossLblT.text      = "★  BOSS TURN";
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

            // ── Action group (BgCard, BorderNormal, minHeight 144px) ───────
            // Flex spacer BEFORE action group to push actions + nav to bottom
            PlaytestUIHelpers.AddFlexSpacer(hud.transform);

            var actionGroup = new GameObject("ActionGroup");
            actionGroup.transform.SetParent(hud.transform, false);
            actionGroup.AddComponent<Image>().color = PlaytestUIStyles.BgCard;
            var agLE = actionGroup.AddComponent<LayoutElement>();
            agLE.minHeight       = 144f;
            agLE.preferredHeight = 144f;
            var agVLG = actionGroup.AddComponent<VerticalLayoutGroup>();
            agVLG.padding = new RectOffset(6, 6, 6, 6);
            agVLG.spacing = 4f;
            agVLG.childControlWidth    = true;
            agVLG.childControlHeight   = false;
            agVLG.childForceExpandWidth  = true;
            agVLG.childForceExpandHeight = false;
            // BorderNormal 1px border via Outline
            var agOutline = actionGroup.AddComponent<Outline>();
            agOutline.effectColor    = PlaytestUIStyles.BorderNormal;
            agOutline.effectDistance = new Vector2(1f, 1f);

            _enterRollBtn = PlaytestUIHelpers.CreateActionButton(actionGroup.transform,
                "▶  START ROLL", onEnterRoll, PlaytestUIStyles.BtnSuccess, 36f, 14f);
            _endTurnBtn = PlaytestUIHelpers.CreateActionButton(actionGroup.transform,
                "✓  END TURN", onEndTurn, PlaytestUIStyles.BtnDanger, 36f, 14f);
            _passTurnBtn = PlaytestUIHelpers.CreateActionButton(actionGroup.transform,
                "⊘  SKIP", onPassTurn, PlaytestUIStyles.BtnWarning, 28f, 13f);
            PlaytestUIHelpers.CreateActionButton(actionGroup.transform,
                "↺  NEW RUN", onNewRun, PlaytestUIStyles.BtnMuted, 28f, 13f);
            PlaytestUIHelpers.CreateActionButton(actionGroup.transform,
                "★  FIGHT BOSS", onStartBoss, PlaytestUIStyles.BtnBoss, 28f, 13f);

            // DIVIDER 3: above nav bar (the BorderAccent line is already on navBar top)
            // The navBar's top 2px BorderAccent line serves as Divider 3.
        }

        // Build a two-column stat row: label (TextSecondary) + value (bold, sized)
        private static TextMeshProUGUI BuildStatRow(Transform parent,
            string label, Color labelColor, Color valueColor, float valueSize)
        {
            var row = new GameObject("StatRow_" + label);
            row.transform.SetParent(parent, false);
            var hlg = row.AddComponent<HorizontalLayoutGroup>();
            hlg.spacing = 4f;
            hlg.childControlWidth    = false;
            hlg.childControlHeight   = true;
            hlg.childForceExpandWidth  = false;
            hlg.childForceExpandHeight = true;
            var le = row.AddComponent<LayoutElement>();
            le.preferredHeight = valueSize + 4f;
            le.minHeight       = valueSize + 4f;

            var lblGo = new GameObject("Lbl");
            lblGo.transform.SetParent(row.transform, false);
            var lblT = lblGo.AddComponent<TextMeshProUGUI>();
            lblT.text      = label;
            lblT.fontSize  = PlaytestUIStyles.FontMicro;
            lblT.color     = labelColor;
            lblT.raycastTarget = false;
            lblT.alignment = TextAlignmentOptions.MidlineLeft;
            var lblLE = lblGo.AddComponent<LayoutElement>();
            lblLE.preferredWidth = 38f;
            lblLE.minWidth       = 38f;

            var valGo = new GameObject("Val");
            valGo.transform.SetParent(row.transform, false);
            var valT = valGo.AddComponent<TextMeshProUGUI>();
            valT.text      = "—";
            valT.fontSize  = valueSize;
            valT.color     = valueColor;
            valT.fontStyle = FontStyles.Bold;
            valT.raycastTarget = false;
            valT.alignment = TextAlignmentOptions.MidlineLeft;
            valGo.AddComponent<LayoutElement>().flexibleWidth = 1f;

            return valT;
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
                    _phaseBadgeText.text   = "STANDBY";
                    _phaseBadgeImage.color = PlaytestUIStyles.BtnMuted;
                }
                else if (boss)
                {
                    _phaseBadgeText.text   = "★  BOSS TURN";
                    _phaseBadgeImage.color = PlaytestUIStyles.BadgeBoss;
                }
                else if (inRoll)
                {
                    _phaseBadgeText.text   = "▶  ROLL PHASE";
                    _phaseBadgeImage.color = PlaytestUIStyles.BadgeRoll;
                }
                else
                {
                    _phaseBadgeText.text   = "◆  MARKET PHASE";
                    _phaseBadgeImage.color = PlaytestUIStyles.BadgeMarket;
                }
            }

            // ── Turn / Target ──────────────────────────────────────────────
            if (_turnText != null)
            {
                bool isBoss = active && GameConstants.IsBossTurn(run.currentTurn);
                string bossTag = isBoss ? $"  <color={PlaytestUIStyles.HexBoss}>★</color>" : "";
                _turnText.text = active ? $"TURN {run.currentTurn}{bossTag}" : "TURN —";
            }
            if (_targetText != null && run != null && active)
            {
                int tgt = run.GetCurrentTargetScore();
                _targetText.text  = $"<color={PlaytestUIStyles.HexMuted}>TGT </color><b>{tgt}</b>";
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
                        ? $"<color={PlaytestUIStyles.HexSuccess}>✓ DMG  {dmg} / {tgt}</color>"
                        : $"<color={PlaytestUIStyles.HexMuted}>DMG</color>  <b>{dmg}</b> / {tgt}";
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
                    string word = lastHit ? "HIT" : "MISS";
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
                if (_navImages[i] == null) continue;
                bool isActive = _navScreens[i] == screen;
                _navImages[i].color = isActive
                    ? PlaytestUIStyles.BtnNavActive
                    : PlaytestUIStyles.BtnNavInactive;

                // Update nav label text color
                var btnLabel = _navImages[i].transform.Find("T");
                if (btnLabel != null)
                {
                    var lbl = btnLabel.GetComponent<TextMeshProUGUI>();
                    if (lbl != null)
                        lbl.color = isActive
                            ? PlaytestUIStyles.TextHeader
                            : PlaytestUIStyles.TextSecondary;
                }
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
            // Set initial label color to inactive (TextSecondary)
            var t = go.transform.Find("T")?.GetComponent<TextMeshProUGUI>();
            if (t != null) t.color = PlaytestUIStyles.TextSecondary;
            return img;
        }
    }
}
