namespace Mahjong.View
{
    // One faan in the tray.
    public sealed class FaanRow
    {
        public string Id { get; }
        public string Name { get; }
        public string Worth { get; }
        public string Note { get; }

        public FaanRow(string id, string name, string worth, string note)
        {
            Id = id;
            Name = name;
            Worth = worth;
            Note = note;
        }
    }
}
