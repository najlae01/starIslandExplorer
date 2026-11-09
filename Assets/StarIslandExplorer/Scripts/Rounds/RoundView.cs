using System;
using UnityEngine;

/// <summary>What a round may ask of the game. Implemented by <see cref="StarIslandExplorerController"/>.</summary>
public interface IRoundHost
{
    /// <summary>Plays Resources/&lt;resource&gt;, or a placeholder tone while the recording is missing.</summary>
    void PlayAudio(string resource, int placeholderIndex);
    void PlayPlaceholderAudio(int index);
    /// <summary>Logs an interaction on a placeholder or not-yet-scored round.</summary>
    void RecordInteraction(string what);
    /// <summary>Counts a mistaken tap that does not end the item (saved with its result).</summary>
    void RecordWrongTap();
    /// <summary>True while the child can act: not paused, not listening, not watching feedback.</summary>
    bool TimeRunning { get; }
    /// <summary>
    /// Submits one try. False rebuilds the item for another try until tries run out; true or null
    /// (no approved key exists) finishes it. Rounds never handle retries themselves.
    /// </summary>
    void SubmitAnswer(int chosenIndex, bool? correct);
}

/// <summary>Everything a round needs to build one item.</summary>
public sealed class RoundContext
{
    public IRoundHost Host;
    public UiKit Ui;
    public RectTransform Stage;
    public Canvas Canvas;
    public BlueprintRound Round;
    public ItemContent Item;
    public ExplorerHandGuide Hand => ExplorerHandGuide.Active;
}

/// <summary>
/// One round's screen. A new instance builds each item into the stage; the shell clears the stage
/// between items. Subclasses only implement <see cref="Build"/>.
/// </summary>
public abstract class RoundView
{
    protected RoundContext Ctx { get; private set; }
    protected UiKit Ui => Ctx.Ui;
    protected RectTransform Stage => Ctx.Stage;
    protected IRoundHost Host => Ctx.Host;
    protected ItemContent Item => Ctx.Item;

    public void Show(RoundContext context)
    {
        Ctx = context;
        Build();
    }

    protected abstract void Build();

    /// <summary>The item's recording has just started, automatically or from "listen again".</summary>
    public virtual void ItemAudioStarted() { }

    /// <summary>The closing flower, the blueprint's gentle time limit. It never ends the item.</summary>
    protected void ShowGentleTimer() { GentleTimer.Create(Ui, Stage, () => Host.TimeRunning); }

    // ---- Shared building blocks for placeholder screens ----

    static readonly Vector2 PanelMin = new Vector2(.15f, .21f), PanelMax = new Vector2(.85f, .77f);

    /// <summary>Plain brown-bordered parchment panel used by rounds that have no approved art yet.</summary>
    protected void PlaceholderPanel()
    {
        Ui.Fill("ActivityPanelBorder", Stage, new Color(.55f, .29f, .08f, .95f), new Vector2(.14f, .20f), new Vector2(.86f, .78f));
        Ui.Fill("ActivityPanel", Stage, new Color(.98f, .91f, .72f, .98f), PanelMin, PanelMax);
    }

    /// <summary>One of three placeholder option buttons along the bottom of the panel.</summary>
    protected void PlaceholderOption(string caption, int index, Action onTap)
    {
        Ui.TextButton(caption, Stage, onTap, new Color(.35f + index * .06f, .55f, .72f),
            new Vector2(.12f + index * .25f, .18f), new Vector2(.34f + index * .25f, .42f));
    }
}
