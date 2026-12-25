using SimpleEndianBinaryIO;
using System.Buffers.Binary;
using System.Runtime.InteropServices;

namespace SimpleEndianTypes
{
    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct Int32End
    {
        [FieldOffset(0)]
        private fixed byte ByteArray[4];

        [FieldOffset(0)]
        private int Value;

        public readonly int GetValue(Endianness endianness)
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

        public void SetValue(int value, Endianness endianness)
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
            return obj is Int32End o && o.Value == Value;
        }

        public static bool operator ==(Int32End left, Int32End right)
        {
            return left.Equals(right);
        }

        public static bool operator !=(Int32End left, Int32End right)
        {
            return !(left == right);
        }
    }
}
