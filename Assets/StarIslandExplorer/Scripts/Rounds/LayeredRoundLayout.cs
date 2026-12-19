using System;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Shared visual pieces for rounds that have their own mechanics but the same island UI language.
/// Art, RTL text and hit targets stay separate. Coordinates are normalized to the full stage.
/// </summary>
public sealed class LayeredRoundLayout
{
    static readonly Color Ink = UiKit.ReadingInk;
    static readonly Color Disabled = new Color(1f, 1f, 1f, .45f);
    static readonly Color DisabledArt = new Color(.68f, .66f, .72f, .95f);
    static Sprite compactConfirmSprite;

    readonly RoundContext context;
    readonly RectTransform stage;
    readonly UiKit ui;

    public LayeredRoundLayout(RoundContext context)
    {
        this.context = context;
        stage = context.Stage;
        ui = context.Ui;
    }

    public void Board(string name)
    {
        ui.Art(name, stage, "Art/shared_activity_board", new Vector2(.10f, .07f), new Vector2(.90f, .83f), false);
    }

    public void Sign(string name, string text, float minFont = 28f, float maxFont = 68f)
    {
        ui.Art(name, stage, "Art/shared_word_sign", new Vector2(.28f, 0.578f), new Vector2(.72f, 0.825f), false);
        // A tall box: auto-sizing leaves room for the font's full line height, which one word never fills.
        ui.ArabicFitText(text, stage, minFont, maxFont, Ink,
            new Vector2(.34f, .595f), new Vector2(.66f, .795f));
    }

    public void WideSign(string name, string text)
    {
        ui.Art(name, stage, "Art/shared_word_sign", new Vector2(.18f, .60f), new Vector2(.82f, .79f), false);
        ui.ArabicFitText(text, stage, 24, 55, Ink,
            new Vector2(.24f, .645f), new Vector2(.76f, .745f));
    }

    public void PromptAudio(string name, Action onTap, Vector2 min, Vector2 max)
    {
        var button = ui.HitArea(name, stage, min, max, onTap);
        ui.Art(name + "Art", button.transform, "Art/round7_option_replay_button",
            new Vector2(.06f, .04f), new Vector2(.94f, .96f));
    }

    public RectTransform PictureOption(int index, int count, string artResource, string pictureResource, Action onTap)
    {
        // Option 1 is on the right, matching reading direction.
        // The four Round 2 chests must stay inside the board's inner gold frame.
        float spacing = count > 3 ? .16f : .20f;
        float center = .50f + (count - 1) * .5f * spacing - index * spacing;
        bool chest = artResource == "Art/round2_treasure_chest_option";
        float chestHalf = .08f;
        var min = chest ? new Vector2(center - chestHalf, .33f) : new Vector2(center - .075f, .275f);
        var max = chest ? new Vector2(center + chestHalf, .67f) : new Vector2(center + .075f, .605f);
        // The chest artwork is a wide sprite. A slightly taller rendered box makes
        // the chest body and picture window easier for children to read at phone size.
        var art = ui.Art("ChoiceArt_" + index, stage, artResource, min, max, !chest);
        if (!string.IsNullOrEmpty(pictureResource) && UiKit.LoadSprite(pictureResource) != null)
            ui.Art("ApprovedPicture_" + index, stage, pictureResource,
                new Vector2(center - (chest ? .052f : .066f), chest ? .39f : .39f),
                new Vector2(center + (chest ? .052f : .066f), chest ? .53f : .53f));
        else
        {
            string[] numbers = { "1", "2", "3", "4" };
            if (chest)
                ui.ArabicText("صورة " + numbers[index] + "\nمؤقتة", stage, 26,
                    new Vector2(center - .052f, .405f), new Vector2(center + .052f, .515f)).color = Ink;
            else
            {
                ui.ArabicFitText(numbers[index], stage, 30, 52, Ink,
                    new Vector2(center - .045f, .415f), new Vector2(center + .045f, .505f));
                ui.ArabicFitText("صورة مؤقتة", stage, 17, 25, Ink,
                    new Vector2(center - .06f, .345f), new Vector2(center + .06f, .405f));
            }
        }
        ui.HitArea("Choice_" + index, stage, min, max, onTap, art.transform);
        return art.rectTransform;
    }

