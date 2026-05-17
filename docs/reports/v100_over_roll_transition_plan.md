# OVER ROLL — v1.0 Transition Plan

**Date:** 2026-05-17
**Branch:** studio/release-polish-v1
**Previous product name:** Mistik Kiraathane
**New product name:** OVER ROLL
**Prepared by:** Studio agents (game-designer · ux-designer · art-director · unity-ui-specialist · game-feel-animation · qa-tester · documentation-lead)

---

## 1. New Product Identity: OVER ROLL

**OVER ROLL** is a turn-based dice roguelike. The player builds a dice loadout across turns, equipping buffs to dice faces, rolling to deal damage toward target scores, and surviving to the boss.

### Name rationale
- "Roll" is the core verb of every turn — it is what the game is about
- "Over" implies exceeding limits, overshooting targets, and escalating pressure
- The two-word all-caps form is visually bold and immediately communicates the genre

### Taglines (approved candidates)
1. **"Roll for your life."** — tension-first, stakes clear
2. **"Every face matters."** — references the buff/face depth system
3. **"Push your luck. Build your dice."** — communicates both risk and progression

### HUD title treatment
- Display: **OVER ROLL** (all-caps, wide letter-spacing, bold geometric sans)
- Placement: Left rail HUD title node, left-aligned (not centered — reads as product logo)
- No subtitle required; the mechanic is self-evident

---

## 2. English UI Migration Scope

The migration changes **only `.text =` string assignments in C# files**. No class names, namespaces, GameObject names, serialized fields, or gameplay logic are touched in this pass.

### Confirmed migration targets (17 files)

| File | Category |
|------|----------|
| `Assets/Scripts/UI/Playtest/PlaytestLeftRailPanel.cs` | Title, nav, phase badge, HUD labels, action buttons |
| `Assets/Scripts/UI/Playtest/PlaytestMarketPanel.cs` | Market header, empty-state text |
| `Assets/Scripts/UI/Playtest/PlaytestHelpPanel.cs` | All help section text |
| `Assets/Scripts/UI/Playtest/PlaytestDicePanel.cs` | Dice screen header, button labels, face states |
| `Assets/Scripts/UI/Playtest/PlaytestDetailPanel.cs` | Stat-row labels (TYPE, TRIGGER, LINK…) |
| `Assets/Scripts/UI/Playtest/PlaytestInventoryPanel.cs` | Inventory screen header |
| `Assets/Scripts/UI/Playtest/PlaytestDiceShopPanel.cs` | Dice shop screen header |
| `Assets/Scripts/UI/Playtest/PlaytestGlobalPassivePanel.cs` | Global passive screen header |
| `Assets/Scripts/UI/MarketSlotUI.cs` | Rarity labels, buy button, sold label |
| `Assets/Scripts/UI/BuffInventoryUI.cs` | "ENVANTER" title, instruction text |
| `Assets/Scripts/UI/DicePanelUI.cs` | "ZARLAR" panel title |
| `Assets/Scripts/UI/EndRunPanelUI.cs` | Victory/defeat titles, stat labels |
| `Assets/Scripts/UI/FalcininKuresiPanelUI.cs` | Modal title and body (functional UI text) |
| `Assets/Scripts/UI/DebugPanelUI.cs` | Debug button labels |
| `Assets/Scripts/Core/GameManager.cs` | New-run log message |
| `Assets/Scripts/Core/TurnManager.cs` | Turn log messages |
| `Assets/Scripts/Market/MarketManager.cs` | Purchase error and log messages |
| `Assets/Scripts/Market/DiceShopManager.cs` | Shop error messages |

---

## 3. Turkish Text Remaining in UI (Acceptable)

The following Turkish strings are **not changed in this pass** and remain acceptable:

