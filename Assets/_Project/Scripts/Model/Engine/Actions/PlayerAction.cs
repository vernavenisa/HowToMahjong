using System;

namespace Mahjong.Model
{
    public abstract class PlayerAction : IEquatable<PlayerAction>
    {
        public int Seat { get; }

        protected PlayerAction(int seat)
        {
            Seat = seat;
        }

        public bool Equals(PlayerAction other) =>
            other != null && other.GetType() == GetType() && other.Seat == Seat && HasSameDetails(other);

        public override bool Equals(object obj) => obj is PlayerAction other && Equals(other);
        public override int GetHashCode() => GetType().GetHashCode() ^ Seat;

        protected virtual bool HasSameDetails(PlayerAction other) => true;
    }
}
