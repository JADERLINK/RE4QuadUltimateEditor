using Archives.AProject;
using Archives.Others;
using Archives.ZNodes;
using GuiControl.MoveCtrlAndGizmo;
using GuiControl.Utility;
using ImGuiNET;
using MainGui;
using NsCamera;
using Re4QuadLangSRC;
using Re4QuadSRC;
using RE4QuadUltimateEditor;
using Re4QuadUtils;
using System;

namespace GuiControl.Controls;

public class MoveControlPanel
{
    private IntPtr spriteSquareRed = IntPtr.Zero;
    private IntPtr spriteSquareRedLookHorisontal = IntPtr.Zero;
    private IntPtr spriteSquareRedLookVertical = IntPtr.Zero;
    private IntPtr spriteSquareDisable = IntPtr.Zero;
    private IntPtr spriteVerticalRed = IntPtr.Zero;
    private IntPtr spriteVerticalDisable = IntPtr.Zero;
    private IntPtr spriteHorizontalYelow = IntPtr.Zero;
    private IntPtr spriteHorizontalDisable = IntPtr.Zero;

    private float table3width = 240;

    public MoveControlPanel()
    {
        try
        {
            string baseResource = "RE4QuadUltimateEditor.Assets.ImgControl";

            spriteSquareRed = EmbeddedTexture.LoadEmbeddedTexture($"{baseResource}.SquareRed.png");
            spriteSquareRedLookHorisontal = EmbeddedTexture.LoadEmbeddedTexture($"{baseResource}.SquareRedLookHorisontal.png");
            spriteSquareRedLookVertical = EmbeddedTexture.LoadEmbeddedTexture($"{baseResource}.SquareRedLookVertical.png");
            spriteSquareDisable = EmbeddedTexture.LoadEmbeddedTexture($"{baseResource}.SquareDisable.png");
            spriteVerticalRed = EmbeddedTexture.LoadEmbeddedTexture($"{baseResource}.VerticalRed.png");
            spriteVerticalDisable = EmbeddedTexture.LoadEmbeddedTexture($"{baseResource}.VerticalDisable.png");
            spriteHorizontalYelow = EmbeddedTexture.LoadEmbeddedTexture($"{baseResource}.HorizontalYelow.png");
            spriteHorizontalDisable = EmbeddedTexture.LoadEmbeddedTexture($"{baseResource}.HorizontalDisable.png");

            if (spriteSquareRed == IntPtr.Zero
                || spriteSquareRedLookHorisontal == IntPtr.Zero
                || spriteSquareRedLookVertical == IntPtr.Zero
                || spriteSquareDisable == IntPtr.Zero
                || spriteVerticalRed == IntPtr.Zero
                || spriteVerticalDisable == IntPtr.Zero
                || spriteHorizontalYelow == IntPtr.Zero
                || spriteHorizontalDisable == IntPtr.Zero)
            { throw new ApplicationException("Error loading internal textures of ImgControl."); }

            SetTable3width();
        }
        catch (Exception)
        {
            throw;
        }
    }

    public void FreeEmbeddedTexture() 
    {
        EmbeddedTexture.FreeEmbeddedTexture(ref spriteSquareRed);
        EmbeddedTexture.FreeEmbeddedTexture(ref spriteSquareRedLookHorisontal);
        EmbeddedTexture.FreeEmbeddedTexture(ref spriteSquareRedLookVertical);
        EmbeddedTexture.FreeEmbeddedTexture(ref spriteSquareDisable);
        EmbeddedTexture.FreeEmbeddedTexture(ref spriteVerticalRed);
        EmbeddedTexture.FreeEmbeddedTexture(ref spriteVerticalDisable);
        EmbeddedTexture.FreeEmbeddedTexture(ref spriteHorizontalYelow);
        EmbeddedTexture.FreeEmbeddedTexture(ref spriteHorizontalDisable);
    }

    private void SetTable3width()
    {
        MainWindow.ProcessActions.Enqueue(() => {
            var padding = ImGui.GetStyle().FramePadding;
            float fontSize = Globals.FontSize;
            float standarHeight = fontSize + (padding.X * 4) + 20;

            float widthText1 = ImGui.CalcTextSize(LangText.MoveControl_CheckBox_ObjKeepOnGround).X + standarHeight;
            float widthText2 = ImGui.CalcTextSize(LangText.MoveControl_CheckBox_TriggerZoneKeepOnGround).X + standarHeight;
            float widthText3 = ImGui.CalcTextSize(LangText.MoveControl_CheckBox_LockMoveSquareHorizontal).X + standarHeight;
            float widthText4 = ImGui.CalcTextSize(LangText.MoveControl_CheckBox_LockMoveSquareVertical).X + standarHeight;
            float widthText5 = ImGui.CalcTextSize(LangText.MoveControl_CheckBox_MoveRelativeCam).X + standarHeight;
            if (widthText1 > table3width) { table3width = widthText1; }
            if (widthText2 > table3width) { table3width = widthText2; }
            if (widthText3 > table3width) { table3width = widthText3; }
            if (widthText4 > table3width) { table3width = widthText4; }
            if (widthText5 > table3width) { table3width = widthText5; }
        });
    }

