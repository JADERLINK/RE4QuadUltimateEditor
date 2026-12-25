using Archives.AProject;
using Archives.Interfaces;
using Archives.Others;
using Archives.ZNodes;
using GuiControl.Utility;
using ImGuiNET;
using PropertyGrid;
using PropertyGrid.Drawers.Widget;
using Re4QuadLangSRC;
using Re4QuadUtils;
using Re4QuadSRC.Enums;
using SimpleEndianBinaryIO;
using SimpleEndianTypes;
using System;
using System.Collections.Generic;

namespace GuiControl.Controls.PopupPanel
{
    public class SetInAnyOffsetEditorPopup
    {
        private static bool _ShowSetInAnyOffsetEditorPopup = false;

        public static bool ShowSetInAnyOffsetEditorPopup
        {
            get => _ShowSetInAnyOffsetEditorPopup;
            set
            {
                _ShowSetInAnyOffsetEditorPopup = value;
                if (value == false)
                {
                    CurrentInstance?.ReleaseResources();
                    CurrentInstance = null;
                }
            }
        }

        private static SetInAnyOffsetEditorPopup CurrentInstance = null;

        public static void Draw()
        {
            if (ShowSetInAnyOffsetEditorPopup)
            {
                if (CurrentInstance == null)
                {
                    CurrentInstance = new SetInAnyOffsetEditorPopup();
                }

                CurrentInstance.RenderSetInAnyOffsetEditorPopup();
            }
        }

        private void ReleaseResources()
        {
            if (SceneManager.SelectedTreeView.SelectedNodes.Count > 1)
            {
                HashSet<GroupType> usedGroups = new HashSet<GroupType>();
                foreach (var item in SceneManager.SelectedTreeView.SelectedNodes.Values)
                {
                    if (item.Node is ObjectNode obj && usedGroups.Contains(obj.Group) == false) 
                    {
                        PropGrid.PropertiesSets[obj.Group].Data.DefineData(null);
                        usedGroups.Add(obj.Group);
                    }
                
                }
            }
        }

        private enum EndianType: int
        {
            END = 0,
            BIG = 1,
            LITTLE = 2,
            NONE = 3,
        }

        private enum ValueType : int
        {
            U64,
            S64,
            U32,
            S32,
            U16,
            S16,
            U8,
            S8,
            FLOAT,
            BYTEARRAY,
        }

        private enum ValueDisplay : int
        {
            NUMBER,
            BYTEARRAY,
            FLOAT,
        }

        private enum ValueEditMode : int
        {
            HEX,
            DEC,
            OFF,
        }

        //-----------

        private static EndianType _EndianType = EndianType.END;
        private static ValueType _ValueType = ValueType.U64;
        private static ValueDisplay _ValueDisplay = ValueDisplay.NUMBER;
        private static ValueEditMode _ValueEditMode = ValueEditMode.HEX;
        private static int __ByteArrayLength = 1;
        private static int __StartOffset = 0;
        private static AnyNumber __EditingValue = 0;
        private static decimal __ProgSumValue = 0;
        private static decimal __AddCurrentValue = 0;
        private static byte[] __ByteArrayAny = new byte[500];

        private static bool useProgSum = false;
        private static bool useAddCurrent = false;

        private readonly AdvWidget Adv__EditingValue;
        private readonly LongArrayHexWidget LongArray__EditingValue;
        private string _NoValueToEdit = "";
        private static ImGuiInputTextFlags _StartOffsetDisplayMode = ImGuiInputTextFlags.CharsDecimal;

        //-------------

        private readonly bool HasExtrasSelected = false;

        private SetInAnyOffsetEditorPopup()
        {
            LongArray__EditingValue = new LongArrayHexWidget("##___InputLongArrayHexWidget");
            Adv__EditingValue = new AdvWidget("##___InputAdvWidget");
            adv__ProgSumValue = new AdvWidget("##ProgressiveSum_");
            adv__AddCurrentValue = new AdvWidget("##AddCurrentValue_");

            foreach (var pair in SceneManager.SelectedTreeView.SelectedNodes)
            {
                if (pair.Value.Node.Group == GroupType.EXTRAS)
                {
                    HasExtrasSelected = true;
                    break;
                }
            }
        }

