using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// A gentle hint on an answer button: once the child has chosen but not pressed it for a few
/// seconds, the button gives a small pulse, again every few seconds, until it is pressed.
/// Choosing again restarts the wait, so it never pulses while the child is still deciding.
/// </summary>
public sealed class ConfirmNudge : MonoBehaviour
{
    const float WaitSeconds = 4f, EverySeconds = 3f, PulseSeconds = .5f, PulseGrowth = .12f;

    Button button;
    float readySince = -1f;

    public static ConfirmNudge On(Button target)
    {
        var nudge = target.gameObject.AddComponent<ConfirmNudge>();
        nudge.button = target;
        target.onClick.AddListener(() => nudge.SetReady(false));
        return nudge;
    }

    /// <summary>True when the button can be pressed (an answer is chosen); restarts the wait.</summary>
    public void SetReady(bool ready)
    {
        readySince = ready ? Time.unscaledTime : -1f;
        transform.localScale = Vector3.one;
    }

    void Update()
    {
        if (readySince < 0f || (button != null && !button.interactable))
        {
            transform.localScale = Vector3.one;
            return;
        }
        float t = Time.unscaledTime - readySince - WaitSeconds;
        if (t < 0f) return;
        float phase = Mathf.Repeat(t, EverySeconds);
        float growth = phase < PulseSeconds ? Mathf.Sin(phase / PulseSeconds * Mathf.PI) * PulseGrowth : 0f;
        transform.localScale = Vector3.one * (1f + growth);
    }
}
