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
                    "Bu zar atışına +2 ekler.",
                    3, 15, BuffRarity.Common, DiceType.D6, false,
                    BuffTiming.PostRollAdditive, "TelveBuyusu"
                ),
                BuffData.Create(
                    "CayBardagiKirigi", "Çay Bardağı Kırığı",
                    "Ham atış tek sayıysa +3 ekstra hasar. Çift sayıda etkisiz.",
                    3, 15, BuffRarity.Common, DiceType.D6, false,
                    BuffTiming.PostRollAdditive, "CayBardagiKirigi"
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
                    "Kritik atış (maks değer) = tüm zarlar 0 AP ile yeniden atılır.",
                    15, 50, BuffRarity.Legendary, DiceType.D12, false,
                    BuffTiming.CriticalTrigger, "PeygamberDevesi"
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
                    "Tur sonu toplam hasar ×2. (Sadece D20)",
                    25, 65, BuffRarity.Legendary, DiceType.D20, true,
                    BuffTiming.TurnEndGlobal, "CinliNargile"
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
        // MARKET LEVEL DATA
        // ================================================================
        private void CreateMarketLevelData()
        {
            _gameManager.marketLevelData = new List<MarketLevelData>
            {
                MarketLevelData.Create(1, 80, 20, 0, 1, 0),    // Level 1: base reroll=1, no levelup cost
                MarketLevelData.Create(2, 60, 35, 5, 2, 15),   // Level 2: base reroll=2, levelup=15
                MarketLevelData.Create(3, 35, 45, 20, 3, 25),  // Level 3: base reroll=3, levelup=25
                MarketLevelData.Create(4, 10, 60, 30, 4, 40)   // Level 4: base reroll=4, levelup=40
            };
        }
    }
}
