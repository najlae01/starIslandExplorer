using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Round 4 (l1_r4): the empty board, individual shapes and touch areas are separate layers.
/// The provisional target sequence lives in round4_presentation.json, never as an answer key.
/// </summary>
public sealed class StarShapePathRound : RoundView
{
    const int Columns = 4;
    const int Rows = 3;
    static readonly float[] CentersX = { .285f, .428f, .570f, .718f };
    static readonly float[] CentersY = { .550f, .357f, .163f };

    [System.Serializable] class Presentation { public string status; public int[] targetShapeIndices; public bool advanceOnTap; }

    protected override void Build()
    {
        Ui.Layer("Round4EmptyShapePanel", Stage, "Art/round4_empty_shape_panel");
        var source = Resources.Load<Texture2D>("Art/round4_shape_panel_layer");
        var rects = new List<(Vector2 min, Vector2 max)>();
        for (int row = 0; row < Rows; row++)
            for (int col = 0; col < Columns; col++)
            {
                float x = CentersX[col], y = CentersY[row];
                rects.Add((new Vector2(x - .047f, y - .077f), new Vector2(x + .047f, y + .077f)));
            }
        var shapes = ArtCrop.RoundedPieces(source, rects, .45f);
        var configFile = Resources.Load<TextAsset>("Blueprint/round4_presentation");
        var config = configFile != null ? JsonUtility.FromJson<Presentation>(configFile.text) : null;
        int target = config != null && config.targetShapeIndices != null && config.targetShapeIndices.Length > Item.Index
            ? Mathf.Clamp(config.targetShapeIndices[Item.Index], 0, shapes.Length - 1) : 2;
        Ui.Art("Round4TargetShape", Stage, shapes[target],
            new Vector2(.46f, .72f), new Vector2(.54f, .84f));

        for (int i = 0; i < Columns * Rows; i++)
        {
            int col = i % Columns, row = i / Columns, n = i;
            float x = CentersX[col], y = CentersY[row];
            var min = new Vector2(x - .048f, y - .08f);
            var max = new Vector2(x + .048f, y + .08f);
            var art = Ui.Art("ShapeSprite_" + i, Stage, shapes[i], min, max);
            Ui.HitArea("Round4Shape_" + i, Stage, min, max, () =>
            {
                Host.RecordInteraction("shape " + (n + 1));
                if (config != null && config.advanceOnTap) Host.SubmitAnswer(n, null);
            }, art.transform);
        }
    }
}
