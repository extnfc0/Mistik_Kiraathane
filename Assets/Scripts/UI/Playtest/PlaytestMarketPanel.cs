using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using MistikKiraathane.Buffs;
using MistikKiraathane.Core;

namespace MistikKiraathane.UI
{
    internal class PlaytestMarketPanel
    {
        private Transform   _marketContent;
        private GameManager _gm;
        private Action      _onRefresh;
        private Action<BuffData> _onInspect;

        internal void Build(Transform parent, GameManager gm, Action onRefresh, Action<BuffData> onInspect)
        {
            _gm        = gm;
            _onRefresh = onRefresh;
            _onInspect = onInspect;

            // Header bar
            PlaytestUIHelpers.CreateScreenHeader(parent, "◆  MARKET")
                .SetAnchorsOnParent(new Vector2(0f, 1f), new Vector2(1f, 1f),
                    new Vector2(0f, -38f), new Vector2(0f, 0f));

            _marketContent = PlaytestUIHelpers.CreateScrollArea("MarketScroll", parent,
                new Vector2(0f, 0f), new Vector2(1f, 1f),
                new Vector2(0f, 0f), new Vector2(0f, -40f));
        }

        internal void Refresh()
        {
            if (_marketContent == null) return;
            PlaytestUIHelpers.ClearChildren(_marketContent);

            var slots = _gm?.marketManager?.CurrentSlots;
            if (slots == null || slots.Count == 0)
            {
                AddEmptyState("Market empty or not yet refreshed.");
                return;
            }

            bool isMarket = _gm?.turnManager?.CurrentPhase == GamePhase.MarketPhase;
            int  gold     = _gm?.CurrentRun?.gold ?? 0;

            // ── Gold / affordability summary card ──────────────────────────
            var (_, summaryBody) = PlaytestUIHelpers.CreateCard(_marketContent,
                PlaytestUIStyles.BgCard, PlaytestUIStyles.BorderNormal);

            int affordable = 0;
            int cheapest   = int.MaxValue;
            foreach (var s in slots)
                if (!s.isSold && s.buffData != null)
                {
                    if (s.slotPrice < cheapest) cheapest = s.slotPrice;
                    if (gold >= s.slotPrice)    affordable++;
                }

            var goldRow = new GameObject("GoldRow");
            goldRow.transform.SetParent(summaryBody, false);
            var grHLG = goldRow.AddComponent<HorizontalLayoutGroup>();
            grHLG.spacing = 8f;
            grHLG.childControlWidth  = false;
            grHLG.childControlHeight = true;
            grHLG.childForceExpandWidth  = false;
            grHLG.childForceExpandHeight = true;
            var grLE = goldRow.AddComponent<LayoutElement>();
            grLE.preferredHeight = 24f;
            grLE.minHeight       = 24f;

            var goldT = AddInlineText(goldRow.transform,
                $"<color={PlaytestUIStyles.HexGold}><b>◆ {gold}g</b></color>", 15f);
            goldT.GetComponent<LayoutElement>().flexibleWidth = 0f;

            string statusStr;
            Color  statusCol;
            if (cheapest == int.MaxValue)
            { statusStr = "No items for sale"; statusCol = PlaytestUIStyles.TextDisabled; }
            else if (affordable > 0)
            { statusStr = $"{affordable} items affordable"; statusCol = PlaytestUIStyles.ColSuccess; }
            else
            { statusStr = $"Not enough gold (min {cheapest}g)"; statusCol = PlaytestUIStyles.ColBoss; }

            AddInlineText(goldRow.transform, statusStr, 13f, statusCol);

            // ── Offer cards ────────────────────────────────────────────────
            for (int i = 0; i < slots.Count; i++)
            {
                var slot = slots[i];
                if (slot.buffData == null) continue;
                int  ci      = i;
                bool canBuy  = gold >= slot.slotPrice && !slot.isSold;
                bool affordable2 = gold >= slot.slotPrice;

                Color border = slot.isSold     ? new Color(0.18f, 0.14f, 0.10f, 1f) // warm dim border for sold
                             : affordable2     ? PlaytestUIStyles.BorderNormal
                             :                   new Color(0.28f, 0.12f, 0.08f, 1f); // warm dark-red for unaffordable
                Color bg     = slot.isSold     ? new Color(0.09f, 0.07f, 0.05f, 1f) // warm very dark for sold
                             :                   PlaytestUIStyles.BgCard;

                var (_, body) = PlaytestUIHelpers.CreateCard(_marketContent, bg, border);

                // Row 1: rarity badge + item name
                var r1 = MakeHRow(body, 22f);
                PlaytestUIHelpers.CreateBadge(r1.transform,
                    PlaytestUIStyles.RarityLabel(slot.buffData.rarity),
                    PlaytestUIStyles.RarityBadgeBg(slot.buffData.rarity),
                    PlaytestUIStyles.RarityColor(slot.buffData.rarity), 11f);
                PlaytestUIHelpers.AddSpacer(r1.transform, 4f);
                var nameT = AddInlineText(r1.transform, slot.buffData.displayName, 15f,
                    PlaytestUIStyles.RarityColor(slot.buffData.rarity), bold: true);
                nameT.GetComponent<LayoutElement>().flexibleWidth = 1f;

                // Row 2: tags + capacity cost
                string tagsStr = BuffDisplayHelper.GetCompactTags(slot.buffData);
                string capStr  = $"Cap {slot.buffData.capacityCost}";
                string restriction = BuffDisplayHelper.GetRestrictionLabel(slot.buffData);
                string metaStr = string.IsNullOrEmpty(tagsStr) ? capStr
                    : $"{tagsStr}  ·  {capStr}";
                if (!string.IsNullOrEmpty(restriction)) metaStr += $"  [{restriction}]";
                AddBodyText(body, metaStr, PlaytestUIStyles.TextSecondary);

                // Row 3: price badge + buy/inspect/sold buttons
                var r3 = MakeHRow(body, 30f);

                if (slot.isSold)
                {
                    AddInlineText(r3.transform,
                        $"<color={PlaytestUIStyles.HexDim}>SOLD</color>", 13f);
                    var flex = new GameObject("Flex");
                    flex.transform.SetParent(r3.transform, false);
                    flex.AddComponent<LayoutElement>().flexibleWidth = 1f;
                }
                else
                {
                    // Price badge
                    PlaytestUIHelpers.CreateBadge(r3.transform,
                        $"◆ {slot.slotPrice}g",
                        affordable2 ? PlaytestUIStyles.BtnGold : new Color(0.25f, 0.08f, 0.08f, 1f),
                        affordable2 ? PlaytestUIStyles.ColGold  : PlaytestUIStyles.ColBoss,
                        13f);

                    var flex = new GameObject("Flex");
                    flex.transform.SetParent(r3.transform, false);
                    flex.AddComponent<LayoutElement>().flexibleWidth = 1f;

                    // Inspect button
                    var inspBuff = slot.buffData;
                    var inspBtn  = AddRowBtn(r3.transform, "[?]", 32f,
                        () => _onInspect?.Invoke(inspBuff),
                        PlaytestUIStyles.BtnMuted);

                    // Buy button
                    int   slotIdx = ci;
                    Color buyCol  = canBuy ? PlaytestUIStyles.BtnSuccess
                                          : new Color(0.18f, 0.14f, 0.08f, 0.5f); // warm dim for unaffordable
                    var buyBtn = AddRowBtn(r3.transform,
                        "BUY",
                        70f,
                        () => {
                            if (_gm.turnManager.CurrentPhase != GamePhase.MarketPhase)
                            { EventBus.FireLogMessage("Market only available during Market Phase."); return; }
                            var e = _gm.marketManager.BuyBuff(slotIdx);
                            if (e != null) EventBus.FireLogMessage(e);
                            _onRefresh?.Invoke();
                        },
                        buyCol);
                    buyBtn.interactable = isMarket && canBuy;
                }
            }

            // ── Actions card (Reroll / Level Up) ──────────────────────────
            var (_, actBody) = PlaytestUIHelpers.CreateCard(_marketContent,
                PlaytestUIStyles.BgCard, PlaytestUIStyles.BorderNormal);

            int rerollCost = _gm?.marketManager?.CurrentRerollCost ?? 0;
            var actRow = MakeHRow(actBody, 34f);
            var rerollBtn = AddRowBtn(actRow.transform,
                $"↺  REROLL  ({rerollCost}g)", -1f,
                () => {
                    if (_gm.turnManager.CurrentPhase != GamePhase.MarketPhase)
                    { EventBus.FireLogMessage("Market only available during Market Phase."); return; }
                    var e = _gm.marketManager.RerollMarket();
                    if (e != null) EventBus.FireLogMessage(e);
                    _onRefresh?.Invoke();
                },
                PlaytestUIStyles.BtnWarning);
            var rerollBtnLE = rerollBtn.gameObject.GetComponent<LayoutElement>() ??
                              rerollBtn.gameObject.AddComponent<LayoutElement>();
            rerollBtnLE.flexibleWidth = 1f;
            rerollBtn.interactable = isMarket;

            bool maxLvl = _gm?.CurrentRun != null && _gm.CurrentRun.marketLevel >= GameConstants.MaxMarketLevel;
            if (!maxLvl)
            {
                int nc = 0;
                if (_gm?.CurrentRun != null)
                    foreach (var lvl in _gm.marketLevelData)
                        if (lvl.level == _gm.CurrentRun.marketLevel + 1) { nc = lvl.levelUpCost; break; }

                var lvlBtn = AddRowBtn(actRow.transform,
                    $"↑  LEVEL UP  ({nc}g)", -1f,
                    () => {
                        if (_gm.turnManager.CurrentPhase != GamePhase.MarketPhase)
                        { EventBus.FireLogMessage("Market only available during Market Phase."); return; }
                        var e = _gm.marketManager.LevelUpMarket();
                        if (e != null) EventBus.FireLogMessage(e);
                        _onRefresh?.Invoke();
                    },
                    PlaytestUIStyles.BtnLevelUp);
                var lvlBtnLE = lvlBtn.gameObject.GetComponent<LayoutElement>() ??
                               lvlBtn.gameObject.AddComponent<LayoutElement>();
                lvlBtnLE.flexibleWidth = 1f;
                lvlBtn.interactable = isMarket;
            }
        }

