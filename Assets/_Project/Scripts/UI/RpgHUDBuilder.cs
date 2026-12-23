using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Dựng HUD phong cách RPG hoàn toàn bằng code: khung hero + thanh máu,
/// tài nguyên, hotbar 6 kỹ năng, toast, panel kỹ năng, pause và victory.
/// </summary>
public static class RpgHUDBuilder
{
    private static readonly string[] Keys = { "J", "K", "L", "U", "I", "O" };
    private static readonly string[] ShortNames = { "Chém", "Lướt", "Nổ", "Kiếm khí", "Vùng lửa", "Khiên" };

    public static HudWidgets Build(Transform root)
    {
        HudWidgets widgets = new HudWidgets();

        BuildVignette(root, widgets);
        BuildHeroFrame(root, widgets);
        BuildResources(root, widgets);
        BuildMessage(root, widgets);
        BuildHint(root, widgets);
        BuildSkillBar(root, widgets);
        BuildSkillPanel(root, widgets);
        BuildPausePanel(root, widgets);
        BuildVictoryPanel(root, widgets);

        return widgets;
    }

    private static void BuildVignette(Transform root, HudWidgets widgets)
    {
        Image vignette = CreateImage("Low Health Vignette", root, HudTheme.Vignette,
            new Color(HudTheme.Danger.r, HudTheme.Danger.g, HudTheme.Danger.b, 0f),
            Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
        widgets.LowHealthVignette = vignette;
    }

    private static void BuildHeroFrame(Transform root, HudWidgets widgets)
    {
        RectTransform hero = CreateRect("Hero Frame", root, new Vector2(0f, 1f), new Vector2(0f, 1f),
            new Vector2(0f, 1f), new Vector2(24f, -20f), new Vector2(380f, 104f));

        Image glow = CreateImage("Health Glow", hero, HudTheme.RoundedRect, new Color(1f, 0.15f, 0.1f, 0f),
            Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
        glow.rectTransform.offsetMin = new Vector2(-4f, -4f);
        glow.rectTransform.offsetMax = new Vector2(4f, 4f);
        widgets.HealthGlow = glow;

        Image panel = CreatePanel("Panel", hero, HudTheme.Background, HudTheme.GoldDim, 2f,
            Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
        Stretch(panel.rectTransform);

        RectTransform portraitRoot = CreateRect("Portrait", hero, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f),
            new Vector2(0f, 0.5f), new Vector2(14f, 0f), new Vector2(78f, 78f));

        CreateImage("Ring", portraitRoot, HudTheme.Ring, HudTheme.Gold,
            Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);

        Image portrait = CreateImage("Portrait Circle", portraitRoot, HudTheme.Circle,
            new Color(0.12f, 0.15f, 0.24f, 1f),
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(66f, 66f));

        CreateImage("Helmet", portrait.transform, HudTheme.HelmetIcon, new Color(0.85f, 0.88f, 0.95f, 1f),
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -2f), new Vector2(48f, 48f));

        CreateText("Name", hero, "HERO", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f),
            new Vector2(106f, -12f), new Vector2(250f, 30f), 24, TextAnchor.MiddleLeft, HudTheme.TextPrimary, FontStyle.Bold);

        CreateText("Subtitle", hero, "Samurai", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f),
            new Vector2(106f, -40f), new Vector2(250f, 18f), 14, TextAnchor.MiddleLeft, HudTheme.TextMuted);

        BuildHealthBar(hero, widgets);

