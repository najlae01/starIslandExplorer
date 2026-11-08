using UnityEngine;

/// <summary>Gentle "I'm chosen" bounce for a selected option. Removing it restores normal scale.</summary>
public class GentlePulse : MonoBehaviour
{
    public float baseScale = 1.12f;

    void Update()
    {
        float s = baseScale * (1f + .03f * Mathf.Sin(Time.unscaledTime * 4f));
        transform.localScale = new Vector3(s, s, 1f);
    }

    void OnDisable()
    {
        transform.localScale = Vector3.one;
    }
}
