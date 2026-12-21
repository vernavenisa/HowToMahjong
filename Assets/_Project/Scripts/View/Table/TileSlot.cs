using UnityEngine;

namespace Mahjong.View
{
    public readonly struct TileSlot
    {
        public Vector3 Position { get; }
        public float Yaw { get; }
        public float Pitch { get; }
        public TilePose Pose { get; }
        public float Scale { get; }

        public TileSlot(Vector3 position, float yaw, float pitch, TilePose pose, float scale)
        {
            Position = position;
            Yaw = yaw;
            Pitch = pitch;
            Pose = pose;
            Scale = scale;
        }

        public Quaternion Rotation => Quaternion.Euler(Pitch, Yaw, 0);

        public TileSlot TurnedFaceDown() => new TileSlot(Position, Yaw, -Pitch, TilePose.FaceDown, Scale);

        public override string ToString() => $"{Pose} ({Position.x:F2}, {Position.z:F2}) x{Scale}";
    }
}
