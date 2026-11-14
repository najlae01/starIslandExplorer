using System;
using System.Collections;
using UnityEngine;

/// <summary>
/// What the child sees after answering: no written message (Simsim says it aloud), and a star
/// that flies to the star jar on success. Built inside the stage, so the next item clears it.
/// An invisible cover blocks taps while it plays. Never shows anything negative.
/// </summary>
public sealed class AnswerFeedback
{
    const float StarRiseSeconds = .22f, StarFlySeconds = .5f;
    const float StarSize = 110f;
    const int StarTexture = 128;
    static readonly Color StarColor = new Color(1f, .84f, .24f);
    static readonly Vector2 StarStart = new Vector2(.5f, .70f);

    static Sprite star;

    readonly UiKit ui;
    readonly RectTransform stage;

    public AnswerFeedback(UiKit ui, RectTransform stage)
    {
        this.ui = ui;
        this.stage = stage;
    }

    /// <summary>A star flying to <paramref name="target"/>; holds at least <paramref name="seconds"/>.</summary>
    public IEnumerator Celebrate(Vector2 target, float seconds, Action starArrived)
    {
        float started = Time.unscaledTime;
        BlockTaps();
        yield return FlyStar(target, starArrived);
        yield return Hold(started, seconds);
    }

    /// <summary>Waits while Simsim encourages the child; nothing is shown.</summary>
    public IEnumerator Encourage(float seconds)
    {
        float started = Time.unscaledTime;
        BlockTaps();
        yield return Hold(started, seconds);
    }

    // The lead researcher asked for no written feedback: Simsim's voice and the star are enough.
    void BlockTaps()
    {
        var cover = ui.Fill("AnswerFeedbackCover", stage, Color.clear, Vector2.zero, Vector2.one);
        cover.raycastTarget = true;
    }

    IEnumerator FlyStar(Vector2 target, Action arrived)
    {
        var image = ui.Art("RewardStar", stage, StarSprite(), StarStart, StarStart, false);
        image.color = StarColor;
        var rect = image.rectTransform;
        rect.sizeDelta = Vector2.one * StarSize;

        for (float t = 0f; t < 1f; t += Time.unscaledDeltaTime / StarRiseSeconds)
        {
            rect.localScale = Vector3.one * Mathf.SmoothStep(0f, 1.15f, t);
            rect.Rotate(0f, 0f, -240f * Time.unscaledDeltaTime);
            yield return null;
        }
        for (float t = 0f; t < 1f; t += Time.unscaledDeltaTime / StarFlySeconds)
        {
            rect.anchorMin = rect.anchorMax = Vector2.Lerp(StarStart, target, Mathf.SmoothStep(0f, 1f, t));
            rect.localScale = Vector3.one * Mathf.Lerp(1.15f, .35f, t);
            rect.Rotate(0f, 0f, -360f * Time.unscaledDeltaTime);
            yield return null;
        }
        image.enabled = false;
        arrived?.Invoke();
    }

    static IEnumerator Hold(float started, float seconds)
    {
        while (Time.unscaledTime - started < seconds) yield return null;
    }

    // A soft eight-pointed white star; Image.color tints it.
    static Sprite StarSprite()
    {
        if (star != null) return star;
        var pixels = new Color32[StarTexture * StarTexture];
        float center = StarTexture * .5f;
        for (int y = 0; y < StarTexture; y++)
            for (int x = 0; x < StarTexture; x++)
            {
                float dx = x + .5f - center, dy = y + .5f - center;
                float spike = Mathf.Pow(Mathf.Abs(Mathf.Cos(Mathf.Atan2(dy, dx) * 4f)), 3f);
                float edge = Mathf.Lerp(center * .42f, center - 2f, spike);
                float alpha = Mathf.Clamp01(edge - Mathf.Sqrt(dx * dx + dy * dy));
                pixels[y * StarTexture + x] = new Color32(255, 255, 255, (byte)(alpha * 255f));
            }
        var texture = new Texture2D(StarTexture, StarTexture, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
        texture.SetPixels32(pixels);
        texture.Apply();
        star = UiKit.SpriteOf(texture);
        return star;
    }
}
