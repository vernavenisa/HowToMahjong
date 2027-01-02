using System;
using System.Linq;
using Mahjong.Model;
using TMPro;
using UnityEngine;

namespace Mahjong.View
{
    // Shows one lesson, a step at a time.
    public sealed class LessonView : MonoBehaviour
    {
        [SerializeField] private TableView _table;
        [SerializeField] private TMP_Text _place;
        [SerializeField] private TMP_Text _text;
        [SerializeField] private TMP_Text _prompt;
        [SerializeField] private LessonTiles _tiles;
        [SerializeField] private ActionButton _back;
        [SerializeField] private ActionButton _next;
        [SerializeField] private ActionButton _leave;
        [SerializeField, Min(0), Tooltip("Seconds tiles take to reach their places on the table.")] private float _moveSeconds = 0.5f;

        private LessonSession _session;
        private Action<bool> _onClosed;
        private LessonTable _shownTable;

        internal void Configure(
            TableView table, TMP_Text place, TMP_Text text, TMP_Text prompt, LessonTiles tiles,
            ActionButton back, ActionButton next, ActionButton leave)
        {
            _table = table;
            _place = place;
            _text = text;
            _prompt = prompt;
            _tiles = tiles;
            _back = back;
            _next = next;
            _leave = leave;
        }

        private void Awake() => _table.TileClicked += OnTableTileTapped;

        private void OnDestroy()
        {
            if (_table != null) _table.TileClicked -= OnTableTileTapped;
        }

        public void Open(LessonSession session, Action<bool> onClosed)
        {
            _session = session;
            _onClosed = onClosed;
            _shownTable = LessonTable.Empty;
            gameObject.SetActive(true);
            _leave.Show(LessonText.Leave, () => Close(false));
            ShowStep();
        }

        private void ShowStep()
        {
            var step = _session.Step;
            _place.text = LessonText.Place(_session.Lesson.Title, _session.StepNumber, _session.Lesson.Steps.Count);
            _text.text = step.Text;
            var isHidden = step.Activity == LessonActivity.TurnOver;
            _tiles.Show(_session.TileGroups, isHidden, isHidden || step.Activity == LessonActivity.TapTiles, OnTileTapped);
            ShowTable(step);

            if (_session.CanGoBack) _back.Show(LessonText.Back, GoBack);
            else _back.Hide();
            ShowProgress();
        }

        private void ShowTable(LessonStep step)
        {
            if (step.Table != _shownTable)
            {
                if (step.Table == LessonTable.Empty) _table.Clear();
                else _table.Show(LessonTables.For(step.Table), _moveSeconds);
                _shownTable = step.Table;
            }

            var canTapHand = step.Activity == LessonActivity.TapHand && !_session.IsStepDone;
            _table.SetChoosable(canTapHand ? LessonTables.HandOf(step.Table) : Array.Empty<Tile>());
        }

        private void ShowProgress()
        {
            _prompt.text = _session.Message;
            _prompt.gameObject.SetActive(_session.Message.Length > 0);
            if (_session.IsStepDone) _tiles.StopTaps();

            if (!_session.IsStepDone) _next.Hide();
            else if (_session.IsLastStep) _next.Show(LessonText.Finish, () => Close(true));
            else _next.Show(LessonText.Next, GoOn);
        }

        private void GoOn()
        {
            if (_session.Advance()) ShowStep();
        }

        private void GoBack()
        {
            _session.GoBack();
            ShowStep();
        }

        private void OnTileTapped(int tile)
        {
            var result = _session.Tap(tile);
            if (result == LessonTap.Ignored) return;

            if (_session.Step.Activity == LessonActivity.TurnOver) _tiles.TurnOver();
            else _tiles.Mark(tile, result);
            ShowProgress();
        }

        private void OnTableTileTapped(Tile tile)
        {
            if (_session == null) return;

            _session.TapHand();
            ShowTable(_session.Step);
            ShowProgress();
        }

        private void Close(bool isFinished)
        {
            _session = null;
            _table.Clear();
            _tiles.Clear();
            gameObject.SetActive(false);
            _onClosed(isFinished);
        }
    }
}
