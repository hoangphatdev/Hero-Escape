#if UNITY_EDITOR
using UnityEngine;
using UnityEngine.UI;

public partial class MainMenuController
{
    // ---------------------------------------------------------------
    // Runtime fallback builder (dùng khi prefab chưa có reference)
    // ---------------------------------------------------------------

    /// <summary>
    /// Dựng toàn bộ cây UI vào root này. Prefab Main Menu dùng hàm này trong Editor để sinh hierarchy;
    /// khi chạy game bình thường sẽ đọc reference đã serialize trong prefab.
    /// </summary>
    public void BuildRuntimeUI()
    {
        if (HasPrefabLayout())
        {
            return;
        }

        GameObject canvasObject = new GameObject(
            "Main Menu Canvas",
            typeof(Canvas),
            typeof(CanvasScaler),
            typeof(GraphicRaycaster));
        canvasObject.transform.SetParent(transform, false);

        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        _canvasTransform = canvasObject.transform;
        _rootGroup = canvasObject.AddComponent<CanvasGroup>();
        _rootGroup.alpha = 1f;

        BuildBackground();
        BuildTitle();
        BuildMenu();
        BuildSaveCard();
        BuildFooter();
    }

    private void BuildBackground()
    {
        RectTransform background = MenuTheme.CreateRect("Background", _canvasTransform,
            Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
        MenuTheme.Stretch(background);

        MenuTheme.CreateImage("Sky", background, MenuTheme.SkyGradient, Color.white,
            Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);

        BuildStars(background);

        Vector2 center = new Vector2(0.5f, 0.5f);
        _moonGlow = MenuTheme.CreateImage("Moon Glow", background, MenuTheme.SoftGlow,
            new Color(1f, 0.84f, 0.58f, 0.25f),
            center, center, center, new Vector2(575f, 320f), new Vector2(600f, 600f));
        MenuTheme.CreateImage("Moon", background, MenuTheme.Moon, new Color(1f, 1f, 1f, 0.96f),
            center, center, center, new Vector2(575f, 320f), new Vector2(230f, 230f));

        Vector2 bottomCenter = new Vector2(0.5f, 0f);
        _mountainFar = MenuTheme.CreateImage("Mountains Far", background, MenuTheme.MountainLayer(0), Color.white,
            bottomCenter, bottomCenter, bottomCenter, new Vector2(0f, -10f), new Vector2(2300f, 460f)).rectTransform;
        _mountainMid = MenuTheme.CreateImage("Mountains Mid", background, MenuTheme.MountainLayer(1), Color.white,
            bottomCenter, bottomCenter, bottomCenter, new Vector2(0f, -25f), new Vector2(2380f, 470f)).rectTransform;
        _mountainNear = MenuTheme.CreateImage("Mountains Near", background, MenuTheme.MountainLayer(2), Color.white,
            bottomCenter, bottomCenter, bottomCenter, new Vector2(0f, -35f), new Vector2(2440f, 360f)).rectTransform;

        _fogFar = MenuTheme.CreateImage("Fog Far", background, MenuTheme.FogBand,
            new Color(0.62f, 0.68f, 0.88f, 0.10f),
            bottomCenter, bottomCenter, bottomCenter, new Vector2(0f, -180f), new Vector2(1900f, 240f)).rectTransform;
        _fogMid = MenuTheme.CreateImage("Fog Mid", background, MenuTheme.FogBand,
            new Color(0.55f, 0.60f, 0.82f, 0.10f),
            bottomCenter, bottomCenter, bottomCenter, new Vector2(0f, -290f), new Vector2(2200f, 220f)).rectTransform;
        _fogNear = MenuTheme.CreateImage("Fog Near", background, MenuTheme.FogBand,
            new Color(0.45f, 0.50f, 0.72f, 0.08f),
            bottomCenter, bottomCenter, bottomCenter, new Vector2(0f, -410f), new Vector2(2400f, 250f)).rectTransform;

        MenuTheme.CreateImage("Bottom Fade", background, MenuTheme.BottomFade,
            new Color(0.014f, 0.018f, 0.042f, 0.92f),
            new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0.5f, 0f), Vector2.zero, new Vector2(0f, 480f));

        MenuTheme.CreateImage("Vignette", background, HudTheme.Vignette,
            new Color(0.01f, 0.015f, 0.04f, 0.85f),
            Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);

        BuildEmbers(background);
    }