| Location | String | Reason |
|----------|--------|--------|
| All `BuffData.displayName` assets | e.g., "Nazar Boncuğu", "Hacivat'ın Gölgesi" | ScriptableObject serialized data — requires asset migration, not string replace |
| All `DiceData.displayName` assets | e.g., "Kahve Zarı", "Çay Zarı" | Same: ScriptableObject assets |
| `BossData.displayName` | e.g., "Zabıta Baskını" | ScriptableObject data |
| `BuffEffect_HacivatinGolgesi.cs` | Internal strings referencing Turkish buff lore | Tied to buff identity; migrate with buff rename pass |
| `BossModifier_ZabitaBaskini.cs` | Boss log messages | Tied to boss identity; migrate with boss rename pass |
| Legacy reports `v043_`–`v096_` | "Mistik Kiraathane" in body text | Historical record — do not touch |

**ScriptableObject displayName migration** is Phase 2 scope (requires an EditorScript asset patcher).

---

## 4. Internal Class/File Names — DO NOT RENAME YET

The following identifiers are **frozen** until a safe rename plan is approved:

| Identifier | Type | Risk if renamed |
|------------|------|----------------|
| `namespace MistikKiraathane` | C# namespace | All serialized MonoBehaviour references would break |
| All class names (`GameManager`, `PlaytestUIRoot`, etc.) | C# classes | Serialized scene component bindings |
| `new GameObject("...")` names used in `Find()` | Unity scene-graph identifiers | `transform.Find()` calls would return null |
| `.asset` file names on disk | ScriptableObject assets | Inspector references by GUID — renaming file is safe, but renaming the type is not |
| `MistikKiraathane.Core`, `.UI`, `.Buffs`, `.Dice` sub-namespaces | C# namespaces | Same as root namespace |

**Safe renaming of the namespace** requires: (a) global find-and-replace across all `.cs` files, (b) clearing Library/ cache, (c) full recompile, (d) verifying all serialized component fields in the scene. This is Phase 3 scope.

---

## 5. Player-Facing Text — Change Now (Phase 1)

The complete English terminology table, synthesized from game-designer, UX-designer, and game-feel agents:

### Navigation & Screens

| Turkish | English | Notes |
|---------|---------|-------|
| OYUN | PLAY | Nav label |
| MARKET | MARKET | Unchanged |
| ENVANTER | INVENTORY | Screen label |
| GLOBAL PASİF | PASSIVES | Abbreviated for nav rail width |
| ZAR MARKETİ | DICE SHOP | |
| YARDIM | HELP | |

### Phase Badge & Turn HUD

| Turkish | English |
|---------|---------|
| BEKLEMEDE | STANDBY |
| ATIŞ FAZI | ROLL PHASE |
| MARKET FAZI | MARKET PHASE |
| PATRON TURU | BOSS TURN |
| TUR | TURN |
| Hdf (target abbrev) | TGT |

### Resource Labels (HUD rows)

| Turkish | English |
|---------|---------|
| CAN | HP |
| AKSİYON | AP |
| ALTIN | GOLD |
| HASAR | DMG |

### Action Buttons

| Turkish | English |
|---------|---------|
| ▶ ATIŞ FAZINA GEÇ | ▶ START ROLL |
| ✓ TUR BİTİR | ✓ END TURN |
| ⊘ GEÇ | ⊘ SKIP |
| ↺ YENİ RUN | ↺ NEW RUN |
| ★ PATRON BAŞLAT | ★ FIGHT BOSS |

### Screen Headers

| Turkish | English |
|---------|---------|
| ◆ MARKET | ◆ MARKET |
| ⬡ YÜKLENMIŞ ZARLAR | ⬡ LOADED DICE |
| ZARLAR (DicePanelUI) | DICE |
| ENVANTER (BuffInventoryUI) | INVENTORY |

### Rarity Labels

| Turkish | English |
|---------|---------|
| Yaygın | Common |
| Nadir | Rare |
| Efsanevi | Legendary |

### Market UI

| Turkish | English |
|---------|---------|
| SATILDI | SOLD |
| Boş Slot | Empty Slot |
| Satın Al | BUY |
| Market boş veya henüz yenilenmedi. | Market empty or not yet refreshed. |
| Satılık ürün yok | No items for sale |

### Detail Panel Stat Labels

