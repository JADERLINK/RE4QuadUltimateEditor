using SimpleEndianBinaryIO;
using System;
using System.Buffers.Binary;
using System.Runtime.InteropServices;

namespace SimpleEndianTypes
{
    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct FloatEnd
    {
        [FieldOffset(0)]
        private fixed byte ByteArray[4];

        [FieldOffset(0)]
        private uint Value;

        [FieldOffset(0)]
        private float FloatValue;

        public readonly float GetFloat(Endianness endianness)
        {
            if (endianness == EndianBitConverter.NativeEndianness)
            {
                return FloatValue;
            }
            else
            {
                return BitConverter.UInt32BitsToSingle(BinaryPrimitives.ReverseEndianness(Value));
            }
        }

        public void SetFloat(float value, Endianness endianness)
        {
            if (endianness == EndianBitConverter.NativeEndianness)
            {
                FloatValue = value;
            }
            else
            {
                Value = BinaryPrimitives.ReverseEndianness(BitConverter.SingleToUInt32Bits(value));
            }
        }

        public readonly uint GetUInt32(Endianness endianness)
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

        public void SetUInt32(uint value, Endianness endianness)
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
            return obj is FloatEnd o && o.Value == Value;
        }

        public static bool operator ==(FloatEnd left, FloatEnd right)
        {
            return left.Equals(right);
        }

        public static bool operator !=(FloatEnd left, FloatEnd right)
        {
            return !(left == right);
        }
    }
}
