using System;
using UnityEngine;

namespace Mahjong.View
{
    [Serializable]
    public sealed class CallTiming
    {
        [SerializeField, Min(0), Tooltip("Shows who is calling before any tile moves.")] private float _announce;
        [SerializeField, Min(0), Tooltip("How long the tiles take to reach the set.")] private float _move;
        [SerializeField, Min(0), Tooltip("Time to look at the finished set.")] private float _hold;

        public CallTiming(float announce, float move, float hold)
        {
            _announce = announce;
            _move = move;
            _hold = hold;
        }

        public EventBeats Beats => new EventBeats(_announce, _move, _hold);
    }
}
