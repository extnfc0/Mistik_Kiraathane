using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using MistikKiraathane.Core;
using MistikKiraathane.Dice;
using MistikKiraathane.Buffs;
using System.Collections.Generic;

namespace MistikKiraathane.UI
{
    internal enum DrawerPage { None, Market, Inventory, GlobalPassive, DiceShop, Log, Help }

    public class PlaytestUIRoot : MonoBehaviour
    {
        private GameManager _gm;

        // Selection state
        private DiceInstance  _selectedDice;
        private BuffInstance  _selectedBuff;
        private DieFaceSlot   _selectedFace;

        // Inspect state — set by [?] buttons; cleared on new run
        private BuffData              _inspectedMarketBuff;
        private GlobalPassiveData     _inspectedGPOffer;
        private GlobalPassiveInstance _inspectedOwnedGP;

        // Drawer state
        private DrawerPage      _activeDrawer = DrawerPage.None;
        private GameObject      _drawerRoot;
        private TextMeshProUGUI _drawerTitleText;
        private readonly GameObject[] _drawerPages = new GameObject[7];
        private Image[]      _navTabImages;
        private DrawerPage[] _navTabPages;

        // Always-visible panels
        private PlaytestStatusPanel       _statusPanel;
        private PlaytestDicePanel         _dicePanel;
        private PlaytestDetailPanel       _detailPanel;
        private PlaytestTurnControlsPanel _turnControlsPanel;
        private PlaytestLogPanel          _miniLog;

        // Drawer panels
        private PlaytestMarketPanel        _marketPanel;
        private PlaytestInventoryPanel     _inventoryPanel;
        private PlaytestGlobalPassivePanel _globalPassivePanel;
        private PlaytestDiceShopPanel      _diceShopPanel;
        private PlaytestLogPanel           _fullLog;
        private PlaytestDetailPanel        _drawerDetailPanel;
        private PlaytestHelpPanel          _helpPanel;

        // ── Initialize ────────────────────────────────────────────────────────

        public void Initialize(GameManager gm)
        {
            _gm = gm;
            BuildUI();
            SubscribeEvents();
        }

        private void SubscribeEvents()
        {
            EventBus.OnRunStarted      += OnRunStarted;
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
            EventBus.OnDiceRolled      += OnDiceRolled;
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
            CloseDrawer();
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
                    // Capture turn outcome before resolution clears turn state
                    var run    = _gm?.CurrentRun;
                    int dmg    = _gm?.turnManager?.CurrentTurnState?.totalDamage ?? 0;
                    int tgt    = run?.GetCurrentTargetScore() ?? 0;
                    int turnNo = run?.currentTurn ?? 0;
                    _turnControlsPanel?.SetLastOutcome(dmg >= tgt, dmg, tgt, turnNo);
                    EventBus.FireLogMessage("[Faz] Tur çözümleniyor.");
                    break;
            }
            RefreshAll();
        }

        private void OnTurnStarted(int turnNumber)
        {
            if (turnNumber > 1)
            {
                bool thisBoss = GameConstants.IsBossTurn(turnNumber);
                if (thisBoss)
                    EventBus.FireLogMessage($"=== TUR {turnNumber} — ★ PATRON TURU! ===");
                else
                    EventBus.FireLogMessage($"=== TUR {turnNumber} ===");
            }
            bool nextBoss = GameConstants.IsBossTurn(turnNumber + 1);
            if (nextBoss && !GameConstants.IsBossTurn(turnNumber))
                EventBus.FireLogMessage($"[Uyarı] Sonraki tur patron! (T{turnNumber + 1})");
            RefreshAll();
        }

        private void OnLogMessage(string msg)
        {
            _miniLog?.AppendLog(msg);
            _fullLog?.AppendLog(msg);
        }

        private void OnDiceRolled(DiceInstance dice, DiceRollResult result)
        {
            string buffStr = result.triggeredBuffs != null && result.triggeredBuffs.Count > 0
                ? $" ({string.Join(", ", result.triggeredBuffs)})"
                : "";
            EventBus.FireLogMessage($"[Roll] {result.diceName}: {result.chosenRawRoll}+{result.additiveBonus} → {result.finalDamage}{buffStr}");
            RefreshAll();
        }

