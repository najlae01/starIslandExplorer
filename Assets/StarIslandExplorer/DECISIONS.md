# Star Island Explorer Decisions

## 2026-10-21 prototype defaults

- The first approved visual direction is the Luminous Sand Oasis activity screen: warm storybook oasis, Simsim in the upper-right, explorer cue, lighthouse progress, cream activity panel, and large RTL-friendly touch targets.
- Approved preview art has been added as reusable project assets: `Resources/Art/luminous_sand_oasis_background.png` and `Resources/Art/simsim_guide.png`. The artwork contains no baked Arabic or assessment content; RTLTMPro renders the UI text in Unity.

- The JSON blueprint is the content and structure authority: 3 levels, 12 rounds, 4 items per round, 48 items total.
- All 48 content records are `PLACEHOLDER`. Arabic words, pseudowords, sentences, pictures, recordings, distractors, answer keys, and timing are intentionally empty.
- No correctness is recorded. Choice and drag interactions only demonstrate input and display an unscored status message.
- The blueprint's 3–5 retry guidance remains unresolved; no retry limit is implemented.
- Timers are not started because no duration or expiry behavior is specified.
- The temporary Next button advances the prototype for demonstration only. Auto-advance, answer confirmation, and scoring rules remain unresolved.
- Segmentation displays three temporary slots solely to demonstrate RTL drag layout. Slot count, token count, replacement, and undo behavior remain unresolved.
- Spelling displays four temporary slots for the advanced visual shell; letter-versus-grapheme units and diacritics remain unresolved.
- Audio buttons report missing placeholder clips and never submit an answer. Ambient music and ducking are not enabled without approved audio.
- The shared shell uses RTLTMPro for Arabic-capable text. Arabic font assignment remains a runtime/editor verification item.
- The pause overlay hides the current screen and resumes the current item. Persistence across app restart and the meaning of Rest remain unresolved.
- The prototype uses simple UI colors, cards, symbols, and text placeholders instead of final artwork.
# 2026-10-21 implementation correction

- The scene now launches directly into Level 1 / Round 1 / Item 1 so the approved activity composition is immediately demonstrable. The home/location selection remains available through the controller flow but is not the default launch view.
- The shared shell now includes the approved visual structure: oasis background, central layered activity panel, Simsim speech card, lighthouse progress placeholder, pause/replay controls, and explorer hand/compass foreground asset.
- Pearl Sound Stones uses three large touch-friendly placeholder slots and three pearl tokens arranged right-to-left. The count is provisional UI only; it is not an assessment specification.
- The generated explorer hand/compass image is presentation placeholder art, not final approved character artwork.
- The approved full-screen composition is now used as the shell artwork (`approved_activity_composition.png`). Runtime controls for the baked pause/replay buttons and the pearl/slot hit areas are transparent overlays, preventing duplicate panels and misaligned blue placeholder rectangles.
- The blue rectangles seen during the transition were generic fallback choice buttons, not approved design elements. Pearl Sound Stones now explicitly suppresses that fallback path; the blue rectangles are removed from that round.

## 2026-10-29 vertical slice implementation

- Level 1 / Round 1 is the first functional vertical slice. Its interaction layer uses transparent, touch-sized Image raycast targets over the baked pearl tray and RTL slots so the approved artwork remains visually unchanged while mouse and touch drag events remain testable.
- A valid drop snaps the dragged token into the selected slot and records only an unscored interaction. An invalid drop restores the token to its starting position. No answer key, correctness, retry limit, timer, or score is inferred from the placeholder content.
- The three visible sound slots remain a temporary development layout. The JSON permits a maximum expected phoneme layout, but the final content determines the exact slot/token count for each item.
- Drag tokens remain invisible while idle so they do not duplicate the baked pearl artwork; during an active drag they show a temporary gold placeholder marker and remain visible after an accepted drop. This is interaction feedback only and is not final art.

## 2026-11-05 Round 4 visual pass

