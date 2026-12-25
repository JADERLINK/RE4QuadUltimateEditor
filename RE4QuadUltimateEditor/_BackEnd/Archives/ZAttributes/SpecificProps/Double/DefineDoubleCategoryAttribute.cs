using System;

namespace Archives.ZAttributes.SpecificProps.Double
{
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property | AttributeTargets.ReturnValue)]
    public class DefineDoubleCategoryAttribute(AttDoubleCategory category) : Attribute
    {
        public AttDoubleCategory Category { get; private set; } = category;
    }

    public enum AttDoubleCategory : byte
    {
        NONE = 0x00,
        UHD = 0x01,
        PS2 = 0x02,
        UNK_PADDING = 0x03,
    }
}
