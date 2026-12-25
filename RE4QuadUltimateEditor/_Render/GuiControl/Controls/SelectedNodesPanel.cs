using Archives.AProject;
using Archives.Others;
using GuiControl.Utility;
using ImGuiNET;
using Re4QuadLangSRC;
using Re4QuadSRC;
using RE4QuadUltimateEditor;

namespace GuiControl.Controls
{
    public static class SelectedNodesPanel
    {
        // texto para todos os ItemNode
        private static readonly Utf8ToWrite TextUtf8 = new(8192);

        public unsafe static void Draw()
        {
            if (HasSelectedNodes())
            {
                PrivateDrawSelectedNodes();
            }
            else // nenhum selecionado
            {
                ImGui.Text(LangText.Text_No_node_selected);
                ImGui.Text(string.Empty);
                Credits.EmptySelectionCredits();
            }
        }

        private static bool HasSelectedNodes()
        {
            return SceneManager.SelectedTreeView.SelectedNodes.Count > 0;
        }

        private unsafe static void PrivateDrawSelectedNodes()
        {
            float viewHeight = ImGui.GetWindowHeight(); // altura visível do painel
            float scrollY = ImGui.GetScrollY();         // quanto já rolou

            foreach (var item in SceneManager.SelectedTreeView.SelectedNodes)
            {
                bool lastSelected = false;
                if (SceneManager.SelectedTreeView.LastSelectedNode.GetHashCode() == item.Value.Node.GetHashCode())
                {
                    ImGui.PushFont(UtilityFont.mainFontBold);
                    lastSelected = true;
                }

                TextUtf8.Clear();
                SysVector2 cursorLocal = ImGui.GetCursorPos(); // Y relativo ao conteúdo (já inclui o scroll)
                if (cursorLocal.Y <= (viewHeight + scrollY + 30) && cursorLocal.Y >= scrollY - 30)
                {
                    item.Value.Node.Parent.DefineNodeTextInFrame(TextUtf8);
                }

                ImGuiNative.igTextColored(item.Value.Node.Parent.ForeColor(), TextUtf8);
                ImGui.SameLine();

                TextUtf8.Clear();
                if (cursorLocal.Y <= (viewHeight + scrollY + 30) && cursorLocal.Y >= scrollY - 30)
                {
                    item.Value.Node.DefineNodeTextInFrame(TextUtf8);
                }

                ImGuiNative.igText(TextUtf8);

                if (ImGui.IsItemHovered(ImGuiHoveredFlags.DelayNone))
                {
                    ImGui.BeginTooltip();
                    ImGuiNative.igText(TextUtf8);
                    ImGui.EndTooltip();
                }

                if (lastSelected)
                {
                    ImGui.PopFont();
                }
            }

            TextUtf8.Clear();
            TextUtf8.WriteText(LangText.SelectedNodesCount).WriteText(" "u8).WriteDec(SceneManager.SelectedTreeView.SelectedNodes.Count);
            ImGuiNative.igText(TextUtf8);
        }


        public static void DrawSideInformation(int x, int y) 
        {
            Globals.TreeNodeInHierarchy = true;

            ImGui.PushStyleColor(ImGuiCol.WindowBg, new SysVector4(0, 0, 0, 0));
            ImGui.PushStyleColor(ImGuiCol.Text, new SysVector4(1, 1, 1, 1));
            ImGui.PushStyleVar(ImGuiStyleVar.WindowBorderSize, 0.0f);

            // Flags para tornar a janela totalmente passiva e invisível
            ImGuiWindowFlags flags = ImGuiWindowFlags.NoTitleBar |
                                     ImGuiWindowFlags.NoResize |
                                     ImGuiWindowFlags.NoMove |
                                     ImGuiWindowFlags.NoScrollbar |
                                     ImGuiWindowFlags.NoInputs |
                                     ImGuiWindowFlags.NoBackground;

            ImGui.SetNextWindowPos(new SysVector2(x, y)); // Posição fixa na tela
            ImGui.SetNextWindowSize(new SysVector2(0, 0), ImGuiCond.Always);

            ImGui.Begin("InvisibleWindowSelectedNodes", flags);

            if (HasSelectedNodes())
            {
                ImGui.TextColored(new SysVector4(0.7f, 0.7f, 0.7f, 1), LangText.SelectedNodesText);
                PrivateDrawSelectedNodes();
            }

            ImGui.End();
            ImGui.PopStyleVar();
            ImGui.PopStyleColor(2);

            Globals.TreeNodeInHierarchy = false;

        }


    }
}
