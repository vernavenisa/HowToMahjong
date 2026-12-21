using UnityEngine;

namespace Mahjong.View
{
    // Keeps its contents clear of notches and rounded corners.
    [RequireComponent(typeof(RectTransform))]
    public sealed class SafeArea : MonoBehaviour
    {
        private Rect _applied;

        private void Update()
        {
            if (Screen.safeArea == _applied || Screen.width == 0 || Screen.height == 0) return;

            _applied = Screen.safeArea;
            var screen = new Vector2(Screen.width, Screen.height);
            var area = (RectTransform)transform;
            area.anchorMin = _applied.min / screen;
            area.anchorMax = _applied.max / screen;
            area.offsetMin = Vector2.zero;
            area.offsetMax = Vector2.zero;
        }
    }
}
