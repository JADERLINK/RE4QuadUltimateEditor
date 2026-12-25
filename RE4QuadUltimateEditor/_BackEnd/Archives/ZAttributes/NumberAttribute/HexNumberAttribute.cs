using System;

namespace Archives.ZAttributes.NumberAttribute
{
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property | AttributeTargets.ReturnValue)]
    public class HexNumberAttribute : TypeNumberAttribute
    {
    }
}
