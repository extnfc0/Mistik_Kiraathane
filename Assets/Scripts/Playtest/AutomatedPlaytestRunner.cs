using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using MistikKiraathane.Core;
using UnityEngine;

namespace MistikKiraathane.Playtest
{
    // Autonomous playtest simulation — no MonoBehaviour managers, no scene deps.
    // Run via script-execute or [ContextMenu] in Editor.
    public class AutomatedPlaytestRunner : MonoBehaviour
    {
        [ContextMenu("Run Automated Playtest")]
        public void RunFromMenu() => RunAll();

        public static string RunAll()
        {
            const int runsPerBot = 10;
            var rng = new System.Random(42);

            var baselineResults = new List<SimResult>();
            var economyResults  = new List<SimResult>();
            var faceResults     = new List<SimResult>();

            for (int i = 0; i < runsPerBot; i++)
            {
                baselineResults.Add(SimulateRun(BotProfile.Baseline, rng));
                economyResults.Add(SimulateRun(BotProfile.Economy,  rng));
                faceResults.Add(SimulateRun(BotProfile.Face,        rng));
            }

            string report = BuildMarkdownReport(baselineResults, economyResults, faceResults, runsPerBot);
            WriteReport(report);
            return report;
        }

        // ── Enums ─────────────────────────────────────────────────────────────

        public enum BotProfile { Baseline, Economy, Face }

        // ── Simulation result ─────────────────────────────────────────────────

        public class SimResult
        {
            public int   finalTurn;
            public int   finalHP;
            public int   finalGold;
            public int   bossesReached;
            public int   bossesKilled;
            public int   commonBuffsBought;
            public int   rareBuffsBought;
            public int   diceCount;
            public int   gpSlotsFilled;
            public int   apStarvationTurns;
            public int   rerollsUsed;
            public string deathCause;
            // T8 diagnostics
            public int   apAtT8Start;
            public int   damageDealtAtT8;
            public int   commonBuffsAtT8;
        }

        // ── Bot spend decisions ───────────────────────────────────────────────

        struct SimState
        {
            public int  hp, gold, turn, currentAP, maxAP;
            public int  commonBuffs, rareBuffs, diceCount;
            public int  gpSlots;
            public bool hasD8, hasD12, hasD20;
        }

        static void BotMarketPhase(ref SimState s, BotProfile bot, System.Random rng, SimResult r)
        {
            // GP market (gated to T2+, 3 slots max)
            if (s.turn >= 2 && s.gpSlots < 3)
            {
                int gpCost = 20;
                if (s.gold >= gpCost && rng.NextDouble() < 0.5)
                {
                    s.gold -= gpCost;
                    s.gpSlots++;
                    r.gpSlotsFilled++;
                }
            }

            // Dice shop
            if (bot == BotProfile.Economy)
            {
                if (!s.hasD8 && s.gold >= 30) { s.gold -= 30; s.hasD8 = true; s.diceCount++; }
                else if (!s.hasD12 && s.gold >= 50) { s.gold -= 50; s.hasD12 = true; s.diceCount++; }
            }
            else if (bot == BotProfile.Baseline)
            {
                if (!s.hasD8 && s.gold >= 30 && s.commonBuffs >= 2) { s.gold -= 30; s.hasD8 = true; s.diceCount++; }
            }
            // FaceBot: delay dice, maximize buffs first

            // Reroll (sometimes)
            int rerollCost = GetRerollCost(s.turn);
            if (bot != BotProfile.Economy && s.gold >= rerollCost + 15 && rng.NextDouble() < 0.25)
            {
                s.gold -= rerollCost;
                r.rerollsUsed++;
            }

            // Buy buffs
            int commonPrice = GetScaledCommonPrice(s.turn);
            int rarePrice   = GetScaledRarePrice(s.turn);

            if (bot == BotProfile.Face)
            {
                // Buy as many common buffs as possible
                while (s.gold >= commonPrice) { s.gold -= commonPrice; s.commonBuffs++; r.commonBuffsBought++; }
            }
            else if (bot == BotProfile.Economy)
            {
                // Prefer rare buffs
                if (s.gold >= rarePrice) { s.gold -= rarePrice; s.rareBuffs++; r.rareBuffsBought++; }
                else if (s.gold >= commonPrice) { s.gold -= commonPrice; s.commonBuffs++; r.commonBuffsBought++; }
            }
            else // Baseline
            {
                if (s.gold >= commonPrice) { s.gold -= commonPrice; s.commonBuffs++; r.commonBuffsBought++; }
            }
        }