        public void RefreshAll()
        {
            _statusPanel?.Refresh();
            _dicePanel?.Refresh(_selectedDice, _selectedFace, _selectedBuff);
            _detailPanel?.Refresh(
                _inspectedMarketBuff, _inspectedGPOffer, _inspectedOwnedGP,
                _selectedDice, _selectedFace, _selectedBuff);
            _drawerDetailPanel?.Refresh(
                _inspectedMarketBuff, _inspectedGPOffer, _inspectedOwnedGP,
                _selectedDice, _selectedFace, _selectedBuff);
            _turnControlsPanel?.Refresh();

            switch (_activeDrawer)
            {
                case DrawerPage.Market:
                    _marketPanel?.Refresh();
                    break;
                case DrawerPage.Inventory:
                    _inventoryPanel?.Refresh(_selectedDice, _selectedBuff, _selectedFace);
                    break;
                case DrawerPage.GlobalPassive:
                    _globalPassivePanel?.Refresh();
                    break;
                case DrawerPage.DiceShop:
                    _diceShopPanel?.Refresh();
                    break;
            }
        }

        // ── Drawer Control ────────────────────────────────────────────────────

        private void ToggleDrawer(DrawerPage page)
        {
            if (_activeDrawer == page) CloseDrawer();
            else OpenDrawer(page);
        }

        private void OpenDrawer(DrawerPage page)
        {
            if (_activeDrawer != DrawerPage.None && _activeDrawer != page)
                _drawerPages[(int)_activeDrawer]?.SetActive(false);

            _activeDrawer = page;
            _drawerPages[(int)page]?.SetActive(true);

            if (_drawerTitleText != null)
                _drawerTitleText.text = DrawerPageTitle(page);

            _drawerRoot?.SetActive(true);
            UpdateNavTabs();
            RefreshAll();
        }

        private void CloseDrawer()
        {
            if (_activeDrawer != DrawerPage.None)
                _drawerPages[(int)_activeDrawer]?.SetActive(false);
            _activeDrawer = DrawerPage.None;
            _drawerRoot?.SetActive(false);
            UpdateNavTabs();
        }

        private static string DrawerPageTitle(DrawerPage page)
        {
            switch (page)
            {
                case DrawerPage.Market:        return "■ MARKET";
                case DrawerPage.Inventory:     return "■ ENVANTER";
                case DrawerPage.GlobalPassive: return "■ KÜRESEL PASİF";
                case DrawerPage.DiceShop:      return "■ ZAR MARKETİ";
                case DrawerPage.Log:           return "■ LOG";
                case DrawerPage.Help:          return "■ NASIL OYNANIR?";
                default:                       return "";
            }
        }

        // ── Selection & Equip Callbacks ───────────────────────────────────────

        private void SelectDie(DiceInstance d)
        {
            _selectedDice = d;
            _selectedFace = null;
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
            { EventBus.FireLogMessage($"{_selectedBuff.buffData.displayName} must be attached to a face. Use the face equip button."); return; }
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

            // 1) TOP STATUS BAR — full width, 90px tall
            var topBar = PlaytestUIHelpers.CreateRegion("TopBar", transform,
                new Vector2(0f, 1f), new Vector2(1f, 1f),
                new Vector2(0f, -90f), new Vector2(0f, 0f),
                PlaytestUIStyles.BgTopBar);
            _statusPanel = new PlaytestStatusPanel();
            _statusPanel.Build(topBar.transform, _gm);

            // 2) BOTTOM NAV BAR — full width, 50px tall
            BuildBottomNav();

            // 3) LEFT — DICE PANEL (full left column, DiceShop moved to drawer)
            var leftPanel = PlaytestUIHelpers.CreateRegion("DicePanel", transform,
                new Vector2(0f, 0f), new Vector2(0.45f, 1f),
                new Vector2(0f, 52f), new Vector2(-2f, -92f),
                PlaytestUIStyles.BgLeft);
            _dicePanel = new PlaytestDicePanel();
            _dicePanel.Build(leftPanel.transform, _gm, SelectDie, SelectFace, RefreshAll);

            // 4) RIGHT — CONTROLS + DETAIL + MINI LOG
            var rightPanel = PlaytestUIHelpers.CreateRegion("RightPanel", transform,
                new Vector2(0.45f, 0f), new Vector2(1f, 1f),
                new Vector2(2f, 52f), new Vector2(0f, -92f),
                PlaytestUIStyles.BgRight);

            _turnControlsPanel = new PlaytestTurnControlsPanel();
            _turnControlsPanel.Build(rightPanel.transform, _gm, OnNewRun, RefreshAll);

            var detailRegion = PlaytestUIHelpers.CreateRegion("DetailPanel", rightPanel.transform,
                new Vector2(0f, 0.28f), new Vector2(1f, 0.65f),
                new Vector2(2f, 2f), new Vector2(-2f, -2f),
                new Color(0.08f, 0.08f, 0.14f, 1f));
            _detailPanel = new PlaytestDetailPanel();
            _detailPanel.Build(detailRegion.transform);

            var miniLogRegion = PlaytestUIHelpers.CreateRegion("MiniLog", rightPanel.transform,
                new Vector2(0f, 0f), new Vector2(1f, 0.28f),
                new Vector2(2f, 2f), new Vector2(-2f, -2f),
                new Color(0f, 0f, 0f, 0f));
            _miniLog = new PlaytestLogPanel(4);
            _miniLog.Build(miniLogRegion.transform);

            // 5) DRAWER ROOT — overlay, initially inactive (built last so it renders on top)
            BuildDrawerRoot();
        }

