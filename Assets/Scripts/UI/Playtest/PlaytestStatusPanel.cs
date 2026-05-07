using UnityEngine;
using TMPro;
using MistikKiraathane.Core;

namespace MistikKiraathane.UI
{
    internal class PlaytestStatusPanel
    {
        private TextMeshProUGUI _statusText;
        private GameManager _gm;

        internal void Build(Transform parent, GameManager gm)
        {
            _gm = gm;

            PlaytestUIHelpers.CreateText("Title", parent,
                "MİSTİK KIRAATHANEا — PLAYTEST UI", PlaytestUIStyles.FontTitle, Color.yellow)
                .SetAnchorsOnParent(new Vector2(0f, 1f), new Vector2(0.35f, 1f),
                    new Vector2(4f, -40f), new Vector2(-2f, -4f));

            _statusText = PlaytestUIHelpers.CreateText("Status", parent,
                "Run başlamadı.", PlaytestUIStyles.FontTitle, Color.white);
            _statusText.alignment    = TextAlignmentOptions.TopLeft;
            _statusText.overflowMode = TextOverflowModes.Overflow;
            PlaytestUIHelpers.SetAnchors(_statusText.gameObject,
                new Vector2(0.35f, 0f), new Vector2(1f, 1f),
                new Vector2(4f, 4f), new Vector2(-4f, -4f));
        }

        internal void Refresh()
        {
            if (_statusText == null) return;
            var run = _gm?.CurrentRun;
            if (run == null) { _statusText.text = "Run başlamadı."; return; }
            string phase  = _gm.turnManager?.CurrentPhase.ToString() ?? "?";
            int    damage = _gm.turnManager?.CurrentTurnState?.totalDamage ?? 0;
            int    target = run.GetCurrentTargetScore();
            _statusText.text =
                $"Tur:{run.currentTurn} | Faz:{phase} | Altın:{run.gold} | AP:{run.currentAP}/{run.maxAP}\n" +
                $"Can:{run.health} | Hedef:{target} | Hasar:{damage} | MktLvl:{run.marketLevel}";
        }
    }
}
