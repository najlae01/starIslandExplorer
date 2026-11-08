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

    public ItemContent(string id, int index, ContentItem raw)
    {
        Id = id;
        Index = index;
        Raw = raw;
    }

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
        if (!IsApproved || string.IsNullOrEmpty(Raw.correctChoice)) return -1;
        if (Raw.choices != null)
            for (int i = 0; i < Raw.choices.Length; i++)
                if (Raw.choices[i] == Raw.correctChoice) return i;
        return int.TryParse(Raw.correctChoice, out var n) && n >= 1 && n <= optionCount ? n - 1 : -1;
    }
}
