using UnityEngine;

namespace Mahjong.View
{
    [CreateAssetMenu(menuName = "Mahjong/Table Settings")]
    public sealed class TableSettings : ScriptableObject
    {
        [SerializeField] private TableMeasurements _measurements = new TableMeasurements();

        [Header("Camera")]
        [SerializeField] private Vector3 _cameraPosition = new Vector3(0, 25, -13);
        [SerializeField] private float _cameraPitch = 66;
        [SerializeField, Tooltip("Vertical view angle on phones. Squarer screens widen it to keep the whole table in sight.")]
        private float _verticalView = 36;

        public TableMeasurements Measurements => _measurements;
        public Vector3 CameraPosition => _cameraPosition;
        public float CameraPitch => _cameraPitch;

        public float VerticalViewFor(float aspect) => PhoneFrame.VerticalViewFor(aspect, _verticalView);
    }
}
