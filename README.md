# Star Island Explorer

A serious game for first graders that screens for early signs of dyslexia in Arabic. A child helps Simsim the owl bring back the lighthouse's light across 3 levels and 11 rounds (Round 10 is skipped). Built in Unity `6000.3.11f1`, landscape only, with the whole UI created in code at runtime.

## Run

1. Open the project in Unity `6000.3.11f1`.
2. Open `Assets/StarIslandExplorer/Scenes/StarIslandExplorer.unity` and press Play.

The game starts like on a device: child code, story, map, the three levels, and the ending, which returns to the child code screen for the next child.

### Testing one round

Select `StarIslandExplorerController` in the scene and tick **Development Mode**. The settings under it then apply:

- **Start Level Index** and **Start Task Index** jump straight into a round (zero-based, see the table), and **Start Item Index** into one of its 4 items.
- **Test Answer Loop** counts the first option as correct for items without approved content.
- **Log Input Diagnostics** logs every tap in the Console.

With Development Mode off these settings are ignored. A release build always plays the real game; only the Editor and Development Builds read the switch.

| Round | Name | Level index | Task index |
| --- | --- | --- | --- |
| 1 | Pearl Sound Stones | 0 | 0 |
| 2 | Blended Treasure Chest | 0 | 1 |
| 3 | Last-Sound Shell | 0 | 2 |
| 4 | Star and Shape Path | 0 | 3 |
| 5 | Flower Heart and Middle Sound | 1 | 0 |
| 6 | Picture Word Garden | 1 | 1 |
| 7 | Friendly Alien Sounds | 1 | 2 |
| 8 | Spelling Letter Train | 1 | 3 |
| 9 | Lighthouse Word Mirror | 2 | 0 |
| 10 | Close Star Echoes (skipped) | 2 | 1 |
| 11 | Luminous Letter Bridge | 2 | 2 |
| 12 | Story Panels at the Lighthouse | 2 | 3 |

## How it plays

- **Simsim speaks, the screen stays wordless.** Reading is what the game assesses, so only what a child must read in an activity (letters, words, sentences) is written. Story, map, level, ending and pause screens have no text: Simsim says every line, and the story pictures are animated to match.
- **Buttons are symbols.** Play and home on the pause screen, a check mark to confirm an answer, a cross to clear the code. Between rounds there is no next button: once Simsim has finished, a turquoise tap cue appears and a tap anywhere continues. The same cue marks the level to play on the map.
- **Each item** plays Simsim's instruction (first item of a round) and the item's audio with answers locked. The child chooses, then confirms; the confirm button pulses gently if they wait. Tapping Simsim repeats the instruction, and the headphone button repeats the word.
- **Feedback is spoken.** A correct answer earns praise and a star in the jar. A wrong answer gets encouragement and another try, up to 3 tries, with no negative signal and no written message.
- **Pausing** offers continue or rest. Rest returns to the map; tapping the level continues at the same item with the stars kept.

Each session saves one CSV to `Application.persistentDataPath/results`, with the child code, choices, tries, time, listens and wrong taps per item.

## Content and assets

- `Resources/Blueprint/rounds.json`: the 12 rounds (Round 10 marked `"skipped": true`).
- `Resources/Blueprint/content.json`: all 48 expert-reviewed items, with answer keys.
- `Resources/Art`, `Resources/Pictures`, `Resources/Audio`: art, item pictures and recordings. Anything missing falls back safely: a temporary label for pictures, silence or a placeholder tone for audio.

## Status

Playable from start to finish with all art, pictures and recordings. The experts have approved every change listed in `BLUEPRINT_CHANGES.md`. Still to come: testing on a real device.

## Documentation

| File | Contents |
| --- | --- |
| `Assets/StarIslandExplorer/BLUEPRINT_CHANGES.md` | Every difference from the game blueprint, with its reason |
| `Assets/StarIslandExplorer/Scripts/README.md` | Code structure and how to add a round |

## Credits

| Asset | Author | License |
| --- | --- | --- |
| Background music: [Calm Emtim Bell music](https://freesound.org/s/614096/) (`Resources/Audio/Music/ambient.mp3`) | ZHRØ | [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/) |
| Arabic font: Noto Naskh Arabic (`Assets/StarIslandExplorer/Fonts`) | The Noto Project Authors | [SIL Open Font License 1.1](https://openfontlicense.org) |
