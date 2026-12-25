using System;

namespace Archives.ZAttributes
{
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property | AttributeTargets.ReturnValue)]
    public class FieldDescriptionAttribute(string description) : Attribute
    {
        private readonly string description = description;

        public string GetDescription() { return description; }
    }
}
