namespace Mahjong.AI
{
    public readonly struct Reason
    {
        public string Id { get; }
        public string Subject { get; }
        public int Value { get; }

        public Reason(string id, int value = 0, string subject = null)
        {
            Id = id;
            Value = value;
            Subject = subject;
        }
    }
}
