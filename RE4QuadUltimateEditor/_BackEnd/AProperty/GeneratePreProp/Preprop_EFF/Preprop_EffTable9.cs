using AProperty.GeneratePreProp.common;
using AProperty.ManageProp;
using AProperty.ZDatasets.EFF_Dataset;
using Archives.ZFiles.EFF;
using Archives.ZStructs.EFF;
using PropertyGrid.Drawers.Explicit;
using PropertyGrid.Drawers.MultiSelect;
using PropertyGrid.Drawers.Widget;
using Re4QuadLangSRC;
using Re4QuadSRC;
using System;
using System.Reflection;

namespace AProperty.GeneratePreProp.Preprop_EFF
{
    public static class Preprop_EffTable9
    {
        public static DataComponent GetDataComponent(Func<EFF_Table9_DataContent> GetData)
        {
            DataComponent dataComponent = PrepropUtils.InitDataComponent<AdvancedProps_EFF_TABLE_9, EFF_Table9_DataContent>(GetData, out var endian);

            var one = new OneGetBoxAndEndian<EffTable9_LineEntry, My_EFF_Table9_LineStruct, EFF_Table9_DataContent>
                (() => GetData().Get_EffTable9_LineEntry(), endian, GetData);

            GenProperty_EFF_Table9 PP = new GenProperty_EFF_Table9(one);

            //===

            dataComponent.Property.Add(CommonAdvancedProps.GetInternalLineIDWithOrderIdCategory(
                () => GetData().InternalID(), 
                () => GetData().GetAdvancedProps().GetINDEX(GetData().InternalID()))
                );


            {
                var (prop, msi, gsm, fieldId) = Make_GroupID_Prop(GetData);
                dataComponent.Property.Add(prop);
                dataComponent.MultiSelection.IGetSetMethodsDic.Add(fieldId, gsm);
                dataComponent.MultiSelection.InfoPropsDic.Add(fieldId, msi);
            }

            dataComponent.Property.Add(
                PrepropUtils.GetAllBytesOfTheLineWithUpdateGL<AdvancedProps_EFF_TABLE_9, EFF_Table9_DataContent>(
                    GetData, "##EFF_Table9_FULL_ARRAY", ZFileConsts.LineArrayLength_EFF_TABLE_9,
                    Get_Final_Prop_LineArray_DisplayName.WithOnlyEndianness(endian, ZFileConsts.LineArrayLength_EFF_TABLE_9))
            );

            //===

            ExplicitCollapsingHeader Main_Category = new ExplicitCollapsingHeader(() => LangText.Node_EFF_Table9);

            foreach (var item in PP.CPrepropsList.Values)
            {
                if (item?.Property != null)
                {
                    Main_Category.Children.Add(item.Property);
                    dataComponent.MultiSelection.MultiAdd(item);
                }
            }
            dataComponent.Property.Add(Main_Category);

            dataComponent.Property.Add(CommonAdvancedProps.GetFloatTypeCategory());
            dataComponent.Property.Add(CommonAdvancedProps.Get_AdvancedOptions_Category());

            return dataComponent;
        }

        private static (IProperty prop, MultiSelectionInfo msi, IGetSetMethods gsm, string fieldId) Make_GroupID_Prop(Func<EFF_Table9_DataContent> GetData) 
        {
            Func<ushort> GetGroupID = () => { return GetData().GetAdvancedProps().ReturnGroupID(GetData().InternalID()); };

            Action<ushort> SetGroupID = (ushort index) => { GetData().GetAdvancedProps().SetGroupID(GetData().InternalID(), index); };

            Func<ReadOnlySpan<char>> label = () => LangText.Prop_EffTable9_GroupID_DisplayName;
            Func<ReadOnlySpan<char>> desc = () => LangText.Prop_EffTable9_GroupID_Description;
            BasicDescriptionTooltip tooltip = new BasicDescriptionTooltip(label, desc);

            AdvWidget advWidget = new AdvWidget("##PROP_GroupID");

            IProperty field = new ValueProperty<ushort>(label, GetGroupID, SetGroupID, advWidget.DrawU16Dec, tooltip.SetTooltip);

            IProperty category = new ExplicitCollapsingHeader(() => LangText.Prop_EffTable9_GroupID_Category) {Children = [field] };

            var gsm = new GetSetMethods<ushort>(GetGroupID, SetGroupID);

            string fieldId = "Eff_Table9_GroupID";

            var msi = new MultiSelectionInfo(label, null, null, desc, typeof(ushort), 0);

            return (category, msi, gsm, fieldId);
        }


        private unsafe class GenProperty_EFF_Table9 : GenerateProperty<EffTable9_LineEntry, My_EFF_Table9_LineStruct, EFF_Table9_DataContent, byte>
        {
            public GenProperty_EFF_Table9(IGetBoxAndEndian<EffTable9_LineEntry, My_EFF_Table9_LineStruct, EFF_Table9_DataContent> getBE) : base(getBE)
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
