# Autonomous Handoff — Studio Infrastructure Setup

> **Created**: 2026-05-16
> **Branch**: `studio/release-polish-v1`
> **Session type**: Infrastructure (docs-only commit, no code changes)
> **Replaces**: previous handoff from v0.4.3 verification session

---

## 1. Current State

| Field | Value |
|-------|-------|
| **Branch** | `studio/release-polish-v1` |
| **Base commit** | `de778a3` — "add v0.5 automated playtest results" |
| **Infrastructure commit** | See §8 (written at session end) |
| **Unity state** | Can be open or closed. Play Mode NOT required to resume docs work. Play Mode required for script-execute. |
| **Last verified game version** | v0.4.3 PASS (tag `8217ddc`) |

---

## 2. What Was Completed This Session

1. **30-run automated playtest simulation** via Unity MCP `script-execute`
   - 3 bot profiles: Baseline, Economy, FaceBot
   - Results: median death T8, T8 boss fail rate 95% (FAIL), Economy/AP/GP all PASS
   - Files: `Assets/Scripts/Playtest/AutomatedPlaytestRunner.cs`, `docs/reports/v050_autoplaytest_results.md`

2. **Studio infrastructure docs** (this session):
   - `docs/reports/STUDIO_PROGRESS.md` — rolling milestone log
   - `docs/reports/AUTONOMOUS_HANDOFF.md` — this file
   - `docs/reports/RELEASE_CHECKLIST.md` — full release gate checklist
   - `docs/tooling/autonomous_workflow.md` — operating model

3. **Branch created**: `studio/release-polish-v1` (branched from `main` at `de778a3`)

---

## 3. What Is Incomplete

| Item | Status | Notes |
|------|--------|-------|
| Human playtest session (3 runs) | ⏳ Pending | Owner runs Unity Play Mode manually — see `v050_playtest_plan.md` |
| v0.5.1 boss patch (T8 target 82→65) | ⏳ Hold | **Do not apply before 1 human run confirms the feel** |
| Uploading new docs to NotebookLM | ⏳ Optional | `v050_autoplaytest_results.md` and this infrastructure set not yet in NotebookLM |
| `docs/current-state.md` update | ⏳ Next session | HEAD commit and v0.5 verdict need updating |
| Win condition (`EndRun(true)`) | ⏳ Future | Intentionally deferred — no design gate yet |

---

## 4. Files Changed This Session

**Committed (before handoff):**
```
Assets/Scripts/Playtest/AutomatedPlaytestRunner.cs   ← new
docs/reports/v050_autoplaytest_results.md            ← new
docs/reports/STUDIO_PROGRESS.md                     ← new (this session)
docs/reports/AUTONOMOUS_HANDOFF.md                  ← updated
docs/reports/RELEASE_CHECKLIST.md                   ← new
docs/tooling/autonomous_workflow.md                 ← new
```

**Uncommitted / do not stage:**
```
Packages/packages-lock.json                ← Unity auto-modified
ProjectSettings/ShaderGraphSettings.asset  ← Unity auto-modified
Assets/ss_inventory.png                    ← temp diagnostic, safe to delete
Assets/ss_inventory_fresh.png              ← temp diagnostic, safe to delete
Assets/Docs/*.meta                         ← Unity auto-generated meta files
CCGS/                                      ← DO NOT COMMIT, DO NOT DELETE
production/                                ← DO NOT COMMIT, DO NOT DELETE
```

---

## 5. Known Risks

| Risk | Severity | Action |
|------|----------|--------|
| T8 boss fail rate 95% | MEDIUM | Patch T8 target 82→65 after human playtest. Do not tune before. |
| `GoldBossKill = 30` dead code | MEDIUM | Misleads future balance work. Fix is trivial (rename or delete constant). Schedule for v0.5.1. |
| No win condition | LOW | Intentional. Runs end HP→0. Do not implement until v0.6 design gate. |
| NotebookLM sources stale | LOW | v0.5 autoplaytest results not uploaded yet. Upload before next long session. |

---

## 6. What NOT to Touch

- `CCGS/` — do NOT commit, do NOT delete, do NOT read
- `production/` — do NOT commit, do NOT delete
- `Packages/packages-lock.json` — Unity auto-modified, never stage
- `ProjectSettings/ShaderGraphSettings.asset` — Unity auto-modified, never stage
- `Library/`, `Temp/` — gitignored, never touch
- Core gameplay systems (`DamageResolver`, `TurnManager` phase flow, `RunState` schema, boss architecture) — no changes until v0.5.1 design is confirmed
- `main` branch — no direct commits during release-polish work; all work goes to `studio/release-polish-v1`

---

## 7. Unity Open/Closed to Resume

**For docs-only tasks**: Unity can be closed. No Play Mode needed.

**For code changes or script-execute**: Unity must be open with the Playtest scene loaded. Enter Play Mode before running script-execute. Verify with `editor-application-get-state` first.

---

## 8. Exact Next Prompt — Continue Release-Polish Work

Copy-paste this to start the next autonomous session:

```
STUDIO RESUME — studio/release-polish-v1

Context:
- Branch: studio/release-polish-v1
- Base: main commit de778a3 ("add v0.5 automated playtest results")
- Last verified: v0.4.3 PASS (tag 8217ddc)
- v0.5 automated playtest: CONDITIONAL PASS — boss spike FAIL (95%), Economy/AP/GP all PASS
- Infrastructure docs committed this session (STUDIO_PROGRESS, HANDOFF, RELEASE_CHECKLIST, autonomous_workflow)

Start procedure:
1. Read docs/current-state.md
2. Read docs/reports/AUTONOMOUS_HANDOFF.md
3. Ask NotebookLM: "What is the current Mistik Kiraathane milestone state and what release-polish work is next?"
4. Read only the source files that are directly relevant to the current task

Task — v0.5.1 Boss Spike Patch:
- ONLY if the owner has confirmed that a human playtest was run and the T8 boss felt like a wall (see v050_playtest_results.md)
- Reduce T8 boss target: Assets/Scripts/Core/GameConstants.cs → GetBossTargetScore — add case for turn 8 returning 65
- Verify with script-execute: confirm GetTargetScore(8) now returns 65
- Commit: "v0.5.1 reduce T8 boss target 82→65"
- Do NOT touch: TurnManager, DamageResolver, RunState, BossManager, MarketManager, any UI

Task — docs/current-state.md update:
- Update HEAD commit, branch, latest verified version
- Keep under 1500 words
- Commit: "update current-state for studio/release-polish-v1"

Hard guardrails:
- Do NOT modify CCGS/, production/
- Do NOT stage ProjectSettings/, packages-lock.json
- Do NOT push to main — only push to studio/release-polish-v1
- Stop and write handoff if context ≥80% or if a Unity compile error is not resolved within 2 attempts
```

---

## 9. Current Milestone / Next Milestone

| | Milestone |
|--|---------|
| **Current** | Infrastructure setup (this session) |
| **Next** | v0.5.1 — T8 boss nerf + `current-state.md` update (requires 1 human playtest run first) |
| **After that** | v0.6 design discussion — scoped after v0.5 human data reviewed |
