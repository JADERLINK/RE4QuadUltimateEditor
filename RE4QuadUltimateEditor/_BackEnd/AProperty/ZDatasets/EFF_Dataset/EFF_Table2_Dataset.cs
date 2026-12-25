using AProperty.GeneratePreProp.Preprop_EFF;
using Archives.Others;
using Archives.ZFiles.EFF;
using PropertyGrid.Drawers.Container;
using PropertyGrid.Drawers.Explicit;
using SimpleEndianBinaryIO;
using System;

namespace AProperty.ZDatasets.EFF_Dataset
{
    public sealed class EFF_Table2_Dataset : IsDataset
    {
        public static PropertiesSet GetPropertiesSet()
        {
            EFF_Table2_Dataset dataset = new EFF_Table2_Dataset();

            DataComponent EFF = GetDataComponent(dataset);
            DataComponent nullComponent = new DataComponent();

            Func<DataComponent> component = () => {

                if (dataset.data == null) { return nullComponent; }
                return EFF;
            };

            PropertiesSet propertiesSet = new PropertiesSet(component, dataset);
            return propertiesSet;
        }

        private EFF_Table2_DataContent data = null;

        public void DefineData(IsDataContent value)
        {
            data = value as EFF_Table2_DataContent;
        }

        public void ClearData()
        {
            data = null;
        }

        private EFF_Table2_Dataset()
        {
        }

        private static DataComponent GetDataComponent(EFF_Table2_Dataset dataset)
        {
            return Preprop_EffTable2.GetDataComponent(() => dataset.data);
        }
    }

    public sealed class EFF_Table2_DataContent(
        Action<Utf8ToWrite> defineNodeName, 
        EffTable2_LineEntry effTable2_LineEntry,
        AdvancedProps_EFF_TABLE_BASE advancedProps
        ) : IsDataContent, IContentRequiredMethods<AdvancedProps_EFF_TABLE_BASE>
    {
        public void DefineNodeName(Utf8ToWrite text)
        {
            defineNodeName?.Invoke(text);
        }

        public Endianness GetEndianness()
        {
            return effTable2_LineEntry.GetEndianness;
        }

        public EffTable2_LineEntry Get_EffTable2_LineEntry()
        {
            return effTable2_LineEntry;
        }

        public ushort InternalID()
        {
            return effTable2_LineEntry.InternalLineID;
        }

        public AdvancedProps_EFF_TABLE_BASE GetAdvancedProps()
        {
            return advancedProps;
        }

    }
}
