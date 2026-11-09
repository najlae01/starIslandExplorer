using UnityEngine;

/// <summary>Walks a UI element along a list of normalized points once, then removes itself.</summary>
public sealed class PathWalker : MonoBehaviour
{
    const float Seconds = 2.6f, StepsPerSecond = 3f, StepHeight = .012f;

    RectTransform rect;
    Vector2[] points;
    Vector2 halfSize;
    float length, elapsed;

    public void Init(Vector2[] path, Vector2 half)
    {
        rect = (RectTransform)transform;
        points = path;
        halfSize = half;
        for (int i = 1; i < points.Length; i++) length += Vector2.Distance(points[i - 1], points[i]);
        PlaceAt(points[0], 0f);
    }

    void Update()
    {
        elapsed += Time.unscaledDeltaTime;
        float t = Mathf.Clamp01(elapsed / Seconds);
        PlaceAt(PointAt(Mathf.SmoothStep(0f, 1f, t) * length), t < 1f ? Mathf.Abs(Mathf.Sin(elapsed * StepsPerSecond * Mathf.PI)) * StepHeight : 0f);
        if (t >= 1f) Destroy(this);
    }

    Vector2 PointAt(float distance)
    {
        for (int i = 1; i < points.Length; i++)
        {
            float leg = Vector2.Distance(points[i - 1], points[i]);
            if (distance <= leg) return Vector2.Lerp(points[i - 1], points[i], leg > 0f ? distance / leg : 1f);
            distance -= leg;
        }
        return points[points.Length - 1];
    }

    void PlaceAt(Vector2 center, float lift)
    {
        center.y += lift;
        UiKit.Place(rect, center - halfSize, center + halfSize);
    }
}
