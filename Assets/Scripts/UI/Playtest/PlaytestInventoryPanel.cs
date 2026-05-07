using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using MistikKiraathane.Core;
using MistikKiraathane.Buffs;
using MistikKiraathane.Dice;

namespace MistikKiraathane.UI
{
    internal class PlaytestInventoryPanel
    {
        private Transform _inventoryContent;
        private TextMeshProUGUI _selectionText;
        private Button _equipBtn;
        private GameManager _gm;
        private Action<BuffInstance> _onSelectBuff;
        private Action _onEquip;

        internal void Build(Transform parent, GameManager gm,
            Action<BuffInstance> onSelectBuff, Action onEquip)
        {
            _gm           = gm;
            _onSelectBuff = onSelectBuff;
            _onEquip      = onEquip;

            PlaytestUIHelpers.CreateText("InvTitle", parent,
                "■ ENVANTER", PlaytestUIStyles.FontTitle, Color.yellow)
                .SetAnchorsOnParent(new Vector2(0f, 1f), new Vector2(1f, 1f),
                    new Vector2(4f, -32f), new Vector2(-4f, 0f));

            _selectionText = PlaytestUIHelpers.CreateText("SelText", parent,
                "Seçili Zar: -\nSeçili Buff: -", PlaytestUIStyles.FontNormal, Color.cyan);
            PlaytestUIHelpers.SetAnchors(_selectionText.gameObject,
                new Vector2(0f, 1f), new Vector2(1f, 1f),
                new Vector2(4f, -70f), new Vector2(-4f, -34f));

            _equipBtn = PlaytestUIHelpers.CreateButton("EquipBtn", parent,
                "[ EQUIP: SEÇİLİ BUFF → SEÇİLİ ZAR ]", () => _onEquip?.Invoke(),
                PlaytestUIStyles.BtnEquip);
            PlaytestUIHelpers.SetAnchors(_equipBtn.gameObject,
                new Vector2(0f, 1f), new Vector2(1f, 1f),
                new Vector2(4f, -124f), new Vector2(-4f, -72f));

            _inventoryContent = PlaytestUIHelpers.CreateScrollArea("InvScroll", parent,
                new Vector2(0f, 0f), new Vector2(1f, 1f),
                new Vector2(0f, 0f), new Vector2(0f, -128f));
        }

        internal void Refresh(DiceInstance selectedDice, BuffInstance selectedBuff)
        {
            RefreshSelection(selectedDice, selectedBuff);
            RefreshEquipButton(selectedDice, selectedBuff);
            RefreshInventoryList(selectedBuff);
        }

        private void RefreshSelection(DiceInstance selectedDice, BuffInstance selectedBuff)
        {
            if (_selectionText == null) return;
            string dn = selectedDice?.diceData?.displayName ?? "(yok)";
            string bn = selectedBuff?.buffData?.displayName  ?? "(yok)";
            _selectionText.text = $"Seçili Zar: {dn}\nSeçili Buff: {bn}";
        }

        private void RefreshEquipButton(DiceInstance selectedDice, BuffInstance selectedBuff)
        {
            if (_equipBtn == null) return;
            bool inMarket = _gm?.turnManager?.CurrentPhase == GamePhase.MarketPhase
                            && _gm?.CurrentRun?.isRunActive == true;
            _equipBtn.interactable = inMarket && selectedBuff != null && selectedDice != null;
        }

        private void RefreshInventoryList(BuffInstance selectedBuff)
        {
            if (_inventoryContent == null) return;
            PlaytestUIHelpers.ClearChildren(_inventoryContent);
            var run = _gm?.CurrentRun;
            if (run == null || run.inventory.Count == 0)
            { PlaytestUIHelpers.AddEmptyRow(_inventoryContent, "Envanter boş."); return; }

            foreach (var buff in run.inventory)
            {
                bool  sel   = buff == selectedBuff;
                Color rowBg = sel ? new Color(0.25f, 0.25f, 0.05f) : new Color(0.14f, 0.14f, 0.14f);
                var   row   = PlaytestUIHelpers.MakeHRow(_inventoryContent, rowBg, PlaytestUIStyles.RowInventory);
                BuffInstance bc = buff;

                string selLabel = sel ? "< SEÇİLİ" : "[SEÇ]";
                PlaytestUIHelpers.AddBtnCell(row.transform, selLabel, 88f,
                    () => _onSelectBuff?.Invoke(bc),
                    sel ? new Color(0.5f, 0.45f, 0.05f) : PlaytestUIStyles.BtnSelect);

                string invDesc = string.IsNullOrEmpty(buff.buffData.description)
                    ? "Açıklama yok." : buff.buffData.description;
                string lbl = $"[{buff.buffData.rarity}] {buff.buffData.displayName} | Cap:{buff.buffData.capacityCost}\n" +
                             $"Etki: {invDesc}";
                PlaytestUIHelpers.AddLblCell(row.transform, lbl,
                    PlaytestUIStyles.FontMicro,
                    sel ? Color.yellow : PlaytestUIStyles.RarityColor(buff.buffData.rarity),
                    -1f);
            }
        }
    }
}
