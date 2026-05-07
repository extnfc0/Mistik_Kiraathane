using System.Collections.Generic;
using UnityEngine;
using MistikKiraathane.Core;
using MistikKiraathane.Dice;

namespace MistikKiraathane.Market
{
    /// <summary>
    /// Manages the dice shop where players can buy new dice.
    /// </summary>
    public class DiceShopManager : MonoBehaviour
    {
        private RunState _runState;
        private List<DiceData> _availableDice;
        private DiceManager _diceManager;

        public List<DiceData> AvailableDice => _availableDice;

        public void Initialize(RunState runState, List<DiceData> availableDice, DiceManager diceManager)
        {
            _runState = runState;
            _availableDice = availableDice;
            _diceManager = diceManager;
        }

        /// <summary>
        /// Buy a die by its DiceData.
        /// Returns error message or null if successful.
        /// </summary>
        public string BuyDice(DiceData diceData)
        {
            return _diceManager.BuyDice(diceData);
        }

        /// <summary>
        /// Check if the player can buy a specific die type.
        /// Returns error message or null if possible.
        /// </summary>
        public string CanBuyDice(DiceData diceData)
        {
            if (_runState.allDice.Count >= GameConstants.MaxDiceCount)
                return $"Maksimum zar sayısına ulaşıldı ({GameConstants.MaxDiceCount}).";
            if (_runState.gold < diceData.purchaseCost)
                return $"Yetersiz altın. {diceData.displayName} için {diceData.purchaseCost} Altın gerekli.";
            return null;
        }
    }
}