| Turkish | English |
|---------|---------|
| TÜR | TYPE |
| TETİK | TRIGGER |
| BAĞLANTI | LINK |
| KAPASİTE | CAPACITY |
| FİYAT | PRICE |
| RİSK | RISK |
| GEÇERLİ ZAR | VALID DICE |
| YERLEŞTİRME | PLACEMENT |
| AP MALİYET | AP COST |
| KİLİTLİ | LOCKED |
| BOŞ (face) | EMPTY |

### Roll Feedback & Outcome

| Turkish | English |
|---------|---------|
| — henüz atış yapılmadı — | — no rolls yet — |
| hasar (in roll result) | dmg |
| BAŞARILI | HIT |
| KAÇIRDI | MISS |
| [KRİTİK] | [CRIT] |
| [MÜHÜRLÜ] | [SEALED] |

### End-Run Panel

| Turkish | English |
|---------|---------|
| TEBRİKLER! | VICTORY! |
| RUN SONA ERDİ | RUN OVER |
| Yeni Run Başlat | Start New Run |
| Zar Sayısı: | Dice Count: |
| Takılı Buff: | Equipped Buffs: |

### Log Messages (GameManager, TurnManager, MarketManager)

| Turkish | English |
|---------|---------|
| MİSTİK KIRAATHANE — Yeni Run | OVER ROLL — New Run |
| TUR {n} BAŞLADI — Hedef Skor: {x} | TURN {n} START — Target: {x} |
| Altın: {x} → | Gold: {x} → |
| Can: {x} | HP: {x} |
| Atış fazına geçildi. | Roll phase started. |
| ✅ Başarılı! {x}/{y} — Hedef skor karşılandı. | ✅ Hit! {x}/{y} — Target met. |
| ❌ Başarısız! {x}/{y} — ... | ❌ Missed! {x}/{y} — Target not met. |
| Tur pas geçildi. | Turn skipped. |
| +{x} Altın (tur ödülü) | +{x} Gold (turn reward) |
| +{x} Altın (verimlilik bonusu...) | +{x} Gold (efficiency bonus — one-shot clear!) |
| 🎊 Tebrikler! Run başarıyla tamamlandı! | 🎊 Run complete! |
| Geçersiz market slotu. | Invalid market slot. |
| Bu slot zaten satıldı. | Slot already sold. |
| Yetersiz altın. {x} için {y} Altın gerekli... | Not enough gold. Need {y} Gold for {x}, have {z}. |
| Market yeniden atıldı. | Market refreshed. |
| 🛡️ Can kaybı engellendi! | 🛡️ HP loss blocked! |
| 🎊 Run tamamlandı! | 🎉 Run complete! |
| ⚔️ {boss} başladı! HP: {x} | ⚔️ {boss} appears! HP: {x} |
| 🎉 {boss} yenildi! +{x} Altın. | 🎉 {boss} defeated! +{x} Gold. |

### Help Panel Sections

| Turkish | English |
|---------|---------|
| OYUN DÖNGÜSÜ | GAME LOOP |
| KAYNAKLAR | RESOURCES |
| PATRON TURU (T8, T16...) | BOSS TURN (T8, T16…) |
| BUFFLAR | BUFFS |
| KÜRESEL PASİF | PASSIVES |
| MARKET İPUÇLARI | MARKET TIPS |
| ZAR MARKETİ | DICE SHOP |
| KONTROLLER | CONTROLS |

---

## 6. Visual Principles — Extracted from Reference Screenshots

Art director synthesis from v0.9.9 verified UI:

1. **Momentum over Stillness** — existing dark palette reads as charged space; preserve it, bias interactive elements toward forward motion (▶ glyphs, sweep gradients)
2. **Controlled Excess** — rarity color ladder (gray → green → blue → purple) is a pressure metaphor; higher rarity = more visual heat; Legendary gets one step beyond (subtle outer glow)
3. **Contrast as Intent** — near-black backgrounds (0.04–0.12) are an asset; all accents must punch against this field; no mid-tone backgrounds that flatten depth
4. **Restrained Legibility** — bold and reduced-opacity are the only two typographic weights; a third weight would muddy the system
5. **Roll State Clarity** — orange (DMG) and teal (AP) must remain perceptually distinct under all brightness conditions; these are functional colors, not decorative

