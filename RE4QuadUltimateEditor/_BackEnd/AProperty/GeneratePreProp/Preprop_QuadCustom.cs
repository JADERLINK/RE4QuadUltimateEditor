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
using PropertyGrid.Drawers.Widget;
using Re4QuadLangSRC;
using Re4QuadSRC;
using SimpleEndianTypes;
using System;
using System.Linq;
using System.Reflection;

namespace AProperty.GeneratePreProp
{
    public static class Preprop_QuadCustom
    {
        public static DataComponent GetDataComponent(Func<QuadCustom_DataContent> GetData)
        {
            DataComponent dataComponent = PrepropUtils.InitDataComponent<AdvancedProps_QuadCustom, QuadCustom_DataContent>(GetData, out var endian);

            var one = new OneGetBoxAndEndian<QuadCustom_LineEntry, QuadCustom_LineStruct, QuadCustom_DataContent>
                (() => GetData().Get_QuadCustom_LineEntry(), endian, GetData);

            GenProperty_QuadCustom PP = new GenProperty_QuadCustom(one);

            //=====

            dataComponent.Property.Add(CommonAdvancedProps.GetInternalLineIDCategory(() => GetData().InternalID()));

            dataComponent.Property.Add(
                PrepropUtils.GetAllBytesOfTheLineWithUpdateGL<AdvancedProps_QuadCustom, QuadCustom_DataContent>(
                    GetData, "##QUADCUSTOM_FULL_ARRAY", ZFileConsts.QuadCustomLineArrayLength,
                    Get_Final_Prop_LineArray_DisplayName.WithOnlyEndianness(endian, ZFileConsts.QuadCustomLineArrayLength)
            ));

            //----------

            dataComponent.Property.Add(MakePartOfBytesLittleEndian(GetData));
            dataComponent.Property.Add(MakePartOfBytesBigEndian(GetData));

            dataComponent.Property.Add(MakeObjNameProp(GetData));

            //-----------
            {
                ExplicitCollapsingHeader color_Category = new ExplicitCollapsingHeader(() => LangText.Prop_Category_QuadCustomColor);
                var color_CPreprops = PP.CPrepropsList.Values.Where(a => a.Property != null && a.Category == Att_QuadCustom_Category.Color).OrderBy(a => a.Index);
                foreach (var item in color_CPreprops)
                {
                    color_Category.Children.Add(item.Property);
                    dataComponent.MultiSelection.MultiAdd(item);
                }
                dataComponent.Property.Add(color_Category);
            }
            //-----------


            //-----------
            {
                ExplicitCollapsingHeader TriggerZone_Category = new ExplicitCollapsingHeader(() => LangText.Prop_Category_TriggerZone);
                var TriggerZone_CPreprops = PP.CPrepropsList.Values.Where(a => a.Property != null && a.Category == Att_QuadCustom_Category.TriggerZone).OrderBy(a => a.Index);
                foreach (var item in TriggerZone_CPreprops)
                {
                    TriggerZone_Category.Children.Add(item.Property);
                    dataComponent.MultiSelection.MultiAdd(item);
                }
                dataComponent.Property.Add(TriggerZone_Category);
            }
            //-----------

            {
                ExplicitCollapsingHeader category = new ExplicitCollapsingHeader(() => LangText.Prop_Category_QuadCustomPosition);
                var cPreprops = PP.CPrepropsList.Values.Where(a => a.Property != null && a.Category == Att_QuadCustom_Category.PointPosition).OrderBy(a => a.Index);
                foreach (var item in cPreprops)
                {
                    category.Children.Add(item.Property);
                    dataComponent.MultiSelection.MultiAdd(item);
                }
                dataComponent.Property.Add(category);
            }

            {
                ExplicitCollapsingHeader category = new ExplicitCollapsingHeader(() => LangText.Prop_Category_QuadCustomPosition1div100);
                var cPreprops = PP.CPrepropsList.Values.Where(a => a.Property != null && a.Category == Att_QuadCustom_Category.PointPosition1Div100).OrderBy(a => a.Index);
                foreach (var item in cPreprops)
                {
                    category.Children.Add(item.Property);
                }
                dataComponent.Property.Add(category);
            }

            {
                ExplicitCollapsingHeader category = new ExplicitCollapsingHeader(() => LangText.Prop_Category_QuadCustomAngle);
                var cPreprops = PP.CPrepropsList.Values.Where(a => a.Property != null && a.Category == Att_QuadCustom_Category.PointAngle).OrderBy(a => a.Index);
                foreach (var item in cPreprops)
                {
                    category.Children.Add(item.Property);
                    dataComponent.MultiSelection.MultiAdd(item);
                }
                dataComponent.Property.Add(category);
            }

            {
                ExplicitCollapsingHeader category = new ExplicitCollapsingHeader(() => LangText.Prop_Category_QuadCustomScale);
                var cPreprops = PP.CPrepropsList.Values.Where(a => a.Property != null && a.Category == Att_QuadCustom_Category.PointScale).OrderBy(a => a.Index);
                foreach (var item in cPreprops)
                {
                    category.Children.Add(item.Property);
                    dataComponent.MultiSelection.MultiAdd(item);
                }
                dataComponent.Property.Add(category);
            }

            {
                ExplicitCollapsingHeader category = new ExplicitCollapsingHeader(() => LangText.Prop_Category_QuadCustomInfo);
                var cPreprops = PP.CPrepropsList.Values.Where(a => a.Property != null && a.Category == Att_QuadCustom_Category.PointInfo).OrderBy(a => a.Index);
                foreach (var item in cPreprops)
                {
                    category.Children.Add(item.Property);
                    dataComponent.MultiSelection.MultiAdd(item);
                }
                dataComponent.Property.Add(category);
            }

            //-----------

            dataComponent.Property.Add(CommonAdvancedProps.GetFloatTypeCategory());
            dataComponent.Property.Add(CommonAdvancedProps.Get_AdvancedOptions_Category());

            return dataComponent;
        }

