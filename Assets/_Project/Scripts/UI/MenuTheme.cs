using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

/// <summary>
/// Bộ theme + sprite procedural cho các menu phong cách RPG (Main Menu, Pause, Settings).
/// Toàn bộ hình ảnh được vẽ bằng code để không phụ thuộc asset ngoài.
/// </summary>
public static class MenuTheme
{
    public enum MenuIconType
    {
        Play = 0,
        Continue = 1,
        NewGame = 2,
        Settings = 3,
        Quit = 4,
        Back = 5,
        Speaker = 6,
        Music = 7,
        Fullscreen = 8,
        Check = 9,
        Restart = 10
    }

    public static readonly Color Gold = HudTheme.Gold;
    public static readonly Color GoldBright = new Color(1f, 0.91f, 0.58f, 1f);
    public static readonly Color GoldDim = new Color(0.62f, 0.50f, 0.24f, 0.88f);
    public static readonly Color Cream = new Color(0.95f, 0.92f, 0.84f, 1f);
    public static readonly Color CreamMuted = new Color(0.72f, 0.69f, 0.62f, 1f);
    public static readonly Color Muted = new Color(0.58f, 0.62f, 0.72f, 1f);
    public static readonly Color Panel = new Color(0.055f, 0.065f, 0.105f, 0.94f);
    public static readonly Color PanelInset = new Color(0.025f, 0.03f, 0.055f, 0.94f);
    public static readonly Color PanelWarm = new Color(0.22f, 0.16f, 0.075f, 0.96f);
    public static readonly Color Ink = new Color(0.012f, 0.016f, 0.035f, 1f);

    private static readonly Dictionary<string, Sprite> Sprites = new Dictionary<string, Sprite>();

    // Domain reload đang tắt: xoá cache mỗi lần vào Play để không giữ texture đã huỷ.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetCache()
    {
        Sprites.Clear();
    }

    // ---------------------------------------------------------------
    // Sprite library
    // ---------------------------------------------------------------

    public static Sprite OrnateFrame => GetOrCreate("frame", CreateOrnateFrame);
    public static Sprite SoftGlow => GetOrCreate("glow", CreateSoftGlow);
    public static Sprite Diamond => GetOrCreate("diamond", () => CreateDiamondSprite(false));
    public static Sprite DiamondOutline => GetOrCreate("diamond_outline", () => CreateDiamondSprite(true));
    public static Sprite Crest => GetOrCreate("crest", CreateCrest);
    public static Sprite SkyGradient => GetOrCreate("sky", CreateSkyGradient);
    public static Sprite Moon => GetOrCreate("moon", CreateMoon);
    public static Sprite FogBand => GetOrCreate("fog", CreateFogBand);
    public static Sprite TopFade => GetOrCreate("top_fade", () => CreateFade(true));
    public static Sprite BottomFade => GetOrCreate("bottom_fade", () => CreateFade(false));

    public static Sprite MountainLayer(int layer)
    {
        int clamped = Mathf.Clamp(layer, 0, 2);
        return GetOrCreate("mountain_" + clamped, () => CreateMountainLayer(clamped));
    }

    public static Sprite MenuIcon(MenuIconType type)
    {
        return GetOrCreate("icon_" + (int)type, () => CreateIcon(type));
    }

    private static Sprite GetOrCreate(string key, Func<Sprite> factory)
    {
        if (Sprites.TryGetValue(key, out Sprite sprite) && sprite != null)
        {
            return sprite;
        }

        sprite = factory();
        Sprites[key] = sprite;
        return sprite;
    }

    private static float RoundRectSdf(float x, float y, float halfW, float halfH, float radius)
    {
        float dx = Mathf.Abs(x) - (halfW - radius);
        float dy = Mathf.Abs(y) - (halfH - radius);
        float outside = new Vector2(Mathf.Max(dx, 0f), Mathf.Max(dy, 0f)).magnitude;
        float inside = Mathf.Min(Mathf.Max(dx, dy), 0f);
        return outside + inside - radius;
    }

