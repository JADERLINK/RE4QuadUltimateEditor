using AProperty.GeneratePreProp;
using Archives.Others;
using Archives.ZFiles;
using PropertyGrid.Drawers.Container;
using PropertyGrid.Drawers.Explicit;
using SimpleEndianBinaryIO;
using System;

namespace AProperty.ZDatasets
{
    public sealed class My_EAR_Dataset : IsDataset
    {
        public static PropertiesSet GetPropertiesSet()
        {
            My_EAR_Dataset dataset = new My_EAR_Dataset();

            DataComponent ear = GetDataComponent(dataset);
            DataComponent nullComponent = new DataComponent();

            Func<DataComponent> component = () =>
            {
                if (dataset.data == null) { return nullComponent; }
                return ear;
            };

            PropertiesSet propertiesSet = new PropertiesSet(component, dataset);
            return propertiesSet;
        }

        private My_EAR_DataContent data = null;

        public void DefineData(IsDataContent value)
        {
            data = value as My_EAR_DataContent;
        }

        public void ClearData()
        {
            data = null;
        }

        private My_EAR_Dataset()
        {
        }

        private static DataComponent GetDataComponent(My_EAR_Dataset dataset)
        {
            return Preprop_EAR.GetDataComponent(() => dataset.data);
        }
    }

    public sealed class My_EAR_DataContent(
        Action<Utf8ToWrite> defineNodeName,
        My_EAR_LineEntry my_EAR_LineEntry,
        AdvancedProps_EAR advancedProps
        ) : IsDataContent, IContentRequiredMethods<AdvancedProps_EAR>
    {
        public void DefineNodeName(Utf8ToWrite text)
        {
            defineNodeName?.Invoke(text);
        }

        public Endianness GetEndianness()
        {
            return my_EAR_LineEntry.GetEndianness;
        }

        public My_EAR_LineEntry GetMy_EAR_LineEntry()
        {
            return my_EAR_LineEntry;
        }

        public ushort InternalID()
        {
            return my_EAR_LineEntry.InternalLineID;
        }

        public AdvancedProps_EAR GetAdvancedProps()
        {
            return advancedProps;
        }

    }
}
