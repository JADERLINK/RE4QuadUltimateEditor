using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SimpleEndianTypes
{
    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct ByteArray3 : IByteArray
    {
        [FieldOffset(0)]
        private fixed byte ByteArray[3];

        public ReadOnlySpan<byte> GetValue()
        {
            return MemoryMarshal.CreateReadOnlySpan(ref Unsafe.AsRef(in ByteArray[0]), 3);
        }

        public byte[] ToArray()
        {
            return [ByteArray[0], ByteArray[1], ByteArray[2]];
        }

        public void SetValue(ReadOnlySpan<byte> value)
        {
            for (int i = 0; i < value.Length && i < 3; i++)
            {
                ByteArray[i] = value[i];
            }
        }

        public override int GetHashCode()
        {
            return (ByteArray[0] + (ByteArray[1] * 0x100) + (ByteArray[2] * 0x10000)).GetHashCode();
        }

        public override bool Equals(object obj)
        {
            return obj is ByteArray3 o && o.ByteArray[0] == ByteArray[0] && o.ByteArray[1] == ByteArray[1] && o.ByteArray[2] == ByteArray[2];
        }

        public static bool operator ==(ByteArray3 left, ByteArray3 right)
        {
            return left.Equals(right);
        }

        public static bool operator !=(ByteArray3 left, ByteArray3 right)
        {
            return !(left == right);
        }
    }
}
