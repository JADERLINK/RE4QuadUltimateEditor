using Archives.Others;
using GuiControl.Utility;
using ImGuiNET;
using Re4QuadLangSRC;
using System;
using System.Collections.Generic;

namespace GuiControl.Controls.PopupPanel
{
    public class SearchPopup
    {
        private static SearchPopup CurrentInstance = null;
        private static bool _ShowSearchPopup = false;
        private static (Func<long> get, Action<long> set, Func<IEnumerable<(long ID, string DESC)>> list) ChangeableContainer = (null, null, null);

        public static bool ShowSearchPopup
        {
            get => _ShowSearchPopup;
            set
            {
                _ShowSearchPopup = value;
                if (value == false)
                {
                    CurrentInstance = null;
                    ChangeableContainer = (null, null, null);
                }
            }
        }

        public static void SetChangeableContainer(Func<long> get, Action<long> set, Func<IEnumerable<(long, string)>> list) 
        {
            ChangeableContainer = (get, set, list);
        }


        public static void Draw()
        {
            if (ShowSearchPopup)
            {
                if (CurrentInstance == null)
                {
                    CurrentInstance = new SearchPopup(ChangeableContainer.get?.Invoke() ?? long.MinValue);
                }
                else
                {
                    CurrentInstance.RenderSearchPopup();
                }
            }
        }

        private readonly float filter_Mode_Text_Spacing;

        private SearchPopup(long initSelectedObj)
        {
            _selectedObj = initSelectedObj;
            filter_Mode_Text_Spacing = ImGui.CalcTextSize(LangText.SearchPopup_Filter_Mode).X + UtilityFont.FontSize + ImGui.GetStyle().FramePadding.Y * 2 + 10;
        }

        private string _search = "";
        private static bool _enableFilterMode = false;
        private long _selectedObj = long.MinValue;
        private bool startedpopup = true;

        private void RenderSearchPopup()
        {
            TinyUtf16 refText = new TinyUtf16();

            void SELECT_THIS() 
            {
                ChangeableContainer.set?.Invoke(_selectedObj);
                ShowSearchPopup = false;
                ImGui.CloseCurrentPopup();
            }

            void CANCEL() 
            {
                ShowSearchPopup = false;
                ImGui.CloseCurrentPopup();
            }

            var popupId = (refText + LangText.Popup_Search + "###SearchPopup").Text;
            if (!ImGui.IsPopupOpen(popupId)) { ImGui.OpenPopup(popupId); }

            //center window
            SysVector2 center = ImGui.GetMainViewport().GetCenter();
            ImGui.SetNextWindowPos(center, ImGuiCond.Appearing, new SysVector2(0.5f, 0.5f));

            var WindowViewport = ImGui.GetWindowViewport().Size;
            SysVector2 size = new SysVector2(UtilityFont.AverageFontWidth * 80f, UtilityFont.FontSize * 36f);
            if (size.X > WindowViewport.X) { size.X = WindowViewport.X - 4; }
            if (size.Y > WindowViewport.Y) { size.Y = WindowViewport.Y - 4; }

            //size
            ImGui.SetNextWindowSize(new SysVector2(size.X, size.Y), ImGuiCond.Always);

            float endHeight = UtilityFont.FontSize + ImGui.GetStyle().ItemSpacing.Y * 2f + ImGui.GetStyle().ItemInnerSpacing.Y * 2;

            bool IsOpen = true;

            ImGui.PushFont(UtilityFont.mainFontBold);
            bool IsPopupModalOpen = ImGui.BeginPopupModal(popupId, ref IsOpen, ImGuiWindowFlags.NoResize | ImGuiWindowFlags.NoSavedSettings | ImGuiWindowFlags.Modal);
            ImGui.PopFont();

            if (IsOpen == false) { CANCEL(); }

            if (IsPopupModalOpen)
            {
                ImGui.SetCursorPosY(ImGui.GetCursorPosY() - 3);

                ImGui.SetNextItemWidth(ImGui.GetContentRegionAvail().X - filter_Mode_Text_Spacing);
                bool changedInputText = ImGui.InputText("##InputText_Search", ref _search, 800);
                
                ImGui.SameLine();

                ImGui.Checkbox(LangText.SearchPopup_Filter_Mode, ref _enableFilterMode);

                ImGui.BeginChild("List_Scroll", new SysVector2(-1, -endHeight), ImGuiChildFlags.Borders, ImGuiWindowFlags.HorizontalScrollbar);

                bool waschangedWithInputText = false;
                if (changedInputText)
                {
                    foreach (var item in ChangeableContainer.list?.Invoke() ?? new List<(long ID, string DESC)>())
                    {
                        if (item.DESC.Contains(_search, StringComparison.InvariantCultureIgnoreCase))
                        {
                            _selectedObj = item.ID;
                            waschangedWithInputText = true;
                            break;
                        }
                    }
                }

                bool hasRendereditem = false;
                bool hasIsSelectedTrue = false;

                int i = 0;

                foreach (var item in ChangeableContainer.list?.Invoke() ?? new List<(long ID, string DESC)>())
                {
                    if (_enableFilterMode && item.DESC.Contains(_search, StringComparison.InvariantCultureIgnoreCase) == false)
                    {
                        continue;
                    }

                    hasRendereditem = true;

                    bool isSelected = _selectedObj == item.ID;
                    hasIsSelectedTrue = isSelected || hasIsSelectedTrue;

                    if (ImGui.Selectable((refText + item.DESC + "##_search_"+ i).Text, isSelected))
                    {
                        _selectedObj = item.ID;
                    }

                    if ( (ImGui.IsItemHovered() && ImGui.IsMouseDoubleClicked(ImGuiMouseButton.Left) && isSelected)
                      || (ImGui.IsItemFocused() && ImGui.IsKeyPressed(ImGuiKey.Enter) && isSelected) )
                    {
                        // AÇÃO DE CLIQUE DUPLO AQUI OU ENTER
                        SELECT_THIS();
                    }

                    if ((waschangedWithInputText && isSelected) || (startedpopup && isSelected))
                    {
                        ImGui.SetScrollHereY(1.0f);
                        startedpopup = false;
                    }

                    i++;
                }

                if (hasRendereditem == false)
                {
                    _selectedObj = long.MinValue;
                }

                ImGui.EndChild();

                ImGui.Spacing();

                ImGui.BeginDisabled(_selectedObj == long.MinValue || hasIsSelectedTrue == false);
                if (ImGui.Button(LangText.SearchPopup_SELECT_THIS) && _selectedObj != long.MinValue && hasIsSelectedTrue)
                {
                    SELECT_THIS();
                }
                ImGui.EndDisabled();

                ImGui.SameLine();

                if (ImGui.Button(LangText.SearchPopup_CANCEL) || (ImGui.IsKeyPressed(ImGuiKey.Escape) && ImGui.IsKeyDown(ImGuiKey.LeftShift) == false))
                {
                    CANCEL();
                }

                ImGui.EndPopup();
            }
        }
    }
}
