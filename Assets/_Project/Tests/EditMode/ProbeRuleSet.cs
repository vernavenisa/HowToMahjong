using System.Collections.Generic;
using System.Linq;

namespace Mahjong.Model.Tests
{
    internal static class ProbeRuleSet
    {
        public const int SeatCount = 4;
        public const int HandSize = 16;
        public const int WinnersToFinish = 2;

        private const int PassedTiles = 3;
        private const int SmallestGroup = 3;
        private const int WinningGroup = 5;

        public static RuleSet Create()
        {
            var flow = new TurnFlow(
                new ITurnActionRule[] { new WinOnLargeGroup() },
                new IClaimRule[] { new GroupClaim() },
                new ContinueUntilEnoughWinners(),
                _ => false,
                new KeepJokers());

            return new RuleSet("probe", SeatCount, TileSets.American(),
                () => new DealPhase(HandSize, state => new PassTilesPhase(flow.Draw(state.DealerSeat, DrawSource.Front))));
        }

        public sealed class PassTilesAction : PlayerAction
        {
            public IReadOnlyList<Tile> Tiles { get; }

            public PassTilesAction(int seat, IReadOnlyList<Tile> tiles) : base(seat)
            {
                Tiles = tiles;
            }

            protected override bool HasSameDetails(PlayerAction other) => ((PassTilesAction)other).Tiles.SequenceEqual(Tiles);
        }

        private sealed class PassTilesPhase : IPhase
        {
            private readonly IPhase _next;

            public PassTilesPhase(IPhase next)
            {
                _next = next;
            }

            public IReadOnlyList<PlayerAction> LegalActions(HandState state, int seat) =>
                Choose(state.Seats[seat].Concealed, PassedTiles)
                    .Select(tiles => (PlayerAction)new PassTilesAction(seat, tiles.ToArray()))
                    .ToArray();

            public IPhase Resolve(HandState state, IReadOnlyList<PlayerAction> actions)
            {
                foreach (PassTilesAction pass in actions)
                {
                    foreach (var tile in pass.Tiles) state.Seats[pass.Seat].Concealed.Remove(tile);
                }

                foreach (PassTilesAction pass in actions)
                {
                    state.Seats[state.NextActiveSeat(pass.Seat)].Concealed.AddRange(pass.Tiles);
                }

                return _next;
            }

            private static IEnumerable<IEnumerable<Tile>> Choose(IReadOnlyList<Tile> tiles, int count)
            {
                if (count == 0) return new[] { Enumerable.Empty<Tile>() };

                return Enumerable.Range(0, tiles.Count).SelectMany(index =>
                    Choose(tiles.Skip(index + 1).ToArray(), count - 1).Select(rest => rest.Prepend(tiles[index])));
            }
        }

        private sealed class GroupClaim : IClaimRule
        {
            public int Priority => 0;
            public bool AllowsSeveral => false;

            public IEnumerable<PlayerAction> GetClaims(HandState state, int seat, ClaimOffer offer)
            {
                if (offer.Tile.Kind.Category == TileCategory.Joker) yield break;

                var hand = state.Seats[seat].Concealed;
                var usable = hand.Where(tile => tile.Kind == offer.Tile.Kind)
                    .Concat(hand.Where(tile => tile.Kind.Category == TileCategory.Joker))
                    .ToArray();

                for (var size = SmallestGroup; size <= WinningGroup && size - 1 <= usable.Length; size++)
                {
                    yield return new ClaimMeldAction(seat, MeldType.Group, usable.Take(size - 1).ToArray());
                }
            }

            public bool Handles(PlayerAction action) => action is ClaimMeldAction;

            public IPhase Apply(HandState state, IReadOnlyList<PlayerAction> claims, ClaimOffer offer, TurnFlow flow)
            {
                var claim = (ClaimMeldAction)claims[0];
                state.AddClaimedMeld(claim, offer.Tile.Kind, offer);
                return flow.Decide(claim.Seat);
            }
        }

        private sealed class WinOnLargeGroup : ITurnActionRule
        {
            private static readonly ScoreResult Score = new ScoreResult(1, 1, new ScoredPattern[0], new SkippedPattern[0]);

            public IEnumerable<PlayerAction> GetActions(HandState state, int seat)
            {
                if (state.Seats[seat].Melds.Any(meld => meld.Tiles.Count == WinningGroup)) yield return new DeclareWinAction(seat);
            }

            public bool Handles(PlayerAction action) => action is DeclareWinAction;

            public IPhase Apply(HandState state, PlayerAction action, TurnFlow flow)
            {
                var payments = Enumerable.Repeat(-1, SeatCount).ToArray();
                payments[action.Seat] = SeatCount - 1;
                state.RecordWin(action.Seat, state.Seats[action.Seat].Melds.Last().Tiles[0], Score, payments);
                return flow.EndAfterWin(state, action.Seat);
            }
        }

        private sealed class KeepJokers : IDiscardRule
        {
            public bool Allows(HandState state, int seat, Tile tile) =>
                !IsJoker(tile) || state.Seats[seat].Concealed.All(IsJoker);

            private static bool IsJoker(Tile tile) => tile.Kind.Category == TileCategory.Joker;
        }

        private sealed class ContinueUntilEnoughWinners : IHandEndRule
        {
            public IPhase AfterWin(HandState state, int lastSeat, TurnFlow flow) =>
                state.Winners.Count >= WinnersToFinish ? null : flow.Draw(state.NextActiveSeat(lastSeat), DrawSource.Front);

            public IPhase AfterExhaustion(HandState state) => null;
        }
    }
}
