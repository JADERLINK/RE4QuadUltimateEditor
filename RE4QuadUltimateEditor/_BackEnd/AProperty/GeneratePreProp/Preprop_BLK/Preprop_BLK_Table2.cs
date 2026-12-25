using AProperty.GeneratePreProp.common;
using AProperty.ManageProp;
using AProperty.ZDatasets.BLK_Dataset;
using Archives.ZAttributes.SpecificProps;
using Archives.ZAttributes.SpecificProps.Category;
using Archives.ZFiles;
using Archives.ZStructs;
using PropertyGrid.Drawers.Explicit;
using Re4QuadLangSRC;
using Re4QuadSRC;
using System;
using System.Linq;
using System.Reflection;

namespace AProperty.GeneratePreProp.Preprop_BLK
{
    public static class Preprop_BLK_Table2
    {
        public static DataComponent GetDataComponent(BLKVersion isBLKVersion, Func<My_BLK_Table2_DataContent> GetData)
        {
            DataComponent dataComponent = PrepropUtils.InitDataComponent<AdvancedProps_BLK_TABLE_2, My_BLK_Table2_DataContent>(GetData, out var endian);

            var one = new OneGetBoxAndEndian<My_BLK_Table2_LineEntry, My_BLK_Table2_Area_LineStruct, My_BLK_Table2_DataContent>
                (() => GetData().GetMy_BLK_Table2_LineEntry(), endian, GetData);

            GenProperty_BLK_Table2 PP = new GenProperty_BLK_Table2(one, isBLKVersion);

            //==

            dataComponent.Property.Add(CommonAdvancedProps.GetInternalLineIDCategory(() => GetData().InternalID()));

            dataComponent.Property.Add(MakeGetAllBytesOfTheLine(isBLKVersion, GetData));

            //-----------
            {
                ExplicitCollapsingHeader category = new ExplicitCollapsingHeader(() => LangText.Node_BLK_Table2);
                var Indexs_CPreprops = PP.CPrepropsList.Values.Where(a => a.Property != null && a.Category == Att_BLK_Table2_Category.BLK_Table2_Fields).OrderBy(a => a.Index);
                foreach (var item in Indexs_CPreprops)
                {
                    category.Children.Add(item.Property);
                    dataComponent.MultiSelection.MultiAdd(item);
                }
                dataComponent.Property.Add(category);
            }

            //-----------

            {
                ExplicitCollapsingHeader TriggerZone_Category = new ExplicitCollapsingHeader(() => LangText.Prop_Category_TriggerZone);
                var TriggerZone_CPreprops = PP.CPrepropsList.Values.Where(a => a.Property != null && a.Category == Att_BLK_Table2_Category.TriggerZone).OrderBy(a => a.Index);
                foreach (var item in TriggerZone_CPreprops)
                {
                    TriggerZone_Category.Children.Add(item.Property);
                    dataComponent.MultiSelection.MultiAdd(item);
                }
                dataComponent.Property.Add(TriggerZone_Category);
            }
            //-----------

            dataComponent.Property.Add(CommonAdvancedProps.GetFloatTypeCategory());
            dataComponent.Property.Add(CommonAdvancedProps.Get_AdvancedOptions_Category());


            return dataComponent;
        }

        private static IProperty MakeGetAllBytesOfTheLine(
            BLKVersion isBLKVersion,
            Func<My_BLK_Table2_DataContent> GetData)
        {
            int length = isBLKVersion == BLKVersion.PS4NS ? ZFileConsts.LineArrayLength_BLK_TABLE2_PS4NS :ZFileConsts.LineArrayLength_BLK_TABLE2_UHDBIG;

            string big = $"{LangText.Prop_LineArray_DisplayName} [Hex] (Byte[{length:D1}]) {{Big Endian}}";
            string little_PS4NS = $"{LangText.Prop_LineArray_DisplayName} [Hex] (Byte[{length:D1}]) {{Little Endian | PS4/NS}}";
            string little_UHD = $"{LangText.Prop_LineArray_DisplayName} [Hex] (Byte[{length:D1}]) {{Little Endian | UHD}}";

            Func<ReadOnlySpan<char>> label = () =>
            {
                var version = GetData().GetIsRe4VersionBLK();
                return version switch
                {
                    Re4QuadSRC.Enums.IsRe4VersionBLK.BIG_ENDIAN => big,
                    Re4QuadSRC.Enums.IsRe4VersionBLK.UHD => little_UHD,
                    Re4QuadSRC.Enums.IsRe4VersionBLK.PS4NS => little_PS4NS,
                    _ => string.Empty,
                };
            };

            return PrepropUtils.GetAllBytesOfTheLineWithUpdateGL<AdvancedProps_BLK_TABLE_2, My_BLK_Table2_DataContent>(
                GetData, "##BLK_TABLE2_FULL_ARRAY", length, label);
        }

        private unsafe class GenProperty_BLK_Table2 : GenerateProperty<My_BLK_Table2_LineEntry, My_BLK_Table2_Area_LineStruct, My_BLK_Table2_DataContent, Att_BLK_Table2_Category>
        {
            private readonly BLKVersion isBLKVersion;

            public GenProperty_BLK_Table2(IGetBoxAndEndian<My_BLK_Table2_LineEntry, My_BLK_Table2_Area_LineStruct, My_BLK_Table2_DataContent> getBE, BLKVersion isBLKVersion) : base(getBE)
            {
                this.isBLKVersion = isBLKVersion;
                InitNewPropertys();
            }

            protected override bool EnableToLoadFieldUsingCustomCondition(FieldInfo field, Attribute[] parentsAttributes)
            {
                LoadFieldIfEqualsRe4VersionBLKAttribute Version = (LoadFieldIfEqualsRe4VersionBLKAttribute)parentsAttributes?.Where(a => a is LoadFieldIfEqualsRe4VersionBLKAttribute)?.FirstOrDefault();

                Version = field.GetCustomAttribute<LoadFieldIfEqualsRe4VersionBLKAttribute>() ?? Version;

                if (Version == null)
                {
                    return true; // as que não tem isso pode colocar
                }

                if (Version.Version != isBLKVersion)
                {
                    return false;
                }
                
                return true;
            }

            protected override Att_BLK_Table2_Category GetCategory(FieldInfo field, Attribute[] parentsAttributes)
            {
                Define_BLK_Table2_CategoryAttribute categoryAtt = (Define_BLK_Table2_CategoryAttribute)parentsAttributes?.Where(a => a is Define_BLK_Table2_CategoryAttribute)?.FirstOrDefault();

                categoryAtt = field.GetCustomAttribute<Define_BLK_Table2_CategoryAttribute>() ?? categoryAtt;

                if (categoryAtt != null)
                {
                    return categoryAtt.Category;
                }

                return Att_BLK_Table2_Category.NONE;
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
