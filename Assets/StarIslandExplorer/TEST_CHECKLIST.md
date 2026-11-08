# Star Island Explorer test checklist

## Source and structure checks

- [x] `rounds.json` contains 3 levels, 12 rounds, and 4 items per round.
- [x] `content.json` contains 48 stable placeholder item IDs.
- [x] Build settings point to `Assets/StarIslandExplorer/Scenes/StarIslandExplorer.unity`.
- [x] All game content records are marked `PLACEHOLDER`.
- [x] No cloud, login, analytics, or new package was added.

## Unity editor checks

- [x] Unity Bee script compilation produced `Assembly-CSharp.dll`.
- [x] Latest Roslyn compilation completed with no errors or warnings after replacing obsolete APIs and assigning RTLTMPro Arabic text for dynamic status messages.
- [x] The latest Round 7 and shell-sprite source compiled again with Unity's Roslyn compiler and the project's Bee response file; exit code 0 with no compiler output.
- [x] Shared shell source now includes the central activity panel, Simsim speech card, lighthouse progress placeholder, pause/replay controls, RTL sound slots, and explorer hand/compass asset reference.
- [x] Runtime shell uses `luminous_sand_oasis_background.png` as the full-screen base; round design PNGs are not used as full-screen runtime replacements.
- [x] Code audit: Rounds 1, 4, 7, and 8 construct separate art and interaction layers; their full design reference PNGs are not loaded by gameplay code.
- [x] Open the Star Island Explorer scene in the Unity editor.
- [x] Enter Play Mode with the Inspector defaults for Level 1 / Round 1 / Item 1.
- [ ] Launch every round directly with the Inspector indices.
- [ ] Test all 4 placeholder items in every round.

## Runtime interaction checks

- [ ] Arabic RTL joining, diacritics, and resizing with approved content.
- [ ] Tap choice activities: blending, final sound, medial sound, real-word picture, sentence picture.
- [ ] Rapid visual grid target interaction.
- [ ] Segmentation drag, valid drop, invalid drop, and snap-back (Level 1 / Round 1 vertical slice; unscored placeholder interaction).
- [ ] Spelling drag, valid drop, invalid drop, and snap-back.
- [ ] Round 8 hand overlay slides toward the selected tile, follows horizontal drag movement, and returns after drop/cancel.
- [x] Round 8: visually inspect the imported train panel, tile tray, separate pause/progress/speech sprites, and shared pointing hand in Unity Play Mode. This was a visual check, not a drag test.
- [ ] Pseudoword audio replay and independent option selection.
- [x] Round 7 revised art files checked for transparent corners; the full design preview is opaque and remains a reference only.
- [x] Round 7 revised art assembled and visually checked in Unity Play Mode: valley background, ornate panel, separate lighthouse indicator, three creatures, badges, `PLACEHOLDER` sign, and Simsim beside the sign without covering progress.
- [x] Round 7 Simsim placement rechecked in Unity Play Mode after resizing its layout box: head sits below the lighthouse badge, wings meet the sign edge, and feet reach the top of the choice row.
- [x] Round 7 Simsim art replaced with a new transparent pose based on the approved reference; after an explicit Unity Assets > Refresh, Play Mode showed the raised claw on the sign rim, feet near the choice row, and no overlap with the lighthouse progress badge.
- [x] Round 8 Play Mode visual check: separate star progress and speech plaque appear without the old full-width ornaments image.
- [x] Round 8 pause button clicked in Device Simulator Play Mode; pause overlay opened and Resume closed it.
- [ ] Round 7 select-only versus audio-badge interaction rechecked in Play Mode after the final code adjustment.
- [ ] Round 1 and Round 4 layered compositions visually checked in Play Mode after this art update.
- [ ] Pause/resume and current-item state across all rounds (Round 8 overlay open/close only was checked).
- [ ] Level transitions and lighthouse progress.
- [ ] Mouse and touch-equivalent interaction.

Unchecked runtime items were not claimed as completed.

## 2026-11-08 layered round pass (checks performed this pass)

- [x] Unity Roslyn compile of current source: no compiler output and exit code 0.
- [x] Unity editor Assets Refresh completed and rebuilt `Assembly-CSharp.dll` after the shared button and Simsim changes.
- [x] Play Mode visual check: Round 4 uses the empty grid board plus separate shape sprites; tapping a shape changed the target on the next placeholder item and logged `UNSCORED`.
- [x] Play Mode visual check: Round 1 displays sound panel, three RTL sockets, pearl tray and a separate unscored Continue control.
- [x] Play Mode visual check: Round 10 displays mountain background, written `PLACEHOLDER` sign, three bottle options, separate replay badges, and Confirm; selecting then confirming advanced one unscored item.
- [x] Play Mode visual check: Round 11 displays the letter bridge and separate tray tokens.
- [x] Play Mode visual check: Round 2 displays larger chests with numbered placeholder labels, a taller Confirm button, and Simsim clear of the top progress indicator; selecting then confirming advanced one unscored item.
- [x] Play Mode visual check: Round 6 displays portrait picture placeholders, taller Confirm, and Simsim clear of the lighthouse bar.
- [ ] Drag and drop placement in Round 1 and Round 11: one simulator drag attempt did not visibly place a token. Tap-to-place fallback was added, but its behavior has not yet been verified after the final Unity reload.
- [ ] Final Arabic assessment words with diacritics, approved picture/audio content, correct answers, level transitions, device touch, audio locking, and timer behavior.

## Verification note

Unity Play Mode showed zero Console errors and warnings during the separate-sprite visual checks. A Round 8 editor-only pointer bridge was added earlier after the Device Simulator failed to route drag callbacks reliably; the spelling drag checklist remains unchecked until a fresh Play Mode drag test confirms press, move, drop, and snap-back. No approved Arabic audio/content or device build was tested. The final Round 7 select-only and approved-answer guard changes were made after this Play Mode session and still need a fresh interaction check.

## 2026-11-08 answer loop (compiled only, not yet run in Unity)

- [ ] With Test Answer Loop on: wrong answer shows encouragement and resets the item; correct answer shows praise, star and bar growth, then advances.
- [ ] Three wrong answers move on without a star.
- [ ] Rounds 1, 8 and 11 check their placed pieces; Round 4 ends after all matching shapes are tapped.
- [ ] The results CSV is written (its path is logged by `[StarIsland results]`) and pausing does not add to the time.

## 2026-11-08 game flow (compiled only, not yet run in Unity)

- [ ] With Start Level Index at -1: child code, story, map, level start, rounds, level reward, map and ending all connect.
- [ ] A new item is dimmed and locked until its audio ends; pause works during that time; resuming replays the instruction.
- [ ] Pause "home" returns to the map. The results CSV has the child code.
- [ ] Round effects: Round 2 bubbles on listening, Round 3 and 10 glow and Round 5 petals on a correct answer, gentle timer in Rounds 6, 7, 9, 10 and 12.
