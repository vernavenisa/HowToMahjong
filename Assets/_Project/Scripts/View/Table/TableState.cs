using System;
using System.Collections.Generic;
using System.Linq;
using Mahjong.Model;

namespace Mahjong.View
{
    // Follows a hand through the events one player receives, so each step can be shown in turn.
    public sealed class TableState
    {
        private readonly PlayerTable[] _players;
        private int _kongSeat;

        public int Viewer { get; }
        public int WallRemaining { get; private set; }
        public Tile? LatestDiscard { get; private set; }

        // The latest discard, while the viewer could still call it.
        public Tile? ClaimableDiscard { get; private set; }
        public int KongStreak { get; private set; }
        public Meld LatestMeld { get; private set; }
        public Tile? WinningTile { get; private set; }
        public Tile? HighlightedTile => WinningTile ?? LatestDiscard;
        public IReadOnlyList<PlayerTable> Players => _players;

        public TableState(int viewer, int playerCount, int wallSize)
        {
            Viewer = viewer;
            WallRemaining = wallSize;
            _players = Enumerable.Range(0, playerCount).Select(_ => new PlayerTable()).ToArray();
        }

        public int PlaceOf(int seat) => (seat - Viewer + _players.Length) % _players.Length;

        public void Apply(GameEvent gameEvent)
        {
            LatestMeld = null;
            switch (gameEvent)
            {
                case TilesDealtEvent dealt:
                    WallRemaining -= dealt.Count;
                    _players[dealt.Seat].Receive(dealt.Count, dealt.Tiles);
                    break;
                case TileDrawnEvent drawn:
                    Draw(drawn);
                    break;
                case BonusRevealedEvent revealed:
                    ForgetDrawnTiles();
                    _players[revealed.Seat].RevealBonus(revealed.Tile);
                    break;
                case TileDiscardedEvent discarded:
                    ForgetDrawnTiles();
                    _players[discarded.Seat].Discard(discarded.Tile);
                    LatestDiscard = discarded.Tile;
                    ClaimableDiscard = discarded.Seat == Viewer ? (Tile?)null : discarded.Tile;
                    KongStreak = 0;
                    break;
                case MeldMadeEvent made:
                    MakeMeld(made);
                    break;
                case MeldUpgradedEvent upgraded:
                    ForgetDrawnTiles();
                    _players[upgraded.Seat].UpgradeMeld(upgraded.Previous, upgraded.Upgraded);
                    LatestMeld = upgraded.Upgraded;
                    KongStreak++;
                    break;
                case KongDeclaredEvent declared:
                    _kongSeat = declared.Seat;
                    break;
                case HandWonEvent won:
                    Win(won);
                    break;
            }
        }

        private void Draw(TileDrawnEvent drawn)
        {
            ForgetDrawnTiles();
            ClaimableDiscard = null;
            WallRemaining--;
            _players[drawn.Seat].Receive(1, drawn.Tile.HasValue ? new[] { drawn.Tile.Value } : Array.Empty<Tile>());
            _players[drawn.Seat].Drawn = drawn.Tile;
        }

        private void MakeMeld(MeldMadeEvent made)
        {
            ForgetDrawnTiles();
            var isClaimed = made.Meld.ClaimedFrom.HasValue;
            if (isClaimed)
            {
                _players[made.Meld.ClaimedFrom.Value].LoseDiscard();
                LatestDiscard = null;
            }

            ClaimableDiscard = null;
            if (made.Meld.Size == MeldSizes.Kong) KongStreak++;
            _players[made.Seat].AddMeld(made.Meld, made.Meld.Size - (isClaimed ? 1 : 0));
            LatestMeld = made.Meld;
        }

        private void Win(HandWonEvent won)
        {
            var winner = _players[won.Seat];
            winner.Reveal(won.Hand, won.Melds);

            var isSelfDrawn = won.Hand.Contains(won.WinningTile);
            var isRobbedKong = !isSelfDrawn && won.WinningTile != LatestDiscard && WinningTile == null;
            WinningTile = won.WinningTile;
            if (isRobbedKong)
            {
                _players[_kongSeat].LoseTile(won.WinningTile);
                winner.Receive(1, new[] { won.WinningTile });
            }

            if (isSelfDrawn || isRobbedKong) winner.Drawn = won.WinningTile;
        }

        private void ForgetDrawnTiles()
        {
            foreach (var player in _players) player.Drawn = null;
        }
    }
}
