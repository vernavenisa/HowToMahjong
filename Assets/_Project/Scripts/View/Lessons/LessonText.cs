using Mahjong.Model;

namespace Mahjong.View
{
    // The words around lessons, apart from the lessons themselves.
    public static class LessonText
    {
        public const string Learn = "Learn to play";
        public const string LearnDetail = "Lessons and a guided hand";
        public const string Play = "Play a hand";
        public const string PlayDetail = "You against three opponents";
        public const string Start = "Start";
        public const string Again = "Again";
        public const string Done = "Done";
        public const string ComingSoon = "Coming soon";
        public const string Back = "Back";
        public const string Next = "Next";
        public const string Finish = "Finish";
        public const string Leave = "Leave lesson";

        public static string Wrong(TileKind kind, string prompt) => $"That's the {GameText.NameOf(kind)}. {prompt}";
        public static string Found(int count, int total, string prompt) => $"Found {count} of {total}. {prompt}";
        public static string Place(string title, int step, int count) => $"{title}   {step} of {count}";
        public static string TwoLines(string title, string detail) => $"{title}\n<size=65%>{detail}</size>";
    }
}
