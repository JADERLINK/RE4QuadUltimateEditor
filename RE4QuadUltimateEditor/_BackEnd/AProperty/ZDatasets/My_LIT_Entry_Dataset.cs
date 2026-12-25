using AProperty.GeneratePreProp;
using Archives.Others;
using Archives.ZAttributes.SpecificProps;
using Archives.ZFiles;
using PropertyGrid.Drawers.Container;
using PropertyGrid.Drawers.Explicit;
using Re4QuadSRC.Enums;
using SimpleEndianBinaryIO;
using System;

namespace AProperty.ZDatasets
{
    public sealed class My_LIT_Entry_Dataset : IsDataset
    {
        public static PropertiesSet GetPropertiesSet()
        {
            My_LIT_Entry_Dataset dataset = new My_LIT_Entry_Dataset();

            DataComponent UHD_PS4NS_BIG = GetDataComponent(AttIsRe4Version3.UHD_PS4NS_BIG, dataset);
            DataComponent V2007PS2 = GetDataComponent(AttIsRe4Version3.V2007PS2, dataset);
            DataComponent nullComponent = new DataComponent();

            Func<DataComponent> component = () =>
            {
                if (dataset.data == null) {  return nullComponent; }

                var Re4Version3 = dataset.data.GetIsRe4Version3();

                return Re4Version3 switch
                {
                    IsRe4Version3.BIG_ENDIAN or IsRe4Version3.UHD_PS4NS => UHD_PS4NS_BIG,
                    IsRe4Version3.V2007PS2 => V2007PS2,
                    _ => nullComponent,
                };
            };

            PropertiesSet propertiesSet = new PropertiesSet(component, dataset);
            return propertiesSet;
        }

        private My_LIT_Entry_DataContent data = null;

        public void DefineData(IsDataContent value)
        {
            data = value as My_LIT_Entry_DataContent;
        }

        public void ClearData()
        {
            data = null;
        }

        private My_LIT_Entry_Dataset()
        {
        }

        private static DataComponent GetDataComponent(AttIsRe4Version3 isRe4Version3, My_LIT_Entry_Dataset dataset)
        {
            return Preprop_LIT_Entry.GetDataComponent(isRe4Version3, () => dataset.data);
        }
    }

    public sealed class My_LIT_Entry_DataContent(
        Action<Utf8ToWrite> defineNodeName,
        My_LIT_LightEntrys_LineEntry my_LIT_LightEntrys_LineEntry,
        AdvancedProps_LIT_LightEntrys advancedProps
        ) : IsDataContent, IContentRequiredMethods<AdvancedProps_LIT_LightEntrys>
    {
        public void DefineNodeName(Utf8ToWrite text)
        {
            defineNodeName?.Invoke(text);
        }

        public IsRe4Version3 GetIsRe4Version3()
        {
            return my_LIT_LightEntrys_LineEntry.GetRe4Version3;
        }

        public Endianness GetEndianness()
        {
            return my_LIT_LightEntrys_LineEntry.GetEndianness;
        }

        public My_LIT_LightEntrys_LineEntry GetMy_LIT_LightEntrys_LineStruct()
        {
            return my_LIT_LightEntrys_LineEntry;
        }

        public ushort InternalID()
        {
            return my_LIT_LightEntrys_LineEntry.InternalLineID;
        }

        public AdvancedProps_LIT_LightEntrys GetAdvancedProps()
        {
            return advancedProps;
        }
    }
}
