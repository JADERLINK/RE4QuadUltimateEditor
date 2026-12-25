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
    public static class Preprop_CAM_CAMERA_OBJECT
    {
        public static DataComponent GetDataComponent(Func<My_CAM_CAMERA_OBJECT_DataContent> GetData)
        {
            DataComponent dataComponent = PrepropUtils.InitDataComponent<AdvancedProps_CAM_OBJ, My_CAM_CAMERA_OBJECT_DataContent>(GetData, out var endian);

            dataComponent.Property.Add(CommonAdvancedProps.GetInternalLineIDCategory(() => GetData().InternalID()));

            GenProp_CAM_CAMERA_OBJECT gen = new(GetData, dataComponent);
            gen.MakeDisplayOnfsets();
            gen.MakeReferenceTable();
            gen.MakeEditProps();

            dataComponent.Property.Add(CommonAdvancedProps.Get_AdvancedOptions_Category_WithOut_OpenSetInAnyOffsetEditor());

            return dataComponent;
        }

        private class GenProp_CAM_CAMERA_OBJECT(Func<My_CAM_CAMERA_OBJECT_DataContent> GetData, DataComponent dataComponent) : BaseGenProp 
        {
            private readonly Func<My_CAM_CAMERA_OBJECT_DataContent> GetData = GetData;
            private readonly DataComponent dataComponent = dataComponent;

            public void MakeDisplayOnfsets()
            {
                ExplicitCollapsingHeader catHeader = new ExplicitCollapsingHeader(() => LangText.Prop_Category_CAM_Obj_OnfsetsIDs);

                Action <string, Func<ONFSETID?>, Func<bool>> generateProp = (string propName, Func<ONFSETID?> get, Func<bool> isVisible) => {
                    var ffi = new FakeFieldInfo(propName, typeof(string));
                    string lab = GetBaseDisplayNameForField(ffi) + ": O_";
                    Func<ReadOnlySpan<char>> ff_label = () =>
                    {
                        return (new TinyUtf16() + lab + get()).Text;
                    };

                    Func<ReadOnlySpan<char>> f_dec = GetDescriptionFunc(ffi);
                    DescriptionTooltip tooltip = new(ff_label, null, null, f_dec);
                    IProperty prop = new ExplicitText(ff_label, tooltip.SetTooltip, null, isVisible);
                    catHeader.Children.Add(prop);
                };

                generateProp("Camera_Position_OnfsetID", () => GetData().GetAdvancedProps().Get_CamPos_Arr_OnfsetID(GetData().InternalID()), null);
                generateProp("Target_OnfsetID", () => GetData().GetAdvancedProps().Get_Target_Arr_OnfsetID(GetData().InternalID()), null);
                generateProp("Roll_OnfsetID", () => GetData().GetAdvancedProps().Get_Roll_Arr_OnfsetID(GetData().InternalID()), null);
                generateProp("Fov_OnfsetID", () => GetData().GetAdvancedProps().Get_Fov_Arr_OnfsetID(GetData().InternalID()), null);
                generateProp("Frame_OnfsetID", () => GetData().GetAdvancedProps().Get_Frame_Arr_OnfsetID(GetData().InternalID()), () => GetData().GetAdvancedProps().Get_Is_Frame_Visible(GetData().InternalID()));

                dataComponent.Property.Add(catHeader);
            }

            public void MakeReferenceTable() 
            {
                Utf8ToWrite buffer = new Utf8ToWrite(8192);

                Dictionary<Type, Attribute> customAttrDecAndUpdate = [];
                customAttrDecAndUpdate.Add(typeof(DecNumberAttribute), new DecNumberAttribute());
                customAttrDecAndUpdate.Add(typeof(UseUpdateMethodsAttribute), new UseUpdateMethodsAttribute(UpdateMethodsFlags.Update_OrbitCamera | UpdateMethodsFlags.Update_MoveObjSelection));

                ExplicitCollapsingHeader catHeader = new ExplicitCollapsingHeader(() => LangText.Prop_Category_ReferenceForTable3);

                //-------
                Func<ushort> get1 = () => GetData().GetAdvancedProps().Return_CameraDataID(GetData().InternalID());
                Action<ushort> set1 = (val) => GetData().GetAdvancedProps().Set_CameraDataID(GetData().InternalID(), val);
                MakeCustomPropWithMultSelect(dataComponent, catHeader,
                    new FakeFieldInfo("CameraDataID__ReferenceForTable3", typeof(ushort), customAttrDecAndUpdate),
                    get1, set1, new AdvWidget("##CameraDataID").DrawU16Dec);

                //-------
                Func<INDEX?> get2 = () => GetData().GetAdvancedProps().Return_CameraDataID_EntryIndex(GetData().InternalID());
                Action<INDEX?> set2 = (val) => GetData().GetAdvancedProps().Set_CameraDataID_EntryIndex(GetData().InternalID(), val);
                MakeCustomPropWithMultSelect(dataComponent, catHeader,
                    new FakeFieldInfo("CameraDataID_EntryIndex__ReferenceForTable3", typeof(INDEX), customAttrDecAndUpdate),
                    get2, set2, new AdvWidget("##CameraDataID_EntryIndex").DrawNullableINDEX);

                //-------
                var labelTx2 = (Utf8ToWrite text) => GetData().GetAdvancedProps().ToLabelTable3Text(get1(), text);
                BasicTooltipUtf8 toolTipTx2 = new BasicTooltipUtf8(labelTx2, buffer);
                IProperty nodeTxt = new ExplicitTextUtf8(labelTx2, toolTipTx2.SetTooltip, null, null, 0, buffer);
                catHeader.Children.Add(nodeTxt);

                dataComponent.Property.Add(catHeader);
            }

            public void MakeEditProps() 
            {
                ExplicitCollapsingHeader catHeader = new ExplicitCollapsingHeader(() => LangText.Node_CAM_Camera_Objects);

                Dictionary<Type, Attribute> customAttrFloat = [];
                customAttrFloat.Add(typeof(DecNumberAttribute), new DecNumberAttribute());
                customAttrFloat.Add(typeof(UseUpdateMethodsAttribute), new UseUpdateMethodsAttribute(UpdateMethodsFlags.Update_OrbitCamera));
                
                Dictionary<Type, Attribute> customAttrShort = [];
                customAttrShort.Add(typeof(DecNumberAttribute), new DecNumberAttribute());

                Dictionary<Type, Attribute> customAttrVecW = [];
                customAttrVecW.Add(typeof(FieldDescriptionAttribute), new FieldDescriptionAttribute("Only In PS2"));

                Func<bool> isVisibleCamPos = () => GetData().GetAdvancedProps().IsValidCamPos(GetData().InternalID());
                Func<bool> isVisibleTarget = () => GetData().GetAdvancedProps().IsValidTarget(GetData().InternalID());
                Func<bool> isVisibleRoll = () => GetData().GetAdvancedProps().IsValidRoll(GetData().InternalID());
                Func<bool> isVisibleFov = () => GetData().GetAdvancedProps().IsValidFov(GetData().InternalID());
                Func<bool> isVisibleFrame = () => GetData().GetAdvancedProps().IsValidFrame(GetData().InternalID());

                Func<bool> isVisibleCamPosW = () => GetData().GetAdvancedProps().IsValidCamPos(GetData().InternalID()) && GetData().GetIsRe4Version4() == Re4QuadSRC.Enums.IsRe4Version4.V2007PS2;
                Func<bool> isVisibleTargetW = () => GetData().GetAdvancedProps().IsValidTarget(GetData().InternalID()) && GetData().GetIsRe4Version4() == Re4QuadSRC.Enums.IsRe4Version4.V2007PS2;

                Action<FakeFieldInfo, Func<Cam_Object_ErrorType>, Func<bool>> MakeErrorProp = (FakeFieldInfo ffi, Func<Cam_Object_ErrorType> WhatIsTheErrorFunc, Func<bool> isErrorVisible) =>
                {
                    Func<ReadOnlySpan<char>> f_dec = GetDescriptionFunc(ffi);

                    string lab = GetBaseDisplayNameForField(ffi) + ": ";
                    Func<ReadOnlySpan<char>> f_label = () =>
                    {
                        var WhatIsTheError = WhatIsTheErrorFunc();
                        string txt = WhatIsTheError switch
                        {
                            Cam_Object_ErrorType.InvalidInternalID => "InternalID",
                            Cam_Object_ErrorType.InvalidSharedID => "SharedID",
                            Cam_Object_ErrorType.InvalidIndex => "Index",
                            Cam_Object_ErrorType.InvalidOnfsetID => "OnfsetID",
                            Cam_Object_ErrorType.InvalidCameraDataID => "CameraDataID",
                            _ => string.Empty
                        };

                        return (new TinyUtf16() + lab + txt).Text;
                    };

                    DescriptionTooltip tooltip = new(f_label, null, null, f_dec);
                    IProperty prop = new ExplicitText(f_label, tooltip.SetTooltip, null, isErrorVisible);
                    catHeader.Children.Add(prop);


                };


                //-----
                MakeCustomPropWithMultSelect(dataComponent, catHeader,
                    new FakeFieldInfo("Position_Vec_X", typeof(float), customAttrFloat),
                    () => GetData().GetAdvancedProps().ReturnPosX(GetData().InternalID()),
                    (value) => GetData().GetAdvancedProps().SetPosX(GetData().InternalID(), value),
                    new AdvWidget("##VEC_POS_X").DrawFloat, isVisibleCamPos
                    );

                //-----
                MakeCustomPropWithMultSelect(dataComponent, catHeader,
                    new FakeFieldInfo("Position_Vec_Y", typeof(float), customAttrFloat),
                    () => GetData().GetAdvancedProps().ReturnPosY(GetData().InternalID()),
                    (value) => GetData().GetAdvancedProps().SetPosY(GetData().InternalID(), value),
                    new AdvWidget("##VEC_POS_Y").DrawFloat, isVisibleCamPos
                    );

                //-----
                MakeCustomPropWithMultSelect(dataComponent, catHeader,
                    new FakeFieldInfo("Position_Vec_Z", typeof(float), customAttrFloat),
                    () => GetData().GetAdvancedProps().ReturnPosZ(GetData().InternalID()),
                    (value) => GetData().GetAdvancedProps().SetPosZ(GetData().InternalID(), value),
                    new AdvWidget("##VEC_POS_Z").DrawFloat, isVisibleCamPos
                    );

                //-----
                MakeCustomPropWithMultSelect(dataComponent, catHeader,
                   new FakeFieldInfo("Position_Vec_W", typeof(uint), customAttrVecW),
                   () => GetData().GetAdvancedProps().ReturnPosW(GetData().InternalID()),
                   (value) => GetData().GetAdvancedProps().SetPosW(GetData().InternalID(), value),
                   new AdvWidget("##VEC_POS_W").DrawU32Hex, isVisibleCamPosW
                   );

                //-----
                MakeErrorProp(new FakeFieldInfo("Position_Vec_Invalid", typeof(string)),
                   () => GetData().GetAdvancedProps().WhatIsTheError_CamPos(GetData().InternalID()),
                   () => isVisibleCamPos() == false);




                //-----
                MakeCustomPropWithMultSelect(dataComponent, catHeader,
                    new FakeFieldInfo("Target_Vec_X", typeof(float), customAttrFloat),
                    () => GetData().GetAdvancedProps().ReturnTargetX(GetData().InternalID()),
                    (value) => GetData().GetAdvancedProps().SetTargetX(GetData().InternalID(), value),
                    new AdvWidget("##VEC_TARGET_X").DrawFloat, isVisibleTarget
                    );

                //-----
                MakeCustomPropWithMultSelect(dataComponent, catHeader,
                    new FakeFieldInfo("Target_Vec_Y", typeof(float), customAttrFloat),
                    () => GetData().GetAdvancedProps().ReturnTargetY(GetData().InternalID()),
                    (value) => GetData().GetAdvancedProps().SetTargetY(GetData().InternalID(), value),
                    new AdvWidget("##VEC_TARGET_Y").DrawFloat, isVisibleTarget
                    );

                //-----
                MakeCustomPropWithMultSelect(dataComponent, catHeader,
                    new FakeFieldInfo("Target_Vec_Z", typeof(float), customAttrFloat),
                    () => GetData().GetAdvancedProps().ReturnTargetZ(GetData().InternalID()),
                    (value) => GetData().GetAdvancedProps().SetTargetZ(GetData().InternalID(), value),
                    new AdvWidget("##VEC_TARGET_Z").DrawFloat, isVisibleTarget
                    );

                //-----
                MakeCustomPropWithMultSelect(dataComponent, catHeader,
                   new FakeFieldInfo("Target_Vec_W", typeof(uint), customAttrVecW),
                   () => GetData().GetAdvancedProps().ReturnTargetW(GetData().InternalID()),
                   (value) => GetData().GetAdvancedProps().SetTargetW(GetData().InternalID(), value),
                   new AdvWidget("##VEC_TARGET_W").DrawU32Hex, isVisibleTargetW
                   );

                //-----
                MakeErrorProp(new FakeFieldInfo("Target_Vec_Invalid", typeof(string)),
                   () => GetData().GetAdvancedProps().WhatIsTheError_Target(GetData().InternalID()),
                   () => isVisibleTarget() == false);



                //-----
                MakeCustomPropWithMultSelect(dataComponent, catHeader,
                    new FakeFieldInfo("Roll", typeof(float), customAttrFloat),
                    () => GetData().GetAdvancedProps().ReturnRoll(GetData().InternalID()),
                    (value) => GetData().GetAdvancedProps().SetRoll(GetData().InternalID(), value),
                    new AdvWidget("##ROLL").DrawFloat, isVisibleRoll
                    );

                //-----
                MakeErrorProp(new FakeFieldInfo("Roll_Invalid", typeof(string)),
                   () => GetData().GetAdvancedProps().WhatIsTheError_Roll(GetData().InternalID()),
                   () => isVisibleRoll() == false);



                //-----
                MakeCustomPropWithMultSelect(dataComponent, catHeader,
                    new FakeFieldInfo("Fov", typeof(float), customAttrFloat),
                    () => GetData().GetAdvancedProps().ReturnFov(GetData().InternalID()),
                    (value) => GetData().GetAdvancedProps().SetFov(GetData().InternalID(), value),
                    new AdvWidget("##FOV").DrawFloat, isVisibleFov
                    );

                //-----
                MakeErrorProp(new FakeFieldInfo("Fov_Invalid", typeof(string)),
                   () => GetData().GetAdvancedProps().WhatIsTheError_Fov(GetData().InternalID()),
                   () => isVisibleFov() == false);



                //-----
                MakeCustomPropWithMultSelect(dataComponent, catHeader,
                    new FakeFieldInfo("Frame", typeof(short), customAttrShort),
                    () => GetData().GetAdvancedProps().ReturnFrame(GetData().InternalID()),
                    (value) => GetData().GetAdvancedProps().SetFrame(GetData().InternalID(), value),
                    new AdvWidget("##FRAME").DrawS16Dec, isVisibleFrame
                    );

                //-----
                MakeErrorProp(new FakeFieldInfo("Frame_Invalid", typeof(string)),
                   () => GetData().GetAdvancedProps().WhatIsTheError_Frame(GetData().InternalID()),
                   () => isVisibleFrame() == false && GetData().GetAdvancedProps().Get_Is_Frame_Visible(GetData().InternalID()));


                dataComponent.Property.Add(catHeader);
            }

        }

    }
}
