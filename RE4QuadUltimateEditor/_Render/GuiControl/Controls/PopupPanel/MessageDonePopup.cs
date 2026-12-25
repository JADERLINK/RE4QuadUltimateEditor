using Archives.Others;
using GuiControl.Utility;
using ImGuiNET;
using Re4QuadLangSRC;
using System;

namespace GuiControl.Controls.PopupPanel
{
    public class MessageDonePopup
    {
        private static MessageDonePopup CurrentInstance = null;
        private static bool _ShowMessageDonePopup = false;
        private static Func<ReadOnlySpan<char>> getText = null;

        public static bool ShowMessageDonePopup
        {
            get => _ShowMessageDonePopup;
            set
            {
                _ShowMessageDonePopup = value;
                if (value == false)
                {
                    CurrentInstance = null;
                    getText = null;
                }
            }
        }

        public static void SetText(Func<ReadOnlySpan<char>> _getText)
        {
            getText = _getText;
        }


        public static void Draw()
        {
            if (ShowMessageDonePopup)
            {
                if (CurrentInstance == null)
                {
                    CurrentInstance = new MessageDonePopup();
                }
                else
                {
                    CurrentInstance.RenderPopup();
                }
            }
        }

        private MessageDonePopup() { }

        private void RenderPopup()
        {
            TinyUtf16 refText = new TinyUtf16();

            void Finished()
            {
                ShowMessageDonePopup = false;
                ImGui.CloseCurrentPopup();
            }

            var popupId = (refText + LangText.Popup_MessageDone + "###MessageDonePopup").Text;
            if (!ImGui.IsPopupOpen(popupId)) { ImGui.OpenPopup(popupId); }

            //center window
            SysVector2 center = ImGui.GetMainViewport().GetCenter();
            ImGui.SetNextWindowPos(center, ImGuiCond.Appearing, new SysVector2(0.5f, 0.5f));

            var WindowViewport = ImGui.GetWindowViewport().Size;
            SysVector2 size = new SysVector2(UtilityFont.AverageFontWidth * 43, 0);
            if (size.X > WindowViewport.X) { size.X = WindowViewport.X - 4; }

            //size
            ImGui.SetNextWindowSize(size, ImGuiCond.Always);

            bool IsOpen = true;

            ImGui.PushFont(UtilityFont.mainFontBold);
            bool IsPopupModalOpen = ImGui.BeginPopupModal(popupId, ref IsOpen, ImGuiWindowFlags.NoResize | ImGuiWindowFlags.NoSavedSettings | ImGuiWindowFlags.Modal);
            ImGui.PopFont();

            if (IsOpen == false) { Finished(); }

            if (IsPopupModalOpen)
            {
                ReadOnlySpan<char> text = getText != null ? getText() : [' '];

                ImGui.TextWrapped(text);

                ImGui.Spacing();

                if (ImGui.Button(LangText.MessageDonePopup_CLOSE, new SysVector2(-1, 0)) 
                    || ImGui.IsKeyPressed(ImGuiKey.Escape) 
                    || ImGui.IsKeyPressed(ImGuiKey.Enter)
                    || HotkeyHelper.IsKey(ImGuiKey.KeypadEnter)
                    || HotkeyHelper.IsKey(ImGuiKey.Space))
                {
                    Finished();
                }

                ImGui.EndPopup();
            }

        }
    }
}
