using UnityEngine;
using MistikKiraathane.Buffs;
using MistikKiraathane.Core;

namespace MistikKiraathane.UI
{
    internal static class PlaytestUIStyles
    {
        // === Deep background layers (warm dark kahvehane palette) ===
        internal static readonly Color BgRoot      = new Color(0.051f, 0.039f, 0.027f, 1f); // #0D0A07
        internal static readonly Color BgRail      = new Color(0.082f, 0.063f, 0.035f, 1f); // #151009
        internal static readonly Color BgHeader    = new Color(0.122f, 0.094f, 0.063f, 1f); // #1F1810
        internal static readonly Color BgCard      = new Color(0.141f, 0.110f, 0.071f, 1f); // #241C12
        internal static readonly Color BgCardHover = new Color(0.196f, 0.153f, 0.098f, 1f); // #322719
        internal static readonly Color BgCardInner = new Color(0.102f, 0.078f, 0.047f, 1f); // #1A1408 — NEW inner inset
        internal static readonly Color BgSurface   = new Color(0.176f, 0.137f, 0.086f, 1f); // #2D2316 — NEW mid-surface
        internal static readonly Color BgScrim     = new Color(0f,     0f,     0f,     0.72f); // rgba(0,0,0,0.72)
        internal static readonly Color BgFeedback  = new Color(0.102f, 0.078f, 0.047f, 1f); // BgCardInner alias
        internal static readonly Color BgBoss      = new Color(0.18f,  0.04f,  0.04f,  1f);
        internal static readonly Color BgBossCard  = new Color(0.22f,  0.05f,  0.05f,  1f);

        // Legacy aliases (keep compiling)
        internal static readonly Color BgTopBar    = BgHeader;
        internal static readonly Color BgLeft      = BgRail;
        internal static readonly Color BgShop      = BgCard;
        internal static readonly Color BgMarket    = BgCard;
        internal static readonly Color BgInventory = BgCard;
        internal static readonly Color BgRight     = BgCard;

        // === Border / divider ===
        internal static readonly Color BorderNormal = new Color(0.259f, 0.200f, 0.125f, 1f); // #423320 warm leather-brown
        internal static readonly Color BorderAccent = new Color(0.698f, 0.522f, 0.161f, 1f); // #B28529 tarnished gold
        internal static readonly Color BorderGold   = new Color(0.855f, 0.647f, 0.125f, 1f); // #DAA520 NEW highlight/active
        internal static readonly Color BorderBoss   = new Color(0.6f,   0.15f,  0.15f,  1f);
        internal static readonly Color Divider      = new Color(0.259f, 0.200f, 0.125f, 0.6f); // warm leather divider

        // === Nav button states ===
        internal static readonly Color BtnNavActive   = new Color(0.502f, 0.376f, 0.102f, 1f); // #80601A muted gold
        internal static readonly Color BtnNavInactive = new Color(0.122f, 0.094f, 0.063f, 1f); // #1F1810 matches BgHeader

        // === Resource colors ===
        internal static readonly Color ColHP      = new Color(0.788f, 0.251f, 0.251f, 1f); // #C94040 warm red
        internal static readonly Color ColAP      = new Color(0.467f, 0.867f, 0.800f, 1f); // #77DDCC warmer teal
        internal static readonly Color ColGold    = new Color(1f,     0.776f, 0.271f, 1f); // #FFC645 amber-gold
        internal static readonly Color ColDamage  = new Color(1f,     0.533f, 0.267f, 1f); // #FF8844
        internal static readonly Color ColSuccess = new Color(0.267f, 1f,     0.533f, 1f); // #44FF88
        internal static readonly Color ColBoss    = new Color(1f,     0.267f, 0.267f, 1f); // #FF4444
        internal static readonly Color ColPhase   = new Color(0.533f, 0.8f,   1f,    1f);  // #88CCFF

        // === Text colors (warm) ===
        internal static readonly Color TextPrimary   = new Color(0.918f, 0.878f, 0.800f, 1f); // #EAE0CC warm cream
        internal static readonly Color TextSecondary = new Color(0.545f, 0.459f, 0.337f, 1f); // #8B7556 aged parchment
        internal static readonly Color TextDisabled  = new Color(0.310f, 0.255f, 0.180f, 1f); // #4F412E
        internal static readonly Color TextHeader    = new Color(1f,     0.894f, 0.686f, 1f); // #FFE4AF warm golden

        // === Badge backgrounds (warm) ===
        internal static readonly Color BadgeCommon    = new Color(0.271f, 0.251f, 0.196f, 1f); // #454032 weathered iron
        internal static readonly Color BadgeUncommon  = new Color(0.10f,  0.30f,  0.10f,  1f);
        internal static readonly Color BadgeRare      = new Color(0.063f, 0.141f, 0.380f, 1f); // #102461 deep sapphire
        internal static readonly Color BadgeLegendary = new Color(0.420f, 0.271f, 0.024f, 1f); // #6B4506 amber leather
        internal static readonly Color BadgeBoss      = new Color(0.50f,  0.04f,  0.04f,  1f);
        internal static readonly Color BadgeMarket    = new Color(0.10f,  0.18f,  0.10f,  1f);
        internal static readonly Color BadgeRoll      = new Color(0.04f,  0.18f,  0.40f,  1f);

