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
    public static class Preprop_ESE
    {
        public static DataComponent GetDataComponent(DoublePropType propType, Func<My_ESE_DataContent> GetData)
        {
            DataComponent dataComponent = PrepropUtils.InitDataComponent<AdvancedProps_ESE, My_ESE_DataContent>(GetData, out var endian);

            var one = new OneGetBoxAndEndian<My_ESE_LineEntry, My_ESE_LineStruct, My_ESE_DataContent>
                (() => GetData().GetMy_ESE_LineEntry(), endian, GetData);

            GenProperty_ESE PP = new GenProperty_ESE(one, propType);

            //====

            dataComponent.Property.Add(CommonAdvancedProps.GetInternalLineIDCategory(() => GetData().InternalID()));

            int length = propType == DoublePropType.PS2 ? ZFileConsts.LineArrayLength_ESE_PS2 : ZFileConsts.LineArrayLength_ESE_UHD;

            dataComponent.Property.Add(
                PrepropUtils.GetAllBytesOfTheLineWithUpdateGL<AdvancedProps_ESE, My_ESE_DataContent>(
                    GetData, "##ESE_FULL_ARRAY", length,
                    Get_Final_Prop_LineArray_DisplayName.For_IsRe4Version3(() => GetData().GetIsRe4Version3(), length)
            ));

            //-----------

            AttDoubleCategory ese = AttDoubleCategory.NONE;
            switch (propType)
            {
                case DoublePropType.UHD: ese = AttDoubleCategory.UHD; break;
                case DoublePropType.PS2: ese = AttDoubleCategory.PS2; break;
            }

            ExplicitCollapsingHeader EMI_Category = new ExplicitCollapsingHeader(() => LangText.Node_ESE);
            var EMI_CPreprops = PP.CPrepropsList.Values.Where(a => a.Property != null && a.Category == ese).OrderBy(a => a.Index);
            foreach (var item in EMI_CPreprops)
            {
                EMI_Category.Children.Add(item.Property);
                dataComponent.MultiSelection.MultiAdd(item);
            }
            dataComponent.Property.Add(EMI_Category);

            dataComponent.Property.Add(CommonAdvancedProps.GetFloatTypeCategory());
            dataComponent.Property.Add(CommonAdvancedProps.Get_AdvancedOptions_Category());


            return dataComponent;
        }


        private unsafe class GenProperty_ESE : GenerateProperty<My_ESE_LineEntry, My_ESE_LineStruct, My_ESE_DataContent, AttDoubleCategory>
        {
            private readonly DoublePropType _PropType;

            public GenProperty_ESE(IGetBoxAndEndian<My_ESE_LineEntry, My_ESE_LineStruct, My_ESE_DataContent> getBE, DoublePropType propType) : base(getBE)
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
