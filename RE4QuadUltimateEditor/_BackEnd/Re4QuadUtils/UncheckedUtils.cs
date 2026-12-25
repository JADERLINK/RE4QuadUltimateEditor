#pragma warning disable IDE1006
using System.Numerics;

namespace Re4QuadUtils
{
    public static class UncheckedUtils 
    {
        public static float altSum(float valueFloat, decimal valueDecimal)
        {
            float res = valueFloat;
            try { res += decimal.ToSingle(valueDecimal); } catch { }
            if (float.IsInfinity(res) || float.IsNaN(res)) { return valueFloat; }
            return res;
        }

        public static byte rotateU8(decimal value)
        {
            long rotatedValue = (long)(value % 256);
            if (rotatedValue < 0) { rotatedValue += 256; }
            return (byte)rotatedValue;
        }

        public static sbyte rotateS8(decimal value)
        {
            long rotatedValue = (long)(value % 256);
            if (rotatedValue > 127) { rotatedValue -= 256; }
            else if (rotatedValue < -128) { rotatedValue += 256; }
            return (sbyte)rotatedValue;
        }

        public static ushort rotateU16(decimal value)
        {
            long rotatedValue = (long)(value % 65536);
            if (rotatedValue < 0) { rotatedValue += 65536; }
            return (ushort)rotatedValue;
        }

        public static short rotateS16(decimal value)
        {
            long rotatedValue = (long)(value % 65536);
            if (rotatedValue > 32767) rotatedValue -= 65536;
            else if (rotatedValue < -32768) { rotatedValue += 65536; }
            return (short)rotatedValue;
        }

        public static uint rotateU32(decimal value)
        {
            long rotatedValue = (long)(value % 4294967296);
            if (rotatedValue < 0) { rotatedValue += 4294967296; }
            return (uint)rotatedValue;
        }
        public static int rotateS32(decimal value)
        {
            long rotatedValue = (long)(value % 4294967296);
            if (rotatedValue > 2147483647) { rotatedValue -= 4294967296; }
            else if (rotatedValue < -2147483648) { rotatedValue += 4294967296; }
            return (int)rotatedValue;
        }

        public static ulong rotateU64(decimal value)
        {
            if (value >= 0 && value <= ulong.MaxValue) { return (ulong)value; }
            BigInteger totalRangeUlong = BigInteger.Parse("18446744073709551616"); // 2^64
            BigInteger rotatedBigInt = (BigInteger)value % totalRangeUlong;
            if (rotatedBigInt < 0) { rotatedBigInt += totalRangeUlong; }
            return (ulong)rotatedBigInt;
        }

        public static long rotateS64(decimal value)
        {
            if (value >= long.MinValue && value <= long.MaxValue) { return (long)value; }
            BigInteger totalRangeLong = BigInteger.Parse("18446744073709551616"); // 2^64
            BigInteger maxLong = BigInteger.Parse("9223372036854775807");
            BigInteger minLong = BigInteger.Parse("-9223372036854775808");
            BigInteger rotatedBigInt = (BigInteger)value % totalRangeLong;
            if (rotatedBigInt > maxLong) { rotatedBigInt -= totalRangeLong; }
            else if (rotatedBigInt < minLong) { rotatedBigInt += totalRangeLong; }
            return (long)rotatedBigInt;
        }



    }
}