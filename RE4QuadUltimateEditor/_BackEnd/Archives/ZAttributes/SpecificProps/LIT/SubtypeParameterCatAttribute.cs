using System;

namespace Archives.ZAttributes.SpecificProps.LIT
{
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property | AttributeTargets.ReturnValue)]
    public class SubtypeParameterCatAttribute(LIT_Subtype_Parameter subtype) : Attribute
    {
        public LIT_Subtype_Parameter SubType { get; } = subtype;
    }

    public enum LIT_Subtype_Parameter : byte
    {
        Parameter_Unknown = 0xFF,
        Parameter_Constant = 0x00,
        Parameter_Linear = 0x01,
        Parameter_Quadratic = 0x02,
        Parameter_SpotLight = 0x03,
        Parameter_Custom = 0x04,
        Parameter_Parallel = 0x05,
        Parameter_SpotQuad = 0x06,
        Parameter_LocalAmbient = 0x07,
    }
}
