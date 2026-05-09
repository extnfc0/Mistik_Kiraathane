using MistikKiraathane.Dice;
using MistikKiraathane.Combat;
using MistikKiraathane.Core;

namespace MistikKiraathane.Buffs
{
    /// <summary>
    /// Kira Makbuzu (Uncommon) — At turn end, gain gold. First copy: +3, each extra: +1, max +6.
    /// Stacking is tracked via turnState.kiraMakbuzuGoldThisTurn.
    /// Timing: Utility (economy only, no damage pipeline effect)
    /// </summary>
    public class BuffEffect_KiraMakbuzu : BuffEffect
    {
        public override void OnTurnEndEconomy(RunState runState, TurnState turnState, bool passedTarget)
        {
            int already = turnState.kiraMakbuzuGoldThisTurn;
            if (already >= 6) return; // cap reached

            int bonus = already == 0 ? 3 : 1;
            int newTotal = System.Math.Min(already + bonus, 6);
            int actual = newTotal - already;

            runState.AddGold(actual);
            turnState.kiraMakbuzuGoldThisTurn = newTotal;
            EventBus.FireLogMessage($"Kira Makbuzu: +{actual} gold (total this turn: {newTotal})");
        }
    }
}
