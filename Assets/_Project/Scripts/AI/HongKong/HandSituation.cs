using System;
using System.Collections.Generic;
using System.Linq;
using Mahjong.Model;

namespace Mahjong.AI.HongKong
{
    public sealed class HandSituation
    {
        private const int PlayableTiles = TileCounts.KindCount * TileCounts.CopiesPerKind;

        private readonly TileCounts _visible;

        public IReadOnlyList<Meld> Melds { get; }
        public IReadOnlyList<TileKind> Bonus { get; }
        public Wind SeatWind { get; }
        public Wind RoundWind { get; }
        public int WallRemaining { get; }
        public bool RespectsMinimum { get; }
        public int UnseenTiles => PlayableTiles - _visible.Total;

        public HandSituation(
            IReadOnlyList<Meld> melds,
            IReadOnlyList<TileKind> bonus,
            Wind seatWind,
            Wind roundWind,
            TileCounts visible,
            int wallRemaining,
            bool respectsMinimum)
        {
            Melds = melds;
            Bonus = bonus;
            SeatWind = seatWind;
            RoundWind = roundWind;
            _visible = visible;
            WallRemaining = wallRemaining;
            RespectsMinimum = respectsMinimum;
        }

        public int CopiesLeft(int index) => Math.Max(0, TileCounts.CopiesPerKind - _visible[index]);

        public TileCounts ObtainableWith(TileCounts hand)
        {
            var obtainable = hand.Clone();
            for (var index = 0; index < TileCounts.KindCount; index++) obtainable.Add(index, CopiesLeft(index));
            return obtainable;
        }

        public HandSituation IgnoringMinimum() =>
            new HandSituation(Melds, Bonus, SeatWind, RoundWind, _visible, WallRemaining, false);

        public HandSituation WithMeld(Meld meld) =>
            new HandSituation(Melds.Append(meld).ToArray(), Bonus, SeatWind, RoundWind, _visible, WallRemaining, RespectsMinimum);
    }
}
