using SimpleEndianBinaryIO;
using System.Buffers.Binary;
using System.Runtime.InteropServices;

namespace SimpleEndianTypes
{
    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct Int64End
    {
        [FieldOffset(0)]
        private fixed byte ByteArray[8];

        [FieldOffset(0)]
        private long Value;

        public readonly long GetValue(Endianness endianness)
        {
            if (endianness == EndianBitConverter.NativeEndianness)
            {
                return Value;
            }
            else
            {
                return BinaryPrimitives.ReverseEndianness(Value);
            }
        }

        public void SetValue(long value, Endianness endianness)
        {
            if (endianness == EndianBitConverter.NativeEndianness)
            {
                Value = value;
            }
            else
            {
                Value = BinaryPrimitives.ReverseEndianness(value);
            }
        }

        public override readonly int GetHashCode()
        {
            return Value.GetHashCode();
        }

        public override readonly bool Equals(object obj)
        {
            return obj is Int64End o && o.Value == Value;
        }

        public static bool operator ==(Int64End left, Int64End right)
        {
            return left.Equals(right);
        }

        public static bool operator !=(Int64End left, Int64End right)
        {
            return !(left == right);
        }
    }
}
