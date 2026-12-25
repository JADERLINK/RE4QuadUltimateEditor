using Archives.ZAttributes;
using Archives.ZAttributes.SpecificProps;
using Archives.ZAttributes.SpecificProps.LIT;
using SimpleEndianTypes;
using System.Runtime.InteropServices;

namespace Archives.ZStructs
{
    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct My_LIT_LightEntrys_LineStruct
    {
        /*
        Informativos:
        Tamanhos dos arrry por versão do jogo e tipo de arquivo
        BIG      = 300   Big Endian = GC/WII/X360/PS3
        UHD      = 300
        PS4/NS   = 300
        PS2/2007 = 112
        */

        [IsNotProperty]
        [FieldOffset(0)]
        public fixed byte FullArray[300]; // Todos os campos disponiveis

        [IsNotProperty]
        [FieldOffset(0)]
        public fixed byte UhdArray[300]; // Uhd / PS4 / NS / BigEndian

        [IsNotProperty]
        [FieldOffset(0)]
        public fixed byte Ps2Array[112]; // 2007ps2

        [DefineLitEntryCategory(AttLitEntryCategory.Light_Metadata)]
        [IgnoreThisAndUseSubFields]
        [FieldOffset(0x00)]
        public LIT_ENTRY_Light_Metadata Metadata; // all

        [DefineLitEntryCategory(AttLitEntryCategory.Light_Definition)]
        [LoadFieldIfEqualsAttIsRe4Version3(AttIsRe4Version3.UHD_PS4NS_BIG)]
        [IgnoreThisAndUseSubFields]
        [FieldOffset(0x04)]
        public LIT_ENTRY_Light_Definition_UHD Light_Definition_UHD;

        [DefineLitEntryCategory(AttLitEntryCategory.Light_Definition)]
        [LoadFieldIfEqualsAttIsRe4Version3(AttIsRe4Version3.V2007PS2)]
        [IgnoreThisAndUseSubFields]
        [FieldOffset(0x04)]
        public LIT_ENTRY_Light_Definition_PS2 Light_Definition_PS2;

        [DefineLitEntryCategory(AttLitEntryCategory.Object_Settings)]
        [IgnoreThisAndUseSubFields]
        [FieldOffset(0x1C)]
        public LIT_ENTRY_Object_Settings Object_Settings; //all

        [DefineLitEntryCategory(AttLitEntryCategory.Light_Parameter)]
        [IgnoreThisAndUseSubFields]
        [FieldOffset(0x2C)]
        public LIT_ENTRY_Light_Parameter_Area Light_Parameter; //all

        [IsNotProperty]
        [FieldOffset(0x2C)]
        public LIT_ENTRY_Light_Parameter_RenderMode Light_Parameter_RenderMode; // usado somente para a renderização

        //LIT_ENTRY_Light_Attribute

        [DefineLitEntryCategory(AttLitEntryCategory.Light_Attribute)]
        [LoadFieldIfEqualsAttIsRe4Version3(AttIsRe4Version3.V2007PS2)]
        [IgnoreThisAndUseSubFields]
        [FieldOffset(0x50)]
        public LIT_ENTRY_Light_Attribute Light_Attribute_PS2;

        [SubtypeAttributeCat(LIT_Subtype_Attribute.Attribute_Unknown)]
        [DefineLitEntryCategory(AttLitEntryCategory.Light_Attribute)]
        [LoadFieldIfEqualsAttIsRe4Version3(AttIsRe4Version3.V2007PS2)]
        [IgnoreThisAndUseSubFields]
        [FieldOffset(0x50)]
        public LIT_ENTRY_Light_Attribute_Unknowns_PS2 Light_Attribute_Unknowns_PS2;

        [DefineLitEntryCategory(AttLitEntryCategory.Light_Attribute)]
        [LoadFieldIfEqualsAttIsRe4Version3(AttIsRe4Version3.UHD_PS4NS_BIG)]
        [IgnoreThisAndUseSubFields]
        [FieldOffset(0x6C)]
        public LIT_ENTRY_Light_Attribute Light_Attribute_UHD;

        [SubtypeAttributeCat(LIT_Subtype_Attribute.Attribute_Unknown)]
        [DefineLitEntryCategory(AttLitEntryCategory.Light_Attribute)]
        [LoadFieldIfEqualsAttIsRe4Version3(AttIsRe4Version3.UHD_PS4NS_BIG)]
        [IgnoreThisAndUseSubFields]
        [FieldOffset(0x6C)]
        public LIT_ENTRY_Light_Attribute_Unknowns_UHD Light_Attribute_Unknowns_UHD;
    }

