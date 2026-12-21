using UnityEngine;

public readonly struct SkillInfo
{
    public int Level { get; }
    public int MaxLevel { get; }
    public int Damage { get; }
    public int Strikes { get; }
    public float Cooldown { get; }
    public float CooldownRemaining { get; }

    public float CooldownFraction => Cooldown > 0f ? Mathf.Clamp01(CooldownRemaining / Cooldown) : 0f;

    public SkillInfo(int level, int maxLevel, int damage, int strikes, float cooldown, float cooldownRemaining)
    {
        Level = level;
        MaxLevel = maxLevel;
        Damage = damage;
        Strikes = strikes;
        Cooldown = cooldown;
        CooldownRemaining = cooldownRemaining;
    }
}
