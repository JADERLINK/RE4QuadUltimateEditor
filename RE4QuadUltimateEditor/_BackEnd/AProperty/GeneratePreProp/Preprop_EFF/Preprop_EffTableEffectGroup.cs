using AProperty.GeneratePreProp.common;
using AProperty.ManageProp;
using AProperty.ZDatasets.EFF_Dataset;
using Archives.Others;
using Archives.ZFiles.EFF;
using Archives.ZStructs.EFF;
using PropertyGrid.Drawers.Explicit;
using PropertyGrid.Drawers.Widget;
using Re4QuadLangSRC;
using Re4QuadSRC;
using System;
using System.Reflection;

namespace AProperty.GeneratePreProp.Preprop_EFF
{
    public static class Preprop_EffTableEffectGroup
    {
        public static DataComponent GetDataComponent(Func<EFF_TableEffectGroup_DataContent> GetData)
        {
            DataComponent dataComponent = PrepropUtils.InitDataComponent<AdvancedProps_EFF_TableEffectGroup, EFF_TableEffectGroup_DataContent>(GetData, out var endian);

            var one = new OneGetBoxAndEndian<EffTableEffectGroup_LineEntry, My_EFF_TableEffectGroup_LineStruct, EFF_TableEffectGroup_DataContent>
                (() => GetData().Get_EffTableEffectGroup_LineEntry(), endian, GetData);

            GenProperty_EffTableEffectGroup PP = new GenProperty_EffTableEffectGroup(one);

            //====

            dataComponent.Property.Add(CommonAdvancedProps.GetInternalLineIDCategory(() => GetData().InternalID()));

            dataComponent.Property.Add(MakeOrderCat(GetData));

            dataComponent.Property.Add(
             PrepropUtils.GetAllBytesOfTheLineWithUpdateGL<AdvancedProps_EFF_TableEffectGroup, EFF_TableEffectGroup_DataContent>(
                 GetData, "##EFF_TableEffectGroup_FULL_ARRAY", ZFileConsts.LineArrayLength_EFF_TableEffectGroup,
                 Get_Final_Prop_LineArray_DisplayName.WithOnlyEndianness(endian, ZFileConsts.LineArrayLength_EFF_TableEffectGroup)
         ));

            //===

            Func<ReadOnlySpan<char>> mainLabel = () => {
                var tableID = GetData().GetAdvancedProps().GetEffectEntryTableID();
                return tableID switch 
                { 
                    Re4QuadSRC.Enums.EffectEntryTableID.Table7 => LangText.Node_EFF_Table7_Effect_0,
                    Re4QuadSRC.Enums.EffectEntryTableID.Table8 => LangText.Node_EFF_Table8_Effect_1,
                    _ => string.Empty 
                };

            };

            ExplicitCollapsingHeader Main_Category = new ExplicitCollapsingHeader(mainLabel);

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

            dataComponent.Property.Add(CommonAdvancedProps.GetFloatTypeCategory());
            dataComponent.Property.Add(CommonAdvancedProps.Get_AdvancedOptions_Category());

            return dataComponent;
        }

        private static IProperty MakeOrderCat(Func<EFF_TableEffectGroup_DataContent> GetData) 
        {
            Func<ReadOnlySpan<char>> label1 = () => (new TinyUtf16() + LangText.Prop_Eff_GroupOrderID_DisplayName + ": " + GetData().GetAdvancedProps().GetINDEX(GetData().InternalID())).Text;
            Func<ReadOnlySpan<char>> desc1 = () => LangText.Prop_Eff_GroupOrderID_Description;
            BasicDescriptionTooltip tooltip1 = new BasicDescriptionTooltip(label1, desc1);

            IProperty field1 = new ExplicitTextDisabled(label1, tooltip1.SetTooltip);

            Func<ReadOnlySpan<char>> label2 = () => (new TinyUtf16() + LangText.Prop_Eff_EntryCount_DisplayName + ": " + GetData().GetAdvancedProps().GetEntryCountInGroup(GetData().InternalID())).Text;
            Func<ReadOnlySpan<char>> desc2 = () => LangText.Prop_Eff_EntryCount_Description;
            BasicDescriptionTooltip tooltip2 = new BasicDescriptionTooltip(label2, desc2);

            IProperty field2 = new ExplicitTextDisabled(label2, tooltip2.SetTooltip);

            IProperty category = new ExplicitCollapsingHeader(() => LangText.Prop_Eff_Order_Category) { Children = [field1, field2] };

            return category;
        }


        private unsafe class GenProperty_EffTableEffectGroup : GenerateProperty<EffTableEffectGroup_LineEntry, My_EFF_TableEffectGroup_LineStruct, EFF_TableEffectGroup_DataContent, byte>
        {
            public GenProperty_EffTableEffectGroup(IGetBoxAndEndian<EffTableEffectGroup_LineEntry, My_EFF_TableEffectGroup_LineStruct, EFF_TableEffectGroup_DataContent> getBE) : base(getBE)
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
