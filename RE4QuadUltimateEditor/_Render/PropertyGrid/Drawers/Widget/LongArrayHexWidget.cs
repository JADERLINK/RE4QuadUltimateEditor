using ImGuiNET;
using System;
using System.Buffers.Text;
using System.Globalization;
using System.Text.Unicode;

namespace PropertyGrid.Drawers.Widget
{
    public class LongArrayHexWidget(string label, int bufferSize = 2048)
    {
        private readonly Utf8StringReadOnly _label = label;
        private readonly byte[] _buffer = new byte[bufferSize + 65]; // armazenado como texto, terminado com \0

        public unsafe bool DrawLongArrayHex(byte[] value, int realLength)
        {
            fixed (byte* ptr = _buffer)
            {
                var dest = new Span<byte>(ptr, _buffer.Length);
                int writtenTotal = 0;

                int counter = 0;
                foreach (var b in value)
                {
                    if (counter == realLength) { break; }

                    if (Utf8.TryWrite(dest.Slice(writtenTotal), CultureInfo.InvariantCulture, $"{b:X2}", out int written))
                    {
                        writtenTotal += written;
                    }

                    counter++;
                }
                ptr[writtenTotal] = 0;
            }

            int maxHex = Math.Min(value.Length, realLength) * 2;
            fixed (byte* lab = _label.AsSpan())
            fixed (byte* buf = _buffer)
            {
                var flags = ImGuiInputTextFlags.CharsHexadecimal | ImGuiInputTextFlags.CharsUppercase | ImGuiInputTextFlags.CallbackAlways;
                if (ImGuiNative.igInputText(lab, buf, (uint)_buffer.Length, flags, InsertMode.callbackHexDelegate, (void*)maxHex) != 0)
                {
                    var changed = (byte[])value.Clone();
                    if (TryParseHexToBytesPartial(changed))
                    {
                        changed.CopyTo(value, 0);
                        return true;
                    }
                }
            }
            return false;
        }

        private bool TryParseHexToBytesPartial(Span<byte> dest)
        {
            var source = _buffer;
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

        public unsafe bool DrawLongArrayHex(ref byte[] value, int limitEdit)
        {
            fixed (byte* ptr = _buffer)
            {
                var dest = new Span<byte>(ptr, _buffer.Length);
                int writtenTotal = 0;

                for (int i = 0; i < limitEdit && i < value.Length; i++)
                {
                    if (Utf8.TryWrite(dest.Slice(writtenTotal), CultureInfo.InvariantCulture, $"{value[i]:X2}", out int written))
                    {
                        writtenTotal += written;
                    }
                }
                ptr[writtenTotal] = 0;
            }

            int maxHex = Math.Min(value.Length, limitEdit) * 2;
            fixed (byte* lab = _label.AsSpan())
            fixed (byte* buf = _buffer)
            {
                var flags = ImGuiInputTextFlags.CharsHexadecimal | ImGuiInputTextFlags.CharsUppercase | ImGuiInputTextFlags.CallbackAlways;
                if (ImGuiNative.igInputText(lab, buf, (uint)_buffer.Length, flags, InsertMode.callbackHexDelegate, (void*)maxHex) != 0)
                {
                    var changed = (byte[])value.Clone();
                    if (TryParseHexToBytesPartial(changed))
                    {
                        changed.CopyTo(value, 0);
                        return true;
                    }
                }
            }
            return false;
        }
    }
}
