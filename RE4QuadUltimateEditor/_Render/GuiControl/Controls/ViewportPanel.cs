using Archives.AProject;
using Archives.ZNodes.TreeNode;
using GuiControl.MoveCtrlAndGizmo;
using ImGuiNET;
using ImGuizmoNET;
using MainGui.Backends;
using NsCamera;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using PropertyGrid;
using Re4QuadSRC;
using Re4QuadSRC.Enums;
using SimpleEndianTypes;
using System;

namespace GuiControl.Controls
{
    public class ViewportPanel
    {
        private readonly Viewport3D viewport3D;

        public MoveCamera MoveCamera() => moveCamera;
        private readonly MoveCamera moveCamera;

        private bool cameraMoved;
        private readonly ViewportToolstrip viewportToolstrip;

        // Variável de estado que deve ficar fora do loop de renderização (no nível da classe)
        private bool _wasUsingGuizmo = false;

      
        public ViewportPanel()
        {
            moveCamera = new MoveCamera();
            viewport3D = new Viewport3D();
            viewportToolstrip = new ViewportToolstrip(moveCamera, viewport3D);
        }

        public void Draw(FrameEventArgs e) 
        {
            if (Want_Update_MoveObjSelection)
            {
                SceneManager.SelectedTreeView.UpdateSubObjTypeFromSelectedNodes();
                MoveGizmoManager.OnSelectionChanged();
                Want_Update_MoveObjSelection = false;
            }

            if (Want_Update_OrbitCamera)
            {
                moveCamera.UpdateCameraOrbit();
                Want_Update_OrbitCamera = false;
            }

            SysVector2 cursorStartPos = ImGui.GetCursorPos(); //get cursor pos to read as input (need to be done before drawing image)
            SysVector2 newCursorStartPos = new SysVector2(cursorStartPos.X, cursorStartPos.Y + viewportToolstrip.Height);

            SysVector2 contentRegion = ImGui.GetContentRegionAvail();
            int w = (int)contentRegion.X;
            int h = (int)contentRegion.Y - (viewportToolstrip.Height);
            SysVector2 newContentRegion = new SysVector2(w, h);

            //viewport general toolstrip
            viewportToolstrip.Draw(cursorStartPos, contentRegion);
        
            viewport3D.Resize(w, h);         
            if (w > 0 && h > 0 && viewport3D != null)
            {
                ImGui.SetCursorPos(newCursorStartPos);
                viewport3D.Render(ref moveCamera.camMtx, moveCamera.GetCamera.Position, moveCamera.GetCamera.SelectedObjPosY(), Globals.RenderSelectViewer);
                viewport3D.DrawToImGui(newContentRegion); //draw image
                
                ImGui.SetCursorPos(newCursorStartPos);
                var itemMin = ImGui.GetItemRectMin();
                var itemSize = ImGui.GetItemRectSize();

                //gizmo // exibe o gizmo na tela
                if (SceneManager.SelectedTreeView.LastSelectedObj != null && Globals.HideImGuizmo == false)
                {
                    Gizmo.RenderGizmo(
                        moveCamera.camMtx,
                        viewport3D.ProjectionMatrix,
                        itemMin.X, itemMin.Y, itemSize.X, itemSize.Y
                    );
                }

                //if not ontop of gizmo or dragging
                bool isGizmoActive = (ImGuizmo.IsOver() && !cameraMoved && !Globals.HideImGuizmo) || ImGuizmo.IsUsing();
                ImGui.SetCursorPos(newCursorStartPos);

                if (!isGizmoActive)
                {
                    ImGui.InvisibleButton("viewport_area", newContentRegion, EditorInput.MouseNavigationFlag); // no botão tem que ter o mouse que move a camera

                    //object selection
                    if (ImGui.IsItemHovered() && ImGui.IsMouseClicked(EditorInput.MouseSelection) 
                        && (!ImGui.IsMouseDown(EditorInput.MouseNavigation) || Globals.HideCursorOnCameraMove == false)) // não pode com o cursor oculto
                    {
                        //get relativec click pos in viewport
                        var mousePos = ImGui.GetMousePos();
                        int clickX = (int)(mousePos.X - itemMin.X);
                        int clickY = (int)(mousePos.Y - itemMin.Y);

                        //call color detection logic
                        RgbaPixel pickedData = viewport3D.Pick(clickX, clickY, ref moveCamera.camMtx, moveCamera.GetCamera.Position, moveCamera.GetCamera.SelectedObjPosY());
                        var (node, obj, sub) = Utils.GetNodeToSelect(pickedData); //selected node

                        if (node != null && obj.HasValue && sub.HasValue)
                        { //check node
                            ImGui.SetWindowFocus(null); // correção de bug de sobreposição de valor
                            ChangeSelectedNode(node, obj.Value, sub.Value, false);
                            HierarchyPanel.WantNodeFocus = true;
                        }
                    }
                }

                //logica gizmo mais orbit mode
                bool isUsingNow = ImGuizmo.IsUsing();

                if (_wasUsingGuizmo && !isUsingNow)
                {
                    moveCamera.UpdateCameraOrbit();
                    MoveGizmoManager.SharedScale = new OtkVector3(1000f);
                }

                // Atualiza o estado para o próximo frame
                _wasUsingGuizmo = isUsingNow;


                //-----------------------

                ImGuiViewportPtr viewport = ImGui.GetWindowViewport();
                IntPtr handleToFind = viewport.PlatformHandle;
                ImguiImplOpenTK4.GetCurrentNativeWindow(handleToFind, out NativeWindow window);

                bool MouseNavigation = true; // evita bug com Globals.HideCursorOnCameraMove, jump da camera

                //some com o mouse e prende ele
                if (Globals.HideCursorOnCameraMove && ImGui.IsMouseDown(EditorInput.MouseNavigation) && ImGui.IsItemActive())
                {
                    ImGui.SetMouseCursor(ImGuiMouseCursor.None);

                    if (window != null)
                    {
                        if (window.MousePosition.X <= 10)
                        {
                            var cur = new OtkVector2(window.ClientSize.X / 2, window.MousePosition.Y);
                            window.MousePosition = cur;
                            moveCamera.ResetMouseStuff(window);
                            MouseNavigation = false;
                        }
                        if (window.MousePosition.X >= window.ClientSize.X - 10)
                        {
                            var cur = new OtkVector2(window.ClientSize.X / 2, window.MousePosition.Y);
                            window.MousePosition = cur;
                            moveCamera.ResetMouseStuff(window);
                            MouseNavigation = false;
                        }
                        if (window.MousePosition.Y <= 10)
                        {
                            var cur = new OtkVector2(window.MousePosition.X, window.ClientSize.Y / 2);
                            window.MousePosition = cur;
                            moveCamera.ResetMouseStuff(window);
                            MouseNavigation = false;
                        }
                        if (window.MousePosition.Y >= window.ClientSize.Y - 10)
                        {
                            var cur = new OtkVector2(window.MousePosition.X, window.ClientSize.Y / 2);
                            window.MousePosition = cur;
                            moveCamera.ResetMouseStuff(window);
                            MouseNavigation = false;
                        }
                    }
                }
                //-----------

                //move camera
                var io = ImGui.GetIO(); //send IO to movecamera
                if (!ImGuizmo.IsUsing())
                {
                    if (ImGui.IsItemHovered() && (ImGui.IsKeyDown(ImGuiKey.LeftAlt) || ImGui.IsKeyDown(ImGuiKey.RightAlt)))
                    {
                        ImGui.SetItemKeyOwner(ImGuiKey.LeftAlt);
                        ImGui.SetItemKeyOwner(ImGuiKey.RightAlt);
                    }

                    cameraMoved = moveCamera.OnUpdateMoveCamera(e, ImGui.IsItemHovered(), ImGui.IsItemActive(), ImGui.IsItemActivated(), ImGui.IsWindowFocused(), io, MouseNavigation, window);
                }
                if (cameraMoved) { Viewport3D.UpdateSceneGL(); } //flag to update rendering

            }

            viewportToolstrip.DrawCameraMenu(cursorStartPos, contentRegion);
        }


        public void ChangeSelectedNode(ItemNode node, SelectedObject obj, SubObjType sub, bool fromNodeList)
        {
            bool control = ImGui.IsKeyDown(ImGuiKey.LeftCtrl);

            SceneManager.SelectedTreeView.ChangeSelectedNode(node, obj, sub, control, fromNodeList);
            PropGrid.ClearAllPropertiesSets();
            if (SceneManager.SelectedTreeView.SelectedNodes.Count == 1)
            {
                PropGrid.SetPropertyGridData(node);
            }

            // muda a logica para o Gizmo e o MoveControl.
            MoveGizmoManager.OnSelectionChanged();

            // atualiza orbit caso precisar
            moveCamera.UpdateCameraOrbit();

            Viewport3D.UpdateSceneGL(); //update 3d view
        }

        public void Unload() 
        {
            viewport3D?.Unload();
        }

        private static bool Want_Update_OrbitCamera = false;
        public static void To_Want_Update_OrbitCamera()
        {
            Want_Update_OrbitCamera = true;
        }


        private static bool Want_Update_MoveObjSelection;
        public static void To_Want_Update_MoveObjSelection()
        {
            Want_Update_MoveObjSelection = true;
        }

    }
}
