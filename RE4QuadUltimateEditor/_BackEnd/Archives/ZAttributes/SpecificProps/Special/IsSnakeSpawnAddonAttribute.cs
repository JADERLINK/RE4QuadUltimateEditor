using System;

namespace Archives.ZAttributes.SpecificProps.Special
{
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property | AttributeTargets.ReturnValue)]
    public class IsSnakeSpawnAddonAttribute(AttIsSnakeSpawnAddon AddVer) : Attribute
    {
        public AttIsSnakeSpawnAddon AddVer { get; private set; } = AddVer;
    }

    [Flags]
    public enum AttIsSnakeSpawnAddon : byte
    {
        NONE = 0x00,
        ALL = 0x01,
        Bin32Game = 0x02,
        LeoLimaEditor = 0x04,
        AnonymousUser = 0x08,
    }
}
