using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using MistikKiraathane.Core;
using MistikKiraathane.Dice;
using MistikKiraathane.Buffs;

namespace MistikKiraathane.UI
{
    internal class PlaytestDicePanel
    {
        private Transform   _diceContent;
        private GameManager _gm;
        private Action<DiceInstance> _onSelectDie;
        private Action<DieFaceSlot>  _onSelectFace;
        private Action _onRefresh;

        // Buff flash state: diceId → (buffNames, expiresAt)
        private readonly Dictionary<string, (List<string> buffNames, float expiresAt)> _activeFlashes =
            new Dictionary<string, (List<string>, float)>();

        internal void TriggerBuffFlash(string diceId, List<string> buffNames)
        {
            _activeFlashes[diceId] = (new List<string>(buffNames), UnityEngine.Time.time + 1.5f);
        }

        internal void Build(Transform parent, GameManager gm,
            Action<DiceInstance> onSelectDie,
            Action<DieFaceSlot>  onSelectFace,
            Action onRefresh)
        {
            _gm           = gm;
            _onSelectDie  = onSelectDie;
            _onSelectFace = onSelectFace;
            _onRefresh    = onRefresh;

            PlaytestUIHelpers.CreateScreenHeader(parent, "⬡  LOADED DICE")
                .SetAnchorsOnParent(new Vector2(0f, 1f), new Vector2(1f, 1f),
                    new Vector2(0f, -36f), new Vector2(0f, 0f));

            _diceContent = PlaytestUIHelpers.CreateScrollArea("DiceScroll", parent,
                new Vector2(0f, 0f), new Vector2(1f, 1f),
                new Vector2(0f, 0f), new Vector2(0f, -38f));
        }

        internal void Refresh(DiceInstance selected, DieFaceSlot selectedFace, BuffInstance selectedBuff)
        {
            if (_diceContent == null) return;

            // Clean up expired buff flash entries
            foreach (var key in _activeFlashes.Keys.ToList())
            {
                if (UnityEngine.Time.time >= _activeFlashes[key].expiresAt)
                    _activeFlashes.Remove(key);
            }

            PlaytestUIHelpers.ClearChildren(_diceContent);
            var run = _gm?.CurrentRun;
            if (run == null || run.allDice.Count == 0)
            { PlaytestUIHelpers.AddEmptyRow(_diceContent, "No dice found."); return; }

            bool isRollPhase = _gm?.turnManager?.CurrentPhase == GamePhase.RollPhase;

            foreach (var d in run.allDice)
                BuildDiceCard(d, selected, selectedFace, selectedBuff, isRollPhase);

            if (selected != null)
                BuildFaceSection(selected, selectedFace, selectedBuff);
        }

