using AProperty.GeneratePreProp;
using Archives.Others;
using Archives.ZFiles;
using PropertyGrid.Drawers.Container;
using PropertyGrid.Drawers.Explicit;
using SimpleEndianBinaryIO;
using System;

namespace AProperty.ZDatasets
{
    public sealed class QuadCustom_Dataset : IsDataset
    {
        public static PropertiesSet GetPropertiesSet()
        {
            QuadCustom_Dataset dataset = new QuadCustom_Dataset();

            DataComponent quadCustom = GetDataComponent(dataset);
            DataComponent nullComponent = new DataComponent();

            Func<DataComponent> component = () =>
            {
                if (dataset.data == null) { return nullComponent; }
                return quadCustom;
            };

            PropertiesSet propertiesSet = new PropertiesSet(component, dataset);
            return propertiesSet;
        }

        private QuadCustom_DataContent data = null;

        public void DefineData(IsDataContent value)
        {
            data = value as QuadCustom_DataContent;
        }

        public void ClearData()
        {
            data = null;
        }

        private QuadCustom_Dataset()
        {
        }

        private static DataComponent GetDataComponent(QuadCustom_Dataset dataset)
        {
            return Preprop_QuadCustom.GetDataComponent(() => dataset.data);
        }
    }

    public sealed class QuadCustom_DataContent(
        Action<Utf8ToWrite> defineNodeName, 
        QuadCustom_LineEntry quadCustom_LineEntry, 
        AdvancedProps_QuadCustom advancedProps) : IsDataContent, IContentRequiredMethods<AdvancedProps_QuadCustom>
    {
        public void DefineNodeName(Utf8ToWrite text)
        {
            defineNodeName?.Invoke(text);
        }

        public Endianness GetEndianness()
        {
            return Endianness.LittleEndian;
        }

        public QuadCustom_LineEntry Get_QuadCustom_LineEntry()
        {
            return quadCustom_LineEntry;
        }

        public ushort InternalID()
        {
            return quadCustom_LineEntry.InternalLineID;
        }

        public AdvancedProps_QuadCustom GetAdvancedProps()
        {
            return advancedProps;
        }
    }
}
