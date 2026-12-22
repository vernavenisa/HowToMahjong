using System.Collections.Generic;
using Mahjong.Model;

namespace Mahjong.View
{
    public sealed class PlayerTable
    {
        private readonly List<Tile> _knownHand = new List<Tile>();
        private readonly List<Meld> _melds = new List<Meld>();
        private readonly List<Tile> _bonus = new List<Tile>();
        private readonly List<Tile> _discards = new List<Tile>();

        public int HandCount { get; private set; }
        public Tile? Drawn { get; internal set; }
        public bool IsRevealed { get; private set; }
        public IReadOnlyList<Tile> KnownHand => _knownHand;
        public IReadOnlyList<Meld> Melds => _melds;
        public IReadOnlyList<Tile> Bonus => _bonus;
        public IReadOnlyList<Tile> Discards => _discards;

        internal void Receive(int count, IEnumerable<Tile> known)
        {
            HandCount += count;
            _knownHand.AddRange(known);
        }

        internal void RevealBonus(Tile tile)
        {
            LoseTile(tile);
            _bonus.Add(tile);
        }

        internal void Discard(Tile tile)
        {
            LoseTile(tile);
            _discards.Add(tile);
        }

        internal void LoseDiscard() => _discards.RemoveAt(_discards.Count - 1);

        internal void AddMeld(Meld meld, int fromHand)
        {
            HandCount -= fromHand;
            foreach (var tile in meld.Tiles) _knownHand.Remove(tile);
            _melds.Add(meld);
        }

        internal void UpgradeMeld(Meld previous, Meld upgraded)
        {
            HandCount--;
            foreach (var tile in upgraded.Tiles) _knownHand.Remove(tile);
            _melds[_melds.FindIndex(meld => meld.Kind == previous.Kind && meld.Size == previous.Size)] = upgraded;
        }

        internal void Reveal(IEnumerable<Tile> hand, IEnumerable<Meld> melds)
        {
            IsRevealed = true;
            _knownHand.Clear();
            _knownHand.AddRange(hand);
            _melds.Clear();
            _melds.AddRange(melds);
        }

        internal void LoseTile(Tile tile)
        {
            HandCount--;
            _knownHand.Remove(tile);
        }
    }
}
