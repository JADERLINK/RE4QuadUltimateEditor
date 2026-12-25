using Archives.ZAttributes;
using Archives.ZAttributes.SpecificProps.Double;
using SimpleEndianTypes;
using System.Runtime.InteropServices;

namespace Archives.ZStructs
{
    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct My_EMI_LineStruct
    {
        /*
        Informativos:
        EMI todas as versões 64 bytes para cada linha;
        */

        [IsNotProperty]
        [FieldOffset(0)]
        public fixed byte FullArray[64]; // Todos os campos disponiveis

        [DefineDoubleCategory(AttDoubleCategory.UHD)]
        [DefineDoublePropType(DoublePropType.UHD)]
        [IgnoreThisAndUseSubFields]
        [FieldOffset(0)]
        public EMI_UHD_Representation EMI_UHD; // UHD/PS4/NS and Big Endian

        [DefineDoubleCategory(AttDoubleCategory.PS2)]
        [DefineDoublePropType(DoublePropType.PS2)]
        [IgnoreThisAndUseSubFields]
        [FieldOffset(0)]
        public EMI_PS2_Representation EMI_PS2; // PS2 and 2007

        [DefineDoubleCategory(AttDoubleCategory.UNK_PADDING)]
        [DefineDoublePropType(DoublePropType.ALL)]
        [IgnoreThisAndUseSubFields]
        [FieldOffset(0x18)]
        public EMI_Padding_Fields Padding_Fields; //todos
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct EMI_UHD_Representation 
    {
        [IgnoreThisAndUseSubFields]
        [FieldOffset(0x00)]
        public EMI_Part1 EMI_part1;

        [IgnoreThisAndUseSubFields]
        [FieldOffset(0x04)]
        public ObjectPositionStruct EMI_Position;

        [FieldOffset(0x10)]
        public FloatEnd EMI_AngleY; //float Dir;

        [DefineDoubleCategory(AttDoubleCategory.UNK_PADDING)]
        [FieldOffset(0x14)]
        public ByteArray4 EMI_Padding_0;
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct EMI_PS2_Representation
    {
        [IgnoreThisAndUseSubFields]
        [FieldOffset(0x00)]
        public ObjectPositionStruct EMI_Position;

        [FieldOffset(0x0C)]
        public ByteArray4 Object_Position_W;

        [FieldOffset(0x10)]
        public FloatEnd EMI_AngleY; // float Dir;

        [IgnoreThisAndUseSubFields]
        [FieldOffset(0x14)]
        public EMI_Part1 EMI_part1;
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct EMI_Part1 
    {
        [FieldOffset(0x00)]
        public byte EMI_WorkType;

        [FieldOffset(0x01)]
        public byte EMI_Work0;

        [FieldOffset(0x02)]
        public byte EMI_Work1;

        [FieldOffset(0x03)]
        public byte EMI_Work2;
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct EMI_Padding_Fields 
    {
        [FieldOffset(0x00)]
        public ByteArray4 EMI_Padding_1;

        [FieldOffset(0x04)]
        public ByteArray4 EMI_Padding_2;

        [FieldOffset(0x08)]
        public ByteArray4 EMI_Padding_3;

        [FieldOffset(0x0C)]
        public ByteArray4 EMI_Padding_4;

        [FieldOffset(0x10)]
        public ByteArray4 EMI_Padding_5;

        [FieldOffset(0x14)]
        public ByteArray4 EMI_Padding_6;

        [FieldOffset(0x18)]
        public ByteArray4 EMI_Padding_7;

        [FieldOffset(0x1C)]
        public ByteArray4 EMI_Padding_8;

        [FieldOffset(0x20)]
        public ByteArray4 EMI_Padding_9;

        [FieldOffset(0x24)]
        public ByteArray4 EMI_Padding_A;
    }

}
