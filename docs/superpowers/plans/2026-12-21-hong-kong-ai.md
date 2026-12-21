# Hong Kong AI Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Computer opponents at three difficulties that play Hong Kong mahjong from their own seat's view and can explain each move.

**Architecture:** A new `Mahjong.AI` assembly analyses a hand against several plans, estimates each plan's chance and value, and ranks the legal actions. A profile of plain values turns that ranking into a Beginner, Casual or Experienced player.

**Tech Stack:** Unity 6000.3.28f1, C# 9, NUnit through Unity Test Framework 1.6.0.

**Spec:** `docs/superpowers/specs/2026-12-21-hong-kong-ai-design.md`

## Global Constraints

- `Mahjong.AI` references only `Mahjong.Model`, has no Unity references, and uses only the model's public API.
- C# 9 on .NET Standard 2.1: no records, no `init`. One public type per file. Minimal comments. Named constants for every weight.
- Hong Kong knowledge stays in `Scripts/AI/HongKong/`.
- Every difficulty takes an offered win. No difficulty breaks a finished set by mistake.
- Discards are described as safer, never safe.
- Work on `feature/hong-kong-ai`.

## Review Focus

1. A hand that is complete but below the minimum faan: a player who respects the minimum keeps improving it and does not stall.
2. A nearly empty wall: estimates stay finite and a legal action is still chosen.
3. Waiting on a tile whose four copies are all visible: Casual and Experienced treat it as impossible.
4. House rules changed (minimum 0, bonus tiles off, seven pairs on): the AI still plays legally and aims at workable plans.
5. The same `AiPlayer` used for several hands: nothing remembered from one hand affects the next.

## Running tests

As in the foundation plan: the harness for every task, Unity by the user at the end. Long simulations are marked `[Explicit]` so Unity's Run All stays quick; the harness runs them separately.

### Task 1: What a seat can see

**Files:** Modify `HandSetup`, `HandState`, `TurnFlow`, `ClaimPhase`, `PlayerView`, `SeatView`, `Match`, `WinJudge`, `HongKongSoakTests`

**Produces:** `HandSetup(int dealerSeat, Wind roundWind, IReadOnlyList<int> scores = null)`; `PlayerView.Score`, `PlayerView.SeatWind`; `SeatView.OfferedBy` (`int?`)

- [ ] Failing tests: `ViewShowsScoresAndSeatWinds`, `ViewShowsWhoOfferedTheTile`, `MatchCarriesScoresIntoTheNextHand`
- [ ] Implement, and use the shared seat wind in `WinJudge`
- [ ] Make the replay transcript spell out melds, scores and payments
- [ ] Run the harness; commit `Show scores and seat winds in seat views`

### Task 2: Distance to a complete hand

**Files:** Create `Mahjong.AI.asmdef`, `AI/AssemblyInfo.cs`, `AI/HongKong/TileCounts.cs`, `AI/HongKong/SuitCosts.cs`, `HandDistanceTests.cs`; modify the test asmdef

**Produces (internal):**
- `TileCounts` — 34 counts; `static int IndexOf(TileKind)`, `static TileKind KindAt(int)`, `Add`, `Remove`, `this[int]`, `Clone()`
- `SuitCosts.Get(counts, suit, shape)` — fewest missing tiles to form 0 to 4 sets with or without a pair in one suit, cached; `shape` is any, sequences only or groups only

The cost of a target is the number of its tiles not held. Work across ranks 1 to 9, tracking sequences still open from the previous two ranks, sets made and pair made. No target may need more than four of a kind.

- [ ] Failing tests: known distances for `123d 456b 789c 234d 5b` (1), `123d 456b 789c 234d 55b` (0), `147d 258b 369c ESWN` (at least 6), and a cross-check on 500 random 14-tile hands and 200 made ones that distance is 0 exactly when `HongKongHandEvaluator` finds a standard reading
- [ ] Implement; run the harness; commit `Add hand distance analysis`

### Task 3: Hand plans

**Files:** Create `HandPlan.cs`, `HongKongPlans.cs`, `HandAnalyzer.cs`, `PlanEstimate.cs`, `HandAnalyzerTests.cs`

