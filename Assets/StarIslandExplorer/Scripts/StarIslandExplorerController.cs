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
    public TMP_FontAsset arabicFont;

    // Off = the real game: child code, story, map, levels, ending. The settings below it are then ignored.
    [Header("Development")]
    [Tooltip("Off: the game starts normally at the child code screen. On: the start position and test options below apply. A release build always plays normally; only the Editor and Development Builds read this.")]
    [SerializeField] bool developmentMode;

    [Tooltip("Development mode: level to jump to, 0 to 2 (-1 = normal start).")]
    public int startLevelIndex = -1;
    [Tooltip("Development mode: round within that level, 0 to 3.")]
    public int startTaskIndex = -1;
    [Tooltip("Development mode: item within that round, 0 to 3.")]
    public int startItemIndex = -1;

    [Tooltip("Development mode, Editor only: log every press and the UI element under it ([StarIsland input]).")]
    [SerializeField] bool logInputDiagnostics;

    [Tooltip("Development mode: the first option counts as correct, so retries and rewards can be tried before real content exists. Saved rows are marked TEST.")]
    [SerializeField] bool testAnswerLoop;

#if UNITY_EDITOR || DEVELOPMENT_BUILD
    bool DevelopmentMode => developmentMode;
#else
    bool DevelopmentMode => false; // a release build on a phone or tablet always plays the real game
