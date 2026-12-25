using Archives.Others;
using GuiControl.Utility;
using ImGuiNET;
using MainGui;
using Re4QuadLangSRC;
using System;
using System.Collections.Generic;

namespace GuiControl.Controls.PopupPanel
{
    public class RepackingPopup
    {
        public static bool _ShowRepackingPopup = false;

        public static bool ShowRepackingPopup
        {
            get => _ShowRepackingPopup;
            set
            {
                _ShowRepackingPopup = value;
                if (value == false)
                {
                    CurrentInstance = null;
                    lock (RepakingLog)
                    {
                        RepakingLog.Clear();
                    }
                }
            }
        }

        public static List<string> RepakingLog { get; private set; } = new List<string>();
        private static RepackingPopup CurrentInstance = null;

        public static bool IsLoadingMode()
        {
            if (CurrentInstance != null)
            {
                return CurrentInstance.LoadingMode;
            }
            return false;
        }

        public static void Draw()
        {
            if (ShowRepackingPopup)
            {
                if (CurrentInstance == null)
                {
                    CurrentInstance = new RepackingPopup();
                }
                else
                {
                    CurrentInstance.RenderPopup();
                }
            }
        }

        private RepackingPopup() { }

        private void RenderPopup()
        {
            TinyUtf16 refText = new TinyUtf16();

            var popupId = (refText + LangText.Popup_Repacking + "###RepackingPopup").Text;
            if (!ImGui.IsPopupOpen(popupId)) { ImGui.OpenPopup(popupId); }

            //center window
            SysVector2 center = ImGui.GetMainViewport().GetCenter();
            ImGui.SetNextWindowPos(center, ImGuiCond.Appearing, new SysVector2(0.5f, 0.5f));

            var WindowViewport = ImGui.GetWindowViewport().Size;
            SysVector2 size = new SysVector2(UtilityFont.AverageFontWidth * 86f, UtilityFont.FontSize * 44f);
            if (size.X > WindowViewport.X) { size.X = WindowViewport.X - 4; }
            if (size.Y > WindowViewport.Y) { size.Y = WindowViewport.Y - 4; }

            //size
            ImGui.SetNextWindowSize(size, ImGuiCond.Always);

            if (ImGui.BeginPopupModal(popupId, ref _ShowRepackingPopup, ImGuiWindowFlags.NoResize | ImGuiWindowFlags.Popup | ImGuiWindowFlags.NoSavedSettings | ImGuiWindowFlags.NoTitleBar))
            {
                ImGui.PushFont(UtilityFont.mainFontBold);
                ImGui.Text(LangText.Popup_Repacking);
                ImGui.PopFont();

                float footerHeight = UtilityFont.FontSize + ImGui.GetStyle().ItemSpacing.Y * 2f + ImGui.GetStyle().ItemInnerSpacing.Y * 2;
                ImGui.BeginChild("Repacking_Scroll", new SysVector2(-1, -footerHeight), ImGuiChildFlags.Borders);
                
                lock (RepakingLog) 
                {
                    foreach (var item in RepakingLog)
                    {
                        ImGui.TextWrapped(item);
                    }

                    // Opcional: Auto-scroll para o final se novos itens forem adicionados
                    if (ImGui.GetScrollY() >= ImGui.GetScrollMaxY())
                    { ImGui.SetScrollHereY(1.0f); }
                }


                ImGui.EndChild();

                bool _enableDoneButton = false;

                lock (this) { _enableDoneButton = enableDoneButton; }

                if (_enableDoneButton)
                {
                    ImGui.PushFont(UtilityFont.mainFontBold);
                    bool button = ImGui.Button(LangText.Repacking_popup_Button_Done, new SysVector2(-1, 0));
                    ImGui.PopFont();

                    if (button || HotkeyHelper.IsKey(ImGuiKey.Escape) || HotkeyHelper.IsKey(ImGuiKey.Enter) || HotkeyHelper.IsKey(ImGuiKey.Space) || HotkeyHelper.IsKey(ImGuiKey.KeypadEnter))
                    {
                        ShowRepackingPopup = false;
                        ImGui.CloseCurrentPopup();
                    }
                }
                else
                {
                    ImGui.BeginDisabled();
                    ImGui.Button(LangText.Repacking_popup_Button_Wait, new SysVector2(-1, 0));
                    ImGui.EndDisabled();
                }
                   
                ImGui.EndPopup();
            }
        }

        private bool enableDoneButton = false;

        private bool LoadingMode = false;

        public static void StaticToAction(Action<Action> MyAction) 
        {
            void act() 
            {
                if (CurrentInstance != null)
                {
                    CurrentInstance.ToAction(MyAction);
                }
                else 
                {
                    MainWindow.ProcessActions.Enqueue(act);
                }
            }
            MainWindow.ProcessActions.Enqueue(act);
        }

        public void ToAction(Action<Action> MyAction)
        {
            int jumpCount = 0;
            LoadingMode = true;

            Action action = () =>
            {
                Action ac2 = () => { lock (this) { enableDoneButton = true; LoadingMode = false; } };
                MyAction?.Invoke(ac2);
            };

            void act()
            {
                if (jumpCount < 3)
                {
                    jumpCount++;
                    MainWindow.ProcessActions.Enqueue(act);
                    return;
                }

                MainWindow.ProcessActions.Enqueue(action);
            }

            MainWindow.ProcessActions.Enqueue(act);
        }
    }
}
