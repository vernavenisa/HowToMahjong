using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace Mahjong.View.Tests
{
    public class TableLayoutTests
    {
        private const int Places = 4;
        private const int MostDiscards = 24;
        private const int Kong = 4;
        private const int Pung = 3;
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
                slots.AddRange(Layout.Hand(place, HandSize(meldSizes) + 1, true, meldSizes));
                for (var meld = 0; meld < meldSizes.Length; meld++) slots.AddRange(Layout.Meld(place, HandSize(meldSizes) + 1, true, meldSizes, meld));
                slots.AddRange(Layout.Discards(place, MostDiscards));
                slots.AddRange(Layout.Bonus(place, place == 0 ? 8 : 4));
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
            var slots = Layout.Hand(0, 14, true, new int[0]);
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
        public void PlayersOwnHandIsLargerThanOpponents() =>
            Assert.Greater(Layout.Hand(0, 13, false, new int[0])[0].Scale, Layout.Hand(1, 13, false, new int[0])[0].Scale);

        private static int HandSize(IReadOnlyCollection<int> melds) => 13 - melds.Count * Pung;

        private static float DistanceFromCenter(TileSlot slot, int place) =>
            Mathf.Abs(place % 2 == 0 ? slot.Position.z : slot.Position.x);

        private static bool Overlap(TileSlot first, TileSlot second)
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
