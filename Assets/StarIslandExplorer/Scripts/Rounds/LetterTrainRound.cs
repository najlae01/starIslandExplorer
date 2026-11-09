using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Round 8 (l2_r4) "Spelling Letter Train":
/// drag letter tiles from the stone tray into the wagons, right to left. Placed tiles can be dragged
/// out again or swapped. Positions are normalized to the round's full-screen art layers.
/// </summary>
public sealed class LetterTrainRound : RoundView
{
    const string PanelArt = "Art/round8_train_panel_v2";
    const string TrayArt = "Art/round8_tile_tray_layer";
    const string EmptyTrayArt = "Art/round8_empty_tile_tray_layer";

    // Wagon centers, right to left: slot 0 is the wagon right behind the locomotive.
    static readonly float[] WagonCenterX = { .5815f, .4425f, .3035f };
    const float WagonHalfWidth = .055f, WagonMinY = .431f, WagonMaxY = .575f;

    const int TileCount = 5;
    // The blueprint spells 3-letter words, one letter per wagon.
    const int LettersInWord = 3;
    const string BlankTileArt = "Art/round11_stone_tile";
    static readonly Color TileInk = UiKit.ReadingInk;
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
        for (int i = 0; i < LettersInWord; i++)
            board.AddSlot("Round8Wagon_" + i, Stage, new Vector2(WagonCenterX[i] - WagonHalfWidth, WagonMinY), new Vector2(WagonCenterX[i] + WagonHalfWidth, WagonMaxY));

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
                Ui.ArabicFitText(letter, tile.transform, 34, 66, TileInk, new Vector2(.06f, -.05f), new Vector2(.94f, 1.05f)); // a tall box: one letter never fills the font's line height
        }

        var layout = new LayeredRoundLayout(Ctx);
        layout.ContinueWhenFilled(board,
            new Vector2(.86f, .12f), new Vector2(.98f, .22f), // beside the tray, as in Rounds 1 and 11
            () => Host.SubmitAnswer(-1, Item.CheckSpelling(board.PlacedKeys())), LettersInWord);
    }
}