- Star and Shape Path now uses a non-verbal target card and twelve large shape-only response cards inside the shared cream activity panel. Circles, diamonds, triangles, and squares are generated temporary vector-like sprites; they are not final assessment artwork.
- The target/choice mapping, target timing, correctness, scoring, and advance behavior remain provisional and unscored until approved item data is supplied.
- The approved Round 4 visual reference is stored as `Resources/Art/round4_star_shape_design.png`; Unity uses it as the composition layer with transparent touch zones aligned to the twelve response cards. It is a temporary design asset until final art is approved.

## 2026-11-05 Round 7 visual and interaction pass

- Friendly Alien Sounds now uses `Resources/Art/round7_friendly_alien_sounds_design.png` as its temporary composition layer.
- Audio replay and answer selection are deliberately separate: speaker controls replay placeholder audio; tapping the full answer card selects it; the separate `تأكيد الاختيار` control records only an unscored interaction.
- No answer key, correctness feedback, retry behavior, timer, scoring, or auto-advance is inferred.

## 2026-11-06 Round 8 visual and interaction pass

- Spelling Letter Train now uses `Resources/Art/round8_spelling_letter_train_design.png` as its temporary composition layer.
- Transparent drag overlays are aligned to the train cars and tile tray. Temporary slot/tile counts are configurable development values only; they are not treated as final assessment specifications.
- Tile placement is ordered right-to-left. No answer key, correctness, scoring, retry limit, confirmation rule, or auto-advance is inferred.
- A follow-up editor-input bridge now polls the active Unity Input System mouse/touch pointer for Round 8 press–move–release, because Device Simulator input was not consistently reaching the UI drag callbacks. This is a testability bridge only; it does not replace the normal UI event path on a device.
- Round 8 now separates the baked background from the explorer hand: `round8_spelling_letter_train_background.png` omits the hand, and `round8_explorer_pointing_hand.png` is a transparent overlay. The hand starts at the lower-left rest position, slides horizontally toward the dragged tile, follows the tile while it moves, and returns after drop or cancellation. This motion is presentation guidance only and does not imply scoring or correctness.

## 2026-11-06 layered composition correction

- The runtime composition model is now explicitly layered: `luminous_sand_oasis_background.png` is the only full-screen scene background. Simsim, the explorer/compass, lighthouse progress, pause/replay controls, activity panels, placeholder sprites, and interaction zones are separate UI layers.
- The approved full-round PNGs remain visual references and are no longer loaded as full-screen runtime replacements for the shared scene. Earlier decisions describing them as runtime composition layers are superseded by this correction.
- Round 8 no longer uses the full train design image at runtime. It uses a layered activity panel, placeholder train cars/locomotive, configurable placeholder letter tiles, and the separate pointing-hand overlay.

## 2026-11-06 Round 8 art layer restoration

- The flat panel, rectangle train, and emoji locomotive from the previous layering pass were rejected visually. Round 8 now loads transparent art layers derived from the approved reference: ornate train panel, empty stone tray, and separate draggable tile sprites cropped from the illustrated tile tray. The full round design PNG remains a visual reference only.
- The top pause/progress/speech ornaments are a transparent shell layer over `luminous_sand_oasis_background.png`; Simsim is a separate sprite. The progress ornament is presentation only until approved reward rules exist.
- `explorer_pointing_hand.png` is the shared hand overlay for every round. The former `explorer_hand_compass.png` is no longer loaded by the runtime. The hand guide is attached once to this shared object and follows a drag where a drag activity uses `DragToken`.
- The Round 8 artwork has no visible Next or generic replay rectangle so the screen matches the approved reference. Navigation/confirmation behavior still needs an approved design and interaction test.

## 2026-11-06 layered round art audit

- The full round design PNGs are references only. The runtime starts with `luminous_sand_oasis_background.png`, then adds the shared shell and round-specific transparent artwork and touch objects.
- Round 1 now uses separate sound-panel, empty-pearl-tray, and movable pearl art layers. Its three RTL sound slots are temporary layout placeholders; the five pictured pearls are presentation controls, not approved assessment content or a specified token count.
- Round 4 now uses a transparent illustrated shape panel with twelve aligned, transparent tap zones. The pictured shapes and target are placeholder visuals, not a scored item or approved answer key.
- Round 7 now uses a transparent illustrated alien-sound panel. The audio controls and answer-card touch zones are separate; the selection highlight is provisional feedback and confirmation remains unscored.
- Rounds 2, 3, 5, 6, 9, 10, 11, and 12 still use provisional layouts pending their own approved screen designs. Round 11 currently reuses the Round 8 train art as a temporary spelling demonstration; that is not an approved Luminous Letter Bridge design.
- For the three approved compositions above, the generic replay and Next rectangles are hidden to preserve the approved layout. Item advancement and confirmation remain unresolved design decisions.

