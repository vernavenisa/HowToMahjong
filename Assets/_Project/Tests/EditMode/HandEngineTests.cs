using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

namespace Mahjong.Model.Tests
{
    public class HandEngineTests
    {
        private const int SeatCount = 4;

        private static readonly TileSetDefinition TileSet = TileSets.HongKong(true);

        [Test]
        public void WaitsForEveryPendingSeatBeforeResolving()
        {
            var resolved = 0;
            var engine = Start(ScriptedPhase.PassFor(new[] { 1, 3 }, _ =>
            {
                resolved++;
                return null;
            }));

            CollectionAssert.AreEqual(new[] { 1, 3 }, engine.PendingSeats);
            engine.Submit(new PassAction(3));
            Assert.AreEqual(0, resolved);
            CollectionAssert.AreEqual(new[] { 1 }, engine.PendingSeats);

            engine.Submit(new PassAction(1));
            Assert.AreEqual(1, resolved);
            Assert.IsTrue(engine.IsFinished);
        }

        [Test]
        public void PhaseWithNoActionsResolvesImmediately()
        {
            var engine = Start(ScriptedPhase.Automatic(_ => { }, ScriptedPhase.PassFor(new[] { 2 })));

            CollectionAssert.AreEqual(new[] { 2 }, engine.PendingSeats);
        }

        [Test]
        public void RejectsActionFromSeatThatIsNotPending()
        {
            var engine = Start(ScriptedPhase.PassFor(new[] { 0 }));

            Assert.Throws<InvalidOperationException>(() => engine.Submit(new PassAction(1)));
            CollectionAssert.AreEqual(new[] { 0 }, engine.PendingSeats);
        }

        [Test]
        public void RejectsActionNotInLegalList()
        {
            var engine = Start(ScriptedPhase.PassFor(new[] { 0 }));

            Assert.Throws<InvalidOperationException>(() => engine.Submit(new DeclareWinAction(0)));
            CollectionAssert.AreEqual(new[] { 0 }, engine.PendingSeats);
        }

        [Test]
        public void RejectsSecondActionFromSameSeat()
        {
            var engine = Start(ScriptedPhase.PassFor(new[] { 0, 1 }));
            engine.Submit(new PassAction(0));

            Assert.Throws<InvalidOperationException>(() => engine.Submit(new PassAction(0)));
            CollectionAssert.AreEqual(new[] { 1 }, engine.PendingSeats);
        }

        [Test]
        public void PlaysTheEnginesOwnTileWhenTheCallersCopyDiffers()
        {
            var real = TileSet.CreateTiles()[0];
            var fake = new Tile(real.Id, new TileKind(TileCategory.Dragon, 1));
            PlayerAction resolved = null;
            var engine = Start(new ScriptedPhase(
                seat => seat == 0 ? new PlayerAction[] { new DiscardAction(0, real) } : new PlayerAction[0],
                (_, actions) =>
                {
                    resolved = actions[0];
                    return null;
                }));

            engine.Submit(new DiscardAction(0, fake));

            Assert.AreEqual(real.Kind, ((DiscardAction)resolved).Tile.Kind);
        }

        [Test]
        public void FailingListenerDoesNotBlockOtherEvents()
        {
            var engine = Create(ScriptedPhase.PassFor(new[] { 0 }));
            var ended = false;
            engine.Subscribe(0, _ => throw new InvalidOperationException("broken listener"));
            engine.Subscribe(1, gameEvent => ended |= gameEvent is HandEndedEvent);

            Assert.Throws<AggregateException>(engine.Start);
            Assert.Throws<AggregateException>(() => engine.Submit(new PassAction(0)));

            Assert.IsTrue(ended);
        }

        [Test]
        public void RejectsActionAfterHandEnds()
        {
            var engine = Start(ScriptedPhase.PassFor(new[] { 0 }));
            engine.Submit(new PassAction(0));

            Assert.IsTrue(engine.IsFinished);
            Assert.IsTrue(engine.Outcome.IsDraw);
            Assert.Throws<InvalidOperationException>(() => engine.Submit(new PassAction(0)));
        }

        [Test]
        public void OutcomeAddsUpPaymentsFromEveryWin()
        {
            var score = new ScoreResult(1, 1, new ScoredPattern[0], new SkippedPattern[0]);
            var tile = TileSet.CreateTiles()[0];
            var engine = Start(ScriptedPhase.Automatic(state =>
            {
                state.RecordWin(0, tile, score, new[] { 8, -8, 0, 0 });
                state.RecordWin(2, tile, score, new[] { 0, -4, 4, 0 });
            }, null));

            CollectionAssert.AreEqual(new[] { 0, 2 }, engine.Outcome.Winners);
            CollectionAssert.AreEqual(new[] { 8, -12, 4, 0 }, engine.Outcome.Payments);
            Assert.IsFalse(engine.Outcome.IsDraw);
        }

