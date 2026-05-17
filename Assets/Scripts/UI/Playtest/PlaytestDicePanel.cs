using System;
using UnityEngine;
using MistikKiraathane.Core;
using MistikKiraathane.Dice;
using MistikKiraathane.Buffs;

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

            // DiceShop is now in a drawer; scroll area fills full parent height
            _diceContent = PlaytestUIHelpers.CreateScrollArea("DiceScroll", parent,
                new Vector2(0f, 0f), new Vector2(1f, 1f),
                new Vector2(0f, 0f), new Vector2(0f, -36f));
        }

        internal void Refresh(DiceInstance selected, DieFaceSlot selectedFace, BuffInstance selectedBuff)
        {
            if (_diceContent == null) return;
            PlaytestUIHelpers.ClearChildren(_diceContent);
            var run = _gm?.CurrentRun;
            if (run == null || run.allDice.Count == 0)
            { PlaytestUIHelpers.AddEmptyRow(_diceContent, "Zar yok."); return; }

            foreach (var d in run.allDice)
                BuildDiceRow(d, selected, selectedFace, selectedBuff);

            if (selected != null)
                BuildFaceGrid(selected, selectedFace, selectedBuff);
        }

        private void BuildDiceRow(DiceInstance dice, DiceInstance selected, DieFaceSlot selectedFace, BuffInstance selectedBuff)
        {
            bool sel    = dice == selected;
            Color rowBg = sel ? new Color(0.1f, 0.25f, 0.1f) : new Color(0.14f, 0.14f, 0.14f);
            var row = PlaytestUIHelpers.MakeHRow(_diceContent, rowBg, PlaytestUIStyles.RowDice);
            DiceInstance dc = dice;

            string selLabel = sel ? "< SECILI" : "[SEC]";
            PlaytestUIHelpers.AddBtnCell(row.transform, selLabel, 88f,
                () => { _onSelectDie?.Invoke(dc); },
                sel ? PlaytestUIStyles.BtnSelected : PlaytestUIStyles.BtnSelect);
            PlaytestUIHelpers.AddIconCell(row.transform,
                PlaytestIconProvider.GetDiceIcon(dice), 28f);

            string equippedStr = dice.equippedBuffs.Count > 0
                ? string.Join(", ", dice.equippedBuffs.ConvertAll(b => b.buffData.displayName))
                : "Buff yok";
            string rollResult = dice.hasBeenRolledThisTurn
                ? $"<color={PlaytestUIStyles.HexSuccess}>→ {dice.lastRollFinalDamage} hasar ✓</color>"
                : "";
            string info = $"{dice.diceData.displayName}\n" +
                          $"AP:{dice.diceData.apCost} | Cap:{dice.currentUsedCapacity}/{dice.diceData.capacity}\n" +
                          equippedStr;
            if (!string.IsNullOrEmpty(rollResult))
                info += $"\n{rollResult}";
            string hint = GetCompatHint(dice, selectedBuff, selectedFace, sel);
            if (!string.IsNullOrEmpty(hint))
                info += $"\n{hint}";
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

        private void BuildFaceGrid(DiceInstance dice, DieFaceSlot selectedFace, BuffInstance selectedBuff)
        {
            bool highlightActive = selectedBuff != null && selectedBuff.buffData.isFaceAware;

            var sepRow = PlaytestUIHelpers.MakeHRow(_diceContent, new Color(0.05f, 0.12f, 0.2f), 24f);
            PlaytestUIHelpers.AddLblCell(sepRow.transform,
                $"YUZLER — {dice.diceData.displayName}",
                PlaytestUIStyles.FontSmall, new Color(0.5f, 0.8f, 1f), -1f);

            dice.EnsureFacesInitialized();

            foreach (var face in dice.faces)
            {
                bool isSel      = face == selectedFace;
                bool compatible = highlightActive && IsFaceCompatible(face, selectedBuff.buffData.faceAttachRule);

                Color rowBg;
                if (isSel)
                    rowBg = new Color(0.1f, 0.3f, 0.2f);
                else if (face.isLocked)
                    rowBg = new Color(0.2f, 0.05f, 0.05f);
                else if (face.attachedBuff != null)
                    rowBg = new Color(0.1f, 0.15f, 0.25f);
                else if (highlightActive)
                    rowBg = compatible
                        ? new Color(0.05f, 0.2f, 0.22f)
                        : new Color(0.06f, 0.06f, 0.08f);
                else
                    rowBg = new Color(0.1f, 0.1f, 0.12f);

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
                    lblColor = highlightActive
                        ? (compatible ? new Color(0.5f, 1f, 0.8f) : new Color(0.4f, 0.4f, 0.45f))
                        : new Color(0.6f, 0.6f, 0.6f);
                }

                // Compact label: tags line + state line (face value already shown in button)
                string tags = face.TagsToDisplayString();
                string info = $"{tags}\n{state}";
                PlaytestUIHelpers.AddLblCell(row.transform, info,
                    PlaytestUIStyles.FontMicro, lblColor, -1f);
            }
        }

        private static string GetCompatHint(DiceInstance dice, BuffInstance buff, DieFaceSlot selectedFace, bool isSelectedDie)
        {
            if (buff == null) return "";
            var bd = buff.buffData;
            if (!bd.CanFitOnDice(dice.diceData.diceType))
                return bd.d20Only ? "[D20 Gerekli]" : "[Zar Tipi Yetersiz]";
            bool capOk = dice.currentUsedCapacity + bd.capacityCost <= dice.diceData.capacity;
            if (!capOk) return "[Kapasite Dolu]";
            if (!bd.isFaceAware) return "[Zar: Uygun ✓]";
            if (!isSelectedDie || selectedFace == null) return "[Yüz Seçin]";
            bool faceOk = IsFaceCompatible(selectedFace, bd.faceAttachRule);
            return faceOk ? "[Yüz: Uygun ✓]" : "[Yanlış Yüz Tipi]";
        }

        private static bool IsFaceCompatible(DieFaceSlot face, FaceAttachRule rule)
        {
            switch (rule)
            {
                case FaceAttachRule.AnyFace:     return true;
                case FaceAttachRule.OddFaceOnly: return face.HasTag(FaceTag.Odd);
                case FaceAttachRule.EvenFaceOnly:return face.HasTag(FaceTag.Even);
                case FaceAttachRule.MaxFaceOnly: return face.HasTag(FaceTag.Max);
                case FaceAttachRule.LowFaceOnly: return face.HasTag(FaceTag.Low);
                case FaceAttachRule.HighFaceOnly:return face.HasTag(FaceTag.High);
                default:                         return true;
            }
        }
    }
}
