# Face System Design — Mistik Kiraathane

## v0.3 Design Milestone
Date: 2026-05-14
Status: Design document only. No gameplay code implemented.

---

## 1) Purpose

v0.3 is a design milestone for the face system. No implementation code is added in this milestone.

The goal is to define the data model, equip flow, UI flow, and first prototype scope so that v0.3.1 implementation can proceed without ambiguity.

The face system transforms dice from abstract number ranges into physical build objects. Each die face is a real slot. Players place buffs onto specific faces. Buffs trigger only when that face is rolled, not on every roll. This shifts decision-making from "equip a buff to a die" to "equip a buff to a specific face on a die," creating spatial and mechanical depth.

The face system does not remove capacity. Capacity continues to prevent absurd builds. Face slots add a second layer: physical placement constraints on top of the existing capacity limit.

---

## 2) Locked Design Decisions

These decisions are locked for v0.3 and must not be changed during implementation without updating this document first.

- Each die has real face slots.
- D6 has 6 faces. D8 has 8. D12 has 12. D20 has 20.
- Each face has: a face value, tags, an optional attached buff, and a state (empty / occupied / locked).
- Normal rule: max 1 buff per face.
- Special future buffs may break the max 1 buff rule. This is intentional and expected.
- Same buff can appear multiple times on the same die, on different faces.
- Same buff can appear on different dice.
- Capacity remains total die capacity as before. Face slots do not replace capacity.
- D20 showing all 20 faces in UI is acceptable. Late-game complexity is a feature.

---

## 3) Face Data Model

No code is written in this milestone. The following defines the intended data structure conceptually.

### DieFaceSlot

| Field | Type | Notes |
|---|---|---|
| faceValue | int | The value this face shows (1 to die max). |
| tags | List of FaceTag | Assigned automatically at die creation. |
| attachedBuff | BuffInstance | Null if empty. |
| isLocked | bool | True if the face cannot receive a buff. |
| lockedReason | string (optional) | Explains why the face is locked. Used in log/UI. |

### FaceTag enum

Core tags (v0.3):

| Tag | Meaning |
|---|---|
| Odd | Face value is odd. |
| Even | Face value is even. |
| Low | Face value falls in the low range for this die type. |
| Mid | Face value falls in the mid range for this die type. |
| High | Face value falls in the high range for this die type. |
| Max | Highest face on this die. |
| Min | Lowest face on this die (always face 1). |

Optional tags for later milestones (do not implement in v0.3):

- Prime
- Neighbor
- Opposite
- BossLocked

### DiceInstance

DiceInstance should contain a `List<DieFaceSlot> faces` field in addition to existing fields.

Existing fields (capacity, equipped buffs, die type, etc.) remain unchanged.

### Generation rules

- Face slots must be generated automatically when a DiceInstance is created.
- No manual Inspector setup required.
- RuntimeDataInitializer must be able to create all dice data programmatically without modification to face slot setup.
- The number of slots equals the die's face count (D6: 6, D8: 8, D12: 12, D20: 20).

---

## 4) Face Tags

Tags are assigned at slot creation. The rules below apply to all die types.

### Universal rules

- Face 1 always gets Min.
- The max face always gets Max.
- Odd-valued faces get Odd.
- Even-valued faces get Even.

### Low / Mid / High ranges

| Die | Low | Mid | High |
|---|---|---|---|
| D6 | 1-2 | 3-4 | 5-6 |
| D8 | 1-3 | 4-5 | 6-8 |
| D12 | 1-4 | 5-8 | 9-12 |
| D20 | 1-7 | 8-13 | 14-20 |

These ranges can be adjusted in a later milestone if balance requires it.

### Example: D6 tag assignments

| Face | Tags |
|---|---|
| 1 | Min, Odd, Low |
| 2 | Even, Low |
| 3 | Odd, Mid |
| 4 | Even, Mid |
| 5 | Odd, High |
| 6 | Max, Even, High |

### Example: D8 tag assignments

