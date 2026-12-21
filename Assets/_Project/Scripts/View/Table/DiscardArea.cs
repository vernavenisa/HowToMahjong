using System;
using UnityEngine;

namespace Mahjong.View
{
    [Serializable]
    public sealed class DiscardArea
    {
        [field: SerializeField] public float StartDistance { get; private set; }
        [field: SerializeField] public int TilesPerRow { get; private set; }

        public DiscardArea(float startDistance, int tilesPerRow)
        {
            StartDistance = startDistance;
            TilesPerRow = tilesPerRow;
        }
    }
}
