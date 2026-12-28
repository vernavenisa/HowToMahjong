using System.Linq;
using TMPro;
using UnityEngine;

namespace Mahjong.View
{
    // Explains one mahjong word or faan. Play pauses while it is open.
    [RequireComponent(typeof(PausesPlay))]
    public sealed class GlossaryCard : MonoBehaviour
    {
        [SerializeField] private GlossaryAsset _asset;
        [SerializeField] private TMP_Text _title;
        [SerializeField] private TileRow _example;
        [SerializeField] private TMP_Text _meaning;
        [SerializeField] private TappableText _meaningLinks;
        [SerializeField] private ActionButton _close;

        private Glossary _glossary;

        public Glossary Glossary => _glossary ??= _asset.ToGlossary();
        public bool ShowLabels { get; set; } = true;

        internal void Configure(
            GlossaryAsset asset, TMP_Text title, TileRow example, TMP_Text meaning, TappableText meaningLinks, ActionButton close)
        {
            _asset = asset;
            _title = title;
            _example = example;
            _meaning = meaning;
            _meaningLinks = meaningLinks;
            _close = close;
        }

        public void Show(string id) => Show(Glossary[id]);

        public void Show(GlossaryEntry entry)
        {
            gameObject.SetActive(true);
            _title.text = entry.Title;
            _meaningLinks.ExceptId = entry.Id;
            _meaning.text = entry.Meaning;
            _example.Show(TileNotation.Parse(entry.Example).Select(kinds => new TileGroup(string.Empty, kinds)).ToArray(), ShowLabels);
            _close.Show(GameText.GotIt, () => gameObject.SetActive(false));
        }
    }
}