        CreateText("Health Text", hero, "5 / 5", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f),
            new Vector2(106f, -86f), new Vector2(252f, 16f), 13, TextAnchor.MiddleRight, HudTheme.TextMuted);
    }

    private static void BuildHealthBar(RectTransform hero, HudWidgets widgets)
    {
        RectTransform bar = CreateRect("Health Bar", hero, new Vector2(0f, 1f), new Vector2(0f, 1f),
            new Vector2(0f, 1f), new Vector2(106f, -62f), new Vector2(252f, 20f));

        Image background = bar.gameObject.AddComponent<Image>();
        background.sprite = HudTheme.RoundedRect;
        background.type = Image.Type.Sliced;
        background.color = HudTheme.PanelInset;
        background.raycastTarget = false;

        Mask mask = bar.gameObject.AddComponent<Mask>();
        mask.showMaskGraphic = true;

        Image chip = CreateImage("Chip", bar, HudTheme.Solid, HudTheme.HealthChip,
            Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
        chip.rectTransform.offsetMin = new Vector2(1f, 1f);
        chip.rectTransform.offsetMax = new Vector2(-1f, -1f);
        chip.type = Image.Type.Filled;
        chip.fillMethod = Image.FillMethod.Horizontal;
        chip.fillOrigin = (int)Image.OriginHorizontal.Left;
        widgets.HealthChip = chip;

        Image fill = CreateImage("Fill", bar, HudTheme.Solid, HudTheme.Health,
            Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
        fill.rectTransform.offsetMin = new Vector2(1f, 1f);
        fill.rectTransform.offsetMax = new Vector2(-1f, -1f);
        fill.type = Image.Type.Filled;
        fill.fillMethod = Image.FillMethod.Horizontal;
        fill.fillOrigin = (int)Image.OriginHorizontal.Left;
        widgets.HealthFill = fill;

        Image shine = CreateImage("Shine", bar, HudTheme.VerticalFade, new Color(1f, 1f, 1f, 0.4f),
            Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
        shine.rectTransform.offsetMin = new Vector2(1f, 1f);
        shine.rectTransform.offsetMax = new Vector2(-1f, -1f);

        Outline outline = bar.gameObject.AddComponent<Outline>();
        outline.effectColor = new Color(0f, 0f, 0f, 0.65f);
        outline.effectDistance = new Vector2(1f, -1f);
    }

    private static void BuildResources(Transform root, HudWidgets widgets)
    {
        Image coinPill = CreatePanel("Coin Pill", root, HudTheme.Background, HudTheme.GoldDim, 1.5f,
            new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-24f, -20f), new Vector2(132f, 38f));
        widgets.ScorePill = coinPill.rectTransform;

        CreateImage("Coin Icon", coinPill.transform, HudTheme.CoinIcon, HudTheme.Coin,
            new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(10f, 0f), new Vector2(24f, 24f));

        widgets.ScoreText = CreateText("Score Text", coinPill.transform, "0",
            new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f),
            new Vector2(42f, 0f), new Vector2(80f, 30f), 20, TextAnchor.MiddleLeft, HudTheme.Coin, FontStyle.Bold);

        Image keyPill = CreatePanel("Key Pill", root, HudTheme.Background, HudTheme.GoldDim, 1.5f,
            new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-24f, -66f), new Vector2(132f, 38f));

        widgets.KeyIcon = CreateImage("Key Icon", keyPill.transform, HudTheme.KeyIcon, HudTheme.TextMuted,
            new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(10f, 0f), new Vector2(24f, 24f));

        widgets.KeyText = CreateText("Key Text", keyPill.transform, "KEY",
            new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f),
            new Vector2(42f, 0f), new Vector2(80f, 30f), 16, TextAnchor.MiddleLeft, HudTheme.TextMuted, FontStyle.Bold);

        widgets.TimerText = CreateText("Timer Text", root, "00:00",
            new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(1f, 1f),
            new Vector2(-24f, -112f), new Vector2(132f, 20f), 14, TextAnchor.MiddleRight, HudTheme.TextMuted);
    }

    private static void BuildMessage(Transform root, HudWidgets widgets)
    {
        Image toast = CreatePanel("Message Toast", root, HudTheme.Background, HudTheme.GoldDim, 2f,
            new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -132f), new Vector2(660f, 58f));

        widgets.MessageGroup = toast.gameObject.AddComponent<CanvasGroup>();
        widgets.MessageGroup.alpha = 0f;
        widgets.MessageGroup.blocksRaycasts = false;
        widgets.MessageGroup.interactable = false;

        widgets.MessageText = CreateText("Message Text", toast.transform, string.Empty,
            Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero,
            24, TextAnchor.MiddleCenter, HudTheme.Gold, FontStyle.Bold);
    }

    private static void BuildHint(Transform root, HudWidgets widgets)
    {
        widgets.HintText = CreateText("Hint Text", root, "Tab: kỹ năng · Esc: tạm dừng",
            new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(1f, 0f),
            new Vector2(-24f, 20f), new Vector2(520f, 24f), 16, TextAnchor.LowerRight, HudTheme.TextMuted);
    }

    private static void BuildSkillBar(Transform root, HudWidgets widgets)
    {
        Image bar = CreatePanel("Skill Bar", root, HudTheme.Background, HudTheme.GoldDim, 2f,
            new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 20f), new Vector2(470f, 92f));

        widgets.SkillSlots = new SkillSlotUI[Keys.Length];
        for (int i = 0; i < Keys.Length; i++)
        {
            widgets.SkillSlots[i] = BuildSkillSlot(bar.transform, i);
        }
    }

    private static SkillSlotUI BuildSkillSlot(Transform parent, int index)
    {
        Color skillColor = HudTheme.SkillColors[index];

        GameObject slotObject = new GameObject($"Skill Slot {Keys[index]}",
            typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Outline));
        slotObject.transform.SetParent(parent, false);

        RectTransform rect = slotObject.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0f);
        rect.anchorMax = new Vector2(0.5f, 0f);
        rect.pivot = new Vector2(0.5f, 0f);
        rect.anchoredPosition = new Vector2((index - 2.5f) * 74f, 14f);
        rect.sizeDelta = new Vector2(64f, 64f);

        Image background = slotObject.GetComponent<Image>();
        background.sprite = HudTheme.RoundedRect;
        background.type = Image.Type.Sliced;
        background.color = HudTheme.PanelInset;

        Outline outline = slotObject.GetComponent<Outline>();
        outline.effectColor = new Color(skillColor.r, skillColor.g, skillColor.b, 0.6f);
        outline.effectDistance = new Vector2(1.5f, -1.5f);

        Image iconBacking = CreateImage("Icon Backing", rect, HudTheme.RoundedRect,
            new Color(skillColor.r, skillColor.g, skillColor.b, 0.16f),
            Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
        iconBacking.rectTransform.offsetMin = new Vector2(2f, 2f);
        iconBacking.rectTransform.offsetMax = new Vector2(-2f, -2f);

        CreateImage("Icon", rect, HudTheme.SkillIcon(index), skillColor,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 2f), new Vector2(38f, 38f));

        Image overlay = CreateImage("Cooldown Overlay", rect, HudTheme.Solid, new Color(0f, 0f, 0f, 0.78f),
            Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
        overlay.rectTransform.offsetMin = new Vector2(2f, 2f);
        overlay.rectTransform.offsetMax = new Vector2(-2f, -2f);
        overlay.type = Image.Type.Filled;
        overlay.fillMethod = Image.FillMethod.Radial360;
        overlay.fillOrigin = (int)Image.Origin360.Top;
        overlay.fillClockwise = false;
        overlay.fillAmount = 0f;

        CreateText("Cooldown Text", rect, string.Empty,
            Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero,
            20, TextAnchor.MiddleCenter, Color.white, FontStyle.Bold);

        Image keyBadge = CreateImage("Key Badge", rect, HudTheme.RoundedRect, HudTheme.Background,
            new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-3f, 3f), new Vector2(22f, 18f));
        keyBadge.type = Image.Type.Sliced;

        CreateText("Key Label", keyBadge.transform, Keys[index],
            Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero,
            12, TextAnchor.MiddleCenter, HudTheme.Gold, FontStyle.Bold);

        CreateText("Level Text", rect, "Lv.1",
            new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f),
            new Vector2(4f, -3f), new Vector2(44f, 16f), 11, TextAnchor.UpperLeft, HudTheme.Gold, FontStyle.Bold);

        return slotObject.AddComponent<SkillSlotUI>();
    }

    private static void BuildSkillPanel(Transform root, HudWidgets widgets)
    {
        Image backdrop = CreateImage("Skill Panel", root, HudTheme.Solid, new Color(0f, 0f, 0f, 0.62f),
            Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
        widgets.SkillPanel = backdrop.gameObject;

        Image panel = CreatePanel("Skill Codex", backdrop.transform, HudTheme.Panel, HudTheme.GoldDim, 2f,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1180f, 780f));

        CreateText("Title", panel.transform, "KỸ NĂNG",
            new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
            new Vector2(0f, -28f), new Vector2(1100f, 60f), 42, TextAnchor.MiddleCenter, HudTheme.Gold, FontStyle.Bold);

        CreateText("Subtitle", panel.transform, "Bộ kỹ năng của Samurai",
            new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
            new Vector2(0f, -68f), new Vector2(1100f, 24f), 18, TextAnchor.MiddleCenter, HudTheme.TextMuted);

        CreateImage("Divider", panel.transform, HudTheme.Solid, new Color(HudTheme.Gold.r, HudTheme.Gold.g, HudTheme.Gold.b, 0.55f),
            new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
            new Vector2(0f, -96f), new Vector2(900f, 2f));

        widgets.SkillEntryTexts = new Text[Keys.Length];
        for (int i = 0; i < Keys.Length; i++)
        {
            int column = i % 2;
            int row = i / 2;
            Vector2 position = new Vector2(column == 0 ? -290f : 290f, 160f - row * 148f);
            widgets.SkillEntryTexts[i] = BuildSkillCard(panel.transform, i, position);
        }

        widgets.SkillPanelFooterText = CreateText("Footer", panel.transform, "1–6: nâng cấp · Tab để đóng",
            new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
            new Vector2(0f, 26f), new Vector2(1000f, 24f), 18, TextAnchor.MiddleCenter, HudTheme.TextMuted);

        backdrop.gameObject.SetActive(false);
    }

    private static Text BuildSkillCard(Transform parent, int index, Vector2 position)
    {
        Color skillColor = HudTheme.SkillColors[index];

        Image card = CreatePanel($"Skill Card {index + 1}", parent, HudTheme.PanelLight, HudTheme.GoldDim, 1.5f,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), position, new Vector2(540f, 128f));

        Image iconBacking = CreateImage("Icon Backing", card.transform, HudTheme.RoundedRect,
            new Color(skillColor.r, skillColor.g, skillColor.b, 0.16f),
            new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(16f, 0f), new Vector2(64f, 64f));
        iconBacking.type = Image.Type.Sliced;

        Image icon = CreateImage("Icon", iconBacking.transform, HudTheme.SkillIcon(index), skillColor,
            Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
        icon.rectTransform.offsetMin = new Vector2(11f, 11f);
        icon.rectTransform.offsetMax = new Vector2(-11f, -11f);

        CreateText("Name", card.transform, SkillDisplay.GetName(index),
            new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f),
            new Vector2(96f, -14f), new Vector2(360f, 28f), 22, TextAnchor.MiddleLeft, HudTheme.TextPrimary, FontStyle.Bold);

        Text body = CreateText("Body", card.transform, string.Empty,
            new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f),
            new Vector2(96f, -46f), new Vector2(420f, 78f), 14, TextAnchor.UpperLeft, HudTheme.TextMuted);
        body.lineSpacing = 1.15f;

        Image keyBadge = CreateImage("Key Badge", card.transform, HudTheme.RoundedRect, HudTheme.Background,
            new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-14f, -14f), new Vector2(38f, 26f));
        keyBadge.type = Image.Type.Sliced;

        CreateText("Key Label", keyBadge.transform, Keys[index],
            Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero,
            15, TextAnchor.MiddleCenter, HudTheme.Gold, FontStyle.Bold);

        return body;
    }

    private static void BuildPausePanel(Transform root, HudWidgets widgets)
    {
        Image backdrop = CreateImage("Pause Panel", root, HudTheme.Solid, new Color(0.01f, 0.01f, 0.02f, 0.74f),
            Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
        widgets.PausePanel = backdrop.gameObject;

        CreateText("Pause Title", backdrop.transform, "TẠM DỪNG",
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            new Vector2(0f, 100f), new Vector2(1200f, 120f), 72, TextAnchor.MiddleCenter, HudTheme.Gold, FontStyle.Bold);

        CreateImage("Divider", backdrop.transform, HudTheme.Solid, new Color(HudTheme.Gold.r, HudTheme.Gold.g, HudTheme.Gold.b, 0.5f),
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            new Vector2(0f, 30f), new Vector2(520f, 2f));

        CreateText("Pause Hint", backdrop.transform, "W/S chọn · Enter xác nhận",
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            new Vector2(0f, -330f), new Vector2(1200f, 30f), 20, TextAnchor.MiddleCenter, HudTheme.TextMuted);

        backdrop.gameObject.AddComponent<PauseMenuController>();
        backdrop.gameObject.SetActive(false);
    }

    private static void BuildVictoryPanel(Transform root, HudWidgets widgets)
    {
        Image backdrop = CreateImage("Victory Panel", root, HudTheme.Solid, new Color(0.015f, 0.015f, 0.03f, 0.84f),
            Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
        widgets.VictoryPanel = backdrop.gameObject;

        CreateText("Victory Title", backdrop.transform, "CHIẾN THẮNG",
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            new Vector2(0f, 200f), new Vector2(1400f, 140f), 84, TextAnchor.MiddleCenter, HudTheme.Gold, FontStyle.Bold);

        widgets.VictorySubtitleText = CreateText("Victory Subtitle", backdrop.transform, "Màn chơi hoàn thành",
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            new Vector2(0f, 135f), new Vector2(1400f, 30f), 22, TextAnchor.MiddleCenter, HudTheme.TextMuted);

        CreateImage("Divider", backdrop.transform, HudTheme.Solid, new Color(HudTheme.Gold.r, HudTheme.Gold.g, HudTheme.Gold.b, 0.5f),
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            new Vector2(0f, 105f), new Vector2(640f, 2f));

        Image statsCard = CreatePanel("Stats Card", backdrop.transform, HudTheme.Panel, HudTheme.GoldDim, 1.5f,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -10f), new Vector2(720f, 220f));

        widgets.VictoryStatsText = CreateText("Victory Stats", statsCard.transform, "Xu: 0\nSố lần chết: 0\nThời gian: 00:00",
            Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero,
            32, TextAnchor.MiddleCenter, HudTheme.TextPrimary);
        widgets.VictoryStatsText.lineSpacing = 1.4f;

        widgets.VictoryHintText = CreateText("Victory Hint", backdrop.transform, "R: chơi lại · M: về Menu",
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            new Vector2(0f, -210f), new Vector2(1200f, 30f), 24, TextAnchor.MiddleCenter, HudTheme.TextMuted);

        backdrop.gameObject.SetActive(false);
    }

    // ---------------------------------------------------------------
    // Helpers
    // ---------------------------------------------------------------

    private static RectTransform CreateRect(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax,
        Vector2 pivot, Vector2 position, Vector2 size)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);

        RectTransform rect = (RectTransform)go.transform;
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.pivot = pivot;
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        return rect;
    }

    private static Image CreateImage(string name, Transform parent, Sprite sprite, Color color,
        Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 position, Vector2 size)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        go.transform.SetParent(parent, false);

        RectTransform rect = (RectTransform)go.transform;
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.pivot = pivot;
        rect.anchoredPosition = position;
        rect.sizeDelta = size;

        Image image = go.GetComponent<Image>();
        image.sprite = sprite;
        image.color = color;
        image.raycastTarget = false;
        if (sprite != null && sprite.border != Vector4.zero)
        {
            image.type = Image.Type.Sliced;
        }

        return image;
    }

    private static Text CreateText(string name, Transform parent, string content,
        Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 position, Vector2 size,
        int fontSize, TextAnchor alignment, Color color, FontStyle style = FontStyle.Normal)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
        go.transform.SetParent(parent, false);

        RectTransform rect = (RectTransform)go.transform;
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.pivot = pivot;
        rect.anchoredPosition = position;
        rect.sizeDelta = size;

        Text text = go.GetComponent<Text>();
        text.font = HudTheme.Font;
        text.fontSize = fontSize;
        text.alignment = alignment;
        text.color = color;
        text.fontStyle = style;
        text.text = content;
        text.raycastTarget = false;
        text.horizontalOverflow = HorizontalWrapMode.Overflow;
        text.verticalOverflow = VerticalWrapMode.Overflow;

        Shadow shadow = go.AddComponent<Shadow>();
        shadow.effectColor = new Color(0f, 0f, 0f, 0.55f);
        shadow.effectDistance = new Vector2(1f, -1f);

        return text;
    }

    private static Image CreatePanel(string name, Transform parent, Color color, Color outlineColor,
        float outlineDistance, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 position, Vector2 size)
    {
        Image image = CreateImage(name, parent, HudTheme.RoundedRect, color,
            anchorMin, anchorMax, pivot, position, size);

        Outline outline = image.gameObject.AddComponent<Outline>();
        outline.effectColor = outlineColor;
        outline.effectDistance = new Vector2(outlineDistance, -outlineDistance);
        return image;
    }

    private static void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }
}
