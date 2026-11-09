using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// Game flow: child code, story, map, rounds item by item, level rewards and the ending.
/// Rounds are looked up in <see cref="RoundCatalog"/>; this class never names a specific round.
/// </summary>
public class StarIslandExplorerController : MonoBehaviour, IRoundHost
{
    // Serialized in the scene: jump straight to a round for testing (-1 = play the whole game from the child code screen).
    public int startLevelIndex = -1, startTaskIndex = -1, startItemIndex = -1;
    public TMP_FontAsset arabicFont;

    [Tooltip("Editor only: log every press and the UI element under it ([StarIsland input]).")]
    [SerializeField] bool logInputDiagnostics;

    [Tooltip("Developer testing only: the first option counts as correct, so retries and rewards can be tried before real content exists. Saved rows are marked TEST.")]
    [SerializeField] bool testAnswerLoop;

    const int ItemsPerRound = 4;
    const int MaxTries = 3;
    const float CelebrateSeconds = 1.35f, EncourageSeconds = 1.5f, MoveOnSeconds = 1.3f;
    const int PraiseLines = 5;
    const float IntroGapSeconds = .25f;
    const float ListenNudgeSeconds = 8f;
    const int MaxListenNudges = 2;
    const string SimsimAudio = "Audio/Simsim/simsim_";

    // Blueprint wording for retries. The other two are provisional until the content is approved.
    const string PraiseText = "\u0623\u062D\u0633\u0646\u062A \u064A\u0627 \u0628\u0637\u0644!";
    const string TryAgainText = "\u062D\u0627\u0648\u0644 \u0645\u062C\u062F\u062F\u0627\u064B \u064A\u0627 \u0628\u0637\u0644\u060C \u0623\u0646\u062A \u062A\u0633\u062A\u0637\u064A\u0639!";
    const string MoveOnText = "\u0647\u064A\u0627 \u0646\u0643\u0645\u0644 \u0627\u0644\u0631\u062D\u0644\u0629";

    BlueprintRoot blueprint;
    ContentRoot content;
    GameShell shell;
    VoicePlayer voice;
    AnswerFeedback feedback;
    JourneyScreens journey;
    MusicPlayer music;
    ResultsLog results;
    ItemAttempt attempt;
    ItemContent currentItem;
    RoundView currentRound;
    Coroutine intro;
    bool answering, introPlaying, listenedAgain;
    float listenNudgeTimer;
    int listenNudges;
    int level, round, item;
    int finishedLevels;

    void Start()
    {
        blueprint = BlueprintDataLoader.LoadBlueprint();
        content = BlueprintDataLoader.LoadContent();
        // The game is landscape only, on every device.
        Screen.autorotateToPortrait = false;
        Screen.autorotateToPortraitUpsideDown = false;
        Screen.autorotateToLandscapeLeft = true;
        Screen.autorotateToLandscapeRight = true;
        Screen.orientation = ScreenOrientation.AutoRotation;

        voice = new VoicePlayer(gameObject.AddComponent<AudioSource>());
        music = new MusicPlayer(gameObject.AddComponent<AudioSource>());
        shell = new GameShell(new UiKit(arabicFont), ListenAgain, OnPaused, OnResumed, ShowMap);
        shell.Ui.Tapped = voice.PlayTapChime;
        feedback = new AnswerFeedback(shell.Ui, shell.Stage);
        journey = new JourneyScreens(shell.Ui, shell.Stage);

        if (startLevelIndex >= 0)
        {
            results = new ResultsLog("dev");
            finishedLevels = Mathf.Clamp(startLevelIndex, 0, blueprint.levels.Length - 1);
            level = Mathf.Clamp(startLevelIndex, 0, blueprint.levels.Length - 1);
            round = Mathf.Clamp(startTaskIndex, 0, blueprint.levels[level].rounds.Length - 1);
            item = Mathf.Clamp(startItemIndex, 0, ItemsPerRound - 1);
            ShowRound();
        }
        else
        {
            ShowChildCode();
        }
    }

    // ---------- Screens ----------

    void StartLevel(int index)
    {
        level = index;
        round = 0;
        item = 0;
        shell.EmptyStarJar();
        ShowRound();
    }

    void ShowRound(bool retrying = false)
    {
        StopIntro();
        var levelData = blueprint.levels[level];
        var roundData = levelData.rounds[round];
        var definition = RoundCatalog.For(roundData);
        string itemId = $"{levelData.id}_r{roundData.round}_i{item + 1}";

        shell.ClearStage();
        shell.Apply(definition.Presentation);
        shell.SetStageLocked(false);
        listenNudgeTimer = 0f;
        if (!retrying)
        {
            attempt = new ItemAttempt();
            listenedAgain = false;
            listenNudges = 0;
        }
        currentItem = new ItemContent(itemId, item, BlueprintDataLoader.Find(content, itemId), testAnswerLoop);
        shell.SetStatus($"{levelData.name}   |   {roundData.name}   |   العنصر {item + 1}/{ItemsPerRound}");

        shell.ShowListenAgain(HasItemRecording);
        currentRound = definition.Create();
        currentRound.Show(new RoundContext
        {
            Host = this,
            Ui = shell.Ui,
            Stage = shell.Stage,
            Canvas = shell.Canvas,
            Round = roundData,
            Item = currentItem,
        });

        // Placeholder screens advance with the shell's generic Continue button.
        if (!definition.Presentation.OwnsControls)
            shell.Ui.TextButton("متابعة", shell.Stage, Next, new Color(.12f, .42f, .34f, .96f), new Vector2(.40f, .03f), new Vector2(.60f, .12f));

        // A retry resumes straight away; a new item starts with listening.
        if (!retrying) BeginIntro(withInstruction: item == 0);
    }