        private static IProperty MakeObjNameProp(Func<QuadCustom_DataContent> GetData) 
        {
            ExplicitCollapsingHeader category = new ExplicitCollapsingHeader(() => LangText.Prop_QuadCustom_ObjectName_Category);

            Utf8TextWidget widget = new Utf8TextWidget("##QuadCustomObjectName");

            Func<Utf8ToWrite> getter = () => GetData().GetAdvancedProps().ReturnObjectName(GetData().InternalID());

            Func<ReadOnlySpan<char>> label = () => LangText.Prop_QuadCustom_ObjectName_DisplayName;
            Func<ReadOnlySpan<char>> desc = () => LangText.Prop_QuadCustom_ObjectName_Description;
            BasicDescriptionTooltip tooltip = new BasicDescriptionTooltip(label, desc);

            IProperty field = new ValueProperty<Utf8ToWrite>(
                label,
                getter, null,
                widget.Draw,
                tooltip.SetTooltip
                );

            category.Children.Add(field);

            return category;
        }

        private static IProperty MakePartOfBytesLittleEndian(Func<QuadCustom_DataContent> GetData)
        {
            string label = $"{LangText.Prop_Category_QuadCustom_PartOfBytes} {{Little Endian}}";
            ExplicitCollapsingHeader category = new ExplicitCollapsingHeader(() => label);

            void gerateProp(int start, int length, string guiID, string label)
            {
                Func<Span<byte>, int> getter = (Span<byte> fillMe) => 
                {
                    return GetData().GetAdvancedProps().Adv_ReturnLine_AnyOffset(GetData().InternalID(), start, fillMe.Slice(0, length));
                }; 
                Action<ReadOnlySpan<byte>> setter = (value) =>
                {
                    GetData().GetAdvancedProps().Adv_SetLine_AnyOffset(GetData().InternalID(), start, value.Slice(0, length));
                    Viewport3D.UpdateSceneGL();
                    ViewportPanel.To_Want_Update_MoveObjSelection();
                    ViewportPanel.To_Want_Update_OrbitCamera();
                };
                category.Children.Add(CommonAdvancedProps.GetBytesOfAnyArray(guiID, length, label, getter, setter, () => SimpleEndianBinaryIO.Endianness.LittleEndian));
            };

            gerateProp(0, 48, "##QuadCustom_TriggerZoneArray_LittleEndian", LangText.Prop_Category_QuadCustom_TriggerZoneArray);
            gerateProp(48, 12, "##QuadCustom_PositionArray_LittleEndian", LangText.Prop_Category_QuadCustom_PositionArray);
            gerateProp(60, 12, "##QuadCustom_AngleArray_LittleEndian", LangText.Prop_Category_QuadCustom_AngleArray);
            gerateProp(72, 12, "##QuadCustom_ScaleArray_LittleEndian", LangText.Prop_Category_QuadCustom_ScaleArray);

            return category;
        }

