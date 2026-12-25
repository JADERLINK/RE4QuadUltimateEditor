using System;
using System.Globalization;
using System.Numerics;
using System.Text.Unicode;

namespace Archives.Others
{
    public static class Utf8Helper
    {
        public static readonly Utf8ToWrite Shared = new Utf8ToWrite(8192);


        public unsafe static Utf8ToWrite WriteText(this Utf8ToWrite utf8ToWrite, string text)
        {
            var availableSpace = utf8ToWrite.GetAvailableSpace();
            Utf8.FromUtf16(text.AsSpan(), availableSpace, out int charsRead, out int bytesWritten);
            utf8ToWrite.AddLen(bytesWritten);
            utf8ToWrite.GetPtr()[utf8ToWrite.GetLen()] = 0;
            return utf8ToWrite;
        }

        public unsafe static Utf8ToWrite WriteText(this Utf8ToWrite utf8ToWrite, ReadOnlySpan<char> text)
        {
            var availableSpace = utf8ToWrite.GetAvailableSpace();
            Utf8.FromUtf16(text, availableSpace, out int charsRead, out int bytesWritten);
            utf8ToWrite.AddLen(bytesWritten);
            utf8ToWrite.GetPtr()[utf8ToWrite.GetLen()] = 0;
            return utf8ToWrite;
        }

        public unsafe static Utf8ToWrite WriteText(this Utf8ToWrite utf8ToWrite, ReadOnlySpan<byte> utf8String)
        {
            // 1. Obtemos o espaço disponível
            var availableSpace = utf8ToWrite.GetAvailableSpace();

            // 2. Calculamos o quanto podemos copiar (o menor entre a string e o espaço)
            int count = Math.Min(utf8String.Length, availableSpace.Length - 1); // -1 para garantir espaço do \0

            if (count > 0)
            {
                // 3. Cópia em bloco (SIMD/Memcpy otimizado)
                utf8String.Slice(0, count).CopyTo(availableSpace);
                utf8ToWrite.AddLen(count);
            }

            // 4. Null terminator
            utf8ToWrite.GetPtr()[utf8ToWrite.GetLen()] = 0;
            return utf8ToWrite;
        }

        public unsafe static Utf8ToWrite WriteBytesHex(this Utf8ToWrite utf8ToWrite, ReadOnlySpan<byte> bytes)
        {
            var availableSpace = utf8ToWrite.GetAvailableSpace();
            int writtenTotal = 0;

            foreach (var b in bytes)
            {
                if (Utf8.TryWrite(availableSpace.Slice(writtenTotal), CultureInfo.InvariantCulture, $"{b:X2}", out int written))
                {
                    writtenTotal += written;
                }
            }
            utf8ToWrite.AddLen(writtenTotal);
            utf8ToWrite.GetPtr()[utf8ToWrite.GetLen()] = 0;
            return utf8ToWrite;
        }

        public unsafe static Utf8ToWrite WriteBytesHexWithUnderline(this Utf8ToWrite utf8ToWrite, ReadOnlySpan<byte> bytes)
        {
            var availableSpace = utf8ToWrite.GetAvailableSpace();
            int writtenTotal = 0;

            for (int i = 0; i < bytes.Length; i++)
            {
                if (Utf8.TryWrite(availableSpace.Slice(writtenTotal), CultureInfo.InvariantCulture, $"{bytes[i]:X2}", out int written))
                {
                    writtenTotal += written;
                }

                if ((i + 1) % 32 == 0 && i < bytes.Length - 1)
                {
                    availableSpace.Slice(writtenTotal)[0] = "\n"u8[0];
                    writtenTotal += 1;
                }
                else if (i < bytes.Length - 1)
                {
                    Utf8.FromUtf16("_", availableSpace.Slice(writtenTotal), out int charsRead, out int bytesWritten);
                    writtenTotal += bytesWritten;
                }

            }

            utf8ToWrite.AddLen(writtenTotal);
            utf8ToWrite.GetPtr()[utf8ToWrite.GetLen()] = 0;
            return utf8ToWrite;
        }