    public void Draw(ViewportPanel viewport)
    {
        ObjectNode lastObjNode = SceneManager.SelectedTreeView.LastSelectedNode as ObjectNode;
        var currentOption = MoveGizmoManager.MoveList[(int)MoveGizmoManager.CurrentSelectOptionIndex];

        bool enable = true;

        if (lastObjNode == null
            || currentOption.MoveType == MoveType.Disable
            || currentOption.MoveType == MoveType.NoneOperation)
        {
            ImGui.BeginDisabled();
            enable = false;
        }

        //------------

        bool enableSquare = currentOption.MoveObjFlag.HasAtLeastOneFlagFast(MoveObjFlags._Square_Move_ObjXZ | MoveObjFlags._Square_Move_TriggerZone | MoveObjFlags._Square_Move_AshleyZone | MoveObjFlags.__AllMoveXYZ);
        bool enableVertical = currentOption.MoveObjFlag.HasAtLeastOneFlagFast(MoveObjFlags._Vertical_Move_ObjY | MoveObjFlags._Vertical_Scale_ObjAll | MoveObjFlags._Vertical_Move_TriggerZoneY | MoveObjFlags.__AllMoveXYZ);
        bool enableHorizontal1X = currentOption.MoveObjFlag.HasAtLeastOneFlagFast(MoveObjFlags._Horizontal1_Rotation_ObjX | MoveObjFlags._Horizontal1_Scale_ObjX | MoveObjFlags._Horizontal1_ChangeTriggerZoneHeight | MoveObjFlags._Horizontal1_CAM_Zone_Height);
        bool enableHorizontal2Y = currentOption.MoveObjFlag.HasAtLeastOneFlagFast(MoveObjFlags._Horizontal2_Rotation_ObjY | MoveObjFlags._Horizontal2_Scale_ObjY | MoveObjFlags._Horizontal2_Rotation_TriggerZoneY | MoveObjFlags._Horizontal2_Rotation_AshleyZoneY | MoveObjFlags._Horizontal2_WallScaleNarrowSide);
        bool enableHorizontal3Z = currentOption.MoveObjFlag.HasAtLeastOneFlagFast(MoveObjFlags._Horizontal3_Rotation_ObjZ | MoveObjFlags._Horizontal3_Scale_ObjZ | MoveObjFlags._Horizontal3_TriggerZoneScaleAll | MoveObjFlags._Horizontal3_AshleyZoneScaleAll | MoveObjFlags._Horizontal3_WallScaleFront | MoveObjFlags._Horizontal3_CAM_Zone_Scale_Sides);

        //-------------

        const float controlsHeight = 112;

        //SQUARE SLIDER
        SysVector2 size = new SysVector2(controlsHeight, controlsHeight);
        ImGui.BeginChild("MoveControl_Box", size);
        ImGui.InvisibleButton("MoveControl_Drag", size, ImGuiButtonFlags.MouseButtonLeft | ImGuiButtonFlags.MouseButtonRight);

        if (ImGui.IsItemActive() && enableSquare && enable)
        {
            if (ImGui.IsMouseDown(ImGuiMouseButton.Left))
            {
                MoveObjCtrl.DragSquare = ImGui.GetIO().MouseDelta;
            }
            else //right
            {
                MoveObjCtrl.DragSquare = -ImGui.GetIO().MouseDelta;
            }
        }
        else
        {
            MoveObjCtrl.DragSquare = SysVector2.Zero;
        }

        SysVector2 min = ImGui.GetItemRectMin();
        SysVector2 max = ImGui.GetItemRectMax();

        if (enable && MoveObjCtrl.MoveSquareLockHorizontal && enableSquare)
        {
            ImGui.GetWindowDrawList().AddImage(spriteSquareRedLookHorisontal, min, max);
        }
        else if (enable && MoveObjCtrl.MoveSquareLockVertical && enableSquare)
        {
            ImGui.GetWindowDrawList().AddImage(spriteSquareRedLookVertical, min, max);
        }
        else if (enable && enableSquare)
        {
            ImGui.GetWindowDrawList().AddImage(spriteSquareRed, min, max);
        }
        else 
        {
            ImGui.GetWindowDrawList().AddImage(spriteSquareDisable, min, max);
        }


        //debug text
        if (Program.DEV_MODE)
        {
#pragma warning disable CS0162
            ImGui.GetWindowDrawList().AddText(min + new SysVector2(4, 20) , 0xFFFF0000, (new TinyUtf16() + "X:" + (MoveObjCtrl.DragSquare.X, "0.0")).Text);
            ImGui.GetWindowDrawList().AddText(min + new SysVector2(4, 20 + UtilityFont.FontSize) , 0xFFFF0000, (new TinyUtf16() + "Y:" + (MoveObjCtrl.DragSquare.Y, "0.0")).Text);
#pragma warning restore CS0162
        }

        ImGui.EndChild();

        ImGui.SameLine();
        ImGui.SetCursorPosX(ImGui.GetCursorPosX() - ImGui.GetStyle().ItemSpacing.X + 6);

        //VERTICAL SLIDER
        SysVector2 vSize = new SysVector2(22, controlsHeight);
        ImGui.BeginChild("MoveControl_Vertical", vSize);
        ImGui.InvisibleButton("MoveControl_VerticalDrag", vSize, ImGuiButtonFlags.MouseButtonLeft | ImGuiButtonFlags.MouseButtonRight);

        if (ImGui.IsItemActive() && enableVertical && enable)
        {
            if (ImGui.IsMouseDown(ImGuiMouseButton.Left))
            {
                MoveObjCtrl.DragDeltaVertical = ImGui.GetIO().MouseDelta.Y;
            }
            else //right
            {
                MoveObjCtrl.DragDeltaVertical = -ImGui.GetIO().MouseDelta.Y;
            }
        }
        else
        {
            MoveObjCtrl.DragDeltaVertical = 0f;
        }

        SysVector2 vMin = ImGui.GetItemRectMin();
        SysVector2 vMax = ImGui.GetItemRectMax();

        if (enable && enableVertical)
        {
            ImGui.GetWindowDrawList().AddImage(spriteVerticalRed, vMin, vMax);
        }
        else 
        {
            ImGui.GetWindowDrawList().AddImage(spriteVerticalDisable, vMin, vMax);
        }

        //debug text
        if (Program.DEV_MODE)
        {
#pragma warning disable CS0162
            ImGui.GetWindowDrawList().AddText(vMin + new SysVector2(4, 20), 0xFFFF0000, (new TinyUtf16() + (MoveObjCtrl.DragDeltaVertical, "0")).Text);
#pragma warning restore CS0162
        }


        ImGui.EndChild();

        ImGui.SameLine();
        ImGui.SetCursorPosX(ImGui.GetCursorPosX() - ImGui.GetStyle().ItemSpacing.X + 6);

        //table2
        const float panelHeight = controlsHeight;
        SysVector2 rotPanelSize = new SysVector2(135, panelHeight);
        ImGui.BeginChild("MoveControl_Table2", rotPanelSize);

        //ROTATION SLIDERS
        SysVector2 sliderSize = new SysVector2(rotPanelSize.X, 22);
        DrawRotSlider("X", ref MoveObjCtrl.DragHorizontal1X, sliderSize, enable && enableHorizontal1X);
        ImGui.SetCursorPosY(ImGui.GetCursorPosY() - ImGui.GetStyle().ItemSpacing.Y + 6);
        DrawRotSlider("Y", ref MoveObjCtrl.DragHorizontal2Y, sliderSize, enable && enableHorizontal2Y);
        ImGui.SetCursorPosY(ImGui.GetCursorPosY() - ImGui.GetStyle().ItemSpacing.Y + 6);
        DrawRotSlider("Z", ref MoveObjCtrl.DragHorizontal3Z, sliderSize, enable && enableHorizontal3Z);
        ImGui.SetCursorPosY(ImGui.GetCursorPosY() - ImGui.GetStyle().ItemSpacing.Y + 6);

        //DROP TO GROUND
        if (ImGui.Button(LangText.MoveControl_Button_DropToGround, new SysVector2(135, 28)))
        {
            MoveObjCtrl.DropToGround();
            viewport.MoveCamera().UpdateCameraOrbit();
            Viewport3D.UpdateSceneGL();
        }
        ImGui.EndChild();

        ImGui.SameLine();
        ImGui.SetCursorPosX(ImGui.GetCursorPosX() - ImGui.GetStyle().ItemSpacing.X + 6);

        SysVector2 table3Size = new SysVector2(table3width, controlsHeight);
        ImGui.BeginChild("MoveControl_Table3", table3Size, ImGuiChildFlags.Borders);

        //MOVE SPEED
        ImGui.AlignTextToFramePadding();
        ImGui.Text(LangText.MoveControl_Text_Speed);
        ImGui.SameLine();
        ImGui.SetNextItemWidth(-1);
        if (ImGui.SliderFloat("##MoveSpeed", ref MoveObjCtrl.MoveSpeedMultiplier, 1f, 500f, "%.4g"))
        {
            if (MoveObjCtrl.MoveSpeedMultiplier < 0.0001f)
            {
                MoveObjCtrl.MoveSpeedMultiplier = 0.0001f;
            }
            else if (MoveObjCtrl.MoveSpeedMultiplier > 10_000f)
            {
                MoveObjCtrl.MoveSpeedMultiplier = 10_000f;
            }
        }

        //CHECKBOXES
        if (ImGui.Checkbox(LangText.MoveControl_CheckBox_LockMoveSquareHorizontal, ref MoveObjCtrl.MoveSquareLockHorizontal))
        {
            MoveObjCtrl.MoveSquareLockVertical = false;
        }
        if (ImGui.Checkbox(LangText.MoveControl_CheckBox_LockMoveSquareVertical, ref MoveObjCtrl.MoveSquareLockVertical))
        {
            MoveObjCtrl.MoveSquareLockHorizontal = false;
        }
        ImGui.Checkbox(LangText.MoveControl_CheckBox_MoveRelativeCam, ref MoveObjCtrl.MoveRelativeToCamera);
        ImGui.Checkbox(LangText.MoveControl_CheckBox_ObjKeepOnGround, ref MoveObjCtrl.ObjKeepOnGround);
        ImGui.Checkbox(LangText.MoveControl_CheckBox_TriggerZoneKeepOnGround, ref MoveObjCtrl.TriggerZoneKeepOnGround);

        ImGui.EndChild();

        ImGui.SameLine();

        SysVector2 table4Size = new SysVector2(-1, -1);
        ImGui.BeginChild("MoveControl_Credits", table4Size, ImGuiChildFlags.None, ImGuiWindowFlags.NoScrollbar | ImGuiWindowFlags.NoScrollWithMouse);

        SysVector2 cursorPos = ImGui.GetCursorPos();
        float Xpadding = cursorPos.X + 10;
        float Ypadding = cursorPos.Y + ((controlsHeight - (UtilityFont.FontSize * 5)) / 4);
        if (Ypadding < cursorPos.Y)
        {
            Ypadding = cursorPos.Y;
        }
        ImGui.SetCursorPosY(Ypadding);

        ImGui.SetCursorPosX(Xpadding);
        ImGui.TextDisabled(Credits.Advertisement_Re4Quad_Version);
        ImGui.SetCursorPosX(Xpadding);
        ImGui.TextDisabled(Credits.Advertisement_Tool_Created_By);
        ImGui.SetCursorPosX(Xpadding);
        ImGui.TextDisabled(Credits.Advertisement_Subscribe_channel);
        ImGui.SetCursorPosX(Xpadding);
        ImGui.TextDisabled(Credits.Advertisement_Youtube_JADERLINK);
        ImGui.SetCursorPosX(Xpadding);
        ImGui.TextDisabled(Credits.Advertisement_Donate);

        ImGui.EndChild();

        if (lastObjNode != null){

            Camera camera = viewport.MoveCamera().GetCamera;
            MoveObjCtrl.ApplyTransformLogic(camera);
        }

        if (MoveObjCtrl.IsMoving){ //update rendering
            viewport.MoveCamera().UpdateCameraOrbit();
            Viewport3D.UpdateSceneGL();
        }

        if (enable == false)
        {
            ImGui.EndDisabled();
        }
    }


