using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// "Pick one, then confirm" for any round with a few options: tracks the current choice, gives the
/// selected option a gentle pulse, and locks once the answer is submitted so it is recorded once.
/// </summary>
public sealed class ChoiceSelection
{
    readonly List<Transform> highlights = new List<Transform>();

    public int Selected { get; private set; } = -1;
    public bool HasSelection => Selected >= 0;
    public bool IsLocked { get; private set; }

    /// <summary>Raised after the selection changes.</summary>
    public event Action<int> Changed;

    /// <summary>Registers an option; <paramref name="highlight"/> pulses while it is selected. Returns its index.</summary>
    public int AddOption(Transform highlight)
    {
        highlights.Add(highlight);
        return highlights.Count - 1;
    }

    public void Select(int index)
    {
        if (IsLocked || index < 0 || index >= highlights.Count) return;
        Selected = index;
        for (int i = 0; i < highlights.Count; i++)
        {
            var target = highlights[i];
            if (target == null) continue;
            var pulse = target.GetComponent<GentlePulse>();
            if (i == index)
            {
                if (pulse == null) target.gameObject.AddComponent<GentlePulse>();
            }
            else if (pulse != null)
            {
                UnityEngine.Object.Destroy(pulse);
                target.localScale = Vector3.one;
            }
        }
        Changed?.Invoke(index);
    }

    /// <summary>Locks the choice for submission. False when nothing is selected or it was already submitted.</summary>
    public bool TryLock(out int chosen)
    {
        chosen = Selected;
        if (IsLocked || !HasSelection) return false;
        IsLocked = true;
        return true;
    }
}
