using AProperty.GeneratePreProp.common;
using AProperty.ManageProp;
using AProperty.ZDatasets;
using Archives.ZAttributes.SpecificProps.Category;
using Archives.ZFiles;
using Archives.ZStructs;
using PropertyGrid.Drawers.Explicit;
using PropertyGrid.Drawers.Widget;
using Re4QuadLangSRC;
using Re4QuadSRC;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace AProperty.GeneratePreProp
{
    public static class Preprop_FSE
    {
        public static DataComponent GetDataComponent(Func<My_FSE_DataContent> GetData)
        {
            DataComponent dataComponent = PrepropUtils.InitDataComponent<AdvancedProps_FSE, My_FSE_DataContent>(GetData, out var endian);

            var one = new OneGetBoxAndEndian<My_FSE_LineEntry, My_FSE_LineStruct, My_FSE_DataContent>
                (() => GetData().GetMy_FSE_LineEntry(), endian, GetData);

            GenProperty_FSE PP = new GenProperty_FSE(one);

            //==

            dataComponent.Property.Add(CommonAdvancedProps.GetInternalLineIDCategory(() => GetData().InternalID()));

            dataComponent.Property.Add(
                PrepropUtils.GetAllBytesOfTheLineWithUpdateGL<AdvancedProps_FSE, My_FSE_DataContent>(
                    GetData, "##FSE_FULL_ARRAY", ZFileConsts.LineArrayLength_FSE,
                    Get_Final_Prop_LineArray_DisplayName.WithOnlyEndianness(endian, ZFileConsts.LineArrayLength_FSE))
            );

            //-----------

            ExplicitCollapsingHeader Indexs_Category = new ExplicitCollapsingHeader(() => LangText.Node_FSE);
            var Indexs_CPreprops = PP.CPrepropsList.Values.Where(a => a.Property != null && a.Category.category == Att_FSE_Category.FSE).OrderBy(a => a.Index);
            foreach (var item in Indexs_CPreprops)
            {
                Indexs_Category.Children.Add(item.Property);
                dataComponent.MultiSelection.MultiAdd(item);
            }
            dataComponent.Property.Add(Indexs_Category);

            //-----------


            //-----------
            {
                ExplicitCollapsingHeader TriggerZone_Category = new ExplicitCollapsingHeader(() => LangText.Prop_Category_TriggerZone);
                var TriggerZone_CPreprops = PP.CPrepropsList.Values.Where(a => a.Property != null && a.Category.category == Att_FSE_Category.TriggerZone).OrderBy(a => a.Index);
                foreach (var item in TriggerZone_CPreprops)
                {
                    TriggerZone_Category.Children.Add(item.Property);
                    dataComponent.MultiSelection.MultiAdd(item);
                }
                dataComponent.Property.Add(TriggerZone_Category);
            }
            //-----------


            //-----------
            { // Props
                Func<ReadOnlySpan<char>> SpecificSubTypeLabel = () => {
                    var type = GetFSE_SubType(GetData()?.GetMy_FSE_LineEntry());
                    if (ListBoxPropData.FSE_Type_List?.Dic?.TryGetValue(type, out string label) ?? false)
                    {
                        return label;
                    }
                    return LangText.ListBox_FSE_Type_Unknown;
                };


                ExplicitCollapsingHeader SpecificSubType_Category = new ExplicitCollapsingHeader(SpecificSubTypeLabel);
                var SpecificSubType_CPreprops = PP.CPrepropsList.Values.Where(a => a.Property != null && (a.Category.category == Att_FSE_Category.SpecificSubType || a.Category.category == Att_FSE_Category.SubType_Unknown)).OrderBy(a => a.Index);
                foreach (var item in SpecificSubType_CPreprops)
                {
                    SpecificSubType_Category.Children.Add(item.Property);
                }
                dataComponent.Property.Add(SpecificSubType_Category);
            }

            { // para usar no multi selection
                var SpecificSubType_CPreprops = PP.CPrepropsList.Values.Where(a => a.Property != null && (a.Category.category == Att_FSE_Category.SpecificSubType || a.Category.category == Att_FSE_Category.SubType_Unknown)).OrderBy(SpecificSubTypeOrderByFunc);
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

        private static string SpecificSubTypeOrderByFunc<T>(CPreprop<T> a)
        {

            var def = a.ParentsAttributes.Where(b => b is Define_FSE_CategoryAttribute)?.LastOrDefault() as Define_FSE_CategoryAttribute;
            def = a.FieldInfo.GetCustomAttribute<Define_FSE_CategoryAttribute>() ?? def;

            string type = def?.SubType.ToString() ?? "";

            return type + "_" + a.Index.ToString("D4");
        }

        #nullable enable
        private static FSE_SubType GetFSE_SubType(My_FSE_LineEntry? lineEntry)
        {
            if (lineEntry != null && lineEntry.Value.FSE.FSE_Type <= 3)
            {
                return (FSE_SubType)lineEntry.Value.FSE.FSE_Type;
            }

            return FSE_SubType.SubType_Unknown;
        }
        #nullable disable

        private unsafe class GenProperty_FSE : GenerateProperty<My_FSE_LineEntry, My_FSE_LineStruct, My_FSE_DataContent, (Att_FSE_Category category, FSE_SubType subType)>
        {
            public Dictionary<string, FuncContainer<bool>> IsVisibleFuncs { get; } = [];

            public GenProperty_FSE(IGetBoxAndEndian<My_FSE_LineEntry, My_FSE_LineStruct, My_FSE_DataContent> getBE) : base(getBE)
            {
                InitNewPropertys();
                MakeAdvancedProps();
                DefineIsVisibleFuncs();
            }

            protected override bool EnableToLoadFieldUsingCustomCondition(FieldInfo field, Attribute[] parentsAttributes)
            {
                return true;
            }

            protected override (Att_FSE_Category category, FSE_SubType subType) GetCategory(FieldInfo field, Attribute[] parentsAttributes)
            {
                Define_FSE_CategoryAttribute category = (Define_FSE_CategoryAttribute)parentsAttributes?.Where(a => a is Define_FSE_CategoryAttribute)?.LastOrDefault();

                category = field.GetCustomAttribute<Define_FSE_CategoryAttribute>() ?? category;

                if (category != null)
                {
                    return (category.Category, category.SubType);
                }

                return (Att_FSE_Category.NONE, FSE_SubType.SubType_Unknown);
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

                { //FSE_Type.List
                    string propName = "FSE_Type";
                    string newName = "FSE_Type.List";
                    CPrepropsList.TryGetValue(propName, out var foundedProp);
                    if (foundedProp?.Preprop is Preprop<byte> preprop)
                    {
                        Func<ReadOnlySpan<char>> label = GetDisplayNameEndWithList(foundedProp.FieldInfo);

                        Func<FSE_SubType> get = delegate ()
                        {
                            byte v = preprop.getter();
                            if (v <= 3) { return (FSE_SubType)v; }
                            return FSE_SubType.SubType_Unknown;
                        };
                        Action<FSE_SubType> set = (value) =>
                        {
                            preprop.setter((byte)value);
                        };

                        DescriptionTooltip descriptionTooltip = new DescriptionTooltip(label, preprop.offsetDesc, preprop.pathTag, preprop.description);
                        IProperty property = new ValueWithListProperty<FSE_SubType, ICustomList<FSE_SubType>>(
                            label, get, set,
                            ListWidget.Draw,
                            () => ListBoxPropData.FSE_Type_List,
                            descriptionTooltip.SetTooltip,
                            preprop.isReadOnly,
                            preprop.isVisible,
                            preprop.indentText
                            );

                        var newCProp = new CPreprop<(Att_FSE_Category category, FSE_SubType subType)>(newName, foundedProp.Index, foundedProp.FieldInfo, foundedProp.ParentsAttributes, foundedProp.Category, preprop, property, foundedProp.IndexList);
                        CPrepropsList.Add(newName, newCProp);
                    }
                } //FSE_Type.List

            }

            private void DefineIsVisibleFuncs()
            {
                var GetBox = getBE.GetBox;

                //step1
                var SpecificSubType_With_DefineSpecialTypeSubCategory = CPrepropsList.Values.Where(a => {
                    if (a.Category.category == Att_FSE_Category.SpecificSubType || a.Category.category == Att_FSE_Category.SubType_Unknown)
                    {
                        var def = a.ParentsAttributes.Where(b => b is Define_FSE_CategoryAttribute)?.LastOrDefault() as Define_FSE_CategoryAttribute;
                        def = a.FieldInfo.GetCustomAttribute<Define_FSE_CategoryAttribute>() ?? def;
                        return def != null;
                    }
                    return false;
                });

                foreach (var CProprop in SpecificSubType_With_DefineSpecialTypeSubCategory)
                {
                    var def = CProprop.ParentsAttributes.Where(b => b is Define_FSE_CategoryAttribute)?.LastOrDefault() as Define_FSE_CategoryAttribute;
                    def = CProprop.FieldInfo.GetCustomAttribute<Define_FSE_CategoryAttribute>() ?? def;

                    var AllowedType = def.SubType;

                    Func<bool> isVisible = () => {
                        return AllowedType == GetFSE_SubType(GetBox());
                    };

                    if (IsVisibleFuncs.TryGetValue(CProprop.FieldName, out var container))
                    {
                        container.SetFunc(isVisible);
                    }
                }


                // step2
                var SpecificSubType_CPreprops = CPrepropsList.Values.Where(a => a.Category.category == Att_FSE_Category.SpecificSubType).OrderBy(a => a.Index);

                Dictionary<int, HashSet<FSE_SubType>> usedArea = new Dictionary<int, HashSet<FSE_SubType>>();
                foreach (FSE_SubType key in ListBoxPropData.FSE_Type_List.Dic.Keys)
                {
                    var propsOfType = SpecificSubType_CPreprops.Where(a => {
                        var def = a.ParentsAttributes.Where(b => b is Define_FSE_CategoryAttribute)?.LastOrDefault() as Define_FSE_CategoryAttribute;
                        def = a.FieldInfo.GetCustomAttribute<Define_FSE_CategoryAttribute>() ?? def;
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
                                usedArea[index] = new HashSet<FSE_SubType>();
                            }
                            usedArea[index].Add(key);
                        }
                    }
                }

                // step3
                Dictionary<string, HashSet<FSE_SubType>> DefineSpecialTypeUndefinedToDisable = new Dictionary<string, HashSet<FSE_SubType>>();

                var SpecificSubType_With_DefineSpecialTypeUndefined = CPrepropsList.Values.Where(a => {
                    if (a.Category.category == Att_FSE_Category.SubType_Unknown)
                    {
                        var def = a.ParentsAttributes.Where(b => b is Define_FSE_CategoryAttribute)?.LastOrDefault() as Define_FSE_CategoryAttribute;
                        def = a.FieldInfo.GetCustomAttribute<Define_FSE_CategoryAttribute>() ?? def;
                        return def != null;
                    }
                    return false;
                });

                foreach (var CProprop in SpecificSubType_With_DefineSpecialTypeUndefined)
                {
                    DefineSpecialTypeUndefinedToDisable[CProprop.FieldName] = new HashSet<FSE_SubType>();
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
                        return usedsType.Contains(GetFSE_SubType(GetBox())) == false;
                    };

                    if (IsVisibleFuncs.TryGetValue(item.Key, out var container))
                    {
                        container.SetFunc(isVisible);
                    }

                }

            }
        }

    }
}
