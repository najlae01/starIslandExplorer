using System.Collections.Generic;
using UnityEngine;

/// <summary>White shape sprites drawn in code and tinted per use, from content tokens like "star_yellow".</summary>
public static class ShapeSprites
{
    const int Size = 128;
    static readonly Dictionary<string, Sprite> Cache = new Dictionary<string, Sprite>();

    public static Sprite ForToken(string token)
    {
        string shape = token.Split('_')[0];
        if (Cache.TryGetValue(shape, out var sprite) && sprite != null) return sprite;

        var pixels = new Color32[Size * Size];
        for (int y = 0; y < Size; y++)
            for (int x = 0; x < Size; x++)
            {
                // Centered coordinates from -1 to 1, y up.
                float px = (x + .5f) / Size * 2f - 1f, py = (y + .5f) / Size * 2f - 1f;
                float alpha = Alpha(shape, px, py);
                pixels[y * Size + x] = new Color32(255, 255, 255, (byte)(alpha * 255f));
            }
        var texture = new Texture2D(Size, Size, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
        texture.SetPixels32(pixels);
        texture.Apply();
        sprite = UiKit.SpriteOf(texture);
        Cache[shape] = sprite;
        return sprite;
    }

    public static Color ColorForToken(string token)
    {
        var parts = token.Split('_');
        switch (parts.Length > 1 ? parts[1] : "")
        {
            case "red": return new Color(.90f, .22f, .21f);
            case "blue": return new Color(.12f, .53f, .90f);
            case "yellow": return new Color(.98f, .75f, .10f);
            case "green": return new Color(.26f, .63f, .28f);
            case "purple": return new Color(.61f, .35f, .71f);
            default: return Color.white;
        }
    }

    static float Alpha(string shape, float x, float y)
    {
        float radius = Mathf.Sqrt(x * x + y * y);
        if (shape == "glow") return Mathf.Pow(Mathf.Clamp01(1f - radius), 2f);
        if (shape == "bubble") return Mathf.Max(Mathf.Clamp01((.09f - Mathf.Abs(radius - .85f)) * Size * .5f), radius < .85f ? .16f : 0f);
        return Mathf.Clamp01(Inside(shape, x, y) * Size * .5f);
    }

    // Positive inside the shape, negative outside; roughly the distance to the edge.
    static float Inside(string shape, float x, float y)
    {
        const float Half = .92f;
        switch (shape)
        {
            case "circle":
                return Half - Mathf.Sqrt(x * x + y * y);
            case "square":
                return .8f - Mathf.Max(Mathf.Abs(x), Mathf.Abs(y));
            case "triangle":
                return Mathf.Min(y + .8f, Mathf.Min(.437f * (.95f - y) - .9f * x, .437f * (.95f - y) + .9f * x));
            case "star":
                return Star(x, y);
            case "play":
                return Inside("triangle", y, x);
            case "check":
                return Mathf.Max(Bar(x, y, -.62f, .02f, -.18f, -.45f, .16f), Bar(x, y, -.18f, -.45f, .66f, .52f, .16f));
            case "cross":
                float r2 = .70710678f;
                float barA = Mathf.Min(.17f - Mathf.Abs(x - y) * r2, .78f - Mathf.Abs(x + y) * r2);
                float barB = Mathf.Min(.17f - Mathf.Abs(x + y) * r2, .78f - Mathf.Abs(x - y) * r2);
                return Mathf.Max(barA, barB);
            case "petal":
                return .5f * (1f - Mathf.Sqrt(x * x / .3f + y * y / .85f));
            case "home":
                float roof = Mathf.Min(y - .1f, .739f * (.92f - y) - .673f * Mathf.Abs(x));
                float walls = Mathf.Min(.6f - Mathf.Abs(x), Mathf.Min(y + .85f, .2f - y));
                float door = Mathf.Min(.18f - Mathf.Abs(x), Mathf.Min(y + .95f, -.25f - y));
                return Mathf.Max(roof, Mathf.Min(walls, -door));
            default:
                return -1f;
        }
    }

    // A rounded bar from (ax, ay) to (bx, by), half as thick as given.
    static float Bar(float x, float y, float ax, float ay, float bx, float by, float thickness)
    {
        float dx = bx - ax, dy = by - ay;
        float t = Mathf.Clamp01(((x - ax) * dx + (y - ay) * dy) / (dx * dx + dy * dy));
        float px = ax + dx * t - x, py = ay + dy * t - y;
        return thickness - Mathf.Sqrt(px * px + py * py);
    }

    // A five-pointed star: the radial edge alternates between outer and inner radius.
    static float Star(float x, float y)
    {
        const float Outer = .95f, Inner = .40f, Sector = Mathf.PI / 5f;
        float angle = Mathf.Repeat(Mathf.Atan2(x, y), 2f * Sector);
        float t = Mathf.Abs(angle - Sector) / Sector;
        float edge = 1f / Mathf.Lerp(1f / Inner, 1f / Outer, t);
        return edge - Mathf.Sqrt(x * x + y * y);
    }
}
