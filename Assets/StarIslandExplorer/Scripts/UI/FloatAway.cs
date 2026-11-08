using UnityEngine;
using UnityEngine.UI;

/// <summary>A short-lived decoration that drifts, spins, grows and fades, then removes itself.</summary>
public sealed class FloatAway : MonoBehaviour
{
    public Vector2 velocity;
    public float spin, seconds = 1f, growth;

    Image image;
    RectTransform rect;
    Color startColor;
    float elapsed;

    void Start()
    {
        image = GetComponent<Image>();
        rect = (RectTransform)transform;
        startColor = image.color;
    }

    void Update()
    {
        float dt = Time.unscaledDeltaTime;
        elapsed += dt;
        if (elapsed >= seconds)
        {
            Destroy(gameObject);
            return;
        }
        rect.anchorMin += velocity * dt;
        rect.anchorMax += velocity * dt;
        rect.Rotate(0f, 0f, spin * dt);
        rect.localScale += Vector3.one * (growth * dt);
        var color = startColor;
        color.a *= 1f - elapsed / seconds;
        image.color = color;
    }
}