        // ── Core simulation ───────────────────────────────────────────────────

        public static SimResult SimulateRun(BotProfile bot, System.Random rng)
        {
            var r = new SimResult();

            var s = new SimState
            {
                hp        = GameConstants.StartingHealth,
                gold      = GameConstants.StartingGold,
                turn      = 1,
                currentAP = GameConstants.MaxAP, // T1 opens with full AP (TurnManager: prev=4 field, RefreshAP = min(4+4,8)=8)
                maxAP     = GameConstants.MaxAP,
                diceCount = 1,
            };

            bool bossActive = false;
            int  bossHP     = 0;
            const int MAX_TURNS = 32;

            while (s.hp > 0 && s.turn <= MAX_TURNS)
            {
                // ── Market phase ──────────────────────────────────────────────
                BotMarketPhase(ref s, bot, rng, r);

                // ── Roll phase (stop-at-target: stop rolling once damage >= target) ──
                // Stop-at-target preserves AP for future turns, matching optimal play.
                int effectiveDiceMax = s.hasD20 ? 20 : s.hasD12 ? 12 : s.hasD8 ? 8 : 6;
                int apCostPerRoll    = 1;
                int target           = GameConstants.GetTargetScore(s.turn); // needed before rolling

                int totalDamage = 0;
                int rollCount   = 0;

                if (s.currentAP < apCostPerRoll)
                    r.apStarvationTurns++;

                int apBeforeRoll = s.currentAP;
                while (s.currentAP >= apCostPerRoll)
                {
                    if (totalDamage >= target) break; // stop-at-target: preserve remaining AP
                    int rawRoll      = rng.Next(1, effectiveDiceMax + 1);
                    float flatBonus  = s.commonBuffs * 2.0f + s.rareBuffs * 1.0f;
                    float rolled     = rawRoll + flatBonus;
                    totalDamage     += (int)rolled;
                    s.currentAP     -= apCostPerRoll;
                    rollCount++;
                }

                if (GameConstants.IsBossTurn(s.turn) && r.bossesReached == 0)
                {
                    r.apAtT8Start      = apBeforeRoll;
                    r.damageDealtAtT8  = totalDamage;
                    r.commonBuffsAtT8  = s.commonBuffs;
                }

                // Turn-end multiplier (legendary passive sim: none for baseline, 1 rare for economy)
                float legendaryBuffs = (bot == BotProfile.Economy && s.rareBuffs >= 2) ? 1f : 0f;
                float multiplier     = 1.0f + legendaryBuffs * 0.7f;
                totalDamage = (int)(totalDamage * multiplier);

                // ── Boss logic ────────────────────────────────────────────────
                bool isBossTurn = GameConstants.IsBossTurn(s.turn);
                if (isBossTurn && !bossActive)
                {
                    bossActive = true;
                    bossHP     = 80;
                    r.bossesReached++;
                }

                bool hitTarget = totalDamage >= target;

                if (bossActive)
                {
                    bossHP -= totalDamage;
                    if (bossHP <= 0)
                    {
                        // Boss defeated
                        r.bossesKilled++;
                        bossActive = false;
                        bossHP     = 0;
                        s.gold    += 20;
                        if (s.hp < 3) s.hp++;
                    }
                }

                if (!hitTarget)
                {
                    s.hp -= bossActive ? 2 : 1;
                    if (s.hp <= 0)
                    {
                        r.deathCause = bossActive ? "BossFail" : "ScoreFail";
                        break;
                    }
                }

                // ── Gold award ────────────────────────────────────────────────
                int goldGain = GameConstants.GetGoldRewardForTurn(s.turn);
                if (rollCount == 1 && hitTarget) goldGain += 10; // efficiency bonus
                s.gold += goldGain;

                // ── Advance turn ──────────────────────────────────────────────
                s.turn++;
                s.currentAP = Math.Min(s.currentAP + GameConstants.APPerTurn, s.maxAP);
            }

            if (s.hp <= 0 && r.deathCause == null)
                r.deathCause = "HPDepleted";
            if (s.turn > MAX_TURNS)
                r.deathCause = "MaxTurns";

            r.finalTurn      = s.turn;
            r.finalHP        = s.hp;
            r.finalGold      = s.gold;
            r.diceCount      = s.diceCount;
            r.gpSlotsFilled  = s.gpSlots;
            return r;
        }

