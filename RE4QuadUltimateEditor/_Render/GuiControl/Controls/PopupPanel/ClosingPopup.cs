using Archives.Others;
using GuiControl.Utility;
using ImGuiNET;
using MainGui;
using Re4QuadLangSRC;
using Re4QuadUtils;

namespace GuiControl.Controls.PopupPanel
{
    public static class ClosingPopup
    {
        public static bool ShowClosingPopup = false;

        public static bool AllowToClose = false;

        public static void AltF4(MainWindow window) 
        {
            if (HotkeyHelper.OnlyIsAltPressed() && HotkeyHelper.IsKey(ImGuiKey.F4))
            {
                ShowClosingPopup = false;
                AllowToClose = true;
                window.Close();
            }

        }

        public static void Draw(MainWindow window)
        {
            if (ShowClosingPopup)
            {
                RenderClosingPopup(window);
            }
        }

        private static void RenderClosingPopup(MainWindow window)
        {
            TinyUtf16 refText = new TinyUtf16();

            var popupId = (refText + LangText.Popup_Closing + "###Closing").Text;
            if (!ImGui.IsPopupOpen(popupId)) { ImGui.OpenPopup(popupId); }

            //center window
            SysVector2 center = ImGui.GetMainViewport().GetCenter();
            ImGui.SetNextWindowPos(center, ImGuiCond.Appearing, new SysVector2(0.5f, 0.5f));

            float wight = (UtilityFont.AverageFontWidth * 46f) + (ImGui.GetStyle().ItemInnerSpacing.X * 2) + (ImGui.GetStyle().ItemSpacing.X * 2);
            ImGui.SetNextWindowSize(new SysVector2(wight, 0), ImGuiCond.Always);

            ImGui.PushFont(UtilityFont.mainFontBold);
            bool IsPopupModalOpen = ImGui.BeginPopupModal(popupId, ref ShowClosingPopup, ImGuiWindowFlags.NoResize | ImGuiWindowFlags.NoSavedSettings | ImGuiWindowFlags.Popup);
            ImGui.PopFont();

            if (IsPopupModalOpen)
            {
                ImGui.PushStyleColor(ImGuiCol.Text, OtkColor4.Red.ColorToSysVector4());
                ImGui.TextWrapped(LangText.Closing_Popup_Text);
                ImGui.Text("");
                ImGui.PopStyleColor();

                float half = ImGui.GetContentRegionAvail().X * 0.5f;
                ImGui.SetCursorPosX(half - (UtilityFont.AverageFontWidth * 23) + ImGui.GetStyle().WindowPadding.X / 2);

                ImGui.PushFont(UtilityFont.mainFontBold);
                if (ImGui.Button((refText + LangText.Closing_Popup_Cancel + "###ClosingDialogCancel").Text, new SysVector2(UtilityFont.AverageFontWidth * 23f, 0))
                    || HotkeyHelper.IsKey(ImGuiKey.Escape))
                {
                    ShowClosingPopup = false;
                    ImGui.CloseCurrentPopup();
                }

                ImGui.SameLine();

                if (ImGui.Button((refText + LangText.Closing_Popup_Yes + "###ClosingDialogYes").Text, new SysVector2(UtilityFont.AverageFontWidth * 23f, 0)) 
                    || HotkeyHelper.IsKey(ImGuiKey.Enter) || (HotkeyHelper.OnlyIsAltPressed() && HotkeyHelper.IsKey(ImGuiKey.F4)))
                {
                    ShowClosingPopup = false;
                    AllowToClose = true;
                    ImGui.CloseCurrentPopup();
                    window.Close();
                }
                ImGui.PopFont();

                ImGui.EndPopup();
            }
        }
    }
}
