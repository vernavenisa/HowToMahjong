using System.Collections.Generic;
using System.Linq;
using Mahjong.AI.HongKong;
using Mahjong.Model.HongKong;
using NUnit.Framework;

namespace Mahjong.Model.Tests
{
    public class HandDistanceTests
    {
        private const int SetsPerHand = 4;
        private const int HandSize = 14;

        [TestCase("123d 456b 789c 234d 55b", 0)]
        [TestCase("123d 456b 789c 234d 5b", 1)]
        [TestCase("111222333d 45b 99c", 1)]
        [TestCase("1111d 456b 789c 234b", 2)]
        [TestCase("147d 258b 369c ESWN", 9)]
        [TestCase("EEE SSS WW RR 1d 5c 9b", 3)]
        public void CountsTilesAway(string hand, int expected) => Assert.AreEqual(expected, Distance(TileNotation.Kinds(hand)));

        [Test]
        public void SequencesOnlyIgnoresTriplets()
        {
            var hand = TileNotation.Kinds("111d 456b 789c 234d 5b");

            Assert.AreEqual(1, Distance(hand));
            Assert.AreEqual(2, Distance(hand, SetShape.Sequences));
        }

        [Test]
        public void GroupsOnlyIgnoresSequences() =>
            Assert.AreEqual(1, Distance(TileNotation.Kinds("111d 444b 777c 222d 5b"), SetShape.Groups));

        [Test]
        public void ExposedSetsReduceWhatIsNeeded() => Assert.AreEqual(1, Distance(TileNotation.Kinds("45b 99c"), sets: 1));

        [Test]
        public void ZeroMeansCompleteForRandomHands()
        {
            const int hands = 500;
            var tiles = TileSets.HongKong(false).CreateTiles();
            var random = new SeededRandom(1);
            for (var hand = 0; hand < hands; hand++)
            {
                var suit = tiles.Where(tile => tile.Kind.Category == TileCategory.Dots || tile.Kind.Category == TileCategory.Dragon).ToList();
                var kinds = Enumerable.Range(0, HandSize).Select(_ => TakeRandom(suit, random)).ToList();
                AssertMatchesEvaluator(kinds);
            }
        }

        [Test]
        public void ZeroMeansCompleteForMadeHands()
        {
            const int hands = 200;
            var random = new SeededRandom(2);
            for (var hand = 0; hand < hands; hand++)
            {
                var kinds = MadeHand(random);
                if (kinds.GroupBy(kind => kind).Any(group => group.Count() > 4)) continue;

                AssertMatchesEvaluator(kinds);
                Assert.AreEqual(0, Distance(kinds));
                Assert.AreEqual(1, Distance(kinds.Skip(1).ToList()));
            }
        }

        private static void AssertMatchesEvaluator(IReadOnlyList<TileKind> kinds)
        {
            var isComplete = new HongKongHandEvaluator(false).GetReadings(kinds, new Meld[0]).Any(reading => reading.Form == HandForm.Standard);
            Assert.AreEqual(isComplete, Distance(kinds) == 0, string.Join(", ", kinds));
        }

        private static List<TileKind> MadeHand(IRandomSource random)
        {
            var kinds = new List<TileKind>();
            for (var set = 0; set < SetsPerHand; set++)
            {
                var suit = (TileCategory)random.Next(3);
                var rank = random.Next(7) + 1;
                var step = random.Next(2);
                for (var index = 0; index < 3; index++) kinds.Add(new TileKind(suit, rank + index * step));
            }

            var pair = new TileKind(TileCategory.Wind, random.Next(4) + 1);
            kinds.Add(pair);
            kinds.Add(pair);
            return kinds;
        }

        private static TileKind TakeRandom(List<Tile> tiles, IRandomSource random)
        {
            var index = random.Next(tiles.Count);
            var kind = tiles[index].Kind;
            tiles.RemoveAt(index);
            return kind;
        }

        private static int Distance(IReadOnlyList<TileKind> kinds, SetShape shape = SetShape.Any, int sets = SetsPerHand) =>
            new HandDistance().TilesAway(
                TileCounts.From(kinds), Plenty(), sets, new HandPlan(HandPlan.AnyHand, HandForm.Standard, shape, TileCounts.AllSuits, true, 0, 0));

        private static TileCounts Plenty()
        {
            var counts = new TileCounts();
            for (var index = 0; index < TileCounts.KindCount; index++) counts.Add(index, TileCounts.CopiesPerKind);
            return counts;
        }
    }
}
