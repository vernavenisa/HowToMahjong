using System.Collections.Generic;
using UnityEngine;

namespace Mahjong.View
{
    // Places lesson tiles in a centered row, leaning back on the table to face the player.
    public static class LessonTileRow
    {
        private const float HalfTurn = 180;
        private const float GroupGap = 0.4f;
        private const float Fill = 0.94f;

        public static IReadOnlyList<TileSlot> Place(
            IReadOnlyList<int> groupSizes, TableMeasurements measurements, float depth, float width, float largestTile, bool isHidden)
        {
            var strip = new TileStrip(groupSizes, width, largestTile, GroupGap);
            var scale = strip.TileWidth * Fill / measurements.TileSize.x;
            var lean = measurements.LeaningAngle * Mathf.Deg2Rad;
            var half = measurements.TileSize * scale / 2;
            var height = Mathf.Cos(lean) * half.y + Mathf.Sin(lean) * half.z;
            var pitch = isHidden ? measurements.LeaningAngle - HalfTurn : measurements.LeaningAngle;
            var pose = isHidden ? TilePose.FaceDown : TilePose.Leaning;

            var slots = new List<TileSlot>();
            for (var group = 0; group < groupSizes.Count; group++)
            {
                for (var index = 0; index < groupSizes[group]; index++)
                {
                    var across = strip.GroupLefts[group] + (index + 0.5f) * strip.TileWidth - strip.Length / 2;
                    slots.Add(new TileSlot(new Vector3(across, height, depth), 0, pitch, pose, scale));
                }
            }

            return slots;
        }
    }
}
