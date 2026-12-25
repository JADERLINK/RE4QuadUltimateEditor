using Archives.AProject;
using Archives.Others;
using Archives.ZNodes;
using GuiControl.Utility;
using ImGuiNET;
using PropertyGrid;
using Re4QuadLangSRC;
using Re4QuadSRC;
using Re4QuadSRC.Enums;

namespace GuiControl.Controls.PopupPanel
{
    public static class DeleteSelectedObjPopup
    {
        public static bool ShowDeleteSelectedObjPopup = false;

        public static void Draw()
        {
            if (ShowDeleteSelectedObjPopup)
            {
                RenderDeleteSelectedObjPopup();
            }
        }

        private static readonly Utf8ToWrite TextUtf8 = new(8192);

        private unsafe static void RenderDeleteSelectedObjPopup()
        {
            TinyUtf16 refText = new TinyUtf16();

            void CloseThisPopup()
            {
                ShowDeleteSelectedObjPopup = false;
                ImGui.CloseCurrentPopup();
            }

            var popupId = (refText + LangText.Popup_DeleteSelectedObj + "###DeleteSelectedObj").Text;
            if (!ImGui.IsPopupOpen(popupId)) { ImGui.OpenPopup(popupId); }

            //center window
            SysVector2 center = ImGui.GetMainViewport().GetCenter();
            ImGui.SetNextWindowPos(center, ImGuiCond.Appearing, new SysVector2(0.5f, 0.5f));

            var WindowViewport = ImGui.GetWindowViewport().Size;
            SysVector2 size = new SysVector2(UtilityFont.AverageFontWidth * 76, UtilityFont.FontSize * 35);
            if (size.X > WindowViewport.X) { size.X = WindowViewport.X - 4; }
            if (size.Y > WindowViewport.Y) { size.Y = WindowViewport.Y - 4; }

            //size
            ImGui.SetNextWindowSize(size, ImGuiCond.Always);           

            bool IsOpen = true;

            ImGui.PushFont(UtilityFont.mainFontBold);
            bool IsPopupModalOpen = ImGui.BeginPopupModal(popupId, ref IsOpen, ImGuiWindowFlags.NoResize | ImGuiWindowFlags.NoSavedSettings | ImGuiWindowFlags.Modal);
            ImGui.PopFont();

            if (IsOpen == false) { CloseThisPopup(); }

            if (IsPopupModalOpen)
            {
                ImGui.BeginDisabled(SceneManager.SelectedTreeView.SelectedNodes.Count == 0);

                ImGui.TextWrapped(LangText.DeleteObj_Popup_Text);

                ImGui.Spacing();

                float footerHeight = UtilityFont.FontSize + ImGui.GetStyle().ItemSpacing.Y * 2f + ImGui.GetStyle().ItemInnerSpacing.Y * 2;
                ImGui.BeginChild("DeleteSelectedObj_Scroll", new SysVector2(-1, -footerHeight), ImGuiChildFlags.Borders, ImGuiWindowFlags.HorizontalScrollbar);

                float viewHeight = ImGui.GetWindowHeight(); // altura visível do painel
                float scrollY = ImGui.GetScrollY();         // quanto já rolou

                foreach (var (Node, _, _) in SceneManager.SelectedTreeView.SelectedNodes.Values)
                {
                    TextUtf8.Clear();

                    SysVector2 cursorLocal = ImGui.GetCursorPos(); // Y relativo ao conteúdo (já inclui o scroll)
                    if (cursorLocal.Y <= (viewHeight + scrollY + 30) && cursorLocal.Y >= scrollY - 30)
                    {
                        Node.DefineNodeTextInFrame(TextUtf8);
                    }
   
                    ImGuiNative.igTextUnformatted(TextUtf8, TextUtf8.GetEndPtr());
                }

                // Opcional: Auto-scroll para o final se novos itens forem adicionados
                if (ImGui.GetScrollY() >= ImGui.GetScrollMaxY())
                   { ImGui.SetScrollHereY(1.0f); }

                ImGui.EndChild();

                ImGui.Spacing();

                ImGui.PushFont(UtilityFont.mainFontBold);

                float half = ImGui.GetContentRegionAvail().X * 0.5f;
                ImGui.SetCursorPosX(half - (UtilityFont.AverageFontWidth * 23) + ImGui.GetStyle().WindowPadding.X/2);

                if (ImGui.Button((refText + LangText.DeleteObj_Popup_OK + "###DeleteSelectedObjButtonOK").Text, new SysVector2(UtilityFont.AverageFontWidth * 23, 0)))
                {
                    OnClickOK();
                    CloseThisPopup();
                }
                ImGui.EndDisabled();

                ImGui.SameLine();

                if (ImGui.Button((refText + LangText.DeleteObj_Popup_Cancel + "###DeleteSelectedObjButtonCancel").Text, new SysVector2(UtilityFont.AverageFontWidth * 23, 0))
                    || (ImGui.IsKeyPressed(ImGuiKey.Escape) && ImGui.IsKeyDown(ImGuiKey.LeftShift) == false))
                {
                    CloseThisPopup();
                }

                ImGui.PopFont();
                ImGui.EndPopup();
            }
        }

