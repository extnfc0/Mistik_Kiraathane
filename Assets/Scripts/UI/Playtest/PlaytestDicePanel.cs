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
        private Action _onRefresh;

        internal void Build(Transform parent, GameManager gm,
            Action<DiceInstance> onSelectDie, Action onRefresh)
        {
            _gm          = gm;
            _onSelectDie = onSelectDie;
            _onRefresh   = onRefresh;

            PlaytestUIHelpers.CreateText("DiceTitle", parent,
                "■ ZARLAR", PlaytestUIStyles.FontTitle, Color.yellow)
                .SetAnchorsOnParent(new Vector2(0f, 1f), new Vector2(1f, 1f),
                    new Vector2(4f, -32f), new Vector2(-4f, 0f));

            // Leaves 300px at bottom for the dice shop
            _diceContent = PlaytestUIHelpers.CreateScrollArea("DiceScroll", parent,
                new Vector2(0f, 0f), new Vector2(1f, 1f),
                new Vector2(0f, 300f), new Vector2(0f, -36f));
        }

        internal void Refresh(DiceInstance selected)
        {
            if (_diceContent == null) return;
            PlaytestUIHelpers.ClearChildren(_diceContent);
            var run = _gm?.CurrentRun;
            if (run == null || run.allDice.Count == 0)
            { PlaytestUIHelpers.AddEmptyRow(_diceContent, "Zar yok."); return; }
            foreach (var d in run.allDice)
                BuildDiceRow(d, selected);
        }

        private void BuildDiceRow(DiceInstance dice, DiceInstance selected)
        {
            bool sel    = dice == selected;
            Color rowBg = sel ? new Color(0.1f, 0.25f, 0.1f) : new Color(0.14f, 0.14f, 0.14f);
            var row = PlaytestUIHelpers.MakeHRow(_diceContent, rowBg, PlaytestUIStyles.RowDice);
            DiceInstance dc = dice;

            string selLabel = sel ? "< SEÇİLİ" : "[SEÇ]";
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
                ? (canRoll ? $"[ROLL\n{dice.diceData.apCost}AP]" : "[AP\nYETERSİZ]")
                : "[ROLL\nKAPALI]";
            var rollBtn = PlaytestUIHelpers.AddBtnCell(row.transform, rollLbl, 90f,
                () => { _gm?.diceManager?.RollDice(dc); _onRefresh?.Invoke(); },
                PlaytestUIStyles.BtnRoll);
            rollBtn.interactable = isRollPhase && canRoll;
        }
    }
}
