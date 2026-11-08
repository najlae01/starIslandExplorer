using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// Game flow: builds the shell, shows the home screen or a round, and advances item by item.
/// Rounds are looked up in <see cref="RoundCatalog"/>; this class never names a specific round.
/// </summary>
public class StarIslandExplorerController : MonoBehaviour, IRoundHost
{
    // Serialized in the scene: jump straight to a round for testing (-1 = start at the home screen).
    public int startLevelIndex = -1, startTaskIndex = -1, startItemIndex = -1;
    public TMP_FontAsset arabicFont;

    [Tooltip("Editor only: log every press and the UI element under it ([StarIsland input]).")]
    [SerializeField] bool logInputDiagnostics;

    const int ItemsPerRound = 4;

    BlueprintRoot blueprint;
    ContentRoot content;
    GameShell shell;
    VoicePlayer voice;
    int level, round, item;

    void Start()
    {
        blueprint = BlueprintDataLoader.LoadBlueprint();
        content = BlueprintDataLoader.LoadContent();
        voice = new VoicePlayer(gameObject.AddComponent<AudioSource>());
        shell = new GameShell(new UiKit(arabicFont), Replay);

        if (startLevelIndex >= 0)
        {
            level = Mathf.Clamp(startLevelIndex, 0, blueprint.levels.Length - 1);
            round = Mathf.Clamp(startTaskIndex, 0, blueprint.levels[level].rounds.Length - 1);
            item = Mathf.Clamp(startItemIndex, 0, ItemsPerRound - 1);
            ShowRound();
        }
        else
        {
            ShowHome();
        }
    }

    // ---------- Screens ----------

    void ShowHome()
    {
        shell.ClearStage();
        shell.Apply(RoundPresentation.Composed); // menu has its own buttons: no Continue/Replay
        shell.UseHomeStage();
        shell.SetStatus("");
        var ui = shell.Ui;
        ui.Label("رحلة استعادة ضوء المنارة\nاختر موقعاً للاستكشاف", shell.Stage, 28);
        for (int i = 0; i < blueprint.levels.Length; i++)
        {
            int n = i;
            ui.TextButton("الموقع " + (i + 1) + "\n" + blueprint.levels[i].name, shell.Stage, () => StartLevel(n),
                new Color(.20f + .08f * i, .45f + .04f * i, .58f + .05f * i),
                new Vector2(.08f + i * .31f, .28f), new Vector2(.29f + i * .31f, .55f));
        }
    }

    void StartLevel(int index)
    {
        level = index;
        round = 0;
        item = 0;
        ShowRound();
    }

    void ShowRound()
    {
        var levelData = blueprint.levels[level];
        var roundData = levelData.rounds[round];
        var definition = RoundCatalog.For(roundData);
        string itemId = $"{levelData.id}_r{roundData.round}_i{item + 1}";

        shell.ClearStage();
        shell.Apply(definition.Presentation);
        shell.UseRoundStage();
        shell.SetItemProgress(item + 1, ItemsPerRound);
        shell.SetStatus($"{levelData.name}   |   {roundData.name}   |   العنصر {item + 1}/{ItemsPerRound}");

        definition.Create().Show(new RoundContext
        {
            Host = this,
            Ui = shell.Ui,
            Stage = shell.Stage,
            Canvas = shell.Canvas,
            Round = roundData,
            Item = new ItemContent(itemId, item, BlueprintDataLoader.Find(content, itemId)),
        });

        // Placeholder screens advance with the shell's generic Continue button.
        if (!definition.Presentation.OwnsControls)
            shell.Ui.TextButton("متابعة", shell.Stage, Next, new Color(.12f, .42f, .34f, .96f), new Vector2(.40f, .03f), new Vector2(.60f, .12f));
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
                round = 0;
                level++;
                if (level >= blueprint.levels.Length)
                {
                    level = 0;
                    ShowHome();
                    return;
                }
            }
        }
        ShowRound();
    }

    void Replay()
    {
        Log("replay: no approved recording yet");
    }

    // ---------- IRoundHost ----------

    public void PlayAudio(string resource, int placeholderIndex) { voice.Play(resource, placeholderIndex); }

    public void PlayPlaceholderAudio(int index) { voice.PlayPlaceholder(index); }

    public void RecordInteraction(string what) { Log("unscored interaction: " + what); }

    public void SubmitAnswer(int chosenIndex, bool? correct)
    {
        var roundData = blueprint.levels[level].rounds[round];
        string selection = chosenIndex < 0 ? "completed PLACEHOLDER arrangement" : $"chose option {chosenIndex + 1}";
        Debug.Log($"[StarIsland] {blueprint.levels[level].id}_r{roundData.round}_i{item + 1} {selection} " +
                  $"correct={(correct.HasValue ? correct.Value.ToString() : "UNSCORED")}");
        Next();
    }

    static void Log(string message)
    {
#if UNITY_EDITOR
        Debug.Log("[StarIsland] " + message);
#endif
    }

    // ---------- Editor diagnostics ----------

#if UNITY_EDITOR
    readonly List<RaycastResult> diagnosticHits = new List<RaycastResult>();

    void Update()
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
