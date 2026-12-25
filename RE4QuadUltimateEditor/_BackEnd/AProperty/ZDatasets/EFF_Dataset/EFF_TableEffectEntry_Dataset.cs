using AProperty.GeneratePreProp.Preprop_EFF;
using Archives.Others;
using Archives.ZFiles.EFF;
using PropertyGrid.Drawers.Container;
using PropertyGrid.Drawers.Explicit;
using SimpleEndianBinaryIO;
using System;

namespace AProperty.ZDatasets.EFF_Dataset
{
    public sealed class EFF_TableEffectEntry_Dataset : IsDataset
    {
        public static PropertiesSet GetPropertiesSet()
        {
            EFF_TableEffectEntry_Dataset dataset = new EFF_TableEffectEntry_Dataset();

            DataComponent EFF = GetDataComponent(dataset);
            DataComponent nullComponent = new DataComponent();

            Func<DataComponent> component = () => {

                if (dataset.data == null) { return nullComponent; }
                return EFF;
            };

            PropertiesSet propertiesSet = new PropertiesSet(component, dataset);
            return propertiesSet;
        }

        private EFF_TableEffectEntry_DataContent data = null;

        public void DefineData(IsDataContent value)
        {
            data = value as EFF_TableEffectEntry_DataContent;
        }

        public void ClearData()
        {
            data = null;
        }

        private EFF_TableEffectEntry_Dataset()
        {
        }

        private static DataComponent GetDataComponent(EFF_TableEffectEntry_Dataset dataset)
        {
            return Preprop_EffTableEffectEntry.GetDataComponent(() => dataset.data);
        }
    }

    public sealed class EFF_TableEffectEntry_DataContent(
        Action<Utf8ToWrite> defineNodeName,
        EffTableEffectEntry_LineEntry effTableEffectEntry_LineEntry,
        AdvancedProps_EFF_TableEffectEntry advancedProps
        ) : IsDataContent, IContentRequiredMethods<AdvancedProps_EFF_TableEffectEntry>
    {
        public void DefineNodeName(Utf8ToWrite text)
        {
            defineNodeName?.Invoke(text);
        }

        public Endianness GetEndianness()
        {
            return effTableEffectEntry_LineEntry.GetEndianness;
        }

        public EffTableEffectEntry_LineEntry Get_EffTableEffectEntry_LineEntry()
        {
            return effTableEffectEntry_LineEntry;
        }

        public ushort InternalID()
        {
            return effTableEffectEntry_LineEntry.InternalLineID;
        }

        public AdvancedProps_EFF_TableEffectEntry GetAdvancedProps()
        {
            return advancedProps;
        }

    }
}
