using AProperty.GeneratePreProp.common;
using AProperty.ManageProp;
using AProperty.ZDatasets.CAM_Dataset;
using Archives.Others;
using Archives.ZAttributes;
using Archives.ZAttributes.NumberAttribute;
using Archives.ZFiles;
using PropertyGrid.Drawers.Explicit;
using PropertyGrid.Drawers.Widget;
using Re4QuadLangSRC;
using SimpleEndianTypes;
using System;
using System.Collections.Generic;

namespace AProperty.GeneratePreProp.Preprop_CAM
{
    public static class Preprop_CAM_TRIGGERZONE_POINT
    {
        public static DataComponent GetDataComponent(Func<My_CAM_TRIGGERZONE_POINT_DataContent> GetData)
        {
            DataComponent dataComponent = PrepropUtils.InitDataComponent<AdvancedProps_CAM_TRIGGERZONE_POINT, My_CAM_TRIGGERZONE_POINT_DataContent>(GetData, out var endian);

            dataComponent.Property.Add(CommonAdvancedProps.GetInternalLineIDCategory(() => GetData().InternalID()));

            GenProp_CAM_TRIGGERZONE_POINT gen = new();
            gen.MakeProps(GetData, dataComponent);

            dataComponent.Property.Add(CommonAdvancedProps.Get_AdvancedOptions_Category_WithOut_OpenSetInAnyOffsetEditor());

            return dataComponent;
        }

        private class GenProp_CAM_TRIGGERZONE_POINT : BaseGenProp 
        {
            public void MakeProps(Func<My_CAM_TRIGGERZONE_POINT_DataContent> GetData, DataComponent dataComponent) 
            {
                ExplicitCollapsingHeader CatHeader = new ExplicitCollapsingHeader(() => LangText.Node_CAM_TriggerZonePoints);

                Dictionary<Type, Attribute> customAttrDecAndUpdate = [];
                customAttrDecAndUpdate.Add(typeof(DecNumberAttribute), new DecNumberAttribute());
                customAttrDecAndUpdate.Add(typeof(UseUpdateMethodsAttribute), new UseUpdateMethodsAttribute(UpdateMethodsFlags.Update_OrbitCamera));

                //-----
                MakeCustomPropWithMultSelect(dataComponent, CatHeader,
                    new FakeFieldInfo("Point_Vec_X", typeof(float), customAttrDecAndUpdate),
                    () => GetData().GetAdvancedProps().ReturnX(GetData().InternalID()),
                    (value) => GetData().GetAdvancedProps().SetX(GetData().InternalID(), value),
                    new AdvWidget("##POINT_VEC_X").DrawFloat
                    );

                //-----
                MakeCustomPropWithMultSelect(dataComponent, CatHeader,
                    new FakeFieldInfo("Point_Vec_Y", typeof(float), customAttrDecAndUpdate),
                    () => GetData().GetAdvancedProps().ReturnY(GetData().InternalID()),
                    (value) => GetData().GetAdvancedProps().SetY(GetData().InternalID(), value),
                    new AdvWidget("##POINT_VEC_Y").DrawFloat
                    );

                //-----
                MakeCustomPropWithMultSelect(dataComponent, CatHeader,
                    new FakeFieldInfo("Point_Vec_Z", typeof(float), customAttrDecAndUpdate),
                    () => GetData().GetAdvancedProps().ReturnZ(GetData().InternalID()),
                    (value) => GetData().GetAdvancedProps().SetZ(GetData().InternalID(), value),
                    new AdvWidget("##POINT_VEC_Z").DrawFloat
                    );

                Dictionary<Type, Attribute> customAttr_Vertices_OnfsetID = [];
                customAttr_Vertices_OnfsetID.Add(typeof(DecNumberAttribute), new DecNumberAttribute());
                customAttr_Vertices_OnfsetID.Add(typeof(UseUpdateMethodsAttribute), new UseUpdateMethodsAttribute(UpdateMethodsFlags.Update_OrbitCamera | UpdateMethodsFlags.Update_MoveObjSelection));

                // Vertices_OnfsetID
                MakeCustomPropWithMultSelect(dataComponent, CatHeader,
                    new FakeFieldInfo("Vertices_OnfsetID__CAM_POINT", typeof(ONFSETID), customAttr_Vertices_OnfsetID),
                    () => (ushort)GetData().GetAdvancedProps().ReturnVerticesOnfSetID(GetData().InternalID()),
                    (value) => GetData().GetAdvancedProps().SetVerticesOnfSetID(GetData().InternalID(), value),
                    new AdvWidget("##CAM_POINT_VERTICES_ONFSETID").DrawU16Dec
                    );

                { //PointIndex
                    var ffi = new FakeFieldInfo("Vec_Point_Index__CAM_POINT", typeof(string));
                    string lab = GetBaseDisplayNameForField(ffi) + ": ";
                    Func<ReadOnlySpan<char>> ff_label = () => (new TinyUtf16() + lab + GetData().GetAdvancedProps().ReturnEntryIndex(GetData().InternalID())).Text;

                    Func<ReadOnlySpan<char>> f_dec = GetDescriptionFunc(ffi);
                    DescriptionTooltip tooltip = new(ff_label, null, null, f_dec);
                    IProperty prop = new ExplicitText(ff_label, tooltip.SetTooltip);
                    CatHeader.Children.Add(prop);
                }

                dataComponent.Property.Add(CatHeader);

            }
        
        }

    }
}