        public unsafe static Utf8ToWrite WriteBytesHexWithUnderlineFake(this Utf8ToWrite utf8ToWrite, int length) 
        {
            int linesAmount = length / 32;
            if (length % 32 != 0 && length > 32) { linesAmount++; }

            var availableSpace = utf8ToWrite.GetAvailableSpace();
            int writtenTotal = 0;

            for (int i = 0; i < linesAmount; i++)
            {
                availableSpace.Slice(writtenTotal)[0] = "\n"u8[0];
                writtenTotal += 1;
            }

            utf8ToWrite.AddLen(writtenTotal);
            utf8ToWrite.GetPtr()[utf8ToWrite.GetLen()] = 0;
            return utf8ToWrite;
        }

        //---------

        public unsafe static Utf8ToWrite WriteHex(this Utf8ToWrite utf8ToWrite, ulong value)
        {
            var availableSpace = utf8ToWrite.GetAvailableSpace();
            Utf8.TryWrite(availableSpace, CultureInfo.InvariantCulture, $"{value:X16}", out int bytesWritten);
            utf8ToWrite.AddLen(bytesWritten);
            utf8ToWrite.GetPtr()[utf8ToWrite.GetLen()] = 0;
            return utf8ToWrite;
        }
        public unsafe static Utf8ToWrite WriteHex(this Utf8ToWrite utf8ToWrite, long value)
        {
            var availableSpace = utf8ToWrite.GetAvailableSpace();
            Utf8.TryWrite(availableSpace, CultureInfo.InvariantCulture, $"{value:X16}", out int bytesWritten);
            utf8ToWrite.AddLen(bytesWritten);
            utf8ToWrite.GetPtr()[utf8ToWrite.GetLen()] = 0;
            return utf8ToWrite;
        }
        public unsafe static Utf8ToWrite WriteHex(this Utf8ToWrite utf8ToWrite, uint value)
        {
            var availableSpace = utf8ToWrite.GetAvailableSpace();
            Utf8.TryWrite(availableSpace, CultureInfo.InvariantCulture, $"{value:X8}", out int bytesWritten);
            utf8ToWrite.AddLen(bytesWritten);
            utf8ToWrite.GetPtr()[utf8ToWrite.GetLen()] = 0;
            return utf8ToWrite;
        }
        public unsafe static Utf8ToWrite WriteHex(this Utf8ToWrite utf8ToWrite, int value)
        {
            var availableSpace = utf8ToWrite.GetAvailableSpace();
            Utf8.TryWrite(availableSpace, CultureInfo.InvariantCulture, $"{value:X8}", out int bytesWritten);
            utf8ToWrite.AddLen(bytesWritten);
            utf8ToWrite.GetPtr()[utf8ToWrite.GetLen()] = 0;
            return utf8ToWrite;
        }
        public unsafe static Utf8ToWrite WriteHex(this Utf8ToWrite utf8ToWrite, ushort value)
        {
            var availableSpace = utf8ToWrite.GetAvailableSpace();
            Utf8.TryWrite(availableSpace, CultureInfo.InvariantCulture, $"{value:X4}", out int bytesWritten);
            utf8ToWrite.AddLen(bytesWritten);
            utf8ToWrite.GetPtr()[utf8ToWrite.GetLen()] = 0;
            return utf8ToWrite;
        }
        public unsafe static Utf8ToWrite WriteHex(this Utf8ToWrite utf8ToWrite, short value)
        {
            var availableSpace = utf8ToWrite.GetAvailableSpace();
            Utf8.TryWrite(availableSpace, CultureInfo.InvariantCulture, $"{value:X4}", out int bytesWritten);
            utf8ToWrite.AddLen(bytesWritten);
            utf8ToWrite.GetPtr()[utf8ToWrite.GetLen()] = 0;
            return utf8ToWrite;
        }
        public unsafe static Utf8ToWrite WriteHex(this Utf8ToWrite utf8ToWrite, byte value)
        {
            var availableSpace = utf8ToWrite.GetAvailableSpace();
            Utf8.TryWrite(availableSpace, CultureInfo.InvariantCulture, $"{value:X2}", out int bytesWritten);
            utf8ToWrite.AddLen(bytesWritten);
            utf8ToWrite.GetPtr()[utf8ToWrite.GetLen()] = 0;
            return utf8ToWrite;
        }
        public unsafe static Utf8ToWrite WriteHex(this Utf8ToWrite utf8ToWrite, sbyte value)
        {
            var availableSpace = utf8ToWrite.GetAvailableSpace();
            Utf8.TryWrite(availableSpace, CultureInfo.InvariantCulture, $"{value:X2}", out int bytesWritten);
            utf8ToWrite.AddLen(bytesWritten);
            utf8ToWrite.GetPtr()[utf8ToWrite.GetLen()] = 0;
            return utf8ToWrite;
        }

