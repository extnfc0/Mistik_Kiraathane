using System.Collections.Generic;
using UnityEngine;
using MistikKiraathane.Core;
using MistikKiraathane.Dice;
using MistikKiraathane.Buffs;
using MistikKiraathane.Boss;
using MistikKiraathane.Market;

namespace MistikKiraathane.Core
{
    /// <summary>
    /// Creates all ScriptableObject data at runtime.
    /// Centralized and clean — can be converted to real .asset files later.
    /// Initializes GameManager and starts the first run.
    /// </summary>
    public class RuntimeDataInitializer : MonoBehaviour
    {
        private GameManager _gameManager;

        private void Start()
        {
            _gameManager = GetComponent<GameManager>();
            if (_gameManager == null)
            {
                Debug.LogError("RuntimeDataInitializer: GameManager not found on this GameObject!");
                return;
            }

            CreateDiceData();
            CreateBuffData();
            CreateBossData();
            CreateMarketLevelData();
            CreateGlobalPassiveData();

            _gameManager.StartNewRun();
        }

        // ================================================================
        // DICE DATA
        // ================================================================
        private void CreateDiceData()
        {
            _gameManager.allDiceData = new List<DiceData>
            {
                DiceData.Create("D6", "Kahve Zarı", DiceType.D6, 6, 10, 1, 15),
                DiceData.Create("D8", "Nargile Zarı", DiceType.D8, 8, 15, 2, 30),
                DiceData.Create("D12", "Rakı Zarı", DiceType.D12, 12, 22, 3, 50),
                DiceData.Create("D20", "Efendi Zarı", DiceType.D20, 20, 30, 4, 90)
            };
        }

