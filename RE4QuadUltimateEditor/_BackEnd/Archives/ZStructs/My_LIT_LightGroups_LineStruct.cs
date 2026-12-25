using Archives.ZAttributes;
using Archives.ZAttributes.NumberAttribute;
using Archives.ZAttributes.SpecificProps;
using Archives.ZAttributes.SpecificProps.LIT;
using SimpleEndianTypes;
using System.Runtime.InteropServices;

namespace Archives.ZStructs
{
    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct My_LIT_LightGroups_LineStruct
    {
        /*
        Informativos:
        Tamanhos dos arrry por versão do jogo e tipo de arquivo
        BIG      = 260   Big Endian = GC/WII/X360/PS3
        UHD      = 260
        PS4/NS   = 260
        PS2/2007 = 100
        */

        [IsNotProperty]
        [FieldOffset(0)]
        public fixed byte FullArray[260]; // Todos os campos disponiveis

        [IsNotProperty]
        [FieldOffset(0)]
        public fixed byte UhdArray[260]; // Uhd / PS4 / NS / BigEndian

        [IsNotProperty]
        [FieldOffset(0)]
        public fixed byte Ps2Array[100]; // 2007ps2

        [IgnoreThisAndUseSubFields]
        [FieldOffset(0x00)]
        public LIT_GROUP_Start Group_Start; // all versions

        [LoadFieldIfEqualsAttIsRe4Version3(AttIsRe4Version3.UHD_PS4NS_BIG)]
        [IgnoreThisAndUseSubFields]
        [FieldOffset(0xF0)]
        public LIT_GROUP_End Group_End_UHD;  // Uhd / PS4 / NS / BigEndian

        [LoadFieldIfEqualsAttIsRe4Version3(AttIsRe4Version3.V2007PS2)]
        [IgnoreThisAndUseSubFields]
        [FieldOffset(0x50)]
        public LIT_GROUP_End Group_End_PS2;  // 2007ps2

        [LoadFieldIfEqualsAttIsRe4Version3(AttIsRe4Version3.UHD_PS4NS_BIG)]
        [IgnoreThisAndUseSubFields]
        [FieldOffset(0xEC)]
        public LIT_GROUP_Wind_UHD Group_Wind_UHD; // Uhd / PS4 / NS / BigEndian

        [LoadFieldIfEqualsAttIsRe4Version3(AttIsRe4Version3.V2007PS2)]
        [IgnoreThisAndUseSubFields]
        [FieldOffset(0x4C)]
        public LIT_GROUP_Wind_PS2 Group_Wind_PS2; // 2007ps2

        [Define_LitGroup_UHD_Padding]
        [IndentText(10)]
        [LoadFieldIfEqualsAttIsRe4Version3(AttIsRe4Version3.UHD_PS4NS_BIG)]
        [IgnoreThisAndUseSubFields]
        [FieldOffset(0x4C)]
        public LIT_GROUP_Padding_UHD Group_Padding_UHD;
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct LIT_GROUP_Start
    {
        //https://residentevilmodding.boards.net/thread/16631/lit-file-definition
        //https://docs.google.com/document/d/1Oh9UVyBCR9p_3wVCwTovN1H3NKmm-8U9Cb-Qtt6Xqac/edit?tab=t.0
        //https://github.com/Zatarita/re4-wiki/blob/main/Final/PC/lit.md

        // ## Light Group Properties

        [FieldDescription("Scroll Lighting\nSMD Master Tint effects the color of SMD objects.")]
        [DefineUseColor(AttColorPart.RGB, 0x00)]
        [FieldOffset(0x00)]
        public ByteArray3 SMD_Color_RGB__LIT; // Scroll Lighting // offset 0x00: Color RGBA[byte, byte, byte, byte] - SMD Master Tint effects the color of SMD objects

        [DefineUseColor(AttColorPart.ALPHA, 0x00)]
        [FieldOffset(0x03)]
        public byte SMD_Color_Alpha__LIT;

        [IsNotProperty] // aqui no modo edição é sempre definido como 0, o valor é preenchido quando o arquvo é salvo
        [FieldOffset(0x04)]
        public UInt32End Light_Count__LIT; // offset 0x04: uint32_t - Light Count; How many lights there are in the light group.

        // ## Fog settings

        [FieldDescription("Fog Type\n{\n0: None,\n2: Linear,\n4: Exponential,\n5: Exponential 2,\n6: Reverese Exponential,\n7: Reverse Exponential 2\n}\nDetermines the equation used to calculate light density over distance.")]
        [FieldOffset(0x08)]
        public UInt32End Fog_Type__LIT; //offset 0x08: Enum{uint32_t} - Fog Type {0: None, 2: Linear, 4: Exponential, 5: Exponential 2, 6: Reverese Exponential, 7: Reverse Exponential 2} determines the equation used to calculate light density over distance.

        [FieldDescription("The start position for the fog.")]
        [FieldOffset(0x0C)]
        public FloatEnd Fog_Start__LIT; // offset 0x0c: Float - Fog Start; the start position for the fog

        [FieldDescription("The position where the density of the fog is 100% and nothing can be seen beyond it.\nNote this works together with Distance Culling discussed later.")]
        [FieldOffset(0x10)]
        public FloatEnd Fog_End__LIT; // offset 0x10: Float - Fog End; the position where the density of the fog is 100% and nothing can be seen beyond it. Note this works together with Distance Culling discussed later.

        [DefineUseColor(AttColorPart.RGB, 0x14)]
        [FieldOffset(0x14)]
        public ByteArray3 Fog_Color_RGB__LIT; // offset 0x14: Color RGBA[byte, byte, byte, byte] - Fog Color in RGBA8888

        [DefineUseColor(AttColorPart.ALPHA, 0x14)]
        [FieldOffset(0x17)]
        public byte Fog_Color_Alpha__LIT;

        // ## Mirror Fog Settings

        //I'll be honest with you, I have to do more research on this. This is the names used by the developers for this data, and I'm unsure what it actually does.

        [FieldDescription("Fog Type\n{\n0: None,\n2: Linear,\n4: Exponential,\n5: Exponential 2,\n6: Reverese Exponential,\n7: Reverse Exponential 2\n}\nDetermines the equation used to calculate light density over distance.")]
        [FieldOffset(0x18)]
        public UInt32End Mirror_Fog_Type__LIT; // offset 0x18 (Orange): Enum{uint32_t} - Fog Type {0: None, 2: Linear, 4: Exponential, 5: Exponential 2, 6: Reverese Exponential, 7: Reverse Exponential 2} determines the equation used to calculate light density over distance.

        [FieldDescription("The start position for the fog.")]
        [FieldOffset(0x1C)]
        public FloatEnd Mirror_Fog_Start__LIT; // offset 0x1C (Yellow): Float - Fog Start; the start position for the fog

        [FieldDescription("The position where the density of the fog is 100% and nothing can be seen beyond it.\nNote this works together with Distance Culling discussed later.")]
        [FieldOffset(0x20)]
        public FloatEnd Mirror_Fog_End__LIT; // offset 0x20 (Purple): Float - Fog End; the position where the density of the fog is 100% and nothing can be seen beyond it. Note this works together with Distance Culling discussed later.

        [DefineUseColor(AttColorPart.RGB, 0x24)]
        [FieldOffset(0x24)]
        public ByteArray3 Mirror_Fog_Color_RGB__LIT; // offset 0x24: Color RGBA[byte, byte, byte, byte] - Fog Color in RGBA8888

        [DefineUseColor(AttColorPart.ALPHA, 0x24)]
        [FieldOffset(0x27)]
        public byte Mirror_Fog_Color_Alpha__LIT;

        // ## Depth Of Field

        [FieldDescription("Focus Distance\nFocal Distance used to calculate blur iterations.")]
        [DecNumber]
        [FieldOffset(0x28)]
        public UInt32End Focal_Distance__LIT; //Focus Distance //offset 0x28: uint32_t - Focal Distance used to calculate blur iterations

        [FieldDescription("Focus Level of iteration of the blur applied.\nMax 10")]
        [FieldOffset(0x2C)]
        public byte Focus_Level__LIT; // Focus Level of iteration of the blur applied. max 10

        [FieldDescription("(Blur / Screen Shake) --- ( 0-A = Blur / 20-9F = Screen Shake / 9F-FF = Blur Again )")]
        [FieldOffset(0x2D)]
        public byte Blur_Screen_Shake__LIT; // (Blur / Screen Shake) --- (0-A = Blur / 20-9F = Screen Shake / 9F-FF = Blur Again )

        [FieldDescription("Focus Mode\n{\n0: Near,\n1: Far,\n2: Follow Player Near,\n3: Follow Player Far\n}\nNear is blur applied before the focus distance, Far is blur applied after the focus distance.\nFollow player means the focal distance uses the player's distance from the camera instead of the focus distance.")]
        [FieldOffset(0x2E)]
        public byte Focus_Mode__LIT; // offset 0x2E: Enum{Byte} - Focus Mode {0: Near, 1: Far, 2: Follow Player Near, 3: Follow Player Far} Near is blur applied before the focus distance, Far is blur applied after the focus distance. Follow player means the focal distance uses the player's distance from the camera instead of the focus distance.

        [FieldDescription("Blur Rate is actually used by the \"Blur Settings\" later in the file.\nIt determines the duration between iterations of the blur. for example the duration between \"snapshots\" for the motions blur effect.")]
        [FieldOffset(0x2F)]
        public byte Blur_Rate__LIT; // offset 0x2F: Byte - Blur Rate is actually used by the "Blur Settings" later in the file. I have NO clue why it's here. I will explain it in it's own section.

        // ## Tuning settings

        [FieldDescription("Room/Core LIT Tune; 0 if using the Core LIT for tuning, 1 if using the room's LIT for tuning. If 1, the rest of the settings can be set.")]
        [FieldOffset(0x30)]
        public UInt32End RoomCore_LIT_Tuning_Target__LIT; // offset 0x30: uint32_t - Room/Core LIT Tune; 0 if using the Core LIT for tuning, 1 if using the room's LIT for tuning. If 1, the rest of the settings can be set.

        [DefineUseColor(AttColorPart.RGB, 0x34)]
        [FieldOffset(0x34)]
        public ByteArray3 SMD_Tuning_Color_RGB__LIT; //Room Light Tuning Color // offset 0x34: Color RGBA[byte, byte, byte, byte] - Color tuning for SMD * Note * I don't go into much detail here, because this appears to not work.

        [DefineUseColor(AttColorPart.ALPHA, 0x34)]
        [FieldOffset(0x37)]
        public byte SMD_Tuning_Color_Alpha__LIT;

        [DefineUseColor(AttColorPart.RGB, 0x38)]
        [FieldOffset(0x38)]
        public ByteArray3 Enemy_Obj_Tuning_Color_RGB__LIT; //Room Ambient Tuning Color // offset 0x38: Color RGBA[byte, byte, byte, byte] - Color tuning for Enemy and Object color * Note * I don't go into much detail here, because this appears to not work.

        [DefineUseColor(AttColorPart.ALPHA, 0x38)]
        [FieldOffset(0x3B)]
        public byte Enemy_Obj_Tuning_Color_Alpha__LIT;

        [DefineUseColor(AttColorPart.RGB, 0x3C)]
        [FieldOffset(0x3C)]
        public ByteArray3 Character_Tuning_Color_RGB__LIT; //Room Effect Tuning Color // offset 0x3C: Color RGBA[byte, byte, byte, byte] -Color tuning for Effect Color * Note * I don't go into much detail here, because this appears to not work.

        [DefineUseColor(AttColorPart.ALPHA, 0x3C)]
        [FieldOffset(0x3F)]
        public byte Character_Tuning_Color_Alpha__LIT;

        [FieldDescription("Model Tev Scale Multiplier\nSMD Scale Multiplier\n{1: 1x, 2: 2x, 3: 4x}\nSMD Lighting Scale Multiplier.\nCan be 1x, 2x, or 4x")]
        [FieldOffset(0x40)]
        public byte SMD_Scale_Multiplier__LIT; //Model Tev Scale Multiplier //offset 0x40: Enum{Byte} - SMD Scale Multiplier {1: 1x, 2: 2x, 3: 4x} SMD Lighting Scale Multiplier. can be 1x, 2x, or 4x

        [FieldDescription("Player Tev Scale Multiplier\nPlayer Scale Multiplier\n{1: 1x, 2: 2x, 3: 4x}\nPlayer Lighting Scale Multipler.\nCan be 1x, 2x, or 4x")]
        [FieldOffset(0x41)]
        public byte Player_Scale_Multiplier__LIT; //Player Tev Scale Multiplier //offset 0x41: Enum{Byte} - Player Scale Multiplier {1: 1x, 2: 2x, 3: 4x} Player Lighting Scale Multipler. can be 1x, 2x, or 4x

        [FieldOffset(0x42)]
        public ByteArray2 Padding_0x42__LIT;

        // ## Optimization Settings

        [FieldDescription("Far Play\nDistance Culling (Pop In) is a percentage value between 0, and 1.\nThis determines at what distance the engine should stop drawing SMD objects.\nThis is a percentage from the END of the fog curtain (thanks kteo)\nSetting this to zero will remove any \"Pop in\" however will result in the highest performance impact.")]
        [FieldOffset(0x44)]
        public FloatEnd Distance_Culling__LIT; //Far Play //offset 0x44 (Yellow): Float - Distance Culling (Pop In) is a percentage value between 0, and 1. This determines at what distance the engine should stop drawing SMD objects. This is a percentage from the END of the fog curtain (thanks kteo) Setting this to zero will remove any "Pop in" however will result in the highest performance impact.

        [FieldDescription("(Fog Fade Out time on Light Group Changing / If Decrease value decrease the time)\nit is internally referred to as \"Hokan\".")]
        [FieldOffset(0x48)]
        public byte Hokan__LIT; // (Fog Fade Out time on Light Group Changing / If Decrease value decrease the time) // offset 0x48: Byte - Unknown what this does, it is internally referred to as "Hokan" though.

        //(After optimization Settings there is a bunch of unused space. It's likely this is used internally by the game at run time and is left here as a spacer.)

        [FieldOffset(0x49)]
        public byte Unknown_0x49__LIT;

        [FieldOffset(0x4A)]
        public ByteArray2 Padding_0x4A__LIT;
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct LIT_GROUP_Wind_UHD
    {
        // ## Wind Settings

        [FieldDescription("Wind Direction (0x80 = PI = 180°; 0xFF = 2PI = 360°)\nDetermines the wind direction.\nThis is in radians, and is in relationship to the room's local north.")]
        [FieldOffset(0x00)]
        public byte Wind_Direction__LIT; // offset 0xEC (orange): Byte - Wind Direction (0x80 = π = 180°; 0xFF = 2π = 360°) determines the wind direction. This is in radians, and is in relationship to the room's local north.

        [FieldDescription("Wind Power (1 = 0.20 units)\nDetermines the wind's intensity.")]
        [FieldOffset(0x01)]
        public byte Wind_Power__LIT; // offset 0xED (yellow) : Byte - Wind Power (1 = 0.20 units) Determines the wind's intensity

        [FieldDescription("Wind Frequency (1 = 0.01 units)\nDetermines the frequency of gusts.")]
        [FieldOffset(0x02)]
        public byte Wind_Frequency__LIT; // offset 0xEE (green) : Byte - Wind Frequency (1 = 0.01 units) Determines the frequency of gusts

        [FieldOffset(0x03)]
        public byte Wind_Unknown__LIT; //offset 0xEF: Byte - padding?
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct LIT_GROUP_Wind_PS2
    {
        // ## Wind Settings

        [FieldOffset(0x00)]
        public byte Wind_Unknown__LIT;

        [FieldDescription("Wind Frequency (1 = 0.01 units)\nDetermines the frequency of gusts.")]
        [FieldOffset(0x01)]
        public byte Wind_Frequency__LIT;

        [FieldDescription("Wind Power (1 = 0.20 units)\nDetermines the wind's intensity.")]
        [FieldOffset(0x02)]
        public byte Wind_Power__LIT;

        [FieldDescription("Wind Direction (0x80 = π = 180°; 0xFF = 2π = 360°)\nDetermines the wind direction.\nThis is in radians, and is in relationship to the room's local north.")]
        [FieldOffset(0x03)]
        public byte Wind_Direction__LIT;
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct LIT_GROUP_End
    {
        // ## Blur Settings

        [FieldDescription("Blur Type {0: Motion, 1: Zoom, 2: Add}\nDetermines the algorithm used to calculate blur.\nMotion blur is default, Zoom blur is like in the door transition effect,\nand Add is basically a \"bloom\" filter.")]
        [FieldOffset(0x00)]
        public byte Blur_Type_LIT; //offset 0xF0 (Red): Enum{Byte} - Blur Type {0: Motion, 1: Zoom, 2: Add} determines the algorithm used to calculate blur. Motion blur is default, Zoom blur is like in the door transition effect, and Add is basically a "bloom" filter

        [FieldDescription("Blur Power determines the intensity of the blur used.")]
        [FieldOffset(0x01)]
        public byte Blur_Power_LIT; //offset 0xF1 (Green): Byte - Blur Power determines the intensity of the blur used.

        // ## LOD & Texture Filtering Settings

        [FieldDescription("Mipmap Min LOD (Must be less than Mipmap Max LOD) Sets the minimum Level Of Detail (LOD) to be used when using a light group.")]
        [FieldOffset(0x02)]
        public byte MipMap_Min_LOD__LIT; //offset 0xF2 (Red) : Byte - Mipmap Min LOD (Must be less than Mipmap Max LOD) Sets the minimum Level Of Detail (LOD) to be used when using a light group.

        [FieldDescription("Mipmap Max LOD (Must be greater than Mipmap Min LOD) Sets the maximum LOD to be used when using a light group.")]
        [FieldOffset(0x03)]
        public byte MipMap_Max_LOD__LIT; //offset 0xF3 (Green): Byte - Mipmap Max LOD (Must be greater than Mipmap Min LOD) Sets the maximum LOD to be used when using a light group.

        [FieldDescription("Anisotropic Filter Format\nAnisotropic Filtering Format\n{\n0: GX_ANISO_1,\n1: GX_ANISO_2,\n2: GX_ANISO_4\n}\nDetermines the anisotrpic filtering format used to \"smooth\" jaged edges.\nHigher the value, the higher the performance impact but \"better quality\"")]
        [FieldOffset(0x04)]
        public byte Anisotropic_Filtering_Format__LIT; //Anisotropic Filter Format //offset 0xF4 (Blue) : Enum{Byte} - Anisotropic Filtering Format {0: GX_ANISO_1, 1: GX_ANISO_2, 2: GX_ANISO_4} Determines the anisotrpic filtering format used to "smooth" jaged edges. Higher the value, the higher the performance impact but "better quality"

        // ## Contrast Settings

        [FieldDescription("Room Contrast Level (Max 3)")]
        [FieldOffset(0x05)]
        public byte Room_Contrast_Level__LIT; //Offset 0xF5 (Red) : Byte - Room Contrast Level (max 3)

        [FieldDescription("The amount to \"squeeze\" the contrast for light values after the Bias.")]
        [FieldOffset(0x06)]
        public byte Contrast_Power__LIT; //offset 0xF6 (Green) : Byte - Power; the amount to "squeeze" the contrast for light values after the Bias.

        [FieldDescription("Bias shifts the contrast \"starting point\" to ignore lower light values.")]
        [FieldOffset(0x07)]
        public byte Contrast_Bias__LIT; //offset 0xF7 (Blue) : Byte - Bias shifts the contrast "starting point" to ignore lower light values.

        [FieldDescription("LOD Bias shifts the game more towards lower LODs.")]
        [FieldOffset(0x08)]
        public FloatEnd LOD_Bias__LIT; //offset 0xF8 (Orange): Float - LOD Bias shifts the game more towards lower LODs. More research is needed.

        // ## Other Tuning Settings

        [FieldDescription("Ambient Enemies And Objects Color\nAmbient Enemies & Objects;\nThe global tuning for Enemies and Objects.")]
        [DefineUseColor(AttColorPart.RGB, 0x0C)]
        [FieldOffset(0x0C)]
        public ByteArray3 Tuning_Enemy_Color_RGB__LIT; //Ambient Enemies And Objects Color //offset 0xFC: Color RGBA[byte, byte, byte, byte] - Ambient Enemies & Objects; the global tuning for Enemies and Objects

        [DefineUseColor(AttColorPart.ALPHA, 0x0C)]
        [FieldOffset(0x0F)]
        public byte Tuning_Enemy_Color_Alpha__LIT;

        [FieldDescription("Ambient Effects Color\nAmbient Effects;\nThe global tuning for Effects.")]
        [DefineUseColor(AttColorPart.RGB, 0x10)]
        [FieldOffset(0x10)]
        public ByteArray3 Tuning_Player_Ashley_Color_RGB__LIT; //Ambient Effects Color //offset 0x100: Color RGBA[byte, byte, byte, byte] - Ambient Effects; the global tuning for Effects

        [DefineUseColor(AttColorPart.ALPHA, 0x10)]
        [FieldOffset(0x13)]
        public byte Tuning_Player_Ashley_Color_Alpha__LIT;
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct LIT_GROUP_Padding_UHD 
    {
        [FieldOffset(0x00)]
        public ByteArray4 Padding_0x4C__LIT;

        [FieldOffset(0x04)]
        public ByteArray4 Padding_0x50__LIT;

        [FieldOffset(0x0C)]
        public ByteArray4 Padding_0x54__LIT;

        [FieldOffset(0x10)]
        public ByteArray4 Padding_0x58__LIT;

        [FieldOffset(0x14)]
        public ByteArray4 Padding_0x5C__LIT;

        [FieldOffset(0x18)]
        public ByteArray4 Padding_0x60__LIT;

        [FieldOffset(0x1C)]
        public ByteArray4 Padding_0x64__LIT;

        [FieldOffset(0x20)]
        public ByteArray4 Padding_0x68__LIT;

        [FieldOffset(0x24)]
        public ByteArray4 Padding_0x6C__LIT;

        [FieldOffset(0x28)]
        public ByteArray4 Padding_0x70__LIT;

        [FieldOffset(0x2C)]
        public ByteArray4 Padding_0x74__LIT;

        [FieldOffset(0x30)]
        public ByteArray4 Padding_0x78__LIT;

        [FieldOffset(0x34)]
        public ByteArray4 Padding_0x7C__LIT;

        [FieldOffset(0x38)]
        public ByteArray4 Padding_0x80__LIT;

        [FieldOffset(0x3C)]
        public ByteArray4 Padding_0x84__LIT;

        [FieldOffset(0x40)]
        public ByteArray4 Padding_0x88__LIT;

        [FieldOffset(0x44)]
        public ByteArray4 Padding_0x8C__LIT;

        [FieldOffset(0x48)]
        public ByteArray4 Padding_0x90__LIT;

        [FieldOffset(0x4C)]
        public ByteArray4 Padding_0x94__LIT;

        [FieldOffset(0x50)]
        public ByteArray4 Padding_0x98__LIT;

        [FieldOffset(0x54)]
        public ByteArray4 Padding_0x9C__LIT;

        [FieldOffset(0x58)]
        public ByteArray4 Padding_0xA0__LIT;

        [FieldOffset(0x5C)]
        public ByteArray4 Padding_0xA4__LIT;

        [FieldOffset(0x60)]
        public ByteArray4 Padding_0xA8__LIT;

        [FieldOffset(0x64)]
        public ByteArray4 Padding_0xAC__LIT;

        [FieldOffset(0x68)]
        public ByteArray4 Padding_0xB0__LIT;

        [FieldOffset(0x6C)]
        public ByteArray4 Padding_0xB4__LIT;

        [FieldOffset(0x70)]
        public ByteArray4 Padding_0xB8__LIT;

        [FieldOffset(0x74)]
        public ByteArray4 Padding_0xBC__LIT;

        [FieldOffset(0x78)]
        public ByteArray4 Padding_0xC0__LIT;

        [FieldOffset(0x7C)]
        public ByteArray4 Padding_0xC4__LIT;

        [FieldOffset(0x80)]
        public ByteArray4 Padding_0xC8__LIT;

        [FieldOffset(0x84)]
        public ByteArray4 Padding_0xCC__LIT;

        [FieldOffset(0x88)]
        public ByteArray4 Padding_0xE0__LIT;

        [FieldOffset(0x8C)]
        public ByteArray4 Padding_0xE4__LIT;

        [FieldOffset(0x90)]
        public ByteArray4 Padding_0xE8__LIT;
    }
}
