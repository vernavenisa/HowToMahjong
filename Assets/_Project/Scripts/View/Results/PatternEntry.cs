using System;
using UnityEngine;

namespace Mahjong.View
{
    [Serializable]
    public sealed class PatternEntry
    {
        [field: SerializeField] public string Id { get; private set; }
        [field: SerializeField] public string Name { get; private set; }
        [field: SerializeField] public string Meaning { get; private set; }

        public PatternEntry(string id, string name, string meaning)
        {
            Id = id;
            Name = name;
            Meaning = meaning;
        }
    }
}
