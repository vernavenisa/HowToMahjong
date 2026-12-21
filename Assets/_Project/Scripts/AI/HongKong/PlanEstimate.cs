using System.Collections.Generic;

namespace Mahjong.AI.HongKong
{
    public sealed class PlanEstimate
    {
        public HandPlan Plan { get; }
        public int TilesAway { get; }
        public int Faan { get; }
        public bool NeedsSelfDraw { get; }
        public IReadOnlyList<HelpfulTile> HelpfulTiles { get; }
        public double WinChance { get; }

        public PlanEstimate(
            HandPlan plan, int tilesAway, int faan, bool needsSelfDraw, IReadOnlyList<HelpfulTile> helpfulTiles, double winChance)
        {
            Plan = plan;
            TilesAway = tilesAway;
            Faan = faan;
            NeedsSelfDraw = needsSelfDraw;
            HelpfulTiles = helpfulTiles;
            WinChance = winChance;
        }
    }
}
