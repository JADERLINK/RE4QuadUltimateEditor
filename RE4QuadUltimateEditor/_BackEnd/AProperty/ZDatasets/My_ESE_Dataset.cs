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
    public sealed class My_ESE_Dataset : IsDataset
    {
        public static PropertiesSet GetPropertiesSet()
        {
            My_ESE_Dataset dataset = new My_ESE_Dataset();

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

        private My_ESE_DataContent data = null;

        public void DefineData(IsDataContent value)
        {
            data = value as My_ESE_DataContent;
        }

        public void ClearData()
        {
            data = null;
        }

        private My_ESE_Dataset()
        {
        }

        private static DataComponent GetDataComponent(DoublePropType propType, My_ESE_Dataset dataset)
        {
            return Preprop_ESE.GetDataComponent(propType, () => dataset.data);
        }
    }

    public sealed class My_ESE_DataContent(
        Action<Utf8ToWrite> defineNodeName,
        My_ESE_LineEntry my_ESE_LineEntry,
        AdvancedProps_ESE advancedProps
        ) : IsDataContent, IContentRequiredMethods<AdvancedProps_ESE>
    {
        public void DefineNodeName(Utf8ToWrite text)
        {
            defineNodeName?.Invoke(text);
        }

        public IsRe4Version3 GetIsRe4Version3()
        {
            return my_ESE_LineEntry.GetRe4Version3;
        }

        public Endianness GetEndianness()
        {
            return my_ESE_LineEntry.GetEndianness;
        }

        public My_ESE_LineEntry GetMy_ESE_LineEntry()
        {
            return my_ESE_LineEntry;
        }

        public ushort InternalID()
        {
            return my_ESE_LineEntry.InternalLineID;
        }

        public AdvancedProps_ESE GetAdvancedProps()
        {
            return advancedProps;
        }

    }
}
