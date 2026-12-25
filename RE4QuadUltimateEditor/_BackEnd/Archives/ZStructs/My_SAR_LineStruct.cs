using Archives.ZAttributes;
using Archives.ZAttributes.SpecificProps.Category;
using SimpleEndianTypes;
using System.Runtime.InteropServices;

namespace Archives.ZStructs
{
    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct My_SAR_LineStruct
    {
        /*
        Informativos:
        SAR todas as versões 216 bytes para cada linha;
        */

        [IsNotProperty]
        [FieldOffset(0)]
        public fixed byte FullArray[216]; // Todos os campos disponiveis

        [IgnoreThisAndUseSubFields]
        [FieldOffset(0)]
        public SAR_Representation SAR;
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct SAR_Representation 
    {
        [FieldOffset(0x00)]
        public byte SAR_FirstIndex;

        [FieldOffset(0x01)]
        public byte SAR_Offset_0x01;

        [FieldOffset(0x02)]
        public byte SAR_Light_For_Player;

        [FieldOffset(0x03)]
        public byte SAR_Light_For_Enemies;

        [Define_ESAR_Category(Att_ESAR_Category.TriggerZone)]
        [IgnoreThisAndUseSubFields]
        [FieldOffset(0x04)]
        public TriggerZoneStruct TriggerZone;

        [FieldOffset(0x34)]
        public ByteArray4 SAR_Offset_0x34;

        [FieldOffset(0x38)]
        public byte SAR_INTENSITY_OF_THE_LIGHT_MASK;

        [FieldOffset(0x39)]
        public byte SAR_LIGHT_TOTALLY_DEACTIVATED;

        [FieldOffset(0x3A)]
        public ByteArray2 SAR_Offset_0x3A;

        [Define_ESAR_Category(Att_ESAR_Category.UnknownValues)]
        [IgnoreThisAndUseSubFields]
        [FieldOffset(0x3C)]
        public SAR_UNK SAR_UNK;
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct SAR_UNK
    {
        [FieldOffset(0x00)]
        public ByteArray4 UNK_Offset_0x3C;

        [FieldOffset(0x04)]
        public ByteArray4 UNK_Offset_0x40;

        [FieldOffset(0x08)]
        public ByteArray4 UNK_Offset_0x44;

        [FieldOffset(0x0C)]
        public ByteArray4 UNK_Offset_0x48;

        [FieldOffset(0x10)]
        public ByteArray4 UNK_Offset_0x4C;

        [FieldOffset(0x14)]
        public ByteArray4 UNK_Offset_0x50;

        [FieldOffset(0x18)]
        public ByteArray4 UNK_Offset_0x54;

        [FieldOffset(0x1C)]
        public ByteArray4 UNK_Offset_0x58;

        [FieldOffset(0x20)]
        public ByteArray4 UNK_Offset_0x5C;

        [FieldOffset(0x24)]
        public ByteArray4 UNK_Offset_0x60;

        [FieldOffset(0x28)]
        public ByteArray4 UNK_Offset_0x64;

        [FieldOffset(0x2C)]
        public ByteArray4 UNK_Offset_0x68;

        [FieldOffset(0x30)]
        public ByteArray4 UNK_Offset_0x6C;

        [FieldOffset(0x34)]
        public ByteArray4 UNK_Offset_0x70;

        [FieldOffset(0x38)]
        public ByteArray4 UNK_Offset_0x74;

        [FieldOffset(0x3C)]
        public ByteArray4 UNK_Offset_0x78;

        [FieldOffset(0x40)]
        public ByteArray4 UNK_Offset_0x7C;

        [FieldOffset(0x44)]
        public ByteArray4 UNK_Offset_0x80;

        [FieldOffset(0x48)]
        public ByteArray4 UNK_Offset_0x84;

        [FieldOffset(0x4C)]
        public ByteArray4 UNK_Offset_0x88;

        [FieldOffset(0x50)]
        public ByteArray4 UNK_Offset_0x8C;

        [FieldOffset(0x54)]
        public ByteArray4 UNK_Offset_0x90;

        [FieldOffset(0x58)]
        public ByteArray4 UNK_Offset_0x94;

        [FieldOffset(0x5C)]
        public ByteArray4 UNK_Offset_0x98;

        [FieldOffset(0x60)]
        public ByteArray4 UNK_Offset_0x9C;

        [FieldOffset(0x64)]
        public ByteArray4 UNK_Offset_0xA0;

        [FieldOffset(0x68)]
        public ByteArray4 UNK_Offset_0xA4;

        [FieldOffset(0x6C)]
        public ByteArray4 UNK_Offset_0xA8;

        [FieldOffset(0x70)]
        public ByteArray4 UNK_Offset_0xAC;

        [FieldOffset(0x74)]
        public ByteArray4 UNK_Offset_0xB0;

        [FieldOffset(0x78)]
        public ByteArray4 UNK_Offset_0xB4;

        [FieldOffset(0x7C)]
        public ByteArray4 UNK_Offset_0xB8;

        [FieldOffset(0x80)]
        public ByteArray4 UNK_Offset_0xBC;

        [FieldOffset(0x84)]
        public ByteArray4 UNK_Offset_0xC0;

        [FieldOffset(0x88)]
        public ByteArray4 UNK_Offset_0xC4;

        [FieldOffset(0x8C)]
        public ByteArray4 UNK_Offset_0xC8;

        [FieldOffset(0x90)]
        public ByteArray4 UNK_Offset_0xCC;

        [FieldOffset(0x94)]
        public ByteArray4 UNK_Offset_0xD0;

        [FieldOffset(0x98)]
        public ByteArray4 UNK_Offset_0xD4;
    }


}
