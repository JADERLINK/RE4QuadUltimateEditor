using System;

namespace Archives.ZAttributes
{
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property | AttributeTargets.ReturnValue)]
    public class IndentTextAttribute(int indentText) : Attribute
    {
        public int IndentText { get; } = indentText;
    }
}
