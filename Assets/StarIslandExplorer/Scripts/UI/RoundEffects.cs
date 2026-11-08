using UnityEngine;

/// <summary>
/// Small celebrations from the blueprint. Each uses Codex's art when that file exists and a shape
/// drawn in code until then. Everything is built in the stage, so the next item clears it.
/// </summary>
public static class RoundEffects
{
    static Sprite ArtOr(string resource, string shape) { return UiKit.LoadSprite(resource) ?? ShapeSprites.ForToken(shape); }

    /// <summary>A soft glow behind <paramref name="target"/>, which must be a direct child of the stage.</summary>
    public static void Glow(UiKit ui, RectTransform stage, RectTransform target, string art, Color color)
    {
        Vector2 extra = (target.anchorMax - target.anchorMin) * .35f;
        var glow = ui.Art("CorrectGlow", stage, ArtOr(art, "glow"), target.anchorMin - extra, target.anchorMax + extra, false);
        glow.color = color;
        glow.transform.SetSiblingIndex(target.GetSiblingIndex());
        var motion = glow.gameObject.AddComponent<FloatAway>();
        motion.seconds = 1.3f;
        motion.growth = .25f;
    }

    /// <summary>Colored petals flying up from <paramref name="target"/>.</summary>
    public static void Petals(UiKit ui, RectTransform stage, RectTransform target)
    {
        Color[] colors = { new Color(.96f, .55f, .68f), new Color(1f, .78f, .25f), new Color(.72f, .55f, .92f) };
        var sprite = ArtOr("Art/round5_flying_petal", "petal");
        Vector2 center = (target.anchorMin + target.anchorMax) * .5f;
        for (int i = 0; i < 14; i++)
        {
            var petal = Spawn(ui, stage, "FlyingPetal", sprite, center, Random.Range(26f, 44f));
            petal.GetComponent<UnityEngine.UI.Image>().color = colors[i % colors.Length];
            var motion = petal.AddComponent<FloatAway>();
            motion.velocity = new Vector2(Random.Range(-.13f, .13f), Random.Range(.12f, .32f));
            motion.spin = Random.Range(-260f, 260f);
            motion.seconds = Random.Range(.9f, 1.3f);
        }
    }

    /// <summary>A few soap bubbles rising from a screen point (normalized).</summary>
    public static void Bubbles(UiKit ui, RectTransform stage, Vector2 point)
    {
        var sprite = ArtOr("Art/round2_sound_bubble", "bubble");
        for (int i = 0; i < 6; i++)
        {
            var bubble = Spawn(ui, stage, "SoundBubble", sprite, point + new Vector2(Random.Range(-.03f, .03f), 0f), Random.Range(38f, 74f));
            bubble.GetComponent<UnityEngine.UI.Image>().color = new Color(.70f, .90f, 1f, .9f);
            var motion = bubble.AddComponent<FloatAway>();
            motion.velocity = new Vector2(Random.Range(-.03f, .03f), Random.Range(.12f, .20f));
            motion.seconds = Random.Range(1.2f, 1.9f);
            motion.growth = .15f;
        }
    }

    /// <summary>Gold stars drifting up across the screen, for the end-of-game celebration.</summary>
    public static void StarShower(UiKit ui, RectTransform stage)
    {
        var sprite = ShapeSprites.ForToken("star");
        for (int i = 0; i < 26; i++)
        {
            var star = Spawn(ui, stage, "CelebrationStar", sprite, new Vector2(Random.Range(.05f, .95f), Random.Range(.0f, .35f)), Random.Range(24f, 54f));
            star.GetComponent<UnityEngine.UI.Image>().color = new Color(1f, .84f, .24f);
            var motion = star.AddComponent<FloatAway>();
            motion.velocity = new Vector2(Random.Range(-.03f, .03f), Random.Range(.14f, .30f));
            motion.spin = Random.Range(-200f, 200f);
            motion.seconds = Random.Range(2.2f, 3.8f);
        }
    }

    static GameObject Spawn(UiKit ui, RectTransform stage, string name, Sprite sprite, Vector2 point, float size)
    {
        var image = ui.Art(name, stage, sprite, point, point);
        image.rectTransform.sizeDelta = Vector2.one * size;
        return image.gameObject;
    }
}
