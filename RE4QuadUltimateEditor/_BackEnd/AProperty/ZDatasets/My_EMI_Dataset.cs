using AProperty.GeneratePreProp;
using Archives.Others;
using Archives.ZAttributes.SpecificProps.Double;
using Archives.ZFiles;
using PropertyGrid.Drawers.Container;
using PropertyGrid.Drawers.Explicit;
using Re4QuadSRC.Enums;
using SimpleEndianBinaryIO;
using System;

namespace AProperty.ZDatasets
{
    public sealed class My_EMI_Dataset : IsDataset
    {
        public static PropertiesSet GetPropertiesSet()
        {
            My_EMI_Dataset dataset = new My_EMI_Dataset();

            DataComponent UHD = GetDataComponent(DoublePropType.UHD, dataset);
            DataComponent PS2 = GetDataComponent(DoublePropType.PS2, dataset);
            DataComponent nullComponent = new DataComponent();

            Func<DataComponent> component = () =>
            {
                if (dataset.data == null) { return nullComponent; }

                var Re4Version3 = dataset.data.GetIsRe4Version3();

                return Re4Version3 switch
                {
                    IsRe4Version3.BIG_ENDIAN or IsRe4Version3.UHD_PS4NS => UHD,
                    IsRe4Version3.V2007PS2 => PS2,
                    _ => nullComponent,
                };
            };

            PropertiesSet propertiesSet = new PropertiesSet(component, dataset);
            return propertiesSet;
        }

        private My_EMI_DataContent data = null;

        public void DefineData(IsDataContent value)
        {
            data = value as My_EMI_DataContent;
        }

        public void ClearData()
        {
            data = null;
        }

        private My_EMI_Dataset()
        {
        }

        private static DataComponent GetDataComponent(DoublePropType propType, My_EMI_Dataset dataset)
        {
            return Preprop_EMI.GetDataComponent(propType, () => dataset.data);
        }
    }

    public sealed class My_EMI_DataContent(
        Action<Utf8ToWrite> defineNodeName,
        My_EMI_LineEntry my_EMI_LineEntry,
        AdvancedProps_EMI advancedProps
        ) : IsDataContent, IContentRequiredMethods<AdvancedProps_EMI>
    {

        public void DefineNodeName(Utf8ToWrite text)
        {
            defineNodeName?.Invoke(text);
        }
        public IsRe4Version3 GetIsRe4Version3()
        {
            return my_EMI_LineEntry.GetRe4Version3;
        }

        public Endianness GetEndianness()
        {
            return my_EMI_LineEntry.GetEndianness;
        }

        public My_EMI_LineEntry GetMy_EMI_LineEntry()
        {
            return my_EMI_LineEntry;
        }

        public ushort InternalID()
        {
            return my_EMI_LineEntry.InternalLineID;
        }

        public AdvancedProps_EMI GetAdvancedProps()
        {
            return advancedProps;
        }

    }
}
