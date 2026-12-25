using AProperty.GeneratePreProp.common;
using AProperty.ManageProp;
using AProperty.ZDatasets;
using Archives.ZAttributes.SpecificProps;
using Archives.ZAttributes.SpecificProps.Category;
using Archives.ZFiles;
using Archives.ZStructs;
using GuiControl.Controls;
using GuiControl.Controls.PopupPanel;
using PropertyGrid.Drawers.Explicit;
using PropertyGrid.Drawers.MultiSelect;
using PropertyGrid.Drawers.Widget;
using Re4QuadLangSRC;
using Re4QuadSRC;
using System;
using System.Linq;
using System.Reflection;

namespace AProperty.GeneratePreProp
{
    public static class Preprop_ETS
    {
        public static DataComponent GetDataComponent(AttIsRe4Version3 isRe4Version3, Func<My_ETS_DataContent> GetData)
        {
            DataComponent dataComponent = PrepropUtils.InitDataComponent<AdvancedProps_ETS, My_ETS_DataContent>(GetData, out var endian);

            var one = new OneGetBoxAndEndian<My_ETS_LineEntry, My_ETS_LineStruct, My_ETS_DataContent>
                (() => GetData().GetMy_ETS_LineEntry(), endian, GetData);

            GenProperty_ETS PP = new GenProperty_ETS(one, isRe4Version3);

            //==

            dataComponent.Property.Add(CommonAdvancedProps.GetInternalLineIDCategory(() => GetData().InternalID()));

            int length = isRe4Version3 == AttIsRe4Version3.V2007PS2 ? ZFileConsts.LineArrayLength_ETS_PS2 : ZFileConsts.LineArrayLength_ETS_UHD;

            dataComponent.Property.Add(
                PrepropUtils.GetAllBytesOfTheLineWithUpdateGL<AdvancedProps_ETS, My_ETS_DataContent>(
                    GetData, "##ETS_FULL_ARRAY", length,
                    Get_Final_Prop_LineArray_DisplayName.For_IsRe4Version3(() => GetData().GetIsRe4Version3(), length)
            ));

            //-----------
            
            ExplicitCollapsingHeader Indexs_Category = new ExplicitCollapsingHeader(() => LangText.Prop_Category_ETCM_Indexs);
            var Indexs_CPreprops = PP.CPrepropsList.Values.Where(a => a.Property != null && a.Category == Att_ETS_Category.Indexs).OrderBy(a => a.Index);
            foreach (var item in Indexs_CPreprops)
            {
                Indexs_Category.Children.Add(item.Property);
                dataComponent.MultiSelection.MultiAdd(item);
            }
            dataComponent.Property.Add(Indexs_Category);
            
            //-----------

            //-----------
            ExplicitTreeNodeEx Position_Category = new ExplicitTreeNodeEx(() => LangText.Prop_Category_ETCM_Position);
            var Position_CPreprops = PP.CPrepropsList.Values.Where(a => a.Property != null && a.Category == Att_ETS_Category.Position).OrderBy(a => a.Index);
            foreach (var item in Position_CPreprops)
            {
                Position_Category.Children.Add(item.Property);
                dataComponent.MultiSelection.MultiAdd(item);
            }
            Indexs_Category.Children.Add(Position_Category);
            //-----------

            //-----------
            ExplicitTreeNodeEx Angle_Category = new ExplicitTreeNodeEx(() => LangText.Prop_Category_ETCM_Angle);
            var Angle_CPreprops = PP.CPrepropsList.Values.Where(a => a.Property != null && a.Category == Att_ETS_Category.Angle).OrderBy(a => a.Index);
            foreach (var item in Angle_CPreprops)
            {
                Angle_Category.Children.Add(item.Property);
                dataComponent.MultiSelection.MultiAdd(item);
            }
            Indexs_Category.Children.Add(Angle_Category);
            //-----------

            //-----------
            ExplicitTreeNodeEx UnusedScale_Category = new ExplicitTreeNodeEx(() => LangText.Prop_Category_ETCM_Unused_Scale);
            var UnusedScale_CPreprops = PP.CPrepropsList.Values.Where(a => a.Property != null && a.Category == Att_ETS_Category.UnusedScale).OrderBy(a => a.Index);
            foreach (var item in UnusedScale_CPreprops)
            {
                UnusedScale_Category.Children.Add(item.Property);
                dataComponent.MultiSelection.MultiAdd(item);
            }
            Indexs_Category.Children.Add(UnusedScale_Category);
            //-----------

            //-----------
            ExplicitTreeNodeEx UnusedValues_Category = new ExplicitTreeNodeEx(() => LangText.Prop_Category_ETCM_Unused_Values);
            var UnusedValues_CPreprops = PP.CPrepropsList.Values.Where(a => a.Property != null && a.Category == Att_ETS_Category.UnusedValues).OrderBy(a => a.Index);
            foreach (var item in UnusedValues_CPreprops)
            {
                UnusedValues_Category.Children.Add(item.Property);
                dataComponent.MultiSelection.MultiAdd(item);
            }

            if (UnusedValues_Category.Children.Count > 0)
            {
                Indexs_Category.Children.Add(UnusedValues_Category);
            }
           
            //-----------

            dataComponent.Property.Add(CommonAdvancedProps.GetFloatTypeCategory());
            dataComponent.Property.Add(CommonAdvancedProps.Get_AdvancedOptions_Category());

            return dataComponent;
        }


