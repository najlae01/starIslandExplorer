using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Brings a still story picture to life while Simsim tells that part of the story: a slow camera
/// move (zoom or pan) plus light effects placed on the picture (a lamp that glows or fades,
/// crystals that scatter, twinkles). Positions are fractions of the picture (0..1, y up), so the
/// effects move with the camera. Unscaled time; the motion lasts as long as Simsim's line.
/// </summary>
public sealed class StoryMotion : MonoBehaviour
{
    static readonly Color Lamp = new Color(1f, .90f, .55f);
    static readonly Color Crystal = new Color(.80f, .95f, 1f);

    RectTransform picture;
    UiKit ui;
    float duration, started;
    Vector2 focusFrom, focusTo;
    float zoomFrom = 1f, zoomTo = 1f;
    readonly List<System.Action<float, float>> effects = new List<System.Action<float, float>>();

    /// <summary>Animates <paramref name="target"/> (a picture filling a masked window) for story panel <paramref name="panel"/>.</summary>
    public static void Play(UiKit ui, RectTransform target, int panel, float seconds)
    {
        var motion = target.gameObject.AddComponent<StoryMotion>();
        motion.ui = ui;
        motion.picture = target;
        motion.duration = Mathf.Max(seconds, 6f);
        motion.started = Time.unscaledTime;
        switch (panel)
        {
            case 0: // the lighthouse lit up the sky every night
                motion.Camera(new Vector2(.47f, .62f), new Vector2(.47f, .70f), 1f, 1.14f);
                motion.LampGlow(new Vector2(.47f, .84f), .16f, 0f, .15f, 1f, 1f);
                motion.Twinkles(new Rect(.05f, .70f, .90f, .28f), 9);
                break;
            case 1: // one day its light faded, and the crystals scattered everywhere
                motion.Camera(new Vector2(.62f, .66f), new Vector2(.52f, .55f), 1.14f, 1f);
                motion.LampGlow(new Vector2(.68f, .85f), .16f, 0f, .05f, .35f, 0f);
                motion.Scatter(new Vector2(.68f, .80f), new Rect(.15f, .30f, .80f, .30f), 14, .35f, .75f);
                break;
            case 2: // now Simsim needs your courage to bring the light back
                motion.Camera(new Vector2(.20f, .55f), new Vector2(.80f, .55f), 1.25f, 1.25f);
                motion.LampGlow(new Vector2(.895f, .81f), .10f, .70f, .90f, 1f, 1f);
                break;
            case 4: // Simsim's welcome: a gentle move in toward him
                motion.Camera(new Vector2(.50f, .55f), new Vector2(.50f, .60f), 1f, 1.10f);
                motion.Twinkles(new Rect(.05f, .65f, .90f, .30f), 7);
                break;
            default: // let's start the journey from the oasis
                motion.Camera(new Vector2(.50f, .50f), new Vector2(.66f, .52f), 1f, 1.15f);
                motion.Twinkles(new Rect(.57f, .48f, .36f, .16f), 8);
                break;
        }
    }

    void Camera(Vector2 fromFocus, Vector2 toFocus, float fromZoom, float toZoom)
    {
        focusFrom = fromFocus; focusTo = toFocus; zoomFrom = fromZoom; zoomTo = toZoom;
    }

    // A soft glow whose strength rises from 0 to full between fadeIn and fullAt, then moves
    // toward endStrength by fadeOutEnd (times are fractions of the line).
    void LampGlow(Vector2 at, float size, float fadeIn, float fullAt, float fadeOutEnd, float endStrength)
    {
        var glow = Spot("LampGlow", "glow", at, size, Lamp);
        effects.Add((t, now) =>
        {
            float strength = t < fullAt ? Mathf.InverseLerp(fadeIn, fullAt, t)
                : Mathf.Lerp(1f, endStrength, Mathf.InverseLerp(fullAt, fadeOutEnd, t));
            float pulse = 1f + Mathf.Sin(now * 3f) * .08f;
            glow.rectTransform.localScale = Vector3.one * pulse;
            var c = Lamp; c.a = strength * .95f; glow.color = c;
        });
    }

    void Twinkles(Rect area, int count)
    {
        var random = new System.Random(count * 31 + (int)(area.x * 100));
        for (int i = 0; i < count; i++)
        {
            var at = new Vector2(area.x + (float)random.NextDouble() * area.width, area.y + (float)random.NextDouble() * area.height);
            float phase = (float)random.NextDouble() * 6.28f, speed = 1.5f + (float)random.NextDouble() * 1.5f;
            var star = Spot("Twinkle", "star", at, .018f + (float)random.NextDouble() * .012f, Color.white);
            effects.Add((t, now) =>
            {
                float a = Mathf.Clamp01(Mathf.Sin(now * speed + phase));
                var c = Color.white; c.a = a * .9f; star.color = c;
            });
        }
    }

    // Sparkles leave from one point between start and end (fractions of the line), land across
    // an area, then keep twinkling where they fell.
    void Scatter(Vector2 from, Rect area, int count, float start, float end)
    {
        var random = new System.Random(7);
        for (int i = 0; i < count; i++)
        {
            var to = new Vector2(area.x + (float)random.NextDouble() * area.width, area.y + (float)random.NextDouble() * area.height);
            float leave = Mathf.Lerp(start, end - .15f, (float)random.NextDouble());
            float phase = (float)random.NextDouble() * 6.28f;
            var crystal = Spot("Crystal", "star", from, .03f, Crystal);
            crystal.color = Color.clear;
            var rect = crystal.rectTransform;
            effects.Add((t, now) =>
            {
                if (t < leave) { crystal.color = Color.clear; return; }
                float flight = Mathf.Clamp01((t - leave) / .15f);
                var p = Vector2.Lerp(from, to, Mathf.SmoothStep(0f, 1f, flight));
                p.y += Mathf.Sin(flight * Mathf.PI) * .12f; // a little arc
                rect.anchorMin = rect.anchorMax = p;
                rect.localRotation = Quaternion.Euler(0f, 0f, flight * 360f);
                var c = Crystal; c.a = flight < 1f ? 1f : .55f + .45f * Mathf.Sin(now * 3f + phase); crystal.color = c;
            });
        }
    }

    Image Spot(string name, string shape, Vector2 at, float size, Color color)
    {
        var image = ui.Art(name, picture, ShapeSprites.ForToken(shape), at, at);
        float side = size * ((RectTransform)picture.parent).rect.height;
        image.rectTransform.sizeDelta = new Vector2(side, side);
        image.color = color;
        image.raycastTarget = false;
        return image;
    }

    void Update()
    {
        float now = Time.unscaledTime;
        float t = Mathf.Clamp01((now - started) / duration);
        float eased = Mathf.SmoothStep(0f, 1f, t);

        // Zoom around a point that moves from focusFrom to focusTo: the picture slides so that
        // point stays where it is on screen, which reads as a slow camera move.
        float zoom = Mathf.Lerp(zoomFrom, zoomTo, eased);
        var focus = Vector2.Lerp(focusFrom, focusTo, eased);
        var size = ((RectTransform)picture.parent).rect.size;
        picture.localScale = Vector3.one * zoom;
        var offset = (new Vector2(.5f, .5f) - focus) * (zoom - 1f);
        // Never show past the picture's edges.
        float limit = (zoom - 1f) * .5f;
        offset.x = Mathf.Clamp(offset.x, -limit, limit);
        offset.y = Mathf.Clamp(offset.y, -limit, limit);
        picture.anchoredPosition = Vector2.Scale(offset, size);

        foreach (var effect in effects) effect(t, now);
    }
}