### Icon fitness for English
The existing icon set (❤ HP, ⬡ AP, ◆ Gold, ★ Boss, ▶ Roll) is valid for English. The ⬡ hex requires the "AP" label always present beside it — English players won't infer AP from a hexagon without context.

### Layout risk
English strings are 20–40% longer in prose but comparable in HUD abbreviations (HP/AP/GOLD/DMG). Primary risk: multi-line buff description text inside CardFrame bodies. Recommend a character budget audit on card body text in Phase 1 verification.

---

## 7. Current UI Gaps vs. Target State

| Gap | Priority | Phase |
|-----|----------|-------|
| All nav labels in Turkish | HIGH | Phase 1 |
| Title "MİSTİK KIRAATHANE" in HUD | HIGH | Phase 1 |
| Phase badge text in Turkish | HIGH | Phase 1 |
| All HUD resource labels in Turkish | HIGH | Phase 1 |
| Action buttons in Turkish | HIGH | Phase 1 |
| Help panel 100% Turkish | HIGH | Phase 1 |
| Screen headers in Turkish | HIGH | Phase 1 |
| Roll feedback strings in Turkish | HIGH | Phase 1 |
| Rarity labels in Turkish (MarketSlotUI) | HIGH | Phase 1 |
| End-run panel in Turkish | HIGH | Phase 1 |
| Log messages in Turkish | MEDIUM | Phase 1 |
| ScriptableObject displayName fields (buff/dice/boss names) | MEDIUM | Phase 2 |
| Namespace MistikKiraathane | LOW | Phase 3 |
| Class file names | LOW | Phase 3 |
| Boss modifier class (ZabitaBaskini) | LOW | Phase 3 |
| Buff effect class (HacivatinGolgesi) | LOW | Phase 3 |

---

## 8. Agent Work Distribution

| Agent | Contribution |
|-------|-------------|
| game-designer | English terminology table, taglines, OVER ROLL product identity |
| ux-designer | Nav labels, screen headers, phase badge, HUD abbreviations, detail panel labels |
| art-director | Visual principles, HUD title treatment, icon fitness audit, layout risk analysis |
| unity-ui-specialist | 8 safety rules for string migration; Find() audit requirement |
| game-feel-animation | Roll feedback strings, log message tone, [CRIT]/[SEALED] tags |
| qa-tester | Acceptance criteria, regression checklist, known-acceptable Turkish list |
| documentation-lead | Doc update scope, naming convention, historical record policy |

---

## 9. Safe Implementation Phases

### Phase 1 — String Migration (THIS PASS) ✅ Low risk
**Scope:** Change only `.text = "..."` display string assignments in C# files.
**Safety rules** (from unity-ui-specialist):
1. Target only `.text =` assignments — never `new GameObject("...")` or `Find("...")` arguments
2. The namespace `MistikKiraathane` is untouchable
3. ScriptableObject `displayName` fields: mark `// OVERROLL-SKIP`, do not change
4. Log/debug messages: update for consistency but not blocking
5. One file per commit; run Find() audit after each file
6. No automated bulk replace — use per-file precise edits

**Files to touch:** 17 files listed in Section 2

### Phase 2 — ScriptableObject Data Migration (Future)
**Scope:** Translate buff/dice/boss `displayName` and `description` fields in `.asset` files.
**Method:** EditorScript asset patcher with rollback capability.
**Dependency:** Requires a translation table (English buff names TBD with game designer).
**Risk:** Medium — requires Testing each buff to ensure display names update correctly.

### Phase 3 — Namespace / Class Rename (Future, Optional)
**Scope:** Rename `MistikKiraathane` namespace to `OverRoll` (or leave as-is — internal only).
**Method:** IDE-assisted rename, full Library/ cache rebuild.
**Dependency:** All serialized scene references must be verified post-rename.
**Risk:** High — touches all 30+ C# files, all scene serialization.
**Decision:** Defer unless there is a product requirement for it. The namespace is internal only.

