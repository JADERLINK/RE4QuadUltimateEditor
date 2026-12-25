using System;

namespace Archives.ZAttributes.SpecificProps.Double
{
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property | AttributeTargets.ReturnValue)]
    public class DefineDoublePropTypeAttribute(DoublePropType propType) : Attribute
    {
        public DoublePropType PropType { get; private set; } = propType;
    }

    public enum DoublePropType : byte
    {
        NONE = 0x00,
        UHD = 0x01,
        PS2 = 0x02,
        ALL = 0x03,
    }
}
