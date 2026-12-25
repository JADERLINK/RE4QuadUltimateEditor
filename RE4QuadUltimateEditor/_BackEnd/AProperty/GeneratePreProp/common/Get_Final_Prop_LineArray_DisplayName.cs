using Re4QuadLangSRC;
using Re4QuadSRC.Enums;
using SimpleEndianBinaryIO;
using System;

namespace AProperty.GeneratePreProp.common
{
    public static class Get_Final_Prop_LineArray_DisplayName
    {
        public static Func<ReadOnlySpan<char>> WithOnlyEndianness(Func<Endianness> endian, int length)
        {
            string big = $"{LangText.Prop_LineArray_DisplayName} [Hex] (Byte[{length:D1}]) {{Big Endian}}";
            string little = $"{LangText.Prop_LineArray_DisplayName} [Hex] (Byte[{length:D1}]) {{Little Endian}}";

            Func<ReadOnlySpan<char>> label = () =>
            {
                return endian() == Endianness.LittleEndian ? little : big;
            };

            return label;
        }

        public static Func<ReadOnlySpan<char>> For_IsRe4Version3(Func<IsRe4Version3> getIsRe4Version3, int length) 
        {
            string big = $"{LangText.Prop_LineArray_DisplayName} [Hex] (Byte[{length:D1}]) {{Big Endian}}";
            string little_PS2 = $"{LangText.Prop_LineArray_DisplayName} [Hex] (Byte[{length:D1}]) {{Little Endian | V2007/PS2}}";
            string little_UHD = $"{LangText.Prop_LineArray_DisplayName} [Hex] (Byte[{length:D1}]) {{Little Endian | UHD/PS4/NS}}";

            Func<ReadOnlySpan<char>> label = () =>
            {
                var version = getIsRe4Version3();
                return version switch
                {
                    IsRe4Version3.V2007PS2 => little_PS2,
                    IsRe4Version3.UHD_PS4NS => little_UHD,
                    IsRe4Version3.BIG_ENDIAN => big,
                    _ => string.Empty,
                };
            };

            return label;
        }

    }
}