**Produces:**
- `HandPlan` — `Id`, `Shape`, allowed suits, whether honors are allowed, dragon and wind sets it must include, `Faan`
- `HandAnalyzer(HongKongOptions options)` — `IReadOnlyList<PlanEstimate> Estimate(HandSituation situation)` for a hand waiting to draw
- `PlanEstimate` — `Plan`, `TilesAway`, `Faan`, `HelpfulTiles` (kind and copies left), `WinChance`

Plans combine a shape (any, sequences, triplets) with a suit rule (any, one suit plus honors, one suit) and value sets the player holds at least a pair of. Thirteen orphans and seven pairs are separate. Faan adds bonus tiles and a concealed hand. A plan one faan short is workable by self-draw only.

`WinChance` steps through the remaining turns. Each turn's chance of a useful tile comes from the copies left over the unseen tiles, with more looks once ready because any discard can win.

- [ ] Failing tests: helpful tiles and copies for a two-sided wait; a tile with no copies left is not helpful; a chow hand without enough faan is not workable; a dot-heavy hand ranks mixed one suit first when the minimum is 3; exposed melds rule out plans they do not fit; win chance falls as the wall runs down and is 0 on an empty wall
- [ ] Implement; run the harness; commit `Add Hong Kong hand plans`

### Task 4: Judging actions

**Files:** Create `ScoredAction.cs`, `Reason.cs`, `ReasonIds.cs`, `IHandStrategy.cs`, `HandMemory.cs`, `AiProfile.cs`, `HongKong/HongKongStrategy.cs`, `HongKong/DangerEstimator.cs`, `HongKongStrategyTests.cs`

**Produces:**
- `IHandStrategy.Rank(SeatView view, IReadOnlyList<PlayerAction> legalActions, AiProfile profile, HandMemory memory) : IReadOnlyList<ScoredAction>`, best first
- `ScoredAction` — `Action`, `Score`, `Reasons`, `BreaksFinishedSet`
- `AiProfile` — the profile values listed in the spec

A discard is worth its best plan's win chance times points, less the expected cost of being won on. A claim is worth its best follow-up discard, scaled by eagerness, against passing. A kong is judged as the hand left waiting for its replacement.

- [ ] Failing tests: takes a win; discards a lone honor before breaking a run; avoids a dead wait only when counting tiles; claims a dragon pung; an eager player claims a pung that a careful player passes; ignores claims that leave no workable plan; prefers the safer of two equal discards against a one-suit threat; keeps its plan unless another is clearly better
- [ ] Implement; run the harness; commit `Add Hong Kong move judgement`

### Task 5: Players and profiles

**Files:** Create `IPlayerAgent.cs`, `AiPlayer.cs`, `AiProfiles.cs`, `HandRunner.cs`, `AiPlayerTests.cs`

**Produces:**
- `IPlayerAgent.Decide(SeatView view, IReadOnlyList<PlayerAction> legalActions) : PlayerAction`
- `AiPlayer(IHandStrategy strategy, AiProfile profile, IRandomSource random)`, with `Rank(...)` for advice
- `AiProfiles.Beginner`, `Casual`, `Experienced`
- `HandRunner.PlayToEnd(HandEngine engine, IReadOnlyList<IPlayerAgent> agents)`

A slip picks from the better half of the discards, within the profile's tolerance, and never one that breaks a finished set. Whether a beginner remembers the minimum is decided once per hand.

- [ ] Failing tests: same seed gives the same game; slips never break a finished set; a slip is never the lowest-ranked discard; a profile with no slips always plays the top action; memory resets on a new hand; 20 complete hands per difficulty without an illegal move; each Review Focus house rule plays legally
- [ ] Implement; run the harness; commit `Add AI players at three difficulties`

### Task 6: Strength

**Files:** Create `AiStrengthTests.cs`

- [ ] `[Explicit]` tests: 1,000 hands per difficulty; Experienced outscores Casual and Casual outscores Beginner with seats rotated; Beginner wins some hands among Casual players; average decision under 50 ms
- [ ] Run them, tune weights, record the measured win rates for the user
- [ ] Update `CLAUDE.md` layout; commit `Add AI strength checks`
