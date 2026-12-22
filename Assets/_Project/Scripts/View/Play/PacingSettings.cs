using Mahjong.Model;
using UnityEngine;

namespace Mahjong.View
{
    [CreateAssetMenu(menuName = "Mahjong/Pacing")]
    public sealed class PacingSettings : ScriptableObject
    {
        [Header("The two ends of the speed slider")]
        [SerializeField] private SpeedPreset _slowest = new SpeedPreset(3f, 2f);
        [SerializeField] private SpeedPreset _fastest = new SpeedPreset(0.4f, 0.6f);
        [SerializeField, Range(0, 1), Tooltip("Where the slider starts for a new player.")] private float _defaultSpeed = 0.2f;

        [Header("Seconds, before speed is applied")]
        [SerializeField, Min(0), Tooltip("How long opponents think before acting on their turn.")] private float _turnPause = 0.3f;
        [SerializeField] private EventTimings _timings = new EventTimings();

        public float DefaultSpeed => _defaultSpeed;

        public float TurnPauseAt(float speed) => _turnPause * ScaleAt(speed).PauseScale;

        public EventBeats BeatsFor(GameEvent gameEvent, bool isOwn, float speed)
        {
            var scale = ScaleAt(speed);
            return _timings.For(gameEvent, isOwn).Scaled(scale.PauseScale, scale.MoveScale);
        }

        private SpeedPreset ScaleAt(float speed) => _slowest.BlendedWith(_fastest, speed);
    }
}
