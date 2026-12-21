# Hong Kong Foundation Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Play and score complete Hong Kong matches in plain C#, on an engine that other mahjong styles can reuse.

**Architecture:** A phase-based engine collects one action from each pending seat, resolves them, and raises events filtered per seat. A `RuleSet` assembles the phases and rules for a style. Hong Kong is the first rule set; a test-only probe rule set keeps the engine general.

**Tech Stack:** Unity 6000.3.28f1, C# 9, NUnit through Unity Test Framework 1.6.0.

**Spec:** `docs/superpowers/specs/2026-12-21-game-architecture-design.md`, steps 1 to 3 of its order of work.

## Global Constraints

- All production code goes in `Assets/_Project/Scripts/Model/`, assembly `Mahjong.Model`, with no Unity references.
- All tests go in `Assets/_Project/Tests/EditMode/`, assembly `Mahjong.Model.Tests`.
- C# 9 on .NET Standard 2.1. No records and no `init`; use readonly structs and get-only properties.
- One public type per file. Minimal comments. No magic numbers: name every rule value.
- Full game state is `internal`. Tests see it through `InternalsVisibleTo("Mahjong.Model.Tests")`.
- No Hong Kong names or values outside `Rules/HongKong/`, except its tile set in `Tiles/TileSets.cs`.
- The engine never assumes a hand size, a set size, that a kong draws a replacement, or that a win ends the hand.
- Work on branch `feature/hong-kong-foundation`. Never commit `.csproj` or `.sln` files.

## Review Focus

1. An action from the wrong seat, not in the legal list, or after the hand ends: throws `InvalidOperationException` and changes nothing (Task 3).
2. A listener that submits an action while events are being delivered: events still arrive in order (Task 3).
3. A bonus tile or kong needs a replacement but the wall is empty: the hand is a draw, not a crash (Task 8).
4. Two players complete a hand on one discard but only one has enough faan: only that player is offered the win (Task 8).
5. A hand that can be read as sequences or triplets: the higher-scoring reading is used (Task 6).

## Running tests

Unity is not available to the agent, so tests run in two places:

- **Every task, by the agent:** a scratch project outside the repo, called **the harness** below. It has a `netstandard2.1` library named `Mahjong.Model` and a `net8.0` console app named `Mahjong.Model.Tests`, both with `LangVersion` 9.0. The app references Unity's own `nunit.framework.dll` from `Library/PackageCache/com.unity.ext.nunit@*/net40/unity-custom/` and runs tests with `NUnitTestAssemblyRunner`. Exclude `TestRunLogger.cs`, which needs the Unity Editor. Set `UseAppHost` to false and clear the NuGet sources. This setup has been tried and works. Run: `dotnet run --project Tests`
- **After Tasks 4 and 10, by the user:** Unity's Test Runner, EditMode, Run All. Opening Unity also creates the `.meta` files, which are then committed.

## Decisions made in this plan

These fill gaps in the spec. The user can change any of them.

- Bonus-tile faan count toward the 3-faan minimum.
- A concealed kong keeps the hand concealed.
- After claiming a chow or pung, the player may only discard.
- On the last discard, only winning claims are allowed.
- Payments that do not divide evenly round up.
- "No bonus tiles" scores nothing when bonus tiles are switched off.
- A bonus tile drawn between two kongs does not break the consecutive-kong bonus.
- Flower-collection wins and liability payments are left out, not added as unused options.
- "Tiles away" analysis moves to the AI design, where it is first used.

## File structure

```
Scripts/Model/
  AssemblyInfo.cs
  Tiles/     TileCategory TileKind TileTraits Tile TileCount TileSetDefinition TileSets
             IRandomSource SeededRandom Wall
  Engine/    MeldType Meld PlayerAction (+ one file per action) GameEvent (+ one file per event)
             SeatState HandState IRuleState IPhase HandEngine HandSetup HandOutcome SeatView PlayerView
             DealPhase DrawPhase TurnPhase ClaimPhase TurnFlow ClaimOffer DrawSource
             Match MatchPosition
  Rules/     RuleSet ITurnActionRule IClaimRule IHandEndRule IMatchRule IHandEvaluator HandReading HandForm
  Scoring/   ScoreResult ScoredPattern SkippedPattern
  Rules/HongKong/  HongKongOptions HongKongRules HongKongHandEvaluator HongKongPatterns
             HongKongScorer HongKongWinContext HongKongPayment HongKongRuleState
             BonusReplacementPhase ChowClaim PungClaim KongClaim WinClaim
             KongTurnAction WinTurnAction HongKongMatchRule
Tests/EditMode/
  TileNotation.cs  StackedWall.cs  ProbeRuleSet.cs  RandomPlayer.cs  and one *Tests.cs per task
```

