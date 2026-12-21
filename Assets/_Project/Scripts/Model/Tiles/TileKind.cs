using System;

namespace Mahjong.Model
{
    public readonly struct TileKind : IEquatable<TileKind>
    {
        public const int LowestSuitedRank = 1;
        public const int HighestSuitedRank = 9;

        private const int HashMultiplier = 31;

        public TileCategory Category { get; }
        public int Rank { get; }

        public TileKind(TileCategory category, int rank)
        {
            Category = category;
            Rank = rank;
        }

        public bool IsSuited => Category <= TileCategory.Characters;
        public bool IsHonor => Category == TileCategory.Wind || Category == TileCategory.Dragon;
        public bool IsTerminal => IsSuited && (Rank == LowestSuitedRank || Rank == HighestSuitedRank);

        public bool Equals(TileKind other) => Category == other.Category && Rank == other.Rank;
        public override bool Equals(object obj) => obj is TileKind other && Equals(other);
        public override int GetHashCode() => (int)Category * HashMultiplier + Rank;
        public override string ToString() => $"{Category} {Rank}";

        public static bool operator ==(TileKind left, TileKind right) => left.Equals(right);
        public static bool operator !=(TileKind left, TileKind right) => !left.Equals(right);
    }
}
