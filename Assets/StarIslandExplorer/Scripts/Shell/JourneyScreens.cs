using System;
using UnityEngine;

/// <summary>
/// The screens around the rounds: child code, opening story, island map, level start and end, and
/// the final celebration. Each is built into the stage. Art that has not arrived yet is skipped or
/// replaced by a simple shape, so these screens work today and improve as the files are added.
/// </summary>
public sealed class JourneyScreens
{
    static readonly Color Ink = new Color(.31f, .18f, .08f);
    static readonly Color Gold = new Color(1f, .78f, .22f);

    public static readonly string[] LevelBackgrounds =
    {
        GameShell.DefaultBackground, RoundCatalog.ValleyBackground, RoundCatalog.MountainBackground,
    };

    // Draft wording, identical to the script sent for approval. Replace it here once it is corrected.
    public static readonly string[] StoryLines =
    {
        "كَانَتْ مَنَارَةُ جَزِيرَةِ النُّجُومِ تُضِيءُ السَّمَاءَ كُلَّ لَيْلَةٍ.",
        "ثُمَّ خَفَتَ ضَوْؤُهَا، وَتَنَاثَرَتِ الْبَلُّورَاتُ الصَّوْتِيَّةُ وَالْكَلِمَاتُ السِّحْرِيَّةُ.",
        "اِحْتَاجَ الْبُومُ سِمْسِم إِلَى صَدِيقٍ بَطَلٍ يُسَاعِدُهُ.",
        "هَيَّا نَبْدَأُ الرِّحْلَةَ مِنْ وَاحَةِ الرِّمَالِ الْمُضِيئَةِ!",
        "أَهْلًا بِكَ يَا بَطَلُ! أَنَا سِمْسِم، وَبِمُسَاعَدَتِكَ سَنُعِيدُ النُّورَ إِلَى مَنَارَتِنَا الْجَمِيلَةِ خُطْوَةً بِخُطْوَةٍ!",
    };

    public static readonly string[] LevelIntroLines =
    {
        "وَصَلْنَا إِلَى وَاحَةِ الرِّمَالِ الْمُضِيئَةِ. هَيَّا نُوقِظُ الْأَصْوَاتَ!",
        "هَذَا وَادِي الْأَزْهَارِ الْهَامِسَةِ. لِنَكْتَشِفِ الْكَلِمَاتِ مَعًا!",
        "وَصَلْنَا إِلَى قِمَّةِ جَبَلِ النُّجُومِ. الْمَنَارَةُ قَرِيبَةٌ جِدًّا!",
    };

    public static readonly string[] LevelEndLines =
    {
        "أَحْسَنْتَ! أَضَأْنَا أَوَّلَ مِصْبَاحٍ فِي الْمَنَارَةِ.",
        "رَائِعٌ! أَضَاءَ الْجُزْءُ الْأَوْسَطُ مِنَ الْمَنَارَةِ.",
        "مُدْهِشٌ! شَعَّتِ الْمَنَارَةُ بِنُورِهَا الْكَامِلِ.",
    };

    public const string FinalLine = "شُكْرًا لَكَ يَا بَطَلُ! عَادَ النُّورُ إِلَى مَنَارَتِنَا، وَهَذَا تَاجُ الْمُسْتَكْشِفِ لَكَ.";

    static readonly string[] LevelNames = { "وَاحَةُ الرِّمَالِ الْمُضِيئَةِ", "وَادِي الْأَزْهَارِ الْهَامِسَةِ", "قِمَّةُ جَبَلِ النُّجُومِ" };
    static readonly string[] Stickers = { "Art/sticker_oasis", "Art/sticker_valley", "Art/sticker_mountain" };

    // Level 1 is on the right, so the journey reads right to left.
    static readonly Vector2[] MapPoints = { new Vector2(.75f, .46f), new Vector2(.50f, .59f), new Vector2(.25f, .46f) };

    const int MaxCodeDigits = 6;

    readonly UiKit ui;
    readonly RectTransform stage;

    public JourneyScreens(UiKit ui, RectTransform stage)
    {
        this.ui = ui;
        this.stage = stage;
    }

    // ---------- Child code ----------