#endif
    bool TestAnswers => DevelopmentMode && testAnswerLoop;

    const int ItemsPerRound = 4;
    const int MaxTries = 3;
    const float CelebrateSeconds = 1.35f, EncourageSeconds = 1.5f, MoveOnSeconds = 1.3f;
    const int PraiseLines = 5;
    const float IntroGapSeconds = .25f;
    const float BetweenItemsSeconds = 1f;
    const float ChildCodeLineDelaySeconds = 1f; // the code screen settles before Simsim speaks // quiet after Simsim's feedback, so the child sees the new item first
    const float ListenNudgeSeconds = 8f;
    const float InstructionReminderSeconds = 5f;
    const int MaxListenNudges = 2;
    const string SimsimAudio = "Audio/Simsim/simsim_";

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
    bool levelInProgress;      // the child left a level through the pause screen's home button
    bool replayInstruction;    // on resuming, the round's instruction plays again even mid-round
    bool reminderPending;      // items 2 to 4: the instruction comes back if the child does nothing
    float reminderTimer;
    bool afterFeedback;        // the item follows an answer: a short quiet pause before its audio
    string childCode;          // null in development jumps, so testing never overwrites a child's progress
    int jarStars;              // stars earned in the current level, restored when a child comes back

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
        shell = new GameShell(new UiKit(arabicFont), ListenAgain, OnPaused, OnResumed, ShowMap, RepeatInstruction);
        shell.Ui.Tapped = () =>
        {
            voice.PlayTapChime();
            reminderPending = false; // the child is working: no reminder needed
        };
        feedback = new AnswerFeedback(shell.Ui, shell.Stage);
        journey = new JourneyScreens(shell.Ui, shell.Stage);

        if (DevelopmentMode && startLevelIndex >= 0)
        {
            results = new ResultsLog("dev");
            finishedLevels = Mathf.Clamp(startLevelIndex, 0, blueprint.levels.Length - 1);
            level = Mathf.Clamp(startLevelIndex, 0, blueprint.levels.Length - 1);
            round = Mathf.Clamp(startTaskIndex, 0, blueprint.levels[level].rounds.Length - 1);
            round = Mathf.Min(SkipRemovedRounds(round), blueprint.levels[level].rounds.Length - 1);
            item = Mathf.Clamp(startItemIndex, 0, ItemsPerRound - 1);
            levelInProgress = true;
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
        round = SkipRemovedRounds(0);
        item = 0;
        levelInProgress = true;
        shell.EmptyStarJar();
        jarStars = 0;
        ShowRound();
    }

    // From the map: an unfinished level continues at the item the child left (stars kept);
    // a new level starts with its introduction.
    void ChooseLevel(int index)
    {
        if (levelInProgress && index == level)
        {
            replayInstruction = true;
            ShowRound();
        }
        else ShowLevelIntro(index);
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
            SaveProgress(); // a new item: if the app closes now, the child comes back to this item
        }
        currentItem = new ItemContent(itemId, item, BlueprintDataLoader.Find(content, itemId), TestAnswers);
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
        // The first item of a round (and an item resumed after a break): instruction, then the word.
        // Items 2 to 4: the word straight away, and the instruction again only if the child does
        // nothing for a few seconds.
        if (!retrying) BeginIntro(fullyLocked: item == 0 || replayInstruction);
        replayInstruction = false;
    }

    void Next()
    {
        item++;
        if (item >= ItemsPerRound)
        {
            item = 0;
            round = SkipRemovedRounds(round + 1);
            if (round >= blueprint.levels[level].rounds.Length)
            {
                ShowLevelEnd();
                return;
            }
        }
        ShowRound();
    }

    void SaveProgress()
    {
        if (childCode == null) return;
        new SavedProgress
        {
            FinishedLevels = finishedLevels,
            LevelInProgress = true,
            Level = level,
            Round = round,
            Item = item,
            JarStars = jarStars,
        }.Save(childCode);
    }

    // Rounds marked "skipped" in rounds.json are passed over; the others keep their numbers and recordings.
    int SkipRemovedRounds(int from)
    {
        var rounds = blueprint.levels[level].rounds;
        while (from < rounds.Length && rounds[from].skipped) from++;
        return from;
    }

    // ---------- Simsim speaks first; answers stay locked until the audio ends ----------

    int RoundNumber => level * 4 + round + 1;

    bool HasItemRecording => currentItem.IsApproved && !string.IsNullOrEmpty(currentItem.Raw.audio);

    void BeginIntro(bool fullyLocked)
    {
        StopIntro();
        reminderPending = false;
        pauseFirst = afterFeedback;
        afterFeedback = false;
        intro = StartCoroutine(fullyLocked ? PlayIntro() : PlayIntroAsReminder());
    }

    void StopIntro()
    {
        if (intro != null) StopCoroutine(intro);
        intro = null;
        introPlaying = false;
    }

    // Instruction, then the word, with answers locked until both have played.
    bool pauseFirst;

    IEnumerator PlayIntro()
    {
        introPlaying = true;
        shell.SetStageLocked(true);
        if (pauseFirst) yield return new WaitForSecondsRealtime(BetweenItemsSeconds);
        float length = voice.PlayNow(SimsimAudio + "instruction_r" + RoundNumber, 0);
        shell.SimsimTalks(length);
        yield return new WaitForSecondsRealtime(length + IntroGapSeconds);
        yield return PlayItemWord();
        shell.SetStageLocked(false);
        introPlaying = false;
        intro = null;
    }

    // Items 2 to 4: the word with answers locked (the child must hear it first), then the answers
    // open and the instruction waits as a reminder (see TickInstructionReminder).
    IEnumerator PlayIntroAsReminder()
    {
        introPlaying = true;
        shell.SetStageLocked(true);
        if (pauseFirst) yield return new WaitForSecondsRealtime(BetweenItemsSeconds);
        yield return PlayItemWord();
        shell.SetStageLocked(false);
        introPlaying = false;
        reminderPending = true;
        reminderTimer = 0f;
        intro = null;
    }

    // If the child has not tapped anything for a few seconds, Simsim says the instruction once.
    void TickInstructionReminder()
    {
        if (!reminderPending || voice.IsSpeaking) return;
        reminderTimer += Time.unscaledDeltaTime;
        if (reminderTimer < InstructionReminderSeconds) return;
        reminderPending = false;
        float length = voice.PlayNow(SimsimAudio + "instruction_r" + RoundNumber, 0);
        shell.SimsimTalks(length);
        RecordInteraction("instruction reminder after " + InstructionReminderSeconds + " s without a tap");
    }

    IEnumerator PlayItemWord()
    {
        if (!HasItemRecording) yield break;
        float length = voice.PlayNow(currentItem.Raw.audio, 1);
        currentRound.ItemAudioStarted();
        yield return new WaitForSecondsRealtime(length + IntroGapSeconds);
    }

    void OnPaused()
    {
        StopIntro();
        voice.Stop();
        voice.PlayIfRecorded(SimsimAudio + "pause"); // he explains the two buttons; silent until recorded
    }

    // The blueprint replays the item's instruction from its start on resuming.
    void OnResumed()
    {
        if (attempt != null) BeginIntro(fullyLocked: true);
    }

    // ---------- Journey ----------

    void PrepareScreen(string background, bool showSimsim = true)
    {
        StopIntro();
        voice.Stop();
        attempt = null;
        afterFeedback = false; // a level-end or map screen comes in between: no extra pause
        shell.ClearStage();
        shell.SetStageLocked(false);
        shell.Apply(RoundPresentation.ForScreen(background, showSimsim));
        shell.SetStatus("");
    }

    float Speak(string line)
    {
        float length = voice.PlayIfRecorded(SimsimAudio + line);
        shell.SimsimTalks(length);
        journey.SpeakerTalks(length);
        return length;
    }

    void ShowChildCode()
    {
        PrepareScreen(GameShell.DefaultBackground);
        finishedLevels = 0;
        levelInProgress = false;
        journey.ChildCode(code =>
        {
            childCode = code;
            results = new ResultsLog(code);
            var saved = SavedProgress.Load(code);
            if (saved == null)
            {
                ShowStory(0);
                return;
            }
            // A child who already started: straight to the map, where the shining level continues
            // at the same round and item.
            finishedLevels = Mathf.Clamp(saved.FinishedLevels, 0, blueprint.levels.Length - 1);
            levelInProgress = saved.LevelInProgress;
            level = Mathf.Clamp(saved.Level, 0, blueprint.levels.Length - 1);
            round = Mathf.Min(SkipRemovedRounds(Mathf.Clamp(saved.Round, 0, blueprint.levels[level].rounds.Length - 1)), blueprint.levels[level].rounds.Length - 1);
            item = Mathf.Clamp(saved.Item, 0, ItemsPerRound - 1);
            shell.EmptyStarJar();
            jarStars = 0;
            for (int i = 0; i < saved.JarStars; i++)
            {
                shell.AddJarStar();
                jarStars++;
            }
            ShowMap();
        });
        intro = StartCoroutine(SpeakAfter(ChildCodeLineDelaySeconds, "child_code")); // leaving the screen first cancels it
    }

    IEnumerator SpeakAfter(float seconds, string line)
    {
        yield return new WaitForSecondsRealtime(seconds);
        intro = null;
        Speak(line);
    }

    void ShowStory(int line)
    {
        if (line >= JourneyScreens.StoryLines.Length)
        {
            ShowMap();
            return;
        }
        PrepareScreen(GameShell.DefaultBackground, showSimsim: JourneyScreens.StoryUsesCornerSimsim(line));
        float speech = Speak(line == JourneyScreens.StoryLines.Length - 1 ? "welcome" : "story_" + (line + 1));
        journey.Story(line, speech, () => ShowStory(line + 1));
        journey.SpeakerTalks(speech); // the large Simsim exists only once the panel is built
    }

    void ShowMap()
    {
        PrepareScreen(GameShell.DefaultBackground);
        journey.Map(finishedLevels, ChooseLevel);
        Speak("map"); // tells the child to tap the shining circle; silent until recorded
    }

    void ShowLevelIntro(int index)
    {
        PrepareScreen(JourneyScreens.LevelBackgrounds[index], showSimsim: false); // he speaks center-stage here
        float speech = Speak("level_" + (index + 1) + "_intro");
        journey.LevelIntro(index, speech, () => StartLevel(index));
        journey.SpeakerTalks(speech); // the large Simsim exists only once the screen is built
    }

    void ShowLevelEnd()
    {
        int finished = level;
        levelInProgress = false;
        if (childCode != null && finished + 1 < blueprint.levels.Length)
            new SavedProgress { FinishedLevels = finished + 1 }.Save(childCode); // the map opens at the next level
        PrepareScreen(JourneyScreens.LevelBackgrounds[finished], showSimsim: false); // he stars in this screen
        float speech = Speak("level_" + (finished + 1) + "_end");
        journey.LevelEnd(finished, speech, () =>
        {
            finishedLevels = finished + 1;
            if (finishedLevels >= blueprint.levels.Length) ShowFinal();
            else ShowMap();
        });
    }

    void ShowFinal()
    {
        if (childCode != null) SavedProgress.Clear(childCode); // finished: the same code starts a new game
        const string celebration = "Art/final_celebration_background";
        PrepareScreen(UiKit.LoadSprite(celebration) != null ? celebration : RoundCatalog.MountainBackground, showSimsim: false);
        float speech = Speak("final");
        journey.Final(speech, ShowChildCode);
    }

    // Only items with a word recording show this button, so a silent reading word is never read aloud.
    void ListenAgain()
    {
        if (attempt == null || answering || introPlaying || voice.IsSpeaking) return;
        listenedAgain = true;
        PlayAudio(currentItem.Raw.audio, 0);
        currentRound.ItemAudioStarted();
    }

    // Tapping Simsim in his frame: he says the round's instruction again, in case the child missed it.
    void RepeatInstruction()
    {
        if (attempt == null || answering || introPlaying || voice.IsSpeaking || shell.IsPaused) return;
        float length = voice.PlayNow(SimsimAudio + "instruction_r" + RoundNumber, 0);
        shell.SimsimTalks(length);
        RecordInteraction("instruction repeated");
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
            yield return feedback.Encourage(Mathf.Max(EncourageSeconds, speech));
            answering = false;
            ShowRound(retrying: true);
            yield break;
        }

        results.Save(currentItem.Id, currentItem.ContentStatus, attempt);

        if (correct == false)
        {
            // Out of tries: move on calmly, without a star and without showing the answer.
            voice.PlayEncouragementChime();
            float speech = voice.PlayLine(SimsimAudio + "move_on");
            shell.SimsimSmiles(Mathf.Max(MoveOnSeconds, speech));
            yield return feedback.Encourage(Mathf.Max(MoveOnSeconds, speech));
        }
        else
        {
            voice.PlaySuccessChime();
            float speech = voice.PlayLine(SimsimAudio + "praise_" + Random.Range(1, PraiseLines + 1));
            shell.CelebrateSimsim();
            yield return feedback.Celebrate(shell.ProgressTarget, Mathf.Max(CelebrateSeconds, speech), () =>
            {
                shell.AddJarStar();
                jarStars++;
            });
        }

        answering = false;
        afterFeedback = true;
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
            TickInstructionReminder();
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
        if (!DevelopmentMode || !logInputDiagnostics) return;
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
