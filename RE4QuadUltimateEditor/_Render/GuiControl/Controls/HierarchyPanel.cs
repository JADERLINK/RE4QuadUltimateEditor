using Archives.AProject;
using Archives.Others;
using Archives.ZNodes;
using Archives.ZNodes.TreeNode;
using GuiControl.Utility;
using ImGuiNET;
using Re4QuadSRC;
using Re4QuadSRC.Enums;

namespace GuiControl.Controls
{
    public static class HierarchyPanel
    {
        public static bool WantNodeFocus = false; // usado para focar um item selecionado no Viewport3D

        private static bool IsArrowSelectWantUpdate = false;

        public static bool WantForcesSelectNodeVisible = false;

        // texto para todos os ItemNode
        private static readonly Utf8ToWrite TextUtf8 = new(8192);

        public unsafe static void Draw(ViewportPanel viewport)
        {
            void SelectNode(ItemNode node)
            {
                ShiftSelectionMode(node);

                (SelectedObject obj, SubObjType sub) = GetSelectedObjectFromHierarchy(node);

                viewport.ChangeSelectedNode(node, obj, sub, true);
            }

            float viewHeight = ImGui.GetWindowHeight(); // altura visível do painel
            float scrollY = ImGui.GetScrollY();         // quanto já rolou

            bool hasNodeClicked = false;

            bool IsWindowFocused = ImGui.IsWindowFocused(ImGuiFocusedFlags.ChildWindows);

            if (IsWindowFocused && (ImGui.IsKeyDown(ImGuiKey.UpArrow) || ImGui.IsKeyDown(ImGuiKey.DownArrow) || ImGui.IsKeyDown(ImGuiKey.ModAlt)))
            {
                ImGui.GetIO().ConfigFlags &= ~ImGuiConfigFlags.NavEnableKeyboard;
            }
            else
            {
                ImGui.GetIO().ConfigFlags |= ImGuiConfigFlags.NavEnableKeyboard;
            }

            Globals.TreeNodeInHierarchy = true;

            int im = 0;
            int it = 0;

            ImGui.PushStyleVar(ImGuiStyleVar.FramePadding, new SysVector2(0f, 0f));
            ImGui.PushStyleVar(ImGuiStyleVar.ItemSpacing, new SysVector2(10f, 3f));
            ImGui.PushStyleVar(ImGuiStyleVar.SelectableTextAlign, new SysVector2(0f, 0f));

            foreach (var master in SceneManager.SelectedTreeView.Root)
            {
                //tree object
                ImGui.PushStyleColor(ImGuiCol.HeaderActive, new SysVector4(0f, 0f, 0f, 0.0f));
                ImGui.PushStyleColor(ImGuiCol.HeaderHovered, new SysVector4(0f, 0f, 0f, 0.0f));
                ImGui.PushStyleColor(ImGuiCol.Text, master.ForeColor());
                ImGui.PushFont(UtilityFont.mainFontBold);

                TextUtf8.Clear();
                master.DefineNodeTextInFrame(TextUtf8);
                TextUtf8.WriteText("###Master"u8).WriteDec(im);

                bool IsMasterWithSelectedNode = (SceneManager.SelectedTreeView.LastSelectedNode?.Parent.Equals(master) ?? false);
                if (IsMasterWithSelectedNode && IsArrowSelectWantUpdate)
                {
                    ImGui.SetNextItemOpen(true, ImGuiCond.Always);
                }
                bool open = ImGuiNative.igTreeNodeEx_Str(TextUtf8.GetPtr(), ImGuiTreeNodeFlags.DefaultOpen | ImGuiTreeNodeFlags.SpanTextWidth | ImGuiTreeNodeFlags.FramePadding) != 0;
                ImGui.PopFont();
                ImGui.PopStyleColor(3);

                if (open)
                {
                    foreach (var node in master.Items)
                    {
                        ImGui.PushStyleColor(ImGuiCol.Text, node.AltForeColor());

                        TextUtf8.Clear();
                        SysVector2 cursorLocal = ImGui.GetCursorPos(); // Y relativo ao conteúdo (já inclui o scroll)
                        if (cursorLocal.Y <= (viewHeight + scrollY + 30) && cursorLocal.Y >= (scrollY - 20 - (9 * UtilityFont.FontSize)))
                        {
                            node.DefineNodeTextInFrame(TextUtf8);
                        }
                        else if (Globals.TreeNodeRenderHexValues)
                        {
                            node.DefineNodeFakeTextInFrame(TextUtf8);
                        }
                    
                        bool isLastSelectedNode = SceneManager.SelectedTreeView.LastSelectedNode?.GetHashCode() == node?.GetHashCode();

                        byte isSelected = (SceneManager.SelectedTreeView.SelectedNodes.ContainsKey(node.GetHashCode()) ? ((byte)1) : ((byte)0));

                        int lenTemp = TextUtf8.GetLen();
                        Utf8Helper.WriteText(TextUtf8, "###item_"u8);    
                        Utf8Helper.WriteDec(TextUtf8, it);

                        if (isSelected != 0 && isLastSelectedNode == false)
                        {
                            ImGui.PushStyleColor(ImGuiCol.Header, MyStyle.SelectNodeMultiEntry);
                        }
                        else if (isSelected != 0) 
                        {
                            ImGui.PushStyleColor(ImGuiCol.Header, MyStyle.SelectNodeEntry);
                        }

                        bool cliked = ImGuiNative.igSelectable_Bool(TextUtf8, isSelected, ImGuiSelectableFlags.None, default) != 0;

                        if (isSelected != 0)
                        {
                            ImGui.PopStyleColor(1);
                        }


                        if ( (WantNodeFocus && isLastSelectedNode)
                          || (ImGui.IsItemVisible() == false && isLastSelectedNode && (WantForcesSelectNodeVisible || IsArrowSelectWantUpdate))
                            )
                        {
                            ImGui.SetKeyboardFocusHere(-1);
                            WantNodeFocus = false;
                            WantForcesSelectNodeVisible = false;
                            IsArrowSelectWantUpdate = false;
                        }

                        if (ImGui.IsItemHovered(ImGuiHoveredFlags.DelayNone))
                        {
                            ImGui.BeginTooltip();
                            ImGuiNative.igTextUnformatted(TextUtf8, TextUtf8.GetPtr() + lenTemp);
                            ImGui.EndTooltip();
                        }

                        ImGui.PopStyleColor();

                        if (cliked)
                        {
                            hasNodeClicked = true;

                            SelectNode(node);
                        }

                        it++;
                    }

                    ImGui.TreePop();
                }

                if (open == false && (WantForcesSelectNodeVisible || IsArrowSelectWantUpdate || WantNodeFocus) && IsMasterWithSelectedNode)
                {
                    ImGui.SetKeyboardFocusHere(-1);
                    WantNodeFocus = false;
                    WantForcesSelectNodeVisible = false;
                    IsArrowSelectWantUpdate = false;
                }

                im++;
            }

            ImGui.PopStyleVar(3);

            Globals.TreeNodeInHierarchy = false;

            if (IsWindowFocused && hasNodeClicked == false)
            {
                ItemNode node = null;
                if (HotkeyHelper.IsKeyWithRepeat(ImGuiKey.UpArrow) && HotkeyHelper.NoSpecialKeyPressed())
                {
                    node = SceneManager.SelectedTreeView.GetPreviusNodeToSelect();
                }

                if (HotkeyHelper.IsKeyWithRepeat(ImGuiKey.DownArrow) && HotkeyHelper.NoSpecialKeyPressed())
                {
                    node = SceneManager.SelectedTreeView.GetNextNodeToSelect();
                }

                if (node != null)
                {
                    SelectNode(node);
                    IsArrowSelectWantUpdate = true;
                }
            }
        }