---

### Task 1: Tiles and tile sets

**Files:** Create `AssemblyInfo.cs`, the first seven `Tiles/` files, `TileNotation.cs`, `TileSetTests.cs`

**Interfaces — Produces:**
- `enum TileCategory { Dots, Bamboo, Characters, Wind, Dragon, Flower, Season, Joker }`
- `readonly struct TileKind : IEquatable<TileKind>` — `TileKind(TileCategory category, int rank)`, `Category`, `Rank`, `IsSuited`, `IsHonor`, `IsTerminal`. Winds rank East 1, South 2, West 3, North 4. Dragons rank Red 1, Green 2, White 3.
- `[Flags] enum TileTraits { None = 0, Red = 1 }`
- `readonly struct Tile : IEquatable<Tile>` — `Tile(int id, TileKind kind, TileTraits traits = TileTraits.None)`; equality is by `Id`
- `readonly struct TileCount` — `Kind`, `Count`, `Traits`
- `sealed class TileSetDefinition` — `TileSetDefinition(IReadOnlyList<TileCount> counts)`, `IReadOnlyList<Tile> CreateTiles()` with ids from 0
- `static class TileSets` — `HongKong(bool includeBonusTiles)`, `American()`
- Test helper `TileNotation.Kinds(string) : List<TileKind>`. Digits then `d`, `b`, `c`, `f` or `s` (dots, bamboo, characters, flowers, seasons); `E S W N` winds; `R G P` dragons (P is white); `J` joker. Spaces are ignored.

- [ ] **Step 1: Set up.** Create the branch, build the harness, and commit the spec and this plan.
- [ ] **Step 2: Write failing tests**

```csharp
[Test] public void HongKongHas144Tiles() => Assert.AreEqual(144, TileSets.HongKong(true).CreateTiles().Count);
[Test] public void HongKongWithoutBonusHas136Tiles() => Assert.AreEqual(136, TileSets.HongKong(false).CreateTiles().Count);
[Test] public void HongKongBonusTilesAreDistinct() =>
    Assert.AreEqual(8, TileSets.HongKong(true).CreateTiles().Select(t => t.Kind)
        .Where(k => k.Category == TileCategory.Flower || k.Category == TileCategory.Season).Distinct().Count());
[Test] public void AmericanHas152Tiles() => Assert.AreEqual(152, TileSets.American().CreateTiles().Count);
[Test] public void AmericanFlowersAreInterchangeable() =>
    Assert.AreEqual(8, TileSets.American().CreateTiles().Count(t => t.Kind == new TileKind(TileCategory.Flower, 1)));
[Test] public void TileIdsAreUnique()
{
    var tiles = TileSets.American().CreateTiles();
    Assert.AreEqual(tiles.Count, tiles.Select(t => t.Id).Distinct().Count());
}
[Test] public void NotationReadsMixedTiles() =>
    CollectionAssert.AreEqual(new[] { new TileKind(TileCategory.Dots, 1), new TileKind(TileCategory.Dots, 9),
        new TileKind(TileCategory.Wind, 1), new TileKind(TileCategory.Dragon, 3) }, TileNotation.Kinds("19d E P"));
```

- [ ] **Step 3: Run the harness.** Expected: compile errors for missing types.
- [ ] **Step 4: Implement the interfaces above.** `TileSets.American()` has 8 of flower rank 1 and 8 of joker rank 1.
- [ ] **Step 5: Run the harness.** Expected: all pass.
- [ ] **Step 6: Commit** `Add tiles and tile sets`

### Task 2: Seeded shuffle and wall

**Files:** Create `Tiles/IRandomSource.cs`, `Tiles/SeededRandom.cs`, `Tiles/Wall.cs`, `WallTests.cs`

**Interfaces — Produces:**
- `interface IRandomSource { int Next(int exclusiveMax); }`
- `sealed class SeededRandom : IRandomSource` — `SeededRandom(ulong seed)`
- `internal sealed class Wall` — `Wall(IReadOnlyList<Tile> tiles)`, `static Wall Shuffled(TileSetDefinition set, IRandomSource random)`, `int Remaining`, `bool TryDrawFront(out Tile tile)`, `bool TryDrawBack(out Tile tile)`

- [ ] **Step 1: Write failing tests**

