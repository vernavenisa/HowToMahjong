using System;
using UnityEngine;

namespace Mahjong.View
{
    [Serializable]
    public sealed class TableMeasurements
    {
        [field: SerializeField] public Vector3 TileSize { get; private set; } = new Vector3(1f, 1.35f, 0.75f);
        [field: SerializeField] public float TileGap { get; private set; } = 0.04f;
        [field: SerializeField] public float MeldGap { get; private set; } = 0.45f;
        [field: SerializeField, Tooltip("How far the player's own tiles lean back, in degrees.")]
        public float LeaningAngle { get; private set; } = 64f;
        [field: SerializeField] public float DrawnTileGap { get; private set; } = 0.4f;

        [field: SerializeField] public DiscardArea NearAndFarDiscards { get; private set; } = new DiscardArea(1.7f, 10);
        [field: SerializeField] public DiscardArea SideDiscards { get; private set; } = new DiscardArea(5.4f, 10);

        [field: SerializeField] public HandLine OwnLine { get; private set; } = new HandLine(8.7f, 6.5f, 1.75f, 0.88f, 0.75f, 18f, 0f, true);
        [field: SerializeField] public HandLine SideLine { get; private set; } = new HandLine(10.6f, 11.9f, 0.75f, 0.75f, 0.75f, 11f, 0.4f, false);
        [field: SerializeField] public HandLine FarLine { get; private set; } = new HandLine(6.6f, 7.7f, 0.75f, 0.75f, 0.75f, 11f, 0f, false);
    }
}
