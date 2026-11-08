using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>Quick squash while a control is held, so every tap visibly registers.</summary>
public class PressSquash : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    /// <summary>What to squash. Defaults to this object; invisible hit areas point it at the art they cover.</summary>
    public Transform target;

    const float SquashAmount = .08f;
    const float Speed = 12f;
    float amount;
    bool held;
    UnityEngine.UI.Selectable control;

    void Awake()
    {
        if (target == null) target = transform;
        control = GetComponent<UnityEngine.UI.Selectable>();
    }

    // A disabled control does not react, so it never looks pressable.
    public void OnPointerDown(PointerEventData e) { held = control == null || control.IsInteractable(); }
    public void OnPointerUp(PointerEventData e) { held = false; }
    public void OnPointerExit(PointerEventData e) { held = false; }

    void Update()
    {
        amount = Mathf.MoveTowards(amount, held ? 1f : 0f, Time.unscaledDeltaTime * Speed);
        // A selected (pulsing) target owns its own scale.
        if (target == null || target.GetComponent<GentlePulse>() != null) return;
        float s = 1f - SquashAmount * amount;
        target.localScale = new Vector3(s, s, 1f);
    }
}
