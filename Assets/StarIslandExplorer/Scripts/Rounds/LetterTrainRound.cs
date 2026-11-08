using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Round 8 (l2_r4) "Spelling Letter Train":
/// drag letter tiles from the stone tray into the wagons, right to left. Placed tiles can be dragged
/// out again or swapped. Positions are normalized to the round's full-screen art layers.
/// </summary>
public sealed class LetterTrainRound : RoundView
{
    const string PanelArt = "Art/round8_train_panel_layer";
    const string TrayArt = "Art/round8_tile_tray_layer";
    const string EmptyTrayArt = "Art/round8_empty_tile_tray_layer";

    // Wagons, right to left: slot 0 is the wagon right behind the locomotive.
    static readonly float[] WagonMinX = { .590f, .466f, .342f, .215f };
    static readonly float[] WagonMaxX = { .694f, .581f, .457f, .332f };
    const float WagonMinY = .431f, WagonMaxY = .575f;

    const int TileCount = 5;
    // The blueprint spells 3-letter words. The art still shows a 4th wagon until it is redrawn.
    const int LettersInWord = 3;
    const string BlankTileArt = "Art/round11_stone_tile";
    static readonly Color TileInk = new Color(.27f, .17f, .10f);
    const float TileMinX = .252f, TileStep = .1024f, TileWidth = .084f, TileMinY = .112f, TileMaxY = .251f;
    const float TileCornerRadius = .2f;
    static readonly Color UsedTileTint = new Color(.45f, .4f, .36f, .85f);

    protected override void Build()
    {
        var tray = Resources.Load<Texture2D>(TrayArt);
        if (Resources.Load<Texture2D>(PanelArt) == null || tray == null || Resources.Load<Texture2D>(EmptyTrayArt) == null)
        {
            PlaceholderPanel();
            return;
        }
        Ui.Layer("TrainPanelLayer", Stage, PanelArt);
        Ui.Layer("EmptyTileTrayLayer", Stage, EmptyTrayArt);

        var board = new DragBoard(Ui, Ctx.Canvas);
        board.SlotFilled += (slot, token) => Host.RecordInteraction("tile placed");
        // No tint: the wagons are drawn by the art and the placed tile is the feedback.
        // Only the wagons a 3-letter word can use accept tiles, even while the art shows a 4th.
        for (int i = 0; i < LettersInWord; i++)
            board.AddSlot("Round8Wagon_" + i, Stage, new Vector2(WagonMinX[i], WagonMinY), new Vector2(WagonMaxX[i], WagonMaxY));

        var rects = new List<(Vector2 min, Vector2 max)>();
        for (int i = 0; i < TileCount; i++)
        {
            var min = new Vector2(TileMinX + i * TileStep, TileMinY);
            rects.Add((min, new Vector2(min.x + TileWidth, TileMaxY)));
        }
        var sprites = ArtCrop.RoundedPieces(tray, rects, TileCornerRadius);

        // The tray art has letters painted on; approved items use blank tiles with real text.
        var blankTile = UiKit.LoadSprite(BlankTileArt);
        for (int i = 0; i < TileCount; i++)
        {
            bool hasLetter = Item.TileText(i) != null;
            var (min, max) = rects[hasLetter ? TileCount - 1 - i : i]; // option 1 is on the right
            // Dimmed copy at the rest spot while the real tile is away.
            var used = Ui.Art("Round8TileUsed_" + i, Stage, hasLetter ? blankTile : sprites[i], min, max, false);
            used.color = UsedTileTint;
            int index = i;
            string letter = Item.TileText(i);
            var tile = board.AddToken("Round8Tile_" + i, Stage, letter != null ? blankTile : sprites[i], min, max, token =>
            {
                token.visibleAtRest = true;
                token.canRemoveFromSlot = true;
                token.tapToSelect = true;
                token.restPlaceholder = used.gameObject;
                token.key = Item.TileKey(index);
            });
            if (letter != null)
                Ui.ArabicFitText(letter, tile.transform, 30, 60, TileInk, new Vector2(.12f, .24f), new Vector2(.88f, .90f));
        }

        var layout = new LayeredRoundLayout(Ctx);
        layout.PromptAudio("Round8HearWord", () => Host.PlayAudio(Item.IsApproved ? Item.Raw.audio : null, 0),
            new Vector2(.18f, .58f), new Vector2(.25f, .68f));
        layout.ContinueWhenFilled(board,
            new Vector2(.86f, .12f), new Vector2(.98f, .22f), // beside the tray, as in Rounds 1 and 11
            () => Host.SubmitAnswer(-1, Item.CheckSpelling(board.PlacedKeys())), LettersInWord);
    }
}