```csharp
[Test] public void SameSeedGivesSameOrder() => CollectionAssert.AreEqual(DrawAll(42), DrawAll(42));
[Test] public void DifferentSeedsGiveDifferentOrders() => CollectionAssert.AreNotEqual(DrawAll(1), DrawAll(2));
[Test] public void ShuffleKeepsEveryTile() => Assert.AreEqual(144, DrawAll(7).Distinct().Count());
[Test] public void FrontAndBackDrawFromOppositeEnds()
{
    var tiles = TileSets.HongKong(true).CreateTiles();
    var wall = new Wall(tiles);
    wall.TryDrawFront(out var front);
    wall.TryDrawBack(out var back);
    Assert.AreEqual(tiles[0], front);
    Assert.AreEqual(tiles[143], back);
    Assert.AreEqual(142, wall.Remaining);
}
[Test] public void EmptyWallRefusesBothDraws()
{
    var wall = new Wall(new Tile[0]);
    Assert.IsFalse(wall.TryDrawFront(out _));
    Assert.IsFalse(wall.TryDrawBack(out _));
}
```

`DrawAll(ulong seed)` shuffles the 144-tile set and returns the ids drawn from the front.

- [ ] **Step 2: Run the harness.** Expected: compile errors.
- [ ] **Step 3: Implement.** Use SplitMix64 with rejection sampling, not `System.Random`, whose sequence can differ between runtimes. Shuffle with Fisher-Yates.
- [ ] **Step 4: Run the harness.** Expected: all pass.
- [ ] **Step 5: Commit** `Add seeded shuffle and wall`

### Task 3: Engine core

**Files:** Create `Engine/` files from `MeldType` to `PlayerView`, `Rules/RuleSet.cs`, `HandEngineTests.cs`

**Interfaces — Consumes:** Tasks 1 and 2. **Produces:**
- `enum MeldType { Sequence, Group }`
- `sealed class Meld` — `Meld(MeldType type, TileKind kind, IReadOnlyList<Tile> tiles, bool isExposed, int? claimedFrom)`. For a sequence, `Kind` is the lowest tile.
- `abstract class PlayerAction` — `int Seat`, value equality. Concrete: `PassAction(seat)`, `DiscardAction(seat, Tile tile)`, `ClaimMeldAction(seat, MeldType type, IReadOnlyList<Tile> fromHand)`, `DeclareKongAction(seat, TileKind kind)`, `DeclareWinAction(seat)`
- `abstract class GameEvent` — `virtual GameEvent ViewedBy(int seat) => this`. Concrete: `HandStartedEvent`, `TilesDealtEvent(int seat, int count, IReadOnlyList<Tile> tiles)`, `TileDrawnEvent(int seat, Tile? tile, DrawSource source)`, `BonusRevealedEvent(int seat, Tile tile)`, `TileDiscardedEvent(int seat, Tile tile)`, `MeldMadeEvent(int seat, Meld meld)`, `HandWonEvent(int seat, ScoreResult score, IReadOnlyList<int> payments)`, `HandDrawnEvent`. For other seats, dealt tiles become an empty list and a drawn tile becomes null.
- `enum DrawSource { Front, Back }`
- `internal sealed class SeatState` — lists `Concealed`, `Melds`, `Bonus`, `Discards`; `Tile? Drawn`; `bool IsActive` (false once a seat has finished)
- `internal sealed class HandState` — `Seats`, `Wall`, `DealerSeat`, `RoundWind`, `int NextActiveSeat(int seat)`, `Raise(GameEvent)`, `T RuleState<T>() where T : class, IRuleState, new()`, `RecordWin(int seat, ScoreResult score, IReadOnlyList<int> payments)`
- `internal interface IRuleState { object ViewFor(int seat); }`
- `internal interface IPhase { IReadOnlyList<PlayerAction> LegalActions(HandState state, int seat); IPhase Resolve(HandState state, IReadOnlyList<PlayerAction> actions); }`. A phase with no legal actions for any seat resolves immediately. `Resolve` returns null when the hand is over.
- `readonly struct HandSetup` — `DealerSeat`, `RoundWind`
- `sealed class HandOutcome` — `IReadOnlyList<int> Winners`, `IReadOnlyList<int> Payments` (summed per seat), `bool IsDraw`
- `sealed class HandEngine` — `HandEngine(RuleSet rules, HandSetup setup, IRandomSource random)`, internal overload taking a `Wall`; `Start()`, `IReadOnlyList<int> PendingSeats`, `LegalActions(int seat)`, `Submit(PlayerAction action)`, `SeatView GetView(int seat)`, `Subscribe(int seat, Action<GameEvent> listener)`, `bool IsFinished`, `HandOutcome Outcome`
- `sealed class SeatView` — `Seat`, `Hand`, `Drawn`, `IReadOnlyList<PlayerView> Players`, `WallRemaining`, `DealerSeat`, `RoundWind`, `T RuleView<T>()`. `PlayerView` has `ConcealedCount`, `Melds`, `Bonus`, `Discards`. All lists are copies.
- `sealed class RuleSet` — public `Id`, `SeatCount`, `TileSet`; internal `Func<IPhase> CreateFirstPhase`
- `Scoring/ScoreResult.cs` — `ScoreResult(int total, int uncappedTotal, IReadOnlyList<ScoredPattern> awarded, IReadOnlyList<SkippedPattern> skipped)`; `ScoredPattern(string id, int value)`; `SkippedPattern(string id, string includedIn)`

