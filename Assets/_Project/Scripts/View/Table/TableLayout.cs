using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Mahjong.View
{
    // Places are numbered in turn order from the viewer: 0 self, 1 right, 2 far, 3 left.
    public sealed class TableLayout
    {
        private const int FarPlace = 2;
        private const int RightPlace = 1;
        private const int LeftPlace = 3;
        private const float QuarterTurn = 90f;
        private const float FullTurn = 360f;

        private readonly TableMeasurements _measurements;

        public TableLayout(TableMeasurements measurements)
        {
            _measurements = measurements;
        }

        public IReadOnlyList<TileSlot> Hand(int place, PlayerTiles tiles, bool isRevealed = false)
        {
            var line = LineFor(place);
            var hiddenPose = isRevealed ? TilePose.FaceUp : TilePose.Standing;
            var pose = place == 0 ? TilePose.Leaning : hiddenPose;
            var width = HandWidth(line, tiles) + (line.MeldsInFront ? 0 : MeldsWidth(line, tiles));
            var step = Step(line.HandScale);
            var start = (step - width) / 2;

            return Enumerable.Range(0, tiles.HandCount)
                .Select(index => start + index * step + (tiles.HasDrawn && index == tiles.HandCount - 1 ? DrawnGap(line) : 0))
                .Select(across => Slot(place, across, line.Distance, pose, line.HandScale, line.DepthShift))
                .ToArray();
        }

        public IReadOnlyList<TileSlot> Meld(int place, PlayerTiles tiles, int meld)
        {
            var line = LineFor(place);
            var step = Step(line.MeldScale);
            var start = MeldsStart(line, tiles)
                + tiles.MeldSizes.Take(meld).Sum(size => size * step)
                + meld * _measurements.MeldGap
                + step / 2;
            var distance = line.MeldsInFront ? line.BonusDistance : line.Distance;

            return Enumerable.Range(0, tiles.MeldSizes[meld])
                .Select(index => Slot(place, start + index * step, distance, TilePose.FaceUp, line.MeldScale, line.DepthShift))
                .ToArray();
        }

        public IReadOnlyList<TileSlot> Discards(int place, int count)
        {
            var area = IsSide(place) ? _measurements.SideDiscards : _measurements.NearAndFarDiscards;
            var step = Step(1);
            var rowDepth = _measurements.TileSize.y + _measurements.TileGap;
            var start = (1 - area.TilesPerRow) * step / 2;

            return Enumerable.Range(0, count)
                .Select(index => Slot(
                    place,
                    start + index % area.TilesPerRow * step,
                    area.StartDistance + (index / area.TilesPerRow + 0.5f) * rowDepth,
                    TilePose.FaceUp,
                    1,
                    0))
                .ToArray();
        }

        public IReadOnlyList<TileSlot> Bonus(int place, PlayerTiles tiles)
        {
            var line = LineFor(place);
            var step = Step(line.BonusScale);
            var rowStart = line.MeldsInFront ? MeldsStart(line, tiles) + MeldsWidth(line, tiles) : -line.Width / 2;

            return Enumerable.Range(0, tiles.BonusCount)
                .Select(index => rowStart + (index + 0.5f) * step)
                .Select(across => Slot(place, across, line.BonusDistance, TilePose.FaceUp, line.BonusScale, line.DepthShift))
                .ToArray();
        }

        // Sets in front share a centered row with the flowers. Otherwise they follow the hand.
        private float MeldsStart(HandLine line, PlayerTiles tiles)
        {
            var melds = MeldsWidth(line, tiles);
            if (line.MeldsInFront) return -(melds + tiles.BonusCount * Step(line.BonusScale)) / 2;

            var hand = HandWidth(line, tiles);
            return -(hand + melds) / 2 + hand + _measurements.MeldGap;
        }

        private float MeldsWidth(HandLine line, PlayerTiles tiles) =>
            tiles.MeldSizes.Sum() * Step(line.MeldScale) + tiles.MeldSizes.Count * _measurements.MeldGap;

        private float HandWidth(HandLine line, PlayerTiles tiles) =>
            tiles.HandCount * Step(line.HandScale) + (tiles.HasDrawn ? DrawnGap(line) : 0);

        private float DrawnGap(HandLine line) => _measurements.DrawnTileGap * line.HandScale;

        private float Step(float scale) => (_measurements.TileSize.x + _measurements.TileGap) * scale;

        private HandLine LineFor(int place)
        {
            if (place == 0) return _measurements.OwnLine;
            return place == FarPlace ? _measurements.FarLine : _measurements.SideLine;
        }

        private static bool IsSide(int place) => place == RightPlace || place == LeftPlace;

        private TileSlot Slot(int place, float across, float distance, TilePose pose, float scale, float depthShift)
        {
            var pitch = PitchOf(pose);
            var lean = pitch * Mathf.Deg2Rad;
            var height = (Mathf.Cos(lean) * _measurements.TileSize.y + Mathf.Sin(lean) * _measurements.TileSize.z) * scale / 2;
            var yaw = (FullTurn - place * QuarterTurn) % FullTurn;
            return new TileSlot(ToTable(place, across, distance, height, depthShift), yaw, pitch, pose, scale);
        }

        private float PitchOf(TilePose pose)
        {
            switch (pose)
            {
                case TilePose.Standing: return 0;
                case TilePose.Leaning: return _measurements.LeaningAngle;
                default: return QuarterTurn;
            }
        }

        private static Vector3 ToTable(int place, float across, float distance, float height, float depthShift)
        {
            switch (place)
            {
                case 0: return new Vector3(across, height, -distance);
                case RightPlace: return new Vector3(distance, height, across + depthShift);
                case FarPlace: return new Vector3(-across, height, distance);
                case LeftPlace: return new Vector3(-distance, height, depthShift - across);
                default: throw new ArgumentOutOfRangeException(nameof(place));
            }
        }
    }
}
