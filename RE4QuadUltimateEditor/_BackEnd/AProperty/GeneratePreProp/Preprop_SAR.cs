using AProperty.GeneratePreProp.common;
using AProperty.ManageProp;
using AProperty.ZDatasets;
using Archives.ZAttributes.SpecificProps.Category;
using Archives.ZFiles;
using Archives.ZStructs;
using PropertyGrid.Drawers.Explicit;
using Re4QuadLangSRC;
using Re4QuadSRC;
using System;
using System.Linq;
using System.Reflection;

namespace AProperty.GeneratePreProp
{
    public static class Preprop_SAR
    {
        public static DataComponent GetDataComponent(Func<My_SAR_DataContent> GetData)
        {
            DataComponent dataComponent = PrepropUtils.InitDataComponent<AdvancedProps_SAR, My_SAR_DataContent>(GetData, out var endian);

            var one = new OneGetBoxAndEndian<My_SAR_LineEntry, My_SAR_LineStruct, My_SAR_DataContent>
                (() => GetData().GetMy_SAR_LineEntry(), endian, GetData);

            GenProperty_SAR PP = new GenProperty_SAR(one);

            //==

            dataComponent.Property.Add(CommonAdvancedProps.GetInternalLineIDCategory(() => GetData().InternalID()));

            dataComponent.Property.Add(
                PrepropUtils.GetAllBytesOfTheLineWithUpdateGL<AdvancedProps_SAR, My_SAR_DataContent>(
                    GetData, "##SAR_FULL_ARRAY", ZFileConsts.LineArrayLength_SAR,
                    Get_Final_Prop_LineArray_DisplayName.WithOnlyEndianness(endian, ZFileConsts.LineArrayLength_SAR)
            ));

            //-----------

            ExplicitCollapsingHeader Indexs_Category = new ExplicitCollapsingHeader(() => LangText.Node_SAR);
            var Indexs_CPreprops = PP.CPrepropsList.Values.Where(a => a.Property != null && a.Category == Att_ESAR_Category.Indexs).OrderBy(a => a.Index);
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
                var TriggerZone_CPreprops = PP.CPrepropsList.Values.Where(a => a.Property != null && a.Category == Att_ESAR_Category.TriggerZone).OrderBy(a => a.Index);
                foreach (var item in TriggerZone_CPreprops)
                {
                    TriggerZone_Category.Children.Add(item.Property);
                    dataComponent.MultiSelection.MultiAdd(item);
                }
                dataComponent.Property.Add(TriggerZone_Category);
            }
            //-----------

            //-----------

            ExplicitCollapsingHeader UNK_Category = new ExplicitCollapsingHeader(() => LangText.Prop_Category_UNK_VALUES, null, null, true, false);
            var UNK_CPreprops = PP.CPrepropsList.Values.Where(a => a.Property != null && a.Category == Att_ESAR_Category.UnknownValues).OrderBy(a => a.Index);
            foreach (var item in UNK_CPreprops)
            {
                UNK_Category.Children.Add(item.Property);
                dataComponent.MultiSelection.MultiAdd(item);
            }
            dataComponent.Property.Add(UNK_Category);

            //-----------

            dataComponent.Property.Add(CommonAdvancedProps.GetFloatTypeCategory());
            dataComponent.Property.Add(CommonAdvancedProps.Get_AdvancedOptions_Category());

            return dataComponent;
        }


        private unsafe class GenProperty_SAR : GenerateProperty<My_SAR_LineEntry, My_SAR_LineStruct, My_SAR_DataContent, Att_ESAR_Category>
        {
            public GenProperty_SAR(IGetBoxAndEndian<My_SAR_LineEntry, My_SAR_LineStruct, My_SAR_DataContent> getBE) : base(getBE)
            {
                InitNewPropertys();
                MakeAdvancedProps();
            }

            protected override bool EnableToLoadFieldUsingCustomCondition(FieldInfo field, Attribute[] parentsAttributes)
            {
                return true;
            }

            protected override Att_ESAR_Category GetCategory(FieldInfo field, Attribute[] parentsAttributes)
            {
                Define_ESAR_CategoryAttribute category = (Define_ESAR_CategoryAttribute)parentsAttributes?.Where(a => a is Define_ESAR_CategoryAttribute)?.LastOrDefault();

                category = field.GetCustomAttribute<Define_ESAR_CategoryAttribute>() ?? category;

                if (category != null)
                {
                    return category.Category;
                }

                return Att_ESAR_Category.Indexs;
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
            }
        }
    }
}