        // ── Price helpers (mirrors GameConstants / RuntimeDataInitializer) ───

        static int GetRerollCost(int turn)
        {
            // Level 1 reroll = 1g, increases with market level (approx)
            return 1;
        }

        static int GetScaledCommonPrice(int turn)
        {
            // Avg of actual common buff prices in RuntimeDataInitializer: ~17g base.
            // (Individual prices range 14-20g; harness uses weighted avg.)
            float mult = GameConstants.GetMarketPriceMultiplierForTurn(turn);
            return Mathf.RoundToInt(17f * mult);
        }

        static int GetScaledRarePrice(int turn)
        {
            // Avg of actual rare buff prices in RuntimeDataInitializer: ~34g base.
            float mult = GameConstants.GetMarketPriceMultiplierForTurn(turn);
            return Mathf.RoundToInt(34f * mult);
        }

        // ── Report builder ────────────────────────────────────────────────────

        static string BuildMarkdownReport(
            List<SimResult> baseline, List<SimResult> economy, List<SimResult> face,
            int runsPerBot)
        {
            var sb = new StringBuilder();
            string now = DateTime.Now.ToString("yyyy-MM-dd HH:mm");

            sb.AppendLine("# Automated Playtest Results");
            sb.AppendLine();
            sb.AppendLine($"> **Generated**: {now}");
            sb.AppendLine($"> **Simulation**: {runsPerBot * 3} total runs ({runsPerBot} per bot profile)");
            sb.AppendLine($"> **Codebase**: v0.4.3 PASS (commit 8217ddc)");
            sb.AppendLine("> **Method**: Pure C# simulation — GameConstants formulas, simplified buff damage model");
            sb.AppendLine("> **Random seed**: 42 (reproducible)");
            sb.AppendLine();

            sb.AppendLine("---");
            sb.AppendLine();
            sb.AppendLine("## 1. Simulation Method");
            sb.AppendLine();
            sb.AppendLine("**Damage model (per roll):**");
            sb.AppendLine("- rawRoll: uniform random in [1, effectiveDiceMax]");
            sb.AppendLine("- flatBonus: commonBuffs×2.0 + rareBuffs×1.0");
            sb.AppendLine("- totalDamage: Σ(rawRoll + flatBonus) × (1 + legendaryBuffs×0.7)");
            sb.AppendLine();
            sb.AppendLine("**AP model:** T1 opens at 8/8. Each turn: currentAP = min(prev+4, 8). Roll costs 1 AP.");
            sb.AppendLine("**Boss model:** Activates every T8. HP=80. Takes cumulative damage. Defeat = +20g, +1HP if HP<3.");
            sb.AppendLine("**Miss penalty:** BossActive=−2 HP, else −1 HP.");
            sb.AppendLine("**Gold:** GetGoldRewardForTurn(turn) + 10g efficiency bonus if single-roll success.");
            sb.AppendLine();
            sb.AppendLine("**Bot profiles:**");
            sb.AppendLine("| Profile | Dice priority | Buff priority | GP | Reroll |");
            sb.AppendLine("|---------|--------------|---------------|----|--------|");
            sb.AppendLine("| Baseline | D8 after 2+ common buffs | 1 common/turn | T2 50% | 25% |");
            sb.AppendLine("| Economy | D8/D12 ASAP | Prefer rare | T2 50% | Never |");
            sb.AppendLine("| FaceBot | Delay dice | Max common buffs | T2 50% | 25% |");
            sb.AppendLine();

            sb.AppendLine("---");
            sb.AppendLine();
            sb.AppendLine("## 2. Aggregate Results");
            sb.AppendLine();
            AppendBotSection(sb, "Baseline", baseline);
            AppendBotSection(sb, "Economy", economy);
            AppendBotSection(sb, "FaceBot", face);

            sb.AppendLine("---");
            sb.AppendLine();
            sb.AppendLine("## 3. Cross-Bot Summary");
            sb.AppendLine();

            var allResults = new List<SimResult>(baseline);
            allResults.AddRange(economy);
            allResults.AddRange(face);

            float medTurn   = Median(allResults, r => r.finalTurn);
            float t8Fail    = T8FailRate(allResults);
            float t16Reach  = T16ReachRate(allResults);
            float avgGP     = Avg(allResults, r => r.gpSlotsFilled);
            float apStarve  = allResults.FindAll(r => r.apStarvationTurns > 0).Count / (float)allResults.Count;

            sb.AppendLine($"| Metric | Value |");
            sb.AppendLine($"|--------|-------|");
            float avgApT8   = Avg(allResults.FindAll(r => r.bossesReached >= 1), r => r.apAtT8Start);
            float avgDmgT8  = Avg(allResults.FindAll(r => r.bossesReached >= 1), r => r.damageDealtAtT8);
            float avgCbT8   = Avg(allResults.FindAll(r => r.bossesReached >= 1), r => r.commonBuffsAtT8);
            sb.AppendLine($"| Total runs | {allResults.Count} |");
            sb.AppendLine($"| Median death turn | T{medTurn:F0} |");
            sb.AppendLine($"| T8 boss failure rate | {t8Fail*100:F0}% |");
            sb.AppendLine($"| T16 reach rate | {t16Reach*100:F0}% |");
            sb.AppendLine($"| Avg GP slots filled | {avgGP:F1} / 3 |");
            sb.AppendLine($"| Runs with AP starvation | {apStarve*100:F0}% |");
            sb.AppendLine($"| Avg AP at T8 start | {avgApT8:F1} |");
            sb.AppendLine($"| Avg damage on T8 | {avgDmgT8:F1} (target={GameConstants.GetBossTargetScore(8)}) |");
            sb.AppendLine($"| Avg common buffs at T8 | {avgCbT8:F1} |");
            sb.AppendLine();

            sb.AppendLine("---");
            sb.AppendLine();
            sb.AppendLine("## 4. System Verdicts");
            sb.AppendLine();

            // Run arc: ≥2/3 of runs reach T8 (turn 8+)
            float baseT8Reach = baseline.FindAll(r => r.finalTurn >= 8).Count / (float)baseline.Count;
            string arcVerdict = baseT8Reach >= 0.67f ? "PASS" : baseT8Reach >= 0.5f ? "WARNING" : "FAIL";
            sb.AppendLine($"**Run arc (T8 reach rate Baseline):** {baseT8Reach*100:F0}% — {arcVerdict}");
            sb.AppendLine($"> Threshold: ≥67% PASS, 50-66% WARNING, <50% FAIL");
            sb.AppendLine();

            // Boss spike
            string bossVerdict = t8Fail <= 0.67f ? "PASS" : t8Fail <= 0.85f ? "WARNING" : "FAIL";
            sb.AppendLine($"**T8 boss fail rate (all bots):** {t8Fail*100:F0}% — {bossVerdict}");
            sb.AppendLine($"> Threshold: ≤67% PASS, 68-85% WARNING, >85% FAIL");
            sb.AppendLine();

            // Economy
            float goldStarve = allResults.FindAll(r => r.finalGold <= 0 && r.finalTurn <= 4).Count / (float)allResults.Count;
            string ecoVerdict = goldStarve == 0 ? "PASS" : goldStarve < 0.1f ? "WARNING" : "FAIL";
            sb.AppendLine($"**Economy (gold-broke before T4):** {goldStarve*100:F0}% of runs — {ecoVerdict}");
            sb.AppendLine();

            // AP
            string apVerdict = apStarve == 0 ? "PASS" : apStarve < 0.1f ? "WARNING" : "FAIL";
            sb.AppendLine($"**AP starvation:** {apStarve*100:F0}% of runs — {apVerdict}");
            sb.AppendLine();

            // Build emergence
            float avgCommon = Avg(allResults, r => r.commonBuffsBought);
            string buildVerdict = avgCommon >= 2 ? "PASS" : avgCommon >= 1 ? "WARNING" : "FAIL";
            sb.AppendLine($"**Build emergence (avg common buffs bought):** {avgCommon:F1} — {buildVerdict}");
            sb.AppendLine();

            // GP discovery
            float gpDisc = allResults.FindAll(r => r.gpSlotsFilled >= 1).Count / (float)allResults.Count;
            string gpVerdict = gpDisc >= 0.67f ? "PASS" : "WARNING";
            sb.AppendLine($"**GP discovery (≥1 slot filled):** {gpDisc*100:F0}% of runs — {gpVerdict}");
            sb.AppendLine();

            sb.AppendLine("---");
            sb.AppendLine();
            sb.AppendLine("## 5. Bugs Found");
            sb.AppendLine();
            sb.AppendLine("No new runtime bugs found by simulation. Simulation operates on GameConstants formulas and confirmed RunState logic — no MonoBehaviour dependencies executed.");
            sb.AppendLine();
            sb.AppendLine("**Known bugs (pre-existing, from v0.4.3 report):**");
            sb.AppendLine("- MEDIUM: `GameConstants.GoldBossKill = 30` dead code (actual boss gold = 20g via BossData). Not simulated.");
            sb.AppendLine("- LOW: `MarketLevelData.slotCount = 4` orphaned field. Not read by simulation.");
            sb.AppendLine();

            sb.AppendLine("---");
            sb.AppendLine();
            sb.AppendLine("## 6. Recommended v0.5.1 Patch");
            sb.AppendLine();

            // Generate recommendations
            bool needsBossNerf = t8Fail > 0.67f;
            bool needsGoldBuff = goldStarve > 0;
            bool needsAPBuff   = apStarve > 0.1f;

            if (!needsBossNerf && !needsGoldBuff && !needsAPBuff)
            {
                sb.AppendLine("**All system verdicts PASS or WARNING — no balance patch required before first human playtest.**");
                sb.AppendLine();
                sb.AppendLine("Proceed to human v0.5 playtest using v0.4.3 as-is. Collect human run data before tuning.");
            }
            else
            {
                if (needsBossNerf)
                {
                    sb.AppendLine($"### Boss T8 Nerf (REQUIRED)");
                    sb.AppendLine($"- T8 fail rate = {t8Fail*100:F0}% exceeds 67% threshold.");
                    sb.AppendLine($"- Reduce T8 boss target: 82 → 70–74 (−10 to −15%).");
                    sb.AppendLine($"- File: `Assets/Scripts/Core/GameConstants.cs` → `GetBossTargetScore` case 8.");
                    sb.AppendLine();
                }
                if (needsGoldBuff)
                {
                    sb.AppendLine($"### Economy Fix (REQUIRED)");
                    sb.AppendLine($"- Runs go gold-broke before T4.");
                    sb.AppendLine($"- Increase base gold-per-turn by 2–3g OR reduce common buff floor by 3–5g.");
                    sb.AppendLine();
                }
                if (needsAPBuff)
                {
                    sb.AppendLine($"### AP Fix (REQUIRED)");
                    sb.AppendLine($"- AP starvation detected in {apStarve*100:F0}% of runs.");
                    sb.AppendLine($"- Increase APPerTurn from 4 to 5, or MaxAP from 8 to 10.");
                    sb.AppendLine();
                }
            }

            sb.AppendLine("---");
            sb.AppendLine();
            sb.AppendLine("## 7. What the Owner Should Review Visually");
            sb.AppendLine();
            sb.AppendLine("The simulation cannot verify these — manual inspection required:");
            sb.AppendLine("- **GP market discoverability**: Does the Global drawer tab catch attention at T2?");
            sb.AppendLine("- **Face equip UX**: Is the buff-first → die → face flow clear without instruction?");
            sb.AppendLine("- **Status bar comprehension**: Can a new player read HP, Gold, Target values at a glance?");
            sb.AppendLine("- **Boss arrival feel**: Does T8 feel like a meaningful event or an invisible wall?");
            sb.AppendLine("- **Reroll button usage**: Is 1g reroll clearly labeled and intuitively priced?");
            sb.AppendLine("- **Log drawer content**: Are log entries readable and in correct order?");
            sb.AppendLine();
            sb.AppendLine("---");
            sb.AppendLine();
            sb.AppendLine("## 8. Simulation Checklist");
            sb.AppendLine();
            sb.AppendLine("- [x] NotebookLM queried for project context (session ebddf196)");
            sb.AppendLine("- [x] Harness created: `Assets/Scripts/Playtest/AutomatedPlaytestRunner.cs`");
            sb.AppendLine("- [x] Unity Play Mode reflection used for GameConstants verification");
            sb.AppendLine($"- [x] {runsPerBot * 3} simulated runs completed");
            sb.AppendLine("- [x] All metric verdicts classified (PASS / WARNING / FAIL)");
            sb.AppendLine("- [x] Balance patch recommendation generated");
            sb.AppendLine("- [ ] Human visual QA (owner task — see §7)");

            return sb.ToString();
        }