- [ ] **Step 1: Write failing tests** using small fake phases inside the test file:

```csharp
[Test] public void WaitsForEveryPendingSeatBeforeResolving()
[Test] public void PhaseWithNoActionsResolvesImmediately()
[Test] public void RejectsActionFromSeatThatIsNotPending()       // throws InvalidOperationException
[Test] public void RejectsActionNotInLegalList()                 // throws; PendingSeats unchanged
[Test] public void RejectsSecondActionFromSameSeat()
[Test] public void RejectsActionAfterHandEnds()
[Test] public void OtherSeatsDoNotSeeDrawnTile()                 // Tile null for seat 1, set for seat 0
[Test] public void OtherSeatsDoNotSeeDealtTiles()                // Count 13, Tiles empty
[Test] public void ViewIsUnchangedByLaterPlay()                  // snapshot taken before Submit keeps its hand
[Test] public void SubmittingFromListenerKeepsEventOrder()       // listener submits on first event; order seen is 1, 2, 3
```

- [ ] **Step 2: Run the harness.** Expected: compile errors.
- [ ] **Step 3: Implement.** Validate before changing anything. Queue events while a phase resolves and deliver them once state has settled; if a listener submits, its events join the end of the queue.
- [ ] **Step 4: Run the harness.** Expected: all pass.
- [ ] **Step 5: Commit** `Add phase-based hand engine`

### Task 4: Shared turn flow and the probe rule set

**Files:** Create the `Engine/` files from `DealPhase` to `ClaimOffer`, `ITurnActionRule`, `IClaimRule`, `IHandEndRule`, `ProbeRuleSet.cs`, `RandomPlayer.cs`, `ProbeRuleSetTests.cs`

**Interfaces — Consumes:** Task 3. **Produces (all internal):**
- `DealPhase(int handSize, Func<HandState, IPhase> next)` — deals each seat its full hand, starting with the dealer
- `sealed class ClaimOffer` — `Tile Tile`, `int FromSeat`, `bool IsAddedKong`
- `interface ITurnActionRule { IEnumerable<PlayerAction> GetActions(HandState state, int seat); bool Handles(PlayerAction action); IPhase Apply(HandState state, PlayerAction action, TurnFlow flow); }`
- `interface IClaimRule { int Priority { get; } bool AllowsSeveral { get; } IEnumerable<PlayerAction> GetClaims(HandState state, int seat, ClaimOffer offer); bool Handles(PlayerAction action); IPhase Apply(HandState state, IReadOnlyList<PlayerAction> claims, ClaimOffer offer, TurnFlow flow); }`
- `interface IHandEndRule { IPhase AfterWin(HandState state, int lastSeat, TurnFlow flow); IPhase AfterExhaustion(HandState state); }`
- `sealed class TurnFlow` — `TurnFlow(IReadOnlyList<ITurnActionRule> turnRules, IReadOnlyList<IClaimRule> claimRules, IHandEndRule endRule, Predicate<TileKind> isBonus)`; `IPhase Draw(int seat, DrawSource source)`, `IPhase Decide(int seat)`, `IPhase OfferClaims(ClaimOffer offer, IPhase ifUnclaimed)`, `IPhase EndAfterWin(HandState state, int lastSeat)`

Rules: discarding is built into `TurnPhase`. A bonus draw is revealed and replaced from the back. An empty wall goes to `AfterExhaustion`. In `ClaimPhase`, seats with a claim may also pass; the lowest `Priority` number wins, and ties go to the next active seat in turn order unless `AllowsSeveral`. A claimed discard leaves the discarder's pile.

`ProbeRuleSet` (tests only) uses the American tile set, with nothing treated as bonus:
- 16-tile hands, then one phase in which every seat passes three tiles to the next seat at once
- Claims for groups of 3 to 5, with jokers standing in for missing tiles
- A seat wins when it has a five-tile group; play continues until two seats have won

`RandomPlayer.Play(HandEngine engine, IRandomSource random, Action afterEachAction = null)` submits random legal actions until the hand ends.

- [ ] **Step 1: Write failing tests**

