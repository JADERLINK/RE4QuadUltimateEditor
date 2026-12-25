using Archives.ZAttributes;
using Archives.ZAttributes.SpecificProps;
using Archives.ZAttributes.SpecificProps.Category;
using SimpleEndianTypes;
using System.Runtime.InteropServices;

namespace Archives.ZStructs
{
    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct My_ETS_LineStruct
    {
        /*
        Informativos:
        Tamanhos dos arrry por versão do jogo e tipo de arquivo
        BIG      = 40   Big Endian = GC/WII/X360/PS3
        UHD      = 40
        PS4/NS   = 40
        PS2/2007 = 64
        */

        [IsNotProperty]
        [FieldOffset(0)]
        public fixed byte FullArray[64]; // Todos os campos disponiveis

        [IsNotProperty]
        [FieldOffset(0)]
        public fixed byte UhdArray[40]; // Uhd / PS4 / NS / BigEndian

        [IsNotProperty]
        [FieldOffset(0)]
        public fixed byte Ps2Array[64]; // 2007ps2

        [IgnoreThisAndUseSubFields]
        [LoadFieldIfEqualsAttIsRe4Version3(AttIsRe4Version3.UHD_PS4NS_BIG)]
        [FieldOffset(0)]
        public ETS_UHD_Representation ETS_UHD; // UHD/PS4/NS and Big Endian

        [IgnoreThisAndUseSubFields]
        [LoadFieldIfEqualsAttIsRe4Version3(AttIsRe4Version3.V2007PS2)]
        [FieldOffset(0)]
        public ETS_PS2_Representation ETS_PS2; // PS2 and 2007

        [IndentText(10)]
        [IgnoreThisAndUseSubFields]
        [Define_ETS_Category(Att_ETS_Category.Angle)]
        [FieldOffset(0x10)]
        public ETCM_Angle AngleForAll; // Para todos todos
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct ETS_UHD_Representation 
    {
        [IgnoreThisAndUseSubFields]
        [Define_ETS_Category(Att_ETS_Category.Indexs)]
        [FieldOffset(0x00)]
        public ETCM_First First;

        [IndentText(10)]
        [IgnoreThisAndUseSubFields]
        [Define_ETS_Category(Att_ETS_Category.UnusedScale)]
        [FieldOffset(0x04)]
        public ETCM_Unused_Scale ETCM_Unused_Scale;

        [IndentText(10)]
        [IgnoreThisAndUseSubFields]
        [Define_ETS_Category(Att_ETS_Category.Position)]
        [FieldOffset(0x1C)]
        public ObjectPositionStruct ObjectPosition;
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct ETS_PS2_Representation
    {
        [IndentText(10)]
        [IgnoreThisAndUseSubFields]
        [Define_ETS_Category(Att_ETS_Category.UnusedScale)]
        [FieldOffset(0x00)]
        public ETCM_Unused_Scale ETCM_Unused_Scale;

        [IndentText(10)]
        [Define_ETS_Category(Att_ETS_Category.UnusedValues)]
        [FieldOffset(0x0C)]
        public UInt32End ETCM_Unused_Scale_W;

        [IndentText(10)]
        [Define_ETS_Category(Att_ETS_Category.UnusedValues)]
        [FieldOffset(0x1C)]
        public UInt32End ETCM_Angle_W;

        [IndentText(10)]
        [IgnoreThisAndUseSubFields]
        [Define_ETS_Category(Att_ETS_Category.Position)]
        [FieldOffset(0x20)]
        public ObjectPositionStruct ObjectPosition;

        [IndentText(10)]
        [Define_ETS_Category(Att_ETS_Category.UnusedValues)]
        [FieldOffset(0x2C)]
        public UInt32End Object_Position_W;

        [IgnoreThisAndUseSubFields]
        [Define_ETS_Category(Att_ETS_Category.Indexs)]
        [FieldOffset(0x30)]
        public ETCM_First First;

        [IndentText(10)]
        [Define_ETS_Category(Att_ETS_Category.UnusedValues)]
        [FieldOffset(0x34)]
        public ByteArray4 ETCM_Unknown_TTJ;

        [IndentText(10)]
        [Define_ETS_Category(Att_ETS_Category.UnusedValues)]
        [FieldOffset(0x38)]
        public ByteArray4 ETCM_Unknown_TTH;

        [IndentText(10)]
        [Define_ETS_Category(Att_ETS_Category.UnusedValues)]
        [FieldOffset(0x3C)]
        public ByteArray4 ETCM_Unknown_TTG;
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct ETCM_First 
    {
        [FieldOffset(0x00)]
        public UInt16End EtcModel_ID;

        [IsAdvancedProperty] // tem que setar mais coisas
        [FieldOffset(0x02)]
        public UInt16End ETS_ID;
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct ETCM_Unused_Scale
    {
        [FieldOffset(0x00)]
        public FloatEnd ETCM_Unused_Scale_X;

        [FieldOffset(0x04)]
        public FloatEnd ETCM_Unused_Scale_Y;

        [FieldOffset(0x08)]
        public FloatEnd ETCM_Unused_Scale_Z;
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct ETCM_Angle
    {
        [FieldOffset(0x00)]
        public FloatEnd ETCM_Angle_X;

        [FieldOffset(0x04)]
        public FloatEnd ETCM_Angle_Y;

        [FieldOffset(0x08)]
        public FloatEnd ETCM_Angle_Z;
    }
}
