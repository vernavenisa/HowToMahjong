using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Mahjong.View
{
    // Marks mahjong words in a text and explains them when tapped. Taps elsewhere pass through.
    [RequireComponent(typeof(TMP_Text))]
    public sealed class TappableText : MonoBehaviour, ITextPreprocessor, IPointerClickHandler, ICanvasRaycastFilter
    {
        private static readonly Vector2[] Nearby = { Vector2.zero, Vector2.up, Vector2.down, Vector2.left, Vector2.right };

        [SerializeField] private TMP_Text _text;
        [SerializeField] private GlossaryCard _card;
        [SerializeField] private Color _color = new Color(0.96f, 0.80f, 0.45f);
        [SerializeField, Min(0), Tooltip("How far from a word a tap still counts, in points.")] private float _reach = 10;

        private string _exceptId;

        // The term being explained, which should not link to itself.
        public string ExceptId
        {
            set
            {
                _exceptId = value;
                _text.SetAllDirty();
            }
        }

        internal void Configure(TMP_Text text, GlossaryCard card)
        {
            _text = text;
            _card = card;
            _text.raycastTarget = true;
        }

        private void Awake() => _text.textPreprocessor = this;

        public string PreprocessText(string text) => _card.Glossary.Mark(text, $"#{ColorUtility.ToHtmlStringRGB(_color)}", _exceptId);

        public void OnPointerClick(PointerEventData eventData)
        {
            var link = LinkAt(eventData.position);
            if (link >= 0) _card.Show(_text.textInfo.linkInfo[link].GetLinkID());
        }

        public bool IsRaycastLocationValid(Vector2 screenPoint, Camera eventCamera) => LinkAt(screenPoint) >= 0;

        private int LinkAt(Vector2 screenPoint)
        {
            const int none = -1;
            if (string.IsNullOrEmpty(_text.text) || _text.textInfo.linkCount == 0) return none;

            var reach = _reach * _text.canvas.scaleFactor;
            foreach (var direction in Nearby)
            {
                var link = TMP_TextUtilities.FindIntersectingLink(_text, screenPoint + direction * reach, null);
                if (link != none) return link;
            }

            return none;
        }
    }
}
