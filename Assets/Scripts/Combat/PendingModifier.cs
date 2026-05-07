using System;

namespace MistikKiraathane.Combat
{
    /// <summary>
    /// A pending modifier created by neighbor buff effects (Tavla Pionu, Okeyin Laneti).
    /// Applied when the target die is rolled.
    /// </summary>
    [Serializable]
    public class PendingModifier
    {
        public string targetDiceId;
        public int bonusAmount;
        public string sourceName;
        public string sourceBuffId;
        public bool applied;

        public PendingModifier(string targetDiceId, int bonusAmount, string sourceName, string sourceBuffId)
        {
            this.targetDiceId = targetDiceId;
            this.bonusAmount = bonusAmount;
            this.sourceName = sourceName;
            this.sourceBuffId = sourceBuffId;
            this.applied = false;
        }
    }
}
