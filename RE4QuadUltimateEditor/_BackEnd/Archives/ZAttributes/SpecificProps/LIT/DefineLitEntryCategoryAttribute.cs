using System;

namespace Archives.ZAttributes.SpecificProps.LIT
{
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property | AttributeTargets.ReturnValue)]
    public class DefineLitEntryCategoryAttribute(AttLitEntryCategory category) : Attribute
    {
        public AttLitEntryCategory Category { get; } = category;
    }

    public enum AttLitEntryCategory : byte 
    {
        None = 0,
        Light_Metadata = 1,
        Light_Definition = 2,
        Object_Settings = 3,
        Light_Parameter = 4,
        Light_Attribute = 5,
    }
}
