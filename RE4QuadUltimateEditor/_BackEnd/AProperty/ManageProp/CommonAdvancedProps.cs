using AProperty.GeneratePreProp;
using Archives.Others;
using GuiControl;
using GuiControl.Controls;
using GuiControl.Controls.PopupPanel;
using PropertyGrid.Drawers.Explicit;
using PropertyGrid.Drawers.Widget;
using Re4QuadLangSRC;
using Re4QuadSRC;
using SimpleEndianBinaryIO;
using SimpleEndianTypes;
using System;
using System.Collections.Generic;
using System.Reflection;

namespace AProperty.ManageProp
{
    public static class CommonAdvancedProps
    {
        public static IProperty GetFloatTypeCategory() 
        {
            Func<bool> getter = () => Globals.PropertyGridUseHexFloat;
            Action<bool> setter = (value) => Globals.PropertyGridUseHexFloat = value;

            Func<ReadOnlySpan<char>> label = () => LangText.Prop_FloatType_DisplayName;
            Func<ReadOnlySpan<char>> desc = () => LangText.Prop_FloatType_Description;
            BasicDescriptionTooltip tooltip = new BasicDescriptionTooltip(label, desc);

            IProperty field = new ValueWithListProperty<bool, ContainerForListBox<bool>>(
               label,
                getter, setter,
                ListWidget.Draw,
                () => ListBoxPropData.FloatType_List,
                tooltip.SetTooltip
                );

            IProperty category = new ExplicitCollapsingHeader(() => LangText.Prop_FloatType_Category) { Children = [field] };

            return category;
        }

        public static IProperty GetInternalLineIDCategory(Func<int> GetInternalLineID) 
        {
            return GetInternalLineIDCategory(GetInternalLineID, FuncUtils.ReturnTrue);
        }

        public static IProperty GetInternalLineIDCategory(Func<int> GetInternalLineID, Func<bool> IsVisible)
        {
            IProperty InID = GetInternalLineIDProp(GetInternalLineID);

            IProperty category = new ExplicitCollapsingHeader(() => LangText.Prop_InternalLineID_Category, IsVisible) { Children = [InID] };

            return category;
        }

        private static IProperty GetInternalLineIDProp(Func<int> GetInternalLineID) 
        {
            Func<ReadOnlySpan<char>> label = () => (new TinyUtf16() + LangText.Prop_InternalLineID_DisplayName + ": " + GetInternalLineID()).Text;
            Func<ReadOnlySpan<char>> desc = () => LangText.Prop_InternalLineID_Description;
            BasicDescriptionTooltip tooltip = new BasicDescriptionTooltip(label, desc);

            IProperty field = new ExplicitTextDisabled(label, tooltip.SetTooltip);

            return field;
        }

        private static IProperty GetOrderIDProp(Func<INDEX> GetOrderID)
        {
            Func<ReadOnlySpan<char>> label = () => (new TinyUtf16() + LangText.Prop_IndexOrderID_DisplayName + ": " + GetOrderID()).Text;
            Func<ReadOnlySpan<char>> desc = () => LangText.Prop_IndexOrderID_Description;
            BasicDescriptionTooltip tooltip = new BasicDescriptionTooltip(label, desc);

            IProperty field = new ExplicitTextDisabled(label, tooltip.SetTooltip);

            return field;
        }

        public static IProperty GetInternalLineIDWithOrderIdCategory(Func<int> GetInternalLineID, Func<INDEX> GetOrderID)
        {
            IProperty InID = GetInternalLineIDProp(GetInternalLineID);
            IProperty OrderID = GetOrderIDProp(GetOrderID);

            IProperty category = new ExplicitCollapsingHeader(() => LangText.Prop_InID_With_OrderID_Category) {Children = [InID, OrderID] };

            return category;
        }

        public static IProperty GetAllBytesOfTheLineExx(
            string guiID, int length, Func<ReadOnlySpan<char>> label,
            Func<Span<byte>, int> getter, Action<ReadOnlySpan<byte>> setter,
            Func<bool> IsVisible = null)
        {
            IsVisible ??= FuncUtils.ReturnTrue;

            static ReadOnlySpan<char> desc() => LangText.Prop_LineArray_Description;
            BasicDescriptionTooltip tooltip = new BasicDescriptionTooltip(label, desc);

            LongArrayHexWidget longArrayHex = new LongArrayHexWidget(guiID, length * 2);

            IProperty field = new LongArrayHexProperty(label, getter, setter, longArrayHex.DrawLongArrayHex, length, tooltip.SetTooltip);

            IProperty category = new ExplicitCollapsingHeader(() => LangText.Prop_LineArray_Category, IsVisible) { Children = [field] };

            return category;
        }