    public Button Confirm(ChoiceSelection selection, Action onConfirm,
        Vector2? min = null, Vector2? max = null)
    {
        var confirm = ui.HitArea("ConfirmChoice", stage,
            min ?? new Vector2(.35f, .105f), max ?? new Vector2(.65f, .285f), onConfirm);
        confirm.interactable = false;
        ui.Art("ConfirmArt", confirm.transform, CompactConfirmSprite(), Vector2.zero, Vector2.one, false);
        var label = ButtonSymbol(ui, "check", confirm.transform, Disabled);
        var nudge = ConfirmNudge.On(confirm);
        selection.Changed += _ => { confirm.interactable = true; label.color = Color.white; nudge.SetReady(true); };
        return confirm;
    }

    /// <summary>The answer button for drag boards: enabled once <paramref name="required"/> slots are filled (default: all).</summary>
    public Button ContinueWhenFilled(DragBoard board, Vector2 min, Vector2 max, Action onContinue, int required = -1)
    {
        var button = ui.HitArea("ContinueAfterSlots", stage, min, max, onContinue);
        var art = ui.Art("ContinueArt", button.transform, CompactConfirmSprite(), Vector2.zero, Vector2.one, false);
        var caption = ButtonSymbol(ui, "check", button.transform, Color.white);
        var nudge = ConfirmNudge.On(button);
        void Refresh()
        {
            int needed = required < 0 ? board.Slots.Count : required;
            bool full = needed > 0 && board.FilledCount >= needed;
            button.interactable = full;
            art.color = full ? Color.white : DisabledArt; // stays readable against busy backgrounds
            caption.color = full ? Color.white : new Color(1f, 1f, 1f, .7f);
            nudge.SetReady(full); // every placed tile restarts the wait
        }
        board.SlotChanged += Refresh;
        Refresh();
        return button;
    }

    /// <summary>
    /// A white symbol (no words: the lead researcher's rule) centred on the purple part of the
    /// button, which sits below the middle of its art.
    /// </summary>
    public static UnityEngine.UI.Image ButtonSymbol(UiKit ui, string shape, Transform button, Color color)
    {
        const float PurpleCenterY = .407f, HalfHeight = .24f;
        var symbol = ui.Art("ButtonSymbol", button, ShapeSprites.ForToken(shape),
            new Vector2(.30f, PurpleCenterY - HalfHeight), new Vector2(.70f, PurpleCenterY + HalfHeight));
        symbol.color = color;
        symbol.preserveAspect = true;
        return symbol;
    }

    /// <summary>A caption centered on the purple part of the button, which sits below the middle of its art.</summary>
    public static TMPro.TMP_Text ButtonLabel(UiKit ui, string text, Transform button, float minFont, float maxFont, Color color)
    {
        const float PurpleCenterY = .407f, HalfHeight = .26f;
        return ui.ArabicFitText(text, button, minFont, maxFont, color,
            new Vector2(.16f, PurpleCenterY - HalfHeight), new Vector2(.84f, PurpleCenterY + HalfHeight));
    }

    public static Sprite CompactConfirmSprite()
    {
        if (compactConfirmSprite != null) return compactConfirmSprite;
        var texture = Resources.Load<Texture2D>("Art/shared_confirm_button");
        if (texture == null) return null;
        // The source art has broad transparent margins. Crop the sprite, preserving its pixels.
        var rect = new Rect(texture.width * .02f, texture.height * .16f,
            texture.width * .96f, texture.height * .78f);
        compactConfirmSprite = Sprite.Create(texture, rect, new Vector2(.5f, .5f));
        return compactConfirmSprite;
    }

    public void Select(ChoiceSelection selection, int index, RectTransform card)
    {
        if (selection.IsLocked) return;
        selection.Select(index);
        context.Hand?.PointAt(card);
    }

    /// <param name="onCorrect">Round-specific celebration, given the chosen option's index.</param>
    public void Submit(ChoiceSelection selection, int optionCount, Action<int> onCorrect = null)
    {
        if (!selection.TryLock(out int chosen)) return;
        context.Hand?.Rest();
        int key = context.Item.CorrectIndex(optionCount);
        if (key == chosen) onCorrect?.Invoke(chosen);
        context.Host.SubmitAnswer(chosen, key < 0 ? (bool?)null : chosen == key);
    }
}