    private void DrawRotSlider(string id, ref float output, SysVector2 size, bool enable)
    {
        ImGui.BeginChild(id, size);
        var str_id = (new TinyUtf16() + "MoveControl_DragRot" + id).Text;
        ImGui.InvisibleButton(str_id, size, ImGuiButtonFlags.MouseButtonLeft | ImGuiButtonFlags.MouseButtonRight);

        if (ImGui.IsItemActive() && enable)
        {
            if (ImGui.IsMouseDown(ImGuiMouseButton.Left))
            {
                output = ImGui.GetIO().MouseDelta.X;
            }
            else //right
            {
                output = -ImGui.GetIO().MouseDelta.X;
            }
        }
        else
        {
            output = 0f;
        }

        SysVector2 min = ImGui.GetItemRectMin();
        SysVector2 max = ImGui.GetItemRectMax();

        if (enable)
        {
            ImGui.GetWindowDrawList().AddImage(spriteHorizontalYelow, min, max);
        }
        else
        {
            ImGui.GetWindowDrawList().AddImage(spriteHorizontalDisable, min, max);
        }


        //debug text
        if (Program.DEV_MODE)
        {
#pragma warning disable CS0162
            ImGui.GetWindowDrawList().AddText(min + new SysVector2(20, 2), 0xFFFF0000, (new TinyUtf16() + id + " " + (output, "0.0")).Text);
#pragma warning restore CS0162
        }

        ImGui.EndChild();
    }

}
