# Star Island Explorer: code structure

The whole UI is built in code at runtime. The scene contains only `StarIslandExplorerController`.

| Folder | What lives there |
| --- | --- |
| `StarIslandExplorerController.cs` | Game flow: home screen, show round, next item. Implements `IRoundHost`. Never names a specific round. |
| `Rounds/` | `RoundCatalog` (the **only** place round ids appear), `RoundView` base class, one file per round screen. |
| `Shell/` | `GameShell` (background, pause, progress, Simsim, stage), `RoundPresentation` (how the shell looks for a round), `ExplorerHandGuide` (the pointing hand). |
| `UI/` | `UiKit` (every image, touch area and text is made here), `ArtCrop` (cut rounded pieces out of art), `PressSquash`, `GentlePulse`. |
| `Interaction/` | `DragBoard` + `DragToken` + `DropSlot` (drag into slots), `ChoiceSelection` (pick one, then confirm). |
| `Data/` | `rounds.json` / `content.json` models, and `ItemContent` (approval, option audio paths, answer key). |
| `Audio/` | `VoicePlayer` (approved recordings, or a placeholder tone while one is missing). |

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
scene and look for `[StarIsland input]` / `[StarIsland click]` in the Console.
