using System.Collections.Generic;
using System.Linq;

namespace Mahjong.View
{
    // Rows of text for the score tables.
    public static class Standings
    {
        private static readonly string[] Places = { "1st", "2nd", "3rd", "4th" };
        private static readonly string[] HandHeadings = { string.Empty, "Hand", "Score" };

        public static IReadOnlyList<string[]> AfterHand(IReadOnlyList<string> names, IReadOnlyList<int> changes, IReadOnlyList<int> scores) =>
            names.Select((name, seat) => new[] { name, GameText.Signed(changes[seat]), scores[seat].ToString() })
                .Prepend(HandHeadings)
                .ToArray();

        public static IReadOnlyList<string[]> Final(IReadOnlyList<string> names, IReadOnlyList<int> scores) =>
            Enumerable.Range(0, names.Count)
                .OrderByDescending(seat => scores[seat])
                .Select(seat => new[] { PlaceOf(seat, scores), names[seat], scores[seat].ToString() })
                .ToArray();

        public static string TitleFor(int seat, IReadOnlyList<int> scores)
        {
            var place = PlaceOf(seat, scores);
            if (scores.Count(score => score == scores[seat]) > 1) return GameText.Tied(place);
            return place == Places[0] ? GameText.WonMatch : GameText.Finished(place);
        }

        private static string PlaceOf(int seat, IReadOnlyList<int> scores) => Places[scores.Count(score => score > scores[seat])];
    }
}
