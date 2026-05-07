using UnityEngine;
using UnityEngine.UI;
using MistikKiraathane.Core;
using MistikKiraathane.Dice;
using MistikKiraathane.Buffs;

namespace MistikKiraathane.UI
{
    public class PlaytestUIRoot : MonoBehaviour
    {
        private GameManager _gm;
        private DiceInstance _selectedDice;
        private BuffInstance _selectedBuff;

        private PlaytestStatusPanel       _statusPanel;
        private PlaytestDicePanel         _dicePanel;
        private PlaytestDiceShopPanel     _diceShopPanel;
        private PlaytestMarketPanel       _marketPanel;
        private PlaytestInventoryPanel    _inventoryPanel;
        private PlaytestTurnControlsPanel _turnControlsPanel;
        private PlaytestLogPanel          _logPanel;

        // ── Initialize ───────────────────────────────────────────────────────

        public void Initialize(GameManager gm)
        {
            _gm = gm;
            BuildUI();
            SubscribeEvents();
        }

        private void SubscribeEvents()
        {
            EventBus.OnRunStarted     += OnRunStarted;
            EventBus.OnDiceListChanged += RefreshAll;
            EventBus.OnMarketRefreshed += RefreshAll;
            EventBus.OnBuffBought      += _ => RefreshAll();
            EventBus.OnBuffEquipped    += (_, __) => RefreshAll();
            EventBus.OnBuffRemoved     += (_, __) => RefreshAll();
            EventBus.OnAPChanged       += (_, __) => RefreshAll();
            EventBus.OnGoldChanged     += (_, __) => RefreshAll();
            EventBus.OnHealthChanged   += (_, __) => RefreshAll();
            EventBus.OnPhaseChanged    += OnPhaseChanged;
            EventBus.OnTurnStart       += _ => RefreshAll();
            EventBus.OnTurnEnd         += _ => RefreshAll();
            EventBus.OnDiceRolled      += (_, __) => RefreshAll();
            EventBus.OnLogMessage      += OnLogMessage;
        }

        private void OnRunStarted()
        {
            _selectedDice = null;
            _selectedBuff = null;
            RefreshAll();
        }

        private void OnPhaseChanged(GamePhase phase)
        {
            switch (phase)
            {
                case GamePhase.RollPhase:
                    EventBus.FireLogMessage("[Faz] Atış Fazına geçildi. Build kilitlendi.");
                    break;
                case GamePhase.MarketPhase:
                    EventBus.FireLogMessage("[Faz] Market Fazı başladı.");
                    break;
                case GamePhase.TurnEnd:
                    EventBus.FireLogMessage("[Faz] Tur çözümleniyor.");
                    break;
            }
            RefreshAll();
        }

        private void OnLogMessage(string msg)
        {
            _logPanel?.AppendLog(msg);
        }

        public void RefreshAll()
        {
            _statusPanel?.Refresh();
            _dicePanel?.Refresh(_selectedDice);
            _diceShopPanel?.Refresh();
            _marketPanel?.Refresh();
            _inventoryPanel?.Refresh(_selectedDice, _selectedBuff);
            _turnControlsPanel?.Refresh();
        }

        // ── Selection & Equip Callbacks ───────────────────────────────────────

        private void SelectDie(DiceInstance d)
        {
            _selectedDice = d;
            RefreshAll();
        }

        private void SelectBuff(BuffInstance b)
        {
            _selectedBuff = b;
            RefreshAll();
        }

        private void OnEquipClicked()
        {
            if (_gm?.turnManager?.CurrentPhase != GamePhase.MarketPhase)
            { EventBus.FireLogMessage("Equip sadece Market Fazında kullanılabilir."); return; }
            if (_selectedBuff == null || _selectedDice == null)
            { EventBus.FireLogMessage("Önce bir zar ve buff seçmelisin."); return; }
            var e = _gm.diceManager.EquipBuff(_selectedBuff, _selectedDice);
            if (e == null) _selectedBuff = null;
            RefreshAll();
        }

        private void OnNewRun()
        {
            _selectedDice = null;
            _selectedBuff = null;
            _gm?.StartNewRun();
            RefreshAll();
        }

        // ── Build Layout ──────────────────────────────────────────────────────

        private void BuildUI()
        {
            var rootImg = gameObject.GetComponent<Image>() ?? gameObject.AddComponent<Image>();
            rootImg.color = PlaytestUIStyles.BgRoot;

            // 1) TOP STATUS BAR — 90px, full width, pinned to top
            var topBar = PlaytestUIHelpers.CreateRegion("TopBar", transform,
                new Vector2(0f, 1f), new Vector2(1f, 1f),
                new Vector2(0f, -90f), new Vector2(0f, 0f),
                PlaytestUIStyles.BgTopBar);

            _statusPanel = new PlaytestStatusPanel();
            _statusPanel.Build(topBar.transform, _gm);

            // 2) LEFT — DICE PANEL + DICE SHOP  (0–25%, below top bar)
            var leftPanel = PlaytestUIHelpers.CreateRegion("DicePanel", transform,
                new Vector2(0f, 0f), new Vector2(0.25f, 1f),
                new Vector2(0f, 0f), new Vector2(-2f, -92f),
                PlaytestUIStyles.BgLeft);

            _dicePanel = new PlaytestDicePanel();
            _dicePanel.Build(leftPanel.transform, _gm, SelectDie, RefreshAll);

            _diceShopPanel = new PlaytestDiceShopPanel();
            _diceShopPanel.Build(leftPanel.transform, _gm, RefreshAll);

            // 3) CENTER TOP — MARKET PANEL  (25–65%, top bar to 55% height)
            var marketRegion = PlaytestUIHelpers.CreateRegion("MarketPanel", transform,
                new Vector2(0.25f, 0.45f), new Vector2(0.65f, 1f),
                new Vector2(2f, 0f), new Vector2(-2f, -92f),
                PlaytestUIStyles.BgMarket);

            _marketPanel = new PlaytestMarketPanel();
            _marketPanel.Build(marketRegion.transform, _gm, RefreshAll);

            // 4) CENTER BOTTOM — INVENTORY PANEL  (25–65%, 0 to 45%)
            var invRegion = PlaytestUIHelpers.CreateRegion("InvPanel", transform,
                new Vector2(0.25f, 0f), new Vector2(0.65f, 0.45f),
                new Vector2(2f, 2f), new Vector2(-2f, -2f),
                PlaytestUIStyles.BgInventory);

            _inventoryPanel = new PlaytestInventoryPanel();
            _inventoryPanel.Build(invRegion.transform, _gm, SelectBuff, OnEquipClicked);

            // 5) RIGHT — CONTROLS + LOG  (65–100%, below top bar)
            var rightPanel = PlaytestUIHelpers.CreateRegion("RightPanel", transform,
                new Vector2(0.65f, 0f), new Vector2(1f, 1f),
                new Vector2(2f, 0f), new Vector2(0f, -92f),
                PlaytestUIStyles.BgRight);

            _turnControlsPanel = new PlaytestTurnControlsPanel();
            _turnControlsPanel.Build(rightPanel.transform, _gm, OnNewRun, RefreshAll);

            _logPanel = new PlaytestLogPanel();
            _logPanel.Build(rightPanel.transform);
        }
    }
}
