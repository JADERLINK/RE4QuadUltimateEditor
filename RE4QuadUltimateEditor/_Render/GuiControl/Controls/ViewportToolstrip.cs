using Archives.AProject;
using Archives.Others;
using GuiControl.MoveCtrlAndGizmo;
using GuiControl.Utility;
using ImGuiNET;
using ImGuizmoNET;
using NsCamera;
using Re4QuadLangSRC;
using Re4QuadSRC;
using Re4QuadUtils;
using System;
using System.Runtime.CompilerServices;

namespace GuiControl.Controls
{
    public class ViewportToolstrip
    {
        public static Action MoveCameraToSelectedObj_Action = null;

        public readonly int Height;
        private readonly MoveCamera moveCamera;
        private readonly Viewport3D viewport3D;
        public ViewportToolstrip(MoveCamera moveCamera, Viewport3D viewport3D)
        {
            this.moveCamera = moveCamera;
            this.viewport3D = viewport3D;

            var padding = ImGui.GetStyle().FramePadding;
            float fontSize = Globals.FontSize;
            float standarHeight = fontSize + (padding.Y * 2);
            Height = (int)standarHeight;

            comboBoxCameraMode = new string[8];
            comboBoxCameraMode[0] = LangText.CameraMode_Fly;
            comboBoxCameraMode[1] = LangText.CameraMode_Orbit;
            comboBoxCameraMode[2] = LangText.CameraMode_Top;
            comboBoxCameraMode[3] = LangText.CameraMode_Bottom;
            comboBoxCameraMode[4] = LangText.CameraMode_Left;
            comboBoxCameraMode[5] = LangText.CameraMode_Right;
            comboBoxCameraMode[6] = LangText.CameraMode_Front;
            comboBoxCameraMode[7] = LangText.CameraMode_Back;

            MoveCameraToSelectedObj_Action = () => {
                comboBoxCameraModeSelectedIndex = 0;
                moveCamera.ResetAndMoveCameraToSelectedObj();
                Viewport3D.UpdateSceneGL();
            };
        }


        private float lastLeftChildWidth = 5000;

        public unsafe void Draw(SysVector2 _cursorStartPos, SysVector2 _contentRegion)
        {
            ImGui.SetCursorPos(_cursorStartPos);
            ImGui.BeginChild("##ViewportToolstrip", new SysVector2(-1, Height), ImGuiChildFlags.None, ImGuiWindowFlags.NoBackground
             | ImGuiWindowFlags.NoScrollbar | ImGuiWindowFlags.NoScrollWithMouse | ImGuiWindowFlags.NoResize | ImGuiWindowFlags.NoSavedSettings);

            DefineCameraMenuButtonFullTex();
            SysVector2 widthText = GetCalcTextSizeFromSharedText();

            if (lastLeftChildWidth + widthText.X > _contentRegion.X)
            {
                DefineCameraMenuButtonTinyText();
                widthText = GetCalcTextSizeFromSharedText();
                if (lastLeftChildWidth + widthText.X > _contentRegion.X)
                {
                    lastLeftChildWidth = _contentRegion.X - widthText.X -13;
                    if (lastLeftChildWidth < 1)
                    {
                        lastLeftChildWidth = 1;
                    }
                }
            }

            ImGui.SetCursorPos(SysVector2.Zero);
            float rightPosX = CalcRightButtonPosX(_contentRegion, widthText);
            RenderCameraMenuButton(rightPosX);

            ImGui.SetCursorPos(SysVector2.Zero);
            ImGui.BeginChild("##LeftElementsGroup", new SysVector2(lastLeftChildWidth, Height), ImGuiChildFlags.None, ImGuiWindowFlags.NoBackground
              | ImGuiWindowFlags.NoScrollbar | ImGuiWindowFlags.NoScrollWithMouse | ImGuiWindowFlags.NoResize | ImGuiWindowFlags.NoSavedSettings);
            RenderGizmoMenu();
            ImGui.EndChild();

            ImGui.EndChild();
        }

