using Archives.ZAttributes;
using Archives.ZAttributes.NumberAttribute;
using SimpleEndianTypes;
using System.Runtime.InteropServices;

namespace Archives.ZStructs.EFF
{
    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct My_EFF_Table6_LineStruct
    {
        [IsNotProperty]
        [FieldOffset(0)]
        public fixed byte FullArray[32]; // Todos os campos disponiveis

        [DecNumber]
        [FieldOffset(0x00)]
        public UInt16End Texture_Height__EffTable6;

        [DecNumber]
        [FieldOffset(0x02)]
        public UInt16End Texture_Width__EffTable6;

        [DecNumber]
        [FieldOffset(0x04)]
        public UInt16End Effect_Height__EffTable6;

        [DecNumber]
        [FieldOffset(0x06)]
        public UInt16End Effect_Width__EffTable6;

        [DecNumber]
        [FieldOffset(0x08)]
        public UInt16End Texture_Count__EffTable6;

        [FieldOffset(0x0A)]
        public byte Offset0x0A__EffTable6;

        [FieldOffset(0x0B)]
        public byte Offset0x0B__EffTable6;

        [FieldOffset(0x0C)]
        public ByteArray4 Offset0x0C__EffTable6;

        [FieldOffset(0x10)]
        public ByteArray4 Offset0x10__EffTable6;

        [FieldOffset(0x14)]
        public ByteArray4 Offset0x14__EffTable6;

        [FieldOffset(0x18)]
        public ByteArray4 Offset0x18__EffTable6;

        [FieldOffset(0x1C)]
        public ByteArray4 Offset0x1C__EffTable6;
    }
}
