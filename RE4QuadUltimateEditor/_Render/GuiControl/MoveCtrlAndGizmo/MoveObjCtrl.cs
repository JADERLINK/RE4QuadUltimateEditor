using Archives.AProject;
using Archives.Interfaces;
using Archives.ZMethods;
using Archives.ZNodes;
using NsCamera;
using Re4QuadSRC;
using Re4QuadSRC.Enums;
using Re4QuadUtils;
using System;

namespace GuiControl.MoveCtrlAndGizmo;

public static class MoveObjCtrl
{
    //===============
    //GIZMO:

    public static OtkMatrix4 GetMatrix(ManipulationTarget currentOption)
    {
        if (SceneManager.SelectedTreeView.LastSelectedNode == null
            || currentOption.MoveType == MoveType.Disable
            || currentOption.MoveType == MoveType.NoneOperation)
        {
            return OtkMatrix4.Identity;
        }

        if (SceneManager.SelectedTreeView.LastSelectedNode is ObjectNode obj && obj.Parent is INodeMoveMethods parentNode)
        {
            var moveMethods = parentNode.MoveMethods();
            if (moveMethods == null || moveMethods.ReturnMatrix4ToGizmo == null) { return OtkMatrix4.Identity; }

            ushort InternalID = SceneManager.SelectedTreeView.LastSelectedNode.ObjLineRef;
            return moveMethods.ReturnMatrix4ToGizmo(InternalID, Utils.SubObjType_To_SubObjToEdit(SceneManager.SelectedTreeView.LastSelectedSubObjType.Value));
        }
        return OtkMatrix4.Identity;
    }

    public static void ApplyMatrix(ManipulationTarget currentOption, OtkMatrix4 newMatrix, OtkMatrix4 oldMatrix)
    {
        if (SceneManager.SelectedTreeView.LastSelectedNode == null
            || currentOption.MoveType == MoveType.Disable
            || currentOption.MoveType == MoveType.NoneOperation)
        {
            return;
        }

        OtkVector3 newPos = newMatrix.ExtractTranslation();
        OtkVector3 newRotEuler = ToEulerAngles(newMatrix.ExtractRotation());
        OtkVector3 newScale = newMatrix.ExtractScale();

        OtkVector3 oldPos = oldMatrix.ExtractTranslation();
        OtkVector3 oldRotEuler = ToEulerAngles(oldMatrix.ExtractRotation());
        OtkVector3 oldScale = oldMatrix.ExtractScale();

        OtkVector3 difPos = newPos - oldPos;
        OtkVector3 difRotEuler = newRotEuler - oldRotEuler;
        float difRotEulerY = GetTwistAngleY(DecomposeSwingTwistY(RotationDiffWorld(oldMatrix.ExtractRotation(), newMatrix.ExtractRotation() )));
        OtkVector3 difScale = newScale - oldScale;

        foreach (var (Node, Obj, Sub) in SceneManager.SelectedTreeView.SelectedNodes.Values)
        {
            if (Node.Parent is INodeMoveMethods parentNode)
            {
                var moveMethods = parentNode.MoveMethods();
                if (moveMethods == null || moveMethods.SetVector3ToMove == null) { return; }

                ushort InternalID = Node.ObjLineRef;

                var edit = Obj.SubObjectType;
                foreach (var target in currentOption.GizmoTargets[MoveGizmoManager.CurrentSelectGizmoTargetIndex].WhatToMoveTargets)
                {
                    OtkVector3 _dif = target switch
                    {
                        WhatToMove.POSITION => difPos,
                        WhatToMove.ANGLE => difRotEuler,
                        WhatToMove.SCALE => difScale,
                        _ => OtkVector3.Zero
                    };

                    if (target == WhatToMove.ANGLE && currentOption.MoveType == MoveType.Obj_Move_PosXYZ_RotY)
                    {
                        _dif = new OtkVector3(0, difRotEulerY, 0);
                    }

                    moveMethods.SetVector3ToMove(InternalID, target, edit, true, _dif);
                }
            }
        }

    }

