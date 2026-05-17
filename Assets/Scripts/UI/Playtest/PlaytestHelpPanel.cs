using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace MistikKiraathane.UI
{
    internal class PlaytestHelpPanel
    {
        internal void Build(Transform parent)
        {
            var content = PlaytestUIHelpers.CreateScrollArea("HelpScroll", parent,
                Vector2.zero, Vector2.one,
                new Vector2(6f, 6f), new Vector2(-6f, -6f));

            AddSectionCard(content, "GAME LOOP", PlaytestUIStyles.BadgeRoll,
                "1.  Market Phase — buy buffs, equip them to your dice.\n" +
                "2.  Roll Phase — roll your dice, accumulate damage.\n" +
                "3.  End Turn — if damage ≥ target, earn gold and continue.\n" +
                "    Miss the target and you lose 1 HP.",
                PlaytestUIStyles.TextPrimary);

            AddSectionCard(content, "RESOURCES", PlaytestUIStyles.BtnGold,
                $"❤  HP      Start with 3. Reach 0 and the run ends.\n" +
                $"◆  GOLD   Start with 30g. Earn more by hitting targets.\n" +
                $"⬡  AP     5 AP refreshed each turn, max 8. Each roll costs 1 AP.\n" +
                $"   DMG   In Roll Phase you must reach the target damage value.",
                PlaytestUIStyles.TextPrimary);

            AddSectionCard(content, "BOSS TURN  (T8, T16...)", PlaytestUIStyles.BadgeBoss,
                "A boss appears every 8 turns.\n" +
                "Miss the target and you lose 1 HP.\n" +
                "⚠  When you see the warning, prepare a strong build for the next turn!",
                PlaytestUIStyles.ColBoss);

            AddSectionCard(content, "BUFFS", PlaytestUIStyles.BadgeUncommon,
                "Market → buy buff → goes to Inventory.\n" +
                "Inventory → equip to a die (capacity limited).\n\n" +
                "Passive buff:       Equip to the whole die; triggers on any roll.\n" +
                "Face-aware buff:    Attach to a specific face; triggers only when that face lands.\n\n" +
                "Equip: select buff in Inventory → select die/face in left panel → ATTACH.",
                PlaytestUIStyles.TextPrimary);

            AddSectionCard(content, "PASSIVES", PlaytestUIStyles.BadgeRare,
                "3 permanent passive slots — affect all dice and every turn.\n" +
                "From Turn 2, 2 passive offers appear each Market Phase.\n" +
                "Use [?] to view the detail card for any passive.",
                PlaytestUIStyles.TextPrimary);

            AddSectionCard(content, "MARKET TIPS", PlaytestUIStyles.BadgeMarket,
                "REROLL:    Refresh the market offers. Cost increases each reroll.\n" +
                "LEVEL UP:  Unlocks rarer items. Irreversible — use carefully.\n" +
                "BUY button is disabled if you don't have enough gold.",
                PlaytestUIStyles.TextPrimary);

            AddSectionCard(content, "DICE SHOP", PlaytestUIStyles.BadgeRoll,
                "Buy additional dice. All dice roll automatically each turn.\n" +
                "More dice = more damage + more buff capacity.",
                PlaytestUIStyles.TextPrimary);

            AddSectionCard(content, "CONTROLS", PlaytestUIStyles.BadgeCommon,
                "START ROLL  — active in Market Phase.\n" +
                "END TURN    — active in Roll Phase; resolves the turn.\n" +
                "SKIP        — pass the turn without dealing damage.\n" +
                "NEW RUN     — start a new run.",
                PlaytestUIStyles.TextSecondary);

            // Start hint
            var hintGo = new GameObject("StartHint");
            hintGo.transform.SetParent(content, false);
            var hintT = hintGo.AddComponent<TextMeshProUGUI>();
            hintT.text      = "—  Press  NEW RUN  in the left panel to start.  —";
            hintT.fontSize  = PlaytestUIStyles.FontSmall;
            hintT.color     = PlaytestUIStyles.TextDisabled;
            hintT.alignment = TextAlignmentOptions.Center;
            hintT.raycastTarget = false;
            var hintLE = hintGo.AddComponent<LayoutElement>();
            hintLE.preferredHeight = 30f;
            hintLE.minHeight       = 30f;
        }

        private static void AddSectionCard(Transform parent, string title, Color titleBg,
            string body, Color bodyColor)
        {
            var (_, cardBody) = PlaytestUIHelpers.CreateCard(parent,
                PlaytestUIStyles.BgCard, PlaytestUIStyles.BorderNormal);

            // Title row
            var hdr = new GameObject("CardHdr");
            hdr.transform.SetParent(cardBody, false);
            hdr.AddComponent<Image>().color = titleBg;
            var hdrLE = hdr.AddComponent<LayoutElement>();
            hdrLE.preferredHeight = 24f;
            hdrLE.minHeight       = 24f;
            var hdrHLG = hdr.AddComponent<HorizontalLayoutGroup>();
            hdrHLG.padding = new RectOffset(8, 8, 3, 3);
            hdrHLG.childControlWidth  = true;
            hdrHLG.childControlHeight = true;
            hdrHLG.childForceExpandWidth  = true;
            hdrHLG.childForceExpandHeight = true;

            var hdrTGo = new GameObject("T");
            hdrTGo.transform.SetParent(hdr.transform, false);
            var hdrT = hdrTGo.AddComponent<TextMeshProUGUI>();
            hdrT.text      = title;
            hdrT.fontSize  = PlaytestUIStyles.FontSmall;
            hdrT.color     = Color.white;
            hdrT.fontStyle = FontStyles.Bold;
            hdrT.raycastTarget = false;

            // Body text
            var bodyGo = new GameObject("Body");
            bodyGo.transform.SetParent(cardBody, false);
            var bodyT = bodyGo.AddComponent<TextMeshProUGUI>();
            bodyT.text      = body;
            bodyT.fontSize  = PlaytestUIStyles.FontMicro;
            bodyT.color     = bodyColor;
            bodyT.richText  = true;
            bodyT.raycastTarget      = false;
            bodyT.textWrappingMode = TMPro.TextWrappingModes.Normal;
            bodyT.overflowMode       = TextOverflowModes.Overflow;
            bodyT.lineSpacing        = 3f;
        }
    }
}
