using System;
using System.Collections.Generic;
using System.Linq;
using Mahjong.Model;

namespace Mahjong.AI
{
    public sealed class AiPlayer : IPlayerAgent
    {
        private const int RandomSteps = 10_000;

        private readonly IHandStrategy _strategy;
        private readonly AiProfile _profile;
        private readonly IRandomSource _random;

        private HandMemory _memory;
        private int _lastWallRemaining;

        public AiPlayer(IHandStrategy strategy, AiProfile profile, IRandomSource random)
        {
            _strategy = strategy;
            _profile = profile;
            _random = random;
        }

        public PlayerAction Decide(SeatView view, IReadOnlyList<PlayerAction> legalActions)
        {
            if (_memory == null || view.WallRemaining > _lastWallRemaining) _memory = new HandMemory(Happens(_profile.MinimumAwareness));
            _lastWallRemaining = view.WallRemaining;

            var ranked = _strategy.Rank(view, legalActions, _profile, _memory);
            var chosen = Happens(_profile.SlipChance) ? Slip(ranked) : ranked[0];
            _memory.CommittedPlan = chosen.PlanKey ?? _memory.CommittedPlan;
            return chosen.Action;
        }

        public IReadOnlyList<ScoredAction> Rank(SeatView view, IReadOnlyList<PlayerAction> legalActions) =>
            _strategy.Rank(view, legalActions, _profile, new HandMemory(true));

        private ScoredAction Slip(IReadOnlyList<ScoredAction> ranked)
        {
            var best = ranked[0];
            if (!(best.Action is DiscardAction)) return best;

            var discards = ranked.Where(scored => scored.Action is DiscardAction).ToArray();
            var lowestAccepted = best.Score - Math.Abs(best.Score) * _profile.SlipTolerance;
            var believable = discards
                .Take((discards.Length + 1) / 2)
                .Skip(1)
                .Where(scored => scored.Score >= lowestAccepted && !scored.BreaksFinishedSet)
                .ToArray();
            return believable.Length == 0 ? best : believable[_random.Next(believable.Length)];
        }

        private bool Happens(double chance) => _random.Next(RandomSteps) < chance * RandomSteps;
    }
}
