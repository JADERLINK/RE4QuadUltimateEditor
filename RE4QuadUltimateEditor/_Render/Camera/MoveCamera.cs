using Archives.AProject;
using Archives.ZNodes;
using GuiControl;
using GuiControl.Controls;
using ImGuiNET;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using Re4QuadSRC;

namespace NsCamera
{
    public class MoveCamera
    {
        public Camera GetCamera { get => camera; }
        private readonly Camera camera;
        
        public OtkMatrix4 camMtx;

        public MoveCamera()
        {
            camera = new Camera
            {
                getSelectedObjectNode = GetSelectedObject,
                getSelectedSubObjType = GetSelectedSubObjType,
            };
            UpdateCameraMatrix();
        }

        private byte GetSelectedSubObjType()
        {
            return (byte)(SceneManager.SelectedTreeView.LastSelectedSubObjType ?? 0x00);
        }

        private IObjectNode GetSelectedObject() 
        {
            return SceneManager.SelectedTreeView.LastSelectedNode as ObjectNode;
        }

        public void UpdateCameraOrbit() 
        {
            if (camera.IsOrbitCamera())
            {
                camera.UpdateCameraOrbitOnChangeValue();
                UpdateCameraMatrix();
                Viewport3D.UpdateSceneGL();
            }
        }

        public void UpdateCameraMatrix() 
        {
            camMtx = camera.GetViewMatrix();
        }

        private bool _wasUsingCtrl = false;
        private bool _wasUsingAlt = false;

        public void ResetMouseStuff(NativeWindow window)
        {
            if (window != null)
            {
                camera.resetMouseStuff(window.MousePosition.X, window.MousePosition.Y);
            }
            else 
            {
                camera.resetMouseStuff();
            }
        }

        public bool OnUpdateMoveCamera(FrameEventArgs args, bool isContentHovered, bool isContentActive, bool isContentActivated, bool isViewportFocused, ImGuiIOPtr io, bool MouseNavigation, NativeWindow window){
            float deltaTime = (float)args.Time;
            bool sceneUpdated = false;

            // correção de bug ao presionar Ctrl/Alt muda posição da camera
            bool isUsingNowCtrl = io.KeyCtrl;
            bool isUsingNowAlt = io.KeyAlt;
            if ( (!_wasUsingCtrl && isUsingNowCtrl)
              || (_wasUsingCtrl && !isUsingNowCtrl)
              || (!_wasUsingAlt && isUsingNowAlt)
              || (_wasUsingAlt && !isUsingNowAlt)
              )
            {
                ResetMouseStuff(window);
            }

            _wasUsingCtrl = isUsingNowCtrl;
            _wasUsingAlt = isUsingNowAlt;
            //-----------

            //zoom
            if (isContentHovered && io.MouseWheel != 0)
            {
                int zoomDelta = (int)io.MouseWheel;
                ResetMouseStuff(window);
                camera.updateCameraMatrixWithScrollWheel(zoomDelta * 30, io.KeyCtrl, io.KeyAlt);
                sceneUpdated = true;
            }

            if (isContentActivated){
                ResetMouseStuff(window);
            }

            //dragging
            if (isContentActive && MouseNavigation && window != null)
            {
                camera.updateCameraOffsetMatrixWithMouse(io.KeyCtrl, window.MousePosition.X, window.MousePosition.Y, io.KeyAlt);
                sceneUpdated = true;
            }

            //release drag
            if (isContentHovered && ImGui.IsMouseReleased(EditorInput.MouseNavigation)){
                ResetMouseStuff(window);
            }

            if (isViewportFocused && !io.KeyCtrl && camera.CamMode == Camera.CameraMode.FLY)
            {
                if (ImGui.IsKeyDown(Globals.MoveForward)) { //ImGuiKey.W
                    camera.updateCameraToFront(deltaTime);
                    sceneUpdated = true; 
                }
                if (ImGui.IsKeyDown(Globals.MoveBackwards)) { //ImGuiKey.S
                    camera.updateCameraToBack(deltaTime);
                    sceneUpdated = true; 
                }
                if (ImGui.IsKeyDown(Globals.MoveLeft)) { //ImGuiKey.A
                    camera.updateCameraToLeft(deltaTime);
                    sceneUpdated = true;
                }
                if (ImGui.IsKeyDown(Globals.MoveRight)) { //ImGuiKey.D
                    camera.updateCameraToRight(deltaTime);
                    sceneUpdated = true;
                }
                if (ImGui.IsKeyDown(Globals.MoveUp)) { // ImGuiKey.Space
                    camera.updateCameraToUp(deltaTime);
                    sceneUpdated = true;
                }
                if (ImGui.IsKeyDown(Globals.MoveDown)) { // ImGuiKey.LeftShift
                    camera.updateCameraToDown(deltaTime);
                    sceneUpdated = true;
                }
            }

            if (sceneUpdated){
                UpdateCameraMatrix();
                return true;
            }

            return false;
        }

        public void ResetCamera()
        {
            camera.ResetCameraToZero();
            UpdateCameraMatrix();
        }

        public void ResetAndMoveCameraToSelectedObj() 
        {
            camera.ResetAndMoveCameraToSelectedObj();
            UpdateCameraMatrix();
        }
    }
}