        private void BuildDiceCard(DiceInstance dice, DiceInstance selected,
            DieFaceSlot selectedFace, BuffInstance selectedBuff, bool isRollPhase)
        {
            bool sel     = dice == selected;
            bool rolled  = dice.hasBeenRolledThisTurn;
            bool canRoll = _gm?.diceManager?.CanRollDice(dice, false) == null;

            Color border = sel    ? PlaytestUIStyles.BorderAccent
                         : rolled ? new Color(0.25f, 0.38f, 0.14f, 1f) // warm olive-green for rolled
                         :          PlaytestUIStyles.BorderNormal;
            Color bg     = sel    ? PlaytestUIStyles.BgCardHover
                         :          PlaytestUIStyles.BgCard;

            // Buff flash override: amber background + gold border for 1.5s after buff triggers
            bool hasFlash = _activeFlashes.TryGetValue(dice.uniqueId, out var flash)
                            && UnityEngine.Time.time < flash.expiresAt;
            if (hasFlash)
            {
                bg     = new Color(0.30f, 0.22f, 0.05f, 1f); // warm amber flash
                border = PlaytestUIStyles.BorderGold;
            }

            var (cardFrame, body) = PlaytestUIHelpers.CreateCard(_diceContent, bg, border);
            DiceInstance dc = dice;

            // Row 1: die name + AP cost badge
            var r1 = MakeHRow(body, 22f);
            var nameGo = new GameObject("DiceName");
            nameGo.transform.SetParent(r1.transform, false);
            var nameT = nameGo.AddComponent<TextMeshProUGUI>();
            nameT.text      = dice.diceData.displayName;
            nameT.fontSize  = PlaytestUIStyles.FontNormal;
            nameT.color     = sel ? PlaytestUIStyles.ColAP : PlaytestUIStyles.TextPrimary;
            nameT.fontStyle = FontStyles.Bold;
            nameT.raycastTarget = false;
            var nameLE = nameGo.AddComponent<LayoutElement>();
            nameLE.flexibleWidth = 1f;

            PlaytestUIHelpers.CreateBadge(r1.transform,
                $"{dice.diceData.apCost} AP",
                PlaytestUIStyles.BadgeRoll, PlaytestUIStyles.ColAP, 11f);

            // Row 2: capacity bar text
            int cap   = dice.diceData.capacity;
            int used  = dice.currentUsedCapacity;
            string capBar = BuildCapBar(used, cap, 8);
            AddBodyText(body,
                $"{capBar}  {used}/{cap} capacity",
                used >= cap ? PlaytestUIStyles.ColBoss : PlaytestUIStyles.TextSecondary);

            // Row 3: equipped buffs
            string buffStr = dice.equippedBuffs.Count > 0
                ? string.Join("  ·  ", dice.equippedBuffs.ConvertAll(b => b.buffData.displayName))
                : "— no buffs —";
            AddBodyText(body, buffStr,
                dice.equippedBuffs.Count > 0 ? PlaytestUIStyles.TextPrimary : PlaytestUIStyles.TextDisabled);

            // Row 4: roll result (if rolled)
            if (rolled)
            {
                AddBodyText(body,
                    $"→  {dice.lastRollFinalDamage} dmg",
                    PlaytestUIStyles.ColSuccess);
            }

            // Row 5: compat hint (if buff selected)
            string hint = GetCompatHint(dice, selectedBuff, selectedFace, sel);
            if (!string.IsNullOrEmpty(hint))
                AddBodyText(body, hint,
                    hint.Contains("✓") ? PlaytestUIStyles.ColSuccess : PlaytestUIStyles.TextSecondary);

            // Row 5b: buff triggered flash row (amber card state)
            if (hasFlash)
                AddBodyText(body,
                    "★ " + string.Join(", ", flash.buffNames),
                    PlaytestUIStyles.ColGold);

            // Row 6: select + roll buttons
            var r6 = MakeHRow(body, 30f);
            var selBtn = AddRowBtn(r6.transform,
                sel ? "◀  SELECTED" : "[SELECT]", -1f,
                () => _onSelectDie?.Invoke(dc),
                sel ? PlaytestUIStyles.BtnPrimary : PlaytestUIStyles.BtnMuted);
            selBtn.gameObject.GetComponent<LayoutElement>().flexibleWidth = 1f;

            string rollLbl;
            Color  rollCol;
            if (!isRollPhase)
            { rollLbl = "LOCKED"; rollCol = PlaytestUIStyles.BtnMuted; }
            else if (!canRoll)
            { rollLbl = "LOW AP"; rollCol = new Color(0.32f, 0.12f, 0.08f, 1f); } // warm dark red
            else
            { rollLbl = $"ROLL  {dice.diceData.apCost}AP"; rollCol = PlaytestUIStyles.BtnPrimary; }

            var rollBtn = AddRowBtn(r6.transform, rollLbl, 90f,
                () => { _gm?.diceManager?.RollDice(dc); _onRefresh?.Invoke(); },
                rollCol);
            rollBtn.interactable = isRollPhase && canRoll;
        }

