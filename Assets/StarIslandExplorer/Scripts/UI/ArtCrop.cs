using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Cuts pieces (tiles, pearls) out of composed art with a transparent edge, so a piece can be
/// dragged without dragging the background around it. Results are cached per texture, rect and
/// mask, so rebuilding a round for the next item does not create new textures.
/// </summary>
public static class ArtCrop
{
    /// <summary>Opacity of one pixel, given its position in the crop (y from bottom), the crop size and its color.</summary>
    public delegate float PieceAlpha(float x, float y, int width, int height, Color color);

    static readonly Dictionary<string, Sprite> Cache = new Dictionary<string, Sprite>();

    /// <summary>Crops with anti-aliased rounded corners.</summary>
    public static Sprite[] RoundedPieces(Texture2D source, IList<(Vector2 min, Vector2 max)> rects, float cornerRadiusFraction)
    {
        return Pieces(source, rects, "rounded" + cornerRadiusFraction.ToString("F3"), (x, y, w, h, color) =>
        {
            float r = Mathf.Min(w, h) * cornerRadiusFraction;
            float cx = Mathf.Clamp(x, r, w - r), cy = Mathf.Clamp(y, r, h - r);
            return Mathf.Clamp01(r - Mathf.Sqrt((x - cx) * (x - cx) + (y - cy) * (y - cy)) + .5f);
        });
    }

    /// <summary>Crops with a custom mask. <paramref name="maskId"/> names the mask in the cache.</summary>
    public static Sprite[] Pieces(Texture2D source, IList<(Vector2 min, Vector2 max)> rects, string maskId, PieceAlpha alpha)
    {
        var result = new Sprite[rects.Count];
        if (source == null) return result;
        Texture2D readable = null;
        for (int i = 0; i < rects.Count; i++)
        {
            var (min, max) = rects[i];
            string key = $"{source.GetInstanceID()}:{min.x:F4},{min.y:F4},{max.x:F4},{max.y:F4}:{maskId}";
            if (Cache.TryGetValue(key, out var cached) && cached != null) { result[i] = cached; continue; }
            if (readable == null) readable = source.isReadable ? source : ReadableCopy(source);
            result[i] = Cache[key] = Crop(readable, min, max, alpha);
        }
        if (readable != null && readable != source) Object.Destroy(readable);
        return result;
    }

    /// <summary>GPU copy so pixels can be read even though the art is imported without Read/Write.</summary>
    static Texture2D ReadableCopy(Texture2D src)
    {
        var rt = RenderTexture.GetTemporary(src.width, src.height, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
        Graphics.Blit(src, rt);
        var previous = RenderTexture.active;
        RenderTexture.active = rt;
        var copy = new Texture2D(src.width, src.height, TextureFormat.RGBA32, false);
        copy.ReadPixels(new Rect(0, 0, src.width, src.height), 0, 0);
        copy.Apply();
        RenderTexture.active = previous;
        RenderTexture.ReleaseTemporary(rt);
        return copy;
    }

    static Sprite Crop(Texture2D readable, Vector2 min, Vector2 max, PieceAlpha alpha)
    {
        int x0 = Mathf.RoundToInt(min.x * readable.width);
        int y0 = Mathf.RoundToInt(min.y * readable.height);
        int w = Mathf.Max(1, Mathf.RoundToInt((max.x - min.x) * readable.width));
        int h = Mathf.Max(1, Mathf.RoundToInt((max.y - min.y) * readable.height));
        var px = readable.GetPixels(x0, y0, w, h);
        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                var c = px[y * w + x];
                c.a *= alpha(x + .5f, y + .5f, w, h, c);
                px[y * w + x] = c;
            }
        }
        var tex = new Texture2D(w, h, TextureFormat.RGBA32, false) { name = "ArtCrop", wrapMode = TextureWrapMode.Clamp };
        tex.SetPixels(px);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(.5f, .5f));
    }
}
