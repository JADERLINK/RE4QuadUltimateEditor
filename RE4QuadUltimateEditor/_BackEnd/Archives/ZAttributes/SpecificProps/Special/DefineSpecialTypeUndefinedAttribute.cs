using System;

namespace Archives.ZAttributes.SpecificProps.Special
{
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property | AttributeTargets.ReturnValue)]
    public class DefineSpecialTypeUndefinedAttribute : Attribute
    {
    }
}
