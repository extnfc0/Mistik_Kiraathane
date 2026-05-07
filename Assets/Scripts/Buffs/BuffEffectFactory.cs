using System;
using System.Collections.Generic;

namespace MistikKiraathane.Buffs
{
    /// <summary>
    /// Factory that maps effectClassId strings to concrete BuffEffect instances.
    /// Dictionary-based lookup — no runtime string comparison in the pipeline.
    /// </summary>
    public static class BuffEffectFactory
    {
        private static readonly Dictionary<string, Func<BuffEffect>> _registry =
            new Dictionary<string, Func<BuffEffect>>();

        static BuffEffectFactory()
        {
            // Register all 15 core buff effects
            Register("TelveBuyusu", () => new BuffEffect_TelveBuyusu());
            Register("CayBardagiKirigi", () => new BuffEffect_CayBardagiKirigi());
            Register("TavlaPionu", () => new BuffEffect_TavlaPionu());
            Register("NazarBoncugu", () => new BuffEffect_NazarBoncugu());
            Register("DumanHalkasi", () => new BuffEffect_DumanHalkasi());
            Register("KehribarTespih", () => new BuffEffect_KehribarTespih());
            Register("OkeyinLaneti", () => new BuffEffect_OkeyinLaneti());
            Register("MangalKozu", () => new BuffEffect_MangalKozu());
            Register("RakiCesareti", () => new BuffEffect_RakiCesareti());
            Register("HacivatinGolgesi", () => new BuffEffect_HacivatinGolgesi());
            Register("FalcininKuresi", () => new BuffEffect_FalcininKuresi());
            Register("PeygamberDevesi", () => new BuffEffect_PeygamberDevesi());
            Register("YildizFali", () => new BuffEffect_YildizFali());
            Register("CiftAltiBuyusu", () => new BuffEffect_CiftAltiBuyusu());
            Register("CinliNargile", () => new BuffEffect_CinliNargile());
        }

        /// <summary>
        /// Register a new buff effect type. Used for extensibility.
        /// </summary>
        public static void Register(string effectClassId, Func<BuffEffect> factory)
        {
            _registry[effectClassId] = factory;
        }

        /// <summary>
        /// Create a BuffEffect instance by effectClassId.
        /// Returns null if not found.
        /// </summary>
        public static BuffEffect Create(string effectClassId)
        {
            if (string.IsNullOrEmpty(effectClassId)) return null;
            if (_registry.TryGetValue(effectClassId, out var factory))
                return factory();

            UnityEngine.Debug.LogWarning($"BuffEffectFactory: Unknown effectClassId '{effectClassId}'");
            return null;
        }

        /// <summary>
        /// Create a BuffEffect and bind it to a BuffInstance.
        /// </summary>
        public static BuffEffect CreateAndBind(BuffInstance instance)
        {
            var effect = Create(instance.buffData.effectClassId);
            if (effect != null)
                effect.Instance = instance;
            return effect;
        }
    }
}
