using System.Collections.Generic;
using UnityEngine;
using MistikKiraathane.Dice;
using MistikKiraathane.Buffs;
using MistikKiraathane.Combat;
using MistikKiraathane.Market;
using MistikKiraathane.Boss;

namespace MistikKiraathane.Core
{
    /// <summary>
    /// Controls the turn flow: phase transitions, turn start/end,
    /// target score checks, gold rewards, boss damage.
    /// </summary>
    public class TurnManager : MonoBehaviour
    {
        private RunState _runState;
        private TurnState _currentTurnState;
        private DamageResolver _resolver;
        private DiceManager _diceManager;
        private MarketManager _marketManager;
        private BossManager _bossManager;
        private GlobalPassiveManager _globalPassiveManager;
        private GamePhase _currentPhase;

        public TurnState CurrentTurnState => _currentTurnState;
        public GamePhase CurrentPhase => _currentPhase;

        public void Initialize(RunState runState, DamageResolver resolver,
            DiceManager diceManager, MarketManager marketManager, BossManager bossManager,
            GlobalPassiveManager globalPassiveManager)
        {
            _runState = runState;
            _resolver = resolver;
            _diceManager = diceManager;
            _marketManager = marketManager;
            _bossManager = bossManager;
            _globalPassiveManager = globalPassiveManager;
        }

        /// <summary>
        /// Start a new turn.
        /// </summary>
        public void StartTurn()
        {
            if (!_runState.isRunActive) return;

            int turn = _runState.currentTurn;
            int target = _runState.GetCurrentTargetScore();

            _currentTurnState = new TurnState(turn, target);
            _diceManager.SetTurnState(_currentTurnState);

            // Refresh AP
            _runState.RefreshAP();

            // Reset reroll counter for new turn
            _runState.rerollCountThisTurn = 0;

            // Reset dice turn state
            foreach (var dice in _runState.allDice)
            {
                dice.ResetTurnState();
            }

            EventBus.FireLogMessage($"══════════════════════════════════");
            EventBus.FireLogMessage($"TUR {turn} BAŞLADI — Hedef Skor: {target}");
            EventBus.FireLogMessage($"Can: {_runState.health} | Altın: {_runState.gold} | AP: {_runState.currentAP}/{_runState.maxAP}");

            // Turn-start economy buffs (e.g. Esnafin Defteri)
            foreach (var d in _runState.allDice)
                foreach (var buff in d.equippedBuffs)
                    if (!buff.isSealedThisTurn && !buff.isSpent)
                        _resolver.GetEffect(buff)?.OnTurnStartEconomy(_runState, _currentTurnState);

            // Global passive turn-start hooks (e.g. InventoryInvestor)
            _globalPassiveManager?.ApplyOnTurnStart(_currentTurnState, _runState);

            // Check boss activation
            if (_bossManager.ShouldActivateOnTurn(turn))
            {
                _bossManager.ActivateBoss();
                EventBus.FireLogMessage($"⚔️ Boss turu: Tur {turn}.");
            }

            // Boss manipulation at turn start
            _bossManager.OnTurnStart();

            // Generate market
            _marketManager.GenerateMarket();
            // Global Passive market unlocks on Turn 2; no offers on Turn 1
            if (_runState.currentTurn >= 2)
                _globalPassiveManager?.GenerateMarketOffers(_runState.marketLevel);

            // Enter market phase
            SetPhase(GamePhase.MarketPhase);
            EventBus.FireTurnStart(turn);
        }

        /// <summary>
        /// Transition to roll phase.
        /// </summary>
        public void EnterRollPhase()
        {
            Debug.Log("[PHASE DEBUG] EnterRollPhase called");
            SetPhase(GamePhase.RollPhase);
            EventBus.FireLogMessage("Atış fazına geçildi.");
        }

