using System;
using UnityEngine;
using MistikKiraathane.Core;
using MistikKiraathane.Dice;

namespace MistikKiraathane.UI
{
    internal class PlaytestDicePanel
    {
        private Transform _diceContent;
        private GameManager _gm;
        private Action<DiceInstance> _onSelectDie;
        private Action<DieFaceSlot>  _onSelectFace;
        private Action _onRefresh;

        internal void Build(Transform parent, GameManager gm,
            Action<DiceInstance> onSelectDie,
            Action<DieFaceSlot>  onSelectFace,
            Action onRefresh)
        {
            _gm           = gm;
            _onSelectDie  = onSelectDie;
            _onSelectFace = onSelectFace;
            _onRefresh    = onRefresh;

            PlaytestUIHelpers.CreateText("DiceTitle", parent,
                "■ ZARLAR", PlaytestUIStyles.FontTitle, Color.yellow)
                .SetAnchorsOnParent(new Vector2(0f, 1f), new Vector2(1f, 1f),
                    new Vector2(4f, -32f), new Vector2(-4f, 0f));

            // Reserve 300px at bottom for dice shop
            _diceContent = PlaytestUIHelpers.CreateScrollArea("DiceScroll", parent,
                new Vector2(0f, 0f), new Vector2(1f, 1f),
                new Vector2(0f, 300f), new Vector2(0f, -36f));
        }

        internal void Refresh(DiceInstance selected, DieFaceSlot selectedFace)
        {
            if (_diceContent == null) return;
            PlaytestUIHelpers.ClearChildren(_diceContent);
            var run = _gm?.CurrentRun;
            if (run == null || run.allDice.Count == 0)
            { PlaytestUIHelpers.AddEmptyRow(_diceContent, "Zar yok."); return; }

            foreach (var d in run.allDice)
                BuildDiceRow(d, selected);

            // Show face grid below dice list if a die is selected
            if (selected != null)
                BuildFaceGrid(selected, selectedFace);
        }

        private void BuildDiceRow(DiceInstance dice, DiceInstance selected)
        {
            bool sel    = dice == selected;
            Color rowBg = sel ? new Color(0.1f, 0.25f, 0.1f) : new Color(0.14f, 0.14f, 0.14f);
            var row = PlaytestUIHelpers.MakeHRow(_diceContent, rowBg, PlaytestUIStyles.RowDice);
            DiceInstance dc = dice;

            string selLabel = sel ? "< SECILI" : "[SEC]";
            PlaytestUIHelpers.AddBtnCell(row.transform, selLabel, 88f,
                () => { _onSelectDie?.Invoke(dc); },
                sel ? PlaytestUIStyles.BtnSelected : PlaytestUIStyles.BtnSelect);

            string equippedStr = dice.equippedBuffs.Count > 0
                ? string.Join(", ", dice.equippedBuffs.ConvertAll(b => b.buffData.displayName))
                : "Buff yok";
            string info = $"{dice.diceData.displayName}\n" +
                          $"AP:{dice.diceData.apCost} | Cap:{dice.currentUsedCapacity}/{dice.diceData.capacity}\n" +
                          equippedStr;
            PlaytestUIHelpers.AddLblCell(row.transform, info,
                PlaytestUIStyles.FontMicro, sel ? Color.green : Color.white, -1f);

            bool isRollPhase = _gm?.turnManager?.CurrentPhase == GamePhase.RollPhase;
            bool canRoll     = _gm?.diceManager?.CanRollDice(dice, false) == null;
            string rollLbl   = isRollPhase
                ? (canRoll ? $"[ROLL\n{dice.diceData.apCost}AP]" : "[AP\nYETERSIZ]")
                : "[ROLL\nKAPALI]";
            var rollBtn = PlaytestUIHelpers.AddBtnCell(row.transform, rollLbl, 90f,
                () => { _gm?.diceManager?.RollDice(dc); _onRefresh?.Invoke(); },
                PlaytestUIStyles.BtnRoll);
            rollBtn.interactable = isRollPhase && canRoll;
        }

        private void BuildFaceGrid(DiceInstance dice, DieFaceSlot selectedFace)
        {
            // Separator header
            var sepRow = PlaytestUIHelpers.MakeHRow(_diceContent, new Color(0.05f, 0.12f, 0.2f), 24f);
            PlaytestUIHelpers.AddLblCell(sepRow.transform,
                $"YUZLER — {dice.diceData.displayName}",
                PlaytestUIStyles.FontSmall, new Color(0.5f, 0.8f, 1f), -1f);

            dice.EnsureFacesInitialized();

            foreach (var face in dice.faces)
            {
                bool isSel  = face == selectedFace;
                Color rowBg = isSel
                    ? new Color(0.1f, 0.3f, 0.2f)
                    : (face.isLocked ? new Color(0.2f, 0.05f, 0.05f)
                       : (face.attachedBuff != null ? new Color(0.1f, 0.15f, 0.25f)
                          : new Color(0.1f, 0.1f, 0.12f)));

                var row = PlaytestUIHelpers.MakeHRow(_diceContent, rowBg, 58f);
                DieFaceSlot fc = face;

                string selLbl = isSel ? "< YUZ" : $"[{face.faceValue}]";
                PlaytestUIHelpers.AddBtnCell(row.transform, selLbl, 70f,
                    () => _onSelectFace?.Invoke(fc),
                    isSel ? PlaytestUIStyles.BtnSelected : PlaytestUIStyles.BtnSelect);

                string state;
                Color lblColor;
                if (face.isLocked)
                {
                    state    = $"KILITLI: {face.lockedReason ?? "kilitli yuz"}";
                    lblColor = new Color(1f, 0.4f, 0.4f);
                }
                else if (face.attachedBuff != null)
                {
                    state    = face.attachedBuff.buffData.displayName;
                    lblColor = Color.green;
                }
                else
                {
                    state    = "BOSH";
                    lblColor = new Color(0.6f, 0.6f, 0.6f);
                }

                string tags = face.TagsToDisplayString();
                string info = $"[{face.faceValue}] {tags}\n{state}";
                PlaytestUIHelpers.AddLblCell(row.transform, info,
                    PlaytestUIStyles.FontMicro, lblColor, -1f);
            }
        }
    }
}
