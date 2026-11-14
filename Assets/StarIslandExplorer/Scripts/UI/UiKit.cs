using System;
using System.Collections.Generic;
using RTLTMPro;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The single place that creates UI objects. Every position is a normalized anchor rect
/// (x from left, y from bottom) inside the parent, so layouts can be measured straight from art.
/// </summary>
public sealed class UiKit
{
    static readonly Dictionary<int, Sprite> SpriteCache = new Dictionary<int, Sprite>();
    /// <summary>The blueprint's near-black reading color (#1A1A24).</summary>
    public static readonly Color ReadingInk = new Color(.1f, .1f, .14f);

    readonly TMP_FontAsset arabicFont;

    public UiKit(TMP_FontAsset arabicFont)
    {
        this.arabicFont = arabicFont;
    }

    // ---------- Sprites ----------

    /// <summary>One sprite per texture, reused across rebuilds instead of creating a new one every item.</summary>
    public static Sprite SpriteOf(Texture2D texture)
    {
        if (texture == null) return null;
        int key = texture.GetInstanceID();
        if (!SpriteCache.TryGetValue(key, out var sprite) || sprite == null)
        {
            sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(.5f, .5f));
            SpriteCache[key] = sprite;
        }
        return sprite;
    }

    /// <summary>Loads Resources/&lt;resource&gt; as a sprite, or null when the art is missing.</summary>
    public static Sprite LoadSprite(string resource)
    {
        return string.IsNullOrEmpty(resource) ? null : SpriteOf(Resources.Load<Texture2D>(resource));
    }

    // ---------- Layout ----------

    public static void Place(RectTransform rt, Vector2 min, Vector2 max)
    {
        rt.anchorMin = min;
        rt.anchorMax = max;
        rt.offsetMin = rt.offsetMax = Vector2.zero;
    }

    public static void Stretch(RectTransform rt)
    {
        Place(rt, Vector2.zero, Vector2.one);
    }

    /// <summary>An empty rect used to group a composition so its children share one coordinate space.</summary>
    public RectTransform Container(string name, Transform parent, Vector2 min, Vector2 max)
    {
        var rt = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
        rt.SetParent(parent, false);
        Place(rt, min, max);
        return rt;
    }

    // ---------- Images ----------

    /// <summary>Decorative art (never blocks taps). Missing art produces an invisible placeholder rather than an error.</summary>
    public Image Art(string name, Transform parent, Sprite sprite, Vector2 min, Vector2 max, bool preserveAspect = true)
    {
        var image = NewImage(name, parent, min, max);
        image.sprite = sprite;
        image.color = sprite != null ? Color.white : Color.clear;
        image.preserveAspect = preserveAspect;
        image.raycastTarget = false;
        return image;
    }

    public Image Art(string name, Transform parent, string resource, Vector2 min, Vector2 max, bool preserveAspect = true)
    {
        return Art(name, parent, LoadSprite(resource), min, max, preserveAspect);
    }

    /// <summary>Full-parent art layer, stretched to fill (how the approved compositions are drawn).</summary>
    public Image Layer(string name, Transform parent, string resource)
    {
        return Art(name, parent, resource, Vector2.zero, Vector2.one, false);
    }

    /// <summary>A plain colored rectangle.</summary>
    public Image Fill(string name, Transform parent, Color color, Vector2 min, Vector2 max)
    {
        var image = NewImage(name, parent, min, max);
        image.color = color;
        image.raycastTarget = false;
        return image;
    }

    // ---------- Touch ----------

    /// <summary>Called after every tap on a touch area, for the soft tap chime.</summary>
    public Action Tapped;

    /// <summary>
    /// Invisible touch area over art. Pressing it squashes <paramref name="squashTarget"/>
    /// (default: its own visible children) so every tap visibly registers.
    /// </summary>
    /// <summary>
    /// A round button with no words, like the pause button: gold rim, solid colour, white symbol
    /// (a ShapeSprites token such as "play", "home" or "cross").
    /// </summary>
    public Button IconButton(string name, Transform parent, Vector2 min, Vector2 max, string symbol, Color color, Action onTap)
    {
        var button = HitArea(name, parent, min, max, onTap);
        var rim = Art(name + "Rim", button.transform, ShapeSprites.ForToken("circle"), Vector2.zero, Vector2.one);
        rim.color = new Color(.90f, .70f, .30f);
        rim.preserveAspect = true;
        var disc = Art(name + "Disc", rim.transform, ShapeSprites.ForToken("circle"), new Vector2(.07f, .07f), new Vector2(.93f, .93f));
        disc.color = color;
        disc.preserveAspect = true;
        var icon = Art(name + "Symbol", disc.transform, ShapeSprites.ForToken(symbol), new Vector2(.26f, .26f), new Vector2(.74f, .74f));
        icon.color = Color.white;
        icon.preserveAspect = true;
        return button;
    }

    public Button HitArea(string name, Transform parent, Vector2 min, Vector2 max, Action onTap, Transform squashTarget = null, bool squash = true)
    {
        var image = NewImage(name, parent, min, max);
        image.color = Color.clear;
        image.raycastTarget = true;
        var button = image.gameObject.AddComponent<Button>();
        button.transition = Selectable.Transition.None;
        button.onClick.AddListener(() =>
        {
#if UNITY_EDITOR
            Debug.Log("[StarIsland click] " + name);
#endif
            onTap?.Invoke();
            Tapped?.Invoke();
        });
        if (squash)
        {
            var press = image.gameObject.AddComponent<PressSquash>();
            if (squashTarget != null) press.target = squashTarget;
        }
        return button;
    }

    /// <summary>A visible, colored placeholder button with a caption.</summary>
    public Button TextButton(string caption, Transform parent, Action onTap, Color color, Vector2 min, Vector2 max)
    {
        var image = NewImage("Button_" + caption, parent, min, max);
        image.color = color;
        var button = image.gameObject.AddComponent<Button>();
        button.onClick.AddListener(() => onTap?.Invoke());
        var label = Label(caption, image.transform, 20);
        label.color = Color.white;
        return button;
    }

    // ---------- Text ----------

    /// <summary>Right-to-left Arabic text (RTLTMPro keeps letter joining and harakat correct).</summary>
    public RTLTextMeshPro ArabicText(string value, Transform parent, float size, Vector2 min, Vector2 max)
    {
        var go = new GameObject("ArabicText", typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var text = go.AddComponent<RTLTextMeshPro>();
        text.font = arabicFont;
        ConfigureArabic(text);
        text.text = value;
        ApplyTextDefaults(text, size);
        Place(text.rectTransform, min, max);
        return text;
    }

    /// <summary>Auto-sizing Arabic text that stays on one line, for words on plaques and button captions.</summary>
    public RTLTextMeshPro ArabicFitText(string value, Transform parent, float minSize, float maxSize, Color color, Vector2 min, Vector2 max)
    {
        var text = ArabicText(value, parent, maxSize, min, max);
        text.enableAutoSizing = true;
        text.fontSizeMin = minSize;
        text.fontSizeMax = maxSize;
        text.textWrappingMode = TextWrappingModes.NoWrap;
        text.color = color;
        return text;
    }

    /// <summary>A label that fills its parent; Arabic captions automatically use RTLTMPro.</summary>
    public TMP_Text Label(string value, Transform parent, int size = 22)
    {
        var go = new GameObject("Label", typeof(RectTransform));
        go.transform.SetParent(parent, false);
        TMP_Text text;
        if (ContainsArabic(value))
        {
            var rtl = go.AddComponent<RTLTextMeshPro>();
            rtl.font = arabicFont;
            ConfigureArabic(rtl);
            rtl.text = value; // invoke RTLTMPro's own shaping setter, not a generic TMP path
            text = rtl;
        }
        else
        {
            text = go.AddComponent<TextMeshProUGUI>();
            text.text = value;
        }
        ApplyTextDefaults(text, size);
        Stretch(text.rectTransform);
        return text;
    }

    // ---------- Internals ----------

    static void ConfigureArabic(RTLTextMeshPro text)
    {
        text.PreserveNumbers = true; // children know 1 2 3, so digits are never converted
        text.Farsi = false; // Persian mode draws a final ya without its dots
        // Places each vowel mark on its own letter, using the positions stored in the font asset.
        text.fontFeatures.Add(UnityEngine.TextCore.OTL_FeatureTag.mark);
        text.fontFeatures.Add(UnityEngine.TextCore.OTL_FeatureTag.mkmk);
    }

    static Image NewImage(string name, Transform parent, Vector2 min, Vector2 max)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        Place(go.GetComponent<RectTransform>(), min, max);
        return go.GetComponent<Image>();
    }

    static void ApplyTextDefaults(TMP_Text text, float size)
    {
        text.fontSize = size;
        text.color = ReadingInk;
        text.alignment = TextAlignmentOptions.Midline; // centers the visible letters, so every font sits in the middle
        text.textWrappingMode = TextWrappingModes.Normal;
        text.raycastTarget = false;
    }

    static bool ContainsArabic(string value)
    {
        foreach (var c in value)
            if (c >= '؀' && c <= 'ۿ') return true;
        return false;
    }
}
