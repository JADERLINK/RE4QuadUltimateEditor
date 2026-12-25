using AProperty.GeneratePreProp.Preprop_EFF;
using Archives.Others;
using Archives.ZFiles.EFF;
using PropertyGrid.Drawers.Container;
using PropertyGrid.Drawers.Explicit;
using SimpleEndianBinaryIO;
using System;

namespace AProperty.ZDatasets.EFF_Dataset
{
    public sealed class EFF_TableEffectGroup_Dataset : IsDataset
    {
        public static PropertiesSet GetPropertiesSet()
        {
            EFF_TableEffectGroup_Dataset dataset = new EFF_TableEffectGroup_Dataset();

            DataComponent EFF = GetDataComponent(dataset);
            DataComponent nullComponent = new DataComponent();

            Func<DataComponent> component = () => {

                if (dataset.data == null) { return nullComponent; }
                return EFF;
            };

            PropertiesSet propertiesSet = new PropertiesSet(component, dataset);
            return propertiesSet;
        }

        private EFF_TableEffectGroup_DataContent data = null;

        public void DefineData(IsDataContent value)
        {
            data = value as EFF_TableEffectGroup_DataContent;
        }

        public void ClearData()
        {
            data = null;
        }

        private EFF_TableEffectGroup_Dataset()
        {
        }

        private static DataComponent GetDataComponent(EFF_TableEffectGroup_Dataset dataset)
        {
            return Preprop_EffTableEffectGroup.GetDataComponent(() => dataset.data);
        }
    }

    public sealed class EFF_TableEffectGroup_DataContent(
        Action<Utf8ToWrite> defineNodeName,
        EffTableEffectGroup_LineEntry effTableEffectGroup_LineEntry,
        AdvancedProps_EFF_TableEffectGroup advancedProps
        ) : IsDataContent, IContentRequiredMethods<AdvancedProps_EFF_TableEffectGroup>
    {
        public void DefineNodeName(Utf8ToWrite text)
        {
            defineNodeName?.Invoke(text);
        }

        public Endianness GetEndianness()
        {
            return effTableEffectGroup_LineEntry.GetEndianness;
        }

        public EffTableEffectGroup_LineEntry Get_EffTableEffectGroup_LineEntry()
        {
            return effTableEffectGroup_LineEntry;
        }

        public ushort InternalID()
        {
            return effTableEffectGroup_LineEntry.InternalLineID;
        }

        public AdvancedProps_EFF_TableEffectGroup GetAdvancedProps()
        {
            return advancedProps;
        }

    }
}
