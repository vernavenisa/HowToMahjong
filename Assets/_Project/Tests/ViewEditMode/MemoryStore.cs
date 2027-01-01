using System.Collections.Generic;

namespace Mahjong.View.Tests
{
    internal sealed class MemoryStore : IPreferenceStore
    {
        private readonly Dictionary<string, float> _values = new Dictionary<string, float>();

        public bool IsSaved { get; private set; }

        public float Get(string key, float fallback) => _values.TryGetValue(key, out var value) ? value : fallback;
        public void Set(string key, float value) => _values[key] = value;
        public void Save() => IsSaved = true;
    }
}
