using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace MistikKiraathane.UI
{
    internal class PlaytestHelpPanel
    {
        internal void Build(Transform parent)
        {
            var srGo = new GameObject("HelpScroll");
            srGo.transform.SetParent(parent, false);
            var srRT = srGo.AddComponent<RectTransform>();
            srRT.anchorMin = Vector2.zero;
            srRT.anchorMax = Vector2.one;
            srRT.offsetMin = new Vector2(6f, 6f);
            srRT.offsetMax = new Vector2(-6f, -6f);
            var sr = srGo.AddComponent<ScrollRect>();
            sr.horizontal        = false;
            sr.vertical          = true;
            sr.scrollSensitivity = 40f;

            var vpGo = new GameObject("VP");
            vpGo.transform.SetParent(srGo.transform, false);
            vpGo.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.01f);
            vpGo.AddComponent<Mask>().showMaskGraphic = false;
            var vpRT = vpGo.GetComponent<RectTransform>();
            vpRT.anchorMin = Vector2.zero;
            vpRT.anchorMax = Vector2.one;
            vpRT.offsetMin = Vector2.zero;
            vpRT.offsetMax = Vector2.zero;
            sr.viewport = vpRT;

            var contentGo = new GameObject("HelpContent");
            contentGo.transform.SetParent(vpGo.transform, false);
            var contentRT = contentGo.AddComponent<RectTransform>();
            contentRT.anchorMin = new Vector2(0f, 1f);
            contentRT.anchorMax = new Vector2(1f, 1f);
            contentRT.pivot     = new Vector2(0.5f, 1f);
            contentRT.offsetMin = Vector2.zero;
            contentRT.offsetMax = Vector2.zero;
            contentGo.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            sr.content = contentRT;

            var t = contentGo.AddComponent<TextMeshProUGUI>();
            t.text          = BuildHelpText();
            t.fontSize      = PlaytestUIStyles.FontSmall;
            t.color         = Color.white;
            t.richText      = true;
            t.raycastTarget = false;
            t.lineSpacing   = 3f;
        }

        private static string BuildHelpText()
        {
            string g = PlaytestUIStyles.HexGold;
            string h = PlaytestUIStyles.HexHP;
            string s = PlaytestUIStyles.HexSuccess;
            string a = PlaytestUIStyles.HexAP;
            string b = PlaytestUIStyles.HexBoss;
            string w = PlaytestUIStyles.HexBossWarn;
            string m = PlaytestUIStyles.HexMuted;

            return
                $"<color={g}><b>■ OYUN DÖNGÜSÜ</b></color>\n" +
                $"1. <color={g}>Market Fazı</color>: buff satın al, zarına equip et.\n" +
                $"2. <color={s}>Atis Fazı</color>: zar at, hasar biriktir.\n" +
                $"3. Tur biter: <color={s}>hasar ≥ hedef</color> → altın kazan, devam et.\n\n" +

                $"<color={g}><b>■ TEMEL KAYNAKLAR</b></color>\n" +
                $"<color={h}>❤ HP</color>   3 ile başlarsın. HP = 0 olursa oyun biter.\n" +
                $"<color={g}>◆ ALTIN</color>   30g ile başlarsın. Hedef isabetinde altın kazanırsın.\n" +
                $"<color={a}>AP</color>   Her tur 5 AP yenilenir, max 8. Her zar atışı 1 AP harcar.\n" +
                $"<color={m}>HASAR HEDEFİ</color>   Her turda artar. Atis Fazında bu değere ulaş.\n\n" +

                $"<color={b}><b>■ BOSS TURU (T8, T16...)</b></color>\n" +
                $"Her 8 turda bir patron turu gelir.\n" +
                $"Hedefi kaçırırsan <color={h}>1 HP kaybedersin</color>.\n" +
                $"<color={w}>⚠ PATRON YAKINLAŞIYOR</color> uyarısını görünce bir sonraki tur için güçlü build hazırla!\n\n" +

                $"<color={g}><b>■ BUFFLAR</b></color>\n" +
                $"Market → buff al → Envanter'e gider.\n" +
                $"Envanter → zarına equip et (kapasite sınırlı, zar başına max cap).\n" +
                $"<color={m}>Pasif buff</color>: zarın tamamına equip et; atışta tetiklenir.\n" +
                $"<color={a}>Yüz-bağımlı buff</color>: belirli bir zar yüzüne (1-6) bağla. Sadece o yüz çıkınca tetiklenir.\n" +
                $"Equip için: <color={g}>Envanter</color>'de buffu seç, sol panelde zarı ve yüzü seç, ardından equip et.\n\n" +

                $"<color={g}><b>■ KÜRESEL PASİF (GP)</b></color>\n" +
                $"3 kalıcı GP slotu — tüm zarları ve turu etkiler.\n" +
                $"T2'den itibaren her Market Fazında 2 GP teklifi çıkar.\n" +
                $"[?] butonu ile detay kartını görebilirsin.\n\n" +

                $"<color={g}><b>■ MARKET İPUÇLARI</b></color>\n" +
                $"<color={w}>REROLL</color>: Market ürünlerini yeniler. Her rerollda maliyet artar.\n" +
                $"<color={w}>LEVEL UP</color>: Daha nadir ürünler çıkar. Geri alınamaz, dikkatli kullan.\n" +
                $"Altın yetersizse AL butonu pasif kalır — üstteki özet satırı ne alabileceğini gösterir.\n\n" +

                $"<color={g}><b>■ ZAR MARKETİ</b></color>\n" +
                $"Ek zar satın alabilirsin. Her tur tüm zarların otomatik atılır.\n" +
                $"Daha fazla zar = daha fazla hasar + daha fazla buff kapasitesi.\n\n" +

                $"<color={m}><b>■ KONTROLLER</b></color>\n" +
                $"<color={m}>ENTER ROLL PHASE</color>: Atis Fazını başlat (Market Fazında aktif).\n" +
                $"<color={m}>END TURN</color>: Turu bitir ve çözümle (Atis Fazında aktif).\n" +
                $"<color={m}>PASS TURN</color>: Hasar atmadan turu geç (Atis Fazında).\n" +
                $"<color={m}>NEW RUN</color>: Yeni oyun başlat.\n\n" +

                $"<color={m}>— Başlamak için sağ panelden [ NEW RUN ] butonuna bas. —</color>";
        }
    }
}
