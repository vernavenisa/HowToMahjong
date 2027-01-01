using UnityEngine;

namespace Mahjong.View
{
    public sealed class StartScreen : MonoBehaviour
    {
        [SerializeField] private ActionButton _learn;
        [SerializeField] private ActionButton _play;
        [SerializeField] private SettingsMenu _settings;
        [SerializeField] private PacingSettings _pacing;
        [SerializeField] private TableView _table;

        internal void Configure(ActionButton learn, ActionButton play, SettingsMenu settings, PacingSettings pacing, TableView table)
        {
            _learn = learn;
            _play = play;
            _settings = settings;
            _pacing = pacing;
            _table = table;
        }

        private void Start()
        {
            _learn.Show(LessonText.TwoLines(LessonText.Learn, LessonText.LearnDetail), () => AppScreens.Open(AppScreen.Learn));
            _play.Show(LessonText.TwoLines(LessonText.Play, LessonText.PlayDetail), () => AppScreens.Open(AppScreen.Game));
            _table.Show(LessonTables.For(LessonTable.Discards), 0);

            var preferences = Preferences.ForThisDevice(_pacing.DefaultSpeed);
            preferences.Changed += () => _table.ShowLabels = preferences.ShowTileLabels;
            _table.ShowLabels = preferences.ShowTileLabels;
            _settings.Bind(preferences);
        }
    }
}
