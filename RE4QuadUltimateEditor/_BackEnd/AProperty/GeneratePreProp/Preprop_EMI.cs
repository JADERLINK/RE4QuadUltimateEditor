using AProperty.GeneratePreProp.common;
using AProperty.ManageProp;
using AProperty.ZDatasets;
using Archives.ZAttributes.SpecificProps.Double;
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
    public static class Preprop_EMI
    {
        public static DataComponent GetDataComponent(DoublePropType propType, Func<My_EMI_DataContent> GetData)
        {
            DataComponent dataComponent = PrepropUtils.InitDataComponent<AdvancedProps_EMI, My_EMI_DataContent>(GetData, out var endian);

            var one = new OneGetBoxAndEndian<My_EMI_LineEntry, My_EMI_LineStruct, My_EMI_DataContent>
                (() => GetData().GetMy_EMI_LineEntry(), endian, GetData);

            GenProperty_EMI PP = new GenProperty_EMI(one, propType);

            //==

            dataComponent.Property.Add(CommonAdvancedProps.GetInternalLineIDCategory(() => GetData().InternalID()));

            dataComponent.Property.Add(
                PrepropUtils.GetAllBytesOfTheLineWithUpdateGL<AdvancedProps_EMI, My_EMI_DataContent>(
                    GetData, "##EMI_FULL_ARRAY", ZFileConsts.LineArrayLength_EMI,
                    Get_Final_Prop_LineArray_DisplayName.For_IsRe4Version3(() => GetData().GetIsRe4Version3(), ZFileConsts.LineArrayLength_EMI)
            ));

            //-----------

            AttDoubleCategory emi = AttDoubleCategory.NONE;
            switch (propType)
            {
                case DoublePropType.UHD: emi = AttDoubleCategory.UHD; break;
                case DoublePropType.PS2: emi = AttDoubleCategory.PS2; break;
            }

            ExplicitCollapsingHeader EMI_Category = new ExplicitCollapsingHeader(() => LangText.Node_EMI);
            var EMI_CPreprops = PP.CPrepropsList.Values.Where(a => a.Property != null && a.Category == emi).OrderBy(a => a.Index);
            foreach (var item in EMI_CPreprops)
            {
                EMI_Category.Children.Add(item.Property);
                dataComponent.MultiSelection.MultiAdd(item);
            }
            dataComponent.Property.Add(EMI_Category);

            //-----------

            ExplicitCollapsingHeader UNK_Category = new ExplicitCollapsingHeader(() => LangText.Prop_Category_PADDING, null, null, true, false);
            var UNK_CPreprops = PP.CPrepropsList.Values.Where(a => a.Property != null && a.Category == AttDoubleCategory.UNK_PADDING).OrderBy(a => a.Index);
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


        private unsafe class GenProperty_EMI : GenerateProperty<My_EMI_LineEntry, My_EMI_LineStruct, My_EMI_DataContent, AttDoubleCategory>
        {
            private readonly DoublePropType _PropType;

            public GenProperty_EMI(IGetBoxAndEndian<My_EMI_LineEntry, My_EMI_LineStruct, My_EMI_DataContent> getBE, DoublePropType propType) : base(getBE)
            {
                _PropType = propType;
                InitNewPropertys();
            }

            protected override bool EnableToLoadFieldUsingCustomCondition(FieldInfo field, Attribute[] parentsAttributes)
            {
                DefineDoublePropTypeAttribute proptype = (DefineDoublePropTypeAttribute)parentsAttributes?.Where(a => a is DefineDoublePropTypeAttribute)?.LastOrDefault();

                proptype = field.GetCustomAttribute<DefineDoublePropTypeAttribute>() ?? proptype;

                if (proptype != null && _PropType == DoublePropType.UHD && proptype.PropType == DoublePropType.PS2)
                {
                    return false;
                }

                if (proptype != null && _PropType == DoublePropType.PS2 && proptype.PropType == DoublePropType.UHD)
                {
                    return false;
                }

                return true;
            }

            protected override AttDoubleCategory GetCategory(FieldInfo field, Attribute[] parentsAttributes)
            {
                DefineDoubleCategoryAttribute category = (DefineDoubleCategoryAttribute)parentsAttributes?.Where(a => a is DefineDoubleCategoryAttribute)?.LastOrDefault();

                category = field.GetCustomAttribute<DefineDoubleCategoryAttribute>() ?? category;

                if (category != null)
                {
                    return category.Category;
                }

                return AttDoubleCategory.NONE;
            }

            protected override Func<bool> GetIsReadOnlyFunc(FieldInfo field, Attribute[] parentsAttributes)
            {
                return base.GetIsReadOnlyFunc(field, parentsAttributes);
            }

            protected override Func<bool> GetIsVisibleFunc(FieldInfo field, Attribute[] parentsAttributes)
            {
                return base.GetIsVisibleFunc(field, parentsAttributes);
            }

        }
    }
}
