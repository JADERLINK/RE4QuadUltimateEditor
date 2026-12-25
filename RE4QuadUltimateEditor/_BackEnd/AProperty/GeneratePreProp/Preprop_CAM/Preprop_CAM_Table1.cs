using AProperty.GeneratePreProp.common;
using AProperty.ManageProp;
using AProperty.ZDatasets.CAM_Dataset;
using Archives.Others;
using Archives.ZAttributes;
using Archives.ZAttributes.NumberAttribute;
using Archives.ZFiles;
using Archives.ZStructs;
using PropertyGrid.Drawers.Explicit;
using PropertyGrid.Drawers.Widget;
using Re4QuadLangSRC;
using Re4QuadSRC;
using SimpleEndianTypes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace AProperty.GeneratePreProp.Preprop_CAM
{
    public static class Preprop_CAM_Table1
    {
        public static DataComponent GetDataComponent(Func<My_CAM_Table1_DataContent> GetData)
        {
            DataComponent dataComponent = PrepropUtils.InitDataComponent<AdvancedProps_CAM_Table1, My_CAM_Table1_DataContent>(GetData, out var endian);

            var one = new OneGetBoxAndEndian<My_CAM_Table1_LineEntry, My_CAM_Table1_CamCuts_LineStruct, My_CAM_Table1_DataContent>
                (() => GetData().GetMy_CAM_Table1_LineEntry(), endian, GetData);

            GenProperty_CAM_Table1 PP = new GenProperty_CAM_Table1(one);

            dataComponent.Property.Add(CommonAdvancedProps.GetInternalLineIDCategory(() => GetData().InternalID()));

            dataComponent.Property.Add(
                PrepropUtils.GetAllBytesOfTheLineNoGL<AdvancedProps_CAM_Table1, My_CAM_Table1_DataContent>(
                    GetData, "##CAM_TABLE1_FULL_ARRAY", ZFileConsts.LineArrayLength_CAM_TABLE_1,
                    Get_Final_Prop_LineArray_DisplayName.WithOnlyEndianness(endian, ZFileConsts.LineArrayLength_CAM_TABLE_1))
            );

            ExplicitCollapsingHeader Main_Category = new ExplicitCollapsingHeader(() => LangText.Node_CAM_Table1);
            var main_CPreprops = PP.CPrepropsList.Values.Where(a => a.Property != null).OrderBy(a => a.Index);
            foreach (var item in main_CPreprops)
            {
                Main_Category.Children.Add(item.Property);
                dataComponent.MultiSelection.MultiAdd(item);
            }
            Main_Category.Children.Add(MakeGetTextForDummyPadding(GetData));
            dataComponent.Property.Add(Main_Category);

            dataComponent.Property.Add(PP.MakeReferenceTable());

            dataComponent.Property.Add(CommonAdvancedProps.Get_AdvancedOptions_Category_WithOutMove());

            return dataComponent;
        }

        private static IProperty MakeGetTextForDummyPadding(Func<My_CAM_Table1_DataContent> GetData) 
        {
            Utf8ToWrite buffer = new Utf8ToWrite(256);

            Action<Utf8ToWrite> label = (Utf8ToWrite text) =>
            {
                Span<byte> source = stackalloc byte[7];
                Span<byte> dest = stackalloc byte[15]; // 7 * 2 + 1

                GetData().GetAdvancedProps().Adv_ReturnLine_AnyOffset(GetData().InternalID(), 1, source);
                int len = ConvertASCII.Ascii_To_Utf8_Display_Unformatable(source, dest);

                text.Clear();
                text.WriteText("Dummy: "u8);
                text.WriteText(dest.Slice(0, len));
            };

            BasicTooltipUtf8 toolTip = new BasicTooltipUtf8(label, buffer);
            return new ExplicitTextUtf8(label, toolTip.SetTooltip, null, null, 0, buffer);
        }


        private unsafe class GenProperty_CAM_Table1 : GenerateProperty<My_CAM_Table1_LineEntry, My_CAM_Table1_CamCuts_LineStruct, My_CAM_Table1_DataContent, byte>
        {
            public GenProperty_CAM_Table1(IGetBoxAndEndian<My_CAM_Table1_LineEntry, My_CAM_Table1_CamCuts_LineStruct, My_CAM_Table1_DataContent> getBE) : base(getBE)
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
                CommonAdvancedProps.CreateBitFlagFieldByteProperty("AreaAttributes__CAM_Table1", CPrepropsList, BitflagPropData.CAM_AreaAttributes_DIC);

                //MakeDummyField
                {
                    var GetData = getBE.GetData;

                    string newFieldName = "Dummy_Padding__CAM_Table1";
                    FakeFieldInfo fakeFieldInfo = new FakeFieldInfo(newFieldName, typeof(byte*));
                    string sLabel = GetBaseDisplayNameForField(fakeFieldInfo) + " [Hex] (Byte[7])";
                    Func<ReadOnlySpan<char>> label = () => sLabel;
                    Func<ReadOnlySpan<char>> offsetDesc = () => "Offset[0x01][0x02][0x03][0x04][0x05][0x06][0x07]";
                    var desc = GetDescriptionFunc(fakeFieldInfo);
                    var pathTag = GetPathTagFunc([newFieldName]);

                    DescriptionTooltip descriptionTooltip = new DescriptionTooltip(label, offsetDesc, pathTag, desc);

                    Func<Span<byte>, int> getter = (Span<byte> fillMe) =>
                    {
                        return GetData().GetAdvancedProps().Adv_ReturnLine_AnyOffset(GetData().InternalID(), 1, fillMe.Slice(0, 7));
                    };
                    Action<ReadOnlySpan<byte>> setter = (value) =>
                    {
                        GetData().GetAdvancedProps().Adv_SetLine_AnyOffset(GetData().InternalID(), 1, value.Slice(0, 7));
                    };

                    LongArrayHexWidget longArrayHex = new LongArrayHexWidget("##Dummy_Padding__CAM_Table1", 7 * 2);

                    IProperty prop = new LongArrayHexProperty(label, getter, setter, longArrayHex.DrawLongArrayHex, 7, descriptionTooltip.SetTooltip);
                    var newCProp = new CPreprop<byte>(newFieldName,
                        1,
                        fakeFieldInfo,
                        [],
                        0,
                        null,
                        prop,
                        [1,2,3,4,5,6,7],
                        null,
                        null);
                    CPrepropsList[newFieldName] = newCProp;

                }


            }

            public IProperty MakeReferenceTable()
            {
                var GetData = getBE.GetData;

                Utf8ToWrite buffer = new Utf8ToWrite(8192);

                Dictionary<Type, Attribute> customAttrDecAndUpdate = [];
                customAttrDecAndUpdate.Add(typeof(DecNumberAttribute), new DecNumberAttribute());
                customAttrDecAndUpdate.Add(typeof(UseUpdateMethodsAttribute), new UseUpdateMethodsAttribute(UpdateMethodsFlags.Update_OrbitCamera | UpdateMethodsFlags.Update_MoveObjSelection));

                //-------
                Func<ushort> g1 = () => GetData().GetMy_CAM_Table1_LineEntry().AreaDataLineID;
                Action<ushort> s1 = (val) => GetData().GetMy_CAM_Table1_LineEntry().AreaDataLineID = val;
                IProperty p1 = MakeCustomProp(
                    new FakeFieldInfo("AreaDataID__ReferenceTables", typeof(ushort), customAttrDecAndUpdate),
                    g1, s1, new AdvWidget("##AreaDataLineID").DrawU16Dec);

                //-------
                Func<INDEX?> g2 = () => GetData().GetAdvancedProps().Return_AreaDataID_EntryIndex(GetData().InternalID());
                Action<INDEX?> s2 = (val) => GetData().GetAdvancedProps().Set_AreaDataID_EntryIndex(GetData().InternalID(), val);
                IProperty p2 = MakeCustomProp(
                    new FakeFieldInfo("AreaDataID_EntryIndex__ReferenceTables", typeof(INDEX), customAttrDecAndUpdate),
                    g2, s2, new AdvWidget("##AreaDataLineID_EntryIndex").DrawNullableINDEX);

                //----
                var labelTx1 = (Utf8ToWrite text) => GetData().GetAdvancedProps().ToLabelTable2Text(g1(), text);
                BasicTooltipUtf8 toolTipTx1 = new BasicTooltipUtf8(labelTx1, buffer);
                IProperty nodeTx1 = new ExplicitTextUtf8(labelTx1, toolTipTx1.SetTooltip, null, null, 0, buffer);

                //-------
                Func<ushort> g3 = () => GetData().GetMy_CAM_Table1_LineEntry().CameraDataLineID;
                Action<ushort> s3 = (val) => GetData().GetMy_CAM_Table1_LineEntry().CameraDataLineID = val;
                IProperty p3 = MakeCustomProp(
                    new FakeFieldInfo("CameraDataID__ReferenceTables", typeof(ushort), customAttrDecAndUpdate),
                    g3, s3, new AdvWidget("##CameraDataID").DrawU16Dec);

                //-------
                Func<INDEX?> g4 = () => GetData().GetAdvancedProps().Return_CameraDataID_EntryIndex(GetData().InternalID());
                Action<INDEX?> s4 = (val) => GetData().GetAdvancedProps().Set_CameraDataID_EntryIndex(GetData().InternalID(), val);
                IProperty p4 = MakeCustomProp(
                    new FakeFieldInfo("CameraDataID_EntryIndex__ReferenceTables", typeof(INDEX), customAttrDecAndUpdate),
                    g4, s4, new AdvWidget("##CameraDataID_EntryIndex").DrawNullableINDEX);

                //----
                var labelTx2 = (Utf8ToWrite text) => GetData().GetAdvancedProps().ToLabelTable3Text(g3(), text);
                BasicTooltipUtf8 toolTipTx2 = new BasicTooltipUtf8(labelTx2, buffer);
                IProperty nodeTx2 = new ExplicitTextUtf8(labelTx2, toolTipTx2.SetTooltip, null, null, 0, buffer);

                //-------
                ExplicitCollapsingHeader category = new ExplicitCollapsingHeader(() => LangText.Prop_Category_ReferenceTables);
                category.Children.Add(p1);
                category.Children.Add(p2);
                category.Children.Add(nodeTx1);
                category.Children.Add(p3);
                category.Children.Add(p4);
                category.Children.Add(nodeTx2);
                return category;
            }

        }

    }
}
