using System;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// A calm visual timer: a sun that slowly empties. It never ends an item or signals failure, and it
/// only runs while the child can act. The real time taken is saved with the results.
/// </summary>
public sealed class GentleTimer : MonoBehaviour
{
    const float Seconds = 25f; // provisional, until the content partner sets durations

    Image fill;
    Func<bool> isRunning;
    float elapsed;

    public static void Create(UiKit ui, RectTransform stage, Func<bool> isRunning)
    {
        var circle = ShapeSprites.ForToken("circle");
        var back = ui.Art("GentleTimer", stage, circle, new Vector2(.47f, .85f), new Vector2(.53f, .965f));
        back.color = new Color(1f, .96f, .85f, .95f);
        var fill = ui.Art("GentleTimerFill", back.transform, circle, new Vector2(.08f, .08f), new Vector2(.92f, .92f));
        fill.color = new Color(.98f, .68f, .16f);
        fill.type = Image.Type.Filled;
        fill.fillMethod = Image.FillMethod.Radial360;
        fill.fillOrigin = (int)Image.Origin360.Top;

        var timer = back.gameObject.AddComponent<GentleTimer>();
        timer.fill = fill;
        timer.isRunning = isRunning;
    }

    void Update()
    {
        if (!isRunning()) return;
        elapsed += Time.unscaledDeltaTime;
        fill.fillAmount = 1f - Mathf.Clamp01(elapsed / Seconds);
    }
}
