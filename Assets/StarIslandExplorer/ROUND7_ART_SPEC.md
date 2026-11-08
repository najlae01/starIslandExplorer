# Round 7: Friendly Alien Sounds — revised art

The [revised design preview](Resources/Art/round7_revised_design_preview.png) is a placement reference, **not** a runtime background. Build the Unity view from these separate images:

| Asset | Role |
| --- | --- |
| `whispering_flowers_valley_background.png` | Level 2 landscape behind the shared shell |
| `round7_alien_panel_v2.png` | Transparent parchment panel, blank word plaque, three empty choice stages, blank confirm button |
| `round7_simsim_presenting_v3.png` | Transparent Simsim cutout with the raised claw resting on the sign rim; the earlier sprite remains a reference only |
| `round7_alien_coral.png`, `round7_alien_violet.png`, `round7_alien_aqua.png` | Three individually positioned choice characters |
| `round7_option_replay_button.png` | Separate replay button at the lower-right of each choice card |
| `shell_pause_button.png` | Shared pause sprite with a separate transparent hit target |
| `round7_lighthouse_badge.png`, `round7_lighthouse_progress_frame.png` | Separate progress decorations; the frame holds a text-free bar that fills by item position, not score |

The large speaker at the left of the plaque is for Simsim's **instruction only**. It must not play the target pronunciation. Each small speaker badge plays its own creature's recording. Tapping the larger creature/card area selects that option without submitting it. The separate confirmation control follows the interaction previously agreed with the user; its lettering must be drawn with RTLTMPro in Unity.

The word plaque is deliberately blank art. Render the approved, fully vowelled Arabic pseudoword with RTLTMPro on top of it. Do not bake assessment text into a PNG. The four pseudowords, twelve recordings, answer mappings, instruction recording, timing, and scoring are not supplied; all content remains `PLACEHOLDER`. The explorer hand is a separate shared sprite. Round 8 uses its own `round8_star_progress.png` and `shell_simsim_speech_plaque.png` in place of the Round 7 progress decorations.

## Runtime wiring (`Scripts/Rounds/FriendlyAlienSoundsRound.cs`)

The layers above are now built in Unity for `l2_r3`. The round switches the shell background to the valley and hides the floating shell Simsim, because `round7_simsim_presenting_v3.png` stands at the sign instead.

- **Layout:** every position is in the panel PNG's own normalized space. `Round7PanelMin`/`Round7PanelMax` place the whole panel on screen.
- **Word:** `content.json` item `text`. While it is empty, the sign displays the literal label `PLACEHOLDER`; blueprint examples are not displayed. The word is kept left of Simsim's wing.
- **Recordings:** item `choices` (3 Resources paths), or by default `Resources/Audio/Round7/<itemId>_option1..3`. Instruction: `Resources/Audio/Round7/l2_r3_instruction`. Missing clips fall back to placeholder audio.
- **Answer key:** item `correctChoice`, either the matching `choices` entry or a 1-based option number. It is used only when the item is marked `APPROVED`; otherwise the answer is logged as UNSCORED.
- **Interaction:** tapping a card selects that creature without playing audio. Its separate badge plays or replays audio. The temporary Confirm control records the answer once and moves to the next item; that advance rule remains provisional.
