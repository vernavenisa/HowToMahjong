using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Mahjong.View
{
    [CreateAssetMenu(menuName = "Mahjong/Pattern Guide")]
    public sealed class PatternGuideAsset : ScriptableObject
    {
        [SerializeField] private PatternEntry[] _entries;

        internal void Configure(IEnumerable<PatternEntry> entries) => _entries = entries.ToArray();

        public PatternGuide ToGuide() => new PatternGuide(_entries);
    }
}