| Face | Tags |
|---|---|
| 1 | Min, Odd, Low |
| 2 | Even, Low |
| 3 | Odd, Low |
| 4 | Even, Mid |
| 5 | Odd, Mid |
| 6 | Even, High |
| 7 | Odd, High |
| 8 | Max, Even, High |

---

## 5) Buff Attachment Rules

### Buff placement categories

Some buffs attach to any face. Some buffs require a specific tag. Some buffs remain passive die-level buffs for now.

| Category | Occupies face slot | Counts toward capacity |
|---|---|---|
| Face-aware buff | Yes | Yes |
| Passive die-level buff | No | Yes (existing system) |

Passive die-level buffs do not occupy a face slot in the first prototype unless explicitly converted in a future milestone.

### Tag requirements per buff (examples)

| Buff | Allowed faces |
|---|---|
| Telve Buyusu | Any face |
| Cay Bardagi Kirigi | Odd faces only |
| Iskambil As | Max face only |
| Kibrit Kutusu | Any face |
| Ayna Kirigi | Any face |
| Peygamber Devesi | Max face only |

### Attachment validation checklist

Before attaching a buff to a face, all of the following must pass:

1. Selected die exists.
2. Selected face exists on that die.
3. Selected buff exists in inventory.
4. Face is not locked.
5. Face is not already occupied.
6. Buff tag requirement matches face tags (e.g., Odd-only buff requires face with Odd tag).
7. Die type requirement passes (buff is allowed on this die type).
8. Capacity requirement passes (die has remaining capacity).

If any validation fails, the UI and log must show the specific reason.

---

## 6) Trigger Types

### A) Face-trigger

Buff triggers only when the exact face it is attached to is rolled.

Example: Telve Buyusu attached to face 3 of a D6 triggers only when the die rolls a 3. If the die rolls a 5, no trigger occurs.

### B) Relation-trigger

Buff triggers based on a relationship to the rolled face or to roll order.

Examples: neighbor face, opposite face, previous roll, next roll.

v0.3 prototype should only support simple relation behavior if already present in existing buff logic. Complex relation-trigger UI can wait for v0.4.

### C) Passive die buff

Buff works while attached to the die, regardless of which face is rolled. Used for AP, economy, turn-start, and turn-end effects.

Passive buffs may remain at die-level during v0.3. They do not require face attachment.

---

## 7) First Face-Aware Buff Conversion Set

Do not convert all buffs at once. v0.3.1 implementation converts this small set first.

---

### 1. Telve Buyusu

Current: +2 to die roll (triggers on every roll).

Face version:
- Attach: Any face.
- Trigger: Only when the attached face is rolled.
- Effect: +2 to the roll result.

---

### 2. Cay Bardagi Kirigi

Current: +3 if the die roll is odd.

Face version:
- Attach: Odd faces only.
- Trigger: Only when the attached odd face is rolled.
- Effect: +3 to the roll result.

Note: Attaching to an odd face is the requirement. If the die somehow rolls a different odd face, no trigger.

---

### 3. Iskambil As

Current: +5 if the die roll is the max value.

Face version:
- Attach: Max face only.
- Trigger: Only when the Max face is rolled.
- Effect: +5 to the roll result.

---

### 4. Kibrit Kutusu

Current: +6 to die roll; if the turn fails, -5 gold.

Face version:
- Attach: Any face.
- Trigger: Only when the attached face is rolled.
- Effect: +6 to the roll result.
- If the turn target is missed after this bonus was applied, lose 5 gold.

---

### 5. Ayna Kirigi

Current: even roll gives next die +5; odd roll gives next die -1.

Face version (Option A — preferred):
- Attach: Any face.
- If attached to an Even face and that face rolls: next die in this turn gets +5.
- If attached to an Odd face and that face rolls: next die in this turn gets -1.

Alternative (Option B):
- Allow only Even faces for the positive version. Create a separate negative counterpart in a later milestone.

Recommendation: Use Option A for the first prototype. It preserves the current design intent and requires only one buff.

---

### 6. Peygamber Devesi