        private void BuildBottomNav()
        {
            var nav = PlaytestUIHelpers.CreateRegion("BottomNav", transform,
                new Vector2(0f, 0f), new Vector2(1f, 0f),
                new Vector2(0f, 0f), new Vector2(0f, 50f),
                new Color(0.06f, 0.06f, 0.10f, 1f));

            var btnsGo = new GameObject("NavBtns");
            btnsGo.transform.SetParent(nav.transform, false);
            var btnsRT = btnsGo.AddComponent<RectTransform>();
            btnsRT.anchorMin = Vector2.zero;
            btnsRT.anchorMax = Vector2.one;
            btnsRT.offsetMin = new Vector2(2f, 2f);
            btnsRT.offsetMax = new Vector2(-2f, -2f);
            var hlg = btnsGo.AddComponent<HorizontalLayoutGroup>();
            hlg.spacing               = 4f;
            hlg.childControlWidth     = true;
            hlg.childControlHeight    = true;
            hlg.childForceExpandWidth  = true;
            hlg.childForceExpandHeight = true;

            _navTabPages  = new[] { DrawerPage.Market, DrawerPage.Inventory, DrawerPage.GlobalPassive, DrawerPage.DiceShop, DrawerPage.Log, DrawerPage.Help };
            _navTabImages = new Image[6];
            _navTabImages[0] = AddNavBtn(btnsGo.transform, "MARKET",       () => ToggleDrawer(DrawerPage.Market));
            _navTabImages[1] = AddNavBtn(btnsGo.transform, "ENVANTER",     () => ToggleDrawer(DrawerPage.Inventory));
            _navTabImages[2] = AddNavBtn(btnsGo.transform, "GLOBAL",       () => ToggleDrawer(DrawerPage.GlobalPassive));
            _navTabImages[3] = AddNavBtn(btnsGo.transform, "ZAR MARKETİ", () => ToggleDrawer(DrawerPage.DiceShop));
            _navTabImages[4] = AddNavBtn(btnsGo.transform, "LOG",          () => ToggleDrawer(DrawerPage.Log));
            _navTabImages[5] = AddNavBtn(btnsGo.transform, "YARDIM",       () => ToggleDrawer(DrawerPage.Help));
        }

        private static Image AddNavBtn(Transform parent, string label, Action onClick)
        {
            var go = new GameObject("NB_" + label);
            go.transform.SetParent(parent, false);
            var img = go.AddComponent<Image>();
            img.color = new Color(0.15f, 0.15f, 0.28f);
            var btn = go.AddComponent<Button>();
            btn.onClick.AddListener(() => onClick?.Invoke());
            var le = go.AddComponent<LayoutElement>();
            le.flexibleWidth = 1f;
            PlaytestUIHelpers.AttachBtnLabel(go.transform, label, PlaytestUIStyles.FontSmall);
            return img;
        }

        private void UpdateNavTabs()
        {
            if (_navTabImages == null) return;
            for (int i = 0; i < _navTabImages.Length; i++)
            {
                if (_navTabImages[i] == null) continue;
                bool active = _navTabPages[i] == _activeDrawer;
                _navTabImages[i].color = active
                    ? new Color(0.28f, 0.28f, 0.60f)
                    : new Color(0.15f, 0.15f, 0.28f);
            }
        }