    private void BuildStars(Transform parent)
    {
        const int count = 44;
        Vector2 center = new Vector2(0.5f, 0.5f);
        _starImages = new Image[count];

        for (int i = 0; i < count; i++)
        {
            float x = Mathf.Lerp(-920f, 920f, Hash(i, 1));
            float y = Mathf.Lerp(30f, 515f, Hash(i, 2));
            float size = Mathf.Lerp(5f, 10f, Hash(i, 3));
            bool cool = Hash(i, 4) > 0.72f;
            Color color = cool
                ? new Color(0.76f, 0.86f, 1f, 1f)
                : new Color(1f, 0.94f, 0.80f, 1f);

            Color preview = color;
            preview.a = Mathf.Lerp(0.25f, 0.85f, Hash(i, 5)) * 0.65f;

            Image image = MenuTheme.CreateImage("Star " + i, parent, MenuTheme.Diamond, preview,
                center, center, center, new Vector2(x, y), new Vector2(size, size));
            _starImages[i] = image;
        }
    }

    private void BuildEmbers(Transform parent)
    {
        const int count = 18;
        Vector2 center = new Vector2(0.5f, 0.5f);
        _emberImages = new Image[count];

        for (int i = 0; i < count; i++)
        {
            float size = Mathf.Lerp(8f, 18f, Hash(i, 11));
            Color color = Color.Lerp(
                new Color(1f, 0.62f, 0.24f, 1f),
                new Color(1f, 0.84f, 0.45f, 1f),
                Hash(i, 12));

            Color preview = color;
            preview.a = Mathf.Sin(Mathf.PI * Hash(i, 16)) * Mathf.Lerp(0.35f, 0.75f, Hash(i, 13));
            Vector2 previewPosition = new Vector2(
                Mathf.Lerp(-960f, 960f, Hash(i, 14)),
                Mathf.Lerp(-520f, 280f, Hash(i, 16)));

            Image image = MenuTheme.CreateImage("Ember " + i, parent, MenuTheme.SoftGlow, preview,
                center, center, center, previewPosition, new Vector2(size, size));
            _emberImages[i] = image;
        }
    }

    private void BuildTitle()
    {
        Vector2 center = new Vector2(0.5f, 0.5f);

        _titleGlow = MenuTheme.CreateImage("Title Glow", _canvasTransform, MenuTheme.SoftGlow,
            new Color(MenuTheme.Gold.r, MenuTheme.Gold.g, MenuTheme.Gold.b, 0.18f),
            center, center, center, new Vector2(0f, 352f), new Vector2(1180f, 300f));

        _crestGlow = MenuTheme.CreateImage("Crest Glow", _canvasTransform, MenuTheme.SoftGlow,
            new Color(MenuTheme.Gold.r, MenuTheme.Gold.g, MenuTheme.Gold.b, 0.20f),
            center, center, center, new Vector2(0f, 468f), new Vector2(170f, 170f));

        MenuTheme.CreateImage("Crest", _canvasTransform, MenuTheme.Crest,
            new Color(1f, 0.87f, 0.52f, 0.96f),
            center, center, center, new Vector2(0f, 468f), new Vector2(76f, 76f));

        MenuTheme.CreateText("Title", _canvasTransform, "HERO ESCAPE",
            center, center, center, new Vector2(0f, 352f), new Vector2(1620f, 180f),
            132, TextAnchor.MiddleCenter, new Color(1f, 0.88f, 0.52f, 1f), FontStyle.Bold,
            true, new Color(0.13f, 0.07f, 0.02f, 0.95f), 3.2f, 3.2f);

        MenuTheme.CreateText("Subtitle", _canvasTransform, "2D  ACTION  PLATFORMER",
            center, center, center, new Vector2(0f, 250f), new Vector2(900f, 36f),
            21, TextAnchor.MiddleCenter, new Color(0.84f, 0.79f, 0.66f, 0.92f), FontStyle.Bold, false);

        MenuTheme.CreateDivider("Title Divider", _canvasTransform, new Vector2(0f, 212f), 640f, MenuTheme.Gold);
    }

