using SimpleEndianBinaryIO;
using System.Buffers.Binary;
using System.Runtime.InteropServices;

namespace SimpleEndianTypes
{
    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct UInt16End
    {
        [FieldOffset(0)]
        private fixed byte ByteArray[2];

        [FieldOffset(0)]
        private ushort Value;

        public readonly ushort GetValue(Endianness endianness)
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

        public void SetValue(ushort value, Endianness endianness)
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
            return obj is UInt16End o && o.Value == Value;
        }

        public static bool operator ==(UInt16End left, UInt16End right)
        {
            return left.Equals(right);
        }

        public static bool operator !=(UInt16End left, UInt16End right)
        {
            return !(left == right);
        }
    }
}
