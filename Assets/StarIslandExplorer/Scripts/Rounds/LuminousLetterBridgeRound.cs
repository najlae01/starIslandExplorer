using UnityEngine;

/// <summary>Round 11: four right-to-left bridge sockets and draggable stone tiles.</summary>
public sealed class LuminousLetterBridgeRound : RoundView
{
    const int SocketCount = 4;
    const int DemonstrationTileCount = 6;
    static readonly Color Ink = new Color(.27f, .17f, .10f);

    protected override void Build()
    {
        Ui.Layer("LetterBridgePanel", Stage, "Art/round11_letter_bridge_panel");
        var board = new DragBoard(Ui, Ctx.Canvas);
        for (int i = 0; i < SocketCount; i++)
        {
            float center = .725f - i * .151f;
            board.AddSlot("BridgeSocket_" + i, Stage,
                new Vector2(center - .055f, .48f), new Vector2(center + .055f, .65f));
        }

        var advance = Ui.HitArea("BridgeContinue", Stage,
            new Vector2(.83f, .12f), new Vector2(.95f, .22f), () => Host.SubmitAnswer(-1, null));
        Ui.Art("BridgeContinueArt", advance.transform, "Art/shared_confirm_button", Vector2.zero, Vector2.one, false);
        var caption = Ui.ArabicFitText("متابعة", advance.transform, 16, 30, Color.white,
            new Vector2(.13f, .16f), new Vector2(.87f, .84f));
        advance.interactable = false;
        caption.color = new Color(1f, 1f, 1f, .45f);
        board.SlotFilled += (_, __) => Host.RecordInteraction("bridge tile placed");
        board.SlotChanged += () =>
        {
            bool filled = true;
            foreach (var slot in board.Slots) filled &= !slot.IsEmpty;
            advance.interactable = filled;
            caption.color = filled ? Color.white : new Color(1f, 1f, 1f, .45f);
        };

        int count = Item.IsApproved && Item.Raw.choices != null && Item.Raw.choices.Length > 0
            ? Item.Raw.choices.Length : DemonstrationTileCount;
        count = Mathf.Clamp(count, SocketCount, 7);
        float spacing = Mathf.Min(.09f, .45f / (count - 1));
        float first = Mathf.Max(.30f, .5f - (count - 1) * spacing * .5f);
        for (int i = 0; i < count; i++)
        {
            int index = i;
            float center = first + i * spacing;
            var token = board.AddToken("BridgeTile_" + i, Stage, UiKit.LoadSprite("Art/round11_stone_tile"),
                new Vector2(center - .046f, .105f), new Vector2(center + .046f, .235f),
                t => { t.visibleAtRest = true; t.canRemoveFromSlot = true; t.tapToPlace = true; });
            string letter = Item.IsApproved && Item.Raw.choices != null && Item.Raw.choices.Length > index
                ? Item.Raw.choices[index] : "؟";
            Ui.ArabicFitText(letter, token.transform, 23, 45, Ink,
                new Vector2(.20f, .20f), new Vector2(.80f, .82f));
        }

        var replay = Ui.HitArea("BridgeReplay", Stage, new Vector2(.13f, .665f), new Vector2(.22f, .80f),
            () => Host.PlayAudio(Item.IsApproved ? Item.Raw.audio : null, 0));
        Ui.Art("BridgeReplayArt", replay.transform, "Art/round7_option_replay_button", Vector2.zero, Vector2.one);
    }
}