    private static OtkQuaternion RotationDiffWorld(OtkQuaternion from, OtkQuaternion to)
    {
        from.Normalize();
        to.Normalize();

        var diff = to * from.Inverted();
        return diff.Normalized();
    }
    private static OtkQuaternion DecomposeSwingTwistY(OtkQuaternion q)
    {
        OtkQuaternion twistY;
        q.Normalize();

        // Projeção do vetor (X, Y, Z) no eixo Y (0, 1, 0)
        OtkVector3 r = new OtkVector3(q.X, q.Y, q.Z);
        OtkVector3 p = OtkVector3.Dot(r, OtkVector3.UnitY) * OtkVector3.UnitY;

        twistY = new OtkQuaternion(p.X, p.Y, p.Z, q.W);

        float lenSq = twistY.X * twistY.X + twistY.Y * twistY.Y + twistY.Z * twistY.Z + twistY.W * twistY.W;
        if (lenSq < 1e-8f)
        {
            twistY = OtkQuaternion.Identity;
            return twistY;
        }

        twistY.Normalize();
        return twistY;
    }
    private static float GetTwistAngleY(OtkQuaternion twistY)
    {
        // Ângulo em radianos em torno de Y (-PI a +PI)
        return 2f * MathF.Atan2(twistY.Y, twistY.W);
    }

    private static OtkVector3 ToEulerAngles(OtkQuaternion q)
    {
        OtkVector3 angles = OtkVector3.Zero;

        //roll y
        double sinr_cosp = 2 * (q.W * q.X + q.Y * q.Z);
        double cosr_cosp = 1 - 2 * (q.X * q.X + q.Y * q.Y);
        angles.X = (float)Math.Atan2(sinr_cosp, cosr_cosp);

        //pitch y
        double sinp = 2 * (q.W * q.Y - q.Z * q.X);
        if (Math.Abs(sinp) >= 1)
        {
            angles.Y = (float)Math.CopySign(Math.PI / 2, sinp);
        }
        else
        {
            angles.Y = (float)Math.Asin(sinp);
        }

        //yaw z
        double siny_cosp = 2 * (q.W * q.Z + q.X * q.Y);
        double cosy_cosp = 1 - 2 * (q.Y * q.Y + q.Z * q.Z);
        angles.Z = (float)Math.Atan2(siny_cosp, cosy_cosp);

        return angles;
    }

    //===============
    //MOVE CONTROL:

    //drag output
    public static float DragDeltaVertical;
    public static SysVector2 DragSquare;
    public static float DragHorizontal1X;
    public static float DragHorizontal2Y;
    public static float DragHorizontal3Z;

    //param
    public static bool MoveSquareLockHorizontal = false;
    public static bool MoveSquareLockVertical = false;

    public static bool IsMoving = false;

    //props
    public static float MoveSpeedMultiplier = 100f;
    public static bool MoveRelativeToCamera = true;
    public static bool ObjKeepOnGround = false;
    public static bool TriggerZoneKeepOnGround = false;

