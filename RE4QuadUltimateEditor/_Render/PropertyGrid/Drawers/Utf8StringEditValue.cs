using System;
using System.Buffers.Text;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.Unicode;

namespace PropertyGrid.Drawers
{
    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct Utf8StringEditValue
    {
        [FieldOffset(0)]
        public fixed byte ByteArray[512];

        [FieldOffset(512)]
        public ushort Length;

        public ReadOnlySpan<byte> AsSpan()
        {
            return MemoryMarshal.CreateReadOnlySpan(ref Unsafe.AsRef(in ByteArray[0]), Length + 1);
        }

        public void Clear()
        {
            Length = 0;
            ByteArray[0] = 0;
        }

        public void UpdateLength()
        {
            ushort newLen = 0;
            while (ByteArray[newLen] != 0 && newLen < 511) { newLen++; }
            Length = newLen;
        }

        public void Write(string text)
        {
            fixed (byte* ptr = ByteArray)
            {
                var availableSpace = new Span<byte>(ptr, 511).Slice(Length);
                Utf8.FromUtf16(text.AsSpan(), availableSpace, out int charsRead, out int bytesWritten);
                Length += (ushort)bytesWritten;
                ptr[Length] = 0;
            }
        }

        public void WriteDecimal(decimal value)
        {
            fixed (byte* ptr = ByteArray)
            {
                var availableSpace = new Span<byte>(ptr, 511).Slice(Length);
                Utf8.TryWrite(availableSpace, CultureInfo.InvariantCulture, $"{value:0.######}", out int bytesWritten);
                Length += (ushort)bytesWritten;
                ptr[Length] = 0;
            }
        }

        public bool TryToDecimal(out decimal result)
        {
            return Utf8Parser.TryParse(AsSpan(), out result, out _);
        }

        public void WriteFloat(float value)
        {
            fixed (byte* ptr = ByteArray)
            {
                var availableSpace = new Span<byte>(ptr, 511).Slice(Length);

                // 1. Tenta formatar com "R" (Round-trip) primeiro para ver se tem exponencial
                // Usamos um buffer temporário pequeno para checar a presença de 'E'
                Span<byte> temp = stackalloc byte[32];
                if (Utf8.TryWrite(temp, CultureInfo.InvariantCulture, $"{value:R}", out int tempWritten))
                {
                    // Se contém 'E' ou 'e', usamos a lógica de formatação fixa "F9"
                    if (temp.Slice(0, tempWritten).IndexOfAny((byte)'E', (byte)'e') >= 0)
                    {
                        if (Utf8.TryWrite(availableSpace, CultureInfo.InvariantCulture, $"{value:F9}", out int bytesWritten))
                        {
                            // Lógica de "Trim" de zeros diretamente no Span
                            int end = bytesWritten - 1;
                            while (end > 0 && availableSpace[end] == (byte)'0' && availableSpace[end - 1] != (byte)'.')
                            {
                                end--;
                            }

                            int finalLen = (availableSpace[end] == (byte)'.') ? end + 2 : end + 1;
                            Length += (ushort)finalLen;
                        }
                    }
                    else
                    {
                        // Se não tem exponencial, usamos o "R" que já calculamos no temp
                        temp.Slice(0, tempWritten).CopyTo(availableSpace);
                        int currentLen = tempWritten;

                        // Se não tem ponto decimal (é inteiro), adicionamos ".0"
                        if (temp.Slice(0, tempWritten).IndexOf((byte)'.') < 0)
                        {
                            availableSpace[currentLen++] = (byte)'.';
                            availableSpace[currentLen++] = (byte)'0';
                        }
                        Length += (ushort)currentLen;
                    }
                }

                // Garante o null terminator para o ImGui
                ptr[Length] = 0;
            }
        }

        public bool TryToFloat(out float result)
        {
            return Utf8Parser.TryParse(AsSpan(), out result, out _);
        }

        //decimal
        public void WriteDec(ulong value) => WriteIntegerDec(value);
        public void WriteDec(long value) => WriteIntegerDec(value);
        public void WriteDec(uint value) => WriteIntegerDec(value);
        public void WriteDec(int value) => WriteIntegerDec(value);
        public void WriteDec(ushort value) => WriteIntegerDec(value);
        public void WriteDec(short value) => WriteIntegerDec(value);
        public void WriteDec(byte value) => WriteIntegerDec(value);
        public void WriteDec(sbyte value) => WriteIntegerDec(value);

        // --- Métodos de Escrita Genéricos para Inteiros ---
        public void WriteIntegerDec<T>(T value) where T : IFormattable
        {
            fixed (byte* ptr = ByteArray)
            {
                var availableSpace = new Span<byte>(ptr, 511).Slice(Length);
                if (Utf8.TryWrite(availableSpace, CultureInfo.InvariantCulture, $"{value}", out int bytesWritten))
                {
                    Length += (ushort)bytesWritten;
                    ptr[Length] = 0;
                }
            }
        }

        // --- Métodos de Parsing (TryTo...) ---
        public bool TryToLongDec(out long result) => Utf8Parser.TryParse(AsSpan(), out result, out _);
        public bool TryToULongDec(out ulong result) => Utf8Parser.TryParse(AsSpan(), out result, out _);
        public bool TryToIntDec(out int result) => Utf8Parser.TryParse(AsSpan(), out result, out _);
        public bool TryToUIntDec(out uint result) => Utf8Parser.TryParse(AsSpan(), out result, out _);
        public bool TryToShortDec(out short result) => Utf8Parser.TryParse(AsSpan(), out result, out _);
        public bool TryToUShortDec(out ushort result) => Utf8Parser.TryParse(AsSpan(), out result, out _);
        public bool TryToByteDec(out byte result) => Utf8Parser.TryParse(AsSpan(), out result, out _);
        public bool TryToSByteDec(out sbyte result) => Utf8Parser.TryParse(AsSpan(), out result, out _);

        public void WriteHex(ulong value)
        {
            fixed (byte* ptr = ByteArray)
            {
                var array = new Span<byte>(ptr, 511).Slice(Length);
                if (Utf8.TryWrite(array, CultureInfo.InvariantCulture, $"{value:X16}", out int bytesWritten))
                {
                    Length += (ushort)bytesWritten;
                    ptr[Length] = 0;
                }
            }
        }
        public void WriteHex(long value)
        {
            fixed (byte* ptr = ByteArray)
            {
                var array = new Span<byte>(ptr, 511).Slice(Length);
                if (Utf8.TryWrite(array, CultureInfo.InvariantCulture, $"{value:X16}", out int bytesWritten))
                {
                    Length += (ushort)bytesWritten;
                    ptr[Length] = 0;
                }
            }
        }
        public void WriteHex(uint value)
        {
            fixed (byte* ptr = ByteArray)
            {
                var array = new Span<byte>(ptr, 511).Slice(Length);
                if (Utf8.TryWrite(array, CultureInfo.InvariantCulture, $"{value:X8}", out int bytesWritten))
                {
                    Length += (ushort)bytesWritten;
                    ptr[Length] = 0;
                }
            }
        }
        public void WriteHex(int value)
        {
            fixed (byte* ptr = ByteArray)
            {
                var array = new Span<byte>(ptr, 511).Slice(Length);
                if (Utf8.TryWrite(array, CultureInfo.InvariantCulture, $"{value:X8}", out int bytesWritten))
                {
                    Length += (ushort)bytesWritten;
                    ptr[Length] = 0;
                }
            }
        }
        public void WriteHex(ushort value)
        {
            fixed (byte* ptr = ByteArray)
            {
                var array = new Span<byte>(ptr, 511).Slice(Length);
                if (Utf8.TryWrite(array, CultureInfo.InvariantCulture, $"{value:X4}", out int bytesWritten))
                {
                    Length += (ushort)bytesWritten;
                    ptr[Length] = 0;
                }
            }
        }
        public void WriteHex(short value)
        {
            fixed (byte* ptr = ByteArray)
            {
                var array = new Span<byte>(ptr, 511).Slice(Length);
                if (Utf8.TryWrite(array, CultureInfo.InvariantCulture, $"{value:X4}", out int bytesWritten))
                {
                    Length += (ushort)bytesWritten;
                    ptr[Length] = 0;
                }
            }
        }
        public void WriteHex(byte value)
        {
            fixed (byte* ptr = ByteArray)
            {
                var array = new Span<byte>(ptr, 511).Slice(Length);
                if (Utf8.TryWrite(array, CultureInfo.InvariantCulture, $"{value:X2}", out int bytesWritten))
                {
                    Length += (ushort)bytesWritten;
                    ptr[Length] = 0;
                }
            }
        }
        public void WriteHex(sbyte value)
        {
            fixed (byte* ptr = ByteArray)
            {
                var array = new Span<byte>(ptr, 511).Slice(Length);
                if (Utf8.TryWrite(array, CultureInfo.InvariantCulture, $"{value:X2}", out int bytesWritten))
                {
                    Length += (ushort)bytesWritten;
                    ptr[Length] = 0;
                }
            }
        }

        // Leituras Hex específicas (O 'X' no TryParse indica base 16)
        public bool TryToByteHex(out byte res) => Utf8Parser.TryParse(AsSpan(), out res, out _, 'X');
        public bool TryToSByteHex(out sbyte res) => Utf8Parser.TryParse(AsSpan(), out res, out _, 'X');
        public bool TryToUShortHex(out ushort res) => Utf8Parser.TryParse(AsSpan(), out res, out _, 'X');
        public bool TryToShortHex(out short res) => Utf8Parser.TryParse(AsSpan(), out res, out _, 'X');
        public bool TryToUIntHex(out uint res) => Utf8Parser.TryParse(AsSpan(), out res, out _, 'X');
        public bool TryToIntHex(out int res) => Utf8Parser.TryParse(AsSpan(), out res, out _, 'X');
        public bool TryToULongHex(out ulong res) => Utf8Parser.TryParse(AsSpan(), out res, out _, 'X');
        public bool TryToLongHex(out long res) => Utf8Parser.TryParse(AsSpan(), out res, out _, 'X');

        // byteArray
        public unsafe void WriteBytesHex(ReadOnlySpan<byte> bytes)
        {
            fixed (byte* ptr = ByteArray)
            {
                var dest = new Span<byte>(ptr, 511).Slice(Length);
                int writtenTotal = 0;

                foreach (var b in bytes)
                {
                    if (Utf8.TryWrite(dest.Slice(writtenTotal), CultureInfo.InvariantCulture, $"{b:X2}", out int written))
                    {
                        writtenTotal += written;
                    }
                }

                Length += (ushort)writtenTotal;
                ptr[Length] = 0;
            }
        }

        public unsafe void WriteBytesHexUnsafe(byte* _bytes, int _length)
        {
            fixed (byte* ptr = ByteArray)
            {
                var dest = new Span<byte>(ptr, 511).Slice(Length);
                int writtenTotal = 0;

                for (int i = 0; i < _length; i++) 
                {
                    if (Utf8.TryWrite(dest.Slice(writtenTotal), CultureInfo.InvariantCulture, $"{_bytes[i]:X2}", out int written))
                    {
                        writtenTotal += written;
                    }
                }

                Length += (ushort)writtenTotal;
                ptr[Length] = 0;
            }
        }

        public bool TryParseHexToBytesPartial(Span<byte> dest)
        {
            var source = AsSpan();
            int availableChars = source.Length;
            int CharsToProcess = Math.Min(dest.Length * 2, availableChars);

            int i = 0;
            for (int c = 0; c < CharsToProcess; c++)
            {
                Span<byte> hexPair = [source[c]];

                if (Utf8Parser.TryParse(hexPair, out byte b, out _, 'X'))
                {
                    if (c % 2 == 0) // primeiro
                    {
                        dest[i] = (byte)(dest[i] & 0x0F);
                        dest[i] = (byte)(dest[i] + (b << 4));
                    }
                    else // segundo
                    {
                        dest[i] = (byte)(dest[i] & 0xF0);
                        dest[i] = (byte)(dest[i] + b);

                        i++;
                    }
                }
            }

            return CharsToProcess > 0;
        }


    }
}
