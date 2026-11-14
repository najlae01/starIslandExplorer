# Star Island Explorer: where the game differs from the blueprint

The blueprint (`03_llm22.json`) is the reference, and nothing changes without a reason. The changes are grouped by that reason. Where the game follows the experts' content file, that file takes priority and the point is settled. Status: **Decision** means agreed and intended. On 2026-11-14 the experts approved every point that was awaiting them.

## 1. The blueprint cannot be followed as written

| Area | Blueprint | What the game does | Reason | Status |
| --- | --- | --- | --- | --- |
| Font | OpenDyslexic with a clear rounded Arabic font | Noto Naskh Arabic through RTLTMPro | OpenDyslexic has no Arabic letters; Noto Naskh has the joined letter forms and vowel marks the game needs and is free to ship. Approved by the experts | Decision |
| Letter spacing | +7% between letters | Normal spacing | Arabic letters join, and added spacing would separate them. Approved by the experts | Decision |
| Listen again | Permanent "listen again" button that repeats the word or letter | Only in rounds with a word recording (1, 2, 3, 5, 8 and 11); it hops gently after 8 seconds, at most twice per item | The other rounds have no word to repeat | Decision |
| Round 1 Pearl Sound Stones | One marker per individual sound | Pearl count matches the content file's chunks (for example قَ / لَ / مٌ) | The experts' content file takes priority | Decision |
| Round 4 Star and Shape Path | Larger grid in rows | A 6-cell grid | The experts' content file sets 6 cells and takes priority | Decision |
| Round 4 Star and Shape Path | Rapid naming | Tap every match; time and wrong taps saved, no right or wrong mark | The game has no speech input. Approved by the experts | Decision |
| Round 11 Luminous Letter Bridge | Letter cards | Tiles shown in one fixed mixed order, the same for every child | The content file lists the word's letters in order, which would give the answer away; one fixed order keeps the task equal for all children | Decision |

## 2. Requested by the lead researcher

| Area | Blueprint | What the game does | Reason | Status |
| --- | --- | --- | --- | --- |
| Timers | Timed in Rounds 6, 7, 9, 10 and 12; a closing flower in Round 6 and a visual timer in Round 9 | No timer on screen in any round. The time each answer takes is still saved with the results | The experts decided against any visible timer, so the children are not put under stress; the answer time is measured in the background | Decision |
| Text on screen | Labels such as "listen again", "continue the journey" and "rest" | No text outside the activities: buttons use symbols (play, home, check, cross), screens between rounds continue with a tap, and Simsim says every line | Reading is too hard for the children being screened, so only what an activity asks them to read is written | Decision |
| Round 6 Picture Word Garden | Wooden sign with the word | Word on a cream plate, with no wooden sign, and three identical plain picture frames | No busy screens; the blueprint also asks for dark text on a light background and no visual distraction | Decision |
| Rounds 9 and 12 Word Mirror, Story Panels | Mirror and story-panel themed boards; answer position not specified | Same board as Round 6 (gold frame, cream plate, three identical picture frames). The correct picture is not always first | No busy screens, and one consistent look; answer positions agreed with the lead researcher | Decision |
| Round 7 Friendly Alien Sounds | Pseudowords from the expert file | Items 1–3 changed: دَزَقَ replaces دَزَفَ; item 2 is now شَكِمَ (options شَكِدَ / شَكِمَ / شَكَمَ); item 3 is now قَفَحَ (options قَفِحَ / قَفَسَ / قَفَحَ). The correct option keeps its position | م/ف and س/ث have close articulation points, and م/ب share one. Her document marks only the options; the targets for items 2 and 3 are the only words that differ from both other options by a single sound, as her document requires | Decision |
| Round 10 Close Star Echoes | Level 3, round 2 | Skipped: the game goes from Round 9 straight to Round 11, and saves no Round 10 results. The round's code and content stay, marked `"skipped": true` in `rounds.json` | The experts judged its items too difficult for first graders | Decision |

## 3. Cut for the deadline

| Area | Blueprint | What the game does | Reason | Status |
| --- | --- | --- | --- | --- |
| Opening | Short cartoon film and illustrated story | Five illustrated story panels, animated to match what Simsim says (slow camera moves, a lamp that glows then fades, scattering crystals) | A drawn film does not fit the deadline; the animated panels tell the same story | Decision |
| Rewards | Sticker album at the end of each stage | Earned stickers shown together on the map, with no separate album screen | Keeps scope within the deadline | Decision |
| Avatar | Simple customization | Not built | Keeps scope within the deadline | Decision |

## 4. Design choices made during development

| Area | Blueprint | What the game does | Reason | Status |
| --- | --- | --- | --- | --- |
| Answering | Tap an answer directly, then move on automatically | Tap to select, then press a confirm button (a check mark), which pulses gently if the child waits | An accidental tap would otherwise count as an answer, which would distort the assessment | Decision |
| Instruction | Spoken before each item, with answers locked while it plays | Spoken before a round's first item (and after a break), then the word, with answers locked. On items 2 to 4 the word plays straight away with answers locked, and Simsim repeats the instruction if the child has not tapped anything for 5 seconds | The child hears the full instruction once per round, gets it again whenever they seem unsure, and is not made to wait for it three more times | Decision |
| Text size | Titles 24–26 pt, words and options 18–20 pt | No titles (no text outside the activities); each word, letter or sentence is sized to fill its plate, larger than 20 pt | Large, clear reading targets for first graders on a phone or tablet | Decision |
| Star jar | Stars rise in a glass jar beside the lighthouse (the lighthouse counter) | The jar alone at the top right; each background already paints the lighthouse. It holds one level's stars, then empties for the next | Less on screen | Decision |

The child code screen is an addition rather than a change: the blueprint does not say how results are matched to a child, so an adult enters a number code first. The code also keeps the child's place: if the app is closed, entering the same code again skips the story and opens the map, and the level continues at the same round and item with its stars.