        /// <summary>
        /// End the current turn. Applies turn-end effects, checks target score, awards gold.
        /// </summary>
        public void EndTurn()
        {
            if (_currentPhase == GamePhase.RunOver) return;
            SetPhase(GamePhase.TurnEnd);

            int turn = _runState.currentTurn;
            int totalDamage = _currentTurnState.totalDamage;

            // Apply turn-end global effects (Çift Altı Büyüsü, Cinli Nargile)
            totalDamage = _resolver.ApplyTurnEndGlobals(totalDamage, _currentTurnState, _runState.allDice);
            _currentTurnState.totalDamage = totalDamage;

            // Global passive turn-end hooks (SingleDieStarter, FaceCollector)
            if (_globalPassiveManager != null)
            {
                int gpBonus = _globalPassiveManager.ApplyOnTurnEnd(_currentTurnState, _runState);
                if (gpBonus != 0)
                {
                    totalDamage += gpBonus;
                    _currentTurnState.totalDamage = totalDamage;
                }
            }

            EventBus.FireLogMessage($"Tur sonu toplam hasar: {totalDamage}");

            // Target score check
            int target = _currentTurnState.targetScore;
            bool passedTarget = totalDamage >= target;

            EventBus.FireTargetScoreChecked(passedTarget, totalDamage, target);

            if (passedTarget)
            {
                EventBus.FireLogMessage($"✅ Başarılı! {totalDamage}/{target} — Hedef skor karşılandı.");
            }
            else
            {
                EventBus.FireLogMessage($"❌ Başarısız! {totalDamage}/{target} — Hedef skor karşılanamadı.");

                // Check defensive buffs (Nazar Boncuğu)
                bool blocked = _resolver.CheckDefensiveBuffs(_runState);
                if (!blocked)
                {
                    int healthLoss = _bossManager.IsBossActive ? 2 : 1;
                    bool died = _runState.ModifyHealth(-healthLoss);
                    EventBus.FireLogMessage($"{healthLoss} can kaybedildi. Kalan can: {_runState.health}");

                    if (died)
                    {
                        EventBus.FireLogMessage("💀 Can bitti! Run sona erdi.");
                        EndRun(false);
                        return;
                    }
                }
                else
                {
                    EventBus.FireLogMessage("🛡️ Can kaybı engellendi!");
                }
            }

            // Boss damage
            if (_bossManager.IsBossActive)
            {
                bool bossDefeated = _bossManager.ApplyDamage(totalDamage);
                if (bossDefeated)
                {
                    EventBus.FireLogMessage("Boss temizlendi!");
                    if (_runState.health < GameConstants.StartingHealth)
                    {
                        _runState.ModifyHealth(1);
                        EventBus.FireLogMessage($"+1 Can (boss temizleme bonusu). Kalan can: {_runState.health}");
                    }
                }
            }

            // Gold rewards
            AwardGold(passedTarget);

            // Turn-end economy buffs (Kira Makbuzu, Kibrit Kutusu, Rehin Bileklik)
            foreach (var d in _runState.allDice)
                foreach (var buff in d.equippedBuffs)
                    if (!buff.isSealedThisTurn && !buff.isSpent)
                        _resolver.GetEffect(buff)?.OnTurnEndEconomy(_runState, _currentTurnState, passedTarget);

            // Clear boss manipulation
            _bossManager.OnTurnEnd();

            // Advance turn
            _runState.currentTurn++;

            EventBus.FireTurnEnd(turn);

            // Start next turn
            StartTurn();
        }

        /// <summary>
        /// Pass the turn without rolling. Counts as failing the target score.
        /// </summary>
        public void PassTurn()
        {
            EventBus.FireLogMessage("Tur pas geçildi.");
            EndTurn();
        }

        /// <summary>
        /// Award gold at end of turn.
        /// </summary>
        private void AwardGold(bool passedTarget)
        {
            int turnGold = GameConstants.GetGoldRewardForTurn(_runState.currentTurn);
            _runState.AddGold(turnGold);
            EventBus.FireLogMessage($"+{turnGold} Altın (tur ödülü)");

            // Efficiency bonus: single roll success
            if (passedTarget && _currentTurnState.rollCount == 1)
            {
                _runState.AddGold(GameConstants.GoldEfficiencyBonus);
                EventBus.FireLogMessage($"+{GameConstants.GoldEfficiencyBonus} Altın (verimlilik bonusu — tek atışta başarı!)");
            }
        }

        /// <summary>
        /// End the run.
        /// </summary>
        public void EndRun(bool won)
        {
            _runState.isRunActive = false;
            _runState.runWon = won;
            SetPhase(GamePhase.RunOver);
            EventBus.FireRunEnd(won);

            if (won)
                EventBus.FireLogMessage("🎊 Tebrikler! Run başarıyla tamamlandı!");
            else
                EventBus.FireLogMessage($"☠️ Run sona erdi. Tur: {_runState.currentTurn}");
        }

        private void SetPhase(GamePhase phase)
        {
            Debug.Log($"[PHASE DEBUG] New phase: {phase} (Previous: {_currentPhase})");
            _currentPhase = phase;
            EventBus.FirePhaseChanged(phase);
        }
    }
}
