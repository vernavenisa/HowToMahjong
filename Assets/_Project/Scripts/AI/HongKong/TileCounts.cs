using System.Collections.Generic;
using Mahjong.Model;

namespace Mahjong.AI.HongKong
{
    public sealed class TileCounts
    {
        public const int CopiesPerKind = 4;
        public const int SuitCount = 3;
        public const int AllSuits = (1 << SuitCount) - 1;
        public const int RanksPerSuit = TileKind.HighestSuitedRank;
        public const int FirstHonor = SuitCount * RanksPerSuit;
        public const int WindCount = 4;
        public const int HonorCount = 7;
        public const int KindCount = FirstHonor + HonorCount;

        private readonly int[] _counts;

        public int Total { get; private set; }
        public int this[int index] => _counts[index];

        public TileCounts() : this(new int[KindCount], 0) { }

        private TileCounts(int[] counts, int total)
        {
            _counts = counts;
            Total = total;
        }

        public static TileCounts From(IEnumerable<TileKind> kinds)
        {
            var counts = new TileCounts();
            foreach (var kind in kinds) counts.Add(IndexOf(kind));
            return counts;
        }

        public static bool IsPlayable(TileKind kind) => kind.IsSuited || kind.IsHonor;

        public static int IndexOf(TileKind kind)
        {
            if (kind.IsSuited) return (int)kind.Category * RanksPerSuit + kind.Rank - 1;
            return FirstHonor + (kind.Category == TileCategory.Dragon ? WindCount : 0) + kind.Rank - 1;
        }

        public static TileKind KindAt(int index)
        {
            if (index < FirstHonor) return new TileKind((TileCategory)(index / RanksPerSuit), index % RanksPerSuit + 1);

            var honor = index - FirstHonor;
            return honor < WindCount
                ? new TileKind(TileCategory.Wind, honor + 1)
                : new TileKind(TileCategory.Dragon, honor - WindCount + 1);
        }

        public void Add(int index, int copies = 1)
        {
            _counts[index] += copies;
            Total += copies;
        }

        public void Remove(int index, int copies = 1) => Add(index, -copies);

        public TileCounts Clone() => new TileCounts((int[])_counts.Clone(), Total);
    }
}
