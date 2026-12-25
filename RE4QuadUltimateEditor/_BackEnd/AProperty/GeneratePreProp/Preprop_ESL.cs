using AProperty.GeneratePreProp.common;
using AProperty.ManageProp;
using AProperty.ZDatasets;
using Archives.Others;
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
using SimpleEndianBinaryIO;
using System;
using System.Linq;
using System.Reflection;

namespace AProperty.GeneratePreProp
{
    public static class Preprop_ESL
    {
        public static DataComponent GetDataComponent(Func<My_ESL_Data_Content> GetData, Endianness endianness)
        {
            var endian = () => GetData().GetEndianness();
            var one = new OneGetBoxAndEndian<My_ESL_LineEntry, My_ESL_LineStruct, My_ESL_Data_Content>
                (() => GetData().GetMy_ESL_LineEntry(), endian, GetData);

            GenProperty_ESL PP = new GenProperty_ESL(one, endianness);

            DataComponent dataComponent = new DataComponent
            {
                DefineTitle = text => { GetData()?.DefineNodeName(text); }
            };

            SetInAnyOffsetFunc setInAnyOffsetFunc = (offsetStart, contentToSet) => {
               return GetData().GetMy_ESL_LineEntry().SetLine_AnyOffset(offsetStart, contentToSet);
            };

            GetInAnyOffsetFunc getInAnyOffsetFunc = (offsetStart, destinationToGet) => {
                return GetData().GetMy_ESL_LineEntry().ReturnLine_AnyOffset(offsetStart, destinationToGet);
            };

            dataComponent.MultiSelection.SetInAnyOffset = new SetInAnyOffsetRef(setInAnyOffsetFunc, getInAnyOffsetFunc, endian);

            dataComponent.Property.Add(GetInternalLineIDCategory_Order(() => GetData().InternalID()));

            { // GetAllBytesOfTheLine
                Func<Span<byte>, int > getter = (Span<byte> fillMe) => GetData().GetMy_ESL_LineEntry().ReturnLineHasFillMe(fillMe);
                Action<ReadOnlySpan<byte>> setter = (value) =>
                {
                    GetData().GetMy_ESL_LineEntry().SetLine(value);
                    Viewport3D.UpdateSceneGL();
                    ViewportPanel.To_Want_Update_MoveObjSelection();
                    ViewportPanel.To_Want_Update_OrbitCamera();
                };

                dataComponent.Property.Add(CommonAdvancedProps.GetAllBytesOfTheLineExx("##ESL_FULL_ARRAY", ZFileConsts.LineArrayLength_ESL,
                    Get_Final_Prop_LineArray_DisplayName.WithOnlyEndianness(endian, ZFileConsts.LineArrayLength_ESL),
                    getter, setter));
            }

            ExplicitCollapsingHeader Enemy_Category = new ExplicitCollapsingHeader(() => LangText.Prop_Category_Enemy);
            var Enemy_CPreprops = PP.CPrepropsList.Values.Where(a => a.Property != null && a.Category == Att_ESL_Category.Default).OrderBy(a => a.Index);
            foreach (var item in Enemy_CPreprops)
            {
                Enemy_Category.Children.Add(item.Property);
                dataComponent.MultiSelection.MultiAdd(item);

                if (item.FieldName == "ESL_ACCESSORIES__HX04")
                {
                    if (endianness == Endianness.LittleEndian)
                    {
                        var Acessories_CPreprops = PP.CPrepropsList.Values.Where(a => a.Property != null && a.Category == Att_ESL_Category.Acessories_LittleEndian).OrderBy(a => a.Index);
                        foreach (var item_Acessories in Acessories_CPreprops)
                        {
                            dataComponent.MultiSelection.MultiAdd(item_Acessories);
                        }
                    }
                    else if (endianness == Endianness.BigEndian)
                    {
                        var Acessories_CPreprops = PP.CPrepropsList.Values.Where(a => a.Property != null && a.Category == Att_ESL_Category.Acessories_BigEndian).OrderBy(a => a.Index);
                        foreach (var item_Acessories in Acessories_CPreprops)
                        {
                            dataComponent.MultiSelection.MultiAdd(item_Acessories);
                        }
                    }
                }
            }
            dataComponent.Property.Add(Enemy_Category);

            dataComponent.Property.Add(CommonAdvancedProps.Get_AdvancedOptions_Category());

            return dataComponent;
        }

        public static IProperty GetInternalLineIDCategory_Order(Func<int> GetInternalLineID)
        {
            Func<ReadOnlySpan<char>> label = () => (new TinyUtf16() + LangText.Prop_Enemy_OrderID_DisplayName + ": 0x" + (GetInternalLineID(), "X2")).Text;
            Func<ReadOnlySpan<char>> desc = () => LangText.Prop_Enemy_OrderID_Description;
            BasicDescriptionTooltip tooltip = new BasicDescriptionTooltip(label, desc);

            IProperty field = new ExplicitTextDisabled(label, tooltip.SetTooltip);

            IProperty category = new ExplicitCollapsingHeader(() => LangText.Prop_Enemy_Order_Category) { Children = [field] };

            return category;
        }

