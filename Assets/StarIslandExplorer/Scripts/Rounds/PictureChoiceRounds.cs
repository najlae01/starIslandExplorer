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
    protected virtual string PromptPlateArt => "Art/shared_word_sign";
    protected virtual string Prompt => Item.IsApproved && Item.Text != null ? Item.Text : "PLACEHOLDER";
    // The experts decided against timers on screen (2026-11-14), so no round shows the flower.
    // The time each answer takes is still saved with the results.
    protected virtual bool ShowsClosingFlower => false;
    protected virtual void OnPromptPlayed() { }
    protected virtual Color PromptInk => UiKit.ReadingInk;
    protected virtual Vector2 PromptMin => new Vector2(.26f, .55f);
    protected virtual Vector2 PromptMax => new Vector2(.74f, .68f);
    protected virtual Vector2 ConfirmMin => new Vector2(.35f, .095f);
    protected virtual Vector2 ConfirmMax => new Vector2(.65f, .225f);
    protected virtual float PromptFontMin => 29f;
    protected virtual float PromptFontMax => 55f;
    protected abstract (Vector2 min, Vector2 max) ThemedOptionRect(int index);

    public override void ItemAudioStarted() { OnPromptPlayed(); }

    protected override void Build()
    {
        var layout = new LayeredRoundLayout(Ctx);
        if (BoardArt == null)
        {
            layout.Board(GetType().Name + "Board"); // Simsim gives the instruction aloud; nothing to read here
        }
        else
        {
            // Board art contains only ornament and empty frames. Text, pictures and hits are
            // separate Unity objects, so approved items can replace every placeholder.
            Ui.Art(GetType().Name + "Board", Stage, BoardArt,
                new Vector2(.10f, .07f), new Vector2(.90f, .83f), false);
            if (PromptPlate is var plate && plate.HasValue)
                Ui.Art("PromptPlate", Stage, PromptPlateArt, plate.Value.min, plate.Value.max, false);
            Ui.ArabicFitText(Prompt, Stage, PromptFontMin, PromptFontMax, PromptInk, PromptMin, PromptMax);
        }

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
            if (ShowsClosingFlower) ShowGentleTimer();
        }
    }

    RectTransform ThemedPictureOption(int index, string pictureResource, System.Action onTap)
    {
        var (min, max) = ThemedOptionRect(OptionCount - 1 - index); // option 1 is on the right
        var card = Ui.Container("PictureChoice_" + index, Stage, min, max);
        // The picture inside pulses when selected; the frame art stays on the board.
        if (!string.IsNullOrEmpty(pictureResource) && UiKit.LoadSprite(pictureResource) != null)
            // Let picture content use nearly the full window so small objects such
            // as the tree remain recognizable on the simulator and on phones.
            Ui.Art("ApprovedPicture", card, pictureResource, new Vector2(.02f, .02f), new Vector2(.98f, .98f));
        else
        {
            string[] labels = { "صورة 1 مؤقتة", "صورة 2 مؤقتة", "صورة 3 مؤقتة" };
            Ui.ArabicFitText(labels[index], card, 18, 30, UiKit.ReadingInk,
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
    protected override void OnPromptPlayed() { RoundEffects.Bubbles(Ui, Stage, new Vector2(.22f, .70f)); }
    protected override (Vector2 min, Vector2 max) ThemedOptionRect(int index) => (Vector2.zero, Vector2.one);
}

/// <summary>
/// Rounds 6, 9 and 12 share one look: the gold-framed board with three picture windows and a
/// cream plate for the word or sentence, so the three reading-and-picture rounds feel the same.
/// </summary>
public abstract class FramedPictureBoardRound : PictureChoiceRound
{
    protected override string BoardArt => "Art/round6_picture_word_garden_board";
    // Half the plate's width; a sentence gets a wider plate than a single word.
    protected virtual float PlateHalfWidth => .23f;
    // A cream plate, so the text is dark on light, as the blueprint asks.
    protected override (Vector2 min, Vector2 max)? PromptPlate => (new Vector2(.50f - PlateHalfWidth, .508f), new Vector2(.50f + PlateHalfWidth, .797f)); // the cream inside of the art spans y .575 to .715
    // A tall box: auto-sizing leaves room for the font's full line height, which one line never fills.
    protected override Vector2 PromptMin => new Vector2(.53f - PlateHalfWidth, .54f);
    protected override Vector2 PromptMax => new Vector2(.47f + PlateHalfWidth, .75f);
    protected override float PromptFontMin => 34f;
    protected override float PromptFontMax => 66f;
    protected override (Vector2 min, Vector2 max) ThemedOptionRect(int index)
    {
        float[] centers = { .262f, .50f, .738f };
        return (new Vector2(centers[index] - .095f, .25f),
                new Vector2(centers[index] + .095f, .505f));
    }
}

/// <summary>Round 6: a real word, then three picture windows.</summary>
public sealed class PictureWordGardenRound : FramedPictureBoardRound
{
    protected override float PromptFontMin => 40f;
}

/// <summary>Round 9: a longer real word, then three picture windows.</summary>
public sealed class LighthouseWordMirrorRound : FramedPictureBoardRound
{
    protected override string PromptPlateArt => "Art/round9_mirror_word_plate";
    protected override float PromptFontMin => 38f;
    protected override float PromptFontMax => 72f;
}

/// <summary>Round 12: a fully vowelled sentence and three story scenes.</summary>
public sealed class StoryPanelsRound : FramedPictureBoardRound
{
    protected override float PlateHalfWidth => .33f;
    protected override float PromptFontMin => 26f;
    protected override float PromptFontMax => 58f;
}
