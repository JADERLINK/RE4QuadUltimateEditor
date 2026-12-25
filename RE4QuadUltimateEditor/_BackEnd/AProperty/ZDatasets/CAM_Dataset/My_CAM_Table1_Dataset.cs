using AProperty.GeneratePreProp.Preprop_CAM;
using Archives.Others;
using Archives.ZFiles;
using PropertyGrid.Drawers.Container;
using PropertyGrid.Drawers.Explicit;
using Re4QuadSRC.Enums;
using SimpleEndianBinaryIO;
using System;

namespace AProperty.ZDatasets.CAM_Dataset
{
    public sealed class My_CAM_Table1_Dataset : IsDataset
    {
        public static PropertiesSet GetPropertiesSet()
        {
            My_CAM_Table1_Dataset dataset = new My_CAM_Table1_Dataset();

            DataComponent CAM_TABLE1 = GetDataComponent(dataset);
            DataComponent nullComponent = new DataComponent();

            Func<DataComponent> component = () => {
                if (dataset.data == null) { return nullComponent; }
                return CAM_TABLE1;
            };

            PropertiesSet propertiesSet = new PropertiesSet(component, dataset);
            return propertiesSet;
        }

        private My_CAM_Table1_DataContent data = null;

        public void DefineData(IsDataContent value)
        {
            data = value as My_CAM_Table1_DataContent;
        }

        public void ClearData()
        {
            data = null;
        }

        private My_CAM_Table1_Dataset()
        {
        }

        private static DataComponent GetDataComponent(My_CAM_Table1_Dataset dataset)
        {
            return Preprop_CAM_Table1.GetDataComponent(() => dataset.data);
        }
    }

    public sealed class My_CAM_Table1_DataContent(
        Action<Utf8ToWrite> defineNodeName,
        My_CAM_Table1_LineEntry my_CAM_Table1_LineEntry,
        AdvancedProps_CAM_Table1 advancedProps
        ) : IsDataContent, IContentRequiredMethods<AdvancedProps_CAM_Table1>
    {
        public void DefineNodeName(Utf8ToWrite text)
        {
            defineNodeName?.Invoke(text);
        }

        public Endianness GetEndianness()
        {
            return my_CAM_Table1_LineEntry.GetEndianness;
        }

        public My_CAM_Table1_LineEntry GetMy_CAM_Table1_LineEntry()
        {
            return my_CAM_Table1_LineEntry;
        }

        public IsRe4Version4 GetIsRe4Version4()
        {
            return my_CAM_Table1_LineEntry.GetRe4Version4;
        }

        public ushort InternalID()
        {
            return my_CAM_Table1_LineEntry.InternalLineID;
        }

        public AdvancedProps_CAM_Table1 GetAdvancedProps()
        {
            return advancedProps;
        }
    }
}
