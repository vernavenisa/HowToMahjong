using UnityEngine;

namespace Mahjong.View
{
    // Lets the player choose a lesson, then hands over to the lesson itself.
    public sealed class LearnScreen : MonoBehaviour
    {
        [SerializeField] private CourseAsset _course;
        [SerializeField] private LessonList _list;
        [SerializeField] private LessonView _lesson;

        private LessonProgress _progress;

        internal void Configure(CourseAsset course, LessonList list, LessonView lesson)
        {
            _course = course;
            _list = list;
            _lesson = lesson;
        }

        private void Start()
        {
            _progress = new LessonProgress(new DevicePreferenceStore());
            ShowList();
        }

        private void ShowList() => _list.Show(_course.Parts, _progress, Open, () => AppScreens.Open(AppScreen.Start));

        private void Open(Lesson lesson)
        {
            _list.Hide();
            _lesson.Open(new LessonSession(lesson), isFinished =>
            {
                if (isFinished) _progress.MarkDone(lesson.Id);
                ShowList();
            });
        }
    }
}
