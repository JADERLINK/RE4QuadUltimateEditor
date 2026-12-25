using ImGuiNET;
using Re4QuadSRC;
using System.Runtime.CompilerServices;
using Re4QuadUtils;

namespace GuiControl
{
    public static class MyStyle
    {
        public static uint UCustomBorderColor { get; private set; }
        public static uint USelectedBorderColor { get; private set; }
        public static SysVector4 CustomBorderColor { get; private set; }
        public static SysVector4 SelectedBorderColor { get; private set; }
        public static SysVector4 NodeColorEntry { get; private set; }
        public static SysVector4 NodeColorHided { get; private set; }
        public static SysVector4 IsEnemyAltSelected { get; private set; }
        public static uint CheckBoxPropBackColor1 { get; private set; }
        public static uint CheckBoxPropBackColor2 { get; private set; }

        public static SysVector4 SelectNodeEntry { get; private set; }
        public static SysVector4 SelectNodeMultiEntry { get; private set; }

        public static unsafe void InitImGuiStyle()
        {
            if (Globals.UseWhiteTheme)
            {
                ImGui.StyleColorsLight();
            }
            else
            {
                ImGui.StyleColorsDark();
            }

            ImGuiStylePtr style = ImGui.GetStyle();
            if (Globals.UseWhiteTheme)
            {
                style.Colors[(int)ImGuiCol.FrameBg] = (0xFF, 0xFD, 0xFD, 0xFD).ColorToSysVector4();
                style.Colors[(int)ImGuiCol.PopupBg] = (0xFF, 0xFD, 0xFD, 0xFD).ColorToSysVector4();

                //Tab
                style.Colors[(int)ImGuiCol.Tab] = (218, 215, 216, 218).ColorToSysVector4();
                style.Colors[(int)ImGuiCol.TabHovered] = (185, 100, 100, 100).ColorToSysVector4();
                style.Colors[(int)ImGuiCol.TabSelected] = (255, 180, 180, 180).ColorToSysVector4();
                style.Colors[(int)ImGuiCol.TabSelectedOverline] = (255, 180, 180, 180).ColorToSysVector4();
                style.Colors[(int)ImGuiCol.TabDimmedSelected] = (255, 210, 210, 210).ColorToSysVector4();
                style.Colors[(int)ImGuiCol.TabDimmedSelectedOverline] = (255, 210, 210, 210).ColorToSysVector4();

                style.TabBarOverlineSize = 0f;

                // node/border color 
                NodeColorEntry = (0xFF, 0x00, 0x00, 0x00).ColorToSysVector4(); // Black
                NodeColorHided = (0xFF, 0x70, 0x80, 0x90).ColorToSysVector4(); // SlateGray
                CustomBorderColor = (0xFF, 0xE3, 0xE3, 0xE3).ColorToSysVector4();
                IsEnemyAltSelected = (0xFF, 0xE3, 0xE3, 0xE3).ColorToSysVector4();

                CheckBoxPropBackColor1 = ImGui.ColorConvertFloat4ToU32((0xFF, 0xF4, 0xF4, 0xF4).ColorToSysVector4());
                CheckBoxPropBackColor2 = ImGui.ColorConvertFloat4ToU32((0xFF, 0xED, 0xED, 0xED).ColorToSysVector4());

                //SelectNodeEntry = (0xFF, 0x70, 0xBB, 0xDB).ColorToSysVector4();
                //SelectNodeMultiEntry = (0xFF, 0xD0, 0xD0, 0xD0).ColorToSysVector4();
                SelectNodeEntry = (0xFF, 0x92, 0xC2, 0xF4).ColorToSysVector4();
                SelectNodeMultiEntry = (0xFF, 0xCE, 0xCE, 0xCE).ColorToSysVector4();
            }
            else // Black theme
            {
                // node/border color
                style.Colors[(int)ImGuiCol.Text] = (0xFF, 0xF6, 0xF6, 0xF6).ColorToSysVector4(); //WhiteSmoke (aproximado)
                style.Colors[(int)ImGuiCol.TextDisabled] = (0xFF, 0x88, 0x88, 0x88).ColorToSysVector4(); //Gray (aproximado)
                NodeColorHided = Unsafe.Read<SysVector4>(ImGui.GetStyleColorVec4(ImGuiCol.TextDisabled));
                NodeColorEntry = Unsafe.Read<SysVector4>(ImGui.GetStyleColorVec4(ImGuiCol.Text));
                CustomBorderColor = (0xFF, 0x3F, 0x3F, 0x3F).ColorToSysVector4();
                IsEnemyAltSelected = (0xFF, 0x3F, 0x3F, 0x3F).ColorToSysVector4();

                style.Colors[(int)ImGuiCol.WindowBg] = (0xFF, 0x1F, 0x1F, 0x1F).ColorToSysVector4();
                style.Colors[(int)ImGuiCol.PopupBg] = (0xFF, 0x1F, 0x1F, 0x1F).ColorToSysVector4();
                style.Colors[(int)ImGuiCol.FrameBg] = (0xFF, 0x30, 0x30, 0x30).ColorToSysVector4();
                style.Colors[(int)ImGuiCol.TitleBg] = (0xFF, 0x10, 0x10, 0x10).ColorToSysVector4();
                style.Colors[(int)ImGuiCol.MenuBarBg] = (0xFF, 0x25, 0x25, 0x25).ColorToSysVector4();
                style.Colors[(int)ImGuiCol.ScrollbarBg] = (0x87, 0x2F, 0x2F, 0x2F).ColorToSysVector4();
                style.Colors[(int)ImGuiCol.Border] = (0x80, 0x5E, 0x5E, 0x5E).ColorToSysVector4();
                style.Colors[(int)ImGuiCol.TitleBg] = (0x80, 0x19, 0x19, 0x19).ColorToSysVector4();

                CheckBoxPropBackColor1 = ImGui.ColorConvertFloat4ToU32((0xFF, 0x26, 0x26, 0x26).ColorToSysVector4());
                CheckBoxPropBackColor2 = ImGui.ColorConvertFloat4ToU32((0xFF, 0x2B, 0x2B, 0x2B).ColorToSysVector4());

                SelectNodeEntry = (0xFF, 0x2D, 0x4F, 0x77).ColorToSysVector4();
                SelectNodeMultiEntry = (0xFF, 0x40, 0x40, 0x40).ColorToSysVector4();
            }

            style.WindowRounding = 0f;
            style.WindowBorderSize = 0f;
            style.FrameBorderSize = 1f;
            style.DockingSeparatorSize = 1f;
            style.Colors[(int)ImGuiCol.WindowBg].W = 1.0f;
            style.Colors[(int)ImGuiCol.PopupBg].W = 1.0f;
            style.Colors[(int)ImGuiCol.FrameBg].W = 1.0f;

            // Define o tempo (em segundos)
            style.HoverDelayNormal = 0.8f;
            style.HoverDelayShort = 0.5f;

            style.HoverStationaryDelay = 0.15f; // Tempo para considerar que o mouse "parou"

            UCustomBorderColor = ImGui.ColorConvertFloat4ToU32(CustomBorderColor);
            //SelectedBorderColor = (0xFF, 0xFC, 0x93, 0x00).ColorToSVector4();
            //SelectedBorderColor = (0xFF, 0x57, 0xAF, 0x00).ColorToSVector4();
            SelectedBorderColor = (0xFF, 0x02, 0x7A, 0x02).ColorToSysVector4();
            USelectedBorderColor = ImGui.ColorConvertFloat4ToU32(SelectedBorderColor);
        }
    }
}
