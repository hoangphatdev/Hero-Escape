using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Bảng màu, font và thư viện sprite procedural cho HUD RPG.
/// Tất cả sprite được vẽ bằng code để không phụ thuộc asset ngoài.
/// </summary>
public static class HudTheme
{
    public static readonly Color Background = new Color(0.035f, 0.04f, 0.065f, 0.92f);
    public static readonly Color Panel = new Color(0.065f, 0.075f, 0.11f, 0.95f);
    public static readonly Color PanelLight = new Color(0.10f, 0.115f, 0.16f, 0.96f);
    public static readonly Color PanelInset = new Color(0.025f, 0.03f, 0.05f, 0.9f);
    public static readonly Color Gold = new Color(0.95f, 0.78f, 0.38f, 1f);
    public static readonly Color GoldDim = new Color(0.62f, 0.50f, 0.24f, 0.85f);
    public static readonly Color TextPrimary = new Color(0.96f, 0.94f, 0.88f, 1f);
    public static readonly Color TextMuted = new Color(0.62f, 0.65f, 0.72f, 1f);
    public static readonly Color Health = new Color(0.82f, 0.16f, 0.18f, 1f);
    public static readonly Color HealthLight = new Color(0.98f, 0.38f, 0.32f, 1f);
    public static readonly Color HealthChip = new Color(1f, 0.82f, 0.45f, 0.85f);
    public static readonly Color Danger = new Color(1f, 0.2f, 0.16f, 1f);
    public static readonly Color Coin = new Color(1f, 0.82f, 0.3f, 1f);
    public static readonly Color Shield = new Color(0.45f, 0.65f, 1f, 1f);

    public static readonly Color[] SkillColors =
    {
        new Color(0.98f, 0.78f, 0.34f, 1f),
        new Color(0.35f, 0.78f, 1f, 1f),
        new Color(1f, 0.52f, 0.26f, 1f),
        new Color(0.6f, 0.92f, 0.48f, 1f),
        new Color(0.95f, 0.38f, 0.3f, 1f),
        new Color(0.55f, 0.68f, 1f, 1f)
    };

    private static Font _font;
    private static readonly Dictionary<string, Sprite> Sprites = new Dictionary<string, Sprite>();

    public static Font Font
    {
        get
        {
            if (_font == null)
            {
                _font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            }

            return _font;
        }
    }

    // Domain reload đang tắt: xoá cache mỗi lần vào Play để không giữ texture đã hủy.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetCache()
    {
        Sprites.Clear();
        _font = null;
    }

    public static Sprite Solid
    {
        get
        {
            const string key = "solid";
            if (!Sprites.TryGetValue(key, out Sprite sprite))
            {
                Canvas2D canvas = new Canvas2D(4, 4);
                canvas.FillRect(0, 0, 4, 4, Color.white);
                sprite = canvas.ToSprite();
                Sprites[key] = sprite;
            }

            return sprite;
        }
    }

    public static Sprite RoundedRect
    {
        get
        {
            const string key = "rounded";
            if (!Sprites.TryGetValue(key, out Sprite sprite))
            {
                Canvas2D canvas = new Canvas2D(64, 64);
                canvas.FillRoundedRect(0, 0, 64, 64, 16, Color.white);
                sprite = canvas.ToSprite(new Vector4(18, 18, 18, 18));
                Sprites[key] = sprite;
            }

            return sprite;
        }
    }

    public static Sprite Circle
    {
        get
        {
            const string key = "circle";
            if (!Sprites.TryGetValue(key, out Sprite sprite))
            {
                Canvas2D canvas = new Canvas2D(64, 64);
                canvas.FillCircle(32, 32, 31, Color.white);
                sprite = canvas.ToSprite();
                Sprites[key] = sprite;
            }

            return sprite;
        }
    }

    public static Sprite Ring
    {
        get
        {
            const string key = "ring";
            if (!Sprites.TryGetValue(key, out Sprite sprite))
            {
                Canvas2D canvas = new Canvas2D(64, 64);
                canvas.FillCircle(32, 32, 31, Color.white);
                canvas.EraseCircle(32, 32, 26);
                sprite = canvas.ToSprite();
                Sprites[key] = sprite;
            }

            return sprite;
        }
    }

