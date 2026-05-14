# Mistik Kiraathane — Asset Manifest

**Version:** v0.3.3.1
**Date:** 2026-05-14
**Status:** Placeholder pipeline only. No final art exists.
**Note (v0.3.3.1):** Face grid icons deferred due to readability. Icon sizes reduced (market 28px, inventory 24px, dice 28px).

---

## 1. Purpose

This document tracks all visual assets in the project.
All icons in v0.3.3 are **temporary placeholders** generated at runtime by `PlaytestIconProvider.cs`.
They are solid-color squares that communicate category/rarity at a glance.
No binary image files are added; no Inspector drag-and-drop is required.
Final art can replace the icon provider later without changing UI code.

---

## 2. Current Pipeline

### Provider

`Assets/Scripts/UI/Playtest/PlaytestIconProvider.cs`

- Static class. No MonoBehaviour required.
- `GetBuffIcon(BuffData)` → Sprite keyed on (rarity, isFaceAware, hasRisk).
- `GetDiceIcon(DiceInstance)` / `GetDiceIconByMax(int)` → Sprite keyed on maxValue.
- `GetFallbackBuffIcon()` / `GetFallbackDiceIcon()` → always returns a valid Sprite.
- Sprites cached in dictionaries; textures created once per unique key per domain reload.
- `HideFlags.HideAndDontSave` on textures prevents Unity from serializing them.

### Fallback behavior

If sprite generation fails, the fallback methods return a neutral gray/blue square.
`AddIconCell()` in `PlaytestUIHelpers` always sets a sprite; missing sprites never cause null refs.
Text labels are preserved in all rows; icons are supplemental only.

### Replacement path

To replace placeholder icons with real art later:
1. Load sprites from Resources or Addressables inside `PlaytestIconProvider`.
2. Change only the `MakeSprite` / color logic — callers stay the same.
3. The `GetBuffIcon` / `GetDiceIcon` signature does not need to change.

---

## 3. Buff Icon List

All 25 buffs have icon coverage via rarity+flags. Zar Sandigi is documented but NOT runtime.

| Buff Name | Rarity | Face-Aware | Risk | Icon Color (placeholder) | Status | Final Art Idea |
|---|---|---|---|---|---|---|
| Telve Buyusu | Common | Yes | No | muted gray-blue | Placeholder | Coffee grounds swirl on dark bg |
| Cay Bardagi Kirigi | Common | Yes | No | muted gray-blue | Placeholder | Cracked tea glass |
| Tavla Pionu | Common | No | No | muted gray | Placeholder | Backgammon piece top-down |
| Nazar Boncugu | Common | No | No | muted gray | Placeholder | Blue eye bead |
| Duman Halkasi | Common | No | No | muted gray | Placeholder | Smoke ring |
| Kehribar Tespih | Uncommon | No | No | dark green | Placeholder | Amber prayer beads |
| Okeyin Laneti | Uncommon | No | No | dark green | Placeholder | Okey tile cracked |
| Mangal Kozu | Common | No | No | muted gray | Placeholder | Glowing coal |
| Raki Cesareti | Common | No | No | muted gray | Placeholder | Raki glass |
| Hacivatin Golgesi | Rare | No | No | dark blue | Placeholder | Shadow puppet silhouette |
| Falcinin Kuresi | Legendary | No | No | dark gold | Placeholder | Crystal ball glow |
| Peygamber Devesi | Common | Yes | No | muted gray-blue | Placeholder | Praying mantis outline |
| Yildiz Fali | Common | No | No | muted gray | Placeholder | Star chart fragment |
| Cift Alti Buyusu | Uncommon | No | No | dark green | Placeholder | Two sixes on a die |
| Cinli Nargile | Rare | No | No | dark blue | Placeholder | Hookah with smoke |
| Iskambil As | Common | Yes | No | muted gray-blue | Placeholder | Ace of spades |
| Cay Tabagi | Common | No | No | muted gray | Placeholder | Saucer with cup |
| Bozuk Para | Common | No | No | muted gray | Placeholder | Worn coin |
| Kibrit Kutusu | Uncommon | Yes | Yes | green+red shift | Placeholder | Matchbox open |
| Kira Makbuzu | Uncommon | No | No | dark green | Placeholder | Rent receipt paper |
| Teneke Tabla | Uncommon | No | No | dark green | Placeholder | Tin tray |
| Ayna Kirigi | Uncommon | Yes | No | green+teal | Placeholder | Cracked mirror shard |
| Domino Sonu | Rare | No | No | dark blue | Placeholder | Falling domino chain |
| Rehin Bileklik | Rare | No | Yes | blue+red shift | Placeholder | Pawn bracelet |
| Esnafin Defteri | Rare | No | No | dark blue | Placeholder | Merchant ledger |
| Zar Sandigi | Legendary | No | No | — (NOT RUNTIME) | Deferred | Dice chest with lock |

---

## 4. Dice Icon List

| Die | maxValue | Placeholder Color | Status | Final Art Idea |
|---|---|---|---|---|
| D6 — Kahve Zari | 6 | Slate blue #404880 | Placeholder | Ceramic coffee-brown d6 |
| D8 — Orta Zar | 8 | Teal #2E7359 | Placeholder | Carved wooden d8 |
| D12 — Usta Zar | 12 | Purple #662D85 | Placeholder | Engraved stone d12 |
| D20 — Efsane Zar | 20 | Gold #8C6B10 | Placeholder | Brass inlaid d20 |

---

## 5. UI Icon List

| Icon | Usage | Color | Status |
|---|---|---|---|
| Fallback buff icon | Any buff with null data | Neutral gray | Placeholder |
| Fallback dice icon | Any die with null data | Dark blue-gray | Placeholder |
| Face-aware accent | Applied on top of rarity color (teal b+) | — | In-color |
| Risk accent | Applied on top of rarity color (red r+) | — | In-color |

---

## 6. Replacement Rules

- Future icons should be loaded by `PlaytestIconProvider`; no UI code changes required.
- All lookups are by `BuffData.rarity + isFaceAware + hasRisk` (buffs) or `DiceData.maxValue` (dice).
- Adding per-buff `id`-based lookup is possible in `PlaytestIconProvider` without schema changes.
- Missing icons must always use the fallback path; UI must never hard-error on a missing sprite.
- No manual Inspector assignment is ever required; the provider is fully code-driven.

---

## 7. Art Folders (created but empty)

```
Assets/Art/
Assets/Art/Placeholders/
Assets/Art/Placeholders/Buffs/
Assets/Art/Placeholders/Dice/
Assets/Art/Placeholders/UI/
```

These folders are reserved for future PNG assets if Option B (file-based icons) replaces Option A.
They are empty in v0.3.3.
