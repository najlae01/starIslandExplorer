using UnityEngine;

/// <summary>One short double hop, then removes itself. Add it to a character to show delight.</summary>
public sealed class HappyHop : MonoBehaviour
{
    const float Seconds = .7f, Height = 18f, Hops = 2f;
    float elapsed;

    void Update()
    {
        elapsed += Time.unscaledDeltaTime;
        var rect = (RectTransform)transform;
        if (elapsed >= Seconds)
        {
            rect.anchoredPosition = Vector2.zero;
            Destroy(this);
            return;
        }
        float height = Mathf.Abs(Mathf.Sin(elapsed / Seconds * Hops * Mathf.PI)) * Height;
        rect.anchoredPosition = new Vector2(0f, height);
    }
}
