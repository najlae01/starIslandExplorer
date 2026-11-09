# Star Island Explorer

A serious game for first graders that screens for early signs of dyslexia in Arabic. A child helps Simsim the owl restore the lighthouse's light across 3 levels, 12 rounds and 48 items. Built in Unity `6000.3.11f1`, landscape only, with the whole UI created in code at runtime.

## Run

1. Open the project in Unity `6000.3.11f1`.
2. Open `Assets/StarIslandExplorer/Scenes/StarIslandExplorer.unity`.
3. Select `StarIslandExplorerController` and set **Start Level Index** to `-1` to play from the beginning: child code, story, map, rounds, level rewards and the ending.
4. To jump to one round for testing, set the indexes (all zero-based):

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
| 10 | Close Star Echoes | 2 | 1 |
| 11 | Luminous Letter Bridge | 2 | 2 |
| 12 | Story Panels at the Lighthouse | 2 | 3 |

## How it plays

Each item plays its audio with answers locked, then the child responds and confirms. A correct answer earns praise and a star. A wrong answer gets gentle encouragement and another try, up to 3 tries, with no negative signal. Each star earned rises in a glass jar at the top of the screen.

Each session saves one CSV to `Application.persistentDataPath/results`, with the child code, choices, tries, time, listens and wrong taps per item.

## Content and assets

- `Resources/Blueprint/rounds.json`: the 12 rounds.
- `Resources/Blueprint/content.json`: all 48 expert-reviewed items, with answer keys.
- `Resources/Art`, `Resources/Pictures`, `Resources/Audio`: art, item pictures and recordings. Anything missing falls back safely: a temporary label for pictures and a placeholder tone for audio.

## Status

Playable from start to finish with the real text content. Still to come: item pictures, word recordings, Simsim's voice lines, music, remaining story and reward art, the expert's decisions on scoring, and testing on a real device.

## Documentation

| File | Contents |
| --- | --- |
| `Assets/StarIslandExplorer/BLUEPRINT_CHANGES.md` | Every difference from the game blueprint, with its reason |
| `Assets/StarIslandExplorer/DECISIONS.md` | Decisions made during development |
| `Assets/StarIslandExplorer/TEST_CHECKLIST.md` | What has and hasn't been tested |
| `Assets/StarIslandExplorer/Scripts/README.md` | Code structure and how to add a round |
