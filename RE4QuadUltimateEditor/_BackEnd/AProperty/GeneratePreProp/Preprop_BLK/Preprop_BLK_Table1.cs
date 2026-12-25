using AProperty.GeneratePreProp.common;
using AProperty.ManageProp;
using AProperty.ZDatasets;
using AProperty.ZDatasets.BLK_Dataset;
using Archives.ZFiles;
using Archives.ZStructs;
using GuiControl.Controls;
using PropertyGrid.Drawers.Explicit;
using Re4QuadLangSRC;
using Re4QuadSRC;
using System;
using System.Reflection;

namespace AProperty.GeneratePreProp.Preprop_BLK
{
    public static class Preprop_BLK_Table1
    {
        public static DataComponent GetDataComponent(Func<My_BLK_Table1_DataContent> GetData)
        {
            DataComponent dataComponent = PrepropUtils.InitDataComponent<AdvancedProps_BLK_TABLE_1, My_BLK_Table1_DataContent>(GetData, out var endian);

            var one = new OneGetBoxAndEndian<My_BLK_Table1_LineEntry, My_BLK_Table1_Connect_LineStruct, My_BLK_Table1_DataContent>
                (() => GetData().GetMy_BLK_Table1_LineEntry(), endian, GetData);

            GenProperty_BLK_Table1 PP = new GenProperty_BLK_Table1(one);

            //==

            dataComponent.Property.Add(CommonAdvancedProps.GetInternalLineIDCategory(() => GetData().InternalID()));

            dataComponent.Property.Add(
                PrepropUtils.GetAllBytesOfTheLineNoGL<AdvancedProps_BLK_TABLE_1, My_BLK_Table1_DataContent>(
                    GetData, "##BLK_TABLE1_FULL_ARRAY", ZFileConsts.LineArrayLength_BLK_TABLE1,
                    Get_Final_Prop_LineArray_DisplayName.WithOnlyEndianness(endian, ZFileConsts.LineArrayLength_BLK_TABLE1)
            ));

            //--------------

            ExplicitCollapsingHeader category = new ExplicitCollapsingHeader(() => LangText.Node_BLK_Table1);
            foreach (var item in PP.CPrepropsList.Values)
            {
                if (item?.Property != null)
                {
                    category.Children.Add(item.Property);
                    dataComponent.MultiSelection.MultiAdd(item);
                }
            }
            dataComponent.Property.Add(category);


            //----------------

            dataComponent.Property.Add(CommonAdvancedProps.Get_AdvancedOptions_Category_WithOutMove());

            return dataComponent;
        }


        private unsafe class GenProperty_BLK_Table1 : GenerateProperty<My_BLK_Table1_LineEntry, My_BLK_Table1_Connect_LineStruct, My_BLK_Table1_DataContent, byte>
        {
            public GenProperty_BLK_Table1(IGetBoxAndEndian<My_BLK_Table1_LineEntry, My_BLK_Table1_Connect_LineStruct, My_BLK_Table1_DataContent> getBE) : base(getBE)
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
