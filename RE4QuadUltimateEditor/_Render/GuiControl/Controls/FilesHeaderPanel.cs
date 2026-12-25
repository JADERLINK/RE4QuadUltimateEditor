using ImGuiNET;
using Re4QuadLangSRC;
using RE4QuadUltimateEditor;

namespace GuiControl.Controls
{
    public static class FilesHeaderPanel
    {
        public static void Draw() 
        {
            ImGui.BeginChild("##FilesHeaderPanel_Child");
            ImGui.Text(LangText.FilesHeaderPanel_WarningText);
            ImGui.Text(string.Empty);
            Credits.EmptySelectionCredits();
            ImGui.EndChild();
        }

    }
}