        private void BuildFaceSection(DiceInstance dice, DieFaceSlot selectedFace, BuffInstance selectedBuff)
        {
            bool highlightActive = selectedBuff != null && selectedBuff.buffData.isFaceAware;

            // Section header card
            var (_, hdrBody) = PlaytestUIHelpers.CreateCard(_diceContent,
                PlaytestUIStyles.BgSurface, PlaytestUIStyles.BorderAccent);
            var hdrRow = MakeHRow(hdrBody, 20f);
            var hdrT = new GameObject("T");
            hdrT.transform.SetParent(hdrRow.transform, false);
            var hdrTMP = hdrT.AddComponent<TextMeshProUGUI>();
            hdrTMP.text      = $"FACES  ·  {dice.diceData.displayName}";
            hdrTMP.fontSize  = PlaytestUIStyles.FontSmall;
            hdrTMP.color     = PlaytestUIStyles.ColAP;
            hdrTMP.fontStyle = FontStyles.Bold;
            hdrTMP.raycastTarget = false;
            hdrT.AddComponent<LayoutElement>().flexibleWidth = 1f;

            dice.EnsureFacesInitialized();

            foreach (var face in dice.faces)
            {
                bool isSel      = face == selectedFace;
                bool compatible = highlightActive && IsFaceCompatible(face, selectedBuff.buffData.faceAttachRule);
                bool hasBuff    = face.attachedBuff != null;
                bool locked     = face.isLocked;

                Color border = isSel    ? PlaytestUIStyles.BorderAccent
                             : hasBuff  ? new Color(0.35f, 0.28f, 0.10f, 1f) // warm gold-brown for buff
                             : locked   ? new Color(0.40f, 0.10f, 0.10f, 1f) // warm dark red for locked
                             : compatible && highlightActive ? new Color(0.25f, 0.35f, 0.20f, 1f) // warm green-olive
                             :              PlaytestUIStyles.BorderNormal;
                Color bg     = isSel    ? PlaytestUIStyles.BgCardHover
                             : locked   ? new Color(0.14f, 0.06f, 0.05f, 1f) // warm dark red bg for locked
                             :            PlaytestUIStyles.BgCard;

                var (_, fBody) = PlaytestUIHelpers.CreateCard(_diceContent, bg, border);
                DieFaceSlot fc = face;

                var fRow = MakeHRow(fBody, 26f);

                // Face value badge
                PlaytestUIHelpers.CreateBadge(fRow.transform,
                    face.faceValue.ToString(),
                    isSel ? PlaytestUIStyles.BorderAccent : PlaytestUIStyles.BadgeCommon,
                    isSel ? PlaytestUIStyles.ColAP : PlaytestUIStyles.TextPrimary,
                    13f);

                // Tags
                string tags = face.TagsToDisplayString();
                if (!string.IsNullOrEmpty(tags))
                {
                    var tagGo = new GameObject("Tags");
                    tagGo.transform.SetParent(fRow.transform, false);
                    var tagT = tagGo.AddComponent<TextMeshProUGUI>();
                    tagT.text      = tags;
                    tagT.fontSize  = PlaytestUIStyles.FontMicro;
                    tagT.color     = PlaytestUIStyles.TextSecondary;
                    tagT.raycastTarget = false;
                    tagGo.AddComponent<LayoutElement>().flexibleWidth = 1f;
                }
                else
                {
                    var spc = new GameObject("Spc");
                    spc.transform.SetParent(fRow.transform, false);
                    spc.AddComponent<LayoutElement>().flexibleWidth = 1f;
                }

                // State
                string stateStr;
                Color  stateCol;
                if (locked)
                { stateStr = "LOCKED"; stateCol = PlaytestUIStyles.ColBoss; }
                else if (hasBuff)
                { stateStr = face.attachedBuff.buffData.displayName; stateCol = PlaytestUIStyles.ColSuccess; }
                else if (highlightActive)
                { stateStr = compatible ? "COMPATIBLE" : "INCOMPATIBLE"; stateCol = compatible ? PlaytestUIStyles.ColAP : PlaytestUIStyles.TextDisabled; }
                else
                { stateStr = "EMPTY"; stateCol = PlaytestUIStyles.TextDisabled; }

                var stateGo = new GameObject("State");
                stateGo.transform.SetParent(fRow.transform, false);
                var stateT = stateGo.AddComponent<TextMeshProUGUI>();
                stateT.text      = stateStr;
                stateT.fontSize  = PlaytestUIStyles.FontMicro;
                stateT.color     = stateCol;
                stateT.raycastTarget = false;
                stateT.alignment = TextAlignmentOptions.MidlineRight;
                var stateLE = stateGo.AddComponent<LayoutElement>();
                stateLE.preferredWidth = 70f;
                stateLE.minWidth       = 70f;

                // Select button
                var selBtn = AddRowBtn(fRow.transform, isSel ? "◀" : "[SELECT]", 40f,
                    () => _onSelectFace?.Invoke(fc),
                    isSel ? PlaytestUIStyles.BtnPrimary : PlaytestUIStyles.BtnMuted);
            }
        }

