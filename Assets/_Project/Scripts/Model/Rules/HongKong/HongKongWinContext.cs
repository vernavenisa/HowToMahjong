using System.Collections.Generic;

namespace Mahjong.Model.HongKong
{
    public sealed class HongKongWinContext
    {
        public Wind SeatWind { get; }
        public Wind RoundWind { get; }
        public TileKind WinningKind { get; }
        public IReadOnlyList<TileKind> Bonus { get; }
        public bool BonusTilesInPlay { get; }
        public bool IsSelfDraw { get; }
        public bool IsLastTile { get; }
        public bool IsRobbingKong { get; }
        public int KongStreak { get; }
        public bool IsHeavenly { get; }
        public bool IsEarthly { get; }

        public HongKongWinContext(
            Wind seatWind,
            Wind roundWind,
            TileKind winningKind,
            IReadOnlyList<TileKind> bonus,
            bool bonusTilesInPlay = true,
            bool isSelfDraw = false,
            bool isLastTile = false,
            bool isRobbingKong = false,
            int kongStreak = 0,
            bool isHeavenly = false,
            bool isEarthly = false)
        {
            SeatWind = seatWind;
            RoundWind = roundWind;
            WinningKind = winningKind;
            Bonus = bonus;
            BonusTilesInPlay = bonusTilesInPlay;
            IsSelfDraw = isSelfDraw;
            IsLastTile = isLastTile;
            IsRobbingKong = isRobbingKong;
            KongStreak = kongStreak;
            IsHeavenly = isHeavenly;
            IsEarthly = isEarthly;
        }
    }
}
