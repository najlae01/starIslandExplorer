using UnityEngine;
using UnityEngine.UI;

/// <summary>A framed progress bar: a rounded fill inside the frame art's channel, with no text.</summary>
public sealed class FillBar : MonoBehaviour
{
    const float GrowPerSecond = 1f;
    const int PillWidth = 870, PillHeight = 100;

    static Sprite pill;

    Image fill;
    float target;

    /// <param name="channelMin">Inner channel of the frame art, normalized (x from left, y from bottom).</param>
    public static FillBar Create(UiKit ui, Transform area, string frameArt, Vector2 channelMin, Vector2 channelMax, Color color, Image.OriginHorizontal fillsFrom)
    {
        var frame = ui.Art("BarFrame", area, frameArt, Vector2.zero, Vector2.one, false);
        if (frame.sprite != null)
        {
            // The rect matches the art exactly, so the channel fractions hold on every screen shape.
            var fitter = frame.gameObject.AddComponent<AspectRatioFitter>();
            fitter.aspectMode = AspectRatioFitter.AspectMode.FitInParent;
            fitter.aspectRatio = frame.sprite.rect.width / frame.sprite.rect.height;
        }

        var image = ui.Art("BarFill", frame.transform, PillSprite(), channelMin, channelMax, false);
        image.color = color;
        image.type = Image.Type.Filled;
        image.fillMethod = Image.FillMethod.Horizontal;
        image.fillOrigin = (int)fillsFrom;
        image.fillAmount = 0f;

        var bar = frame.gameObject.AddComponent<FillBar>();
        bar.fill = image;
        return bar;
    }

    /// <summary>Grows smoothly to <paramref name="fraction"/>; a smaller value (a new round) applies at once.</summary>
    public void Show(float fraction)
    {
        target = Mathf.Clamp01(fraction);
        if (target < fill.fillAmount) fill.fillAmount = target;
    }

    void Update()
    {
        if (fill.fillAmount < target)
            fill.fillAmount = Mathf.MoveTowards(fill.fillAmount, target, Time.unscaledDeltaTime * GrowPerSecond);
    }

    // A white pill, slightly darker toward the bottom; Image.color tints it.
    static Sprite PillSprite()
    {
        if (pill != null) return pill;
        var pixels = new Color32[PillWidth * PillHeight];
        float radius = PillHeight * .5f;
        for (int y = 0; y < PillHeight; y++)
        {
            float shade = Mathf.Lerp(.78f, 1f, (float)y / (PillHeight - 1));
            byte value = (byte)(shade * 255f);
            for (int x = 0; x < PillWidth; x++)
            {
                float dx = Mathf.Max(Mathf.Abs(x + .5f - PillWidth * .5f) - (PillWidth * .5f - radius), 0f);
                float dy = y + .5f - radius;
                float alpha = Mathf.Clamp01(radius - Mathf.Sqrt(dx * dx + dy * dy));
                pixels[y * PillWidth + x] = new Color32(value, value, value, (byte)(alpha * 255f));
            }
        }
        var texture = new Texture2D(PillWidth, PillHeight, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
        texture.SetPixels32(pixels);
        texture.Apply();
        pill = UiKit.SpriteOf(texture);
        return pill;
    }
}
