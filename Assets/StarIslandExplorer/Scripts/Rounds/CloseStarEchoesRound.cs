using UnityEngine;

/// <summary>Round 10: read a written pseudoword, listen to three bottles, select, then confirm.</summary>
public sealed class CloseStarEchoesRound : RoundView
{
    readonly ChoiceSelection choice = new ChoiceSelection();
    readonly RectTransform[] cards = new RectTransform[3];

    protected override void Build()
    {
        var layout = new LayeredRoundLayout(Ctx);
        layout.Board("Round10Board");
        layout.Sign("WrittenPseudoword", Item.IsApproved && Item.Text != null ? Item.Text : "PLACEHOLDER");
        for (int i = 0; i < 3; i++)
        {
            int index = i;
            float center = .30f + i * .20f;
            var art = Ui.Art("SoundBottle_" + i, Stage, "Art/round10_sound_bottle",
                new Vector2(center - .08f, .30f), new Vector2(center + .08f, .575f));
            cards[i] = art.rectTransform;
            choice.AddOption(art.rectTransform);
            Ui.HitArea("SelectBottle_" + i, Stage, new Vector2(center - .085f, .30f),
                new Vector2(center + .085f, .575f), () => layout.Select(choice, index, cards[index]), art.transform);
            layout.PromptAudio("HearBottle_" + i,
                () => Host.PlayAudio(Item.OptionAudio(index, 3, "Audio/Round10"), index),
                new Vector2(center + .032f, .30f), new Vector2(center + .105f, .405f));
        }
        layout.Confirm(choice, () => layout.Submit(choice, 3));
    }
}
