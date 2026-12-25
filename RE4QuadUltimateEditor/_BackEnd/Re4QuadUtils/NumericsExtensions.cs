using System.Runtime.CompilerServices;

namespace Re4QuadUtils
{
    public static class NumericsExtensions
    {
        public static OtkVector4 ColorToOtkVector4(this (byte A, byte R, byte G, byte B) color)
        {
            return new OtkVector4((float)color.R / byte.MaxValue, (float)color.G / byte.MaxValue, (float)color.B / byte.MaxValue, (float)color.A / byte.MaxValue);
        }

        public static OtkVector4 ColorToOtkVector4(this (int A, int R, int G, int B) color)
        {
            return new OtkVector4((float)color.R / byte.MaxValue, (float)color.G / byte.MaxValue, (float)color.B / byte.MaxValue, (float)color.A / byte.MaxValue);
        }

        public static OtkVector4 ColorToOtkVector4(this OtkColor4 color)
        {
            return (OtkVector4)color;
        }

        public static SysVector4 ColorToSysVector4(this (byte A, byte R, byte G, byte B) color)
        {
            return new SysVector4((float)color.R / byte.MaxValue, (float)color.G / byte.MaxValue, (float)color.B / byte.MaxValue, (float)color.A / byte.MaxValue);
        }

        public static SysVector4 ColorToSysVector4(this (int A, int R, int G, int B) color)
        {
            return new SysVector4((float)color.R / byte.MaxValue, (float)color.G / byte.MaxValue, (float)color.B / byte.MaxValue, (float)color.A / byte.MaxValue);
        }

        public static SysVector4 ColorToSysVector4(this OtkColor4 color)
        {
            return new SysVector4(color.R, color.G, color.B, color.A);
        }

        public static OtkMatrix4 Convert(this SysMatrix4 matrix4) 
        {
            return OtkMatrix4.Transpose(Unsafe.As<SysMatrix4, OtkMatrix4>(ref matrix4));
        }

        public static SysMatrix4 Convert(this OtkMatrix4 matrix4)
        {
            return SysMatrix4.Transpose(Unsafe.As<OtkMatrix4, SysMatrix4>(ref matrix4));
        }

        public static SysVector4 Convert(this OtkVector4 vec)
        {
            return new SysVector4(vec.X, vec.Y, vec.Z, vec.W);
        }

        public static OtkVector4 Convert(this SysVector4 vec)
        {
            return new OtkVector4(vec.X, vec.Y, vec.Z, vec.W);
        }

        public static SysVector3 Convert(this OtkVector3 vec)
        {
            return new SysVector3(vec.X, vec.Y, vec.Z);
        }

        public static OtkVector3 Convert(this SysVector3 vec)
        {
            return new OtkVector3(vec.X, vec.Y, vec.Z);
        }

        public static SysVector2 Convert(this OtkVector2 vec)
        {
            return new SysVector2(vec.X, vec.Y);
        }

        public static OtkVector2 Convert(this SysVector2 vec)
        {
            return new OtkVector2(vec.X, vec.Y);
        }
    }
}
