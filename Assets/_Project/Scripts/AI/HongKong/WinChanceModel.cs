using System;

namespace Mahjong.AI.HongKong
{
    internal static class WinChanceModel
    {
        private const double PlayersSharingWall = 4;
        private const double LooksPerTurn = 1.15;
        private const double LooksPerTurnWhenReady = 4;
        private const double LooksPerTurnBySelfDraw = 1;
        private const double ChanceHandContinues = 0.92;
        private const double WidthKeptPerStep = 0.8;

        // Typical copies of helpful tiles when one, two, three... tiles away.
        private static readonly double[] TypicalWidths = { 5, 12, 20, 30, 38, 44 };

        public static double Estimate(int tilesAway, double helpfulCopies, int unseenTiles, int wallRemaining, bool needsSelfDraw)
        {
            if (helpfulCopies <= 0 || unseenTiles <= 0) return 0;

            var turns = (int)Math.Ceiling(wallRemaining / PlayersSharingWall);
            var chances = new double[tilesAway + 1];
            chances[tilesAway] = 1;

            var steps = new double[tilesAway + 1];
            for (var away = 1; away <= tilesAway; away++)
            {
                var width = away == tilesAway
                    ? helpfulCopies
                    : Math.Min(TypicalWidth(away), helpfulCopies * Math.Pow(WidthKeptPerStep, tilesAway - away));
                steps[away] = StepChance(width / unseenTiles, Looks(away, needsSelfDraw));
            }

            var stillPlaying = 1.0;
            var won = 0.0;
            for (var turn = 0; turn < turns; turn++)
            {
                for (var away = 1; away <= tilesAway; away++)
                {
                    var advanced = chances[away] * steps[away];
                    chances[away] -= advanced;
                    chances[away - 1] += advanced;
                }

                won += chances[0] * stillPlaying;
                chances[0] = 0;
                stillPlaying *= ChanceHandContinues;
            }

            return won;
        }

        public static double TypicalWidth(int tilesAway) => TypicalWidths[Math.Min(tilesAway, TypicalWidths.Length) - 1];

        private static double Looks(int away, bool needsSelfDraw)
        {
            if (away > 1) return LooksPerTurn;
            return needsSelfDraw ? LooksPerTurnBySelfDraw : LooksPerTurnWhenReady;
        }

        private static double StepChance(double chancePerLook, double looks) => 1 - Math.Pow(1 - Math.Min(1, chancePerLook), looks);
    }
}
