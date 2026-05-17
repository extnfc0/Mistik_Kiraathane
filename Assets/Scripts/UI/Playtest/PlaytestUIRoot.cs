using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using MistikKiraathane.Core;
using MistikKiraathane.Dice;
using MistikKiraathane.Buffs;

namespace MistikKiraathane.UI
{
    public class PlaytestUIRoot : MonoBehaviour
    {
        private GameManager _gm;

        // Selection state
        private DiceInstance          _selectedDice;
        private BuffInstance          _selectedBuff;
        private DieFaceSlot           _selectedFace;
        private BuffData              _inspectedMarketBuff;
        private GlobalPassiveData     _inspectedGPOffer;
        private GlobalPassiveInstance _inspectedOwnedGP;

        // Screen state
        private GameScreen            _activeScreen = GameScreen.Roll;
        private readonly GameObject[] _screenGOs    = new GameObject[6];
        private TextMeshProUGUI       _screenTitleText;

        // Panels — persistent
        private PlaytestLeftRailPanel _leftRail;
        private PlaytestDicePanel     _dicePanel;

        // Panels — per-screen
        private PlaytestMarketPanel        _marketPanel;
        private PlaytestInventoryPanel     _inventoryPanel;
        private PlaytestGlobalPassivePanel _globalPassivePanel;
        private PlaytestDiceShopPanel      _diceShopPanel;
        private PlaytestLogPanel           _logPanel;
        private PlaytestHelpPanel          _helpPanel;

        // Detail panels (one per screen that needs it)
        private PlaytestDetailPanel _marketDetail;
        private PlaytestDetailPanel _inventoryDetail;
        private PlaytestDetailPanel _gpDetail;

        // Roll screen feedback
        private TextMeshProUGUI _rollFeedbackText;

        // Last turn outcome (for left rail display)
        private bool _lastHit;
        private int  _lastDmg, _lastTgt, _lastTurnN;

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

        // ── Event Handlers ────────────────────────────────────────────────────

        private void OnRunStarted()
        {
            _selectedDice = null; _selectedBuff = null; _selectedFace = null;
            _inspectedMarketBuff = null; _inspectedGPOffer = null; _inspectedOwnedGP = null;
            _lastTurnN = 0;
            if (_rollFeedbackText != null)
            {
                _rollFeedbackText.text  = "— no rolls yet —";
                _rollFeedbackText.color = Color.gray;
            }
            SwitchScreen(GameScreen.Roll);
        }

        private void OnPhaseChanged(GamePhase phase)
        {
            switch (phase)
            {
                case GamePhase.RollPhase:
                    EventBus.FireLogMessage("[Phase] Roll Phase entered. Build locked.");
                    SwitchScreen(GameScreen.Roll);
                    break;
                case GamePhase.MarketPhase:
                    EventBus.FireLogMessage("[Phase] Market Phase started.");
                    SwitchScreen(GameScreen.Market);
                    break;
                case GamePhase.TurnEnd:
                    var run = _gm?.CurrentRun;
                    int dmg    = _gm?.turnManager?.CurrentTurnState?.totalDamage ?? 0;
                    int tgt    = run?.GetCurrentTargetScore() ?? 0;
                    int turnNo = run?.currentTurn ?? 0;
                    _lastHit = dmg >= tgt; _lastDmg = dmg; _lastTgt = tgt; _lastTurnN = turnNo;
                    EventBus.FireLogMessage("[Phase] Turn resolving.");
                    break;
            }
            RefreshAll();
        }

        private void OnTurnStarted(int turnNumber)
        {
            if (turnNumber > 1)
            {
                bool isBoss = GameConstants.IsBossTurn(turnNumber);
                EventBus.FireLogMessage(isBoss
                    ? $"=== TURN {turnNumber} — ★ BOSS TURN! ==="
                    : $"=== TURN {turnNumber} ===");
            }
            if (GameConstants.IsBossTurn(turnNumber + 1) && !GameConstants.IsBossTurn(turnNumber))
                EventBus.FireLogMessage($"[Warn] Boss incoming next turn! (T{turnNumber + 1})");
            RefreshAll();
        }