        public static IProperty GetBytesOfAnyArray(
            string guiID, int length, string sLabel,
               Func<Span<byte>, int> getter, Action<ReadOnlySpan<byte>> setter,
            Func<Endianness> getEndian, 
            Func<bool> isReadOnly = null,
            Func<bool> isVisible = null, 
            int indentText = 0)
        {
            string big = $"{sLabel} [Hex] (Byte[{length:D1}]) {{Big Endian}}";
            string little = $"{sLabel} [Hex] (Byte[{length:D1}]) {{Little Endian}}";

            Func<ReadOnlySpan<char>> label = () =>
            {
                var endian = getEndian();
                return endian switch
                {
                    Endianness.LittleEndian => little,
                    Endianness.BigEndian => big,
                    _ => string.Empty
                };
            };

            BasicTooltip tooltip = new BasicTooltip(label);

            LongArrayHexWidget longArrayHex = new LongArrayHexWidget(guiID, length * 2);

            IProperty field = new LongArrayHexProperty(label, getter, setter, longArrayHex.DrawLongArrayHex, length, tooltip.SetTooltip, isReadOnly, isVisible, indentText);

            return field;
        }


        public static void CreateTriggerZone_Category_Tag_List_Field<TCategory>
            (Func<FieldInfo, Func<ReadOnlySpan<char>>> makeLabel, Dictionary<string, CPreprop<TCategory>> Preprops) where TCategory : struct
        {
            Preprops.TryGetValue("TriggerZone_Category", out var TriggerZoneCategory);
            if (TriggerZoneCategory?.Preprop is Preprop<byte> preprop)
            {
                Func<ReadOnlySpan<char>> label = makeLabel(TriggerZoneCategory.FieldInfo);

                DescriptionTooltip descriptionTooltip = new DescriptionTooltip(label, preprop.offsetDesc, preprop.pathTag, preprop.description);
                IProperty property = new ValueWithListProperty<byte, ContainerForListBox<byte>>(
                    label, preprop.getter, preprop.setter,
                    ListWidget.Draw,
                    () => ListBoxPropData.TriggerZoneCategory_List,
                    descriptionTooltip.SetTooltip,
                    preprop.isReadOnly,
                    preprop.isVisible,
                    preprop.indentText
                    );

                string newName = "TriggerZone_Category.List";
                var newCProp = new CPreprop<TCategory>(newName, TriggerZoneCategory.Index, TriggerZoneCategory.FieldInfo, TriggerZoneCategory.ParentsAttributes, TriggerZoneCategory.Category, preprop, property, TriggerZoneCategory.IndexList);
                Preprops.Add(newName, newCProp);
            }
        }

        public static void CreateList_Field_For_Prop<TCategory, TValue, TList>
            (string PropName, Func<FieldInfo, Func<ReadOnlySpan<char>>> makeLabel, 
            Dictionary<string, CPreprop<TCategory>> Preprops, Func<TList> list) where TCategory : struct where TValue : struct where TList : ICustomList<TValue>
        {
            Preprops.TryGetValue(PropName, out var foundedProp);
            if (foundedProp.Preprop is Preprop<TValue> preprop)
            {
                Func<ReadOnlySpan<char>> label = makeLabel(foundedProp.FieldInfo);

                DescriptionTooltip descriptionTooltip = new DescriptionTooltip(label, preprop.offsetDesc, preprop.pathTag, preprop.description);
                IProperty property = new ValueWithListProperty<TValue, TList>(
                    label, preprop.getter, preprop.setter,
                    ListWidget.Draw,
                    list,
                    descriptionTooltip.SetTooltip,
                    preprop.isReadOnly,
                    preprop.isVisible,
                    preprop.indentText
                    );

                string newName = PropName + ".List";
                var newCProp = new CPreprop<TCategory>(newName, foundedProp.Index, foundedProp.FieldInfo, foundedProp.ParentsAttributes, foundedProp.Category, preprop, property, foundedProp.IndexList);
                Preprops.Add(newName, newCProp);
            }
        }

