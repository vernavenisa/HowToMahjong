using System.Collections.Generic;
using System.Linq;
using Mahjong.AI;
using Mahjong.AI.HongKong;
using Mahjong.Model;
using Mahjong.Model.HongKong;
using NUnit.Framework;

namespace Mahjong.View.Tests
{
    public class TableArrangementTests
    {
        private const int Viewer = 1;

        private static readonly TableArrangement Arrangement = new TableArrangement(new TableLayout(new TableMeasurements()));

        [Test]
        public void OwnHandIsSortedWithTheDrawnTileLast()
        {
            var view = PlayUntil(state => state.PendingSeats.Contains(Viewer) && state.GetView(Viewer).Drawn.HasValue).GetView(Viewer);
            var hand = Arrangement.For(view).Where(tile => tile.Slot.Pose == TilePose.Leaning).Select(tile => tile.Tile.Value).ToArray();

            Assert.AreEqual(view.Drawn, hand.Last());
            var sorted = hand.Take(hand.Length - 1).ToArray();
            CollectionAssert.AreEqual(sorted.OrderBy(tile => tile.Kind.Category).ThenBy(tile => tile.Kind.Rank).ThenBy(tile => tile.Id), sorted);
        }

        [Test]
        public void OpponentsStandingTilesHaveNoFace()
        {
            foreach (var engine in PlayedHands())
            {
                var standing = Arrangement.For(engine.GetView(Viewer)).Where(tile => tile.Slot.Pose == TilePose.Standing).ToArray();
                Assert.IsNotEmpty(standing);
                Assert.IsTrue(standing.All(tile => tile.Tile == null));
            }
        }

        [Test]
        public void EveryVisibleTileIsPlacedOnce()
        {
            foreach (var engine in PlayedHands())
            {
                var view = engine.GetView(Viewer);
                var expected = view.Hand
                    .Concat(view.Players.SelectMany(player => player.Melds.SelectMany(meld => meld.Tiles).Concat(player.Bonus).Concat(player.Discards)))
                    .Select(tile => tile.Id);

                CollectionAssert.AreEquivalent(expected, Arrangement.For(view).Where(tile => tile.Tile.HasValue).Select(tile => tile.Tile.Value.Id));
            }
        }

        [Test]
        public void RealHandsNeverOverlap()
        {
            foreach (var engine in PlayedHands(100))
            {
                var slots = Arrangement.For(engine.GetView(Viewer)).Select(tile => tile.Slot).ToArray();
                for (var first = 0; first < slots.Length; first++)
                {
                    for (var second = first + 1; second < slots.Length; second++)
                    {
                        Assert.IsFalse(TableLayoutTests.Overlap(slots[first], slots[second]), $"{slots[first]} overlaps {slots[second]}");
                    }
                }
            }
        }

        [Test]
        public void NextPlayerInTurnSitsOnTheRight()
        {
            var engine = PlayUntil(state => state.GetView(Viewer).Players[Viewer + 1].Discards.Count > 0);
            var discard = engine.GetView(Viewer).Players[Viewer + 1].Discards[0];

            Assert.Greater(Arrangement.For(engine.GetView(Viewer)).Single(tile => tile.Tile == discard).Slot.Position.x, 0);
        }

        [Test]
        public void ConcealedKongIsFaceDownForOthers()
        {
            var hidden = PlayedHands(300)
                .SelectMany(engine => Arrangement.For(engine.GetView(Viewer)))
                .Where(tile => tile.Slot.Pose == TilePose.FaceDown)
                .ToArray();

            Assert.IsNotEmpty(hidden);
            Assert.IsTrue(hidden.All(tile => tile.Tile == null || PlayedKongIsOwn(tile)));
        }

        private static bool PlayedKongIsOwn(PlacedTile tile) => tile.Slot.Yaw == 0;

        private static IEnumerable<HandEngine> PlayedHands(int count = 10)
        {
            for (var seed = 1; seed <= count; seed++)
            {
                var decisions = 0;
                yield return PlayUntil(_ => ++decisions > 120, (ulong)seed);
            }
        }

        private static HandEngine PlayUntil(System.Predicate<HandEngine> isDone, ulong seed = 1)
        {
            var options = new HongKongOptions();
            var engine = new HandEngine(HongKongRules.Create(options), new HandSetup(0, Wind.East), new SeededRandom(seed));
            var players = Enumerable.Range(0, HongKongRules.SeatCount)
                .Select(seat => new AiPlayer(new HongKongStrategy(options), AiProfiles.Beginner, new SeededRandom((ulong)seat)))
                .ToArray();
            engine.Start();
            while (!engine.IsFinished && !isDone(engine))
            {
                var seat = engine.PendingSeats[0];
                engine.Submit(players[seat].Decide(engine.GetView(seat), engine.LegalActions(seat)));
            }

            return engine;
        }
    }
}