Current: on max roll, all dice in turn echo for 0 AP.

Face version:
- Attach: Max face only.
- Trigger: Only when the Max face is rolled.
- Effect: All dice echo for 0 AP (existing echo effect).

---

### Buffs remaining passive / die-level for now

These buffs are not converted in v0.3. They continue using the old die-level equip system.

| Buff | Reason to keep passive |
|---|---|
| Bozuk Para | AP refund on any roll; face-attachment would reduce value. |
| Kira Makbuzu | Turn-end gold; not roll-triggered. |
| Teneke Tabla | First roll AP discount; not face-value-dependent. |
| Domino Sonu | Counts prior dice rolled this turn; not face-dependent. |
| Rehin Bileklik | Reroll discount + penalty; system-level, not face-triggered. |
| Esnafin Defteri | Turn-start gold from inventory; not roll-triggered. |
| Duman Halkasi | AP behavior buff; evaluate later. |
| Kehribar Tespih | Passive effect; evaluate later. |
| Mangal Kozu | Evaluate later. |
| Raki Cesareti | Evaluate later. |
| Falcinin Kuresi | Choice mechanic; evaluate later. |
| Yildiz Fali | Evaluate later. |
| Cift Alti Buyusu | Evaluate later. |
| Cinli Nargile | Evaluate later. |
| Nazar Boncugu | Evaluate later. |
| Cay Tabagi | Remains passive for now unless explicitly converted in a future milestone. |

---

### Double-trigger prevention

If a buff is converted to face-aware mode, its old global/die-level effect must be disabled when it is attached to a face. Face-aware attached buffs must not also apply their old die-level effect. This must be enforced in v0.3.1 for all six converted buffs.

---

## 8) Equip Flow

### Old flow (pre-face system)

1. Select die.
2. Select buff.
3. Equip buff to die.

### New face-aware flow (v0.3.1 and beyond)

1. Select die.
2. Select face on that die.
3. Select buff from inventory.
4. Equip selected buff to selected face.

### UI state required

The following must be displayed and updated at all times:

- Currently selected die.
- Currently selected face (or "None" if no face selected).
- Currently selected buff (or "None" if no buff selected).

### Buttons required

- Equip Selected Buff to Selected Face
- Remove Buff from Selected Face

### Routing rules

- Face-aware buffs must use the face equip flow. Selecting a face-aware buff without a selected face must block the equip and show a message.
- Passive buffs may continue to use the old die-level equip temporarily.
- If a player selects a passive buff, UI must display: "This buff is passive and attaches to die, not face."
- If a player selects a face-aware buff, UI must require a selected face before equip is allowed.

---

## 9) UI Requirements

Playtest UI only. No final art or polish required.

### Minimum required UI elements

- Face grid for the selected die.
- Clickable face boxes.
- Selected face label.
- Attached buff name shown on face box (or EMPTY).
- Face state shown: empty / occupied / locked.
- Buff attach rule displayed in inventory row or selected buff detail area.
- Equip to Selected Face button.
- Remove from Selected Face button.
- Roll log shows rolled face value and triggered face buff.

### Face box content

Each face box should display:

- Face value.
- Tags (e.g., ODD LOW MIN).
- Attached buff name, or EMPTY.
- LOCKED label if face is locked.

### Example: D6 face grid

```
SELECTED DIE: Kahve Zari D6
AP Cost: 1 | Capacity: 6/12
Selected Face: 6
Selected Buff: Iskambil As

Faces:
[1  ODD  LOW  MIN ]  EMPTY
[2  EVEN LOW      ]  EMPTY
[3  ODD  MID      ]  Telve Buyusu
[4  EVEN MID      ]  EMPTY
[5  ODD  HIGH     ]  EMPTY
[6  EVEN HIGH MAX ]  Iskambil As

[Equip Selected Buff to Selected Face]
[Remove Buff from Selected Face]
```

### D20 UI

D20 has 20 face boxes. A scroll view or 5x4 grid layout is acceptable. Late-game complexity is acceptable. Do not block D20 support in the architecture.

---

