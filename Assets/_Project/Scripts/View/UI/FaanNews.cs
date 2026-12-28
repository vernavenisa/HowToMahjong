using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

namespace Mahjong.View
{
    // A short message about newly earned faan. It fades by itself and never stops play.
    public sealed class FaanNews : MonoBehaviour
    {
        [SerializeField] private CanvasGroup _group;
        [SerializeField] private TMP_Text _text;
        [SerializeField, Min(0)] private float _showSeconds = 3.5f;
        [SerializeField, Min(0.01f)] private float _fadeSeconds = 0.5f;
        [SerializeField, Tooltip("Space between this and the tray or its tab.")] private float _gap = 6;

        private float _remaining;

        internal void Configure(CanvasGroup group, TMP_Text text)
        {
            _group = group;
            _text = text;
        }

        public void Announce(IReadOnlyList<(string Name, int Faan)> earned)
        {
            if (earned.Count == 0) return;

            _text.text = string.Join("\n", earned.Select(item => FaanText.Earned(item.Name, item.Faan)));
            _remaining = _showSeconds + _fadeSeconds;
            _group.alpha = 1;
            gameObject.SetActive(true);
        }

        public void PlaceBeside(RectTransform neighbor)
        {
            var area = (RectTransform)transform;
            area.anchoredPosition = new Vector2(neighbor.rect.width + _gap, area.anchoredPosition.y);
        }

        public void Hide() => gameObject.SetActive(false);

        private void Update()
        {
            _remaining -= Time.deltaTime;
            _group.alpha = Mathf.Clamp01(_remaining / _fadeSeconds);
            if (_remaining <= 0) Hide();
        }
    }
}