        private void OnLogMessage(string msg)
        {
            _logPanel?.AppendLog(msg);
        }

        private void OnDiceRolled(DiceInstance dice, DiceRollResult result)
        {
            string buffStr = result.triggeredBuffs?.Count > 0
                ? $" ({string.Join(", ", result.triggeredBuffs)})" : "";
            EventBus.FireLogMessage(
                $"[Roll] {result.diceName}: {result.chosenRawRoll}+{result.additiveBonus} → {result.finalDamage}{buffStr}");

            if (_rollFeedbackText != null)
            {
                bool triggered  = result.triggeredBuffs?.Count > 0;
                bool bossActive = _gm?.bossManager?.IsBossActive == true;
                string prefix   = triggered ? "★" : (bossActive ? "⚡" : "▶");
                _rollFeedbackText.text =
                    $"{prefix}  {result.diceName}: {result.chosenRawRoll}+{result.additiveBonus} = <b>{result.finalDamage}</b> hasar{buffStr}";
            }

            StartCoroutine(FlashRollFeedback(result));

            if (result.triggeredBuffs != null && result.triggeredBuffs.Count > 0)
            {
                _dicePanel.TriggerBuffFlash(result.diceId, result.triggeredBuffs);
                StartCoroutine(ClearBuffFlashAfterDelay(1.6f));
            }

            RefreshAll();
        }

        private IEnumerator ClearBuffFlashAfterDelay(float delay)
        {
            yield return new WaitForSeconds(delay);
            RefreshAll();
        }

        private IEnumerator FlashRollFeedback(DiceRollResult result)
        {
            if (_rollFeedbackText == null) yield break;
            bool triggered  = result.triggeredBuffs?.Count > 0;
            bool bossActive = _gm?.bossManager?.IsBossActive == true;
            Color flash = triggered  ? new Color(1f, 0.85f, 0.2f)
                        : bossActive ? new Color(1f, 0.5f, 0.15f)
                        :              new Color(0.3f, 1f, 0.6f);
            _rollFeedbackText.color = flash;
            yield return new WaitForSeconds(0.5f);
            float elapsed = 0f;
            while (elapsed < 0.8f && _rollFeedbackText != null)
            {
                elapsed += Time.deltaTime;
                _rollFeedbackText.color = Color.Lerp(flash, Color.white, elapsed / 0.8f);
                yield return null;
            }
            if (_rollFeedbackText != null) _rollFeedbackText.color = Color.white;
        }

        // ── Screen Switching ──────────────────────────────────────────────────

        private void SwitchScreen(GameScreen screen)
        {
            _screenGOs[(int)_activeScreen]?.SetActive(false);
            _activeScreen = screen;
            _screenGOs[(int)screen]?.SetActive(true);
            if (_screenTitleText != null)
                _screenTitleText.text = ScreenTitle(screen);
            _leftRail?.SetActiveScreen(screen);
            RefreshAll();
        }

        private static string ScreenTitle(GameScreen s)
        {
            switch (s)
            {
                case GameScreen.Roll:          return "▶  ROLL PHASE";
                case GameScreen.Market:        return "◆  MARKET";
                case GameScreen.Inventory:     return "■  INVENTORY";
                case GameScreen.GlobalPassive: return "◈  PASSIVES";
                case GameScreen.DiceShop:      return "⬡  DICE SHOP";
                case GameScreen.Help:          return "?  HOW TO PLAY";
                default:                       return "";
            }
        }

        // ── Refresh ───────────────────────────────────────────────────────────

