using Re4QuadSRC.Enums;
using System;

namespace Archives.ZAttributes.SpecificProps.Special
{
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property | AttributeTargets.ReturnValue)]
    public class DefineSpecialTypeSubCategoryAttribute(params SpecialType[] allowedTypes) : Attribute
    {
        public SpecialType[] AllowedTypes { get; private set; } = allowedTypes;
    }
}
