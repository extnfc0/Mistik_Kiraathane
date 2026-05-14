using System;
using UnityEngine;
using MistikKiraathane.Core;

namespace MistikKiraathane.UI
{
    internal class PlaytestMarketPanel
    {
        private Transform _marketContent;
        private GameManager _gm;
        private Action _onRefresh;

        internal void Build(Transform parent, GameManager gm, Action onRefresh)
        {
            _gm        = gm;
            _onRefresh = onRefresh;

            PlaytestUIHelpers.CreateText("MarketTitle", parent,
                "■ MARKET", PlaytestUIStyles.FontTitle, Color.yellow)
                .SetAnchorsOnParent(new Vector2(0f, 1f), new Vector2(1f, 1f),
                    new Vector2(4f, -32f), new Vector2(-4f, 0f));

            _marketContent = PlaytestUIHelpers.CreateScrollArea("MarketScroll", parent,
                new Vector2(0f, 0f), new Vector2(1f, 1f),
                new Vector2(0f, 0f), new Vector2(0f, -36f));
        }

        internal void Refresh()
        {
            if (_marketContent == null) return;
            PlaytestUIHelpers.ClearChildren(_marketContent);
            var slots = _gm?.marketManager?.CurrentSlots;
            if (slots == null || slots.Count == 0)
            { PlaytestUIHelpers.AddEmptyRow(_marketContent, "Market boş veya henüz yenilenmedi."); return; }

            bool isMarket = _gm?.turnManager?.CurrentPhase == GamePhase.MarketPhase;

            for (int i = 0; i < slots.Count; i++)
            {
                var slot = slots[i];
                if (slot.buffData == null) continue;
                int   ci    = i;
                Color rowBg = slot.isSold ? new Color(0.1f, 0.1f, 0.1f) : new Color(0.12f, 0.12f, 0.18f);
                var   row   = PlaytestUIHelpers.MakeHRow(_marketContent, rowBg, PlaytestUIStyles.RowMarket);

                string compactTags = BuffDisplayHelper.GetCompactTags(slot.buffData);
                string shortEffect = string.IsNullOrEmpty(slot.buffData.description)
                    ? "Aciklama yok." : BuffDisplayHelper.GetShortEffect(slot.buffData);
                string line2 = $"{slot.slotPrice}g  Cap:{slot.buffData.capacityCost}";
                string restriction = BuffDisplayHelper.GetRestrictionLabel(slot.buffData);
                if (!string.IsNullOrEmpty(restriction)) line2 += $"  [{restriction}]";
                string lbl = $"[{slot.buffData.rarity}] {slot.buffData.displayName}  {compactTags}\n" +
                             $"{line2}\n" +
                             shortEffect;
                PlaytestUIHelpers.AddIconCell(row.transform,
                    PlaytestIconProvider.GetBuffIcon(slot.buffData), 28f);
                PlaytestUIHelpers.AddLblCell(row.transform, lbl,
                    PlaytestUIStyles.FontMicro, PlaytestUIStyles.RarityColor(slot.buffData.rarity), -1f);

                if (slot.isSold)
                {
                    PlaytestUIHelpers.AddLblCell(row.transform, "[SATILDI]", PlaytestUIStyles.FontNormal, Color.gray, 90f);
                }
                else
                {
                    bool canBuy = _gm?.CurrentRun != null && _gm.CurrentRun.gold >= slot.slotPrice;
                    var  buyBtn = PlaytestUIHelpers.AddBtnCell(row.transform,
                        $"[AL\n{slot.slotPrice}g]", 90f,
                        () => {
                            if (_gm.turnManager.CurrentPhase != GamePhase.MarketPhase)
                            { EventBus.FireLogMessage("Market sadece Market Fazında kullanılabilir."); return; }
                            var e = _gm.marketManager.BuyBuff(ci);
                            if (e != null) EventBus.FireLogMessage(e);
                            _onRefresh?.Invoke();
                        },
                        PlaytestUIStyles.BtnBuyBuff);
                    buyBtn.interactable = isMarket && canBuy;
                }
            }

            // Reroll / Level Up action row
            var actRow = PlaytestUIHelpers.MakeHRow(_marketContent,
                new Color(0f, 0f, 0f, 0f), PlaytestUIStyles.RowActions);
            var ld = _gm.marketManager.CurrentLevelData;

            int rerollCost = _gm?.marketManager?.CurrentRerollCost ?? 0;
            var rerollBtn = PlaytestUIHelpers.AddBtnCell(actRow.transform,
                $"[REROLL\n{rerollCost}g]", 135f,
                () => {
                    if (_gm.turnManager.CurrentPhase != GamePhase.MarketPhase)
                    { EventBus.FireLogMessage("Market sadece Market Fazında kullanılabilir."); return; }
                    var e = _gm.marketManager.RerollMarket();
                    if (e != null) EventBus.FireLogMessage(e);
                    _onRefresh?.Invoke();
                },
                PlaytestUIStyles.BtnReroll);
            rerollBtn.interactable = isMarket;

            bool maxLvl = _gm?.CurrentRun != null && _gm.CurrentRun.marketLevel >= GameConstants.MaxMarketLevel;
            if (!maxLvl)
            {
                int nc = 0;
                if (_gm?.CurrentRun != null)
                    foreach (var lvl in _gm.marketLevelData)
                        if (lvl.level == _gm.CurrentRun.marketLevel + 1) { nc = lvl.levelUpCost; break; }

                var levelBtn = PlaytestUIHelpers.AddBtnCell(actRow.transform,
                    $"[LEVEL UP\n{nc}g]", 150f,
                    () => {
                        if (_gm.turnManager.CurrentPhase != GamePhase.MarketPhase)
                        { EventBus.FireLogMessage("Market sadece Market Fazında kullanılabilir."); return; }
                        var e = _gm.marketManager.LevelUpMarket();
                        if (e != null) EventBus.FireLogMessage(e);
                        _onRefresh?.Invoke();
                    },
                    PlaytestUIStyles.BtnLevelUp);
                levelBtn.interactable = isMarket;
            }
        }
    }
}
