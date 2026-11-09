using System;
using UnityEngine;

/// <summary>
/// The screens around the rounds: child code, opening story, island map, level start and end, and
/// the final celebration. Each is built into the stage. Art that has not arrived yet is skipped or
/// replaced by a simple shape, so these screens work today and improve as the files are added.
/// </summary>
public sealed class JourneyScreens
{
    static readonly Color Ink = UiKit.ReadingInk;
    static readonly Color Gold = new Color(.93f, .76f, .42f);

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

    static readonly string[] Stickers = { "Art/sticker_oasis", "Art/sticker_valley", "Art/sticker_mountain" };

    // Level 1 is on the right, so the journey reads right to left.
    // On the painted path of journey_map, one stop per level (x from left, y from bottom).
    static readonly Vector2[] MapPoints = { new Vector2(.815f, .456f), new Vector2(.464f, .574f), new Vector2(.145f, .72f) };

    // The painted path between stops, in journey_map pixels, for the explorer's walk.
    static readonly Vector2[][] MapLegs =
    {
        Pixels(1565, 587, 1480, 575, 1440, 520, 1400, 498, 1330, 505, 1260, 550, 1190, 575, 1100, 580, 1000, 555, 965, 510, 940, 470, 891, 460),
        Pixels(891, 460, 830, 470, 770, 530, 690, 570, 600, 590, 520, 570, 430, 530, 360, 500, 345, 460, 390, 425, 415, 395, 380, 360, 300, 335, 278, 302),
    };

    static readonly Vector2 ExplorerOffset = new Vector2(.10f, .03f), ExplorerHalf = new Vector2(.06f, .12f);

    // One more part of the lighthouse glows for each finished level; the ending shows it fully lit.
    static readonly Vector2[] LighthouseLamps = { new Vector2(.160f, .919f), new Vector2(.161f, .861f) };
    static readonly Color LampGlow = new Color(1f, .82f, .38f);
    const float LampSize = 150f;

    static readonly Vector2[] MapAlbum = { new Vector2(.62f, .115f), new Vector2(.50f, .115f), new Vector2(.38f, .115f) };
    static readonly Vector2 StickerHalf = new Vector2(.055f, .09f);

    const int MaxCodeDigits = 6;

    readonly UiKit ui;
    readonly RectTransform stage;
    int explorerReached;

    static Vector2[] Pixels(params int[] xy)
    {
        var points = new Vector2[xy.Length / 2];
        for (int i = 0; i < points.Length; i++) points[i] = new Vector2(xy[i * 2] / 1920f, 1f - xy[i * 2 + 1] / 1080f);
        return points;
    }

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

    // From this panel on, the art itself shows Simsim and a parchment scroll for the text.
    const int FirstPanelWithSimsimAndScroll = 2;

    /// <summary>Panels without Simsim painted in keep the small guide in the corner.</summary>
    public static bool StoryUsesCornerSimsim(int panel) { return HasStoryArt(panel) && panel < FirstPanelWithSimsimAndScroll; }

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
        bool hasArt = HasStoryArt(panel);
        if (hasArt) ui.Layer("StoryPanel", stage, StoryArt(panel));
        else SpeakingSimsim(.33f, slideIn: panel == 0); // he tells the story if a panel is missing

        if (hasArt && panel >= FirstPanelWithSimsimAndScroll)
            ui.ArabicFitText(SplitInTwo(line), stage, 18, 42, Ink, new Vector2(.11f, .07f), new Vector2(.74f, .26f));
        else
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
        ui.Layer("JourneyMap", stage, "Art/journey_map");

        if (current == 0) explorerReached = 0; // a new child starts at the first stop
        for (int i = 0; i < current && i < LighthouseLamps.Length; i++)
        {
            var lamp = ui.Art("LighthouseLamp_" + i, stage, ShapeSprites.ForToken("glow"), LighthouseLamps[i], LighthouseLamps[i]);
            lamp.rectTransform.sizeDelta = Vector2.one * LampSize;
            lamp.color = LampGlow;
        }
        StickerAlbum(MapAlbum, current);
        for (int i = 0; i < MapPoints.Length; i++) MapStop(i, current, onChoose);
    }

    // The explorer's album: earned stickers, with soft empty places for the ones still to come.
    void StickerAlbum(Vector2[] centers, int earned)
    {
        for (int i = 0; i < Stickers.Length; i++)
        {
            Vector2 min = centers[i] - StickerHalf, max = centers[i] + StickerHalf;
            if (i < earned) ui.Art("AlbumSticker_" + i, stage, Stickers[i], min, max);
            else ui.Art("AlbumEmpty_" + i, stage, ShapeSprites.ForToken("circle"), min, max).color = new Color(.98f, .96f, .93f, .55f);
        }
    }

    void MapStop(int level, int current, Action<int> onChoose)
    {
        bool done = level < current, here = level == current;
        Vector2 center = MapPoints[level], half = new Vector2(.055f, .095f);

        var disc = ui.Art("MapStop_" + level, stage, ShapeSprites.ForToken("circle"), center - half, center + half);
        disc.color = done ? Gold : here ? new Color(.66f, .85f, .84f) : new Color(.91f, .88f, .81f);
        if (done)
        {
            var star = ui.Art("MapStar", disc.transform, ShapeSprites.ForToken("star"), new Vector2(.2f, .2f), new Vector2(.8f, .8f));
            star.color = Color.white;
        }
        else
        {
            ui.ArabicFitText((level + 1).ToString(), disc.transform, 28, 54, Ink, new Vector2(.2f, .2f), new Vector2(.8f, .8f));
        }

        if (!here) return;
        disc.gameObject.AddComponent<GentlePulse>();
        ui.HitArea("MapStopTap", stage, center - half, center + half, () => onChoose(level), squash: false);
        var explorer = ui.Art("MapExplorer", stage, "Art/explorer_avatar", center + ExplorerOffset - ExplorerHalf, center + ExplorerOffset + ExplorerHalf);
        if (level > explorerReached)
        {
            var leg = MapLegs[level - 1];
            var walk = new Vector2[leg.Length];
            for (int i = 0; i < leg.Length; i++) walk[i] = leg[i] + ExplorerOffset;
            explorer.gameObject.AddComponent<PathWalker>().Init(walk, ExplorerHalf);
        }
        explorerReached = level;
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
        LayeredRoundLayout.ButtonLabel(ui, label, button.transform, 22, 40, Color.white);
        return button;
    }
}
