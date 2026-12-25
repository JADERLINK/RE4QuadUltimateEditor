using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SimpleEndianTypes
{
    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct ByteArray4 : IByteArray
    {
        [FieldOffset(0)]
        private fixed byte ByteArray[4];

        public ReadOnlySpan<byte> GetValue()
        {
            return MemoryMarshal.CreateReadOnlySpan(ref Unsafe.AsRef(in ByteArray[0]), 4);
        }

        public byte[] ToArray()
        {
            return [ByteArray[0], ByteArray[1], ByteArray[2], ByteArray[3]];
        }

        public void SetValue(ReadOnlySpan<byte> value)
        {
            for (int i = 0; i < value.Length && i < 4; i++)
            {
                ByteArray[i] = value[i];
            }
        }

        public override int GetHashCode()
        {
            return (ByteArray[0] + (ByteArray[1] * 0x100) + (ByteArray[2] * 0x10000) + (ByteArray[3] * 0x1000000)).GetHashCode();
        }

        public override bool Equals(object obj)
        {
            return obj is ByteArray4 o 
                && o.ByteArray[0] == ByteArray[0] 
                && o.ByteArray[1] == ByteArray[1] 
                && o.ByteArray[2] == ByteArray[2] 
                && o.ByteArray[3] == ByteArray[3];
        }

        public static bool operator ==(ByteArray4 left, ByteArray4 right)
        {
            return left.Equals(right);
        }

        public static bool operator !=(ByteArray4 left, ByteArray4 right)
        {
            return !(left == right);
        }
    }
}
