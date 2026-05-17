using UnityEngine;
using MistikKiraathane.Buffs;

namespace MistikKiraathane.UI
{
    internal static class PlaytestUIStyles
    {
        // Panel background colors
        internal static readonly Color BgRoot      = new Color(0.07f, 0.07f, 0.09f, 1f);
        internal static readonly Color BgRail      = new Color(0.04f, 0.04f, 0.12f, 1f);
        internal static readonly Color BgHeader    = new Color(0.06f, 0.06f, 0.18f, 1f);
        internal static readonly Color BgTopBar    = new Color(0.04f, 0.04f, 0.18f, 1f);
        internal static readonly Color BgLeft      = new Color(0.09f, 0.09f, 0.13f, 1f);
        internal static readonly Color BgShop      = new Color(0.07f, 0.1f,  0.17f, 1f);
        internal static readonly Color BgMarket    = new Color(0.08f, 0.08f, 0.14f, 1f);
        internal static readonly Color BgInventory = new Color(0.08f, 0.11f, 0.08f, 1f);
        internal static readonly Color BgRight     = new Color(0.08f, 0.06f, 0.08f, 1f);
        internal static readonly Color BgFeedback  = new Color(0.05f, 0.05f, 0.10f, 1f);

        // Nav button states
        internal static readonly Color BtnNavActive   = new Color(0.28f, 0.28f, 0.62f, 1f);
        internal static readonly Color BtnNavInactive = new Color(0.10f, 0.10f, 0.22f, 1f);

        // Font sizes
        internal const float FontTitle  = 18f;
        internal const float FontStat   = 20f;
        internal const float FontNormal = 16f;
        internal const float FontSmall  = 15f;
        internal const float FontMicro  = 14f;

        // Row heights
        internal const float RowDice      = 80f;
        internal const float RowMarket    = 130f;
        internal const float RowInventory = 100f;
        internal const float RowCtrl      = 52f;
        internal const float RowShopBtn   = 44f;
        internal const float RowActions   = 58f;

        // Button colors
        internal static readonly Color BtnRoll      = new Color(0.1f,  0.2f,  0.6f);
        internal static readonly Color BtnSelect    = new Color(0.28f, 0.28f, 0.28f);
        internal static readonly Color BtnSelected  = new Color(0.05f, 0.45f, 0.05f);
        internal static readonly Color BtnBuyBuff   = new Color(0.1f,  0.45f, 0.15f);
        internal static readonly Color BtnReroll    = new Color(0.5f,  0.3f,  0.05f);
        internal static readonly Color BtnLevelUp   = new Color(0.4f,  0.1f,  0.6f);
        internal static readonly Color BtnShopBuy   = new Color(0.15f, 0.2f,  0.45f);
        internal static readonly Color BtnEquip     = new Color(0.1f,  0.35f, 0.65f);
        internal static readonly Color BtnEnterRoll = new Color(0.1f,  0.5f,  0.1f);
        internal static readonly Color BtnEndTurn   = new Color(0.55f, 0.1f,  0.1f);
        internal static readonly Color BtnPassTurn  = new Color(0.5f,  0.4f,  0.05f);
        internal static readonly Color BtnNewRun    = new Color(0.1f,  0.1f,  0.6f);
        internal static readonly Color BtnStartBoss = new Color(0.65f, 0.1f,  0.1f);

        // Rich-text hex strings for TMP color tags
        internal const string HexHP       = "#FF5555";
        internal const string HexGold     = "#FFD700";
        internal const string HexBoss     = "#FF7700";
        internal const string HexBossWarn = "#FFCC00";
        internal const string HexSuccess  = "#44FF88";
        internal const string HexPhase    = "#88CCFF";
        internal const string HexAP       = "#88FFDD";
        internal const string HexMuted    = "#888888";
        internal const string HexDim      = "#555555";

        internal static Color RarityColor(BuffRarity r)
        {
            switch (r)
            {
                case BuffRarity.Common:    return Color.white;
                case BuffRarity.Uncommon:  return new Color(0.5f, 1f, 0.5f);
                case BuffRarity.Rare:      return new Color(0.4f, 0.85f, 1f);
                case BuffRarity.Legendary: return new Color(1f, 0.65f, 0f);
                default:                   return Color.white;
            }
        }
    }
}
