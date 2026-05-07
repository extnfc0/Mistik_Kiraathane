using MistikKiraathane.Dice;
using MistikKiraathane.Combat;
using MistikKiraathane.Core;

namespace MistikKiraathane.Buffs
{
    /// <summary>
    /// Buff #4: Nazar Boncuğu
    /// Blocks the first health loss once per run.
    /// After being used, set isSpent = true.
    /// Timing: Defensive
    /// </summary>
    public class BuffEffect_NazarBoncugu : BuffEffect
    {
        public override bool OnDefensive(BuffInstance buff, RunState runState)
        {
            if (buff.isSpent) return false;

            buff.isSpent = true;
            EventBus.FireLogMessage("Nazar Boncuğu can kaybını engelledi! (Tek kullanımlık — artık harcandı.)");
            EventBus.FireBuffTriggered(buff);
            return true; // Block the health loss
        }
    }
}
