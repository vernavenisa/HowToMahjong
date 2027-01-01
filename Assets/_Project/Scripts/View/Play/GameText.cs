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
        public const string Pair = "Pair";
        public const string Flowers = "Flowers";
        public const string Pass = "Pass";
        public const string Flower = "Flower";
        public const string You = "You";
        public const string Dealer = "Dealer";
        public const string NextHand = "Next hand";
        public const string NextWinner = "Next winner";
        public const string FinalScores = "Final scores";
        public const string PlayAgain = "Play again";
        public const string WonMatch = "You won the match!";
        public const string LimitHand = "This hand is worth the limit by itself, so nothing else is added.";
        public const string Settings = "Settings";
        public const string Speed = "Game speed";
        public const string Slower = "Slower";
        public const string Faster = "Faster";
        public const string TileLabels = "Show numbers and letters on tiles";
        public const string Done = "Done";
        public const string LeaveGame = "Leave game";
        public const string GotIt = "Got it";
        public const string Passed = "You passed.";
        public const string CanWin = "You can win! Tap Mahjong, or discard a tile to keep playing.";
        public const string YourTurn = "Your turn. Tap a tile, then tap it again to discard.";
        public const string TapAgain = "Tap again to discard, or pick another tile.";
        public const string DrawTitle = "No one won this hand";
        public const string DrawDetail = "The wall ran out of tiles, so no points change hands.";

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

        public static string NameOf(Meld meld) => NameOf(meld.Type, meld.Size);
        public static string NameOf(ReadingSet set) => NameOf(set.Type, set.Size);

        private static string NameOf(MeldType type, int size)
        {
            if (type == MeldType.Sequence) return Chow;
            return size == MeldSizes.Kong ? Kong : Pung;
        }

        public static string RoundOf(Wind wind) => $"{wind} round";
        public static string TilesLeft(int count) => $"{count} tiles left";
        public static string Offer(TileKind kind, IEnumerable<string> calls) =>
            $"Claim the {NameOf(kind)}? You can call {string.Join(" or ", calls).ToLowerInvariant()}.";
        public static string Called(string player, string call, string discarder, TileKind kind) =>
            $"{player} {(player == You ? "call" : "calls")} {call.ToLowerInvariant()} with {(discarder == You ? "your" : $"{discarder}'s")} {NameOf(kind)}.";
        public static string Shouted(string call) => $"{call}!";
        public static string DealerStarts(string player) => $"{player} {(player == You ? "are" : "is")} the dealer and {(player == You ? "go" : "goes")} first.";
        public static string TookPriority(string player, string call) => $"{player}'s {call.ToLowerInvariant()} comes before your claim.";
        public static string Faan(int faan) => $"{faan} faan";
        public static string Total(int faan) => $"Total: {Faan(faan)}";
        public static string Signed(int points) => points > 0 ? $"+{points}" : points.ToString();

        public static string WinTitle(string winner) => winner == You ? "You win!" : $"{winner} wins";
        public static string OneOf(string title, int number, int count) => $"{title} ({number} of {count})";
        public static string ForThisWin(string payment) => $"For this win: {payment}";
        public static string Finished(string place) => $"You finished {place}";
        public static string Tied(string place) => $"You tied for {place}";

        public static string MinimumToWin(int faan) => $"A win needs at least {Faan(faan)}.";
        public static string OverLimit(int faan, int limit) => $"The patterns add up to {faan}, but the limit is {Faan(limit)}.";
        public static string PartOf(string pattern, string other) => $"{pattern} (part of {other})";
        public static string AlreadyCounted(IEnumerable<string> patterns) => $"Already counted: {string.Join(", ", patterns)}.";

        public static string GaveUpWinningTile(string player, int points) =>
            $"{player} gave up the winning tile and {Pays(player)} all {points} points.";

        public static string EveryonePays(string winner, int points) =>
            $"{winner} drew the winning tile, so everyone else pays {points} points.";

        public static string EachPays(IEnumerable<(string Player, int Points)> payments) =>
            string.Join(", ", payments.Select(payment => $"{payment.Player} {Pays(payment.Player)} {payment.Points} points")) + ".";

        private static string Pays(string player) => player == You ? "pay" : "pays";
    }
}