        public static void CreateList_Field_For_Prop_With_Button<TCategory, TValue, TList>
            (string PropName, Func<FieldInfo, Func<ReadOnlySpan<char>>> makeLabel,
            Dictionary<string, CPreprop<TCategory>> Preprops, Func<TList> list, Func<Func<TValue>, Action<TValue>, Action> MakeOnClickAction
            ) where TCategory : struct where TValue : struct where TList : ICustomList<TValue>
        {
            Preprops.TryGetValue(PropName, out var foundedProp);
            if (foundedProp.Preprop is Preprop<TValue> preprop)
            {
                Func<ReadOnlySpan<char>> label = makeLabel(foundedProp.FieldInfo);

                Action onClick = MakeOnClickAction(preprop.getter, preprop.setter);

                DescriptionTooltip descriptionTooltip = new DescriptionTooltip(label, preprop.offsetDesc, preprop.pathTag, preprop.description);
                IProperty property = new LeftButtonWithValueWithListProperty<TValue, TList>(
                    label, onClick, preprop.getter, preprop.setter,
                    ListWidget.Draw,
                    list,
                    descriptionTooltip.SetTooltip,
                    preprop.isReadOnly,
                    preprop.isVisible,
                    preprop.indentText
                    );

                string newName = PropName + ".List";
                var newCProp = new CPreprop<TCategory>(newName, foundedProp.Index, foundedProp.FieldInfo, foundedProp.ParentsAttributes, foundedProp.Category, preprop, property, foundedProp.IndexList);
                Preprops.Add(newName, newCProp);
            }
        }

        public static IProperty GetPropertyWithButton_MoveCameraToSelectedObj()
        {
            Func<ReadOnlySpan<char>> label = () => LangText.Prop_Button_Text_MoveCameraToSelectedObj;
            return new ExplicitButtonOnly(label, ViewportToolstrip.MoveCameraToSelectedObj_Action);
        }

        public static IProperty GetPropertyWithButton_OpenMultiSelectEditor()
        {
            Action onClick = () => { MultiSelectEditorPopup.ShowMultiSelectEditorPopup = true; };

            Func<ReadOnlySpan<char>> label = () => LangText.Prop_Button_Text_OpenMultiSelectEditor;
            return new ExplicitButtonOnly(label, onClick);
        }

        public static IProperty GetPropertyWithButton_OpenSetInAnyOffsetEditor()
        {
            Action onClick = () => { SetInAnyOffsetEditorPopup.ShowSetInAnyOffsetEditorPopup = true; };

            Func<ReadOnlySpan<char>> label = () => LangText.Prop_Button_Text_OpenSetInAnyOffsetEditor;
            return new ExplicitButtonOnly(label, onClick);
        }

        public static IProperty Get_AdvancedOptions_Category_Only_OpenMultiSelectEditor(Func<bool> IsVisible = null)
        {
            IProperty category = new ExplicitCollapsingHeader(() => LangText.Prop_AdvancedOptions_Category, IsVisible ?? FuncUtils.ReturnTrue)
            { Children = [ GetPropertyWithButton_OpenMultiSelectEditor() ]};
            return category;
        }

        public static IProperty Get_AdvancedOptions_Category_WithOut_OpenSetInAnyOffsetEditor(Func<bool> IsVisible = null)
        {
            IProperty category = new ExplicitCollapsingHeader(() => LangText.Prop_AdvancedOptions_Category, IsVisible ?? FuncUtils.ReturnTrue)
            { Children = [ 
                GetPropertyWithButton_MoveCameraToSelectedObj(),
                GetPropertyWithButton_OpenMultiSelectEditor() 
            ] };
            return category;
        }

        public static IProperty Get_AdvancedOptions_Category_WithOutMove(Func<bool> IsVisible = null) 
        {
            IProperty category = new ExplicitCollapsingHeader(() => LangText.Prop_AdvancedOptions_Category, IsVisible ?? FuncUtils.ReturnTrue)
            { Children = [
                GetPropertyWithButton_OpenMultiSelectEditor(),
                GetPropertyWithButton_OpenSetInAnyOffsetEditor()
            ] };
            return category;
        }

        public static IProperty Get_AdvancedOptions_Category(Func<bool> IsVisible = null)
        {
            IProperty category = new ExplicitCollapsingHeader(() => LangText.Prop_AdvancedOptions_Category, IsVisible ?? FuncUtils.ReturnTrue)
            {Children = [
                GetPropertyWithButton_MoveCameraToSelectedObj(),
                GetPropertyWithButton_OpenMultiSelectEditor(),
                GetPropertyWithButton_OpenSetInAnyOffsetEditor()
            ] };
            return category;
        }

