using System;

namespace Archives.ZAttributes.SpecificProps.LIT
{
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property | AttributeTargets.ReturnValue)]
    public class SubtypeAttributeCatAttribute(LIT_Subtype_Attribute subtype) : Attribute
    {
        public LIT_Subtype_Attribute SubType { get; } = subtype;
    }

    public enum LIT_Subtype_Attribute : byte 
    {
        Attribute_Unknown = 0xFF,
        Attribute_Normal = 0x00,
        Attribute_Flicker = 0x01,
        Attribute_Wave = 0x02,
        Attribute_SpotRotate = 0x03,
        Attribute_Shadow = 0x04,
        Attribute_Path = 0x05,
        Attribute_Fade = 0x06,
        Attribute_Shine = 0x07,
    }
}
