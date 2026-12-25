using AProperty.GeneratePreProp.common;
using AProperty.ManageProp;
using AProperty.ZDatasets.CAM_Dataset;
using Archives.ZFiles;
using Archives.ZStructs;
using PropertyGrid.Drawers.Explicit;
using Re4QuadLangSRC;
using Re4QuadSRC;
using System;
using System.Linq;
using System.Reflection;

namespace AProperty.GeneratePreProp.Preprop_CAM
{
    public static class Preprop_CAM_Table4
    {
        public static DataComponent GetDataComponent(Func<My_CAM_Table4_DataContent> GetData)
        {
            DataComponent dataComponent = PrepropUtils.InitDataComponent<AdvancedProps_CAM_Table4, My_CAM_Table4_DataContent>(GetData, out var endian);

            var one = new OneGetBoxAndEndian<My_CAM_Table4_LineEntry, My_CAM_Table4_LerpData_LineStruct, My_CAM_Table4_DataContent>
                (() => GetData().GetMy_CAM_Table4_LineEntry(), endian, GetData);

            GenProperty_CAM_Table4 PP = new GenProperty_CAM_Table4(one);

            dataComponent.Property.Add(CommonAdvancedProps.GetInternalLineIDCategory(() => GetData().InternalID()));

            dataComponent.Property.Add(
                PrepropUtils.GetAllBytesOfTheLineNoGL<AdvancedProps_CAM_Table4, My_CAM_Table4_DataContent>(
                    GetData, "##CAM_TABLE4_FULL_ARRAY", ZFileConsts.LineArrayLength_CAM_TABLE_4,
                    Get_Final_Prop_LineArray_DisplayName.WithOnlyEndianness(endian, ZFileConsts.LineArrayLength_CAM_TABLE_4))
            );

            ExplicitCollapsingHeader Main_Category = new ExplicitCollapsingHeader(() => LangText.Node_CAM_Table4);
            var main_CPreprops = PP.CPrepropsList.Values.Where(a => a.Property != null).OrderBy(a => a.Index);
            foreach (var item in main_CPreprops)
            {
                Main_Category.Children.Add(item.Property);
                dataComponent.MultiSelection.MultiAdd(item);
            }

            dataComponent.Property.Add(Main_Category);

            dataComponent.Property.Add(CommonAdvancedProps.Get_AdvancedOptions_Category_WithOutMove());

            return dataComponent;
        }


        private unsafe class GenProperty_CAM_Table4 : GenerateProperty<My_CAM_Table4_LineEntry, My_CAM_Table4_LerpData_LineStruct, My_CAM_Table4_DataContent, byte>
        {
            public GenProperty_CAM_Table4(IGetBoxAndEndian<My_CAM_Table4_LineEntry, My_CAM_Table4_LerpData_LineStruct, My_CAM_Table4_DataContent> getBE) : base(getBE)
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
