using UnityEngine;

/// <summary>Shared final/medial-sound choice layout; the two rounds differ in prompt and option art.</summary>
public abstract class SoundIsolationRound : RoundView
{
    static readonly Color Ink = UiKit.ReadingInk;
    readonly ChoiceSelection choice = new ChoiceSelection();
    readonly RectTransform[] optionCards = new RectTransform[3];
    protected abstract string OptionArt { get; }
    protected abstract string Instruction { get; }
    protected abstract void Celebrate(RectTransform option);

    protected override void Build()
    {
        var layout = new LayeredRoundLayout(Ctx);
        layout.Board(GetType().Name + "Board");
        // The question sits on a sign across the top of the board, like the other rounds.
        var sign = Ui.Art("InstructionSign", Stage, "Art/shared_word_sign", new Vector2(.28f, .66f), new Vector2(.72f, .81f), false);
        Ui.ArabicFitText(Instruction, sign.transform, 20, 38, Ink, new Vector2(.12f, .22f), new Vector2(.88f, .78f));

        // The word's picture; the shell's "listen again" button repeats the word.
        Ui.Art("WordPictureFrame", Stage, "Art/shared_picture_card", new Vector2(.43f, .46f), new Vector2(.57f, .655f));
        string picture = Item.IsApproved ? Item.Raw.picture : null;
        if (UiKit.LoadSprite(picture) != null)
            Ui.Art("ApprovedWordPicture", Stage, picture, new Vector2(.46f, .49f), new Vector2(.54f, .625f));
        else
            Ui.ArabicFitText("صورة مؤقتة", Stage, 15, 22, Ink, new Vector2(.452f, .525f), new Vector2(.548f, .59f));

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
    protected override string Instruction => "استمع ثم اختر الصوت الأخير";
}

public sealed class FlowerHeartMiddleSoundRound : SoundIsolationRound
{
    protected override string OptionArt => "Art/shared_flower_petal_option";
    protected override void Celebrate(RectTransform option) { RoundEffects.Petals(Ui, Stage, option); }
    protected override string Instruction => "استمع ثم اختر الصوت الأوسط";
}
