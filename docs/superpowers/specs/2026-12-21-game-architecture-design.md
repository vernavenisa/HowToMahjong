# Game architecture design

Status: approved 2026-12-21
Date: 2026-12-21

## Intent

How To Mahjong helps people learn a style of mahjong and build confidence before playing with friends and family. They play against AI at several difficulties, see useful information as the game goes on, and look up rules quickly.

Hong Kong comes first. American should follow if possible, and it differs most from Hong Kong, so the engine is designed against both from the start.

## Goals

- Adding a style means adding rule modules and content, not editing the engine.
- The engine, AI, hints and buttons share one source of truth about what is legal.
- Every score can be explained pattern by pattern.
- Everything in the model is testable in edit mode without a scene.

## Non-goals for the foundation

- Online play, accounts and saved progress.
- Implementing any style other than Hong Kong.
- Final art, layout and lesson content. Each gets its own design.

## Failure would look like

- `if (style == American)` anywhere outside a rule module.
- An AI that uses information a real player could not see.
- A hint that recommends a move the game rejects.

## Constraints

- Unity 6000.3.28f1, URP, Input System package only.
- `Mahjong.Model` is plain C# with no engine references.
- No magic numbers. Player-facing timing and tuning values are serialized fields.
- Unity cannot run in the Claude session, so test results come from the user.
- Unity compiles C# 9 without `IsExternalInit`, so use readonly structs and get-only properties, not records or `init`.

## Approaches

| Approach | Trade-off | Decision |
|---|---|---|
| Rule modules on a shared engine | More thought upfront; new styles are mostly new parts | **Chosen by the user** |
| Base game with a subclass per style | Fastest for Hong Kong; American and Sichuan would override most of it | Rejected |
| Rules entirely in data files | Most flexible; needs a custom rules language to build and debug | Rejected |

House-rule values and American cards are still data. Only behaviour is code.

## Assemblies

| Assembly | Holds | References |
|---|---|---|
| `Mahjong.Model` | Tiles, engine, rule modules, scoring | None |
| `Mahjong.AI` (new, no engine references) | AI players, hand analysis, advice | Model |
| `Mahjong.View` | Table, UI, input, animation, content assets | Model, AI, Input System |
| `Mahjong.Model.Tests` | Edit mode tests | Model, AI |

The full game state is `internal` to the model, so the AI and view cannot compile against hidden tiles. Tests get access through `InternalsVisibleTo`.

```
Assets/_Project/
  Scripts/Model/  Tiles/  Engine/  Rules/  Rules/HongKong/  Scoring/
  Scripts/AI/     Analysis/  Players/  Advice/
  Scripts/View/   Table/  UI/  Input/  Content/
  Content/        RuleSets/  TileThemes/  RuleEntries/
  Tests/EditMode/
```

## Tiles

- `TileKind`: readonly struct with a category (Dots, Bamboo, Characters, Wind, Dragon, Flower, Season, Joker) and a rank.
- `Tile`: a unique id, a kind, and trait flags such as `Red` for riichi. The view animates by id; rules match by kind.
- `TileSetDefinition`: the kinds in a style and how many copies of each.

| Style | Tiles |
|---|---|
| Hong Kong | 144: 136 suits and honors, plus 8 distinct bonus tiles |
| American | 152: 136 suits and honors, 8 interchangeable flowers, 8 jokers |

`Meld` stores its actual tiles, the kind it represents, whether it is exposed, and which seat it was claimed from. Its size is not fixed: American uses groups of up to six, some containing jokers.

## Engine

The engine repeats one loop:

1. The current phase lists the seats that must decide and the legal actions for each.
2. Each of those seats submits one action.
3. When all have answered, the phase resolves them, updates state, raises events and names the next phase.

One seat deciding is a normal turn. Several seats deciding at once covers both the claim window after a discard and American's Charleston passes, so neither is a special case.