    private void BuildMenu()
    {
        Vector2 center = new Vector2(0.5f, 0.5f);
        const float startY = 104f;
        const float spacing = 86f;
        const int optionCount = 4;

        string[] previewLabels = { "Chơi", "Cài đặt", "Thoát", "Chơi mới" };
        MenuTheme.MenuIconType[] previewIcons =
        {
            MenuTheme.MenuIconType.Play,
            MenuTheme.MenuIconType.Settings,
            MenuTheme.MenuIconType.Quit,
            MenuTheme.MenuIconType.NewGame
        };

        _optionVisuals = new MenuOptionVisual[optionCount];
        _optionButtons = new Button[optionCount];

        for (int i = 0; i < optionCount; i++)
        {
            MenuOptionVisual visual = MenuOptionBuilder.CreateOption(
                _canvasTransform,
                "Option " + i,
                new Vector2(-290f, startY - i * spacing),
                new Vector2(520f, 74f),
                previewLabels[i],
                previewIcons[i],
                out Button button,
                30);

            _optionVisuals[i] = visual;
            _optionButtons[i] = button;

            // Prefab mặc định thể hiện trạng thái chưa có save: 3 lựa chọn đầu, Option 3 ẩn.
            if (i == 3)
            {
                visual.Root.gameObject.SetActive(false);
            }
        }

        _descriptionText = MenuTheme.CreateText("Option Description", _canvasTransform,
            "Bắt đầu chuyến phiêu lưu từ Màn 1.",
            center, center, center, new Vector2(-290f, -252f), new Vector2(560f, 60f),
            20, TextAnchor.MiddleCenter, new Color(0.78f, 0.73f, 0.62f, 0.95f), FontStyle.Normal, false);
        _descriptionText.horizontalOverflow = HorizontalWrapMode.Wrap;
        _descriptionText.verticalOverflow = VerticalWrapMode.Overflow;
        _descriptionText.lineSpacing = 1.15f;
    }

    private void BuildSaveCard()
    {
        RectTransform card = MenuTheme.CreateFramedPanel("Save Card", _canvasTransform,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            new Vector2(310f, -35f), new Vector2(420f, 332f), 0.91f, 0.18f,
            out Image body, out Image frame);

        Vector2 center = new Vector2(0.5f, 0.5f);

        MenuTheme.CreateText("Card Header", card, "HỒ SƠ HÀNH TRÌNH",
            center, center, center, new Vector2(0f, 122f), new Vector2(380f, 30f),
            20, TextAnchor.MiddleCenter, MenuTheme.Gold, FontStyle.Bold, false);

        MenuTheme.CreateDivider("Card Divider", card, new Vector2(0f, 96f), 300f, MenuTheme.Gold);

        RectTransform emptyState = MenuTheme.CreateRect("Empty State", card,
            Vector2.zero, Vector2.one, center, Vector2.zero, Vector2.zero);
        MenuTheme.Stretch(emptyState);
        BuildEmptyCard(emptyState);

        RectTransform statsState = MenuTheme.CreateRect("Stats State", card,
            Vector2.zero, Vector2.one, center, Vector2.zero, Vector2.zero);
        MenuTheme.Stretch(statsState);

        _saveCard = new SaveCardRefs
        {
            EmptyState = emptyState.gameObject,
            StatsState = statsState.gameObject
        };
        BuildStatsCardPreview(statsState, _saveCard);

        // Prefab mặc định thể hiện trạng thái chưa có save.
        statsState.gameObject.SetActive(false);
    }

    private static void BuildEmptyCard(Transform parent)
    {
        Vector2 center = new Vector2(0.5f, 0.5f);

        MenuTheme.CreateImage("Empty Crest", parent, MenuTheme.Crest,
            new Color(0.78f, 0.70f, 0.48f, 0.55f),
            center, center, center, new Vector2(0f, 26f), new Vector2(74f, 74f));

        MenuTheme.CreateText("Empty Title", parent, "Chưa có hành trình",
            center, center, center, new Vector2(0f, -44f), new Vector2(360f, 40f),
            26, TextAnchor.MiddleCenter, MenuTheme.Cream, FontStyle.Bold, false);

        Text desc = MenuTheme.CreateText("Empty Desc", parent,
            "Bắt đầu chuyến phiêu lưu mới\nđể lưu lại tiến trình.",
            center, center, center, new Vector2(0f, -96f), new Vector2(360f, 64f),
            18, TextAnchor.MiddleCenter, MenuTheme.CreamMuted, FontStyle.Normal, false);
        desc.horizontalOverflow = HorizontalWrapMode.Wrap;
        desc.verticalOverflow = VerticalWrapMode.Overflow;
        desc.lineSpacing = 1.2f;

        MenuTheme.CreateText("Empty Footer", parent, "Tự động lưu theo checkpoint",
            center, center, center, new Vector2(0f, -138f), new Vector2(360f, 24f),
            14, TextAnchor.MiddleCenter, new Color(0.72f, 0.58f, 0.30f, 0.92f), FontStyle.Normal, false);
    }

