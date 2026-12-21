using System;
using System.Collections.Generic;
using System.Linq;
using Mahjong.Model;

namespace Mahjong.View
{
    public static class GameText
    {
        public const string Win = "Mahjong";
        public const string Kong = "Kong";
        public const string Pung = "Pung";
        public const string Chow = "Chow";
        public const string Pass = "Pass";
        public const string Flower = "Flower";
        public const string You = "You";
        public const string Dealer = "Dealer";
        public const string NextHand = "Next hand";
        public const string NewMatch = "New match";
        public const string YourTurn = "Your turn. Tap a tile, then tap it again to discard.";
        public const string TapAgain = "Tap again to discard, or pick another tile.";
        public const string DrawTitle = "No one won this hand";
        public const string DrawDetail = "The wall ran out of tiles.";

        private static readonly string[] Dragons = { "red dragon", "green dragon", "white dragon" };

        public static string NameOf(TileKind kind)
        {
            switch (kind.Category)
            {
                case TileCategory.Wind: return $"{((Wind)kind.Rank).ToString().ToLowerInvariant()} wind";
                case TileCategory.Dragon: return Dragons[kind.Rank - 1];
                case TileCategory.Flower: return $"flower {kind.Rank}";
                case TileCategory.Season: return $"season {kind.Rank}";
                case TileCategory.Joker: return "joker";
                default: return $"{kind.Rank} of {kind.Category.ToString().ToLowerInvariant()}";
            }
        }

        public static string NameOf(Meld meld)
        {
            const int kongSize = 4;
            if (meld.Type == MeldType.Sequence) return Chow;
            return meld.Size == kongSize ? Kong : Pung;
        }

        public static string RoundOf(Wind wind) => $"{wind} round";
        public static string TilesLeft(int count) => $"{count} tiles left";
        public static string Offer(TileKind kind) => $"Claim the {NameOf(kind)}?";
        public static string Called(string player, string call, string discarder, TileKind kind) =>
            $"{player} calls {call.ToLowerInvariant()} with {(discarder == You ? "your" : $"{discarder}'s")} {NameOf(kind)}.";
        public static string TookPriority(string player, string call) => $"{player}'s {call.ToLowerInvariant()} comes before your claim.";
        public static string Faan(int faan) => $"{faan} faan";
        public static string Signed(int points) => points > 0 ? $"+{points}" : points.ToString();

        public static string WinTitle(IReadOnlyList<string> winners) =>
            winners.Count == 1 && winners[0] == You ? "You win!" : $"{string.Join(" and ", winners)} {(winners.Count == 1 ? "wins" : "win")}";

        public static string Payments(IReadOnlyList<string> players, IReadOnlyList<int> payments) =>
            string.Join(Environment.NewLine, players.Select((player, seat) => $"{player}  {Signed(payments[seat])}"));
    }
}