- Actions are immutable objects. An action not in the legal list is rejected.
- Phases for Hong Kong: Deal, BonusReplacement, Turn, ClaimWindow, HandEnd.
- Modules can keep their own state, such as riichi declarations or Charleston progress. Each state type supplies a public version for the seat view.
- Shuffling uses a seeded generator owned by the model. The same rule set, seed and actions always give the same game.

## Rule set

A `RuleSet` is assembled from these parts:

| Part | Responsibility | Hong Kong | American |
|---|---|---|---|
| Tile set | Which tiles exist | 144 | 152 |
| Deal | Starting hands and wall | 13, dealer draws 14th | 13, dealer has 14 |
| Pre-play phases | Anything before turn one | Bonus replacement | Charleston |
| Turn actions | What a player may do on their turn | Discard, kong, win | Discard, joker exchange, win |
| Claims | Who may take a discard, and priority | Chow, pung, kong, win | Groups of three or more, or any tile that wins |
| Hand evaluator | Is this hand complete, and how close is it | Sets and a pair, plus special hands | Match against a card |
| Win qualifier | May a complete hand be declared | Minimum faan | Concealed-hand restrictions |
| Scorer | Patterns and value | Faan | Card value and bonuses |
| Payment | Who pays whom | See defaults | Card rules |
| Hand end | What happens after a win or draw | Hand ends | Hand ends |
| Match | Dealer rotation, rounds, final result | Winds and rounds | Its own rotation |

The engine must not assume hand size, set size, that a kong draws a replacement, or that a win ends the hand.

### Hand evaluator

It returns every valid reading of a hand, because the best-scoring reading may not be the first found. It also reports how many tiles away a hand is and which kinds help. AI, hints and the information panel all use this.

### Scoring result

`ScoreResult` lists each pattern awarded, its value, and patterns dropped because another includes them. Every pattern has a stable id, such as `hk.all-triplets`, that links to its explanation.

## Hong Kong defaults

Tables vary, so each value below is an option. These defaults follow the points where two published rule sets agree, unless marked as my call.

| Option | Default |
|---|---|
| Minimum to win | 3 faan |
| Limit | 10 faan |
| Flowers and seasons | On |
| Discard win | Discarder pays the full amount |
| Self-draw win | Each opponent pays half the amount |
| Several winners on one discard | All are paid (my call) |
| Co-winners under shared payment | Winners never pay each other (my call) |
| Concealed kongs | Face down for other players until their owner wins |
| Dealer after a dealer win or a draw | Stays dealer (my call; league rules differ) |
| Match length | Four wind rounds, with a one-round option (my call) |
| Dead wall | None; replacements come from the back of the wall |
| Seven pairs | Off |
| Seven- or eight-flower wins | Off (my call) |
| Liability payments | Off at first (my call) |

Points for a discard win:

| Faan | 0 | 1 | 2 | 3 | 4 | 5 | 6 | 7 | 8 | 9 | 10 |
|---|---|---|---|---|---|---|---|---|---|---|---|
| Points | 1 | 2 | 4 | 8 | 16 | 24 | 32 | 48 | 64 | 96 | 128 |

Pattern values:

| Faan | Patterns |
|---|---|
| 1 | All sequences; concealed hand; self-draw; seat wind; round wind; each dragon set; no bonus tiles; own flower; own season; last tile; robbing a kong; win on a kong replacement (plus self-draw) |
| 2 | All four flowers or all four seasons (replaces own flower or season) |
| 3 | All triplets; mixed one suit |
| 4 | Mixed terminals and honors (includes all triplets) |
| 5 | Small three dragons (includes dragon sets) |
| 6 | Small four winds (includes wind sets) |
| 7 | All one suit |
| 8 | Great three dragons (includes dragon sets) |
| 8 | Four concealed triplets (my call; sources give 8 or 10) |
| 8 | Win on a second consecutive kong replacement (includes self-draw; my call, sources give 8 or 9) |
| Limit | All honors; all terminals; nine gates; great four winds; four kongs; thirteen orphans; heavenly hand; earthly hand |

