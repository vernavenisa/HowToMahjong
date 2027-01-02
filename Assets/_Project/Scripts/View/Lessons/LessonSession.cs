using System;
using System.Collections.Generic;
using System.Linq;
using Mahjong.Model;

namespace Mahjong.View
{
    // Follows a player through one lesson and decides when each step is done.
    public sealed class LessonSession
    {
        private readonly HashSet<int> _found = new HashSet<int>();
        private HashSet<TileKind> _wanted;
        private int _index;

        public Lesson Lesson { get; }
        public LessonStep Step => Lesson.Steps[_index];
        public int StepNumber => _index + 1;
        public bool CanGoBack => _index > 0;
        public bool IsLastStep => StepNumber == Lesson.Steps.Count;
        public bool IsStepDone { get; private set; }

        // What to do, after any word on the last tap. Praise replaces it once the step is done.
        public string Message { get; private set; }
        public IReadOnlyList<IReadOnlyList<TileKind>> TileGroups { get; private set; }
        public IReadOnlyList<TileKind> Tiles { get; private set; }

        public LessonSession(Lesson lesson)
        {
            if (!lesson.IsReady) throw new ArgumentException("The lesson has no steps", nameof(lesson));

            Lesson = lesson;
            Open(0);
        }

        public LessonTap Tap(int tile)
        {
            if (IsStepDone || _found.Contains(tile)) return LessonTap.Ignored;

            switch (Step.Activity)
            {
                case LessonActivity.TurnOver:
                    Finish();
                    return LessonTap.Right;
                case LessonActivity.TapTiles:
                    return Check(tile);
                default:
                    return LessonTap.Ignored;
            }
        }

        public void TapHand()
        {
            if (Step.Activity == LessonActivity.TapHand) Finish();
        }

        // Moves on once the step is done. False means the lesson is over, or the step is not done yet.
        public bool Advance()
        {
            if (!IsStepDone || IsLastStep) return false;

            Open(_index + 1);
            return true;
        }

        public void GoBack()
        {
            if (CanGoBack) Open(_index - 1);
        }

        private LessonTap Check(int tile)
        {
            if (!_wanted.Contains(Tiles[tile]))
            {
                Message = LessonText.Wrong(Tiles[tile], Step.Prompt);
                return LessonTap.Wrong;
            }

            _found.Add(tile);
            var total = Tiles.Count(_wanted.Contains);
            if (_found.Count == total) Finish();
            else Message = LessonText.Found(_found.Count, total, Step.Prompt);
            return LessonTap.Right;
        }

        private void Open(int index)
        {
            _index = index;
            _found.Clear();
            _wanted = new HashSet<TileKind>(TileNotation.Parse(Step.Wanted).SelectMany(group => group));
            TileGroups = TileNotation.Parse(Step.Tiles);
            Tiles = TileGroups.SelectMany(group => group).ToArray();
            Message = Step.Prompt;
            IsStepDone = Step.Activity == LessonActivity.Read;
        }

        private void Finish()
        {
            IsStepDone = true;
            Message = Step.Praise;
        }
    }
}
