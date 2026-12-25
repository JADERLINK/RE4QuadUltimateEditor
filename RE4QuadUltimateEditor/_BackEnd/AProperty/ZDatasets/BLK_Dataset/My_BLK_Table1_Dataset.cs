using AProperty.GeneratePreProp.Preprop_BLK;
using Archives.Others;
using Archives.ZFiles;
using PropertyGrid.Drawers.Container;
using PropertyGrid.Drawers.Explicit;
using SimpleEndianBinaryIO;
using System;

namespace AProperty.ZDatasets.BLK_Dataset
{
    public sealed class My_BLK_Table1_Dataset : IsDataset
    {
        public static PropertiesSet GetPropertiesSet()
        {
            My_BLK_Table1_Dataset dataset = new My_BLK_Table1_Dataset();

            DataComponent BLK_Table1 = GetDataComponent(dataset);

            DataComponent nullComponent = new DataComponent();

            Func<DataComponent> component = () => {

                if (dataset.data == null) { return nullComponent; }
                return BLK_Table1;
            };

            PropertiesSet propertiesSet = new PropertiesSet(component, dataset);
            return propertiesSet;
        }

        private My_BLK_Table1_DataContent data = null;

        public void DefineData(IsDataContent value)
        {
            data = value as My_BLK_Table1_DataContent;
        }

        public void ClearData()
        {
            data = null;
        }

        private My_BLK_Table1_Dataset()
        {
        }

        private static DataComponent GetDataComponent(My_BLK_Table1_Dataset dataset)
        {
            return Preprop_BLK_Table1.GetDataComponent(() => dataset.data);
        }
    }

    public sealed class My_BLK_Table1_DataContent(
        Action<Utf8ToWrite> defineNodeName, 
        My_BLK_Table1_LineEntry my_BLK_Table1_LineEntry,
        AdvancedProps_BLK_TABLE_1 advancedProps
        ) : IsDataContent, IContentRequiredMethods<AdvancedProps_BLK_TABLE_1>
    {
        public void DefineNodeName(Utf8ToWrite text)
        {
            defineNodeName?.Invoke(text);
        }

        public Endianness GetEndianness()
        {
            return my_BLK_Table1_LineEntry.GetEndianness;
        }

        public My_BLK_Table1_LineEntry GetMy_BLK_Table1_LineEntry()
        {
            return my_BLK_Table1_LineEntry;
        }

        public ushort InternalID()
        {
            return my_BLK_Table1_LineEntry.InternalLineID;
        }

        public AdvancedProps_BLK_TABLE_1 GetAdvancedProps()
        {
            return advancedProps;
        }

    }
}
