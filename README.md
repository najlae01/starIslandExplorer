# Star Island Explorer prototype

This Unity prototype has separate activity views for 3 levels, 12 rounds, and 4 placeholder items per round. It uses a shared layered shell, not full-screen round screenshots.

## Run

1. Open the project in Unity `6000.3.11f1`.
2. Open `Assets/StarIslandExplorer/Scenes/StarIslandExplorer.unity`.
3. Press Play. Choose a level, then use the temporary tap, audio, drag, and spelling controls.
4. To launch a specific item, select the `StarIslandExplorerController` and set `startLevelIndex`, `startTaskIndex`, and `startItemIndex` to zero-based values. Leave them at `-1` for the home screen.

## Content and limits

Round structure is in `Resources/Blueprint/rounds.json`; 48 placeholder records are in `Resources/Blueprint/content.json`. No Arabic assessment content, answer mapping, audio, timer, retry, or scoring rule is approved or embedded. See `DECISIONS.md`.

The oasis, valley, and mountain backgrounds sit behind separate activity boards, controls, Simsim, and touch targets. Rounds 7 and 8 keep their earlier approved composition; the other round art is provisional. Arabic UI is live RTLTMPro text rather than text baked into artwork. The visible `PLACEHOLDER` signs, numbered picture cards, and placeholder tones are interaction stand-ins and cannot be used as an assessment.

Round 2 (`startLevelIndex=0`, `startTaskIndex=1`) demonstrates listening to separated sounds and choosing a matching picture in a chest. Round 6 (`startLevelIndex=1`, `startTaskIndex=1`) demonstrates reading a real word and choosing its picture. Both need approved recordings, words/pictures, and answer mappings before they can assess a child.

## Verification checklist

- [x] Compile check with Unity's Roslyn compiler and Unity editor import
- [ ] Play Mode home screen and level selection
- [ ] Direct Inspector launch for all 12 rounds and 48 item slots
- [ ] RTLTMPro joining, RTL order, and diacritics with approved Arabic content
- [ ] Audio replay, missing-audio fallback, and control locking
- [ ] Mouse/touch-equivalent tap choices
- [ ] Segmentation drag, invalid drop return, and RTL slot order
- [ ] Spelling drag, replacement/undo, and RTL slot order
- [ ] Pause/resume and persistence decision
- [ ] Level, round, item, and completion transitions
- [ ] Mobile/tablet build and device testing

Only checks explicitly reported after execution should be treated as completed.
