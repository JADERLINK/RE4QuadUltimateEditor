using AProperty.GeneratePreProp.common;
using AProperty.ManageProp;
using AProperty.ZDatasets.EFF_Dataset;
using Archives.ZAttributes.NumberAttribute;
using Archives.ZFiles.EFF;
using Archives.ZStructs.EFF;
using PropertyGrid.Drawers.Explicit;
using PropertyGrid.Drawers.MultiSelect;
using PropertyGrid.Drawers.Widget;
using Re4QuadLangSRC;
using Re4QuadSRC;
using SimpleEndianTypes;
using System;
using System.Linq;
using System.Reflection;

namespace AProperty.GeneratePreProp.Preprop_EFF
{
    public static class Preprop_EffTableEffectEntry
    {
        public static DataComponent GetDataComponent(Func<EFF_TableEffectEntry_DataContent> GetData)
        {
            DataComponent dataComponent = PrepropUtils.InitDataComponent<AdvancedProps_EFF_TableEffectEntry, EFF_TableEffectEntry_DataContent>(GetData, out var endian);

            var one = new OneGetBoxAndEndian<EffTableEffectEntry_LineEntry, My_EFF_TableEffectEntry_LineStruct, EFF_TableEffectEntry_DataContent>
                (() => GetData().Get_EffTableEffectEntry_LineEntry(), endian, GetData);

            GenProperty_EffTableEffectEntry PP = new GenProperty_EffTableEffectEntry(one);

            dataComponent.Property.Add(CommonAdvancedProps.GetInternalLineIDWithOrderIdCategory(
               () => GetData().InternalID(),
               () => GetData().GetAdvancedProps().GetINDEX(GetData().InternalID()))
           );

            Make_editable_OrderCat(GetData, dataComponent);

            //-------

            dataComponent.Property.Add(
               PrepropUtils.GetAllBytesOfTheLineWithUpdateGL<AdvancedProps_EFF_TableEffectEntry, EFF_TableEffectEntry_DataContent>(
                   GetData, "##EFF_TableEffectEntry_FULL_ARRAY", ZFileConsts.LineArrayLength_EFF_TableEffectEntry,
                   Get_Final_Prop_LineArray_DisplayName.WithOnlyEndianness(endian, ZFileConsts.LineArrayLength_EFF_TableEffectEntry))
           );

            //===

            ExplicitCollapsingHeader Main_Category = new ExplicitCollapsingHeader(() => LangText.Node_EFF_EffectEntry);

            var CPreprops = PP.CPrepropsList.Values.Where(a => a?.Property != null).OrderBy(a => a.Index);
            foreach (var item in CPreprops)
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

        private static void Make_editable_OrderCat(Func<EFF_TableEffectEntry_DataContent> GetData, DataComponent dataComponent) 
        {
            Func<ushort> GetGroupID = () => { return GetData().GetAdvancedProps().ReturnGroupID(GetData().InternalID()); };

            Action<ushort> SetGroupID = (ushort index) => { GetData().GetAdvancedProps().SetGroupID(GetData().InternalID(), index); };

            Func<ReadOnlySpan<char>> label1 = () => LangText.Prop_Eff_EditableGroupOrderID_DisplayName;
            Func<ReadOnlySpan<char>> desc1 = () => LangText.Prop_Eff_EditableGroupOrderID_Description;
            BasicDescriptionTooltip tooltip1 = new BasicDescriptionTooltip(label1, desc1);

            AdvWidget advWidget1 = new AdvWidget("##PROP_EditableGroupID");
            IProperty field1 = new ValueProperty<ushort>(label1, GetGroupID, SetGroupID, advWidget1.DrawU16Dec, tooltip1.SetTooltip);

            //----------

            Func<byte> GetTableID = () => { return GetData().GetAdvancedProps().ReturnTableID(GetData().InternalID()); };

            Action<byte> SetTableID = (byte tableID) => { GetData().GetAdvancedProps().SetTableID(GetData().InternalID(), tableID); };

            Func<ReadOnlySpan<char>> label2 = () => LangText.Prop_Eff_EditableTableID_DisplayName;
            Func<ReadOnlySpan<char>> desc2 = () => LangText.Prop_Eff_EditableTableID_Description;
            BasicDescriptionTooltip tooltip2 = new BasicDescriptionTooltip(label2, desc2);

            AdvWidget advWidget2 = new AdvWidget("##PROP_EditableTableID");
            IProperty field2 = new ValueProperty<byte>(label2, GetTableID, SetTableID, advWidget2.DrawU8Dec, tooltip2.SetTooltip);

            //----------
            IProperty category = new ExplicitCollapsingHeader(() => LangText.Prop_Eff_Order_Category) { Children = [field1, field2] };
            dataComponent.Property.Add(category);

            //----------

            string field1Id = "Eff_TableEffectEntry_GroupID";
            var gsm1 = new GetSetMethods<ushort>(GetGroupID, SetGroupID);
            var msi1 = new MultiSelectionInfo(label1, null, null, desc1, typeof(ushort), 0);

            dataComponent.MultiSelection.IGetSetMethodsDic.Add(field1Id, gsm1);
            dataComponent.MultiSelection.InfoPropsDic.Add(field1Id, msi1);

            //----------

            string field2Id = "Eff_TableEffectEntry_TableID";
            var gsm2 = new GetSetMethods<byte>(GetTableID, SetTableID);
            var msi2 = new MultiSelectionInfo(label2, null, null, desc2, typeof(byte), 0);

            dataComponent.MultiSelection.IGetSetMethodsDic.Add(field2Id, gsm2);
            dataComponent.MultiSelection.InfoPropsDic.Add(field2Id, msi2);
        }


        private unsafe class GenProperty_EffTableEffectEntry : GenerateProperty<EffTableEffectEntry_LineEntry, My_EFF_TableEffectEntry_LineStruct, EFF_TableEffectEntry_DataContent, byte>
        {
            public GenProperty_EffTableEffectEntry(IGetBoxAndEndian<EffTableEffectEntry_LineEntry, My_EFF_TableEffectEntry_LineStruct, EFF_TableEffectEntry_DataContent> getBE) : base(getBE)
            {
                InitNewPropertys();
                MakeAdvancedProps();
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

            private void MakeAdvancedProps()
            {
                { //Color_RGBA__EffectEntry
                    string propName = "Color_RGBA__EffectEntry";
                    CPrepropsList.TryGetValue(propName, out var Color_RGBA__EffectEntry);
                    if (Color_RGBA__EffectEntry?.Preprop is Preprop<ByteArray4> preprop)
                    {
                        DescriptionTooltip descriptionTooltip = new DescriptionTooltip(preprop.label, preprop.offsetDesc, preprop.pathTag, preprop.description);

                        var getter = preprop.getter;
                        var setter = preprop.setter;

                        Func<SysVector4> getColor = () => new SysVector4(getter().GetValue()[0] / 255f, getter().GetValue()[1] / 255f, getter().GetValue()[2] / 255f, getter().GetValue()[3] / 255f);
                        Action<SysVector4> setColor = (value) => {

                            ByteArray4 array = new ByteArray4();
                            array.SetValue([(byte)(value.X * 255), (byte)(value.Y * 255), (byte)(value.Z * 255), (byte)(value.W * 255)]);
                            setter(array);
                        };

                        ColorWidget colorWidget = new ColorWidget($"##Color_{Color_RGBA__EffectEntry.FieldName}");

                        IProperty newProperty = new LeftColorWithValueProperty<ByteArray4, SysVector4>(
                            preprop.label,
                            preprop.getter,
                            preprop.setter,
                            preprop.drawFunc,
                            getColor, setColor, colorWidget.DrawColorEdit4,
                            descriptionTooltip.SetTooltip,
                            preprop.isReadOnly,
                            preprop.isVisible,
                            preprop.indentText);


                        var newCProp = new CPreprop<byte>(propName,
                            Color_RGBA__EffectEntry.Index,
                            Color_RGBA__EffectEntry.FieldInfo,
                            Color_RGBA__EffectEntry.ParentsAttributes,
                            Color_RGBA__EffectEntry.Category,
                            Color_RGBA__EffectEntry.Preprop,
                            newProperty,
                            Color_RGBA__EffectEntry.IndexList,
                            Color_RGBA__EffectEntry.MultiSelectionInfo,
                            Color_RGBA__EffectEntry.GetSetMethods);
                        CPrepropsList[propName] = newCProp;
                    }

                } //Color_RGBA__EffectEntry

                { //Delta_RGBA__EffectEntry

                    string propNameR = "Delta_R__EffectEntry";
                    string propNameG = "Delta_G__EffectEntry";
                    string propNameB = "Delta_B__EffectEntry";
                    string propNameA = "Delta_A__EffectEntry";

                    if (CPrepropsList.TryGetValue(propNameR, out var D_R) && D_R.Preprop is Preprop<ufloat> P_R
                     && CPrepropsList.TryGetValue(propNameG, out var D_G) && D_G.Preprop is Preprop<ufloat> P_G
                     && CPrepropsList.TryGetValue(propNameB, out var D_B) && D_B.Preprop is Preprop<ufloat> P_B
                     && CPrepropsList.TryGetValue(propNameA, out var D_A) && D_A.Preprop is Preprop<ufloat> P_A)
                    {
                        string newFieldName = $"Delta_RGBA__EffectEntry";
                        FakeFieldInfo fakeFieldInfo = new FakeFieldInfo(newFieldName, typeof(ByteArray4));
                        var label = GetDisplayNameForField(fakeFieldInfo, new HexNumberAttribute());
                        var desc = GetDescriptionFunc(fakeFieldInfo);
                        var pathTag = GetPathTagFunc([newFieldName]);
                        DescriptionTooltip descriptionTooltip = new DescriptionTooltip(label, null, pathTag, desc);

                        var getter_R = P_R.getter;
                        var setter_R = P_R.setter;
                        var getter_G = P_G.getter;
                        var setter_G = P_G.setter;
                        var getter_B = P_B.getter;
                        var setter_B = P_B.setter;
                        var getter_A = P_A.getter;
                        var setter_A = P_A.setter;

                        Func<SysVector4> getColor = () => new SysVector4(getter_R().GetFloat(), getter_G().GetFloat(), getter_B().GetFloat(), getter_A().GetFloat());

                        Action<SysVector4> setColor = (value) =>
                        {
                            ufloat uR = new ufloat();
                            uR.SetFloat(value.X);
                            setter_R(uR);

                            ufloat uG = new ufloat();
                            uG.SetFloat(value.Y);
                            setter_G(uG);

                            ufloat uB = new ufloat();
                            uB.SetFloat(value.Z);
                            setter_B(uB);

                            ufloat uA = new ufloat();
                            uA.SetFloat(value.W);
                            setter_A(uA);
                        };

                        Func<ByteArray4> getArr = () => {
      
                            byte* acolor = stackalloc byte[4];
                            acolor[0] = (byte)MathF.Min((getter_R().GetFloat() * 255), 255);
                            acolor[1] = (byte)MathF.Min((getter_G().GetFloat() * 255), 255);
                            acolor[2] = (byte)MathF.Min((getter_B().GetFloat() * 255), 255);
                            acolor[3] = (byte)MathF.Min((getter_A().GetFloat() * 255), 255);

                            ReadOnlySpan<byte> span = new ReadOnlySpan<byte>(acolor, 4);
                            ByteArray4 arr = new ByteArray4();
                            arr.SetValue(span);

                            return arr;
                        };

                        Action<ByteArray4> setArr = (ByteArray4 value) => {

                            var val = value.GetValue();

                            ufloat uR = new ufloat();
                            uR.SetFloat(val[0] / 255f);
                            setter_R(uR);

                            ufloat uG = new ufloat();
                            uG.SetFloat(val[1] / 255f);
                            setter_G(uG);

                            ufloat uB = new ufloat();
                            uB.SetFloat(val[2] / 255f);
                            setter_B(uB);

                            ufloat uA = new ufloat();
                            uA.SetFloat(val[3] / 255f);
                            setter_A(uA);
                        };

                        ColorWidget colorWidget = new ColorWidget($"##Color_{newFieldName}");
                        AdvWidget AdvWidget = new AdvWidget($"##Adv_{newFieldName}");

                        IProperty newProperty = new LeftColorWithValueProperty<ByteArray4, SysVector4>(
                           label,
                           getArr,
                           setArr,
                           AdvWidget.DrawArrayHex,
                           getColor, setColor, colorWidget.DrawColorEdit4,
                           descriptionTooltip.SetTooltip,
                           FuncUtils.ReturnFalse,
                           FuncUtils.ReturnTrue,
                           0);

                        var gsm = new GetSetMethods<ByteArray4>(getArr, setArr);
                        var msi = new MultiSelectionInfo(label, null, null, desc, typeof(ByteArray4), 4);

                        var newCProp = new CPreprop<byte>(newFieldName,
                            0x9F,
                            fakeFieldInfo,
                            null,
                            0,
                            null,
                            newProperty,
                            [],
                            msi,
                            gsm);
                        CPrepropsList[newFieldName] = newCProp;

                    }

                } //Delta_RGBA__EffectEntry


            }

        }

    }
}
