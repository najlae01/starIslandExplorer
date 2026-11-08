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
        for (int i = 0; i < WagonMinX.Length; i++)
            board.AddSlot("Round8Wagon_" + i, Stage, new Vector2(WagonMinX[i], WagonMinY), new Vector2(WagonMaxX[i], WagonMaxY));

        var rects = new List<(Vector2 min, Vector2 max)>();
        for (int i = 0; i < TileCount; i++)
        {
            var min = new Vector2(TileMinX + i * TileStep, TileMinY);
            rects.Add((min, new Vector2(min.x + TileWidth, TileMaxY)));
        }
        var sprites = ArtCrop.RoundedPieces(tray, rects, TileCornerRadius);

        for (int i = 0; i < TileCount; i++)
        {
            var (min, max) = rects[i];
            // Dimmed copy at the rest spot while the real tile is away.
            var used = Ui.Art("Round8TileUsed_" + i, Stage, sprites[i], min, max, false);
            used.color = UsedTileTint;
            board.AddToken("Round8Tile_" + i, Stage, sprites[i], min, max, token =>
            {
                token.visibleAtRest = true;
                token.canRemoveFromSlot = true;
                token.tapToSelect = true;
                token.restPlaceholder = used.gameObject;
            });
        }

        // A provisional, unscored way to reach the next of the four items after filling the wagons.
        new LayeredRoundLayout(Ctx).ContinueWhenFilled(board,
            new Vector2(.72f, .265f), new Vector2(.87f, .375f),
            () => Host.SubmitAnswer(-1, null));
    }
}
