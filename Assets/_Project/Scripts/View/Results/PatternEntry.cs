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
        [field: SerializeField, Tooltip("Example tiles, written like the glossary's.")] public string Example { get; private set; }
        [field: SerializeField, Tooltip("Folded away in the faan tray until it is close.")] public bool IsRare { get; private set; }

        public PatternEntry(string id, string name, string meaning, string example = "", bool isRare = false)
        {
            Id = id;
            Name = name;
            Meaning = meaning;
            Example = example;
            IsRare = isRare;
        }
    }
}