A limit hand scores the limit and nothing is added. Claim priority is win, then pung or kong, then chow. Only the next player may chow.

Sources: [Hong Kong scoring rules](https://en.wikipedia.org/wiki/Hong_Kong_mahjong_scoring_rules), [Sparrow's Nest league rules](https://cdn.shopify.com/s/files/1/0692/7918/7239/files/Sparrow_s_Nest_HK_League_Rules_Overview.pdf).

## American readiness

American gets its own design later. The foundation leaves room for:

- **Cards as data.** A card is a list of hand patterns with suit placeholders, joker rules and values, loaded separately from the evaluator.
- **Jokers.** They may stand in only for groups of three or more. An exposed joker can be exchanged for the real tile. A discarded joker is dead.
- **Claims that depend on the finished hand.** A single or pair can be claimed only to win.

The National Mah Jongg League card is protected by copyright, so the app will not ship it without permission. The plan is an original practice card that teaches the same mechanics. Get legal advice before supporting the official card, including letting players enter it themselves.

## Seat view and events

`SeatView` is an immutable snapshot of what one seat can know: its hand, all exposed melds and discards, the wall count, scores and winds. Events are filtered the same way, so another player's draw arrives without its tile.

The AI, information panel and hints receive only a `SeatView`. A review mode after a hand can reveal everything through a separate, explicit call.

## AI and advice

- `IPlayerAgent.Decide(SeatView, legalActions)` returns one legal action. The human player is another agent whose answer comes from the UI.
- Difficulty is an `AiProfile` of plain values: how well it judges discards, how much it defends, what it aims for and how often it errs. The view supplies profiles from assets.
- Because snapshots are immutable, slower AI can think off the main thread.
- `Advisor` returns a suggested action with reason ids and values. The view turns those into words, so the model holds no player-facing text.

## View and content

- `MatchController` creates the match, asks agents for decisions and plays events in order. The model never waits for animation.
- Views listen to events and never change state. UI buttons are built from the legal actions.
- Input goes through Input System actions.
- ScriptableObjects hold rule options, AI profiles, tile themes, pacing and rule entries. They convert to plain model types when a match starts.
- Rule entries hold a title, a short explanation, a longer one and example tiles, keyed by the same ids as scoring patterns and advice.

## Proving the engine is general

A test-only `ProbeRuleSet` is built alongside the engine. It has 16-tile hands, a simultaneous passing phase, a wildcard, five-tile groups, and play that continues after the first win. It exists to fail if Hong Kong assumptions leak into the engine.

Other tests:

- Scoring examples for every Hong Kong pattern and every inclusion rule.
- Thousands of seeded games played with random legal actions, checking that tiles are never lost or duplicated and payments sum to zero.
- The same seed and actions produce the same events.
- Seat views and events never contain another seat's concealed tiles.
- Every pattern id has a rule entry. This arrives with step 6, in a view test assembly.

## What the learning features must answer

From the first playtest: faan is the hardest idea for a new player. Learning features should show, during play:

- how much faan the hand is heading for, and which patterns it comes from
- what is still missing to reach the minimum, and realistic ways to get there
- why a hand that looks complete cannot win yet

## Order of work

| Step | Result | Design |
|---|---|---|
| 1. Tiles and wall | Seeded walls for both tile sets | This document |
| 2. Engine and probe rules | Complete games with random players | This document |
| 3. Hong Kong rules | Correct claims, wins, faan and payments | This document |
| 4. Basic AI and hand analysis | A sensible opponent | Own design |
| 5. Playable table | First version people can play | Own design |
| 6. Learning features | Hints, information panel, rules lookup | Own design |
| 7. American | Second style | Own design |

The learning features come before the start screen, settings and phone builds. The user wants them in place before any platform work.

Steps 1 to 3 are the foundation and share one implementation plan.

## Left to the builder

Class names not given here, evaluator algorithms, internal collections and test layout.