    private static Sprite CreateOrnateFrame()
    {
        const int size = 96;
        HudTheme.Canvas2D canvas = new HudTheme.Canvas2D(size, size);
        Color white = Color.white;
        float[] cornerCoords = { 16.5f, size - 16.5f };

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float px = x + 0.5f - size * 0.5f;
                float py = y + 0.5f - size * 0.5f;
                float depth = -RoundRectSdf(px, py, size * 0.5f - 1f, size * 0.5f - 1f, 11f);

                float alpha = Mathf.Clamp01(1.5f - Mathf.Abs(depth - 1.9f));
                float inner = Mathf.Clamp01(0.85f - Mathf.Abs(depth - 7f)) * 0.62f;
                if (inner > alpha)
                {
                    alpha = inner;
                }

                for (int cx = 0; cx < 2; cx++)
                {
                    for (int cy = 0; cy < 2; cy++)
                    {
                        float diamond = Mathf.Abs(x + 0.5f - cornerCoords[cx]) + Mathf.Abs(y + 0.5f - cornerCoords[cy]);
                        float da = Mathf.Clamp01(5.2f - diamond + 0.5f);
                        if (da > alpha)
                        {
                            alpha = da;
                        }
                    }
                }

                if (alpha > 0.001f)
                {
                    canvas.Set(x, y, new Color(white.r, white.g, white.b, Mathf.Clamp01(alpha)));
                }
            }
        }

        return canvas.ToSprite(new Vector4(30f, 30f, 30f, 30f));
    }

    private static Sprite CreateSoftGlow()
    {
        const int size = 96;
        HudTheme.Canvas2D canvas = new HudTheme.Canvas2D(size, size);
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = (x + 0.5f) / size * 2f - 1f;
                float dy = (y + 0.5f) / size * 2f - 1f;
                float r = Mathf.Sqrt(dx * dx + dy * dy);
                float alpha = Mathf.Pow(Mathf.Clamp01(1f - r), 2.2f);
                if (alpha > 0.001f)
                {
                    canvas.Set(x, y, new Color(1f, 1f, 1f, alpha));
                }
            }
        }

        return canvas.ToSprite();
    }

    private static Sprite CreateDiamondSprite(bool outline)
    {
        const int size = 32;
        const float center = 16f;
        HudTheme.Canvas2D canvas = new HudTheme.Canvas2D(size, size);
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float d = Mathf.Abs(x + 0.5f - center) + Mathf.Abs(y + 0.5f - center);
                float alpha = outline
                    ? Mathf.Clamp01(1.4f - Mathf.Abs(d - 11.5f) + 0.5f)
                    : Mathf.Clamp01(12f - d + 0.5f);
                if (alpha > 0.001f)
                {
                    canvas.Set(x, y, new Color(1f, 1f, 1f, alpha));
                }
            }
        }

        return canvas.ToSprite();
    }

    private static Sprite CreateCrest()
    {
        HudTheme.Canvas2D canvas = new HudTheme.Canvas2D(128, 128);
        Color white = Color.white;

        canvas.FillCircle(64, 64, 54, white);
        canvas.EraseCircle(64, 64, 50);
        canvas.FillCircle(64, 64, 46, new Color(1f, 1f, 1f, 0.55f));
        canvas.EraseCircle(64, 64, 45);

        // Hai thanh kiếm bắt chéo.
        canvas.DrawLine(35, 38, 95, 97, 5, white);
        canvas.DrawLine(93, 38, 33, 97, 5, white);
        canvas.DrawLine(34, 46, 44, 36, 4, white);
        canvas.DrawLine(94, 46, 84, 36, 4, white);
        canvas.FillCircle(35, 38, 4, white);
        canvas.FillCircle(93, 38, 4, white);

        return canvas.ToSprite();
    }

    private static Sprite CreateIcon(MenuIconType type)
    {
        HudTheme.Canvas2D canvas = new HudTheme.Canvas2D(48, 48);
        Color white = Color.white;

        switch (type)
        {
            case MenuIconType.Play:
                canvas.FillTriangle(new Vector2(15, 10), new Vector2(15, 38), new Vector2(39, 24), white);
                break;

            case MenuIconType.Continue:
                canvas.FillTriangle(new Vector2(8, 11), new Vector2(8, 37), new Vector2(24, 24), white);
                canvas.FillTriangle(new Vector2(23, 11), new Vector2(23, 37), new Vector2(39, 24), white);
                break;

            case MenuIconType.NewGame:
                canvas.FillCircle(24, 24, 21, white);
                canvas.EraseCircle(24, 24, 18);
                canvas.FillRect(21, 11, 6, 26, white);
                canvas.FillRect(11, 21, 26, 6, white);
                break;

            case MenuIconType.Settings:
                for (int i = 0; i < 8; i++)
                {
                    float angle = i * Mathf.PI / 4f;
                    int x0 = Mathf.RoundToInt(24f + Mathf.Cos(angle) * 12f);
                    int y0 = Mathf.RoundToInt(24f + Mathf.Sin(angle) * 12f);
                    int x1 = Mathf.RoundToInt(24f + Mathf.Cos(angle) * 21f);
                    int y1 = Mathf.RoundToInt(24f + Mathf.Sin(angle) * 21f);
                    canvas.DrawLine(x0, y0, x1, y1, 5, white);
                }

                canvas.FillCircle(24, 24, 14, white);
                canvas.EraseCircle(24, 24, 7);
                break;

            case MenuIconType.Quit:
                canvas.DrawLine(11, 8, 11, 40, 4, white);
                canvas.DrawLine(11, 8, 27, 8, 4, white);
                canvas.DrawLine(11, 40, 27, 40, 4, white);
                canvas.DrawLine(23, 24, 41, 24, 4, white);
                canvas.DrawLine(34, 17, 41, 24, 4, white);
                canvas.DrawLine(41, 24, 34, 31, 4, white);
                break;

            case MenuIconType.Back:
                canvas.DrawLine(9, 24, 37, 24, 4, white);
                canvas.DrawLine(17, 16, 9, 24, 4, white);
                canvas.DrawLine(9, 24, 17, 32, 4, white);
                break;

            case MenuIconType.Speaker:
                canvas.FillPolygon(new[]
                {
                    new Vector2(6, 19), new Vector2(14, 19), new Vector2(25, 9),
                    new Vector2(25, 39), new Vector2(14, 29), new Vector2(6, 29)
                }, white);
                for (int ring = 0; ring < 3; ring++)
                {
                    float radius = 5f + ring * 5f;
                    for (int i = 0; i <= 16; i++)
                    {
                        float angle = Mathf.Lerp(-0.85f, 0.85f, i / 16f);
                        int px = Mathf.RoundToInt(26f + Mathf.Cos(angle) * radius);
                        int py = Mathf.RoundToInt(24f + Mathf.Sin(angle) * radius);
                        canvas.FillCircle(px, py, 1, white);
                    }
                }
                break;

            case MenuIconType.Music:
                canvas.FillCircle(14, 12, 6, white);
                canvas.FillCircle(34, 15, 6, white);
                canvas.DrawLine(19, 13, 19, 36, 3, white);
                canvas.DrawLine(39, 16, 39, 39, 3, white);
                canvas.DrawLine(19, 36, 39, 39, 4, white);
                break;

            case MenuIconType.Fullscreen:
                canvas.DrawLine(9, 28, 9, 39, 4, white);
                canvas.DrawLine(9, 39, 20, 39, 4, white);
                canvas.DrawLine(28, 39, 39, 39, 4, white);
                canvas.DrawLine(39, 39, 39, 28, 4, white);
                canvas.DrawLine(39, 20, 39, 9, 4, white);
                canvas.DrawLine(39, 9, 28, 9, 4, white);
                canvas.DrawLine(20, 9, 9, 9, 4, white);
                canvas.DrawLine(9, 9, 9, 20, 4, white);
                break;

            case MenuIconType.Check:
                canvas.DrawLine(9, 25, 19, 15, 5, white);
                canvas.DrawLine(19, 15, 39, 36, 5, white);
                break;

            case MenuIconType.Restart:
                for (int i = 0; i <= 30; i++)
                {
                    float angle = 0.55f + 4.55f * i / 30f;
                    int px = Mathf.RoundToInt(24f + Mathf.Cos(angle) * 14f);
                    int py = Mathf.RoundToInt(24f + Mathf.Sin(angle) * 14f);
                    canvas.FillCircle(px, py, 2, white);
                }

                canvas.FillTriangle(new Vector2(36f, 14f), new Vector2(25.5f, 15f), new Vector2(29.5f, 6f), white);
                break;
        }

        return canvas.ToSprite();
    }

    private static readonly float[] SkyStops =
    {
        0f, 0.16f, 0.28f, 0.38f, 0.45f, 0.52f, 0.62f, 0.78f, 1f
    };

    private static readonly Color[] SkyColors =
    {
        new Color(0.020f, 0.024f, 0.052f, 1f),
        new Color(0.060f, 0.055f, 0.120f, 1f),
        new Color(0.200f, 0.115f, 0.200f, 1f),
        new Color(0.460f, 0.230f, 0.260f, 1f),
        new Color(0.680f, 0.360f, 0.270f, 1f),
        new Color(0.380f, 0.210f, 0.290f, 1f),
        new Color(0.150f, 0.120f, 0.280f, 1f),
        new Color(0.065f, 0.080f, 0.205f, 1f),
        new Color(0.018f, 0.028f, 0.075f, 1f)
    };

    private static Sprite CreateSkyGradient()
    {
        const int height = 360;
        HudTheme.Canvas2D canvas = new HudTheme.Canvas2D(4, height);
        for (int y = 0; y < height; y++)
        {
            float t = y / (height - 1f);
            int index = 0;
            while (index < SkyStops.Length - 2 && t > SkyStops[index + 1])
            {
                index++;
            }

            float range = Mathf.Max(0.0001f, SkyStops[index + 1] - SkyStops[index]);
            float local = Mathf.Clamp01((t - SkyStops[index]) / range);
            Color color = Color.Lerp(SkyColors[index], SkyColors[index + 1], local);
            color.a = 1f;
            canvas.FillRect(0, y, 4, 1, color);
        }

        return canvas.ToSprite();
    }

    private static Sprite CreateMoon()
    {
        const int size = 192;
        const float center = 96f;
        const float radius = 64f;
        HudTheme.Canvas2D canvas = new HudTheme.Canvas2D(size, size);

        Vector3[] craters =
        {
            new Vector3(74f, 116f, 15f),
            new Vector3(118f, 118f, 11f),
            new Vector3(108f, 82f, 14f),
            new Vector3(84f, 84f, 9f),
            new Vector3(132f, 96f, 8f),
            new Vector3(120f, 64f, 6f)
        };

        Color moonShade = new Color(0.83f, 0.75f, 0.60f, 1f);
        Color moonLight = new Color(0.98f, 0.93f, 0.80f, 1f);
        Color craterColor = new Color(0.62f, 0.54f, 0.43f, 1f);

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = x + 0.5f - center;
                float dy = y + 0.5f - center;
                float dist = Mathf.Sqrt(dx * dx + dy * dy);
                float alpha = Mathf.Clamp01(radius - dist + 0.5f);
                if (alpha <= 0f)
                {
                    continue;
                }

                float light = Mathf.Clamp01(0.68f - (dx * 0.6f + dy * 0.7f) / (radius * 2.2f));
                Color color = Color.Lerp(moonShade, moonLight, light);

                float crater = 0f;
                for (int i = 0; i < craters.Length; i++)
                {
                    float cdx = x + 0.5f - craters[i].x;
                    float cdy = y + 0.5f - craters[i].y;
                    float cd = Mathf.Sqrt(cdx * cdx + cdy * cdy);
                    float ca = Mathf.Clamp01(craters[i].z - cd + 0.5f);
                    if (ca > crater)
                    {
                        crater = ca;
                    }
                }

                if (crater > 0f)
                {
                    color = Color.Lerp(color, craterColor, crater * 0.45f);
                }

                color.a = alpha;
                canvas.Set(x, y, color);
            }
        }

        return canvas.ToSprite();
    }

    private static Sprite CreateFogBand()
    {
        const int width = 256;
        const int height = 64;
        HudTheme.Canvas2D canvas = new HudTheme.Canvas2D(width, height);
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                float dx = Mathf.Abs((x + 0.5f) / width * 2f - 1f);
                float dy = Mathf.Abs((y + 0.5f) / height * 2f - 1f);
                float alpha = Mathf.Pow(Mathf.Clamp01(1f - dx), 1.5f) * Mathf.Pow(Mathf.Clamp01(1f - dy), 1.8f);
                if (alpha > 0.001f)
                {
                    canvas.Set(x, y, new Color(1f, 1f, 1f, alpha));
                }
            }
        }

        return canvas.ToSprite();
    }

    private static Sprite CreateFade(bool top)
    {
        const int height = 64;
        HudTheme.Canvas2D canvas = new HudTheme.Canvas2D(4, height);
        for (int y = 0; y < height; y++)
        {
            float t = y / (height - 1f);
            float alpha = top ? Mathf.Pow(t, 1.8f) : Mathf.Pow(1f - t, 1.8f);
            canvas.Set(0, y, new Color(1f, 1f, 1f, alpha));
            canvas.Set(1, y, new Color(1f, 1f, 1f, alpha));
            canvas.Set(2, y, new Color(1f, 1f, 1f, alpha));
            canvas.Set(3, y, new Color(1f, 1f, 1f, alpha));
        }

        return canvas.ToSprite();
    }

    private static Sprite CreateMountainLayer(int layer)
    {
        const int width = 512;
        const int height = 200;
        HudTheme.Canvas2D canvas = new HudTheme.Canvas2D(width, height);

        Color body;
        Color ridge;
        switch (layer)
        {
            case 0:
                body = new Color(0.125f, 0.135f, 0.255f, 0.95f);
                ridge = new Color(0.19f, 0.20f, 0.34f, 0.95f);
                break;
            case 1:
                body = new Color(0.065f, 0.075f, 0.16f, 1f);
                ridge = new Color(0.10f, 0.11f, 0.22f, 1f);
                break;
            default:
                body = new Color(0.035f, 0.042f, 0.09f, 1f);
                ridge = new Color(0.055f, 0.065f, 0.125f, 1f);
                break;
        }

        for (int x = 0; x < width; x++)
        {
            float hillHeight;
            if (layer == 0)
            {
                hillHeight = 122f + 24f * Mathf.Sin(x * 0.013f + 1.2f)
                    + 13f * Mathf.Sin(x * 0.031f + 0.4f)
                    + 7f * Mathf.Sin(x * 0.071f + 2.1f);
            }
            else if (layer == 1)
            {
                hillHeight = 82f + 22f * Mathf.Sin(x * 0.017f + 2.6f)
                    + 14f * Mathf.Abs(Mathf.Sin(x * 0.045f + 0.9f))
                    + 5f * Mathf.Sin(x * 0.1f + 0.2f);
            }
            else
            {
                hillHeight = 68f + 18f * Mathf.Sin(x * 0.021f + 4.1f)
                    + 8f * Mathf.Sin(x * 0.06f + 1.4f);
            }

            int top = Mathf.Clamp(Mathf.RoundToInt(hillHeight), 2, height - 1);
            canvas.FillRect(x, 0, 1, top, body);
            canvas.Set(x, top - 1, ridge);
            if (layer == 0)
            {
                canvas.Set(x, top - 2, ridge);
            }
        }

        if (layer == 1)
        {
            DrawCastle(canvas);
        }
        else if (layer == 2)
        {
            DrawPines(canvas);
        }

        return canvas.ToSprite();
    }

    private static void DrawCastle(HudTheme.Canvas2D canvas)
    {
        Color body = new Color(0.058f, 0.068f, 0.15f, 1f);
        Color roof = new Color(0.048f, 0.056f, 0.128f, 1f);
        Color window = new Color(1f, 0.80f, 0.38f, 1f);
        Color windowDim = new Color(0.86f, 0.55f, 0.26f, 0.85f);

        canvas.FillRect(356, 52, 104, 34, body);

        canvas.FillRect(366, 52, 22, 84, body);
        canvas.FillTriangle(new Vector2(360, 136), new Vector2(394, 136), new Vector2(377, 166), roof);

        canvas.FillRect(428, 52, 22, 90, body);
        canvas.FillTriangle(new Vector2(422, 142), new Vector2(456, 142), new Vector2(439, 172), roof);

        canvas.FillRect(390, 52, 38, 96, body);
        for (int i = 0; i < 5; i++)
        {
            canvas.FillRect(390 + i * 8, 148, 5, 6, body);
        }

        canvas.FillRect(402, 140, 14, 24, body);
        canvas.FillTriangle(new Vector2(397, 164), new Vector2(421, 164), new Vector2(409, 194), roof);
        canvas.FillRect(408, 194, 2, 5, body);
        canvas.FillTriangle(new Vector2(410, 199), new Vector2(410, 194), new Vector2(420, 196.5f),
            new Color(0.86f, 0.36f, 0.30f, 1f));

        canvas.FillRect(374, 104, 5, 9, window);
        canvas.FillRect(374, 82, 5, 7, windowDim);
        canvas.FillRect(437, 108, 5, 9, window);
        canvas.FillRect(437, 84, 5, 7, windowDim);
        canvas.FillRect(398, 112, 5, 9, window);
        canvas.FillRect(415, 112, 5, 9, window);
        canvas.FillRect(398, 88, 5, 8, windowDim);
        canvas.FillRect(415, 88, 5, 8, windowDim);
        canvas.FillRect(406, 168, 5, 8, window);
    }

    private static void DrawPines(HudTheme.Canvas2D canvas)
    {
        Color pine = new Color(0.028f, 0.034f, 0.072f, 1f);
        for (int i = 0; i < 26; i++)
        {
            float x = i * 20f + 8f + Mathf.Sin(i * 3.7f) * 5f;
            float baseY = 62f + Mathf.Sin(x * 0.021f + 4.1f) * 14f;
            float pineHeight = 42f + Mathf.Sin(i * 1.9f + 0.7f) * 16f;
            canvas.FillTriangle(new Vector2(x - 15f, baseY), new Vector2(x + 15f, baseY),
                new Vector2(x, baseY + pineHeight), pine);
        }
    }

    // ---------------------------------------------------------------
    // UI helpers
    // ---------------------------------------------------------------

    public static void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    public static RectTransform CreateRect(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax,
        Vector2 pivot, Vector2 anchoredPosition, Vector2 size)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);

        RectTransform rect = (RectTransform)go.transform;
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.pivot = pivot;
        rect.anchoredPosition = anchoredPosition;
        rect.sizeDelta = size;
        return rect;
    }

    public static Image CreateImage(string name, Transform parent, Sprite sprite, Color color,
        Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 anchoredPosition, Vector2 size)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        go.transform.SetParent(parent, false);

        RectTransform rect = (RectTransform)go.transform;
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.pivot = pivot;
        rect.anchoredPosition = anchoredPosition;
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

    public static Text CreateText(string name, Transform parent, string content,
        Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 anchoredPosition, Vector2 size,
        int fontSize, TextAnchor alignment, Color color, FontStyle style = FontStyle.Normal,
        bool shadow = true, Color outlineColor = default,
        float shadowDistance = 1.5f, float outlineDistance = 2.5f)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
        go.transform.SetParent(parent, false);

        RectTransform rect = (RectTransform)go.transform;
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.pivot = pivot;
        rect.anchoredPosition = anchoredPosition;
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

        if (shadow)
        {
            Shadow shadowEffect = go.AddComponent<Shadow>();
            shadowEffect.effectColor = new Color(0f, 0f, 0f, 0.62f);
            shadowEffect.effectDistance = new Vector2(shadowDistance, -shadowDistance);
        }

        if (outlineColor.a > 0f)
        {
            Outline outline = go.AddComponent<Outline>();
            outline.effectColor = outlineColor;
            outline.effectDistance = new Vector2(outlineDistance, -outlineDistance);
        }

        return text;
    }

    /// <summary>
    /// Panel dark-fantasy có viền vàng + glow; root trả về đã đặt anchor/pivot theo tham số.
    /// </summary>
    public static RectTransform CreateFramedPanel(string name, Transform parent,
        Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 anchoredPosition, Vector2 size,
        float bodyAlpha, float glowAlpha, out Image body, out Image frame)
    {
        RectTransform root = CreateRect(name, parent, anchorMin, anchorMax, pivot, anchoredPosition, size);

        if (glowAlpha > 0f)
        {
            Image glow = CreateImage("Glow", root, SoftGlow, new Color(Gold.r, Gold.g, Gold.b, glowAlpha),
                Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
            glow.rectTransform.offsetMin = new Vector2(-42f, -32f);
            glow.rectTransform.offsetMax = new Vector2(42f, 32f);
        }

        body = CreateImage("Body", root, HudTheme.RoundedRect, new Color(Panel.r, Panel.g, Panel.b, bodyAlpha),
            Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
        body.type = Image.Type.Sliced;

        CreateImage("Sheen", root, TopFade, new Color(0.45f, 0.56f, 0.88f, 0.10f),
            Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);

        frame = CreateImage("Frame", root, OrnateFrame, GoldDim,
            Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
        frame.type = Image.Type.Sliced;

        return root;
    }

    public static RectTransform CreateDivider(string name, Transform parent, Vector2 anchoredPosition, float width, Color color)
    {
        RectTransform root = CreateRect(name, parent, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f), anchoredPosition, new Vector2(width, 24f));
        float half = width * 0.5f;
        float lineLength = Mathf.Max(0f, half - 26f);

        if (lineLength > 4f)
        {
            Color lineColor = new Color(color.r, color.g, color.b, color.a * 0.7f);
            CreateImage("Line Left", root, HudTheme.Solid, lineColor,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(-(16f + lineLength * 0.5f), 0f), new Vector2(lineLength, 1.6f));
            CreateImage("Line Right", root, HudTheme.Solid, lineColor,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(16f + lineLength * 0.5f, 0f), new Vector2(lineLength, 1.6f));
        }

        Color endColor = new Color(color.r, color.g, color.b, color.a * 0.85f);
        CreateImage("End Left", root, Diamond, endColor,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            new Vector2(-(half - 5f), 0f), new Vector2(8f, 8f));
        CreateImage("End Right", root, Diamond, endColor,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            new Vector2(half - 5f, 0f), new Vector2(8f, 8f));
        CreateImage("Accent Left", root, DiamondOutline, new Color(color.r, color.g, color.b, color.a * 0.8f),
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            new Vector2(-18f, 0f), new Vector2(10f, 10f));
        CreateImage("Accent Right", root, DiamondOutline, new Color(color.r, color.g, color.b, color.a * 0.8f),
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            new Vector2(18f, 0f), new Vector2(10f, 10f));
        CreateImage("Center Diamond", root, Diamond, color,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            Vector2.zero, new Vector2(18f, 18f));
        CreateImage("Center Core", root, Diamond, new Color(1f, 0.97f, 0.82f, 0.9f),
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            Vector2.zero, new Vector2(6f, 6f));

        return root;
    }

    public static Image CreateKeyCap(string key, Transform parent, Vector2 anchorMin, Vector2 anchorMax,
        Vector2 pivot, Vector2 anchoredPosition, float width = 0f)
    {
        float keyWidth = width > 0f ? width : Mathf.Max(34f, 18f + key.Length * 10f);
        Image cap = CreateImage("Key " + key, parent, HudTheme.RoundedRect, new Color(0.09f, 0.10f, 0.16f, 0.96f),
            anchorMin, anchorMax, pivot, anchoredPosition, new Vector2(keyWidth, 28f));
        cap.type = Image.Type.Sliced;
        cap.raycastTarget = false;

        Outline outline = cap.gameObject.AddComponent<Outline>();
        outline.effectColor = new Color(GoldDim.r, GoldDim.g, GoldDim.b, 0.8f);
        outline.effectDistance = new Vector2(1f, -1f);

        CreateText("Key Label", cap.transform, key, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f),
            Vector2.zero, Vector2.zero, 15, TextAnchor.MiddleCenter, Gold, FontStyle.Bold, false);
        return cap;
    }

    /// <summary>
    /// Hàng gợi ý phím kiểu RPG: [W/S] Chọn   [Enter] Xác nhận ...
    /// </summary>
    public static RectTransform CreateKeyHintRow(string name, Transform parent, string[] keys, string[] labels,
        Vector2 anchoredPosition, int fontSize = 17)
    {
        RectTransform row = CreateRect(name, parent, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f), anchoredPosition, new Vector2(0f, 32f));
        float cursor = 0f;
        const float itemSpacing = 26f;

        int count = Mathf.Min(keys.Length, labels.Length);
        for (int i = 0; i < count; i++)
        {
            float keyWidth = Mathf.Max(34f, 18f + keys[i].Length * 10f);
            CreateKeyCap(keys[i], row, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f),
                new Vector2(cursor, 0f), keyWidth);
            cursor += keyWidth + 6f;

            Text label = CreateText("Label", row, labels[i], new Vector2(0f, 0.5f), new Vector2(0f, 0.5f),
                new Vector2(0f, 0.5f), new Vector2(cursor, 0f), new Vector2(10f, 30f),
                fontSize, TextAnchor.MiddleLeft, Muted, FontStyle.Normal, false);
            float labelWidth = label.preferredWidth;
            label.rectTransform.sizeDelta = new Vector2(labelWidth + 4f, 30f);
            cursor += labelWidth + itemSpacing;
        }

        float total = Mathf.Max(0f, cursor - itemSpacing);
        for (int i = 0; i < row.childCount; i++)
        {
            RectTransform child = (RectTransform)row.GetChild(i);
            Vector2 p = child.anchoredPosition;
            p.x -= total * 0.5f;
            child.anchoredPosition = p;
        }

        return row;
    }

    public static void EnsureEventSystem()
    {
        if (EventSystem.current != null)
        {
            return;
        }

        GameObject eventSystemObject = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
        InputSystemUIInputModule module = eventSystemObject.GetComponent<InputSystemUIInputModule>();
        if (module.actionsAsset == null)
        {
            module.AssignDefaultActions();
        }
    }

    public static void AddTrigger(GameObject target, EventTriggerType eventType, UnityAction<BaseEventData> callback)
    {
        EventTrigger trigger = target.GetComponent<EventTrigger>();
        if (trigger == null)
        {
            trigger = target.AddComponent<EventTrigger>();
        }

        EventTrigger.Entry entry = new EventTrigger.Entry { eventID = eventType };
        entry.callback.AddListener(callback);
        trigger.triggers.Add(entry);
    }

    public static void AddHoverTrigger(GameObject target, UnityAction action)
    {
        AddTrigger(target, EventTriggerType.PointerEnter, _ => action?.Invoke());
    }
}

