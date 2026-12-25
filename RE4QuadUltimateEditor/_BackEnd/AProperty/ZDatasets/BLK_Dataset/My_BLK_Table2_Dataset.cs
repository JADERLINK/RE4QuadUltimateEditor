using AProperty.GeneratePreProp.Preprop_BLK;
using Archives.Others;
using Archives.ZAttributes.SpecificProps;
using Archives.ZFiles;
using PropertyGrid.Drawers.Container;
using PropertyGrid.Drawers.Explicit;
using Re4QuadSRC.Enums;
using SimpleEndianBinaryIO;
using System;

namespace AProperty.ZDatasets.BLK_Dataset
{
    public sealed class My_BLK_Table2_Dataset : IsDataset
    {
        public static PropertiesSet GetPropertiesSet()
        {
            My_BLK_Table2_Dataset dataset = new My_BLK_Table2_Dataset();

            DataComponent BLK_BIG_UHD = GetDataComponent(BLKVersion.UHD_BIG, dataset);
            DataComponent BLK_PS4NS = GetDataComponent(BLKVersion.PS4NS, dataset);

            DataComponent nullComponent = new DataComponent();

            Func<DataComponent> component = () => {

                if (dataset.data == null) { return nullComponent; }

                var Re4VersionBLK = dataset.data.GetIsRe4VersionBLK();

                return Re4VersionBLK switch
                {
                    IsRe4VersionBLK.BIG_ENDIAN or IsRe4VersionBLK.UHD => BLK_BIG_UHD,
                    IsRe4VersionBLK.PS4NS => BLK_PS4NS,
                    _ => nullComponent,
                };
            };

            PropertiesSet propertiesSet = new PropertiesSet(component, dataset);
            return propertiesSet;
        }

        private My_BLK_Table2_DataContent data = null;

        public void DefineData(IsDataContent value)
        {
            data = value as My_BLK_Table2_DataContent;
        }

        public void ClearData()
        {
            data = null;
        }

        private My_BLK_Table2_Dataset()
        {
        }

        private static DataComponent GetDataComponent(BLKVersion isBLKVersion, My_BLK_Table2_Dataset dataset)
        {
            return Preprop_BLK_Table2.GetDataComponent(isBLKVersion, () => dataset.data);
        }
    }

    public sealed class My_BLK_Table2_DataContent(
        Action<Utf8ToWrite> defineNodeName,
        My_BLK_Table2_LineEntry my_BLK_Table2_LineEntry,
        AdvancedProps_BLK_TABLE_2 advancedProps
        ) : IsDataContent, IContentRequiredMethods<AdvancedProps_BLK_TABLE_2>
    {
        public void DefineNodeName(Utf8ToWrite text)
        {
            defineNodeName?.Invoke(text);
        }

        public Endianness GetEndianness()
        {
            return my_BLK_Table2_LineEntry.GetEndianness;
        }

        public My_BLK_Table2_LineEntry GetMy_BLK_Table2_LineEntry()
        {
            return my_BLK_Table2_LineEntry;
        }

        public IsRe4VersionBLK GetIsRe4VersionBLK()
        {
            return my_BLK_Table2_LineEntry.GetRe4VersionBLK;
        }

        public ushort InternalID()
        {
            return my_BLK_Table2_LineEntry.InternalLineID;
        }

        public AdvancedProps_BLK_TABLE_2 GetAdvancedProps()
        {
            return advancedProps;
        }
    }
}
