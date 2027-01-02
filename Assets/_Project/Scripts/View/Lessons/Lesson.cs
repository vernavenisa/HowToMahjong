using System;
using System.Collections.Generic;
using UnityEngine;

namespace Mahjong.View
{
    [Serializable]
    public sealed class Lesson
    {
        [SerializeField, Tooltip("Used to remember that the lesson is done. Changing it forgets that.")] private string _id;
        [SerializeField] private string _title;
        [SerializeField] private LessonStep[] _steps;

        public string Id => _id;
        public string Title => _title;
        public IReadOnlyList<LessonStep> Steps => _steps;
        public bool IsReady => _steps.Length > 0;

        public Lesson(string id, string title, params LessonStep[] steps)
        {
            _id = id;
            _title = title;
            _steps = steps;
        }
    }
}
