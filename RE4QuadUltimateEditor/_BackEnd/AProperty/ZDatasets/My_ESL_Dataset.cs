using AProperty.GeneratePreProp;
using Archives.Others;
using Archives.ZFiles;
using PropertyGrid.Drawers.Container;
using PropertyGrid.Drawers.Explicit;
using SimpleEndianBinaryIO;
using System;

namespace AProperty.ZDatasets
{
    public sealed class My_ESL_Dataset : IsDataset
    {
        public static PropertiesSet GetPropertiesSet()
        {
            My_ESL_Dataset dataset = new My_ESL_Dataset();

            DataComponent esl_Litle = GetDataComponent(dataset, Endianness.LittleEndian);
            DataComponent esl_Big = GetDataComponent(dataset, Endianness.BigEndian);
            DataComponent nullComponent = new DataComponent();

            Func<DataComponent> component = () =>
            {
                if (dataset.data == null) { return nullComponent; }

                Endianness endian = dataset.data.GetEndianness();
                return endian switch
                {
                    Endianness.BigEndian => esl_Big,
                    Endianness.LittleEndian => esl_Litle,
                    _ => nullComponent
                };
            };

            PropertiesSet propertiesSet = new PropertiesSet(component, dataset);
            return propertiesSet;
        }

        private My_ESL_Data_Content data = null;

        public void DefineData(IsDataContent value)
        {
            data = value as My_ESL_Data_Content;
        }

        public void ClearData()
        {
            data = null;
        }

        private My_ESL_Dataset()
        {
        }

        private static DataComponent GetDataComponent(My_ESL_Dataset dataset, Endianness endianness)
        {
            return Preprop_ESL.GetDataComponent(() => dataset.data, endianness);
        }
    }

    public sealed class My_ESL_Data_Content(
        Action<Utf8ToWrite> defineNodeName,
        My_ESL_LineEntry my_ESL_LineEntry
        ) : IsDataContent
    {
        public void DefineNodeName(Utf8ToWrite text)
        {
            defineNodeName?.Invoke(text);
        }

        public Endianness GetEndianness()
        {
            return my_ESL_LineEntry.GetEndianness;
        }

        public My_ESL_LineEntry GetMy_ESL_LineEntry()
        {
            return my_ESL_LineEntry;
        }

        public ushort InternalID()
        {
            return my_ESL_LineEntry.InternalLineID;
        }
    }
}