        // ── Private helpers ────────────────────────────────────────────────

        private void AddEmptyState(string msg)
        {
            var (_, body) = PlaytestUIHelpers.CreateCard(_marketContent,
                PlaytestUIStyles.BgCard, PlaytestUIStyles.BorderNormal);
            AddBodyText(body, msg, PlaytestUIStyles.TextDisabled);
        }

        private static GameObject MakeHRow(Transform parent, float height)
        {
            var go = new GameObject("HRow");
            go.transform.SetParent(parent, false);
            var hlg = go.AddComponent<HorizontalLayoutGroup>();
            hlg.spacing = 4f;
            hlg.childControlWidth    = false;
            hlg.childControlHeight   = true;
            hlg.childForceExpandWidth  = false;
            hlg.childForceExpandHeight = true;
            var le = go.AddComponent<LayoutElement>();
            le.preferredHeight = height;
            le.minHeight       = height;
            return go;
        }

        private static TextMeshProUGUI AddInlineText(Transform parent, string text,
            float size, Color? color = null, bool bold = false)
        {
            var go = new GameObject("T");
            go.transform.SetParent(parent, false);
            var t = go.AddComponent<TextMeshProUGUI>();
            t.text      = bold ? $"<b>{text}</b>" : text;
            t.fontSize  = size;
            t.color     = color ?? PlaytestUIStyles.TextPrimary;
            t.richText  = true;
            t.raycastTarget = false;
            t.alignment = TextAlignmentOptions.MidlineLeft;
            go.AddComponent<LayoutElement>().flexibleWidth = 0f;
            return t;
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
            t.textWrappingMode = TMPro.TextWrappingModes.Normal;
            t.overflowMode    = TextOverflowModes.Overflow;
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
