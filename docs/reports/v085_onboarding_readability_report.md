# v0.8.5 Onboarding / Readability Report

**Branch:** studio/release-polish-v1  
**Date:** 2026-05-17  
**Scope:** First-time player comprehension — help panel, contextual hints, game-loop clarity.

---

## 1. Changes Applied

### 1a. YARDIM (Help) Drawer Tab (`PlaytestUIRoot.cs`, `PlaytestHelpPanel.cs`)

**New file:** `Assets/Scripts/UI/Playtest/PlaytestHelpPanel.cs`

A static scrollable help panel, added as a 6th drawer tab labelled **YARDIM** in the bottom nav.

Content sections:
- **OYUN DÖNGÜSÜ** — 3-step game loop (Market → Roll → End Turn)
- **TEMEL KAYNAKLAR** — HP, gold, AP, and damage target explained with color coding
- **BOSS TURU** — Boss turn cadence (every 8 turns), HP penalty, ⚠ warning cue
- **BUFFLAR** — Buy → inventory → equip flow; passive vs. face-aware distinction; equip instructions
- **ZAR YÜZLERİ** — How face selection works and when face-bound buffs trigger
- **KÜRESEL PASİF** — 3 permanent slots, T2 unlock, [?] inspect hint
- **MARKET İPUÇLARI** — Reroll cost escalation, Level Up irreversibility, affordability summary
- **ZAR MARKETİ** — Extra dice value proposition
- **KONTROLLER** — All 4 control buttons and their phase conditions

All text uses the game's established color system (gold for economy, red for damage/boss, green for success, cyan for AP).

**Implementation changes to `PlaytestUIRoot.cs`:**
- `DrawerPage` enum: added `Help = 6`
- `_drawerPages` array: resized `[6]` → `[7]`
- `_helpPanel` field added
- `_navTabPages` / `_navTabImages` extended to 6 entries
- `BuildDrawerRoot`: Help page built in `bodyGo.transform` (full width, same as Log)
- `DrawerPageTitle`: added `case DrawerPage.Help: return "■ NASIL OYNANIR?";`

### 1b. Controls Panel Start Hint (`PlaytestTurnControlsPanel.cs`)

**Before:** Phase label shows `— bekleniyor —` in muted gray when no run is active.

**After:** Two-line hint:
```
— bekleniyor —
[ NEW RUN ] ile başla
```
The second line in dim gray tells a new player exactly what to press. Disappears the moment a run starts.

---

## 2. What Was NOT Changed (Out of Scope)

- No tutorial system, overlay, or step-by-step guide (too risky without Unity)
- No changes to dice panel, market panel, inventory panel, or log
- No new ScriptableObjects or data files
- Help text is static — no localization or dynamic content
- No changes to existing panel layouts or existing button flows

---

## 3. Visual Verification Required (Unity offline)

Owner should verify in Play Mode:

| Check | Expected |
|---|---|
| Bottom nav | 6 tabs visible: MARKET / ENVANTER / GLOBAL / ZAR MARKETİ / LOG / YARDIM |
| YARDIM tab | Opens drawer with title "■ NASIL OYNANIR?" and scrollable help text |
| Help content | All 8 sections visible; color coding matches game palette; scrolls smoothly |
| No run state | Controls panel shows `— bekleniyor —` + `[ NEW RUN ] ile başla` |
| Run active | Second hint line disappears; normal phase label resumes |
| Other tabs | No regression — Market / Inventory / GP / DiceShop / Log all unchanged |

---

## 4. Files Changed

```
Assets/Scripts/UI/Playtest/PlaytestHelpPanel.cs        ← NEW: scrollable help panel
Assets/Scripts/UI/Playtest/PlaytestUIRoot.cs           ← Help tab, enum+array resize, Build wiring
Assets/Scripts/UI/Playtest/PlaytestTurnControlsPanel.cs ← "NEW RUN" start hint
```
