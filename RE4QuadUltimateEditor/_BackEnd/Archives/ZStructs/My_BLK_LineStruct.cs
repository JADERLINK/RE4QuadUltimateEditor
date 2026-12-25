using Archives.ZAttributes;
using Archives.ZAttributes.SpecificProps;
using Archives.ZAttributes.SpecificProps.Category;
using SimpleEndianTypes;
using System.Runtime.InteropServices;

namespace Archives.ZStructs
{
    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct My_BLK_Table2_Area_LineStruct
    {
        /*
        Informativos:
        Tamanhos dos arrry por versão do jogo
        BIG    = 56   Big Endian = GC/WII/X360/PS3
        UHD    = 56
        PS4/NS = 64   esse é maior
        */

        [IsNotProperty]
        [FieldOffset(0)]
        public fixed byte FullArray[64]; // Todos os campos disponiveis

        [IsNotProperty]
        [FieldOffset(0)]
        public fixed byte UhdArray[56]; // Uhd e BigEndian

        [IsNotProperty]
        [FieldOffset(0)]
        public fixed byte Ps4NsArray[64]; // ps4ns

        [LoadFieldIfEqualsRe4VersionBLK(BLKVersion.UHD_BIG)]
        [IgnoreThisAndUseSubFields]
        [FieldOffset(0)]
        public My_BLK_Table2_Area_UHD Table2_UHD; // UHD and Big Endian

        [LoadFieldIfEqualsRe4VersionBLK(BLKVersion.PS4NS)]
        [IgnoreThisAndUseSubFields]
        [FieldOffset(0)]
        public My_BLK_Table2_Area_PS4NS Table2_PS4NS; // PS4 and NS
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct My_BLK_Table2_Area_UHD
    {
        [Define_BLK_Table2_Category(Att_BLK_Table2_Category.BLK_Table2_Fields)]
        [FieldOffset(0x00)]
        public ByteArray4 BLK_Table2_Unknown_1;

        [Define_BLK_Table2_Category(Att_BLK_Table2_Category.TriggerZone)]
        [IgnoreThisAndUseSubFields]
        [FieldOffset(0x04)]
        public TriggerZoneStruct TriggerZone;

        [Define_BLK_Table2_Category(Att_BLK_Table2_Category.BLK_Table2_Fields)]
        [IgnoreThisAndUseSubFields]
        [FieldOffset(0x34)]
        public My_BLK_Area_Value BLK_Area_Value;
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct My_BLK_Table2_Area_PS4NS
    {
        [Define_BLK_Table2_Category(Att_BLK_Table2_Category.BLK_Table2_Fields)]
        [FieldOffset(0x00)]
        public ByteArray8 BLK_Table2_Unknown_0_Only_PS4NS;

        [Define_BLK_Table2_Category(Att_BLK_Table2_Category.BLK_Table2_Fields)]
        [FieldOffset(0x08)]
        public ByteArray4 BLK_Table2_Unknown_1;

        [Define_BLK_Table2_Category(Att_BLK_Table2_Category.TriggerZone)]
        [IgnoreThisAndUseSubFields]
        [FieldOffset(0x0C)]
        public TriggerZoneStruct TriggerZone;

        [Define_BLK_Table2_Category(Att_BLK_Table2_Category.BLK_Table2_Fields)]
        [IgnoreThisAndUseSubFields]
        [FieldOffset(0x3C)]
        public My_BLK_Area_Value BLK_Area_Value;
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct My_BLK_Area_Value
    {
        [FieldOffset(0x00)]
        public byte BLK_Table2_Flag;

        [FieldOffset(0x01)]
        public byte BLK_Table2_Area_Index;

        [FieldOffset(0x02)]
        public byte BLK_Table2_Area_No;

        [FieldOffset(0x03)]
        public byte BLK_Table2_Area_Priority;
    }


    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct My_BLK_Table1_Connect_LineStruct
    {
       /*
       Informativos:
       BLK Table1 todas as versões 12 bytes para cada linha;
       Tudo byte, não tem endian;
       */

        [IsNotProperty]
        [FieldOffset(0)]
        public fixed byte FullArray[12]; // Todos os campos disponiveis

        [FieldOffset(0x00)]
        public byte BLK_Table1_Flag;

        [FieldOffset(0x01)]
        public byte BLK_Table1_Unk1;

        [FieldOffset(0x02)]
        public byte BLK_Table1_Unk2;

        [FieldOffset(0x03)]
        public byte BLK_Table1_Unk3;

        [FieldOffset(0x04)]
        public byte BLK_Table1_Connect_0;

        [FieldOffset(0x05)]
        public byte BLK_Table1_Connect_1;

        [FieldOffset(0x06)]
        public byte BLK_Table1_Connect_2;

        [FieldOffset(0x07)]
        public byte BLK_Table1_Connect_3;

        [FieldOffset(0x08)]
        public byte BLK_Table1_Connect_4;

        [FieldOffset(0x09)]
        public byte BLK_Table1_Connect_5;

        [FieldOffset(0x0A)]
        public byte BLK_Table1_Connect_6;

        [FieldOffset(0x0B)]
        public byte BLK_Table1_Connect_7;
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct My_BLK_Table3_Link_LineStruct
    {
        /*
        Informativos:
        BLK Table3 todas as versões 20 bytes para cada linha;
        Tudo byte, não tem endian;
        */

        [IsNotProperty]
        [FieldOffset(0)]
        public fixed byte FullArray[12]; // Todos os campos disponiveis

        [FieldOffset(0x00)]
        public byte BLK_Table3_Unk0;

        [FieldOffset(0x01)]
        public byte BLK_Table3_Link_Block;

        [FieldOffset(0x02)]
        public byte BLK_Table3_Unk2;

        [FieldOffset(0x03)]
        public byte BLK_Table3_Unk3;

        [FieldOffset(0x04)]
        public byte BLK_Table3_Load_Block_0;

        [FieldOffset(0x05)]
        public byte BLK_Table3_Load_Block_1;

        [FieldOffset(0x06)]
        public byte BLK_Table3_Load_Block_2;

        [FieldOffset(0x07)]
        public byte BLK_Table3_Load_Block_3;

        [FieldOffset(0x08)]
        public byte BLK_Table3_Load_Block_4;

        [FieldOffset(0x09)]
        public byte BLK_Table3_Load_Block_5;

        [FieldOffset(0x0A)]
        public byte BLK_Table3_Load_Block_6;

        [FieldOffset(0x0B)]
        public byte BLK_Table3_Load_Block_7;

        [FieldOffset(0x0C)]
        public byte BLK_Table3_Unload_Block_0;

        [FieldOffset(0x0D)]
        public byte BLK_Table3_Unload_Block_1;

        [FieldOffset(0x0E)]
        public byte BLK_Table3_Unload_Block_2;

        [FieldOffset(0x0F)]
        public byte BLK_Table3_Unload_Block_3;

        [FieldOffset(0x10)]
        public byte BLK_Table3_Unload_Block_4;

        [FieldOffset(0x11)]
        public byte BLK_Table3_Unload_Block_5;

        [FieldOffset(0x12)]
        public byte BLK_Table3_Unload_Block_6;

        [FieldOffset(0x13)]
        public byte BLK_Table3_Unload_Block_7;
    }

}