        // === Button colors (warm) ===
        internal static readonly Color BtnPrimary   = new Color(0.545f, 0.373f, 0.063f, 1f); // #8B5F10 warm amber action
        internal static readonly Color BtnSuccess   = new Color(0.10f,  0.40f,  0.15f,  1f);
        internal static readonly Color BtnDanger    = new Color(0.55f,  0.10f,  0.10f,  1f);
        internal static readonly Color BtnWarning   = new Color(0.50f,  0.35f,  0.04f,  1f);
        internal static readonly Color BtnMuted     = new Color(0.184f, 0.153f, 0.110f, 1f); // #2F271C
        internal static readonly Color BtnGold      = new Color(0.600f, 0.435f, 0.082f, 1f); // #996F15
        internal static readonly Color BtnBoss      = new Color(0.65f,  0.08f,  0.08f,  1f);

        // Legacy button aliases
        internal static readonly Color BtnRoll      = BtnPrimary;
        internal static readonly Color BtnSelect    = BtnMuted;
        internal static readonly Color BtnSelected  = BtnSuccess;
        internal static readonly Color BtnBuyBuff   = BtnSuccess;
        internal static readonly Color BtnReroll    = BtnWarning;
        internal static readonly Color BtnLevelUp   = new Color(0.4f,   0.1f,   0.6f,   1f);
        internal static readonly Color BtnShopBuy   = BtnPrimary;
        internal static readonly Color BtnEquip     = BtnPrimary;
        internal static readonly Color BtnEnterRoll = BtnSuccess;
        internal static readonly Color BtnEndTurn   = BtnDanger;
        internal static readonly Color BtnPassTurn  = BtnWarning;
        internal static readonly Color BtnNewRun    = BtnMuted;
        internal static readonly Color BtnStartBoss = BtnBoss;

        // === Font sizes ===
        internal const float FontHero   = 28f; // was 26
        internal const float FontTitle  = 19f; // was 18
        internal const float FontStat   = 22f;
        internal const float FontNormal = 16f;
        internal const float FontSmall  = 14f;
        internal const float FontMicro  = 13f;

        // === Row heights (legacy, kept for panels not yet redesigned) ===
        internal const float RowDice      = 80f;
        internal const float RowMarket    = 130f;
        internal const float RowInventory = 100f;
        internal const float RowCtrl      = 52f;
        internal const float RowShopBtn   = 44f;
        internal const float RowActions   = 58f;

        // === Card heights ===
        internal const float CardDie       = 110f;
        internal const float CardOffer     = 136f; // was 120
        internal const float CardInventory = 100f; // was 90

        // === Rich-text hex strings for TMP color tags ===
        internal const string HexHP       = "#C94040";
        internal const string HexGold     = "#FFC645";
        internal const string HexBoss     = "#FF4444";
        internal const string HexBossWarn = "#FFCC00";
        internal const string HexSuccess  = "#44FF88";
        internal const string HexPhase    = "#88CCFF";
        internal const string HexAP       = "#77DDCC";
        internal const string HexDamage   = "#FF8844";
        internal const string HexMuted    = "#8B7556";
        internal const string HexDim      = "#4F412E";
        internal const string HexPrimary  = "#EAE0CC";

        internal static Color RarityColor(BuffRarity r)
        {
            switch (r)
            {
                case BuffRarity.Common:    return new Color(0.80f, 0.80f, 0.80f, 1f);
                case BuffRarity.Uncommon:  return new Color(0.50f, 1.00f, 0.50f, 1f);
                case BuffRarity.Rare:      return new Color(0.40f, 0.85f, 1.00f, 1f);
                case BuffRarity.Legendary: return new Color(1.00f, 0.65f, 0.00f, 1f);
                default:                   return Color.white;
            }
        }

        internal static Color RarityBadgeBg(BuffRarity r)
        {
            switch (r)
            {
                case BuffRarity.Common:    return BadgeCommon;
                case BuffRarity.Uncommon:  return BadgeUncommon;
                case BuffRarity.Rare:      return BadgeRare;
                case BuffRarity.Legendary: return BadgeLegendary;
                default:                   return BadgeCommon;
            }
        }

        internal static string RarityLabel(BuffRarity r)
        {
            switch (r)
            {
                case BuffRarity.Common:    return "COMMON";
                case BuffRarity.Uncommon:  return "UNCOMMON";
                case BuffRarity.Rare:      return "RARE";
                case BuffRarity.Legendary: return "LEGENDARY";
                default:                   return "?";
            }
        }

        internal static Color PhaseColor(GamePhase p)
        {
            switch (p)
            {
                case GamePhase.MarketPhase: return ColGold;
                case GamePhase.RollPhase:   return ColAP;
                default:                    return TextSecondary;
            }
        }

        internal static string PhaseLabel(GamePhase p)
        {
            switch (p)
            {
                case GamePhase.MarketPhase: return "MARKET PHASE";
                case GamePhase.RollPhase:   return "ROLL PHASE";
                default:                    return p.ToString().ToUpper();
            }
        }
    }
}