        public void RefreshAll()
        {
            _leftRail?.Refresh(_lastHit, _lastDmg, _lastTgt, _lastTurnN);
            _dicePanel?.Refresh(_selectedDice, _selectedFace, _selectedBuff);

            switch (_activeScreen)
            {
                case GameScreen.Roll:
                    // roll feedback text updates via event; left rail shows damage progress
                    break;
                case GameScreen.Market:
                    _marketPanel?.Refresh();
                    _marketDetail?.Refresh(
                        _inspectedMarketBuff, _inspectedGPOffer, _inspectedOwnedGP,
                        _selectedDice, _selectedFace, _selectedBuff);
                    break;
                case GameScreen.Inventory:
                    _inventoryPanel?.Refresh(_selectedDice, _selectedBuff, _selectedFace);
                    _inventoryDetail?.Refresh(
                        _inspectedMarketBuff, _inspectedGPOffer, _inspectedOwnedGP,
                        _selectedDice, _selectedFace, _selectedBuff);
                    break;
                case GameScreen.GlobalPassive:
                    _globalPassivePanel?.Refresh();
                    _gpDetail?.Refresh(
                        _inspectedMarketBuff, _inspectedGPOffer, _inspectedOwnedGP,
                        _selectedDice, _selectedFace, _selectedBuff);
                    break;
                case GameScreen.DiceShop:
                    _diceShopPanel?.Refresh();
                    break;
                case GameScreen.Help:
                    break;
            }
        }

        // ── Selection & Inspect Callbacks ─────────────────────────────────────

        private void SelectDie(DiceInstance d)
        {
            _selectedDice = d; _selectedFace = null; RefreshAll();
        }

        private void SelectFace(DieFaceSlot f)
        {
            _selectedFace = f; RefreshAll();
        }

