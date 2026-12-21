using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace Mahjong.View.Tests
{
    public class TableLayoutTests
    {
        private const int Places = 4;
        private const int MostDiscards = 30;
        private const int Pung = 3;
        private const int MostUsualBonus = 4;
        private const float Touching = 0.001f;

        private static readonly TableMeasurements Measurements = new TableMeasurements();
        private static readonly TableLayout Layout = new TableLayout(Measurements);

        [Test, Sequential]
        public void NothingOverlaps(
            [Values("", "3", "4", "33", "43", "44", "333", "433", "443", "444", "3333", "4333", "4433", "4443", "4444")] string melds)
        {
            var meldSizes = melds.Select(size => size - '0').ToArray();
            var slots = new List<TileSlot>();
            for (var place = 0; place < Places; place++)
            {
                var tiles = new PlayerTiles(HandSize(meldSizes) + 1, true, meldSizes, MostUsualBonus);
                slots.AddRange(Layout.Hand(place, tiles));
                for (var meld = 0; meld < meldSizes.Length; meld++) slots.AddRange(Layout.Meld(place, tiles, meld));
                slots.AddRange(Layout.Discards(place, MostDiscards));
                slots.AddRange(Layout.Bonus(place, tiles));
            }

            for (var first = 0; first < slots.Count; first++)
            {
                for (var second = first + 1; second < slots.Count; second++)
                {
                    Assert.IsFalse(Overlap(slots[first], slots[second]), $"{slots[first]} overlaps {slots[second]}");
                }
            }
        }

        [Test]
        public void DrawnTileIsSetApart()
        {
            var slots = Layout.Hand(0, NewHand(14, true));
            var normalGap = slots[1].Position.x - slots[0].Position.x;

            Assert.Greater(slots[13].Position.x - slots[12].Position.x, normalGap * 1.1f);
        }

        [Test]
        public void FirstDiscardRowIsNearestTheCenter([Values(0, 1, 2, 3)] int place)
        {
            var slots = Layout.Discards(place, MostDiscards);

            Assert.Less(DistanceFromCenter(slots[0], place), DistanceFromCenter(slots[MostDiscards - 1], place));
        }

        [Test]
        public void EachPlayerReadsTheirDiscardsLeftToRight([Values(0, 1, 2, 3)] int place)
        {
            var slots = Layout.Discards(place, 2);
            var expected = new[] { Vector3.right, Vector3.forward, Vector3.left, Vector3.back }[place];
            var step = slots[1].Position - slots[0].Position;

            Assert.Greater(Vector3.Dot(step, expected), 0);
            Assert.AreEqual(new[] { 0f, 270f, 180f, 90f }[place], slots[0].Yaw);
        }

        [Test]
        public void OwnSetsLieInFrontOfTheHand()
        {
            var tiles = new PlayerTiles(8, true, new[] { Pung, Pung }, 2);
            var hand = Layout.Hand(0, tiles);
            var sets = Layout.Meld(0, tiles, 0).Concat(Layout.Meld(0, tiles, 1)).ToArray();

            Assert.IsTrue(sets.All(slot => slot.Position.z > hand[0].Position.z));
            Assert.IsTrue(sets.All(slot => slot.Position.x > hand.First().Position.x && slot.Position.x < hand.Last().Position.x));
        }

        [Test]
        public void SetsDoNotPushTheHandAside() =>
            Assert.AreEqual(
                Layout.Hand(0, NewHand(8, false))[0].Position,
                Layout.Hand(0, new PlayerTiles(8, false, new[] { Pung }, 0))[0].Position);

        [Test]
        public void PlayersOwnHandIsLargerThanOpponents() =>
            Assert.Greater(Layout.Hand(0, NewHand(13, false))[0].Scale, Layout.Hand(1, NewHand(13, false))[0].Scale);

        private static PlayerTiles NewHand(int tiles, bool hasDrawn) => new PlayerTiles(tiles, hasDrawn, new int[0], 0);

        private static int HandSize(IReadOnlyCollection<int> melds) => 13 - melds.Count * Pung;

        private static float DistanceFromCenter(TileSlot slot, int place) =>
            Mathf.Abs(place % 2 == 0 ? slot.Position.z : slot.Position.x);

        internal static bool Overlap(TileSlot first, TileSlot second)
        {
            var firstSize = Footprint(first);
            var secondSize = Footprint(second);
            var gapX = Mathf.Abs(first.Position.x - second.Position.x) - (firstSize.x + secondSize.x) / 2;
            var gapZ = Mathf.Abs(first.Position.z - second.Position.z) - (firstSize.y + secondSize.y) / 2;
            return gapX < -Touching && gapZ < -Touching;
        }

        private static Vector2 Footprint(TileSlot slot)
        {
            var depth = slot.Pose == TilePose.Standing ? Measurements.TileSize.z : Measurements.TileSize.y;
            var size = new Vector2(Measurements.TileSize.x, depth) * slot.Scale;
            return slot.Yaw % 180 == 0 ? size : new Vector2(size.y, size.x);
        }
    }
}
