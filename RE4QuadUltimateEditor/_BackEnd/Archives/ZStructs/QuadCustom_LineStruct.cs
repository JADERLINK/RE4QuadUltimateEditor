using Archives.ZAttributes;
using Archives.ZAttributes.NumberAttribute;
using Archives.ZAttributes.SpecificProps.Category;
using SimpleEndianTypes;
using System.Runtime.InteropServices;

namespace Archives.ZStructs
{
    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct QuadCustom_LineStruct
    {
        /*
        /// <para>para simplificar cada entry do meu arquivo é um byte array</para>
        /// <para>Segue a baixo a difinição de cada campo</para>
        /// <para>offset[0x00] a offset[0x2F] byte[48] triggerZone</para>
        /// <para>offset[0x30] a offset[0x3B] byte[12] position X Y Z</para>
        /// <para>offset[0x3C] a offset[0x47] byte[12] angle X Y Z</para>
        /// <para>offset[0x48] a offset[0x53] byte[12] scale X Y Z</para>
        /// <para>offset[0x54] a offset[0x57] uint valor Id do modelo a ser renderizado</para>
        /// <para>offset[0x58] a offset[0x5A] byte[3] color RGB</para>
        /// <para>offset[0x5B] byte[1] status, sendo:</para>
        /// <para>00: point desabilitado não renderiza</para>
        /// <para>01: habilitado renderiza modelo padrão (Arrow)</para>
        /// <para>02: habilitado renderiza modelo personalizado</para>
        */

        [IsNotProperty]
        [FieldOffset(0)]
        public fixed byte FullArray[92];

        [Define_QuadCustom_Category(Att_QuadCustom_Category.TriggerZone)]
        [IgnoreThisAndUseSubFields]
        [FieldOffset(0x00)]
        public TriggerZoneStruct TriggerZone;

        [Define_QuadCustom_Category(Att_QuadCustom_Category.PointPosition)]
        [IgnoreThisAndUseSubFields]
        [FieldOffset(0x30)]
        public ObjectPositionStruct Position;

        [Define_QuadCustom_Category(Att_QuadCustom_Category.PointAngle)]
        [IgnoreThisAndUseSubFields]
        [FieldOffset(0x3C)]
        public QuadCustom_Angles Angle;

        [Define_QuadCustom_Category(Att_QuadCustom_Category.PointScale)]
        [IgnoreThisAndUseSubFields]
        [FieldOffset(0x48)]
        public QuadCustom_Scales Scale;

        [Define_QuadCustom_Category(Att_QuadCustom_Category.PointInfo)]
        [UseUpdateMethods(UpdateMethodsFlags.Update_OrbitCamera)]
        [DecNumber]
        [FieldOffset(0x54)]
        public UInt32End PointModelID__QuadCustom;

        [Define_QuadCustom_Category(Att_QuadCustom_Category.Color)]
        [IsAdvancedProperty] // para definir o botão de cor
        [FieldOffset(0x58)]
        public ByteArray3 Color_RGB__QuadCustom;

        [Define_QuadCustom_Category(Att_QuadCustom_Category.PointInfo)]
        [UseUpdateMethods(UpdateMethodsFlags.Update_MoveObjSelection | UpdateMethodsFlags.Update_OrbitCamera)]
        [FieldOffset(0x5B)]
        public byte PointStatus__QuadCustom;

    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct QuadCustom_Angles 
    {
        [IsNotProperty]
        [FieldOffset(0x00)]
        public fixed byte FullArray[0x0C];

        [FieldOffset(0x00)]
        public FloatEnd QuadCustom_Angle_X;

        [FieldOffset(0x04)]
        public FloatEnd QuadCustom_Angle_Y;

        [FieldOffset(0x08)]
        public FloatEnd QuadCustom_Angle_Z;
    }

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct QuadCustom_Scales
    {
        [IsNotProperty]
        [FieldOffset(0x00)]
        public fixed byte FullArray[0x0C];

        [FieldOffset(0x00)]
        public FloatEnd QuadCustom_Scale_X;

        [FieldOffset(0x04)]
        public FloatEnd QuadCustom_Scale_Y;

        [FieldOffset(0x08)]
        public FloatEnd QuadCustom_Scale_Z;
    }
}
