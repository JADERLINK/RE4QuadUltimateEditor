using Archives.ZAttributes;
using Archives.ZAttributes.NumberAttribute;
using Archives.ZAttributes.SpecificProps.Double;
using SimpleEndianTypes;
using System.Runtime.InteropServices;

namespace Archives.ZStructs
{
    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct My_ESE_LineStruct
    {
        /*
        Informativos:
        Tamanhos dos arrry por versão do jogo e tipo de arquivo
        BIG      = 44   Big Endian = GC/WII/X360/PS3
        UHD      = 44
        PS4/NS   = 44
        PS2/2007 = 48
        */

        [IsNotProperty]
        [FieldOffset(0)]
        public fixed byte FullArray[48]; // Todos os campos disponiveis

        [IsNotProperty]
        [FieldOffset(0)]
        public fixed byte UhdArray[44]; // Uhd / PS4 / NS / BigEndian

        [IsNotProperty]
        [FieldOffset(0)]
        public fixed byte Ps2Array[48]; // 2007ps2

        [DefineDoubleCategory(AttDoubleCategory.UHD)]
        [DefineDoublePropType(DoublePropType.UHD)]
        [IgnoreThisAndUseSubFields]
        [FieldOffset(0)]
        public ESE_UHD_Representation ESE_UHD; // UHD/PS4/NS and Big Endian

        [DefineDoubleCategory(AttDoubleCategory.PS2)]
        [DefineDoublePropType(DoublePropType.PS2)]
        [IgnoreThisAndUseSubFields]
        [FieldOffset(0)]
        public ESE_PS2_Representation ESE_PS2; // PS2 and 2007
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct ESE_UHD_Representation 
    {
        [IgnoreThisAndUseSubFields]
        [FieldOffset(0x00)]
        public ESE_Struct_Part1 ESE_Part1;

        [IgnoreThisAndUseSubFields]
        [FieldOffset(0x04)]
        public ObjectPositionStruct ESE_Position;

        [IgnoreThisAndUseSubFields]
        [FieldOffset(0x10)]
        public ESE_Struct_Part2 ESE_Part2;

    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct ESE_PS2_Representation
    {
        [IgnoreThisAndUseSubFields]
        [FieldOffset(0x00)]
        public ObjectPositionStruct ESE_Position;

        [FieldOffset(0x0C)]
        public ByteArray4 Object_Position_W;

        [IgnoreThisAndUseSubFields]
        [FieldOffset(0x10)]
        public ESE_Struct_Part1 ESE_Part1;

        [IgnoreThisAndUseSubFields]
        [FieldOffset(0x14)]
        public ESE_Struct_Part2 ESE_Part2;
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct ESE_Struct_Part1 
    {
        /*
        EseEntry:
        be_flag:
        Offset: 0x0
        Type: enum
        Size: 1 byte
        Values: 
          FLAG_MEM: 1 # maybe
          FLAG_ENABLE: 2
        */
        [FieldOffset(0x00)]
        public byte ESE_Enable;

        /*
        at_no:
        Offset: 0x1
        Type: uint8_t
        Description: Index
        */
        [FieldOffset(0x01)]
        public byte ESE_FirstIndex;

        /*
        flag:
        Offset: 0x2
        type: flag
        Size: 2 bytes
        Values:
          No Set Position: 1
        Description: Bitflag
        */
        [FieldOffset(0x02)]
        public UInt16End ESE_Flag_If_No_Set_Pos;
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct ESE_Struct_Part2 
    {

        /*
        blk:
        Offset: 0x10
        type: enum
        Size: 4 bytes
        Values:
          Core:   0
          Weapon: 1
          BMG 0:  2
          BGM 1:  3
          Door:   4
          Foot:   5
          Room:   6
        Description: Sound Effect Block 
        */
        [FieldOffset(0x00)]
        public UInt32End ESE_Sound_Effect_Block; // UHD 0x10 / PS2 0x14 

        /*
        call_no:
        Offset: 0x14
        Type: uint32_t
        Max: 32768 (0x8000)
        Description: Sound Effect Number (Request Number)
        // - Sound Effect Number(ID) (Uint16? - Max Value in game = 32768) (Request Number)
        */
        [FieldOffset(0x04)]
        public UInt32End ESE_Sound_Effect_Number_ID; // UHD 0x14 / PS2 0x18 

        /*
        interval:
        Offset: 0x18
        type: uint16_t
        Description: Period between calls. If 0 random interval below is used.
        // - Interval (Uint16)
        //  If interval is left 0 its defined as "Random" 
        //  "Random Base" and "Random Interval" are then read below
        */
        [DecNumber]
        [FieldOffset(0x08)]
        public UInt16End ESE_Interval; // UHD 0x18 / PS2 0x1C 

        /*
        delay:
        offset: 0x1A
        Type: uint16_t
        Max: 65535 (0xFFFF)
        Description: Wait Time. Period before the first call.
        // - Wait Time (Delay Time 0 - 65535) (Uint16)
        */
        [DecNumber]
        [FieldOffset(0x0A)]
        public UInt16End ESE_Delay_Wait_Time; // UHD 0x1A / PS2 0x1E 

        /*
        ctr:
        Offset: 0x1B
        Type: uint16_t
        Notes: Unknown usage. Maybe a counter?
        // - ???????
        */
        [FieldOffset(0x0C)]
        public UInt16End ESE_CTR_UnkField; // UHD 0x1C / PS2 0x20

        /*
        call_num:
        Offset: 0x1E
        Type: uint16_t
        Description: Number of times the sound is to be called (no of repeats).
        Notes: 0 = Infinity; 0xFFFF = No Call 
        // - Call Number (1 -32767, 0:Infinity, -1:No Call=0xFFFF)
        */
        [DecNumber]
        [FieldOffset(0x0E)]
        public Int16End ESE_Call_Number; // UHD 0x1E / PS2 0x22

        /*
        rnd_base:
        Offset: 0x20
        Type: uint16_t
        Max: 65535 (0xFFFF)
        Description: Lower bound of the random range.
        // - Random Base Value (Uint16) (0-65535)
        */
        [DecNumber]
        [FieldOffset(0x10)]
        public UInt16End ESE_Random_Base_Value; // UHD 0x20 / PS2 0x24

        /*
        rnd_interval:
        Offset: 0x22
        Type: uint16_t
        Max: 65535 (0xFFFF)
        Description: Upper bound of the random range.
        // - Random Max Interval (uint16) (1-65535)
        */
        [DecNumber]
        [FieldOffset(0x12)]
        public UInt16End ESE_Random_Max_Interval; // UHD 0x22 / PS2 0x26

        // padding:
        [FieldOffset(0x14)]
        public ByteArray4 ESE_Padding_1;

        // padding:
        [FieldOffset(0x18)]
        public ByteArray4 ESE_Padding_2;
    }


}
