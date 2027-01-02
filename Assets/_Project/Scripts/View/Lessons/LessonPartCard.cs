using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace Mahjong.View
{
    public sealed class LessonPartCard : MonoBehaviour
    {
        [SerializeField] private TMP_Text _title;
        [SerializeField] private List<LessonRow> _rows = new List<LessonRow>();

        internal void Configure(TMP_Text title, LessonRow firstRow)
        {
            _title = title;
            _rows = new List<LessonRow> { firstRow };
        }

        public void Show(LessonPart part, LessonProgress progress, Action<Lesson> onChosen)
        {
            _title.text = part.Title;
            while (_rows.Count < part.Lessons.Count) _rows.Add(Instantiate(_rows[0], transform));

            for (var index = 0; index < _rows.Count; index++)
            {
                var isUsed = index < part.Lessons.Count;
                _rows[index].gameObject.SetActive(isUsed);
                if (isUsed) _rows[index].Show(part.Lessons[index], progress.IsDone(part.Lessons[index].Id), onChosen);
            }
        }
    }
}
