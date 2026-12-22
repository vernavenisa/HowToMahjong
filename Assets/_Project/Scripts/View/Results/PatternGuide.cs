using System.Collections.Generic;
using System.Linq;

namespace Mahjong.View
{
    // What each scoring pattern is called and what it means.
    public sealed class PatternGuide
    {
        private readonly Dictionary<string, PatternEntry> _entries;

        public PatternGuide(IEnumerable<PatternEntry> entries)
        {
            _entries = entries.ToDictionary(entry => entry.Id);
        }

        public string NameOf(string id) => _entries.TryGetValue(id, out var entry) ? entry.Name : id;
        public string MeaningOf(string id) => _entries.TryGetValue(id, out var entry) ? entry.Meaning : string.Empty;
    }
}
