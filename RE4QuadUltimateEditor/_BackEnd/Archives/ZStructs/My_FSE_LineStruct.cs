using Archives.ZAttributes;
using Archives.ZAttributes.NumberAttribute;
using Archives.ZAttributes.SpecificProps.Category;
using SimpleEndianTypes;
using System.Runtime.InteropServices;

namespace Archives.ZStructs
{
    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct My_FSE_LineStruct
    {
        /*
        Informativos:
        FSE todas as versões 132 bytes para cada linha;
        */

        [IsNotProperty]
        [FieldOffset(0)]
        public fixed byte FullArray[132]; // Todos os campos disponiveis

        [Define_FSE_Category(Att_FSE_Category.FSE)]
        [IgnoreThisAndUseSubFields]
        [FieldOffset(0)]
        public FSE_Representation FSE;
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct FSE_Representation
    {
        [FieldOffset(0x00)]
        public byte FSE_Active; //# {3: Enabled, 2: Disabled}

        [FieldOffset(0x01)]
        public byte FSE_Type; //# {0: Foot SE, 1: SE Vol Ctrl, 2: BGM Vol Ctrl, 3: Thunder}

        [FieldOffset(0x02)]
        public byte FSE_FirstIndex;

        [FieldOffset(0x03)]
        public byte FSE_GroupNumber;

        [FieldOffset(0x04)]
        public byte FSE_Priority;

        [FieldOffset(0x05)]
        public byte FSE_Offset_0x05;

        [FieldOffset(0x06)]
        public ByteArray2 FSE_Offset_0x06;
        
        [FieldOffset(0x08)]
        public ByteArray4 FSE_Offset_0x08;

        [FieldOffset(0x0C)]
        public ByteArray4 FSE_Offset_0x0C;

        [FieldOffset(0x10)]
        public ByteArray4 FSE_Offset_0x10;

        [Define_FSE_Category(Att_FSE_Category.TriggerZone)]
        [IgnoreThisAndUseSubFields]
        [FieldOffset(0x14)]
        public TriggerZoneStruct TriggerZone;

        // sub parts:
        [Define_FSE_Category(Att_FSE_Category.SubType_Unknown, FSE_SubType.SubType_Unknown)]
        [IgnoreThisAndUseSubFields]
        [FieldOffset(0x44)]
        public FSE_Type_Unknown Type_Unknown;

        [Define_FSE_Category(Att_FSE_Category.SpecificSubType, FSE_SubType.SubType_FootSE)]
        [IgnoreThisAndUseSubFields]
        [FieldOffset(0x44)]
        public FSE__FLR_AT_SE_TYPE FootSE;

        [Define_FSE_Category(Att_FSE_Category.SpecificSubType, FSE_SubType.SubType_BMGVolumeControl)]
        [IgnoreThisAndUseSubFields]
        [FieldOffset(0x44)]
        public FSE__FLR_AT_BGM_VOL BMGVolumeControl;

        [Define_FSE_Category(Att_FSE_Category.SpecificSubType, FSE_SubType.SubType_ThunderVolume)]
        [IgnoreThisAndUseSubFields]
        [FieldOffset(0x44)]
        public FSE__FLR_AT_THUNDER_VOL ThunderVolume;

        [Define_FSE_Category(Att_FSE_Category.SpecificSubType, FSE_SubType.SubType_SEVolumeControl)]
        [IgnoreThisAndUseSubFields]
        [FieldOffset(0x44)]
        public FSE__FLR_AT_SE_VOLCTRL SEVolumeControl;
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct FSE_Type_Unknown 
    {
        [FieldOffset(0x00)]
        public ByteArray4 FSE_Offset_0x44;
        [FieldOffset(0x04)]
        public ByteArray4 FSE_Offset_0x48;
        [FieldOffset(0x08)]
        public ByteArray4 FSE_Offset_0x4C;
        [FieldOffset(0x0C)]
        public ByteArray4 FSE_Offset_0x50;
        [FieldOffset(0x10)]
        public ByteArray4 FSE_Offset_0x54;
        [FieldOffset(0x14)]
        public ByteArray4 FSE_Offset_0x58;
        [FieldOffset(0x18)]
        public ByteArray4 FSE_Offset_0x5C;
        [FieldOffset(0x1C)]
        public ByteArray4 FSE_Offset_0x60;
        [FieldOffset(0x20)]
        public ByteArray4 FSE_Offset_0x64;
        [FieldOffset(0x24)]
        public ByteArray4 FSE_Offset_0x68;
        [FieldOffset(0x28)]
        public ByteArray4 FSE_Offset_0x6C;
        [FieldOffset(0x2C)]
        public ByteArray4 FSE_Offset_0x70;
        [FieldOffset(0x30)]
        public ByteArray4 FSE_Offset_0x74;
        [FieldOffset(0x34)]
        public ByteArray4 FSE_Offset_0x78;
        [FieldOffset(0x38)]
        public ByteArray4 FSE_Offset_0x7C;
        [FieldOffset(0x3C)]
        public ByteArray4 FSE_Offset_0x80;
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct FSE__FLR_AT_SE_TYPE // FootSE //FSE Type Foot
    {
        [FieldOffset(0x00)]
        public byte FSE_Sound_Effect_Type_Index;  //FSE_se_type //SoundEffectIndex

        [FieldOffset(0x01)]
        public byte FSE_Effect_Type_Index;  //FSE_eff_type //EffectIndex

        [FieldOffset(0x02)]
        public byte FSE_Cartridge_Type_Index; //FSE_cartridge_type //CartridgeIndex

        [FieldOffset(0x03)]
        public byte FSE_Use_Kind_Flags;  //FSE_use_kind //Flags //# {1: Cartridge, 2: Enemy Foot Steps, 4: Player Foot Steps}

    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct FSE__FLR_AT_BGM_VOL //BMGVolumeControl
    {
        [FieldOffset(0x00)]
        public byte FSE_Target_Block; //FSE_blk_no //Target //# {1: Rain/BLK1, 2: Wind/BLK2, 16: Sound}

        [FieldOffset(0x01)]
        public byte FSE_Volume_Set_Flags; //FSE_sw // VolumeSetFlags //# {1: Set Rain Volume, 2: Set Wind Volume, 16: Trigger Sound}

        [DecNumber]
        [FieldOffset(0x02)]
        public sbyte FSE_Block1_Set_Volume; //FSE_set_vol1 //Blk1Volume //RainVolume

        [DecNumber]
        [FieldOffset(0x03)]
        public sbyte FSE_Block2_Set_Volume; //FSE_set_vol2 //Blk2Volume // WindVolume

        [DecNumber]
        [FieldOffset(0x04)]
        public Int32End FSE_Duration_Block1_Fade; //FSE_time1 //DurationBlk1Fade //DurationRainFade

        [DecNumber]
        [FieldOffset(0x08)]
        public Int32End FSE_Duration_Block2_Fade; //FSE_time2 //DurationBlk2Fade //DurationWindFade 

        [FieldOffset(0x0C)]
        public Int16End FSE_Sound_Trigger_Target; //FSE_str_blk //SoundTriggerTarget //# {0: BGM, 1: Voice}

        [FieldOffset(0x0E)]
        public Int16End FSE_Sound_Trigger_Index; //FSE_str_no //SoundTriggerIndex

        [DecNumber]
        [FieldOffset(0x10)]
        public UInt32End FSE_Sound_Trigger_Duration_Fade_Time; //FSE_str_fade_time //DurationSoundFade
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct FSE__FLR_AT_THUNDER_VOL //ThunderVolume
    {
        [DecNumber]
        [FieldOffset(0x00)]
        public sbyte FSE_Volume;

        [DecNumber]
        [FieldOffset(0x01)]
        public sbyte FSE_SVolume;

        [DecNumber]
        [FieldOffset(0x02)]
        public sbyte FSE_Thunder_Unknown_1;

        [DecNumber]
        [FieldOffset(0x03)]
        public sbyte FSE_Thunder_Unknown_2;
    }


    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct FSE__FLR_AT_SE_VOLCTRL //SEVolumeControl
    {
        [FieldOffset(0x00)]
        public ByteArray4 FSE_Rate_00_01_02_03;

        [FieldOffset(0x04)]
        public ByteArray4 FSE_Rate_04_05_06_07;

        [FieldOffset(0x08)]
        public ByteArray4 FSE_Rate_08_09_0A_0B;

        [FieldOffset(0x0C)]
        public ByteArray4 FSE_Rate_0C_0D_0E_0F;

        [FieldOffset(0x10)]
        public ByteArray4 FSE_Rate_10_11_12_13;

        [FieldOffset(0x14)]
        public ByteArray4 FSE_Rate_14_15_16_17;

        [FieldOffset(0x18)]
        public ByteArray4 FSE_Rate_18_19_1A_1B;

        [FieldOffset(0x1C)]
        public ByteArray4 FSE_Rate_1C_1D_1E_1F;

    }
}