        private unsafe void RenderGizmoMenu() 
        {
            ImGui.SetCursorPos(SysVector2.Zero);

            if (SceneManager.SelectedTreeView.LastSelectedNode == null)
            {
                ImGui.AlignTextToFramePadding();
                ImGui.TextDisabled(LangText.Text_ViewportToolstrip_No_selection);
            }
            else
            {
                var current = MoveGizmoManager.MoveList[(int)MoveGizmoManager.CurrentSelectOptionIndex];

                //operation dropdown
                ImGui.SetNextItemWidth(43f * UtilityFont.AverageFontWidth);
                ImGui.PushStyleColor(ImGuiCol.FrameBg, Unsafe.Read<SysVector4>(ImGui.GetStyleColorVec4(ImGuiCol.ChildBg)));
                ImGui.PushStyleVar(ImGuiStyleVar.FrameBorderSize, 0f);
                if (ImGui.BeginCombo("##Gizmo", current.Label, ImGuiComboFlags.HeightLargest))
                {
                    for (int i = 0; i < (int)MoveType.Count; i++)
                    {
                        if (MoveGizmoManager.IsEnableOptionList[i] == false) { continue; }

                        ImGui.PushID(i);

                        bool isSelected = ((int)MoveGizmoManager.CurrentSelectOptionIndex == i);
                        if (ImGui.Selectable(MoveGizmoManager.MoveList[i].Label, isSelected))
                        {
                            MoveGizmoManager.CurrentSelectOptionIndex = (MoveType)i;
                            var newCurrent = MoveGizmoManager.MoveList[i];
                            if (newCurrent.GizmoTargets.Length == 0)
                            {
                                MoveGizmoManager.CurrentSelectGizmoTargetIndex = 0;
                                MoveGizmoManager.CurrentSelectOPERATION = 0;
                                MoveGizmoManager.CurrentSelectMODE = 0;
                            }
                            else
                            {
                                MoveGizmoManager.CurrentSelectGizmoTargetIndex = 0;
                                MoveGizmoManager.CurrentSelectOPERATION = newCurrent.GizmoTargets[0].Operations;
                                if (newCurrent.GizmoTargets[0].HasDualGismoMODE == false)
                                {
                                    MoveGizmoManager.CurrentSelectMODE = newCurrent.GizmoTargets[0].FirstMODE;
                                }

                                MoveGizmoManager.ChangeSelectedSubObjOnChangeOptionInViewportToolstrip((MoveType)i);
                            }
                        }

                        ImGui.PopID();

                        if (isSelected) { ImGui.SetItemDefaultFocus(); }

                    }
                    ImGui.EndCombo();
                }
                ImGui.PopStyleVar();
                ImGui.PopStyleColor();

                current = MoveGizmoManager.MoveList[(int)MoveGizmoManager.CurrentSelectOptionIndex];

                //orientation selection
                if (current.GizmoTargets.Length > 1)
                {
                    ImGui.PushStyleVar(ImGuiStyleVar.FrameBorderSize, 0f);

                    for (int i = 0; i < current.GizmoTargets.Length; i++)
                    {
                        SysVector4 buttonBackColor = SysVector4.Zero;

                        if (MoveGizmoManager.CurrentSelectGizmoTargetIndex == i)
                        {
                            buttonBackColor = Unsafe.Read<SysVector4>(ImGui.GetStyleColorVec4(ImGuiCol.Button));
                        }

                        ImGui.PushStyleColor(ImGuiCol.Button, buttonBackColor);
                        ImGui.SameLine();
                        if (ImGui.Button(current.GizmoTargets[i].ButtonLabel))
                        {
                            MoveGizmoManager.CurrentSelectGizmoTargetIndex = i;
                            MoveGizmoManager.CurrentSelectOPERATION = current.GizmoTargets[i].Operations;
                            if (current.GizmoTargets[i].HasDualGismoMODE == false)
                            {
                                MoveGizmoManager.CurrentSelectMODE = current.GizmoTargets[i].FirstMODE;
                            }
                        }
                        ImGui.PopStyleColor();
                    }

                    if (current.GizmoTargets[MoveGizmoManager.CurrentSelectGizmoTargetIndex].HasDualGismoMODE)
                    {
                        ImGui.SameLine();
                        ImGui.AlignTextToFramePadding();
                        ImGui.TextDisabled("|");

                        SysVector4 buttonBackColor = SysVector4.Zero;

                        if (MoveGizmoManager.CurrentSelectMODE == MODE.WORLD)
                        {
                            buttonBackColor = Unsafe.Read<SysVector4>(ImGui.GetStyleColorVec4(ImGuiCol.Button));
                        }

                        ImGui.SameLine();
                        ImGui.PushStyleColor(ImGuiCol.Button, buttonBackColor);
                        if (ImGui.Button("WORLD"))
                        {
                            MoveGizmoManager.CurrentSelectMODE = MODE.WORLD;
                        }
                        ImGui.PopStyleColor();

                        buttonBackColor = SysVector4.Zero;

                        if (MoveGizmoManager.CurrentSelectMODE == MODE.LOCAL)
                        {
                            buttonBackColor = Unsafe.Read<SysVector4>(ImGui.GetStyleColorVec4(ImGuiCol.Button));
                        }

                        ImGui.SameLine();
                        ImGui.PushStyleColor(ImGuiCol.Button, buttonBackColor);
                        if (ImGui.Button("LOCAL"))
                        {
                            MoveGizmoManager.CurrentSelectMODE = MODE.LOCAL;
                        }
                        ImGui.PopStyleColor();
                    }

                    ImGui.PopStyleVar();
                }
            }
            ImGui.SameLine();

            lastLeftChildWidth = ImGui.GetCursorPosX();
        }