/// <summary>
/// Tham chiếu tới các thành phần của một nút menu RPG (dựng bởi <see cref="MenuTheme"/>).
/// </summary>
[Serializable]
public sealed class MenuOptionVisual
{
    public RectTransform Root;
    public CanvasGroup Group;
    public Image Glow;
    public Image Body;
    public Image Frame;
    public Image Icon;
    public Image Indicator;
    public Image RightMark;
    public Text Label;
    public float Highlight;
}

public static class MenuOptionBuilder
{
    // ---------------------------------------------------------------
    // Option button (Main Menu, Pause Menu)
    // ---------------------------------------------------------------

    public static MenuOptionVisual CreateOption(Transform parent, string name, Vector2 anchoredPosition, Vector2 size,
        string labelText, MenuTheme.MenuIconType iconType, out Button button, int fontSize = 32)
    {
        MenuOptionVisual visual = new MenuOptionVisual();
        RectTransform root = MenuTheme.CreateRect(name, parent, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f), anchoredPosition, size);
        visual.Root = root;
        visual.Group = root.gameObject.AddComponent<CanvasGroup>();
        visual.Group.alpha = 1f;

        visual.Glow = MenuTheme.CreateImage("Glow", root, MenuTheme.SoftGlow, new Color(MenuTheme.Gold.r, MenuTheme.Gold.g, MenuTheme.Gold.b, 0f),
            Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
        visual.Glow.rectTransform.offsetMin = new Vector2(-48f, -30f);
        visual.Glow.rectTransform.offsetMax = new Vector2(48f, 30f);

        visual.Body = MenuTheme.CreateImage("Body", root, HudTheme.RoundedRect, MenuTheme.Panel,
            Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
        visual.Body.type = Image.Type.Sliced;
        visual.Body.raycastTarget = true;

        visual.Frame = MenuTheme.CreateImage("Frame", root, MenuTheme.OrnateFrame, MenuTheme.GoldDim,
            Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
        visual.Frame.type = Image.Type.Sliced;

        float halfWidth = size.x * 0.5f;
        visual.Indicator = MenuTheme.CreateImage("Indicator", root, MenuTheme.Diamond,
            new Color(MenuTheme.GoldBright.r, MenuTheme.GoldBright.g, MenuTheme.GoldBright.b, 0f),
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            new Vector2(-halfWidth + 24f, 0f), new Vector2(16f, 16f));
        visual.RightMark = MenuTheme.CreateImage("Right Mark", root, MenuTheme.DiamondOutline,
            new Color(MenuTheme.GoldDim.r, MenuTheme.GoldDim.g, MenuTheme.GoldDim.b, 0.45f),
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            new Vector2(halfWidth - 26f, 0f), new Vector2(10f, 10f));

        visual.Icon = MenuTheme.CreateImage("Icon", root, MenuTheme.MenuIcon(iconType), MenuTheme.CreamMuted,
            new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f),
            new Vector2(-halfWidth + 56f, 0f), new Vector2(32f, 32f));
        visual.Label = MenuTheme.CreateText("Label", root, labelText,
            new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f),
            new Vector2(-halfWidth + 100f, 0f), new Vector2(size.x - 150f, size.y),
            fontSize, TextAnchor.MiddleLeft, MenuTheme.Cream, FontStyle.Bold);

        button = root.gameObject.AddComponent<Button>();
        button.targetGraphic = visual.Body;
        button.transition = Selectable.Transition.None;
        button.navigation = new Navigation { mode = Navigation.Mode.None };

        ApplyOptionVisual(visual, 0f, 0f);
        return visual;
    }

