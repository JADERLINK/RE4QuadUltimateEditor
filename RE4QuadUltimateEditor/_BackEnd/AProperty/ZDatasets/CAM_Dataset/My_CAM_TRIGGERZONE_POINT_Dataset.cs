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
    public sealed class My_CAM_TRIGGERZONE_POINT_Dataset : IsDataset
    {
        public static PropertiesSet GetPropertiesSet()
        {
            My_CAM_TRIGGERZONE_POINT_Dataset dataset = new My_CAM_TRIGGERZONE_POINT_Dataset();

            DataComponent CAM_TRIGGERZONE_POINT = GetDataComponent(dataset);
            DataComponent nullComponent = new DataComponent();

            Func<DataComponent> component = () => {
                if (dataset.data == null) { return nullComponent; }
                return CAM_TRIGGERZONE_POINT;
            };

            PropertiesSet propertiesSet = new PropertiesSet(component, dataset);
            return propertiesSet;
        }

        private My_CAM_TRIGGERZONE_POINT_DataContent data = null;

        public void DefineData(IsDataContent value)
        {
            data = value as My_CAM_TRIGGERZONE_POINT_DataContent;
        }

        public void ClearData()
        {
            data = null;
        }

        private My_CAM_TRIGGERZONE_POINT_Dataset()
        {
        }

        private static DataComponent GetDataComponent(My_CAM_TRIGGERZONE_POINT_Dataset dataset)
        {
            return Preprop_CAM_TRIGGERZONE_POINT.GetDataComponent(() => dataset.data);
        }
    }

    public sealed class My_CAM_TRIGGERZONE_POINT_DataContent(
        Action<Utf8ToWrite> defineNodeName, 
        IsRe4Version4 isRe4Version4,
        Endianness endianness,
        ushort internalID,
        AdvancedProps_CAM_TRIGGERZONE_POINT advancedProps
        ) : IsDataContent, IContentRequiredMethods<AdvancedProps_CAM_TRIGGERZONE_POINT>
    {
        public void DefineNodeName(Utf8ToWrite text)
        {
            defineNodeName?.Invoke(text);
        }

        public Endianness GetEndianness()
        {
            return endianness;
        }

        public IsRe4Version4 GetIsRe4Version4()
        {
            return isRe4Version4;
        }

        public ushort InternalID()
        {
            return internalID;
        }
        public AdvancedProps_CAM_TRIGGERZONE_POINT GetAdvancedProps()
        {
            return advancedProps;
        }
    }
}
