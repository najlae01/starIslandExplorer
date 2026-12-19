using UnityEngine;

/// <summary>Shared final/medial-sound choice layout; the two rounds differ in prompt and option art.</summary>
public abstract class SoundIsolationRound : RoundView
{
    static readonly Color Ink = UiKit.ReadingInk;
    readonly ChoiceSelection choice = new ChoiceSelection();
    readonly RectTransform[] optionCards = new RectTransform[3];
    protected abstract string OptionArt { get; }
    protected abstract void Celebrate(RectTransform option);

    protected override void Build()
    {
        var layout = new LayeredRoundLayout(Ctx);
        layout.Board(GetType().Name + "Board");
        // No written instruction: Simsim says it aloud (lead researcher's rule: only what the child must focus on).
        // The word's picture; the shell's "listen again" button repeats the word.
        // The target picture must read clearly before the child attends to the sound choices.
        // Raised and enlarged together for both the shell and flower variants (Rounds 3 and 5).
        // Give the target object a large, easy-to-recognize presentation. The answer
        // choices remain below it with a clear gap.
        Ui.Art("WordPictureFrame", Stage, "Art/shared_picture_card", new Vector2(.37f, .50f), new Vector2(.63f, .81f));
        string picture = Item.IsApproved ? Item.Raw.picture : null;
        if (UiKit.LoadSprite(picture) != null)
            Ui.Art("ApprovedWordPicture", Stage, picture, new Vector2(.395f, .535f), new Vector2(.605f, .775f));
        else
            Ui.ArabicFitText("صورة مؤقتة", Stage, 15, 22, Ink, new Vector2(.395f, .60f), new Vector2(.605f, .715f));

        for (int i = 0; i < 3; i++)
        {
            int index = i;
            float center = .70f - i * .20f; // option 1 is on the right
            var art = Ui.Art("SoundOptionArt_" + i, Stage, OptionArt,
                new Vector2(center - .09f, .235f), new Vector2(center + .09f, .455f));
            optionCards[i] = art.rectTransform;
            choice.AddOption(art.rectTransform);
            string label = Item.IsApproved && Item.Raw.choices != null && Item.Raw.choices.Length > i
                ? Item.Raw.choices[i] : "؟";
            // A tall box, because auto-sizing leaves room for the font's full line height.
            Ui.ArabicFitText(label, Stage, 34, 72, Ink,
                new Vector2(center - .075f, .255f), new Vector2(center + .075f, .435f));
            Ui.HitArea("SoundChoice_" + i, Stage, new Vector2(center - .09f, .235f),
                new Vector2(center + .09f, .455f), () => layout.Select(choice, index, optionCards[index]), art.transform);
        }
        layout.Confirm(choice, () => layout.Submit(choice, 3, chosen => Celebrate(optionCards[chosen])),
            new Vector2(.35f, .095f), new Vector2(.65f, .225f));
    }
}

public sealed class LastSoundShellRound : SoundIsolationRound
{
    protected override string OptionArt => "Art/shared_shell_option";
    protected override void Celebrate(RectTransform option) { RoundEffects.Glow(Ui, Stage, option, "Art/round3_letter_glow", new Color(1f, .88f, .42f)); }
}

public sealed class FlowerHeartMiddleSoundRound : SoundIsolationRound
{
    protected override string OptionArt => "Art/shared_flower_petal_option";
    protected override void Celebrate(RectTransform option) { RoundEffects.Petals(Ui, Stage, option); }
}
