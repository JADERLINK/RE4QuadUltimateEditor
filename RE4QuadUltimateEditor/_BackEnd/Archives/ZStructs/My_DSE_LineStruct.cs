using Archives.ZAttributes;
using SimpleEndianTypes;
using System.Runtime.InteropServices;

namespace Archives.ZStructs
{
    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct My_DSE_LineStruct
    {
        /*
        Informativos:
        DSE todas as versões 12 bytes para cada linha;     
        */

        [IsNotProperty]
        [FieldOffset(0)]
        public fixed byte FullArray[12]; // Todos os campos disponiveis

        [FieldOffset(0x00)]
        public UInt16End Room_ID;

        [FieldOffset(0x02)]
        public UInt16End Sound_ID_0;

        [FieldOffset(0x04)]
        public UInt16End Sound_ID_1;

        [FieldOffset(0x06)]
        public UInt16End Sound_ID_2;

        [FieldOffset(0x08)]
        public UInt16End Sound_ID_3;

        [FieldOffset(0x0A)]
        public UInt16End Sound_ID_4;
    }
}
