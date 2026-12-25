using Archives.ZAttributes;
using SimpleEndianTypes;
using System.Runtime.InteropServices;

namespace Archives.ZStructs.EFF
{
    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct My_EFF_Table9_LineStruct
    {
        [IsNotProperty]
        [FieldOffset(0)]
        public fixed byte FullArray[40]; // Todos os campos disponiveis

        [IgnoreThisAndUseSubFields]
        [FieldOffset(0x00)]
        public ObjectPositionStruct Position__EffTable9;

        [IgnoreThisAndUseSubFields]
        [FieldOffset(0x0C)]
        public Handle0Struct Handle0__EffTable9;

        [IgnoreThisAndUseSubFields]
        [FieldOffset(0x18)]
        public Handle1Struct Handle1__EffTable9;

        [FieldOffset(0x24)]
        public FloatEnd Offset0x24__EffTable9;
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct Handle0Struct
    {
        [IsNotProperty]
        [FieldOffset(0x00)]
        public fixed byte FullArray[0x0C];

        [FieldOffset(0x00)]
        public FloatEnd Handle0_X;

        [FieldOffset(0x04)]
        public FloatEnd Handle0_Y;

        [FieldOffset(0x08)]
        public FloatEnd Handle0_Z;
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct Handle1Struct
    {
        [IsNotProperty]
        [FieldOffset(0x00)]
        public fixed byte FullArray[0x0C];

        [FieldOffset(0x00)]
        public FloatEnd Handle1_X;

        [FieldOffset(0x04)]
        public FloatEnd Handle1_Y;

        [FieldOffset(0x08)]
        public FloatEnd Handle1_Z;
    }
}
