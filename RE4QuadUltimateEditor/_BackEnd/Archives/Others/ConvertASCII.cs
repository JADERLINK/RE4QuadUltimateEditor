using System;

namespace Archives.Others
{
    // usado https://en.wikipedia.org/wiki/Windows-1252
    // https://en.wikipedia.org/wiki/ISO/IEC_8859-1
    // https://www.charset.org/utf-8
    public static class ConvertASCII
    {
        public static int Ascii_To_Utf8_Title(ReadOnlySpan<byte> SourceAscii, Span<byte> DestUtf8) 
        {
            int j = 0;
            for (int i = 0; i < SourceAscii.Length; i++)
            {
                if (SourceAscii[i] == 0x25 || SourceAscii[i] == 0x23) // '%' or '#'
                {
                    DestUtf8[j] = 0x24;
                    j++;
                }
                else if (SourceAscii[i] <= 0x1F || (SourceAscii[i] >= 0x7F && SourceAscii[i] <= 0x9F) || SourceAscii[i] == 0xAD)
                {
                    DestUtf8[j] = 0x3F;
                    j++;
                }
                else if (SourceAscii[i] >= 0x20 && SourceAscii[i] <= 0x7E)
                {
                    DestUtf8[j] = SourceAscii[i];
                    j++;
                }
                else
                {
                    var v = Convert(SourceAscii[i]);
                    DestUtf8[j + 1] = (byte)(v & 0xFF);
                    DestUtf8[j] = (byte)(v >> 8 & 0xFF);
                    j += 2;
                }
            }
            return j;
        }

        public static int Ascii_To_Utf8_Display_Unformatable(ReadOnlySpan<byte> SourceAscii, Span<byte> DestUtf8)
        {
            int j = 0;
            for (int i = 0; i < SourceAscii.Length; i++)
            {
                if (SourceAscii[i] <= 0x1F || (SourceAscii[i] >= 0x7F && SourceAscii[i] <= 0x9F) || SourceAscii[i] == 0xAD)
                {
                    DestUtf8[j] = 0x3F;
                    j++;
                }
                else if (SourceAscii[i] >= 0x20 && SourceAscii[i] <= 0x7E)
                {
                    DestUtf8[j] = SourceAscii[i];
                    j++;
                }
                else
                {
                    var v = Convert(SourceAscii[i]);
                    DestUtf8[j + 1] = (byte)(v & 0xFF);
                    DestUtf8[j] = (byte)(v >> 8 & 0xFF);
                    j += 2;
                }
            }
            return j;
        }

        private static ushort Convert(byte c) 
        {
            return c switch
            {
                0xA0 => 0xC2A0,
                0xA1 => 0xC2A1,
                0xA2 => 0xC2A2,
                0xA3 => 0xC2A3,
                0xA4 => 0xC2A4,
                0xA5 => 0xC2A5,
                0xA6 => 0xC2A6,
                0xA7 => 0xC2A7,
                0xA8 => 0xC2A8,
                0xA9 => 0xC2A9,
                0xAA => 0xC2AA,
                0xAB => 0xC2AB,
                0xAC => 0xC2AC,
                0xAD => 0xC2AD,
                0xAE => 0xC2AE,
                0xAF => 0xC2AF,
                0xB0 => 0xC2B0,
                0xB1 => 0xC2B1,
                0xB2 => 0xC2B2,
                0xB3 => 0xC2B3,
                0xB4 => 0xC2B4,
                0xB5 => 0xC2B5,
                0xB6 => 0xC2B6,
                0xB7 => 0xC2B7,
                0xB8 => 0xC2B8,
                0xB9 => 0xC2B9,
                0xBA => 0xC2BA,
                0xBB => 0xC2BB,
                0xBC => 0xC2BC,
                0xBD => 0xC2BD,
                0xBE => 0xC2BE,
                0xBF => 0xC2BF,
                0xC0 => 0xC380,
                0xC1 => 0xC381,
                0xC2 => 0xC382,
                0xC3 => 0xC383,
                0xC4 => 0xC384,
                0xC5 => 0xC385,
                0xC6 => 0xC386,
                0xC7 => 0xC387,
                0xC8 => 0xC388,
                0xC9 => 0xC389,
                0xCA => 0xC38A,
                0xCB => 0xC38B,
                0xCC => 0xC38C,
                0xCD => 0xC38D,
                0xCE => 0xC38E,
                0xCF => 0xC38F,
                0xD0 => 0xC390,
                0xD1 => 0xC391,
                0xD2 => 0xC392,
                0xD3 => 0xC393,
                0xD4 => 0xC394,
                0xD5 => 0xC395,
                0xD6 => 0xC396,
                0xD7 => 0xC397,
                0xD8 => 0xC398,
                0xD9 => 0xC399,
                0xDA => 0xC39A,
                0xDB => 0xC39B,
                0xDC => 0xC39C,
                0xDD => 0xC39D,
                0xDE => 0xC39E,
                0xDF => 0xC39F,
                0xE0 => 0xC3A0,
                0xE1 => 0xC3A1,
                0xE2 => 0xC3A2,
                0xE3 => 0xC3A3,
                0xE4 => 0xC3A4,
                0xE5 => 0xC3A5,
                0xE6 => 0xC3A6,
                0xE7 => 0xC3A7,
                0xE8 => 0xC3A8,
                0xE9 => 0xC3A9,
                0xEA => 0xC3AA,
                0xEB => 0xC3AB,
                0xEC => 0xC3AC,
                0xED => 0xC3AD,
                0xEE => 0xC3AE,
                0xEF => 0xC3AF,
                0xF0 => 0xC3B0,
                0xF1 => 0xC3B1,
                0xF2 => 0xC3B2,
                0xF3 => 0xC3B3,
                0xF4 => 0xC3B4,
                0xF5 => 0xC3B5,
                0xF6 => 0xC3B6,
                0xF7 => 0xC3B7,
                0xF8 => 0xC3B8,
                0xF9 => 0xC3B9,
                0xFA => 0xC3BA,
                0xFB => 0xC3BB,
                0xFC => 0xC3BC,
                0xFD => 0xC3BD,
                0xFE => 0xC3BE,
                0xFF => 0xC3BF,
                _ => 0xC295,
            };
        }

    }
}