    private static void BuildStatsCardPreview(Transform parent, SaveCardRefs refs)
    {
        float y = 46f;
        refs.StatusLabel = AddStatRow(parent, "Status Row", y, "Màn hiện tại", "Màn 1 / 3", true,
            out Text statusValue);
        refs.StatusValue = statusValue;

        y -= 42f;
        AddStatRow(parent, "Coins Row", y, "Xu", "0", false, out Text coinsValue);
        refs.CoinsValue = coinsValue;
        y -= 42f;
        AddStatRow(parent, "Time Row", y, "Thời gian", "00:00", false, out Text timeValue);
        refs.TimeValue = timeValue;
        y -= 42f;
        AddStatRow(parent, "Deaths Row", y, "Số lần chết", "0", false, out Text deathsValue);
        refs.DeathsValue = deathsValue;

        MenuTheme.CreateImage("Card Footer Line", parent, HudTheme.Solid,
            new Color(MenuTheme.Gold.r, MenuTheme.Gold.g, MenuTheme.Gold.b, 0.22f),
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            new Vector2(0f, -106f), new Vector2(330f, 1.2f));

        refs.Footer = MenuTheme.CreateText("Card Footer", parent,
            "Tự động lưu · Chơi tiếp để vào đúng màn.",
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            new Vector2(0f, -134f), new Vector2(380f, 24f),
            14, TextAnchor.MiddleCenter, MenuTheme.CreamMuted, FontStyle.Normal, false);
    }

    private static Text AddStatRow(Transform parent, string rowName, float y, string label, string value,
        bool highlightValue, out Text valueText)
    {
        Vector2 center = new Vector2(0.5f, 0.5f);
        RectTransform row = MenuTheme.CreateRect(rowName, parent, center, center, center,
            new Vector2(0f, y), new Vector2(400f, 32f));

        MenuTheme.CreateImage("Bullet", row, MenuTheme.Diamond,
            new Color(MenuTheme.Gold.r, MenuTheme.Gold.g, MenuTheme.Gold.b, 0.85f),
            center, center, center, new Vector2(-166f, 0f), new Vector2(8f, 8f));

        Text labelText = MenuTheme.CreateText("Label", row, label,
            center, center, new Vector2(0f, 0.5f), new Vector2(-150f, 0f), new Vector2(130f, 32f),
            19, TextAnchor.MiddleLeft, MenuTheme.CreamMuted, FontStyle.Normal, false);

        valueText = MenuTheme.CreateText("Value", row, value,
            center, center, new Vector2(1f, 0.5f), new Vector2(168f, 0f), new Vector2(170f, 32f),
            20, TextAnchor.MiddleRight, highlightValue ? MenuTheme.GoldBright : MenuTheme.Cream,
            FontStyle.Bold, false);
        return labelText;
    }

    private void BuildFooter()
    {
        MenuTheme.CreateKeyHintRow("Key Hints", _canvasTransform,
            new[] { "W / S", "Enter", "Chuột" },
            new[] { "Chọn", "Xác nhận", "Chọn mục" },
            new Vector2(0f, -432f), 16);

        MenuTheme.CreateText("Version", _canvasTransform, "BẢN THỬ NGHIỆM · v0.3",
            new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(1f, 0f),
            new Vector2(-28f, 16f), new Vector2(420f, 24f),
            15, TextAnchor.LowerRight, new Color(0.60f, 0.62f, 0.72f, 0.62f), FontStyle.Normal, false);

        MenuTheme.CreateText("Copyright", _canvasTransform, "© 2026 HERO ESCAPE",
            new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(0f, 0f),
            new Vector2(28f, 16f), new Vector2(420f, 24f),
            15, TextAnchor.LowerLeft, new Color(0.60f, 0.62f, 0.72f, 0.62f), FontStyle.Normal, false);
    }
}
#endif
