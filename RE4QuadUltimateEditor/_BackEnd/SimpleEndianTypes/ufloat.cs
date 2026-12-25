#pragma warning disable CS8981
using System.Runtime.InteropServices;

namespace SimpleEndianTypes
{
    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct ufloat
    {
        [FieldOffset(0)]
        private fixed byte ByteArray[4];

        [FieldOffset(0)]
        private uint Value;

        [FieldOffset(0)]
        private float FloatValue;

        public readonly float GetFloat()
        {
            return FloatValue;
        }

        public void SetFloat(float value)
        {
            FloatValue = value;
        }

        public readonly uint GetUInt32()
        {
            return Value;
        }

        public void SetUInt32(uint value)
        {
            Value = value;
        }

        public override readonly int GetHashCode()
        {
            return Value.GetHashCode();
        }

        public override readonly bool Equals(object obj)
        {
            return obj is ufloat o && o.Value == Value;
        }

        public static bool operator ==(ufloat left, ufloat right)
        {
            return left.Equals(right);
        }

        public static bool operator !=(ufloat left, ufloat right)
        {
            return !(left == right);
        }
    }
}