```csharp
[Test] public void AllSeatsPassTilesAtTheSameTime()          // PendingSeats is 0,1,2,3; each hand still has 16 after
[Test] public void JokerCanCompleteAClaimedGroup()
[Test] public void PlayContinuesAfterFirstWin()              // winner inactive, others keep taking turns
[Test] public void FinishedSeatIsSkipped()
[Test] public void HigherPriorityClaimBeatsEarlierSeat()
[Test] public void EmptyWallEndsHandAsDraw()
[Test] public void RandomProbeGamesFinishWithEveryTile()     // seeds 1 to 200; 152 distinct tiles after every action
```

- [ ] **Step 2: Run the harness.** Expected: compile errors.
- [ ] **Step 3: Implement.** If the probe needs a change inside `HandEngine`, fix the engine's assumption instead of special-casing the probe.
- [ ] **Step 4: Run the harness.** Expected: all pass.
- [ ] **Step 5: Commit** `Add turn flow and probe rule set`
- [ ] **Step 6: User checkpoint.** Ask the user to run the EditMode tests in Unity. Commit the new `.meta` files.

### Task 5: Hong Kong hand evaluator

**Files:** Create `Rules/IHandEvaluator.cs`, `Rules/HandReading.cs`, `Rules/HandForm.cs`, `Rules/HongKong/HongKongHandEvaluator.cs`, `HongKongHandEvaluatorTests.cs`

**Interfaces — Consumes:** `TileKind`, `Meld`. **Produces:**
- `enum HandForm { Standard, SevenPairs, ThirteenOrphans }`
- `readonly struct ReadingSet` in `HandReading.cs` — `MeldType Type`, `TileKind Kind`, `int Size`, `bool IsExposed`
- `sealed class HandReading` — `HandForm Form`, `IReadOnlyList<ReadingSet> Sets`, `TileKind? Pair`, `IReadOnlyList<TileKind> Kinds` (every tile in the hand)
- `interface IHandEvaluator { IReadOnlyList<HandReading> GetReadings(IReadOnlyList<TileKind> concealed, IReadOnlyList<Meld> melds); }`
- `HongKongHandEvaluator(bool allowSevenPairs)`

- [ ] **Step 1: Write failing tests.** `Count(string concealed, string melds = "", bool sevenPairs = false)` returns the number of readings.

```csharp
[TestCase("123d 456b 789c 234d 55b", "", 1)]
[TestCase("55b", "123d 456b 789c 234d", 1)]
[TestCase("55b", "1111d 456b 789c 234d", 1)]
[TestCase("111222333d 456b 99c", "", 2)]
[TestCase("19d 19b 19c ESWN RGP E", "", 1)]
[TestCase("123d 456b 789c 234d 5b 6b", "", 0)]
[TestCase("891d 456b 789c 234d 55b", "", 0)]
[TestCase("ESW 456b 789c 234d 55b", "", 0)]
[TestCase("1133557799d 22b 44c", "", 0)]
public void CountsReadings(string concealed, string melds, int expected) => Assert.AreEqual(expected, Count(concealed, melds));

[Test] public void SevenPairsWorkWhenAllowed() => Assert.AreEqual(1, Count("1133557799d 22b 44c", sevenPairs: true));
[Test] public void FourOfAKindIsNotTwoPairs() => Assert.AreEqual(0, Count("11113355779d 9d 22b", sevenPairs: true));
```

- [ ] **Step 2: Run the harness.** Expected: compile errors.
- [ ] **Step 3: Implement.** Try each kind with two or more tiles as the pair. Then take the lowest remaining kind and branch on a triplet or a sequence starting there. Total sets, including melds, must be four.
- [ ] **Step 4: Run the harness.** Expected: all pass.
- [ ] **Step 5: Commit** `Add Hong Kong hand evaluator`

### Task 6: Hong Kong patterns and scoring

**Files:** Create `HongKongPatterns.cs`, `HongKongScorer.cs`, `HongKongWinContext.cs`, `HongKongScorerTests.cs`

**Interfaces — Consumes:** Task 5, `ScoreResult`. **Produces:**
- `sealed class HongKongWinContext` — constructor with named optional arguments for `SeatWind`, `RoundWind`, `WinningKind`, `IReadOnlyList<TileKind> Bonus`, `BonusTilesInPlay`, `IsSelfDraw`, `IsLastTile`, `IsRobbingKong`, `KongStreak`, `IsHeavenly`, `IsEarthly`
- `static class HongKongPatterns` — a public const id per pattern below, and `IReadOnlyList<string> AllIds`
- `sealed class HongKongScorer` — `HongKongScorer(int limitFaan)`, `ScoreResult Score(IReadOnlyList<HandReading> readings, HongKongWinContext context)`; returns null when there are no readings