        private static IProperty MakePartOfBytesBigEndian(Func<QuadCustom_DataContent> GetData)
        {
            string label = $"{LangText.Prop_Category_QuadCustom_PartOfBytes} {{Big Endian}}";
            ExplicitCollapsingHeader category = new ExplicitCollapsingHeader(() => label);

            void gerateProp(int start, int length, string guiID, string label, Action< Span<byte>> flipParse)
            {
                Func<Span<byte>, int> getter = (Span<byte> fillMe) =>
                {
                    int finalLength = GetData().GetAdvancedProps().Adv_ReturnLine_AnyOffset(GetData().InternalID(), start, fillMe.Slice(0, length));
                    flipParse(fillMe);
                    return finalLength;
                };

                Action<ReadOnlySpan<byte>> setter = (value) =>
                {
                    Span<byte> temp = stackalloc byte[length];
                    value.CopyTo(temp);
                    flipParse(temp);
                    GetData().GetAdvancedProps().Adv_SetLine_AnyOffset(GetData().InternalID(), start, temp.Slice(0, length));
                    Viewport3D.UpdateSceneGL();
                    ViewportPanel.To_Want_Update_MoveObjSelection();
                    ViewportPanel.To_Want_Update_OrbitCamera();
                };
                category.Children.Add(CommonAdvancedProps.GetBytesOfAnyArray(guiID, length, label, getter, setter, () => SimpleEndianBinaryIO.Endianness.BigEndian));
            }
            ;

            var fliper = (Span<byte> arr, ref byte temp, int start) => 
            {
                temp = arr[start];
                arr[start] = arr[start + 3];
                arr[start + 3] = temp;
                temp = arr[start + 1];
                arr[start + 1] = arr[start + 2];
                arr[start + 2] = temp;
            };

            var flipTriggerZone = (Span<byte> arr) =>
            {
                byte temp = 0;
                fliper(arr, ref temp, 0x04);
                fliper(arr, ref temp, 0x08);
                fliper(arr, ref temp, 0x0C);
                fliper(arr, ref temp, 0x10);
                fliper(arr, ref temp, 0x14);
                fliper(arr, ref temp, 0x18);
                fliper(arr, ref temp, 0x1C);
                fliper(arr, ref temp, 0x20);
                fliper(arr, ref temp, 0x24);
                fliper(arr, ref temp, 0x28);
                fliper(arr, ref temp, 0x2C);
            };

            var flipPosAngleScale = (Span<byte> arr) =>
            {
                byte temp = 0;
                fliper(arr, ref temp, 0x0);
                fliper(arr, ref temp, 0x4);
                fliper(arr, ref temp, 0x8);
            };

            gerateProp(0, 48, "##QuadCustom_TriggerZoneArray_BigEndian", LangText.Prop_Category_QuadCustom_TriggerZoneArray, flipTriggerZone);
            gerateProp(48, 12, "##QuadCustom_PositionArray_BigEndian", LangText.Prop_Category_QuadCustom_PositionArray, flipPosAngleScale);
            gerateProp(60, 12, "##QuadCustom_AngleArray_BigEndian", LangText.Prop_Category_QuadCustom_AngleArray, flipPosAngleScale);
            gerateProp(72, 12, "##QuadCustom_ScaleArray_BigEndian", LangText.Prop_Category_QuadCustom_ScaleArray, flipPosAngleScale);

            return category;
        }

