using System;
using UnityEngine;

namespace Mahjong.View
{
    [Serializable]
    public sealed class HandLine
    {
        [field: SerializeField] public float Distance { get; private set; }
        [field: SerializeField] public float BonusDistance { get; private set; }
        [field: SerializeField] public float HandScale { get; private set; }
        [field: SerializeField] public float MeldScale { get; private set; }
        [field: SerializeField] public float BonusScale { get; private set; }
        [field: SerializeField] public float Width { get; private set; }
        [field: SerializeField, Tooltip("Puts exposed sets in a row with the flowers, in front of the hand.")] public bool MeldsInFront { get; private set; }
        [field: SerializeField, Tooltip("Moves the line away from the camera.")] public float DepthShift { get; private set; }

        public HandLine(
            float distance, float bonusDistance, float handScale, float meldScale, float bonusScale, float width, float depthShift, bool meldsInFront)
        {
            Distance = distance;
            BonusDistance = bonusDistance;
            HandScale = handScale;
            MeldScale = meldScale;
            BonusScale = bonusScale;
            Width = width;
            DepthShift = depthShift;
            MeldsInFront = meldsInFront;
        }
    }
}
