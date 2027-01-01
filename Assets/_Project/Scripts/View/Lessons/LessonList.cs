using System;
using System.Collections.Generic;
using UnityEngine;

namespace Mahjong.View
{
    public sealed class LessonList : MonoBehaviour
    {
        [SerializeField, Tooltip("Parts fill these columns in order.")] private Transform[] _columns;
        [SerializeField] private List<LessonPartCard> _cards = new List<LessonPartCard>();
        [SerializeField] private ActionButton _back;

        internal void Configure(Transform[] columns, LessonPartCard firstCard, ActionButton back)
        {
            _columns = columns;
            _cards = new List<LessonPartCard> { firstCard };
            _back = back;
        }

        public void Show(IReadOnlyList<LessonPart> parts, LessonProgress progress, Action<Lesson> onChosen, Action onBack)
        {
            gameObject.SetActive(true);
            _back.Show(LessonText.Back, onBack);

            while (_cards.Count < parts.Count) _cards.Add(Instantiate(_cards[0], transform));

            var perColumn = (parts.Count + _columns.Length - 1) / _columns.Length;
            for (var index = 0; index < parts.Count; index++)
            {
                _cards[index].transform.SetParent(_columns[index / perColumn], false);
                _cards[index].Show(parts[index], progress, onChosen);
            }
        }

        public void Hide() => gameObject.SetActive(false);
    }
}
