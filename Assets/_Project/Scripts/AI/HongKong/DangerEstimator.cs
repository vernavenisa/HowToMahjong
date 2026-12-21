using System;
using System.Collections.Generic;
using System.Linq;
using Mahjong.Model;

namespace Mahjong.AI.HongKong
{
    // Estimates the chance that a discard completes an opponent's hand. No tile is ever certain to be safe.
    internal sealed class DangerEstimator
    {
        private const double LowWall = 60;
        private const double LowWallThreat = 0.25;
        private const double BaseRisk = 0.07;
        private const double SameSuitFactor = 2.5;
        private const double OtherSuitFactor = 0.3;
        private const double HonorFactor = 0.8;
        private const double LastCopyFactor = 0.3;
        private const double TerminalFactor = 0.7;
        private const double RecentlyDiscardedFactor = 0.3;
        private const int RecentDiscards = 4;
        private const int SetsThatShowASuit = 2;

        private static readonly double[] ThreatByExposedSets = { 0.05, 0.12, 0.3, 0.6, 0.9 };

        private readonly IReadOnlyList<PlayerView> _opponents;
        private readonly TileCounts _visible;
        private readonly double _threshold;
        private readonly double _wallThreat;

        public DangerEstimator(SeatView view, TileCounts visible, double threshold)
        {
            _opponents = view.Players.Where((player, seat) => seat != view.Seat && player.IsActive).ToArray();
            _visible = visible;
            _threshold = threshold;
            _wallThreat = LowWallThreat * Math.Max(0, 1 - view.WallRemaining / LowWall);
        }

        public double Risk(TileKind kind) => _opponents.Sum(opponent => Threat(opponent) * RiskFrom(opponent, kind));

        public double NoticedRisk(TileKind kind) =>
            _opponents.Where(opponent => Threat(opponent) >= _threshold).Sum(opponent => Threat(opponent) * RiskFrom(opponent, kind));

        private double Threat(PlayerView opponent)
        {
            var exposed = Math.Min(opponent.Melds.Count, ThreatByExposedSets.Length - 1);
            return Math.Min(1, ThreatByExposedSets[exposed] + _wallThreat);
        }

        private double RiskFrom(PlayerView opponent, TileKind kind)
        {
            var risk = BaseRisk;
            if (kind.IsHonor) risk *= HonorRisk(kind);
            else risk *= SuitRisk(opponent, kind) * (kind.IsTerminal ? TerminalFactor : 1);

            var recent = opponent.Discards.Skip(Math.Max(0, opponent.Discards.Count - RecentDiscards));
            return recent.Any(tile => tile.Kind == kind) ? risk * RecentlyDiscardedFactor : risk;
        }

        private double HonorRisk(TileKind kind)
        {
            var unseen = TileCounts.CopiesPerKind - _visible[TileCounts.IndexOf(kind)];
            if (unseen <= 0) return 0;
            return unseen == 1 ? LastCopyFactor : HonorFactor;
        }

        private static double SuitRisk(PlayerView opponent, TileKind kind)
        {
            var suits = opponent.Melds
                .Where(meld => meld.Kind.HasValue && meld.Kind.Value.IsSuited)
                .Select(meld => meld.Kind.Value.Category)
                .Distinct()
                .ToArray();
            if (opponent.Melds.Count < SetsThatShowASuit || suits.Length != 1) return 1;
            return suits[0] == kind.Category ? SameSuitFactor : OtherSuitFactor;
        }
    }
}
