using AProperty.GeneratePreProp.common;
using AProperty.ManageProp;
using AProperty.ZDatasets;
using Archives.ZAttributes.SpecificProps;
using Archives.ZAttributes.SpecificProps.LIT;
using Archives.ZFiles;
using Archives.ZStructs;
using PropertyGrid.Drawers.Explicit;
using PropertyGrid.Drawers.MultiSelect;
using PropertyGrid.Drawers.Widget;
using Re4QuadLangSRC;
using Re4QuadSRC;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace AProperty.GeneratePreProp
{
    public static class Preprop_LIT_Entry
    {
        public static DataComponent GetDataComponent(AttIsRe4Version3 isRe4Version3, Func<My_LIT_Entry_DataContent> GetData)
        {
            DataComponent dataComponent = PrepropUtils.InitDataComponent<AdvancedProps_LIT_LightEntrys, My_LIT_Entry_DataContent>(GetData, out var endian);

            var one = new OneGetBoxAndEndian<My_LIT_LightEntrys_LineEntry, My_LIT_LightEntrys_LineStruct, My_LIT_Entry_DataContent>
                (() => GetData().GetMy_LIT_LightEntrys_LineStruct(), endian, GetData);

            GenProperty_LIT_Entry PP = new GenProperty_LIT_Entry(one, isRe4Version3);

            //-----------

            dataComponent.Property.Add(CommonAdvancedProps.GetInternalLineIDWithOrderIdCategory(() => GetData().InternalID(), () => GetData().GetAdvancedProps().GetINDEX(GetData().InternalID())));

            int length = isRe4Version3 == AttIsRe4Version3.V2007PS2 ? ZFileConsts.LineArrayLength_LIT_LightEntrys_PS2 : ZFileConsts.LineArrayLength_LIT_LightEntrys_UHD;

            dataComponent.Property.Add(
                PrepropUtils.GetAllBytesOfTheLineWithUpdateGL<AdvancedProps_LIT_LightEntrys, My_LIT_Entry_DataContent>(
                    GetData, "##LIT_ENTRY_FULL_ARRAY", length,
                    Get_Final_Prop_LineArray_DisplayName.For_IsRe4Version3(() => GetData().GetIsRe4Version3(), length))
            );

            Make_editable_OrderCat(GetData, dataComponent);

            //-----------

            { //Light_Metadata
                ExplicitCollapsingHeader CollapsingHeader = new ExplicitCollapsingHeader(() => LangText.Prop_LIT_Entry_Light_Metadata);
                var cPreprops = PP.CPrepropsList.Values.Where(a => a.Property != null && a.Category == AttLitEntryCategory.Light_Metadata).OrderBy(a => a.Index);
                foreach (var item in cPreprops)
                {
                    CollapsingHeader.Children.Add(item.Property);
                    dataComponent.MultiSelection.MultiAdd(item);
                }
                dataComponent.Property.Add(CollapsingHeader);
            }

            { //Light_Definition
                ExplicitCollapsingHeader CollapsingHeader = new ExplicitCollapsingHeader(() => LangText.Prop_LIT_Entry_Light_Definition);
                var cPreprops = PP.CPrepropsList.Values.Where(a => a.Property != null && a.Category == AttLitEntryCategory.Light_Definition).OrderBy(a => a.Index);
                foreach (var item in cPreprops)
                {
                    CollapsingHeader.Children.Add(item.Property);
                    dataComponent.MultiSelection.MultiAdd(item);
                }
                dataComponent.Property.Add(CollapsingHeader);
            }

            { //Object_Settings
                ExplicitCollapsingHeader CollapsingHeader = new ExplicitCollapsingHeader(() => LangText.Prop_LIT_Entry_Object_Settings);
                var cPreprops = PP.CPrepropsList.Values.Where(a => a.Property != null && a.Category == AttLitEntryCategory.Object_Settings).OrderBy(a => a.Index);
                foreach (var item in cPreprops)
                {
                    CollapsingHeader.Children.Add(item.Property);
                    dataComponent.MultiSelection.MultiAdd(item);
                }
                dataComponent.Property.Add(CollapsingHeader);
            }

            { //Light_Parameter props
                ExplicitCollapsingHeader CollapsingHeader = new ExplicitCollapsingHeader(() => LangText.Prop_LIT_Entry_Light_Parameter);
                var cPreprops = PP.CPrepropsList.Values.Where(a => a.Property != null && a.Category == AttLitEntryCategory.Light_Parameter).OrderBy(a => a.Index);
                foreach (var item in cPreprops)
                {
                    CollapsingHeader.Children.Add(item.Property);
                }
                dataComponent.Property.Add(CollapsingHeader);
            }

            { //Light_Attribute props
                ExplicitCollapsingHeader CollapsingHeader = new ExplicitCollapsingHeader(() => LangText.Prop_LIT_Entry_Light_Attribute);
                var cPreprops = PP.CPrepropsList.Values.Where(a => a.Property != null && a.Category == AttLitEntryCategory.Light_Attribute).OrderBy(a => a.Index);
                foreach (var item in cPreprops)
                {
                    CollapsingHeader.Children.Add(item.Property);
                }
                dataComponent.Property.Add(CollapsingHeader);
            }

            { // para usar no multi selection
                var SpecificSubType_CPreprops = PP.CPrepropsList.Values.Where(a => a.Property != null && a.Category == AttLitEntryCategory.Light_Attribute || a.Category == AttLitEntryCategory.Light_Parameter).OrderBy(SpecificSubTypeOrderByFunc);
                foreach (var item in SpecificSubType_CPreprops)
                {
                    dataComponent.MultiSelection.MultiAdd(item);
                }
            }
            //-----------


            dataComponent.Property.Add(CommonAdvancedProps.GetFloatTypeCategory());
            dataComponent.Property.Add(CommonAdvancedProps.Get_AdvancedOptions_Category());

            return dataComponent;
        }

        private static string SpecificSubTypeOrderByFunc(CPreprop<AttLitEntryCategory> a)
        {
            var def1 = a.ParentsAttributes.Where(b => b is SubtypeParameterCatAttribute)?.LastOrDefault() as SubtypeParameterCatAttribute;
            def1 = a.FieldInfo.GetCustomAttribute<SubtypeParameterCatAttribute>() ?? def1;

            var def2 = a.ParentsAttributes.Where(b => b is SubtypeAttributeCatAttribute)?.LastOrDefault() as SubtypeAttributeCatAttribute;
            def2 = a.FieldInfo.GetCustomAttribute<SubtypeAttributeCatAttribute>() ?? def2;

            int type1 = (int)(def1?.SubType ?? LIT_Subtype_Parameter.Parameter_Unknown);
            int type2 = (int)(def2?.SubType ?? LIT_Subtype_Attribute.Attribute_Unknown);

            return $"{type1:D4}_{type2:D4}_{a.Index:D4}";
        }

        private static void Make_editable_OrderCat(Func<My_LIT_Entry_DataContent> GetData, DataComponent dataComponent)
        {
            Func<ushort> GetGroupID = () => { return GetData().GetAdvancedProps().Adv_ReturnGroupOrderID(GetData().InternalID()); };

            Action<ushort> SetGroupID = (ushort index) => { GetData().GetAdvancedProps().Adv_SetGroupOrderID(GetData().InternalID(), index); };

            Func<ReadOnlySpan<char>> f_label = () => LangText.Prop_LIT_EditableGroupOrderID_DisplayName;
            Func<ReadOnlySpan<char>> f_dec = () => LangText.Prop_LIT_EditableGroupOrderID_Description;
            BasicDescriptionTooltip tooltip = new BasicDescriptionTooltip(f_label, f_dec);

            AdvWidget advWidget = new AdvWidget("##PROP_LIT_EditableGroupID");
            IProperty field = new ValueProperty<ushort>(f_label, GetGroupID, SetGroupID, advWidget.DrawU16Dec, tooltip.SetTooltip);

            IProperty category = new ExplicitCollapsingHeader(() => LangText.Prop_LIT_Order_Category) { Children = [field] };
            dataComponent.Property.Add(category);

            string fieldId = "GenProp_LIT_EditableGroupID";
            IGetSetMethods methods = new GetSetMethods<ushort>(GetGroupID, SetGroupID);
            MultiSelectionInfo info = new MultiSelectionInfo(f_label, null, null, f_dec, typeof(ushort), 0);
            dataComponent.MultiSelection.IGetSetMethodsDic.Add(fieldId, methods);
            dataComponent.MultiSelection.InfoPropsDic.Add(fieldId, info);
        }


        private unsafe class GenProperty_LIT_Entry : GenerateProperty<My_LIT_LightEntrys_LineEntry, My_LIT_LightEntrys_LineStruct, My_LIT_Entry_DataContent, AttLitEntryCategory>
        {
            public Dictionary<string, FuncContainer<bool>> IsVisibleFuncs { get; } = [];

            private readonly AttIsRe4Version3 isRe4Version3;

            public GenProperty_LIT_Entry(IGetBoxAndEndian<My_LIT_LightEntrys_LineEntry, My_LIT_LightEntrys_LineStruct, My_LIT_Entry_DataContent> getBE, AttIsRe4Version3 isRe4Version3) : base(getBE)
            {
                this.isRe4Version3 = isRe4Version3;
                InitNewPropertys();
                DefineUseColor();

                DefineIsVisibleFuncs_ParameterCat();
                DefineIsVisibleFuncs_AttributeCat();

                MakeAdvancedProps();
            }

            protected override bool EnableToLoadFieldUsingCustomCondition(FieldInfo field, Attribute[] parentsAttributes)
            {
                LoadFieldIfEqualsAttIsRe4Version3Attribute versionAtt = (LoadFieldIfEqualsAttIsRe4Version3Attribute)parentsAttributes?.Where(a => a is LoadFieldIfEqualsAttIsRe4Version3Attribute)?.LastOrDefault();

                versionAtt = field.GetCustomAttribute<LoadFieldIfEqualsAttIsRe4Version3Attribute>() ?? versionAtt;

                if (versionAtt == null) { return true; }

                if (versionAtt.Version != isRe4Version3 && versionAtt.Version != AttIsRe4Version3.NONE)
                {
                    return false;
                }

                return true;
            }

            protected override AttLitEntryCategory GetCategory(FieldInfo field, Attribute[] parentsAttributes)
            {
                DefineLitEntryCategoryAttribute attr = (DefineLitEntryCategoryAttribute)parentsAttributes?.Where(a => a is DefineLitEntryCategoryAttribute)?.LastOrDefault();

                attr = field.GetCustomAttribute<DefineLitEntryCategoryAttribute>() ?? attr;

                if (attr!= null)
                {
                    return attr.Category;
                }

                return AttLitEntryCategory.None;
            }

            protected override Func<bool> GetIsReadOnlyFunc(FieldInfo field, Attribute[] parentsAttributes)
            {
                return base.GetIsReadOnlyFunc(field, parentsAttributes);
            }

            protected override Func<bool> GetIsVisibleFunc(FieldInfo field, Attribute[] parentsAttributes)
            {
                FuncContainer<bool> container = new FuncContainer<bool>(FuncUtils.ReturnTrue);
                IsVisibleFuncs[field.Name] = container;
                return container.CallFunc;
            }

            private void DefineUseColor()
            {
                Dictionary<int, (string RGB, string ALPHA)> colorDic = PrepropUtils.GetDicDefineUseColor(CPrepropsList);

                foreach (var item in colorDic)
                {
                    PrepropUtils.ProcessColorProps(item.Value.RGB, item.Value.ALPHA, CPrepropsList);
                }
            }

            #nullable enable
            private LIT_Subtype_Parameter Get_Subtype_Parameter(My_LIT_LightEntrys_LineEntry? lineEntry) 
            {
                if (lineEntry != null && lineEntry.Value.Metadata.Light_Type__LIT <= 7)
                {
                    return (LIT_Subtype_Parameter)lineEntry.Value.Metadata.Light_Type__LIT;
                }

                return LIT_Subtype_Parameter.Parameter_Unknown;
            }

            private LIT_Subtype_Attribute Get_Subtype_Attribute(My_LIT_LightEntrys_LineEntry? lineEntry)
            {
                if (lineEntry != null && lineEntry.Value.Metadata.Light_Attributes__LIT <= 7)
                {
                    return (LIT_Subtype_Attribute)lineEntry.Value.Metadata.Light_Attributes__LIT;
                }

                return LIT_Subtype_Attribute.Attribute_Unknown;
            }

#nullable disable

            private void DefineIsVisibleFuncs_ParameterCat() 
            {
                var GetBox = getBE.GetBox;

                //step1
                var SpecificSubType_With_SubtypeParameterCatAttribute = CPrepropsList.Values.Where(a => {
                    if (a.Category == AttLitEntryCategory.Light_Parameter)
                    {
                        var def = a.ParentsAttributes.Where(b => b is SubtypeParameterCatAttribute)?.LastOrDefault() as SubtypeParameterCatAttribute;
                        def = a.FieldInfo.GetCustomAttribute<SubtypeParameterCatAttribute>() ?? def;
                        return def != null;
                    }
                    return false;
                });

                foreach (var CProprop in SpecificSubType_With_SubtypeParameterCatAttribute)
                {
                    var def = CProprop.ParentsAttributes.Where(b => b is SubtypeParameterCatAttribute)?.LastOrDefault() as SubtypeParameterCatAttribute;
                    def = CProprop.FieldInfo.GetCustomAttribute<SubtypeParameterCatAttribute>() ?? def;

                    var AllowedType = def.SubType;

                    Func<bool> isVisible = () => {
                        return AllowedType == Get_Subtype_Parameter(GetBox());
                    };

                    if (IsVisibleFuncs.TryGetValue(CProprop.FieldName, out var container))
                    {
                        container.SetFunc(isVisible);
                    }
                }

                // step2
                var SpecificSubType_CPreprops = CPrepropsList.Values.Where(a => {
                    if (a.Category == AttLitEntryCategory.Light_Parameter)
                    {
                        var def = a.ParentsAttributes.Where(b => b is SubtypeParameterCatAttribute)?.LastOrDefault() as SubtypeParameterCatAttribute;
                        def = a.FieldInfo.GetCustomAttribute<SubtypeParameterCatAttribute>() ?? def;
                        if (def != null && def.SubType != LIT_Subtype_Parameter.Parameter_Unknown)
                        {
                            return true;
                        }
                    }
                    return false;
                }).OrderBy(a => a.Index);

                Dictionary<int, HashSet<LIT_Subtype_Parameter>> usedArea = new Dictionary<int, HashSet<LIT_Subtype_Parameter>>();
                for (int ik = 0; ik <= 7; ik++)
                {
                    LIT_Subtype_Parameter key = (LIT_Subtype_Parameter)ik;

                    var propsOfType = SpecificSubType_CPreprops.Where(a => {
                        var def = a.ParentsAttributes.Where(b => b is SubtypeParameterCatAttribute)?.LastOrDefault() as SubtypeParameterCatAttribute;
                        def = a.FieldInfo.GetCustomAttribute<SubtypeParameterCatAttribute>() ?? def;
                        if (def != null)
                        {
                            return def.SubType == key;
                        }
                        return false;
                    });

                    foreach (var prop in propsOfType)
                    {
                        for (int i = 0; i < prop.IndexList.Length; i++)
                        {
                            int index = prop.IndexList[i];
                            if (usedArea.ContainsKey(index) == false)
                            {
                                usedArea[index] = new HashSet<LIT_Subtype_Parameter>();
                            }
                            usedArea[index].Add(key);
                        }
                    }
                }

                // step3
                Dictionary<string, HashSet<LIT_Subtype_Parameter>> DefineSpecialTypeUndefinedToDisable = new Dictionary<string, HashSet<LIT_Subtype_Parameter>>();

                var SpecificSubType_With_DefineSpecialTypeUndefined = CPrepropsList.Values.Where(a => {

                    var def = a.ParentsAttributes.Where(b => b is SubtypeParameterCatAttribute)?.LastOrDefault() as SubtypeParameterCatAttribute;
                    def = a.FieldInfo.GetCustomAttribute<SubtypeParameterCatAttribute>() ?? def;
                    if (def != null && def.SubType == LIT_Subtype_Parameter.Parameter_Unknown)
                    {
                        return true;
                    }
                    return false;
                });

                foreach (var CProprop in SpecificSubType_With_DefineSpecialTypeUndefined)
                {
                    DefineSpecialTypeUndefinedToDisable[CProprop.FieldName] = new HashSet<LIT_Subtype_Parameter>();
                    var indexs = CProprop.IndexList;
                    foreach (var index in indexs)
                    {
                        if (usedArea.TryGetValue(index, out var hashSetSpecialType))
                        {
                            foreach (var item in hashSetSpecialType)
                            {
                                DefineSpecialTypeUndefinedToDisable[CProprop.FieldName].Add(item);
                            }

                        }
                    }
                }

                // step4
                foreach (var item in DefineSpecialTypeUndefinedToDisable)
                {
                    var usedsType = item.Value.ToArray();

                    Func<bool> isVisible = () => {
                        return usedsType.Contains(Get_Subtype_Parameter(GetBox())) == false;
                    };

                    if (IsVisibleFuncs.TryGetValue(item.Key, out var container))
                    {
                        container.SetFunc(isVisible);
                    }

                }

            }

            private void DefineIsVisibleFuncs_AttributeCat()
            {
                var GetBox = getBE.GetBox;

                //step1
                var SpecificSubType_With_SubtypeAttributeCatAttribute = CPrepropsList.Values.Where(a => {
                    if (a.Category == AttLitEntryCategory.Light_Attribute)
                    {
                        var def = a.ParentsAttributes.Where(b => b is SubtypeAttributeCatAttribute)?.LastOrDefault() as SubtypeAttributeCatAttribute;
                        def = a.FieldInfo.GetCustomAttribute<SubtypeAttributeCatAttribute>() ?? def;
                        return def != null;
                    }
                    return false;
                });

                foreach (var CProprop in SpecificSubType_With_SubtypeAttributeCatAttribute)
                {
                    var def = CProprop.ParentsAttributes.Where(b => b is SubtypeAttributeCatAttribute)?.LastOrDefault() as SubtypeAttributeCatAttribute;
                    def = CProprop.FieldInfo.GetCustomAttribute<SubtypeAttributeCatAttribute>() ?? def;

                    var AllowedType = def.SubType;

                    Func<bool> isVisible = () => {
                        return AllowedType == Get_Subtype_Attribute(GetBox());
                    };

                    if (IsVisibleFuncs.TryGetValue(CProprop.FieldName, out var container))
                    {
                        container.SetFunc(isVisible);
                    }
                }

                // step2
                var SpecificSubType_CPreprops = CPrepropsList.Values.Where(a => {
                    if (a.Category == AttLitEntryCategory.Light_Attribute)
                    {
                        var def = a.ParentsAttributes.Where(b => b is SubtypeAttributeCatAttribute)?.LastOrDefault() as SubtypeAttributeCatAttribute;
                        def = a.FieldInfo.GetCustomAttribute<SubtypeAttributeCatAttribute>() ?? def;
                        if (def != null && def.SubType != LIT_Subtype_Attribute.Attribute_Unknown)
                        {
                            return true;
                        }
                    }
                    return false;
                }).OrderBy(a => a.Index);

                Dictionary<int, HashSet<LIT_Subtype_Attribute>> usedArea = new Dictionary<int, HashSet<LIT_Subtype_Attribute>>();
                for (int ik = 0; ik <= 7; ik++)
                {
                    LIT_Subtype_Attribute key = (LIT_Subtype_Attribute)ik;

                    var propsOfType = SpecificSubType_CPreprops.Where(a => {
                        var def = a.ParentsAttributes.Where(b => b is SubtypeAttributeCatAttribute)?.LastOrDefault() as SubtypeAttributeCatAttribute;
                        def = a.FieldInfo.GetCustomAttribute<SubtypeAttributeCatAttribute>() ?? def;
                        if (def != null)
                        {
                            return def.SubType == key;
                        }
                        return false;
                    });

                    foreach (var prop in propsOfType)
                    {
                        for (int i = 0; i < prop.IndexList.Length; i++)
                        {
                            int index = prop.IndexList[i];
                            if (usedArea.ContainsKey(index) == false)
                            {
                                usedArea[index] = new HashSet<LIT_Subtype_Attribute>();
                            }
                            usedArea[index].Add(key);
                        }
                    }
                }

                // step3
                Dictionary<string, HashSet<LIT_Subtype_Attribute>> DefineSpecialTypeUndefinedToDisable = new Dictionary<string, HashSet<LIT_Subtype_Attribute>>();

                var SpecificSubType_With_DefineSpecialTypeUndefined = CPrepropsList.Values.Where(a => {

                    var def = a.ParentsAttributes.Where(b => b is SubtypeAttributeCatAttribute)?.LastOrDefault() as SubtypeAttributeCatAttribute;
                    def = a.FieldInfo.GetCustomAttribute<SubtypeAttributeCatAttribute>() ?? def;
                    if (def != null && def.SubType == LIT_Subtype_Attribute.Attribute_Unknown)
                    {
                        return true;
                    }
                    return false;
                });

                foreach (var CProprop in SpecificSubType_With_DefineSpecialTypeUndefined)
                {
                    DefineSpecialTypeUndefinedToDisable[CProprop.FieldName] = new HashSet<LIT_Subtype_Attribute>();
                    var indexs = CProprop.IndexList;
                    foreach (var index in indexs)
                    {
                        if (usedArea.TryGetValue(index, out var hashSetSpecialType))
                        {
                            foreach (var item in hashSetSpecialType)
                            {
                                DefineSpecialTypeUndefinedToDisable[CProprop.FieldName].Add(item);
                            }

                        }
                    }
                }

                // step4
                foreach (var item in DefineSpecialTypeUndefinedToDisable)
                {
                    var usedsType = item.Value.ToArray();

                    Func<bool> isVisible = () => {
                        return usedsType.Contains(Get_Subtype_Attribute(GetBox())) == false;
                    };

                    if (IsVisibleFuncs.TryGetValue(item.Key, out var container))
                    {
                        container.SetFunc(isVisible);
                    }

                }

            }

            private void MakeAdvancedProps()
            {
                CommonAdvancedProps.CreateList_Field_For_Prop<AttLitEntryCategory, byte, ContainerForListBox<byte>>("Light_Type__LIT", GetDisplayNameEndWithList, CPrepropsList, () => ListBoxPropData.LIT_Parameter_Type_List);
                CommonAdvancedProps.CreateList_Field_For_Prop<AttLitEntryCategory, byte, ContainerForListBox<byte>>("Light_Attributes__LIT", GetDisplayNameEndWithList, CPrepropsList, () => ListBoxPropData.LIT_Attribute_Type_List);
                CommonAdvancedProps.CreateList_Field_For_Prop<AttLitEntryCategory, byte, ContainerForListBox<byte>>("Parent__LIT", GetDisplayNameEndWithList, CPrepropsList, () => ListBoxPropData.LIT_ObjectSettingsParent_List);
                CommonAdvancedProps.CreateBitFlagFieldByteProperty("Light_Mask__LIT", CPrepropsList, BitflagPropData.LIT_LightMask_DIC);
                CommonAdvancedProps.CreateBitFlagFieldByteProperty("Attributes__LIT", CPrepropsList, BitflagPropData.LIT_ObjectSettingsAttributes_DIC);
            }
        }
    }
}
