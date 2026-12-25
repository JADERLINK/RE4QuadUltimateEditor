using System;

namespace Archives.ZAttributes.SpecificProps.Category
{
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property | AttributeTargets.ReturnValue)]
    public class Define_FSE_CategoryAttribute(Att_FSE_Category category, FSE_SubType subType = FSE_SubType.SubType_Unknown) : Attribute
    {
        public Att_FSE_Category Category { get; private set; } = category;
        public FSE_SubType SubType { get; private set; } = subType;
    }

    public enum Att_FSE_Category : byte
    {
        NONE = 0x00,
        FSE = 0x01,
        TriggerZone = 0x02,
        SpecificSubType = 0x03,
        SubType_Unknown = 0x04,
    }

    public enum FSE_SubType : byte
    {
        SubType_Unknown = 0xFF,
        SubType_FootSE = 0x00,
        SubType_SEVolumeControl = 0x01,
        SubType_BMGVolumeControl = 0x02,
        SubType_ThunderVolume = 0x03,
    }
}
