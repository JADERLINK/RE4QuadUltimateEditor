using AProperty.GeneratePreProp.common;
using AProperty.ManageProp;
using AProperty.ZDatasets.CAM_Dataset;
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
    public static class Preprop_CAM_SUB_OBJECT
    {
        public static DataComponent GetDataComponent(Func<My_CAM_SUB_OBJECT_DataContent> GetData)
        {
            DataComponent dataComponent = PrepropUtils.InitDataComponent<AdvancedProps_CAM_SUB_PART, My_CAM_SUB_OBJECT_DataContent>(GetData, out var endian);

            dataComponent.Property.Add(CommonAdvancedProps.GetInternalLineIDCategory(() => GetData().InternalID()));

            GenProp_CAM_SUB_OBJECT gen = new();
            gen.MakeOnfsetID_Prop(GetData, dataComponent);
            gen.MakeTypedProp(GetData, dataComponent);


            Func<bool> with_moveObj = () => {
                var type = GetData().GetAdvancedProps().GetCamSubPartOnfsetID(GetData().InternalID());
                return type == CamSubPartOnfsetID.CamPos || type == CamSubPartOnfsetID.Target; 
            };
            Func<bool> without_moveObj = () => with_moveObj() == false;

            dataComponent.Property.Add(CommonAdvancedProps.Get_AdvancedOptions_Category_WithOut_OpenSetInAnyOffsetEditor(with_moveObj));
            dataComponent.Property.Add(CommonAdvancedProps.Get_AdvancedOptions_Category_Only_OpenMultiSelectEditor(without_moveObj));

            return dataComponent;
        }


        private class GenProp_CAM_SUB_OBJECT : BaseGenProp 
        {
            public void MakeTypedProp(Func<My_CAM_SUB_OBJECT_DataContent> GetData, DataComponent dataComponent)
            {
                ExplicitCollapsingHeader CatHeader = new ExplicitCollapsingHeader(() => LangText.Node_CAM_Sub_Objects);

                Dictionary<Type, Attribute> customAttrFloat = [];
                customAttrFloat.Add(typeof(DecNumberAttribute), new DecNumberAttribute());
                customAttrFloat.Add(typeof(UseUpdateMethodsAttribute), new UseUpdateMethodsAttribute(UpdateMethodsFlags.Update_OrbitCamera));

                Dictionary<Type, Attribute> customAttrShort = [];
                customAttrShort.Add(typeof(DecNumberAttribute), new DecNumberAttribute());

                Dictionary<Type, Attribute> customAttrVecW = [];
                customAttrVecW.Add(typeof(FieldDescriptionAttribute), new FieldDescriptionAttribute("Only In PS2"));

                Func<bool> isVisibleCamPos = () => GetData().GetAdvancedProps().GetCamSubPartOnfsetID(GetData().InternalID()) == CamSubPartOnfsetID.CamPos;
                Func<bool> isVisibleTarget = () => GetData().GetAdvancedProps().GetCamSubPartOnfsetID(GetData().InternalID()) == CamSubPartOnfsetID.Target;
                Func<bool> isVisibleRoll = () => GetData().GetAdvancedProps().GetCamSubPartOnfsetID(GetData().InternalID()) == CamSubPartOnfsetID.Roll;
                Func<bool> isVisibleFov = () => GetData().GetAdvancedProps().GetCamSubPartOnfsetID(GetData().InternalID()) == CamSubPartOnfsetID.Fov;
                Func<bool> isVisibleFrame = () => GetData().GetAdvancedProps().GetCamSubPartOnfsetID(GetData().InternalID()) == CamSubPartOnfsetID.Frame;

                Func<bool> isVisibleCamPosW = () => GetData().GetAdvancedProps().GetCamSubPartOnfsetID(GetData().InternalID()) == CamSubPartOnfsetID.CamPos && GetData().GetIsRe4Version4() == Re4QuadSRC.Enums.IsRe4Version4.V2007PS2;
                Func<bool> isVisibleTargetW = () => GetData().GetAdvancedProps().GetCamSubPartOnfsetID(GetData().InternalID()) == CamSubPartOnfsetID.Target && GetData().GetIsRe4Version4() == Re4QuadSRC.Enums.IsRe4Version4.V2007PS2;

                //-----
                MakeCustomPropWithMultSelect(dataComponent, CatHeader,
                    new FakeFieldInfo("Position_Vec_X", typeof(float), customAttrFloat),
                    () => GetData().GetAdvancedProps().ReturnPosX(GetData().InternalID()),
                    (value) => GetData().GetAdvancedProps().SetPosX(GetData().InternalID(), value),
                    new AdvWidget("##VEC_POS_X").DrawFloat, isVisibleCamPos
                    );

                //-----
                MakeCustomPropWithMultSelect(dataComponent, CatHeader,
                    new FakeFieldInfo("Position_Vec_Y", typeof(float), customAttrFloat),
                    () => GetData().GetAdvancedProps().ReturnPosY(GetData().InternalID()),
                    (value) => GetData().GetAdvancedProps().SetPosY(GetData().InternalID(), value),
                    new AdvWidget("##VEC_POS_Y").DrawFloat, isVisibleCamPos
                    );

                //-----
                MakeCustomPropWithMultSelect(dataComponent, CatHeader,
                    new FakeFieldInfo("Position_Vec_Z", typeof(float), customAttrFloat),
                    () => GetData().GetAdvancedProps().ReturnPosZ(GetData().InternalID()),
                    (value) => GetData().GetAdvancedProps().SetPosZ(GetData().InternalID(), value),
                    new AdvWidget("##VEC_POS_Z").DrawFloat, isVisibleCamPos
                    );

                //-----
                MakeCustomPropWithMultSelect(dataComponent, CatHeader,
                   new FakeFieldInfo("Position_Vec_W", typeof(uint), customAttrVecW),
                   () => GetData().GetAdvancedProps().ReturnPosW(GetData().InternalID()),
                   (value) => GetData().GetAdvancedProps().SetPosW(GetData().InternalID(), value),
                   new AdvWidget("##VEC_POS_W").DrawU32Hex, isVisibleCamPosW
                   );

                //-----
                MakeCustomPropWithMultSelect(dataComponent, CatHeader,
                    new FakeFieldInfo("Target_Vec_X", typeof(float), customAttrFloat),
                    () => GetData().GetAdvancedProps().ReturnTargetX(GetData().InternalID()),
                    (value) => GetData().GetAdvancedProps().SetTargetX(GetData().InternalID(), value),
                    new AdvWidget("##VEC_TARGET_X").DrawFloat, isVisibleTarget
                    );

                //-----
                MakeCustomPropWithMultSelect(dataComponent, CatHeader,
                    new FakeFieldInfo("Target_Vec_Y", typeof(float), customAttrFloat),
                    () => GetData().GetAdvancedProps().ReturnTargetY(GetData().InternalID()),
                    (value) => GetData().GetAdvancedProps().SetTargetY(GetData().InternalID(), value),
                    new AdvWidget("##VEC_TARGET_Y").DrawFloat, isVisibleTarget
                    );

                //-----
                MakeCustomPropWithMultSelect(dataComponent, CatHeader,
                    new FakeFieldInfo("Target_Vec_Z", typeof(float), customAttrFloat),
                    () => GetData().GetAdvancedProps().ReturnTargetZ(GetData().InternalID()),
                    (value) => GetData().GetAdvancedProps().SetTargetZ(GetData().InternalID(), value),
                    new AdvWidget("##VEC_TARGET_Z").DrawFloat, isVisibleTarget
                    );

                //-----
                MakeCustomPropWithMultSelect(dataComponent, CatHeader,
                   new FakeFieldInfo("Target_Vec_W", typeof(uint), customAttrVecW),
                   () => GetData().GetAdvancedProps().ReturnTargetW(GetData().InternalID()),
                   (value) => GetData().GetAdvancedProps().SetTargetW(GetData().InternalID(), value),
                   new AdvWidget("##VEC_TARGET_W").DrawU32Hex, isVisibleTargetW
                   );

                //-----
                MakeCustomPropWithMultSelect(dataComponent, CatHeader,
                    new FakeFieldInfo("Roll", typeof(float), customAttrFloat),
                    () => GetData().GetAdvancedProps().ReturnRoll(GetData().InternalID()),
                    (value) => GetData().GetAdvancedProps().SetRoll(GetData().InternalID(), value),
                    new AdvWidget("##ROLL").DrawFloat, isVisibleRoll
                    );

                //-----
                MakeCustomPropWithMultSelect(dataComponent, CatHeader,
                    new FakeFieldInfo("Fov", typeof(float), customAttrFloat),
                    () => GetData().GetAdvancedProps().ReturnFov(GetData().InternalID()),
                    (value) => GetData().GetAdvancedProps().SetFov(GetData().InternalID(), value),
                    new AdvWidget("##FOV").DrawFloat, isVisibleFov
                    );

                //-----
                MakeCustomPropWithMultSelect(dataComponent, CatHeader,
                    new FakeFieldInfo("Frame", typeof(short), customAttrShort),
                    () => GetData().GetAdvancedProps().ReturnFrame(GetData().InternalID()),
                    (value) => GetData().GetAdvancedProps().SetFrame(GetData().InternalID(), value),
                    new AdvWidget("##FRAME").DrawS16Dec, isVisibleFrame
                    );

                dataComponent.Property.Add(CatHeader);
            }

            public void MakeOnfsetID_Prop(Func<My_CAM_SUB_OBJECT_DataContent> GetData, DataComponent dataComponent) 
            {
                ExplicitCollapsingHeader CatHeader = new ExplicitCollapsingHeader(() => LangText.Prop_Category_CAM_SubPart_OnfsetID);

                Dictionary<Type, Attribute> customAttrUshort = [];
                customAttrUshort.Add(typeof(DecNumberAttribute), new DecNumberAttribute());

                //-----
                MakeCustomPropWithMultSelect(dataComponent, CatHeader,
                    new FakeFieldInfo("OnfsetID", typeof(ONFSETID), customAttrUshort),
                    () => (ushort)GetData().GetAdvancedProps().ReturnOnfsetID(GetData().InternalID()),
                    (value) => GetData().GetAdvancedProps().SetOnfsetID(GetData().InternalID(), value),
                    new AdvWidget("##OnfsetID").DrawU16Dec
                    );

                dataComponent.Property.Add(CatHeader);
            }

        }

    }
}
