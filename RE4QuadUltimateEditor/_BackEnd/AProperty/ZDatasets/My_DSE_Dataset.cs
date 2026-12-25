using AProperty.GeneratePreProp;
using Archives.Others;
using Archives.ZFiles;
using PropertyGrid.Drawers.Container;
using PropertyGrid.Drawers.Explicit;
using SimpleEndianBinaryIO;
using System;

namespace AProperty.ZDatasets
{
    public sealed class My_DSE_Dataset : IsDataset
    {
        public static PropertiesSet GetPropertiesSet()
        {
            My_DSE_Dataset dataset = new My_DSE_Dataset();

            DataComponent dse = GetDataComponent(dataset);
            DataComponent nullComponent = new DataComponent();

            Func<DataComponent> component = () =>
            {
                if (dataset.data == null) { return nullComponent; }
                return dse;
            };

            PropertiesSet propertiesSet = new PropertiesSet(component, dataset);
            return propertiesSet;
        }

        private My_DSE_DataContent data = null;

        public void DefineData(IsDataContent value)
        {
            data = value as My_DSE_DataContent;
        }

        public void ClearData()
        {
            data = null;
        }

        private My_DSE_Dataset()
        {
        }

        private static DataComponent GetDataComponent(My_DSE_Dataset dataset)
        {
            return Preprop_DSE.GetDataComponent(() => dataset.data);
        }
    }

    public class My_DSE_DataContent(
        Action<Utf8ToWrite> defineNodeName,
        My_DSE_LineEntry my_DSE_LineEntry,
        AdvancedProps_DSE advancedProps
        ) : IsDataContent, IContentRequiredMethods<AdvancedProps_DSE>
    {
        public void DefineNodeName(Utf8ToWrite text)
        {
            defineNodeName?.Invoke(text);
        }

        public Endianness GetEndianness()
        {
            return my_DSE_LineEntry.GetEndianness;
        }

        public My_DSE_LineEntry GetMy_DSE_LineEntry()
        {
            return my_DSE_LineEntry;
        }

        public ushort InternalID()
        {
            return my_DSE_LineEntry.InternalLineID;
        }

        public AdvancedProps_DSE GetAdvancedProps()
        {
            return advancedProps;
        }
    }
}
