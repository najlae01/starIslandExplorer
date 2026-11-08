using System.Collections.Generic;

/// <summary>
/// Read-only view of one content.json item with the rules every round shares:
/// what counts as approved, where option recordings live, and how the answer key is read.
/// </summary>
public sealed class ItemContent
{
    public const string Approved = "APPROVED";

    public string Id { get; }
    public int Index { get; }
    public ContentItem Raw { get; }

    /// <summary>Developer testing only: stand-in answers so the answer loop can run before real content exists.</summary>
    readonly bool testKeys;

    public ItemContent(string id, int index, ContentItem raw, bool testKeys = false)
    {
        Id = id;
        Index = index;
        Raw = raw;
        this.testKeys = testKeys;
    }

    bool UsesTestKey => testKeys && !IsApproved;

    /// <summary>Written with each saved result, so test rows can never be mistaken for real ones.</summary>
    public string ContentStatus => IsApproved ? Approved : UsesTestKey ? "TEST" : "PLACEHOLDER";

    /// <summary>Only approved items may be scored.</summary>
    public bool IsApproved => Raw != null && Raw.status == Approved;

    /// <summary>The item's display text, or null while none is supplied.</summary>
    public string Text => string.IsNullOrEmpty(Raw?.text) ? null : Raw.text;

    /// <summary>
    /// Resources path of option <paramref name="index"/>'s recording: the item's "choices" entry when all
    /// <paramref name="optionCount"/> are listed, otherwise "&lt;folder&gt;/&lt;itemId&gt;_option&lt;n&gt;".
    /// </summary>
    public string OptionAudio(int index, int optionCount, string folder)
    {
        var choices = Raw?.choices;
        if (choices != null && choices.Length == optionCount && !string.IsNullOrEmpty(choices[index]))
            return choices[index];
        return $"{folder}/{Id}_option{index + 1}";
    }

    /// <summary>
    /// Zero-based correct option, or -1 when there is no approved answer key. "correctChoice" may be
    /// the matching "choices" entry or a 1-based option number.
    /// </summary>
    public int CorrectIndex(int optionCount)
    {
        if (UsesTestKey) return 0;
        if (!IsApproved || string.IsNullOrEmpty(Raw.correctChoice)) return -1;
        if (Raw.choices != null)
            for (int i = 0; i < Raw.choices.Length; i++)
                if (Raw.choices[i] == Raw.correctChoice) return i;
        return int.TryParse(Raw.correctChoice, out var n) && n >= 1 && n <= optionCount ? n - 1 : -1;
    }

    /// <summary>The letter on tile <paramref name="index"/>, or null while the item has no approved tiles.</summary>
    public string TileText(int index)
    {
        return IsApproved && Raw.choices != null && Raw.choices.Length > index ? Raw.choices[index] : null;
    }

    /// <summary>What a placed tile counts as: its letter, or its position while no letters are approved.</summary>
    public string TileKey(int index) { return TileText(index) ?? index.ToString(); }

    /// <summary>Segmentation: did the child place one marker per sound? "correctChoice" holds the sound count.</summary>
    public bool? CheckSoundCount(int placed)
    {
        if (UsesTestKey) return placed == 3;
        if (!IsApproved || !int.TryParse(Raw.correctChoice, out var sounds)) return null;
        return placed == sounds;
    }

    /// <summary>Spelling: do the tiles, in slot order, spell "correctChoice"? Spaces in the key are ignored.</summary>
    public bool? CheckSpelling(IReadOnlyList<string> placedKeys)
    {
        if (UsesTestKey)
        {
            for (int i = 0; i < placedKeys.Count; i++)
                if (placedKeys[i] != i.ToString()) return false;
            return true;
        }
        if (!IsApproved || string.IsNullOrEmpty(Raw.correctChoice)) return null;
        return string.Concat(placedKeys).Replace(" ", "") == Raw.correctChoice.Replace(" ", "");
    }
}