    public static void ApplyTransformLogic(Camera camera)
    {
        bool hasMove = DragSquare != SysVector2.Zero || DragDeltaVertical != 0;
        bool hasHorizontal = DragHorizontal1X != 0 || DragHorizontal2Y != 0 || DragHorizontal3Z != 0;

        if (!hasMove && !hasHorizontal)
        {
            IsMoving = false;
            return;
        }
        else
        {
            IsMoving = true;
        }

        var currentOption = MoveGizmoManager.MoveList[(int)MoveGizmoManager.CurrentSelectOptionIndex];

        // move pos

        bool enableSquareMove = currentOption.MoveObjFlag.HasAtLeastOneFlagFast(MoveObjFlags._Square_Move_ObjXZ | MoveObjFlags._Square_Move_TriggerZone | MoveObjFlags._Square_Move_AshleyZone | MoveObjFlags.__AllMoveXYZ);
        if (DragSquare != SysVector2.Zero && enableSquareMove)
        {
            float dX = MoveSquareLockHorizontal ? 0 : DragSquare.X;
            float dY = MoveSquareLockVertical ? 0 : DragSquare.Y;

            foreach (var (Node, Obj, Sub) in SceneManager.SelectedTreeView.SelectedNodes.Values)
            {
                if (Node.Parent is INodeMoveMethods parentNode)
                {
                    var moveMethods = parentNode.MoveMethods();
                    if (moveMethods == null || moveMethods.ReturnVector3ToMove == null || moveMethods.SetVector3ToMove == null) { return; }

                    ushort InternalID = Node.ObjLineRef;

                    bool hasTriggerZone = moveMethods.ReturnMoveTriggerZone != null && (moveMethods.ReturnMoveTriggerZone(InternalID).Category != TriggerZoneCategory.Disable);

                    int subCount = Sub.Count();
                    for (int i = 0; i < subCount; i++)
                    {
                        if (Sub[i] == SubObjType.__SPECIAL_ITEM || Sub[i] == SubObjType.__SPECIAL_AURA || Sub[i] == SubObjType.__SECOND_OBJ || hasTriggerZone == false)
                        {
                            var edit = Utils.SubObjType_To_SubObjToEdit(Sub[i]);
                            var edit2 = Utils.SubObjType_To_SelectedObjectType(Sub[i]);
                            var refvec = moveMethods.ReturnVector3ToMove(InternalID, WhatToMove.POSITION, edit);
                            MoveObj.MoveObjPositionXYZ(ref refvec, dX, dY, camera, MoveDirection.X | MoveDirection.Z);
                            moveMethods.SetVector3ToMove(InternalID, WhatToMove.POSITION, edit2, false, refvec);
                        }
                    }

                    if (hasTriggerZone)
                    {
                        var mtz = moveMethods.ReturnMoveTriggerZone(InternalID);
                        MoveObj.MoveTriggerZonePositionXZ(ref mtz, dX, dY, camera, MoveDirection.X | MoveDirection.Z, Obj.SubObjectType, Sub.GetLast());
                        moveMethods.SetMoveTriggerZone(InternalID, mtz);
                    }
                   
                }
            }
        }

        bool enableVerticalMove = currentOption.MoveObjFlag.HasAtLeastOneFlagFast(MoveObjFlags._Vertical_Move_ObjY | MoveObjFlags._Vertical_Move_TriggerZoneY | MoveObjFlags.__AllMoveXYZ);
        if (DragDeltaVertical != 0 && enableVerticalMove)
        {
            foreach (var (Node, Obj, Sub) in SceneManager.SelectedTreeView.SelectedNodes.Values)
            {
                if (Node.Parent is INodeMoveMethods parentNode)
                {
                    var moveMethods = parentNode.MoveMethods();
                    if (moveMethods == null || moveMethods.ReturnVector3ToMove == null || moveMethods.SetVector3ToMove == null) { return; }

                    ushort InternalID = Node.ObjLineRef;

                    bool hasTriggerZone = moveMethods.ReturnMoveTriggerZone != null && (moveMethods.ReturnMoveTriggerZone(InternalID).Category != TriggerZoneCategory.Disable);

                    int subCount = Sub.Count();
                    for (int i = 0; i < subCount; i++)
                    {
                        if (Sub[i] == SubObjType.__SPECIAL_ITEM || Sub[i] == SubObjType.__SPECIAL_AURA || Sub[i] == SubObjType.__SECOND_OBJ || hasTriggerZone == false)
                        {
                            var edit = Utils.SubObjType_To_SubObjToEdit(Sub[i]);
                            var edit2 = Utils.SubObjType_To_SelectedObjectType(Sub[i]);
                            var refvec = moveMethods.ReturnVector3ToMove(InternalID, WhatToMove.POSITION, edit);
                            MoveObj.MoveObjPositionXYZ(ref refvec, 0, DragDeltaVertical, camera, MoveDirection.Y);
                            moveMethods.SetVector3ToMove(InternalID, WhatToMove.POSITION, edit2, false, refvec);
                        }
                    }

                    if (hasTriggerZone)
                    {
                        var mtz = moveMethods.ReturnMoveTriggerZone(InternalID);
                        MoveObj.MoveTriggerZonePositionY(ref mtz, DragDeltaVertical, Obj.SubObjectType);
                        moveMethods.SetMoveTriggerZone(InternalID, mtz);
                    }
                    
                }
            }
        }

        //-----------

        //rotation OBJ
        bool enableHorizontalRotation = currentOption.MoveObjFlag.HasAtLeastOneFlagFast(MoveObjFlags._Horizontal1_Rotation_ObjX | MoveObjFlags._Horizontal2_Rotation_ObjY | MoveObjFlags._Horizontal3_Rotation_ObjZ);
        if (hasHorizontal && enableHorizontalRotation)
        {
            OtkVector3 currentEuler = OtkVector3.Zero;
            //delta
            float rotSpeed = 0.0001f * MoveSpeedMultiplier;

            if (currentOption.MoveObjFlag.HasFlagFast(MoveObjFlags._Horizontal1_Rotation_ObjX) && DragHorizontal1X != 0)
            {
                currentEuler.X += DragHorizontal1X * rotSpeed;
            }
            if (currentOption.MoveObjFlag.HasFlagFast(MoveObjFlags._Horizontal2_Rotation_ObjY) && DragHorizontal2Y != 0)
            {
                currentEuler.Y += DragHorizontal2Y * rotSpeed;
            }
            if (currentOption.MoveObjFlag.HasFlagFast(MoveObjFlags._Horizontal3_Rotation_ObjZ) && DragHorizontal3Z != 0)
            {
                currentEuler.Z += DragHorizontal3Z * rotSpeed;
            }
           
            foreach (var (Node, Obj, Sub) in SceneManager.SelectedTreeView.SelectedNodes.Values)
            {
                if (Node.Parent is INodeMoveMethods parentNode)
                {
                    var moveMethods = parentNode.MoveMethods();
                    if (moveMethods == null || moveMethods.SetVector3ToMove == null) { return; }

                    ushort InternalID = Node.ObjLineRef;
                    int subCount = Sub.Count();
                    for (int i = 0; i < subCount; i++)
                    {
                        var edit2 = Utils.SubObjType_To_SelectedObjectType(Sub[i]);
                        moveMethods.SetVector3ToMove(InternalID, WhatToMove.ANGLE, edit2, true, currentEuler);
                    }
                }
            }
        }

        // Rotate TZ
        if (DragHorizontal2Y != 0 && currentOption.MoveObjFlag.HasFlagFast(MoveObjFlags._Horizontal2_Rotation_TriggerZoneY))
        {
            foreach (var (Node, Obj, Sub) in SceneManager.SelectedTreeView.SelectedNodes.Values)
            {
                if (Node.Parent is INodeMoveMethods parentNode)
                {
                    var moveMethods = parentNode.MoveMethods();
                    if (moveMethods == null || moveMethods.ReturnMoveTriggerZone == null || moveMethods.SetMoveTriggerZone == null) { return; }

                    ushort InternalID = Node.ObjLineRef;

                    bool hasTriggerZone = moveMethods.ReturnMoveTriggerZone != null && (moveMethods.ReturnMoveTriggerZone(InternalID).Category != TriggerZoneCategory.Disable);

                    if (hasTriggerZone)
                    {
                        var mtz = moveMethods.ReturnMoveTriggerZone(InternalID);
                        MoveObj.MoveTriggerZoneRotate(ref mtz, DragHorizontal2Y, Obj.SubObjectType);
                        moveMethods.SetMoveTriggerZone(InternalID, mtz);
                    }

                }
            }

        }

        // triggerZone height
        if (DragHorizontal1X != 0 && currentOption.MoveObjFlag.HasFlagFast(MoveObjFlags._Horizontal1_ChangeTriggerZoneHeight))
        {
            foreach (var (Node, Obj, Sub) in SceneManager.SelectedTreeView.SelectedNodes.Values)
            {
                if (Node.Parent is INodeMoveMethods parentNode)
                {
                    var moveMethods = parentNode.MoveMethods();
                    if (moveMethods == null || moveMethods.ReturnMoveTriggerZone == null || moveMethods.SetMoveTriggerZone == null) { return; }

                    ushort InternalID = Node.ObjLineRef;

                    bool hasTriggerZone = moveMethods.ReturnMoveTriggerZone != null && (moveMethods.ReturnMoveTriggerZone(InternalID).Category != TriggerZoneCategory.Disable);

                    if (hasTriggerZone)
                    {
                        var mtz = moveMethods.ReturnMoveTriggerZone(InternalID);
                        MoveObj.MoveTriggerZoneHeight(ref mtz, DragHorizontal1X, Obj.SubObjectType);
                        moveMethods.SetMoveTriggerZone(InternalID, mtz);
                    }

                }
            }
        }

        //-----------

        // Scale OBJ XYZ
        bool enableVerticalScale = currentOption.MoveObjFlag.HasAtLeastOneFlagFast(MoveObjFlags._Vertical_Scale_ObjAll);
        if (DragDeltaVertical != 0 && enableVerticalScale)
        {
            float sensitivity = 0.0001f * MoveSpeedMultiplier * -DragDeltaVertical;
            OtkVector3 relativeScale = new OtkVector3(sensitivity);

            foreach (var (Node, Obj, Sub) in SceneManager.SelectedTreeView.SelectedNodes.Values)
            {
                if (Node.Parent is INodeMoveMethods parentNode)
                {
                    var moveMethods = parentNode.MoveMethods();
                    if (moveMethods == null || moveMethods.SetVector3ToMove == null) { return; }

                    ushort InternalID = Node.ObjLineRef;

                    int subCount = Sub.Count();
                    for (int i = 0; i < subCount; i++)
                    {
                        var edit2 = Utils.SubObjType_To_SelectedObjectType(Sub[i]);
                        moveMethods.SetVector3ToMove(InternalID, WhatToMove.SCALE, edit2, true, relativeScale);
                    }
                }
            }
        }

        // Scale OBJ X or Y or Z
        bool enableHorizontalScaleObj = currentOption.MoveObjFlag.HasAtLeastOneFlagFast(MoveObjFlags._Horizontal1_Scale_ObjX | MoveObjFlags._Horizontal2_Scale_ObjY | MoveObjFlags._Horizontal3_Scale_ObjZ);
        if (hasHorizontal && enableHorizontalScaleObj)
        {
            float sensitivity = 0.0001f * MoveSpeedMultiplier;
            OtkVector3 relativeScale = OtkVector3.Zero;

            if (currentOption.MoveObjFlag.HasFlagFast(MoveObjFlags._Horizontal1_Scale_ObjX) && DragHorizontal1X != 0)
            {
                relativeScale.X = DragHorizontal1X * sensitivity;
            }

            if (currentOption.MoveObjFlag.HasFlagFast(MoveObjFlags._Horizontal2_Scale_ObjY) && DragHorizontal2Y != 0)
            {
                relativeScale.Y = DragHorizontal2Y * sensitivity;
            }

            if (currentOption.MoveObjFlag.HasFlagFast(MoveObjFlags._Horizontal3_Scale_ObjZ) && DragHorizontal3Z != 0)
            {
                relativeScale.Z = DragHorizontal3Z * sensitivity;
            }

            foreach (var (Node, Obj, Sub) in SceneManager.SelectedTreeView.SelectedNodes.Values)
            {
                if (Node.Parent is INodeMoveMethods parentNode)
                {
                    var moveMethods = parentNode.MoveMethods();
                    if (moveMethods == null || moveMethods.SetVector3ToMove == null) { return; }

                    ushort InternalID = Node.ObjLineRef;

                    int subCount = Sub.Count();
                    for (int i = 0; i < subCount; i++)
                    {
                        var edit2 = Utils.SubObjType_To_SelectedObjectType(Sub[i]);
                        moveMethods.SetVector3ToMove(InternalID, WhatToMove.SCALE, edit2, true, relativeScale);
                    }
                }
            }
        }

        //Scale TriggerZone
        bool enableHorizontal3ScaleTZ = currentOption.MoveObjFlag.HasAtLeastOneFlagFast(MoveObjFlags._Horizontal3_TriggerZoneScaleAll);
        if (DragHorizontal3Z != 0 && enableHorizontal3ScaleTZ)
        {
            foreach (var (Node, Obj, Sub) in SceneManager.SelectedTreeView.SelectedNodes.Values)
            {
                if (Node.Parent is INodeMoveMethods parentNode)
                {
                    var moveMethods = parentNode.MoveMethods();
                    if (moveMethods == null || moveMethods.ReturnMoveTriggerZone == null || moveMethods.SetMoveTriggerZone == null) { return; }

                    ushort InternalID = Node.ObjLineRef;

                    bool hasTriggerZone = moveMethods.ReturnMoveTriggerZone != null && (moveMethods.ReturnMoveTriggerZone(InternalID).Category != TriggerZoneCategory.Disable);

                    if (hasTriggerZone)
                    {
                        var mtz = moveMethods.ReturnMoveTriggerZone(InternalID);
                        MoveObj.MoveTriggerZoneScale(ref mtz, DragHorizontal3Z, Obj.SubObjectType);
                        moveMethods.SetMoveTriggerZone(InternalID, mtz);
                    }
                }
            }
        }


        //_Horizontal2_WallScaleNarrowSide 
        if (DragHorizontal2Y != 0 && currentOption.MoveObjFlag.HasFlagFast(MoveObjFlags._Horizontal2_WallScaleNarrowSide))
        {
            foreach (var (Node, Obj, Sub) in SceneManager.SelectedTreeView.SelectedNodes.Values)
            {
                if (Node.Parent is INodeMoveMethods parentNode)
                {
                    var moveMethods = parentNode.MoveMethods();
                    if (moveMethods == null || moveMethods.ReturnMoveTriggerZone == null || moveMethods.SetMoveTriggerZone == null) { return; }

                    ushort InternalID = Node.ObjLineRef;

                    bool hasTriggerZone = moveMethods.ReturnMoveTriggerZone != null && (moveMethods.ReturnMoveTriggerZone(InternalID).Category != TriggerZoneCategory.Disable);

                    if (hasTriggerZone)
                    {
                        var mtz = moveMethods.ReturnMoveTriggerZone(InternalID);
                        MoveObj.Move_TZ_Wall_ScaleNarrowSide(ref mtz, DragHorizontal2Y, Obj.SubObjectType);
                        moveMethods.SetMoveTriggerZone(InternalID, mtz);
                    }
                }
            }
        }

        //_Horizontal3_WallScaleFront
        if (DragHorizontal3Z != 0 && currentOption.MoveObjFlag.HasFlagFast(MoveObjFlags._Horizontal3_WallScaleFront))
        {
            foreach (var (Node, Obj, Sub) in SceneManager.SelectedTreeView.SelectedNodes.Values)
            {
                if (Node.Parent is INodeMoveMethods parentNode)
                {
                    var moveMethods = parentNode.MoveMethods();
                    if (moveMethods == null || moveMethods.ReturnMoveTriggerZone == null || moveMethods.SetMoveTriggerZone == null) { return; }

                    ushort InternalID = Node.ObjLineRef;

                    bool hasTriggerZone = moveMethods.ReturnMoveTriggerZone != null && (moveMethods.ReturnMoveTriggerZone(InternalID).Category != TriggerZoneCategory.Disable);

                    if (hasTriggerZone)
                    {
                        var mtz = moveMethods.ReturnMoveTriggerZone(InternalID);
                        MoveObj.Move_TZ_Wall_ScaleFrontFace(ref mtz, DragHorizontal3Z, Obj.SubObjectType);
                        moveMethods.SetMoveTriggerZone(InternalID, mtz);
                    }
                }
            }
        }

        // _Horizontal2_Rotation_AshleyZoneY
        if (DragHorizontal2Y != 0 && currentOption.MoveObjFlag.HasFlagFast(MoveObjFlags._Horizontal2_Rotation_AshleyZoneY))
        {
            float sensitivity = 0.00002f * MoveSpeedMultiplier * DragHorizontal2Y;
            OtkVector3 valRot = new OtkVector3(0, sensitivity, 0); 

            foreach (var (Node, Obj, Sub) in SceneManager.SelectedTreeView.SelectedNodes.Values)
            {
                if (Node.Parent is INodeMoveMethods parentNode)
                {
                    var moveMethods = parentNode.MoveMethods();
                    if (moveMethods == null || moveMethods.SetVector3ToMove == null) { return; }

                    ushort InternalID = Node.ObjLineRef;

                    int subCount = Sub.Count();
                    for (int i = 0; i < subCount; i++)
                    {
                        if (Sub[i] != SubObjType.__SECOND_OBJ) { continue; }
                        var edit2 = Utils.SubObjType_To_SelectedObjectType(Sub[i]);
                        moveMethods.SetVector3ToMove(InternalID, WhatToMove.ANGLE, edit2, true, valRot);
                    }
                }
            }
        }

        // _Horizontal3_AshleyZoneScaleAll
        if (DragHorizontal3Z != 0 && currentOption.MoveObjFlag.HasFlagFast(MoveObjFlags._Horizontal3_AshleyZoneScaleAll))
        {
            float sensitivity = 0.01f * MoveSpeedMultiplier * DragHorizontal3Z;
            OtkVector3 valScale = new OtkVector3(sensitivity, 0, sensitivity);

            foreach (var (Node, Obj, Sub) in SceneManager.SelectedTreeView.SelectedNodes.Values)
            {
                if (Node.Parent is INodeMoveMethods parentNode)
                {
                    var moveMethods = parentNode.MoveMethods();
                    if (moveMethods == null || moveMethods.SetVector3ToMove == null) { return; }

                    ushort InternalID = Node.ObjLineRef;

                    int subCount = Sub.Count();
                    for (int i = 0; i < subCount; i++)
                    {
                        if (Sub[i] != SubObjType.__SECOND_OBJ) { continue; }
                        var edit2 = Utils.SubObjType_To_SelectedObjectType(Sub[i]);
                        moveMethods.SetVector3ToMove(InternalID, WhatToMove.SCALE, edit2, true, valScale);
                    }
                }
            }
        }

        // _Horizontal1_CAM_Zone_Height
        if (DragHorizontal1X != 0 && currentOption.MoveObjFlag.HasFlagFast(MoveObjFlags._Horizontal1_CAM_Zone_Height))
        {
            float sensitivity = 0.001f * MoveSpeedMultiplier * DragHorizontal1X;
            OtkVector3 relativeScale = OtkVector3.Zero;
            relativeScale.Y = sensitivity; // dentro no metodo usa o eixo Y para mover a altura

            foreach (var (Node, Obj, Sub) in SceneManager.SelectedTreeView.SelectedNodes.Values)
            {
                if (Node.Parent is INodeMoveMethods parentNode)
                {
                    var moveMethods = parentNode.MoveMethods();
                    if (moveMethods == null || moveMethods.SetVector3ToMove == null) { return; }

                    ushort InternalID = Node.ObjLineRef;

                    int subCount = Sub.Count();
                    for (int i = 0; i < subCount; i++)
                    {
                        var edit2 = Utils.SubObjType_To_SelectedObjectType(Sub[i]);
                        moveMethods.SetVector3ToMove(InternalID, WhatToMove.SCALE, edit2, true, relativeScale);
                    }
                }
            }
        }

        // _Horizontal3_CAM_Zone_Scale_Sides
        if (DragHorizontal3Z != 0 && currentOption.MoveObjFlag.HasFlagFast(MoveObjFlags._Horizontal3_CAM_Zone_Scale_Sides))
        {
            float sensitivity = 0.1f * MoveSpeedMultiplier * DragHorizontal3Z;
            OtkVector3 relativeScale = OtkVector3.Zero;
            relativeScale.Z =  sensitivity;

            foreach (var (Node, Obj, Sub) in SceneManager.SelectedTreeView.SelectedNodes.Values)
            {
                if (Node.Parent is INodeMoveMethods parentNode)
                {
                    var moveMethods = parentNode.MoveMethods();
                    if (moveMethods == null || moveMethods.SetVector3ToMove == null) { return; }

                    ushort InternalID = Node.ObjLineRef;

                    int subCount = Sub.Count();
                    for (int i = 0; i < subCount; i++)
                    {
                        var edit2 = Utils.SubObjType_To_SelectedObjectType(Sub[i]);
                        moveMethods.SetVector3ToMove(InternalID, WhatToMove.SCALE, edit2, true, relativeScale);
                    }
                }
            }


        }
    }

    public static void DropToGround()
    {
        if (SceneManager.GetSelectedRoom != null)
        {
            foreach (var (Node, Obj, Sub) in SceneManager.SelectedTreeView.SelectedNodes.Values)
            {
                if (Node.Parent is INodeMoveMethods parentNode)
                {
                    var moveMethods = parentNode.MoveMethods();
                    if (moveMethods == null || moveMethods.ReturnVector3ToMove == null || moveMethods.SetVector3ToMove == null) { return; }

                    ushort InternalID = Node.ObjLineRef;

                    int subCount = Sub.Count();
                    for (int i = 0; i < subCount; i++)
                    {
                        var edit = Utils.SubObjType_To_SubObjToEdit(Sub[i]);
                        var edit2 = Utils.SubObjType_To_SelectedObjectType(Sub[i]);
                        var refvec = moveMethods.ReturnVector3ToMove(InternalID, WhatToMove.POSITION, edit);
                        refvec.Y = SceneManager.GetSelectedRoom.DropToGround(refvec);
                        moveMethods.SetVector3ToMove(InternalID, WhatToMove.POSITION, edit2, false, refvec);
                    }
                }
            }
        }

    }
}