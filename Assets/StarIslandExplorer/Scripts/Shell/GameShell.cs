using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

/// <summary>
/// Everything that stays on screen across rounds: canvas, background, pause, progress decoration,
/// Simsim, the explorer hand and the activity stage rounds build into. It knows nothing about
/// specific rounds; each round's <see cref="RoundPresentation"/> tells it how to look.
/// </summary>
public sealed class GameShell
{
    public const string DefaultBackground = "Art/luminous_sand_oasis_background";
    static readonly Vector2 DefaultSimsimMin = new Vector2(.82f, .74f);
    static readonly Vector2 DefaultSimsimMax = new Vector2(.99f, .98f);
    static readonly Vector2 FrameInset = new Vector2(.009f, .016f);
    static readonly Vector2 JarMin = new Vector2(.81f, .84f), JarMax = new Vector2(.89f, .985f);

    public Canvas Canvas { get; }
    public RectTransform Stage { get; }
    public UiKit Ui { get; }

    readonly Image background;
    readonly Image starProgress, speechPlaque, simsimGuide;
    readonly StarJar starJar;
    readonly Image simsimFrame;
    readonly GameObject listenAgain;
    readonly TMP_Text status;
    readonly GameObject pauseArt, pauseButton, explorerHand;
    readonly CanvasGroup stageGroup;
    readonly SimsimLife simsimLife;
    readonly Action onPaused, onResumed, onHome;
    string backgroundResource;
    GameObject pausePanel;

    public GameShell(UiKit ui, Action onListenAgain, Action onPaused, Action onResumed, Action onHome)
    {
        Ui = ui;
        this.onPaused = onPaused;
        this.onResumed = onResumed;
        this.onHome = onHome;
        Canvas = CreateCanvas();
        EnsureEventSystemAndListener();
        var root = Canvas.transform;

        // Drawing order matters: later siblings draw on top.
        background = ui.Layer("Background", root, DefaultBackground);
        backgroundResource = DefaultBackground;
        pauseArt = ui.Art("PauseArt", root, "Art/shell_pause_button", new Vector2(.057f, .84f), new Vector2(.145f, .99f)).gameObject;
        starProgress = ui.Art("StarProgressArt", root, "Art/round8_star_progress", new Vector2(.72f, .85f), new Vector2(.88f, .98f));
        speechPlaque = ui.Art("SimsimSpeechPlaqueArt", root, "Art/shell_simsim_speech_plaque", new Vector2(.815f, .62f), new Vector2(.99f, .76f));
        starJar = StarJar.Create(ui, root, JarMin, JarMax);
        simsimFrame = ui.Art("SimsimFrame", root, ShapeSprites.ForToken("circle"), DefaultSimsimMin, DefaultSimsimMax);
        simsimFrame.color = new Color(.90f, .74f, .46f);
        ui.Art("SimsimFrameInside", simsimFrame.transform, ShapeSprites.ForToken("circle"), new Vector2(.035f, .035f), new Vector2(.965f, .965f)).color = new Color(.98f, .96f, .93f);
        simsimGuide = ui.Art("SimsimGuide", root, "Art/simsim_guide", DefaultSimsimMin, DefaultSimsimMax, false);
        simsimLife = simsimGuide.gameObject.AddComponent<SimsimLife>();
        simsimLife.Init(simsimGuide, "Art/simsim_talking", "Art/simsim_happy");

        // Hidden debug line (round, item, events). Kept invisible on purpose.
        status = ui.ArabicText("", root, 20, new Vector2(.18f, .88f), new Vector2(.72f, .98f));
        status.color = Color.clear;

        pauseButton = ui.HitArea("PauseButton", root, new Vector2(.057f, .84f), new Vector2(.145f, .99f), OpenPause, squash: false).gameObject;

        Stage = ui.Container("ActivityStage", root, Vector2.zero, Vector2.one);
        stageGroup = Stage.gameObject.AddComponent<CanvasGroup>();

        // Above the stage, so round art can never cover it.
        var listen = ui.HitArea("ListenAgain", root, new Vector2(.15f, .84f), new Vector2(.238f, .99f), onListenAgain);
        ui.Art("ListenAgainArt", listen.transform, "Art/listen_again_button", Vector2.zero, Vector2.one);
        listenAgain = listen.gameObject;

        var hand = ui.Art("ExplorerPointingHand", root, "Art/explorer_pointing_hand", Vector2.zero, new Vector2(.24f, .28f), false);
        hand.gameObject.AddComponent<ExplorerHandGuide>().Init(Canvas.transform as RectTransform, hand.rectTransform);
        explorerHand = hand.gameObject;

        Apply(RoundPresentation.Default);
    }

