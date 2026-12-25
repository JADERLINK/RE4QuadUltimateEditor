using Archives.AProject;
using Archives.Others;
using GuiControl.Utility;
using ImGuiNET;
using PropertyGrid;
using Re4QuadLangSRC;
using Re4QuadSRC;

namespace GuiControl.Controls
{
    public static class RoomsAndProjectsPanel
    {
        public unsafe static void Draw()
        {
            var refText = new TinyUtf16();

            ImGui.PushStyleVar(ImGuiStyleVar.FramePadding, new SysVector2(0f, 0f));
            ImGui.PushStyleVar(ImGuiStyleVar.ItemSpacing, new SysVector2(10f, 3f));
            ImGui.PushStyleVar(ImGuiStyleVar.SelectableTextAlign, new SysVector2(0f, 0f));

            ImGui.PushStyleColor(ImGuiCol.HeaderActive, new SysVector4(0f, 0f, 0f, 0.0f));
            ImGui.PushStyleColor(ImGuiCol.HeaderHovered, new SysVector4(0f, 0f, 0f, 0.0f));
            ImGui.PushFont(UtilityFont.mainFontBold);
            var labelRoomList = (refText + LangText.Node_RoomList + "###RoomList").Text;
            bool openRoomList = ImGui.TreeNodeEx(labelRoomList, 
                ImGuiTreeNodeFlags.DefaultOpen | ImGuiTreeNodeFlags.SpanTextWidth | ImGuiTreeNodeFlags.FramePadding);
            ImGui.PopFont();
            ImGui.PopStyleColor(2);

            if (openRoomList) 
            {
                ImGui.PushStyleColor(ImGuiCol.Text, Globals.RenderRoom ? MyStyle.NodeColorEntry : MyStyle.NodeColorHided);

                for (int i = 0; i < SceneManager.RoomsArray.Length; i++)
                {
                    bool isSelected = SceneManager.GetSelectedRoomINDEX == i;

                    Utf8Helper.Shared.Clear();
                    Utf8Helper.Shared
                        .WriteText("["u8)
                        .WriteDec(i)
                        .WriteText("] "u8)
                        .WriteText(SceneManager.RoomsArray[i]?.RoomNameDisplay ?? LangText.EmptyRoom);

                    int nameLen = Utf8Helper.Shared.GetLen();

                    Utf8Helper.Shared
                        .WriteText("###RoomItem"u8)
                        .WriteDec(i);

                    bool clicked = ImGuiNative.igSelectable_Bool(Utf8Helper.Shared.GetPtr(), isSelected ? (byte)1 : (byte)0, ImGuiSelectableFlags.None, default) != 0;

                    if (ImGui.IsItemHovered(ImGuiHoveredFlags.DelayNone))
                    {
                        Utf8Helper.Shared.GetPtr()[nameLen] = 0;
                        ImGui.BeginTooltip();
                        ImGuiNative.igText(Utf8Helper.Shared.GetPtr());
                        ImGui.EndTooltip();
                    }

                    if (clicked)
                    {
                        SceneManager.GetSelectedRoomINDEX = i;
                        Utils.SetValueToEnemyFromDefinedRoom();
                        Viewport3D.UpdateSceneGL();
                    }

                }

                ImGui.PopStyleColor();

                ImGui.TreePop();
            }

          
            ImGui.PushStyleColor(ImGuiCol.HeaderActive, new SysVector4(0f, 0f, 0f, 0.0f));
            ImGui.PushStyleColor(ImGuiCol.HeaderHovered, new SysVector4(0f, 0f, 0f, 0.0f));
            ImGui.PushFont(UtilityFont.mainFontBold);
            var labelProjectList = (refText + LangText.Node_ProjectsList + "###ProjectList").Text;
            bool openProjectsList = ImGui.TreeNodeEx(labelProjectList, 
                ImGuiTreeNodeFlags.DefaultOpen | ImGuiTreeNodeFlags.SpanTextWidth | ImGuiTreeNodeFlags.FramePadding);
            ImGui.PopFont();
            ImGui.PopStyleColor(2);

            if (openProjectsList)
            {
                int it = 0;
                bool control = ImGui.IsKeyDown(ImGuiKey.LeftCtrl);

                foreach (var iproj in SceneManager.ProjectsDic)
                {
                    bool isSelected = iproj.Key == SceneManager.SelectedProject?.ProjectID;

                    Utf8Helper.Shared.Clear();
                    Utf8Helper.Shared
                        .WriteText(iproj.Value.ProjectName)
                        .WriteText("###ProjectItem"u8)
                        .WriteDec(it);

                    bool clicked = ImGuiNative.igSelectable_Bool(Utf8Helper.Shared.GetPtr(), isSelected ? (byte)1 : (byte)0, ImGuiSelectableFlags.None, default) != 0;

                    if (ImGui.IsItemHovered(ImGuiHoveredFlags.DelayNone))
                    {
                        ImGui.BeginTooltip();
                        ImGui.Text(iproj.Value.ProjectName);
                        ImGui.EndTooltip();
                    }

                    if (clicked)
                    {
                        if (control && SceneManager.SelectedProject == iproj.Value)
                        {
                            SceneManager.SelectedProject = null;
                        }
                        else 
                        {
                            SceneManager.SelectedProject = iproj.Value;
                        }
                        Viewport3D.UpdateSceneGL();
                        ViewportPanel.To_Want_Update_MoveObjSelection();
                        ViewportPanel.To_Want_Update_OrbitCamera();

                        //update propGrid
                        PropGrid.ClearAllPropertiesSets();
                        if (SceneManager.SelectedTreeView.SelectedNodes.Count == 1)
                        {
                            PropGrid.SetPropertyGridData(SceneManager.SelectedTreeView.LastSelectedNode);
                        }
                    }

                    it++;
                }

                ImGui.TreePop();
            }

            ImGui.PopStyleVar(3);
        }


    }
   
}
