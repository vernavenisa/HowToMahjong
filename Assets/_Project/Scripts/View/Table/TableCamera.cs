using UnityEngine;

namespace Mahjong.View
{
    [ExecuteAlways, RequireComponent(typeof(Camera))]
    public sealed class TableCamera : MonoBehaviour
    {
        [SerializeField] private Camera _camera;
        [SerializeField] private TableSettings _settings;

        internal void Configure(Camera tableCamera, TableSettings settings)
        {
            _camera = tableCamera;
            _settings = settings;
        }

        private void LateUpdate()
        {
            if (_camera == null || _settings == null) return;

            transform.SetPositionAndRotation(_settings.CameraPosition, Quaternion.Euler(_settings.CameraPitch, 0, 0));
            _camera.fieldOfView = _settings.VerticalViewFor(_camera.aspect);
        }
    }
}
