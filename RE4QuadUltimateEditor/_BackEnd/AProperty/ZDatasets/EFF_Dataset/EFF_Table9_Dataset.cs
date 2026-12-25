using AProperty.GeneratePreProp.Preprop_EFF;
using Archives.Others;
using Archives.ZFiles.EFF;
using PropertyGrid.Drawers.Container;
using PropertyGrid.Drawers.Explicit;
using SimpleEndianBinaryIO;
using System;

namespace AProperty.ZDatasets.EFF_Dataset
{
    public sealed class EFF_Table9_Dataset : IsDataset
    {
        public static PropertiesSet GetPropertiesSet()
        {
            EFF_Table9_Dataset dataset = new EFF_Table9_Dataset();

            DataComponent EFF = GetDataComponent(dataset);
            DataComponent nullComponent = new DataComponent();

            Func<DataComponent> component = () => {

                if (dataset.data == null) { return nullComponent; }
                return EFF;
            };

            PropertiesSet propertiesSet = new PropertiesSet(component, dataset);
            return propertiesSet;
        }

        private EFF_Table9_DataContent data = null;

        public void DefineData(IsDataContent value)
        {
            data = value as EFF_Table9_DataContent;
        }

        public void ClearData()
        {
            data = null;
        }

        private EFF_Table9_Dataset()
        {
        }

        private static DataComponent GetDataComponent(EFF_Table9_Dataset dataset)
        {
            return Preprop_EffTable9.GetDataComponent(() => dataset.data);
        }
    }

    public sealed class EFF_Table9_DataContent(
        Action<Utf8ToWrite> defineNodeName, 
        EffTable9_LineEntry effTable9_LineEntry,
        AdvancedProps_EFF_TABLE_9 advancedProps
        ) : IsDataContent, IContentRequiredMethods<AdvancedProps_EFF_TABLE_9>
    {
        public void DefineNodeName(Utf8ToWrite text)
        {
            defineNodeName?.Invoke(text);
        }

        public Endianness GetEndianness()
        {
            return effTable9_LineEntry.GetEndianness;
        }

        public EffTable9_LineEntry Get_EffTable9_LineEntry()
        {
            return effTable9_LineEntry;
        }

        public ushort InternalID()
        {
            return effTable9_LineEntry.InternalLineID;
        }

        public AdvancedProps_EFF_TABLE_9 GetAdvancedProps()
        {
            return advancedProps;
        }

    }
}
