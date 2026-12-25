using Archives.ZAttributes;
using Archives.ZAttributes.NumberAttribute;
using Archives.ZAttributes.SpecificProps.Category;
using SimpleEndianTypes;
using SimpleEndianTypes.BigTypes;
using System.Runtime.InteropServices;

namespace Archives.ZStructs
{
    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct My_ESL_LineStruct
    {
        /*
        Informativos:
        ESL todas as versões 32 bytes para cada linha;
        */

        [IsNotProperty]
        [FieldOffset(0)]
        public fixed byte FullArray[32]; // Todos os campos disponiveis

        [FieldOffset(0x00)]
        public byte ESL_ENABLE_APPEAR_HX00;

        [FieldOffset(0x01)]
        public UInt16Big ESL_ENEMY_ID__HX01;

        [FieldOffset(0x03)]
        public byte ESL_ACTION_BEHAVIOR_HX03;

        [FieldOffset(0x04)]
        public UInt32End ESL_ACCESSORIES__HX04;

        //LITTLE ENDIAN

        [Define_ESL_Category(Att_ESL_Category.Acessories_LittleEndian)]
        [FieldOffset(0x04)]
        public byte ESL_REACTION_HX04;

        [Define_ESL_Category(Att_ESL_Category.Acessories_LittleEndian)]
        [FieldOffset(0x05)]
        public byte ESL_EQUIP1_HX05;

        [Define_ESL_Category(Att_ESL_Category.Acessories_LittleEndian)]
        [FieldOffset(0x06)]
        public byte ESL_EQUIP2_HX06;

        [Define_ESL_Category(Att_ESL_Category.Acessories_LittleEndian)]
        [FieldOffset(0x07)]
        public byte ESL_WEAPON_HX07;

        //BIG ENDIAN

        [Define_ESL_Category(Att_ESL_Category.Acessories_BigEndian)]
        [FieldOffset(0x04)]
        public byte ESL_WEAPON_HX04;

        [Define_ESL_Category(Att_ESL_Category.Acessories_BigEndian)]
        [FieldOffset(0x05)]
        public byte ESL_EQUIP2_HX05;

        [Define_ESL_Category(Att_ESL_Category.Acessories_BigEndian)]
        [FieldOffset(0x06)]
        public byte ESL_EQUIP1_HX06;

        [Define_ESL_Category(Att_ESL_Category.Acessories_BigEndian)]
        [FieldOffset(0x07)]
        public byte ESL_REACTION_HX07;

        //----------------

        [DecNumber]
        [FieldOffset(0x08)]
        public Int16End ESL_LIFE__HX08;

        [FieldOffset(0x0A)]
        public byte ESL_HX0A;

        [FieldOffset(0x0B)]
        public byte ESL_CHARA_HX0B;

        [DecNumber]
        [UseUpdateMethods(UpdateMethodsFlags.Update_OrbitCamera)]
        [FieldOffset(0x0C)]
        public Int16End ESL_Position_X;

        [DecNumber]
        [UseUpdateMethods(UpdateMethodsFlags.Update_OrbitCamera)]
        [FieldOffset(0x0E)]
        public Int16End ESL_Position_Y;

        [DecNumber]
        [UseUpdateMethods(UpdateMethodsFlags.Update_OrbitCamera)]
        [FieldOffset(0x10)]
        public Int16End ESL_Position_Z;

        [DecNumber]
        [FieldOffset(0x12)]
        public Int16End ESL_Rotation_X;

        [DecNumber]
        [FieldOffset(0x14)]
        public Int16End ESL_Rotation_Y;

        [DecNumber]
        [FieldOffset(0x16)]
        public Int16End ESL_Rotation_Z;

        [UseUpdateMethods(UpdateMethodsFlags.Update_OrbitCamera)]
        [FieldOffset(0x18)]
        public UInt16End ESL_ROOM_ID__HX18;

        [FieldOffset(0x1A)]
        public UInt16End ESL_GUARD_RADIUS_HX1A;

        [FieldOffset(0x1C)]
        public UInt16End ESL_HX1C;

        [FieldOffset(0x1E)]
        public UInt16End ESL_HX1E;
    }

}
