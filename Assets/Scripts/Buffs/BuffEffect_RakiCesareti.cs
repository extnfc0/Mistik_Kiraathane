using MistikKiraathane.Dice;
using MistikKiraathane.Combat;

namespace MistikKiraathane.Buffs
{
    /// <summary>
    /// Buff #9: Rakı Cesareti
    /// Increases the die's maximum value by 50%.
    /// D6: 6→9, D8: 8→12, D12: 12→18, D20: 20→30
    /// Critical checks must use the increased max value.
    /// Timing: PreRoll
    /// </summary>
    public class BuffEffect_RakiCesareti : BuffEffect
    {
        public override int OnPreRoll(DiceInstance dice, int currentMax, RollContext ctx, DamageLogEntry log)
        {
            int newMax = UnityEngine.Mathf.CeilToInt(currentMax * 1.5f);
            log.AddStep(new DamageStep(
                "Rakı Cesareti", currentMax, newMax,
                $"max ×1.5", $"Maksimum değer artırıldı: {currentMax} → {newMax}"
            ));
            return newMax;
        }
    }
}
