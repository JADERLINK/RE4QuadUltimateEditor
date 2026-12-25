using SimpleEndianBinaryIO;
using System.Buffers.Binary;
using System.Runtime.InteropServices;

namespace SimpleEndianTypes.BigTypes
{
    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct UInt16Big
    {
        [FieldOffset(0)]
        private fixed byte ByteArray[2];

        [FieldOffset(0)]
        private ushort Value;

        public readonly ushort GetValue()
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

        public void SetValue(ushort value)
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
            return obj is UInt16Big o && o.Value == Value;
        }

        public static bool operator ==(UInt16Big left, UInt16Big right)
        {
            return left.Equals(right);
        }

        public static bool operator !=(UInt16Big left, UInt16Big right)
        {
            return !(left == right);
        }
    }
}
