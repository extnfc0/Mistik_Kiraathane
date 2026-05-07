using System;

namespace MistikKiraathane.Combat
{
    /// <summary>
    /// One step in the damage calculation pipeline.
    /// Used for combat log transparency.
    /// </summary>
    [Serializable]
    public class DamageStep
    {
        public string sourceName;      // Buff or system that caused this step
        public int beforeValue;        // Value before this step
        public int afterValue;         // Value after this step
        public string operationText;   // e.g., "+2", "×1.5", "→25"
        public string reason;          // Human-readable explanation

        public DamageStep(string source, int before, int after, string operation, string reason)
        {
            this.sourceName = source;
            this.beforeValue = before;
            this.afterValue = after;
            this.operationText = operation;
            this.reason = reason;
        }

        public override string ToString()
        {
            return $"{sourceName}: {operationText}. {beforeValue} → {afterValue}. {reason}";
        }
    }
}