        private unsafe class GenProperty_QuadCustom : GenerateProperty<QuadCustom_LineEntry, QuadCustom_LineStruct, QuadCustom_DataContent, Att_QuadCustom_Category>
        {
            public GenProperty_QuadCustom(IGetBoxAndEndian<QuadCustom_LineEntry, QuadCustom_LineStruct, QuadCustom_DataContent> getBE) : base(getBE)
            {
                InitNewPropertys();
                MakeAdvancedProps();
            }

            protected override bool EnableToLoadFieldUsingCustomCondition(FieldInfo field, Attribute[] parentsAttributes)
            {
                return true;
            }

            protected override Att_QuadCustom_Category GetCategory(FieldInfo field, Attribute[] parentsAttributes)
            {
                Define_QuadCustom_CategoryAttribute category = (Define_QuadCustom_CategoryAttribute)parentsAttributes?.Where(a => a is Define_QuadCustom_CategoryAttribute)?.LastOrDefault();

                category = field.GetCustomAttribute<Define_QuadCustom_CategoryAttribute>() ?? category;

                if (category != null)
                {
                    return category.Category;
                }

                return Att_QuadCustom_Category.NONE;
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
                CommonAdvancedProps.CreateTriggerZone_Category_Tag_List_Field(GetDisplayNameEndWithList, CPrepropsList);
                CommonAdvancedProps.CreateList_Field_For_Prop<Att_QuadCustom_Category, byte, ContainerForListBox<byte>>("PointStatus__QuadCustom", GetDisplayNameEndWithList, CPrepropsList, () => ListBoxPropData.QuadCustomPointStatus_List);

                { //Color_RGB__QuadCustom
                    string propName = "Color_RGB__QuadCustom";
                    CPrepropsList.TryGetValue(propName, out var Color_RGB);
                    if (Color_RGB?.Preprop is Preprop<ByteArray3> preprop)
                    {
                        DescriptionTooltip descriptionTooltip = new DescriptionTooltip(preprop.label, preprop.offsetDesc, preprop.pathTag, preprop.description);

                        var getter = preprop.getter;
                        var setter = preprop.setter;

                        Func<SysVector3> getColor = () => new SysVector3(getter().GetValue()[0] / 255f, getter().GetValue()[1] / 255f, getter().GetValue()[2] / 255f);
                        Action<SysVector3> setColor = (value) => {

                            ByteArray3 array = new ByteArray3();
                            array.SetValue([(byte)(value.X * 255), (byte)(value.Y * 255), (byte)(value.Z * 255)]);
                            setter(array);
                        };

                        ColorWidget colorWidget = new ColorWidget($"##Color_{Color_RGB.FieldName}");

                        IProperty newProperty = new LeftColorWithValueProperty<ByteArray3, SysVector3>(
                            preprop.label, 
                            preprop.getter, 
                            preprop.setter, 
                            preprop.drawFunc,
                            getColor, setColor, colorWidget.DrawColorEdit3,
                            descriptionTooltip.SetTooltip, 
                            preprop.isReadOnly, 
                            preprop.isVisible, 
                            preprop.indentText);


                        var newCProp = new CPreprop<Att_QuadCustom_Category>(propName, 
                            Color_RGB.Index, 
                            Color_RGB.FieldInfo, 
                            Color_RGB.ParentsAttributes, 
                            Color_RGB.Category,
                            Color_RGB.Preprop, 
                            newProperty, 
                            Color_RGB.IndexList, 
                            Color_RGB.MultiSelectionInfo, 
                            Color_RGB.GetSetMethods);
                        CPrepropsList[propName] = newCProp;
                    }

                } //Color_RGB__QuadCustom

                { // pos 1/100 
                
                    void createPos1Div100(string fieldName)
                    {
                        CPrepropsList.TryGetValue(fieldName, out var posCPreprop);
                        if (posCPreprop?.Preprop is Preprop<ufloat> preprop)
                        {
                            string newFieldName = $"{fieldName}_1Div100";
                            FakeFieldInfo fakeFieldInfo = new FakeFieldInfo(newFieldName, typeof(ufloat));
                            var label = GetDisplayNameForField(fakeFieldInfo, null);
                            var desc = GetDescriptionFunc(fakeFieldInfo);
                            var pathTag = GetPathTagFunc([newFieldName]);

                            DescriptionTooltip descriptionTooltip = new DescriptionTooltip(label, null, pathTag, desc);

                            var getter = preprop.getter;
                            var setter = preprop.setter;

                            Func<ufloat> get = () =>
                            {
                                var val = new ufloat();
                                val.SetFloat(getter().GetFloat() / 100);
                                return val;
                            };
                          
                            Action<ufloat> set = (value) => {
                                var val = new ufloat();
                                val.SetFloat(value.GetFloat() * 100);
                                setter(val);
                            };

                            AdvWidget advWidget = new AdvWidget($"##Prop__{newFieldName}");

                            IProperty newProperty = new ValueProperty<ufloat>(
                                label, 
                                get, set,
                                advWidget.DrawUFloat, descriptionTooltip.SetTooltip,
                                preprop.isReadOnly, preprop.isVisible, preprop.indentText);


                            var newCProp = new CPreprop<Att_QuadCustom_Category>(newFieldName,
                                posCPreprop.Index,
                                fakeFieldInfo,
                                [],
                                Att_QuadCustom_Category.PointPosition1Div100,
                                null, newProperty,
                                posCPreprop.IndexList,
                                null,
                                null);

                            CPrepropsList.Add(newFieldName, newCProp);

                        }
                    }

                    DinamicChangeBaseDisplayName = (FieldInfo field, ref string baseDisplayName) => 
                    {
                        baseDisplayName = baseDisplayName.Replace("1Div100", "1/100");
                    };

                    createPos1Div100("Object_Position_X");
                    createPos1Div100("Object_Position_Y");
                    createPos1Div100("Object_Position_Z");

                    DinamicChangeBaseDisplayName = null;
                } // pos 1/100 


                { //PointModelID__QuadCustom.List
                    string propName = "PointModelID__QuadCustom";
                    string newName  = "PointModelID__QuadCustom.List";
                    CPrepropsList.TryGetValue(propName, out var PointModelID);
                    if (PointModelID?.Preprop is Preprop<uint> preprop)
                    {
                        Func<uint> baseGet = preprop.getter;
                        Func<long> getCC = () => baseGet();
                        Action<uint> baseSet = preprop.setter;
                        Action<long> setCC = (value) => baseSet((uint)value);

                        Action onClick = () => { SearchPopup.SetChangeableContainer(getCC, setCC, ListBoxPropData.YieldQuadCustomModelIDFromList); SearchPopup.ShowSearchPopup = true; };

                        Func<ReadOnlySpan<char>> labelForList = GetDisplayNameEndWithList(PointModelID.FieldInfo);
                        DescriptionTooltip descriptionTooltipForList = new DescriptionTooltip(labelForList, preprop.offsetDesc, preprop.pathTag, preprop.description);

                        IProperty propertyForList = new LeftButtonWithValueWithListProperty<uint, ContainerForListBox<uint>>(
                           labelForList, onClick, preprop.getter, preprop.setter,
                           ListWidget.Draw,
                           () => ListBoxPropData.QuadCustomModelID_List,
                           descriptionTooltipForList.SetTooltip,
                           preprop.isReadOnly,
                           preprop.isVisible,
                           preprop.indentText
                           );

                        var newCPropForList = new CPreprop<Att_QuadCustom_Category>(newName, PointModelID.Index, PointModelID.FieldInfo, PointModelID.ParentsAttributes, PointModelID.Category, PointModelID.Preprop, propertyForList, PointModelID.IndexList);
                        CPrepropsList.Add(newName, newCPropForList);
                    }

                } //PointModelID__QuadCustom.List
            }

            private delegate void DelegateChangeBaseDisplayName(FieldInfo field, ref string baseDisplayName); 
            private DelegateChangeBaseDisplayName DinamicChangeBaseDisplayName = null;

            protected override void ChangeBaseDisplayName(FieldInfo field, ref string baseDisplayName)
            {
                DinamicChangeBaseDisplayName?.Invoke(field, ref baseDisplayName);
            }

        }

    }
}
