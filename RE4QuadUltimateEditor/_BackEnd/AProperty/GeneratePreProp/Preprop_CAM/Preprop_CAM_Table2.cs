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
    public static class Preprop_CAM_Table2
    {
        public static DataComponent GetDataComponent(Func<My_CAM_Table2_DataContent> GetData)
        {
            DataComponent dataComponent = PrepropUtils.InitDataComponent<AdvancedProps_CAM_Table2, My_CAM_Table2_DataContent>(GetData, out var endian);

            var one = new OneGetBoxAndEndian<My_CAM_Table2_LineEntry, My_CAM_Table2_AreaData_LineStruct, My_CAM_Table2_DataContent>
                (() => GetData().GetMy_CAM_Table2_LineEntry(), endian, GetData);

            GenProperty_CAM_Table2 PP = new GenProperty_CAM_Table2(one);

            dataComponent.Property.Add(CommonAdvancedProps.GetInternalLineIDCategory(() => GetData().InternalID()));

            dataComponent.Property.Add(
                PrepropUtils.GetAllBytesOfTheLineWithUpdateGL<AdvancedProps_CAM_Table2, My_CAM_Table2_DataContent>(
                    GetData, "##CAM_TABLE2_FULL_ARRAY", ZFileConsts.LineArrayLength_CAM_TABLE_2,
                    Get_Final_Prop_LineArray_DisplayName.WithOnlyEndianness(endian, ZFileConsts.LineArrayLength_CAM_TABLE_2))
            );

            ExplicitCollapsingHeader Main_Category = new ExplicitCollapsingHeader(() => LangText.Node_CAM_Table2);
            var main_CPreprops = PP.CPrepropsList.Values.Where(a => a.Property != null).OrderBy(a => a.Index);
            foreach (var item in main_CPreprops)
            {
                Main_Category.Children.Add(item.Property);
                dataComponent.MultiSelection.MultiAdd(item);

                if (item.Index == 0xA)
                {
                    Main_Category.Children.Add(MakeGetTextForDummyPadding(GetData));
                }
            }

            Main_Category.Children.Add(PP.MakeReference());
            Main_Category.Children.Add(PP.MakeVerticesCountProp());

            dataComponent.Property.Add(Main_Category);

            dataComponent.Property.Add(CommonAdvancedProps.GetFloatTypeCategory());
            dataComponent.Property.Add(CommonAdvancedProps.Get_AdvancedOptions_Category());

            return dataComponent;
        }

        private static IProperty MakeGetTextForDummyPadding(Func<My_CAM_Table2_DataContent> GetData)
        {
            Utf8ToWrite buffer = new Utf8ToWrite(256);

            Action<Utf8ToWrite> label = (Utf8ToWrite text) =>
            {
                Span<byte> source = stackalloc byte[22];
                Span<byte> dest = stackalloc byte[43]; // 22 * 2 + 1

                GetData().GetAdvancedProps().Adv_ReturnLine_AnyOffset(GetData().InternalID(), 0x0A, source);
                int len = ConvertASCII.Ascii_To_Utf8_Display_Unformatable(source, dest);

                text.Clear();
                text.WriteText("Dummy: "u8);
                text.WriteText(dest.Slice(0, len));
            };

            BasicTooltipUtf8 toolTip = new BasicTooltipUtf8(label, buffer);
            return new ExplicitTextUtf8(label, toolTip.SetTooltip, null, null, 0, buffer);
        }

        private unsafe class GenProperty_CAM_Table2 : GenerateProperty<My_CAM_Table2_LineEntry, My_CAM_Table2_AreaData_LineStruct, My_CAM_Table2_DataContent, byte>
        {
            public GenProperty_CAM_Table2(IGetBoxAndEndian<My_CAM_Table2_LineEntry, My_CAM_Table2_AreaData_LineStruct, My_CAM_Table2_DataContent> getBE) : base(getBE)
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
                CommonAdvancedProps.CreateBitFlagFieldByteProperty("AreaAttributes__CAM_Table2", CPrepropsList, BitflagPropData.CAM_AreaAttributes_DIC);
                CommonAdvancedProps.CreateBitFlagFieldByteProperty("CharacterTarget_Type__CAM_Table2", CPrepropsList, BitflagPropData.CAM_CharacterTarget_DIC);
                CommonAdvancedProps.CreateBitFlagFieldByteProperty("AreaAddress_Type__CAM_Table2", CPrepropsList, BitflagPropData.CAM_AreaAddress_DIC);

                //MakeDummyField
                {
                    var GetData = getBE.GetData;

                    int[] indexArr = new int[22];
                    for (int i = 0; i < 22; i++)
                    {
                        indexArr[i] = 0xA + i;
                    }

                    string newFieldName = "Dummy_Padding__CAM_Table2";
                    FakeFieldInfo fakeFieldInfo = new FakeFieldInfo(newFieldName, typeof(byte*));
                    string sLabel = GetBaseDisplayNameForField(fakeFieldInfo) + " [Hex] (Byte[22])";
                    Func<ReadOnlySpan<char>> label = () => sLabel;
                    var descriptionOffset = "Offset" + string.Join("", indexArr.Select(x => "[0x" + x.ToString("X2") + "]"));
                    Func<ReadOnlySpan<char>> offsetDesc = () => descriptionOffset;
                    var desc = GetDescriptionFunc(fakeFieldInfo);
                    var pathTag = GetPathTagFunc([newFieldName]);

                    DescriptionTooltip descriptionTooltip = new DescriptionTooltip(label, offsetDesc, pathTag, desc);

                    Func<Span<byte>, int> getter = (Span<byte> fillMe) =>
                    {
                        return GetData().GetAdvancedProps().Adv_ReturnLine_AnyOffset(GetData().InternalID(), 0x0A, fillMe.Slice(0, 22));
                    };
                    Action<ReadOnlySpan<byte>> setter = (value) =>
                    {
                        GetData().GetAdvancedProps().Adv_SetLine_AnyOffset(GetData().InternalID(), 0x0A, value.Slice(0, 22));
                    };

                    LongArrayHexWidget longArrayHex = new LongArrayHexWidget("##Dummy_Padding__CAM_Table2", 22 * 2);

                    IProperty prop = new LongArrayHexProperty(label, getter, setter, longArrayHex.DrawLongArrayHex, 22, descriptionTooltip.SetTooltip);
                    var newCProp = new CPreprop<byte>(newFieldName,
                        0x0A,
                        fakeFieldInfo,
                        [],
                        0,
                        null,
                        prop,
                        indexArr,
                        null,
                        null);
                    CPrepropsList[newFieldName] = newCProp;

                }


            }

            public IProperty MakeReference()
            {
                var GetData = getBE.GetData;

                Dictionary<Type, Attribute> customAttrDecAndUpdate = [];
                customAttrDecAndUpdate.Add(typeof(DecNumberAttribute), new DecNumberAttribute());
                customAttrDecAndUpdate.Add(typeof(UseUpdateMethodsAttribute), new UseUpdateMethodsAttribute(UpdateMethodsFlags.Update_OrbitCamera | UpdateMethodsFlags.Update_MoveObjSelection));

                Func<ushort> get = () => GetData().GetAdvancedProps().Return_Vertices_OnfsetID(GetData().InternalID());
                Action<ushort> set = (val) => GetData().GetAdvancedProps().Set_Vertices_OnfsetID(GetData().InternalID(), val);
                IProperty prop = MakeCustomProp(
                    new FakeFieldInfo("Vertices_OnfsetID__CAM_TABLE2", typeof(ONFSETID), customAttrDecAndUpdate),
                    get, set, new AdvWidget("##Vertices_OnfsetID").DrawU16Dec);

                return prop;
            }

            public IProperty MakeVerticesCountProp()
            {
                var GetData = getBE.GetData;

                var ffi = new FakeFieldInfo("Vertices_Count__CAM_TABLE2", typeof(string));
                Func<ReadOnlySpan<char>> f_dec = GetDescriptionFunc(ffi);

                string lab = GetBaseDisplayNameForField(ffi) + ": ";
                Func<ReadOnlySpan<char>> f_label = () =>
                {
                    int? count = GetData().GetAdvancedProps().GetVerticesCountToDisplay(GetData().GetMy_CAM_Table2_LineEntry().Vertices_OnfsetID);
                    return (new TinyUtf16() + lab + count).Text;
                };

                DescriptionTooltip tooltip = new(f_label, null, null, f_dec);
                IProperty p1 = new ExplicitText(f_label, tooltip.SetTooltip);

                return p1;
            }
        }

    }
}