| Id (prefix `hk.`) | Faan | Includes |
|---|---|---|
| `all-sequences`, `concealed-hand`, `self-draw`, `seat-wind`, `round-wind`, `dragon-set` (each), `no-bonus`, `own-flower`, `own-season`, `last-tile`, `robbing-kong`, `kong-replacement` | 1 | |
| `all-flowers` | 2 | `own-flower` |
| `all-seasons` | 2 | `own-season` |
| `all-triplets` | 3 | |
| `mixed-one-suit` | 3 | |
| `mixed-terminals` | 4 | `all-triplets` |
| `seven-pairs` | 4 | `concealed-hand` |
| `small-dragons` | 5 | `dragon-set` |
| `small-winds` | 6 | `seat-wind`, `round-wind` |
| `all-one-suit` | 7 | |
| `great-dragons` | 8 | `dragon-set` |
| `four-concealed-triplets` | 8 | `all-triplets`, `concealed-hand` |
| `double-kong-replacement` | 8 | `kong-replacement`, `self-draw` |
| `all-honors`, `all-terminals`, `nine-gates`, `great-winds`, `four-kongs`, `thirteen-orphans`, `heavenly-hand`, `earthly-hand` | Limit | Everything else |

Included patterns that also match go in `Skipped` with the id that includes them.