        // ================================================================
        // BUFF DATA — All 15 core buffs
        // ================================================================
        private void CreateBuffData()
        {
            _gameManager.allBuffData = new List<BuffData>
            {
                // --- COMMON (4 buffs) ---
                BuffData.Create(
                    "TelveBuyusu", "Telve Büyüsü",
                    "Bu zar atısına +2 ekler. Yüze takılırsa yalnızca o yüz atılınca tetiklenir.",
                    3, 15, BuffRarity.Common, DiceType.D6, false,
                    BuffTiming.PostRollAdditive, "TelveBuyusu",
                    isFaceAware: true, faceAttachRule: FaceAttachRule.AnyFace
                ),
                BuffData.Create(
                    "CayBardagiKirigi", "Çay Bardagı Kirigi",
                    "Tek sayı yüzüne takılır. O yüz atılınca +3.",
                    3, 15, BuffRarity.Common, DiceType.D6, false,
                    BuffTiming.PostRollAdditive, "CayBardagiKirigi",
                    isFaceAware: true, faceAttachRule: FaceAttachRule.OddFaceOnly
                ),
                BuffData.Create(
                    "TavlaPionu", "Tavla Pionu",
                    "Komşu zara +1 bonus gönderir.",
                    5, 18, BuffRarity.Common, DiceType.D6, false,
                    BuffTiming.NeighborModifier, "TavlaPionu"
                ),
                BuffData.Create(
                    "NazarBoncugu", "Nazar Boncuğu",
                    "İlk can kaybını bir kereye mahsus engeller.",
                    4, 20, BuffRarity.Common, DiceType.D6, false,
                    BuffTiming.Defensive, "NazarBoncugu"
                ),

                // --- RARE (5 buffs) ---
                BuffData.Create(
                    "DumanHalkasi", "Duman Halkası",
                    "Zarı iki kez at, yüksek olanı kullan.",
                    7, 26, BuffRarity.Rare, DiceType.D8, false,
                    BuffTiming.RollModifier, "DumanHalkasi"
                ),
                BuffData.Create(
                    "KehribarTespih", "Kehribar Tespih",
                    "Zar sonucunu ×1.5 çarp (yukarı yuvarla).",
                    8, 30, BuffRarity.Rare, DiceType.D8, false,
                    BuffTiming.PostRollMultiplier, "KehribarTespih"
                ),
                BuffData.Create(
                    "OkeyinLaneti", "Okeyin Laneti",
                    "Sol ve sağ komşu zarlara +2; bu zarın hasarı -1.",
                    9, 32, BuffRarity.Rare, DiceType.D8, false,
                    BuffTiming.NeighborModifier, "OkeyinLaneti"
                ),
                BuffData.Create(
                    "MangalKozu", "Mangal Közü",
                    "Bu tur 3+ zar atıldıysa bu zarın hasarı ×2.",
                    10, 35, BuffRarity.Rare, DiceType.D8, false,
                    BuffTiming.PostRollMultiplier, "MangalKozu"
                ),
                BuffData.Create(
                    "RakiCesareti", "Rakı Cesareti",
                    "Zarın maksimum değerini %50 artırır.",
                    11, 38, BuffRarity.Rare, DiceType.D8, false,
                    BuffTiming.PreRoll, "RakiCesareti"
                ),

                // --- RARE/LEGENDARY (6 buffs) ---
                BuffData.Create(
                    "HacivatinGolgesi", "Hacivat'ın Gölgesi",
                    "Bu tur atılan en yüksek zar değerini kopyalar.",
                    12, 40, BuffRarity.Rare, DiceType.D12, false,
                    BuffTiming.RollOverride, "HacivatinGolgesi"
                ),
                BuffData.Create(
                    "FalcininKuresi", "Falcının Küresi",
                    "Atış sonucunu görüp kabul/ret edebilirsin. Reddedersen yeniden at.",
                    14, 45, BuffRarity.Legendary, DiceType.D12, false,
                    BuffTiming.Utility, "FalcininKuresi"
                ),
                BuffData.Create(
                    "PeygamberDevesi", "Peygamber Devesi",
                    "Maks yüzüne takılır. O yüz atılınca tüm zarlar 0 AP ile echo atar.",
                    15, 50, BuffRarity.Legendary, DiceType.D12, false,
                    BuffTiming.CriticalTrigger, "PeygamberDevesi",
                    isFaceAware: true, faceAttachRule: FaceAttachRule.MaxFaceOnly
                ),
                BuffData.Create(
                    "YildizFali", "Yıldız Falı",
                    "Zar sonucu yok sayılır; taban hasar sabit 25 olur. (Sadece D20)",
                    18, 55, BuffRarity.Legendary, DiceType.D20, true,
                    BuffTiming.RollOverride, "YildizFali"
                ),
                BuffData.Create(
                    "CiftAltiBuyusu", "Çift Altı Büyüsü",
                    "Bu tur 2+ zar aynı taban değer üretirse toplam hasar ×3. (Sadece D20)",
                    20, 60, BuffRarity.Legendary, DiceType.D20, true,
                    BuffTiming.TurnEndGlobal, "CiftAltiBuyusu"
                ),
                BuffData.Create(
                    "CinliNargile", "Cinli Nargile",
                    "Tur sonu toplam hasar x2. (Sadece D20)",
                    25, 65, BuffRarity.Legendary, DiceType.D20, true,
                    BuffTiming.TurnEndGlobal, "CinliNargile"
                ),

                // --- v0.2.2 EXPANSION: COMMON (4 new buffs) ---
                BuffData.Create(
                    "IskambilAs", "Iskambil As",
                    "Maks yüzüne takılır. O yüz atılınca +5.",
                    3, 16, BuffRarity.Common, DiceType.D6, false,
                    BuffTiming.PostRollAdditive, "IskambilAs",
                    isFaceAware: true, faceAttachRule: FaceAttachRule.MaxFaceOnly
                ),
                BuffData.Create(
                    "CayTabagi", "Cay Tabagi",
                    "Fincan kirildiktan sonra tabak ne ise yarar? — Can tam 1 ise bu zardan ilk atis +4.",
                    4, 18, BuffRarity.Common, DiceType.D6, false,
                    BuffTiming.PostRollAdditive, "CayTabagi"
                ),
                BuffData.Create(
                    "BozukPara", "Bozuk Para",
                    "Cebin dibinde bulunur. — Bu zar atildiktan sonra 1 AP iade edilir (tur basi 1 kez).",
                    5, 20, BuffRarity.Common, DiceType.D6, false,
                    BuffTiming.PostRollAdditive, "BozukPara"
                ),
                BuffData.Create(
                    "KibritKutusu", "Kibrit Kutusu",
                    "Herhangi bir yüze takılır. O yüz atılınca +6. Tur basarisiz olursa -5 altin.",
                    3, 14, BuffRarity.Common, DiceType.D6, false,
                    BuffTiming.PostRollAdditive, "KibritKutusu",
                    isFaceAware: true, faceAttachRule: FaceAttachRule.AnyFace
                ),

                // --- v0.2.2 EXPANSION: UNCOMMON (3 new buffs) ---
                BuffData.Create(
                    "KiraMakbuzu", "Kira Makbuzu",
                    "Odendi mi? Odendi. — Tur sonunda +3 altin. Ekstra kopya +1 ekler, max +6 toplam.",
                    6, 22, BuffRarity.Uncommon, DiceType.D6, false,
                    BuffTiming.Utility, "KiraMakbuzu"
                ),
                BuffData.Create(
                    "TenekeTabla", "Teneke Tabla",
                    "Agir ama dayanikli. — Bu zardan her turun ilk atisi 1 daha az AP harcatir (min 0).",
                    8, 28, BuffRarity.Uncommon, DiceType.D6, false,
                    BuffTiming.PreRoll, "TenekeTabla"
                ),
                BuffData.Create(
                    "AynaKirigi", "Ayna Kirigi",
                    "Herhangi bir yüze takılır. Çift yüz atılınca sonraki zar +5. Tek yüz atılınca sonraki zar -1.",
                    7, 25, BuffRarity.Uncommon, DiceType.D6, false,
                    BuffTiming.PostRollAdditive, "AynaKirigi",
                    isFaceAware: true, faceAttachRule: FaceAttachRule.AnyFace
                ),

                // --- v0.2.2 EXPANSION: RARE (2 new buffs) ---
                BuffData.Create(
                    "DominoSonu", "Domino Sonu",
                    "Her domino bir sonrakini dusurmek icin varolur. — Bu tur onceki her zar icin +3, max +9.",
                    11, 36, BuffRarity.Rare, DiceType.D8, false,
                    BuffTiming.PostRollAdditive, "DominoSonu"
                ),
                BuffData.Create(
                    "RehinBileklik", "Rehin Bileklik",
                    "Kolunda durdukca sana ait degil. — Reroll 1 ucuz (min 1). Diger reroll indirimlerle birleşmez. Tur basarisiz olursa -5 altin.",
                    10, 38, BuffRarity.Rare, DiceType.D8, false,
                    BuffTiming.Utility, "RehinBileklik"
                ),

                // --- v0.2.2 EXPANSION: LEGENDARY (1 new buff) ---
                BuffData.Create(
                    "EsnafinDefteri", "Esnafin Defteri",
                    "Alacaklar, verecekler. — Tur basinda envanterinizdeki takilmamis buff basina +2 altin, max +14. Yigilmaz.",
                    20, 60, BuffRarity.Legendary, DiceType.D6, false,
                    BuffTiming.Utility, "EsnafinDefteri"
                )
            };
        }

