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

            // Selection info: die / face / buff / action / status on 5 lines
            _selectionText = PlaytestUIHelpers.CreateText("SelText", parent,
                "Zar: -\nYuz: -\nBuff: -\nEylem: -\nDurum: -",
                PlaytestUIStyles.FontMicro, Color.white);
            _selectionText.richText = true;
            PlaytestUIHelpers.SetAnchors(_selectionText.gameObject,
                new Vector2(0f, 1f), new Vector2(1f, 1f),
                new Vector2(4f, -136f), new Vector2(-4f, -34f));

            // Die-level passive equip button
            _equipBtn = PlaytestUIHelpers.CreateButton("EquipBtn", parent,
                "[ ZAR'A TAK ]", () => _onEquip?.Invoke(),
                PlaytestUIStyles.BtnEquip);
            PlaytestUIHelpers.SetAnchors(_equipBtn.gameObject,
                new Vector2(0f, 1f), new Vector2(1f, 1f),
                new Vector2(4f, -190f), new Vector2(-4f, -138f));

            // Face equip button
            _equipToFaceBtn = PlaytestUIHelpers.CreateButton("EquipFaceBtn", parent,
                "[ YUZE TAK ]", () => _onEquipToFace?.Invoke(),
                new Color(0.1f, 0.45f, 0.45f));
            PlaytestUIHelpers.SetAnchors(_equipToFaceBtn.gameObject,
                new Vector2(0f, 1f), new Vector2(1f, 1f),
                new Vector2(4f, -244f), new Vector2(-4f, -192f));

            // Remove from face button
            _removeFromFaceBtn = PlaytestUIHelpers.CreateButton("RemoveFaceBtn", parent,
                "[ YUZDEN KALDIR ]", () => _onRemoveFromFace?.Invoke(),
                new Color(0.5f, 0.15f, 0.1f));
            PlaytestUIHelpers.SetAnchors(_removeFromFaceBtn.gameObject,
                new Vector2(0f, 1f), new Vector2(1f, 1f),
                new Vector2(4f, -298f), new Vector2(-4f, -246f));

            _inventoryContent = PlaytestUIHelpers.CreateScrollArea("InvScroll", parent,
                new Vector2(0f, 0f), new Vector2(1f, 1f),
                new Vector2(0f, 0f), new Vector2(0f, -302f));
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

            bool inMarket = _gm?.turnManager?.CurrentPhase == GamePhase.MarketPhase
                            && _gm?.CurrentRun?.isRunActive == true;

            // Line 1: Die + capacity
            string dieStr = selectedDice == null ? "(yok)"
                : $"{selectedDice.diceData.displayName}  [Cap: {selectedDice.currentUsedCapacity}/{selectedDice.diceData.capacity}]";

            // Line 2: Face + state
            string faceStr;
            if (selectedFace == null)
                faceStr = "(yok)";
            else
            {
                string faceState = selectedFace.isLocked ? "KILITLI"
                    : (selectedFace.attachedBuff != null ? selectedFace.attachedBuff.buffData.displayName : "BOSH");
                faceStr = $"[{selectedFace.faceValue}] {selectedFace.TagsToDisplayString()}  {faceState}";
            }

            // Line 3: Buff + type label
            string buffStr = selectedBuff == null ? "(yok)"
                : $"{selectedBuff.buffData.displayName}  [{BuffDisplayHelper.GetTypeLabel(selectedBuff.buffData)}]";

            // Lines 4-5: Action + Status
            string eylem = "—";
            string durum  = "—";

            if (!inMarket)
            {
                durum = "Market fazinda degil.";
            }
            else if (selectedBuff == null)
            {
                durum = "Önce bir buff seçin.";
            }
            else if (selectedDice == null)
            {
                durum = selectedBuff.buffData.isFaceAware
                    ? "Uygun bir zar ve yüz seçin."
                    : "Uygun bir zar seçin.";
            }
            else if (!selectedBuff.buffData.isFaceAware)
            {
                eylem = "ZAR'A TAK";
                bool capacityFull = selectedDice.currentUsedCapacity + selectedBuff.buffData.capacityCost
                                    > selectedDice.diceData.capacity;
                durum = capacityFull
                    ? "Gecersiz — Zar kapasitesi dolu."
                    : "Gecerli — ZAR'A TAK kullan.";
            }
            else
            {
                eylem = "YUZE TAK";
                if (selectedFace == null)
                    durum = "Sol panelden bir yuz secin.";
                else if (selectedFace.isLocked)
                    durum = "Gecersiz — Yuz kilitli.";
                else if (selectedFace.attachedBuff != null)
                    durum = "Gecersiz — Yuz dolu.";
                else if (!IsFaceCompatible(selectedFace, selectedBuff.buffData.faceAttachRule))
                    durum = $"Gecersiz — Buff [{BuffDisplayHelper.GetAttachLabel(selectedBuff.buffData)}] gerektirir.";
                else if (selectedDice.currentUsedCapacity + selectedBuff.buffData.capacityCost
                         > selectedDice.diceData.capacity)
                    durum = "Gecersiz — Zar kapasitesi dolu.";
                else
                    durum = "Gecerli — YUZE TAK kullan.";
            }

            string durumColor = durum.StartsWith("Geçerli") || durum.StartsWith("Gecerli")
                ? PlaytestUIStyles.HexSuccess
                : (durum.StartsWith("Geçersiz") || durum.StartsWith("Gecersiz") ? PlaytestUIStyles.HexHP : PlaytestUIStyles.HexBossWarn);
            string eylemColor = string.IsNullOrEmpty(eylem) || eylem == "—"
                ? PlaytestUIStyles.HexMuted : PlaytestUIStyles.HexPhase;

            _selectionText.text =
                $"<color={PlaytestUIStyles.HexMuted}>Zar:</color> {dieStr}\n" +
                $"<color={PlaytestUIStyles.HexMuted}>Yüz:</color> {faceStr}\n" +
                $"<color={PlaytestUIStyles.HexMuted}>Buff:</color> {buffStr}\n" +
                $"<color={PlaytestUIStyles.HexMuted}>Eylem:</color> <color={eylemColor}>{(string.IsNullOrEmpty(eylem) || eylem == "—" ? "—" : $"[ {eylem} ]")}</color>\n" +
                $"<color={durumColor}><b>{durum}</b></color>";
        }

        private void RefreshButtons(DiceInstance selectedDice, BuffInstance selectedBuff, DieFaceSlot selectedFace)
        {
            bool inMarket = _gm?.turnManager?.CurrentPhase == GamePhase.MarketPhase
                            && _gm?.CurrentRun?.isRunActive == true;

            bool passiveOk = inMarket
                && selectedBuff != null
                && selectedDice != null
                && !selectedBuff.buffData.isFaceAware;
            if (_equipBtn != null) _equipBtn.interactable = passiveOk;

            bool faceEquipOk = inMarket
                && selectedBuff != null
                && selectedDice != null
                && selectedFace != null
                && selectedBuff.buffData.isFaceAware;
            if (_equipToFaceBtn != null) _equipToFaceBtn.interactable = faceEquipOk;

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
                var   row   = PlaytestUIHelpers.MakeHRow(_inventoryContent, rowBg, 60f);
                BuffInstance bc = buff;

                string selLabel = sel ? "< SECILI" : "[SEC]";
                PlaytestUIHelpers.AddBtnCell(row.transform, selLabel, 88f,
                    () => _onSelectBuff?.Invoke(bc),
                    sel ? new Color(0.5f, 0.45f, 0.05f) : PlaytestUIStyles.BtnSelect);
                PlaytestUIHelpers.AddIconCell(row.transform,
                    PlaytestIconProvider.GetBuffIcon(buff.buffData), 24f);

                string fullAttach  = BuffDisplayHelper.GetAttachLabel(buff.buffData);
                string shortAttach = fullAttach.Replace(" Face", "");
                string attachTag   = buff.buffData.isFaceAware
                    ? $" [Face: {shortAttach}]" : " [Passive]";
                string lbl = $"[{buff.buffData.rarity}] {buff.buffData.displayName} | Cap:{buff.buffData.capacityCost}{attachTag}";
                PlaytestUIHelpers.AddLblCell(row.transform, lbl,
                    PlaytestUIStyles.FontMicro,
                    sel ? Color.yellow : PlaytestUIStyles.RarityColor(buff.buffData.rarity),
                    -1f);
            }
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