    public static void ApplyOptionVisual(MenuOptionVisual visual, float highlight, float time)
    {
        if (visual == null || visual.Root == null)
        {
            return;
        }

        float h = Mathf.Clamp01(highlight);
        visual.Highlight = h;
        visual.Root.localScale = Vector3.one * (1f + 0.032f * h);

        visual.Body.color = Color.Lerp(new Color(0.055f, 0.065f, 0.105f, 0.88f), MenuTheme.PanelWarm, h);
        visual.Frame.color = Color.Lerp(new Color(MenuTheme.GoldDim.r, MenuTheme.GoldDim.g, MenuTheme.GoldDim.b, 0.62f),
            MenuTheme.GoldBright, h);

        float pulse = 0.5f + 0.5f * Mathf.Sin(time * 3.2f);
        visual.Glow.color = new Color(MenuTheme.Gold.r, MenuTheme.Gold.g, MenuTheme.Gold.b, h * (0.24f + 0.08f * pulse));

        if (visual.Icon != null)
        {
            visual.Icon.color = Color.Lerp(MenuTheme.CreamMuted, MenuTheme.GoldBright, h);
        }

        if (visual.Label != null)
        {
            visual.Label.color = Color.Lerp(MenuTheme.Cream, new Color(1f, 0.94f, 0.72f, 1f), h);
        }

        if (visual.Indicator != null)
        {
            float bob = Mathf.Sin(time * 5.5f) * 2.6f * h;
            Vector2 position = visual.Indicator.rectTransform.anchoredPosition;
            position.x = -(visual.Root.sizeDelta.x * 0.5f) + 24f + bob;
            visual.Indicator.rectTransform.anchoredPosition = position;
            visual.Indicator.color = new Color(MenuTheme.GoldBright.r, MenuTheme.GoldBright.g, MenuTheme.GoldBright.b, h);
        }

        if (visual.RightMark != null)
        {
            Color color = visual.RightMark.color;
            color.a = 0.35f + 0.45f * h;
            visual.RightMark.color = color;
        }
    }
}
