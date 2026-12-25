using System;

namespace Archives.ZAttributes.SpecificProps.Special
{
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property | AttributeTargets.ReturnValue)]
    public class LoadFieldIfEqualsSpecialRe4VersionAttribute(AttSpecialRe4Version Version, AttSpecialFileType FileType = AttSpecialFileType.ALL) : Attribute
    {
        public AttSpecialRe4Version Version { get; private set; } = Version;
        public AttSpecialFileType FileType { get; private set; } = FileType;
    }

    public enum AttSpecialRe4Version : byte
    {
        NONE = 0,
        UHD_BIG = 1,
        V2007PS2 = 2,
        PS4NS = 3,
        UHD_BIG_V2007PS2 = 4,
    }

    public enum AttSpecialFileType : byte
    {
        ALL = 0,
        ONLY_AEV = 1,
        ONLY_ITA = 2,
    }
}
