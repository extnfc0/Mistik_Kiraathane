# Mistik Kiraathane

A dice-builder roguelike prototype set in a Turkish neighborhood coffeehouse (kahvehane), built in Unity. You buy buffs shaped like everyday objects, attach them to the faces of your dice, and try to beat a rising target score. Every 8th turn a boss shows up.

**What to open first:** [`docs/reports/v050_autoplaytest_results.md`](docs/reports/v050_autoplaytest_results.md). It is a balance study of the game: 30 simulated runs with three bot strategies, and what they say about where the game is too hard.

![Playtest UI: market phase on turn 1](Assets/debug_screenshot.png)

*Prototype playtest UI (text is in Turkish). This is a balance-testing build, not a polished game.*

## The game loop

- Each turn has a market phase (buy dice and buffs, reroll offers, level up the market) and a roll phase.
- Rolling costs action points (AP). You start with 4 AP, gain 4 each turn and can bank up to 8.
- You must reach the turn's target score (8, 12, 17, 23, 31, 41, 53 on turns 1–7) or lose health. You start with 3 HP, and the run ends at 0 HP.
- Turn 8 and every 8th turn after it is a boss turn with a higher target and a bigger health penalty.

The design notes are in [`design/gdd/game-concept.md`](design/gdd/game-concept.md) and [`Assets/Docs/design_notes.md`](Assets/Docs/design_notes.md). Version history is in [`CHANGELOG.md`](CHANGELOG.md).

## The balance study

The repo contains its own simulation harness ([`AutomatedPlaytestRunner.cs`](Assets/Scripts/Playtest/AutomatedPlaytestRunner.cs)). The question it asks: **can a player who follows a sensible strategy reach and beat the first boss?** The report runs 10 bots per strategy with a fixed random seed (42) on the v0.4.3 numbers.

| Bot strategy | Reached turn 8 | Beat the turn-8 boss |
|---|---|---|
| Baseline (dice after 2 buffs) | 9 of 10 | 0 of 10 |
| Economy (dice first) | 2 of 10 | 0 of 10 |
| FaceBot (buffs only) | 9 of 10 | 1 of 10 |

What the report concludes:

- Buying more buffs beats buying bigger dice early on. FaceBot, which only buys buffs, did best.
- The report puts the turn-8 boss fail rate at 95% (target score 82), and no run reached turn 16. The report recommends lowering the turn-8 target, but only after human playtests. That change has **not** been applied in the code.
- AP, gold and market discovery looked healthy in the simulation.

**A check on the report's own model.** The report estimates boss success chances by hand. Computing them exactly from the same damage model (each roll is a die plus +2 per common buff, 8 rolls, target 82) gives different numbers: 0% with 2 buffs (the maximum is 80), 13% with 3 buffs and 98.6% with 4 buffs. This matches the simulated 10–11% kill rate better than the hand estimates do, and it shows the boss works like a threshold on buff count rather than a gradual difficulty curve. The correction is also noted at the end of the report. This model ignores rare buffs and global passives, so it is a simplification.

## Run it

- Unity 6000.4.5f1 (see `ProjectSettings/ProjectVersion.txt`). Open the project folder in Unity Hub and open `Assets/Scenes/SampleScene.unity`.
- To re-run the simulation: add the `AutomatedPlaytestRunner` component to a GameObject and use its context menu item "Run v0.5 Automated Playtest". It overwrites `docs/reports/v050_autoplaytest_results.md`.

I could not open Unity in the environment where this README was written, so the editor steps above are taken from the project settings and code, not from a test run.

## Code layout

`Assets/Scripts/` holds about 10,500 lines of C# in 99 files, grouped by system: `Core` (turn loop, constants), `Dice`, `Buffs` (one class per buff), `Combat`, `Market`, `Boss`, `Save`, `UI`, `Playtest`.

## Status

Version 0.4.3. The core loop, market, buffs, global passives and a recurring boss are playable in the prototype UI. There is no final art, no audio and no win condition yet (runs end only by death). No human playtest data exists yet.