## 2026-11-06 Round 7 art revision for review

- The earlier Round 7 squiggle and speaker-card design did not show the blueprint's written pseudoword or three friendly creature choices. A new, separate art set and placement preview are saved in `Resources/Art`; see `ROUND7_ART_SPEC.md`.
- The preview uses the blueprint's Level 2 Whispering Flowers Valley setting. This is a new background asset and does not change the already approved Round 8 screen.
- The new word plaque and confirmation button are blank so approved Arabic item text and UI labels can be rendered with RTLTMPro. The left speaker is reserved for Simsim's instruction; three separate badges are reserved for the three option recordings.
- The revised art is awaiting visual review and is not yet loaded by the runtime. No assessment content, audio, answer key, or timer was invented.

## 2026-11-06 separate shell sprites for Rounds 7 and 8

- The Round 7 art revision is now loaded at runtime. Its panel, Simsim, creatures, audio badges, and shell decorations are separate transparent sprites. The old `round8_shell_ornaments_layer.png` is retained only as a legacy asset; gameplay no longer loads it.
- `shell_pause_button.png` is shared by Rounds 7 and 8 with an independent transparent hit target. Round 7 shows `round7_lighthouse_badge.png` and an empty `round7_lighthouse_progress_frame.png`. Round 8 shows `round8_star_progress.png` and `shell_simsim_speech_plaque.png`. These are display placeholders; reward thresholds and progress rules are still unspecified.
- Round 7's Simsim now sits at the word sign, clear of the lighthouse progress art. The word sign displays the literal `PLACEHOLDER` when no approved item text exists. Blueprint example pseudowords are not treated as approved assessment content.
- Round 7 creature cards select without playing a recording; each separate badge plays its option recording. The sign speaker is for the spoken instruction only. The temporary Confirm control and its advance behavior remain provisional pending an approved answer interaction rule.
- Round 7 correctness is used only for an item marked `APPROVED` with an answer key. Existing placeholder items remain unscored. The four pseudowords, recordings, distractors, and mapping remain missing.
- The shared pause control was shifted right of the Device Simulator camera cutout. This is a placement adjustment, not a game mechanic.

## 2026-11-06 Round 7 Simsim sprite correction

- The previous `round7_simsim_presenting.png` showed a different pose from the approved Round 7 design. The active `round7_simsim_presenting_v3.png` is a new transparent cutout based on that reference, with a tilted face, green scarf, and raised claw. The original asset remains available for comparison.
- The active sprite is placed with its claw on the word sign's top-right rim, feet near the choice row, and head clear of the lighthouse indicator. This is a visual-art adjustment only; no assessment content or behavior changed.

## 2026-11-08 twelve-round layered prototype pass

