using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SimpleEndianTypes
{
    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct ByteArray8 : IByteArray
    {
        [FieldOffset(0)]
        private fixed byte ByteArray[8];

        public ReadOnlySpan<byte> GetValue()
        {
            return MemoryMarshal.CreateReadOnlySpan(ref Unsafe.AsRef(in ByteArray[0]), 8);
        }

        public byte[] ToArray()
        {
            return [ByteArray[0], ByteArray[1], ByteArray[2], ByteArray[3], ByteArray[4], ByteArray[5], ByteArray[6], ByteArray[7]];
        }

        public void SetValue(ReadOnlySpan<byte> value)
        {
            for (int i = 0; i < value.Length && i < 8; i++)
            {
                ByteArray[i] = value[i];
            }
        }

        public override int GetHashCode()
        {
            return (ByteArray[0]
                + (ByteArray[1] * 0x1_00)
                + (ByteArray[2] * 0x1_00_00)
                + (ByteArray[3] * 0x1_00_00_00)
                + (ByteArray[4] * 0x1_00_00_00_00)
                + (ByteArray[5] * 0x1_00_00_00_00_00)
                + (ByteArray[6] * 0x1_00_00_00_00_00_00)
                + (ByteArray[7] * 0x1_00_00_00_00_00_00_00)
                ).GetHashCode();
        }

        public override bool Equals(object obj)
        {
            return obj is ByteArray8 o
                && o.ByteArray[0] == ByteArray[0]
                && o.ByteArray[1] == ByteArray[1]
                && o.ByteArray[2] == ByteArray[2]
                && o.ByteArray[3] == ByteArray[3]
                && o.ByteArray[4] == ByteArray[4]
                && o.ByteArray[5] == ByteArray[5]
                && o.ByteArray[6] == ByteArray[6]
                && o.ByteArray[7] == ByteArray[7];
        }

        public static bool operator ==(ByteArray8 left, ByteArray8 right)
        {
            return left.Equals(right);
        }

        public static bool operator !=(ByteArray8 left, ByteArray8 right)
        {
            return !(left == right);
        }
    }
}
