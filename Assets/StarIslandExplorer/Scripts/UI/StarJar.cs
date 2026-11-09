using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The blueprint's glass jar beside the lighthouse: each Light Star the child earns rises inside it,
/// filling from the bottom. It holds one level's stars and empties for the next level.
/// </summary>
public sealed class StarJar : MonoBehaviour
{
    const string JarArt = "Art/star_jar";
    const int Columns = 4, Rows = 4;
    const float RiseSeconds = .45f, StarHalf = .14f;
    static readonly int[] FillOrder = { 1, 2, 0, 3 }; // each row fills from the centre
    static readonly Color StarColor = new Color(1f, .84f, .24f);

    // The inside of the glass in the jar art (x from left, y from bottom).
    static readonly Vector2 InsideMin = new Vector2(.27f, .20f), InsideMax = new Vector2(.73f, .66f);

    readonly List<GameObject> stars = new List<GameObject>();
    UiKit ui;
    RectTransform glass, rising;
    Vector2 riseMin, riseMax, riseStartOffset;
    float riseElapsed;

    public static StarJar Create(UiKit ui, Transform parent, Vector2 min, Vector2 max)
    {
        var jar = ui.Art("StarJar", parent, JarArt, min, max).gameObject.AddComponent<StarJar>();
        jar.ui = ui;
        // The jar art keeps its shape on wide screens, so the stars are placed in a matching square.
        jar.glass = ui.Container("JarGlass", jar.transform, Vector2.zero, Vector2.one);
        var square = jar.glass.gameObject.AddComponent<AspectRatioFitter>();
        square.aspectMode = AspectRatioFitter.AspectMode.FitInParent;
        square.aspectRatio = 1f;
        return jar;
    }

    public void Empty()
    {
        foreach (var star in stars) Destroy(star);
        stars.Clear();
        rising = null;
    }

    public void AddStar()
    {
        if (stars.Count >= Columns * Rows) return;
        Vector2 cell = new Vector2((InsideMax.x - InsideMin.x) / Columns, (InsideMax.y - InsideMin.y) / Rows);
        int column = FillOrder[stars.Count % Columns], row = stars.Count / Columns;
        Vector2 center = InsideMin + new Vector2((column + .5f) * cell.x, (row + .5f) * cell.y);

        riseMin = center - Vector2.one * StarHalf;
        riseMax = center + Vector2.one * StarHalf;
        riseStartOffset = new Vector2(.5f, InsideMin.y + cell.y * .5f) - center;
        riseElapsed = 0f;

        var star = ui.Art("JarStar", glass, ShapeSprites.ForToken("star"), riseMin + riseStartOffset, riseMax + riseStartOffset);
        star.color = StarColor;
        rising = star.rectTransform;
        stars.Add(star.gameObject);
    }

    void Update()
    {
        if (rising == null) return;
        riseElapsed += Time.unscaledDeltaTime;
        float t = Mathf.Clamp01(riseElapsed / RiseSeconds);
        Vector2 offset = riseStartOffset * (1f - Mathf.SmoothStep(0f, 1f, t));
        UiKit.Place(rising, riseMin + offset, riseMax + offset);
        if (t >= 1f) rising = null;
    }
}
