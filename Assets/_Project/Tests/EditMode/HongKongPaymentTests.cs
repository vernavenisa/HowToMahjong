using System;
using System.Collections.Generic;
using Mahjong.Model.HongKong;
using NUnit.Framework;

namespace Mahjong.Model.Tests
{
    public class HongKongPaymentTests
    {
        private const int SeatCount = 4;

        [Test]
        public void DiscarderPaysAll() => CollectionAssert.AreEqual(new[] { 8, -8, 0, 0 }, Pay(new HongKongOptions(), 3, 1));

        [Test]
        public void SelfDrawIsPaidByEveryone() => CollectionAssert.AreEqual(new[] { 12, -4, -4, -4 }, Pay(new HongKongOptions(), 3, null));

        [Test]
        public void LimitHandPays128() => CollectionAssert.AreEqual(new[] { 128, -128, 0, 0 }, Pay(new HongKongOptions(), 10, 1));

        [Test]
        public void SharedPaymentSplitsTheRest()
        {
            var options = new HongKongOptions(discardPayment: DiscardPayment.SharedByAll);

            CollectionAssert.AreEqual(new[] { 8, -4, -2, -2 }, Pay(options, 3, 1));
        }

        [Test]
        public void UnevenPaymentsRoundUp() => CollectionAssert.AreEqual(new[] { 3, -1, -1, -1 }, Pay(new HongKongOptions(), 0, null));

        [Test]
        public void MinimumAboveLimitIsRejected() => Assert.Throws<ArgumentException>(() => new HongKongOptions(minimumFaan: 11));

        [Test]
        public void NegativeMinimumIsRejected() => Assert.Throws<ArgumentException>(() => new HongKongOptions(minimumFaan: -1));

        [Test]
        public void LimitBeyondPointTableIsRejected() => Assert.Throws<ArgumentException>(() => new HongKongOptions(limitFaan: 13));

        [Test]
        public void MatchWithoutRoundsIsRejected() => Assert.Throws<ArgumentException>(() => new HongKongOptions(rounds: 0));

        [Test]
        public void ChangingTheCallersPointsHasNoEffect()
        {
            var points = new[] { 1, 2, 3 };
            var options = new HongKongOptions(minimumFaan: 0, limitFaan: 2, pointsByFaan: points);
            points[2] = 100;

            CollectionAssert.AreEqual(new[] { 3, -3, 0, 0 }, Pay(options, 2, 1));
        }

        private static IReadOnlyList<int> Pay(HongKongOptions options, int faan, int? discarder) =>
            HongKongPayment.Calculate(options, faan, 0, new[] { 0 }, discarder, SeatCount);
    }
}
