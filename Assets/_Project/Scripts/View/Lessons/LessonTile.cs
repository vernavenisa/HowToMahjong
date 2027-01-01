using System;
using UnityEngine;
using UnityEngine.UI;

namespace Mahjong.View
{
    // One large tile that can be tapped, marked and turned over.
    public sealed class LessonTile : MonoBehaviour
    {
        [SerializeField] private Button _button;
        [SerializeField] private RawImage _face;
        [SerializeField] private Image _back;
        [SerializeField] private Color _right = new Color(0.72f, 0.92f, 0.55f);
        [SerializeField] private Color _wrong = new Color(1f, 0.68f, 0.62f);
        [SerializeField, Min(0.01f)] private float _turnSeconds = 0.35f;
        [SerializeField, Min(0.01f), Tooltip("How long a wrong tap stays marked.")] private float _wrongSeconds = 0.8f;

        private float _turned = 1;
        private float _wrongLeft;

        internal void Configure(Button button, RawImage face, Image back)
        {
            _button = button;
            _face = face;
            _back = back;
        }

        public void Show(Texture sheet, Rect face, float left, Vector2 size, bool isFaceDown, Action onTapped)
        {
            var area = (RectTransform)transform;
            area.anchoredPosition = new Vector2(left + size.x / 2, 0);
            area.sizeDelta = size;
            area.localScale = Vector3.one;
            _face.texture = sheet;
            _face.uvRect = face;
            _face.color = Color.white;
            _back.enabled = isFaceDown;
            _turned = 1;
            _wrongLeft = 0;
            _button.onClick.RemoveAllListeners();
            _button.onClick.AddListener(() => onTapped());
            gameObject.SetActive(true);
        }

        public void Mark(LessonTap tap)
        {
            if (_back.enabled)
            {
                _turned = 0;
                return;
            }

            _face.color = tap == LessonTap.Right ? _right : _wrong;
            _wrongLeft = tap == LessonTap.Wrong ? _wrongSeconds : 0;
        }

        private void Update()
        {
            if (_turned < 1) Turn();
            if (_wrongLeft <= 0) return;

            _wrongLeft -= Time.deltaTime;
            if (_wrongLeft <= 0) _face.color = Color.white;
        }

        // The tile narrows to its edge, then widens showing its face.
        private void Turn()
        {
            const float half = 0.5f;
            _turned = Mathf.Min(1, _turned + Time.deltaTime / _turnSeconds);
            if (_turned >= half) _back.enabled = false;
            transform.localScale = new Vector3(Mathf.Abs(1 - 2 * _turned), 1, 1);
        }
    }
}
