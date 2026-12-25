using ImGuiNET;
using Re4QuadLangSRC;
using Re4QuadSRC;
using RE4QuadUltimateEditor;
using Re4QuadUtils;
using System;
using System.Collections.Generic;

namespace GuiControl.Controls
{
    public static class ConsoleLog
    {
        private static readonly List<(string text, OtkColor4 color)> logs = [];

        private static bool forceScrool = false;

        public static void Add(string text, OtkColor4 color)
        {
            logs.Add(($"{DateTime.Now:HH:mm:ss}: {text}", color));
            forceScrool = true;
        }

        public static void Add(string text)
        {
            Add(text, OtkColor4.Transparent);
        }

        public static void Add(string text, LogType type)
        {
            OtkColor4 color = OtkColor4.Transparent;
            switch (type)
            {
                case LogType.INFO:
                    color = OtkColor4.Green;
                    break;
                case LogType.WARNING:
                    if (Globals.UseWhiteTheme)
                    {
                        color = OtkColor4.DarkGoldenrod;
                    }
                    else 
                    {
                        color = OtkColor4.Yellow;
                    }
                    break;
                case LogType.ERROR:
                    color = OtkColor4.Red;
                    break;
            }

            Add(text, color);
        }

        public static void Add(Exception ex) 
        {
            Add($"{LangText.ConsoleLog_ExceptionTitle} {ex.Message}", LogType.ERROR);
        }

        public static void AddAdvertisement() 
        {
            Add(Credits.Advertisement_Re4Quad_Version);
            Add(Credits.Advertisement_Tool_Created_By);
            Add(Credits.Advertisement_Subscribe_channel_Youtube, LogType.INFO);
            Add(Credits.Advertisement_Donate, LogType.INFO);
        }

        public static void ClearAll() 
        {
            logs.Clear();
            AddAdvertisement();
            forceScrool = true;
        }

        public static void Draw() 
        {
            ImGui.PushStyleVar(ImGuiStyleVar.WindowPadding, new SysVector2(6f, 6f));
            ImGui.PushStyleVar(ImGuiStyleVar.ItemSpacing, new SysVector2(6f, 6f));
            if (ImGui.BeginPopupContextWindow("id_menu_ClearLog"))
            {
                if (ImGui.Selectable(LangText.ConsoleLog_Clear)) { ClearAll(); }
                ImGui.EndPopup();
            }
            ImGui.PopStyleVar(2);

            ImGui.Text("LOGS:");

            foreach (var item in logs)
            {
                OtkColor4 color = item.color;
                if (color == OtkColor4.Transparent)
                {
                    if (Globals.UseWhiteTheme)
                    {
                        color = OtkColor4.Black;
                    }
                    else
                    {
                        color = OtkColor4.WhiteSmoke;
                    }
                }

                ImGui.PushStyleColor(ImGuiCol.Text, color.ColorToSysVector4());
                ImGui.Text(item.text);
                ImGui.PopStyleColor();
            }

            if (forceScrool)
            {
                ImGui.SetScrollHereY();
                forceScrool = false;
            }
        }

    }

    public enum LogType 
    {
        NORMAL,
        INFO,
        WARNING,
        ERROR, 
    }
}
