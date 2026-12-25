using Archives.AProject;
using Archives.Interfaces;
using Archives.Others;
using Archives.ZNodes;
using GuiControl.Utility;
using ImGuiNET;
using PropertyGrid;
using PropertyGrid.Drawers.MultiSelect;
using PropertyGrid.Drawers.Widget;
using Re4QuadLangSRC;
using Re4QuadSRC;
using Re4QuadUtils;
using Re4QuadSRC.Enums;
using SimpleEndianTypes;
using System;
using System.Collections.Generic;

namespace GuiControl.Controls.PopupPanel
{
    public class MultiSelectEditorPopup
    {
        private static bool _ShowMultiSelectEditorPopup = false;

        public static bool ShowMultiSelectEditorPopup
        {
            get => _ShowMultiSelectEditorPopup;
            set
            {
                _ShowMultiSelectEditorPopup = value;
                if (value == false)
                {
                    CurrentInstance?.ReleaseResources();
                    CurrentInstance = null;
                }
            }
        }

        private static MultiSelectEditorPopup CurrentInstance = null;

        
        //values
        private static AnyNumber __EditingValue = 0;
        private static decimal __ProgSumValue = 0;
        private static decimal __AddCurrentValue = 0;

        private readonly AdvWidget Adv__EditingValue_HEX;
        private readonly AdvWidget Adv__EditingValue_DEC;
        private string _NoValueToEdit = "";

        private enum ValueEditMode : int
        {
            HEX,
            DEC,
            OFF,
        }

        //edit type
        private ValueEditMode _ValueEditMode = ValueEditMode.HEX;
        private bool useProgSum = false;
        private bool useAddCurrent = false;

        public static void Draw()
        {
            if (ShowMultiSelectEditorPopup)
            {
                if (CurrentInstance == null)
                {
                    CurrentInstance = new MultiSelectEditorPopup();
                }

                CurrentInstance.RenderMultiSelectEditorPopup();
            }
        }

        private class MultiFieldInOneSlot 
        {
            public readonly string FieldID;
            public readonly Func<ReadOnlySpan<char>> MasterLabel;
            public readonly Action RenderDesc;
            public readonly Type PropType;
            public readonly int BytesLength;

            public MultiFieldInOneSlot(string fieldID, Func<ReadOnlySpan<char>> masterLabel, Action renderDesc, Type propType, int bytesLegth)
            {
                FieldID = fieldID;
                MasterLabel = masterLabel;
                RenderDesc = renderDesc;
                PropType = propType;
                BytesLength = bytesLegth;
            }
        }

        private static string selectedPropIndex = string.Empty;
        private readonly Dictionary<string, MultiFieldInOneSlot> editPropItems = [];

        private readonly HashSet<GroupType> usedGroups = [];

        private void ReleaseResources()
        {
            if (SceneManager.SelectedTreeView.SelectedNodes.Count > 1)
            {
                foreach (var item in usedGroups)
                {
                    PropGrid.PropertiesSets[item].Data.DefineData(null);
                }
            }
        }