        private unsafe class GenProperty_ETS : GenerateProperty<My_ETS_LineEntry, My_ETS_LineStruct, My_ETS_DataContent, Att_ETS_Category>
        {
            private readonly AttIsRe4Version3 isRe4Version3;

            public GenProperty_ETS(IGetBoxAndEndian<My_ETS_LineEntry, My_ETS_LineStruct, My_ETS_DataContent> getBE, AttIsRe4Version3 IsRe4Version3) : base(getBE) 
            {
                isRe4Version3 = IsRe4Version3;
                InitNewPropertys();
                MakeAdvancedProps();
            }

            protected override bool EnableToLoadFieldUsingCustomCondition(FieldInfo field, Attribute[] parentsAttributes)
            {
                LoadFieldIfEqualsAttIsRe4Version3Attribute AttVersion = (LoadFieldIfEqualsAttIsRe4Version3Attribute)parentsAttributes?.Where(a => a is LoadFieldIfEqualsAttIsRe4Version3Attribute)?.FirstOrDefault();

                AttVersion = field.GetCustomAttribute<LoadFieldIfEqualsAttIsRe4Version3Attribute>() ?? AttVersion;

                if (AttVersion == null)
                {
                    return true; // as que não tem isso pode colocar
                }
                else if (AttVersion.Version == isRe4Version3 || AttVersion.Version == AttIsRe4Version3.NONE)
                {
                    return true;
                }

                return false;
            }

            protected override Att_ETS_Category GetCategory(FieldInfo field, Attribute[] parentsAttributes)
            {
                Define_ETS_CategoryAttribute category = (Define_ETS_CategoryAttribute)parentsAttributes?.Where(a => a is Define_ETS_CategoryAttribute)?.FirstOrDefault();

                category = field.GetCustomAttribute<Define_ETS_CategoryAttribute>() ?? category;

                if (category != null)
                {
                    return category.Category;
                }

                return Att_ETS_Category.NONE;
            }

            private void MakeAdvancedProps() 
            {

                { //ETS_ID.Adv
                    string propName = "ETS_ID";
                    string newName  = "ETS_ID.Adv";
                    CPrepropsList.TryGetValue(propName, out var ETS_ID);
                    if (ETS_ID?.Preprop is Preprop<ushort> preprop)
                    {
                        DescriptionTooltip descriptionTooltip = new DescriptionTooltip(preprop.label, preprop.offsetDesc, preprop.pathTag, preprop.description);

                        var GetData = getBE.GetData;

                        Func<ushort> get = () => GetData().GetAdvancedProps().Adv_Return_ETS_ID(GetData().InternalID());
                        Action<ushort> set = (value) =>
                        {
                            GetData().GetAdvancedProps().Adv_Set_ETS_ID(GetData().InternalID(), value);
                            Viewport3D.UpdateSceneGL();
                        };

                      
                        IProperty newProperty = new ValueProperty<ushort>(preprop.label, get, set, preprop.drawFunc, descriptionTooltip.SetTooltip, preprop.isReadOnly, preprop.isVisible, preprop.indentText);
                        APreprop newPreprop = new Preprop<ushort>(preprop.label, preprop.offsetDesc, preprop.pathTag, preprop.description, get, set, preprop.drawFunc, preprop.isReadOnly, preprop.isVisible, preprop.indentText);
                        var newCProp = new CPreprop<Att_ETS_Category>(newName, ETS_ID.Index, ETS_ID.FieldInfo, ETS_ID.ParentsAttributes, ETS_ID.Category, newPreprop, newProperty, ETS_ID.IndexList, ETS_ID.MultiSelectionInfo, new GetSetMethods<ushort>(get, set));
                        CPrepropsList.Add(newName, newCProp);
                    }

                } //ETS_ID.Adv

                { //EtcModel_ID.List
                    string propName = "EtcModel_ID";
                    string newName  = "EtcModel_ID.List";
                    CPrepropsList.TryGetValue(propName, out var EtcModel_ID);
                    if (EtcModel_ID?.Preprop is Preprop<ushort> preprop)
                    {
                        Func<ushort> baseGet = preprop.getter;
                        Func<long> getCC = () => baseGet();
                        Action<ushort> baseSet = preprop.setter;
                        Action<long> setCC = (value) => baseSet((ushort)value);

                        Action onClick = () => { SearchPopup.SetChangeableContainer(getCC, setCC, ListBoxPropData.YieldEtcModelsFromList); SearchPopup.ShowSearchPopup = true; };

                        Func<ReadOnlySpan<char>> labelForList = GetDisplayNameEndWithList(EtcModel_ID.FieldInfo);
                        DescriptionTooltip descriptionTooltipForList = new DescriptionTooltip(labelForList, preprop.offsetDesc, preprop.pathTag, preprop.description);

                        IProperty propertyForList = new LeftButtonWithValueWithListProperty<ushort, ContainerForListBox<ushort>>(
                       labelForList, onClick, preprop.getter, preprop.setter,
                       ListWidget.Draw,
                       () => ListBoxPropData.Etcmodels_List,
                       descriptionTooltipForList.SetTooltip,
                       preprop.isReadOnly,
                       preprop.isVisible,
                       preprop.indentText
                       );

                        var newCPropForList = new CPreprop<Att_ETS_Category>(newName, EtcModel_ID.Index, EtcModel_ID.FieldInfo, EtcModel_ID.ParentsAttributes, EtcModel_ID.Category, EtcModel_ID.Preprop, propertyForList, EtcModel_ID.IndexList);
                        CPrepropsList.Add(newName, newCPropForList);
                    }

                } //EtcModel_ID.List

            }

        }
    }
}
