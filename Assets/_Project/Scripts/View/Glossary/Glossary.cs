using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace Mahjong.View
{
    // Finds mahjong words in text and turns them into links to their explanations.
    public sealed class Glossary
    {
        private const string WordGroup = "word";

        private readonly Dictionary<string, GlossaryEntry> _entries;
        private readonly Dictionary<string, string> _idsByWord;
        private readonly Regex _pattern;

        public Glossary(IReadOnlyList<GlossaryEntry> entries)
        {
            _entries = entries.ToDictionary(entry => entry.Id);
            _idsByWord = entries
                .SelectMany(entry => entry.Words, (entry, word) => (entry.Id, word))
                .ToDictionary(pair => pair.word, pair => pair.Id, StringComparer.OrdinalIgnoreCase);

            var words = _idsByWord.Keys.OrderByDescending(word => word.Length).Select(Regex.Escape);
            _pattern = new Regex($@"<[^>]*>|\b(?<{WordGroup}>{string.Join("|", words)})\b", RegexOptions.IgnoreCase);
        }

        public GlossaryEntry this[string id] => _entries[id];

        public string Mark(string text, string color, string exceptId = null)
        {
            if (string.IsNullOrEmpty(text)) return text;

            var marked = new HashSet<string> { exceptId };
            return _pattern.Replace(text, match =>
            {
                var word = match.Groups[WordGroup];
                return word.Success && marked.Add(_idsByWord[word.Value])
                    ? $"<link=\"{_idsByWord[word.Value]}\"><color={color}><u>{word.Value}</u></color></link>"
                    : match.Value;
            });
        }
    }
}
