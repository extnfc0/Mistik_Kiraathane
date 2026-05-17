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

            AddSectionCard(content, "OYUN DÖNGÜSÜ", PlaytestUIStyles.BadgeRoll,
                "1.  Market Fazı — buff satın al, zarına equip et.\n" +
                "2.  Atiş Fazı — zar at, hasar biriktir.\n" +
                "3.  Tur sonu — hasar ≥ hedef ise altın kazan ve devam et.\n" +
                "    Kaçırırsan 1 HP kaybedersin.",
                PlaytestUIStyles.TextPrimary);

            AddSectionCard(content, "KAYNAKLAR", PlaytestUIStyles.BtnGold,
                $"❤  CAN        3 ile başlarsın. 0 olursa oyun biter.\n" +
                $"◆  ALTIN     30g ile başlarsın. Hedef isabetinde kazanırsın.\n" +
                $"⬡  AKSİYON  Her tur 5 AP yenilenir, max 8. Her atış 1 AP harcar.\n" +
                $"   HASAR    Atis Fazında hedef değerine ulaşman gerekir.",
                PlaytestUIStyles.TextPrimary);

            AddSectionCard(content, "PATRON TURU  (T8, T16...)", PlaytestUIStyles.BadgeBoss,
                "Her 8 turda bir patron turu gelir.\n" +
                "Hedefi kaçırırsan 1 HP kaybedersin.\n" +
                "⚠  Uyarıyı görünce bir sonraki tur için güçlü build hazırla!",
                PlaytestUIStyles.ColBoss);

            AddSectionCard(content, "BUFFLAR", PlaytestUIStyles.BadgeUncommon,
                "Market → buff al → Envanter'e gider.\n" +
                "Envanter → zarına equip et (kapasite sınırlı).\n\n" +
                "Pasif buff:          Zarın tamamına equip et; atışta tetiklenir.\n" +
                "Yüz-bağımlı buff:    Belirli yüze bağla; sadece o yüz çıkınca tetiklenir.\n\n" +
                "Equip: Envanter'de buffu seç → sol panelde zarı/yüzü seç → TAK.",
                PlaytestUIStyles.TextPrimary);

            AddSectionCard(content, "KÜRESEL PASİF", PlaytestUIStyles.BadgeRare,
                "3 kalıcı GP slotu — tüm zarları ve turu etkiler.\n" +
                "T2'den itibaren her Market Fazında 2 GP teklifi çıkar.\n" +
                "[?] butonu ile detay kartını görüntüleyebilirsin.",
                PlaytestUIStyles.TextPrimary);

            AddSectionCard(content, "MARKET İPUÇLARI", PlaytestUIStyles.BadgeMarket,
                "REROLL:   Market ürünlerini yeniler. Her rerollda maliyet artar.\n" +
                "SEVİYE:   Daha nadir ürünler çıkar. Geri alınamaz, dikkatli kullan.\n" +
                "Altın yetersizse AL butonu pasif kalır.",
                PlaytestUIStyles.TextPrimary);

            AddSectionCard(content, "ZAR MARKETİ", PlaytestUIStyles.BadgeRoll,
                "Ek zar satın alabilirsin. Her tur tüm zarların otomatik atılır.\n" +
                "Daha fazla zar = daha fazla hasar + daha fazla buff kapasitesi.",
                PlaytestUIStyles.TextPrimary);

            AddSectionCard(content, "KONTROLLER", PlaytestUIStyles.BadgeCommon,
                "ATIŞ FAZINA GEÇ  — Market Fazında aktif.\n" +
                "TUR BİTİR        — Atiş Fazında aktif; turu çözümler.\n" +
                "GEÇ              — Hasar atmadan turu geç.\n" +
                "YENİ RUN         — Yeni oyun başlat.",
                PlaytestUIStyles.TextSecondary);

            // Start hint
            var hintGo = new GameObject("StartHint");
            hintGo.transform.SetParent(content, false);
            var hintT = hintGo.AddComponent<TextMeshProUGUI>();
            hintT.text      = "—  Sol panelden  YENİ RUN  ile başla.  —";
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