    /// <summary>A number pad for the adult who starts the session. A code is used instead of a name.</summary>
    public void ChildCode(Action<string> onDone)
    {
        Board();
        Sign("رَمْزُ الطِّفْلِ", new Vector2(.30f, .74f), new Vector2(.70f, .86f), 40);

        string code = "";
        // Keypad on the right, the typed code and Start on the left: everything stays on the board.
        Sign("", new Vector2(.19f, .46f), new Vector2(.41f, .63f), 40);
        var display = ui.ArabicFitText("", stage, 24, 44, Ink, new Vector2(.22f, .49f), new Vector2(.38f, .60f));
        var start = Action("ابدأ", new Vector2(.21f, .26f), new Vector2(.39f, .38f), () => onDone(code));
        var startCaption = start.GetComponentInChildren<TMPro.TMP_Text>();

        void Refresh()
        {
            display.text = code;
            start.interactable = code.Length > 0;
            startCaption.color = start.interactable ? Color.white : new Color(1f, 1f, 1f, .45f);
        }
        Refresh();

        // Rows of 1-9, then a clear key and 0.
        for (int n = 1; n <= 9; n++)
        {
            int digit = n, row = (n - 1) / 3, column = (n - 1) % 3;
            Key(n.ToString(), new Vector2(.72f - column * .12f, .62f - row * .12f), () =>
            {
                if (code.Length < MaxCodeDigits) code += digit;
                Refresh();
            });
        }
        Key("0", new Vector2(.60f, .26f), () =>
        {
            if (code.Length < MaxCodeDigits) code += "0";
            Refresh();
        });
        Key("مسح", new Vector2(.48f, .26f), () =>
        {
            code = "";
            Refresh();
        });
    }

    void Key(string label, Vector2 center, Action onTap)
    {
        var half = new Vector2(.05f, .055f);
        var key = ui.HitArea("CodeKey", stage, center - half, center + half, onTap);
        var disc = ui.Art("KeyDisc", key.transform, ShapeSprites.ForToken("circle"), Vector2.zero, Vector2.one);
        disc.color = new Color(1f, .80f, .47f);
        ui.ArabicFitText(label, key.transform, 18, 36, Ink, new Vector2(.15f, .15f), new Vector2(.85f, .85f));
    }

    // ---------- Story, level start and end ----------

    static string StoryArt(int panel) { return "Art/story_panel_" + (Mathf.Min(panel, 3) + 1); }

    public static bool HasStoryArt(int panel) { return UiKit.LoadSprite(StoryArt(panel)) != null; }

    SimsimLife speaker;

    void SpeakingSimsim(float bottom, bool slideIn)
    {
        var owl = ui.Art("SpeakingSimsim", stage, "Art/simsim_guide", new Vector2(.34f, bottom), new Vector2(.66f, .93f));
        speaker = owl.gameObject.AddComponent<SimsimLife>();
        speaker.Init(owl, "Art/simsim_talking");
        if (slideIn) owl.gameObject.AddComponent<SlideIn>();
    }

    /// <summary>Moves the large Simsim's beak while his line plays, if this screen has him.</summary>
    public void SpeakerTalks(float seconds) { if (speaker != null) speaker.Talk(seconds); }

    public void Story(int panel, string line, Action onNext)
    {
        if (HasStoryArt(panel)) ui.Layer("StoryPanel", stage, StoryArt(panel));
        else SpeakingSimsim(.33f, slideIn: panel == 0); // he tells the story until the panels exist
        Sign(line, new Vector2(.07f, .04f), new Vector2(.74f, .32f), 42, twoLines: true);
        Action("التالي", new Vector2(.76f, .08f), new Vector2(.93f, .21f), onNext);
    }

    public void LevelIntro(int level, Action onGo)
    {
        SpeakingSimsim(.39f, slideIn: true);
        Sign(LevelIntroLines[level], new Vector2(.12f, .20f), new Vector2(.88f, .38f), 36);
        Action("هيا بنا", new Vector2(.38f, .04f), new Vector2(.62f, .17f), onGo);
    }

    public void LevelEnd(int level, Action onNext)
    {
        Celebrate(Stickers[level]);
        Sign(LevelEndLines[level], new Vector2(.14f, .20f), new Vector2(.86f, .38f), 36);
        Action("متابعة", new Vector2(.38f, .04f), new Vector2(.62f, .17f), onNext);
    }

    public void Final(Action onRestart)
    {
        Celebrate("Art/explorer_crown");
        Sign(FinalLine, new Vector2(.04f, .21f), new Vector2(.96f, .37f), 36);
        Action("رحلة جديدة", new Vector2(.36f, .04f), new Vector2(.64f, .17f), onRestart);
        RoundEffects.StarShower(ui, stage);
    }

    // A large Simsim flies in and hops; the sticker or crown joins him once that art exists.
    void Celebrate(string rewardArt)
    {
        const string happy = "Art/simsim_happy";
        var owl = ui.Art("CelebrationSimsim", stage, UiKit.LoadSprite(happy) != null ? happy : "Art/simsim_guide",
            new Vector2(.34f, .39f), new Vector2(.66f, .93f));
        owl.gameObject.AddComponent<SimsimLife>().Init(owl);
        owl.gameObject.AddComponent<SlideIn>();

        if (UiKit.LoadSprite(rewardArt) == null) return;
        var reward = ui.Art("Reward", stage, rewardArt, new Vector2(.66f, .44f), new Vector2(.84f, .80f));
        reward.gameObject.AddComponent<GentlePulse>();
    }

