using System;
using System.Buffers.Binary;

namespace SimpleEndianBinaryIO
{
    public static class EndianBitConverter
    {
        public static Endianness NativeEndianness { get => BitConverter.IsLittleEndian ? Endianness.LittleEndian : Endianness.BigEndian; }

        public static byte[] GetBytes(short value, Endianness endianness) 
        {
            if (endianness == NativeEndianness)
            {
                return BitConverter.GetBytes(value);
            }
            else
            {
                return BitConverter.GetBytes(BinaryPrimitives.ReverseEndianness(value));
            }
        }
        public static byte[] GetBytes(ushort value, Endianness endianness) 
        {
            if (endianness == NativeEndianness)
            {
                return BitConverter.GetBytes(value);
            }
            else
            {
                return BitConverter.GetBytes(BinaryPrimitives.ReverseEndianness(value));
            }
        }
        public static byte[] GetBytes(int value, Endianness endianness) 
        {
            if (endianness == NativeEndianness)
            {
                return BitConverter.GetBytes(value);
            }
            else
            {
                return BitConverter.GetBytes(BinaryPrimitives.ReverseEndianness(value));
            }
        }
        public static byte[] GetBytes(uint value, Endianness endianness) 
        {
            if (endianness == NativeEndianness)
            {
                return BitConverter.GetBytes(value);
            }
            else
            {
                return BitConverter.GetBytes(BinaryPrimitives.ReverseEndianness(value));
            }
        }
        public static byte[] GetBytes(long value, Endianness endianness) 
        {
            if (endianness == NativeEndianness)
            {
                return BitConverter.GetBytes(value);
            }
            else
            {
                return BitConverter.GetBytes(BinaryPrimitives.ReverseEndianness(value));
            }
        }
        public static byte[] GetBytes(ulong value, Endianness endianness) 
        {
            if (endianness == NativeEndianness)
            {
                return BitConverter.GetBytes(value);
            }
            else
            {
                return BitConverter.GetBytes(BinaryPrimitives.ReverseEndianness(value));
            }
        }
        public static byte[] GetBytes(float value, Endianness endianness) 
        {
            if (endianness == NativeEndianness)
            {
                return BitConverter.GetBytes(value);
            }
            else
            {
                return BitConverter.GetBytes(BinaryPrimitives.ReverseEndianness(BitConverter.SingleToUInt32Bits(value)));
            }
        }
        public static byte[] GetBytes(double value, Endianness endianness) 
        {
            if (endianness == NativeEndianness)
            {
                return BitConverter.GetBytes(value);
            }
            else
            {
                return BitConverter.GetBytes(BinaryPrimitives.ReverseEndianness(BitConverter.DoubleToUInt64Bits(value)));
            }
        }
        public static double ToDouble(byte[] value, int startIndex, Endianness endianness) 
        {
            if (endianness == NativeEndianness)
            {
                return BitConverter.ToDouble(value, startIndex);
            }
            else
            {
                return BitConverter.UInt64BitsToDouble(BinaryPrimitives.ReverseEndianness(BitConverter.ToUInt64(value, startIndex)));
            }
        }
        public static float ToSingle(byte[] value, int startIndex, Endianness endianness)
        {
            if (endianness == NativeEndianness)
            {
                return BitConverter.ToSingle(value, startIndex);
            }
            else
            {
                return BitConverter.UInt32BitsToSingle(BinaryPrimitives.ReverseEndianness(BitConverter.ToUInt32(value, startIndex)));
            }
        }
        public static short ToInt16(byte[] value, int startIndex, Endianness endianness) 
        {
            if (endianness == NativeEndianness)
            {
                return BitConverter.ToInt16(value, startIndex);
            }
            else
            {
                return BinaryPrimitives.ReverseEndianness(BitConverter.ToInt16(value, startIndex));
            }
        }
        public static ushort ToUInt16(byte[] value, int startIndex, Endianness endianness) 
        {
            if (endianness == NativeEndianness)
            {
                return BitConverter.ToUInt16(value, startIndex);
            }
            else
            {
                return BinaryPrimitives.ReverseEndianness(BitConverter.ToUInt16(value, startIndex));
            }
        }
        public static int ToInt32(byte[] value, int startIndex, Endianness endianness) 
        {
            if (endianness == NativeEndianness)
            {
                return BitConverter.ToInt32(value, startIndex);
            }
            else
            {
                return BinaryPrimitives.ReverseEndianness(BitConverter.ToInt32(value, startIndex));
            }
        }
        public static uint ToUInt32(byte[] value, int startIndex, Endianness endianness) 
        {
            if (endianness == NativeEndianness)
            {
                return BitConverter.ToUInt32(value, startIndex);
            }
            else
            {
                return BinaryPrimitives.ReverseEndianness(BitConverter.ToUInt32(value, startIndex));
            }
        }
        public static long ToInt64(byte[] value, int startIndex, Endianness endianness) 
        {
            if (endianness == NativeEndianness)
            {
                return BitConverter.ToInt64(value, startIndex);
            }
            else
            {
                return BinaryPrimitives.ReverseEndianness(BitConverter.ToInt64(value, startIndex));
            }
        }
        public static ulong ToUInt64(byte[] value, int startIndex, Endianness endianness)
        {
            if (endianness == NativeEndianness)
            {
                return BitConverter.ToUInt64(value, startIndex);
            }
            else
            {
                return BinaryPrimitives.ReverseEndianness(BitConverter.ToUInt64(value, startIndex));
            }
        }

        // use "BinaryPrimitives.ReverseEndianness" em vez de "EndianBitConverter.Reverse"
    }
}