        private (int x, int y) selectedNodesTextPos = (0, 0);

        private void RenderSetInAnyOffsetEditorPopup()
        {
            TinyUtf16 refText = new TinyUtf16();

            void CLOSE()
            {
                WuantToClose = true;
            }

            SelectedNodesPanel.DrawSideInformation(selectedNodesTextPos.x, selectedNodesTextPos.y);

            var popupId = (refText + LangText.Popup_SetInAnyOffsetEditor + "###SetInAnyOffsetEditorPopup").Text;

            if (!ImGui.IsPopupOpen(popupId)) { ImGui.OpenPopup(popupId); }

            //center window
            SysVector2 center = ImGui.GetMainViewport().GetCenter();
            ImGui.SetNextWindowPos(center, ImGuiCond.Appearing, new SysVector2(0.5f, 0.5f));

            //size
            ImGui.SetNextWindowSize(SysVector2.Zero, ImGuiCond.Always);

            bool IsOpen = true;

            ImGui.PushFont(UtilityFont.mainFontBold);
            IsPopupModalOpen = ImGui.BeginPopupModal(popupId, ref IsOpen, ImGuiWindowFlags.NoSavedSettings | ImGuiWindowFlags.Modal | ImGuiWindowFlags.NoResize | ImGuiWindowFlags.HorizontalScrollbar);
            ImGui.PopFont();

            if (IsOpen == false) { CLOSE(); }

            if (IsPopupModalOpen)
            {
                ImGui.PushStyleColor(ImGuiCol.PopupBg, ImGui.GetStyle().Colors[(int)ImGuiCol.FrameBg]);

                ImGui.BeginDisabled(_EndianType == EndianType.NONE);

                ImGui.Text(LangText.SetInAnyOffsetEditorPopup_Text_SelectEndianType);

                if (ImGui.RadioButton("END", _EndianType == EndianType.END))
                {
                    _EndianType = EndianType.END;
                }

                ImGui.SameLine();

                if (ImGui.RadioButton("BIG", _EndianType == EndianType.BIG))
                {
                    _EndianType = EndianType.BIG;
                }

                ImGui.SameLine();

                if (ImGui.RadioButton("LITTLE", _EndianType == EndianType.LITTLE))
                {
                    _EndianType = EndianType.LITTLE;
                }
                ImGui.EndDisabled();

                void _ValueEditModeIsOFF() 
                {
                    if (_ValueEditMode == ValueEditMode.OFF)
                    {
                        _ValueEditMode = ValueEditMode.HEX;
                        __EditingValue.BYTEARRAY8.SetValue(__ByteArrayAny);
                    }
                }


                ImGui.Text(LangText.SetInAnyOffsetEditorPopup_Text_SelectValueType);

                if (ImGui.RadioButton("U64 (Ulong)", _ValueType == ValueType.U64))
                {
                    _ValueType = ValueType.U64;
                    if (_EndianType == EndianType.NONE)
                    {
                        _EndianType = EndianType.END;
                    }
                    _ValueDisplay = ValueDisplay.NUMBER;
                    _ValueEditModeIsOFF();
                }

                ImGui.SameLine();

                if (ImGui.RadioButton("U32 (Uint)", _ValueType == ValueType.U32))
                {
                    _ValueType = ValueType.U32;
                    if (_EndianType == EndianType.NONE)
                    {
                        _EndianType = EndianType.END;
                    }
                    _ValueDisplay = ValueDisplay.NUMBER;
                    _ValueEditModeIsOFF();
                }

                ImGui.SameLine();

                if (ImGui.RadioButton("U16 (Ushort)", _ValueType == ValueType.U16))
                {
                    _ValueType = ValueType.U16;
                    if (_EndianType == EndianType.NONE)
                    {
                        _EndianType = EndianType.END;
                    }
                    _ValueDisplay = ValueDisplay.NUMBER;
                    _ValueEditModeIsOFF();
                }


                // new line

                if (ImGui.RadioButton("S64 (Long)", _ValueType == ValueType.S64))
                {
                    _ValueType = ValueType.S64;
                    if (_EndianType == EndianType.NONE)
                    {
                        _EndianType = EndianType.END;
                    }
                    _ValueDisplay = ValueDisplay.NUMBER;
                    _ValueEditModeIsOFF();
                }

                ImGui.SameLine();

                if (ImGui.RadioButton("S32 (Int)", _ValueType == ValueType.S32))
                {
                    _ValueType = ValueType.S32;
                    if (_EndianType == EndianType.NONE)
                    {
                        _EndianType = EndianType.END;
                    }
                    _ValueDisplay = ValueDisplay.NUMBER;
                    _ValueEditModeIsOFF();
                }

                ImGui.SameLine();

                if (ImGui.RadioButton("S16 (Short)", _ValueType == ValueType.S16))
                {
                    _ValueType = ValueType.S16;
                    if (_EndianType == EndianType.NONE)
                    {
                        _EndianType = EndianType.END;
                    }
                    _ValueDisplay = ValueDisplay.NUMBER;
                    _ValueEditModeIsOFF();
                }

                ImGui.SameLine();

                if (ImGui.RadioButton("Float", _ValueType == ValueType.FLOAT))
                {
                    _ValueType = ValueType.FLOAT;
                    if (_EndianType == EndianType.NONE)
                    {
                        _EndianType = EndianType.END;
                    }
                    _ValueDisplay = ValueDisplay.FLOAT;
                    _ValueEditModeIsOFF();
                }

                // new line

                if (ImGui.RadioButton("U8 (Byte)", _ValueType == ValueType.U8))
                {
                    _ValueType = ValueType.U8;
                    _EndianType = EndianType.NONE;
                    _ValueDisplay = ValueDisplay.NUMBER;
                    _ValueEditModeIsOFF();
                }

                ImGui.SameLine();

                if (ImGui.RadioButton("S8 (Byte)", _ValueType == ValueType.S8))
                {
                    _ValueType = ValueType.S8;
                    _EndianType = EndianType.NONE;
                    _ValueDisplay = ValueDisplay.NUMBER;
                    _ValueEditModeIsOFF();
                }

                ImGui.SameLine();

                if (ImGui.RadioButton("Byte Array", _ValueType == ValueType.BYTEARRAY))
                {
                    _ValueType = ValueType.BYTEARRAY;
                    _EndianType = EndianType.NONE;
                    _ValueDisplay = ValueDisplay.BYTEARRAY;
                    useProgSum = false;
                    useAddCurrent = false;

                    if (_ValueEditMode != ValueEditMode.OFF)
                    {
                        _ValueEditMode = ValueEditMode.OFF;
                        var val = __EditingValue.BYTEARRAY8.GetValue();
                        for (int i = 0; i < __ByteArrayAny.Length && i < val.Length; i++)
                        {
                            __ByteArrayAny[i] = val[i];
                        }
                    }
                }

                ImGui.SameLine();


                ImGui.BeginDisabled(_ValueType != ValueType.BYTEARRAY);
                ImGui.Text((new TinyUtf16() + "| " + LangText.SetInAnyOffsetEditorPopup_Text_ByteArrayLength).Text);

                ImGui.SameLine();

                ImGui.SetNextItemWidth(ImGui.CalcTextSize("000000").X +(UtilityFont.FontSize + (ImGui.GetStyle().ItemInnerSpacing.X * 4)) * 2);
                if (ImGui.InputInt("##ByteArrayLength", ref __ByteArrayLength, 1, 10, ImGuiInputTextFlags.CharsDecimal))
                {
                    __ByteArrayLength = Math.Clamp(__ByteArrayLength, 1, 500);
                }
                ImGui.EndDisabled();

                ImGui.SameLine();
                var widthLimit = ImGui.GetCursorPosX() + 20;
                ImGui.NewLine();

                //-------------

                float half = widthLimit * 0.5f;

                float extraHalf80 = UtilityFont.AverageFontWidth * 10;
                float extraHalf44 = UtilityFont.AverageFontWidth * 6.28f;

                //-------------

                ImGui.BeginDisabled(_ValueDisplay == ValueDisplay.BYTEARRAY || useAddCurrent);
                ImGui.BeginChild("##EditMode_BeginChild", new SysVector2(half + extraHalf80, 0), ImGuiChildFlags.AlwaysAutoResize | ImGuiChildFlags.AutoResizeY);
                ImGui.Text("Edit Mode:");

                if (ImGui.RadioButton("HEX##EditMode", _ValueEditMode == ValueEditMode.HEX))
                {
                    _ValueEditMode = ValueEditMode.HEX;
                }

                ImGui.SameLine();
                
                if (ImGui.RadioButton("DEC##EditMode", _ValueEditMode == ValueEditMode.DEC))
                {
                    _ValueEditMode = ValueEditMode.DEC;
                }
                ImGui.EndChild();
                ImGui.EndDisabled();

                ImGui.SameLine();

                ImGui.BeginChild("##StartOffsetMode_BeginChild", new SysVector2(half - extraHalf80, 0), ImGuiChildFlags.AlwaysAutoResize | ImGuiChildFlags.AutoResizeY);

                ImGui.Text(LangText.SetInAnyOffsetEditorPopup_Text_OffsetDisplayMode);

                if (ImGui.RadioButton("HEX##_StartOffsetDisplayMode", _StartOffsetDisplayMode.HasFlagFast(ImGuiInputTextFlags.CharsHexadecimal)))
                {
                    _StartOffsetDisplayMode = ImGuiInputTextFlags.CharsHexadecimal;
                }

                ImGui.SameLine();

                if (ImGui.RadioButton("DEC##_StartOffsetDisplayMode", _StartOffsetDisplayMode.HasFlagFast(ImGuiInputTextFlags.CharsDecimal)))
                {
                    _StartOffsetDisplayMode = ImGuiInputTextFlags.CharsDecimal;
                }

                ImGui.EndChild();

                //-----

                ImGui.BeginDisabled(useAddCurrent);
                ImGui.BeginChild("##SinputText_BeginChild", new SysVector2(half + extraHalf80, 0), ImGuiChildFlags.AlwaysAutoResize | ImGuiChildFlags.AutoResizeY);
                ImGui.Text(LangText.SetInAnyOffsetEditorPopup_Text_ValueToSet);

                ImGui.SetNextItemWidth(-1);

                     if (_ValueEditMode == ValueEditMode.DEC && _ValueType == ValueType.U8) { Adv__EditingValue.DrawU8Dec(ref __EditingValue.U8); }
                else if (_ValueEditMode == ValueEditMode.DEC && _ValueType == ValueType.S8) { Adv__EditingValue.DrawS8Dec(ref __EditingValue.S8); }
                else if (_ValueEditMode == ValueEditMode.DEC && _ValueType == ValueType.U16) { Adv__EditingValue.DrawU16Dec(ref __EditingValue.U16); }
                else if (_ValueEditMode == ValueEditMode.DEC && _ValueType == ValueType.S16) { Adv__EditingValue.DrawS16Dec(ref __EditingValue.S16); }
                else if (_ValueEditMode == ValueEditMode.DEC && _ValueType == ValueType.U32) { Adv__EditingValue.DrawU32Dec(ref __EditingValue.U32); }
                else if (_ValueEditMode == ValueEditMode.DEC && _ValueType == ValueType.S32) { Adv__EditingValue.DrawS32Dec(ref __EditingValue.S32); }
                else if (_ValueEditMode == ValueEditMode.DEC && _ValueType == ValueType.U64) { Adv__EditingValue.DrawU64Dec(ref __EditingValue.U64); }
                else if (_ValueEditMode == ValueEditMode.DEC && _ValueType == ValueType.S64) { Adv__EditingValue.DrawS64Dec(ref __EditingValue.S64); }
                else if (_ValueEditMode == ValueEditMode.DEC && _ValueType == ValueType.FLOAT) { Adv__EditingValue.DrawFloat(ref __EditingValue.FLOAT); }

                else if (_ValueEditMode == ValueEditMode.HEX && _ValueType == ValueType.U8) { Adv__EditingValue.DrawU8Hex(ref __EditingValue.U8); }
                else if (_ValueEditMode == ValueEditMode.HEX && _ValueType == ValueType.S8) { Adv__EditingValue.DrawS8Hex(ref __EditingValue.S8); }
                else if (_ValueEditMode == ValueEditMode.HEX && _ValueType == ValueType.U16) { Adv__EditingValue.DrawU16Hex(ref __EditingValue.U16); }
                else if (_ValueEditMode == ValueEditMode.HEX && _ValueType == ValueType.S16) { Adv__EditingValue.DrawS16Hex(ref __EditingValue.S16); }
                else if (_ValueEditMode == ValueEditMode.HEX && _ValueType == ValueType.U32) { Adv__EditingValue.DrawU32Hex(ref __EditingValue.U32); }
                else if (_ValueEditMode == ValueEditMode.HEX && _ValueType == ValueType.S32) { Adv__EditingValue.DrawS32Hex(ref __EditingValue.S32); }
                else if (_ValueEditMode == ValueEditMode.HEX && _ValueType == ValueType.U64) { Adv__EditingValue.DrawU64Hex(ref __EditingValue.U64); }
                else if (_ValueEditMode == ValueEditMode.HEX && _ValueType == ValueType.S64) { Adv__EditingValue.DrawS64Hex(ref __EditingValue.S64); }
                else if (_ValueEditMode == ValueEditMode.HEX && _ValueType == ValueType.FLOAT) { Adv__EditingValue.DrawU32Hex(ref __EditingValue.U32); }

                else if (_ValueType == ValueType.BYTEARRAY) { LongArray__EditingValue.DrawLongArrayHex(ref __ByteArrayAny, __ByteArrayLength); }

                else { ImGui.InputText("##___Input", ref _NoValueToEdit, 0); }

                ImGui.EndChild();
                ImGui.EndDisabled(); //useAddCurrent

                ImGui.SameLine();

                ImGui.BeginChild("##StartOffset_BeginChild", new SysVector2(half - extraHalf80, 0), ImGuiChildFlags.AlwaysAutoResize | ImGuiChildFlags.AutoResizeY);

                ImGui.Text(LangText.SetInAnyOffsetEditorPopup_Text_StartOffsetToSet);
                ImGui.SetNextItemWidth(-1);
                if (ImGui.InputInt("##StartOffset", ref __StartOffset, 1, 10, _StartOffsetDisplayMode))
                {
                    __StartOffset = Math.Clamp(__StartOffset, 0, 500);
                }
                ImGui.EndChild();

                //----
                ImGui.Spacing();

                ImGui.BeginDisabled(_ValueDisplay == ValueDisplay.BYTEARRAY || useAddCurrent);
                ImGui.BeginChild("BeginChildProgressiveSum", new SysVector2(half - extraHalf44, 0), ImGuiChildFlags.AlwaysAutoResize | ImGuiChildFlags.AutoResizeY | ImGuiChildFlags.Borders);
                RenderGroupBox(ref useProgSum, ref __ProgSumValue, LangText.SetInAnyOffsetEditorPopup_Text_Progressively_add, adv__ProgSumValue);
                ImGui.EndChild();
                ImGui.EndDisabled(); //_ValueDisplay == ValueDisplay.BYTEARRAY || useAddCurrent

                ImGui.SameLine();

                ImGui.BeginDisabled(_ValueDisplay == ValueDisplay.BYTEARRAY);
                ImGui.BeginChild("BeginChildCurrentAdd", new SysVector2(half + extraHalf44, 0), ImGuiChildFlags.AlwaysAutoResize | ImGuiChildFlags.AutoResizeY | ImGuiChildFlags.Borders);
                RenderGroupBox(ref useAddCurrent, ref __AddCurrentValue, LangText.SetInAnyOffsetEditorPopup_Text_Current_value_plus_value_to_add, adv__AddCurrentValue);
                ImGui.EndChild();
                ImGui.EndDisabled(); //_ValueDisplay == ValueDisplay.BYTEARRAY

                ImGui.SameLine();
                widthLimit = ImGui.GetCursorPosX();
                ImGui.NewLine();

                //FOOTER
                ImGui.Spacing();

                ImGui.PushFont(UtilityFont.mainFontBold);
                float buttonWidth = UtilityFont.AverageFontWidth * 18;
                if (ImGui.Button((new TinyUtf16() + LangText.SetInAnyOffsetEditorPopup_Text_SetValue + "##SetValue").Text, new SysVector2(buttonWidth, 0)))
                {
                    SetValue();
                }

                ImGui.SameLine();

                ImGui.SetCursorPosX(widthLimit - buttonWidth - ImGui.GetStyle().WindowPadding.X);

                //quit
                if (ImGui.Button((new TinyUtf16() + LangText.SetInAnyOffsetEditorPopup_Text_Close + "##Close").Text, new SysVector2(buttonWidth, 0))
                || (ImGui.IsKeyPressed(ImGuiKey.Escape) && ImGui.IsKeyDown(ImGuiKey.LeftShift) == false))
                {
                    CLOSE();
                }

                ImGui.PopFont();
                ImGui.PopStyleColor();
            }

            selectedNodesTextPos.x = (int)ImGui.GetCursorScreenPos().X - 16;
            selectedNodesTextPos.y = (int)ImGui.GetCursorScreenPos().Y;
        }

