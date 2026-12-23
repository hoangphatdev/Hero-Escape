public static class SkillDisplay
{
    private static readonly string[] Names =
    {
        "CHÉM CƠ BẢN (J)",
        "LƯỚT CHÉM (K)",
        "NỔ DIỆN RỘNG (L)",
        "KIẾM KHÍ (U)",
        "VÙNG LỬA (I)",
        "KHIÊN PHẢN ĐÒN (O)"
    };

    public static int Count => Names.Length;

    public static string GetName(int slotIndex)
    {
        return slotIndex >= 0 && slotIndex < Names.Length ? Names[slotIndex] : string.Empty;
    }

    public static string GetCardText(int slotIndex, SkillDataSO data, float cooldownRemaining,
        int level, int maxLevel, int upgradeCost, int effectiveDamage, float effectiveCooldown)
    {
        if (data == null)
        {
            return string.Empty;
        }

        string status = cooldownRemaining > 0.05f
            ? $"<color=#FFB35C>Còn {cooldownRemaining:0.0}s</color>"
            : "<color=#7CFC7C>Sẵn sàng</color>";

        string upgrade = level >= maxLevel
            ? "<color=#FFD34D>Đã đạt cấp tối đa</color>"
            : $"Nâng cấp: <color=#FFD34D>{upgradeCost} xu</color> · phím {slotIndex + 1}";

        return $"Lv.{level}/{maxLevel} · Sát thương {effectiveDamage} · Cooldown {effectiveCooldown:0.##}s\n{status}\n{upgrade}";
    }
}
