using AProperty.GeneratePreProp;
using Archives.Others;
using Archives.ZFiles;
using PropertyGrid.Drawers.Container;
using PropertyGrid.Drawers.Explicit;
using SimpleEndianBinaryIO;
using System;

namespace AProperty.ZDatasets
{
    public sealed class My_FSE_Dataset : IsDataset
    {
        public static PropertiesSet GetPropertiesSet()
        {
            My_FSE_Dataset dataset = new My_FSE_Dataset();

            DataComponent fse = GetDataComponent(dataset);
            DataComponent nullComponent = new DataComponent();

            Func<DataComponent> component = () =>
            {
                if (dataset.data == null) { return nullComponent; }
                return fse;
            };

            PropertiesSet propertiesSet = new PropertiesSet(component, dataset);
            return propertiesSet;
        }

        private My_FSE_DataContent data = null;

        public void DefineData(IsDataContent value)
        {
            data = value as My_FSE_DataContent;
        }

        public void ClearData()
        {
            data = null;
        }

        private My_FSE_Dataset()
        {
        }

        private static DataComponent GetDataComponent(My_FSE_Dataset dataset)
        {
            return Preprop_FSE.GetDataComponent(() => dataset.data);
        }
    }

    public sealed class My_FSE_DataContent(
        Action<Utf8ToWrite> defineNodeName,
        My_FSE_LineEntry my_FSE_LineEntry,
        AdvancedProps_FSE advancedProps
        ) : IsDataContent, IContentRequiredMethods<AdvancedProps_FSE>
    {
        public void DefineNodeName(Utf8ToWrite text)
        {
            defineNodeName?.Invoke(text);
        }

        public Endianness GetEndianness()
        {
            return my_FSE_LineEntry.GetEndianness;
        }

        public My_FSE_LineEntry GetMy_FSE_LineEntry()
        {
            return my_FSE_LineEntry;
        }

        public ushort InternalID()
        {
            return my_FSE_LineEntry.InternalLineID;
        }
        public AdvancedProps_FSE GetAdvancedProps()
        {
            return advancedProps;
        }
    }
}
