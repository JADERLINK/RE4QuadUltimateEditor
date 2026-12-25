using OpenTK.Mathematics;

namespace NsTheRender
{
    public struct RspFix(Vector3 Scale, Vector3 Position, Matrix4 Rotation)
    {
        public Vector3 Position { get; set; } = Position;
        public Vector3 Scale { get; set; } = Scale;
        public Matrix4 Rotation { get; set; } = Rotation;
    }
}
