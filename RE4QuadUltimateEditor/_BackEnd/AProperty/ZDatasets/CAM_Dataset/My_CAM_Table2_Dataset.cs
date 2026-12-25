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
    public sealed class My_CAM_Table2_Dataset : IsDataset
    {
        public static PropertiesSet GetPropertiesSet()
        {
            My_CAM_Table2_Dataset dataset = new My_CAM_Table2_Dataset();

            DataComponent CAM_TABLE2 = GetDataComponent(dataset);

            DataComponent nullComponent = new DataComponent();

            Func<DataComponent> component = () => {
                if (dataset.data == null) { return nullComponent; }
                return CAM_TABLE2;
            };

            PropertiesSet propertiesSet = new PropertiesSet(component, dataset);
            return propertiesSet;
        }

        private My_CAM_Table2_DataContent data = null;

        public void DefineData(IsDataContent value)
        {
            data = value as My_CAM_Table2_DataContent;
        }

        public void ClearData()
        {
            data = null;
        }

        private My_CAM_Table2_Dataset()
        {
        }

        private static DataComponent GetDataComponent(My_CAM_Table2_Dataset dataset)
        {
            return Preprop_CAM_Table2.GetDataComponent(() => dataset.data);
        }
    }

    public sealed class My_CAM_Table2_DataContent(
        Action<Utf8ToWrite> defineNodeName,
        My_CAM_Table2_LineEntry my_CAM_Table2_LineEntry,
        AdvancedProps_CAM_Table2 advancedProps
        ) : IsDataContent, IContentRequiredMethods<AdvancedProps_CAM_Table2>
    {
        public void DefineNodeName(Utf8ToWrite text)
        {
            defineNodeName?.Invoke(text);
        }

        public Endianness GetEndianness()
        {
            return my_CAM_Table2_LineEntry.GetEndianness;
        }

        public My_CAM_Table2_LineEntry GetMy_CAM_Table2_LineEntry()
        {
            return my_CAM_Table2_LineEntry;
        }

        public IsRe4Version4 GetIsRe4Version4()
        {
            return my_CAM_Table2_LineEntry.GetRe4Version4;
        }

        public ushort InternalID()
        {
            return my_CAM_Table2_LineEntry.InternalLineID;
        }

        public AdvancedProps_CAM_Table2 GetAdvancedProps()
        {
            return advancedProps;
        }
    }
}