        public unsafe static Utf8ToWrite WriteHexX2<T>(this Utf8ToWrite utf8ToWrite, T value) where T : INumber<T>
        {
            var availableSpace = utf8ToWrite.GetAvailableSpace();
            Utf8.TryWrite(availableSpace, CultureInfo.InvariantCulture, $"{value:X2}", out int bytesWritten);
            utf8ToWrite.AddLen(bytesWritten);
            utf8ToWrite.GetPtr()[utf8ToWrite.GetLen()] = 0;
            return utf8ToWrite;
        }

        public unsafe static Utf8ToWrite WriteHexX3<T>(this Utf8ToWrite utf8ToWrite, T value) where T : INumber<T>
        {
            var availableSpace = utf8ToWrite.GetAvailableSpace();
            Utf8.TryWrite(availableSpace, CultureInfo.InvariantCulture, $"{value:X3}", out int bytesWritten);
            utf8ToWrite.AddLen(bytesWritten);
            utf8ToWrite.GetPtr()[utf8ToWrite.GetLen()] = 0;
            return utf8ToWrite;
        }

        public unsafe static Utf8ToWrite WriteHexX4<T>(this Utf8ToWrite utf8ToWrite, T value) where T : INumber<T>
        {
            var availableSpace = utf8ToWrite.GetAvailableSpace();
            Utf8.TryWrite(availableSpace, CultureInfo.InvariantCulture, $"{value:X4}", out int bytesWritten);
            utf8ToWrite.AddLen(bytesWritten);
            utf8ToWrite.GetPtr()[utf8ToWrite.GetLen()] = 0;
            return utf8ToWrite;
        }

        public unsafe static Utf8ToWrite WriteHexX6<T>(this Utf8ToWrite utf8ToWrite, T value) where T : INumber<T>
        {
            var availableSpace = utf8ToWrite.GetAvailableSpace();
            Utf8.TryWrite(availableSpace, CultureInfo.InvariantCulture, $"{value:X6}", out int bytesWritten);
            utf8ToWrite.AddLen(bytesWritten);
            utf8ToWrite.GetPtr()[utf8ToWrite.GetLen()] = 0;
            return utf8ToWrite;
        }

        public unsafe static Utf8ToWrite WriteHexX8<T>(this Utf8ToWrite utf8ToWrite, T value) where T : INumber<T>
        {
            var availableSpace = utf8ToWrite.GetAvailableSpace();
            Utf8.TryWrite(availableSpace, CultureInfo.InvariantCulture, $"{value:X8}", out int bytesWritten);
            utf8ToWrite.AddLen(bytesWritten);
            utf8ToWrite.GetPtr()[utf8ToWrite.GetLen()] = 0;
            return utf8ToWrite;
        }

        //---------

