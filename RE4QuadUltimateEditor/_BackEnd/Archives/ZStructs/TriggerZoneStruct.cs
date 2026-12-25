using System.Runtime.InteropServices;
using SimpleEndianTypes;
using Archives.ZAttributes;

namespace Archives.ZStructs
{
    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct TriggerZoneStruct
    {
        [IsNotProperty]
        [FieldOffset(0x00)]
        public fixed byte FullArray[0x30];

        [FieldOffset(0x00)]
        public byte Unknown_GH;

        [UseUpdateMethods(UpdateMethodsFlags.Update_MoveObjSelection | UpdateMethodsFlags.Update_OrbitCamera)]
        [FieldOffset(0x01)]
        public byte TriggerZone_Category;

        [FieldOffset(0x02)]
        public ByteArray2 Unknown_GK;

        [UseUpdateMethods(UpdateMethodsFlags.Update_OrbitCamera)]
        [FieldOffset(0x04)]
        public FloatEnd TriggerZone_Floor_Pos_Y;

        [UseUpdateMethods(UpdateMethodsFlags.Update_OrbitCamera)]
        [FieldOffset(0x08)]
        public FloatEnd TriggerZone_More_Height;

        [UseUpdateMethods(UpdateMethodsFlags.Update_OrbitCamera)]
        [FieldOffset(0x0C)]
        public FloatEnd TriggerZone_Circle_Radius;

        [UseUpdateMethods(UpdateMethodsFlags.Update_OrbitCamera)]
        [FieldOffset(0x10)]
        public FloatEnd TriggerZone_Corner0_X;

        [UseUpdateMethods(UpdateMethodsFlags.Update_OrbitCamera)]
        [FieldOffset(0x14)]
        public FloatEnd TriggerZone_Corner0_Z;

        [UseUpdateMethods(UpdateMethodsFlags.Update_OrbitCamera)]
        [FieldOffset(0x18)]
        public FloatEnd TriggerZone_Corner1_X;

        [UseUpdateMethods(UpdateMethodsFlags.Update_OrbitCamera)]
        [FieldOffset(0x1C)]
        public FloatEnd TriggerZone_Corner1_Z;

        [UseUpdateMethods(UpdateMethodsFlags.Update_OrbitCamera)]
        [FieldOffset(0x20)]
        public FloatEnd TriggerZone_Corner2_X;

        [UseUpdateMethods(UpdateMethodsFlags.Update_OrbitCamera)]
        [FieldOffset(0x24)]
        public FloatEnd TriggerZone_Corner2_Z;

        [UseUpdateMethods(UpdateMethodsFlags.Update_OrbitCamera)]
        [FieldOffset(0x28)]
        public FloatEnd TriggerZone_Corner3_X;

        [UseUpdateMethods(UpdateMethodsFlags.Update_OrbitCamera)]
        [FieldOffset(0x2C)]
        public FloatEnd TriggerZone_Corner3_Z;
    }
}
