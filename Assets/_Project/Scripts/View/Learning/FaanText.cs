using System.Collections.Generic;
using System.Linq;
using Mahjong.AI.HongKong;
using Mahjong.Model.HongKong;

namespace Mahjong.View
{
    // The words used about faan while a hand is being played.
    public static class FaanText
    {
        public const string Title = "Faan";
        public const string Have = "You have it";
        public const string Close = "Almost there";
        public const string Possible = "Still possible";
        public const string Impossible = "Can't get it this hand";
        public const string ShowRare = "Show rare hands";
        public const string HideRare = "Hide rare hands";
        public const string Hide = "Hide";

        public static string Progress(int faan, int minimum) => $"{faan} of {minimum} faan to win";
        public static string Tab(int faan, int minimum) => $"{Title}\n{faan} of {minimum}";
        public static string Earned(string name, int faan) => $"New: {name}, +{faan} faan";
        // Lists the first few and counts the rest.
        public static string News(IReadOnlyList<(string Name, int Faan)> earned)
        {
            const int mostListed = 2;
            var lines = earned.Take(mostListed).Select(item => Earned(item.Name, item.Faan));
            if (earned.Count > mostListed) lines = lines.Append($"and {earned.Count - mostListed} more");
            return string.Join("\n", lines);
        }

        public static string WorthOf(int faan) => $"Worth {GameText.Faan(faan)}.";

        public static string CompleteButShort(int faan, int minimum) =>
            $"Your hand is complete, but it's only worth {GameText.Faan(faan)}. You need {minimum} to win.";

        public static string InThisHand(PatternProgress pattern)
        {
            var note = NoteOn(pattern);
            switch (pattern.Status)
            {
                case PatternStatus.Have: return note.Length > 0 ? $"You have it. {note}." : "You have it.";
                case PatternStatus.Impossible: return $"You can't get it this hand: {char.ToLowerInvariant(note[0])}{note.Substring(1)}.";
                default: return note.Length > 0 ? $"{note}." : string.Empty;
            }
        }

        public static string NoteOn(PatternProgress pattern)
        {
            switch (pattern.Note)
            {
                case PatternNote.PartOfAnother: return "Already counted in a bigger one";
                case PatternNote.TilesNeeded: return $"Need {pattern.TilesNeeded} more {(pattern.TilesNeeded == 1 ? "tile" : "tiles")} to win with it";
                case PatternNote.KindNeeded: return $"Need {pattern.TilesNeeded} more {GameText.NameOf(pattern.Kind.Value)}{(pattern.TilesNeeded == 1 ? string.Empty : "s")}";
                case PatternNote.LostByCalling: return "As long as you don't call a set";
                case PatternNote.LostByFlower: return "Until you draw a flower or season";
                case PatternNote.DrawTheFlower: return $"If you draw {GameText.NameOf(pattern.Kind.Value)}";
                case PatternNote.MoreFlowers: return $"Need {pattern.TilesNeeded} more";
                case PatternNote.DependsOnTheWin: return HowToWin(pattern.Id);
                case PatternNote.CalledASet: return "You called a set";
                case PatternNote.HasChow: return "You have a chow on the table";
                case PatternNote.HasPung: return "You have a pung or kong on the table";
                case PatternNote.HasOtherSet: return "Your sets on the table don't fit";
                case PatternNote.HasAnySet: return "You have a set on the table";
                case PatternNote.TilesGone: return "Too many of the tiles are gone";
                case PatternNote.DrewFlower: return "You drew a flower or season";
                case PatternNote.TakenByAnother: return "Another player has the tile";
                case PatternNote.TooLate: return "Only at the very start of a hand";
                default: return string.Empty;
            }
        }

        private static string HowToWin(string id)
        {
            switch (id)
            {
                case HongKongPatterns.SelfDraw: return "If you draw the winning tile yourself";
                case HongKongPatterns.LastTile: return "If you win after the last tile is drawn";
                case HongKongPatterns.RobbingKong: return "If you win with a tile added to a kong";
                case HongKongPatterns.KongReplacement: return "If you win with the extra tile from a kong";
                case HongKongPatterns.DoubleKongReplacement: return "If you win right after two kongs in a row";
                case HongKongPatterns.HeavenlyHand: return "If your first hand is already complete";
                default: return "If you win with the first discard";
            }
        }
    }
}
