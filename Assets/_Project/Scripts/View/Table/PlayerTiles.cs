using System.Collections.Generic;

namespace Mahjong.View
{
    public readonly struct PlayerTiles
    {
        public int HandCount { get; }
        public bool HasDrawn { get; }
        public IReadOnlyList<int> MeldSizes { get; }
        public int BonusCount { get; }

        public PlayerTiles(int handCount, bool hasDrawn, IReadOnlyList<int> meldSizes, int bonusCount)
        {
            HandCount = handCount;
            HasDrawn = hasDrawn;
            MeldSizes = meldSizes;
            BonusCount = bonusCount;
        }
    }
}