        private unsafe class GenProperty_ESL : GenerateProperty<My_ESL_LineEntry, My_ESL_LineStruct, My_ESL_Data_Content, Att_ESL_Category>
        {
            private readonly Endianness endian;

            public GenProperty_ESL(IGetBoxAndEndian<My_ESL_LineEntry, My_ESL_LineStruct, My_ESL_Data_Content> getBE, Endianness endian) : base(getBE)
            {
                this.endian = endian;
                InitNewPropertys();
                MakeAdvancedProps();
            }

            protected override Att_ESL_Category GetCategory(FieldInfo field, Attribute[] parentsAttributes)
            {
                Define_ESL_CategoryAttribute category = (Define_ESL_CategoryAttribute)parentsAttributes?.Where(a => a is Define_ESL_CategoryAttribute)?.LastOrDefault();

                category = field.GetCustomAttribute<Define_ESL_CategoryAttribute>() ?? category;

                if (category != null)
                {
                    return category.Category;
                }

                return Att_ESL_Category.Default;
            }

            private void MakeAdvancedProps()
            {
                CommonAdvancedProps.CreateList_Field_For_Prop<Att_ESL_Category, byte, ContainerForListBox<byte>>("ESL_ENABLE_APPEAR_HX00", GetDisplayNameEndWithList, CPrepropsList, () => ListBoxPropData.EnemyEnable_List);

                { //ESL_ENEMY_ID.List
                    string propName = "ESL_ENEMY_ID__HX01";
                    string newName  = "ESL_ENEMY_ID__HX01.List";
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

                        var newCPropForList = new CPreprop<Att_ESL_Category>(newName, ESL_ENEMY_ID.Index, ESL_ENEMY_ID.FieldInfo, ESL_ENEMY_ID.ParentsAttributes, ESL_ENEMY_ID.Category, ESL_ENEMY_ID.Preprop, propertyForList, ESL_ENEMY_ID.IndexList);
                        CPrepropsList.Add(newName, newCPropForList);
                    }

                } //ESL_ENEMY_ID.List

                //ESL_ACCESSORIES__HX04
                {
                    string propName = "ESL_ACCESSORIES__HX04";
                    CPrepropsList.TryGetValue(propName, out var ESL_ACCESSORIES);
                    if (ESL_ACCESSORIES?.Preprop is Preprop<uint> preprop)
                    {
                        DescriptionTooltip descriptionTooltip = new DescriptionTooltip(preprop.label, preprop.offsetDesc, preprop.pathTag, preprop.description);
                        var prop = new ExplicitTreeNodeExWithValueProperty<uint>(preprop.label, preprop.getter, preprop.setter, preprop.drawFunc, descriptionTooltip.SetTooltip);

                        if (endian == Endianness.LittleEndian)
                        {
                            var Acessories_CPreprops = CPrepropsList.Values.Where(a => a.Property != null && a.Category == Att_ESL_Category.Acessories_LittleEndian).OrderBy(a => a.Index);
                            foreach (var item in Acessories_CPreprops)
                            {
                                prop.Children.Add(item.Property);
                            }
                        }
                        else if (endian == Endianness.BigEndian)
                        {
                            var Acessories_CPreprops = CPrepropsList.Values.Where(a => a.Property != null && a.Category == Att_ESL_Category.Acessories_BigEndian).OrderBy(a => a.Index);
                            foreach (var item in Acessories_CPreprops)
                            {
                                prop.Children.Add(item.Property);
                            }
                        }

                        var newCProp = new CPreprop<Att_ESL_Category>(propName, 
                            ESL_ACCESSORIES.Index,
                            ESL_ACCESSORIES.FieldInfo,
                            ESL_ACCESSORIES.ParentsAttributes,
                            ESL_ACCESSORIES.Category,
                            ESL_ACCESSORIES.Preprop,
                            prop, 
                            ESL_ACCESSORIES.IndexList,
                            ESL_ACCESSORIES.MultiSelectionInfo,
                            ESL_ACCESSORIES.GetSetMethods);
                        CPrepropsList[propName] = newCProp;
                    }
                }

            }

            protected override int GetIndentText(FieldInfo field, Attribute[] parentsAttributes)
            {
                Define_ESL_CategoryAttribute category = (Define_ESL_CategoryAttribute)parentsAttributes?.Where(a => a is Define_ESL_CategoryAttribute)?.LastOrDefault();

                category = field.GetCustomAttribute<Define_ESL_CategoryAttribute>() ?? category;

                if (category != null && (category.Category == Att_ESL_Category.Acessories_LittleEndian || category.Category == Att_ESL_Category.Acessories_BigEndian))
                {
                    return GuiControl.Utility.UtilityFont.FontSize + 1;
                }

                return base.GetIndentText(field, parentsAttributes);
            }
        }

    }
}
