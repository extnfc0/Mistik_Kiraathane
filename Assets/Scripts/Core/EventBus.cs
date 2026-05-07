using System;
using System.Collections.Generic;
using MistikKiraathane.Dice;
using MistikKiraathane.Buffs;

namespace MistikKiraathane.Core
{
    /// <summary>
    /// Simple event bus for decoupled communication between systems.
    /// Uses C# events/Actions. All events are static for global access.
    /// </summary>
    public static class EventBus
    {
        // Turn events
        public static event Action<int> OnTurnStart;          // turnNumber
        public static event Action<int> OnTurnEnd;            // turnNumber
        public static event Action<GamePhase> OnPhaseChanged;

        // Dice events
        public static event Action<DiceInstance, DiceRollResult> OnDiceRolled;
        public static event Action<DiceInstance> OnDiceBought;
        public static event Action OnDiceListChanged;

        // Buff events
        public static event Action<BuffInstance> OnBuffBought;
        public static event Action<BuffInstance, DiceInstance> OnBuffEquipped;
        public static event Action<BuffInstance, DiceInstance> OnBuffRemoved;
        public static event Action<BuffInstance> OnBuffTriggered;
        public static event Action<BuffInstance, string> OnBuffSkipped; // buff, reason

        // Boss events
        public static event Action OnBossActivated;
        public static event Action OnBossDefeated;
        public static event Action<int> OnBossDamaged; // damage dealt

        // Resource events
        public static event Action<int, int> OnHealthChanged;  // newValue, delta
        public static event Action<int, int> OnGoldChanged;    // newValue, delta
        public static event Action<int, int> OnAPChanged;      // newValue, maxAP

        // Market events
        public static event Action OnMarketRefreshed;
        public static event Action<int> OnMarketLevelUp;       // newLevel

        // Run events
        public static event Action OnRunStarted;
        public static event Action<bool> OnRunEnd;             // won

        // Log event
        public static event Action<string> OnLogMessage;

        // Player choice events (Falcının Küresi)
        public static event Action<PlayerChoiceRequest> OnPlayerChoiceRequested;
        public static event Action<bool> OnPlayerChoiceResolved; // true = accept, false = reroll

        // Target score
        public static event Action<bool, int, int> OnTargetScoreChecked; // passed, damage, target

        // --- Fire methods ---

        public static void FireTurnStart(int turn) => OnTurnStart?.Invoke(turn);
        public static void FireTurnEnd(int turn) => OnTurnEnd?.Invoke(turn);
        public static void FirePhaseChanged(GamePhase phase) => OnPhaseChanged?.Invoke(phase);

        public static void FireDiceRolled(DiceInstance dice, DiceRollResult result) => OnDiceRolled?.Invoke(dice, result);
        public static void FireDiceBought(DiceInstance dice) => OnDiceBought?.Invoke(dice);
        public static void FireDiceListChanged() => OnDiceListChanged?.Invoke();

        public static void FireBuffBought(BuffInstance buff) => OnBuffBought?.Invoke(buff);
        public static void FireBuffEquipped(BuffInstance buff, DiceInstance dice) => OnBuffEquipped?.Invoke(buff, dice);
        public static void FireBuffRemoved(BuffInstance buff, DiceInstance dice) => OnBuffRemoved?.Invoke(buff, dice);
        public static void FireBuffTriggered(BuffInstance buff) => OnBuffTriggered?.Invoke(buff);
        public static void FireBuffSkipped(BuffInstance buff, string reason) => OnBuffSkipped?.Invoke(buff, reason);

        public static void FireBossActivated() => OnBossActivated?.Invoke();
        public static void FireBossDefeated() => OnBossDefeated?.Invoke();
        public static void FireBossDamaged(int damage) => OnBossDamaged?.Invoke(damage);

        public static void FireHealthChanged(int newValue, int delta) => OnHealthChanged?.Invoke(newValue, delta);
        public static void FireGoldChanged(int newValue, int delta) => OnGoldChanged?.Invoke(newValue, delta);
        public static void FireAPChanged(int newValue, int maxAP) => OnAPChanged?.Invoke(newValue, maxAP);

        public static void FireMarketRefreshed() => OnMarketRefreshed?.Invoke();
        public static void FireMarketLevelUp(int level) => OnMarketLevelUp?.Invoke(level);

        public static void FireRunStarted() => OnRunStarted?.Invoke();
        public static void FireRunEnd(bool won) => OnRunEnd?.Invoke(won);

        public static void FireLogMessage(string msg) => OnLogMessage?.Invoke(msg);

        public static void FirePlayerChoiceRequested(PlayerChoiceRequest req) => OnPlayerChoiceRequested?.Invoke(req);
        public static void FirePlayerChoiceResolved(bool accepted) => OnPlayerChoiceResolved?.Invoke(accepted);

        public static void FireTargetScoreChecked(bool passed, int damage, int target) => OnTargetScoreChecked?.Invoke(passed, damage, target);

        /// <summary>
        /// Clears all event subscriptions. Call when starting a new run.
        /// </summary>
        public static void ClearAll()
        {
            OnTurnStart = null;
            OnTurnEnd = null;
            OnPhaseChanged = null;
            OnDiceRolled = null;
            OnDiceBought = null;
            OnDiceListChanged = null;
            OnBuffBought = null;
            OnBuffEquipped = null;
            OnBuffRemoved = null;
            OnBuffTriggered = null;
            OnBuffSkipped = null;
            OnBossActivated = null;
            OnBossDefeated = null;
            OnBossDamaged = null;
            OnHealthChanged = null;
            OnGoldChanged = null;
            OnAPChanged = null;
            OnMarketRefreshed = null;
            OnMarketLevelUp = null;
            OnRunStarted = null;
            OnRunEnd = null;
            OnLogMessage = null;
            OnPlayerChoiceRequested = null;
            OnPlayerChoiceResolved = null;
            OnTargetScoreChecked = null;
        }
    }

    /// <summary>
    /// Request object for player choice (Falcının Küresi).
    /// DamageResolver creates this; UI responds to it.
    /// </summary>
    public class PlayerChoiceRequest
    {
        public string diceId;
        public string diceName;
        public int rollValue;
        public int effectiveMax;
        public string buffName;
        public Action<bool> callback; // true = accept, false = reroll
    }
}
