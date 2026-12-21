public static class SkillDisplay
{
    private static readonly string[] Names =
    {
        "ĐÁNH TAY (J)",
        "DASH XUYÊN QUÁI (K)",
        "MƯA KIẾM (L)"
    };

    public static string GetName(int slotIndex)
    {
        return slotIndex >= 0 && slotIndex < Names.Length ? Names[slotIndex] : string.Empty;
    }

    public static string GetEffectText(int slotIndex, SkillInfo info)
    {
        switch (slotIndex)
        {
            case 0: return $"Sát thương {info.Damage} · Cooldown {info.Cooldown:0.00}s";
            case 1: return $"Sát thương {info.Damage} · Cooldown {info.Cooldown:0.0}s";
            case 2: return $"{info.Strikes} nhát · Sát thương {info.Damage}/nhát · Cooldown {info.Cooldown:0}s";
            default: return string.Empty;
        }
    }
}
