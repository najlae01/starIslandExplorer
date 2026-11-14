using System;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Not used: the experts decided against timers on screen. Kept in case that changes.
/// The blueprint's gentle time limit: a flower that slowly closes its petals. It never ends an item
/// or signals failure, and it only runs while the child can act. The real time taken is saved with
/// the results.
/// </summary>
public sealed class GentleTimer : MonoBehaviour
{
    const float Seconds = 25f; // provisional, until the lead researcher sets durations

    const int Stages = 4;

    Image current, next;
    Sprite[] stages;
    Func<bool> isRunning;
    float elapsed;

    public static void Create(UiKit ui, RectTransform stage, Func<bool> isRunning)
    {
        var sprites = new Sprite[Stages];
        for (int i = 0; i < Stages; i++) sprites[i] = UiKit.LoadSprite("Art/timer_flower_" + (i + 1));

        var flower = ui.Art("GentleTimer", stage, sprites[0], new Vector2(.46f, .83f), new Vector2(.54f, .98f));
        var timer = flower.gameObject.AddComponent<GentleTimer>();
        timer.current = flower;
        timer.next = ui.Art("GentleTimerNext", flower.transform, sprites[1], Vector2.zero, Vector2.one);
        timer.next.color = Color.clear;
        timer.stages = sprites;
        timer.isRunning = isRunning;
    }

    void Update()
    {
        if (!isRunning()) return;
        elapsed += Time.unscaledDeltaTime;

        // Cross-fades through the stages, so the petals close without a visible jump.
        float progress = Mathf.Clamp01(elapsed / Seconds) * (Stages - 1);
        int stage = Mathf.Min(Mathf.FloorToInt(progress), Stages - 2);
        float blend = progress - stage;
        current.sprite = stages[stage];
        next.sprite = stages[stage + 1];
        current.color = new Color(1f, 1f, 1f, 1f - blend);
        next.color = new Color(1f, 1f, 1f, blend);
    }
}
