using AProperty.GeneratePreProp.common;
using AProperty.ManageProp;
using AProperty.ZDatasets;
using Archives.Others;
using Archives.ZAttributes.SpecificProps;
using Archives.ZAttributes.SpecificProps.LIT;
using Archives.ZFiles;
using Archives.ZStructs;
using PropertyGrid.Drawers.Explicit;
using PropertyGrid.Drawers.Widget;
using Re4QuadLangSRC;
using Re4QuadSRC;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;

namespace AProperty.GeneratePreProp
{
    public static class Preprop_LIT_Group
    {
        public static DataComponent GetDataComponent(AttIsRe4Version3 isRe4Version3, Func<My_LIT_Group_DataContent> GetData)
        {
            DataComponent dataComponent = PrepropUtils.InitDataComponent<AdvancedProps_LIT_LightGroups, My_LIT_Group_DataContent>(GetData, out var endian);

            var one = new OneGetBoxAndEndian<My_LIT_LightGroups_LineEntry, My_LIT_LightGroups_LineStruct, My_LIT_Group_DataContent>
                (() => GetData().GetMy_LIT_LightGroups_LineEntry(), endian, GetData);

            GenProperty_LIT_Group PP = new GenProperty_LIT_Group(one, isRe4Version3);

            //-----------

            dataComponent.Property.Add(CommonAdvancedProps.GetInternalLineIDCategory(() => GetData().InternalID()));

            int length = isRe4Version3 == AttIsRe4Version3.V2007PS2 ? ZFileConsts.LineArrayLength_LIT_LightGroups_PS2 : ZFileConsts.LineArrayLength_LIT_LightGroups_UHD;

            dataComponent.Property.Add(
                PrepropUtils.GetAllBytesOfTheLineWithUpdateGL<AdvancedProps_LIT_LightGroups, My_LIT_Group_DataContent>(
                    GetData, "##LIT_GROUP_FULL_ARRAY", length,
                    Get_Final_Prop_LineArray_DisplayName.For_IsRe4Version3(() => GetData().GetIsRe4Version3(), length))
            );


            Make_editable_OrderCat(GetData, dataComponent);

            //-----------

            ExplicitCollapsingHeader Group_Category = new ExplicitCollapsingHeader(() => LangText.Node_LIT_GROUPS);
            var Group_CPreprops = PP.CPrepropsList.Values.Where(a => a.Property != null).OrderBy(a => a.Index);
            foreach (var item in Group_CPreprops)
            {
                if (item.Category == LitGroupCat.LitGroup)
                {
                    Group_Category.Children.Add(item.Property);
                }
                dataComponent.MultiSelection.MultiAdd(item);
            }
            dataComponent.Property.Add(Group_Category);

            //-----------

            dataComponent.Property.Add(CommonAdvancedProps.GetFloatTypeCategory());
            dataComponent.Property.Add(CommonAdvancedProps.Get_AdvancedOptions_Category_WithOutMove());

            return dataComponent;
        }

        private static void Make_editable_OrderCat(Func<My_LIT_Group_DataContent> GetData, DataComponent dataComponent) 
        {
            Func<ushort> GetGroupID = () => { return GetData().GetAdvancedProps().Adv_ReturnGroupOrderID(GetData().InternalID()); };

            Action<ushort> SetGroupID = (ushort index) => { GetData().GetAdvancedProps().Adv_SetGroupOrderID(GetData().InternalID(), index); };

            Func<ReadOnlySpan<char>> f_label = () => LangText.Prop_LIT_EditableGroupOrderID_DisplayName;
            Func<ReadOnlySpan<char>> f_dec = () => LangText.Prop_LIT_EditableGroupOrderID_Description;
            BasicDescriptionTooltip f_tooltip = new BasicDescriptionTooltip(f_label, f_dec);

            AdvWidget advWidget = new AdvWidget("##PROP_LIT_EditableGroupID");
            IProperty field = new ValueProperty<ushort>(f_label, GetGroupID, SetGroupID, advWidget.DrawU16Dec, f_tooltip.SetTooltip);

            IProperty category = new ExplicitCollapsingHeader(() => LangText.Prop_LIT_Order_Category) { Children = [field] };
            dataComponent.Property.Add(category);
        }


        private unsafe class GenProperty_LIT_Group : GenerateProperty<My_LIT_LightGroups_LineEntry, My_LIT_LightGroups_LineStruct, My_LIT_Group_DataContent, LitGroupCat>
        {
            private readonly AttIsRe4Version3 isRe4Version3;

            public GenProperty_LIT_Group(IGetBoxAndEndian<My_LIT_LightGroups_LineEntry, My_LIT_LightGroups_LineStruct, My_LIT_Group_DataContent> getBE, AttIsRe4Version3 isRe4Version3) : base(getBE)
            {
                this.isRe4Version3 = isRe4Version3;
                InitNewPropertys();
                DefineUhdPadding();
                DefineEntryCountInGroup();
                DefineUseColor();
            }