        private void SelectBuff(BuffInstance b)
        {
            _selectedBuff = b; RefreshAll();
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

        // ── Equip Callbacks ───────────────────────────────────────────────────

        private void OnEquipClicked()
        {
            if (_gm?.turnManager?.CurrentPhase != GamePhase.MarketPhase)
            { EventBus.FireLogMessage("Attach to Die: Market Phase only."); return; }
            if (_selectedBuff == null || _selectedDice == null)
            { EventBus.FireLogMessage("Select a die and a buff first."); return; }
            if (_selectedBuff.buffData.isFaceAware)
            { EventBus.FireLogMessage($"{_selectedBuff.buffData.displayName} must attach to a face. Select a face."); return; }
            var e = _gm.diceManager.EquipBuff(_selectedBuff, _selectedDice);
            if (e == null) _selectedBuff = null;
            RefreshAll();
        }

        private void OnEquipToFaceClicked()
        {
            if (_gm?.turnManager?.CurrentPhase != GamePhase.MarketPhase)
            { EventBus.FireLogMessage("Attach to Face: Market Phase only."); return; }
            if (_selectedBuff == null)
            { EventBus.FireLogMessage("Select a buff first."); return; }
            if (!_selectedBuff.buffData.isFaceAware)
            { EventBus.FireLogMessage($"{_selectedBuff.buffData.displayName} is passive. Use ATTACH TO DIE."); return; }
            if (_selectedDice == null || _selectedFace == null)
            { EventBus.FireLogMessage("Select a die and a face first."); return; }
            var e = _gm.diceManager.EquipBuffToFace(_selectedBuff, _selectedDice, _selectedFace);
            if (e == null) { _selectedBuff = null; _selectedFace = null; }
            RefreshAll();
        }

        private void OnRemoveFromFaceClicked()
        {
            if (_gm?.turnManager?.CurrentPhase != GamePhase.MarketPhase)
            { EventBus.FireLogMessage("Remove from Face: Market Phase only."); return; }
            if (_selectedDice == null || _selectedFace == null)
            { EventBus.FireLogMessage("Select a die and a face first."); return; }
            _gm.diceManager.RemoveBuffFromFace(_selectedDice, _selectedFace);
            _selectedFace = null;
            RefreshAll();
        }

        private void OnNewRun()
        {
            _selectedDice = null; _selectedBuff = null; _selectedFace = null;
            _gm?.StartNewRun();
            RefreshAll();
        }

        // ── Build UI ──────────────────────────────────────────────────────────

        private void BuildUI()
        {
            var rootImg = gameObject.GetComponent<Image>() ?? gameObject.AddComponent<Image>();
            rootImg.color = PlaytestUIStyles.BgRoot;

            // LEFT RAIL — 200px fixed width
            var railGo = PlaytestUIHelpers.CreateRegion("LeftRail", transform,
                new Vector2(0f, 0f), new Vector2(0f, 1f),
                new Vector2(0f, 0f), new Vector2(200f, 0f),
                PlaytestUIStyles.BgRail);
            _leftRail = new PlaytestLeftRailPanel();
            _leftRail.Build(railGo.transform, _gm,
                SwitchScreen,
                () => { _gm?.turnManager?.EnterRollPhase(); RefreshAll(); },
                () => { _gm?.turnManager?.EndTurn();        RefreshAll(); },
                () => { _gm?.turnManager?.PassTurn();       RefreshAll(); },
                OnNewRun,
                () => { _gm?.bossManager?.ActivateBoss();   RefreshAll(); });

            // DICE COLUMN — 250px, to the right of rail
            var diceColGo = PlaytestUIHelpers.CreateRegion("DiceCol", transform,
                new Vector2(0f, 0f), new Vector2(0f, 1f),
                new Vector2(202f, 0f), new Vector2(452f, 0f),
                PlaytestUIStyles.BgLeft);
            _dicePanel = new PlaytestDicePanel();
            _dicePanel.Build(diceColGo.transform, _gm, SelectDie, SelectFace, RefreshAll);

            // MAIN CONTENT — fills the rest
            var mainGo = PlaytestUIHelpers.CreateRegion("MainContent", transform,
                new Vector2(0f, 0f), new Vector2(1f, 1f),
                new Vector2(454f, 0f), new Vector2(0f, 0f),
                new Color(0f, 0f, 0f, 0f));

            BuildScreenHeader(mainGo.transform);
            BuildScreenArea(mainGo.transform);
        }

        private void BuildScreenHeader(Transform parent)
        {
            var header = PlaytestUIHelpers.CreateRegion("ScreenHeader", parent,
                new Vector2(0f, 1f), new Vector2(1f, 1f),
                new Vector2(0f, -42f), new Vector2(0f, 0f),
                PlaytestUIStyles.BgHeader);

            // Left accent bar
            var accent = PlaytestUIHelpers.CreateRegion("Accent", header.transform,
                new Vector2(0f, 0f), new Vector2(0f, 1f),
                new Vector2(0f, 0f), new Vector2(3f, 0f),
                PlaytestUIStyles.BorderAccent);

            _screenTitleText = PlaytestUIHelpers.CreateText("ScreenTitle", header.transform,
                ScreenTitle(_activeScreen), PlaytestUIStyles.FontTitle, PlaytestUIStyles.TextHeader);
            _screenTitleText.alignment = TextAlignmentOptions.Left;
            _screenTitleText.fontStyle = FontStyles.Bold;
            _screenTitleText.richText  = true;
            PlaytestUIHelpers.SetAnchors(_screenTitleText.gameObject,
                Vector2.zero, Vector2.one, new Vector2(14f, 2f), new Vector2(-10f, -2f));
        }

        private void BuildScreenArea(Transform parent)
        {
            var area = PlaytestUIHelpers.CreateRegion("ScreenArea", parent,
                new Vector2(0f, 0f), new Vector2(1f, 1f),
                new Vector2(0f, 0f), new Vector2(0f, -44f),
                new Color(0f, 0f, 0f, 0f));

            for (int i = 0; i < 6; i++)
            {
                var go = new GameObject("Screen_" + (GameScreen)i);
                go.transform.SetParent(area.transform, false);
                var rt       = go.AddComponent<RectTransform>();
                rt.anchorMin = Vector2.zero;
                rt.anchorMax = Vector2.one;
                rt.offsetMin = Vector2.zero;
                rt.offsetMax = Vector2.zero;
                go.SetActive(false);
                _screenGOs[i] = go;
            }

            BuildRollScreen(   _screenGOs[(int)GameScreen.Roll].transform);
            BuildMarketScreen( _screenGOs[(int)GameScreen.Market].transform);
            BuildInvScreen(    _screenGOs[(int)GameScreen.Inventory].transform);
            BuildGPScreen(     _screenGOs[(int)GameScreen.GlobalPassive].transform);
            BuildDiceShopScreen(_screenGOs[(int)GameScreen.DiceShop].transform);
            BuildHelpScreen(   _screenGOs[(int)GameScreen.Help].transform);

            _screenGOs[(int)_activeScreen].SetActive(true);
        }

        // ── Individual Screen Builders ────────────────────────────────────────

        private void BuildRollScreen(Transform parent)
        {
            // Top 28%: die spotlight / roll feedback
            var feedbackRegion = PlaytestUIHelpers.CreateRegion("RollFeedback", parent,
                new Vector2(0f, 0.72f), new Vector2(1f, 1f),
                new Vector2(0f, 0f), new Vector2(0f, 0f),
                PlaytestUIStyles.BgFeedback);
            BuildRollFeedbackArea(feedbackRegion.transform);

            // Bottom 72%: log
            var logRegion = PlaytestUIHelpers.CreateRegion("RollLog", parent,
                new Vector2(0f, 0f), new Vector2(1f, 0.72f),
                new Vector2(0f, 0f), new Vector2(0f, 0f),
                new Color(0f, 0f, 0f, 0f));
            _logPanel = new PlaytestLogPanel(30);
            _logPanel.Build(logRegion.transform);
        }

        private void BuildRollFeedbackArea(Transform parent)
        {
            // Section label
            PlaytestUIHelpers.CreateText("FbLabel", parent,
                "SON ATIŞ", PlaytestUIStyles.FontMicro, PlaytestUIStyles.TextSecondary)
                .SetAnchorsOnParent(new Vector2(0f, 1f), new Vector2(1f, 1f),
                    new Vector2(12f, -20f), new Vector2(-12f, -4f));

            // Horizontal rule below label
            PlaytestUIHelpers.CreateRegion("FbDiv", parent,
                new Vector2(0f, 1f), new Vector2(1f, 1f),
                new Vector2(0f, -22f), new Vector2(0f, -21f),
                PlaytestUIStyles.Divider);

            // Main feedback text (large, centered area)
            _rollFeedbackText = PlaytestUIHelpers.CreateText("FbText", parent,
                "—  henüz atış yapılmadı  —",
                PlaytestUIStyles.FontTitle, PlaytestUIStyles.TextDisabled);
            _rollFeedbackText.alignment    = TextAlignmentOptions.Center;
            _rollFeedbackText.overflowMode = TextOverflowModes.Overflow;
            _rollFeedbackText.richText     = true;
            _rollFeedbackText.textWrappingMode = TMPro.TextWrappingModes.NoWrap;
            PlaytestUIHelpers.SetAnchors(_rollFeedbackText.gameObject,
                new Vector2(0f, 0.35f), new Vector2(1f, 1f),
                new Vector2(8f, 0f), new Vector2(-8f, -26f));

            // Hint text at bottom of feedback region
            var hintT = PlaytestUIHelpers.CreateText("FbHint", parent,
                "Zar Paneli'nden zarı seçin ve ROLL basın →",
                PlaytestUIStyles.FontMicro, PlaytestUIStyles.TextDisabled);
            hintT.alignment = TextAlignmentOptions.Center;
            PlaytestUIHelpers.SetAnchors(hintT.gameObject,
                new Vector2(0f, 0f), new Vector2(1f, 0.35f),
                new Vector2(8f, 4f), new Vector2(-8f, -4f));
        }

        private void BuildMarketScreen(Transform parent)
        {
            // Market panel: left 62%
            var mktArea = PlaytestUIHelpers.CreateRegion("MarketArea", parent,
                new Vector2(0f, 0f), new Vector2(0.62f, 1f),
                new Vector2(0f, 0f), new Vector2(-2f, 0f),
                PlaytestUIStyles.BgMarket);
            _marketPanel = new PlaytestMarketPanel();
            _marketPanel.Build(mktArea.transform, _gm, RefreshAll, InspectMarketBuff);

            // Detail panel: right 38%
            var detailArea = PlaytestUIHelpers.CreateRegion("MarketDetail", parent,
                new Vector2(0.62f, 0f), new Vector2(1f, 1f),
                new Vector2(2f, 0f), new Vector2(0f, 0f),
                new Color(0.07f, 0.07f, 0.12f, 1f));
            _marketDetail = new PlaytestDetailPanel();
            _marketDetail.Build(detailArea.transform);
        }

        private void BuildInvScreen(Transform parent)
        {
            // Inventory: left 62%
            var invArea = PlaytestUIHelpers.CreateRegion("InvArea", parent,
                new Vector2(0f, 0f), new Vector2(0.62f, 1f),
                new Vector2(0f, 0f), new Vector2(-2f, 0f),
                PlaytestUIStyles.BgInventory);
            _inventoryPanel = new PlaytestInventoryPanel();
            _inventoryPanel.Build(invArea.transform, _gm,
                SelectBuff, OnEquipClicked, OnEquipToFaceClicked, OnRemoveFromFaceClicked);

            // Detail: right 38%
            var detailArea = PlaytestUIHelpers.CreateRegion("InvDetail", parent,
                new Vector2(0.62f, 0f), new Vector2(1f, 1f),
                new Vector2(2f, 0f), new Vector2(0f, 0f),
                new Color(0.07f, 0.07f, 0.12f, 1f));
            _inventoryDetail = new PlaytestDetailPanel();
            _inventoryDetail.Build(detailArea.transform);
        }

        private void BuildGPScreen(Transform parent)
        {
            // GP panel: left 62%
            var gpArea = PlaytestUIHelpers.CreateRegion("GPArea", parent,
                new Vector2(0f, 0f), new Vector2(0.62f, 1f),
                new Vector2(0f, 0f), new Vector2(-2f, 0f),
                new Color(0.08f, 0.06f, 0.14f, 1f));
            _globalPassivePanel = new PlaytestGlobalPassivePanel();
            _globalPassivePanel.Build(gpArea.transform, _gm, RefreshAll, InspectGPOffer, InspectOwnedGP);

            // Detail: right 38%
            var detailArea = PlaytestUIHelpers.CreateRegion("GPDetail", parent,
                new Vector2(0.62f, 0f), new Vector2(1f, 1f),
                new Vector2(2f, 0f), new Vector2(0f, 0f),
                new Color(0.07f, 0.07f, 0.12f, 1f));
            _gpDetail = new PlaytestDetailPanel();
            _gpDetail.Build(detailArea.transform);
        }

        private void BuildDiceShopScreen(Transform parent)
        {
            // ShopWrap: top-anchored 320px strip (matches PlaytestDiceShopPanel's internal anchoring)
            var shopWrap = new GameObject("ShopWrap");
            shopWrap.transform.SetParent(parent, false);
            var shopRT       = shopWrap.AddComponent<RectTransform>();
            shopRT.anchorMin = new Vector2(0f, 1f);
            shopRT.anchorMax = new Vector2(1f, 1f);
            shopRT.offsetMin = new Vector2(0f, -320f);
            shopRT.offsetMax = new Vector2(0f, 0f);
            _diceShopPanel   = new PlaytestDiceShopPanel();
            _diceShopPanel.Build(shopWrap.transform, _gm, RefreshAll);
        }

        private void BuildHelpScreen(Transform parent)
        {
            _helpPanel = new PlaytestHelpPanel();
            _helpPanel.Build(parent);
        }
    }
}
