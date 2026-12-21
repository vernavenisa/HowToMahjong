namespace Mahjong.Model
{
    public sealed class SkippedPattern
    {
        public string Id { get; }
        public string IncludedIn { get; }

        public SkippedPattern(string id, string includedIn)
        {
            Id = id;
            IncludedIn = includedIn;
        }
    }
}
