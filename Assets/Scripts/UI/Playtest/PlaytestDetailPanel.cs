using UnityEngine;
using UnityEngine.UI;
using TMPro;
using MistikKiraathane.Core;
using MistikKiraathane.Buffs;
using MistikKiraathane.Dice;

namespace MistikKiraathane.UI
{
    internal class PlaytestDetailPanel
    {
        private Transform _content;

        internal void Build(Transform parent)
        {
            PlaytestUIHelpers.CreateScreenHeader(parent, "■  DETAY")
                .SetAnchorsOnParent(new Vector2(0f, 1f), new Vector2(1f, 1f),
                    new Vector2(0f, -36f), new Vector2(0f, 0f));

            _content = PlaytestUIHelpers.CreateScrollArea("DetailScroll", parent,
                new Vector2(0f, 0f), new Vector2(1f, 1f),
                new Vector2(0f, 0f), new Vector2(0f, -38f));
        }

        internal void Refresh(
            BuffData inspectedMarketBuff,
            GlobalPassiveData inspectedGPOffer,
            GlobalPassiveInstance inspectedOwnedGP,
            DiceInstance selectedDice,
            DieFaceSlot selectedFace,
            BuffInstance selectedBuff)
        {
            if (inspectedMarketBuff != null) { ShowBuff(inspectedMarketBuff, 0);             return; }
            if (selectedBuff        != null) { ShowBuff(selectedBuff.buffData, 0);            return; }
            if (inspectedOwnedGP   != null) { ShowGP(inspectedOwnedGP.data, inspectedOwnedGP.SellValue); return; }
            if (inspectedGPOffer   != null) { ShowGP(inspectedGPOffer, 0);                   return; }
            if (selectedFace       != null) { ShowFace(selectedFace);                         return; }
            if (selectedDice       != null) { ShowDie(selectedDice);                          return; }
            ShowEmpty();
        }

        private void ShowBuff(BuffData data, int priceOverride)
        {
            if (_content == null) return;
            PlaytestUIHelpers.ClearChildren(_content);

            // Title card
            var (_, hdr) = PlaytestUIHelpers.CreateCard(_content,
                PlaytestUIStyles.RarityBadgeBg(data.rarity),
                PlaytestUIStyles.BorderAccent);

            var r1 = MakeHRow(hdr, 22f);
            PlaytestUIHelpers.CreateBadge(r1.transform,
                PlaytestUIStyles.RarityLabel(data.rarity),
                PlaytestUIStyles.RarityBadgeBg(data.rarity),
                PlaytestUIStyles.RarityColor(data.rarity), 11f);
            AddInlineText(r1.transform, data.displayName,
                PlaytestUIStyles.FontNormal,
                PlaytestUIStyles.RarityColor(data.rarity), bold: true);

            // Stats card
            var (_, statsBody) = PlaytestUIHelpers.CreateCard(_content,
                PlaytestUIStyles.BgCard, PlaytestUIStyles.BorderNormal);

            string restriction = BuffDisplayHelper.GetRestrictionLabel(data);
            string risk        = BuffDisplayHelper.GetRiskLabel(data);

            AddStatRow(statsBody, "TÜR",      BuffDisplayHelper.GetTypeLabel(data));
            AddStatRow(statsBody, "TETİK",    BuffDisplayHelper.GetTriggerLabel(data));
            AddStatRow(statsBody, "BAĞLANTI", BuffDisplayHelper.GetAttachLabel(data));
            AddStatRow(statsBody, "KAPASİTE", $"{data.capacityCost}");
            AddStatRow(statsBody, "FİYAT",    $"{data.price}g");
            if (!string.IsNullOrEmpty(restriction)) AddStatRow(statsBody, "KISIT", restriction);
            if (!string.IsNullOrEmpty(risk))        AddStatRow(statsBody, "RİSK",  risk);

            PlaytestUIHelpers.CreateDivider(statsBody);

            AddStatRow(statsBody, "GEÇERLİ ZAR", BuffDisplayHelper.GetValidDiceLabel(data));
            AddStatRow(statsBody, "YERLEŞTİRME", BuffDisplayHelper.GetAttachInstruction(data));

            // Description card
            if (!string.IsNullOrEmpty(data.description))
            {
                var (_, descBody) = PlaytestUIHelpers.CreateCard(_content,
                    PlaytestUIStyles.BgCard, PlaytestUIStyles.BorderNormal);
                AddBodyText(descBody, data.description, PlaytestUIStyles.TextPrimary);
            }
        }

