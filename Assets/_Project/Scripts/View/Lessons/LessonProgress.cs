namespace Mahjong.View
{
    // Remembers which lessons are finished.
    public sealed class LessonProgress
    {
        private const string KeyPrefix = "lesson-done/";
        private const float Done = 1;

        private readonly IPreferenceStore _store;

        public LessonProgress(IPreferenceStore store)
        {
            _store = store;
        }

        public bool IsDone(string lessonId) => _store.Get(KeyPrefix + lessonId, 0) >= Done;

        public void MarkDone(string lessonId)
        {
            _store.Set(KeyPrefix + lessonId, Done);
            _store.Save();
        }
    }
}
