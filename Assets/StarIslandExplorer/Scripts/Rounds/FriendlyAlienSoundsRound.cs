using UnityEngine;

/// <summary>
/// Round 7 (l2_r3) "Friendly Alien Sounds": read the vowelled pseudoword on the plate, listen
/// to three friendly creatures, select the one that read it correctly, then confirm.
/// Every position is in the panel PNG's own normalized space (x from left, y from bottom);
/// <see cref="PanelMin"/>/<see cref="PanelMax"/> place the whole panel on screen.
/// </summary>
public sealed class FriendlyAlienSoundsRound : RoundView
{
    const int OptionCount = 3;
    // Same place as every other round's board, so Simsim sits in his usual top-right frame (blueprint).
    static readonly Vector2 PanelMin = new Vector2(.10f, .07f), PanelMax = new Vector2(.90f, .83f);

    const string PanelArt = "Art/round7_alien_panel_v3"; // word plate centered
    const string ReplayBadgeArt = "Art/round7_option_replay_button";
    static readonly string[] CreatureArt = { "Art/round7_alien_coral", "Art/round7_alien_violet", "Art/round7_alien_aqua" };

    const string OptionAudioFolder = "Audio/Round7";

    static readonly float[] CardMinX = { .136f, .385f, .633f }, CardMaxX = { .365f, .619f, .868f };
    const float CardMinY = .256f, CardMaxY = .50f;

    static readonly Color WordColor = UiKit.ReadingInk; // the blueprint's #1A1A24, as in every other round
    static readonly Color ConfirmReady = Color.white, ConfirmWaiting = new Color(1f, 1f, 1f, .45f);

    readonly ChoiceSelection choice = new ChoiceSelection();
    readonly RectTransform[] cards = new RectTransform[OptionCount];
    UnityEngine.UI.Image confirmLabel;

    protected override void Build()
    {
        var panel = Ui.Container("Round7Composition", Stage, PanelMin, PanelMax);
        Ui.Layer("Round7Panel", panel, PanelArt);

        // Pseudoword on the blank plate (its cream inside spans about x .29-.71, y .56-.76).
        var word = Ui.ArabicFitText(Item.Text ?? "PLACEHOLDER", panel, 28, 84, WordColor, new Vector2(.31f, .57f), new Vector2(.69f, .75f));
        word.gameObject.name = "Round7Pseudoword";

        for (int i = 0; i < OptionCount; i++) BuildOption(panel, i);

        // Confirm stays disabled (dimmed, no press feedback, ignores taps) until a creature is selected.
        var confirm = Ui.HitArea("Round7Confirm", panel, new Vector2(.30f, .09f), new Vector2(.70f, .22f), Confirm);
        confirm.interactable = false;
        confirmLabel = Ui.Art("Round7ConfirmCheck", confirm.transform, ShapeSprites.ForToken("check"), new Vector2(.30f, .16f), new Vector2(.70f, .84f)); // no words
        confirmLabel.color = ConfirmWaiting;
        var nudge = ConfirmNudge.On(confirm);
        choice.Changed += _ =>
        {
            confirm.interactable = true;
            confirmLabel.color = ConfirmReady;
            nudge.SetReady(true);
        };
    }

    void BuildOption(RectTransform panel, int i)
    {
        int place = OptionCount - 1 - i; // option 1 is on the right
        // The whole card selects; only its replay badge plays audio.
        var card = Ui.HitArea("Round7Card_" + i, panel, new Vector2(CardMinX[place], CardMinY), new Vector2(CardMaxX[place], CardMaxY), () => Select(i));
        cards[i] = (RectTransform)card.transform;

        float centerX = (CardMinX[place] + CardMaxX[place]) * .5f, width = (CardMaxX[place] - CardMinX[place]) * .66f;
        var creature = Ui.Art("Round7Creature_" + i, panel, CreatureArt[i], new Vector2(centerX - width * .5f, CardMinY + .05f), new Vector2(centerX + width * .5f, CardMaxY + .06f));
        creature.rectTransform.pivot = new Vector2(.5f, 0f); // grows up from its stand
        card.GetComponent<PressSquash>().target = creature.rectTransform;
        choice.AddOption(creature.rectTransform);

        // Replay badge above the card, with a touch area larger than the badge itself.
        var badge = Ui.HitArea("Round7Replay_" + i, panel, new Vector2(CardMaxX[place] - .085f, CardMinY - .015f), new Vector2(CardMaxX[place] + .012f, CardMinY + .14f), () => Listen(i));
        Ui.Art("Round7ReplayBadge_" + i, badge.transform, ReplayBadgeArt, new Vector2(.14f, .14f), new Vector2(.86f, .86f));
    }

    // The explorer hand points only at the selected creature; listening never moves it.
    void Select(int i)
    {
        if (choice.IsLocked) return;
        choice.Select(i);
        Ctx.Hand?.PointAt(cards[i]);
    }

    void Listen(int i)
    {
        Host.PlayAudio(Item.OptionAudio(i, OptionCount, OptionAudioFolder), i);
    }

    // The only place the answer is recorded, exactly once per item.
    void Confirm()
    {
        if (!choice.TryLock(out int chosen)) return;
        Ctx.Hand?.Rest();
        int key = Item.CorrectIndex(OptionCount);
        Host.SubmitAnswer(chosen, key >= 0 ? chosen == key : (bool?)null);
    }
}
