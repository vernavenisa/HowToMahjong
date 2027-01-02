using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace Mahjong.View.Tests
{
    public class LessonTileRowTests
    {
        private const float Tolerance = 0.001f;
        private const float Width = 20;
        private const float LargestTile = 3.4f;
        private const float Depth = -5.3f;

        private static readonly TableMeasurements Measurements = new TableMeasurements();

        [TestCase(new[] { 1 })]
        [TestCase(new[] { 9 })]
        [TestCase(new[] { 4, 4 })]
        [TestCase(new[] { 1, 1, 1, 1, 1, 1, 1 })]
        public void RowsAreCenteredAndFit(int[] groups)
        {
            var slots = Row(groups);

            Assert.AreEqual(groups.Sum(), slots.Length);
            Assert.AreEqual(0, slots.First().Position.x + slots.Last().Position.x, Tolerance);
            Assert.LessOrEqual(slots.Last().Position.x - slots.First().Position.x + slots[0].Scale, Width + Tolerance);
            Assert.IsTrue(slots.All(slot => slot.Position.z == Depth && slot.Scale <= LargestTile));
            for (var index = 1; index < slots.Length; index++) Assert.Greater(slots[index].Position.x - slots[index - 1].Position.x, slots[index].Scale);
        }

        [Test]
        public void TilesRestOnTheTable()
        {
            var slot = Row(new[] { 3 })[0];
            var half = Measurements.TileSize * slot.Scale / 2;
            var lean = Measurements.LeaningAngle * Mathf.Deg2Rad;

            Assert.AreEqual(Mathf.Cos(lean) * half.y + Mathf.Sin(lean) * half.z, slot.Position.y, Tolerance);
        }

        [Test]
        public void AHiddenTileIsTheSameTileTurnedRound()
        {
            var shown = LessonTileRow.Place(new[] { 1 }, Measurements, Depth, Width, LargestTile, false).Single();
            var hidden = LessonTileRow.Place(new[] { 1 }, Measurements, Depth, Width, LargestTile, true).Single();

            Assert.AreEqual(shown.Position, hidden.Position);
            Assert.AreEqual(180, Mathf.Abs(shown.Pitch - hidden.Pitch), Tolerance);
            Assert.AreNotEqual(shown.Pose, hidden.Pose);
        }

        private static TileSlot[] Row(int[] groups) => LessonTileRow.Place(groups, Measurements, Depth, Width, LargestTile, false).ToArray();
    }
}
