using UnityEngine;
using MistikKiraathane.Core;

namespace MistikKiraathane.Boss
{
    /// <summary>
    /// Manages boss encounters: activation, manipulation, damage, and defeat.
    /// </summary>
    public class BossManager : MonoBehaviour
    {
        private RunState _runState;
        private BossData _bossData;
        private BossModifier _currentModifier;

        public BossInstance CurrentBoss => _runState?.currentBoss;
        public bool IsBossActive => _runState?.currentBoss != null && _runState.currentBoss.isActive;

        public void Initialize(RunState runState, BossData bossData)
        {
            _runState = runState;
            _bossData = bossData;
        }

        /// <summary>
        /// Activate the boss. Can be called at the designated turn or via debug.
        /// </summary>
        public void ActivateBoss()
        {
            if (_runState.currentBoss != null && _runState.currentBoss.isActive) return;

            _runState.currentBoss = new BossInstance(_bossData);
            _runState.currentBoss.isActive = true;

            // Create the appropriate modifier
            _currentModifier = new BossModifier_ZabitaBaskini();

            EventBus.FireLogMessage($"⚔️ {_bossData.displayName} başladı! HP: {_bossData.maxHP}");
            EventBus.FireBossActivated();
        }

        /// <summary>
        /// Called at the start of each turn to apply boss manipulation (seal buffs).
        /// </summary>
        public void OnTurnStart()
        {
            if (!IsBossActive) return;
            _currentModifier?.ApplyManipulation(_runState.currentBoss, _runState);
        }

        /// <summary>
        /// Apply turn damage to the boss.
        /// Returns true if the boss was defeated this turn.
        /// </summary>
        public bool ApplyDamage(int damage)
        {
            if (!IsBossActive) return false;

            bool defeated = _runState.currentBoss.TakeDamage(damage);
            EventBus.FireBossDamaged(damage);

            EventBus.FireLogMessage($"{_bossData.displayName} HP: {_runState.currentBoss.currentHP}/{_bossData.maxHP} (-{damage} hasar)");

            if (defeated)
            {
                EventBus.FireLogMessage($"🎉 {_bossData.displayName} yenildi! +{_bossData.goldReward} Altın.");
                _runState.AddGold(_bossData.goldReward);
                EventBus.FireBossDefeated();
            }

            return defeated;
        }

        /// <summary>
        /// Called at end of turn to clear boss manipulation (unseal buffs).
        /// </summary>
        public void OnTurnEnd()
        {
            if (_runState.currentBoss == null) return;
            _currentModifier?.ClearManipulation(_runState.currentBoss, _runState);
        }

        /// <summary>
        /// Check if boss should activate at the start of a turn.
        /// Returns true on every boss turn (T8, T16, T24...) unless one is currently active.
        /// </summary>
        public bool ShouldActivateOnTurn(int turnNumber)
        {
            if (_runState.currentBoss != null && !_runState.currentBoss.isDefeated) return false;
            return GameConstants.IsBossTurn(turnNumber);
        }

        /// <summary>
        /// Debug: Set boss HP to a specific value.
        /// </summary>
        public void DebugSetBossHP(int hp)
        {
            if (_runState.currentBoss == null) return;
            _runState.currentBoss.currentHP = hp;
            EventBus.FireLogMessage($"[DEBUG] Boss HP → {hp}");
        }
    }
}
