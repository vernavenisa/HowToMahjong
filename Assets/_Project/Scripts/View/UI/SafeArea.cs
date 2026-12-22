using UnityEngine;

namespace Mahjong.View
{
    // Keeps its contents clear of notches and in line with the table on every screen shape.
    [RequireComponent(typeof(RectTransform))]
    public sealed class SafeArea : MonoBehaviour
    {
        private Rect _safeArea;
        private Vector2 _screen;

        private void OnEnable() => Fit();

        private void Update() => Fit();

        private void Fit()
        {
            var screen = new Vector2(Screen.width, Screen.height);
            if (screen.x <= 0 || screen.y <= 0 || (Screen.safeArea == _safeArea && screen == _screen)) return;

            _safeArea = Screen.safeArea;
            _screen = screen;

            var anchors = PhoneFrame.AnchorsFor(_screen, _safeArea);
            var area = (RectTransform)transform;
            area.anchorMin = anchors.min;
            area.anchorMax = anchors.max;
            area.offsetMin = Vector2.zero;
            area.offsetMax = Vector2.zero;
        }
    }
}
