using TMPro;
using UnityEngine;

namespace Mahjong.View
{
    // A tab that opens to show which faan the player has, is close to, could make or has lost.
    public sealed class FaanTray : MonoBehaviour
    {
        [SerializeField] private ActionButton _tab;
        [SerializeField] private GameObject _panel;
        [SerializeField] private ActionButton _hide;
        [SerializeField] private TMP_Text _progress;
        [SerializeField] private RectTransform _bar;
        [SerializeField] private FaanGroup[] _groups;
        [SerializeField] private ActionButton _rare;
        [SerializeField] private FaanNews _news;
        [SerializeField] private GlossaryCard _card;

        private FaanReport _report;
        private bool _isNewHand = true;
        private bool _showsRare;

        internal void Configure(
            ActionButton tab, GameObject panel, ActionButton hide, TMP_Text progress, RectTransform bar,
            FaanGroup[] groups, ActionButton rare, FaanNews news, GlossaryCard card)
        {
            _tab = tab;
            _panel = panel;
            _hide = hide;
            _progress = progress;
            _bar = bar;
            _groups = groups;
            _rare = rare;
            _news = news;
            _card = card;
        }

        // Replaces the last hand at once. The first report after this is not announced as news.
        public void StartHand(FaanReport empty)
        {
            _isNewHand = true;
            _news.Hide();
            _report = empty;
            Refresh();
        }

        public void Show(FaanReport report)
        {
            if (!_isNewHand) _news.Announce(report.EarnedSince(_report));
            _isNewHand = false;
            _report = report;
            Refresh();
        }

        private void SetOpen(bool isOpen)
        {
            _panel.SetActive(isOpen);
            Refresh();
        }

        private void Refresh()
        {
            var isOpen = _panel.activeSelf;
            _news.PlaceBeside((RectTransform)(isOpen ? _panel.transform : _tab.transform));
            if (isOpen) _tab.Hide();
            else _tab.Show(FaanText.Tab(_report.Faan, _report.Minimum), () => SetOpen(true));
            if (!isOpen) return;

            _hide.Show(FaanText.Hide, () => SetOpen(false));
            _progress.text = FaanText.Progress(_report.Faan, _report.Minimum);
            _bar.anchorMax = new Vector2(_report.Share, 1);
            foreach (var group in _groups) group.Show(_report.RowsFor(group.Status, _showsRare), id => _card.Show(_report.Explain(id)));
            _rare.Show(_showsRare ? FaanText.HideRare : FaanText.ShowRare, () =>
            {
                _showsRare = !_showsRare;
                Refresh();
            });
        }
    }
}