        private MultiSelectEditorPopup()
        {
            Adv__EditingValue_HEX = new AdvWidget("##hexInput");
            Adv__EditingValue_DEC = new AdvWidget("##decInput");
            adv__ProgSumValue = new AdvWidget("##ProgressiveSum");
            adv__AddCurrentValue = new AdvWidget("##AddCurrentValue");


            editPropItems.Add(string.Empty, null);

            bool HasExtraSelected = false;
            
            foreach (var item in SceneManager.SelectedTreeView.SelectedNodes)
            {
                if (item.Value.Node is ObjectNode obj && item.Value.Node.Parent is IGetPropDataSource getProp) 
                {
                    if (getProp.Group == GroupType.EXTRAS) { HasExtraSelected = true; }

                    if (usedGroups.Contains(getProp.Group) || getProp.Group == GroupType.EXTRAS) { continue; }
                    usedGroups.Add(getProp.Group);

                    if (SceneManager.SelectedTreeView.SelectedNodes.Count > 1)
                    {
                        PropGrid.PropertiesSets[getProp.Group].Data.DefineData(getProp.GetPropDataSource(obj.ObjLineRef));
                    }

                    string Origin = "Origin: ";

                    switch (getProp.Group)
                    {
                        case GroupType.ESL: Origin += "ESL"; break;
                        case GroupType.ETS: Origin += "ETS"; break;
                        case GroupType.EMI: Origin += "EMI"; break;
                        case GroupType.ESE: Origin += "ESE"; break;
                        case GroupType.CAM_Table1: Origin += "CAM TABLE 1"; break;
                        case GroupType.CAM_Table2: Origin += "CAM TABLE 2"; break;
                        case GroupType.CAM_Table3: Origin += "CAM TABLE 3"; break;
                        case GroupType.CAM_Table4: Origin += "CAM TABLE 4"; break;
                        case GroupType.CAM_TRIGGERZONE_POINT: Origin += "CAM TRIGGERZONE"; break;
                        case GroupType.CAM_TRIGGERZONE_WALL: Origin += "CAM TRIGGERZONE"; break;
                        case GroupType.CAM_CAMERA_OBJECT: Origin += "CAM CAMERA OBJECT"; break;
                        case GroupType.CAM_SUB_OBJECT: Origin += "CAM SUB OBJECT"; break;
                        case GroupType.ITA: Origin += "ITA"; break;
                        case GroupType.AEV: Origin += "AEV"; break;
                        case GroupType.QUAD_CUSTOM: Origin += "QUADCUSTOM"; break;
                        case GroupType.EAR: Origin += "EAR"; break;
                        case GroupType.FSE: Origin += "FSE"; break;
                        case GroupType.SAR: Origin += "SAR"; break;
                        case GroupType.LIT_GROUPS: Origin += "LIT GROUPS"; break;
                        case GroupType.LIT_ENTRYS: Origin += "LIT ENTRYS"; break;
                        case GroupType.EFF_Table0: Origin += "EFF TABLE 0"; break;
                        case GroupType.EFF_Table1: Origin += "EFF TABLE 1"; break;
                        case GroupType.EFF_Table2: Origin += "EFF TABLE 2"; break;
                        case GroupType.EFF_Table3: Origin += "EFF TABLE 3"; break;
                        case GroupType.EFF_Table4: Origin += "EFF TABLE 4"; break;
                        case GroupType.EFF_Table6: Origin += "EFF TABLE 6"; break;
                        case GroupType.EFF_Table9: Origin += "EFF TABLE 9"; break;
                        case GroupType.EFF_Table7_Effect_0: Origin += "EFF TABLE7 EFFECT 0"; break;
                        case GroupType.EFF_Table8_Effect_1: Origin += "EFF TABLE8 EFFECT 1"; break;
                        case GroupType.EFF_EffectEntry: Origin += "EFF EFFECT ENTRY"; break;
                        case GroupType.BLK_Table1: Origin += "BLK TABLE 1"; break;
                        case GroupType.BLK_Table2: Origin += "BLK TABLE 2"; break;
                        case GroupType.BLK_Table3: Origin += "BLK TABLE 3"; break;
                        case GroupType.DSE: Origin += "DSE"; break;
                        default: Origin += "???"; break;
                    }

                    foreach (var KVP in PropGrid.PropertiesSets[getProp.Group].Component().MultiSelection.InfoPropsDic)
                    {
                        var fieldId = KVP.Key;
                        var iprop = KVP.Value;

                        Action masterDesc = () => {
                           
                            ImGui.PushFont(UtilityFont.mainFontBold);
                            ImGui.TextUnformatted(iprop.labelName());
                            ImGui.PopFont();
                            if (iprop.offsetDesc != null)
                            {
                                ImGui.TextUnformatted(iprop.offsetDesc());
                            }
                            if (iprop.pathTag != null)
                            {
                                ImGui.TextUnformatted(iprop.pathTag());
                            }
                            ImGui.TextUnformatted(Origin);

                            if (iprop.description != null)
                            {
                                ImGui.TextUnformatted("Description:");
                                ImGui.TextUnformatted(iprop.description());
                            }
                        };

                        MultiFieldInOneSlot one = new MultiFieldInOneSlot(fieldId, iprop.labelName, masterDesc, iprop.propType, iprop.bytesLength);

                        if (editPropItems.ContainsKey(fieldId))
                        {
                            var temp = editPropItems[fieldId];

                            Action newMasterDesc = () => {
                                temp.RenderDesc();
                                ImGui.TextUnformatted(string.Empty);
                                masterDesc();
                            };
                            MultiFieldInOneSlot two = new MultiFieldInOneSlot(temp.FieldID, temp.MasterLabel, newMasterDesc, temp.PropType, temp.BytesLength);
                            editPropItems[fieldId] = two;
                        }
                        else 
                        {
                            editPropItems.Add(fieldId, one);
                        }
        
                    }

                }
            }

            if (HasExtraSelected)
            {
                editPropItems.Remove("Special_Type_ID");
                editPropItems.Remove("Special_Type_ID.Adv");
                editPropItems.Remove("Special_Index");
                editPropItems.Remove("Special_Index.Adv");
            }

            //verifica o ultimo selecionado
            if (editPropItems.ContainsKey(selectedPropIndex) == false)
            {
                selectedPropIndex = string.Empty;
            }

        }

