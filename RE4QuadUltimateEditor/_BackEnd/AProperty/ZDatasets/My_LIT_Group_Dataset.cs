using AProperty.GeneratePreProp;
using Archives.Others;
using Archives.ZAttributes.SpecificProps;
using Archives.ZFiles;
using PropertyGrid.Drawers.Container;
using PropertyGrid.Drawers.Explicit;
using Re4QuadSRC.Enums;
using SimpleEndianBinaryIO;
using System;

namespace AProperty.ZDatasets
{
    public sealed class My_LIT_Group_Dataset : IsDataset
    {
        public static PropertiesSet GetPropertiesSet()
        {
            My_LIT_Group_Dataset dataset = new My_LIT_Group_Dataset();

            DataComponent UHD_PS4NS_BIG = GetDataComponent(AttIsRe4Version3.UHD_PS4NS_BIG, dataset);
            DataComponent V2007PS2 = GetDataComponent(AttIsRe4Version3.V2007PS2, dataset);
            DataComponent nullComponent = new DataComponent();

            Func<DataComponent> component = () =>
            {
                if (dataset.data == null) { return nullComponent; }

                var Re4Version3 = dataset.data.GetIsRe4Version3();

                return Re4Version3 switch
                {
                    IsRe4Version3.UHD_PS4NS or IsRe4Version3.BIG_ENDIAN => UHD_PS4NS_BIG,
                    IsRe4Version3.V2007PS2 => V2007PS2,
                    _ => nullComponent,
                };
            };

            PropertiesSet propertiesSet = new PropertiesSet(component, dataset);
            return propertiesSet;
        }

        private My_LIT_Group_DataContent data = null;

        public void DefineData(IsDataContent value)
        {
            data = value as My_LIT_Group_DataContent;
        }

        public void ClearData()
        {
            data = null;
        }

        private My_LIT_Group_Dataset()
        {
        }

        private static DataComponent GetDataComponent(AttIsRe4Version3 isRe4Version3, My_LIT_Group_Dataset dataset)
        {
            return Preprop_LIT_Group.GetDataComponent(isRe4Version3, () => dataset.data);
        }
    }

    public sealed class My_LIT_Group_DataContent(
        Action<Utf8ToWrite> defineNodeName,
        My_LIT_LightGroups_LineEntry my_LIT_LightGroups_LineEntry,
        AdvancedProps_LIT_LightGroups advancedProps
        ) : IsDataContent, IContentRequiredMethods<AdvancedProps_LIT_LightGroups>
    {
        public void DefineNodeName(Utf8ToWrite text)
        {
            defineNodeName?.Invoke(text);
        }

        public IsRe4Version3 GetIsRe4Version3()
        {
            return my_LIT_LightGroups_LineEntry.GetRe4Version3;
        }

        public Endianness GetEndianness()
        {
            return my_LIT_LightGroups_LineEntry.GetEndianness;
        }

        public My_LIT_LightGroups_LineEntry GetMy_LIT_LightGroups_LineEntry()
        {
            return my_LIT_LightGroups_LineEntry;
        }

        public ushort InternalID()
        {
            return my_LIT_LightGroups_LineEntry.InternalLineID;
        }

        public AdvancedProps_LIT_LightGroups GetAdvancedProps()
        {
            return advancedProps;
        }
    }
}

