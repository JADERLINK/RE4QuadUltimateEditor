using System;

namespace Archives.ZAttributes.SpecificProps.CAM
{
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property | AttributeTargets.ReturnValue)]
    public class Define_CAM_Table3_Union_ChoiceAttribute(CAM_Table3_Union_ChoiceAttr choice) : Attribute
    {
        public CAM_Table3_Union_ChoiceAttr Choice { get; } = choice;
    }

    public enum CAM_Table3_Union_ChoiceAttr : byte
    {
        Dummy = 0,
        Target = 1,
        FloorRatio = 2,
        UInt = 3
    }
}
