using System;

namespace Archives.ZAttributes.SpecificProps.Category
{
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property | AttributeTargets.ReturnValue)]
    public class Define_QuadCustom_CategoryAttribute(Att_QuadCustom_Category category) : Attribute
    {
        public Att_QuadCustom_Category Category { get; private set; } = category;
    }

    public enum Att_QuadCustom_Category : byte
    {
        NONE = 0x00,
        Color = 0x01,
        TriggerZone = 0x02,
        PointPosition = 0x03,
        PointPosition1Div100 = 0x04,
        PointAngle = 0x05,
        PointScale = 0x06,
        PointInfo = 0x07,
    }
}
