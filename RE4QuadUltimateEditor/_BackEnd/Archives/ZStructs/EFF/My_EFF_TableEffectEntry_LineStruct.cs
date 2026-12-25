using Archives.ZAttributes;
using Archives.ZAttributes.NumberAttribute;
using SimpleEndianTypes;
using System.Runtime.InteropServices;

namespace Archives.ZStructs.EFF
{
    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct My_EFF_TableEffectEntry_LineStruct
    {
        [IsNotProperty]
        [FieldOffset(0)]
        public fixed byte FullArray[300]; // Todos os campos disponiveis

        [FieldOffset(0x00)]
        public byte State_ID__EffectEntry;

        [FieldOffset(0x01)]
        public byte ESP_ID__EffectEntry;

        [FieldOffset(0x02)]
        public byte Texture_ID__EffectEntry;

        [FieldOffset(0x03)]
        public byte Unknown_X03__EffectEntry;

        [DecNumber]
        [FieldOffset(0x04)]
        public UInt16End Delay__EffectEntry;

        [FieldOffset(0x06)]
        public byte Parent__EffectEntry;

        [FieldOffset(0x07)]
        public byte Parent_Part__EffectEntry;

        [FieldOffset(0x08)]
        public UInt32End Flags__EffectEntry;

        [FieldOffset(0x0C)]
        public FloatEnd EffEntry_Position_X__EffectEntry;

        [FieldOffset(0x10)]
        public FloatEnd EffEntry_Position_Y__EffectEntry;

        [FieldOffset(0x14)]
        public FloatEnd EffEntry_Position_Z__EffectEntry;

        [FieldOffset(0x18)]
        public FloatEnd Random_Position_X__EffectEntry;

        [FieldOffset(0x1C)]
        public FloatEnd Random_Position_Y__EffectEntry;

        [FieldOffset(0x20)]
        public FloatEnd Random_Position_Z__EffectEntry;

        [FieldOffset(0x24)]
        public FloatEnd Speed_X__EffectEntry;

        [FieldOffset(0x28)]
        public FloatEnd Speed_Y__EffectEntry;

        [FieldOffset(0x2C)]
        public FloatEnd Speed_Z__EffectEntry;

        [FieldOffset(0x30)]
        public FloatEnd Delta_Speed__EffectEntry;

        [FieldOffset(0x34)]
        public FloatEnd Random_Speed_X__EffectEntry;

        [FieldOffset(0x38)]
        public FloatEnd Random_Speed_Y__EffectEntry;

        [FieldOffset(0x3C)]
        public FloatEnd Random_Speed_Z__EffectEntry;

        [FieldOffset(0x40)]
        public FloatEnd Acceleration_X__EffectEntry;

        [FieldOffset(0x44)]
        public FloatEnd Acceleration_Y__EffectEntry;

        [FieldOffset(0x48)]
        public FloatEnd Acceleration_Z__EffectEntry;

        [FieldOffset(0x4C)]
        public FloatEnd Random_Acceleration_X__EffectEntry;

        [FieldOffset(0x50)]
        public FloatEnd Random_Acceleration_Y__EffectEntry;

        [FieldOffset(0x54)]
        public FloatEnd Random_Acceleration_Z__EffectEntry;

        [FieldOffset(0x58)]
        public FloatEnd Rotation_X__EffectEntry;

        [FieldOffset(0x5C)]
        public FloatEnd Rotation_Y__EffectEntry;

        [FieldOffset(0x60)]
        public FloatEnd Rotation_Z__EffectEntry;

        [FieldOffset(0x64)]
        public FloatEnd Random_Rotation_X__EffectEntry;

        [FieldOffset(0x68)]
        public FloatEnd Random_Rotation_Y__EffectEntry;

        [FieldOffset(0x6C)]
        public FloatEnd Random_Rotation_Z__EffectEntry;

        [FieldOffset(0x70)]
        public FloatEnd Rotation_Acceleration_X__EffectEntry;

        [FieldOffset(0x74)]
        public FloatEnd Rotation_Acceleration_Y__EffectEntry;

        [FieldOffset(0x78)]
        public FloatEnd Rotation_Acceleration_Z__EffectEntry;

        [FieldOffset(0x7C)]
        public FloatEnd Random_Rotation_Acceleration_X__EffectEntry;

        [FieldOffset(0x80)]
        public FloatEnd Random_Rotation_Acceleration_Y__EffectEntry;

        [FieldOffset(0x84)]
        public FloatEnd Random_Rotation_Acceleration_Z__EffectEntry;

        [FieldOffset(0x88)]
        public FloatEnd Width__EffectEntry;

        [FieldOffset(0x8C)]
        public FloatEnd Height__EffectEntry;

        [FieldOffset(0x90)]
        public FloatEnd Random_Size__EffectEntry;

        [FieldOffset(0x94)]
        public FloatEnd Grow__EffectEntry;

        [FieldOffset(0x98)]
        public FloatEnd Delta_Grow__EffectEntry;

        [FieldOffset(0x9C)]
        public ByteArray4 Color_RGBA__EffectEntry;

        [FieldOffset(0xA0)]
        public FloatEnd Delta_R__EffectEntry;

        [FieldOffset(0xA4)]
        public FloatEnd Delta_G__EffectEntry;

        [FieldOffset(0xA8)]
        public FloatEnd Delta_B__EffectEntry;

        [FieldOffset(0xAC)]
        public FloatEnd Delta_A__EffectEntry;

        [DecNumber]
        [FieldOffset(0xB0)]
        public UInt16End Delta_Color_Max_Frame__EffectEntry;

        [DecNumber]
        [FieldOffset(0xB2)]
        public UInt16End Delta_Color_Start_Frame__EffectEntry;

        [FieldOffset(0xB4)]
        public ByteArray2 Unknown_XB4__EffectEntry;

        [DecNumber]
        [FieldOffset(0xB6)]
        public UInt16End Delta_Size_Start_Frame__EffectEntry;

        [FieldOffset(0xB8)]
        public UInt16End Lifetime__EffectEntry;

        [DecNumber]
        [FieldOffset(0xBA)]
        public FloatEnd Animation_Speed__EffectEntry;

        [FieldOffset(0xBE)]
        public ByteArray2 Unknown_XBE__EffectEntry;

        [DecNumber]
        [FieldOffset(0xC0)]
        public byte Release_Time__EffectEntry;

        [FieldOffset(0xC1)]
        public UInt16End Blend__EffectEntry;

        [FieldOffset(0xC3)]
        public byte Simulation_Type__EffectEntry;

        [FieldOffset(0xC4)]
        public byte Simulation_Power__EffectEntry;

        [FieldOffset(0xC5)]
        public byte Mask_Texture_ID__EffectEntry;

        [FieldOffset(0xC6)]
        public byte Value_In__EffectEntry;

        [FieldOffset(0xC7)]
        public byte Value_Out__EffectEntry;

        [FieldOffset(0xC8)]
        public byte Work_0__EffectEntry;

        [FieldOffset(0xC9)]
        public byte Work_1__EffectEntry;

        [FieldOffset(0xCA)]
        public byte Work_2__EffectEntry;

        [FieldOffset(0xCB)]
        public byte Work_3__EffectEntry;

        [FieldOffset(0xCC)]
        public UInt32End Work_4__EffectEntry;

        [FieldOffset(0xD0)]
        public UInt32End Work_5__EffectEntry;

        [FieldOffset(0xD4)]
        public UInt32End Work_6__EffectEntry;

        [FieldOffset(0xD8)]
        public FloatEnd Vector0_X__EffectEntry;

        [FieldOffset(0xDC)]
        public FloatEnd Vector0_Y__EffectEntry;

        [FieldOffset(0xE0)]
        public FloatEnd Vector0_Z__EffectEntry;

        [FieldOffset(0xE4)]
        public FloatEnd Vector1_X__EffectEntry;

        [FieldOffset(0xE8)]
        public FloatEnd Vector1_Y__EffectEntry;

        [FieldOffset(0xEC)]
        public FloatEnd Vector1_Z__EffectEntry;

        [FieldOffset(0xF0)]
        public FloatEnd Vector2_X__EffectEntry;

        [FieldOffset(0xF4)]
        public FloatEnd Vector2_Y__EffectEntry;

        [FieldOffset(0xF8)]
        public FloatEnd Vector2_Z__EffectEntry;

        [FieldOffset(0xFC)]
        public byte Spline_0__EffectEntry;

        [FieldOffset(0xFD)]
        public byte Spline_1__EffectEntry;

        [FieldOffset(0xFE)]
        public byte Spline_2__EffectEntry;

        [FieldOffset(0xFF)]
        public byte Spline_3__EffectEntry;

        [FieldOffset(0x100)]
        public ByteArray4 Unknown_X100__EffectEntry;

        [FieldOffset(0x104)]
        public byte Path_Own__EffectEntry;

        [FieldOffset(0x105)]
        public byte Path_Number__EffectEntry;

        [FieldOffset(0x106)]
        public byte Path_Start__EffectEntry;

        [FieldOffset(0x107)]
        public byte Path_Random__EffectEntry;

        [FieldOffset(0x108)]
        public byte Effect_Type__EffectEntry; // enum {ESP, Control}

        [FieldOffset(0x109)]
        public byte Control_ID__EffectEntry; // Only when type is Control

        [FieldOffset(0x10A)]
        public byte Control_FlagA__EffectEntry;

        [FieldOffset(0x10B)]
        public byte Control_FlagB__EffectEntry;

        [FieldOffset(0x10C)]
        public byte Control_Interval__EffectEntry;

        [FieldOffset(0x10D)]
        public byte Control_Number__EffectEntry;

        [FieldOffset(0x10E)]
        public byte Control_RP__EffectEntry;
        
        [FieldOffset(0x10F)]
        public byte Unknown_X10F__EffectEntry;

        [FieldOffset(0x110)]
        public UInt16End Control_Life__EffectEntry;

        [FieldOffset(0x112)]
        public ByteArray2 Unknown_X112__EffectEntry;

        [FieldOffset(0x114)]
        public ByteArray2 Unknown_X114__EffectEntry;

        [FieldOffset(0x116)]
        public ByteArray2 Unknown_X116__EffectEntry;

        [FieldOffset(0x118)]
        public FloatEnd Path_Scale_X__EffectEntry;

        [FieldOffset(0x11C)]
        public FloatEnd Path_Scale_Y__EffectEntry;

        [FieldOffset(0x120)]
        public FloatEnd Path_Scale_Z__EffectEntry;

        [DecNumber]
        [FieldOffset(0x124)]
        public byte Control_Path_Delta_Size__EffectEntry;

        [DecNumber]
        [FieldOffset(0x125)]
        public byte Control_Path_Delta_Speed__EffectEntry;

        [FieldOffset(0x126)]
        public byte Control_Path_Delta_Alpha__EffectEntry;

        [FieldOffset(0x127)]
        public byte Control_Path_Delta_Interval__EffectEntry;

        [FieldOffset(0x128)]
        public byte Control_Path_Random_Interval__EffectEntry;

        [DecNumber]
        [FieldOffset(0x129)]
        public byte Control_Path_Rotation_X__EffectEntry;

        [DecNumber]
        [FieldOffset(0x12A)]
        public byte Control_Path_Rotation_Y__EffectEntry;

        [FieldOffset(0x12B)]
        public byte Control_Path_Flag__EffectEntry;

        /*
State ID: 1	   __  	    pub state_id: u8,
ESP ID: 0x0	   __  	    pub esp_id: u8,
Texture ID: 0x7	   __  	    pub texture_id: u8,
Unknown X03: 0x0	   __  	    pub _unknown_x03: u8,
Delay: 0	   __  	    pub time: u16,
Parent: 0x0	   __  	    pub parent: u8,
Parent Part: 0xFE	   __  	    pub part: u8,
Flags: 0x1	   __  	    pub flags: u32,
Position X: -34882.195	   __  	    pub position: (f32, f32, f32),
Position Y: 1579.4954	   __  	
Position Z: -33679.977	   __  	
Random Position X: 0	   __  	    pub random: (f32, f32, f32),
Random Position Y: 0	   __  	
Random Position Z: 0	   __  	
Speed X: 0	   __  	    pub speed: (f32, f32, f32),
Speed Y: 0	   __  	
Speed Z: 0	   __  	
Delta Speed: 1	   __  	    pub delta_speed: f32,
Random Speed X: 0	   __  	    pub random_speed: (f32, f32, f32),
Random Speed Y: 0	   __  	
Random Speed Z: 0	   __  	
Acceleration X: 0	   __  	    pub acceleration: (f32, f32, f32),
Acceleration Y: 0	   __  	
Acceleration Z: 0	   __  	
Random Acceleration X: 0	   __  	    pub random_acceleration: (f32, f32, f32),
Random Acceleration Y: 0	   __  	
Random Acceleration Z: 0	   __  	
Rotation X: -60	   __  	    pub rotate: (f32, f32, f32),
Rotation Y: 0	   __  	
Rotation Z: 0	   __  	
Random Rotation X: 0	   __  	    pub random_rotate: (f32, f32, f32),
Random Rotation Y: 0	   __  	
Random Rotation Z: 0	   __  	
Rotation Acceleration X: 0	   __  	    pub rotate_acceleration: (f32, f32, f32),
Rotation Acceleration Y: 0	   __  	
Rotation Acceleration Z: 0	   __  	
Random Rotation Acceleration X: 0	   __  	    pub random_rotate_acceleration: (f32, f32, f32),
Random Rotation Acceleration Y: 0	   __  	
Random Rotation Acceleration Z: 0	   __  	
Width: 290	   __  	    pub width: f32,
Height: 220	   __  	    pub height: f32,
Random Size: 0	   __  	    pub random_size: f32,
Grow: 0	   __  	    pub grow: f32,
Delta Grow: 1	   __  	    pub delta_grow: f32,
R: 0x46	   __  	    pub rgba: (u8, u8, u8, u8),
G: 0x0	   __  	
B: 0x0	   __  	
A: 0xFF	   __  	
Delta R: 1	   __  	    pub delta_color: (f32, f32, f32, f32),
Delta G: 1	   __  	
Delta B: 1	   __  	
Delta A: 1	   __  	
Delta Color Max Frame: 0	   __  	    pub delta_color_attack: u16, // Come back to this
Delta Color Start Frame: 0	   __  	    pub delta_color_start_frame: u16,
Unknown XB4: 0x0	   __  	    pub _unknown_xb4: u16,
Delta Size Start Frame: 0	   __  	    pub delta_size_start_frame: u16,
Lifetime: 0	   __  	    pub life_time: u16,       // padding?
Animation Speed: 0	   __  	    pub animation_speed: u32, // clammed 0xff
Unknown XBE: 0x0	   __  	    pub _unknown_xbe: u16,       // padding?
Release Time: 0	   __  	    pub release_time: u8,
Blend: 0	   __  	    pub blend: u16,          // clamped 0xff
Simulation Type: 0	   __  	    pub simulation_type: u8, // enum {None, Normal, Offset, Replace}
Simulation Power: 0	   __  	    pub simulation_power: u8,
Mask Texture ID: 0	   __  	    pub mask_texture_id: u8,
Value In: 0	   __  	    pub value_in: u8,  // Research needed
Value Out: 0	   __  	    pub value_out: u8, // Research needed
Work 0: 0	   __  	    pub work_0: u8,    // Research needed
Work 1: 0	   __  	    pub work_1: u8,    // Research needed
Work 2: 0	   __  	    pub work_2: u8,    // Research needed
Work 3: 0	   __  	    pub work_3: u8,    // Research needed
Work 4: 0	   __  	    pub work_4: u32,   // Research needed
Work 5: 0	   __  	    pub work_5: u32,   // Research needed
Work 6: 0	   __  	    pub work_6: u32,   // Research needed
Vector 0 X: 0	   __  	    pub vector_0: (f32, f32, f32),
Vector 0 Y: 0	   __  	
Vector 0 Z: 0	   __  	
Vector 1 X: 0	   __  	    pub vector_1: (f32, f32, f32),
Vector 1 Y: 0	   __  	
Vector 1 Z: 0	   __  	
Vector 2 X: 0	   __  	    pub vector_2: (f32, f32, f32),
Vector 2 Y: 0	   __  	
Vector 2 Z: 0	   __  	
Spline 0: 0	   __  	    pub spline_0: u8,
Spline 1: 0	   __  	    pub spline_1: u8,
Spline 2: 0	   __  	    pub spline_2: u8,
Spline 3: 0	   __  	    pub spline_3: u8,
Unknown X100: 0x0	   __  	    pub _unknown_x100: u32, // padding?
Path Own: 0	   __  	    pub path_own: u8,
Path Number: 0	   __  	    pub path_number: u8,
Path Start: 0	   __  	    pub path_start: u8,
Path Random: 0	   __  	    pub path_random: u8,
Effect Type: 0	   __  	    pub eff_type: u8,      // enum {ESP, Control}
Control ID: 0	   __  	    pub control_id: u8,    // Only when type is Control
Control Flag: 0	   __  	    pub control_flag: u16, (alway little endian) // Reserach needed
Control Interval: 0	   __  	    pub control_interval: u8,
Control Number: 0	   __  	    pub control_number: u8,
Control RP: 0	   __  	    pub control_rp: u8,
Unknown X10F: 0x0	   __  	    pub _unknown_x10f: u8, // padding?
Control Life: 0	   __  	    pub control_life: u16,
Unknown X112: 0x0	   __  	    pub _unknown_x112: u16, // padding?
Unknown X114: 0x0	   __  	    pub _unknown_x114: u16, // padding?
Unknown X116: 0x0	   __  	    pub _unknown_x116: u16, // padding?
Control Path Scale X: 0	   __  	    pub control_path_scale: (f32, f32, f32),
Control Path Scale Y: 0	   __  	
Control Path Scale Z: 0	   __  	
Control Path Delta Size: 0	   __  	    pub control_path_delta_size: u8,
Control Path Delta Speed: 0	   __  	    pub control_path_delta_speed: u8,
Control Path Delta Alpha: 0	   __  	    pub control_path_delta_alpha: u8,
Control Path Delta Interval: 0	   __  	    pub control_path_delta_interval: u8,
Control Path Random Interval: 0	   __  	    pub control_path_random_interval: u8,
Control Path Rotation X: 0	   __  	    pub control_path_rotation: (u8, u8),
Control Path Rotation Y: 0	   __  	
Control Path Flag: 0	   __  	    pub control_path_flag: u8,
        */
    }
}
