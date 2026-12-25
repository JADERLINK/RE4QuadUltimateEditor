using Archives.AProject;
using GuiControl.Controls;
using ImGuiNET;
using ImGuizmoNET;
using Re4QuadUtils;

namespace GuiControl.MoveCtrlAndGizmo
{
    public static class Gizmo
    {
        public static void RenderGizmo(OtkMatrix4 view, OtkMatrix4 proj, float x, float y, float width, float height)
        {
            var currentOption = MoveGizmoManager.MoveList[(int)MoveGizmoManager.CurrentSelectOptionIndex];

            if (currentOption.MoveType == MoveType.Disable
             || currentOption.MoveType == MoveType.NoneOperation
             || SceneManager.SelectedTreeView.LastSelectedNode == null)
            {
                return;
            }

            ImGuizmo.BeginFrame();
            ImGuizmo.SetDrawlist(ImGui.GetWindowDrawList());
            ImGuizmo.SetRect(x, y, width, height);

            OtkMatrix4 GizmoMatrix4 = MoveObjCtrl.GetMatrix(currentOption);
            OtkMatrix4 oldObjectMatrix = GizmoMatrix4;

            var currentOPERATION = MoveGizmoManager.CurrentSelectOPERATION;

            // informação sobre essa correção:
            // se no gizmo tiver escale e rotação junto, ele vai sempre se comportar com MODE.LOCAL mesmo estando em MODE.WORLD
            if (currentOption.GizmoTargets[MoveGizmoManager.CurrentSelectGizmoTargetIndex].HasDualGismoMODE
                && MoveGizmoManager.CurrentSelectMODE == MODE.WORLD
                && currentOPERATION.HasAtLeastOneFlagFast(OPERATION.ROTATE | OPERATION.ROTATE_X | OPERATION.ROTATE_Y | OPERATION.ROTATE_Z | OPERATION.ROTATE_SCREEN)
                && currentOPERATION.HasAtLeastOneFlagFast(OPERATION.SCALE | OPERATION.SCALE_X | OPERATION.SCALE_Y | OPERATION.SCALE_Z)
                )
            {
                currentOPERATION &= ~(OPERATION.SCALE | OPERATION.SCALE_X | OPERATION.SCALE_Y | OPERATION.SCALE_Z);
            }

            //draw handles
            if (ImGuizmo.Manipulate(ref view.Row0.X, ref proj.Row0.X,
                currentOPERATION,
                MoveGizmoManager.CurrentSelectMODE,
                ref GizmoMatrix4.Row0.X))
            {
                MoveGizmoManager.SharedScale_One_Per_Frame = false;
                OtkMatrix4 newObjectMatrix = GizmoMatrix4;
                MoveObjCtrl.ApplyMatrix(currentOption, newObjectMatrix, oldObjectMatrix);
                Viewport3D.UpdateSceneGL();
            }
        }

    }
}