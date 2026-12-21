using System.Collections.Generic;
using System.Linq;
using Mahjong.Model;
using Mahjong.Model.HongKong;
using NUnit.Framework;

namespace Mahjong.View.Tests
{
    public class TableStateTests
    {
        private const int WallSize = 144;

        [Test]
        public void MatchesWhatThePlayerCanSee([Values(0, 1, 2, 3)] int viewer)
        {
            TableState state = null;
            var hands = TestHands.Play(
                25,
                engine =>
                {
                    state = new TableState(viewer, HongKongRules.SeatCount, WallSize);
                    var current = state;
                    engine.Subscribe(viewer, current.Apply);
                },
                engine =>
                {
                    if (!engine.IsFinished) AssertMatches(state, engine.GetView(viewer));
                });

            Assert.AreEqual(25, hands.Count());
        }

        [Test]
        public void WinnerTurnsOverTheirHand()
        {
            var states = new List<TableState>();
            var winners = 0;
            foreach (var engine in TestHands.Play(40, engine =>
            {
                var state = new TableState(0, HongKongRules.SeatCount, WallSize);
                states.Add(state);
                engine.Subscribe(0, state.Apply);
            }, _ => { }))
            {
                foreach (var winner in engine.Outcome.Winners)
                {
                    winners++;
                    var player = states.Last().Players[winner];
                    Assert.IsTrue(player.IsRevealed);
                    Assert.AreEqual(player.HandCount, player.KnownHand.Count);
                }
            }

            Assert.Greater(winners, 0);
        }

        [Test]
        public void ReplacedBonusTilesAreNotLeftAsDrawn()
        {
            var state = new TableState(1, 4, WallSize);
            var bonus = new Tile(1, new TileKind(TileCategory.Flower, 1));
            var replacement = new Tile(2, new TileKind(TileCategory.Dots, 1));
            state.Apply(new TilesDealtEvent(1, new[] { bonus }));
            state.Apply(new BonusRevealedEvent(1, bonus));
            state.Apply(new TileDrawnEvent(1, replacement, DrawSource.Back));
            state.Apply(new TileDrawnEvent(0, null, DrawSource.Front));

            Assert.IsNull(state.Players[1].Drawn);
        }

        private static void AssertMatches(TableState state, SeatView view)
        {
            Assert.AreEqual(view.WallRemaining, state.WallRemaining);
            CollectionAssert.AreEquivalent(view.Hand, state.Players[view.Seat].KnownHand);
            Assert.AreEqual(view.Drawn, state.Players[view.Seat].Drawn);
            for (var seat = 0; seat < view.Players.Count; seat++)
            {
                var expected = view.Players[seat];
                var actual = state.Players[seat];
                Assert.AreEqual(expected.ConcealedCount, actual.HandCount);
                CollectionAssert.AreEqual(expected.Discards, actual.Discards);
                CollectionAssert.AreEqual(expected.Bonus, actual.Bonus);
                CollectionAssert.AreEqual(expected.Melds.Select(Describe), actual.Melds.Select(Describe));
            }
        }

        private static string Describe(Meld meld) => $"{meld.Kind} {meld.Size} {meld.IsFaceDown} {string.Join(",", meld.Tiles)}";
    }
}