    //https://residentevilmodding.boards.net/thread/16631/lit-file-definition
    //https://residentevilmodding.boards.net/thread/11709/resident-evil-4-2007-lit
    //https://docs.google.com/document/d/1Oh9UVyBCR9p_3wVCwTovN1H3NKmm-8U9Cb-Qtt6Xqac/edit?tab=t.0
    //https://github.com/Zatarita/re4-wiki/blob/main/Final/PC/lit.md


    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct LIT_ENTRY_Light_Metadata
    {
        [FieldDescription("Light Format\n{5: unknown, 7: default}\nLight Format is currently unknown.\nMight be a version indicator.")]
        [FieldOffset(0x00)]
        public byte Light_Activated__LIT; //offset 0x00 (Red) : Enum{Byte} - Light Format? {5: unknown, 7: default} Light Format is currently unknown. Might be a version indicator.

        [FieldDescription("Type determines which type of light is cast from the light. EG, spot light, sunlight, point light.")]
        [UseUpdateMethods(UpdateMethodsFlags.Update_MoveObjSelection | UpdateMethodsFlags.Update_OrbitCamera)]
        [FieldOffset(0x01)]
        public byte Light_Type__LIT; //offset 0x01 (Orange): Enum{Byte} - Light Type {0: Constant, 1: Linear, 2: Quadratic, 3: Spotlight, 4: Custom, 5: Parallel, 6: Spot Quad, 7: Local Ambient} Type determines which type of light is cast from the light. EG, spot light, sunlight, point light.

        [FieldDescription("Attributes determine extra information about how the light behaves/changes over time.")]
        [UseUpdateMethods(UpdateMethodsFlags.Update_MoveObjSelection | UpdateMethodsFlags.Update_OrbitCamera)]
        [FieldOffset(0x02)]
        public byte Light_Attributes__LIT; //offset 0x02 (Yellow) : Enum{Byte} - Light Attributes {0: Normal, 1: Flicker, 2: Wave, 3: Spot Rotate, 4: Shadow, 5: Path, 6: Fade. 7: Shine} Attributes determine extra information about how the light behaves/changes over time.

        [FieldDescription("ModelReach\nLight mask determines which objects the light effects.")]
        [FieldOffset(0x03)]
        public byte Light_Mask__LIT; //ModelReach //offset 0x03 (Green) : Flag{Byte} - Light Mask {1: Player, 2: Enemy, 4: Object, 8: Effect, 16: Ambient, 32: Item, 64: Sub Character, 128: Thermo (unused) } Light mask determines which objects the light effects. EG Ignore the player, but light ashlee. These are flags that get added together. See the first message for clarification on flags.
    }

