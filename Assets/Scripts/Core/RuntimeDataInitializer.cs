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
                DiceData.Create("D6", "Kahve Zarı", DiceType.D6, 6, 10, 1, 20),
                DiceData.Create("D8", "Nargile Zarı", DiceType.D8, 8, 15, 2, 35),
                DiceData.Create("D12", "Rakı Zarı", DiceType.D12, 12, 22, 3, 60),
                DiceData.Create("D20", "Efendi Zarı", DiceType.D20, 20, 30, 4, 100)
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
                    3, 30, BuffRarity.Common, DiceType.D6, false,
                    BuffTiming.PostRollAdditive, "TelveBuyusu"
                ),
                BuffData.Create(
                    "CayBardagiKirigi", "Çay Bardağı Kırığı",
                    "Ham atış tek sayıysa +3 ekstra hasar. Çift sayıda etkisiz.",
                    3, 30, BuffRarity.Common, DiceType.D6, false,
                    BuffTiming.PostRollAdditive, "CayBardagiKirigi"
                ),
                BuffData.Create(
                    "TavlaPionu", "Tavla Pionu",
                    "Komşu zara +1 bonus gönderir.",
                    5, 45, BuffRarity.Common, DiceType.D6, false,
                    BuffTiming.NeighborModifier, "TavlaPionu"
                ),
                BuffData.Create(
                    "NazarBoncugu", "Nazar Boncuğu",
                    "İlk can kaybını bir kereye mahsus engeller.",
                    4, 40, BuffRarity.Common, DiceType.D6, false,
                    BuffTiming.Defensive, "NazarBoncugu"
                ),

                // --- RARE (5 buffs) ---
                BuffData.Create(
                    "DumanHalkasi", "Duman Halkası",
                    "Zarı iki kez at, yüksek olanı kullan.",
                    7, 70, BuffRarity.Rare, DiceType.D8, false,
                    BuffTiming.RollModifier, "DumanHalkasi"
                ),
                BuffData.Create(
                    "KehribarTespih", "Kehribar Tespih",
                    "Zar sonucunu ×1.5 çarp (yukarı yuvarla).",
                    8, 80, BuffRarity.Rare, DiceType.D8, false,
                    BuffTiming.PostRollMultiplier, "KehribarTespih"
                ),
                BuffData.Create(
                    "OkeyinLaneti", "Okeyin Laneti",
                    "Sol ve sağ komşu zarlara +2; bu zarın hasarı -1.",
                    9, 90, BuffRarity.Rare, DiceType.D8, false,
                    BuffTiming.NeighborModifier, "OkeyinLaneti"
                ),
                BuffData.Create(
                    "MangalKozu", "Mangal Közü",
                    "Bu tur 3+ zar atıldıysa bu zarın hasarı ×2.",
                    10, 100, BuffRarity.Rare, DiceType.D8, false,
                    BuffTiming.PostRollMultiplier, "MangalKozu"
                ),
                BuffData.Create(
                    "RakiCesareti", "Rakı Cesareti",
                    "Zarın maksimum değerini %50 artırır.",
                    11, 110, BuffRarity.Rare, DiceType.D8, false,
                    BuffTiming.PreRoll, "RakiCesareti"
                ),

                // --- LEGENDARY (6 buffs) ---
                BuffData.Create(
                    "HacivatinGolgesi", "Hacivat'ın Gölgesi",
                    "Bu tur atılan en yüksek zar değerini kopyalar.",
                    12, 120, BuffRarity.Rare, DiceType.D12, false,
                    BuffTiming.RollOverride, "HacivatinGolgesi"
                ),
                BuffData.Create(
                    "FalcininKuresi", "Falcının Küresi",
                    "Atış sonucunu görüp kabul/ret edebilirsin. Reddedersen yeniden at.",
                    14, 140, BuffRarity.Legendary, DiceType.D12, false,
                    BuffTiming.Utility, "FalcininKuresi"
                ),
                BuffData.Create(
                    "PeygamberDevesi", "Peygamber Devesi",
                    "Kritik atış (maks değer) = tüm zarlar 0 AP ile yeniden atılır.",
                    15, 150, BuffRarity.Legendary, DiceType.D12, false,
                    BuffTiming.CriticalTrigger, "PeygamberDevesi"
                ),
                BuffData.Create(
                    "YildizFali", "Yıldız Falı",
                    "Zar sonucu yok sayılır; taban hasar sabit 25 olur. (Sadece D20)",
                    18, 180, BuffRarity.Legendary, DiceType.D20, true,
                    BuffTiming.RollOverride, "YildizFali"
                ),
                BuffData.Create(
                    "CiftAltiBuyusu", "Çift Altı Büyüsü",
                    "Bu tur 2+ zar aynı taban değer üretirse toplam hasar ×3. (Sadece D20)",
                    20, 200, BuffRarity.Legendary, DiceType.D20, true,
                    BuffTiming.TurnEndGlobal, "CiftAltiBuyusu"
                ),
                BuffData.Create(
                    "CinliNargile", "Cinli Nargile",
                    "Tur sonu toplam hasar ×2. (Sadece D20)",
                    25, 250, BuffRarity.Legendary, DiceType.D20, true,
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
                80, 3, 1, 40, 2, 20
            );
        }

        // ================================================================
        // MARKET LEVEL DATA
        // ================================================================
        private void CreateMarketLevelData()
        {
            _gameManager.marketLevelData = new List<MarketLevelData>
            {
                MarketLevelData.Create(1, 80, 20, 0, 4, 0),    // Level 1: starting level
                MarketLevelData.Create(2, 60, 35, 5, 6, 20),   // Level 2
                MarketLevelData.Create(3, 35, 45, 20, 10, 36), // Level 3
                MarketLevelData.Create(4, 10, 60, 30, 16, 50)  // Level 4
            };
        }
    }
}
