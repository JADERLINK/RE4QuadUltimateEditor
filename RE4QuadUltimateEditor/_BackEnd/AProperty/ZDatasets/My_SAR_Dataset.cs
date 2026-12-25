using AProperty.GeneratePreProp;
using Archives.Others;
using Archives.ZFiles;
using PropertyGrid.Drawers.Container;
using PropertyGrid.Drawers.Explicit;
using SimpleEndianBinaryIO;
using System;

namespace AProperty.ZDatasets
{
    public sealed class My_SAR_Dataset : IsDataset
    {
        public static PropertiesSet GetPropertiesSet()
        {
            My_SAR_Dataset my_SAR_Property = new My_SAR_Dataset();

            DataComponent sar = GetDataComponent(my_SAR_Property);
            DataComponent nullComponent = new DataComponent();

            Func<DataComponent> component = () =>
            {
                if (my_SAR_Property.data == null) { return nullComponent; }
                return sar;
            };

            PropertiesSet propertiesSet = new PropertiesSet(component, my_SAR_Property);
            return propertiesSet;
        }

        private My_SAR_DataContent data = null;

        public void DefineData(IsDataContent value)
        {
            data = value as My_SAR_DataContent;
        }

        public void ClearData()
        {
            data = null;
        }

        private My_SAR_Dataset()
        {
        }

        private static DataComponent GetDataComponent(My_SAR_Dataset my_SAR_Property)
        {
            return Preprop_SAR.GetDataComponent(() => my_SAR_Property.data);
        }
    }

    public sealed class My_SAR_DataContent(
        Action<Utf8ToWrite> defineNodeName,
        My_SAR_LineEntry my_SAR_LineEntry,
        AdvancedProps_SAR advancedProps
        ) : IsDataContent, IContentRequiredMethods<AdvancedProps_SAR>
    {
        public void DefineNodeName(Utf8ToWrite text)
        {
            defineNodeName?.Invoke(text);
        }

        public Endianness GetEndianness()
        {
            return my_SAR_LineEntry.GetEndianness;
        }

        public My_SAR_LineEntry GetMy_SAR_LineEntry()
        {
            return my_SAR_LineEntry;
        }

        public ushort InternalID()
        {
            return my_SAR_LineEntry.InternalLineID;
        }

        public AdvancedProps_SAR GetAdvancedProps()
        {
            return advancedProps;
        }
    }
}
