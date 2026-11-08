using UnityEngine;

/// <summary>Shared picture choice behavior. Each themed round supplies only art and layout geometry.</summary>
public abstract class PictureChoiceRound : RoundView
{
    readonly ChoiceSelection choice = new ChoiceSelection();
    RectTransform[] optionCards;

    protected virtual int OptionCount => 3;
    protected virtual string OptionArt => "Art/shared_picture_card";
    protected virtual string BoardArt => null;
    protected virtual (Vector2 min, Vector2 max)? PromptPlate => null;
    protected virtual string Prompt => Item.IsApproved && Item.Text != null ? Item.Text : "PLACEHOLDER";
    protected virtual bool HasPromptAudio => false;
    protected virtual void OnPromptPlayed() { }
    protected virtual Color PromptInk => new Color(.30f, .19f, .10f);
    protected virtual Vector2 PromptMin => new Vector2(.26f, .55f);
    protected virtual Vector2 PromptMax => new Vector2(.74f, .68f);
    protected virtual Vector2 ConfirmMin => new Vector2(.35f, .095f);
    protected virtual Vector2 ConfirmMax => new Vector2(.65f, .225f);
    protected virtual float PromptFontMin => 29f;
    protected virtual float PromptFontMax => 55f;
    protected abstract (Vector2 min, Vector2 max) ThemedOptionRect(int index);

    protected override void Build()
    {
        var layout = new LayeredRoundLayout(Ctx);
        if (BoardArt == null)
        {
            layout.Board(GetType().Name + "Board");
            layout.Sign("PromptSign", Prompt);
        }
        else
        {
            // Board art contains only ornament and empty frames. Text, pictures and hits are
            // separate Unity objects, so approved items can replace every placeholder.
            Ui.Art(GetType().Name + "Board", Stage, BoardArt,
                new Vector2(.10f, .07f), new Vector2(.90f, .83f), false);
            if (PromptPlate is var plate && plate.HasValue)
                Ui.Art("PromptPlate", Stage, "Art/shared_word_sign", plate.Value.min, plate.Value.max, false);
            Ui.ArabicFitText(Prompt, Stage, PromptFontMin, PromptFontMax, PromptInk, PromptMin, PromptMax);
        }

        if (HasPromptAudio)
            layout.PromptAudio("ListenToPrompt", () =>
                {
                    Host.PlayAudio(Item.IsApproved ? Item.Raw.audio : null, 0);
                    OnPromptPlayed();
                },
                new Vector2(.17f, .625f), new Vector2(.27f, .77f));

        optionCards = new RectTransform[OptionCount];
        for (int i = 0; i < optionCards.Length; i++)
        {
            int index = i;
            RectTransform card = BoardArt == null
                ? layout.PictureOption(i, OptionCount, OptionArt, ApprovedPicture(i),
                    () => layout.Select(choice, index, optionCards[index]))
                : ThemedPictureOption(i, ApprovedPicture(i),
                    () => layout.Select(choice, index, optionCards[index]));
            optionCards[i] = card;
            choice.AddOption(card);
        }
        if (BoardArt == null) layout.Confirm(choice, () => layout.Submit(choice, OptionCount));
        else
        {
            layout.Confirm(choice, () => layout.Submit(choice, OptionCount), ConfirmMin, ConfirmMax);
            ShowGentleTimer(); // the themed boards are the timed reading rounds
        }
    }

