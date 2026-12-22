using UnityEngine;

namespace Mahjong.View
{
    // The table and interface are laid out for a landscape phone. Squarer screens show the same picture with room above and below.
    public static class PhoneFrame
    {
        public static readonly Vector2 Size = new Vector2(844, 390);

        private static float Aspect => Size.x / Size.y;

        public static float VerticalViewFor(float aspect, float phoneView)
        {
            var phoneSlope = Mathf.Tan(phoneView * Mathf.Deg2Rad / 2);
            return 2 * Mathf.Atan(phoneSlope * Mathf.Max(1, Aspect / aspect)) * Mathf.Rad2Deg;
        }

        // Only side insets matter: nothing in the interface touches the top or bottom edge.
        public static Rect AnchorsFor(Vector2 screen, Rect safeArea)
        {
            var height = Mathf.Min(1, screen.x / screen.y / Aspect);
            return Rect.MinMaxRect(safeArea.xMin / screen.x, (1 - height) / 2, safeArea.xMax / screen.x, (1 + height) / 2);
        }
    }
}
