using System;

namespace Archives.ZAttributes
{
    [AttributeUsage(AttributeTargets.Field
        | AttributeTargets.Property
        | AttributeTargets.ReturnValue
        | AttributeTargets.Struct
        | AttributeTargets.Class
        | AttributeTargets.Enum
        )]
    public class IsAdvancedPropertyAttribute : Attribute
    {
    }
}
