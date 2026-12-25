using System;

namespace Archives.ZAttributes.SpecificProps.LIT
{
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property | AttributeTargets.ReturnValue)]
    public class DefineUseColorAttribute(AttColorPart part, int index) : Attribute
    {
        public AttColorPart Part { get; } = part;
        public int Index { get; } = index;
    }

    public enum AttColorPart : byte
    {
        RGB = 0,
        ALPHA = 1,
    }
}
