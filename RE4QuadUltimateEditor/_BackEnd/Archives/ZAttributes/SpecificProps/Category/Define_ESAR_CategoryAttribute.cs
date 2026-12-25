using System;

namespace Archives.ZAttributes.SpecificProps.Category
{
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property | AttributeTargets.ReturnValue)]
    public class Define_ESAR_CategoryAttribute(Att_ESAR_Category category) : Attribute
    {
        public Att_ESAR_Category Category { get; private set; } = category;
    }

    public enum Att_ESAR_Category : byte
    {
        NONE = 0x00,
        Indexs = 0x01,
        TriggerZone = 0x02,
        UnknownValues = 0x03,
    }
}
