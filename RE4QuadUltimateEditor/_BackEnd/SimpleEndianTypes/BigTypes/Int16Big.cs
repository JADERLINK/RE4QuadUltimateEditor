using SimpleEndianBinaryIO;
using System.Buffers.Binary;
using System.Runtime.InteropServices;

namespace SimpleEndianTypes.BigTypes
{
    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct Int16Big
    {
        [FieldOffset(0)]
        private fixed byte ByteArray[2];

        [FieldOffset(0)]
        private short Value;

        public readonly short GetValue()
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

        public void SetValue(short value)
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
            return obj is Int16Big o && o.Value == Value;
        }

        public static bool operator ==(Int16Big left, Int16Big right)
        {
            return left.Equals(right);
        }

        public static bool operator !=(Int16Big left, Int16Big right)
        {
            return !(left == right);
        }
    }
}