    /*    
     NOME 		uhd		ps2
    PositionX	0X04	0X10
    PositionY	0X08	0X14
    PositionZ	0X0C	0X18
    RangeRadius	0X10	0X04
    ColorRGB	0X14	0X08
    ColorAlfa	0X17	0X0B
    Intensity	0X18	0X0C
     */

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct LIT_ENTRY_Light_Definition_UHD 
    {
        [IgnoreThisAndUseSubFields]
        [FieldOffset(0x00)]
        public ObjectPositionStruct Position__LIT; // offset 0x04 (Purple): Float[3] - Position of the light as an array of floats (x,y,z)

        [FieldDescription("Casting range of the emitted light as a radius with the center point being the position above.")]
        [FieldOffset(0x0C)]
        public FloatEnd Range_Radius__LIT; // offset 0x10 (Orange): Float - Casting range of the emitted light as a radius with the center point being the position above

        [FieldDescription("Color of the emitted light.")]
        [DefineUseColor(AttColorPart.RGB, 0x10)]
        [FieldOffset(0x10)]
        public ByteArray3 Color_RGB__LIT; //Light Color // offset 0x14: Color RGBA[byte, byte, byte, byte] - Color of the emitted light

        [DefineUseColor(AttColorPart.ALPHA, 0x10)]
        [FieldOffset(0x13)]
        public byte Color_Alfa__LIT;

        [FieldDescription("Intensity of the emitted light.")]
        [FieldOffset(0x14)]
        public FloatEnd Intensity__LIT; // offset 0x18 (Yellow): Float - Intensity of the emitted light.
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct LIT_ENTRY_Light_Definition_PS2
    {
        [FieldDescription("Casting range of the emitted light as a radius with the center point being the position above.")]
        [FieldOffset(0x00)]
        public FloatEnd Range_Radius__LIT;

        [FieldDescription("Color of the emitted light.")]
        [DefineUseColor(AttColorPart.RGB, 0x04)]
        [FieldOffset(0x04)]
        public ByteArray3 Color_RGB__LIT;

        [DefineUseColor(AttColorPart.ALPHA, 0x04)]
        [FieldOffset(0x07)]
        public byte Color_Alfa__LIT;

        [FieldDescription("Intensity of the emitted light.")]
        [FieldOffset(0x08)]
        public FloatEnd Intensity__LIT;

        [IgnoreThisAndUseSubFields]
        [FieldOffset(0x0C)]
        public ObjectPositionStruct Position__LIT;
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct LIT_ENTRY_Object_Settings 
    {
        [FieldDescription("Determines what (if any) object the light's position is attached to.")]
        [FieldOffset(0x00)]
        public byte Parent__LIT; //offset 0x1C (Red) : Byte{Byte} - Parent {0: World, 1: Enemy, 2: SMD, 3: Etc Model, 4: Object} determines what (if any) object the light's position is attached to.

        [FieldDescription("Determines the subgroup the lights belong to if any.\nAct's like a \"layer\" that can be disabled.")]
        [FieldOffset(0x01)]
        public byte Subgroup__LIT; // offset 0x1D (Orange): Byte - Subgroup; Determines the subgroup the lights belong to if any. Act's like a "layer" that can be disabled (somehow...?)

        [FieldOffset(0x02)]
        public byte Attributes__LIT; //offset 0x1E (Yellow) : Flag{Byte} - Flags{0: None, 1: Ignore Tuning, 2: Electric Light, 4: Flashlight} Flags augment how the light behaves. This requires more research.

        [FieldDescription("Priority of the light determines which light gets used if more than 6 lights are effecting an object.\nThis isn't a guarentee, more of a preference.\nDefault 3")]
        [FieldOffset(0x03)]
        public byte Priority__LIT; //offset 0x1F (Green) : Byte - Priority of the light determines which light gets used if more than 6 lights are effecting an object. This isn't a guarentee, more of a preference. default 3

        [FieldDescription("Part/Bone number;\nIf there is a parent set (such as an enemy, or SMD)\nThis is the bone that the light get's parented to.\nSuch as an entities hand, or face.")]
        [FieldOffset(0x04)]
        public UInt16End Part_Bone_Number__LIT; //offset 0x20 (Blue) : uint16_t - Part/Bone number; If there is a parent set (such as an enemy, or SMD) This is the bone that the light get's parented to. Such as an entities hand, or face.

        [FieldDescription("If there is a parent set (such as an enemy, or SMD) this is the ID for the parent.")]
        [FieldOffset(0x06)]
        public UInt16End Parent_ID__LIT; //offset 0x22 (Purple) : uint16_t - Parent ID; If there is a parent set (such as an enemy, or SMD) this is the ID for the parent.
    }

    //Light Type Parameter Area
    // PS2 0x2C
    // UHD 0x2C
    //Light Attribute Parameter Area
    // PS2 0x50
    // UHD 0x6C

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct LIT_ENTRY_Light_Parameter_Area
    {
        [SubtypeParameterCat(LIT_Subtype_Parameter.Parameter_Unknown)]
        [IgnoreThisAndUseSubFields]
        [FieldOffset(0x00)]
        public LIT_ENTRY_Light_Parameter_Area_Unknowns Type_Unknowns;

        [SubtypeParameterCat(LIT_Subtype_Parameter.Parameter_Unknown)]
        [LoadFieldIfEqualsAttIsRe4Version3(AttIsRe4Version3.UHD_PS4NS_BIG)]
        [IgnoreThisAndUseSubFields]
        [FieldOffset(0x24)]
        public LIT_ENTRY_Light_Parameter_Area_Unknowns_Extra_UHD Type_Unknowns_Extra_UHD;

        //sub types:

        [SubtypeParameterCat(LIT_Subtype_Parameter.Parameter_Quadratic)]
        [IgnoreThisAndUseSubFields]
        [FieldOffset(0x00)]
        public LIT_ENTRY_Light_Parameter_Type_Quadratic Type_Quadratic;

        [SubtypeParameterCat(LIT_Subtype_Parameter.Parameter_SpotLight)]
        [IgnoreThisAndUseSubFields]
        [FieldOffset(0x00)]
        public LIT_ENTRY_Light_Parameter_Type_Spot_Light Type_Spot_Light;

        [SubtypeParameterCat(LIT_Subtype_Parameter.Parameter_Custom)]
        [IgnoreThisAndUseSubFields]
        [FieldOffset(0x00)]
        public LIT_ENTRY_Light_Parameter_Type_Custom Type_Custom;

        [SubtypeParameterCat(LIT_Subtype_Parameter.Parameter_Parallel)]
        [IgnoreThisAndUseSubFields]
        [FieldOffset(0x00)]
        public LIT_ENTRY_Light_Parameter_Type_Parallel Type_Parallel;

        [SubtypeParameterCat(LIT_Subtype_Parameter.Parameter_SpotQuad)]
        [IgnoreThisAndUseSubFields]
        [FieldOffset(0x00)]
        public LIT_ENTRY_Light_Parameter_Type_Spot_Quad Type_Spot_Quad;

        [SubtypeParameterCat(LIT_Subtype_Parameter.Parameter_LocalAmbient)]
        [IgnoreThisAndUseSubFields]
        [FieldOffset(0x00)]
        public LIT_ENTRY_Light_Parameter_Type_Local_Ambient Type_Local_Ambient;
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct LIT_ENTRY_Light_Parameter_Area_Unknowns
    {
        [FieldOffset(0x00)]
        public ByteArray4 LIT_Offset_0x2C;
        [FieldOffset(0x04)]
        public ByteArray4 LIT_Offset_0x30;
        [FieldOffset(0x08)]
        public ByteArray4 LIT_Offset_0x34;
        [FieldOffset(0x0C)]
        public ByteArray4 LIT_Offset_0x38;
        [FieldOffset(0x10)]
        public ByteArray4 LIT_Offset_0x3C;
        [FieldOffset(0x14)]
        public ByteArray4 LIT_Offset_0x40;
        [FieldOffset(0x18)]
        public ByteArray4 LIT_Offset_0x44;
        [FieldOffset(0x1C)]
        public ByteArray4 LIT_Offset_0x48;
        [FieldOffset(0x20)]
        public ByteArray4 LIT_Offset_0x4C;
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct LIT_ENTRY_Light_Parameter_Area_Unknowns_Extra_UHD
    {
        [FieldOffset(0x00)]
        public ByteArray4 LIT_Offset_0x50;
        [FieldOffset(0x04)]
        public ByteArray4 LIT_Offset_0x54;
        [FieldOffset(0x08)]
        public ByteArray4 LIT_Offset_0x58;
        [FieldOffset(0x0C)]
        public ByteArray4 LIT_Offset_0x5C;
        [FieldOffset(0x10)]
        public ByteArray4 LIT_Offset_0x60;
        [FieldOffset(0x14)]
        public ByteArray4 LIT_Offset_0x64;
    }


    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct LIT_ENTRY_Light_Attribute
    {
        [SubtypeAttributeCat(LIT_Subtype_Attribute.Attribute_Flicker)]
        [IgnoreThisAndUseSubFields]
        [FieldOffset(0x00)]
        public LIT_ENTRY_Light_Attribute_Type_Flicker Type_Flicker;

        [SubtypeAttributeCat(LIT_Subtype_Attribute.Attribute_Wave)]
        [IgnoreThisAndUseSubFields]
        [FieldOffset(0x00)]
        public LIT_ENTRY_Light_Attribute_Type_Wave Type_Wave;

        [SubtypeAttributeCat(LIT_Subtype_Attribute.Attribute_SpotRotate)]
        [IgnoreThisAndUseSubFields]
        [FieldOffset(0x00)]
        public LIT_ENTRY_Light_Attribute_Type_Spot_Rotate Type_Spot_Rotate;

        [SubtypeAttributeCat(LIT_Subtype_Attribute.Attribute_Shadow)]
        [IgnoreThisAndUseSubFields]
        [FieldOffset(0x00)]
        public LIT_ENTRY_Light_Attribute_Type_Shadow Type_Shadow;

        [SubtypeAttributeCat(LIT_Subtype_Attribute.Attribute_Path)]
        [IgnoreThisAndUseSubFields]
        [FieldOffset(0x00)]
        public LIT_ENTRY_Light_Attribute_Type_Path Type_Path;

        [SubtypeAttributeCat(LIT_Subtype_Attribute.Attribute_Fade)]
        [IgnoreThisAndUseSubFields]
        [FieldOffset(0x00)]
        public LIT_ENTRY_Light_Attribute_Type_Fade Type_Fade;

        [SubtypeAttributeCat(LIT_Subtype_Attribute.Attribute_Shine)]
        [IgnoreThisAndUseSubFields]
        [FieldOffset(0x00)]
        public LIT_ENTRY_Light_Attribute_Type_Shine Type_Shine;
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct LIT_ENTRY_Light_Attribute_Unknowns_PS2 
    {
        [FieldOffset(0x00)]
        public ByteArray4 LIT_Offset_0x50;
        [FieldOffset(0x04)]
        public ByteArray4 LIT_Offset_0x54;
        [FieldOffset(0x08)]
        public ByteArray4 LIT_Offset_0x58;
        [FieldOffset(0x0C)]
        public ByteArray4 LIT_Offset_0x5C;
        [FieldOffset(0x10)]
        public ByteArray4 LIT_Offset_0x60;
        [FieldOffset(0x14)]
        public ByteArray4 LIT_Offset_0x64;
        [FieldOffset(0x18)]
        public ByteArray4 LIT_Offset_0x68;
        [FieldOffset(0x1C)]
        public ByteArray4 LIT_Offset_0x6C;
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct LIT_ENTRY_Light_Attribute_Unknowns_UHD
    {
        [FieldOffset(0x00)]
        public ByteArray4 LIT_Offset_0x6C;
        [FieldOffset(0x04)]
        public ByteArray4 LIT_Offset_0x70;
        [FieldOffset(0x08)]
        public ByteArray4 LIT_Offset_0x74;
        [FieldOffset(0x0C)]
        public ByteArray4 LIT_Offset_0x78;
        [FieldOffset(0x10)]
        public ByteArray4 LIT_Offset_0x7C;
        [FieldOffset(0x14)]
        public ByteArray4 LIT_Offset_0x80;
        [FieldOffset(0x18)]
        public ByteArray4 LIT_Offset_0x84;
        [FieldOffset(0x1C)]
        public ByteArray4 LIT_Offset_0x88;
        [FieldOffset(0x20)]
        public ByteArray4 LIT_Offset_0x8C;
        [FieldOffset(0x24)]
        public ByteArray4 LIT_Offset_0x90;
        [FieldOffset(0x28)]
        public ByteArray4 LIT_Offset_0x94;
        [FieldOffset(0x2C)]
        public ByteArray4 LIT_Offset_0x98;
        [FieldOffset(0x30)]
        public ByteArray4 LIT_Offset_0x9C;
        [FieldOffset(0x34)]
        public ByteArray4 LIT_Offset_0xA0;
        [FieldOffset(0x38)]
        public ByteArray4 LIT_Offset_0xA4;
        [FieldOffset(0x3C)]
        public ByteArray4 LIT_Offset_0xA8;
        [FieldOffset(0x40)]
        public ByteArray4 LIT_Offset_0xAC;
        [FieldOffset(0x44)]
        public ByteArray4 LIT_Offset_0xB0;
        [FieldOffset(0x48)]
        public ByteArray4 LIT_Offset_0xB4;
        [FieldOffset(0x4C)]
        public ByteArray4 LIT_Offset_0xB8;
        [FieldOffset(0x50)]
        public ByteArray4 LIT_Offset_0xBC;
        [FieldOffset(0x54)]
        public ByteArray4 LIT_Offset_0xC0;
        [FieldOffset(0x58)]
        public ByteArray4 LIT_Offset_0xC4;
        [FieldOffset(0x5C)]
        public ByteArray4 LIT_Offset_0xC8;
        [FieldOffset(0x60)]
        public ByteArray4 LIT_Offset_0xCC;
        [FieldOffset(0x44)]
        public ByteArray4 LIT_Offset_0xD0;
        [FieldOffset(0x48)]
        public ByteArray4 LIT_Offset_0xD4;
        [FieldOffset(0x4C)]
        public ByteArray4 LIT_Offset_0xD8;
        [FieldOffset(0x50)]
        public ByteArray4 LIT_Offset_0xDC;
        [FieldOffset(0x54)]
        public ByteArray4 LIT_Offset_0xE0;
        [FieldOffset(0x58)]
        public ByteArray4 LIT_Offset_0xE4;
        [FieldOffset(0x5C)]
        public ByteArray4 LIT_Offset_0xE8;
        [FieldOffset(0x60)]
        public ByteArray4 LIT_Offset_0xEC;
        [FieldOffset(0x64)]
        public ByteArray4 LIT_Offset_0xF0;
        [FieldOffset(0x68)]
        public ByteArray4 LIT_Offset_0xF4;
        [FieldOffset(0x6C)]
        public ByteArray4 LIT_Offset_0xF8;
        [FieldOffset(0x70)]
        public ByteArray4 LIT_Offset_0xFC;
        [FieldOffset(0x74)]
        public ByteArray4 LIT_Offset_0x100;
        [FieldOffset(0x78)]
        public ByteArray4 LIT_Offset_0x104;
        [FieldOffset(0x7C)]
        public ByteArray4 LIT_Offset_0x108;
        [FieldOffset(0x70)]
        public ByteArray4 LIT_Offset_0x10C;
        [FieldOffset(0x74)]
        public ByteArray4 LIT_Offset_0x110;
        [FieldOffset(0x78)]
        public ByteArray4 LIT_Offset_0x114;
        [FieldOffset(0x7C)]
        public ByteArray4 LIT_Offset_0x118;
        [FieldOffset(0x80)]
        public ByteArray4 LIT_Offset_0x11C;
        [FieldOffset(0x84)]
        public ByteArray4 LIT_Offset_0x120;
        [FieldOffset(0x88)]
        public ByteArray4 LIT_Offset_0x124;
        [FieldOffset(0x8C)]
        public ByteArray4 LIT_Offset_0x128;
    }


    //--------------------------------------------------------------
    //Light Types
    /*
    Offsets 0x2C - 0x40 has different uses depending on the Light Type assigned above.
    These are the parameters for each type of light (if there are any) Sadly due to the way this is set up, it would take a LONG TIME to make reference images for each of these. 
    Hopefully you've figured out the pattern above for the offset's position. Sorry for my laziness I've been typing this for almost 4 hours now x.x

    Type Constant:
    None

    Type Linear:
    None

    Type Quadratic:
    offset 0x2C: Float - Smooth Edge

    Type Spot Light:
    offset 0x2C: Float[3] - Position (x, y, z)
    offset 0x38: Float - Spot Light Range (Clamped > 1)
    offset 0x3C: Float - Smooth Edge

    Type Custom:
    offset 0x2C: Float[3] - "Normal" (X, Y, Z)
    offset 0x34: Float[3] - (A0, A1, A2)
    offset 0x40: Float[3] - (K0, K1, K2)
    > Unknown what these are.

    Type Parallel:
    offset 0x2C: Float[3] - Direction (X, Y, Z)
    offset 0x3B: uint32_t - Use Local Direction (0 = false, 1 = true)
    offset 0x3C: Float - Smooth Edge

    Type Spot Quad:
    offset 0x2C: Float[3] - Direction (X, Y, Z)
    offset 0x38: Float - Spot Light Range (Clamped > 1)
    offset 0x3C: Float - Smooth Edge

    Type Local Ambient:
    offset 0x2C Float - Smooth Edge

    Smooth Edge seems to attempt to average the light values per edge instead of vertex.

    There appears to be a bunch of unused bytes in here. This may be here as a spacer for the game to use at runtime, or it may be "clobber" space for the above parameters.
    */

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct LIT_ENTRY_Light_Parameter_Type_Quadratic
    {      
        [FieldOffset(0x00)]
        public FloatEnd Smooth_Edge__Light_Type_Quadratic_LIT;
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct LIT_ENTRY_Light_Parameter_Type_Spot_Light
    {
        // Spot_Light_Position é um angulo
        [FieldOffset(0x00)]
        public FloatEnd Spot_Light_Angle_X__LIT;

        [FieldOffset(0x04)]
        public FloatEnd Spot_Light_Angle_Y__LIT;

        [FieldOffset(0x08)]
        public FloatEnd Spot_Light_Angle_Z__LIT;

        // Spot_Light vai de 0 a 90
        [FieldOffset(0x0C)]
        public FloatEnd Spot_Light_Range__LIT;

        [FieldOffset(0x10)]
        public FloatEnd Spot_Light_Smooth_Edge__LIT;
    }


    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct LIT_ENTRY_Light_Parameter_Type_Custom
    {
        [FieldOffset(0x00)]
        public FloatEnd Custom_Normal_X__LIT;

        [FieldOffset(0x04)]
        public FloatEnd Custom_Normal_Y__LIT;

        [FieldOffset(0x08)]
        public FloatEnd Custom_Normal_Z__LIT;

        [FieldOffset(0x0C)]
        public FloatEnd Custom_A0__LIT;

        [FieldOffset(0x10)]
        public FloatEnd Custom_A1__LIT;

        [FieldOffset(0x14)]
        public FloatEnd Custom_A2__LIT;

        [FieldOffset(0x18)]
        public FloatEnd Custom_K0__LIT;

        [FieldOffset(0x1C)]
        public FloatEnd Custom_K1__LIT;

        [FieldOffset(0x20)]
        public FloatEnd Custom_K2__LIT;
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct LIT_ENTRY_Light_Parameter_Type_Parallel
    {
        [UseUpdateMethods(UpdateMethodsFlags.Update_OrbitCamera)]
        [FieldOffset(0x00)]
        public FloatEnd Parallel_Direction_X__LIT;

        [UseUpdateMethods(UpdateMethodsFlags.Update_OrbitCamera)]
        [FieldOffset(0x04)]
        public FloatEnd Parallel_Direction_Y__LIT;

        [UseUpdateMethods(UpdateMethodsFlags.Update_OrbitCamera)]
        [FieldOffset(0x08)]
        public FloatEnd Parallel_Direction_Z__LIT;

        [FieldDescription("Use Local Direction (0 = false, 1 = true)")]
        [FieldOffset(0x0C)]
        public UInt32End Use_Local_Direction__LIT;

        [FieldOffset(0x10)]
        public FloatEnd Parallel_Smooth_Edge__LIT;
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct LIT_ENTRY_Light_Parameter_Type_Spot_Quad
    {
        // Spot_Quad_Direction é um angulo
        [FieldOffset(0x00)]
        public FloatEnd Spot_Quad_Angle_X__LIT;

        [FieldOffset(0x04)]
        public FloatEnd Spot_Quad_Angle_Y__LIT;

        [FieldOffset(0x08)]
        public FloatEnd Spot_Quad_Angle_Z__LIT;

        // Spot_Quad_Range vai de 0 a 90 
        [FieldOffset(0x0C)]
        public FloatEnd Spot_Quad_Range__LIT;

        [FieldOffset(0x10)]
        public FloatEnd Spot_Quad_Smooth_Edge__LIT;
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct LIT_ENTRY_Light_Parameter_Type_Local_Ambient
    {
        [FieldOffset(0x00)]
        public FloatEnd Local_Ambient_Smooth_Edge__LIT;
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct LIT_ENTRY_Light_Parameter_RenderMode // usados para renderizar os tipos "6|Spot_Quad", "5|Parallel" e "3|Spot_Light"
    {
        [FieldOffset(0x00)]
        public FloatEnd Direction_Or_Angle_X__LIT;

        [FieldOffset(0x04)]
        public FloatEnd Direction_Or_Angle_Y__LIT;

        [FieldOffset(0x08)]
        public FloatEnd Direction_Or_Angle_Z__LIT;

        [FieldOffset(0x0C)]
        public FloatEnd Range__LIT; // não usado em Parallel
    }

    //--------------------------------------------------------------
    //Attribute Types
    /*
    Offsets 0x6C - 0x84 is a multipurpose similar to the light type properties. These change depending on which value is set in the Light Attributes property.

    Type Flicker:
    offset 0x6C: Color RGBA[byte, byte, byte, byte] - Flicker Color
    offset 0x70: Byte - Flicker Range

    Flicker Range determines the "spread" of the flicker effect. Higher value is a more intense effect

    Type Wave:
    offset 0x6C: Float - Wave Center
    offset 0x70: Float - Wave Amplitude
    offset 0x74: Float - Wave Speed
    offset 0x78: Float - Wave Period (Used at runtime)

    More research is needed; however, This is a pulsing effect. The wave amplitude determines the intensity of the pulsing, and the Wave speed determines the speed of the pulsing. The wave period isn't a modifiable parameter; however, it is used by the game at runtime to keep track of the current position in the wave.

    Type Spot Rotate:
    offset 0x6C: Float[3] - Rotate (x,y,z)

    Makes the light rotate. x,y,z speed of rotation.

    Type Shadow:
    offset 0x6D: Flag{Byte} - Use TEX (0: No TEX, 1: Use TEX, 4: Invert Text)
    offset 0x6E: Enum{Byte} - Shadow Type {0: Normal, 1: Cast, 2: Cast Add, 3: Cast 2, 4: Cast Add 2, 5: Foot} (Note Normal and Foot allow TEX to be toggeled off)
    Offset 0x6F: Byte - Ground Distance/TEX Number

    More research needed

    Type Path:
    offset 0x6C: uint32_t - Path Start
    offset 0x70: uint32_t - Path Position
    offset 0x74: Flag{Byte} - Flags {0: None, 1: Loop, 2: Inverse}
    offset 0x78: Byte - Path Index

    Changes the light intensity over time using a predefined path. This isn't easy to mod, as the path seems to be a hard coded pointer into the exe.

    Type Fade:
    offset 0x6C: Float - Fade Start
    offset 0x70: Float - Fade Speed

    Light will start at the fade start point, and will gradually decrease over time

    Type Shine:
    offset 0x6C: Float[3] - Period (x, y, z (unused) )
    offset 0x78: Float[3] - Speed (x, y, z (unused) )

    Shine rotates the light in a unique way, hard to explain. Play with the parameters to get an idea of it.
    */

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct LIT_ENTRY_Light_Attribute_Type_Flicker
    {
        [DefineUseColor(AttColorPart.RGB, 0x00)]
        [FieldOffset(0x00)]
        public ByteArray3 Flicker_Color_RGB__LIT;

        [DefineUseColor(AttColorPart.ALPHA, 0x00)]
        [FieldOffset(0x03)]
        public byte Flicker_Color_A__LIT;

        [FieldOffset(0x04)]
        public byte Flicker_Range__LIT;

        [FieldOffset(0x05)]
        public byte Flicker_Unused1__LIT;

        [FieldOffset(0x06)]
        public byte Flicker_Unused2__LIT;

        [FieldOffset(0x07)]
        public byte Flicker_Unused3__LIT;
    }


    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct LIT_ENTRY_Light_Attribute_Type_Wave
    {
        [FieldOffset(0x00)]
        public FloatEnd Wave_Center__LIT;

        [FieldOffset(0x04)]
        public FloatEnd Wave_Amplitude__LIT;

        [FieldOffset(0x08)]
        public FloatEnd Wave_Speed__LIT;

        [FieldOffset(0x0C)]
        public FloatEnd Wave_Period__LIT; //Position
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct LIT_ENTRY_Light_Attribute_Type_Spot_Rotate
    {
        [FieldOffset(0x00)]
        public FloatEnd Spot_Rotate_Speed_X__LIT;

        [FieldOffset(0x04)]
        public FloatEnd Spot_Rotate_Speed_Y__LIT;

        [FieldOffset(0x08)]
        public FloatEnd Spot_Rotate_Speed_Z__LIT;
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct LIT_ENTRY_Light_Attribute_Type_Shadow
    {
        [FieldOffset(0x00)]
        public byte Shadow_Unused__LIT;

        [FieldDescription("Use TEX (0: No TEX, 1: Use TEX, 4: Invert Text)")]
        [FieldOffset(0x01)]
        public byte Shadow_Use_TEX__LIT;

        [FieldDescription("Shadow Type {0: Normal, 1: Cast, 2: Cast Add, 3: Cast 2, 4: Cast Add 2, 5: Foot}\n(Note Normal and Foot allow TEX to be toggeled off)")]
        [FieldOffset(0x02)]
        public byte Shadow_Type__LIT;

        [FieldOffset(0x03)]
        public byte Shadow_Ground_Distance_TEX_Number__LIT;
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct LIT_ENTRY_Light_Attribute_Type_Path
    {
        [FieldOffset(0x00)]
        public UInt32End Path_Start__LIT;

        [FieldOffset(0x04)]
        public UInt32End Path_Position__LIT;

        [FieldDescription("{0: None, 1: Loop, 2: Inverse}")]
        [FieldOffset(0x08)]
        public byte Path_Flags__LIT;

        [FieldOffset(0x09)]
        public byte Path_Unused1__LIT;

        [FieldOffset(0x0A)]
        public byte Path_Unused2__LIT;

        [FieldOffset(0x0B)]
        public byte Path_Unused3__LIT;

        [FieldOffset(0x0C)]
        public byte Path_Index__LIT;

        [FieldOffset(0x0D)]
        public byte Path_Unused4__LIT;

        [FieldOffset(0x0E)]
        public byte Path_Unused5__LIT;

        [FieldOffset(0x0F)]
        public byte Path_Unused6__LIT;
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct LIT_ENTRY_Light_Attribute_Type_Fade
    {
        [FieldOffset(0x00)]
        public FloatEnd Fade_Start__LIT;

        [FieldOffset(0x04)]
        public FloatEnd Fade_Speed__LIT;
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct LIT_ENTRY_Light_Attribute_Type_Shine
    {
        [FieldOffset(0x00)]
        public FloatEnd Shine_Period_X__LIT;

        [FieldOffset(0x04)]
        public FloatEnd Shine_Period_Y__LIT;

        [FieldOffset(0x08)]
        public FloatEnd Shine_Period_Z__LIT;

        [FieldOffset(0x0C)]
        public FloatEnd Shine_Speed_X__LIT;

        [FieldOffset(0x10)]
        public FloatEnd Shine_Speed_Y__LIT;

        [FieldOffset(0x14)]
        public FloatEnd Shine_Speed_Z__LIT;
    }
}
