using System.Runtime.InteropServices;
using SimpleEndianTypes;
using Archives.ZAttributes;

namespace Archives.ZStructs
{
    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct ObjectPositionStruct
    {
        [IsNotProperty]
        [FieldOffset(0x00)]
        public fixed byte FullArray[0x0C];

        [UseUpdateMethods(UpdateMethodsFlags.Update_OrbitCamera)]
        [FieldOffset(0x00)]
        public FloatEnd Object_Position_X;

        [UseUpdateMethods(UpdateMethodsFlags.Update_OrbitCamera)]
        [FieldOffset(0x04)]
        public FloatEnd Object_Position_Y;

        [UseUpdateMethods(UpdateMethodsFlags.Update_OrbitCamera)]
        [FieldOffset(0x08)]
        public FloatEnd Object_Position_Z;
    }
}
