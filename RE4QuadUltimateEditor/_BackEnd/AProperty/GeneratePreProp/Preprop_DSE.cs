using AProperty.GeneratePreProp.common;
using AProperty.ManageProp;
using AProperty.ZDatasets;
using Archives.ZFiles;
using Archives.ZStructs;
using PropertyGrid.Drawers.Explicit;
using Re4QuadLangSRC;
using Re4QuadSRC;
using System;
using System.Reflection;

namespace AProperty.GeneratePreProp
{
    public static class Preprop_DSE
    {
        public static DataComponent GetDataComponent(Func<My_DSE_DataContent> GetData)
        {
            DataComponent dataComponent = PrepropUtils.InitDataComponent<AdvancedProps_DSE, My_DSE_DataContent>(GetData, out var endian);

            var one = new OneGetBoxAndEndian<My_DSE_LineEntry, My_DSE_LineStruct, My_DSE_DataContent>
                (() => GetData().GetMy_DSE_LineEntry(), endian, GetData);

            GenProperty_DSE PP = new GenProperty_DSE(one);

            //===

            dataComponent.Property.Add(CommonAdvancedProps.GetInternalLineIDCategory(() => GetData().InternalID()));

            dataComponent.Property.Add(
                PrepropUtils.GetAllBytesOfTheLineNoGL<AdvancedProps_DSE, My_DSE_DataContent>(
                    GetData, "##DSE_FULL_ARRAY", ZFileConsts.LineArrayLength_DSE,
                    Get_Final_Prop_LineArray_DisplayName.WithOnlyEndianness(endian, ZFileConsts.LineArrayLength_DSE))
            );

            //===

            ExplicitCollapsingHeader DSE_Category = new ExplicitCollapsingHeader(() => LangText.Node_DSE);
            foreach (var item in PP.CPrepropsList.Values)
            {
                if (item?.Property != null)
                {
                    DSE_Category.Children.Add(item.Property);
                    dataComponent.MultiSelection.MultiAdd(item);
                }
            }
            dataComponent.Property.Add(DSE_Category);

            //----

            dataComponent.Property.Add(CommonAdvancedProps.Get_AdvancedOptions_Category_WithOutMove());

            return dataComponent;
        }

        private unsafe class GenProperty_DSE : GenerateProperty<My_DSE_LineEntry, My_DSE_LineStruct, My_DSE_DataContent, byte>
        {
            public GenProperty_DSE(IGetBoxAndEndian<My_DSE_LineEntry, My_DSE_LineStruct, My_DSE_DataContent> getBE) : base(getBE)
            {
                InitNewPropertys();
            }

            protected override bool EnableToLoadFieldUsingCustomCondition(FieldInfo field, Attribute[] parentsAttributes)
            {
                return true;
            }

            protected override byte GetCategory(FieldInfo field, Attribute[] parentsAttributes)
            {
                return 0;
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
