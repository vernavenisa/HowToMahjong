using Mahjong.Model;
using UnityEngine;

namespace Mahjong.View
{
    [CreateAssetMenu(menuName = "Mahjong/Pacing")]
    public sealed class PacingSettings : ScriptableObject
    {
        [SerializeField, Tooltip("Relaxed suits new players. Changes apply right away, even while playing.")]
        private GameSpeed _speed = GameSpeed.Relaxed;
        [SerializeField] private SpeedPreset _relaxed = new SpeedPreset(2f, 1.6f);
        [SerializeField] private SpeedPreset _normal = new SpeedPreset(1f, 1f);
        [SerializeField] private SpeedPreset _quick = new SpeedPreset(0.5f, 0.7f);

        [Header("Seconds at normal speed")]
        [SerializeField, Min(0), Tooltip("How long opponents think before acting on their turn.")] private float _turnPause = 0.3f;
        [SerializeField] private EventTimings _timings = new EventTimings();

        public float TurnPause => _turnPause * Preset.PauseScale;

        private SpeedPreset Preset
        {
            get
            {
                switch (_speed)
                {
                    case GameSpeed.Relaxed: return _relaxed;
                    case GameSpeed.Quick: return _quick;
                    default: return _normal;
                }
            }
        }

        public EventBeats BeatsFor(GameEvent gameEvent, bool isOwn) =>
            _timings.For(gameEvent, isOwn).Scaled(Preset.PauseScale, Preset.MoveScale);
    }
}
