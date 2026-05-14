using System.Collections.Generic;
using UnityEngine;
using MistikKiraathane.Buffs;
using MistikKiraathane.Dice;

namespace MistikKiraathane.UI
{
    // Option A runtime icon provider — generates solid-color placeholder Sprites.
    // No binary assets, no Inspector setup, no external dependencies.
    // Cache keyed by (rarity, isFaceAware, hasRisk) for buffs and by maxValue for dice.
    internal static class PlaytestIconProvider
    {
        private static readonly Dictionary<int, Sprite> _buffCache = new Dictionary<int, Sprite>();
        private static readonly Dictionary<int, Sprite> _diceCache = new Dictionary<int, Sprite>();
        private static Sprite _fallbackBuff;
        private static Sprite _fallbackDice;

        internal static Sprite GetBuffIcon(BuffData buff)
        {
            if (buff == null) return GetFallbackBuffIcon();
            bool hasRisk = !string.IsNullOrEmpty(BuffDisplayHelper.GetRiskLabel(buff));
            int key = BuildBuffKey(buff.rarity, buff.isFaceAware, hasRisk);
            if (!_buffCache.TryGetValue(key, out var sprite) || sprite == null)
            {
                sprite = MakeSprite(BuffIconColor(buff.rarity, buff.isFaceAware, hasRisk), 32);
                _buffCache[key] = sprite;
            }
            return sprite != null ? sprite : GetFallbackBuffIcon();
        }

        internal static Sprite GetDiceIcon(DiceInstance dice)
        {
            if (dice == null) return GetFallbackDiceIcon();
            return GetDiceIconByMax(dice.diceData.maxValue);
        }

        internal static Sprite GetDiceIconByMax(int maxValue)
        {
            if (!_diceCache.TryGetValue(maxValue, out var sprite) || sprite == null)
            {
                sprite = MakeSprite(DiceIconColor(maxValue), 32);
                _diceCache[maxValue] = sprite;
            }
            return sprite != null ? sprite : GetFallbackDiceIcon();
        }

        internal static Sprite GetFallbackBuffIcon()
        {
            if (_fallbackBuff == null)
                _fallbackBuff = MakeSprite(new Color(0.30f, 0.30f, 0.30f), 32);
            return _fallbackBuff;
        }

        internal static Sprite GetFallbackDiceIcon()
        {
            if (_fallbackDice == null)
                _fallbackDice = MakeSprite(new Color(0.20f, 0.20f, 0.40f), 32);
            return _fallbackDice;
        }

        // -----------------------------------------------------------------------
        // Color tables
        // -----------------------------------------------------------------------

        private static Color BuffIconColor(BuffRarity rarity, bool isFaceAware, bool hasRisk)
        {
            Color c;
            switch (rarity)
            {
                case BuffRarity.Common:    c = new Color(0.35f, 0.35f, 0.35f); break;
                case BuffRarity.Uncommon:  c = new Color(0.15f, 0.40f, 0.20f); break;
                case BuffRarity.Rare:      c = new Color(0.10f, 0.28f, 0.55f); break;
                case BuffRarity.Legendary: c = new Color(0.55f, 0.38f, 0.05f); break;
                default:                   c = new Color(0.30f, 0.30f, 0.30f); break;
            }
            // Risk: shift toward red-orange
            if (hasRisk)
            {
                c.r = Mathf.Min(1f, c.r + 0.22f);
                c.g = Mathf.Max(0f, c.g - 0.06f);
            }
            // Face-aware: slight teal accent
            if (isFaceAware)
            {
                c.b = Mathf.Min(1f, c.b + 0.12f);
                c.r = Mathf.Max(0f, c.r - 0.04f);
            }
            return c;
        }

        private static Color DiceIconColor(int maxValue)
        {
            switch (maxValue)
            {
                case 6:  return new Color(0.25f, 0.30f, 0.50f); // D6 slate-blue
                case 8:  return new Color(0.18f, 0.45f, 0.35f); // D8 teal
                case 12: return new Color(0.40f, 0.18f, 0.52f); // D12 purple
                case 20: return new Color(0.55f, 0.42f, 0.06f); // D20 gold
                default: return new Color(0.28f, 0.28f, 0.30f);
            }
        }

        private static int BuildBuffKey(BuffRarity rarity, bool isFaceAware, bool hasRisk)
            => ((int)rarity << 4) | (isFaceAware ? 2 : 0) | (hasRisk ? 1 : 0);

        // -----------------------------------------------------------------------
        // Texture / Sprite factory
        // -----------------------------------------------------------------------

        private static Sprite MakeSprite(Color color, int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                hideFlags = HideFlags.HideAndDontSave,
                filterMode = FilterMode.Point
            };
            var pixels = new Color[size * size];
            for (int i = 0; i < pixels.Length; i++)
                pixels[i] = color;
            tex.SetPixels(pixels);
            tex.Apply(false);
            return Sprite.Create(tex, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f), size);
        }
    }
}
