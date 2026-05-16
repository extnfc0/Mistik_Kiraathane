using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using MistikKiraathane.Core;

namespace MistikKiraathane.UI
{
    internal class PlaytestTurnControlsPanel
    {
        private Button _enterRollPhaseBtn;
        private Button _endTurnBtn;
        private Button _passTurnBtn;
        private TextMeshProUGUI _phaseLabel;
        private GameManager _gm;

        internal void Build(Transform parent, GameManager gm,
            Action onNewRun, Action onRefresh)
        {
            _gm = gm;

            // Controls occupy top 35% of the right panel
            var ctrlSection = PlaytestUIHelpers.CreateRegion("CtrlSection", parent,
                new Vector2(0f, 0.65f), new Vector2(1f, 1f),
                new Vector2(2f, 0f), new Vector2(-2f, 0f),
                new Color(0f, 0f, 0f, 0f));

            PlaytestUIHelpers.CreateText("CtrlTitle", ctrlSection.transform,
                "■ KONTROLLER", PlaytestUIStyles.FontTitle, Color.yellow)
                .SetAnchorsOnParent(new Vector2(0f, 1f), new Vector2(1f, 1f),
                    new Vector2(2f, -28f), new Vector2(-2f, 0f));

            _phaseLabel = PlaytestUIHelpers.CreateText("PhaseLabel", ctrlSection.transform,
                "", PlaytestUIStyles.FontNormal, Color.white);
            _phaseLabel.alignment    = TextAlignmentOptions.Center;
            _phaseLabel.overflowMode = TextOverflowModes.Overflow;
            _phaseLabel.richText     = true;
            PlaytestUIHelpers.SetAnchors(_phaseLabel.gameObject,
                new Vector2(0f, 1f), new Vector2(1f, 1f),
                new Vector2(2f, -52f), new Vector2(-2f, -30f));

            var ctrlBtnsGo = new GameObject("CtrlBtns");
            ctrlBtnsGo.transform.SetParent(ctrlSection.transform, false);
            var ctrlRT = ctrlBtnsGo.AddComponent<RectTransform>();
            ctrlRT.anchorMin = new Vector2(0f, 0f);
            ctrlRT.anchorMax = new Vector2(1f, 1f);
            ctrlRT.offsetMin = new Vector2(2f, 2f);
            ctrlRT.offsetMax = new Vector2(-2f, -34f);
            var ctrlVLG = ctrlBtnsGo.AddComponent<VerticalLayoutGroup>();
            ctrlVLG.spacing              = 4f;
            ctrlVLG.childControlWidth    = true;
            ctrlVLG.childControlHeight   = true;
            ctrlVLG.childForceExpandWidth  = true;
            ctrlVLG.childForceExpandHeight = false;

            _enterRollPhaseBtn = PlaytestUIHelpers.AddCtrlBtn(ctrlBtnsGo.transform,
                "[ ENTER ROLL PHASE ]",
                () => { _gm?.turnManager?.EnterRollPhase(); onRefresh?.Invoke(); },
                PlaytestUIStyles.BtnEnterRoll);

            _endTurnBtn = PlaytestUIHelpers.AddCtrlBtn(ctrlBtnsGo.transform,
                "[ END TURN ]",
                () => { _gm?.turnManager?.EndTurn(); onRefresh?.Invoke(); },
                PlaytestUIStyles.BtnEndTurn);

            _passTurnBtn = PlaytestUIHelpers.AddCtrlBtn(ctrlBtnsGo.transform,
                "[ PASS TURN ]",
                () => { _gm?.turnManager?.PassTurn(); onRefresh?.Invoke(); },
                PlaytestUIStyles.BtnPassTurn);

            PlaytestUIHelpers.AddCtrlBtn(ctrlBtnsGo.transform,
                "[ NEW RUN ]",
                () => onNewRun?.Invoke(),
                PlaytestUIStyles.BtnNewRun);

            PlaytestUIHelpers.AddCtrlBtn(ctrlBtnsGo.transform,
                "[ START BOSS ]",
                () => { _gm?.bossManager?.ActivateBoss(); onRefresh?.Invoke(); },
                PlaytestUIStyles.BtnStartBoss);
        }

        internal void Refresh()
        {
            var  phase     = _gm?.turnManager?.CurrentPhase;
            bool runActive = _gm?.CurrentRun?.isRunActive == true;
            bool inMarket  = phase == GamePhase.MarketPhase && runActive;
            bool inRoll    = phase == GamePhase.RollPhase   && runActive;
            bool bossActive = _gm?.bossManager?.IsBossActive == true;

            if (_enterRollPhaseBtn != null) _enterRollPhaseBtn.interactable = inMarket;
            if (_endTurnBtn        != null) _endTurnBtn.interactable        = inRoll;
            if (_passTurnBtn       != null) _passTurnBtn.interactable       = inRoll;

            if (_phaseLabel != null)
            {
                if (!runActive)
                    _phaseLabel.text = $"<color={PlaytestUIStyles.HexMuted}>— bekleniyor —</color>";
                else if (bossActive && inMarket)
                    _phaseLabel.text = $"<color={PlaytestUIStyles.HexBoss}><b>★ PATRON AKTIF</b></color>";
                else if (bossActive && inRoll)
                    _phaseLabel.text = $"<color={PlaytestUIStyles.HexBoss}><b>★ PATRON — ATIS FAZI</b></color>";
                else if (inMarket)
                    _phaseLabel.text = $"<color={PlaytestUIStyles.HexGold}><b>◆ MARKET FAZI</b></color>";
                else if (inRoll)
                    _phaseLabel.text = $"<color={PlaytestUIStyles.HexSuccess}><b>▶ ATIS FAZI</b></color>";
                else
                    _phaseLabel.text = $"<color={PlaytestUIStyles.HexMuted}>{phase}</color>";
            }
        }
    }
}
