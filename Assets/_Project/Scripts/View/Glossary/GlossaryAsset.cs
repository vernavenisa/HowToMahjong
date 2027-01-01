using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Mahjong.View
{
    [CreateAssetMenu(menuName = "Mahjong/Glossary")]
    public sealed class GlossaryAsset : ScriptableObject
    {
        [SerializeField] private GlossaryEntry[] _entries;

        internal void Configure(IEnumerable<GlossaryEntry> entries) => _entries = entries.ToArray();

        public Glossary ToGlossary() => new Glossary(_entries);
    }
}
