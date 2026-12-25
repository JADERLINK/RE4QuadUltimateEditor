using System;

namespace Archives.ZAttributes.SpecificProps.Category
{
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property | AttributeTargets.ReturnValue)]
    public class Define_ETS_CategoryAttribute(Att_ETS_Category category) : Attribute
    {
        public Att_ETS_Category Category { get; private set; } = category;
    }

    public enum Att_ETS_Category : byte
    {
        NONE = 0x00,
        Indexs = 0x01,
        Position = 0x02,
        Angle = 0x03,
        UnusedScale = 0x04,
        UnusedValues = 0x05,
    }
}
