using Archives.ZAttributes;
using SimpleEndianTypes;
using System.Runtime.InteropServices;

namespace Archives.ZStructs.EFF
{
    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct My_EFF_Table0_LineStruct
    {
        [IsNotProperty]
        [FieldOffset(0)]
        public fixed byte FullArray[8]; // Todos os campos disponiveis

        [FieldOffset(0x00)]
        public UInt16End Offset0x00__EffTable0;

        [FieldOffset(0x02)]
        public UInt16End Offset0x02__EffTable0;

        [FieldOffset(0x04)]
        public UInt16End Offset0x04__EffTable0;

        [FieldOffset(0x06)]
        public UInt16End Offset0x06__EffTable0;
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct My_EFF_Table1_LineStruct
    {
        [IsNotProperty]
        [FieldOffset(0)]
        public fixed byte FullArray[8]; // Todos os campos disponiveis

        [FieldOffset(0x00)]
        public UInt16End Offset0x00__EffTable1;

        [FieldOffset(0x02)]
        public UInt16End Offset0x02__EffTable1;

        [FieldOffset(0x04)]
        public UInt16End Offset0x04__EffTable1;

        [FieldOffset(0x06)]
        public UInt16End Offset0x06__EffTable1;
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct My_EFF_Table2_LineStruct
    {
        [IsNotProperty]
        [FieldOffset(0)]
        public fixed byte FullArray[8]; // Todos os campos disponiveis

        [FieldOffset(0x00)]
        public UInt16End Offset0x00__EffTable2;

        [FieldOffset(0x02)]
        public UInt16End Offset0x02__EffTable2;

        [FieldOffset(0x04)]
        public UInt16End Offset0x04__EffTable2;

        [FieldOffset(0x06)]
        public UInt16End Offset0x06__EffTable2;
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct My_EFF_Table3_LineStruct
    {
        [IsNotProperty]
        [FieldOffset(0)]
        public fixed byte FullArray[8]; // Todos os campos disponiveis

        [FieldOffset(0x00)]
        public UInt16End Offset0x00__EffTable3;

        [FieldOffset(0x02)]
        public UInt16End Offset0x02__EffTable3;

        [FieldOffset(0x04)]
        public UInt16End Offset0x04__EffTable3;

        [FieldOffset(0x06)]
        public UInt16End Offset0x06__EffTable3;
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct My_EFF_Table4_LineStruct
    {
        [IsNotProperty]
        [FieldOffset(0)]
        public fixed byte FullArray[8]; // Todos os campos disponiveis

        [FieldOffset(0x00)]
        public UInt16End Offset0x00__EffTable4;

        [FieldOffset(0x02)]
        public UInt16End Offset0x02__EffTable4;

        [FieldOffset(0x04)]
        public UInt16End Offset0x04__EffTable4;

        [FieldOffset(0x06)]
        public UInt16End Offset0x06__EffTable4;
    }
}