        public static IProperty Get_AdvancedOptions_Category_ForExtraSpecial(Func<bool> IsVisible = null) 
        {
            IProperty category = new ExplicitCollapsingHeader(() => LangText.Prop_AdvancedOptions_Category, IsVisible ?? FuncUtils.ReturnTrue) 
            { Children = [GetPropertyWithButton_MoveCameraToSelectedObj()] };
            return category;
        }

        public static IProperty Get_BitFlagFieldByteProperty(
            Dictionary<byte, Func<ReadOnlySpan<char>>> flags, 
            Func<ReadOnlySpan<char>> mainLabel, 
            Func<byte> maingetter, Action<byte> mainSetter, ImGuiDrawFunc<byte> mainDrawFunc,
            Action mainDescriptionTooltip = null, 
            Func<bool> mainIsReadOnly = null, 
            Func<bool> mainIsVisible = null, 
            int mainIndentText = 0) 
        {
            Func<ReadOnlySpan<char>> labelF1 = () => "Bitflag 1 [0x01]: Unknown";
            Func<ReadOnlySpan<char>> labelF2 = () => "Bitflag 2 [0x02]: Unknown";
            Func<ReadOnlySpan<char>> labelF3 = () => "Bitflag 3 [0x04]: Unknown";
            Func<ReadOnlySpan<char>> labelF4 = () => "Bitflag 4 [0x08]: Unknown";
            Func<ReadOnlySpan<char>> labelF5 = () => "Bitflag 5 [0x10]: Unknown";
            Func<ReadOnlySpan<char>> labelF6 = () => "Bitflag 6 [0x20]: Unknown";
            Func<ReadOnlySpan<char>> labelF7 = () => "Bitflag 7 [0x40]: Unknown";
            Func<ReadOnlySpan<char>> labelF8 = () => "Bitflag 8 [0x80]: Unknown";

            if (flags.TryGetValue(0x01, out var value1)) { labelF1 = () => (new TinyUtf16() + "Bitflag 1 [0x01]: " + value1()).Text; }
            if (flags.TryGetValue(0x02, out var value2)) { labelF2 = () => (new TinyUtf16() + "Bitflag 2 [0x02]: " + value2()).Text; }
            if (flags.TryGetValue(0x04, out var value3)) { labelF3 = () => (new TinyUtf16() + "Bitflag 3 [0x04]: " + value3()).Text; }
            if (flags.TryGetValue(0x08, out var value4)) { labelF4 = () => (new TinyUtf16() + "Bitflag 4 [0x08]: " + value4()).Text; }
            if (flags.TryGetValue(0x10, out var value5)) { labelF5 = () => (new TinyUtf16() + "Bitflag 5 [0x10]: " + value5()).Text; }
            if (flags.TryGetValue(0x20, out var value6)) { labelF6 = () => (new TinyUtf16() + "Bitflag 6 [0x20]: " + value6()).Text; }
            if (flags.TryGetValue(0x40, out var value7)) { labelF7 = () => (new TinyUtf16() + "Bitflag 7 [0x40]: " + value7()).Text; }
            if (flags.TryGetValue(0x80, out var value8)) { labelF8 = () => (new TinyUtf16() + "Bitflag 8 [0x80]: " + value8()).Text; }

            CheckBoxFlagWidget WF1 = new CheckBoxFlagWidget("##Flag1", 0x01);
            CheckBoxFlagWidget WF2 = new CheckBoxFlagWidget("##Flag2", 0x02);
            CheckBoxFlagWidget WF3 = new CheckBoxFlagWidget("##Flag3", 0x04);
            CheckBoxFlagWidget WF4 = new CheckBoxFlagWidget("##Flag4", 0x08);
            CheckBoxFlagWidget WF5 = new CheckBoxFlagWidget("##Flag5", 0x10);
            CheckBoxFlagWidget WF6 = new CheckBoxFlagWidget("##Flag6", 0x20);
            CheckBoxFlagWidget WF7 = new CheckBoxFlagWidget("##Flag7", 0x40);
            CheckBoxFlagWidget WF8 = new CheckBoxFlagWidget("##Flag8", 0x80);

            BasicTooltip b1 = new BasicTooltip(labelF1);
            BasicTooltip b2 = new BasicTooltip(labelF2);
            BasicTooltip b3 = new BasicTooltip(labelF3);
            BasicTooltip b4 = new BasicTooltip(labelF4);
            BasicTooltip b5 = new BasicTooltip(labelF5);
            BasicTooltip b6 = new BasicTooltip(labelF6);
            BasicTooltip b7 = new BasicTooltip(labelF7);
            BasicTooltip b8 = new BasicTooltip(labelF8);

            CheckBoxItemProperty<byte> flag1 = new CheckBoxItemProperty<byte>(labelF1, maingetter, mainSetter, WF1.UseCheckBox, b1.SetTooltip, mainIsReadOnly, mainIsVisible, mainIndentText + 10, MyStyle.CheckBoxPropBackColor1);
            CheckBoxItemProperty<byte> flag2 = new CheckBoxItemProperty<byte>(labelF2, maingetter, mainSetter, WF2.UseCheckBox, b2.SetTooltip, mainIsReadOnly, mainIsVisible, mainIndentText + 10, MyStyle.CheckBoxPropBackColor2);
            CheckBoxItemProperty<byte> flag3 = new CheckBoxItemProperty<byte>(labelF3, maingetter, mainSetter, WF3.UseCheckBox, b3.SetTooltip, mainIsReadOnly, mainIsVisible, mainIndentText + 10, MyStyle.CheckBoxPropBackColor1);
            CheckBoxItemProperty<byte> flag4 = new CheckBoxItemProperty<byte>(labelF4, maingetter, mainSetter, WF4.UseCheckBox, b4.SetTooltip, mainIsReadOnly, mainIsVisible, mainIndentText + 10, MyStyle.CheckBoxPropBackColor2);
            CheckBoxItemProperty<byte> flag5 = new CheckBoxItemProperty<byte>(labelF5, maingetter, mainSetter, WF5.UseCheckBox, b5.SetTooltip, mainIsReadOnly, mainIsVisible, mainIndentText + 10, MyStyle.CheckBoxPropBackColor1);
            CheckBoxItemProperty<byte> flag6 = new CheckBoxItemProperty<byte>(labelF6, maingetter, mainSetter, WF6.UseCheckBox, b6.SetTooltip, mainIsReadOnly, mainIsVisible, mainIndentText + 10, MyStyle.CheckBoxPropBackColor2);
            CheckBoxItemProperty<byte> flag7 = new CheckBoxItemProperty<byte>(labelF7, maingetter, mainSetter, WF7.UseCheckBox, b7.SetTooltip, mainIsReadOnly, mainIsVisible, mainIndentText + 10, MyStyle.CheckBoxPropBackColor1);
            CheckBoxItemProperty<byte> flag8 = new CheckBoxItemProperty<byte>(labelF8, maingetter, mainSetter, WF8.UseCheckBox, b8.SetTooltip, mainIsReadOnly, mainIsVisible, mainIndentText + 10, MyStyle.CheckBoxPropBackColor2);

            List<IProperty> list = [flag1, flag2, flag3, flag4, flag5, flag6, flag7, flag8];
            return new ExplicitTreeNodeExWithValueProperty<byte>(mainLabel, maingetter, mainSetter, mainDrawFunc, mainDescriptionTooltip, mainIsReadOnly, mainIsVisible, false, mainIndentText) {Children = list };
        }

