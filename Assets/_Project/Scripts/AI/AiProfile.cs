namespace Mahjong.AI
{
    public sealed class AiProfile
    {
        public bool CountsVisibleTiles { get; }
        public double MinimumAwareness { get; }
        public double SlipChance { get; }
        public double SlipTolerance { get; }
        public double ClaimEagerness { get; }
        public double PlanLoyalty { get; }
        public double ValueWeight { get; }
        public double DefenceThreshold { get; }
        public double DefenceWeight { get; }
        public double ScoreCaution { get; }

        public AiProfile(
            bool countsVisibleTiles,
            double minimumAwareness,
            double slipChance,
            double slipTolerance,
            double claimEagerness,
            double planLoyalty,
            double valueWeight,
            double defenceThreshold,
            double defenceWeight,
            double scoreCaution)
        {
            CountsVisibleTiles = countsVisibleTiles;
            MinimumAwareness = minimumAwareness;
            SlipChance = slipChance;
            SlipTolerance = slipTolerance;
            ClaimEagerness = claimEagerness;
            PlanLoyalty = planLoyalty;
            ValueWeight = valueWeight;
            DefenceThreshold = defenceThreshold;
            DefenceWeight = defenceWeight;
            ScoreCaution = scoreCaution;
        }
    }
}
