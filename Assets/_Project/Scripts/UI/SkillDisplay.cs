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

    public static string GetEntryText(int slotIndex, SkillDataSO data, float cooldownRemaining)
    {
        if (data == null)
        {
            return string.Empty;
        }

        string cooldown = cooldownRemaining > 0.05f
            ? $"<color=#FFB35C>còn {cooldownRemaining:0.0}s</color>"
            : "<color=#7CFC7C>sẵn sàng</color>";

        return $"<b>{slotIndex + 1}. {GetName(slotIndex)}</b>\n" +
               $"Sát thương {data.damage} · Cooldown {data.cooldown:0.##}s · {cooldown}";
    }
}