    /// <summary>Configure the shell for a round or a journey screen.</summary>
    public void Apply(RoundPresentation p)
    {
        SetBackground(p.Background);
        bool lighthouse = p.Progress == ProgressStyle.Lighthouse;
        bool stars = p.Progress == ProgressStyle.Stars;
        starProgress.gameObject.SetActive(stars);
        speechPlaque.gameObject.SetActive(stars && p.ShowSimsimSpeechPlaque);
        pauseArt.SetActive(p.ShowPause);
        pauseButton.SetActive(p.ShowPause);
        explorerHand.SetActive(p.ShowHand);
        starJar.gameObject.SetActive(lighthouse);
        simsimGuide.gameObject.SetActive(p.ShowShellSimsim);
        // In rounds Simsim sits in a calm round frame, as the blueprint asks.
        bool framed = p.ShowShellSimsim && p.Progress != ProgressStyle.None;
        Vector2 simsimMin = p.SimsimMin ?? DefaultSimsimMin, simsimMax = p.SimsimMax ?? DefaultSimsimMax;
        Vector2 inset = framed ? FrameInset : Vector2.zero;
        simsimFrame.gameObject.SetActive(framed);
        UiKit.Place(simsimFrame.rectTransform, simsimMin, simsimMax);
        simsimGuide.preserveAspect = p.SimsimMin.HasValue;
        UiKit.Place(simsimGuide.rectTransform, simsimMin + inset, simsimMax - inset);
        listenAgain.SetActive(false); // the controller shows it for items with a recording
    }

    public void ClearStage()
    {
        for (int i = Stage.childCount - 1; i >= 0; i--)
            UnityEngine.Object.Destroy(Stage.GetChild(i).gameObject);
        ExplorerHandGuide.Active?.Rest();
    }

    /// <summary>While locked (Simsim is speaking), the round is dimmed and ignores taps. Pause still works.</summary>
    public void SetStageLocked(bool locked)
    {
        stageGroup.alpha = locked ? .84f : 1f;
        stageGroup.blocksRaycasts = !locked;
    }

    public void SimsimTalks(float seconds) { simsimLife.Talk(seconds); }

    public void ShowListenAgain(bool show) { listenAgain.SetActive(show); }

    /// <summary>A gentle reminder that the word can be heard again.</summary>
    public void BounceListenAgain()
    {
        if (listenAgain.activeInHierarchy && listenAgain.GetComponent<HappyHop>() == null) listenAgain.AddComponent<HappyHop>();
    }

    /// <summary>A warm smile after a mistake, without the celebration hop.</summary>
    public void SimsimSmiles(float seconds) { simsimLife.Cheer(seconds); }

    public void SetStatus(string text) { status.text = text; }

    public void AddJarStar() { starJar.AddStar(); }

    public void EmptyStarJar() { starJar.Empty(); }

    public bool IsPaused => pausePanel != null && pausePanel.activeSelf;

    /// <summary>Where a reward star lands, in normalized screen space.</summary>
    public Vector2 ProgressTarget => starJar.gameObject.activeSelf ? (JarMin + JarMax) * .5f : new Vector2(.80f, .915f);

