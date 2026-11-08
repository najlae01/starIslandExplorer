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
        layout.Sign("WrittenPseudoword", Item.IsApproved && Item.Text != null ? Item.Text : "PLACEHOLDER", 26, 50);
        for (int i = 0; i < 3; i++)
        {
            int index = i;
            float center = .70f - i * .20f; // option 1 is on the right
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
        layout.Confirm(choice, () => layout.Submit(choice, 3,
            chosen => RoundEffects.Glow(Ui, Stage, cards[chosen], "Art/round10_bottle_glow", new Color(.72f, .88f, 1f))),
            new Vector2(.35f, .095f), new Vector2(.65f, .225f));
        ShowGentleTimer();
    }
}
