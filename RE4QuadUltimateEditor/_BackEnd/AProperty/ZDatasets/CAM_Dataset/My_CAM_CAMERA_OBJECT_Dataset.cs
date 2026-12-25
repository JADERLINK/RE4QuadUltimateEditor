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
    public sealed class My_CAM_CAMERA_OBJECT_Dataset : IsDataset
    {
        public static PropertiesSet GetPropertiesSet()
        {
            My_CAM_CAMERA_OBJECT_Dataset dataset = new My_CAM_CAMERA_OBJECT_Dataset();

            DataComponent CAM_CAMERA_OBJECT = GetDataComponent(dataset);
            DataComponent nullComponent = new DataComponent();

            Func<DataComponent> component = () => {
                if (dataset.data == null) { return nullComponent; }
                return CAM_CAMERA_OBJECT;
            };

            PropertiesSet propertiesSet = new PropertiesSet(component, dataset);
            return propertiesSet;
        }

        private My_CAM_CAMERA_OBJECT_DataContent data = null;

        public void DefineData(IsDataContent value)
        {
            data = value as My_CAM_CAMERA_OBJECT_DataContent;
        }

        public void ClearData()
        {
            data = null;
        }

        private My_CAM_CAMERA_OBJECT_Dataset()
        {
        }

        private static DataComponent GetDataComponent(My_CAM_CAMERA_OBJECT_Dataset dataset)
        {
            return Preprop_CAM_CAMERA_OBJECT.GetDataComponent(() => dataset.data);
        }
    }

    public sealed class My_CAM_CAMERA_OBJECT_DataContent(
        Action<Utf8ToWrite> defineNodeName, 
        IsRe4Version4 isRe4Version4, 
        Endianness endianness,
        ushort internalID,
        AdvancedProps_CAM_OBJ advancedProps
        ) : IsDataContent, IContentRequiredMethods<AdvancedProps_CAM_OBJ>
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

        public AdvancedProps_CAM_OBJ GetAdvancedProps()
        {
            return advancedProps;
        }

    }
}