        private static void ShiftSelectionMode(ItemNode node)
        {
            bool activeListSelect = ImGui.IsKeyDown(ImGuiKey.LeftCtrl) && ImGui.IsKeyDown(ImGuiKey.LeftShift);

            if (activeListSelect && SceneManager.SelectedTreeView?.LastSelectedNode != null && node != null
                && node?.Group == SceneManager.SelectedTreeView?.LastSelectedNode?.Group
                && node?.Index != SceneManager.SelectedTreeView?.LastSelectedNode?.Index)
            {
                var endIndex = node.Index;
                var startIndex = SceneManager.SelectedTreeView.LastSelectedNode.Index;
                if (startIndex < endIndex)
                {
                    startIndex += 1;
                    endIndex -= 1;
                }
                else
                {
                    startIndex -= 1;
                    endIndex += 1;
                    var temp = startIndex;
                    startIndex = endIndex;
                    endIndex = temp;
                }

                for (int i = startIndex; i <= endIndex && node.Parent.Items.Count > endIndex; i++)
                {
                    var _shift_node = node.Parent.Items[i];
                    (SelectedObject _shift_Obj, SubObjType _shift_Sub) = GetSelectedObjectFromHierarchy(_shift_node);
                    SceneManager.SelectedTreeView.ChangeSelectedNode(_shift_node, _shift_Obj, _shift_Sub, true, true);
                }
            }
        }

        private static (SelectedObject Obj, SubObjType Sub) GetSelectedObjectFromHierarchy(ItemNode node)
        {
            SubObjType sub = SubObjType.MAIN_OBJ;
            SelectedSubObjType type = SelectedSubObjType.MAIN_OBJ;
            if (node.Group == GroupType.ITA || node.Group == GroupType.AEV)
            {
                var special = node.Parent as My_Special_NodeGroup;
                var specialType = special?.MethodsForGL()?.GetSpecialType?.Invoke(node.ObjLineRef);
                if (specialType == SpecialType.T03_Items)
                {
                    type = SelectedSubObjType.__SPECIAL_ITEM;
                    sub = SubObjType.__SPECIAL_ITEM;
                }
            }

            return (new SelectedObject(type, node.Group, node.ObjLineRef), sub);
        }
    }
}
