using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// A piece the child drags into a <see cref="DropSlot"/> of its <see cref="DragBoard"/>.
/// Driven entirely by Unity UI pointer events, which reach the game both on devices and in the
/// Device Simulator. The explorer hand follows the piece while it is dragged.
/// </summary>
[RequireComponent(typeof(CanvasGroup))]
public class DragToken : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerClickHandler, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    // ---- Configuration (set before the board calls Init) ----

    /// <summary>Drawn while resting (pieces cropped from the art). False = an invisible touch area over the art.</summary>
    public bool visibleAtRest;
    public Color restColor = Color.white;
    /// <summary>Tint the piece while it is held.</summary>
    public bool tintWhileDragging;
    /// <summary>Keep the piece visible once it sits in a slot.</summary>
    public bool showWhenPlaced = true;
    /// <summary>
    /// Placed pieces can be dragged out again: onto an empty slot it moves there, onto an occupied
    /// slot it swaps (the occupant goes home), anywhere else it goes home.
    /// </summary>
    public bool canRemoveFromSlot;
    /// <summary>A tap (without dragging) puts the piece in the first empty slot.</summary>
    public bool tapToPlace;
    /// <summary>Tap a token, then tap a socket; unlike tapToPlace, no socket is chosen automatically.</summary>
    public bool tapToSelect;
    /// <summary>Shown at the rest spot while the piece is away, hiding the copy baked into the art.</summary>
    public GameObject restPlaceholder;
    /// <summary>What this piece counts as when the answer is checked (a letter, for spelling).</summary>
    public string key;

    static readonly Color DragTint = new Color(1f, .78f, .32f, 1f);

    public DragBoard Board { get; private set; }
    public bool IsPlaced => slot != null;

    RectTransform rt;
    Image image;
    CanvasGroup group;
    Canvas canvas;
    Transform home;
    int homeSibling;
    Vector2 homeAnchorMin, homeAnchorMax, homeOffsetMin, homeOffsetMax;
    DropSlot slot;
    bool dragging;
    bool movedThisPress;
    Vector2 pointerOffset;

    public void Init(DragBoard board, Canvas rootCanvas)
    {
        Board = board;
        canvas = rootCanvas;
        rt = (RectTransform)transform;
        image = GetComponent<Image>();
        group = GetComponent<CanvasGroup>();
        home = transform.parent;
        homeSibling = transform.GetSiblingIndex();
        homeAnchorMin = rt.anchorMin; homeAnchorMax = rt.anchorMax;
        homeOffsetMin = rt.offsetMin; homeOffsetMax = rt.offsetMax;
        group.blocksRaycasts = true;
        ShowRestVisual();
        if (restPlaceholder != null) restPlaceholder.SetActive(false);
    }

    bool CanPickUp => !IsPlaced || canRemoveFromSlot;

    // ---- Pointer events ----

    public void OnPointerDown(PointerEventData e)
    {
        movedThisPress = false;
        if (!CanPickUp) return;
        if (tintWhileDragging) ShowDragVisual();
        ExplorerHandGuide.Active?.PointAtScreen(e.position);
    }

    public void OnPointerUp(PointerEventData e)
    {
        // Pointer-up arrives before end-drag, so a real drag is still flagged here and is left alone.
        if (dragging) return;
        ExplorerHandGuide.Active?.Rest();
        if (!IsPlaced) ShowRestVisual();
    }

    public void OnPointerClick(PointerEventData e)
    {
        if (tapToSelect && !movedThisPress && !IsPlaced)
        {
            Board?.ToggleTapSelection(this);
            return;
        }
        if (!tapToPlace || movedThisPress || IsPlaced) return;
        Board?.FirstEmpty()?.TryAccept(this);
    }

    public void OnBeginDrag(PointerEventData e)
    {
        if (!CanPickUp) return;
        dragging = true;
        movedThisPress = true;
        Board?.ClearTapSelection();
        PickUp(e.position, e.pressEventCamera);
    }

    public void OnDrag(PointerEventData e)
    {
        if (!dragging) return;
        RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)canvas.transform, e.position, e.pressEventCamera, out var local);
        rt.anchoredPosition = local + pointerOffset;
        ExplorerHandGuide.Active?.PointAtScreen(e.position);
    }

    public void OnEndDrag(PointerEventData e)
    {
        if (!dragging) return;
        dragging = false;
        Drop(e.position, e.pressEventCamera);
    }

    // ---- Moves ----

    void PickUp(Vector2 screenPosition, Camera eventCamera)
    {
        LeaveSlot();
        ShowDragVisual();
        group.blocksRaycasts = false; // let the slot under the finger receive the drop
        if (restPlaceholder != null) restPlaceholder.SetActive(true);
        transform.SetParent(canvas.transform, true);
        transform.SetAsLastSibling();
        RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)canvas.transform, screenPosition, eventCamera, out var local);
        pointerOffset = rt.anchoredPosition - local;
        ExplorerHandGuide.Active?.PointAtScreen(screenPosition);
    }

    void Drop(Vector2 screenPosition, Camera eventCamera)
    {
        group.blocksRaycasts = true;
        // DropSlot.OnDrop may already have placed us; otherwise find the slot under the finger.
        if (!IsPlaced)
        {
            var target = Board?.SlotAt(screenPosition, eventCamera);
            if (target != null && !target.IsEmpty && canRemoveFromSlot && target.Occupant != this)
                target.Occupant.SendHome();
            target?.TryAccept(this);
        }
        if (!IsPlaced) ReturnHome();
        ExplorerHandGuide.Active?.Rest();
    }

    /// <summary>Called by <see cref="DropSlot.TryAccept"/>: sit inside the slot.</summary>
    public void PlaceIn(DropSlot target)
    {
        slot = target;
        dragging = false;
        if (image != null) image.color = showWhenPlaced ? Color.white : Color.clear;
        group.alpha = showWhenPlaced ? (visibleAtRest ? 1f : .96f) : 0f;
        group.blocksRaycasts = true;
        if (restPlaceholder != null) restPlaceholder.SetActive(true);
        transform.SetParent(target.transform, false);
        UiKit.Stretch(rt);
        ExplorerHandGuide.Active?.Rest();
    }

    /// <summary>Leave any slot and go back to the starting spot.</summary>
    public void SendHome()
    {
        dragging = false;
        LeaveSlot();
        ReturnHome();
    }

    void LeaveSlot()
    {
        if (slot == null) return;
        var previous = slot;
        slot = null;
        previous.Vacate(this);
    }

    void ReturnHome()
    {
        transform.SetParent(home, false);
        transform.SetSiblingIndex(Mathf.Min(homeSibling, home.childCount - 1));
        rt.anchorMin = homeAnchorMin; rt.anchorMax = homeAnchorMax;
        rt.offsetMin = homeOffsetMin; rt.offsetMax = homeOffsetMax;
        ShowRestVisual();
        if (restPlaceholder != null) restPlaceholder.SetActive(false);
    }

    // ---- Visuals ----

    void ShowRestVisual()
    {
        if (image != null) image.color = visibleAtRest ? restColor : Color.clear;
        group.alpha = visibleAtRest ? 1f : 0f;
    }

    internal void SetTapSelection(bool selected)
    {
        if (image != null) image.color = selected ? new Color(1f, .73f, .35f) : restColor;
        group.alpha = visibleAtRest ? 1f : 0f;
    }

    void ShowDragVisual()
    {
        if (tintWhileDragging)
        {
            if (image != null) image.color = DragTint;
            group.alpha = .88f;
        }
        else if (visibleAtRest)
        {
            group.alpha = 1f;
        }
    }
}