## 10) Roll Log Requirements

When a die rolls, the log must include the following:

- Die name.
- Rolled face value.
- Whether the face was empty or occupied.
- Which face buff triggered (if any).
- Final result summary.

### Example log entries

```
Kahve Zari rolled face [6].
Face buff triggered: Iskambil As. +5.
Final result: 11.

Kahve Zari rolled face [3].
Face buff triggered: Telve Buyusu. +2.
Final result: 5.

Kahve Zari rolled face [2].
Face [2] was empty.
Final result: 2.
```

### Passive buff log format

```
Passive: Bozuk Para refunded +1 AP.
```

---

## 11) Backend Implementation Scope (v0.3.1)

The following tasks are planned for v0.3.1 implementation. They are not part of this design milestone.

- Add FaceTag enum.
- Add DieFaceSlot data structure (faceValue, tags, attachedBuff, isLocked, lockedReason).
- Add `List<DieFaceSlot> faces` to DiceInstance.
- Generate face slots automatically when DiceInstance is created.
- Write tag assignment logic using die type and face value.
- Add attachment validation method (all 8 checks from Section 5).
- Add EquipBuffToFace method (new, separate from old EquipBuff).
- Update capacity calculation to include face-attached buffs.
- Update DamageResolver or RollContext to know the rolled face slot when resolving effects.
- Convert the six listed buffs to face-aware behavior.
- Update PlaytestDicePanel (or relevant UI panels) to show the face grid.
- Update QA checklist.

Do not modify RuntimeDataInitializer logic beyond adding face slot generation. Do not modify DamageResolver beyond adding rolled face slot context.

---

## 12) Migration Rules

No save system exists yet. Migration between old and new builds is not a concern for v0.3.

For new runs (v0.3.1 forward):

- All dice create face slots automatically at initialization.
- Existing passive buffs equipped through the old system remain at die level.
- Face-aware converted buffs use the new face equip flow.
- During the prototype, old die-level equip coexists for passive buffs.

Do not attempt to auto-migrate old equipped buff data unless the migration is trivial and zero-risk.

---

## 13) Acceptance Criteria for v0.3.1 Implementation

v0.3.1 implementation is complete only when all of the following pass:

| # | Criteria |
|---|---|
| 1 | Compile errors: 0 |
| 2 | Runtime errors during normal play: 0 |
| 3 | Each die has the correct number of face slots (D6=6, D8=8, D12=12, D20=20) |
| 4 | Face tags are assigned correctly per the rules in Section 4 |
| 5 | Playtest UI shows face grid for the selected die |
| 6 | Player can select a face by clicking |
| 7 | Player can select a buff from inventory |
| 8 | Face-aware buff equips to valid face successfully |
| 9 | Invalid face equip is blocked and the reason is shown |
| 10 | Occupied face blocks a second normal buff |
| 11 | Capacity system still works correctly |
| 12 | Rolling a die logs the rolled face value |
| 13 | Telve Buyusu attached to face 3 triggers only when face 3 rolls |
| 14 | Iskambil As attached to Max face triggers only when Max face rolls |
| 15 | Cay Bardagi Kirigi only attaches to Odd faces and only triggers on its attached odd face |
| 16 | Passive buffs (Bozuk Para, Kira Makbuzu, etc.) still work correctly |
| 17 | Old basic roll/end turn loop still works |

---

## 14) Open Questions

These questions are unresolved and must be decided before or during a future milestone.

1. Should passive buffs eventually occupy a face slot, or remain die-level permanently?
2. Should every buff eventually become face-aware, or will some always be passive?
3. Should defensive buffs become face-triggered in a later milestone?
4. Should D20 UI use a scroll view or a full 5x4 grid?
5. Should locked faces appear in the UI before the boss system is implemented?
6. Should special buffs (multi-buff faces) be introduced in v0.4, or later?
7. Should removing a face buff cost gold immediately, or wait for a dedicated removal/sell system?
8. Should Ayna Kirigi Option B (separate positive and negative versions) be reconsidered for v0.4?