        private (int x, int y) selectedNodesTextPos = (0, 0);

        private void RenderMultiSelectEditorPopup()
        {
            TinyUtf16 refText = new TinyUtf16();

            SelectedNodesPanel.DrawSideInformation(selectedNodesTextPos.x, selectedNodesTextPos.y);

            var popupId = (refText + LangText.Popup_MultiSelectEditor + "###MultiSelectEditor").Text;

            if (!ImGui.IsPopupOpen(popupId)){  ImGui.OpenPopup(popupId);}

            //center window
            SysVector2 center = ImGui.GetMainViewport().GetCenter();
            ImGui.SetNextWindowPos(center, ImGuiCond.Appearing, new SysVector2(0.5f, 0.5f));

            var WindowViewport = ImGui.GetWindowViewport().Size;
            SysVector2 size = new SysVector2(UtilityFont.AverageFontWidth * 112, 0);
            if (size.X > WindowViewport.X) { size.X = WindowViewport.X - 4; }

            //size
            ImGui.SetNextWindowSize(size, ImGuiCond.Always);

            bool IsOpen = true;

            ImGui.PushFont(UtilityFont.mainFontBold);
            IsPopupModalOpen = ImGui.BeginPopupModal(popupId, ref IsOpen, ImGuiWindowFlags.NoResize | ImGuiWindowFlags.NoSavedSettings | ImGuiWindowFlags.Modal);
            ImGui.PopFont();

            if (IsOpen == false) { WuantToClose = true; }

            if (IsPopupModalOpen)
            {
                ImGui.PushStyleColor(ImGuiCol.PopupBg, ImGui.GetStyle().Colors[(int)ImGuiCol.FrameBg]);

                ImGui.SetCursorPosY(ImGui.GetCursorPosY() - 3);

                ImGui.Text(LangText.MultiSelectEditorPopup_Text_Choose_the_property_to_be_edited);
                
                int tempCounter = 0;
                ImGui.SetNextItemWidth(-1);
                ReadOnlySpan<char> preview_value = editPropItems[selectedPropIndex]?.MasterLabel != null ? editPropItems[selectedPropIndex].MasterLabel() : string.Empty;
                if (ImGui.BeginCombo("##propSelector", preview_value, ImGuiComboFlags.HeightLarge))
                {
                    foreach (var item in editPropItems)
                    {
                        bool IsSelected = (selectedPropIndex == item.Key);

                        bool _MasterLabelIsnotNull = item.Value?.MasterLabel != null;
                        var itemName = _MasterLabelIsnotNull 
                            ? (refText + item.Value.MasterLabel() + "##temp_" + tempCounter).Text 
                            : (refText + "##null_label").Text;

                        if (ImGui.Selectable(itemName, IsSelected))
                        {
                            selectedPropIndex = item.Key;

                            if (IsDecimalType() == false)
                            {
                                _ValueEditMode = ValueEditMode.HEX;
                                useProgSum = false;
                                useAddCurrent = false;
                            }
                        }

                        if (IsSelected)
                        {
                            ImGui.SetItemDefaultFocus();
                        }

                    }

                    ImGui.EndCombo();
                }

                bool isGlobalDisabled = selectedPropIndex == string.Empty;

                ImGui.BeginDisabled(isGlobalDisabled);

                ImGui.Text(LangText.MultiSelectEditorPopup_Text_Property_description);
                ImGui.BeginChild("##desc_area", new SysVector2(-1, 130), ImGuiChildFlags.Borders, ImGuiWindowFlags.HorizontalScrollbar);
                editPropItems[selectedPropIndex]?.RenderDesc();
                ImGui.EndChild();
                ImGui.Spacing();

                ImGui.BeginDisabled(useAddCurrent);

                float GetContentRegionAvailX = ImGui.GetContentRegionAvail().X;
                float half = (ImGui.GetContentRegionAvail().X - ImGui.GetStyle().WindowPadding.X) * 0.5f;

                //------------------------------------
                ImGui.BeginChild("Hexadecimal", new SysVector2(half, 0), ImGuiChildFlags.AlwaysAutoResize | ImGuiChildFlags.AutoResizeY | ImGuiChildFlags.Borders);
                if (ImGui.RadioButton(LangText.MultiSelectEditorPopup_Text_Hexadecimal_editor_mode, _ValueEditMode == ValueEditMode.HEX))
                {
                    _ValueEditMode = ValueEditMode.HEX;
                }
                ImGui.BeginDisabled(_ValueEditMode != ValueEditMode.HEX);
                ImGui.SetNextItemWidth(-1);

                if (editPropItems[selectedPropIndex]?.PropType == null) { ImGui.InputText("##hexInput", ref _NoValueToEdit, 0); }

                else if (editPropItems[selectedPropIndex].PropType == typeof(byte)) { Adv__EditingValue_HEX.DrawU8Hex(ref __EditingValue.U8); }
                else if (editPropItems[selectedPropIndex].PropType == typeof(sbyte)) { Adv__EditingValue_HEX.DrawS8Hex(ref __EditingValue.S8); }
                else if (editPropItems[selectedPropIndex].PropType == typeof(ushort)) { Adv__EditingValue_HEX.DrawU16Hex(ref __EditingValue.U16); }
                else if (editPropItems[selectedPropIndex].PropType == typeof(INDEX)) { Adv__EditingValue_HEX.DrawU16Hex(ref __EditingValue.U16); }
                else if (editPropItems[selectedPropIndex].PropType == typeof(ONFSETID)) { Adv__EditingValue_HEX.DrawU16Hex(ref __EditingValue.U16); }
                else if (editPropItems[selectedPropIndex].PropType == typeof(short)) { Adv__EditingValue_HEX.DrawS16Hex(ref __EditingValue.S16); }
                else if (editPropItems[selectedPropIndex].PropType == typeof(uint)) { Adv__EditingValue_HEX.DrawU32Hex(ref __EditingValue.U32); }
                else if (editPropItems[selectedPropIndex].PropType == typeof(int)) { Adv__EditingValue_HEX.DrawS32Hex(ref __EditingValue.S32); }
                else if (editPropItems[selectedPropIndex].PropType == typeof(ulong)) { Adv__EditingValue_HEX.DrawU64Hex(ref __EditingValue.U64); }
                else if (editPropItems[selectedPropIndex].PropType == typeof(long)) { Adv__EditingValue_HEX.DrawS64Hex(ref __EditingValue.S64); }
                else if (editPropItems[selectedPropIndex].PropType == typeof(ufloat)) { Adv__EditingValue_HEX.DrawU32Hex(ref __EditingValue.U32); }
                else if (editPropItems[selectedPropIndex].PropType == typeof(float)) { Adv__EditingValue_HEX.DrawU32Hex(ref __EditingValue.U32); }

                else if (editPropItems[selectedPropIndex].PropType == typeof(IByteArray)
                      || editPropItems[selectedPropIndex].PropType == typeof(ByteArray2)
                      || editPropItems[selectedPropIndex].PropType == typeof(ByteArray3)
                      || editPropItems[selectedPropIndex].PropType == typeof(ByteArray4)
                      || editPropItems[selectedPropIndex].PropType == typeof(ByteArray8)
                    ) 
                {
                    unsafe
                    {
                        fixed (byte* ptr = __EditingValue.ByteArray) 
                        {
                            Adv__EditingValue_HEX.DrawArrayHexUnsafe(ptr, editPropItems[selectedPropIndex].BytesLength);
                        }
                    }
                }

                else { ImGui.InputText("##hexInput", ref _NoValueToEdit, 0); }

                ImGui.EndDisabled(); //useHexMode
                ImGui.EndChild();
                //------------------------------------

                ImGui.SameLine();

                //------------------------------------
                ImGui.BeginChild("Decimal", new SysVector2(half, 0), ImGuiChildFlags.AlwaysAutoResize | ImGuiChildFlags.AutoResizeY | ImGuiChildFlags.Borders);

                ImGui.BeginDisabled(IsDecimalType() == false);
                if (ImGui.RadioButton(LangText.MultiSelectEditorPopup_Text_Decimal_editor_mode, _ValueEditMode == ValueEditMode.DEC))
                {
                    _ValueEditMode = ValueEditMode.DEC;
                }
                ImGui.EndDisabled(); //IsDecimalType() == false
                ImGui.SameLine();

                float buttonDotWidth = ImGui.CalcTextSize("...").X + ImGui.GetStyle().ItemInnerSpacing.X;
                ImGui.SetCursorPosX(ImGui.GetWindowWidth() - buttonDotWidth - ImGui.GetStyle().WindowPadding.X - 1);
                ImGui.BeginDisabled(IsIntegerType() == false);
                if (ImGui.Button("...", new SysVector2(buttonDotWidth, 0)))
                {
                    Func<long> getCC = () => __EditingValue.S64;
                    Action<long> setCC = (value) => __EditingValue.S64 = value;
                    SearchPopup.SetChangeableContainer(getCC, setCC, ListBoxPropData.YieldAnyFromList); SearchPopup.ShowSearchPopup = true;
                }
                ImGui.EndDisabled(); //IsIntegerType() == false

                ImGui.BeginDisabled(_ValueEditMode != ValueEditMode.DEC);
                ImGui.SetNextItemWidth(-1);

                if (editPropItems[selectedPropIndex]?.PropType == null) { ImGui.InputText("##decInput", ref _NoValueToEdit, 0); }

                else if (editPropItems[selectedPropIndex].PropType == typeof(byte)) { Adv__EditingValue_DEC.DrawU8Dec(ref __EditingValue.U8); }
                else if (editPropItems[selectedPropIndex].PropType == typeof(sbyte)) { Adv__EditingValue_DEC.DrawS8Dec(ref __EditingValue.S8); }
                else if (editPropItems[selectedPropIndex].PropType == typeof(ushort)) { Adv__EditingValue_DEC.DrawU16Dec(ref __EditingValue.U16); }
                else if (editPropItems[selectedPropIndex].PropType == typeof(INDEX)) { Adv__EditingValue_DEC.DrawU16Dec(ref __EditingValue.U16); }
                else if (editPropItems[selectedPropIndex].PropType == typeof(ONFSETID)) { Adv__EditingValue_DEC.DrawU16Dec(ref __EditingValue.U16); }
                else if (editPropItems[selectedPropIndex].PropType == typeof(short)) { Adv__EditingValue_DEC.DrawS16Dec(ref __EditingValue.S16); }
                else if (editPropItems[selectedPropIndex].PropType == typeof(uint)) { Adv__EditingValue_DEC.DrawU32Dec(ref __EditingValue.U32); }
                else if (editPropItems[selectedPropIndex].PropType == typeof(int)) { Adv__EditingValue_DEC.DrawS32Dec(ref __EditingValue.S32); }
                else if (editPropItems[selectedPropIndex].PropType == typeof(ulong)) { Adv__EditingValue_DEC.DrawU64Dec(ref __EditingValue.U64); }
                else if (editPropItems[selectedPropIndex].PropType == typeof(long)) { Adv__EditingValue_DEC.DrawS64Dec(ref __EditingValue.S64); }
                else if (editPropItems[selectedPropIndex].PropType == typeof(ufloat)) { Adv__EditingValue_DEC.DrawFloat(ref __EditingValue.FLOAT); }
                else if (editPropItems[selectedPropIndex].PropType == typeof(float)) { Adv__EditingValue_DEC.DrawFloat(ref __EditingValue.FLOAT); }
                
                else { ImGui.InputText("##decInput", ref _NoValueToEdit, 0); }

                    
                ImGui.EndDisabled(); //useDecMode
                ImGui.EndChild();
                //------------------------------------

                ImGui.EndDisabled(); //useAddCurrent

                ImGui.Spacing();

                ImGui.BeginDisabled(IsDecimalType() == false || useAddCurrent);
                ImGui.BeginChild("BeginChildProgressiveSum", new SysVector2(half, 0), ImGuiChildFlags.AlwaysAutoResize | ImGuiChildFlags.AutoResizeY | ImGuiChildFlags.Borders);
                RenderGroupBox(ref useProgSum, ref __ProgSumValue, LangText.MultiSelectEditorPopup_Text_Progressively_add, adv__ProgSumValue);
                ImGui.EndChild();
                ImGui.EndDisabled(); //IsDecimalType() == false || useAddCurrent

                ImGui.SameLine();

                ImGui.BeginDisabled(IsDecimalType() == false);
                ImGui.BeginChild("BeginChildCurrentAdd", new SysVector2(half, 0), ImGuiChildFlags.AlwaysAutoResize | ImGuiChildFlags.AutoResizeY | ImGuiChildFlags.Borders);
                RenderGroupBox(ref useAddCurrent, ref __AddCurrentValue, LangText.MultiSelectEditorPopup_Text_Current_value_plus_value_to_add, adv__AddCurrentValue);
                ImGui.EndChild();
                ImGui.EndDisabled(); //IsDecimalType() == false

                //FOOTER
                ImGui.Spacing();

                ImGui.PushFont(UtilityFont.mainFontBold);
                float buttonWidth = UtilityFont.AverageFontWidth * 18f;
                if (ImGui.Button((new TinyUtf16() + LangText.MultiSelectEditorPopup_Text_SetValue + "##SetValue").Text, new SysVector2(buttonWidth, 0)))
                {
                    SetValue();
                }
                ImGui.EndDisabled(); //isGlobalDisabled

                ImGui.SameLine();

                ImGui.SetCursorPosX(GetContentRegionAvailX - buttonWidth + ImGui.GetStyle().WindowPadding.X);

                //quit
                if (ImGui.Button((new TinyUtf16() + LangText.MultiSelectEditorPopup_Text_Close + "##SetValue").Text, new SysVector2(buttonWidth, 0))
                || (ImGui.IsKeyPressed(ImGuiKey.Escape) && ImGui.IsKeyDown(ImGuiKey.LeftShift) == false))
                {
                    WuantToClose = true;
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
                ShowMultiSelectEditorPopup = false;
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

            ImGui.Text(LangText.MultiSelectEditorPopup_Text_Value_to_be_added);
            ImGui.SetNextItemWidth(-1);
            advWidget.DrawDecimal(ref value);

            ImGui.EndDisabled();
        }

        private bool IsIntegerType() 
        {
            editPropItems.TryGetValue(selectedPropIndex, out var val);
            var type = val?.PropType;

            return (type == typeof(byte)
             || type == typeof(sbyte)
             || type == typeof(ushort)
             || type == typeof(INDEX)
             || type == typeof(ONFSETID)
             || type == typeof(short)
             || type == typeof(uint)
             || type == typeof(int)
             || type == typeof(ulong)
             || type == typeof(long)
             );
        }

        private bool IsFloatType()
        {
            editPropItems.TryGetValue(selectedPropIndex, out var val);
            var type = val?.PropType;

            return (type == typeof(float) || type == typeof(ufloat));
        }

        private bool IsDecimalType() 
        {
            return IsIntegerType() || IsFloatType();
        }

        private void SetValue() 
        {
            if (editPropItems[selectedPropIndex]?.FieldID == null) { return; }

            ulong EntriesChanged = 0;

            decimal ProgSumTemp = 0;

            foreach (var item in SceneManager.SelectedTreeView.SelectedNodes)
            {
                if (item.Value.Node is ObjectNode obj && item.Value.Node.Parent is IGetPropDataSource getProp)
                {
                    if (usedGroups.Contains(getProp.Group) == false || getProp.Group == GroupType.EXTRAS) { continue; }
                   
                    if (SceneManager.SelectedTreeView.SelectedNodes.Count > 1)
                    {
                        PropGrid.PropertiesSets[getProp.Group].Data.DefineData(getProp.GetPropDataSource(obj.ObjLineRef));
                    }

                    bool ifContainsKey_ifValidType_ifByteLength = PropGrid.PropertiesSets[getProp.Group].Component().MultiSelection.InfoPropsDic.ContainsKey(selectedPropIndex)
                    && PropGrid.PropertiesSets[getProp.Group].Component().MultiSelection.InfoPropsDic[selectedPropIndex].propType == editPropItems[selectedPropIndex].PropType
                    && PropGrid.PropertiesSets[getProp.Group].Component().MultiSelection.InfoPropsDic[selectedPropIndex].bytesLength == editPropItems[selectedPropIndex].BytesLength;
                    
                    if (ifContainsKey_ifValidType_ifByteLength == false) { continue; }

                    // seta valor
                    var getset = PropGrid.PropertiesSets[getProp.Group].Component().MultiSelection.IGetSetMethodsDic[selectedPropIndex];

                    if (getset is GetSetMethods<ufloat> gs_ufloat)
                    {
                        float valueToSet = __EditingValue.FLOAT;

                        if (useAddCurrent)
                        {
                            valueToSet = gs_ufloat.GetFunc().GetFloat();
                            valueToSet = UncheckedUtils.altSum(valueToSet, __AddCurrentValue);
                        }
                        else if (useProgSum)
                        {
                            valueToSet = UncheckedUtils.altSum(valueToSet, ProgSumTemp);
                            try { ProgSumTemp += __ProgSumValue; } catch { }
                        }

                        ufloat uf = new ufloat();
                        uf.SetFloat(valueToSet);
                        gs_ufloat.SetAction(uf);
                    }
                    else if (getset is GetSetMethods<float> gs_float)
                    {
                        float valueToSet = __EditingValue.FLOAT;

                        if (useAddCurrent)
                        {
                            valueToSet = gs_float.GetFunc();
                            valueToSet = UncheckedUtils.altSum(valueToSet, __AddCurrentValue);
                        }
                        else if (useProgSum)
                        {
                            valueToSet = UncheckedUtils.altSum(valueToSet, ProgSumTemp);
                            try { ProgSumTemp += __ProgSumValue; } catch { }
                        }

                        gs_float.SetAction(valueToSet);
                    }
                    else if (getset is GetSetMethods<byte> u8)
                    {
                        byte valueToSet = __EditingValue.U8;

                        if (useAddCurrent)
                        {
                            valueToSet = u8.GetFunc();
                            valueToSet = UncheckedUtils.rotateU8(valueToSet + __AddCurrentValue);
                        }
                        else if (useProgSum)
                        {
                            valueToSet = UncheckedUtils.rotateU8(valueToSet + ProgSumTemp);
                            try { ProgSumTemp += __ProgSumValue; } catch { }
                        }

                        u8.SetAction(valueToSet);
                    }
                    else if (getset is GetSetMethods<sbyte> s8)
                    {
                        sbyte valueToSet = __EditingValue.S8;

                        if (useAddCurrent)
                        {
                            valueToSet = s8.GetFunc();
                            valueToSet = UncheckedUtils.rotateS8(valueToSet + __AddCurrentValue);
                        }
                        else if (useProgSum)
                        {
                            valueToSet = UncheckedUtils.rotateS8(valueToSet + ProgSumTemp);
                            try { ProgSumTemp += __ProgSumValue; } catch { }
                        }

                        s8.SetAction(valueToSet);
                    }
                    else if (getset is GetSetMethods<ushort> u16)
                    {
                        ushort valueToSet = __EditingValue.U16;

                        if (useAddCurrent)
                        {
                            valueToSet = u16.GetFunc();
                            valueToSet = UncheckedUtils.rotateU16(valueToSet + __AddCurrentValue);
                        }
                        else if (useProgSum)
                        {
                            valueToSet = UncheckedUtils.rotateU16(valueToSet + ProgSumTemp);
                            try { ProgSumTemp += __ProgSumValue; } catch { }
                        }

                        u16.SetAction(valueToSet);
                    }
                    else if (getset is GetSetMethods<short> s16)
                    {
                        short valueToSet = __EditingValue.S16;

                        if (useAddCurrent)
                        {
                            valueToSet = s16.GetFunc();
                            valueToSet = UncheckedUtils.rotateS16(valueToSet + __AddCurrentValue);
                        }
                        else if (useProgSum)
                        {
                            valueToSet = UncheckedUtils.rotateS16(valueToSet + ProgSumTemp);
                            try { ProgSumTemp += __ProgSumValue; } catch { }
                        }

                        s16.SetAction(valueToSet);
                    }
                    else if (getset is GetSetMethods<uint> u32)
                    {
                        uint valueToSet = __EditingValue.U32;

                        if (useAddCurrent)
                        {
                            valueToSet = u32.GetFunc();
                            valueToSet = UncheckedUtils.rotateU32(valueToSet + __AddCurrentValue);
                        }
                        else if (useProgSum)
                        {
                            valueToSet = UncheckedUtils.rotateU32(valueToSet + ProgSumTemp);
                            try { ProgSumTemp += __ProgSumValue; } catch { }
                        }

                        u32.SetAction(valueToSet);
                    }
                    else if (getset is GetSetMethods<int> s32)
                    {
                        int valueToSet = __EditingValue.S32;

                        if (useAddCurrent)
                        {
                            valueToSet = s32.GetFunc();
                            valueToSet = UncheckedUtils.rotateS32(valueToSet + __AddCurrentValue);
                        }
                        else if (useProgSum)
                        {
                            valueToSet = UncheckedUtils.rotateS32(valueToSet + ProgSumTemp);
                            try { ProgSumTemp += __ProgSumValue; } catch { }
                        }

                        s32.SetAction(valueToSet);
                    }
                    else if (getset is GetSetMethods<ulong> u64)
                    {
                        ulong valueToSet = __EditingValue.U64;

                        if (useAddCurrent)
                        {
                            valueToSet = u64.GetFunc();
                            valueToSet = UncheckedUtils.rotateU64(valueToSet + __AddCurrentValue);
                        }
                        else if (useProgSum)
                        {
                            valueToSet = UncheckedUtils.rotateU64(valueToSet + ProgSumTemp);
                            try { ProgSumTemp += __ProgSumValue; } catch { }
                        }

                        u64.SetAction(valueToSet);
                    }
                    else if (getset is GetSetMethods<long> s64)
                    {
                        long valueToSet = __EditingValue.S64;

                        if (useAddCurrent)
                        {
                            valueToSet = s64.GetFunc();
                            valueToSet = UncheckedUtils.rotateS64(valueToSet + __AddCurrentValue);
                        }
                        else if (useProgSum)
                        {
                            valueToSet = UncheckedUtils.rotateS64(valueToSet + ProgSumTemp);
                            try { ProgSumTemp += __ProgSumValue; } catch { }
                        }

                        s64.SetAction(valueToSet);
                    }

                    else if (getset is GetSetMethods<INDEX?> indexNullable)
                    {
                        INDEX? valueToSet = __EditingValue.U16;

                        if (useAddCurrent)
                        {
                            valueToSet = indexNullable.GetFunc();
                            if (valueToSet.HasValue)
                            {
                                valueToSet = UncheckedUtils.rotateU16(valueToSet.Value + __AddCurrentValue);
                            }
                        }
                        else if (useProgSum)
                        {
                            if (valueToSet.HasValue)
                            {
                                valueToSet = UncheckedUtils.rotateU16(valueToSet.Value + ProgSumTemp);
                            }
                            try { ProgSumTemp += __ProgSumValue; } catch { }
                        }

                        indexNullable.SetAction(valueToSet);
                    }

                    else if (getset is GetSetMethods<IByteArray> iByteArray)
                    {
                        int vByteLength = PropGrid.PropertiesSets[getProp.Group].Component().MultiSelection.InfoPropsDic[selectedPropIndex].bytesLength;
                        if (vByteLength == 8) { iByteArray.SetAction(__EditingValue.BYTEARRAY8); }
                        else if (vByteLength == 4) { iByteArray.SetAction(__EditingValue.BYTEARRAY4); }
                        else if (vByteLength == 3) { iByteArray.SetAction(__EditingValue.BYTEARRAY3); }
                        else if (vByteLength == 2) { iByteArray.SetAction(__EditingValue.BYTEARRAY2); }
                    }
                    else if (getset is GetSetMethods<ByteArray2> byteArray2) { byteArray2.SetAction(__EditingValue.BYTEARRAY2); }
                    else if (getset is GetSetMethods<ByteArray3> byteArray3) { byteArray3.SetAction(__EditingValue.BYTEARRAY3); }
                    else if (getset is GetSetMethods<ByteArray4> byteArray4) { byteArray4.SetAction(__EditingValue.BYTEARRAY4); }
                    else if (getset is GetSetMethods<ByteArray8> byteArray8) { byteArray8.SetAction(__EditingValue.BYTEARRAY8); }

                        unchecked { EntriesChanged++; }

                } // end if

            } // end foreach

            Viewport3D.UpdateSceneGL();
            ViewportPanel.To_Want_Update_MoveObjSelection();
            ViewportPanel.To_Want_Update_OrbitCamera();

            MessageDonePopup.SetText(() => (new TinyUtf16() + EntriesChanged + " " + LangText.MultiSelectEditorPopup_TextEntries_changed).Text);
            MessageDonePopup.ShowMessageDonePopup = true;

        } // end SetValue

    }
}
