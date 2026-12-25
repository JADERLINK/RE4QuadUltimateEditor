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
    public sealed class My_CAM_Table3_Dataset : IsDataset
    {
        public static PropertiesSet GetPropertiesSet()
        {
            My_CAM_Table3_Dataset dataset = new My_CAM_Table3_Dataset();

            DataComponent CAM_UHD = GetDataComponent(IsCamTable3Version.UHD, dataset);
            DataComponent CAM_PS2 = GetDataComponent(IsCamTable3Version.PS2, dataset);
            DataComponent CAM_PS4NS = GetDataComponent(IsCamTable3Version.PS4NS, dataset);

            DataComponent nullComponent = new DataComponent();

            Func<DataComponent> component = () => {

                if (dataset.data == null) { return nullComponent; }

                var Re4Version4 = dataset.data.GetIsRe4Version4();

                return Re4Version4 switch
                {
                    IsRe4Version4.BIG_ENDIAN or IsRe4Version4.UHD => CAM_UHD,
                    IsRe4Version4.V2007PS2 => CAM_PS2,
                    IsRe4Version4.PS4NS => CAM_PS4NS,
                    _ => nullComponent,
                };
            };

            PropertiesSet propertiesSet = new PropertiesSet(component, dataset);
            return propertiesSet;
        }

        private My_CAM_Table3_DataContent data = null;

        public void DefineData(IsDataContent value)
        {
            data = value as My_CAM_Table3_DataContent;
        }

        public void ClearData()
        {
            data = null;
        }

        private My_CAM_Table3_Dataset()
        {
        }

        private static DataComponent GetDataComponent(IsCamTable3Version isVersion, My_CAM_Table3_Dataset dataset)
        {
            return Preprop_CAM_Table3.GetDataComponent(isVersion, () => dataset.data);
        }
    }

    public sealed class My_CAM_Table3_DataContent(
        Action<Utf8ToWrite> defineNodeName,
        My_CAM_Table3_LineEntry my_CAM_Table3_LineEntry,
        AdvancedProps_CAM_Table3 advancedProps
        ) : IsDataContent, IContentRequiredMethods<AdvancedProps_CAM_Table3>
    {
        public void DefineNodeName(Utf8ToWrite text)
        {
            defineNodeName?.Invoke(text);
        }

        public Endianness GetEndianness()
        {
            return my_CAM_Table3_LineEntry.GetEndianness;
        }

        public My_CAM_Table3_LineEntry GetMy_CAM_Table3_LineEntry()
        {
            return my_CAM_Table3_LineEntry;
        }

        public IsRe4Version4 GetIsRe4Version4()
        {
            return my_CAM_Table3_LineEntry.GetRe4Version4;
        }

        public ushort InternalID()
        {
            return my_CAM_Table3_LineEntry.InternalLineID;
        }

        public AdvancedProps_CAM_Table3 GetAdvancedProps()
        {
            return advancedProps;
        }
    }
}
