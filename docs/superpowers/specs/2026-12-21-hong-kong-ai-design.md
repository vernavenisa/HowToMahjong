# Hong Kong AI design

Status: approved 2026-12-21
Date: 2026-12-21
Builds on: `2026-12-21-game-architecture-design.md`, step 4

## Intent

People practise against the computer before playing with friends and family. Opponents should feel like people at a real table, and the easiest one should make the mistakes a real beginner makes. The same analysis will later power hints and the information panel, so every decision must be explainable.

## Goals

- Three difficulties that feel different, not just faster or luckier.
- Opponents that see only what a player in their seat could see.
- Every decision comes with reasons that can be turned into words.
- One hand analysis shared by the AI, hints and information panel.

## Non-goals

- Hint and information panel screens, and their wording.
- An unbeatable opponent.
- AI for other styles. The structure leaves room for them.

## Failure would look like

- A beginner whose mistakes look random, such as breaking a finished set for no reason.
- An opponent that loses on purpose.
- An expert that seems to know hidden tiles.

## Approaches

| Approach | Trade-off | Decision |
|---|---|---|
| Rules and hand plans: compare a few target hands, then score each move | Fast and explainable; needs tuning by hand | **Recommended** |
| Simulation: guess the hidden tiles and play out many games per move | Could be stronger; slow on phones and hard to explain | Not chosen |
| Machine learning | Could be strongest; needs training, and its reasons are opaque | Not chosen |

Explaining moves is the point of this app, so the first approach fits best.

## Hand analysis

For any hand, the analysis reports:

- **Tiles away:** how many more useful tiles complete the hand. Zero is complete and one is ready to win.
- **Helpful tiles:** which kinds bring it closer, and how many of each could still be out there. That is four minus every copy the player can see.
- **Discard choices:** for each tile, how far away the hand would be without it and how many helpful tiles would remain.

### Hand plans

In Hong Kong a complete hand still cannot win below the minimum faan. The analysis therefore measures the hand against several plans:

| Plan | Faan from the plan |
|---|---|
| Any complete hand | 0 |
| All sequences | 1 |
| All triplets | 3 |
| Mixed one suit | 3 |
| All one suit | 7 |
| Thirteen orphans | Limit |
| Seven pairs, when switched on | 4 |

Each plan adds faan the player already has or can expect: dragon and wind sets, flowers and seasons, no bonus tiles, and a concealed hand. A plan is **workable** if its expected faan reaches the minimum. Rarer hands are still scored when they happen, but the AI does not aim for them.

## Difficulties

| | Beginner | Casual | Experienced |
|---|---|---|---|
| Choosing a plan | Chases the closest hand and often forgets the minimum | Picks a workable plan early and is slow to change it | Weighs distance, value and tiles left every turn |
| Discarding | Usually sensible, sometimes a poorer choice | Good, with rare slips | Best move it can find |
| Counting visible tiles | No | Yes | Yes |
| Claiming tiles | Eager, even when it hurts the hand | Only when it moves the plan forward | Also weighs speed against value |
| Watching opponents | Barely | Once someone shows three sets | From the first signs |
| Scores | Ignores them | Ignores them | Takes fewer risks when ahead late in the match |

### Believable mistakes

A beginner's mistakes come from missing something, not from picking at random:

- Claiming a pung too early and ending up short of three faan
- Waiting for a tile that has already gone
- Breaking up a useful pair, or keeping a lone tile too long
- Discarding a dangerous tile when someone is clearly close to winning

Limits that keep them believable:

- A slip is always one of the better remaining choices, never the worst tile in the hand.
- No difficulty breaks a finished set by mistake.
- Every difficulty takes a win when one is offered.

## Defence

An opponent looks threatening when they have several exposed sets, when those sets share a suit, or when the wall is running low. A tile is riskier if it fits that suit or few copies of it have been seen. It is less risky if that opponent recently discarded the same kind.

In Hong Kong rules a player may win on a tile they discarded earlier, so nothing is called safe, only safer. Hints must use the same wording.

An opponent that decides to defend gives up progress on its own hand in exchange for less risky discards.

## Structure

New assembly `Mahjong.AI`, plain C# with no Unity references, using only the public parts of `Mahjong.Model`.

| Part | Responsibility |
|---|---|
| `IPlayerAgent` | Takes a `SeatView` and the legal actions, returns one action |
| `AiPlayer` | Scores each legal action using its strategy, then applies its profile |
| `AiProfile` | Plain values for one difficulty |
| `IHandStrategy` | Style-specific analysis and judgement; `HongKongStrategy` is the first |
| `ScoredAction` | An action, its score and its reasons |
| `HandRunner` | Plays a hand to the end with a set of agents |

`AiPlayer` can also return its full ranked list. Hints will use the Experienced ranking with no slips. Each AI has its own seeded random source, so games can still be replayed.

### Profile values

Counts visible tiles, respects the minimum faan, slip chance, how much worse a slip may be, claim eagerness, how strong a threat must be before defending, and how much scores matter.

Tests use built-in defaults. In the game these values live in a Unity asset with serialized fields. Thinking time is pacing, not skill, so it belongs to the table.

### Changes to the model

- `SeatView` gains every player's score and seat wind, and which seat offered the current tile.
- `HandSetup` carries the scores in from the match.
- The replay test is extended to compare melds, scores and payments.

## Testing

- Known hands with known distances, helpful tiles and plans.
- One test per skill: for example, a casual player avoids waiting on a tile that has gone.
- One test per believable limit, including never breaking a finished set by mistake.
- 1,000 complete hands for each difficulty without an illegal move.
- The same seed gives the same decisions.
- Strength, over many seeded matches with seats rotated: Experienced scores more than Casual, and Casual more than Beginner.
- Beginners still win some hands at a table of Casual players.
- Typical decisions take under 50 ms in the test build. The table can also run them off the main thread.

Measured over 1,000 hands per matchup, two of each player, per player:

| Matchup | Stronger wins | Weaker wins | Stronger's average points per hand |
|---|---|---|---|
| Experienced and Casual | 22% | 20% | +2.0 |
| Casual and Beginner | 26% | 11% | +1.8 |
| Experienced and Beginner | 26% | 11% | +3.7 |

Before risk is shown to learners, its percentages need calibrating: they currently run two to four times too high.

## Left to the builder

Algorithms, scoring weights and class names not given here.