        private unsafe void DefineCameraMenuButtonFullTex()
        {
            Utf8Helper.Shared.Clear();
            Utf8Helper.Shared
                .WriteText(LangText.Text_ViewportToolstrip_Camera_Mode)
                .WriteText(": "u8)
                .WriteText(comboBoxCameraMode[comboBoxCameraModeSelectedIndex])
                .WriteText(" | "u8)
                .WriteText(LangText.Text_ViewportToolstrip_Speed)
                .WriteText(": "u8)
                .WriteFloatF0(moveCamera.GetCamera.CamSpeedMultiplier * 100)
                .WriteText("% "u8)
                .WriteText(LangText.Text_ViewportToolstrip_CAMERA_MENU);
        }

        private unsafe void DefineCameraMenuButtonTinyText()
        {
            Utf8Helper.Shared.Clear();
            Utf8Helper.Shared.WriteText(LangText.Text_ViewportToolstrip_CAMERA_MENU);
        }

        private unsafe SysVector2 GetCalcTextSizeFromSharedText()
        {
            SysVector2 widthText = new SysVector2();
            ImGuiNative.igCalcTextSize(&widthText, Utf8Helper.Shared.GetPtr(), Utf8Helper.Shared.GetEndPtr(), 0, -1f);
            return widthText;
        }

        private unsafe float CalcRightButtonPosX(SysVector2 _contentRegion, SysVector2 widthText) 
        {
            return (_contentRegion.X - widthText.X - 13);
        }

        private unsafe void RenderCameraMenuButton(float posX)
        {
            ImGui.SameLine();
            ImGui.SetCursorPosX(posX);

            ImGui.PushStyleVar(ImGuiStyleVar.FrameBorderSize, 0f);
            ImGui.PushStyleColor(ImGuiCol.Button, SysVector4.Zero);

            if (ImGuiNative.igButton(Utf8Helper.Shared.GetPtr(), new SysVector2()) != 0)
            {
                openCameraMenu = !openCameraMenu;
            }

            ImGui.PopStyleColor();
            ImGui.PopStyleVar();
        }





        private bool openCameraMenu = false;

        private int comboBoxCameraModeSelectedIndex = 0;

        private readonly string[] comboBoxCameraMode = null;

        private static float CameraMenuLastHeight = 1;

