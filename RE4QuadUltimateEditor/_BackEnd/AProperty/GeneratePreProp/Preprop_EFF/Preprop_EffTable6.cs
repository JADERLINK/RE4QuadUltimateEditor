using AProperty.GeneratePreProp.common;
using AProperty.ManageProp;
using AProperty.ZDatasets.EFF_Dataset;
using Archives.ZFiles.EFF;
using Archives.ZStructs.EFF;
using PropertyGrid.Drawers.Explicit;
using Re4QuadLangSRC;
using Re4QuadSRC;
using System;
using System.Reflection;

namespace AProperty.GeneratePreProp.Preprop_EFF
{
    public static class Preprop_EffTable6
    {
        public static DataComponent GetDataComponent(Func<EFF_Table6_DataContent> GetData)
        {
            DataComponent dataComponent = PrepropUtils.InitDataComponent<AdvancedProps_EFF_TABLE_BASE, EFF_Table6_DataContent>(GetData, out var endian);

            var one = new OneGetBoxAndEndian<EffTable6_LineEntry, My_EFF_Table6_LineStruct, EFF_Table6_DataContent>
                (() => GetData().Get_EffTable6_LineEntry(), endian, GetData);

            GenProperty_EFF_Table6 PP = new GenProperty_EFF_Table6(one);

            //===

            dataComponent.Property.Add(CommonAdvancedProps.GetInternalLineIDWithOrderIdCategory(() => GetData().InternalID(), () => GetData().GetAdvancedProps().GetINDEX(GetData().InternalID())));

            dataComponent.Property.Add(
                PrepropUtils.GetAllBytesOfTheLineNoGL<AdvancedProps_EFF_TABLE_BASE, EFF_Table6_DataContent>(
                    GetData, "##EFF_Table6_FULL_ARRAY", ZFileConsts.LineArrayLength_EFF_TABLE_6,
                    Get_Final_Prop_LineArray_DisplayName.WithOnlyEndianness(endian, ZFileConsts.LineArrayLength_EFF_TABLE_6))
            );

            //===

            ExplicitCollapsingHeader Main_Category = new ExplicitCollapsingHeader(() => LangText.Node_EFF_Table6);

            foreach (var item in PP.CPrepropsList.Values)
            {
                if (item?.Property != null)
                {
                    Main_Category.Children.Add(item.Property);
                    dataComponent.MultiSelection.MultiAdd(item);
                }
            }
            dataComponent.Property.Add(Main_Category);

            //----

            dataComponent.Property.Add(CommonAdvancedProps.Get_AdvancedOptions_Category_WithOutMove());

            return dataComponent;
        }


        private unsafe class GenProperty_EFF_Table6 : GenerateProperty<EffTable6_LineEntry, My_EFF_Table6_LineStruct, EFF_Table6_DataContent, byte>
        {
            public GenProperty_EFF_Table6(IGetBoxAndEndian<EffTable6_LineEntry, My_EFF_Table6_LineStruct, EFF_Table6_DataContent> getBE) : base(getBE)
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