            protected override bool EnableToLoadFieldUsingCustomCondition(FieldInfo field, Attribute[] parentsAttributes)
            {
                LoadFieldIfEqualsAttIsRe4Version3Attribute versionAtt = (LoadFieldIfEqualsAttIsRe4Version3Attribute)parentsAttributes?.Where(a => a is LoadFieldIfEqualsAttIsRe4Version3Attribute)?.LastOrDefault();

                versionAtt = field.GetCustomAttribute<LoadFieldIfEqualsAttIsRe4Version3Attribute>() ?? versionAtt;

                if (versionAtt == null) { return true; }

                if (versionAtt.Version != isRe4Version3 && versionAtt.Version != AttIsRe4Version3.NONE)
                {
                    return false;
                }

                return true;
            }

            protected override LitGroupCat GetCategory(FieldInfo field, Attribute[] parentsAttributes)
            {
                Define_LitGroup_UHD_PaddingAttribute att = (Define_LitGroup_UHD_PaddingAttribute)parentsAttributes?.Where(a => a is Define_LitGroup_UHD_PaddingAttribute)?.LastOrDefault();
                att = field.GetCustomAttribute<Define_LitGroup_UHD_PaddingAttribute>() ?? att;
                if (att!= null)
                {
                    return LitGroupCat.UhdPadding;
                }
                return LitGroupCat.LitGroup;
            }

            protected override Func<bool> GetIsReadOnlyFunc(FieldInfo field, Attribute[] parentsAttributes)
            {
                return base.GetIsReadOnlyFunc(field, parentsAttributes);
            }

            protected override Func<bool> GetIsVisibleFunc(FieldInfo field, Attribute[] parentsAttributes)
            {
                return base.GetIsVisibleFunc(field, parentsAttributes);
            }

            private void DefineUhdPadding()
            {
                if (isRe4Version3 != AttIsRe4Version3.UHD_PS4NS_BIG) { return; }

                ExplicitTreeNodeEx paddingUhd = new ExplicitTreeNodeEx(() => LangText.Prop_Category_PADDING, null, null, null, false, false);

                var padding_CPreprops = CPrepropsList.Values.Where(a => a.Property != null && a.Category == LitGroupCat.UhdPadding).OrderBy(a => a.Index);
                foreach (var item in padding_CPreprops)
                {
                    paddingUhd.Children.Add(item.Property);
                }

                string propName = "PaddingUhd_TreeNodeEx";
                CPreprop<LitGroupCat> cPreprop = new CPreprop<LitGroupCat>(
                    propName, 0x4C,
                    new FakeFieldInfo(propName, typeof(object)), [],
                    LitGroupCat.LitGroup, null,
                    paddingUhd,
                    [], null, null
                    );

                CPrepropsList.Add(propName, cPreprop);

            }

            private void DefineEntryCountInGroup()
            {
                string newPropName = "Light_Entries_Count";

                var GetData = getBE.GetData;

                Func<int> GetEntryCountInGroup = () => { return GetData().GetAdvancedProps().Adv_GetEntryCountInGroup(GetData().InternalID()); };

                FakeFieldInfo fieldInfo = new FakeFieldInfo(newPropName, typeof(uint));

                string label = GetBaseDisplayNameForField(fieldInfo);

                Func<ReadOnlySpan<char>> finalLabel = () => (new TinyUtf16() + label + ": " + GetEntryCountInGroup()).Text;

                Func<ReadOnlySpan<char>> pathTag = GetPathTagFunc([newPropName]);

                Func<ReadOnlySpan<char>> desc = GetDescriptionFunc(fieldInfo);

                Func<ReadOnlySpan<char>> offsetDesc = GetOffsetDescFunc(fieldInfo, 0x04, getBE.GetEndianness);

                var indexList = GetOffsetsList(fieldInfo, 0x04);

                DescriptionTooltip descriptionTooltip = new DescriptionTooltip(finalLabel, offsetDesc, pathTag, desc);

                IProperty newProperty = new ExplicitTextDisabled(finalLabel, descriptionTooltip.SetTooltip);

                var newCProp = new CPreprop<LitGroupCat>(
                    newPropName, 0x04,
                    fieldInfo, [],
                    LitGroupCat.LitGroup, 
                    null, newProperty,
                    indexList, null, null);

                CPrepropsList.Add(newPropName, newCProp);
            }

            private void DefineUseColor()
            {
                Dictionary<int, (string RGB, string ALPHA)> colorDic = PrepropUtils.GetDicDefineUseColor(CPrepropsList);

                foreach (var item in colorDic)
                {
                    PrepropUtils.ProcessColorProps(item.Value.RGB, item.Value.ALPHA, CPrepropsList);
                }
            }
        }

        private enum LitGroupCat : byte 
        {
            LitGroup = 0,
            UhdPadding = 1,
        }
    }
}
