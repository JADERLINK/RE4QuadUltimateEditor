using System;

namespace Archives.ZAttributes
{
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property | AttributeTargets.ReturnValue)]
    public class UseUpdateMethodsAttribute(UpdateMethodsFlags Flags) : Attribute
    {
        public readonly UpdateMethodsFlags Flags = Flags;
    }

    [Flags]
    public enum UpdateMethodsFlags : byte
    {
        None = 0x00,
        Update_OrbitCamera = 0x01,
        Update_MoveObjSelection = 0x02,
        Reserved4 = 0x04,
        Reserved8 = 0x08,
        Reserved10 = 0x10,
        Reserved20 = 0x20,
        Reserved40 = 0x40,
        Reserved80 = 0x80,
    }


}
