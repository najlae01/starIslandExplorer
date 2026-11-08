using UnityEngine;

/// <summary>Round 11: four right-to-left bridge sockets and draggable stone tiles.</summary>
public sealed class LuminousLetterBridgeRound : RoundView
{
    const int SocketCount = 4;
    const int DemonstrationTileCount = 6;
    // Where each of six tiles sits, so the word's letters are never already laid out in order.
    static readonly int[] TilePlaces = { 3, 5, 0, 2, 4, 1 };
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

        board.SlotFilled += (_, __) => Host.RecordInteraction("bridge tile placed");
        new LayeredRoundLayout(Ctx).ContinueWhenFilled(board, new Vector2(.83f, .12f), new Vector2(.95f, .22f),
            () => Host.SubmitAnswer(-1, Item.CheckSpelling(board.PlacedKeys())));

        int count = Item.IsApproved && Item.Raw.choices != null && Item.Raw.choices.Length > 0
            ? Item.Raw.choices.Length : DemonstrationTileCount;
        count = Mathf.Clamp(count, SocketCount, 7);
        float spacing = Mathf.Min(.09f, .45f / (count - 1));
        float first = Mathf.Max(.30f, .5f - (count - 1) * spacing * .5f);
        for (int i = 0; i < count; i++)
        {
            int index = i;
            float center = first + (count == TilePlaces.Length ? TilePlaces[i] : i) * spacing;
            var token = board.AddToken("BridgeTile_" + i, Stage, UiKit.LoadSprite("Art/round11_stone_tile"),
                new Vector2(center - .046f, .105f), new Vector2(center + .046f, .235f),
                t => { t.visibleAtRest = true; t.canRemoveFromSlot = true; t.tapToPlace = true; t.key = Item.TileKey(index); });
            string letter = Item.IsApproved && Item.Raw.choices != null && Item.Raw.choices.Length > index
                ? Item.Raw.choices[index] : "؟";
            Ui.ArabicFitText(letter, token.transform, 30, 60, Ink,
                new Vector2(.12f, .24f), new Vector2(.88f, .90f));
        }

        var replay = Ui.HitArea("BridgeReplay", Stage, new Vector2(.13f, .665f), new Vector2(.22f, .80f),
            () => Host.PlayAudio(Item.IsApproved ? Item.Raw.audio : null, 0));
        Ui.Art("BridgeReplayArt", replay.transform, "Art/round7_option_replay_button", Vector2.zero, Vector2.one);
    }
}