- [ ] **Step 1: Write failing tests.** `Faan(concealed, melds, ...)` uses these defaults: seat wind South, round wind East, won by discard, bonus tiles `3f` (someone else's flower, so no bonus faan), limit 10. `melds` are exposed.

```csharp
[TestCase("55b", "123d 456b 789c 234d", 1)]            // all sequences
[TestCase("123d 456b 789c 234d 55b", "", 2)]           // plus concealed
[TestCase("22b", "111d 333b 555c 777d", 3)]
[TestCase("22d", "123d 456d 789d NNN", 3)]
[TestCase("99c", "111d 999b 111c NNN", 4)]
[TestCase("PP", "RRR GGG 123d 456b", 5)]
[TestCase("33d", "123d 456d 789d 222d", 7)]
[TestCase("55b", "RRR GGG PPP 123d", 8)]
[TestCase("NN", "EEE SSS WWW 123d", 9)]                // small winds plus mixed one suit
[TestCase("22d", "EEE SSS WWW NNN", 10)]
[TestCase("PP", "EEE SSS RRR GGG", 10)]
[TestCase("11c", "111d 999d 111b 999b", 10)]
[TestCase("22b", "1111d 3333b 5555c 7777d", 10)]
[TestCase("1112345678999d 5d", "", 10)]
[TestCase("19d 19b 19c ESWN RGP E", "", 10)]
[TestCase("111222333d 456b 99c", "", 2)]               // sequences beat triplets
public void ScoresHand(string concealed, string melds, int expected) => Assert.AreEqual(expected, Faan(concealed, melds));
```

Named tests, all on `"55b"` with `"123d 456b 789c 234d"` (1 faan) unless stated:

| Test | Change | Faan |
|---|---|---|
| `NoBonusTilesScores` | no bonus tiles | 2 |
| `NoBonusIgnoredWhenBonusOff` | none, `BonusTilesInPlay` false | 1 |
| `OwnFlowerAndSeasonScore` | `2f 2s` | 3 |
| `AllFlowersReplaceOwnFlower` | `1234f` | 3 |
| `SelfDrawScores` | self-draw | 2 |
| `KongReplacementAddsToSelfDraw` | self-draw, streak 1 | 3 |
| `DoubleKongReplacesSelfDraw` | self-draw, streak 2 | 9 |
| `LastTileScores`, `RobbingKongScores` | each flag | 2 |
| `HeavenlyAndEarthlyScoreLimit` | each flag | 10 |
| `DoubleWindScoresTwice` | `"55d"`, `"EEE 123d 456b 789c"`, seat East | 2 |
| `SelfDrawnConcealedTriplets` | `"111d 333b 555c 777d 22b"`, self-draw | 9 |
| `ConcealedTripletsWonOnPair` | same hand, discard, winning `2b` | 8 |
| `TripletFinishedByDiscardIsNotConcealed` | same hand, discard, winning `7d` | 4 |
| `TotalIsCapped` | `"123456789d 345d 99d"`, self-draw, no bonus | 10, uncapped 11 |

Also `IncludedPatternsAreReported`: small dragons lists `hk.dragon-set` in `Skipped`, included in `hk.small-dragons`.

- [ ] **Step 2: Run the harness.** Expected: compile errors.
- [ ] **Step 3: Implement.** Hold patterns as a table of id, faan, predicate and included ids. Score every reading and keep the highest uncapped total. `mixed-one-suit` needs at least one honor; `mixed-terminals` needs both terminals and honors. Seven pairs can add the suit patterns.
- [ ] **Step 4: Run the harness.** Expected: all pass.
- [ ] **Step 5: Commit** `Add Hong Kong scoring`

### Task 7: Hong Kong options and payment

**Files:** Create `HongKongOptions.cs`, `HongKongPayment.cs`, `HongKongPaymentTests.cs`

**Interfaces — Produces:**
- `enum DiscardPayment { DiscarderPaysAll, SharedByAll }`, `enum MultipleWinners { AllPaid, NextInTurnOnly }`, each in its own file
- `sealed class HongKongOptions` — constructor with named optional arguments: `minimumFaan` 3, `limitFaan` 10, `useBonusTiles` true, `discardPayment` DiscarderPaysAll, `multipleWinners` AllPaid, `dealerStaysOnWin` true, `dealerStaysOnDraw` true, `rounds` 4, `allowSevenPairs` false, `pointsByFaan` 1, 2, 4, 8, 16, 24, 32, 48, 64, 96, 128
- `static class HongKongPayment` — `IReadOnlyList<int> Calculate(HongKongOptions options, int faan, int winner, int? discarder, int seatCount)`; one change per seat, summing to zero

- [ ] **Step 1: Write failing tests** (winner seat 0, discarder seat 1)

```csharp
[Test] public void DiscarderPaysAll() => CollectionAssert.AreEqual(new[] { 8, -8, 0, 0 }, Pay(3, 1));
[Test] public void SelfDrawIsPaidByEveryone() => CollectionAssert.AreEqual(new[] { 12, -4, -4, -4 }, Pay(3, null));
[Test] public void LimitHandPays128() => CollectionAssert.AreEqual(new[] { 128, -128, 0, 0 }, Pay(10, 1));
[Test] public void SharedPaymentSplitsTheRest() => CollectionAssert.AreEqual(new[] { 8, -4, -2, -2 }, PayShared(3, 1));
[Test] public void UnevenPaymentsRoundUp() => CollectionAssert.AreEqual(new[] { 3, -1, -1, -1 }, Pay(0, null));
[Test] public void MinimumAboveLimitIsRejected() =>
    Assert.Throws<ArgumentException>(() => new HongKongOptions(minimumFaan: 11));
[Test] public void LimitBeyondPointTableIsRejected() =>
    Assert.Throws<ArgumentException>(() => new HongKongOptions(limitFaan: 13));
```

- [ ] **Step 2: Run the harness.** Expected: compile errors.
- [ ] **Step 3: Implement.** Copy `pointsByFaan` so later edits to the caller's array have no effect.
- [ ] **Step 4: Run the harness.** Expected: all pass.
- [ ] **Step 5: Commit** `Add Hong Kong options and payment`

### Task 8: Hong Kong rule set

**Files:** Create the remaining `Rules/HongKong/` files except `HongKongMatchRule.cs`; `StackedWall.cs`, `HongKongHandTests.cs`

**Interfaces — Consumes:** Tasks 3 to 7. **Produces:**
- `static class HongKongRules` — `RuleSet Create(HongKongOptions options)`, `const string Id = "hong-kong"`
- `internal sealed class HongKongRuleState : IRuleState` — `int KongStreak`, `int DiscardCount`, `bool AnyMeldMade`
- Test helper `StackedWall.Create(string[] hands, string draws)` — a 144-tile wall that deals seats 0 to 3 those 13-tile hands (seat 0 is dealer), then gives `draws` from the front, then the other tiles

Rules:
- Seat wind is `(seat - dealer + 4) % 4 + 1`. Bonus tiles are replaced before the dealer's first draw.
- Claim priority: win 0, kong and pung 1, chow 2. Only the next seat may chow. Kong and pung need at least one tile left in the wall, as does chow.
- A win is offered only at or above the minimum faan. `NextInTurnOnly` sets `AllowsSeveral` to false.
- Kongs are declared only after drawing and only if a replacement exists. Adding to an exposed pung first offers the tile for a win; a concealed kong does not.
- Offer one action per distinct set of kinds, using the lowest tile ids. Offer every tile as a discard.
- `KongStreak` rises with each kong and resets on a discard. Heavenly: the dealer wins on the first draw with no kong. Earthly: a win on the dealer's first discard with no meld made.

- [ ] **Step 1: Write failing tests**

```csharp
[Test] public void BonusTilesAreReplacedBeforePlay()            // every hand has 13 non-bonus tiles
[Test] public void OnlyNextSeatMayChow()
[Test] public void PungBeatsChow()
[Test] public void WinBeatsPung()
[Test] public void HandBelowMinimumIsNotOfferedAWin()
[Test] public void OnlyQualifyingSeatIsOfferedAWin()            // both complete on one discard, one has 3 faan
[Test] public void BothWinnersArePaidOnOneDiscard()
[Test] public void OnlyNextWinnerIsPaidWhenConfigured()
[Test] public void ClaimedMeldMustBeFollowedByDiscard()         // legal actions are all DiscardAction
[Test] public void ConcealedKongDrawsFromBack()
[Test] public void AddedKongCanBeRobbed()                       // awarded includes hk.robbing-kong; kong player pays
[Test] public void UnrobbedKongDrawsReplacement()
[Test] public void KongIsNotOfferedOnEmptyWall()
[Test] public void BonusDrawOnEmptyWallIsADraw()
[Test] public void LastDiscardAllowsOnlyWinningClaims()
[Test] public void DealerWinningOnFirstDrawIsHeavenly()
[Test] public void WinOnDealersFirstDiscardIsEarthly()
```

- [ ] **Step 2: Run the harness.** Expected: compile errors.
- [ ] **Step 3: Implement.** `HongKongRules.Create` only assembles parts. Keep one shared method that builds a `HongKongWinContext` from `HandState` for both win rules.
- [ ] **Step 4: Run the harness.** Expected: all pass, including Task 4's probe tests.
- [ ] **Step 5: Commit** `Add Hong Kong rule set`

### Task 9: Match progression

**Files:** Create `Engine/Match.cs`, `Engine/MatchPosition.cs`, `Rules/IMatchRule.cs`, `HongKongMatchRule.cs`, `MatchTests.cs`; modify `RuleSet.cs` and `HongKongRules.cs`

**Interfaces — Consumes:** Task 8. **Produces:**
- `readonly struct MatchPosition` — `DealerSeat`, `RoundWind`, `DealersThisRound`
- `internal interface IMatchRule { MatchPosition First(int firstDealer); MatchPosition? Next(MatchPosition current, HandOutcome outcome); }`, exposed as internal `RuleSet.MatchRule`
- `sealed class Match` — `Match(RuleSet rules, ulong seed, int firstDealer = 0)`, `HandEngine StartNextHand()`, `IReadOnlyList<int> Scores`, `MatchPosition Position`, `bool IsFinished`. Scores start at zero and update when a hand ends.

- [ ] **Step 1: Write failing tests**

```csharp
[Test] public void DealerStaysAfterWinning()
[Test] public void DealerStaysAfterADraw()
[Test] public void DealerMovesWhenConfiguredNotToStay()
[Test] public void DealerMovesWhenAnotherSeatWins()
[Test] public void DealerStaysWhenSharingAWin()
[Test] public void RoundWindChangesAfterFourDealers()        // East to South
[Test] public void MatchEndsAfterConfiguredRounds()          // rounds 1 and 4
[Test] public void CannotStartHandWhileOneIsRunning()        // throws InvalidOperationException
[Test] public void CannotStartHandAfterMatchEnds()           // throws InvalidOperationException
[Test] public void SameSeedReplaysTheSameMatch()
```

Test the dealer and round rules directly on `HongKongMatchRule` with hand-made outcomes.

- [ ] **Step 2: Run the harness.** Expected: compile errors.
- [ ] **Step 3: Implement.** One `SeededRandom` runs through the whole match.
- [ ] **Step 4: Run the harness.** Expected: all pass.
- [ ] **Step 5: Commit** `Add match progression`

### Task 10: Whole-game checks and docs

**Files:** Create `HongKongSoakTests.cs`; modify `CLAUDE.md` and `README.md`

- [ ] **Step 1: Write the tests** with minimum faan 0, so random players do win. Use seeds 1 to 1000 for hands.

```csharp
[Test] public void TilesAreNeverLostOrDuplicated()           // 144 distinct ids in wall, hands, melds, bonus, discards after every action
[Test] public void PaymentsAlwaysSumToZero()
[Test] public void SomeRandomGamesAreWonAndSomeDrawn()       // guards against a soak that never reaches scoring
[Test] public void SeatsNeverReceiveHiddenTiles()            // no other seat's dealt or drawn tiles in events
[Test] public void SameSeedAndActionsGiveSameEvents()
[Test] public void RandomMatchFinishes()                     // rounds 1, seeds 1 to 20
```

- [ ] **Step 2: Run the harness.** Expected: all pass. A failure is a bug in an earlier task; fix it there with its own small test.
- [ ] **Step 3: Update the docs.** Add the model folders and the no-Hong-Kong-names-in-the-engine rule to `CLAUDE.md`. Add one line on rule sets to `README.md`.
- [ ] **Step 4: Commit** `Add whole-game checks`
- [ ] **Step 5: User checkpoint.** Ask the user to run all EditMode tests in Unity, then commit the `.meta` files.

## Not in this plan

AI players, hand analysis and advice; the `Mahjong.AI` assembly; the table, UI and content assets; rule-entry text; American rules. Each gets its own design.
