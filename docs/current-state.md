# Mistik Kiraathane — Current State

> **Updated**: 2026-05-16
> **Keep under 1500 words. Re-upload to NotebookLM after each milestone.**

---

## Repo State

| Field | Value |
|-------|-------|
| Branch | `main` |
| HEAD commit | `b3df4eb` — "add v0.4.3 verification report" |
| Latest game tag | `v0.4.3` at `8217ddc` — "v0.4.3 tune run pacing and boss cycle" |
| Latest verified version | **v0.4.3 PASS** (verified 2026-05-16) |
| Unity version | 6000.4.5f1 |
| Active scene | Playtest scene (PlaytestUI) |

### Persistent Dirty Files (do not commit)
- `Packages/packages-lock.json` — Unity auto-modified
- `ProjectSettings/ShaderGraphSettings.asset` — Unity auto-modified
- `Assets/ss_inventory.png`, `Assets/ss_inventory_fresh.png` — diagnostic temp files

### Off-Limits Directories
- `CCGS/` — do not commit, do not delete
- `production/` — do not commit, do not delete

---

## Implemented Systems

### Core Loop
- **Turn progression**: T1–T7 non-boss turns with target curve 8 / 12 / 17 / 23 / 31 / 41 / 53. Formula produces smooth ~30–35% inter-turn growth.
- **Boss cycle**: Boss spawns every 8 turns (T8, T16, …). Boss fail = −2 HP. Boss kill = +20g, +1 HP if HP < 3. Boss target at T8 = 82.
- **AP system**: Base 4 AP per turn, caps at 8. Carryover accumulates: `min(prev + 4, 8)`. Dice consume AP on roll.
- **HP system**: Starts at 3. Runs end only when HP reaches 0 (no win condition yet — intentional).

### Economy
- **Gold**: Earned per turn, boss kill reward (+20g via `BossData.goldReward`). `GameConstants.GoldBossKill = 30` is dead code (known bug, no runtime impact).
- **Market**: Buff offers refresh each Market Phase. [REROLL] costs 1g. [LEVEL UP] costs 15g. Reroll anti-stack: either Rehin Zarı OR Coupon gives max −1 cost reduction, not additive.
- **Dice Shop**: 4 dice purchasable — Kahve Zarı D6/15g, Nargile Zarı D8/30g, Rakı Zarı D12/50g, Efendi Zarı D20/90g. Max 5 dice per run.

### Buff & Face Systems
- **Buffs**: Common and Rare rarities. Passive and Face-typed buffs. Each buff has price, Cap, and tag constraints for equip validation.
- **Face system**: Buffs can be equipped to specific die faces (Any Face, Odd, Even, High, Low). Equip flow is buff-first: select buff → select die → select face.
- **Inventory**: Unequipped purchased buffs sit in inventory. Action buttons: [ZAR'A TAK], [YUZE TAK], [YUZDEN KALDIR].

### Global Passive System
- 3 GP slots per run.
- GP market offers 2 offers per refresh.
- GP market **gated until Turn 2** (T1 shows 0 offers — by design, v0.4.2 balance).
- 8 Global Passives implemented with hooks in TurnManager, DiceManager, MarketManager.

### PlaytestUI
- Entry point: `PlaytestUIRoot.cs` (5-line shim, delegates to panel classes).
- 10 panel files under `Assets/Scripts/UI/Playtest/`.
- 5 drawer pages: Market, Inventory, GlobalPassive, DiceShop, Log.
- 2 Detail panels: one in main right column, one inside drawer body.
- Status bar shows: Tur, Faz, Altın, AP, Can, Hedef, Hasar, MktLvl.
- [?] inspect buttons on buff/dice rows trigger detail card.

---

## Current Risks

| Severity | Risk | Status |
|----------|------|--------|
| MEDIUM | `GameConstants.GoldBossKill = 30` dead code — actual reward is `BossData.goldReward = 20`. Misleads future balance work. | Known, no runtime impact. Fix in next balance pass. |
| MEDIUM | T7→T8 target spike: 53→82 (+55%). Larger than typical inter-turn growth. May feel harsh on first boss encounter. | Needs playtest data. Do not tune before first session. |
| LOW | No win path: `EndRun(true)` exists but is never called. Runs end only by HP→0. | Intentional for current scope. |
| LOW | TMP font fallback warning in console. Cosmetic. | Defer. |

**No BLOCKER or HIGH bugs open.**

---

## Next Recommended Milestone: v0.5

**Goal**: First real playtest session + data collection.

### Acceptance criteria
1. Run a minimum of 3 full playtests (HP→0 end condition).
2. Record: turns survived, gold at death, boss encounter outcome (kill/fail), GP slots filled at end.
3. Evaluate T7→T8 boss spike feel — does first-boss fail rate exceed 60%? If yes, tune target down 10–15%.
4. Confirm economy health: is gold surplus or scarce at T4, T8?
5. No new code changes required to run v0.5 playtests — use v0.4.3 as-is.

### Optional v0.5 code work (only if playtest reveals a blocker)
- Fix `GoldBossKill` dead constant (rename or delete — low risk, 5-minute change).
- Add a basic win condition hook if the team wants a defined end state before playtests.

---

## Tooling

- **NotebookLM**: project long-term memory. Upload design docs + verification reports. See `docs/tooling/notebooklm-memory-workflow.md`.
- **Claude Code**: active session work. Read `docs/current-state.md` at session start, query NotebookLM for history, read source files only as needed.
- **PlaytestUI**: primary in-editor debug interface. No separate test harness required.
- **MCP / script-execute**: runtime reflection for verification. Avoids large source reads.