        private void ShowDie(DiceInstance die)
        {
            if (_content == null) return;
            PlaytestUIHelpers.ClearChildren(_content);

            var (_, hdr) = PlaytestUIHelpers.CreateCard(_content,
                PlaytestUIStyles.BgCardHover, PlaytestUIStyles.BorderAccent);
            AddInlineText(hdr, die.diceData.displayName,
                PlaytestUIStyles.FontNormal, PlaytestUIStyles.ColAP, bold: true);
            AddBodyText(hdr, $"{die.diceData.diceType}  ·  {die.diceData.maxValue} yüzlü",
                PlaytestUIStyles.TextSecondary);

            var (_, statsBody) = PlaytestUIHelpers.CreateCard(_content,
                PlaytestUIStyles.BgCard, PlaytestUIStyles.BorderNormal);
            AddStatRow(statsBody, "AP MALİYET",  $"{die.diceData.apCost}");
            AddStatRow(statsBody, "KAPASİTE",    $"{die.currentUsedCapacity} / {die.diceData.capacity}");
            AddStatRow(statsBody, "ARALIK",      $"{die.diceData.minValue} – {die.diceData.maxValue}");
            AddStatRow(statsBody, "SATIN ALMA",  $"{die.diceData.purchaseCost}g");

            if (die.equippedBuffs.Count > 0)
            {
                PlaytestUIHelpers.CreateDivider(statsBody);
                foreach (var b in die.equippedBuffs)
                    AddStatRow(statsBody, "BUFF", b.buffData.displayName,
                        PlaytestUIStyles.ColSuccess);
            }
        }

        private void ShowFace(DieFaceSlot face)
        {
            if (_content == null) return;
            PlaytestUIHelpers.ClearChildren(_content);

            string stateStr = face.isLocked ? "KİLİTLİ"
                            : face.attachedBuff != null ? "DOLU"
                            : "BOŞ";
            Color stateCol  = face.isLocked ? PlaytestUIStyles.ColBoss
                            : face.attachedBuff != null ? PlaytestUIStyles.ColSuccess
                            : PlaytestUIStyles.TextDisabled;

            var (_, hdr) = PlaytestUIHelpers.CreateCard(_content,
                PlaytestUIStyles.BgCardHover, PlaytestUIStyles.BorderAccent);
            var r1 = MakeHRow(hdr, 22f);
            PlaytestUIHelpers.CreateBadge(r1.transform, $"{face.faceValue}",
                PlaytestUIStyles.BorderAccent, PlaytestUIStyles.ColAP, 13f);
            PlaytestUIHelpers.CreateBadge(r1.transform, stateStr,
                new Color(0.08f, 0.08f, 0.14f, 1f), stateCol, 11f);
            AddBodyText(hdr, face.TagsToDisplayString(), PlaytestUIStyles.TextSecondary);

            if (face.attachedBuff != null)
            {
                var (_, buffBody) = PlaytestUIHelpers.CreateCard(_content,
                    PlaytestUIStyles.BgCard, PlaytestUIStyles.BorderNormal);
                AddStatRow(buffBody, "BUFF",     face.attachedBuff.buffData.displayName, PlaytestUIStyles.ColSuccess);
                AddStatRow(buffBody, "TÜR",      BuffDisplayHelper.GetTypeLabel(face.attachedBuff.buffData));
                AddBodyText(buffBody,
                    BuffDisplayHelper.GetShortEffect(face.attachedBuff.buffData),
                    PlaytestUIStyles.TextPrimary);
            }
        }

