using System.Collections.Generic;
using System.Linq;

namespace Mahjong.View
{
    // What each scoring pattern is called and what it means, in the order players should see them.
    public sealed class PatternGuide
    {
        private readonly Dictionary<string, PatternEntry> _entries;
        private readonly Dictionary<string, int> _order;

        public PatternGuide(IReadOnlyList<PatternEntry> entries)
        {
            _entries = entries.ToDictionary(entry => entry.Id);
            _order = entries.Select((entry, index) => (entry.Id, index)).ToDictionary(pair => pair.Id, pair => pair.index);
        }

        public string NameOf(string id) => _entries.TryGetValue(id, out var entry) ? entry.Name : id;
        public string MeaningOf(string id) => _entries.TryGetValue(id, out var entry) ? entry.Meaning : string.Empty;
        public string ExampleOf(string id) => _entries.TryGetValue(id, out var entry) ? entry.Example ?? string.Empty : string.Empty;
        public bool IsRare(string id) => _entries.TryGetValue(id, out var entry) && entry.IsRare;
        public int OrderOf(string id) => _order.TryGetValue(id, out var order) ? order : int.MaxValue;
    }
}
