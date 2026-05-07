using System.Collections.Generic;
using MistikKiraathane.Dice;
using MistikKiraathane.Combat;
using MistikKiraathane.Core;

namespace MistikKiraathane.Buffs
{
    /// <summary>
    /// Buff #3: Tavla Pionu
    /// Adds +1 to a neighboring die's result this turn.
    /// Neighbor determined by UI order (right first, then left).
    /// Stored as a pending modifier applied when the neighbor is rolled.
    /// Timing: NeighborModifier
    /// </summary>
    public class BuffEffect_TavlaPionu : BuffEffect
    {
        public override int OnNeighborModifier(DiceInstance dice, int currentValue,
            RollContext ctx, TurnState turnState, DamageLogEntry log)
        {
            // Find this die's index in the dice list
            int myIndex = -1;
            for (int i = 0; i < ctx.allDice.Count; i++)
            {
                if (ctx.allDice[i].uniqueId == dice.uniqueId)
                {
                    myIndex = i;
                    break;
                }
            }

            if (myIndex < 0)
            {
                log.AddStep(new DamageStep("Tavla Pionu", currentValue, currentValue,
                    "+0", "Zar listede bulunamadı."));
                return 0;
            }

            // Try right neighbor first, then left
            DiceInstance neighbor = null;
            string direction = "";

            if (myIndex + 1 < ctx.allDice.Count)
            {
                neighbor = ctx.allDice[myIndex + 1];
                direction = "sağ";
            }
            else if (myIndex - 1 >= 0)
            {
                neighbor = ctx.allDice[myIndex - 1];
                direction = "sol";
            }

            if (neighbor == null)
            {
                log.AddStep(new DamageStep("Tavla Pionu", currentValue, currentValue,
                    "+0", "Komşu zar yok — etki yok."));
                return 0;
            }

            // Check if the neighbor has already been rolled
            if (neighbor.hasBeenRolledThisTurn)
            {
                log.AddStep(new DamageStep("Tavla Pionu", currentValue, currentValue,
                    "+0", $"{direction} komşu {neighbor.diceData.displayName} zaten atıldı — geriye dönük uygulanmaz."));
                return 0;
            }

            // Create pending modifier for the neighbor
            var pending = new PendingModifier(
                neighbor.uniqueId, 1,
                "Tavla Pionu", Instance.uniqueId
            );
            turnState.pendingModifiers.Add(pending);

            log.AddStep(new DamageStep("Tavla Pionu", currentValue, currentValue,
                "+1 → komşu", $"{direction} komşu {neighbor.diceData.displayName} zarına +1 bekliyor."));

            return 0; // No self-damage modification
        }
    }
}