    RectTransform ThemedPictureOption(int index, string pictureResource, System.Action onTap)
    {
        var (min, max) = ThemedOptionRect(OptionCount - 1 - index); // option 1 is on the right
        var card = Ui.Container("PictureChoice_" + index, Stage, min, max);
        // The picture inside pulses when selected; the frame art stays on the board.
        if (!string.IsNullOrEmpty(pictureResource) && UiKit.LoadSprite(pictureResource) != null)
            Ui.Art("ApprovedPicture", card, pictureResource, new Vector2(.07f, .07f), new Vector2(.93f, .93f));
        else
        {
            string[] labels = { "صورة 1 مؤقتة", "صورة 2 مؤقتة", "صورة 3 مؤقتة" };
            Ui.ArabicFitText(labels[index], card, 18, 30, new Color(.32f, .20f, .12f),
                new Vector2(.08f, .30f), new Vector2(.92f, .70f));
        }
        Ui.HitArea("ChoosePicture_" + index, card, Vector2.zero, Vector2.one, onTap, card);
        return card;
    }

    string ApprovedPicture(int index)
    {
        if (!Item.IsApproved || Item.Raw.choices == null || Item.Raw.choices.Length <= index) return null;
        return Item.Raw.choices[index];
    }
}

/// <summary>Round 2: hear separated sounds, then choose a picture on a treasure chest.</summary>
public sealed class BlendedTreasureChestRound : PictureChoiceRound
{
    protected override int OptionCount => 4;
    protected override string OptionArt => "Art/round2_treasure_chest_option";
    protected override string Prompt => "استمع إلى الأصوات";
    protected override bool HasPromptAudio => true;
    protected override void OnPromptPlayed() { RoundEffects.Bubbles(Ui, Stage, new Vector2(.22f, .70f)); }
    protected override (Vector2 min, Vector2 max) ThemedOptionRect(int index) => (Vector2.zero, Vector2.one);
}

/// <summary>Round 6: a real word on a garden sign, then three picture windows.</summary>
public sealed class PictureWordGardenRound : PictureChoiceRound
{
    protected override string BoardArt => "Art/round6_picture_word_garden_board";
    // Dark text on a cream plate, as the blueprint asks, so the word reads clearly on the wooden sign.
    protected override (Vector2 min, Vector2 max)? PromptPlate => (new Vector2(.31f, .585f), new Vector2(.69f, .735f));
    protected override Color PromptInk => new Color(.10f, .10f, .14f);
    protected override Vector2 PromptMin => new Vector2(.36f, .615f);
    protected override Vector2 PromptMax => new Vector2(.64f, .705f);
    protected override float PromptFontMin => 30f;
    protected override float PromptFontMax => 56f;
    protected override (Vector2 min, Vector2 max) ThemedOptionRect(int index)
    {
        float[] centers = { .27f, .50f, .73f };
        return (new Vector2(centers[index] - .085f, .265f),
                new Vector2(centers[index] + .085f, .505f));
    }
}

/// <summary>Round 9: a longer real word reflected in the lighthouse mirror.</summary>
public sealed class LighthouseWordMirrorRound : PictureChoiceRound
{
    protected override string BoardArt => "Art/round9_lighthouse_word_mirror_board";
    protected override Vector2 PromptMin => new Vector2(.25f, .50f);
    protected override Vector2 PromptMax => new Vector2(.75f, .62f);
    protected override (Vector2 min, Vector2 max) ThemedOptionRect(int index)
    {
        float[] centers = { .27f, .50f, .73f };
        return (new Vector2(centers[index] - .083f, .245f),
                new Vector2(centers[index] + .083f, .455f));
    }
}

/// <summary>Round 12: a fully vowelled sentence and three separate story scenes.</summary>
public sealed class StoryPanelsRound : PictureChoiceRound
{
    protected override string BoardArt => "Art/round12_story_panels_board";
    protected override Vector2 PromptMin => new Vector2(.25f, .545f);
    protected override Vector2 PromptMax => new Vector2(.75f, .675f);
    protected override float PromptFontMin => 21f;
    protected override float PromptFontMax => 44f;
    protected override (Vector2 min, Vector2 max) ThemedOptionRect(int index)
    {
        float[] centers = { .27f, .50f, .73f };
        return (new Vector2(centers[index] - .088f, .270f),
                new Vector2(centers[index] + .088f, .495f));
    }
}
