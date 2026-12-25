using AProperty.GeneratePreProp.common;
using AProperty.ManageProp;
using AProperty.ZDatasets;
using Archives.ZAttributes.SpecificProps.Special;
using Archives.ZFiles;
using Archives.ZStructs;
using GuiControl.Controls;
using GuiControl.Controls.PopupPanel;
using PropertyGrid.Drawers.Explicit;
using PropertyGrid.Drawers.MultiSelect;
using PropertyGrid.Drawers.Widget;
using Re4QuadLangSRC;
using Re4QuadSRC;
using Re4QuadUtils;
using Re4QuadSRC.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace AProperty.GeneratePreProp
{

    public static class Preprop_Special
    {
        public static DataComponent GetDataComponent(SpecialPropType specialPropType, Func<My_Special_DataContent> GetData)
        {
            DataComponent dataComponent = PrepropUtils.InitDataComponent<AdvancedProps_Special, My_Special_DataContent>(GetData, out var endian);

            var one = new OneGetBoxAndEndian<My_Special_LineEntry, My_Special_LineStruct, My_Special_DataContent>
                (() => GetData().Get_My_Special_LineEntry(), endian, GetData);

            SpecialGenProperty PP = new SpecialGenProperty(one, specialPropType);

            //==

            Func<bool> disableOnIsExtra = () => GetData().IsExtra() == false;

            dataComponent.Property.Add(CommonAdvancedProps.GetInternalLineIDCategory(() => GetData().InternalID(), disableOnIsExtra));

            dataComponent.Property.Add(MakeGetAllBytesOfTheLine(specialPropType, GetData, disableOnIsExtra));

            //-----------
            {
                ExplicitCollapsingHeader SpecialType_Category = new ExplicitCollapsingHeader(() => LangText.Prop_Category_SpecialType, disableOnIsExtra);
                var SpecialType_CPreprops = PP.CPrepropsList.Values.Where(a => a.Property != null && a.Category == AttSpecialCategory.SpecialType).OrderBy(a => a.Index);
                foreach (var item in SpecialType_CPreprops)
                {
                    SpecialType_Category.Children.Add(item.Property);
                    dataComponent.MultiSelection.MultiAdd(item);
                }
                dataComponent.Property.Add(SpecialType_Category);
            }
            //-----------


            //-----------
            {
                ExplicitCollapsingHeader TriggerZone_Category = new ExplicitCollapsingHeader(() => LangText.Prop_Category_TriggerZone, disableOnIsExtra);
                var TriggerZone_CPreprops = PP.CPrepropsList.Values.Where(a => a.Property != null && a.Category == AttSpecialCategory.TriggerZone).OrderBy(a => a.Index);
                foreach (var item in TriggerZone_CPreprops)
                {
                    TriggerZone_Category.Children.Add(item.Property);
                    dataComponent.MultiSelection.MultiAdd(item);
                }
                dataComponent.Property.Add(TriggerZone_Category);
            }
            //-----------


            //-----------
            {
                ExplicitCollapsingHeader SpecialGeneral_Category = new ExplicitCollapsingHeader(() => LangText.Prop_Category_SpecialGeneral, disableOnIsExtra);
                var SpecialGeneral_CPreprops = PP.CPrepropsList.Values.Where(a => a.Property != null && a.Category == AttSpecialCategory.SpecialGeneral).OrderBy(a => a.Index);
                foreach (var item in SpecialGeneral_CPreprops)
                {
                    SpecialGeneral_Category.Children.Add(item.Property);
                    dataComponent.MultiSelection.MultiAdd(item);
                }
                dataComponent.Property.Add(SpecialGeneral_Category);
            }
            //-----------


            //----------- SnakeInBoxAddon
            {
                Func<bool> IsVisibleSnakeInBoxAddon = () => GetData().IfEnableSnakeInBoxAddon();
                ExplicitCollapsingHeader SnakeSpawnAddon_Category = new ExplicitCollapsingHeader(() => LangText.Prop_Category_SnakeInBoxAddon, IsVisibleSnakeInBoxAddon);
                var SnakeSpawnAddon_CPreprops = PP.CPrepropsList.Values.Where(a => a.Property != null && a.Category == AttSpecialCategory.SnakeSpawnAddon).OrderBy(a => a.Index);
                foreach (var item in SnakeSpawnAddon_CPreprops)
                {
                    SnakeSpawnAddon_Category.Children.Add(item.Property);
                }
                dataComponent.Property.Add(SnakeSpawnAddon_Category);

                // para usar no multi selection
                var mSnakeSpawnAddon_CPreprops = PP.CPrepropsList.Values.Where(a => a.Property != null && a.Category == AttSpecialCategory.SnakeSpawnAddon);
                foreach (var item in mSnakeSpawnAddon_CPreprops)
                {
                    dataComponent.MultiSelection.MultiAdd(item);
                }
            }
            //-----------


            //-----------
            { // Props
                Func<ReadOnlySpan<char>> SpecificSubTypeLabel = () => {
                    var type = GetData()?.GetSpecialType() ?? SpecialType.UnspecifiedType;
                    if (ListBoxPropData.SpecialType_List?.Dic?.TryGetValue(type, out string label) ?? false)
                    {
                        return label;
                    }
                    return LangText.SpecialTypeUnspecifiedType;
                };


                ExplicitCollapsingHeader SpecificSubType_Category = new ExplicitCollapsingHeader(SpecificSubTypeLabel);
                var SpecificSubType_CPreprops = PP.CPrepropsList.Values.Where(a => a.Property != null && a.Category == AttSpecialCategory.SpecificSubType).OrderBy(a => a.Index);
                foreach (var item in SpecificSubType_CPreprops)
                {
                    SpecificSubType_Category.Children.Add(item.Property);
                }
                dataComponent.Property.Add(SpecificSubType_Category);
            }

            { // para usar no multi selection
                var SpecificSubType_CPreprops = PP.CPrepropsList.Values.Where(a => a.Property != null && a.Category == AttSpecialCategory.SpecificSubType).OrderBy(SpecificSubTypeOrderByFunc);
                foreach (var item in SpecificSubType_CPreprops)
                {
                    dataComponent.MultiSelection.MultiAdd(item);
                }
            }
            //-----------

            dataComponent.Property.Add(CommonAdvancedProps.GetFloatTypeCategory());

            dataComponent.Property.Add(CommonAdvancedProps.Get_AdvancedOptions_Category_ForExtraSpecial(() => GetData().IsExtra()));
            dataComponent.Property.Add(CommonAdvancedProps.Get_AdvancedOptions_Category(() => GetData().IsExtra() == false));

            return dataComponent;
        }

        private static string SpecificSubTypeOrderByFunc(CPreprop<AttSpecialCategory> a) 
        {
            
            var def = a.ParentsAttributes.Where(b => b is DefineSpecialTypeSubCategoryAttribute)?.FirstOrDefault() as DefineSpecialTypeSubCategoryAttribute;
            def = a.FieldInfo.GetCustomAttribute<DefineSpecialTypeSubCategoryAttribute>() ?? def;

            string SpecialType = def?.AllowedTypes?.OrderBy(a => a).FirstOrDefault().ToString() ?? "";

            return $"{SpecialType}_{a.Index:D4}";
        }

        private static IProperty MakeGetAllBytesOfTheLine(
            SpecialPropType specialPropType, 
            Func<My_Special_DataContent> GetData, 
            Func<bool> disableOnIsExtra) 
        {

            Func<Span<byte>, int> getter = (Span<byte> fillMe) => GetData().GetAdvancedProps().Adv_ReturnLineHasFillMe(GetData().InternalID(), fillMe);
            Action<ReadOnlySpan<byte>> setter = (value) =>
            {
                GetData().GetAdvancedProps().Adv_SetLine(GetData().InternalID(), value);
                /*GetData().Extras.UpdateExtraNodes(
                    GetData().InternalID(),
                    GetData().GetSpecialType(),
                    GetData().GetSpecialFileFormat()
                    ); essa função esta sendo executada dentro da função acima*/
                Viewport3D.UpdateSceneGL();
                ViewportPanel.To_Want_Update_MoveObjSelection();
                ViewportPanel.To_Want_Update_OrbitCamera();
            };


            int length = specialPropType switch
            {
                SpecialPropType.Default => ZFileConsts.LineArrayLength_SPECIAL_UHD_ALL,
                SpecialPropType.ITA_2007PS2 => ZFileConsts.LineArrayLength_SPECIAL_ITA_2007PS2,
                SpecialPropType.AEV_2007PS2 => ZFileConsts.LineArrayLength_SPECIAL_AEV_2007PS2,
                SpecialPropType.ITA_PS4NS => ZFileConsts.LineArrayLength_SPECIAL_ITA_PS4NS,
                SpecialPropType.AEV_PS4NS => ZFileConsts.LineArrayLength_SPECIAL_AEV_PS4NS,
                _ => 0,
            };

            string big_AEV = $"{LangText.Prop_LineArray_DisplayName} [Hex] (Byte[{length:D1}]) {{Big Endian}} |EAV|";
            string big_ITA = $"{LangText.Prop_LineArray_DisplayName} [Hex] (Byte[{length:D1}]) {{Big Endian}} |ITA|";

            string little_UHD_AEV = $"{LangText.Prop_LineArray_DisplayName} [Hex] (Byte[{length:D1}]) {{Little Endian | UHD}} |EAV|";
            string little_UHD_ITA = $"{LangText.Prop_LineArray_DisplayName} [Hex] (Byte[{length:D1}]) {{Little Endian | UHD}} |ITA|";

            string little_PS2_AEV = $"{LangText.Prop_LineArray_DisplayName} [Hex] (Byte[{length:D1}]) {{Little Endian | V2007/PS2}} |EAV|";
            string little_PS2_ITA = $"{LangText.Prop_LineArray_DisplayName} [Hex] (Byte[{length:D1}]) {{Little Endian | V2007/PS2}} |ITA|";


            string little_PS4_AEV = $"{LangText.Prop_LineArray_DisplayName} [Hex] (Byte[{length:D1}]) {{Little Endian | PS4/NS}} |EAV|";
            string little_PS4_ITA = $"{LangText.Prop_LineArray_DisplayName} [Hex] (Byte[{length:D1}]) {{Little Endian | PS4/NS}} |ITA|";

            Func<ReadOnlySpan<char>> label = () =>
            {
                var version = GetData().GetIsRe4Version4();
                var specialType = GetData().GetSpecialFileFormat();

                return specialType switch
                {
                    SpecialFileFormat.AEV => version switch
                    {
                        IsRe4Version4.V2007PS2 => little_PS2_AEV,
                        IsRe4Version4.UHD => little_UHD_AEV,
                        IsRe4Version4.PS4NS => little_PS4_AEV,
                        IsRe4Version4.BIG_ENDIAN => big_AEV,
                        _ => string.Empty,
                    },
                    SpecialFileFormat.ITA => version switch
                    {
                        IsRe4Version4.V2007PS2 => little_PS2_ITA,
                        IsRe4Version4.UHD => little_UHD_ITA,
                        IsRe4Version4.PS4NS => little_PS4_ITA,
                        IsRe4Version4.BIG_ENDIAN => big_ITA,
                        _ => string.Empty,
                    },
                    _ => string.Empty,
                };
            };

            return CommonAdvancedProps.GetAllBytesOfTheLineExx("##SPECIAL_FULL_ARRAY", length, label, getter, setter, disableOnIsExtra);
        }


        private unsafe class SpecialGenProperty : GenerateProperty<My_Special_LineEntry, My_Special_LineStruct, My_Special_DataContent, AttSpecialCategory>
        {
            public Dictionary<string, FuncContainer<bool>> IsVisibleFuncs { get; } = [];

            private readonly SpecialPropType specialPropType;

            public SpecialGenProperty(IGetBoxAndEndian<My_Special_LineEntry, My_Special_LineStruct, My_Special_DataContent> getBE, SpecialPropType specialPropType) : base(getBE) 
            { 
                this.specialPropType = specialPropType; 
                InitNewPropertys(); 
                MakeAdvancedProps();
                DefineIsVisibleFuncs();
                AdditionalAnotherIsVisibleFuncs();
                DefineIsVisibleSnakeInBoxAddon();
            }

            protected override bool EnableToLoadFieldUsingCustomCondition(FieldInfo field, Attribute[] parentsAttributes)
            {
                var Ignore_In_Special_V2007PS2_AEV = field.GetCustomAttribute<Ignore_In_Special_V2007PS2_AEVAttribute>();
                if (Ignore_In_Special_V2007PS2_AEV != null && specialPropType == SpecialPropType.AEV_2007PS2)
                {
                    return false;
                }

                LoadFieldIfEqualsSpecialRe4VersionAttribute spVersion = (LoadFieldIfEqualsSpecialRe4VersionAttribute)parentsAttributes?.Where(a => a is LoadFieldIfEqualsSpecialRe4VersionAttribute)?.FirstOrDefault();

                spVersion = field.GetCustomAttribute<LoadFieldIfEqualsSpecialRe4VersionAttribute>() ?? spVersion;
                
                if (spVersion == null)
                {
                    return true; // as que não tem isso pode colocar
                }
                else if (spVersion.Version == AttSpecialRe4Version.UHD_BIG && specialPropType == SpecialPropType.Default)
                {
                    return true;
                }
                else if (spVersion.Version == AttSpecialRe4Version.UHD_BIG_V2007PS2
                     && (specialPropType == SpecialPropType.AEV_2007PS2 || specialPropType == SpecialPropType.ITA_2007PS2 || specialPropType == SpecialPropType.Default))
                {
                    return true;
                }
                else if (spVersion.Version == AttSpecialRe4Version.PS4NS && specialPropType == SpecialPropType.AEV_PS4NS && spVersion.FileType == AttSpecialFileType.ONLY_AEV)
                {
                    return true;
                }
                else if (spVersion.Version == AttSpecialRe4Version.PS4NS && specialPropType == SpecialPropType.ITA_PS4NS && spVersion.FileType == AttSpecialFileType.ONLY_ITA)
                {
                    return true;
                }
                else if (spVersion.Version == AttSpecialRe4Version.PS4NS && (specialPropType == SpecialPropType.AEV_PS4NS || specialPropType == SpecialPropType.ITA_PS4NS) && spVersion.FileType == AttSpecialFileType.ALL)
                {
                    return true;
                }
                else if (spVersion.Version == AttSpecialRe4Version.V2007PS2 && specialPropType == SpecialPropType.AEV_2007PS2 && spVersion.FileType == AttSpecialFileType.ONLY_AEV)
                {
                    return true;
                }
                else if (spVersion.Version == AttSpecialRe4Version.V2007PS2 && specialPropType == SpecialPropType.ITA_2007PS2 && spVersion.FileType == AttSpecialFileType.ONLY_ITA)
                {
                    return true;
                }
                else if (spVersion.Version == AttSpecialRe4Version.V2007PS2 && (specialPropType == SpecialPropType.AEV_2007PS2 || specialPropType == SpecialPropType.ITA_2007PS2) && spVersion.FileType == AttSpecialFileType.ALL)
                {
                    return true;
                }
         
                return false;
            }

            protected override AttSpecialCategory GetCategory(FieldInfo field, Attribute[] parentsAttributes)
            {
                DefineSpecialCategoryAttribute category = (DefineSpecialCategoryAttribute)parentsAttributes?.Where(a => a is DefineSpecialCategoryAttribute)?.LastOrDefault();

                category = field.GetCustomAttribute<DefineSpecialCategoryAttribute>() ?? category;

                if (category != null)
                {
                    return category.SpecialCategory;
                }

                return AttSpecialCategory.NONE;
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

            private void MakeAdvancedProps()
            {
                CommonAdvancedProps.CreateTriggerZone_Category_Tag_List_Field(GetDisplayNameEndWithList, CPrepropsList);
                CommonAdvancedProps.CreateList_Field_For_Prop<AttSpecialCategory, byte, ContainerForListBox<byte>>("Message_Color", GetDisplayNameEndWithList, CPrepropsList, () => ListBoxPropData.Special_MessageColor_List);
                CommonAdvancedProps.CreateList_Field_For_Prop<AttSpecialCategory, byte, ContainerForListBox<byte>>("Item_Aura_Type", GetDisplayNameEndWithList, CPrepropsList, () => ListBoxPropData.Special_ItemAuraType_List);
                CommonAdvancedProps.CreateList_Field_For_Prop_With_Button<AttSpecialCategory, byte, ContainerForListBox<byte>>("Prompt_Message", GetDisplayNameEndWithList, CPrepropsList, () => ListBoxPropData.Special_PromptMessage_List, MakeOnClickAction);

                CommonAdvancedProps.CreateBitFlagFieldByteProperty("Hit_Type", CPrepropsList, BitflagPropData.SPECIAL_Hit_Type_DIC);
                CommonAdvancedProps.CreateBitFlagFieldByteProperty("Trigger_Type", CPrepropsList, BitflagPropData.SPECIAL_Trigger_Type_DIC);
                CommonAdvancedProps.CreateBitFlagFieldByteProperty("Target_Type", CPrepropsList, BitflagPropData.SPECIAL_Target_Type_DIC);
                CommonAdvancedProps.CreateBitFlagFieldByteProperty("PositionSetFlag_UnkQL", CPrepropsList, BitflagPropData.SPECIAL_PositionSetFlag_DIC);
                CommonAdvancedProps.CreateBitFlagFieldByteProperty("ItemObjectFlag_UnkQR", CPrepropsList, BitflagPropData.SPECIAL_ItemObjectFlag_DIC);

                CommonAdvancedProps.CreateList_Field_For_Prop<AttSpecialCategory, byte, ContainerForListBox<byte>>("Damage_Type", GetDisplayNameEndWithList, CPrepropsList, () => ListBoxPropData.SPECIAL_Damage_Type_List);
                CommonAdvancedProps.CreateBitFlagFieldByteProperty("Damage_Flags", CPrepropsList, BitflagPropData.SPECIAL_Damage_Flags_DIC);

                var GetData = getBE.GetData;

                { //Special_Type_ID.Adv
                    string propName = "Special_Type_ID";
                    string newNameAdv = "Special_Type_ID.Adv";
                    string newNameList = "Special_Type_ID.List";
                    CPrepropsList.TryGetValue(propName, out var Special_Type_ID);
                    if (Special_Type_ID?.Preprop is Preprop<byte> preprop)
                    {
                        Func<ReadOnlySpan<char>> labelForList = GetDisplayNameEndWithList(Special_Type_ID.FieldInfo);
                        DescriptionTooltip descriptionTooltip = new DescriptionTooltip(preprop.label, preprop.offsetDesc, preprop.pathTag, preprop.description);
                        DescriptionTooltip descriptionTooltipForList = new DescriptionTooltip(labelForList, preprop.offsetDesc, preprop.pathTag, preprop.description);

                        Func<byte> get = () => GetData().GetAdvancedProps().Adv_ReturnSpecialType(GetData().InternalID());
                        Action<byte> set = (value) => {
                            GetData().GetAdvancedProps().Adv_SetSpecialType(GetData().InternalID(), value);
                            /*GetData().Extras.UpdateExtraNodes(
                                GetData().InternalID(),
                                GetData().GetSpecialType(),
                                GetData().GetSpecialFileFormat()
                                ); essa função é executada dentro da função acima*/
                            Viewport3D.UpdateSceneGL();
                            ViewportPanel.To_Want_Update_MoveObjSelection();
                            ViewportPanel.To_Want_Update_OrbitCamera();
                        };

                        IProperty newProperty = new ValueProperty<byte>(preprop.label, get, set, preprop.drawFunc, descriptionTooltip.SetTooltip, preprop.isReadOnly, preprop.isVisible, preprop.indentText);
                        APreprop newPreprop = new Preprop<byte>(preprop.label, preprop.offsetDesc, preprop.pathTag, preprop.description, get, set, preprop.drawFunc, preprop.isReadOnly, preprop.isVisible, preprop.indentText);
                        var newCProp = new CPreprop<AttSpecialCategory>(newNameAdv, Special_Type_ID.Index, Special_Type_ID.FieldInfo, Special_Type_ID.ParentsAttributes, Special_Type_ID.Category, newPreprop, newProperty, Special_Type_ID.IndexList, Special_Type_ID.MultiSelectionInfo, new GetSetMethods<byte>(get, set));
                        CPrepropsList.Add(newNameAdv, newCProp);

                        Func<SpecialType> getForList = () => GetData().GetSpecialType();
                        Action<SpecialType> setForList = (value) => { set((byte)value); };

                        IProperty propertyForList = new ValueWithListProperty<SpecialType, ContainerForListBox<SpecialType>>(
                          labelForList, getForList, setForList,
                          ListWidget.Draw,
                          () => ListBoxPropData.SpecialType_List,
                          descriptionTooltipForList.SetTooltip,
                          preprop.isReadOnly,
                          preprop.isVisible,
                          preprop.indentText
                          );

                        var newCPropForList = new CPreprop<AttSpecialCategory>(newNameList, Special_Type_ID.Index, Special_Type_ID.FieldInfo, Special_Type_ID.ParentsAttributes, Special_Type_ID.Category, newPreprop, propertyForList, Special_Type_ID.IndexList);
                        CPrepropsList.Add(newNameList, newCPropForList);
                    }

                } //Special_Type_ID.Adv


                { //Special_Index.Adv
                    string propName = "Special_Index";
                    string newNameAdv = "Special_Index.Adv";
                    CPrepropsList.TryGetValue(propName, out var Special_Index);
                    if (Special_Index?.Preprop is Preprop<byte> preprop)
                    {
                        DescriptionTooltip descriptionTooltip = new DescriptionTooltip(preprop.label, preprop.offsetDesc, preprop.pathTag, preprop.description);

                        Func<byte> get = () => GetData().GetAdvancedProps().Adv_ReturnSpecialIndex(GetData().InternalID());
                        Action<byte> set = (value) => {
                            GetData().GetAdvancedProps().Adv_SetSpecialIndex(GetData().InternalID(), value);
                            Viewport3D.UpdateSceneGL();
                        };

                        IProperty newProperty = new ValueProperty<byte>(preprop.label, get, set, preprop.drawFunc, descriptionTooltip.SetTooltip, preprop.isReadOnly, preprop.isVisible, preprop.indentText);
                        APreprop newPreprop = new Preprop<byte>(preprop.label, preprop.offsetDesc, preprop.pathTag, preprop.description, get, set, preprop.drawFunc, preprop.isReadOnly, preprop.isVisible, preprop.indentText);
                        var newCProp = new CPreprop<AttSpecialCategory>(newNameAdv, Special_Index.Index, Special_Index.FieldInfo, Special_Index.ParentsAttributes, Special_Index.Category, newPreprop, newProperty, Special_Index.IndexList, Special_Index.MultiSelectionInfo, new GetSetMethods<byte>(get, set));
                        CPrepropsList.Add(newNameAdv, newCProp);
                    }

                } //Special_Index.Adv


                { //Ref_Interaction_Type.Adv
                    string propName     = "Ref_Interaction_Type";
                    string newNameAdv   = "Ref_Interaction_Type.Adv";
                    string newNameList  = "Ref_Interaction_Type.List";
                    string newNameSnake = "Ref_Interaction_Type.List.SnakeInBoxAddon";
                    CPrepropsList.TryGetValue(propName, out var Ref_Interaction_Type);
                    if (Ref_Interaction_Type?.Preprop is Preprop<byte> preprop)
                    {
                        Func<ReadOnlySpan<char>> labelForList = GetDisplayNameEndWithList(Ref_Interaction_Type.FieldInfo);
                        DescriptionTooltip descriptionTooltip = new DescriptionTooltip(preprop.label, preprop.offsetDesc, preprop.pathTag, preprop.description);
                        DescriptionTooltip descriptionTooltipForList = new DescriptionTooltip(labelForList, preprop.offsetDesc, preprop.pathTag, preprop.description);

                        Func<byte> get = () => GetData().GetAdvancedProps().Adv_ReturnRefInteractionType(GetData().InternalID());
                        Action<byte> set = (value) => {
                            GetData().GetAdvancedProps().Adv_SetRefInteractionType(GetData().InternalID(), value);
                            Viewport3D.UpdateSceneGL();
                        };

                        IProperty newProperty = new ValueProperty<byte>(preprop.label, get, set, preprop.drawFunc, descriptionTooltip.SetTooltip, preprop.isReadOnly, preprop.isVisible, preprop.indentText);
                        APreprop newPreprop = new Preprop<byte>(preprop.label, preprop.offsetDesc, preprop.pathTag, preprop.description, get, set, preprop.drawFunc, preprop.isReadOnly, preprop.isVisible, preprop.indentText);
                        var newCProp = new CPreprop<AttSpecialCategory>(newNameAdv, Ref_Interaction_Type.Index, Ref_Interaction_Type.FieldInfo, Ref_Interaction_Type.ParentsAttributes, Ref_Interaction_Type.Category, newPreprop, newProperty, Ref_Interaction_Type.IndexList, Ref_Interaction_Type.MultiSelectionInfo, new GetSetMethods<byte>(get, set));
                        CPrepropsList.Add(newNameAdv, newCProp);

                        Func<RefInteractionType> getForList = () => GetData().GetRefInteractionType();
                        Action<RefInteractionType> setForList = (value) => { set((byte)value); };

                        Func<bool> isVisibleBase = preprop.isVisible;

                        Func<bool> isSnakeInBoxEnable = () => (Globals.EnableCustomSnakeInBoxAddon == CustomSnakeInBoxAddon.AnonymousUser
                        || Globals.EnableCustomSnakeInBoxAddon == CustomSnakeInBoxAddon.LeoLimaEditor) && GetData().IfEnableSnakeInBoxAddon();

                        { // Ref_Interaction_Type.List Original

                            Func<bool> isVisible = () => isVisibleBase() && isSnakeInBoxEnable() == false;

                            IProperty propertyForList = new ValueWithListProperty<RefInteractionType, ContainerForListBox<RefInteractionType>>(
                            labelForList, getForList, setForList,
                            ListWidget.Draw,
                            () => ListBoxPropData.RefInteractionType_List,
                            descriptionTooltipForList.SetTooltip,
                            preprop.isReadOnly,
                            isVisible,
                            preprop.indentText
                            );

                            var newCPropForList = new CPreprop<AttSpecialCategory>(newNameList, Ref_Interaction_Type.Index, Ref_Interaction_Type.FieldInfo, Ref_Interaction_Type.ParentsAttributes, Ref_Interaction_Type.Category, newPreprop, propertyForList, Ref_Interaction_Type.IndexList);
                            CPrepropsList.Add(newNameList, newCPropForList);
                        }

                        { // Ref_Interaction_Type.List snakeInBoxAddon

                            Func<bool> isVisible = () => isVisibleBase() && isSnakeInBoxEnable();

                            IProperty propertyForList = new ValueWithListProperty<RefInteractionType, ContainerForListBox<RefInteractionType>>(
                            labelForList, getForList, setForList,
                            ListWidget.Draw,
                            () => ListBoxPropData.SnakeInBoxAddonRefInteractionType_List,
                            descriptionTooltipForList.SetTooltip,
                            preprop.isReadOnly,
                            isVisible,
                            preprop.indentText
                            );

                            var newCPropForList = new CPreprop<AttSpecialCategory>(newNameSnake, Ref_Interaction_Type.Index, Ref_Interaction_Type.FieldInfo, Ref_Interaction_Type.ParentsAttributes, Ref_Interaction_Type.Category, newPreprop, propertyForList, Ref_Interaction_Type.IndexList);
                            CPrepropsList.Add(newNameSnake, newCPropForList);
                        }

                    }

                } //Ref_Interaction_Type.Adv


                { //Ref_Interaction_Index.Adv
                    string propName = "Ref_Interaction_Index";
                    string newNameAdv = "Ref_Interaction_Index.Adv";
                    CPrepropsList.TryGetValue(propName, out var Ref_Interaction_Index);
                    if (Ref_Interaction_Index?.Preprop is Preprop<byte> preprop)
                    {
                        DescriptionTooltip descriptionTooltip = new DescriptionTooltip(preprop.label, preprop.offsetDesc, preprop.pathTag, preprop.description);

                        Func<byte> get = () => GetData().GetAdvancedProps().Adv_ReturnRefInteractionIndex(GetData().InternalID());
                        Action<byte> set = (value) => {
                            GetData().GetAdvancedProps().Adv_SetRefInteractionIndex(GetData().InternalID(), value);
                            Viewport3D.UpdateSceneGL();
                        };

                        IProperty newProperty = new ValueProperty<byte>(preprop.label, get, set, preprop.drawFunc, descriptionTooltip.SetTooltip, preprop.isReadOnly, preprop.isVisible, preprop.indentText);
                        APreprop newPreprop = new Preprop<byte>(preprop.label, preprop.offsetDesc, preprop.pathTag, preprop.description, get, set, preprop.drawFunc, preprop.isReadOnly, preprop.isVisible, preprop.indentText);
                        var newCProp = new CPreprop<AttSpecialCategory>(newNameAdv, Ref_Interaction_Index.Index, Ref_Interaction_Index.FieldInfo, Ref_Interaction_Index.ParentsAttributes, Ref_Interaction_Index.Category, newPreprop, newProperty, Ref_Interaction_Index.IndexList, Ref_Interaction_Index.MultiSelectionInfo, new GetSetMethods<byte>(get, set));
                        CPrepropsList.Add(newNameAdv, newCProp);
                    }

                } //Ref_Interaction_Index.Adv


                { //Secund_Index.Adv
                    string propName = "Secund_Index";
                    string newNameAdv = "Secund_Index.Adv";
                    CPrepropsList.TryGetValue(propName, out var Secund_Index);
                    if (Secund_Index?.Preprop is Preprop<ushort> preprop)
                    {
                        DescriptionTooltip descriptionTooltip = new DescriptionTooltip(preprop.label, preprop.offsetDesc, preprop.pathTag, preprop.description);

                        Func<ushort> get = () => GetData().GetAdvancedProps().Adv_ReturnSecundIndex(GetData().InternalID());
                        Action<ushort> set = (value) => {
                            GetData().GetAdvancedProps().Adv_SetSecundIndex(GetData().InternalID(), value);
                            Viewport3D.UpdateSceneGL();
                        };

                        IProperty newProperty = new ValueProperty<ushort>(preprop.label, get, set, preprop.drawFunc, descriptionTooltip.SetTooltip, preprop.isReadOnly, preprop.isVisible, preprop.indentText);
                        APreprop newPreprop = new Preprop<ushort>(preprop.label, preprop.offsetDesc, preprop.pathTag, preprop.description, get, set, preprop.drawFunc, preprop.isReadOnly, preprop.isVisible, preprop.indentText);
                        var newCProp = new CPreprop<AttSpecialCategory>(newNameAdv, Secund_Index.Index, Secund_Index.FieldInfo, Secund_Index.ParentsAttributes, Secund_Index.Category, newPreprop, newProperty, Secund_Index.IndexList, Secund_Index.MultiSelectionInfo, new GetSetMethods<ushort>(get, set));
                        CPrepropsList.Add(newNameAdv, newCProp);
                    }

                } //Secund_Index.Adv


                { //Item_Number.List
                    string propName = "Item_Number";
                    string newNameList = "Item_Number.List";
                    CPrepropsList.TryGetValue(propName, out var Item_Number);
                    if (Item_Number?.Preprop is Preprop<ushort> preprop)
                    {
                        Func<ushort> baseGet = preprop.getter;
                        Func<long> getCC = () => baseGet();
                        Action<ushort> baseSet = preprop.setter;
                        Action<long> setCC = (value) => baseSet((ushort)value);

                        Action onClick = () => { SearchPopup.SetChangeableContainer(getCC, setCC, ListBoxPropData.YieldItemsFromList); SearchPopup.ShowSearchPopup = true; };

                        Func<ReadOnlySpan<char>> labelForList = GetDisplayNameEndWithList(Item_Number.FieldInfo);
                        DescriptionTooltip descriptionTooltipForList = new DescriptionTooltip(labelForList, preprop.offsetDesc, preprop.pathTag, preprop.description);

                        IProperty propertyForList = new LeftButtonWithValueWithListProperty<ushort, ContainerForListBox<ushort>>(
                       labelForList, onClick, preprop.getter, preprop.setter,
                       ListWidget.Draw,
                       () => ListBoxPropData.Items_List,
                       descriptionTooltipForList.SetTooltip,
                       preprop.isReadOnly,
                       preprop.isVisible,
                       preprop.indentText
                       );

                        var newCPropForList = new CPreprop<AttSpecialCategory>(newNameList, Item_Number.Index, Item_Number.FieldInfo, Item_Number.ParentsAttributes, Item_Number.Category, Item_Number.Preprop, propertyForList, Item_Number.IndexList);
                        CPrepropsList.Add(newNameList, newCPropForList);
                    }

                } //Item_Number.List


                { //Needed_Item_Number.List
                    string propName = "Needed_Item_Number";
                    string newNameList = "Needed_Item_Number.List";
                    CPrepropsList.TryGetValue(propName, out var Needed_Item_Number);
                    if (Needed_Item_Number?.Preprop is Preprop<uint> preprop)
                    {
                        Func<uint> baseGet = preprop.getter;
                        Func<ushort> get = () => { var itemID = baseGet(); if (itemID > 0xFFFF) { return 0xFFFF; } return (ushort)itemID; };
                        Func<long> getCC = () => baseGet();
                        Action<uint> baseSet = preprop.setter;
                        Action<ushort> set = (value) => baseSet(value);
                        Action<long> setCC = (value) => baseSet((uint)value);

                        Action onClick = () => { SearchPopup.SetChangeableContainer(getCC, setCC, ListBoxPropData.YieldItemsFromList); SearchPopup.ShowSearchPopup = true; };

                        Func<ReadOnlySpan<char>> labelForList = GetDisplayNameEndWithList(Needed_Item_Number.FieldInfo);
                        DescriptionTooltip descriptionTooltipForList = new DescriptionTooltip(labelForList, preprop.offsetDesc, preprop.pathTag, preprop.description);

                        IProperty propertyForList = new LeftButtonWithValueWithListProperty<ushort, ContainerForListBox<ushort>>(
                       labelForList, onClick, get, set,
                       ListWidget.Draw,
                       () => ListBoxPropData.Items_List,
                       descriptionTooltipForList.SetTooltip,
                       preprop.isReadOnly,
                       preprop.isVisible,
                       preprop.indentText
                       );

                        var newCPropForList = new CPreprop<AttSpecialCategory>(newNameList, Needed_Item_Number.Index, Needed_Item_Number.FieldInfo, Needed_Item_Number.ParentsAttributes, Needed_Item_Number.Category, Needed_Item_Number.Preprop, propertyForList, Needed_Item_Number.IndexList);
                        CPrepropsList.Add(newNameList, newCPropForList);
                    }

                } //Needed_Item_Number.List

                //SnakeInBoxAddon

                { //Item_Drop__SnakeSpawn.List
                    string propName = "Item_Drop__SnakeSpawn";
                    string newNameList = "Item_Drop__SnakeSpawn.List";
                    CPrepropsList.TryGetValue(propName, out var Item_Drop__SnakeSpawn);
                    if (Item_Drop__SnakeSpawn?.Preprop is Preprop<ushort> preprop)
                    {
                        Func<ushort> baseGet = preprop.getter;
                        Func<long> getCC = () => baseGet();
                        Action<ushort> baseSet = preprop.setter;
                        Action<long> setCC = (value) => baseSet((ushort)value);

                        Action onClick = () => { SearchPopup.SetChangeableContainer(getCC, setCC, ListBoxPropData.YieldItemsFromList); SearchPopup.ShowSearchPopup = true; };

                        Func<ReadOnlySpan<char>> labelForList = GetDisplayNameEndWithList(Item_Drop__SnakeSpawn.FieldInfo);
                        DescriptionTooltip descriptionTooltipForList = new DescriptionTooltip(labelForList, preprop.offsetDesc, preprop.pathTag, preprop.description);

                        IProperty propertyForList = new LeftButtonWithValueWithListProperty<ushort, ContainerForListBox<ushort>>(
                       labelForList, onClick, preprop.getter, preprop.setter,
                       ListWidget.Draw,
                       () => ListBoxPropData.Items_List,
                       descriptionTooltipForList.SetTooltip,
                       preprop.isReadOnly,
                       preprop.isVisible,
                       preprop.indentText
                       );

                        var newCPropForList = new CPreprop<AttSpecialCategory>(newNameList, Item_Drop__SnakeSpawn.Index, Item_Drop__SnakeSpawn.FieldInfo, Item_Drop__SnakeSpawn.ParentsAttributes, Item_Drop__SnakeSpawn.Category, Item_Drop__SnakeSpawn.Preprop, propertyForList, Item_Drop__SnakeSpawn.IndexList);
                        CPrepropsList.Add(newNameList, newCPropForList);
                    }



                } //Item_Drop__SnakeSpawn.List

                { //Enemy_ID__SnakeSpawn.List
                    string propName = "Enemy_ID__SnakeSpawn";
                    string newNameList = "Enemy_ID__SnakeSpawn.List";
                    CPrepropsList.TryGetValue(propName, out var ESL_ENEMY_ID);
                    if (ESL_ENEMY_ID?.Preprop is Preprop<ushort> preprop)
                    {
                        Func<ushort> baseGet = preprop.getter;
                        Func<long> getCC = () => baseGet();
                        Action<ushort> baseSet = preprop.setter;
                        Action<long> setCC = (value) => baseSet((ushort)value);

                        Action onClick = () => { SearchPopup.SetChangeableContainer(getCC, setCC, ListBoxPropData.GetEnemiesFromList); SearchPopup.ShowSearchPopup = true; };

                        Func<ReadOnlySpan<char>> labelForList = GetDisplayNameEndWithList(ESL_ENEMY_ID.FieldInfo);
                        DescriptionTooltip descriptionTooltipForList = new DescriptionTooltip(labelForList, preprop.offsetDesc, preprop.pathTag, preprop.description);

                        IProperty propertyForList = new LeftButtonWithValueWithListProperty<ushort, ContainerForListBox<ushort>>(
                       labelForList, onClick, preprop.getter, preprop.setter,
                       ListWidget.EnemiesListDraw,
                       () => ListBoxPropData.Enemies_List,
                       descriptionTooltipForList.SetTooltip,
                       preprop.isReadOnly,
                       preprop.isVisible,
                       preprop.indentText
                       );

                        var newCPropForList = new CPreprop<AttSpecialCategory>(newNameList, ESL_ENEMY_ID.Index, ESL_ENEMY_ID.FieldInfo, ESL_ENEMY_ID.ParentsAttributes, ESL_ENEMY_ID.Category, ESL_ENEMY_ID.Preprop, propertyForList, ESL_ENEMY_ID.IndexList);
                        CPrepropsList.Add(newNameList, newCPropForList);
                    }

                } //Enemy_ID__SnakeSpawn.List
            }

            private void DefineIsVisibleFuncs()
            {
                var GetData = getBE.GetData;

                //step1
                var SpecificSubType_With_DefineSpecialTypeSubCategory = CPrepropsList.Values.Where( a => {
                    if (a.Category == AttSpecialCategory.SpecificSubType)
                    {
                        var def = a.ParentsAttributes.Where(b => b is DefineSpecialTypeSubCategoryAttribute)?.FirstOrDefault() as DefineSpecialTypeSubCategoryAttribute;
                        def = a.FieldInfo.GetCustomAttribute<DefineSpecialTypeSubCategoryAttribute>() ?? def;
                        return def != null;
                    }
                    return false;
                });

                foreach (var CProprop in SpecificSubType_With_DefineSpecialTypeSubCategory)
                {
                    var def = CProprop.ParentsAttributes.Where(b => b is DefineSpecialTypeSubCategoryAttribute)?.FirstOrDefault() as DefineSpecialTypeSubCategoryAttribute;
                    def = CProprop.FieldInfo.GetCustomAttribute<DefineSpecialTypeSubCategoryAttribute>() ?? def;

                    var AllowedTypes = def.AllowedTypes;

                    Func<bool> isVisible = () => {
                        return AllowedTypes.Contains(GetData().GetSpecialType());
                    };

                    if (IsVisibleFuncs.TryGetValue(CProprop.FieldName, out var container))
                    {
                        container.SetFunc(isVisible);
                    }
                }


                // step2
                var SpecificSubType_CPreprops = CPrepropsList.Values.Where(a => a.Category == AttSpecialCategory.SpecificSubType).OrderBy(a => a.Index);

                Dictionary<int, HashSet<SpecialType>> usedArea = new Dictionary<int, HashSet<SpecialType>>();
                foreach (var key in ListBoxPropData.SpecialType_List.Dic.Keys)
                {
                    var propsOfType = SpecificSubType_CPreprops.Where(a => {
                        var def = a.ParentsAttributes.Where(b => b is DefineSpecialTypeSubCategoryAttribute)?.FirstOrDefault() as DefineSpecialTypeSubCategoryAttribute;
                        def = a.FieldInfo.GetCustomAttribute<DefineSpecialTypeSubCategoryAttribute>() ?? def;
                        if (def != null)
                        {
                            return def.AllowedTypes.Contains(key);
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
                                usedArea[index] = new HashSet<SpecialType>();
                            }
                            usedArea[index].Add(key);
                        }
                    }
                }

                // step3
                Dictionary<string, HashSet<SpecialType>> DefineSpecialTypeUndefinedToDisable = new Dictionary<string, HashSet<SpecialType>>();

                var SpecificSubType_With_DefineSpecialTypeUndefined = CPrepropsList.Values.Where(a => {
                    if (a.Category == AttSpecialCategory.SpecificSubType)
                    {
                        var def = a.ParentsAttributes.Where(b => b is DefineSpecialTypeUndefinedAttribute)?.FirstOrDefault() as DefineSpecialTypeUndefinedAttribute;
                        def = a.FieldInfo.GetCustomAttribute<DefineSpecialTypeUndefinedAttribute>() ?? def;
                        return def != null;
                    }
                    return false;
                });

                foreach (var CProprop in SpecificSubType_With_DefineSpecialTypeUndefined)
                {
                    DefineSpecialTypeUndefinedToDisable[CProprop.FieldName] = new HashSet<SpecialType>();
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
                        return usedsType.Contains(GetData().GetSpecialType()) == false;
                    };

                    if (IsVisibleFuncs.TryGetValue(item.Key, out var container))
                    {
                        container.SetFunc(isVisible);
                    }

                }

            }

            private void AdditionalAnotherIsVisibleFuncs() 
            {
                // ByteArray4 Object_Position_W; // type03, type10 (ps2) type13(ps2), type15(ps2)

                if ( ! (specialPropType == SpecialPropType.ITA_2007PS2 || specialPropType == SpecialPropType.AEV_2007PS2))
                {
                    var GetData = getBE.GetData;

                    Func<bool> Object_Position_W_IsVisibleFunc = () => {
                        return GetData().GetSpecialType() == SpecialType.T03_Items;
                    };

                    if (IsVisibleFuncs.TryGetValue("Object_Position_W", out var container))
                    {
                        container.SetFunc(Object_Position_W_IsVisibleFunc);
                    }
                }
 
            }

            private static Action MakeOnClickAction(Func<byte> get, Action<byte> set)
            {
                Func<long> getCC = () => get();
                Action<long> setCC = (value) => set((byte)value);
                return () => { SearchPopup.SetChangeableContainer(getCC, setCC, ListBoxPropData.YieldPromptMessageFromList); SearchPopup.ShowSearchPopup = true; };
            }

            private void DefineIsVisibleSnakeInBoxAddon() 
            {
                //step1
                var SnakeSpawnCategory = CPrepropsList.Values.Where(a => {
                    if (a.Category == AttSpecialCategory.SnakeSpawnAddon)
                    {
                        var def = a.ParentsAttributes.Where(b => b is IsSnakeSpawnAddonAttribute)?.FirstOrDefault() as IsSnakeSpawnAddonAttribute;
                        def = a.FieldInfo.GetCustomAttribute<IsSnakeSpawnAddonAttribute>() ?? def;
                        return def != null;
                    }
                    return false;
                });

                //step2
                foreach (var it in SnakeSpawnCategory)
                {
                    var def = it.ParentsAttributes.Where(b => b is IsSnakeSpawnAddonAttribute)?.FirstOrDefault() as IsSnakeSpawnAddonAttribute;
                    def = it.FieldInfo.GetCustomAttribute<IsSnakeSpawnAddonAttribute>() ?? def;

                    Func<bool> isVisible = () => Globals.EnableCustomSnakeInBoxAddon != CustomSnakeInBoxAddon.OFF;
                    
                    if (def.AddVer.HasFlagFast(AttIsSnakeSpawnAddon.AnonymousUser | AttIsSnakeSpawnAddon.LeoLimaEditor))
                    {
                        isVisible = () => Globals.EnableCustomSnakeInBoxAddon == CustomSnakeInBoxAddon.AnonymousUser || Globals.EnableCustomSnakeInBoxAddon == CustomSnakeInBoxAddon.LeoLimaEditor;
                    }

                    else if (def.AddVer.HasFlagFast(AttIsSnakeSpawnAddon.Bin32Game | AttIsSnakeSpawnAddon.LeoLimaEditor))
                    {
                        isVisible = () => Globals.EnableCustomSnakeInBoxAddon == CustomSnakeInBoxAddon.Bin32Game || Globals.EnableCustomSnakeInBoxAddon == CustomSnakeInBoxAddon.LeoLimaEditor;
                    }

                    else if (def.AddVer.HasFlagFast(AttIsSnakeSpawnAddon.Bin32Game | AttIsSnakeSpawnAddon.AnonymousUser))
                    {
                        isVisible = () => Globals.EnableCustomSnakeInBoxAddon == CustomSnakeInBoxAddon.Bin32Game || Globals.EnableCustomSnakeInBoxAddon == CustomSnakeInBoxAddon.AnonymousUser;
                    }

                    else if(def.AddVer.HasFlagFast(AttIsSnakeSpawnAddon.AnonymousUser))
                    {
                        isVisible = () => Globals.EnableCustomSnakeInBoxAddon == CustomSnakeInBoxAddon.AnonymousUser;
                    }

                    else if(def.AddVer.HasFlagFast(AttIsSnakeSpawnAddon.Bin32Game))
                    {
                        isVisible = () => Globals.EnableCustomSnakeInBoxAddon == CustomSnakeInBoxAddon.Bin32Game;
                    }

                    else if(def.AddVer.HasFlagFast(AttIsSnakeSpawnAddon.LeoLimaEditor))
                    {
                        isVisible = () => Globals.EnableCustomSnakeInBoxAddon == CustomSnakeInBoxAddon.LeoLimaEditor;
                    }


                    if (IsVisibleFuncs.TryGetValue(it.FieldName, out var container))
                    {
                        container.SetFunc(isVisible);
                    }
                }
            }
        }
    }

    public enum SpecialPropType : byte
    {
        Default = 0, // ITA/EAV BIG/UHD
        ITA_2007PS2 = 1,
        AEV_2007PS2 = 2,
        ITA_PS4NS = 3,
        AEV_PS4NS = 4,
    }

}