---

## 10. Acceptance Criteria

### Phase 1 — English Migration Done When:

**Zero Turkish visible in player-facing UI:**
- [ ] Left rail nav bar (6 buttons) shows English labels
- [ ] Title shows "OVER ROLL" not "MİSTİK KIRAATHANE"
- [ ] Phase badge shows English in all 4 states (STANDBY / MARKET PHASE / ROLL PHASE / BOSS TURN)
- [ ] HUD resource rows show HP / AP / GOLD / DMG
- [ ] All 5 action buttons show English text
- [ ] Damage label shows "DMG" not "HASAR"
- [ ] Outcome line shows "HIT" / "MISS" not "BAŞARILI" / "KAÇIRDI"
- [ ] Screen headers on all 6 screens are English
- [ ] Market summary card is English
- [ ] Market slots show "Common" / "Rare" / "Legendary" rarity badges
- [ ] Market buy button shows "BUY" not "Satın Al"
- [ ] Market sold slot shows "SOLD" not "SATILDI"
- [ ] Roll feedback "no rolls yet" is English
- [ ] End-run panel shows "VICTORY!" or "RUN OVER" not Turkish
- [ ] Help panel all 8 sections are English
- [ ] Detail panel stat labels are English (TYPE, TRIGGER, LINK, CAPACITY, PRICE…)
- [ ] Inventory hint text is English
- [ ] Debug panel buttons are English

**Gameplay regression — zero regressions:**
- [ ] Phase transitions work (Market → Roll → End Turn cycle)
- [ ] Roll and damage calculation unchanged
- [ ] Market buy/reroll/level-up functions work
- [ ] Dice shop purchase works
- [ ] Global passive equip works
- [ ] Boss fight triggers at T8
- [ ] New Run resets all state

**Layout regression:**
- [ ] No text overflow in nav rail buttons (width-constrained)
- [ ] No card header overflow (check "DICE SHOP" and "INVENTORY" in headers)
- [ ] HUD resource rows render correctly with HP/AP/GOLD labels

**Known acceptable Turkish (do NOT fail these):**
- Buff display names: "Nazar Boncuğu", "Hacivat'ın Gölgesi", etc. — from ScriptableObjects
- Dice display names: "Kahve Zarı", "Çay Zarı", etc. — from ScriptableObjects
- Boss name: "Zabıta Baskını" — from ScriptableObject
- Legacy report files — historical record, expected to be Turkish

---

## 11. Documentation Updates (This Pass)

**Update now:**
- `docs/reports/STUDIO_PROGRESS.md` — H1 header and project name references → OVER ROLL
- `Assets/Docs/milestone_map.md` — H1 header and path label
- This plan document (`v100_over_roll_transition_plan.md`)

**Leave as historical record (do not touch):**
- All versioned verification reports: `v043_` through `v096_`
- Playtest results: `v050_`, `v082_`, `v083_`, `v084_`, `v085_`

**Naming convention going forward:**

| Context | Form | Example |
|---------|------|---------|
| Document H1 / display title | OVER ROLL | `# OVER ROLL — v1.0 Transition Plan` |
| Mid-sentence prose | Over Roll | "the Over Roll buff system" |
| File names / slugs | `over_roll` | `over_roll_v101_release.md` |
| Code identifiers | OverRoll | `OverRollManager` (only if codebase adopts) |
| Historical docs | Mistik Kiraathane | leave unchanged |

**Memory system:** 15+ memory files reference "Mistik Kiraathane" — flag for a dedicated memory-audit pass after Phase 1 implementation is verified.

---

## 12. NotebookLM Status

NotebookLM authentication was unavailable during this session (Google auth failed to complete). The plan was drafted from direct codebase analysis and 7 specialist studio agents. NotebookLM should be consulted in the next session to cross-reference the uploaded design docs with the transition decisions made here.

---

*Plan completed: 2026-05-17 | Branch: studio/release-polish-v1 | Tag target: v1.0*