        [Test]
        public void OtherSeatsDoNotSeeDrawnTile()
        {
            var tile = TileSet.CreateTiles()[0];
            var phase = ScriptedPhase.Automatic(state => state.Raise(new TileDrawnEvent(0, tile, DrawSource.Front)), null);

            Assert.AreEqual(tile, EventsSeenBy(0, phase).OfType<TileDrawnEvent>().Single().Tile);
            Assert.IsNull(EventsSeenBy(1, phase).OfType<TileDrawnEvent>().Single().Tile);
        }

        [Test]
        public void OtherSeatsDoNotSeeDealtTiles()
        {
            var hand = TileSet.CreateTiles().Take(13).ToArray();
            var phase = ScriptedPhase.Automatic(state => state.Raise(new TilesDealtEvent(0, hand)), null);

            CollectionAssert.AreEqual(hand, EventsSeenBy(0, phase).OfType<TilesDealtEvent>().Single().Tiles);
            var hidden = EventsSeenBy(1, phase).OfType<TilesDealtEvent>().Single();
            Assert.AreEqual(13, hidden.Count);
            Assert.IsEmpty(hidden.Tiles);
        }

        [Test]
        public void ViewShowsOwnHandAndOnlyCountsForOthers()
        {
            var tiles = TileSet.CreateTiles();
            var engine = Start(ScriptedPhase.Automatic(state =>
            {
                state.Seats[0].Concealed.Add(tiles[0]);
                state.Seats[1].Concealed.AddRange(tiles.Skip(1).Take(2));
            }, ScriptedPhase.PassFor(new[] { 0 })));

            var view = engine.GetView(0);

            CollectionAssert.AreEqual(new[] { tiles[0] }, view.Hand);
            Assert.AreEqual(2, view.Players[1].ConcealedCount);
        }

        [Test]
        public void ViewIsUnchangedByLaterPlay()
        {
            var tiles = TileSet.CreateTiles();
            var engine = Start(ScriptedPhase.Automatic(state =>
            {
                state.Seats[0].Concealed.Add(tiles[0]);
                state.Seats[0].Discards.Add(tiles[1]);
            }, ScriptedPhase.PassFor(new[] { 0 }, state =>
            {
                state.Seats[0].Concealed.Clear();
                state.Seats[0].Discards.Clear();
                return null;
            })));

            var view = engine.GetView(0);
            engine.Submit(new PassAction(0));

            Assert.AreEqual(1, view.Hand.Count);
            Assert.AreEqual(1, view.Players[0].Discards.Count);
        }

        [Test]
        public void RuleStateIsSharedThroughItsPublicView()
        {
            var engine = Start(ScriptedPhase.Automatic(
                state => state.RuleState<SecretState>().Secrets[2] = 7,
                ScriptedPhase.PassFor(new[] { 0 })));

            Assert.AreEqual(7, engine.GetView(2).RuleView<SecretView>().Own);
            Assert.AreEqual(0, engine.GetView(1).RuleView<SecretView>().Own);
        }

        [Test]
        public void SubmittingFromListenerKeepsEventOrder()
        {
            var tiles = TileSet.CreateTiles();
            var first = ScriptedPhase.Automatic(state =>
            {
                state.Raise(new TileDiscardedEvent(0, tiles[1]));
                state.Raise(new TileDiscardedEvent(0, tiles[2]));
            }, ScriptedPhase.PassFor(new[] { 0 }, state =>
            {
                state.Raise(new TileDiscardedEvent(0, tiles[3]));
                return null;
            }));

            var engine = Create(first);
            var seen = new List<int>();
            var submitted = false;
            engine.Subscribe(0, _ =>
            {
                if (submitted || engine.PendingSeats.Count == 0) return;
                submitted = true;
                engine.Submit(new PassAction(0));
            });
            engine.Subscribe(1, gameEvent =>
            {
                if (gameEvent is TileDiscardedEvent discard) seen.Add(discard.Tile.Id);
            });
            engine.Start();

            CollectionAssert.AreEqual(new[] { 1, 2, 3 }, seen);
        }

        [Test]
        public void CannotStartTwice()
        {
            var engine = Start(ScriptedPhase.PassFor(new[] { 0 }));

            Assert.Throws<InvalidOperationException>(engine.Start);
        }

        private static HandEngine Create(IPhase firstPhase) =>
            new HandEngine(new RuleSet("test", SeatCount, TileSet, () => firstPhase), new HandSetup(0, Wind.East), new SeededRandom(1));

        private static HandEngine Start(IPhase firstPhase)
        {
            var engine = Create(firstPhase);
            engine.Start();
            return engine;
        }

        private static List<GameEvent> EventsSeenBy(int seat, IPhase phase)
        {
            var events = new List<GameEvent>();
            var engine = Create(phase);
            engine.Subscribe(seat, events.Add);
            engine.Start();
            return events;
        }

        private sealed class SecretState : IRuleState
        {
            public readonly int[] Secrets = new int[SeatCount];

            public object ViewFor(int seat) => new SecretView(Secrets[seat]);
        }

        private sealed class SecretView
        {
            public int Own { get; }

            public SecretView(int own)
            {
                Own = own;
            }
        }
    }
}