    // ---------- Island map ----------

    /// <summary>Levels before <paramref name="current"/> are done; only the current one can be entered.</summary>
    public void Map(int current, Action<int> onChoose)
    {
        if (UiKit.LoadSprite("Art/journey_map") != null) ui.Layer("JourneyMap", stage, "Art/journey_map");
        else Board();
        Sign("خَرِيطَةُ الرِّحْلَةِ", new Vector2(.30f, .76f), new Vector2(.70f, .90f), 40);

        for (int leg = 0; leg + 1 < MapPoints.Length; leg++)
            for (float t = .2f; t < .85f; t += .13f)
            {
                var point = Vector2.Lerp(MapPoints[leg], MapPoints[leg + 1], t);
                var dot = ui.Art("MapPathDot", stage, ShapeSprites.ForToken("circle"), point, point);
                dot.rectTransform.sizeDelta = Vector2.one * 16f;
                dot.color = leg < current ? Gold : new Color(.72f, .60f, .45f, .7f);
            }

        for (int i = 0; i < MapPoints.Length; i++) MapStop(i, current, onChoose);
    }

    void MapStop(int level, int current, Action<int> onChoose)
    {
        bool done = level < current, here = level == current;
        Vector2 center = MapPoints[level], half = new Vector2(.07f, .12f);

        var disc = ui.Art("MapStop_" + level, stage, ShapeSprites.ForToken("circle"), center - half, center + half);
        disc.color = done ? Gold : here ? new Color(.36f, .78f, .86f) : new Color(.78f, .74f, .68f);
        if (done)
        {
            var star = ui.Art("MapStar", disc.transform, ShapeSprites.ForToken("star"), new Vector2(.2f, .2f), new Vector2(.8f, .8f));
            star.color = Color.white;
        }
        else
        {
            ui.ArabicFitText((level + 1).ToString(), disc.transform, 28, 54, Ink, new Vector2(.2f, .2f), new Vector2(.8f, .8f));
        }
        ui.ArabicFitText(LevelNames[level], stage, 16, 26, Ink,
            new Vector2(center.x - .12f, center.y - .20f), new Vector2(center.x + .12f, center.y - .125f));

        if (!here) return;
        disc.gameObject.AddComponent<GentlePulse>();
        ui.HitArea("MapStopTap", stage, center - half, center + half, () => onChoose(level), squash: false);
        if (UiKit.LoadSprite("Art/explorer_avatar") != null)
            ui.Art("MapExplorer", stage, "Art/explorer_avatar",
                new Vector2(center.x - .05f, center.y + .10f), new Vector2(center.x + .05f, center.y + .30f));
    }

    // ---------- Pieces ----------

    void Board()
    {
        ui.Art("JourneyBoard", stage, "Art/shared_activity_board", new Vector2(.10f, .07f), new Vector2(.90f, .83f), false);
    }

    void Sign(string text, Vector2 min, Vector2 max, float maxFont, bool twoLines = false)
    {
        var sign = ui.Art("JourneySign", stage, "Art/shared_word_sign", min, max, false);
        ui.ArabicFitText(twoLines ? SplitInTwo(text) : text, sign.transform, 18, maxFont, Ink, new Vector2(.11f, .18f), new Vector2(.89f, .82f));
    }

    // Long sentences stay large and readable on two lines, broken at the space nearest the middle.
    static string SplitInTwo(string text)
    {
        const int ShortEnough = 40;
        if (text.Length <= ShortEnough) return text;
        int middle = text.Length / 2, after = text.IndexOf(' ', middle), before = text.LastIndexOf(' ', middle);
        int split = after < 0 || (before >= 0 && middle - before < after - middle) ? before : after;
        return split < 0 ? text : text.Substring(0, split) + "\n" + text.Substring(split + 1);
    }

    UnityEngine.UI.Button Action(string label, Vector2 min, Vector2 max, Action onTap)
    {
        var button = ui.HitArea("JourneyAction", stage, min, max, onTap);
        ui.Art("JourneyActionArt", button.transform, LayeredRoundLayout.CompactConfirmSprite(), Vector2.zero, Vector2.one, false);
        ui.ArabicFitText(label, button.transform, 22, 40, Color.white, new Vector2(.16f, .22f), new Vector2(.84f, .78f));
        return button;
    }
}
