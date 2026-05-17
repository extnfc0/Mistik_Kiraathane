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

        // Selection status card (rebuilt on refresh)
        private Transform _statusCardContent;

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

            // Header
            PlaytestUIHelpers.CreateScreenHeader(parent, "■  INVENTORY")
                .SetAnchorsOnParent(new Vector2(0f, 1f), new Vector2(1f, 1f),
                    new Vector2(0f, -36f), new Vector2(0f, 0f));

            // Action buttons row (fixed 36px below header)
            var btnRow = PlaytestUIHelpers.CreateRegion("BtnRow", parent,
                new Vector2(0f, 1f), new Vector2(1f, 1f),
                new Vector2(0f, -76f), new Vector2(0f, -38f),
                new Color(0.06f, 0.06f, 0.12f, 1f));
            var btnHLG = btnRow.AddComponent<HorizontalLayoutGroup>();
            btnHLG.spacing = 2f;
            btnHLG.padding = new RectOffset(4, 4, 3, 3);
            btnHLG.childControlWidth    = true;
            btnHLG.childControlHeight   = true;
            btnHLG.childForceExpandWidth  = true;
            btnHLG.childForceExpandHeight = true;

            _equipBtn = AddActionBtn(btnRow.transform, "ATTACH TO DIE", () => _onEquip?.Invoke(),
                PlaytestUIStyles.BtnSuccess);
            _equipToFaceBtn = AddActionBtn(btnRow.transform, "ATTACH TO FACE", () => _onEquipToFace?.Invoke(),
                PlaytestUIStyles.BtnPrimary);
            _removeFromFaceBtn = AddActionBtn(btnRow.transform, "REMOVE", () => _onRemoveFromFace?.Invoke(),
                PlaytestUIStyles.BtnDanger);

            // Status card (fixed below buttons)
            var statusFrame = PlaytestUIHelpers.CreateRegion("StatusFrame", parent,
                new Vector2(0f, 1f), new Vector2(1f, 1f),
                new Vector2(0f, -168f), new Vector2(0f, -78f),
                PlaytestUIStyles.BorderNormal);
            var statusBody = PlaytestUIHelpers.CreateRegion("StatusBody", statusFrame.transform,
                Vector2.zero, Vector2.one,
                new Vector2(1f, 1f), new Vector2(-1f, -1f),
                PlaytestUIStyles.BgCard);
            var statusVLG = statusBody.AddComponent<VerticalLayoutGroup>();
            statusVLG.padding = new RectOffset(8, 8, 6, 6);
            statusVLG.spacing = 3f;
            statusVLG.childControlWidth    = true;
            statusVLG.childControlHeight   = false;
            statusVLG.childForceExpandWidth  = true;
            statusVLG.childForceExpandHeight = false;
            _statusCardContent = statusBody.transform;

            // Inventory list (fills rest)
            _inventoryContent = PlaytestUIHelpers.CreateScrollArea("InvScroll", parent,
                new Vector2(0f, 0f), new Vector2(1f, 1f),
                new Vector2(0f, 0f), new Vector2(0f, -170f));
        }

        internal void Refresh(DiceInstance selectedDice, BuffInstance selectedBuff, DieFaceSlot selectedFace)
        {
            RefreshStatusCard(selectedDice, selectedBuff, selectedFace);
            RefreshButtons(selectedDice, selectedBuff, selectedFace);
            RefreshInventoryList(selectedBuff);
        }

        private void RefreshStatusCard(DiceInstance selectedDice, BuffInstance selectedBuff, DieFaceSlot selectedFace)
        {
            if (_statusCardContent == null) return;
            PlaytestUIHelpers.ClearChildren(_statusCardContent);

            bool inMarket = _gm?.turnManager?.CurrentPhase == GamePhase.MarketPhase
                            && _gm?.CurrentRun?.isRunActive == true;

            // Selection lines
            string dieStr  = selectedDice == null ? "—"
                : $"{selectedDice.diceData.displayName}  ({selectedDice.currentUsedCapacity}/{selectedDice.diceData.capacity})";
            string faceStr = selectedFace == null ? "—"
                : $"[{selectedFace.faceValue}]  {selectedFace.TagsToDisplayString()}";
            string buffStr = selectedBuff == null ? "—"
                : $"{selectedBuff.buffData.displayName}";

            AddStatusLine(_statusCardContent, "DIE",  dieStr, selectedDice  != null);
            AddStatusLine(_statusCardContent, "FACE", faceStr,selectedFace != null);
            AddStatusLine(_statusCardContent, "BUFF", buffStr, selectedBuff != null);

            PlaytestUIHelpers.CreateDivider(_statusCardContent);

            // Guidance
            string guidance;
            Color  guidCol;
            DetermineGuidance(selectedDice, selectedBuff, selectedFace, inMarket,
                out guidance, out guidCol);

            var guidGo = new GameObject("Guid");
            guidGo.transform.SetParent(_statusCardContent, false);
            var guidT = guidGo.AddComponent<TextMeshProUGUI>();
            guidT.text      = guidance;
            guidT.fontSize  = PlaytestUIStyles.FontMicro;
            guidT.color     = guidCol;
            guidT.richText  = true;
            guidT.raycastTarget      = false;
            guidT.textWrappingMode = TMPro.TextWrappingModes.Normal;
            var guidLE = guidGo.AddComponent<LayoutElement>();
            guidLE.preferredHeight = 18f;
            guidLE.minHeight       = 18f;
        }

        private static void DetermineGuidance(DiceInstance die, BuffInstance buff, DieFaceSlot face,
            bool inMarket, out string msg, out Color col)
        {
            if (!inMarket)             { msg = "Not in market phase.";      col = PlaytestUIStyles.TextSecondary; return; }
            if (buff == null)          { msg = "Select a buff.";             col = PlaytestUIStyles.TextSecondary; return; }
            if (die  == null)          { msg = "Select a die.";              col = PlaytestUIStyles.TextSecondary; return; }

            if (!buff.buffData.isFaceAware)
            {
                bool capOk = die.currentUsedCapacity + buff.buffData.capacityCost <= die.diceData.capacity;
                if (!capOk) { msg = "Not enough capacity."; col = PlaytestUIStyles.ColBoss; return; }
                msg = "ATTACH TO DIE ready ✓";
                col = PlaytestUIStyles.ColSuccess;
                return;
            }

            if (face == null)          { msg = "Select a face.";            col = PlaytestUIStyles.TextSecondary; return; }
            if (face.isLocked)         { msg = "Face locked.";              col = PlaytestUIStyles.ColBoss;      return; }
            if (face.attachedBuff != null) { msg = "Face occupied.";        col = PlaytestUIStyles.ColBoss;      return; }
            if (!IsFaceCompatible(face, buff.buffData.faceAttachRule))
            { msg = "Wrong face type."; col = PlaytestUIStyles.ColBoss; return; }
            bool capOk2 = die.currentUsedCapacity + buff.buffData.capacityCost <= die.diceData.capacity;
            if (!capOk2)               { msg = "Not enough capacity.";      col = PlaytestUIStyles.ColBoss;      return; }
            msg = "ATTACH TO FACE ready ✓";  col = PlaytestUIStyles.ColSuccess;
        }

        private void RefreshButtons(DiceInstance selectedDice, BuffInstance selectedBuff, DieFaceSlot selectedFace)
        {
            bool inMarket = _gm?.turnManager?.CurrentPhase == GamePhase.MarketPhase
                            && _gm?.CurrentRun?.isRunActive == true;

            bool passiveOk = inMarket && selectedBuff != null && selectedDice != null
                             && !selectedBuff.buffData.isFaceAware;
            if (_equipBtn != null) _equipBtn.interactable = passiveOk;

            bool faceOk = inMarket && selectedBuff != null && selectedDice != null
                          && selectedFace != null && selectedBuff.buffData.isFaceAware;
            if (_equipToFaceBtn != null) _equipToFaceBtn.interactable = faceOk;

            bool removeOk = inMarket && selectedDice != null && selectedFace != null
                            && selectedFace.attachedBuff != null;
            if (_removeFromFaceBtn != null) _removeFromFaceBtn.interactable = removeOk;
        }

        private void RefreshInventoryList(BuffInstance selectedBuff)
        {
            if (_inventoryContent == null) return;
            PlaytestUIHelpers.ClearChildren(_inventoryContent);
            var run = _gm?.CurrentRun;
            if (run == null || run.inventory.Count == 0)
            { PlaytestUIHelpers.AddEmptyRow(_inventoryContent, "Inventory empty."); return; }

            foreach (var buff in run.inventory)
            {
                bool sel     = buff == selectedBuff;
                Color border = sel ? PlaytestUIStyles.BorderAccent : PlaytestUIStyles.BorderNormal;
                Color bg     = sel ? PlaytestUIStyles.BgCardHover  : PlaytestUIStyles.BgCard;

                var (_, body) = PlaytestUIHelpers.CreateCard(_inventoryContent, bg, border);
                BuffInstance bc = buff;

                // Row: rarity badge + name + select button
                var row = new GameObject("R");
                row.transform.SetParent(body, false);
                var hlg = row.AddComponent<HorizontalLayoutGroup>();
                hlg.spacing = 5f;
                hlg.childControlWidth    = false;
                hlg.childControlHeight   = true;
                hlg.childForceExpandWidth  = false;
                hlg.childForceExpandHeight = true;
                var le = row.AddComponent<LayoutElement>();
                le.preferredHeight = 20f;
                le.minHeight       = 20f;

                PlaytestUIHelpers.CreateBadge(row.transform,
                    PlaytestUIStyles.RarityLabel(buff.buffData.rarity),
                    PlaytestUIStyles.RarityBadgeBg(buff.buffData.rarity),
                    PlaytestUIStyles.RarityColor(buff.buffData.rarity), 10f);

                var nameGo = new GameObject("Name");
                nameGo.transform.SetParent(row.transform, false);
                var nameT = nameGo.AddComponent<TextMeshProUGUI>();
                nameT.text      = buff.buffData.displayName;
                nameT.fontSize  = PlaytestUIStyles.FontSmall;
                nameT.color     = sel ? PlaytestUIStyles.ColGold : PlaytestUIStyles.RarityColor(buff.buffData.rarity);
                nameT.fontStyle = sel ? FontStyles.Bold : FontStyles.Normal;
                nameT.raycastTarget = false;
                nameGo.AddComponent<LayoutElement>().flexibleWidth = 1f;

                var selGo = new GameObject("SelBtn");
                selGo.transform.SetParent(row.transform, false);
                selGo.AddComponent<Image>().color = sel ? PlaytestUIStyles.BtnPrimary : PlaytestUIStyles.BtnMuted;
                var selBtn = selGo.AddComponent<Button>();
                selBtn.onClick.AddListener(() => _onSelectBuff?.Invoke(bc));
                var selLE = selGo.AddComponent<LayoutElement>();
                selLE.preferredWidth = 40f;
                selLE.minWidth       = 40f;
                PlaytestUIHelpers.AttachBtnLabel(selGo.transform, sel ? "◀" : "SELECT", PlaytestUIStyles.FontMicro);

                // Sub-line: type + attach mode + cap
                string attachMode = buff.buffData.isFaceAware ? "Face" : "Passive";
                string meta = $"{BuffDisplayHelper.GetTypeLabel(buff.buffData)}  ·  {attachMode}  ·  Cap {buff.buffData.capacityCost}";
                var metaGo = new GameObject("Meta");
                metaGo.transform.SetParent(body, false);
                var metaT = metaGo.AddComponent<TextMeshProUGUI>();
                metaT.text      = meta;
                metaT.fontSize  = PlaytestUIStyles.FontMicro;
                metaT.color     = PlaytestUIStyles.TextSecondary;
                metaT.raycastTarget = false;
            }
        }

        private static void AddStatusLine(Transform parent, string key, string val, bool hasValue)
        {
            var go = new GameObject("SL");
            go.transform.SetParent(parent, false);
            var hlg = go.AddComponent<HorizontalLayoutGroup>();
            hlg.spacing = 6f;
            hlg.childControlWidth    = false;
            hlg.childControlHeight   = true;
            hlg.childForceExpandWidth  = false;
            hlg.childForceExpandHeight = true;
            var le = go.AddComponent<LayoutElement>();
            le.preferredHeight = 15f;
            le.minHeight       = 15f;

            var kGo = new GameObject("K");
            kGo.transform.SetParent(go.transform, false);
            var kT = kGo.AddComponent<TextMeshProUGUI>();
            kT.text      = key;
            kT.fontSize  = PlaytestUIStyles.FontMicro;
            kT.color     = PlaytestUIStyles.TextSecondary;
            kT.raycastTarget = false;
            kGo.AddComponent<LayoutElement>().preferredWidth = 36f;

            var vGo = new GameObject("V");
            vGo.transform.SetParent(go.transform, false);
            var vT = vGo.AddComponent<TextMeshProUGUI>();
            vT.text      = val;
            vT.fontSize  = PlaytestUIStyles.FontMicro;
            vT.color     = hasValue ? PlaytestUIStyles.TextPrimary : PlaytestUIStyles.TextDisabled;
            vT.raycastTarget = false;
            vGo.AddComponent<LayoutElement>().flexibleWidth = 1f;
        }

        private static Button AddActionBtn(Transform parent, string label, Action onClick, Color bg)
        {
            var go = new GameObject("AB_" + label);
            go.transform.SetParent(parent, false);
            go.AddComponent<Image>().color = bg;
            var btn = go.AddComponent<Button>();
            btn.onClick.AddListener(() => onClick?.Invoke());
            PlaytestUIHelpers.AttachBtnLabel(go.transform, label, PlaytestUIStyles.FontMicro);
            return btn;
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
