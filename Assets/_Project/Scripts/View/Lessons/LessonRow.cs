using System;
using TMPro;
using UnityEngine;

namespace Mahjong.View
{
    public sealed class LessonRow : MonoBehaviour
    {
        [SerializeField] private TMP_Text _title;
        [SerializeField] private TMP_Text _status;
        [SerializeField] private ActionButton _start;
        [SerializeField, Tooltip("Space between the status and the button.")] private float _gap = 10;
        [SerializeField] private Color _ready = new Color(0.98f, 0.95f, 0.88f);
        [SerializeField] private Color _notReady = new Color(0.60f, 0.65f, 0.70f);

        internal void Configure(TMP_Text title, TMP_Text status, ActionButton start)
        {
            _title = title;
            _status = status;
            _start = start;
        }

        public void Show(Lesson lesson, bool isDone, Action<Lesson> onChosen)
        {
            _title.text = lesson.Title;
            _title.color = lesson.IsReady ? _ready : _notReady;
            _status.color = _title.color;
            _status.text = StatusOf(lesson, isDone);
            var buttonWidth = ((RectTransform)_start.transform).rect.width;
            _status.rectTransform.anchoredPosition = lesson.IsReady ? Vector2.left * (buttonWidth + _gap) : Vector2.zero;

            if (lesson.IsReady) _start.Show(isDone ? LessonText.Again : LessonText.Start, () => onChosen(lesson));
            else _start.Hide();
        }

        private static string StatusOf(Lesson lesson, bool isDone)
        {
            if (!lesson.IsReady) return LessonText.ComingSoon;
            return isDone ? LessonText.Done : string.Empty;
        }
    }
}
