using System.Collections.Generic;
using System.Linq;
using Mahjong.Model;
using Mahjong.Model.HongKong;
using NUnit.Framework;

namespace Mahjong.View.Tests
{
    public class WinningHandTests
    {
        [Test]
        public void LabelsEachSetAndThePair()
        {
            var sets = new[]
            {
                new ReadingSet(MeldType.Group, Dots(5), 4, true), new ReadingSet(MeldType.Group, Dots(2), 3, true),
                new ReadingSet(MeldType.Sequence, Dots(5), 3, false), new ReadingSet(MeldType.Sequence, Dots(7), 3, false)
            };
            var melds = new[] { Pung(100, 5, 4), Pung(110, 2, 3) };
            var flower = new Tile(90, new TileKind(TileCategory.Flower, 1));

            var hand = WinningHand.From(Win(Dots(6), melds, new HandReading(HandForm.Standard, sets, Dots(9), new TileKind[0])), new[] { flower });

            CollectionAssert.AreEqual(new[] { "Kong", "Pung", "Chow", "Chow", "Pair", "Flowers" }, hand.Groups.Select(group => group.Label));
            CollectionAssert.AreEqual(new[] { 4, 3, 3, 3, 2, 1 }, hand.Groups.Select(group => group.Tiles.Count));
            CollectionAssert.AreEqual(new[] { 5, 6, 7 }, hand.Groups[2].Tiles.Select(kind => kind.Rank));
            Assert.AreEqual(2, hand.WinningGroup);
            Assert.AreEqual(1, hand.WinningTile);
        }

        [Test]
        public void NeverMarksASetThatWasAlreadyOnTheTable()
        {
            var sets = new[] { new ReadingSet(MeldType.Group, Dots(5), 3, true), new ReadingSet(MeldType.Sequence, Dots(4), 3, false) };

            var hand = WinningHand.From(
                Win(Dots(5), new[] { Pung(100, 5, 3) }, new HandReading(HandForm.Standard, sets, Dots(9), new TileKind[0])), new Tile[0]);

            Assert.AreEqual(1, hand.WinningGroup);
            Assert.AreEqual(1, hand.WinningTile);
        }

        [Test]
        public void SevenPairsAreShownAsPairs()
        {
            var kinds = Enumerable.Range(1, 7).SelectMany(rank => new[] { Dots(rank), Dots(rank) }).Reverse().ToArray();

            var hand = WinningHand.From(Win(Dots(3), new Meld[0], new HandReading(HandForm.SevenPairs, new ReadingSet[0], null, kinds)), new Tile[0]);

            Assert.AreEqual(7, hand.Groups.Count);
            Assert.IsTrue(hand.Groups.All(group => group.Label == "Pair" && group.Tiles.Count == 2));
            Assert.AreEqual(2, hand.WinningGroup);
        }

        [Test]
        public void ThirteenOrphansStayTogether()
        {
            var kinds = Enumerable.Range(1, 9).Select(Dots).ToArray();

            var hand = WinningHand.From(Win(Dots(9), new Meld[0], new HandReading(HandForm.ThirteenOrphans, new ReadingSet[0], null, kinds)), new Tile[0]);

            Assert.AreEqual(1, hand.Groups.Count);
            Assert.AreEqual(8, hand.WinningTile);
        }

        [Test]
        public void RealWinsShowExactlyTheTilesTheWinnerHeld()
        {
            var wins = new List<HandWonEvent>();
            var hands = TestHands.Play(
                60,
                engine => engine.Subscribe(0, gameEvent => { if (gameEvent is HandWonEvent won) wins.Add(won); }),
                _ => { }).Count();

            Assert.AreEqual(60, hands);
            Assert.Greater(wins.Count, 0);
            foreach (var win in wins)
            {
                var held = win.Hand.Concat(win.Melds.SelectMany(meld => meld.Tiles)).Where(tile => tile != win.WinningTile).Append(win.WinningTile);
                var hand = WinningHand.From(win, new Tile[0]);

                CollectionAssert.AreEquivalent(held.Select(tile => tile.Kind), hand.Groups.SelectMany(group => group.Tiles));
                Assert.AreEqual(win.WinningTile.Kind, hand.Groups[hand.WinningGroup].Tiles[hand.WinningTile]);
            }
        }

        private static TileKind Dots(int rank) => new TileKind(TileCategory.Dots, rank);

        private static Meld Pung(int firstId, int rank, int size) =>
            new Meld(MeldType.Group, Dots(rank), Enumerable.Range(firstId, size).Select(id => new Tile(id, Dots(rank))).ToArray(), true, 2);

        private static HandWonEvent Win(TileKind winning, Meld[] melds, HandReading reading) =>
            new HandWonEvent(1, new Tile(1, winning), new Tile[0], melds, new ScoreResult(3, 3, new ScoredPattern[0], new SkippedPattern[0], reading), new int[4]);
    }
}
