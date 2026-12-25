using SimpleEndianBinaryIO;
using System.Buffers.Binary;
using System.Runtime.InteropServices;

namespace SimpleEndianTypes.BigTypes
{
    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct UInt32Big
    {
        [FieldOffset(0)]
        private fixed byte ByteArray[4];

        [FieldOffset(0)]
        private uint Value;

        public readonly uint GetValue()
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

        public void SetValue(uint value)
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
            return obj is UInt32Big o && o.Value == Value;
        }

        public static bool operator ==(UInt32Big left, UInt32Big right)
        {
            return left.Equals(right);
        }

        public static bool operator !=(UInt32Big left, UInt32Big right)
        {
            return !(left == right);
        }
    }
}