    void Next()
    {
        item++;
        if (item >= ItemsPerRound)
        {
            item = 0;
            round++;
            if (round >= blueprint.levels[level].rounds.Length)
            {
                ShowLevelEnd();
                return;
            }
        }
        ShowRound();
    }

    // ---------- Simsim speaks first; answers stay locked until the audio ends ----------

    int RoundNumber => level * 4 + round + 1;

    bool HasItemRecording => currentItem.IsApproved && !string.IsNullOrEmpty(currentItem.Raw.audio);

    void BeginIntro(bool withInstruction)
    {
        StopIntro();
        intro = StartCoroutine(PlayIntro(withInstruction));
    }

    void StopIntro()
    {
        if (intro != null) StopCoroutine(intro);
        intro = null;
        introPlaying = false;
    }

    IEnumerator PlayIntro(bool withInstruction)
    {
        introPlaying = true;
        shell.SetStageLocked(true);
        if (withInstruction)
        {
            float length = voice.PlayNow(SimsimAudio + "instruction_r" + RoundNumber, 0);
            shell.SimsimTalks(length);
            yield return new WaitForSecondsRealtime(length + IntroGapSeconds);
        }
        if (HasItemRecording)
        {
            float length = voice.PlayNow(currentItem.Raw.audio, 1);
            currentRound.ItemAudioStarted();
            yield return new WaitForSecondsRealtime(length + IntroGapSeconds);
        }
        shell.SetStageLocked(false);
        introPlaying = false;
        intro = null;
    }

    void OnPaused()
    {
        StopIntro();
        voice.Stop();
    }

    // The blueprint replays the item's instruction from its start on resuming.
    void OnResumed()
    {
        if (attempt != null) BeginIntro(withInstruction: true);
    }

    // ---------- Journey ----------

    void PrepareScreen(string background, bool showSimsim = true)
    {
        StopIntro();
        voice.Stop();
        attempt = null;
        shell.ClearStage();
        shell.SetStageLocked(false);
        shell.Apply(RoundPresentation.ForScreen(background, showSimsim));
        shell.SetStatus("");
    }

    void Speak(string line)
    {
        float length = voice.PlayIfRecorded(SimsimAudio + line);
        shell.SimsimTalks(length);
        journey.SpeakerTalks(length);
    }

    void ShowChildCode()
    {
        PrepareScreen(GameShell.DefaultBackground);
        finishedLevels = 0;
        journey.ChildCode(code =>
        {
            results = new ResultsLog(code);
            ShowStory(0);
        });
    }

    void ShowStory(int line)
    {
        if (line >= JourneyScreens.StoryLines.Length)
        {
            ShowMap();
            return;
        }
        PrepareScreen(GameShell.DefaultBackground, showSimsim: JourneyScreens.StoryUsesCornerSimsim(line));
        journey.Story(line, JourneyScreens.StoryLines[line], () => ShowStory(line + 1));
        Speak(line == JourneyScreens.StoryLines.Length - 1 ? "welcome" : "story_" + (line + 1));
    }

    void ShowMap()
    {
        PrepareScreen(GameShell.DefaultBackground);
        journey.Map(finishedLevels, ShowLevelIntro);
    }

    void ShowLevelIntro(int index)
    {
        PrepareScreen(JourneyScreens.LevelBackgrounds[index], showSimsim: false); // he speaks center-stage here
        journey.LevelIntro(index, () => StartLevel(index));
        Speak("level_" + (index + 1) + "_intro");
    }

    void ShowLevelEnd()
    {
        int finished = level;
        PrepareScreen(JourneyScreens.LevelBackgrounds[finished], showSimsim: false); // he stars in this screen
        Speak("level_" + (finished + 1) + "_end");
        journey.LevelEnd(finished, () =>
        {
            finishedLevels = finished + 1;
            if (finishedLevels >= blueprint.levels.Length) ShowFinal();
            else ShowMap();
        });
    }

    void ShowFinal()
    {
        const string celebration = "Art/final_celebration_background";
        PrepareScreen(UiKit.LoadSprite(celebration) != null ? celebration : RoundCatalog.MountainBackground, showSimsim: false);
        Speak("final");
        journey.Final(ShowChildCode);
    }

