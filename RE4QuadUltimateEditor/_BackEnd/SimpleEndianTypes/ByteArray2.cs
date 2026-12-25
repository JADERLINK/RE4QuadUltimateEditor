using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SimpleEndianTypes
{
    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct ByteArray2 : IByteArray
    {
        [FieldOffset(0)]
        private fixed byte ByteArray[2];

        public ReadOnlySpan<byte> GetValue()
        {
            return MemoryMarshal.CreateReadOnlySpan(ref Unsafe.AsRef(in ByteArray[0]), 2);
        }

        public byte[] ToArray()
        {
            return [ByteArray[0], ByteArray[1]];
        }

        public void SetValue(ReadOnlySpan<byte> value)
        {
            for (int i = 0; i < value.Length && i < 2; i++)
            {
                ByteArray[i] = value[i];
            }
        }

        public override int GetHashCode()
        {
            return (ByteArray[0] + (ByteArray[1] * 0x100)).GetHashCode();
        }

        public override bool Equals(object obj)
        {
            return obj is ByteArray2 o && o.ByteArray[0] == ByteArray[0] && o.ByteArray[1] == ByteArray[1];
        }

        public static bool operator ==(ByteArray2 left, ByteArray2 right)
        {
            return left.Equals(right);
        }

        public static bool operator !=(ByteArray2 left, ByteArray2 right)
        {
            return !(left == right);
        }
    }
}
