using System;
using System.Collections.Generic;
using UnityEngine;

namespace Mahjong.View
{
    [Serializable]
    public sealed class GlossaryEntry
    {
        [SerializeField] private string _id;
        [SerializeField] private string _title;
        [SerializeField, TextArea] private string _meaning;
        [SerializeField, Tooltip("Example tiles, such as \"345d EEE\". Suits are d, b and c. Winds are E, S, W, N. Dragons are R, G, P. Flowers are f, seasons are s.")]
        private string _example;
        [SerializeField, Tooltip("Every form of the word that can be tapped.")] private string[] _words;

        public string Id => _id;
        public string Title => _title;
        public string Meaning => _meaning;
        public string Example => _example;
        public IReadOnlyList<string> Words => _words;

        public GlossaryEntry(string id, string title, string meaning, string example, params string[] words)
        {
            _id = id;
            _title = title;
            _meaning = meaning;
            _example = example;
            _words = words;
        }
    }
}
