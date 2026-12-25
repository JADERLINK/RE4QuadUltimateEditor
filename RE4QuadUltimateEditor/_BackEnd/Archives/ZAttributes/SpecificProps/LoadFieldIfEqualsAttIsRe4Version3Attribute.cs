using System;

namespace Archives.ZAttributes.SpecificProps
{
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property | AttributeTargets.ReturnValue)]
    public class LoadFieldIfEqualsAttIsRe4Version3Attribute(AttIsRe4Version3 Version) : Attribute
    {
        public AttIsRe4Version3 Version { get; private set; } = Version;
    }

    public enum AttIsRe4Version3: byte 
    {
        NONE = 0,
        UHD_PS4NS_BIG = 1,
        V2007PS2 = 2,
    }
}
