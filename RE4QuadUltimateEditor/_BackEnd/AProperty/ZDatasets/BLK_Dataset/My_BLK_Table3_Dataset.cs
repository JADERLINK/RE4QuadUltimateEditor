using AProperty.GeneratePreProp.Preprop_BLK;
using Archives.Others;
using Archives.ZFiles;
using PropertyGrid.Drawers.Container;
using PropertyGrid.Drawers.Explicit;
using SimpleEndianBinaryIO;
using System;

namespace AProperty.ZDatasets.BLK_Dataset
{
    public sealed class My_BLK_Table3_Dataset : IsDataset
    {
        public static PropertiesSet GetPropertiesSet()
        {
            My_BLK_Table3_Dataset dataset = new My_BLK_Table3_Dataset();

            DataComponent BLK_TABLE3 = GetDataComponent(dataset);

            DataComponent nullComponent = new DataComponent();

            Func<DataComponent> component = () => {

                if (dataset.data == null) { return nullComponent; }
                return BLK_TABLE3;
            };

            PropertiesSet propertiesSet = new PropertiesSet(component, dataset);
            return propertiesSet;
        }

        private My_BLK_Table3_DataContent data = null;

        public void DefineData(IsDataContent value)
        {
            data = value as My_BLK_Table3_DataContent;
        }

        public void ClearData()
        {
            data = null;
        }

        private My_BLK_Table3_Dataset()
        {
        }

        private static DataComponent GetDataComponent(My_BLK_Table3_Dataset dataset)
        {
            return Preprop_BLK_Table3.GetDataComponent(() => dataset.data);
        }
    }

    public sealed class My_BLK_Table3_DataContent(
        Action<Utf8ToWrite> defineNodeName,
        My_BLK_Table3_LineEntry my_BLK_Table3_LineEntry,
        AdvancedProps_BLK_TABLE_3 advancedProps
        ) : IsDataContent, IContentRequiredMethods<AdvancedProps_BLK_TABLE_3>
    {
        public void DefineNodeName(Utf8ToWrite text)
        {
            defineNodeName?.Invoke(text);
        }

        public Endianness GetEndianness()
        {
            return my_BLK_Table3_LineEntry.GetEndianness;
        }

        public My_BLK_Table3_LineEntry GetMy_BLK_Table3_LineEntry()
        {
            return my_BLK_Table3_LineEntry;
        }

        public ushort InternalID()
        {
            return my_BLK_Table3_LineEntry.InternalLineID;
        }

        public AdvancedProps_BLK_TABLE_3 GetAdvancedProps()
        {
            return advancedProps;
        }
    }
}
