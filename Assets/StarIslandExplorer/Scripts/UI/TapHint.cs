using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// A wordless "tap to continue" cue, as in many games: a white dot in a turquoise ring that
/// breathes while turquoise rings ripple out. Turquoise (the frames' gem colour) stands out on the
/// game's warm art; a soft shadow keeps it visible on light parchment. Fades in after
/// <see cref="Init"/>'s delay. Unscaled time.
/// </summary>
public sealed class TapHint : MonoBehaviour
{
    const float RingSeconds = 1.4f, FadeInSeconds = .4f;
    const int Rings = 2;
    static readonly Color Turquoise = new Color(.07f, .66f, .74f);
    static readonly Color Shadow = new Color(.10f, .16f, .22f, .35f);

    RectTransform core;
    readonly Image[] rings = new Image[Rings];
    CanvasGroup group;
    float delay, started;

    public void Init(UiKit ui, float waitSeconds)
    {
        group = gameObject.AddComponent<CanvasGroup>();
        group.alpha = 0f;
        group.blocksRaycasts = false; // the cue is only a picture; the screen takes the tap
        for (int i = 0; i < Rings; i++)
        {
            rings[i] = ui.Art("TapRing", transform, ShapeSprites.ForToken("bubble"), Vector2.zero, Vector2.one);
            rings[i].color = Turquoise;
        }
        var shadow = ui.Art("TapShadow", transform, ShapeSprites.ForToken("circle"), new Vector2(.27f, .25f), new Vector2(.73f, .71f));
        shadow.color = Shadow;
        var rim = ui.Art("TapRim", transform, ShapeSprites.ForToken("circle"), new Vector2(.28f, .28f), new Vector2(.72f, .72f));
        rim.color = Turquoise;
        ui.Art("TapDot", rim.transform, ShapeSprites.ForToken("circle"), new Vector2(.22f, .22f), new Vector2(.78f, .78f)).color = Color.white;
        core = rim.rectTransform;
        delay = waitSeconds;
        started = Time.unscaledTime;
    }

    void Update()
    {
        if (group == null) return;
        float t = Time.unscaledTime - started - delay;
        if (t < 0f) return;
        group.alpha = Mathf.Clamp01(t / FadeInSeconds);

        for (int i = 0; i < Rings; i++)
        {
            float phase = Mathf.Repeat(t / RingSeconds + i / (float)Rings, 1f);
            rings[i].transform.localScale = Vector3.one * Mathf.Lerp(.4f, 1f, phase);
            var c = Turquoise;
            c.a = 1f - phase;
            rings[i].color = c;
        }
        core.localScale = Vector3.one * (1f + Mathf.Sin(t * 4f) * .10f);
    }
}
