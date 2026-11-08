using UnityEngine;

/// <summary>Shared final/medial-sound choice layout; the two rounds differ in prompt and option art.</summary>
public abstract class SoundIsolationRound : RoundView
{
    readonly ChoiceSelection choice = new ChoiceSelection();
    readonly RectTransform[] optionCards = new RectTransform[3];
    protected abstract string OptionArt { get; }
    protected abstract string Instruction { get; }

    protected override void Build()
    {
        var layout = new LayeredRoundLayout(Ctx);
        layout.Board(GetType().Name + "Board");
        // The blueprint presents the spoken word together with its picture. Until approved media
        // exists, the picture frame explicitly says that its content is temporary.
        Ui.ArabicFitText(Instruction, Stage, 20, 34, new Color(.31f, .18f, .08f),
            new Vector2(.33f, .725f), new Vector2(.72f, .795f));
        Ui.Art("WordPictureFrame", Stage, "Art/shared_picture_card",
            new Vector2(.425f, .535f), new Vector2(.575f, .725f));
        string picture = Item.IsApproved ? Item.Raw.picture : null;
        if (!string.IsNullOrEmpty(picture) && UiKit.LoadSprite(picture) != null)
            Ui.Art("ApprovedWordPicture", Stage, picture,
                new Vector2(.455f, .565f), new Vector2(.545f, .690f));
        else
            Ui.ArabicFitText("صورة مؤقتة", Stage, 17, 25, new Color(.31f, .18f, .08f),
                new Vector2(.438f, .585f), new Vector2(.562f, .665f));
        layout.PromptAudio("HearWord", () => Host.PlayAudio(Item.IsApproved ? Item.Raw.audio : null, 0),
            new Vector2(.235f, .575f), new Vector2(.335f, .725f));

        for (int i = 0; i < 3; i++)
        {
            int index = i;
            float center = .30f + i * .20f;
            var art = Ui.Art("SoundOptionArt_" + i, Stage, OptionArt,
                new Vector2(center - .09f, .285f), new Vector2(center + .09f, .515f));
            optionCards[i] = art.rectTransform;
            choice.AddOption(art.rectTransform);
            string label = Item.IsApproved && Item.Raw.choices != null && Item.Raw.choices.Length > i
                ? Item.Raw.choices[i] : "؟";
            Ui.ArabicFitText(label, Stage, 27, 50, new Color(.3f, .18f, .09f),
                new Vector2(center - .055f, .365f), new Vector2(center + .055f, .455f));
            Ui.HitArea("SoundChoice_" + i, Stage, new Vector2(center - .09f, .285f),
                new Vector2(center + .09f, .515f), () => layout.Select(choice, index, optionCards[index]), art.transform);
        }
        layout.Confirm(choice, () => layout.Submit(choice, 3),
            new Vector2(.35f, .095f), new Vector2(.65f, .225f));
    }
}

public sealed class LastSoundShellRound : SoundIsolationRound
{
    protected override string OptionArt => "Art/shared_shell_option";
    protected override string Instruction => "استمع ثم اختر الصوت الأخير";
}

public sealed class FlowerHeartMiddleSoundRound : SoundIsolationRound
{
    protected override string OptionArt => "Art/shared_flower_petal_option";
    protected override string Instruction => "استمع ثم اختر الصوت الأوسط";
}
