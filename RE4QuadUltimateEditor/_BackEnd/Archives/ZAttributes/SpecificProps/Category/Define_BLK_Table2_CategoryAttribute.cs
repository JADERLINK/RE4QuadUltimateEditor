using System;

namespace Archives.ZAttributes.SpecificProps.Category
{

    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property | AttributeTargets.ReturnValue)]
    public class Define_BLK_Table2_CategoryAttribute(Att_BLK_Table2_Category category) : Attribute
    {
        public Att_BLK_Table2_Category Category { get; private set; } = category;
    }

    public enum Att_BLK_Table2_Category : byte
    {
        NONE = 0x00,
        TriggerZone = 0x01,
        BLK_Table2_Fields = 0x02,
    }
}