        public static Utf8ToWrite WriteDec(this Utf8ToWrite utf8ToWrite, ulong value) => WriteIntegerDec(utf8ToWrite, value);
        public static Utf8ToWrite WriteDec(this Utf8ToWrite utf8ToWrite, long value) => WriteIntegerDec(utf8ToWrite, value);
        public static Utf8ToWrite WriteDec(this Utf8ToWrite utf8ToWrite, uint value) => WriteIntegerDec(utf8ToWrite, value);
        public static Utf8ToWrite WriteDec(this Utf8ToWrite utf8ToWrite, int value) => WriteIntegerDec(utf8ToWrite, value);
        public static Utf8ToWrite WriteDec(this Utf8ToWrite utf8ToWrite, ushort value) => WriteIntegerDec(utf8ToWrite, value);
        public static Utf8ToWrite WriteDec(this Utf8ToWrite utf8ToWrite, short value) => WriteIntegerDec(utf8ToWrite, value);
        public static Utf8ToWrite WriteDec(this Utf8ToWrite utf8ToWrite, byte value) => WriteIntegerDec(utf8ToWrite, value);
        public static Utf8ToWrite WriteDec(this Utf8ToWrite utf8ToWrite, sbyte value) => WriteIntegerDec(utf8ToWrite, value);

        // --- Métodos de Escrita Genéricos para Inteiros ---
        public unsafe static Utf8ToWrite WriteIntegerDec<T>(this Utf8ToWrite utf8ToWrite, T value) where T : IFormattable
        {
            var availableSpace = utf8ToWrite.GetAvailableSpace();
            Utf8.TryWrite(availableSpace, CultureInfo.InvariantCulture, $"{value}", out int bytesWritten);
            utf8ToWrite.AddLen(bytesWritten);
            utf8ToWrite.GetPtr()[utf8ToWrite.GetLen()] = 0;
            return utf8ToWrite;
        }

        //---------

        // usados para o CalcFPS:

        public unsafe static Utf8ToWrite WriteFloatR(this Utf8ToWrite utf8ToWrite, float value)
        {
            var availableSpace = utf8ToWrite.GetAvailableSpace();
            Utf8.TryWrite(availableSpace, CultureInfo.InvariantCulture, $"{value:R}", out int bytesWritten);
            utf8ToWrite.AddLen(bytesWritten);
            utf8ToWrite.GetPtr()[utf8ToWrite.GetLen()] = 0;
            return utf8ToWrite;
        }

        public unsafe static Utf8ToWrite WriteFloatF0(this Utf8ToWrite utf8ToWrite, float value)
        {
            var availableSpace = utf8ToWrite.GetAvailableSpace();
            Utf8.TryWrite(availableSpace, CultureInfo.InvariantCulture, $"{value:F0}", out int bytesWritten);
            utf8ToWrite.AddLen(bytesWritten);
            utf8ToWrite.GetPtr()[utf8ToWrite.GetLen()] = 0;
            return utf8ToWrite;
        }

        public unsafe static Utf8ToWrite WriteFloatF1(this Utf8ToWrite utf8ToWrite, float value)
        {
            var availableSpace = utf8ToWrite.GetAvailableSpace();
            Utf8.TryWrite(availableSpace, CultureInfo.InvariantCulture, $"{value:F1}", out int bytesWritten);
            utf8ToWrite.AddLen(bytesWritten);
            utf8ToWrite.GetPtr()[utf8ToWrite.GetLen()] = 0;
            return utf8ToWrite;
        }

        public unsafe static Utf8ToWrite WriteDateTimeNow(this Utf8ToWrite utf8ToWrite)
        {
            var availableSpace = utf8ToWrite.GetAvailableSpace();
            Utf8.TryWrite(availableSpace, CultureInfo.InvariantCulture, $"{DateTime.Now:yyyy/MM/dd HH:mm:ss}", out int bytesWritten);
            utf8ToWrite.AddLen(bytesWritten);
            utf8ToWrite.GetPtr()[utf8ToWrite.GetLen()] = 0;
            return utf8ToWrite;
        }
    }
}
