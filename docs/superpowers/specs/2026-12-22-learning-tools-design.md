# Learning tools design

Status: direction approved by the user on 2026-12-22, with clearer status labels in the tray
Builds on: `2026-12-21-game-architecture-design.md`, step 6

## Intent

A new player should always be able to find out what a word means, what their hand is worth so far, and what it could still become. Faan is the hardest idea, so it gets the most help.

## Goals

- Play at a comfortable pace.
- Any mahjong word can be explained without leaving the game.
- The player can see which faan they have, which are close, which are possible and which are gone, and why.

## Non-goals

- Advice on what to discard or call. The tray says what is possible, not what is wise.
- A rulebook, guided lessons, the start screen and phone builds.

## Part 1: pausing, settings and speed

- A Settings button in the top right opens a card with a speed slider and a switch for numbers and letters on tiles.
- The slider is continuous, applies at once and is remembered on the device. It starts at the old Relaxed pace.
- The player's own turn is never timed.
- Cards that explain or change things pause play. The tray does not.

## Part 2: tappable words

- Mahjong words are gold and underlined. Only tappable words use this style.
- Tapping one pauses play and shows its meaning with example tiles. Words inside the explanation can be tapped too.
- Only the first use of a word in each piece of text is marked, to avoid clutter.
- When a discard can be claimed, the prompt names the choices, so each can be looked up before deciding.
- The text lives in an asset that can be edited in Unity.

## The message line

The user found the old line small and out of the way. It now sits in the middle of the table, between the four discard areas, and says who called what, or what the player can do. A gold border means the game is waiting for the player. The round and tiles left moved to the top left. Ordinary discards are not announced, because that was distracting.

Gold boxes are always buttons. Calls appear as ivory speech bubbles with red lettering, pointing at the player who called.

## Part 3: the faan tray

A tab on the left edge shows the current count, such as "2 of 3". Tapping it opens or closes the tray, which covers the left opponent while open.

| Group | Contents |
|---|---|
| You have it | Would count if the player won now |
| Almost there | A few tiles away, with how many are needed |
| Still possible | Could still happen, including patterns that depend on how the hand is won |
| Can't get it this hand | With the reason |

- Each group has a solid colored bar with an icon, plain words and, for the first, its total faan. Color is never the only signal.
- Rare hands are folded away.
- A newly earned faan shows a short message that fades and does not stop play.
- Patterns can move back, for example when a hidden pung is broken up.
- A concealed hand and having no flowers sit under "You have it", with what would lose them. They count if the player wins now, so leaving them out would make the total wrong.
- A dragon or wind pung is "Almost there" once the player holds a pair. Whole-hand patterns are close within two tiles of winning.
- When a hand is complete but worth too little, the message line says how much faan it has and how much it needs.
- Tapping a pattern explains it, using the same card as part 2.

## Approaches

| Choice | Alternative | Why |
|---|---|---|
| Words are marked as text is drawn | Mark each text by hand | New text gets explanations without extra work |
| Pause by stopping game time | A pause flag in every animation | One switch covers movement and waiting |
| Tray covers the left side | Shrink the table | Tiles stay readable |
| Pattern progress worked out beside the scoring rules | Reuse the AI's plans | The AI only considers some patterns; players need all of them |

## Checking it

- Tests: every term has an explanation and valid example tiles, words are marked once and never inside other markup, speed blends smoothly, and preferences are remembered.
- For the tray: on simulated hands, "You have it" must match what the scorer awards, and nothing marked impossible may ever be scored.

## Known gaps to fix later

- "All one suit" can show too few tiles needed when it is seven or more away, because the shared distance cache treats three copies of a tile as plenty.
- The open tray hides the round panel, and part of the left player's discards.