        private bool IsPopupModalOpen = false;
        private bool WuantToClose = false;

        public static void EndThisPopup()
        {
            CurrentInstance?._EndThisPopup();
        }

        private void _EndThisPopup()
        {
            if (WuantToClose)
            {
                ShowSetInAnyOffsetEditorPopup = false;
                ImGui.CloseCurrentPopup();
            }

            if (IsPopupModalOpen)
            {
                ImGui.EndPopup();
            }
        }



        private readonly AdvWidget adv__ProgSumValue;
        private readonly AdvWidget adv__AddCurrentValue;

        private void RenderGroupBox(ref bool enabled, ref decimal value, string checkLabel, AdvWidget advWidget)
        {
            ImGui.Checkbox(checkLabel, ref enabled);

            ImGui.Separator();
            ImGui.Spacing();

            ImGui.BeginDisabled(!enabled);

            ImGui.Text(LangText.SetInAnyOffsetEditorPopup_Text_Value_to_be_added);
            ImGui.SetNextItemWidth(-1);
            advWidget.DrawDecimal(ref value);

            ImGui.EndDisabled();
        }

        private void SetValue()
        {
            ulong EntriesChanged = 0;

            Endianness endianness = _EndianType == EndianType.BIG ? Endianness.BigEndian : Endianness.LittleEndian;

            decimal ProgSumTemp = 0;

            ReadOnlySpan<byte> arrayToSet = _ValueType == ValueType.BYTEARRAY ? __ByteArrayAny.AsSpan(0, __ByteArrayLength) : ReadOnlySpan<byte>.Empty;

            foreach (var item in SceneManager.SelectedTreeView.SelectedNodes)
            {
                if (item.Value.Node is ObjectNode obj && item.Value.Node.Parent is IGetPropDataSource getProp)
                {
                    if (getProp.Group == GroupType.EXTRAS) { continue; }

                    if (HasExtrasSelected && (getProp.Group == GroupType.AEV || getProp.Group == GroupType.ITA)) { continue; }

                    if (SceneManager.SelectedTreeView.SelectedNodes.Count > 1)
                    {
                        PropGrid.PropertiesSets[getProp.Group].Data.DefineData(getProp.GetPropDataSource(obj.ObjLineRef));
                    }

                    var GetSetValueInAnyOffset = PropGrid.PropertiesSets[getProp.Group].Component().MultiSelection.SetInAnyOffset.GetSetValueInAnyOffset;

                    if (_EndianType == EndianType.END)
                    {
                        endianness = PropGrid.PropertiesSets[getProp.Group].Component().MultiSelection.SetInAnyOffset.GetEndian();
                    }


                    if (_ValueType == ValueType.FLOAT)
                    {
                        float valueToSet = __EditingValue.FLOAT;

                        if (useAddCurrent)
                        {
                            valueToSet = GetSetValueInAnyOffset.GetFloat(__StartOffset, endianness);
                            valueToSet = UncheckedUtils.altSum(valueToSet, __AddCurrentValue);
                        }
                        else if (useProgSum)
                        {
                            valueToSet = UncheckedUtils.altSum(valueToSet, ProgSumTemp);
                            try { ProgSumTemp += __ProgSumValue; } catch { }
                        }

                        GetSetValueInAnyOffset.SetFloat(valueToSet, __StartOffset, endianness);
                    }
                    else if (_ValueType == ValueType.U8)
                    {
                        byte valueToSet = __EditingValue.U8;

                        if (useAddCurrent)
                        {
                            valueToSet = GetSetValueInAnyOffset.GetU8(__StartOffset);
                            valueToSet = UncheckedUtils.rotateU8(valueToSet + __AddCurrentValue);
                        }
                        else if (useProgSum)
                        {
                            valueToSet = UncheckedUtils.rotateU8(valueToSet + ProgSumTemp);
                            try { ProgSumTemp += __ProgSumValue; } catch { }
                        }

                        GetSetValueInAnyOffset.SetU8(valueToSet, __StartOffset);
                    }
                    else if (_ValueType == ValueType.S8)
                    {
                        sbyte valueToSet = __EditingValue.S8;

                        if (useAddCurrent)
                        {
                            valueToSet = GetSetValueInAnyOffset.GetS8(__StartOffset);
                            valueToSet = UncheckedUtils.rotateS8(valueToSet + __AddCurrentValue);
                        }
                        else if (useProgSum)
                        {
                            valueToSet = UncheckedUtils.rotateS8(valueToSet + ProgSumTemp);
                            try { ProgSumTemp += __ProgSumValue; } catch { }
                        }

                        GetSetValueInAnyOffset.SetS8(valueToSet, __StartOffset);
                    }
                    else if (_ValueType == ValueType.U16)
                    {
                        ushort valueToSet = __EditingValue.U16;

                        if (useAddCurrent)
                        {
                            valueToSet = GetSetValueInAnyOffset.GetU16(__StartOffset, endianness);
                            valueToSet = UncheckedUtils.rotateU16(valueToSet + __AddCurrentValue);
                        }
                        else if (useProgSum)
                        {
                            valueToSet = UncheckedUtils.rotateU16(valueToSet + ProgSumTemp);
                            try { ProgSumTemp += __ProgSumValue; } catch { }
                        }

                        GetSetValueInAnyOffset.SetU16(valueToSet, __StartOffset, endianness);
                    }
                    else if (_ValueType == ValueType.S16)
                    {
                        short valueToSet = __EditingValue.S16;

                        if (useAddCurrent)
                        {
                            valueToSet = GetSetValueInAnyOffset.GetS16(__StartOffset, endianness);
                            valueToSet = UncheckedUtils.rotateS16(valueToSet + __AddCurrentValue);
                        }
                        else if (useProgSum)
                        {
                            valueToSet = UncheckedUtils.rotateS16(valueToSet + ProgSumTemp);
                            try { ProgSumTemp += __ProgSumValue; } catch { }
                        }

                        GetSetValueInAnyOffset.SetS16(valueToSet, __StartOffset, endianness);
                    }
                    else if (_ValueType == ValueType.U32)
                    {
                        uint valueToSet = __EditingValue.U32;

                        if (useAddCurrent)
                        {
                            valueToSet = GetSetValueInAnyOffset.GetU32(__StartOffset, endianness);
                            valueToSet = UncheckedUtils.rotateU32(valueToSet + __AddCurrentValue);
                        }
                        else if (useProgSum)
                        {
                            valueToSet = UncheckedUtils.rotateU32(valueToSet + ProgSumTemp);
                            try { ProgSumTemp += __ProgSumValue; } catch { }
                        }

                        GetSetValueInAnyOffset.SetU32(valueToSet, __StartOffset, endianness);
                    }
                    else if (_ValueType == ValueType.S32)
                    {
                        int valueToSet = __EditingValue.S32;

                        if (useAddCurrent)
                        {
                            valueToSet = GetSetValueInAnyOffset.GetS32(__StartOffset, endianness);
                            valueToSet = UncheckedUtils.rotateS32(valueToSet + __AddCurrentValue);
                        }
                        else if (useProgSum)
                        {
                            valueToSet = UncheckedUtils.rotateS32(valueToSet + ProgSumTemp);
                            try { ProgSumTemp += __ProgSumValue; } catch { }
                        }

                        GetSetValueInAnyOffset.SetS32(valueToSet, __StartOffset, endianness);
                    }
                    else if (_ValueType == ValueType.U64)
                    {
                        ulong valueToSet = __EditingValue.U64;

                        if (useAddCurrent)
                        {
                            valueToSet = GetSetValueInAnyOffset.GetU64(__StartOffset, endianness);
                            valueToSet = UncheckedUtils.rotateU64(valueToSet + __AddCurrentValue);
                        }
                        else if (useProgSum)
                        {
                            valueToSet = UncheckedUtils.rotateU64(valueToSet + ProgSumTemp);
                            try { ProgSumTemp += __ProgSumValue; } catch { }
                        }

                        GetSetValueInAnyOffset.SetU64(valueToSet, __StartOffset, endianness);
                    }
                    else if (_ValueType == ValueType.S64)
                    {
                        long valueToSet = __EditingValue.S64;

                        if (useAddCurrent)
                        {
                            valueToSet = GetSetValueInAnyOffset.GetS64(__StartOffset, endianness);
                            valueToSet = UncheckedUtils.rotateS64(valueToSet + __AddCurrentValue);
                        }
                        else if (useProgSum)
                        {
                            valueToSet = UncheckedUtils.rotateS64(valueToSet + ProgSumTemp);
                            try { ProgSumTemp += __ProgSumValue; } catch { }
                        }

                        GetSetValueInAnyOffset.SetS64(valueToSet, __StartOffset, endianness);
                    }
                    else if (_ValueType == ValueType.BYTEARRAY)
                    {
                        PropGrid.PropertiesSets[getProp.Group].Component().MultiSelection.SetInAnyOffset.SetInAnyOffset(__StartOffset, arrayToSet);
                    }

                    unchecked { EntriesChanged++; }

                } // end if

            } // end foreach

            Viewport3D.UpdateSceneGL();
            ViewportPanel.To_Want_Update_MoveObjSelection();
            ViewportPanel.To_Want_Update_OrbitCamera();

            MessageDonePopup.SetText(() => (new TinyUtf16() + EntriesChanged + " " + LangText.SetInAnyOffsetEditorPopup_TextEntries_changed).Text);
            MessageDonePopup.ShowMessageDonePopup = true;
        } // end setValue



    }
}
