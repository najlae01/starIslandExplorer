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

    // The home screen keeps its menu inside this inset; rounds use the whole screen.
    static readonly Vector2 HomeStageMin = new Vector2(.15f, .27f), HomeStageMax = new Vector2(.85f, .72f);

    public Canvas Canvas { get; }
    public RectTransform Stage { get; }
    public UiKit Ui { get; }

    readonly Image background;
    readonly Image starProgress, speechPlaque, lighthouseBadge, simsimGuide;
    readonly RectTransform lighthouseBar;
    readonly FillBar itemProgress;
    readonly GameObject replayButton;
    readonly TMP_Text status;
    string backgroundResource;
    GameObject pausePanel;

    public GameShell(UiKit ui, Action onReplay)
    {
        Ui = ui;
        Canvas = CreateCanvas();
        EnsureEventSystemAndListener();
        var root = Canvas.transform;

        // Drawing order matters: later siblings draw on top.
        background = ui.Layer("Background", root, DefaultBackground);
        backgroundResource = DefaultBackground;
        ui.Art("PauseArt", root, "Art/shell_pause_button", new Vector2(.057f, .84f), new Vector2(.145f, .99f));
        starProgress = ui.Art("StarProgressArt", root, "Art/round8_star_progress", new Vector2(.72f, .85f), new Vector2(.88f, .98f));
        speechPlaque = ui.Art("SimsimSpeechPlaqueArt", root, "Art/shell_simsim_speech_plaque", new Vector2(.815f, .62f), new Vector2(.99f, .76f));
        lighthouseBar = ui.Container("LighthouseProgressBar", root, new Vector2(.77f, .855f), new Vector2(.99f, .975f));
        // Shows which item the child is on, never a score. Fills left to right, starting at the lighthouse badge.
        itemProgress = FillBar.Create(ui, lighthouseBar, "Art/round7_lighthouse_progress_frame",
            new Vector2(.037f, .36f), new Vector2(.963f, .68f), new Color(.98f, .62f, .10f), Image.OriginHorizontal.Left);
        lighthouseBadge = ui.Art("LighthouseProgressBadgeArt", root, "Art/round7_lighthouse_badge", new Vector2(.73f, .84f), new Vector2(.81f, .985f));
        simsimGuide = ui.Art("SimsimGuide", root, "Art/simsim_guide", DefaultSimsimMin, DefaultSimsimMax, false);

        // Hidden debug line (round, item, events). Kept invisible on purpose.
        status = ui.ArabicText("", root, 20, new Vector2(.18f, .88f), new Vector2(.72f, .98f));
        status.color = Color.clear;

        ui.HitArea("PauseButton", root, new Vector2(.057f, .84f), new Vector2(.145f, .99f), TogglePause, squash: false);
        replayButton = ui.TextButton("إعادة", root, onReplay, new Color(.05f, .24f, .48f, .96f), new Vector2(.90f, .03f), new Vector2(.98f, .14f)).gameObject;

        Stage = ui.Container("ActivityStage", root, HomeStageMin, HomeStageMax);

        var hand = ui.Art("ExplorerPointingHand", root, "Art/explorer_pointing_hand", Vector2.zero, new Vector2(.24f, .28f), false);
        hand.gameObject.AddComponent<ExplorerHandGuide>().Init(Canvas.transform as RectTransform, hand.rectTransform);

        Apply(RoundPresentation.Default);
    }

    /// <summary>Configure the shell for a round (or the home screen) and give rounds the whole screen.</summary>
    public void Apply(RoundPresentation p)
    {
        SetBackground(p.Background);
        bool lighthouse = p.Progress == ProgressStyle.Lighthouse;
        starProgress.gameObject.SetActive(!lighthouse);
        speechPlaque.gameObject.SetActive(!lighthouse && p.ShowSimsimSpeechPlaque);
        lighthouseBar.gameObject.SetActive(lighthouse);
        lighthouseBadge.gameObject.SetActive(lighthouse);
        simsimGuide.gameObject.SetActive(p.ShowShellSimsim);
        simsimGuide.preserveAspect = p.SimsimMin.HasValue;
        UiKit.Place(simsimGuide.rectTransform, p.SimsimMin ?? DefaultSimsimMin, p.SimsimMax ?? DefaultSimsimMax);
        replayButton.SetActive(!p.OwnsControls);
    }

    public void UseRoundStage() { UiKit.Stretch(Stage); }
    public void UseHomeStage() { UiKit.Place(Stage, HomeStageMin, HomeStageMax); }

    public void ClearStage()
    {
        for (int i = Stage.childCount - 1; i >= 0; i--)
            UnityEngine.Object.Destroy(Stage.GetChild(i).gameObject);
        ExplorerHandGuide.Active?.Rest();
    }

    public void SetStatus(string text) { status.text = text; }

    public void SetItemProgress(int number, int total) { itemProgress.Show((float)number / total); }

    void SetBackground(string resource)
    {
        if (string.IsNullOrEmpty(resource)) resource = DefaultBackground;
        if (resource == backgroundResource) return;
        var sprite = UiKit.LoadSprite(resource);
        if (sprite == null) return;
        background.sprite = sprite;
        backgroundResource = resource;
    }

    void TogglePause()
    {
        if (pausePanel != null)
        {
            pausePanel.SetActive(!pausePanel.activeSelf);
            return;
        }
        var scrim = Ui.Fill("PauseScrim", Canvas.transform,
            new Color(.035f, .07f, .13f, .68f), Vector2.zero, Vector2.one);
        scrim.raycastTarget = true; // blocks activity taps while paused
        pausePanel = scrim.gameObject;
        Ui.Art("PauseIslandBoard", scrim.transform, "Art/shared_pause_panel",
            new Vector2(.19f, .21f), new Vector2(.81f, .79f), false);
        var ink = new Color(.28f, .17f, .10f);
        Ui.ArabicFitText("استراحة", scrim.transform, 36, 62, ink,
            new Vector2(.36f, .59f), new Vector2(.64f, .70f));
        Ui.ArabicFitText("هيا نكمل الرحلة", scrim.transform, 23, 36, ink,
            new Vector2(.31f, .45f), new Vector2(.69f, .53f));
        var resume = Ui.HitArea("ResumeJourney", scrim.transform,
            new Vector2(.36f, .29f), new Vector2(.64f, .41f), () => pausePanel.SetActive(false));
        Ui.Art("ResumeArt", resume.transform, "Art/shared_confirm_button",
            Vector2.zero, Vector2.one, false);
        Ui.ArabicFitText("متابعة", resume.transform, 24, 40, Color.white,
            new Vector2(.20f, .24f), new Vector2(.80f, .76f));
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