        private void BuildDrawerRoot()
        {
            // Overlay: covers center+right area, above BottomNav, below TopBar
            _drawerRoot = PlaytestUIHelpers.CreateRegion("DrawerRoot", transform,
                new Vector2(0.25f, 0f), new Vector2(1f, 1f),
                new Vector2(2f, 54f), new Vector2(-2f, -92f),
                new Color(0.05f, 0.05f, 0.10f, 0.97f));

            // Header bar — 50px tall at top of drawer
            var header = PlaytestUIHelpers.CreateRegion("DrawerHeader", _drawerRoot.transform,
                new Vector2(0f, 1f), new Vector2(1f, 1f),
                new Vector2(0f, -50f), new Vector2(0f, 0f),
                new Color(0.08f, 0.08f, 0.20f, 1f));

            _drawerTitleText = PlaytestUIHelpers.CreateText("DrawerTitle", header.transform,
                "", PlaytestUIStyles.FontTitle, Color.yellow);
            PlaytestUIHelpers.SetAnchors(_drawerTitleText.gameObject,
                new Vector2(0f, 0f), new Vector2(1f, 1f),
                new Vector2(8f, 0f), new Vector2(-62f, 0f));

            var closeBtn = PlaytestUIHelpers.CreateButton("CloseBtn", header.transform,
                "[ X ]", CloseDrawer,
                new Color(0.6f, 0.1f, 0.1f));
            PlaytestUIHelpers.SetAnchors(closeBtn.gameObject,
                new Vector2(1f, 0f), new Vector2(1f, 1f),
                new Vector2(-60f, 4f), new Vector2(-4f, -4f));

            // Body area — fills below header
            var bodyGo = PlaytestUIHelpers.CreateRegion("DrawerBody", _drawerRoot.transform,
                new Vector2(0f, 0f), new Vector2(1f, 1f),
                new Vector2(0f, 0f), new Vector2(0f, -52f),
                new Color(0f, 0f, 0f, 0f));

            // Left 65%: drawer page content (pages 1-4)
            var contentArea = PlaytestUIHelpers.CreateRegion("DrawerContent", bodyGo.transform,
                new Vector2(0f, 0f), new Vector2(0.65f, 1f),
                new Vector2(0f, 0f), new Vector2(0f, 0f),
                new Color(0f, 0f, 0f, 0f));

            // Right 35%: drawer-local detail card
            var drawerDetailRegion = PlaytestUIHelpers.CreateRegion("DrawerDetail", bodyGo.transform,
                new Vector2(0.65f, 0f), new Vector2(1f, 1f),
                new Vector2(2f, 2f), new Vector2(-2f, -2f),
                new Color(0.08f, 0.08f, 0.14f, 1f));
            _drawerDetailPanel = new PlaytestDetailPanel();
            _drawerDetailPanel.Build(drawerDetailRegion.transform);

            // Create pages 1-4 in contentArea (left 65%); Log and Help pages use full body width
            for (int i = 1; i < (int)DrawerPage.Log; i++)
                BuildDrawerPage(i, "Page" + (DrawerPage)i, contentArea.transform);
            BuildDrawerPage((int)DrawerPage.Log,  "Page" + DrawerPage.Log,  bodyGo.transform);
            BuildDrawerPage((int)DrawerPage.Help, "Page" + DrawerPage.Help, bodyGo.transform);

            // Build panels inside their pages
            _marketPanel = new PlaytestMarketPanel();
            _marketPanel.Build(
                _drawerPages[(int)DrawerPage.Market].transform,
                _gm, RefreshAll, InspectMarketBuff);

            _inventoryPanel = new PlaytestInventoryPanel();
            _inventoryPanel.Build(
                _drawerPages[(int)DrawerPage.Inventory].transform,
                _gm, SelectBuff, OnEquipClicked, OnEquipToFaceClicked, OnRemoveFromFaceClicked);

            _globalPassivePanel = new PlaytestGlobalPassivePanel();
            _globalPassivePanel.Build(
                _drawerPages[(int)DrawerPage.GlobalPassive].transform,
                _gm, RefreshAll, InspectGPOffer, InspectOwnedGP);

            // DiceShop: wrap in a top-anchored 320px strip so internal 300px region renders near top
            var shopPageTransform = _drawerPages[(int)DrawerPage.DiceShop].transform;
            var shopWrap = new GameObject("ShopWrap");
            shopWrap.transform.SetParent(shopPageTransform, false);
            var shopWrapRT = shopWrap.AddComponent<RectTransform>();
            shopWrapRT.anchorMin = new Vector2(0f, 1f);
            shopWrapRT.anchorMax = new Vector2(1f, 1f);
            shopWrapRT.offsetMin = new Vector2(0f, -320f);
            shopWrapRT.offsetMax = new Vector2(0f, 0f);
            _diceShopPanel = new PlaytestDiceShopPanel();
            _diceShopPanel.Build(shopWrap.transform, _gm, RefreshAll);

            _fullLog = new PlaytestLogPanel(200);
            _fullLog.Build(_drawerPages[(int)DrawerPage.Log].transform);

            _helpPanel = new PlaytestHelpPanel();
            _helpPanel.Build(_drawerPages[(int)DrawerPage.Help].transform);

            _drawerRoot.SetActive(false);
        }

        private void BuildDrawerPage(int idx, string name, Transform parent)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            go.SetActive(false);
            _drawerPages[idx] = go;
        }
    }
}
