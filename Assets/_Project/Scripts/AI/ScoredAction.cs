using System;
using System.Collections.Generic;
using Mahjong.Model;

namespace Mahjong.AI
{
    public sealed class ScoredAction
    {
        public PlayerAction Action { get; }
        public double Score { get; }
        public IReadOnlyList<Reason> Reasons { get; }
        public string PlanKey { get; }
        public bool BreaksFinishedSet { get; }
        public int TilesAway { get; }
        public double Risk { get; }

        public ScoredAction(
            PlayerAction action,
            double score,
            IReadOnlyList<Reason> reasons = null,
            string planKey = null,
            bool breaksFinishedSet = false,
            int tilesAway = 0,
            double risk = 0)
        {
            Action = action;
            Score = score;
            Reasons = reasons ?? Array.Empty<Reason>();
            PlanKey = planKey;
            BreaksFinishedSet = breaksFinishedSet;
            TilesAway = tilesAway;
            Risk = risk;
        }
    }
}