        public void DrawCameraMenu(SysVector2 _cursorStartPos, SysVector2 _contentRegion)
        {
            if (openCameraMenu)
            {
                float AllHeight = CameraMenuLastHeight;
                if (_contentRegion.Y - Height < AllHeight)
                {
                    AllHeight = _contentRegion.Y - Height;
                }
                if (_contentRegion.Y - Height < 30)
                {
                    AllHeight = 30;
                }

    
                float width = 41f * UtilityFont.AverageFontWidth;

                SysVector2 _newCursor = new SysVector2(_contentRegion.X - width - 5, _cursorStartPos.Y + Height);
                ImGui.SetCursorPos(_newCursor);

                ImGui.PushStyleColor(ImGuiCol.ChildBg, ImGui.GetStyle().Colors[(int)ImGuiCol.WindowBg]);
                ImGui.BeginChild("##ViewportToolstripCameraMenu", new SysVector2(width, AllHeight), ImGuiChildFlags.Borders, ImGuiWindowFlags.None);
                ImGui.PopStyleColor();

                ImGui.SetCursorPosX(ImGui.GetCursorPosX() + 6);
                ImGui.TextWrapped(LangText.CameraMenu_Text_CameraSpeed);
                ImGui.SetNextItemWidth(-1);
                float MoveSpeed = moveCamera.GetCamera.CamSpeedMultiplier * 100;
                if (ImGui.SliderFloat("##MoveSpeed", ref MoveSpeed, 1f, 500f, "%.4g"))
                {
                    MoveSpeed = Math.Clamp(MoveSpeed, 0.0001f, 10_000f);
                    moveCamera.GetCamera.CamSpeedMultiplier = MoveSpeed / 100;
                }

                ImGui.SetCursorPosX(ImGui.GetCursorPosX() + 6);
                ImGui.TextWrapped(LangText.CameraMenu_Text_MouseSensitivity);
                ImGui.SetNextItemWidth(-1);
                float MouseSensitivity = moveCamera.GetCamera.MouseSensitivityMultiplier * 100;
                if (ImGui.SliderFloat("##MouseSensitivity", ref MouseSensitivity, 1f, 500f, "%.4g"))
                {
                    MouseSensitivity = Math.Clamp(MouseSensitivity, 0.0001f, 10_000f);
                    moveCamera.GetCamera.MouseSensitivityMultiplier = MouseSensitivity / 100;
                }


                ImGui.SetCursorPosX(ImGui.GetCursorPosX() + 6);
                ImGui.TextWrapped(LangText.CameraMenu_Text_FOV);
                ImGui.SetNextItemWidth(-1);
                float FOV = viewport3D.FOV;
                if (ImGui.SliderFloat("##FOV", ref FOV, 1.0f, 150.0f, "%.4g"))
                {
                    viewport3D.FOV = Math.Clamp(FOV, 1.0f, 150.0f);
                    viewport3D.RecalculateProjectionMatrixOnChagedFov();
                    Viewport3D.UpdateSceneGL();
                }

                ImGui.SetCursorPosX(ImGui.GetCursorPosX() + 6);
                ImGui.TextWrapped(LangText.CameraMenu_Text_CameraMode);
                ImGui.SetNextItemWidth(-1);
                if (ImGui.BeginCombo("##comboBoxCameraMode", comboBoxCameraMode[comboBoxCameraModeSelectedIndex].ToString()))
                {
                    for (int n = 0; n < comboBoxCameraMode.Length; n++)
                    {
                        bool IsSelected = (comboBoxCameraModeSelectedIndex == n);

                        // Renderiza cada item da lista
                        if (ImGui.Selectable(comboBoxCameraMode[n].ToString(), IsSelected))
                        {
                            comboBoxCameraModeSelectedIndex = n;

                            switch (comboBoxCameraModeSelectedIndex)
                            {
                                case 0: // Fly
                                    moveCamera.GetCamera.SetToFlyMode();
                                    break;
                                case 1: // Orbit
                                    moveCamera.GetCamera.SetToOrbitMode();
                                    break;
                                case 2: // Top
                                    moveCamera.GetCamera.SetCameraMode_LookDirection(Camera.LookDirection.TOP);
                                    break;
                                case 3: // Bottom
                                    moveCamera.GetCamera.SetCameraMode_LookDirection(Camera.LookDirection.BOTTOM);
                                    break;
                                case 4: // Left
                                    moveCamera.GetCamera.SetCameraMode_LookDirection(Camera.LookDirection.LEFT);
                                    break;
                                case 5: // Right
                                    moveCamera.GetCamera.SetCameraMode_LookDirection(Camera.LookDirection.RIGHT);
                                    break;
                                case 6: // Front
                                    moveCamera.GetCamera.SetCameraMode_LookDirection(Camera.LookDirection.FRONT);
                                    break;
                                case 7: // Back
                                    moveCamera.GetCamera.SetCameraMode_LookDirection(Camera.LookDirection.BACK);
                                    break;
                            }

                            moveCamera.UpdateCameraMatrix();
                            Viewport3D.UpdateSceneGL();
                        }

                        // Define o foco inicial no item selecionado quando abrir o combo
                        if (IsSelected)
                        {
                            ImGui.SetItemDefaultFocus();
                        }
                    }
                    ImGui.EndCombo(); // Sempre feche o BeginCombo
                }

                ImGui.BeginDisabled(comboBoxCameraModeSelectedIndex == 1); // Orbit não pode editar posição

                ImGui.SetCursorPosX(ImGui.GetCursorPosX() + 6);
                ImGui.TextWrapped(LangText.CameraMenu_Text_CameraPosition);
                SysVector3 camPos = moveCamera.GetCamera.Position.Convert();
                ImGui.SetNextItemWidth(-1);
                if (ImGui.InputFloat3("##CamPos", ref camPos, "%.6g", ImGuiInputTextFlags.CharsScientific))
                {
                    moveCamera.GetCamera.Position = camPos.Convert();
                    moveCamera.GetCamera.resetMouseStuff();
                    moveCamera.UpdateCameraMatrix();
                    Viewport3D.UpdateSceneGL();
                }

                ImGui.EndDisabled();

                ImGui.BeginDisabled(comboBoxCameraModeSelectedIndex > 0); // somente FLY pode editar

                ImGui.SetCursorPosX(ImGui.GetCursorPosX() + 6);
                ImGui.TextWrapped(LangText.CameraMenu_Text_CameraYawPitch);
                ImGui.SetNextItemWidth(-1);
                SysVector2 camYawPitch = new SysVector2(moveCamera.GetCamera.YawDegrees, moveCamera.GetCamera.PitchDegrees);
                if (ImGui.InputFloat2("##CamYawPitch", ref camYawPitch, "%.6g", ImGuiInputTextFlags.CharsScientific))
                {
                    camYawPitch.X = Math.Clamp(camYawPitch.X, -3000, 3000);
                    moveCamera.GetCamera.YawDegrees = camYawPitch.X;
                    moveCamera.GetCamera.PitchDegrees = camYawPitch.Y;
                    moveCamera.UpdateCameraMatrix();
                    moveCamera.GetCamera.resetMouseStuff();
                    Viewport3D.UpdateSceneGL();
                }

                ImGui.EndDisabled();

                if (ImGui.Button(LangText.CameraMenu_Text_ResetCamera, new SysVector2(width, 0)))
                {
                    comboBoxCameraModeSelectedIndex = 0;
                    moveCamera.ResetCamera();
                    Viewport3D.UpdateSceneGL();
                }

                if (ImGui.Button(LangText.CameraMenu_Text_Grid, new SysVector2(width, 0)))
                {
                    Globals.CamGridEnable = !Globals.CamGridEnable;
                    Viewport3D.UpdateSceneGL();
                }

                ImGui.SetNextItemWidth(-1);
                if (ImGui.InputInt("##GridValue", ref Globals.CamGridvalue, 1, 10, ImGuiInputTextFlags.CharsDecimal))
                {
                    Globals.CamGridvalue = Math.Clamp(Globals.CamGridvalue, 1, 999);
                    Viewport3D.UpdateSceneGL();
                }

                CameraMenuLastHeight = ImGui.GetCursorPos().Y;

                //fim do BeginChild
                ImGui.EndChild();
            }

        }

    }
}
