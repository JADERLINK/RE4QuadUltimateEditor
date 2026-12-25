using System;

namespace Archives.ZAttributes.SpecificProps.Special
{
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property | AttributeTargets.ReturnValue)]
    public class DefineSpecialCategoryAttribute(AttSpecialCategory specialCategory) : Attribute
    {
        public AttSpecialCategory SpecialCategory { get; private set; } = specialCategory;
    }

    public enum AttSpecialCategory : byte
    {
        NONE = 0x00,
        SpecialType = 0x01,
        TriggerZone = 0x02,
        SpecialGeneral = 0x03,
        SpecificSubType = 0x04,
        SnakeSpawnAddon = 0x05,
    }
}
