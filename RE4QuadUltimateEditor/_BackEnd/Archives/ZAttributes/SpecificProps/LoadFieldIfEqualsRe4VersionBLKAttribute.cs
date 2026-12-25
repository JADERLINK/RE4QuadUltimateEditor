using System;

namespace Archives.ZAttributes.SpecificProps
{
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property | AttributeTargets.ReturnValue)]
    public class LoadFieldIfEqualsRe4VersionBLKAttribute(BLKVersion Version) : Attribute
    {
        public BLKVersion Version { get; private set; } = Version;
    }

    public enum BLKVersion
    {
        NONE = 0,
        UHD_BIG = 1,
        PS4NS = 2,
    }
}
