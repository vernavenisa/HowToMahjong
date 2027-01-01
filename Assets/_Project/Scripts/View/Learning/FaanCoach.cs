using System;
using System.Linq;
using Mahjong.AI.HongKong;
using Mahjong.Model;
using Mahjong.Model.HongKong;

namespace Mahjong.View
{
    // Reads the player's own hand from the table and reports on its faan.
    public sealed class FaanCoach
    {
        private readonly PatternTracker _tracker;
        private readonly PatternGuide _guide;
        private readonly HongKongOptions _options;

        public FaanCoach(HongKongOptions options, PatternGuide guide, int closeWithin)
        {
            _tracker = new PatternTracker(options, closeWithin);
            _guide = guide;
            _options = options;
        }

        // Shown while tiles are being dealt.
        public FaanReport NewHand() => new FaanReport(new HandProgress(Array.Empty<PatternProgress>(), 0, false), _guide, _options);

        public FaanReport Report(TableState state, int dealerSeat, Wind roundWind) =>
            new FaanReport(_tracker.Track(Read(state, dealerSeat, roundWind)), _guide, _options);

        private static TrackedHand Read(TableState state, int dealerSeat, Wind roundWind)
        {
            var me = state.Players[state.Viewer];
            var others = state.Players.Where(player => player != me).ToArray();
            var discards = state.Players.SelectMany(player => player.Discards).ToArray();
            var othersMelds = others.SelectMany(player => player.Melds).ToArray();
            var seatCount = state.Players.Count;

            return new TrackedHand
            {
                Concealed = me.KnownHand.Select(tile => tile.Kind).Where(IsPlayable).ToArray(),
                Drawn = me.Drawn.HasValue && IsPlayable(me.Drawn.Value.Kind) ? me.Drawn.Value.Kind : (TileKind?)null,
                Melds = me.Melds,
                Bonus = me.Bonus.Select(tile => tile.Kind).ToArray(),
                OthersBonus = others.SelectMany(player => player.Bonus).Select(tile => tile.Kind).ToArray(),
                Gone = discards.Where(tile => tile != state.ClaimableDiscard)
                    .Concat(othersMelds.SelectMany(meld => meld.Tiles))
                    .Select(tile => tile.Kind).ToArray(),
                SeatWind = (Wind)((state.Viewer - dealerSeat + seatCount) % seatCount + (int)Wind.East),
                RoundWind = roundWind,
                IsDealer = state.Viewer == dealerSeat,
                IsLastTile = state.WallRemaining == 0,
                KongStreak = state.KongStreak,
                IsOpening = othersMelds.Length + me.Melds.Count == 0 && discards.Length <= (state.ClaimableDiscard.HasValue ? 1 : 0)
            };
        }

        // A flower is in the hand for a moment before it is set aside.
        private static bool IsPlayable(TileKind kind) => kind.IsSuited || kind.IsHonor;
    }
}
