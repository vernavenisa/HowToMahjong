using System;
using UnityEngine;

namespace Mahjong.View
{
    [Serializable]
    public sealed class SpeedPreset
    {
        private const float Smallest = 0.05f;

        [SerializeField, Min(Smallest), Tooltip("Multiplies every pause.")] private float _pauseScale;
        [SerializeField, Min(Smallest), Tooltip("Multiplies how long tiles take to move.")] private float _moveScale;

        public float PauseScale => _pauseScale;
        public float MoveScale => _moveScale;

        public SpeedPreset(float pauseScale, float moveScale)
        {
            _pauseScale = pauseScale;
            _moveScale = moveScale;
        }

        // Equal steps feel equally faster, because each multiplies the last.
        public SpeedPreset BlendedWith(SpeedPreset other, float share) =>
            new SpeedPreset(Blend(_pauseScale, other._pauseScale, share), Blend(_moveScale, other._moveScale, share));

        private static float Blend(float from, float to, float share) => from * Mathf.Pow(to / from, share);
    }
}