    /// <summary>Simsim hops with delight. Rounds that draw their own Simsim simply skip this.</summary>
    public void CelebrateSimsim()
    {
        if (!simsimGuide.gameObject.activeInHierarchy) return;
        simsimLife.Cheer(1.3f);
        if (simsimGuide.GetComponent<HappyHop>() == null) simsimGuide.gameObject.AddComponent<HappyHop>();
    }

    void SetBackground(string resource)
    {
        if (string.IsNullOrEmpty(resource)) resource = DefaultBackground;
        if (resource == backgroundResource) return;
        var sprite = UiKit.LoadSprite(resource);
        if (sprite == null) return;
        background.sprite = sprite;
        backgroundResource = resource;
    }

    void OpenPause()
    {
        if (pausePanel == null) BuildPausePanel();
        pausePanel.SetActive(true);
        onPaused?.Invoke();
    }

    void ClosePause(Action then)
    {
        pausePanel.SetActive(false);
        then?.Invoke();
    }

    void BuildPausePanel()
    {
        var scrim = Ui.Fill("PauseScrim", Canvas.transform,
            new Color(.035f, .07f, .13f, .68f), Vector2.zero, Vector2.one);
        scrim.raycastTarget = true; // blocks activity taps while paused
        pausePanel = scrim.gameObject;
        Ui.Art("PauseIslandBoard", scrim.transform, "Art/shared_pause_panel",
            new Vector2(.19f, .21f), new Vector2(.81f, .79f), false);
        var ink = new Color(.28f, .17f, .10f);
        Ui.ArabicFitText("استراحة قصيرة", scrim.transform, 36, 58, ink,
            new Vector2(.34f, .59f), new Vector2(.66f, .70f));

        PauseChoice(scrim.transform, "إكمال الرحلة", new Vector2(.61f, .50f), "Art/pause_icon_play", "play", new Color(.27f, .68f, .36f), ink, () => ClosePause(onResumed));
        PauseChoice(scrim.transform, "استراحة", new Vector2(.39f, .50f), "Art/pause_icon_home", "home", new Color(.80f, .50f, .18f), ink, () => ClosePause(onHome));
    }

    void PauseChoice(Transform parent, string label, Vector2 center, string art, string shape, Color color, Color ink, Action onTap)
    {
        var half = new Vector2(.06f, .095f);
        var button = Ui.HitArea("PauseChoice", parent, center - half, center + half, onTap);
        var icon = UiKit.LoadSprite(art);
        if (icon != null)
        {
            Ui.Art("PauseChoiceIcon", button.transform, icon, Vector2.zero, Vector2.one);
        }
        else
        {
            Ui.Art("PauseChoiceDisc", button.transform, ShapeSprites.ForToken("circle"), Vector2.zero, Vector2.one).color = new Color(1f, .95f, .8f);
            var drawn = Ui.Art("PauseChoiceIcon", button.transform, ShapeSprites.ForToken(shape), new Vector2(.24f, .24f), new Vector2(.76f, .76f));
            drawn.color = color;
        }
        Ui.ArabicFitText(label, parent, 20, 32, ink, new Vector2(center.x - .10f, center.y - .175f), new Vector2(center.x + .10f, center.y - .105f));
    }

    static Canvas CreateCanvas()
    {
        var canvas = new GameObject("StarIslandCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster)).GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvas.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280, 720);
        return canvas;
    }

    static void EnsureEventSystemAndListener()
    {
        if (UnityEngine.Object.FindFirstObjectByType<EventSystem>() == null)
        {
            var events = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
            UnityEngine.Object.DontDestroyOnLoad(events);
        }
        if (UnityEngine.Object.FindFirstObjectByType<AudioListener>() == null)
        {
            var listener = new GameObject("AudioListener", typeof(AudioListener));
            UnityEngine.Object.DontDestroyOnLoad(listener);
        }
    }
}
