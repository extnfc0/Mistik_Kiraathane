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
        private Button _equipToFaceBtn;
        private Button _removeFromFaceBtn;
        private GameManager _gm;
        private Action<BuffInstance> _onSelectBuff;
        private Action _onEquip;
        private Action _onEquipToFace;
        private Action _onRemoveFromFace;

        internal void Build(Transform parent, GameManager gm,
            Action<BuffInstance> onSelectBuff, Action onEquip,
            Action onEquipToFace, Action onRemoveFromFace)
        {
            _gm               = gm;
            _onSelectBuff     = onSelectBuff;
            _onEquip          = onEquip;
            _onEquipToFace    = onEquipToFace;
            _onRemoveFromFace = onRemoveFromFace;

            PlaytestUIHelpers.CreateText("InvTitle", parent,
                "■ ENVANTER", PlaytestUIStyles.FontTitle, Color.yellow)
                .SetAnchorsOnParent(new Vector2(0f, 1f), new Vector2(1f, 1f),
                    new Vector2(4f, -32f), new Vector2(-4f, 0f));

            // Selection info: die / face / buff on 3 lines
            _selectionText = PlaytestUIHelpers.CreateText("SelText", parent,
                "Zar: -\nYuz: -\nBuff: -", PlaytestUIStyles.FontNormal, Color.cyan);
            PlaytestUIHelpers.SetAnchors(_selectionText.gameObject,
                new Vector2(0f, 1f), new Vector2(1f, 1f),
                new Vector2(4f, -80f), new Vector2(-4f, -34f));

            // Die-level passive equip button
            _equipBtn = PlaytestUIHelpers.CreateButton("EquipBtn", parent,
                "[ EQUIP: PASSIVE BUFF -> ZAR ]", () => _onEquip?.Invoke(),
                PlaytestUIStyles.BtnEquip);
            PlaytestUIHelpers.SetAnchors(_equipBtn.gameObject,
                new Vector2(0f, 1f), new Vector2(1f, 1f),
                new Vector2(4f, -134f), new Vector2(-4f, -82f));

            // Face equip button
            _equipToFaceBtn = PlaytestUIHelpers.CreateButton("EquipFaceBtn", parent,
                "[ FACE EQUIP: BUFF -> SECILI YUZ ]", () => _onEquipToFace?.Invoke(),
                new Color(0.1f, 0.45f, 0.45f));
            PlaytestUIHelpers.SetAnchors(_equipToFaceBtn.gameObject,
                new Vector2(0f, 1f), new Vector2(1f, 1f),
                new Vector2(4f, -188f), new Vector2(-4f, -136f));

            // Remove from face button
            _removeFromFaceBtn = PlaytestUIHelpers.CreateButton("RemoveFaceBtn", parent,
                "[ REMOVE BUFF FROM SECILI YUZ ]", () => _onRemoveFromFace?.Invoke(),
                new Color(0.5f, 0.15f, 0.1f));
            PlaytestUIHelpers.SetAnchors(_removeFromFaceBtn.gameObject,
                new Vector2(0f, 1f), new Vector2(1f, 1f),
                new Vector2(4f, -242f), new Vector2(-4f, -190f));

            _inventoryContent = PlaytestUIHelpers.CreateScrollArea("InvScroll", parent,
                new Vector2(0f, 0f), new Vector2(1f, 1f),
                new Vector2(0f, 0f), new Vector2(0f, -246f));
        }

        internal void Refresh(DiceInstance selectedDice, BuffInstance selectedBuff, DieFaceSlot selectedFace)
        {
            RefreshSelection(selectedDice, selectedBuff, selectedFace);
            RefreshButtons(selectedDice, selectedBuff, selectedFace);
            RefreshInventoryList(selectedBuff);
        }

        private void RefreshSelection(DiceInstance selectedDice, BuffInstance selectedBuff, DieFaceSlot selectedFace)
        {
            if (_selectionText == null) return;
            string dn = selectedDice?.diceData?.displayName ?? "(yok)";
            string fn = selectedFace != null
                ? $"[{selectedFace.faceValue}] {selectedFace.TagsToDisplayString()}"
                : "(yok)";
            string bn = selectedBuff?.buffData?.displayName ?? "(yok)";
            _selectionText.text = $"Zar: {dn}\nYuz: {fn}\nBuff: {bn}";
        }

        private void RefreshButtons(DiceInstance selectedDice, BuffInstance selectedBuff, DieFaceSlot selectedFace)
        {
            bool inMarket = _gm?.turnManager?.CurrentPhase == GamePhase.MarketPhase
                            && _gm?.CurrentRun?.isRunActive == true;

            // Passive equip: needs die + non-face-aware buff
            bool passiveOk = inMarket
                && selectedBuff != null
                && selectedDice != null
                && !selectedBuff.buffData.isFaceAware;
            if (_equipBtn != null) _equipBtn.interactable = passiveOk;

            // Face equip: needs die + face + face-aware buff
            bool faceEquipOk = inMarket
                && selectedBuff != null
                && selectedDice != null
                && selectedFace != null
                && selectedBuff.buffData.isFaceAware;
            if (_equipToFaceBtn != null) _equipToFaceBtn.interactable = faceEquipOk;

            // Remove from face: needs die + face with attached buff
            bool removeFaceOk = inMarket
                && selectedDice != null
                && selectedFace != null
                && selectedFace.attachedBuff != null;
            if (_removeFromFaceBtn != null) _removeFromFaceBtn.interactable = removeFaceOk;
        }

        private void RefreshInventoryList(BuffInstance selectedBuff)
        {
            if (_inventoryContent == null) return;
            PlaytestUIHelpers.ClearChildren(_inventoryContent);
            var run = _gm?.CurrentRun;
            if (run == null || run.inventory.Count == 0)
            { PlaytestUIHelpers.AddEmptyRow(_inventoryContent, "Envanter bos."); return; }

            foreach (var buff in run.inventory)
            {
                bool  sel   = buff == selectedBuff;
                Color rowBg = sel ? new Color(0.25f, 0.25f, 0.05f) : new Color(0.14f, 0.14f, 0.14f);
                var   row   = PlaytestUIHelpers.MakeHRow(_inventoryContent, rowBg, PlaytestUIStyles.RowInventory);
                BuffInstance bc = buff;

                string selLabel = sel ? "< SECILI" : "[SEC]";
                PlaytestUIHelpers.AddBtnCell(row.transform, selLabel, 88f,
                    () => _onSelectBuff?.Invoke(bc),
                    sel ? new Color(0.5f, 0.45f, 0.05f) : PlaytestUIStyles.BtnSelect);

                string invDesc = string.IsNullOrEmpty(buff.buffData.description)
                    ? "Aciklama yok." : buff.buffData.description;
                string faceTag = buff.buffData.isFaceAware
                    ? $" [YÜZE TAK: {buff.buffData.faceAttachRule}]"
                    : " [ZAR LEVELI]";
                string lbl = $"[{buff.buffData.rarity}] {buff.buffData.displayName} | Cap:{buff.buffData.capacityCost}{faceTag}\n" +
                             $"Etki: {invDesc}";
                PlaytestUIHelpers.AddLblCell(row.transform, lbl,
                    PlaytestUIStyles.FontMicro,
                    sel ? Color.yellow : PlaytestUIStyles.RarityColor(buff.buffData.rarity),
                    -1f);
            }
        }
    }
}
