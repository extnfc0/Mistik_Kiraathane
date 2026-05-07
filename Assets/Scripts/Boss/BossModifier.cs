namespace MistikKiraathane.Boss
{
    /// <summary>
    /// Abstract base for boss manipulation effects.
    /// Each boss type has its own modifier implementing specific mechanics.
    /// </summary>
    public abstract class BossModifier
    {
        public abstract void ApplyManipulation(BossInstance boss, Core.RunState runState);
        public abstract void ClearManipulation(BossInstance boss, Core.RunState runState);
    }
}