        private void ShowGP(GlobalPassiveData data, int sellValue)
        {
            if (_content == null) return;
            PlaytestUIHelpers.ClearChildren(_content);

            var (_, hdr) = PlaytestUIHelpers.CreateCard(_content,
                PlaytestUIStyles.RarityBadgeBg(data.rarity), PlaytestUIStyles.BorderAccent);
            var r1 = MakeHRow(hdr, 22f);
            PlaytestUIHelpers.CreateBadge(r1.transform,
                PlaytestUIStyles.RarityLabel(data.rarity),
                PlaytestUIStyles.RarityBadgeBg(data.rarity),
                PlaytestUIStyles.RarityColor(data.rarity), 11f);
            AddInlineText(r1.transform, data.displayName,
                PlaytestUIStyles.FontNormal,
                PlaytestUIStyles.RarityColor(data.rarity), bold: true);

            var (_, statsBody) = PlaytestUIHelpers.CreateCard(_content,
                PlaytestUIStyles.BgCard, PlaytestUIStyles.BorderNormal);
            AddStatRow(statsBody, "FİYAT", $"{data.price}g");
            if (sellValue > 0) AddStatRow(statsBody, "SATIŞ", $"{sellValue}g");

            if (!string.IsNullOrEmpty(data.description))
            {
                PlaytestUIHelpers.CreateDivider(statsBody);
                AddBodyText(statsBody, data.description, PlaytestUIStyles.TextPrimary);
            }
        }

        private void ShowEmpty()
        {
            if (_content == null) return;
            PlaytestUIHelpers.ClearChildren(_content);

            var (_, hintBody) = PlaytestUIHelpers.CreateCard(_content,
                PlaytestUIStyles.BgCard, PlaytestUIStyles.BorderNormal);

            AddBodyText(hintBody, "Bir öğe incele:", PlaytestUIStyles.TextSecondary);
            PlaytestUIHelpers.AddSpacer(hintBody, 4f);
            AddBodyText(hintBody, "·  Market'te [?] ile buff incele",    PlaytestUIStyles.TextDisabled);
            AddBodyText(hintBody, "·  Zar panelinde zar seç",            PlaytestUIStyles.TextDisabled);
            AddBodyText(hintBody, "·  Envanter'de buff seç",             PlaytestUIStyles.TextDisabled);
            AddBodyText(hintBody, "·  Yüz detayı için yüz seç",         PlaytestUIStyles.TextDisabled);
        }

        // ── Helpers ────────────────────────────────────────────────────────

        private static void AddStatRow(Transform parent, string key, string val,
            Color? valColor = null)
        {
            var row = new GameObject("StatRow");
            row.transform.SetParent(parent, false);
            var hlg = row.AddComponent<HorizontalLayoutGroup>();
            hlg.spacing = 6f;
            hlg.childControlWidth    = false;
            hlg.childControlHeight   = true;
            hlg.childForceExpandWidth  = false;
            hlg.childForceExpandHeight = true;
            var le = row.AddComponent<LayoutElement>();
            le.preferredHeight = 16f;
            le.minHeight       = 16f;

            // Key
            var keyGo = new GameObject("K");
            keyGo.transform.SetParent(row.transform, false);
            var keyT = keyGo.AddComponent<TextMeshProUGUI>();
            keyT.text      = key;
            keyT.fontSize  = PlaytestUIStyles.FontMicro;
            keyT.color     = PlaytestUIStyles.TextSecondary;
            keyT.raycastTarget = false;
            keyT.alignment = TextAlignmentOptions.MidlineLeft;
            var keyLE = keyGo.AddComponent<LayoutElement>();
            keyLE.preferredWidth = 72f;
            keyLE.minWidth       = 72f;

            // Value
            var valGo = new GameObject("V");
            valGo.transform.SetParent(row.transform, false);
            var valT = valGo.AddComponent<TextMeshProUGUI>();
            valT.text      = val;
            valT.fontSize  = PlaytestUIStyles.FontMicro;
            valT.color     = valColor ?? PlaytestUIStyles.TextPrimary;
            valT.raycastTarget = false;
            valT.alignment = TextAlignmentOptions.MidlineLeft;
            valGo.AddComponent<LayoutElement>().flexibleWidth = 1f;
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
            t.raycastTarget      = false;
            t.textWrappingMode = TMPro.TextWrappingModes.Normal;
            t.overflowMode       = TextOverflowModes.Overflow;
        }

        private static void AddInlineText(Transform parent, string text, float size,
            Color color, bool bold = false)
        {
            var go = new GameObject("T");
            go.transform.SetParent(parent, false);
            var t = go.AddComponent<TextMeshProUGUI>();
            t.text      = bold ? $"<b>{text}</b>" : text;
            t.fontSize  = size;
            t.color     = color;
            t.richText  = true;
            t.raycastTarget = false;
            go.AddComponent<LayoutElement>().flexibleWidth = 1f;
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
    }
}
