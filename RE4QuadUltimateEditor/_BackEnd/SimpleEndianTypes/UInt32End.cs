using SimpleEndianBinaryIO;
using System.Buffers.Binary;
using System.Runtime.InteropServices;

namespace SimpleEndianTypes
{
    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct UInt32End
    {
        [FieldOffset(0)]
        private fixed byte ByteArray[4];

        [FieldOffset(0)]
        private uint Value;

        public readonly uint GetValue(Endianness endianness)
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

        public void SetValue(uint value, Endianness endianness)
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
            return obj is UInt32End o && o.Value == Value;
        }

        public static bool operator ==(UInt32End left, UInt32End right)
        {
            return left.Equals(right);
        }

        public static bool operator !=(UInt32End left, UInt32End right)
        {
            return !(left == right);
        }
    }
}
