# Playable table design

Status: draft for review
Date: 2026-12-21
Builds on: `2026-12-21-game-architecture-design.md`, step 5

## Intent

This is the first version people can play: one person against three AI opponents, for a full Hong Kong match. It should feel like sitting at a real table and be readable for someone who has never played.

## What the user decided

- A 3D table with a fixed camera.
- Made for phones, in landscape.
- The game plays by real table rules, so players know what to expect.

## Goals

- Every tile the player needs to read is readable on a phone at arm's length.
- A new player always knows whose turn it is and what they can do.
- Table, tiles, colors and timing can be adjusted in Unity without code.

## Non-goals

- Hints, the information panel and rules lookup. They come next and have space reserved.
- Saving a match, sound, music, and final art.
- House-rule screens. The options exist and use their defaults.
- Moving the camera.

## Failure would look like

- Squinting at tiles, or tapping the wrong one.
- Discarding by accident.
- Opponents acting so fast that the player cannot tell what happened.

## Approaches

| Approach | Trade-off | Decision |
|---|---|---|
| A setup tool creates the scene, prefabs and materials | Ordinary Unity objects that can be restyled by eye; run once from a menu | **Recommended** |
| Code builds the table each time the game starts | No setup, but hard to adjust by eye | Not chosen |
| Assembled by hand from instructions | Most control; slow and easy to get wrong | Not chosen |

The tool only creates what is missing. It never overwrites something that has been changed by hand unless asked to rebuild it.

## Screen layout

| Area | Contents |
|---|---|
| Bottom edge | The player's hand, large and facing the camera, with exposed sets and flowers in a row just in front of it |
| Center | Four discard areas in rows of ten, around a panel with the round wind and tiles left |
| Left, right and far edges | Opponents' standing tiles, their exposed sets, and flowers |
| Beside each player | Name, seat wind, score and a dealer marker |
| Lower right, above the hand | Action buttons, only when there is a choice |
| Top corners | Menu, plus space kept for hints and rules |

Both landscape directions work, and portrait is switched off. Everything important stays clear of notches and rounded corners. Wider and narrower phones keep the whole table in view.

Touch targets are at least 44 points. Fourteen tiles across a typical phone leave about 50 points each.

The wall is a counter in this version, not 144 stacked tiles, which would crowd a phone.

## Tiles

- Original faces: dots, bamboo sticks and Chinese characters, plus winds, dragons, flowers and seasons.
- Characters are drawn from Noto Serif CJK, which is under the SIL Open Font License. Only images ship, not the font.
- An optional corner label shows a number or letter for people still learning the symbols. It is on by default.
- Suits differ by shape as well as color.
- A tile's face, back and body are separate, so a tile theme can replace them later.

## Playing a turn

1. A drawn tile slides in and sits slightly apart from the sorted hand.
2. One tap lifts a tile. A second tap discards it, and tapping another tile lifts that one instead.
3. With a mouse, hovering highlights and clicks work the same way.
4. When a win or kong is possible, its button appears. Discarding instead declines it.

When someone else discards:

- The latest discard is always highlighted.
- If the player can claim it, the legal choices appear with Pass. The game waits.
- If there are several chows, the player picks from small previews of each.
- If another player's claim takes priority, a short message says so.

Nothing the player could not know is shown. The game does not reveal that an opponent is considering a claim.

## Opponents

Each action has a short pause and a movement, and claims show a label such as "Pung" beside the player. A speed setting offers relaxed, normal and quick. AI decisions run off the main thread, so the table never freezes.

## End of a hand and match

- The winner's tiles turn face up, including any concealed kong.
- The panel shows the winning hand as tiles, with the winning tile highlighted. Each pattern has a one-line meaning.
- When several players win, each hand gets its own page.
- A panel lists each scoring pattern and its faan, the total, and what each player pays or receives.
- Patterns already included in another are listed separately, so the total makes sense.
- A draw says so plainly.
- After the last hand, final standings show with Play again and Menu.

## Start screen

- Difficulty for the three opponents, together or one by one. Default: Beginner.
- Match length: one round (default) or four.
- Corner labels and game speed. These also appear in the in-game menu.

Settings are remembered on the device. Leaving a match ends it, after a confirmation.

## Structure

| Part | Responsibility |
|---|---|
| `MatchController` | Creates the match, asks each player for a decision, moves from hand to hand |
| `EventPlayer` | Plays game events in order, one animation at a time |
| `HumanPlayer` | Turns taps and buttons into one of the legal actions |
| `TableView` | Knows where every tile belongs and moves it there |
| `TileView` | One tile: its face, back, highlight and movement |
| `ActionBar`, `PlayerPanel`, `CenterPanel`, `HandResultPanel`, `StartScreen` | Interface |
| `TableSetup` | The Editor tool |

- Views use only the player's own `SeatView`, legal actions and filtered events, so they cannot show hidden tiles.
- A decision is requested only after earlier animations finish.
- Tiles are reused, not created and destroyed.
- Sorting, layout positions, button choices and result text are plain classes, so they can be tested without a scene.
- The interface uses Unity's Canvas system with TextMeshPro. Taps, clicks and hover come through the Input System package.
- Timing, spacing, camera, colors and AI values are serialized fields or settings assets.
- Pattern names live in a content asset, keyed by the existing ids. Explanations are added to it later.

New assemblies: `Mahjong.View.Editor` for the setup tool and `Mahjong.View.Tests` for edit mode tests.

The game gets a new scene, `Assets/_Project/Scenes/Game.unity`. The sample scene is left alone.

## Checking it

Automated tests:

- Layout positions never overlap, for every hand size and number of kongs.
- Buttons offered always match the legal actions.
- Every pattern id has a name.
- A full match runs through the controller with animations switched off.

Unity cannot run in the Claude session, so the user checks look and feel in four rounds:

1. The empty table, camera and tiles, on a computer and at phone size
2. One full hand against opponents
3. The end of a hand and a whole match
4. The start screen, settings and a build on a phone

Target: a steady 60 frames per second on a mid-range phone.

## Constraints to plan around

- View code cannot be compiled in the Claude session, because it needs Unity. The first round will probably turn up compile errors to paste back.
- TextMeshPro needs its essential resources imported once. The setup tool should do this or say so clearly.
- Images use Git LFS. If they cannot be uploaded from the session, the user commits them.

## Left to the builder

Exact measurements, animation curves, colors within the wood, felt and ivory look, and class names not given here.

## Known gaps to fix later

- Hands with eight or more scoring patterns can crowd the results card. None appeared in about 1,800 simulated wins.
- The shade behind the results card stops at the safe area, so notched and squarer screens show bright edges.
