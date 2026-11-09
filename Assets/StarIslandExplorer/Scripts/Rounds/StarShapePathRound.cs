using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Round 4 (l1_r4): tap every symbol that matches the target. The item's "text" is the target and its
/// "choices" are the grid, right to left then top to bottom, as "shape_color" tokens. A mistaken tap
/// is only counted; the saved time and wrong taps carry the measurement.
/// </summary>
public sealed class StarShapePathRound : RoundView
{
    const int Columns = 3;
    const string PanelArt = "Art/round4_empty_shape_panel";

    // One empty cell and the target medallion, cut from the panel art (x from left, y from bottom).
    static readonly Vector2 CellArtMin = new Vector2(.226f, .469f), CellArtMax = new Vector2(.344f, .633f);
    static readonly Vector2 MedallionArtMin = new Vector2(.446f, .681f), MedallionArtMax = new Vector2(.560f, .857f);

    static readonly float[] CentersX = { .70f, .50f, .30f };
    static readonly float[] CentersY = { .535f, .31f };
    const float CellHalfWidth = .085f, CellHalfHeight = .095f;
    static readonly Color FoundTint = new Color(1f, 1f, 1f, .38f);

    protected override void Build()
    {
        var grid = Item.Raw?.choices;
        string target = Item.Text;
        new LayeredRoundLayout(Ctx).Board("Round4Board");
        if (grid == null || grid.Length == 0 || target == null) return;

        var pieces = ArtCrop.RoundedPieces(Resources.Load<Texture2D>(PanelArt), new List<(Vector2 min, Vector2 max)>
        {
            (CellArtMin, CellArtMax),
            (MedallionArtMin, MedallionArtMax),
        }, .2f);
        Ui.Art("Round4Medallion", Stage, pieces[1], new Vector2(.44f, .63f), new Vector2(.56f, .81f));
        ShapeImage("Round4Target", target, new Vector2(.47f, .67f), new Vector2(.53f, .77f));

        int remaining = 0;
        foreach (var token in grid) if (token == target) remaining++;
        var found = new bool[grid.Length];
        var butterflyStops = new Vector2[grid.Length];

        for (int i = 0; i < grid.Length; i++)
        {
            int n = i;
            float x = CentersX[i % Columns], y = CentersY[Mathf.Min(i / Columns, CentersY.Length - 1)];
            var min = new Vector2(x - CellHalfWidth, y - CellHalfHeight);
            var max = new Vector2(x + CellHalfWidth, y + CellHalfHeight);
            butterflyStops[i] = new Vector2(x + CellHalfWidth * .7f, y + CellHalfHeight * .7f); // beside the symbol, never over it
            var cell = Ui.Art("Round4Cell_" + i, Stage, pieces[0], min, max, false);
            var shape = ShapeImage("Round4Shape_" + i, grid[i],
                new Vector2(x - CellHalfWidth * .45f, y - CellHalfHeight * .6f),
                new Vector2(x + CellHalfWidth * .45f, y + CellHalfHeight * .6f));
            Ui.HitArea("Round4Tap_" + i, Stage, min, max, () =>
            {
                if (found[n]) return;
                if (grid[n] != target) { Host.RecordWrongTap(); return; }
                found[n] = true;
                shape.color *= FoundTint;
                cell.color = FoundTint;
                Host.PlayPlaceholderAudio(0);
                if (--remaining == 0) Host.SubmitAnswer(n, null);
            }, shape.transform);
        }
        ButterflyPointer.Create(Ui, Stage, butterflyStops, () => Host.TimeRunning);
    }

    UnityEngine.UI.Image ShapeImage(string name, string token, Vector2 min, Vector2 max)
    {
        var image = Ui.Art(name, Stage, ShapeSprites.ForToken(token), min, max);
        image.color = ShapeSprites.ColorForToken(token);
        return image;
    }
}
