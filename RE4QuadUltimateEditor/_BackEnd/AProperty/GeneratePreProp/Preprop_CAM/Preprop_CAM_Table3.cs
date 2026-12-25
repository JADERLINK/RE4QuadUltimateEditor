using AProperty.GeneratePreProp.common;
using AProperty.ManageProp;
using AProperty.ZDatasets.CAM_Dataset;
using Archives.Others;
using Archives.ZAttributes;
using Archives.ZAttributes.NumberAttribute;
using Archives.ZAttributes.SpecificProps.CAM;
using Archives.ZFiles;
using Archives.ZStructs;
using PropertyGrid.Drawers.Explicit;
using PropertyGrid.Drawers.Widget;
using Re4QuadLangSRC;
using Re4QuadSRC;
using Re4QuadSRC.Enums;
using SimpleEndianTypes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace AProperty.GeneratePreProp.Preprop_CAM
{
    public static class Preprop_CAM_Table3
    {
        public static DataComponent GetDataComponent(IsCamTable3Version isVersion, Func<My_CAM_Table3_DataContent> GetData)
        {
            DataComponent dataComponent = PrepropUtils.InitDataComponent<AdvancedProps_CAM_Table3, My_CAM_Table3_DataContent>(GetData, out var endian);

            //---------

            var one = new OneGetBoxAndEndian<My_CAM_Table3_LineEntry, My_CAM_Table3_CameraData_LineStruct, My_CAM_Table3_DataContent>
                (() => GetData().GetMy_CAM_Table3_LineEntry(), endian, GetData);

            GenProperty_CAM_Table3 PP = new GenProperty_CAM_Table3(one);

            var one_FRAME = new OneGetBoxAndEndian<Box<My_CAM_Table3_Frame>, My_CAM_Table3_Frame, My_CAM_Table3_DataContent>
              (() => GetData().GetMy_CAM_Table3_LineEntry().Frame_Offset_Garbage_Data, endian, GetData);

            GenProperty_CAM_Table3_FRAME PP_FRAME = new GenProperty_CAM_Table3_FRAME(one_FRAME, isVersion == IsCamTable3Version.PS4NS);

            var one_UNION = new OneGetBoxAndEndian<Box<My_CAM_Table3_Union>, My_CAM_Table3_Union, My_CAM_Table3_DataContent>
              (() => GetData().GetMy_CAM_Table3_LineEntry().FloorRatio_Or_Target, endian, GetData);

            GenProperty_CAM_Table3_UNION PP_UNION = new GenProperty_CAM_Table3_UNION(one_UNION, isVersion == IsCamTable3Version.PS4NS);

            //---------------

            dataComponent.Property.Add(CommonAdvancedProps.GetInternalLineIDCategory(() => GetData().InternalID()));

            {
                int fullLen = isVersion == IsCamTable3Version.PS4NS ? ZFileConsts.LineArrayLength_CAM_TABLE_3_FULL_PS4NS : ZFileConsts.LineArrayLength_CAM_TABLE_3_FULL_UHD;

                string big = $"{LangText.Prop_LineArray_DisplayName} [Hex] (Byte[{fullLen:D1}]) {{Big Endian}}";
                string little_UHD = $"{LangText.Prop_LineArray_DisplayName} [Hex] (Byte[{fullLen:D1}]) {{Little Endian | UHD}}";
                string little_PS2 = $"{LangText.Prop_LineArray_DisplayName} [Hex] (Byte[{fullLen:D1}]) {{Little Endian | V2007/PS2}}";
                string little_PS4 = $"{LangText.Prop_LineArray_DisplayName} [Hex] (Byte[{fullLen:D1}]) {{Little Endian | PS4/NS}}";

                Func<ReadOnlySpan<char>> label = () =>
                {
                    var version = GetData().GetIsRe4Version4();
                    return version switch
                    {
                        IsRe4Version4.V2007PS2 => little_PS2,
                        IsRe4Version4.UHD => little_UHD,
                        IsRe4Version4.PS4NS => little_PS4,
                        IsRe4Version4.BIG_ENDIAN => big,
                        _ => string.Empty,
                    };
                };


                dataComponent.Property.Add(
                    PrepropUtils.GetAllBytesOfTheLineWithUpdateGL<AdvancedProps_CAM_Table3, My_CAM_Table3_DataContent>(
                        GetData, "##CAM_TABLE3_FULL_ARRAY", fullLen, label)
                );
            }

            ExplicitCollapsingHeader Main_Category = new ExplicitCollapsingHeader(() => LangText.Node_CAM_Table3);

            var cPreprops = PP.CPrepropsList.Values.Where(a => a.Property != null).OrderBy(a => a.Index);
            foreach (var item in cPreprops)
            {
                Main_Category.Children.Add(item.Property);
                dataComponent.MultiSelection.MultiAdd(item);
            }


            var cPreprops_FRAME = PP_FRAME.CPrepropsList.Values.Where(a => a.Property != null).OrderBy(a => a.Index);
            foreach (var item in cPreprops_FRAME)
            {
                Main_Category.Children.Add(item.Property);
                dataComponent.MultiSelection.MultiAdd(item);
            }

            var cPreprops_UNION = PP_UNION.CPrepropsList.Values.Where(a => a.Property != null).OrderBy(UnionOrderByFunc);
            foreach (var item in cPreprops_UNION)
            {
                Main_Category.Children.Add(item.Property);
                dataComponent.MultiSelection.MultiAdd(item);
            }

            dataComponent.Property.Add(Main_Category);

            new GenProp_CAM_Table3_ADV().MakeReferences(GetData, dataComponent);

            dataComponent.Property.Add(CommonAdvancedProps.GetFloatTypeCategory());
            dataComponent.Property.Add(CommonAdvancedProps.Get_AdvancedOptions_Category_WithOutMove());

            return dataComponent;
        }

        private static int UnionOrderByFunc(CPreprop<byte> a)
        {
            var def = a.ParentsAttributes.Where(b => b is Define_CAM_Table3_Union_ChoiceAttribute)?.FirstOrDefault() as Define_CAM_Table3_Union_ChoiceAttribute;
            def = a.FieldInfo.GetCustomAttribute<Define_CAM_Table3_Union_ChoiceAttribute>() ?? def;

            var choice = def?.Choice ?? (CAM_Table3_Union_ChoiceAttr)0xFF;

            return ((byte)choice * 10) + a.Index;
        }

    
        private class GenProp_CAM_Table3_ADV : BaseGenProp 
        {
            public void MakeReferences(Func<My_CAM_Table3_DataContent> GetData, DataComponent dataComponent)
            {
                ExplicitCollapsingHeader catHeader = new ExplicitCollapsingHeader(() => LangText.Prop_Category_ReferencesForTable3);

                Dictionary<Type, Attribute> customAttrDecAndUpdate = [];
                customAttrDecAndUpdate.Add(typeof(DecNumberAttribute), new DecNumberAttribute());
                customAttrDecAndUpdate.Add(typeof(UseUpdateMethodsAttribute), new UseUpdateMethodsAttribute(UpdateMethodsFlags.Update_OrbitCamera | UpdateMethodsFlags.Update_MoveObjSelection));

                // _CamPos_OnfsetID_
                Func<ushort> get1 = () => GetData().GetMy_CAM_Table3_LineEntry().CamPos_Arr_OnfsetID;
                Action<ushort> set1 = (val) =>GetData().GetMy_CAM_Table3_LineEntry().CamPos_Arr_OnfsetID = val;
                MakeCustomPropWithMultSelect(dataComponent, catHeader, 
                    new FakeFieldInfo("Camera_Position_OnfsetID__CAM_TABLE3", typeof(ONFSETID), customAttrDecAndUpdate),
                    get1, set1, new AdvWidget("##CamPos_Arr_OnfsetID").DrawU16Dec);

                // _Target_OnfsetID_
                Func<ushort> get2 = () => GetData().GetMy_CAM_Table3_LineEntry().Target_Arr_OnfsetID;
                Action<ushort> set2 = (val) => GetData().GetMy_CAM_Table3_LineEntry().Target_Arr_OnfsetID = val;
                MakeCustomPropWithMultSelect(dataComponent, catHeader,
                    new FakeFieldInfo("Target_OnfsetID__CAM_TABLE3", typeof(ONFSETID), customAttrDecAndUpdate),
                    get2, set2, new AdvWidget("##Target_Arr_OnfsetID").DrawU16Dec);
                
                // _Roll_OnfsetID_
                Func<ushort> get3 = () => GetData().GetMy_CAM_Table3_LineEntry().Roll_Arr_OnfsetID;
                Action<ushort> set3 = (val) => GetData().GetMy_CAM_Table3_LineEntry().Roll_Arr_OnfsetID = val;
                MakeCustomPropWithMultSelect(dataComponent, catHeader,
                    new FakeFieldInfo("Roll_OnfsetID__CAM_TABLE3", typeof(ONFSETID), customAttrDecAndUpdate),
                    get3, set3, new AdvWidget("##Roll_Arr_OnfsetID").DrawU16Dec);
                

                // _Fov_OnfsetID_
                Func<ushort> get4 = () => GetData().GetMy_CAM_Table3_LineEntry().Fov_Arr_OnfsetID;
                Action<ushort> set4 = (val) => GetData().GetMy_CAM_Table3_LineEntry().Fov_Arr_OnfsetID = val;
                MakeCustomPropWithMultSelect(dataComponent, catHeader,
                    new FakeFieldInfo("Fov_OnfsetID__CAM_TABLE3", typeof(ONFSETID), customAttrDecAndUpdate),
                    get4, set4, new AdvWidget("##Fov_Arr_OnfsetID").DrawU16Dec);
                
                // _Frame_OnfsetID_
                Func<ushort> get5 = () => GetData().GetMy_CAM_Table3_LineEntry().Frame_Arr_OnfsetID;
                Action<ushort> set5 = (val) => GetData().GetMy_CAM_Table3_LineEntry().Frame_Arr_OnfsetID = val;

                Func<bool> isVisible_Frame = () => {
                    byte CameraType = GetData().GetMy_CAM_Table3_LineEntry().Value.CameraType__CAM_Table_3;
                    return CameraType == 6 || CameraType == 7;
                };

                MakeCustomPropWithMultSelect(dataComponent, catHeader,
                    new FakeFieldInfo("Frame_OnfsetID__CAM_TABLE3", typeof(ONFSETID), customAttrDecAndUpdate),
                    get5, set5, new AdvWidget("##Frame_Arr_OnfsetID").DrawU16Dec, isVisible_Frame);
                
                dataComponent.Property.Add(catHeader);
            }

        }

        private unsafe class GenProperty_CAM_Table3 : GenerateProperty<My_CAM_Table3_LineEntry, My_CAM_Table3_CameraData_LineStruct, My_CAM_Table3_DataContent, byte>
        {
            public GenProperty_CAM_Table3(IGetBoxAndEndian<My_CAM_Table3_LineEntry, My_CAM_Table3_CameraData_LineStruct, My_CAM_Table3_DataContent> getBE) : base(getBE)
            {
                InitNewPropertys();
                MakeAdvancedProps();
            }

            protected override bool EnableToLoadFieldUsingCustomCondition(FieldInfo field, Attribute[] parentsAttributes)
            {
                return true;
            }

            protected override byte GetCategory(FieldInfo field, Attribute[] parentsAttributes)
            {
                return 0;
            }

            protected override Func<bool> GetIsReadOnlyFunc(FieldInfo field, Attribute[] parentsAttributes)
            {
                return base.GetIsReadOnlyFunc(field, parentsAttributes);
            }

            protected override Func<bool> GetIsVisibleFunc(FieldInfo field, Attribute[] parentsAttributes)
            {
                return base.GetIsVisibleFunc(field, parentsAttributes);
            }

            private void MakeAdvancedProps() 
            {
                var GetData = getBE.GetData;

                Func<bool> useBeside = () => 
                {
                    return GetData().GetMy_CAM_Table3_LineEntry().Value.CameraType__CAM_Table_3 == 0x08; //Beside
                };

                Dictionary<byte, Func<ReadOnlySpan<char>>> CAM_CameraAttributes_DIC = [];
                CAM_CameraAttributes_DIC.Add(0x01, () => useBeside() ? LangText.Bitflag_CAM_CameraAttributesBeside_1 : LangText.Bitflag_CAM_CameraAttributes_1);
                CAM_CameraAttributes_DIC.Add(0x02, () => useBeside() ? LangText.Bitflag_CAM_CameraAttributesBeside_2 : LangText.Bitflag_CAM_CameraAttributes_2);
                CAM_CameraAttributes_DIC.Add(0x04, () => useBeside() ? LangText.Bitflag_CAM_CameraAttributesBeside_3 : LangText.Bitflag_CAM_CameraAttributes_3);
                CAM_CameraAttributes_DIC.Add(0x08, () => useBeside() ? LangText.Bitflag_CAM_CameraAttributesBeside_4 : LangText.Bitflag_CAM_CameraAttributes_4);
                CAM_CameraAttributes_DIC.Add(0x10, () => useBeside() ? LangText.Bitflag_CAM_CameraAttributesBeside_5 : LangText.Bitflag_CAM_CameraAttributes_5);
                CAM_CameraAttributes_DIC.Add(0x20, () => useBeside() ? LangText.Bitflag_CAM_CameraAttributesBeside_6 : LangText.Bitflag_CAM_CameraAttributes_6);
                CAM_CameraAttributes_DIC.Add(0x40, () => useBeside() ? LangText.Bitflag_CAM_CameraAttributesBeside_7 : LangText.Bitflag_CAM_CameraAttributes_7);
                CAM_CameraAttributes_DIC.Add(0x80, () => useBeside() ? LangText.Bitflag_CAM_CameraAttributesBeside_8 : LangText.Bitflag_CAM_CameraAttributes_8);

                CommonAdvancedProps.CreateBitFlagFieldByteProperty("Attribute__CAM_Table_3", CPrepropsList, CAM_CameraAttributes_DIC);

                CommonAdvancedProps.CreateList_Field_For_Prop<byte, byte, ContainerForListBox<byte>>("CameraType__CAM_Table_3", GetDisplayNameEndWithList, CPrepropsList, () => ListBoxPropData.CAM_CameraType_List);
            }


        }

        private unsafe class GenProperty_CAM_Table3_FRAME : GenerateProperty<Box<My_CAM_Table3_Frame>, My_CAM_Table3_Frame, My_CAM_Table3_DataContent, byte>
        {
            private readonly bool IsPS4NS;

            public GenProperty_CAM_Table3_FRAME(IGetBoxAndEndian<Box<My_CAM_Table3_Frame>, My_CAM_Table3_Frame, My_CAM_Table3_DataContent> getBE, bool isPS4NS) : base(getBE)
            {
                InitNewPropertys();
                IsPS4NS = isPS4NS;
            }

            protected override bool EnableToLoadFieldUsingCustomCondition(FieldInfo field, Attribute[] parentsAttributes)
            {
                Define_CAM_Frame_RE4_VersionAttribute AttVersion = (Define_CAM_Frame_RE4_VersionAttribute)parentsAttributes?.Where(a => a is Define_CAM_Frame_RE4_VersionAttribute)?.LastOrDefault();

                AttVersion = field.GetCustomAttribute<Define_CAM_Frame_RE4_VersionAttribute>() ?? AttVersion;

                if (AttVersion == null)
                {
                    return true;
                }
                else if (AttVersion.FrameVersion == CAM_Frame_RE4_VersionAttr.PS4NS && IsPS4NS)
                {
                    return true;
                }
                else if (AttVersion.FrameVersion == CAM_Frame_RE4_VersionAttr.UHD && IsPS4NS == false)
                {
                    return true;
                }

                return false;
            }

            protected override byte GetCategory(FieldInfo field, Attribute[] parentsAttributes)
            {
                return 0;
            }

            protected override Func<bool> GetIsReadOnlyFunc(FieldInfo field, Attribute[] parentsAttributes)
            {
                return base.GetIsReadOnlyFunc(field, parentsAttributes);
            }

            protected override Func<bool> GetIsVisibleFunc(FieldInfo field, Attribute[] parentsAttributes)
            {
                return base.GetIsVisibleFunc(field, parentsAttributes);
            }

            protected override int ExtraIndexToGetOffsetsList()
            {
                return 0x10;
            }

        }

        private unsafe class GenProperty_CAM_Table3_UNION : GenerateProperty<Box<My_CAM_Table3_Union>, My_CAM_Table3_Union, My_CAM_Table3_DataContent, byte>
        {
            private readonly bool IsPS4NS;

            public GenProperty_CAM_Table3_UNION(IGetBoxAndEndian<Box<My_CAM_Table3_Union>, My_CAM_Table3_Union, My_CAM_Table3_DataContent> getBE, bool isPS4NS) : base(getBE)
            {
                InitNewPropertys();
                IsPS4NS = isPS4NS;
            }

            protected override bool EnableToLoadFieldUsingCustomCondition(FieldInfo field, Attribute[] parentsAttributes)
            {
                return true;
            }

            protected override byte GetCategory(FieldInfo field, Attribute[] parentsAttributes)
            {
                return 0;
            }

            protected override Func<bool> GetIsReadOnlyFunc(FieldInfo field, Attribute[] parentsAttributes)
            {
                return base.GetIsReadOnlyFunc(field, parentsAttributes);
            }

            protected override Func<bool> GetIsVisibleFunc(FieldInfo field, Attribute[] parentsAttributes)
            {
                Define_CAM_Table3_Union_ChoiceAttribute AttChoice = (Define_CAM_Table3_Union_ChoiceAttribute)parentsAttributes?.Where(a => a is Define_CAM_Table3_Union_ChoiceAttribute)?.LastOrDefault();

                AttChoice = field.GetCustomAttribute<Define_CAM_Table3_Union_ChoiceAttribute>() ?? AttChoice;

                var GetData = getBE.GetData;

                var getCamType = () => GetData().GetMy_CAM_Table3_LineEntry().Value.CameraType__CAM_Table_3;

                if (AttChoice == null)
                {
                    return FuncUtils.ReturnTrue;
                }
                else if (AttChoice.Choice == CAM_Table3_Union_ChoiceAttr.FloorRatio)
                {
                    return () => getCamType() == 0x08; //Beside
                }
                else if (AttChoice.Choice == CAM_Table3_Union_ChoiceAttr.UInt)
                {
                    return () => getCamType() < 0x08; // entre 0x00 e 0x07
                }
                else if (AttChoice.Choice == CAM_Table3_Union_ChoiceAttr.Target)
                {
                    return () => false; // verificar
                }
                else if (AttChoice.Choice == CAM_Table3_Union_ChoiceAttr.Dummy) 
                {
                    return () => getCamType() > 0x08; // maior que 0x08
                }

                return FuncUtils.ReturnFalse;
            }

            protected override int ExtraIndexToGetOffsetsList()
            {
                return IsPS4NS ? 0x18 : 0x14;
            }
        }
    }

    public enum IsCamTable3Version : byte 
    {
        UHD = 0, // UHD/BIG
        PS2 = 1, // PS2/V2007
        PS4NS = 2, // PS4/NS  
    }

}