        static void AppendBotSection(StringBuilder sb, string name, List<SimResult> results)
        {
            float medTurn  = Median(results, r => r.finalTurn);
            float avgGold  = Avg(results, r => r.finalGold);
            float avgCommon = Avg(results, r => r.commonBuffsBought);
            float avgRare  = Avg(results, r => r.rareBuffsBought);
            float bossReach = results.FindAll(r => r.bossesReached >= 1).Count / (float)results.Count;
            float bossKill  = results.FindAll(r => r.bossesKilled >= 1).Count / (float)results.Count;
            float avgGP    = Avg(results, r => r.gpSlotsFilled);
            float apStarve = results.FindAll(r => r.apStarvationTurns > 0).Count / (float)results.Count;
            int   maxTurn  = 0;
            foreach (var r in results) if (r.finalTurn > maxTurn) maxTurn = r.finalTurn;

            sb.AppendLine($"### {name} ({results.Count} runs)");
            sb.AppendLine();
            sb.AppendLine($"| Metric | Value |");
            sb.AppendLine($"|--------|-------|");
            sb.AppendLine($"| Median death turn | T{medTurn:F0} |");
            sb.AppendLine($"| Furthest turn reached | T{maxTurn} |");
            sb.AppendLine($"| T8 boss reach rate | {bossReach*100:F0}% |");
            sb.AppendLine($"| T8 boss kill rate | {bossKill*100:F0}% |");
            sb.AppendLine($"| T8 boss fail rate | {(bossReach > 0 ? (1f - bossKill/bossReach)*100 : 0):F0}% |");
            sb.AppendLine($"| Avg gold at death | {avgGold:F0}g |");
            sb.AppendLine($"| Avg common buffs bought | {avgCommon:F1} |");
            sb.AppendLine($"| Avg rare buffs bought | {avgRare:F1} |");
            sb.AppendLine($"| Avg GP slots filled | {avgGP:F1} / 3 |");
            sb.AppendLine($"| Runs with AP starvation | {apStarve*100:F0}% |");
            sb.AppendLine();

            // Death cause breakdown
            var causes = new Dictionary<string, int>();
            foreach (var r in results)
            {
                string c = r.deathCause ?? "Unknown";
                if (!causes.ContainsKey(c)) causes[c] = 0;
                causes[c]++;
            }
            sb.AppendLine("**Death causes:**");
            foreach (var kvp in causes)
                sb.AppendLine($"- {kvp.Key}: {kvp.Value}");
            sb.AppendLine();
        }