    public static Sprite Vignette
    {
        get
        {
            const string key = "vignette";
            if (!Sprites.TryGetValue(key, out Sprite sprite))
            {
                const int size = 256;
                Canvas2D canvas = new Canvas2D(size, size);
                Vector2 center = new Vector2(size / 2f, size / 2f);
                float half = size / 2f;

                for (int y = 0; y < size; y++)
                {
                    for (int x = 0; x < size; x++)
                    {
                        float distance = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), center) / half;
                        float alpha = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.5f, 1f, distance)) * 0.9f;
                        canvas.Set(x, y, new Color(1f, 1f, 1f, alpha));
                    }
                }

                sprite = canvas.ToSprite();
                Sprites[key] = sprite;
            }

            return sprite;
        }
    }

    public static Sprite VerticalFade
    {
        get
        {
            const string key = "vfade";
            if (!Sprites.TryGetValue(key, out Sprite sprite))
            {
                const int height = 64;
                Canvas2D canvas = new Canvas2D(4, height);
                for (int y = 0; y < height; y++)
                {
                    float t = y / (height - 1f);
                    Color color = new Color(1f, 1f, 1f, Mathf.Lerp(0.35f, 0f, t));
                    canvas.FillRect(0, y, 4, 1, color);
                }

                sprite = canvas.ToSprite();
                Sprites[key] = sprite;
            }

            return sprite;
        }
    }

    public static Sprite SkillIcon(int index)
    {
        string key = "skill_" + index;
        if (Sprites.TryGetValue(key, out Sprite sprite))
        {
            return sprite;
        }

        Canvas2D canvas = new Canvas2D(64, 64);
        switch (index)
        {
            case 0: // chém
                canvas.DrawLine(14, 50, 50, 14, 5, Color.white);
                canvas.DrawLine(18, 52, 52, 18, 2, new Color(1f, 1f, 1f, 0.6f));
                canvas.FillCircle(50, 14, 3, Color.white);
                canvas.FillCircle(20, 44, 2, new Color(1f, 1f, 1f, 0.7f));
                break;

            case 1: // lướt
                canvas.DrawChevron(18, 32, 14, 6, Color.white);
                canvas.DrawChevron(32, 32, 14, 6, new Color(1f, 1f, 1f, 0.8f));
                canvas.DrawChevron(46, 32, 14, 6, new Color(1f, 1f, 1f, 0.55f));
                break;

            case 2: // nổ
                canvas.FillCircle(32, 32, 9, Color.white);
                for (int i = 0; i < 8; i++)
                {
                    float angle = i * Mathf.PI / 4f;
                    int x = Mathf.RoundToInt(32 + Mathf.Cos(angle) * 22f);
                    int y = Mathf.RoundToInt(32 + Mathf.Sin(angle) * 22f);
                    canvas.DrawLine(32, 32, x, y, 3, Color.white);
                }
                break;

            case 3: // kiếm khí
                canvas.FillTriangle(new Vector2(18, 18), new Vector2(18, 46), new Vector2(50, 32), Color.white);
                canvas.DrawLine(8, 26, 22, 26, 3, new Color(1f, 1f, 1f, 0.7f));
                canvas.DrawLine(8, 38, 22, 38, 3, new Color(1f, 1f, 1f, 0.5f));
                break;

            case 4: // vùng lửa
                canvas.FillCircle(32, 26, 14, Color.white);
                canvas.FillTriangle(new Vector2(20, 30), new Vector2(32, 56), new Vector2(44, 30), Color.white);
                canvas.EraseCircle(32, 25, 8);
                canvas.FillCircle(32, 30, 5, Color.white);
                break;

            case 5: // khiên
                Vector2[] shield =
                {
                    new Vector2(32, 56), new Vector2(52, 46), new Vector2(48, 24),
                    new Vector2(32, 8), new Vector2(16, 24), new Vector2(12, 46)
                };
                canvas.FillPolygon(shield, Color.white);
                canvas.ErasePolygon(new[]
                {
                    new Vector2(32, 49), new Vector2(45, 42), new Vector2(42, 25),
                    new Vector2(32, 15), new Vector2(22, 25), new Vector2(19, 42)
                });
                canvas.DrawLine(32, 18, 32, 46, 3, Color.white);
                break;
        }

        sprite = canvas.ToSprite();
        Sprites[key] = sprite;
        return sprite;
    }

    public static Sprite CoinIcon
    {
        get
        {
            const string key = "coin";
            if (!Sprites.TryGetValue(key, out Sprite sprite))
            {
                Canvas2D canvas = new Canvas2D(32, 32);
                canvas.FillCircle(16, 16, 13, Color.white);
                canvas.EraseCircle(16, 16, 9);
                canvas.FillRect(14, 9, 4, 14, Color.white);
                canvas.FillCircle(12, 22, 2, new Color(1f, 1f, 1f, 0.6f));
                sprite = canvas.ToSprite();
                Sprites[key] = sprite;
            }

            return sprite;
        }
    }

    public static Sprite KeyIcon
    {
        get
        {
            const string key = "key";
            if (!Sprites.TryGetValue(key, out Sprite sprite))
            {
                Canvas2D canvas = new Canvas2D(32, 32);
                canvas.FillCircle(10, 22, 7, Color.white);
                canvas.EraseCircle(10, 22, 3);
                canvas.FillRect(12, 13, 4, 12, Color.white);
                canvas.FillRect(16, 13, 6, 3, Color.white);
                canvas.FillRect(16, 18, 5, 3, Color.white);
                canvas.FillRect(16, 23, 4, 3, Color.white);
                sprite = canvas.ToSprite();
                Sprites[key] = sprite;
            }

            return sprite;
        }
    }

    public static Sprite HeartIcon
    {
        get
        {
            const string key = "heart";
            if (!Sprites.TryGetValue(key, out Sprite sprite))
            {
                Canvas2D canvas = new Canvas2D(32, 32);
                canvas.FillCircle(10, 20, 6, Color.white);
                canvas.FillCircle(22, 20, 6, Color.white);
                canvas.FillTriangle(new Vector2(5, 19), new Vector2(27, 19), new Vector2(16, 5), Color.white);
                sprite = canvas.ToSprite();
                Sprites[key] = sprite;
            }

            return sprite;
        }
    }

    public static Sprite HelmetIcon
    {
        get
        {
            const string key = "helmet";
            if (!Sprites.TryGetValue(key, out Sprite sprite))
            {
                Canvas2D canvas = new Canvas2D(64, 64);
                canvas.FillCircle(32, 30, 18, Color.white);
                canvas.FillRect(12, 30, 40, 8, Color.white);
                canvas.FillTriangle(new Vector2(32, 24), new Vector2(8, 54), new Vector2(18, 56), Color.white);
                canvas.FillTriangle(new Vector2(32, 24), new Vector2(56, 54), new Vector2(46, 56), Color.white);
                canvas.FillRect(24, 38, 16, 10, Color.white);
                canvas.EraseRect(26, 26, 12, 4);
                sprite = canvas.ToSprite();
                Sprites[key] = sprite;
            }

            return sprite;
        }
    }

    private class Canvas2D
    {
        private readonly int _width;
        private readonly int _height;
        private readonly Color[] _pixels;

        public Canvas2D(int width, int height)
        {
            _width = width;
            _height = height;
            _pixels = new Color[width * height];
            for (int i = 0; i < _pixels.Length; i++)
            {
                _pixels[i] = Color.clear;
            }
        }

        public void Set(int x, int y, Color color)
        {
            if (x < 0 || y < 0 || x >= _width || y >= _height)
            {
                return;
            }

            _pixels[y * _width + x] = color;
        }

        public void Blend(int x, int y, Color color)
        {
            if (x < 0 || y < 0 || x >= _width || y >= _height || color.a <= 0f)
            {
                return;
            }

            Color existing = _pixels[y * _width + x];
            float alpha = color.a + existing.a * (1f - color.a);
            if (alpha <= 0f)
            {
                _pixels[y * _width + x] = Color.clear;
                return;
            }

            Color result = (color * color.a + existing * existing.a * (1f - color.a)) / alpha;
            result.a = alpha;
            _pixels[y * _width + x] = result;
        }

        public void FillRect(int x, int y, int width, int height, Color color)
        {
            for (int yy = y; yy < y + height; yy++)
            {
                for (int xx = x; xx < x + width; xx++)
                {
                    Blend(xx, yy, color);
                }
            }
        }

        public void EraseRect(int x, int y, int width, int height)
        {
            for (int yy = y; yy < y + height; yy++)
            {
                for (int xx = x; xx < x + width; xx++)
                {
                    if (xx >= 0 && yy >= 0 && xx < _width && yy < _height)
                    {
                        _pixels[yy * _width + xx] = Color.clear;
                    }
                }
            }
        }

        public void FillCircle(int centerX, int centerY, int radius, Color color)
        {
            for (int y = centerY - radius; y <= centerY + radius; y++)
            {
                for (int x = centerX - radius; x <= centerX + radius; x++)
                {
                    float distance = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f),
                        new Vector2(centerX + 0.5f, centerY + 0.5f));
                    float alpha = Mathf.Clamp01(radius + 0.5f - distance);
                    if (alpha > 0f)
                    {
                        Blend(x, y, new Color(color.r, color.g, color.b, color.a * alpha));
                    }
                }
            }
        }

        public void EraseCircle(int centerX, int centerY, int radius)
        {
            for (int y = centerY - radius; y <= centerY + radius; y++)
            {
                for (int x = centerX - radius; x <= centerX + radius; x++)
                {
                    if (Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f),
                        new Vector2(centerX + 0.5f, centerY + 0.5f)) <= radius)
                    {
                        if (x >= 0 && y >= 0 && x < _width && y < _height)
                        {
                            _pixels[y * _width + x] = Color.clear;
                        }
                    }
                }
            }
        }

        public void FillRoundedRect(int x, int y, int width, int height, int radius, Color color)
        {
            for (int yy = y; yy < y + height; yy++)
            {
                for (int xx = x; xx < x + width; xx++)
                {
                    float dx = Mathf.Max(0f, Mathf.Max(x + radius - xx, xx - (x + width - radius - 1)));
                    float dy = Mathf.Max(0f, Mathf.Max(y + radius - yy, yy - (y + height - radius - 1)));
                    float distance = Mathf.Sqrt(dx * dx + dy * dy);
                    float alpha = Mathf.Clamp01(radius + 0.5f - distance);
                    if (alpha > 0f)
                    {
                        Blend(xx, yy, new Color(color.r, color.g, color.b, color.a * alpha));
                    }
                }
            }
        }

        public void DrawLine(int x0, int y0, int x1, int y1, int thickness, Color color)
        {
            int steps = Mathf.Max(Mathf.Abs(x1 - x0), Mathf.Abs(y1 - y0)) * 2;
            for (int i = 0; i <= steps; i++)
            {
                float t = steps == 0 ? 0f : i / (float)steps;
                float x = Mathf.Lerp(x0, x1, t);
                float y = Mathf.Lerp(y0, y1, t);
                FillCircle(Mathf.RoundToInt(x), Mathf.RoundToInt(y), Mathf.Max(1, thickness / 2), color);
            }
        }

        public void DrawChevron(int x, int y, int size, int thickness, Color color)
        {
            DrawLine(x - size / 2, y + size / 2, x + size / 2, y, thickness, color);
            DrawLine(x + size / 2, y, x - size / 2, y - size / 2, thickness, color);
        }

        public void FillTriangle(Vector2 a, Vector2 b, Vector2 c, Color color)
        {
            int minX = Mathf.FloorToInt(Mathf.Min(a.x, Mathf.Min(b.x, c.x)));
            int maxX = Mathf.CeilToInt(Mathf.Max(a.x, Mathf.Max(b.x, c.x)));
            int minY = Mathf.FloorToInt(Mathf.Min(a.y, Mathf.Min(b.y, c.y)));
            int maxY = Mathf.CeilToInt(Mathf.Max(a.y, Mathf.Max(b.y, c.y)));

            for (int y = minY; y <= maxY; y++)
            {
                for (int x = minX; x <= maxX; x++)
                {
                    Vector2 p = new Vector2(x + 0.5f, y + 0.5f);
                    if (InsideTriangle(p, a, b, c))
                    {
                        Blend(x, y, color);
                    }
                }
            }
        }

        public void FillPolygon(Vector2[] points, Color color)
        {
            float minX = float.MaxValue, maxX = float.MinValue, minY = float.MaxValue, maxY = float.MinValue;
            foreach (Vector2 point in points)
            {
                minX = Mathf.Min(minX, point.x);
                maxX = Mathf.Max(maxX, point.x);
                minY = Mathf.Min(minY, point.y);
                maxY = Mathf.Max(maxY, point.y);
            }

            for (int y = Mathf.FloorToInt(minY); y <= Mathf.CeilToInt(maxY); y++)
            {
                for (int x = Mathf.FloorToInt(minX); x <= Mathf.CeilToInt(maxX); x++)
                {
                    if (InsidePolygon(new Vector2(x + 0.5f, y + 0.5f), points))
                    {
                        Blend(x, y, color);
                    }
                }
            }
        }

        public void ErasePolygon(Vector2[] points)
        {
            float minX = float.MaxValue, maxX = float.MinValue, minY = float.MaxValue, maxY = float.MinValue;
            foreach (Vector2 point in points)
            {
                minX = Mathf.Min(minX, point.x);
                maxX = Mathf.Max(maxX, point.x);
                minY = Mathf.Min(minY, point.y);
                maxY = Mathf.Max(maxY, point.y);
            }

            for (int y = Mathf.FloorToInt(minY); y <= Mathf.CeilToInt(maxY); y++)
            {
                for (int x = Mathf.FloorToInt(minX); x <= Mathf.CeilToInt(maxX); x++)
                {
                    if (x >= 0 && y >= 0 && x < _width && y < _height &&
                        InsidePolygon(new Vector2(x + 0.5f, y + 0.5f), points))
                    {
                        _pixels[y * _width + x] = Color.clear;
                    }
                }
            }
        }

        private static bool InsideTriangle(Vector2 p, Vector2 a, Vector2 b, Vector2 c)
        {
            float d1 = Sign(p, a, b);
            float d2 = Sign(p, b, c);
            float d3 = Sign(p, c, a);
            bool hasNegative = d1 < 0f || d2 < 0f || d3 < 0f;
            bool hasPositive = d1 > 0f || d2 > 0f || d3 > 0f;
            return !(hasNegative && hasPositive);
        }

        private static float Sign(Vector2 p1, Vector2 p2, Vector2 p3)
        {
            return (p1.x - p3.x) * (p2.y - p3.y) - (p2.x - p3.x) * (p1.y - p3.y);
        }

        private static bool InsidePolygon(Vector2 p, Vector2[] points)
        {
            bool inside = false;
            for (int i = 0, j = points.Length - 1; i < points.Length; j = i++)
            {
                if ((points[i].y > p.y) != (points[j].y > p.y) &&
                    p.x < (points[j].x - points[i].x) * (p.y - points[i].y) / (points[j].y - points[i].y) + points[i].x)
                {
                    inside = !inside;
                }
            }

            return inside;
        }

        public Sprite ToSprite(Vector4 border = default)
        {
            Texture2D texture = new Texture2D(_width, _height, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp,
                hideFlags = HideFlags.HideAndDontSave
            };

            texture.SetPixels(_pixels);
            texture.Apply();

            return Sprite.Create(texture, new Rect(0, 0, _width, _height), new Vector2(0.5f, 0.5f),
                100f, 0, SpriteMeshType.FullRect, border);
        }
    }
}
