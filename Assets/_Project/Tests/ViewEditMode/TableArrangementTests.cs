using System;
using System.Collections.Generic;
using System.Linq;
using Mahjong.Model;
using Mahjong.Model.HongKong;
using NUnit.Framework;

namespace Mahjong.View.Tests
{
    public class TableArrangementTests
    {
        private const int Viewer = 1;
        private const int WallSize = 144;

        private static readonly TableArrangement Arrangement = new TableArrangement(new TableLayout(new TableMeasurements()));

        [Test]
        public void OwnHandIsSortedWithTheDrawnTileLast()
        {
            var checkedHands = 0;
            CheckEveryMoment(3, (state, placed) =>
            {
                if (state.Players[Viewer].Drawn == null) return;

                checkedHands++;
                var hand = placed.Where(tile => tile.Slot.Pose == TilePose.Leaning).Select(tile => tile.Tile.Value).ToArray();
                Assert.AreEqual(state.Players[Viewer].Drawn, hand.Last());
                var sorted = hand.Take(hand.Length - 1).ToArray();
                CollectionAssert.AreEqual(sorted.OrderBy(tile => tile.Kind.Category).ThenBy(tile => tile.Kind.Rank).ThenBy(tile => tile.Id), sorted);
            });

            Assert.Greater(checkedHands, 0);
        }

        [Test]
        public void OpponentsHandsHaveNoFacesUntilTheyWin() => CheckEveryMoment(10, (state, placed) =>
        {
            var hidden = placed.Where(tile => tile.Seat != Viewer && tile.Slot.Pose == TilePose.Standing).ToArray();
            Assert.IsTrue(hidden.All(tile => tile.Tile == null));
            Assert.IsTrue(hidden.All(tile => !state.Players[tile.Seat].IsRevealed));
        });

        [Test]
        public void EveryTileHasItsOwnKey() =>
            CheckEveryMoment(10, (_, placed) => CollectionAssert.AllItemsAreUnique(placed.Select(tile => tile.Key)));

        [Test]
        public void NothingOverlapsInRealHands() => CheckEveryMoment(15, (_, placed) =>
        {
            for (var first = 0; first < placed.Count; first++)
            {
                for (var second = first + 1; second < placed.Count; second++)
                {
                    if (TableLayoutTests.Overlap(placed[first].Slot, placed[second].Slot))
                    {
                        Assert.Fail($"{placed[first].Slot} overlaps {placed[second].Slot}");
                    }
                }
            }
        });

        [Test]
        public void NextPlayerInTurnSitsOnTheRight()
        {
            var state = new TableState(Viewer, HongKongRules.SeatCount, WallSize);
            var tile = new Tile(1, new TileKind(TileCategory.Dots, 1));
            state.Apply(new TilesDealtEvent(Viewer + 1, new[] { tile }));
            state.Apply(new TileDiscardedEvent(Viewer + 1, tile));

            Assert.Greater(Arrangement.For(state).Single().Slot.Position.x, 0);
        }

        [Test]
        public void ClaimedSetIsHighlightedUntilTheNextDiscard()
        {
            const int caller = Viewer + 1;
            var kind = new TileKind(TileCategory.Dots, 5);
            var tiles = Enumerable.Range(0, 4).Select(id => new Tile(id, kind)).ToArray();
            var state = new TableState(Viewer, HongKongRules.SeatCount, WallSize);
            state.Apply(new TilesDealtEvent(caller, new[] { tiles[1], tiles[2], tiles[3] }));
            state.Apply(new TilesDealtEvent(Viewer, new[] { tiles[0] }));

            state.Apply(new TileDiscardedEvent(Viewer, tiles[0]));
            CollectionAssert.AreEqual(new[] { tiles[0] }, Highlighted(state));

            state.Apply(new MeldMadeEvent(caller, new Meld(MeldType.Group, kind, tiles.Take(3).ToArray(), true, Viewer)));
            CollectionAssert.AreEquivalent(tiles.Take(3), Highlighted(state));

            state.Apply(new TileDiscardedEvent(caller, tiles[3]));
            CollectionAssert.AreEqual(new[] { tiles[3] }, Highlighted(state));
        }

        private static IEnumerable<Tile> Highlighted(TableState state) =>
            Arrangement.For(state).Where(tile => tile.IsHighlighted).Select(tile => tile.Tile.Value);

        [Test]
        public void OwnConcealedKongShowsItsMiddleTiles()
        {
            var state = new TableState(Viewer, HongKongRules.SeatCount, WallSize);
            var kind = new TileKind(TileCategory.Dots, 1);
            var tiles = Enumerable.Range(0, 4).Select(id => new Tile(id, kind)).ToArray();
            state.Apply(new TilesDealtEvent(Viewer, tiles));
            state.Apply(new MeldMadeEvent(Viewer, new Meld(MeldType.Group, kind, tiles, false, null, true)));

            var poses = Arrangement.For(state).Select(tile => tile.Slot.Pose);

            CollectionAssert.AreEqual(new[] { TilePose.FaceDown, TilePose.FaceUp, TilePose.FaceUp, TilePose.FaceDown }, poses);
        }

        private static void CheckEveryMoment(int hands, Action<TableState, IReadOnlyList<PlacedTile>> check)
        {
            TableState state = null;
            var played = TestHands.Play(
                hands,
                engine =>
                {
                    state = new TableState(Viewer, HongKongRules.SeatCount, WallSize);
                    engine.Subscribe(Viewer, state.Apply);
                },
                _ => check(state, Arrangement.For(state)));

            Assert.AreEqual(hands, played.Count());
        }
    }
}