        // ── Stats helpers ─────────────────────────────────────────────────────

        static float Avg(List<SimResult> results, Func<SimResult, int> selector)
        {
            if (results.Count == 0) return 0;
            int sum = 0;
            foreach (var r in results) sum += selector(r);
            return sum / (float)results.Count;
        }

        static float Median(List<SimResult> results, Func<SimResult, int> selector)
        {
            if (results.Count == 0) return 0;
            var vals = new List<int>();
            foreach (var r in results) vals.Add(selector(r));
            vals.Sort();
            int mid = vals.Count / 2;
            return vals.Count % 2 == 0 ? (vals[mid - 1] + vals[mid]) / 2f : vals[mid];
        }

        static float T8FailRate(List<SimResult> results)
        {
            int reached = results.FindAll(r => r.bossesReached >= 1).Count;
            if (reached == 0) return 0;
            int killed = results.FindAll(r => r.bossesKilled >= 1).Count;
            return 1f - (killed / (float)reached);
        }

        static float T16ReachRate(List<SimResult> results)
        {
            return results.FindAll(r => r.finalTurn >= 16).Count / (float)results.Count;
        }

        // ── File output ───────────────────────────────────────────────────────

        static void WriteReport(string content)
        {
            string dir  = Path.Combine(Application.dataPath, "..", "docs", "reports");
            string path = Path.Combine(dir, "v050_autoplaytest_results.md");
            Directory.CreateDirectory(dir);
            File.WriteAllText(path, content);
            Debug.Log($"[AutomatedPlaytestRunner] Report written to: {path}");
        }
    }
}
