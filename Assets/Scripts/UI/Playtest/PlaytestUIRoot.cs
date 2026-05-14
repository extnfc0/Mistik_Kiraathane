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
        private DieFaceSlot  _selectedFace;

        // Inspect state — set by [?] buttons; cleared on new run
        private BuffData             _inspectedMarketBuff;
        private GlobalPassiveData    _inspectedGPOffer;
        private GlobalPassiveInstance _inspectedOwnedGP;

        private PlaytestStatusPanel         _statusPanel;
        private PlaytestDicePanel           _dicePanel;
        private PlaytestDiceShopPanel       _diceShopPanel;
        private PlaytestMarketPanel         _marketPanel;
        private PlaytestGlobalPassivePanel  _globalPassivePanel;
        private PlaytestInventoryPanel      _inventoryPanel;
        private PlaytestDetailPanel         _detailPanel;
        private PlaytestTurnControlsPanel   _turnControlsPanel;
        private PlaytestLogPanel            _logPanel;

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
            EventBus.OnTurnStart       += OnTurnStarted;
            EventBus.OnTurnEnd         += _ => RefreshAll();
            EventBus.OnDiceRolled      += (_, __) => RefreshAll();
            EventBus.OnLogMessage      += OnLogMessage;
        }

        private void OnRunStarted()
        {
            _selectedDice        = null;
            _selectedBuff        = null;
            _selectedFace        = null;
            _inspectedMarketBuff = null;
            _inspectedGPOffer    = null;
            _inspectedOwnedGP    = null;
            RefreshAll();
        }

        private void OnPhaseChanged(GamePhase phase)
        {
            switch (phase)
            {
                case GamePhase.RollPhase:
                    EventBus.FireLogMessage("[Faz] Atis Fazina geçildi. Build kilitlendi.");
                    break;
                case GamePhase.MarketPhase:
                    EventBus.FireLogMessage("[Faz] Market Fazi basladi.");
                    break;
                case GamePhase.TurnEnd:
                    EventBus.FireLogMessage("[Faz] Tur çözümleniyor.");
                    break;
            }
            RefreshAll();
        }

        private void OnTurnStarted(int turnNumber)
        {
            if (turnNumber > 1)
                EventBus.FireLogMessage($"=== TUR {turnNumber} ===");
            RefreshAll();
        }

        private void OnLogMessage(string msg)
        {
            _logPanel?.AppendLog(msg);
        }

        public void RefreshAll()
        {
            _statusPanel?.Refresh();
            _dicePanel?.Refresh(_selectedDice, _selectedFace, _selectedBuff);
            _diceShopPanel?.Refresh();
            _marketPanel?.Refresh();
            _globalPassivePanel?.Refresh();
            _inventoryPanel?.Refresh(_selectedDice, _selectedBuff, _selectedFace);
            _detailPanel?.Refresh(
                _inspectedMarketBuff, _inspectedGPOffer, _inspectedOwnedGP,
                _selectedDice, _selectedFace, _selectedBuff);
            _turnControlsPanel?.Refresh();
        }

        // ── Selection & Equip Callbacks ───────────────────────────────────────

        private void SelectDie(DiceInstance d)
        {
            _selectedDice = d;
            _selectedFace = null; // reset face when changing die
            RefreshAll();
        }

        private void SelectBuff(BuffInstance b)
        {
            _selectedBuff = b;
            RefreshAll();
        }

        private void SelectFace(DieFaceSlot f)
        {
            _selectedFace = f;
            RefreshAll();
        }

        private void InspectMarketBuff(BuffData b)
        {
            _inspectedMarketBuff = b;
            _inspectedGPOffer    = null;
            _inspectedOwnedGP    = null;
            RefreshAll();
        }

        private void InspectGPOffer(GlobalPassiveData d)
        {
            _inspectedGPOffer    = d;
            _inspectedMarketBuff = null;
            _inspectedOwnedGP    = null;
            RefreshAll();
        }

        private void InspectOwnedGP(GlobalPassiveInstance gp)
        {
            _inspectedOwnedGP    = gp;
            _inspectedMarketBuff = null;
            _inspectedGPOffer    = null;
            RefreshAll();
        }

        private void OnEquipClicked()
        {
            if (_gm?.turnManager?.CurrentPhase != GamePhase.MarketPhase)
            { EventBus.FireLogMessage("Equip: Market Phase only."); return; }
            if (_selectedBuff == null || _selectedDice == null)
            { EventBus.FireLogMessage("Select a die and buff first."); return; }
            if (_selectedBuff.buffData.isFaceAware)
            { EventBus.FireLogMessage($"{_selectedBuff.buffData.displayName} must be attached to a face, not a die. Use the face equip button."); return; }
            var e = _gm.diceManager.EquipBuff(_selectedBuff, _selectedDice);
            if (e == null) _selectedBuff = null;
            RefreshAll();
        }

        private void OnEquipToFaceClicked()
        {
            if (_gm?.turnManager?.CurrentPhase != GamePhase.MarketPhase)
            { EventBus.FireLogMessage("Face equip: Market Phase only."); return; }
            if (_selectedBuff == null)
            { EventBus.FireLogMessage("Select a buff first."); return; }
            if (!_selectedBuff.buffData.isFaceAware)
            { EventBus.FireLogMessage($"{_selectedBuff.buffData.displayName} is passive. Use the die equip button instead."); return; }
            if (_selectedDice == null || _selectedFace == null)
            { EventBus.FireLogMessage("Select a die and a face first."); return; }
            var e = _gm.diceManager.EquipBuffToFace(_selectedBuff, _selectedDice, _selectedFace);
            if (e == null) { _selectedBuff = null; _selectedFace = null; }
            RefreshAll();
        }

        private void OnRemoveFromFaceClicked()
        {
            if (_gm?.turnManager?.CurrentPhase != GamePhase.MarketPhase)
            { EventBus.FireLogMessage("Face remove: Market Phase only."); return; }
            if (_selectedDice == null || _selectedFace == null)
            { EventBus.FireLogMessage("Select a die and face first."); return; }
            _gm.diceManager.RemoveBuffFromFace(_selectedDice, _selectedFace);
            _selectedFace = null;
            RefreshAll();
        }

        private void OnNewRun()
        {
            _selectedDice = null;
            _selectedBuff = null;
            _selectedFace = null;
            _gm?.StartNewRun();
            RefreshAll();
        }

        // ── Build Layout ──────────────────────────────────────────────────────

        private void BuildUI()
        {
            var rootImg = gameObject.GetComponent<Image>() ?? gameObject.AddComponent<Image>();
            rootImg.color = PlaytestUIStyles.BgRoot;

            // 1) TOP STATUS BAR
            var topBar = PlaytestUIHelpers.CreateRegion("TopBar", transform,
                new Vector2(0f, 1f), new Vector2(1f, 1f),
                new Vector2(0f, -90f), new Vector2(0f, 0f),
                PlaytestUIStyles.BgTopBar);

            _statusPanel = new PlaytestStatusPanel();
            _statusPanel.Build(topBar.transform, _gm);

            // 2) LEFT — DICE PANEL + DICE SHOP
            var leftPanel = PlaytestUIHelpers.CreateRegion("DicePanel", transform,
                new Vector2(0f, 0f), new Vector2(0.25f, 1f),
                new Vector2(0f, 0f), new Vector2(-2f, -92f),
                PlaytestUIStyles.BgLeft);

            _dicePanel = new PlaytestDicePanel();
            _dicePanel.Build(leftPanel.transform, _gm, SelectDie, SelectFace, RefreshAll);

            _diceShopPanel = new PlaytestDiceShopPanel();
            _diceShopPanel.Build(leftPanel.transform, _gm, RefreshAll);

            // 3) CENTER TOP — MARKET PANEL (y = 0.50 .. 1.0)
            var marketRegion = PlaytestUIHelpers.CreateRegion("MarketPanel", transform,
                new Vector2(0.25f, 0.50f), new Vector2(0.65f, 1f),
                new Vector2(2f, 0f), new Vector2(-2f, -92f),
                PlaytestUIStyles.BgMarket);

            _marketPanel = new PlaytestMarketPanel();
            _marketPanel.Build(marketRegion.transform, _gm, RefreshAll, InspectMarketBuff);

            // 4) CENTER MID — GLOBAL PASSIVE PANEL (y = 0.30 .. 0.50)
            var gpRegion = PlaytestUIHelpers.CreateRegion("GPPanel", transform,
                new Vector2(0.25f, 0.30f), new Vector2(0.65f, 0.50f),
                new Vector2(2f, 2f), new Vector2(-2f, -2f),
                new Color(0.09f, 0.08f, 0.16f, 1f));

            _globalPassivePanel = new PlaytestGlobalPassivePanel();
            _globalPassivePanel.Build(gpRegion.transform, _gm, RefreshAll, InspectGPOffer, InspectOwnedGP);

            // 5) CENTER BOTTOM — INVENTORY PANEL (y = 0.0 .. 0.30)
            var invRegion = PlaytestUIHelpers.CreateRegion("InvPanel", transform,
                new Vector2(0.25f, 0f), new Vector2(0.65f, 0.30f),
                new Vector2(2f, 2f), new Vector2(-2f, -2f),
                PlaytestUIStyles.BgInventory);

            _inventoryPanel = new PlaytestInventoryPanel();
            _inventoryPanel.Build(invRegion.transform, _gm, SelectBuff,
                OnEquipClicked, OnEquipToFaceClicked, OnRemoveFromFaceClicked);

            // 6) RIGHT — CONTROLS + LOG
            var rightPanel = PlaytestUIHelpers.CreateRegion("RightPanel", transform,
                new Vector2(0.65f, 0f), new Vector2(1f, 1f),
                new Vector2(2f, 0f), new Vector2(0f, -92f),
                PlaytestUIStyles.BgRight);

            _turnControlsPanel = new PlaytestTurnControlsPanel();
            _turnControlsPanel.Build(rightPanel.transform, _gm, OnNewRun, RefreshAll);

            var detailRegion = PlaytestUIHelpers.CreateRegion("DetailPanel", rightPanel.transform,
                new Vector2(0f, 0.35f), new Vector2(1f, 0.65f),
                new Vector2(2f, 2f), new Vector2(-2f, -2f),
                new Color(0.08f, 0.08f, 0.14f, 1f));
            _detailPanel = new PlaytestDetailPanel();
            _detailPanel.Build(detailRegion.transform);

            _logPanel = new PlaytestLogPanel();
            _logPanel.Build(rightPanel.transform);
        }
    }
}
