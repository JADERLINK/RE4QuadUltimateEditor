using SimpleEndianBinaryIO;
using System.Buffers.Binary;
using System.Runtime.InteropServices;

namespace SimpleEndianTypes.BigTypes
{
    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct Int64Big
    {
        [FieldOffset(0)]
        private fixed byte ByteArray[8];

        [FieldOffset(0)]
        private long Value;

        public readonly long GetValue()
        {
            if (Endianness.BigEndian == EndianBitConverter.NativeEndianness)
            {
                return Value;
            }
            else
            {
                return BinaryPrimitives.ReverseEndianness(Value);
            }
        }

        public void SetValue(long value)
        {
            if (Endianness.BigEndian == EndianBitConverter.NativeEndianness)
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
            return obj is Int64Big o && o.Value == Value;
        }

        public static bool operator ==(Int64Big left, Int64Big right)
        {
            return left.Equals(right);
        }

        public static bool operator !=(Int64Big left, Int64Big right)
        {
            return !(left == right);
        }
    }
}
