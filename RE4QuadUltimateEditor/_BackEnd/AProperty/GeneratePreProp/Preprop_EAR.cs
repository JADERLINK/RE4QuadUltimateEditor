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
    public static class Preprop_EAR
    {
        public static DataComponent GetDataComponent(Func<My_EAR_DataContent> GetData)
        {
            DataComponent dataComponent = PrepropUtils.InitDataComponent<AdvancedProps_EAR, My_EAR_DataContent>(GetData, out var endian);

            var one = new OneGetBoxAndEndian<My_EAR_LineEntry, My_EAR_LineStruct, My_EAR_DataContent>
                (() => GetData().GetMy_EAR_LineEntry(), endian, GetData);

            GenProperty_EAR PP = new GenProperty_EAR(one);

            //==

            dataComponent.Property.Add(CommonAdvancedProps.GetInternalLineIDCategory(() => GetData().InternalID()));

            dataComponent.Property.Add(
                PrepropUtils.GetAllBytesOfTheLineWithUpdateGL<AdvancedProps_EAR, My_EAR_DataContent>(
                    GetData, "##EAR_FULL_ARRAY", ZFileConsts.LineArrayLength_EAR,
                    Get_Final_Prop_LineArray_DisplayName.WithOnlyEndianness(endian, ZFileConsts.LineArrayLength_EAR)
            ));

            //-----

            ExplicitCollapsingHeader Indexs_Category = new ExplicitCollapsingHeader(() => LangText.Node_EAR);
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


        private unsafe class GenProperty_EAR : GenerateProperty<My_EAR_LineEntry, My_EAR_LineStruct, My_EAR_DataContent, Att_ESAR_Category>
        {
            public GenProperty_EAR(IGetBoxAndEndian<My_EAR_LineEntry, My_EAR_LineStruct, My_EAR_DataContent> getBE) : base(getBE)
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
