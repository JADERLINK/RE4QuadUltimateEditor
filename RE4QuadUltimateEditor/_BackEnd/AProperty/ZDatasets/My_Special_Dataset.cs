using AProperty.GeneratePreProp;
using Archives.Others;
using Archives.ZFiles;
using PropertyGrid.Drawers.Container;
using PropertyGrid.Drawers.Explicit;
using Re4QuadSRC.Enums;
using SimpleEndianBinaryIO;
using System;

namespace AProperty.ZDatasets
{
    public sealed class My_Special_Dataset : IsDataset
    {
        public static PropertiesSet GetPropertiesSet()
        {
            My_Special_Dataset dataset = new My_Special_Dataset();

            DataComponent Default = GetDataComponent(SpecialPropType.Default, dataset);
            DataComponent ITA_2007PS2 = GetDataComponent(SpecialPropType.ITA_2007PS2, dataset);
            DataComponent ITA_PS4NS = GetDataComponent(SpecialPropType.ITA_PS4NS, dataset);
            DataComponent AEV_2007PS2 = GetDataComponent(SpecialPropType.AEV_2007PS2, dataset);
            DataComponent AEV_PS4NS = GetDataComponent(SpecialPropType.AEV_PS4NS, dataset);

            DataComponent nullComponent = new DataComponent();

            Func<DataComponent> component = () => {

                if (dataset.data == null) { return nullComponent; }

                var SpecialFileFormat = dataset.data.GetSpecialFileFormat();
                var Re4Version4 = dataset.data.GetIsRe4Version4();

                if (SpecialFileFormat == SpecialFileFormat.AEV)
                {
                    switch (Re4Version4)
                    {
                        case IsRe4Version4.UHD:
                        case IsRe4Version4.BIG_ENDIAN: return Default;
                        case IsRe4Version4.V2007PS2: return AEV_2007PS2;
                        case IsRe4Version4.PS4NS: return AEV_PS4NS;
                    }
                }
                else if (SpecialFileFormat == SpecialFileFormat.ITA)
                {
                    switch (Re4Version4)
                    {
                        case IsRe4Version4.UHD:
                        case IsRe4Version4.BIG_ENDIAN: return Default;
                        case IsRe4Version4.V2007PS2: return ITA_2007PS2;
                        case IsRe4Version4.PS4NS: return ITA_PS4NS;
                    }
                }

                return nullComponent;
            };

            PropertiesSet propertiesSet = new PropertiesSet(component, dataset);
            return propertiesSet;
        }

        private My_Special_DataContent data = null;

        public void DefineData(IsDataContent value)
        {
            data = value as My_Special_DataContent;
        }

        public void ClearData()
        {
            data = null;
        }

        private My_Special_Dataset()
        {
        }

        private static DataComponent GetDataComponent(SpecialPropType specialPropType, My_Special_Dataset dataset)
        {
            return Preprop_Special.GetDataComponent(specialPropType, () => dataset.data);
        }
    }

    public sealed class My_Special_DataContent(
        Action<Utf8ToWrite> defineNodeName, 
        My_Special_LineEntry my_Special_LineEntry,
        ExtraGroup extras,
        AdvancedProps_Special advancedProps, 
        bool isExtra, 
        Func<bool> IfEnableSnakeInBoxAddonFunc) : IsDataContent, IContentRequiredMethods<AdvancedProps_Special>
    {
        public void DefineNodeName(Utf8ToWrite text)
        {
            defineNodeName?.Invoke(text);
        }

        public Endianness GetEndianness() 
        {
            return my_Special_LineEntry.GetEndianness;
        }

        public My_Special_LineEntry Get_My_Special_LineEntry() 
        {
            return my_Special_LineEntry;
        }

        public IsRe4Version4 GetIsRe4Version4()
        {
            return my_Special_LineEntry.GetRe4Version4;
        }

        public SpecialFileFormat GetSpecialFileFormat() 
        {
            return my_Special_LineEntry.GetSpecialFileFormat;
        }

        public AdvancedProps_Special GetAdvancedProps()
        {
            return advancedProps;
        }

        public bool IsExtra()
        {
            return isExtra;
        }

        public bool IfEnableSnakeInBoxAddon()
        {
            return IfEnableSnakeInBoxAddonFunc();
        }

        public ushort InternalID()
        {
            return my_Special_LineEntry.InternalLineID;
        }

        public ExtraGroup Extras { get => extras; }

        public SpecialType GetSpecialType() => advancedProps.Adv_GetSpecialType(my_Special_LineEntry.InternalLineID);

        public RefInteractionType GetRefInteractionType() => advancedProps.Adv_GetRefInteractionType(my_Special_LineEntry.InternalLineID);
    }
}
