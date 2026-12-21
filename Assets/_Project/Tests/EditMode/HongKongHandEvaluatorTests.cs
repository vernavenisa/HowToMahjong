using Mahjong.Model.HongKong;
using NUnit.Framework;

namespace Mahjong.Model.Tests
{
    public class HongKongHandEvaluatorTests
    {
        [TestCase("123d 456b 789c 234d 55b", "", 1)]
        [TestCase("55b", "123d 456b 789c 234d", 1)]
        [TestCase("55b", "1111d 456b 789c 234d", 1)]
        [TestCase("111222333d 456b 99c", "", 2)]
        [TestCase("19d 19b 19c ESWN RGP E", "", 1)]
        [TestCase("123d 456b 789c 234d 5b 6b", "", 0)]
        [TestCase("891d 456b 789c 234d 55b", "", 0)]
        [TestCase("ESW 456b 789c 234d 55b", "", 0)]
        [TestCase("1133557799d 22b 44c", "", 0)]
        [TestCase("123d 456b 789c 55b", "", 0)]
        public void CountsReadings(string concealed, string melds, int expected) =>
            Assert.AreEqual(expected, Count(concealed, melds));

        [Test]
        public void SevenPairsWorkWhenAllowed() => Assert.AreEqual(1, Count("1133557799d 22b 44c", sevenPairs: true));

        [Test]
        public void FourOfAKindIsNotTwoPairs() => Assert.AreEqual(0, Count("11113355779d 9d 22b", sevenPairs: true));

        [Test]
        public void ReadingSeparatesConcealedAndExposedSets()
        {
            var readings = new HongKongHandEvaluator(false).GetReadings(TileNotation.Kinds("111d 55b"), TestMelds.Exposed("456b 789c 234d"));

            Assert.AreEqual(1, readings.Count);
            Assert.AreEqual(TileNotation.Kind("5b"), readings[0].Pair);
            Assert.IsFalse(readings[0].Sets[3].IsExposed);
            Assert.IsTrue(readings[0].Sets[0].IsExposed);
            Assert.AreEqual(14, readings[0].Kinds.Count);
        }

        private static int Count(string concealed, string melds = "", bool sevenPairs = false) =>
            new HongKongHandEvaluator(sevenPairs).GetReadings(TileNotation.Kinds(concealed), TestMelds.Exposed(melds)).Count;
    }
}
