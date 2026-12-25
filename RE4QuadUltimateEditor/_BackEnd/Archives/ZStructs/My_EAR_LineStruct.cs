using Archives.ZAttributes;
using Archives.ZAttributes.SpecificProps.Category;
using SimpleEndianTypes;
using System.Runtime.InteropServices;

namespace Archives.ZStructs
{
    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct My_EAR_LineStruct
    {
        /*
        Informativos:
        EAR todas as versões 152 bytes para cada linha;
        */

        [IsNotProperty]
        [FieldOffset(0)]
        public fixed byte FullArray[152]; // Todos os campos disponiveis

        [IgnoreThisAndUseSubFields]
        [FieldOffset(0)]
        public EAR_Representation EAR;
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct EAR_Representation
    {
        [FieldOffset(0x00)]
        public byte EAR_FirstIndex;

        [FieldOffset(0x01)]
        public byte EAR_Offset_0x01;

        [FieldOffset(0x02)]
        public byte EAR_Link_ID;

        [FieldOffset(0x03)]
        public byte EAR_Offset_0x02;

        [Define_ESAR_Category(Att_ESAR_Category.TriggerZone)]
        [IgnoreThisAndUseSubFields]
        [FieldOffset(0x04)]
        public TriggerZoneStruct TriggerZone;

        [FieldOffset(0x34)]
        public UInt32End EAR_Fog_Toggle;

        [Define_ESAR_Category(Att_ESAR_Category.UnknownValues)]
        [IgnoreThisAndUseSubFields]
        [FieldOffset(0x38)]
        public EAR_UNK EAR_UNK;
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct EAR_UNK
    {
        [FieldOffset(0x00)]
        public ByteArray4 UNK_Offset_0x38;

        [FieldOffset(0x04)]
        public ByteArray4 UNK_Offset_0x3C;

        [FieldOffset(0x08)]
        public ByteArray4 UNK_Offset_0x40;

        [FieldOffset(0x0C)]
        public ByteArray4 UNK_Offset_0x44;

        [FieldOffset(0x10)]
        public ByteArray4 UNK_Offset_0x48;

        [FieldOffset(0x14)]
        public ByteArray4 UNK_Offset_0x4C;

        [FieldOffset(0x18)]
        public ByteArray4 UNK_Offset_0x50;

        [FieldOffset(0x1C)]
        public ByteArray4 UNK_Offset_0x54;

        [FieldOffset(0x20)]
        public ByteArray4 UNK_Offset_0x58;

        [FieldOffset(0x24)]
        public ByteArray4 UNK_Offset_0x5C;

        [FieldOffset(0x28)]
        public ByteArray4 UNK_Offset_0x60;

        [FieldOffset(0x2C)]
        public ByteArray4 UNK_Offset_0x64;

        [FieldOffset(0x30)]
        public ByteArray4 UNK_Offset_0x68;

        [FieldOffset(0x34)]
        public ByteArray4 UNK_Offset_0x6C;

        [FieldOffset(0x38)]
        public ByteArray4 UNK_Offset_0x70;

        [FieldOffset(0x3C)]
        public ByteArray4 UNK_Offset_0x74;

        [FieldOffset(0x40)]
        public ByteArray4 UNK_Offset_0x78;

        [FieldOffset(0x44)]
        public ByteArray4 UNK_Offset_0x7C;

        [FieldOffset(0x48)]
        public ByteArray4 UNK_Offset_0x80;

        [FieldOffset(0x4C)]
        public ByteArray4 UNK_Offset_0x84;

        [FieldOffset(0x50)]
        public ByteArray4 UNK_Offset_0x88;

        [FieldOffset(0x54)]
        public ByteArray4 UNK_Offset_0x8C;

        [FieldOffset(0x58)]
        public ByteArray4 UNK_Offset_0x90;

        [FieldOffset(0x5C)]
        public ByteArray4 UNK_Offset_0x94;
    }

}
