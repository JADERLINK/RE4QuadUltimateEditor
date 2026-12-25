using ImGuiNET;
using PropertyGrid;
using Re4QuadLangSRC;
using RE4QuadUltimateEditor;

namespace GuiControl.Controls;

public static class InspectorPanel
{
    public static float SharedColumnWidth = 150.0f;

    public static void Draw()
    {
        bool hasSelected = PropGrid.PropGridDrawer();

        if (hasSelected == false) // nenhum selecionado
        {
            ImGui.SetCursorPosX(ImGui.GetCursorPosX() + 8);
            ImGui.SetCursorPosY(ImGui.GetCursorPosY() + 8);
            ImGui.BeginChild("##InspectorDrawer_Text_No_object_selected");
            ImGui.Text(LangText.Text_No_object_selected);
            ImGui.Text(string.Empty);
            Credits.EmptySelectionCredits();
            ImGui.EndChild();
        }
    }

}