        public static void CreateBitFlagFieldByteProperty<TCategory>(string PropName, 
            Dictionary<string, CPreprop<TCategory>> Preprops, 
            Dictionary<byte, Func<ReadOnlySpan<char>>> BitflagDic)
        {
            Preprops.TryGetValue(PropName, out var foundedProp);
            if (foundedProp.Preprop is Preprop<byte> preprop) 
            {
                DescriptionTooltip descriptionTooltip = new DescriptionTooltip(preprop.label, preprop.offsetDesc, preprop.pathTag, preprop.description);

                var property = Get_BitFlagFieldByteProperty(BitflagDic, 
                    preprop.label, 
                    preprop.getter, 
                    preprop.setter, 
                    preprop.drawFunc,
                    descriptionTooltip.SetTooltip,
                    preprop.isReadOnly,
                    preprop.isVisible,
                    preprop.indentText);
                
                var newCProp = new CPreprop<TCategory>(PropName, 
                    foundedProp.Index, 
                    foundedProp.FieldInfo, 
                    foundedProp.ParentsAttributes, 
                    foundedProp.Category, 
                    preprop, property, 
                    foundedProp.IndexList,
                    foundedProp.MultiSelectionInfo,
                    foundedProp.GetSetMethods);
                Preprops[PropName] = newCProp;
            }
        }


    }
}