        private static void OnClickOK()
        {
            foreach (var it in SceneManager.SelectedTreeView.SelectedNodes.Values)
            {
                ObjectNode item = it.Node as ObjectNode;

                if (item.Group == GroupType.ETS
                    || item.Group == GroupType.DSE
                    || item.Group == GroupType.FSE
                    || item.Group == GroupType.SAR
                    || item.Group == GroupType.EAR
                    || item.Group == GroupType.ESE
                    || item.Group == GroupType.EMI
                    || item.Group == GroupType.QUAD_CUSTOM
                    || item.Group == GroupType.LIT_ENTRYS
                    || item.Group == GroupType.LIT_GROUPS
                    || item.Group == GroupType.EFF_EffectEntry
                    || item.Group == GroupType.EFF_Table0
                    || item.Group == GroupType.EFF_Table1
                    || item.Group == GroupType.EFF_Table2
                    || item.Group == GroupType.EFF_Table3
                    || item.Group == GroupType.EFF_Table4
                    || item.Group == GroupType.EFF_Table6
                    || item.Group == GroupType.EFF_Table9
                    || item.Group == GroupType.EFF_Table7_Effect_0
                    || item.Group == GroupType.EFF_Table8_Effect_1
                    || item.Group == GroupType.BLK_Table1
                    || item.Group == GroupType.BLK_Table2
                    || item.Group == GroupType.BLK_Table3
                    || item.Group == GroupType.CAM_Table1
                    || item.Group == GroupType.CAM_Table2
                    || item.Group == GroupType.CAM_Table3
                    || item.Group == GroupType.CAM_Table4
                    || item.Group == GroupType.CAM_TRIGGERZONE_POINT
                    || item.Group == GroupType.CAM_CAMERA_OBJECT
                    || item.Group == GroupType.CAM_SUB_OBJECT
                    )
                {
                    var parent = item.Parent;

                    if (parent is Archives.Interfaces.INodeChangeAmount nodeGroup)
                    {
                        item.Remove();
                        nodeGroup.ChangeAmountMethods().RemoveLineID(item.ObjLineRef);
                    }

                    if (parent is Archives.Interfaces.IChangeAmountIndexFix nodeIndexFix)
                    {
                        nodeIndexFix.ChangeAmountCallbackMethods().OnDeleteNode();
                    }
                }
                else if (item.Group == GroupType.ITA || item.Group == GroupType.AEV)
                {
                    SceneManager.SelectedProject.MySpecial.Extras.RemoveObj(item.ObjLineRef, Utils.GroupTypeToSpecialFileFormat(item.Group));
                    var ChangeAmountMethods = ((My_Special_NodeGroup)item.Parent).ChangeAmountMethods();
                    item.Remove();
                    ChangeAmountMethods.RemoveLineID(item.ObjLineRef);
                }
            }
            SceneManager.SelectedTreeView.FullSelectedClear();
            PropGrid.ClearAllPropertiesSets(); //update propGrid content
            Viewport3D.UpdateSceneGL();
            ViewportPanel.To_Want_Update_MoveObjSelection();
            ViewportPanel.To_Want_Update_OrbitCamera();
        }
    }
}
