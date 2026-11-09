using System;
using UnityEngine;

/// <summary>
/// Round 4's glowing butterfly: glides from symbol to symbol on its own, in reading order. It only
/// moves while the child can act, and taps pass straight through it.
/// </summary>
public sealed class ButterflyPointer : MonoBehaviour
{
    const string ArtFile = "Art/round4_butterfly_pointer";
    const float Size = 64f, SecondsPerStop = 1.6f, GlideShare = .5f, FlapSpeed = 5f, FlapAmount = .12f;

    Vector2[] stops;
    Func<bool> isRunning;
    RectTransform rect;
    float elapsed;

    public static void Create(UiKit ui, RectTransform stage, Vector2[] stops, Func<bool> isRunning)
    {
        var image = ui.Art("ButterflyPointer", stage, ArtFile, stops[0], stops[0]);
        image.rectTransform.sizeDelta = Vector2.one * Size;
        var pointer = image.gameObject.AddComponent<ButterflyPointer>();
        pointer.stops = stops;
        pointer.isRunning = isRunning;
        pointer.rect = image.rectTransform;
    }

    void Update()
    {
        if (!isRunning()) return;
        elapsed += Time.unscaledDeltaTime;

        // Rests on a symbol, then glides to the next one during the last part of each stop.
        int from = Mathf.FloorToInt(elapsed / SecondsPerStop) % stops.Length;
        float t = Mathf.Repeat(elapsed, SecondsPerStop) / SecondsPerStop;
        float glide = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(1f - GlideShare, 1f, t));
        rect.anchorMin = rect.anchorMax = Vector2.Lerp(stops[from], stops[(from + 1) % stops.Length], glide);
        rect.localScale = new Vector3(1f + Mathf.Sin(elapsed * FlapSpeed) * FlapAmount, 1f, 1f);
    }
}