        // ================================================================
        // BOSS DATA
        // ================================================================
        private void CreateBossData()
        {
            _gameManager.bossData = BossData.Create(
                "ZabitaBaskini", "Zabıta Baskını",
                80, 3, 1, 40, 2, 30
            );
        }

        // ================================================================
        // GLOBAL PASSIVE DATA — v0.4.1 first batch (8 of 10; Final Roll Gambit + First Face Echo delayed)
        // ================================================================
        private void CreateGlobalPassiveData()
        {
            _gameManager.allGlobalPassiveData = new List<GlobalPassiveData>
            {
                // --- COMMON (4) ---
                GlobalPassiveData.Create(
                    "SingleDieStarter", "Tek Zar Başlangıcı",
                    "Bu tur yalnızca 1 zar attıysan tur sonunda +6 hasar.",
                    BuffRarity.Common, 30, "SingleDieStarter"
                ),
                GlobalPassiveData.Create(
                    "ThirdRollBonus", "Üçüncü Atış Bonusu",
                    "Bir turda 3. zarı attığında o atışa +5 hasar.",
                    BuffRarity.Common, 30, "ThirdRollBonus"
                ),
                GlobalPassiveData.Create(
                    "LowFaceBoost", "Düşük Yüz Güçlendirmesi",
                    "1 veya 2 atan her zardan +3 hasar.",
                    BuffRarity.Common, 28, "LowFaceBoost"
                ),
                GlobalPassiveData.Create(
                    "RerollCoupon", "Yeniden Atış Kuponu",
                    "Her turun ilk yeniden atışı 1 altın ucuzdur (min 1). Diger reroll indirimlerle birleşmez.",
                    BuffRarity.Common, 32, "RerollCoupon"
                ),

                // --- UNCOMMON (3) ---
                GlobalPassiveData.Create(
                    "OddPreference", "Tek Tercih",
                    "Bu tur ilk tek sayı atışına +5 hasar.",
                    BuffRarity.Uncommon, 45, "OddPreference"
                ),
                GlobalPassiveData.Create(
                    "EvenRefund", "Çift İade",
                    "Bu tur ilk çift sayı atışında +1 AP iade edilir.",
                    BuffRarity.Uncommon, 50, "EvenRefund"
                ),
                GlobalPassiveData.Create(
                    "InventoryInvestor", "Envanter Yatırımcısı",
                    "Tur başında her 2 envanter buff'ı için +1 altın. Maks +5.",
                    BuffRarity.Uncommon, 50, "InventoryInvestor"
                ),

                // --- RARE (1 of 2; Final Roll Gambit delayed) ---
                GlobalPassiveData.Create(
                    "FaceCollector", "Yüz Koleksiyoncusu",
                    "Bu tur 3+ farklı yüz buff'ı ateşlendiyse tur sonunda +15 hasar.",
                    BuffRarity.Rare, 75, "FaceCollector"
                ),
            };
        }

        // ================================================================
        // MARKET LEVEL DATA — includes Uncommon rarity weights (v0.2.2)
        // Create(level, common, uncommon, rare, legendary, rerollCost, levelUpCost)
        // ================================================================
        private void CreateMarketLevelData()
        {
            _gameManager.marketLevelData = new List<MarketLevelData>
            {
                MarketLevelData.Create(1, 70, 15, 15, 0, 1, 0),    // Level 1
                MarketLevelData.Create(2, 45, 25, 25, 5, 2, 15),   // Level 2
                MarketLevelData.Create(3, 25, 30, 30, 15, 3, 25),  // Level 3
                MarketLevelData.Create(4, 10, 25, 40, 25, 4, 40)   // Level 4
            };
        }
    }
}
