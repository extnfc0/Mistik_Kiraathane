using System;
using System.Collections.Generic;

namespace MistikKiraathane.Combat
{
    /// <summary>
    /// Complete log entry for one die roll's damage calculation.
    /// Contains all DamageSteps and metadata.
    /// </summary>
    [Serializable]
    public class DamageLogEntry
    {
        public string diceId;
        public string diceName;
        public int turnNumber;
        public bool isEcho;
        public List<DamageStep> steps = new List<DamageStep>();
        public int finalDamage;
        public DateTime timestamp;

        public DamageLogEntry(string diceId, string diceName, int turn, bool isEcho)
        {
            this.diceId = diceId;
            this.diceName = diceName;
            this.turnNumber = turn;
            this.isEcho = isEcho;
            this.steps = new List<DamageStep>();
            this.timestamp = DateTime.Now;
        }

        public void AddStep(DamageStep step)
        {
            steps.Add(step);
        }

        /// <summary>
        /// Generate full log text for this entry.
        /// </summary>
        public List<string> GetLogLines()
        {
            var lines = new List<string>();
            string echoTag = isEcho ? " [ECHO]" : "";
            lines.Add($"--- {diceName}{echoTag} atılıyor ---");
            foreach (var step in steps)
            {
                if (step.operationText == "+0") continue;
                lines.Add($"  {step}");
            }
            lines.Add($"  Final hasar: {finalDamage}");
            return lines;
        }
    }
}
