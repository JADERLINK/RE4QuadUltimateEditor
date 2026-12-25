using Archives.ZAttributes;
using Archives.ZAttributes.NumberAttribute;
using Archives.ZAttributes.SpecificProps.Special;
using Re4QuadSRC.Enums;
using SimpleEndianTypes;
using SimpleEndianTypes.BigTypes;
using System.Runtime.InteropServices;

namespace Archives.ZStructs
{
    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct My_Special_LineStruct
    {
        /*
        Informativos:
        Tamanhos dos arrry por versão do jogo e tipo de arquivo
        BIG  ITA/AEV = 156   Big Endian = GC/WII/X360/PS3
        UHD  ITA/AEV = 156
        PS2/2007 ITA = 176
        PS2/2007 AEV = 160
        PS4/NS   ITA = 184
        PS4/Ns   EAV = 240
        */

        [IsNotProperty]
        [FieldOffset(0)]
        public fixed byte FullArray[240]; // Todos os campos disponiveis

        [IsNotProperty]
        [FieldOffset(0)]
        public fixed byte UhdArray[156]; // Uhd e BigEndian

        [IsNotProperty]
        [FieldOffset(0)]
        public fixed byte Ps2AevArray[160]; // 2007ps2 AEV

        [IsNotProperty]
        [FieldOffset(0)]
        public fixed byte Ps2ItaArray[176]; // 2007ps2 ITA

        [IsNotProperty]
        [FieldOffset(0)]
        public fixed byte Ps4AevArray[240]; // ps4ns AEV

        [IsNotProperty]
        [FieldOffset(0)]
        public fixed byte Ps4ItaArray[184]; // ps4ns ITA

        [LoadFieldIfEqualsSpecialRe4Version(AttSpecialRe4Version.UHD_BIG)]
        [IgnoreThisAndUseSubFields]
        [FieldOffset(0)]
        public Special_UHD_Representation Special_UHD; // UHD and Big Endian

        [LoadFieldIfEqualsSpecialRe4Version(AttSpecialRe4Version.V2007PS2)]
        [IgnoreThisAndUseSubFields]
        [FieldOffset(0)]
        public Special_PS2_Representation Special_PS2; // PS2 and 2007

        [LoadFieldIfEqualsSpecialRe4Version(AttSpecialRe4Version.PS4NS)]
        [IgnoreThisAndUseSubFields]
        [FieldOffset(0)]
        public Special_PS4NS_Representation Special_PS4NS; // PS4 and NS

        [LoadFieldIfEqualsSpecialRe4Version(AttSpecialRe4Version.UHD_BIG_V2007PS2)]
        [IgnoreThisAndUseSubFields]
        [FieldOffset(0x00)]
        public Special_First_Fields Special_First_Fields; // PS2/2007 and UHD and Big Endian
    }


    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct Special_UHD_Representation // UHD and Big Endian
    {
        [IgnoreThisAndUseSubFields]
        [DefineSpecialCategory(AttSpecialCategory.SpecificSubType)]
        [FieldOffset(0x5C)]
        public Special_Second_Types_UHD Second_Types;
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct Special_PS2_Representation // PS2 and 2007
    {
        [DefineSpecialCategory(AttSpecialCategory.SpecialGeneral)]
        [FieldOffset(0x5C)]
        public ByteArray4 Unknown_QU__PS2;

        [IgnoreThisAndUseSubFields]
        [DefineSpecialCategory(AttSpecialCategory.SpecificSubType)]
        [FieldOffset(0x60)]
        public Special_Second_Types_PS2 Second_Types;
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct Special_PS4NS_Representation // PS4 and NS
    {
        [IgnoreThisAndUseSubFields]
        [FieldOffset(0x00)]
        public Special_First_PS4NS First_Fields;

        [DefineSpecialCategory(AttSpecialCategory.SpecialGeneral)]
        [FieldOffset(0x68)]
        public ByteArray4 Unknown_QU__PS4NS;

        [DefineSpecialCategory(AttSpecialCategory.SpecialGeneral)]
        [FieldOffset(0x6C)]
        public ByteArray4 Unknown_QV__PS4NS;

        [IgnoreThisAndUseSubFields]
        [DefineSpecialCategory(AttSpecialCategory.SpecificSubType)]
        [FieldOffset(0x70)]
        public Special_Second_Types_PS4NS Second_Types;
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct Special_First_Fields // PS2, 2007, UHD and Big Endian
    {
        [DefineSpecialCategory(AttSpecialCategory.SpecialGeneral)]
        [FieldOffset(0x00)]
        public UInt32End PNext_Address__32;

        [IgnoreThisAndUseSubFields]
        [DefineSpecialCategory(AttSpecialCategory.TriggerZone)]
        [FieldOffset(0x04)]
        public TriggerZoneStruct TriggerZone;

        [IgnoreThisAndUseSubFields]
        [DefineSpecialCategory(AttSpecialCategory.SpecialGeneral)]
        [FieldOffset(0x34)]
        public Special_First_P2 First_P2;

        [DefineSpecialCategory(AttSpecialCategory.SpecialGeneral)]
        [FieldOffset(0x3C)]
        public UInt32End Unknown_MIMO_Address__32;

        [DefineSpecialCategory(AttSpecialCategory.SpecialGeneral)]
        [FieldOffset(0x40)]
        public UInt32End Unknown_MUNI_Address__32;

        [DefineSpecialCategory(AttSpecialCategory.SpecialGeneral)]
        [IgnoreThisAndUseSubFields]
        [FieldOffset(0x44)]
        public Special_First_P3 First_P3;

    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct Special_First_PS4NS // PS4 and NS
    {
        [DefineSpecialCategory(AttSpecialCategory.SpecialGeneral)]
        [FieldOffset(0x00)]
        public UInt64End PNext_Address__64;

        [IgnoreThisAndUseSubFields]
        [DefineSpecialCategory(AttSpecialCategory.TriggerZone)]
        [FieldOffset(0x08)]
        public TriggerZoneStruct TriggerZone;

        [DefineSpecialCategory(AttSpecialCategory.SpecialGeneral)]
        [IgnoreThisAndUseSubFields]
        [FieldOffset(0x38)]
        public Special_First_P2 First_P2;

        [DefineSpecialCategory(AttSpecialCategory.SpecialGeneral)]
        [FieldOffset(0x40)]
        public UInt64End Unknown_MIMO_Address__64;

        [DefineSpecialCategory(AttSpecialCategory.SpecialGeneral)]
        [FieldOffset(0x48)]
        public UInt64End Unknown_MUNI_Address__64;

        [DefineSpecialCategory(AttSpecialCategory.SpecialGeneral)]
        [IgnoreThisAndUseSubFields]
        [FieldOffset(0x50)]
        public Special_First_P3 First_P3;
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct Special_First_P2
    {
        [FieldDescription("0x02: Disabled\n0x03: Enabled")]
        [FieldOffset(0x00)]
        public byte Enable_Flag;

        [IsAdvancedProperty] // tem que setar mais coisas
        [DefineSpecialCategory(AttSpecialCategory.SpecialType)]
        [FieldOffset(0x01)]
        public byte Special_Type_ID;

        [IsAdvancedProperty] // tem que setar mais coisas
        [DefineSpecialCategory(AttSpecialCategory.SpecialType)]
        [FieldOffset(0x02)]
        public byte Special_Index;

        [FieldOffset(0x03)]
        public byte Hit_Type;

        [FieldOffset(0x04)]
        public byte Trigger_Type;

        [FieldOffset(0x05)]
        public byte Target_Type;

        [FieldOffset(0x06)]
        public byte Unknown_LU;

        [FieldOffset(0x07)]
        public byte Unknown_LH;
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct Special_First_P3
    {
        [FieldOffset(0x00)]
        public byte Priority;

        [FieldOffset(0x01)]
        public byte Unknown_NS;

        [IsAdvancedProperty] // tem que setar mais coisas
        [FieldOffset(0x02)]
        public byte Ref_Interaction_Type; //WaitType

        [IsAdvancedProperty] // tem que setar mais coisas
        [FieldOffset(0x03)]
        public byte Ref_Interaction_Index; //WaitTarget

        [FieldOffset(0x04)]
        public byte Hit_Angle;

        [FieldOffset(0x05)]
        public byte Open_Angle;

        [FieldOffset(0x06)]
        public byte Prompt_Message; //ActionType

        [FieldOffset(0x07)]
        public byte Unknown_PI;

        [FieldOffset(0x08)] // UHD 0x4C
        public ByteArray4 Unknown_PO;

        [FieldOffset(0x0C)] // UHD 0x50
        public ByteArray2 Unknown_PU;

        [FieldDescription("0x00: None\n0x01: Japan\n0x02: USA")]
        [FieldOffset(0x0E)] // UHD 0x52
        public byte Game_Region; //CountryFilter

        [FieldOffset(0x0F)] // UHD 0x53
        public byte Message_Color;

        [FieldOffset(0x10)] // UHD 0x54
        public ByteArray4 Unknown_QI;

        [FieldOffset(0x14)] // UHD 0x58
        public ByteArray4 Unknown_QO;

        [IgnoreThisAndUseSubFields]
        [DefineSpecialCategory(AttSpecialCategory.SnakeSpawnAddon)]
        [FieldOffset(0x08)]
        public Special_First_P3_SnakeSpawn SnakeSpawn;
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct Special_First_P3_SnakeSpawn
    {
        [IsSnakeSpawnAddon(AttIsSnakeSpawnAddon.ALL)]
        [FieldOffset(0x00)] // UHD 0x4C, 0x4D
        public UInt16Big Enemy_ID__SnakeSpawn;

        [IsSnakeSpawnAddon(AttIsSnakeSpawnAddon.ALL)]
        [FieldOffset(0x02)] // UHD 0x4E
        public byte Action_Behavior__SnakeSpawn;

        // Bin32Game/LeoLimaEditor
        [IsSnakeSpawnAddon(AttIsSnakeSpawnAddon.Bin32Game | AttIsSnakeSpawnAddon.LeoLimaEditor)]
        [FieldOffset(0x03)] // UHD 0x4F
        public byte Accessories_Reaction_Hx4F__SnakeSpawn;

        [IsSnakeSpawnAddon(AttIsSnakeSpawnAddon.Bin32Game | AttIsSnakeSpawnAddon.LeoLimaEditor)]
        [FieldOffset(0x04)] // UHD 0x50
        public byte Accessories_Equip1_Hx50__SnakeSpawn;

        [IsSnakeSpawnAddon(AttIsSnakeSpawnAddon.Bin32Game | AttIsSnakeSpawnAddon.LeoLimaEditor)]
        [FieldOffset(0x05)] // UHD 0x51
        public byte Accessories_Equip2_Hx51__SnakeSpawn;

        [IsSnakeSpawnAddon(AttIsSnakeSpawnAddon.Bin32Game | AttIsSnakeSpawnAddon.LeoLimaEditor)]
        [FieldOffset(0x06)] // UHD 0x52
        public byte Accessories_Weapon_Hx52__SnakeSpawn; //Game_Region

        [IsSnakeSpawnAddon(AttIsSnakeSpawnAddon.Bin32Game | AttIsSnakeSpawnAddon.LeoLimaEditor)]
        [FieldOffset(0x07)] // UHD 0x53
        public byte UnusedField_Hx53__SnakeSpawn;
        //----------

        // AnonymousUser
        [FieldOffset(0x03)] // UHD 0x4F
        [IsSnakeSpawnAddon(AttIsSnakeSpawnAddon.AnonymousUser)]
        public byte UnusedField_Hx4F__SnakeSpawn;

        [IsSnakeSpawnAddon(AttIsSnakeSpawnAddon.AnonymousUser)]
        [FieldOffset(0x04)] // UHD 0x50
        public byte Accessories_Reaction_Hx50__SnakeSpawn;

        [IsSnakeSpawnAddon(AttIsSnakeSpawnAddon.AnonymousUser)]
        [FieldOffset(0x05)] // UHD 0x51
        public byte Accessories_Equip1_Hx51__SnakeSpawn;

        [IsSnakeSpawnAddon(AttIsSnakeSpawnAddon.AnonymousUser)]
        [FieldOffset(0x06)] // UHD 0x52
        public byte Accessories_Equip2_Hx52__SnakeSpawn; //Game_Region

        [IsSnakeSpawnAddon(AttIsSnakeSpawnAddon.AnonymousUser)]
        [FieldOffset(0x07)] // UHD 0x53
        public byte Accessories_Weapon_Hx53__SnakeSpawn; //Message_Color
        //----------

        [DecNumber]
        [IsSnakeSpawnAddon(AttIsSnakeSpawnAddon.ALL)]
        [FieldOffset(0x08)] // UHD 0x54, 0x55
        public UInt16End Life__SnakeSpawn;

        [IsSnakeSpawnAddon(AttIsSnakeSpawnAddon.Bin32Game)] // only in 2007
        [FieldOffset(0x0A)]// UHD 0x56, 0x57
        public UInt16End Item_Drop__SnakeSpawn; //ItemID

        [IsSnakeSpawnAddon(AttIsSnakeSpawnAddon.AnonymousUser | AttIsSnakeSpawnAddon.LeoLimaEditor)] // only UHD
        [FieldOffset(0x0C)] // UHD 0x58, 0x59
        public UInt16End Group_ID__SnakeSpawn;
    }


    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct Special_Second_Types_UHD
    {
        [IgnoreThisAndUseSubFields]
        [DefineSpecialTypeUndefined]
        [FieldOffset(0x00)]
        public Special_Second_Type_Unknowns Type_Unknowns;

        [IgnoreThisAndUseSubFields]
        [FieldOffset(0x00)]
        public Special_Second_MultiType_Pos MultiType_Position; // type03, type01, type13, type15, type10

        [IgnoreThisAndUseSubFields]
        [DefineSpecialTypeSubCategory(SpecialType.T03_Items)]
        [FieldOffset(0x00)]
        public Special_Second_Type03_Items_UHD Type03_Items;

        [IgnoreThisAndUseSubFields]
        [DefineSpecialTypeSubCategory(SpecialType.T01_WarpDoor)]
        [FieldOffset(0x00)]
        public Special_Second_Type01_WarpDoor Type01_WarpDoor;

        [IgnoreThisAndUseSubFields]
        [DefineSpecialTypeSubCategory(SpecialType.T04_GroupedEnemyTrigger)]
        [FieldOffset(0x00)]
        public Special_Second_Type04_GroupedEnemy Type04_GroupedEnemy;

        [IgnoreThisAndUseSubFields]
        [DefineSpecialTypeSubCategory(SpecialType.T05_Message)]
        [FieldOffset(0x00)]
        public Special_Second_Type05_Message Type05_Message;

        [IgnoreThisAndUseSubFields]
        [DefineSpecialTypeSubCategory(SpecialType.T08_TypeWriter)]
        [FieldOffset(0x00)]
        public Special_Second_Type08_TypeWriter Type08_TypeWriter;

        [IgnoreThisAndUseSubFields]
        [DefineSpecialTypeSubCategory(SpecialType.T0A_DamagesThePlayer)]
        [FieldOffset(0x00)]
        public Special_Second_Type0A_Damage Type0A_Damage;

        [IgnoreThisAndUseSubFields]
        [DefineSpecialTypeSubCategory(SpecialType.T0B_FalseCollision)]
        [FieldOffset(0x00)]
        public Special_Second_Type0B_FalseCollision Type0B_FalseCollision;

        [IgnoreThisAndUseSubFields]
        [DefineSpecialTypeSubCategory(SpecialType.T0D_FieldInfo)]
        [FieldOffset(0x00)]
        public Special_Second_Type0D_FieldInfo Type0D_FieldInfo;

        [IgnoreThisAndUseSubFields]
        [DefineSpecialTypeSubCategory(SpecialType.T10_FixedLadderClimbUp)]
        [FieldOffset(0x00)]
        public Special_Second_Type10_Ladder Type10_Ladder;

        [IgnoreThisAndUseSubFields]
        [DefineSpecialTypeSubCategory(SpecialType.T11_ItemDependentEvents)]
        [FieldOffset(0x00)]
        public Special_Second_Type11_ItemDependentEvents Type11_ItemDependentEvents;

        [IgnoreThisAndUseSubFields]
        [DefineSpecialTypeSubCategory(SpecialType.T12_AshleyHideCommand)]
        [FieldOffset(0x00)]
        public Special_Second_Type12_AshleyHideCommand_UHD Type12_AshleyHideCommand_UHD;

        [IgnoreThisAndUseSubFields]
        [DefineSpecialTypeSubCategory(SpecialType.T13_LocalTeleportation)]
        [FieldOffset(0x00)]
        public Special_Second_Type13_LocalTeleportation Type13_LocalTeleportation;

        [IgnoreThisAndUseSubFields]
        [DefineSpecialTypeSubCategory(SpecialType.T15_AdaGrappleGun)]
        [FieldOffset(0x00)]
        public Special_Second_Type15_AdaGrappleGun Type15_AdaGrappleGun;
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct Special_Second_Types_PS2
    {
        [IgnoreThisAndUseSubFields]
        [DefineSpecialTypeUndefined]
        [FieldOffset(0x00)]
        public Special_Second_Type_Unknowns Type_Unknowns;

        [IgnoreThisAndUseSubFields]
        [DefineSpecialTypeUndefined]
        [LoadFieldIfEqualsSpecialRe4Version(AttSpecialRe4Version.V2007PS2, AttSpecialFileType.ONLY_ITA)]
        [FieldOffset(0x40)]
        public Special_Second_Type_Unknowns_PS2_ITA Type_Unknowns_PS2_ITA;

        [IgnoreThisAndUseSubFields]
        [FieldOffset(0x00)]
        public Special_Second_MultiType_Pos MultiType_Position; // type03, type01, type13, type15, type10

        [IgnoreThisAndUseSubFields]
        [DefineSpecialTypeSubCategory(SpecialType.T03_Items)]
        [FieldOffset(0x00)]
        public Special_Second_Type03_Items_PS2 Type03_Items;

        [IgnoreThisAndUseSubFields]
        [DefineSpecialTypeSubCategory(SpecialType.T01_WarpDoor)]
        [FieldOffset(0x00)]
        public Special_Second_Type01_WarpDoor Type01_WarpDoor;

        [IgnoreThisAndUseSubFields]
        [DefineSpecialTypeSubCategory(SpecialType.T04_GroupedEnemyTrigger)]
        [FieldOffset(0x00)]
        public Special_Second_Type04_GroupedEnemy Type04_GroupedEnemy;

        [IgnoreThisAndUseSubFields]
        [DefineSpecialTypeSubCategory(SpecialType.T05_Message)]
        [FieldOffset(0x00)]
        public Special_Second_Type05_Message Type05_Message;

        [IgnoreThisAndUseSubFields]
        [DefineSpecialTypeSubCategory(SpecialType.T08_TypeWriter)]
        [FieldOffset(0x00)]
        public Special_Second_Type08_TypeWriter Type08_TypeWriter;

        [IgnoreThisAndUseSubFields]
        [DefineSpecialTypeSubCategory(SpecialType.T0A_DamagesThePlayer)]
        [FieldOffset(0x00)]
        public Special_Second_Type0A_Damage Type0A_Damage;

        [IgnoreThisAndUseSubFields]
        [DefineSpecialTypeSubCategory(SpecialType.T0B_FalseCollision)]
        [FieldOffset(0x00)]
        public Special_Second_Type0B_FalseCollision Type0B_FalseCollision;

        [IgnoreThisAndUseSubFields]
        [DefineSpecialTypeSubCategory(SpecialType.T0D_FieldInfo)]
        [FieldOffset(0x00)]
        public Special_Second_Type0D_FieldInfo Type0D_FieldInfo;

        [IgnoreThisAndUseSubFields]
        [DefineSpecialTypeSubCategory(SpecialType.T10_FixedLadderClimbUp)]
        [FieldOffset(0x00)]
        public Special_Second_Type10_Ladder_PS2 Type10_Ladder;

        [IgnoreThisAndUseSubFields]
        [DefineSpecialTypeSubCategory(SpecialType.T11_ItemDependentEvents)]
        [FieldOffset(0x00)]
        public Special_Second_Type11_ItemDependentEvents Type11_ItemDependentEvents;

        [IgnoreThisAndUseSubFields]
        [DefineSpecialTypeSubCategory(SpecialType.T12_AshleyHideCommand)]
        [FieldOffset(0x00)]
        public Special_Second_Type12_AshleyHideCommand_PS2 Type12_AshleyHideCommand_PS2;

        [IgnoreThisAndUseSubFields]
        [DefineSpecialTypeSubCategory(SpecialType.T13_LocalTeleportation)]
        [FieldOffset(0x00)]
        public Special_Second_Type13_LocalTeleportation_PS2 Type13_LocalTeleportation_PS2;

        [IgnoreThisAndUseSubFields]
        [DefineSpecialTypeSubCategory(SpecialType.T15_AdaGrappleGun)]
        [FieldOffset(0x00)]
        public Special_Second_Type15_AdaGrappleGun_PS2 Type15_AdaGrappleGun_PS2;
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct Special_Second_Types_PS4NS
    {
        [IgnoreThisAndUseSubFields]
        [DefineSpecialTypeUndefined]
        [FieldOffset(0x00)]
        public Special_Second_Type_Unknowns Type_Unknowns;

        [IgnoreThisAndUseSubFields]
        [DefineSpecialTypeUndefined]
        [FieldOffset(0x40)]
        public Special_Second_Type_Unknowns_PS4NS Type_Unknowns_PS4NS;

        [IgnoreThisAndUseSubFields]
        [FieldOffset(0x00)]
        public Special_Second_MultiType_Pos MultiType_Position; // type03, type01, type13, type15, type10

        [IgnoreThisAndUseSubFields]
        [DefineSpecialTypeSubCategory(SpecialType.T03_Items)]
        [FieldOffset(0x00)]
        public Special_Second_Type03_Items_PS4NS Type03_Items;

        [IgnoreThisAndUseSubFields]
        [DefineSpecialTypeSubCategory(SpecialType.T01_WarpDoor)]
        [FieldOffset(0x00)]
        public Special_Second_Type01_WarpDoor_PS4NS Type01_WarpDoor;

        [IgnoreThisAndUseSubFields]
        [DefineSpecialTypeSubCategory(SpecialType.T04_GroupedEnemyTrigger)]
        [FieldOffset(0x00)]
        public Special_Second_Type04_GroupedEnemy Type04_GroupedEnemy;

        [IgnoreThisAndUseSubFields]
        [DefineSpecialTypeSubCategory(SpecialType.T05_Message)]
        [FieldOffset(0x00)]
        public Special_Second_Type05_Message Type05_Message;

        [IgnoreThisAndUseSubFields]
        [DefineSpecialTypeSubCategory(SpecialType.T08_TypeWriter)]
        [FieldOffset(0x00)]
        public Special_Second_Type08_TypeWriter Type08_TypeWriter;

        [IgnoreThisAndUseSubFields]
        [DefineSpecialTypeSubCategory(SpecialType.T0A_DamagesThePlayer)]
        [FieldOffset(0x00)]
        public Special_Second_Type0A_Damage Type0A_Damage;

        [IgnoreThisAndUseSubFields]
        [DefineSpecialTypeSubCategory(SpecialType.T0B_FalseCollision)]
        [FieldOffset(0x00)]
        public Special_Second_Type0B_FalseCollision_PS4NS Type0B_FalseCollision;

        [IgnoreThisAndUseSubFields]
        [DefineSpecialTypeSubCategory(SpecialType.T0D_FieldInfo)]
        [FieldOffset(0x00)]
        public Special_Second_Type0D_FieldInfo Type0D_FieldInfo;

        [IgnoreThisAndUseSubFields]
        [DefineSpecialTypeSubCategory(SpecialType.T10_FixedLadderClimbUp)]
        [FieldOffset(0x00)]
        public Special_Second_Type10_Ladder Type10_Ladder;

        [IgnoreThisAndUseSubFields]
        [DefineSpecialTypeSubCategory(SpecialType.T11_ItemDependentEvents)]
        [FieldOffset(0x00)]
        public Special_Second_Type11_ItemDependentEvents Type11_ItemDependentEvents;

        [IgnoreThisAndUseSubFields]
        [DefineSpecialTypeSubCategory(SpecialType.T12_AshleyHideCommand)]
        [FieldOffset(0x00)]
        public Special_Second_Type12_AshleyHideCommand_PS4NS Type12_AshleyHideCommand_PS4NS;

        [IgnoreThisAndUseSubFields]
        [DefineSpecialTypeSubCategory(SpecialType.T13_LocalTeleportation)]
        [FieldOffset(0x00)]
        public Special_Second_Type13_LocalTeleportation Type13_LocalTeleportation;

        [IgnoreThisAndUseSubFields]
        [DefineSpecialTypeSubCategory(SpecialType.T15_AdaGrappleGun)]
        [FieldOffset(0x00)]
        public Special_Second_Type15_AdaGrappleGun Type15_AdaGrappleGun;
    }


    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct Special_Second_Type03_Items_UHD
    {
        [IgnoreThisAndUseSubFields]
        [FieldOffset(0x10)]
        public Special_Second_Type03_Item_Aura_Position Aura_Position;

        [IgnoreThisAndUseSubFields]
        [FieldOffset(0x1C)]
        public Special_Second_Type03_P2 Type03_P2;
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct Special_Second_Type03_Items_PS2
    {
        [IgnoreThisAndUseSubFields]
        [FieldOffset(0x10)]
        public Special_Second_Type03_Item_Aura_Position Aura_Position;

        [FieldOffset(0x1C)]
        public ByteArray4 Aura_Position_W;

        [FieldOffset(0x20)]
        public ByteArray4 Unknown_RO;

        [IgnoreThisAndUseSubFields]
        [FieldOffset(0x24)]
        public Special_Second_Type03_P2 Type03_P2;
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct Special_Second_Type03_Items_PS4NS
    {

        [FieldOffset(0x10)]
        public ByteArray4 Unknown_MS;

        [FieldOffset(0x14)]
        public ByteArray4 Unknown_MT;

        [IgnoreThisAndUseSubFields]
        [FieldOffset(0x18)]
        public Special_Second_Type03_Item_Aura_Position Aura_Position;

        [IgnoreThisAndUseSubFields]
        [FieldOffset(0x24)]
        public Special_Second_Type03_P2 Type03_P2;
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct Special_Second_Type03_Item_Aura_Position
    {
        [FieldOffset(0x00)]
        public FloatEnd Aura_Position_X;

        [FieldOffset(0x04)]
        public FloatEnd Aura_Position_Y;

        [FieldOffset(0x08)]
        public FloatEnd Aura_Position_Z;
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct Special_Second_Type03_P2
    {
        [FieldOffset(0x00)] // UHD 0x78
        public UInt16End Item_Number; //ItemID

        [FieldOffset(0x02)]
        public UInt16End Unknown_RU; //ItemFlag

        [DecNumber]
        [FieldOffset(0x04)]
        public UInt16End Item_Amount; //ItemQuantity

        [IsAdvancedProperty] // tem que setar mais coisas
        [FieldOffset(0x06)]
        public UInt16End Secund_Index;

        [FieldOffset(0x08)] // UHD 0x80
        public byte Item_Aura_Type; //EffectType

        [FieldOffset(0x09)] // UHD 0x81
        public byte Affects_The_Aura;

        [IgnoreThisAndUseSubFields]
        [DefineSpecialCategory(AttSpecialCategory.SnakeSpawnAddon)]
        [FieldOffset(0x0A)]
        public Special_Second_Type03_P2_SnakeSpawn SnakeSpawn;

        [FieldOffset(0x0A)] // UHD 0x82 AU  Behavior
        public byte Unknown_QM;

        [FieldOffset(0x0B)] // UHD 0x83
        public byte PositionSetFlag_UnkQL;  // PositionSetFlag

        [FieldOffset(0x0C)] // UHD 0x84 // AU SPEED
        public byte ItemObjectFlag_UnkQR; // ItemObjectFlag

        [FieldOffset(0x0D)] // UHD 0x85
        public byte Unknown_QH;

        [FieldOffset(0x0E)] //UHD 0x86, 0x87 AU SIZE
        public ByteArray2 Unknown_QG;

        [FieldOffset(0x10)] //UHD 0x88 ... 0x8B AU (Sight Range) (float value)
        public FloatEnd Item_Trigger_Radius;

        [FieldOffset(0x14)]
        public FloatEnd Item_Rotation_Angle_X; //PositionOpenAngleX

        [FieldOffset(0x18)]
        public FloatEnd Item_Rotation_Angle_Y; //PositionOpenAngleY

        [Ignore_In_Special_V2007PS2_AEV]
        [FieldOffset(0x1C)]
        public FloatEnd Item_OpenAngleDegrees_Z; //PositionOpenAngleDegrees

        [Ignore_In_Special_V2007PS2_AEV]
        [FieldOffset(0x20)]
        public byte Sound_Effect_Drop;

        [Ignore_In_Special_V2007PS2_AEV]
        [FieldOffset(0x21)]
        public byte Sound_Effect_Hit;

        [Ignore_In_Special_V2007PS2_AEV]
        [FieldOffset(0x22)]
        public ByteArray2 Unknown_IW;
    }


    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct Special_Second_Type03_P2_SnakeSpawn
    {
        [IsSnakeSpawnAddon(AttIsSnakeSpawnAddon.AnonymousUser | AttIsSnakeSpawnAddon.LeoLimaEditor)]
        [FieldOffset(0x00)] // UHD 0x82 AU Chara Behavior
        public byte Chara_Behavior__SnakeSpawn;

        [DecNumber]
        [IsSnakeSpawnAddon(AttIsSnakeSpawnAddon.AnonymousUser | AttIsSnakeSpawnAddon.LeoLimaEditor)]
        [FieldOffset(0x02)] // UHD 0x84 // AU SPEED
        public UInt16End Speed__SnakeSpawn;

        [DecNumber]
        [IsSnakeSpawnAddon(AttIsSnakeSpawnAddon.AnonymousUser | AttIsSnakeSpawnAddon.LeoLimaEditor)]
        [FieldOffset(0x04)] //UHD 0x86, 0x87 AU SIZE
        public UInt16End Size__SnakeSpawn;

        [IsSnakeSpawnAddon(AttIsSnakeSpawnAddon.AnonymousUser | AttIsSnakeSpawnAddon.LeoLimaEditor)]
        [FieldOffset(0x06)] //UHD 0x88 ... 0x8B AU (Sight Range) (float value)
        public FloatEnd Sight_Range__SnakeSpawn;
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct Special_Second_MultiType_Pos
    {
        [IgnoreThisAndUseSubFields]
        [DefineSpecialTypeSubCategory(SpecialType.T03_Items, SpecialType.T01_WarpDoor, SpecialType.T10_FixedLadderClimbUp, SpecialType.T13_LocalTeleportation, SpecialType.T15_AdaGrappleGun)]
        [FieldOffset(0x00)]
        public ObjectPositionStruct ObjectPosition; // type03, type01, type10, type13, type15

        [DefineSpecialTypeSubCategory(SpecialType.T03_Items, SpecialType.T10_FixedLadderClimbUp, SpecialType.T13_LocalTeleportation, SpecialType.T15_AdaGrappleGun)]
        [FieldOffset(0x0C)]
        public ByteArray4 Object_Position_W; // type03, type10 (ps2) type13(ps2), type15(ps2)
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct Special_Second_Type_Unknowns
    {
        [FieldOffset(0x00)]
        public ByteArray2 Unknown_HH;

        [FieldOffset(0x02)]
        public ByteArray2 Unknown_HK;

        [FieldOffset(0x04)]
        public ByteArray2 Unknown_HL;

        [FieldOffset(0x06)]
        public ByteArray2 Unknown_HM;

        [FieldOffset(0x08)]
        public ByteArray2 Unknown_HN;

        [FieldOffset(0x0A)]
        public ByteArray2 Unknown_HR;

        [FieldOffset(0x0C)]
        public ByteArray2 Unknown_RH;

        [FieldOffset(0x0E)]
        public ByteArray2 Unknown_RJ;

        [FieldOffset(0x10)]
        public ByteArray2 Unknown_RK;

        [FieldOffset(0x12)]
        public ByteArray2 Unknown_RL;

        [FieldOffset(0x14)]
        public ByteArray2 Unknown_RM;

        [FieldOffset(0x16)]
        public ByteArray2 Unknown_RN;

        [FieldOffset(0x18)]
        public ByteArray2 Unknown_RP;

        [FieldOffset(0x1A)]
        public ByteArray2 Unknown_RQ;

        [FieldOffset(0x1C)]
        public ByteArray4 Unknown_TG;

        [FieldOffset(0x20)]
        public ByteArray4 Unknown_TH;

        [FieldOffset(0x24)]
        public ByteArray4 Unknown_TJ;

        [FieldOffset(0x28)]
        public ByteArray4 Unknown_TK;

        [FieldOffset(0x2C)]
        public ByteArray4 Unknown_TL;

        [FieldOffset(0x30)]
        public ByteArray4 Unknown_TM;

        [FieldOffset(0x34)]
        public ByteArray4 Unknown_TN;

        [FieldOffset(0x38)]
        public ByteArray4 Unknown_TP;

        [FieldOffset(0x3C)]
        public ByteArray4 Unknown_TQ;
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct Special_Second_Type_Unknowns_PS2_ITA
    {
        [FieldOffset(0x00)]
        public ByteArray4 Unknown_VS; // PS2 ITA 0xA0

        [FieldOffset(0x04)]
        public ByteArray4 Unknown_VT; // PS2 ITA 0xA4

        [FieldOffset(0x08)]
        public ByteArray4 Unknown_VI; // PS2 ITA 0xA8

        [FieldOffset(0x0C)]
        public ByteArray4 Unknown_VO; // PS2 ITA 0xAC
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct Special_Second_Type_Unknowns_PS4NS
    {
        [FieldOffset(0x00)]
        public ByteArray4 Unknown_0xB0__Special_PS4NS; // PS4NS ITA/AEV 0xB0

        [FieldOffset(0x04)]
        public ByteArray4 Unknown_0xB4__Special_PS4NS; // PS4NS ITA/AEV 0xB4

        // os proximos são somente para PS4NS AEV:

        [LoadFieldIfEqualsSpecialRe4Version(AttSpecialRe4Version.PS4NS, AttSpecialFileType.ONLY_AEV)]
        [FieldOffset(0x08)]
        public ByteArray4 Unknown_0xB8__PS4NS_AEV;

        [LoadFieldIfEqualsSpecialRe4Version(AttSpecialRe4Version.PS4NS, AttSpecialFileType.ONLY_AEV)]
        [FieldOffset(0x0C)]
        public ByteArray4 Unknown_0xBC__PS4NS_AEV;

        [LoadFieldIfEqualsSpecialRe4Version(AttSpecialRe4Version.PS4NS, AttSpecialFileType.ONLY_AEV)]
        [FieldOffset(0x10)]
        public ByteArray4 Unknown_0xC0__PS4NS_AEV;

        [LoadFieldIfEqualsSpecialRe4Version(AttSpecialRe4Version.PS4NS, AttSpecialFileType.ONLY_AEV)]
        [FieldOffset(0x14)]
        public ByteArray4 Unknown_0xC4__PS4NS_AEV;

        [LoadFieldIfEqualsSpecialRe4Version(AttSpecialRe4Version.PS4NS, AttSpecialFileType.ONLY_AEV)]
        [FieldOffset(0x18)]
        public ByteArray4 Unknown_0xC8__PS4NS_AEV;

        [LoadFieldIfEqualsSpecialRe4Version(AttSpecialRe4Version.PS4NS, AttSpecialFileType.ONLY_AEV)]
        [FieldOffset(0x1C)]
        public ByteArray4 Unknown_0xCC__PS4NS_AEV;

        [LoadFieldIfEqualsSpecialRe4Version(AttSpecialRe4Version.PS4NS, AttSpecialFileType.ONLY_AEV)]
        [FieldOffset(0x20)]
        public ByteArray4 Unknown_0xD0__PS4NS_AEV;

        [LoadFieldIfEqualsSpecialRe4Version(AttSpecialRe4Version.PS4NS, AttSpecialFileType.ONLY_AEV)]
        [FieldOffset(0x24)]
        public ByteArray4 Unknown_0xD4__PS4NS_AEV;

        [LoadFieldIfEqualsSpecialRe4Version(AttSpecialRe4Version.PS4NS, AttSpecialFileType.ONLY_AEV)]
        [FieldOffset(0x28)]
        public ByteArray4 Unknown_0xD8__PS4NS_AEV;

        [LoadFieldIfEqualsSpecialRe4Version(AttSpecialRe4Version.PS4NS, AttSpecialFileType.ONLY_AEV)]
        [FieldOffset(0x2C)]
        public ByteArray4 Unknown_0xDC__PS4NS_AEV;

        [LoadFieldIfEqualsSpecialRe4Version(AttSpecialRe4Version.PS4NS, AttSpecialFileType.ONLY_AEV)]
        [FieldOffset(0x30)]
        public ByteArray4 Unknown_0xE0__PS4NS_AEV;

        [LoadFieldIfEqualsSpecialRe4Version(AttSpecialRe4Version.PS4NS, AttSpecialFileType.ONLY_AEV)]
        [FieldOffset(0x34)]
        public ByteArray4 Unknown_0xE4__PS4NS_AEV;

        [LoadFieldIfEqualsSpecialRe4Version(AttSpecialRe4Version.PS4NS, AttSpecialFileType.ONLY_AEV)]
        [FieldOffset(0x38)]
        public ByteArray4 Unknown_0xE8__PS4NS_AEV;

        [LoadFieldIfEqualsSpecialRe4Version(AttSpecialRe4Version.PS4NS, AttSpecialFileType.ONLY_AEV)]
        [FieldOffset(0x3C)]
        public ByteArray4 Unknown_0xEC__PS4NS_AEV;
    }

    // Outros Types:

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct Special_Second_Type01_WarpDoor
    {
        [IgnoreThisAndUseSubFields]
        [FieldOffset(0x0C)]
        public Special_Second_Type01_WarpDoor_P1 Type01_WarpDoor_P1;

        [IgnoreThisAndUseSubFields]
        [FieldOffset(0x14)]
        public Special_Second_Type01_WarpDoor_Padding Padding;

        [IgnoreThisAndUseSubFields]
        [FieldOffset(0x18)]
        public Special_Second_Type01_WarpDoor_P2 Type01_WarpDoor_P2;
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct Special_Second_Type01_WarpDoor_PS4NS
    {
        [IgnoreThisAndUseSubFields]
        [FieldOffset(0x0C)]
        public Special_Second_Type01_WarpDoor_P1 Type01_WarpDoor_P1;

        [IgnoreThisAndUseSubFields]
        [FieldOffset(0x14)]
        public Special_Second_Type01_WarpDoor_Padding_PS4NS Padding;

        [IgnoreThisAndUseSubFields]
        [FieldOffset(0x20)]
        public Special_Second_Type01_WarpDoor_P2 Type01_WarpDoor_P2;
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct Special_Second_Type01_WarpDoor_P1
    {
        [FieldOffset(0x00)]
        public FloatEnd Destination_Facing_Angle;

        [FieldOffset(0x04)]
        public UInt16Big Destination_Room;
        
        [FieldDescription("0x00: None\n0x01: LockClose\n0x02: LockOpen")]
        [FieldOffset(0x06)]
        public byte Locked_Door_Type; //KeyType

        [FieldOffset(0x07)]
        public byte Locked_Door_Index; //LockFlag
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct Special_Second_Type01_WarpDoor_Padding
    {
        [FieldOffset(0x00)]
        public ByteArray4 Warp_Door_Padding;
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct Special_Second_Type01_WarpDoor_Padding_PS4NS
    {
        [FieldOffset(0x00)]
        public ByteArray4 Warp_Door_Padding1;

        [FieldOffset(0x04)]
        public ByteArray4 Warp_Door_Padding2;

        [FieldOffset(0x08)]
        public ByteArray4 Warp_Door_Padding3;
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct Special_Second_Type01_WarpDoor_P2
    {
        [FieldOffset(0x00)]
        public byte Warp_Door_Part_Number; //PartNumber
        [FieldOffset(0x01)]
        public byte Warp_Door_Key_Sound_Effect; //KeySoundEffect
        [FieldOffset(0x02)]
        public byte Warp_Door_Open_Sound_Effect; //OpenSoundEffect
        [FieldOffset(0x03)]
        public byte Warp_Door_Fade_Effect; //FadeEffect
    }


    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct Special_Second_Type04_GroupedEnemy
    {
        [FieldDescription("AEVFlagTarget Block_Target\n0x00: Room\n0x01: RoomSave\n0x02: ScenarioFlags\nDetermines which block of flags is tageted for change.")]
        [FieldOffset(0x00)]
        public byte Enemy_Group_Target; //AEVFlagTarget Block Target

        [FieldDescription("AEVFlagAction Action\n0x00: On\n0x01: Off\nDetermines if we're enabling or disabling the target flag.")]
        [FieldOffset(0x01)]
        public byte Enemy_Group_Action; // AEVFlagAction

        [FieldDescription("uint16_t Target_ID\nThe flag that gets changed by the event triggering.\n*Note* This value is a 2 byte int even though the max flag value is 0xFF.")]
        [FieldOffset(0x02)]
        public UInt16End Enemy_Group_Number;
    }


    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct Special_Second_Type05_Message
    {
        [FieldDescription("AEVMessageBlock Target_Block\n0x00: RoomMessage\n0x01: CommonMessage\nDetermines if the event targets the room MDT or the core MDT.")]
        [FieldOffset(0x00)]
        public UInt16End MessageType;

        [FieldDescription("uint16_t Message_Index\nDetermines which MDT line is grabbed from the target block.")]
        [FieldOffset(0x02)]
        public UInt16End RoomMessageNumber;

        [FieldDescription("uint8_t Camera_Index\nDetermines which index CAM is used when interacting with the event.")]
        [FieldOffset(0x04)]
        public byte CameraNumber;

        [FieldDescription("AEVMessageSoundBlock Sound_Block\n0x00: Room\n0x01: Player\nDetermines what sound block is targeted when picking the sound.")]
        [FieldOffset(0x05)]
        public byte SoundEffectType;

        [FieldDescription("uint8_t Sound_Index\nIndex of sound to be played from the selected block when displaying the message event..")]
        [FieldOffset(0x06)]
        public UInt16End SoundEffectNumber;
    }


    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct Special_Second_Type08_TypeWriter
    {
        [FieldOffset(0x00)]
        public UInt32End TerminalNumber;
    }


    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct Special_Second_Type0A_Damage
    {
        [FieldDescription("The duration between applications of damage.")]
        [DecNumber]
        [FieldOffset(0x00)]
        public UInt32End Damage_Cooldown;

        [FieldDescription("Determines which animation is played when getting damaged by the event.")]
        [FieldOffset(0x04)]
        public byte Damage_Type;

        [FieldDescription("Determines how the damage event behaves.")]
        [FieldOffset(0x05)]
        public byte Damage_Flags;

        [FieldDescription("Determines how much damage is dealt by each damage application.\n(how much health it removes per instance)")]
        [DecNumber]
        [FieldOffset(0x08)]
        public UInt32End Damage_Amount;

        [FieldDescription("Determines which direction (relative to room local north) the player gets knocked back.")]
        [FieldOffset(0x0C)]
        public FloatEnd Damage_Angle;

    }


    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct Special_Second_Type0B_FalseCollision
    {
        [FieldOffset(0x00)]
        public UInt32End SCRAT_FunctionPtr1__32;

        [FieldOffset(0x04)]
        public UInt32End SCRAT_FunctionPtr2__32;

        [FieldOffset(0x08)]
        public byte SCRAT_Active;

        [FieldOffset(0x09)]
        public byte SCRAT_Padding1;

        [FieldOffset(0x0A)]
        public byte SCRAT_Padding2;

        [FieldOffset(0x0B)]
        public byte SCRAT_Padding3;

        [FieldOffset(0x0C)]
        public UInt32End SCRAT_Unknown;

        [FieldOffset(0x10)]
        public UInt32End SCRAT_SATFlags;

        [FieldOffset(0x14)]
        public UInt32End SCRAT_EATFlags;

        [FieldOffset(0x18)]
        public UInt32End SCRAT_SetFlags;
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct Special_Second_Type0B_FalseCollision_PS4NS
    {
        [FieldOffset(0x00)]
        public UInt64End SCRAT_FunctionPtr1__64;

        [FieldOffset(0x08)]
        public UInt64End SCRAT_FunctionPtr2__64;

        [FieldOffset(0x10)]
        public byte SCRAT_Active;

        [FieldOffset(0x11)]
        public byte SCRAT_Padding1;

        [FieldOffset(0x12)]
        public byte SCRAT_Padding2;

        [FieldOffset(0x13)]
        public byte SCRAT_Padding3;

        [FieldOffset(0x14)]
        public UInt32End SCRAT_Unknown;

        [FieldOffset(0x18)]
        public UInt32End SCRAT_SATFlags;

        [FieldOffset(0x1C)]
        public UInt32End SCRAT_EATFlags;

        [FieldOffset(0x20)]
        public UInt32End SCRAT_SetFlags;
    }


    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct Special_Second_Type0D_FieldInfo
    {
        [FieldOffset(0x00)]
        public UInt32End FieldID;
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct Special_Second_Type10_Ladder //uhd ps4ns
    {
        [FieldOffset(0x0C)]
        public FloatEnd Ladder_Facing_Angle;

        [IgnoreThisAndUseSubFields]
        [FieldOffset(0x10)]
        public Special_Second_Type10_Ladder_Part2 Part2;
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct Special_Second_Type10_Ladder_PS2
    {
        [FieldOffset(0x10)]
        public FloatEnd Ladder_Facing_Angle;

        [IgnoreThisAndUseSubFields]
        [FieldOffset(0x14)]
        public Special_Second_Type10_Ladder_Part2 Part2;
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct Special_Second_Type10_Ladder_Part2
    {
        [DecNumber]
        [FieldOffset(0x00)]
        public sbyte Ladder_Step_Count;

        [FieldOffset(0x01)]
        public byte Ladder_Parameter_0;

        [FieldOffset(0x02)]
        public byte Ladder_Parameter_1;

        [FieldOffset(0x03)]
        public byte Ladder_Parameter_2;

        [FieldOffset(0x04)]
        public byte Ladder_Parameter_3;

        [FieldOffset(0x05)]
        public byte Unknown_SG;

        [FieldOffset(0x06)]
        public ByteArray2 Unknown_SH;
    }


    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct Special_Second_Type11_ItemDependentEvents
    {
        [FieldOffset(0x00)]
        public UInt32End Needed_Item_Number;
    }


    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct Special_Second_Type12_AshleyHideCommand_UHD
    {
        [FieldOffset(0x00)]
        public ByteArray4 Unknown_SM;

        [UseUpdateMethods(UpdateMethodsFlags.Update_OrbitCamera)]
        [FieldOffset(0x04)]
        public FloatEnd HidingZoneCorner0_X;

        [UseUpdateMethods(UpdateMethodsFlags.Update_OrbitCamera)]
        [FieldOffset(0x08)]
        public FloatEnd HidingZoneCorner0_Z;

        [UseUpdateMethods(UpdateMethodsFlags.Update_OrbitCamera)]
        [FieldOffset(0x0C)]
        public FloatEnd HidingZoneCorner1_X;

        [UseUpdateMethods(UpdateMethodsFlags.Update_OrbitCamera)]
        [FieldOffset(0x10)]
        public FloatEnd HidingZoneCorner1_Z;

        [UseUpdateMethods(UpdateMethodsFlags.Update_OrbitCamera)]
        [FieldOffset(0x14)]
        public FloatEnd HidingZoneCorner2_X;

        [UseUpdateMethods(UpdateMethodsFlags.Update_OrbitCamera)]
        [FieldOffset(0x18)]
        public FloatEnd HidingZoneCorner2_Z;

        [UseUpdateMethods(UpdateMethodsFlags.Update_OrbitCamera)]
        [FieldOffset(0x1C)]
        public FloatEnd HidingZoneCorner3_X;

        [UseUpdateMethods(UpdateMethodsFlags.Update_OrbitCamera)]
        [FieldOffset(0x20)]
        public FloatEnd HidingZoneCorner3_Z;

        [UseUpdateMethods(UpdateMethodsFlags.Update_OrbitCamera)]
        [FieldOffset(0x24)]
        public FloatEnd Hidingpoint_X;

        [UseUpdateMethods(UpdateMethodsFlags.Update_OrbitCamera)]
        [FieldOffset(0x28)]
        public FloatEnd Hidingpoint_Y;

        [UseUpdateMethods(UpdateMethodsFlags.Update_OrbitCamera)]
        [FieldOffset(0x2C)]
        public FloatEnd Hidingpoint_Z;

        [FieldOffset(0x30)]
        public ByteArray4 HideCmd_Padding;

        [FieldOffset(0x34)]
        public byte Unknown_SP;

        [FieldOffset(0x35)]
        public byte Unknown_SQ;

        [FieldOffset(0x36)]
        public ByteArray2 Unknown_SR;
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct Special_Second_Type12_AshleyHideCommand_PS4NS
    {
        [FieldOffset(0x00)]
        public ByteArray4 Unknown_SM;

        [UseUpdateMethods(UpdateMethodsFlags.Update_OrbitCamera)]
        [FieldOffset(0x04)]
        public FloatEnd HidingZoneCorner0_X;

        [UseUpdateMethods(UpdateMethodsFlags.Update_OrbitCamera)]
        [FieldOffset(0x08)]
        public FloatEnd HidingZoneCorner0_Z;

        [UseUpdateMethods(UpdateMethodsFlags.Update_OrbitCamera)]
        [FieldOffset(0x0C)]
        public FloatEnd HidingZoneCorner1_X;

        [UseUpdateMethods(UpdateMethodsFlags.Update_OrbitCamera)]
        [FieldOffset(0x10)]
        public FloatEnd HidingZoneCorner1_Z;

        [UseUpdateMethods(UpdateMethodsFlags.Update_OrbitCamera)]
        [FieldOffset(0x14)]
        public FloatEnd HidingZoneCorner2_X;

        [UseUpdateMethods(UpdateMethodsFlags.Update_OrbitCamera)]
        [FieldOffset(0x18)]
        public FloatEnd HidingZoneCorner2_Z;

        [UseUpdateMethods(UpdateMethodsFlags.Update_OrbitCamera)]
        [FieldOffset(0x1C)]
        public FloatEnd HidingZoneCorner3_X;

        [UseUpdateMethods(UpdateMethodsFlags.Update_OrbitCamera)]
        [FieldOffset(0x20)]
        public FloatEnd HidingZoneCorner3_Z;

        [FieldOffset(0x24)]
        public ByteArray4 HideCmd_Padding0;

        [UseUpdateMethods(UpdateMethodsFlags.Update_OrbitCamera)]
        [FieldOffset(0x28)]
        public FloatEnd Hidingpoint_X;

        [UseUpdateMethods(UpdateMethodsFlags.Update_OrbitCamera)]
        [FieldOffset(0x2C)]
        public FloatEnd Hidingpoint_Y;

        [UseUpdateMethods(UpdateMethodsFlags.Update_OrbitCamera)]
        [FieldOffset(0x30)]
        public FloatEnd Hidingpoint_Z;

        [FieldOffset(0x34)]
        public ByteArray4 HideCmd_Padding1;

        [FieldOffset(0x38)]
        public ByteArray4 HideCmd_Padding2;

        [FieldOffset(0x3C)]
        public ByteArray4 HideCmd_Padding3;

        [FieldOffset(0x40)]
        public byte Unknown_SP;

        [FieldOffset(0x41)]
        public byte Unknown_SQ;

        [FieldOffset(0x42)]
        public ByteArray2 Unknown_SR;
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct Special_Second_Type12_AshleyHideCommand_PS2
    {
        [UseUpdateMethods(UpdateMethodsFlags.Update_OrbitCamera)]
        [FieldOffset(0x00)]
        public FloatEnd Hidingpoint_X;

        [UseUpdateMethods(UpdateMethodsFlags.Update_OrbitCamera)]
        [FieldOffset(0x04)]
        public FloatEnd Hidingpoint_Y;

        [UseUpdateMethods(UpdateMethodsFlags.Update_OrbitCamera)]
        [FieldOffset(0x08)]
        public FloatEnd Hidingpoint_Z;

        [FieldOffset(0x0C)]
        public ByteArray4 Hidingpoint_W;

        [FieldOffset(0x10)]
        public ByteArray4 Unknown_SM;

        [UseUpdateMethods(UpdateMethodsFlags.Update_OrbitCamera)]
        [FieldOffset(0x14)]
        public FloatEnd HidingZoneCorner0_X;

        [UseUpdateMethods(UpdateMethodsFlags.Update_OrbitCamera)]
        [FieldOffset(0x18)]
        public FloatEnd HidingZoneCorner0_Z;

        [UseUpdateMethods(UpdateMethodsFlags.Update_OrbitCamera)]
        [FieldOffset(0x1C)]
        public FloatEnd HidingZoneCorner1_X;

        [UseUpdateMethods(UpdateMethodsFlags.Update_OrbitCamera)]
        [FieldOffset(0x20)]
        public FloatEnd HidingZoneCorner1_Z;

        [UseUpdateMethods(UpdateMethodsFlags.Update_OrbitCamera)]
        [FieldOffset(0x24)]
        public FloatEnd HidingZoneCorner2_X;

        [UseUpdateMethods(UpdateMethodsFlags.Update_OrbitCamera)]
        [FieldOffset(0x28)]
        public FloatEnd HidingZoneCorner2_Z;

        [UseUpdateMethods(UpdateMethodsFlags.Update_OrbitCamera)]
        [FieldOffset(0x2C)]
        public FloatEnd HidingZoneCorner3_X;

        [UseUpdateMethods(UpdateMethodsFlags.Update_OrbitCamera)]
        [FieldOffset(0x30)]
        public FloatEnd HidingZoneCorner3_Z;

        [FieldOffset(0x34)]
        public ByteArray4 HideCmd_Padding;

        [FieldOffset(0x38)]
        public byte Unknown_SP;

        [FieldOffset(0x39)]
        public byte Unknown_SQ;

        [FieldOffset(0x3A)]
        public ByteArray2 Unknown_SR;
    }


    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct Special_Second_Type13_LocalTeleportation 
    {
        [FieldOffset(0x0C)]
        public FloatEnd Teleportation_Facing_Angle;
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct Special_Second_Type13_LocalTeleportation_PS2
    {
        [FieldOffset(0x10)]
        public FloatEnd Teleportation_Facing_Angle;
    }


    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct Special_Second_Type15_AdaGrappleGun 
    {
        [UseUpdateMethods(UpdateMethodsFlags.Update_OrbitCamera)]
        [FieldOffset(0x0C)]
        public FloatEnd EndPoint_X__GrappleGun;

        [UseUpdateMethods(UpdateMethodsFlags.Update_OrbitCamera)]
        [FieldOffset(0x10)]
        public FloatEnd EndPoint_Y__GrappleGun;

        [UseUpdateMethods(UpdateMethodsFlags.Update_OrbitCamera)]
        [FieldOffset(0x14)]
        public FloatEnd EndPoint_Z__GrappleGun;

        [UseUpdateMethods(UpdateMethodsFlags.Update_OrbitCamera)]
        [FieldOffset(0x18)]
        public FloatEnd ThirdPoint_X__GrappleGun;

        [UseUpdateMethods(UpdateMethodsFlags.Update_OrbitCamera)]
        [FieldOffset(0x1C)]
        public FloatEnd ThirdPoint_Y__GrappleGun;

        [UseUpdateMethods(UpdateMethodsFlags.Update_OrbitCamera)]
        [FieldOffset(0x20)]
        public FloatEnd ThirdPoint_Z__GrappleGun;

        [FieldOffset(0x24)]
        public FloatEnd GrappleGun_Facing_Angle;

        [FieldOffset(0x28)]
        public byte GrappleGun_Paremeter0;

        [FieldOffset(0x29)]
        public byte GrappleGun_Paremeter1;

        [FieldOffset(0x2A)]
        public byte GrappleGun_Paremeter2;

        [FieldOffset(0x2B)]
        public byte GrappleGun_Paremeter3;
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct Special_Second_Type15_AdaGrappleGun_PS2
    {
        [UseUpdateMethods(UpdateMethodsFlags.Update_OrbitCamera)]
        [FieldOffset(0x10)]
        public FloatEnd EndPoint_X__GrappleGun;

        [UseUpdateMethods(UpdateMethodsFlags.Update_OrbitCamera)]
        [FieldOffset(0x14)]
        public FloatEnd EndPoint_Y__GrappleGun;

        [UseUpdateMethods(UpdateMethodsFlags.Update_OrbitCamera)]
        [FieldOffset(0x18)]
        public FloatEnd EndPoint_Z__GrappleGun;

        [FieldOffset(0x1C)]
        public ByteArray4 EndPoint_W__GrappleGun;

        [UseUpdateMethods(UpdateMethodsFlags.Update_OrbitCamera)]
        [FieldOffset(0x20)]
        public FloatEnd ThirdPoint_X__GrappleGun;

        [UseUpdateMethods(UpdateMethodsFlags.Update_OrbitCamera)]
        [FieldOffset(0x24)]
        public FloatEnd ThirdPoint_Y__GrappleGun;

        [UseUpdateMethods(UpdateMethodsFlags.Update_OrbitCamera)]
        [FieldOffset(0x28)]
        public FloatEnd ThirdPoint_Z__GrappleGun;

        [FieldOffset(0x2C)]
        public ByteArray4 ThirdPoint_W__GrappleGun;

        [FieldOffset(0x30)]
        public FloatEnd GrappleGun_Facing_Angle;

        [FieldOffset(0x34)]
        public byte GrappleGun_Paremeter0;

        [FieldOffset(0x35)]
        public byte GrappleGun_Paremeter1;

        [FieldOffset(0x36)]
        public byte GrappleGun_Paremeter2;

        [FieldOffset(0x37)]
        public byte GrappleGun_Paremeter3;

    }

    // Mods




}