- Every blueprint round ID now maps to its own activity view in `RoundCatalog`. Rounds 7 and 8 retain their existing compositions. The other rounds use separate background, shell, board, prompt, choice, and hit-area layers. The full round design PNGs remain references only.
- New transparent board, sign, card, shell, flower, chest, bottle, bridge, tile, and button art is provisional presentation art. The Level 3 mountain background is provisional. Rounds 1–4 use the oasis; Rounds 5–7 use the valley; Rounds 9–12 use the mountain. Round 8 keeps its previously approved visual composition.
- Round 4's empty shape board and twelve individually placed shape sprites are interactive. `round4_presentation.json` explicitly marks its four demonstration targets and immediate unscored tap advance as `PLACEHOLDER`; these are not assessment keys or approved timing rules.
- Round 2 is Blended Treasure Chest: play separated phonemes, then choose the matching picture in one of three chests. Round 6 is Picture Word Garden: read a real Arabic word silently, then choose its picture. The visible numbered placeholder cards/chests are interaction stand-ins only; no word, picture, audio sequence, or answer mapping is approved.
- Rounds 2, 3, 5, 6, 9, 10, and 12 currently select then Confirm using the shared `ChoiceSelection` module. Confirmation and advance are provisional navigation choices, not approved assessment behavior. No correctness is recorded while item status is `PLACEHOLDER` or there is no approved answer key. No timer or retry policy has been chosen.
- Round 1 has three illustrated RTL sockets and five pearl tokens, as shown by its existing art. These are demonstration counts, not a segmentation specification. Round 11 has four bridge sockets and six demonstration stone tiles; the six-tile count is provisional and can be changed in `LuminousLetterBridgeRound` before approved items are loaded. Both boards allow tap-to-place as an editor/touch fallback while retaining drag and drop, and expose an unscored Continue control after all sockets are filled. This Continue rule is provisional.
- The shared Confirm image was cropped in code to remove excess transparent vertical margins; its larger hit target and button art are reusable across the choice rounds. The shared board now extends lower so the taller button belongs to the panel. Rounds 1–6 and 9–12 use a consistent aspect-preserving Simsim position beside the board and below progress; Round 7 keeps its own presenting pose, and Round 8 keeps its existing shell placement.
- All 48 `content.json` records remain `PLACEHOLDER`. Final Arabic words/sentences, pictures, recordings, keys, audio control locking, timer behavior, correctness feedback, reward thresholds, and device validation still require approved specification/assets.

## 2026-11-08 developer decisions

- The confirm button stays: the child selects an answer, then confirms. The blueprint describes a direct tap; this is a developer decision so a child can change their mind.
- Each child's results will be saved. Identification, consent and interpretation are open questions for the content partner.

## 2026-11-08 answer loop (provisional until the content partner decides)

- 3 tries per item. A wrong try rebuilds the item, with the blueprint's encouragement line and no negative signal. After the last try the game moves on calmly, with no star and without showing the answer.
- The first try is saved as the score, alongside the choice on every try, total tries, time on task (pauses and feedback excluded), hints, listens and wrong taps. Each play session writes one CSV. Children are not identified yet: rows carry only a session code.
- A star flies to the glass jar on success and rises inside it. The jar empties for each new level. Praise and "move on" wording are provisional.
- Round 4 now follows the blueprint's "tap every match": a match means the same shape in any color. Wrong taps are counted and carry no penalty. The butterfly pointer glides across the cells on its own and does not limit which cells can be tapped.
- Round 8 uses the valley background, as the blueprint places it in Level 2. It needs 3 letters to answer, one per wagon.
- Round 8 now uses the shared lighthouse and star jar and the same Simsim position as the other rounds, replacing its fixed star ornament and speech plaque.

## 2026-11-08 real content loaded

- All 48 items in `content.json` were transcribed from the partner's file of language content. They are marked `APPROVED` on the partner's instruction, though that file describes itself as a model's proposal for expert review, so confirm the review is finished.
- Answer positions run right to left: option 1 is on the right. Round 2 now has 4 chests and Round 4 a 6-cell grid, as the content specifies.
- Round 11 tiles are placed in a fixed mixed order, because the file lists the word's letters first and in order. Round 1 shows the word's picture above the panel, and Round 8 has a listen button.
- Confirmed by the content partner: the content has been expert-reviewed and is used as given, including repeated words and every option as written. Recordings follow the written vowel marks exactly (tanwin where written, sukun where written). In Rounds 9 and 12 only the position of the correct picture was changed, so it is not always first.

## 2026-11-08 game flow, audio lock, pause (compiled, not yet run)

- Full flow: child code, story, map, level start, rounds, level reward, map, ending. Story and level text is the draft sent for approval, and art spots use simple stand-ins until files arrive.
- Simsim's instruction plays on a round's first item only; each item's own audio plays automatically. Answers are dimmed and locked until the audio ends. Pause stays available, and resuming replays the instruction.
- A numeric child code replaces names and is saved with each result. Consent and who reads the results remain open.
- The closing-flower timer appears in Rounds 6 and 9, the two rounds where the blueprint describes a visible timer. It is 25 s provisionally and never ends an item.
- Music plays from `Resources/Audio/Music/ambient` when a track exists and goes silent during speech. The game is landscape only.
