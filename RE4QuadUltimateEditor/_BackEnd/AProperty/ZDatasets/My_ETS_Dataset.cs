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
    public sealed class My_ETS_Dataset : IsDataset
    {
        public static PropertiesSet GetPropertiesSet()
        {
            My_ETS_Dataset dataset = new My_ETS_Dataset();

            DataComponent UHD_PS4NS_BIG = GetDataComponent(AttIsRe4Version3.UHD_PS4NS_BIG, dataset);
            DataComponent V2007PS2 = GetDataComponent(AttIsRe4Version3.V2007PS2, dataset);
            DataComponent nullComponent = new DataComponent();

            Func<DataComponent> component = () =>
            {
                if (dataset.data == null) { return nullComponent; }

                var Re4Version3 = dataset.data.GetIsRe4Version3();

                return Re4Version3 switch
                {
                    IsRe4Version3.BIG_ENDIAN or IsRe4Version3.UHD_PS4NS => UHD_PS4NS_BIG,
                    IsRe4Version3.V2007PS2 => V2007PS2,
                    _ => nullComponent,
                };
            };

            PropertiesSet propertiesSet = new PropertiesSet(component, dataset);
            return propertiesSet;
        }

        private My_ETS_DataContent data = null;

        public void DefineData(IsDataContent value)
        {
            data = value as My_ETS_DataContent;
        }

        public void ClearData()
        {
            data = null;
        }

        private My_ETS_Dataset()
        {
        }

        private static DataComponent GetDataComponent(AttIsRe4Version3 isRe4Version3, My_ETS_Dataset dataset)
        {
            return Preprop_ETS.GetDataComponent(isRe4Version3, () => dataset.data);
        }
    }

    public sealed class My_ETS_DataContent(
        Action<Utf8ToWrite> defineNodeName,
        My_ETS_LineEntry my_ETS_LineEntry,
        AdvancedProps_ETS advancedProps
        ) : IsDataContent, IContentRequiredMethods<AdvancedProps_ETS>
    {
        public void DefineNodeName(Utf8ToWrite text)
        {
            defineNodeName?.Invoke(text);
        }
        public IsRe4Version3 GetIsRe4Version3()
        {
            return my_ETS_LineEntry.GetRe4Version3;
        }

        public Endianness GetEndianness()
        {
            return my_ETS_LineEntry.GetEndianness;
        }

        public My_ETS_LineEntry GetMy_ETS_LineEntry()
        {
            return my_ETS_LineEntry;
        }

        public ushort InternalID()
        {
            return my_ETS_LineEntry.InternalLineID;
        }
        public AdvancedProps_ETS GetAdvancedProps()
        {
            return advancedProps;
        }

    }
}
