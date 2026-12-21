using System;

namespace Mahjong.Model
{
    public readonly struct Tile : IEquatable<Tile>
    {
        public int Id { get; }
        public TileKind Kind { get; }
        public TileTraits Traits { get; }

        public Tile(int id, TileKind kind, TileTraits traits = TileTraits.None)
        {
            Id = id;
            Kind = kind;
            Traits = traits;
        }

        public bool Equals(Tile other) => Id == other.Id;
        public override bool Equals(object obj) => obj is Tile other && Equals(other);
        public override int GetHashCode() => Id;
        public override string ToString() => $"{Kind} #{Id}";

        public static bool operator ==(Tile left, Tile right) => left.Equals(right);
        public static bool operator !=(Tile left, Tile right) => !left.Equals(right);
    }
}
