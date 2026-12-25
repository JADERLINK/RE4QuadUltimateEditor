using System;

namespace Archives.ZAttributes.SpecificProps.Category;

[AttributeUsage(AttributeTargets.Field | AttributeTargets.Property | AttributeTargets.ReturnValue)]
public class Define_ESL_CategoryAttribute(Att_ESL_Category category) : Attribute
{
    public Att_ESL_Category Category { get; private set; } = category;
}

public enum Att_ESL_Category : byte
{
    Default = 0x00,
    Acessories_LittleEndian = 0x01,
    Acessories_BigEndian = 0x02,
}