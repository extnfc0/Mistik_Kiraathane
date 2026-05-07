namespace MistikKiraathane.Buffs
{
    /// <summary>
    /// Determines when a buff effect is applied in the DamageResolver pipeline.
    /// The pipeline processes buffs in this exact order.
    /// </summary>
    public enum BuffTiming
    {
        PreRoll,              // Before roll: max range modifiers (Rakı Cesareti)
        RollModifier,         // During roll: advantage/reroll (Duman Halkası)
        RollOverride,         // After roll: copy/override result (Hacivat'ın Gölgesi, Yıldız Falı)
        PostRollAdditive,     // After roll: flat bonuses (Telve Büyüsü, Çay Bardağı Kırığı)
        NeighborModifier,     // After roll: neighbor effects (Tavla Pionu, Okeyin Laneti)
        PostRollMultiplier,   // After additives: multipliers (Kehribar Tespih, Mangal Közü)
        CriticalTrigger,      // After multipliers: critical/echo (Peygamber Devesi)
        TurnEndGlobal,        // Turn end: global multipliers (Çift Altı Büyüsü, Cinli Nargile)
        Defensive,            // Passive: blocks health loss (Nazar Boncuğu)
        Economy,              // Passive: gold/AP effects (future)
        Utility               // Special: player-choice effects (Falcının Küresi)
    }
}
