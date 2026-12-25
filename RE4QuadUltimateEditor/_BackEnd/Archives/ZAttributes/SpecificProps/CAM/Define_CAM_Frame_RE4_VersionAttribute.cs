using System;

namespace Archives.ZAttributes.SpecificProps.CAM
{

    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property | AttributeTargets.ReturnValue)]
    public class Define_CAM_Frame_RE4_VersionAttribute(CAM_Frame_RE4_VersionAttr frameVersion) : Attribute
    {
        public CAM_Frame_RE4_VersionAttr FrameVersion { get; } = frameVersion;
    }

    public enum CAM_Frame_RE4_VersionAttr : byte 
    {
        PS4NS = 0,
        UHD = 1, // UHD/outros
    }

}
