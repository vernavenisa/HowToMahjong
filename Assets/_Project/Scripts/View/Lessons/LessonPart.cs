using System;
using System.Collections.Generic;
using UnityEngine;

namespace Mahjong.View
{
    [Serializable]
    public sealed class LessonPart
    {
        [SerializeField] private string _title;
        [SerializeField] private Lesson[] _lessons;

        public string Title => _title;
        public IReadOnlyList<Lesson> Lessons => _lessons;

        public LessonPart(string title, params Lesson[] lessons)
        {
            _title = title;
            _lessons = lessons;
        }
    }
}