    // Only items with a word recording show this button, so a silent reading word is never read aloud.
    void ListenAgain()
    {
        if (attempt == null || answering || introPlaying || voice.IsSpeaking) return;
        listenedAgain = true;
        PlayAudio(currentItem.Raw.audio, 0);
        currentRound.ItemAudioStarted();
    }

    // If the child is taking a while, the button hops gently, at most twice per item.
    void TickListenNudge()
    {
        if (!HasItemRecording || listenedAgain || listenNudges >= MaxListenNudges || voice.IsSpeaking) return;
        listenNudgeTimer += Time.unscaledDeltaTime;
        if (listenNudgeTimer < ListenNudgeSeconds) return;
        listenNudgeTimer = 0f;
        listenNudges++;
        shell.BounceListenAgain();
    }

    // ---------- IRoundHost ----------

    public void PlayAudio(string resource, int placeholderIndex)
    {
        if (attempt != null) attempt.Listens++;
        voice.Play(resource, placeholderIndex);
    }

    public void PlayPlaceholderAudio(int index) { voice.PlayPlaceholder(index); }

    public void RecordInteraction(string what) { Log("unscored interaction: " + what); }

    public void RecordWrongTap() { if (attempt != null) attempt.WrongTaps++; }

    public bool TimeRunning => attempt != null && !answering && !introPlaying && !shell.IsPaused;

    public void SubmitAnswer(int chosenIndex, bool? correct)
    {
        if (answering || attempt == null) return;
        StartCoroutine(HandleAnswer(chosenIndex, correct));
    }

    // ---------- Answer loop ----------

    IEnumerator HandleAnswer(int chosenIndex, bool? correct)
    {
        answering = true;
        attempt.RecordTry(chosenIndex, correct);
        Debug.Log($"[StarIsland] {currentItem.Id} try {attempt.Tries}: {attempt.ChoiceTrail} " +
                  $"correct={(correct.HasValue ? correct.Value.ToString() : "UNSCORED")} ({currentItem.ContentStatus})");

        if (correct == false && attempt.Tries < MaxTries)
        {
            voice.PlayEncouragementChime();
            float speech = PlayRetryLine();
            shell.SimsimSmiles(Mathf.Max(EncourageSeconds, speech));
            yield return feedback.Encourage(TryAgainText, Mathf.Max(EncourageSeconds, speech));
            answering = false;
            ShowRound(retrying: true);
            yield break;
        }

        results.Save(currentItem.Id, currentItem.ContentStatus, attempt);

        if (correct == false)
        {
            // Out of tries: move on calmly, without a star and without showing the answer.
            voice.PlayEncouragementChime();
            shell.SimsimSmiles(MoveOnSeconds);
            yield return feedback.Encourage(MoveOnText, MoveOnSeconds);
        }
        else
        {
            voice.PlaySuccessChime();
            float speech = voice.PlayLine(SimsimAudio + "praise_" + Random.Range(1, PraiseLines + 1));
            shell.CelebrateSimsim();
            yield return feedback.Celebrate(PraiseText, shell.ProgressTarget, Mathf.Max(CelebrateSeconds, speech), shell.AddJarStar);
        }

        answering = false;
        Next();
    }

    float PlayRetryLine()
    {
        if (attempt.Tries >= 2)
        {
            float hint = voice.PlayLine(SimsimAudio + "hint_" + (attempt.Tries - 1));
            if (hint > 0f)
            {
                attempt.Hints++;
                return hint;
            }
        }
        return voice.PlayLine(SimsimAudio + "try_again");
    }

    static void Log(string message)
    {
#if UNITY_EDITOR
        Debug.Log("[StarIsland] " + message);
#endif
    }

    // ---------- Editor diagnostics ----------

    void Update()
    {
        if (music == null) return; // scripts were reloaded during Play; press Stop and Play again
        if (TimeRunning)
        {
            attempt.Tick(Time.unscaledDeltaTime);
            TickListenNudge();
        }
        music.Tick(voice.IsSpeaking || shell.IsPaused);
#if UNITY_EDITOR
        LogInputDiagnostics();
#endif
    }

#if UNITY_EDITOR
    readonly List<RaycastResult> diagnosticHits = new List<RaycastResult>();

    void LogInputDiagnostics()
    {
        if (!logInputDiagnostics) return;
        var pointer = UnityEngine.InputSystem.Pointer.current;
        if (pointer == null || !pointer.press.wasPressedThisFrame) return;
        var position = pointer.position.ReadValue();
        var events = EventSystem.current;
        string top = "(no EventSystem)", module = "none";
        if (events != null)
        {
            module = events.currentInputModule != null ? events.currentInputModule.GetType().Name : "(no active module)";
            diagnosticHits.Clear();
            events.RaycastAll(new PointerEventData(events) { position = position }, diagnosticHits);
            top = diagnosticHits.Count > 0 ? diagnosticHits[0].gameObject.name : "(nothing)";
        }
        Debug.Log($"[StarIsland input] {pointer.GetType().Name} press at {position} (screen {Screen.width}x{Screen.height}) -> top UI hit: {top}; module: {module}");
    }
#endif
}
