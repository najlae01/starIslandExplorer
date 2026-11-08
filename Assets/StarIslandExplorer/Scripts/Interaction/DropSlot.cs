using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>A place a <see cref="DragToken"/> can be dropped. Holds at most one token.</summary>
public class DropSlot : MonoBehaviour, IDropHandler, IPointerClickHandler
{
    DragBoard board;
    Color? filledTint;
    Image image;
    Color restColor;

    public DragToken Occupant { get; private set; }
    public bool IsEmpty => Occupant == null;
    public RectTransform Rect => (RectTransform)transform;

    public void Init(DragBoard owner, Color? tintWhenFilled)
    {
        board = owner;
        filledTint = tintWhenFilled;
        image = GetComponent<Image>();
        if (image != null) restColor = image.color;
    }

    /// <summary>Places the token here if this slot is free. Returns false (and changes nothing) otherwise.</summary>
    public bool TryAccept(DragToken token)
    {
        if (token == null || token.IsPlaced || Occupant != null) return false;
        Occupant = token;
        token.PlaceIn(this);
        if (image != null && filledTint.HasValue) image.color = filledTint.Value;
        board?.NotifyFilled(this, token);
        return true;
    }

    /// <summary>Called by the token when it leaves this slot.</summary>
    public void Vacate(DragToken token)
    {
        if (Occupant != token) return;
        Occupant = null;
        if (image != null) image.color = restColor;
        board?.NotifyVacated();
    }

    public void OnDrop(PointerEventData eventData)
    {
        var token = eventData.pointerDrag != null ? eventData.pointerDrag.GetComponent<DragToken>() : null;
        if (token != null && token.Board == board) TryAccept(token);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        board?.TryPlaceSelected(this);
    }
}
