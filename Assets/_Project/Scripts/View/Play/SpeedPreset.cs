using System;
using UnityEngine;

namespace Mahjong.View
{
    [Serializable]
    public sealed class SpeedPreset
    {
        [SerializeField, Min(0), Tooltip("Multiplies every pause.")] private float _pauseScale;
        [SerializeField, Min(0), Tooltip("Multiplies how long tiles take to move.")] private float _moveScale;

        public float PauseScale => _pauseScale;
        public float MoveScale => _moveScale;

        public SpeedPreset(float pauseScale, float moveScale)
        {
            _pauseScale = pauseScale;
            _moveScale = moveScale;
        }
    }
}
