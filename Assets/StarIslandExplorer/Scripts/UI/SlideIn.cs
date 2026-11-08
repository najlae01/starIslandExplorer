using UnityEngine;

/// <summary>Glides in from the right side, then gives one happy hop and removes itself.</summary>
public sealed class SlideIn : MonoBehaviour
{
    const float Seconds = .6f, Distance = 1000f;
    float elapsed;

    void Update()
    {
        elapsed += Time.unscaledDeltaTime;
        float t = Mathf.Clamp01(elapsed / Seconds);
        float remaining = 1f - t;
        ((RectTransform)transform).anchoredPosition = new Vector2(remaining * remaining * remaining * Distance, 0f);
        if (t < 1f) return;
        gameObject.AddComponent<HappyHop>();
        Destroy(this);
    }
}
