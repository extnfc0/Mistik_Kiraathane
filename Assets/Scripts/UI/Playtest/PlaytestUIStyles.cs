using UnityEngine;
using MistikKiraathane.Buffs;
using MistikKiraathane.Core;

namespace MistikKiraathane.UI
{
    internal static class PlaytestUIStyles
    {
        // === Deep background layers ===
        internal static readonly Color BgRoot     = new Color(0.031f, 0.031f, 0.078f, 1f); // #080814
        internal static readonly Color BgRail     = new Color(0.059f, 0.059f, 0.133f, 1f); // #0F0F22
        internal static readonly Color BgHeader   = new Color(0.078f, 0.059f, 0.157f, 1f); // #141028
        internal static readonly Color BgCard     = new Color(0.082f, 0.082f, 0.157f, 1f); // #141428
        internal static readonly Color BgCardHover= new Color(0.11f,  0.11f,  0.22f,  1f); // #1C1C38
        internal static readonly Color BgFeedback = new Color(0.039f, 0.039f, 0.094f, 1f); // #0A0A18
        internal static readonly Color BgBoss     = new Color(0.18f,  0.04f,  0.04f,  1f); // #2E0A0A
        internal static readonly Color BgBossCard = new Color(0.22f,  0.05f,  0.05f,  1f); // #380D0D

        // Legacy aliases (keep compiling)
        internal static readonly Color BgTopBar    = BgHeader;
        internal static readonly Color BgLeft      = BgRail;
        internal static readonly Color BgShop      = BgCard;
        internal static readonly Color BgMarket    = BgCard;
        internal static readonly Color BgInventory = BgCard;
        internal static readonly Color BgRight     = BgCard;

        // === Border / divider ===
        internal static readonly Color BorderNormal = new Color(0.165f, 0.165f, 0.314f, 1f); // #2A2A50
        internal static readonly Color BorderAccent = new Color(0.267f, 0.267f, 0.667f, 1f); // #4444AA
        internal static readonly Color BorderBoss   = new Color(0.6f,   0.15f,  0.15f,  1f); // #992626
        internal static readonly Color Divider      = new Color(0.15f,  0.15f,  0.28f,  0.8f);

        // === Nav button states ===
        internal static readonly Color BtnNavActive   = new Color(0.267f, 0.267f, 0.620f, 1f);
        internal static readonly Color BtnNavInactive = new Color(0.10f,  0.10f,  0.22f,  1f);

        // === Resource colors ===
        internal static readonly Color ColHP      = new Color(1f,    0.333f, 0.333f, 1f); // #FF5555
        internal static readonly Color ColAP      = new Color(0.267f,0.867f, 0.867f, 1f); // #44DDDD
        internal static readonly Color ColGold    = new Color(1f,    0.843f, 0f,     1f); // #FFD700
        internal static readonly Color ColDamage  = new Color(1f,    0.533f, 0.267f, 1f); // #FF8844
        internal static readonly Color ColSuccess = new Color(0.267f,1f,    0.533f,  1f); // #44FF88
        internal static readonly Color ColBoss    = new Color(1f,    0.267f, 0.267f, 1f); // #FF4444
        internal static readonly Color ColPhase   = new Color(0.533f,0.8f,  1f,     1f); // #88CCFF

        // === Text colors ===
        internal static readonly Color TextPrimary   = new Color(0.867f, 0.867f, 0.933f, 1f); // #DDDDEF
        internal static readonly Color TextSecondary = new Color(0.467f, 0.467f, 0.667f, 1f); // #7777AA
        internal static readonly Color TextDisabled  = new Color(0.267f, 0.267f, 0.40f,  1f); // #444466
        internal static readonly Color TextHeader    = new Color(0.8f,   0.8f,   1f,    1f);  // #CCCCFF

        // === Badge backgrounds ===
        internal static readonly Color BadgeCommon    = new Color(0.22f, 0.22f, 0.22f, 1f);
        internal static readonly Color BadgeUncommon  = new Color(0.10f, 0.30f, 0.10f, 1f);
        internal static readonly Color BadgeRare      = new Color(0.08f, 0.18f, 0.40f, 1f);
        internal static readonly Color BadgeLegendary = new Color(0.35f, 0.22f, 0.02f, 1f);
        internal static readonly Color BadgeBoss      = new Color(0.50f, 0.04f, 0.04f, 1f);
        internal static readonly Color BadgeMarket    = new Color(0.10f, 0.18f, 0.10f, 1f);
        internal static readonly Color BadgeRoll      = new Color(0.04f, 0.18f, 0.40f, 1f);

        // === Button colors ===
        internal static readonly Color BtnPrimary   = new Color(0.15f, 0.22f, 0.55f, 1f);
        internal static readonly Color BtnSuccess   = new Color(0.10f, 0.40f, 0.15f, 1f);
        internal static readonly Color BtnDanger    = new Color(0.55f, 0.10f, 0.10f, 1f);
        internal static readonly Color BtnWarning   = new Color(0.50f, 0.35f, 0.04f, 1f);
        internal static readonly Color BtnMuted     = new Color(0.16f, 0.16f, 0.28f, 1f);
        internal static readonly Color BtnGold      = new Color(0.40f, 0.28f, 0.02f, 1f);
        internal static readonly Color BtnBoss      = new Color(0.65f, 0.08f, 0.08f, 1f);

        // Legacy button aliases
        internal static readonly Color BtnRoll      = BtnPrimary;
        internal static readonly Color BtnSelect    = BtnMuted;
        internal static readonly Color BtnSelected  = BtnSuccess;
        internal static readonly Color BtnBuyBuff   = BtnSuccess;
        internal static readonly Color BtnReroll    = BtnWarning;
        internal static readonly Color BtnLevelUp   = new Color(0.4f, 0.1f, 0.6f, 1f);
        internal static readonly Color BtnShopBuy   = BtnPrimary;
        internal static readonly Color BtnEquip     = BtnPrimary;
        internal static readonly Color BtnEnterRoll = BtnSuccess;
        internal static readonly Color BtnEndTurn   = BtnDanger;
        internal static readonly Color BtnPassTurn  = BtnWarning;
        internal static readonly Color BtnNewRun    = BtnMuted;
        internal static readonly Color BtnStartBoss = BtnBoss;

        // === Font sizes ===
        internal const float FontHero   = 26f;
        internal const float FontTitle  = 18f;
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
        internal const float CardOffer     = 120f;
        internal const float CardInventory = 90f;

        // === Rich-text hex strings for TMP color tags ===
        internal const string HexHP       = "#FF5555";
        internal const string HexGold     = "#FFD700";
        internal const string HexBoss     = "#FF4444";
        internal const string HexBossWarn = "#FFCC00";
        internal const string HexSuccess  = "#44FF88";
        internal const string HexPhase    = "#88CCFF";
        internal const string HexAP       = "#44DDDD";
        internal const string HexDamage   = "#FF8844";
        internal const string HexMuted    = "#7777AA";
        internal const string HexDim      = "#444466";
        internal const string HexPrimary  = "#DDDDEF";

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
