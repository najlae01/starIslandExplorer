# Star Island Explorer: code structure

The whole UI is built in code at runtime. The scene contains only `StarIslandExplorerController`.

| Folder | What lives there |
| --- | --- |
| `StarIslandExplorerController.cs` | Game flow: journey screens, show round, answer loop, next item. Implements `IRoundHost`. Never names a specific round. |
| `Rounds/` | `RoundCatalog` (the **only** place round ids appear), `RoundView` base class, one file per round screen. |
| `Shell/` | `GameShell` (background, pause, progress, Simsim, stage), `RoundPresentation` (how the shell looks for a round), `JourneyScreens` (code, story, map, rewards, ending), `AnswerFeedback`, `ExplorerHandGuide` (the pointing hand). |
| `UI/` | `UiKit` (every image, touch area and text is made here), `ArtCrop` (cut rounded pieces out of art), `PressSquash`, `GentlePulse`, `StarJar`, `ButterflyPointer`, `PathWalker`, `GentleTimer`, `RoundEffects`, `ShapeSprites` (shapes and button symbols), `SimsimLife`, `TapHint` (the turquoise tap cue), `StoryMotion` (story panel animation), `ConfirmNudge` (pulse on a waiting confirm button). |
| `Interaction/` | `DragBoard` + `DragToken` + `DropSlot` (drag into slots), `ChoiceSelection` (pick one, then confirm). |
| `Data/` | `rounds.json` / `content.json` models, and `ItemContent` (approval, option audio paths, answer key). |
| `Audio/` | `VoicePlayer` (approved recordings, or a placeholder tone while one is missing; chimes; Simsim's lines), `MusicPlayer`. |
| `Assessment/` | `ItemAttempt` (tries, time, listens for one item), `ResultsLog` (one CSV per session in `persistentDataPath/results`). |

## Game flow

With **Development Mode** off (the default) the game runs: child code, story, map, level start, rounds, level reward, map,
and the ending, which returns to the child code screen for the next child. With it on, the Development settings on the
controller apply: `startLevelIndex` 0 or above jumps straight into that round, and `testAnswerLoop` / `logInputDiagnostics`
work. A release build always plays the real game; only the Editor and Development Builds read the switch. Screens live in `Shell/JourneyScreens`, and any art file
they name is optional until it exists. Each new item locks the stage while Simsim's instruction (first item only) and the
item's audio play. Pausing stops the audio, and resuming replays the instruction.

Outside the activities the screens are wordless: Simsim says every line (files in `Resources/Audio/Simsim`), buttons use
`UiKit.IconButton` or `LayeredRoundLayout.ButtonSymbol`, and screens between rounds continue with a tap anywhere once
Simsim has finished (`JourneyScreens.TapToContinue`). A missing Simsim recording is simply silent.

## Answer loop

Every round ends an item the same way: `Host.SubmitAnswer(chosen, correct)`. The controller does the rest. `false` shows
encouragement and rebuilds the item for another try (3 tries at most); `true` or `null` shows praise and a star, then moves on.
Rounds never handle retries, feedback or saving. Items marked `APPROVED` in `content.json` are scored with their real answer keys.
**Test Answer Loop** on the controller only affects items without approved content.

## Adding or replacing a round screen

1. Create `Rounds/MyRound.cs` with `public sealed class MyRound : RoundView` and implement `Build()`.
   Build into `Stage` with `Ui` (`Layer`, `Art`, `HitArea`, `ArabicFitText`, ...), positions as normalized
   rects measured from the art (x from left, y from bottom).
2. Use `Host` to play audio, record interactions and `SubmitAnswer(...)` (which also advances to the next item).
3. Add one line to the `RoundCatalog` round map:
   `["l3_r1"] = new RoundDefinition(() => new MyRound(), RoundPresentation.Composed),`
   Set `Background`, `ShowShellSimsim`, `Progress` or `OwnsControls` on the `RoundPresentation` as needed.

Reusable pieces:
- **Drag into slots:** `new DragBoard(Ui, Ctx.Canvas)`, then `AddSlot(...)` and `AddToken(...)`; `SlotFilled` reports drops.
- **Pick one, then confirm:** `ChoiceSelection` (`AddOption`, `Select`, `TryLock`).
- **Layered visual shell for a round:** `LayeredRoundLayout` provides a board, word sign, picture choice, audio badge, and correctly sized Confirm button while each `RoundView` owns its activity rules.
- **Explorer hand:** `Ctx.Hand?.PointAt(rect)` / `PointAtScreen(pos)` / `Rest()`.
- **Content:** `Item.Text`, `Item.OptionAudio(i, count, folder)`, `Item.CorrectIndex(count)` (only for `APPROVED` items).

## Input

All controls use Unity UI pointer events (`InputSystemUIInputModule`), which reach the game both on devices
and in the Device Simulator. To check what a tap hits, tick **Log Input Diagnostics** on the controller in the
scene (with **Development Mode** on) and look for `[StarIsland input]` / `[StarIsland click]` in the Console.
