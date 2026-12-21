namespace Mahjong.Model
{
    public sealed class ScoredPattern
    {
        public string Id { get; }
        public int Value { get; }

        public ScoredPattern(string id, int value)
        {
            Id = id;
            Value = value;
        }
    }
}
