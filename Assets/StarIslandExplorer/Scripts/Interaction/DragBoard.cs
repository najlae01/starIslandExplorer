using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// One drag-and-drop activity: the slots tokens can be dropped into and the tokens themselves.
/// Tokens ask their board for the slot under the finger, so nothing searches the scene or relies
/// on object names.
/// </summary>
public sealed class DragBoard
{
    readonly UiKit ui;
    readonly Canvas canvas;
    readonly List<DropSlot> slots = new List<DropSlot>();
    DragToken selectedTapToken;

    /// <summary>Raised whenever a token lands in a slot.</summary>
    public event Action<DropSlot, DragToken> SlotFilled;
    /// <summary>Raised after a piece enters or leaves a socket.</summary>
    public event Action SlotChanged;

    public IReadOnlyList<DropSlot> Slots => slots;

    public DragBoard(UiKit ui, Canvas canvas)
    {
        this.ui = ui;
        this.canvas = canvas;
    }

    /// <summary>
    /// An invisible drop area over the art. <paramref name="filledTint"/> tints it once filled;
    /// null keeps it invisible (when the art itself already shows the slot).
    /// </summary>
    public DropSlot AddSlot(string name, Transform parent, Vector2 min, Vector2 max, Color? filledTint = null)
    {
        var image = ui.Fill(name, parent, Color.clear, min, max);
        image.raycastTarget = true;
        var slot = image.gameObject.AddComponent<DropSlot>();
        slot.Init(this, filledTint);
        slots.Add(slot);
        return slot;
    }

    /// <summary>A draggable piece drawn with <paramref name="sprite"/>; configure it, then it is ready.</summary>
    public DragToken AddToken(string name, Transform parent, Sprite sprite, Vector2 min, Vector2 max, Action<DragToken> configure = null)
    {
        var image = ui.Art(name, parent, sprite, min, max, false);
        image.raycastTarget = true;
        var token = image.gameObject.AddComponent<DragToken>();
        configure?.Invoke(token);
        token.Init(this, canvas);
        return token;
    }

    public int FilledCount
    {
        get
        {
            int filled = 0;
            foreach (var slot in slots) if (slot != null && !slot.IsEmpty) filled++;
            return filled;
        }
    }

    /// <summary>The placed tokens' keys in slot order, skipping empty slots.</summary>
    public List<string> PlacedKeys()
    {
        var keys = new List<string>();
        foreach (var slot in slots) if (slot != null && !slot.IsEmpty) keys.Add(slot.Occupant.key);
        return keys;
    }

    public DropSlot SlotAt(Vector2 screenPosition, Camera eventCamera)
    {
        foreach (var slot in slots)
            if (slot != null && RectTransformUtility.RectangleContainsScreenPoint(slot.Rect, screenPosition, eventCamera))
                return slot;
        return null;
    }

    public DropSlot FirstEmpty()
    {
        foreach (var slot in slots)
            if (slot != null && slot.IsEmpty) return slot;
        return null;
    }

    /// <summary>Optional two-tap placement: select a piece, then choose its destination socket.</summary>
    public void ToggleTapSelection(DragToken token)
    {
        if (selectedTapToken == token) { ClearTapSelection(); return; }
        ClearTapSelection();
        selectedTapToken = token;
        token?.SetTapSelection(true);
    }

    public bool TryPlaceSelected(DropSlot slot)
    {
        if (selectedTapToken == null || slot == null || !slot.IsEmpty) return false;
        var token = selectedTapToken;
        ClearTapSelection();
        return slot.TryAccept(token);
    }

    public void ClearTapSelection()
    {
        if (selectedTapToken != null) selectedTapToken.SetTapSelection(false);
        selectedTapToken = null;
    }

    internal void NotifyFilled(DropSlot slot, DragToken token)
    {
        if (selectedTapToken == token) selectedTapToken = null;
        SlotFilled?.Invoke(slot, token);
        SlotChanged?.Invoke();
    }

    internal void NotifyVacated() { SlotChanged?.Invoke(); }
}
