using UnityEngine;
using TMPro;
using MistikKiraathane.Core;

namespace MistikKiraathane.UI
{
    internal class PlaytestStatusPanel
    {
        private TextMeshProUGUI _titleText;
        private TextMeshProUGUI _statusText;
        private TextMeshProUGUI _bossText;
        private GameManager _gm;

        internal void Build(Transform parent, GameManager gm)
        {
            _gm = gm;

            _titleText = PlaytestUIHelpers.CreateText("Title", parent,
                "MİSTİK KIRAATHANE", PlaytestUIStyles.FontTitle, Color.yellow);
            _titleText.alignment    = TextAlignmentOptions.MiddleLeft;
            _titleText.overflowMode = TextOverflowModes.Overflow;
            _titleText.richText     = true;
            PlaytestUIHelpers.SetAnchors(_titleText.gameObject,
                new Vector2(0f, 0f), new Vector2(0.22f, 1f),
                new Vector2(6f, 4f), new Vector2(-2f, -4f));

            _statusText = PlaytestUIHelpers.CreateText("Status", parent,
                "Run başlamadı.", PlaytestUIStyles.FontNormal, Color.white);
            _statusText.alignment    = TextAlignmentOptions.MiddleLeft;
            _statusText.overflowMode = TextOverflowModes.Overflow;
            _statusText.richText     = true;
            _statusText.lineSpacing  = 2f;
            PlaytestUIHelpers.SetAnchors(_statusText.gameObject,
                new Vector2(0.22f, 0f), new Vector2(0.72f, 1f),
                new Vector2(4f, 4f), new Vector2(-4f, -4f));

            _bossText = PlaytestUIHelpers.CreateText("BossStatus", parent,
                "", PlaytestUIStyles.FontNormal, Color.white);
            _bossText.alignment    = TextAlignmentOptions.MiddleCenter;
            _bossText.overflowMode = TextOverflowModes.Overflow;
            _bossText.richText     = true;
            PlaytestUIHelpers.SetAnchors(_bossText.gameObject,
                new Vector2(0.72f, 0f), new Vector2(1f, 1f),
                new Vector2(4f, 4f), new Vector2(-4f, -4f));
        }

        internal void Refresh()
        {
            if (_statusText == null) return;
            var run = _gm?.CurrentRun;
            if (run == null)
            {
                _statusText.text = $"<color={PlaytestUIStyles.HexMuted}>Run başlamadı.</color>";
                _bossText.text   = "";
                return;
            }

            string phase  = _gm.turnManager?.CurrentPhase.ToString() ?? "?";
            int    damage = _gm.turnManager?.CurrentTurnState?.totalDamage ?? 0;
            int    target = run.GetCurrentTargetScore();
            bool   isBossTurn  = GameConstants.IsBossTurn(run.currentTurn);
            bool   nextIsBoss  = GameConstants.IsBossTurn(run.currentTurn + 1);
            bool   bossActive  = _gm.bossManager?.IsBossActive == true;
            int    bossHP      = _gm.CurrentRun?.currentBoss?.currentHP ?? 0;
            int    bossMaxHP   = _gm.CurrentRun?.currentBoss?.maxHP     ?? 80;

            // Status line 1: turn + phase + gold + AP (with mini-bar)
            string turnStr  = isBossTurn
                ? $"<color={PlaytestUIStyles.HexBoss}>T{run.currentTurn} ★</color>"
                : $"T{run.currentTurn}";
            string phaseStr = $"<color={PlaytestUIStyles.HexPhase}>{phase}</color>";
            string goldStr  = $"<color={PlaytestUIStyles.HexGold}>◆{run.gold}g</color>";
            string apBar    = BuildProgressBar(run.currentAP, run.maxAP, 8);
            string apStr    = $"<color={PlaytestUIStyles.HexAP}>AP {run.currentAP}/{run.maxAP} {apBar}</color>";

            // Status line 2: HP (urgent if low) + damage progress bar + market level
            string hpColor  = run.health <= 1 ? PlaytestUIStyles.HexBoss : PlaytestUIStyles.HexHP;
            string hpWarn   = run.health <= 1 ? " ⚠" : "";
            string hpStr    = $"<color={hpColor}>❤{run.health}{hpWarn}</color>";

            bool   dmgHit    = damage >= target;
            string barColor  = dmgHit ? PlaytestUIStyles.HexSuccess : PlaytestUIStyles.HexHP;
            string dmgBar    = BuildProgressBar(damage, target, 10);
            string dmgLabel  = dmgHit ? $"✓{damage}" : $"{damage}/{target}";
            string dmgStr    = $"<color={barColor}>{dmgBar} {dmgLabel}</color>";
            string mktStr    = $"<color={PlaytestUIStyles.HexMuted}>Lv{run.marketLevel}</color>";

            _statusText.text =
                $"{turnStr}  {phaseStr}  {goldStr}  {apStr}\n" +
                $"{hpStr}  {dmgStr}  {mktStr}";

            // Boss status panel (right column)
            if (bossActive)
            {
                string hpBar = BuildProgressBar(bossHP, bossMaxHP, 10);
                _bossText.text =
                    $"<color={PlaytestUIStyles.HexBoss}><b>★ PATRON AKTİF</b></color>\n" +
                    $"<color={PlaytestUIStyles.HexBoss}>{hpBar} {bossHP}/{bossMaxHP}</color>";
            }
            else if (nextIsBoss)
            {
                _bossText.text =
                    $"<color={PlaytestUIStyles.HexBossWarn}><b>⚠ PATRON YAKINLAŞIYOR</b></color>\n" +
                    $"<color={PlaytestUIStyles.HexBossWarn}>T{run.currentTurn + 1} patron turu</color>";
            }
            else
            {
                _bossText.text = "";
            }
        }

        private static string BuildProgressBar(int value, int max, int width)
        {
            if (max <= 0) return "[" + new string('░', width) + "]";
            int filled = Mathf.Clamp(value * width / max, 0, width);
            return "[" + new string('█', filled) + new string('░', width - filled) + "]";
        }
    }
}
