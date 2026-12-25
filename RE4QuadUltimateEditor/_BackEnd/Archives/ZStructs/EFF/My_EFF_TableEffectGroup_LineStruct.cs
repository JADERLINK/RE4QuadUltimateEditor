using Archives.ZAttributes;
using SimpleEndianTypes;
using System.Runtime.InteropServices;

namespace Archives.ZStructs.EFF
{
    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct My_EFF_TableEffectGroup_LineStruct
    {
        [IsNotProperty]
        [FieldOffset(0)]
        public fixed byte FullArray[46]; // 48 - 2 Todos os campos disponiveis

        [FieldOffset(0x00)] //0x02 - 2
        public UInt16End UnknownX02__EffTableEffectGroup;

        [FieldOffset(0x02)] //0x04 - 2
        public UInt16End UnknownX04__EffTableEffectGroup;

        [FieldOffset(0x04)] //0x06 - 2
        public UInt16End UnknownX06__EffTableEffectGroup;

        [FieldOffset(0x06)] //0x08 - 2
        public UInt16End UnknownX08__EffTableEffectGroup;

        [FieldOffset(0x08)] //0x0A - 2
        public byte UnknownX0A__EffTableEffectGroup;

        [FieldOffset(0x09)] //0x0B - 2
        public byte UnknownX0B__EffTableEffectGroup;

        [FieldOffset(0x0A)] //0x0C - 2
        public FloatEnd Position_X__EffTableEffectGroup;

        [FieldOffset(0x0E)] //0x10 - 2
        public FloatEnd Position_Y__EffTableEffectGroup;

        [FieldOffset(0x12)] //0x14 - 2
        public FloatEnd Position_Z__EffTableEffectGroup;

        [FieldOffset(0x16)] //0x18 - 2
        public FloatEnd Angle_X__EffTableEffectGroup;

        [FieldOffset(0x1A)] //0x1C - 2
        public FloatEnd Angle_Y__EffTableEffectGroup;

        [FieldOffset(0x1E)] //0x20 - 2
        public FloatEnd Angle_Z__EffTableEffectGroup;

        [FieldOffset(0x22)] //0x24 - 2
        public byte UnknownX24__EffTableEffectGroup;

        [FieldOffset(0x23)] //0x25 - 2
        public byte UnknownX25__EffTableEffectGroup;

        [FieldOffset(0x24)] //0x26 - 2
        public ByteArray2 UnknownX26__EffTableEffectGroup;

        [FieldOffset(0x26)] //0x28 - 2
        public ByteArray4 UnknownX28__EffTableEffectGroup;

        [FieldOffset(0x2A)] //0x2C - 2
        public ByteArray4 UnknownX2C__EffTableEffectGroup;
    }
}
