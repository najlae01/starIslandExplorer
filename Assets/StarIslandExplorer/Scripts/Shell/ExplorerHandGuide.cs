using UnityEngine;

/// <summary>
/// The explorer's pointing hand at the bottom of the screen. It slides horizontally to point at
/// whatever a round tells it to (the tile being dragged, the creature last touched) and glides back
/// to rest. Any round can use it through <see cref="Active"/>.
/// </summary>
public class ExplorerHandGuide : MonoBehaviour
{
    public static ExplorerHandGuide Active { get; private set; }

    // Horizontal placement, as a fraction of the screen width.
    const float RestX = .02f;
    const float HandWidth = .24f;
    const float MaxX = .72f;
    // How far left of the target the hand's left edge sits, so the fingertip lands on it.
    const float FingertipOffset = .20f;
    // Vertical placement (fraction of screen height). Shift both together to move the hand up/down.
    const float HandBottom = -.075f;
    const float HandTop = .205f;
    // Screen widths per second.
    const float SlideSpeed = 2.5f;

    RectTransform screen;
    RectTransform hand;
    float currentX = RestX;
    float targetX = RestX;

    public void Init(RectTransform screenRect, RectTransform handRect)
    {
        screen = screenRect;
        hand = handRect;
        Active = this;
        Apply(currentX);
    }

    void OnDestroy()
    {
        if (Active == this) Active = null;
    }

    /// <summary>Point at a screen position (e.g. the finger while dragging).</summary>
    public void PointAtScreen(Vector2 screenPosition)
    {
        if (screen == null) return;
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(screen, screenPosition, null, out var local)) return;
        float normalized = local.x / screen.rect.width + .5f;
        targetX = Mathf.Clamp(normalized - FingertipOffset, RestX, MaxX);
    }

    /// <summary>Point at the center of a UI element.</summary>
    public void PointAt(RectTransform target)
    {
        if (target == null) return;
        PointAtScreen(RectTransformUtility.WorldToScreenPoint(null, target.TransformPoint(target.rect.center)));
    }

    /// <summary>Glide back to the resting position.</summary>
    public void Rest()
    {
        targetX = RestX;
    }

    void Update()
    {
        if (hand == null || screen == null) return;
        currentX = Mathf.MoveTowards(currentX, targetX, Time.unscaledDeltaTime * SlideSpeed);
        Apply(currentX);
    }

    void Apply(float x)
    {
        UiKit.Place(hand, new Vector2(x, HandBottom), new Vector2(x + HandWidth, HandTop));
    }
}