        private static string GetCompatHint(DiceInstance dice, BuffInstance buff, DieFaceSlot selectedFace, bool isSelectedDie)
        {
            if (buff == null) return "";
            var bd = buff.buffData;
            if (!bd.CanFitOnDice(dice.diceData.diceType))
                return bd.d20Only ? "Requires D20" : "Wrong die type";
            bool capOk = dice.currentUsedCapacity + bd.capacityCost <= dice.diceData.capacity;
            if (!capOk) return "Not enough capacity";
            if (!bd.isFaceAware) return "Die compatible ✓";
            if (!isSelectedDie || selectedFace == null) return "Select a face";
            bool faceOk = IsFaceCompatible(selectedFace, bd.faceAttachRule);
            return faceOk ? "Face compatible ✓" : "Wrong face type";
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

        private static string BuildCapBar(int used, int cap, int w)
        {
            if (cap <= 0) return new string('░', w);
            int f = Mathf.Clamp(used * w / cap, 0, w);
            return new string('█', f) + new string('░', w - f);
        }

        private static GameObject MakeHRow(Transform parent, float height)
        {
            var go = new GameObject("HRow");
            go.transform.SetParent(parent, false);
            var hlg = go.AddComponent<HorizontalLayoutGroup>();
            hlg.spacing = 5f;
            hlg.childControlWidth    = false;
            hlg.childControlHeight   = true;
            hlg.childForceExpandWidth  = false;
            hlg.childForceExpandHeight = true;
            var le = go.AddComponent<LayoutElement>();
            le.preferredHeight = height;
            le.minHeight       = height;
            return go;
        }

        private static void AddBodyText(Transform parent, string text, Color color)
        {
            var go = new GameObject("Body");
            go.transform.SetParent(parent, false);
            var t = go.AddComponent<TextMeshProUGUI>();
            t.text      = text;
            t.fontSize  = PlaytestUIStyles.FontMicro;
            t.color     = color;
            t.richText  = true;
            t.raycastTarget   = false;
            t.textWrappingMode = TMPro.TextWrappingModes.NoWrap;
            t.overflowMode    = TextOverflowModes.Ellipsis;
        }

        private static UnityEngine.UI.Button AddRowBtn(Transform parent, string label,
            float width, Action onClick, Color bg)
        {
            var go = new GameObject("Btn");
            go.transform.SetParent(parent, false);
            go.AddComponent<UnityEngine.UI.Image>().color = bg;
            var btn = go.AddComponent<UnityEngine.UI.Button>();
            btn.onClick.AddListener(() => onClick?.Invoke());
            var le = go.AddComponent<LayoutElement>();
            if (width > 0f)
            { le.preferredWidth = width; le.minWidth = width; le.flexibleWidth = 0f; }
            else
            { le.flexibleWidth = 1f; }
            PlaytestUIHelpers.AttachBtnLabel(go.transform, label, PlaytestUIStyles.FontMicro);
            return btn;
        }
    }
}
