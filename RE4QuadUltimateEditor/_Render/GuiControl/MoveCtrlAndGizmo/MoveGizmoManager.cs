using Archives.AProject;
using Archives.Interfaces;
using Archives.ZMethods;
using ImGuizmoNET;
using Re4QuadUtils;
using Re4QuadSRC.Enums;
using GuiControl.Controls;

namespace GuiControl.MoveCtrlAndGizmo;

public static class MoveGizmoManager
{
    public static ManipulationTarget[] MoveList { get; private set; } = null;
    public static bool[] IsEnableOptionList { get; private set; } = null;

    public static MoveType CurrentSelectOptionIndex = MoveType.NoneOperation;
    public static int CurrentSelectGizmoTargetIndex = 0;
    public static OPERATION CurrentSelectOPERATION = 0;
    public static MODE CurrentSelectMODE = MODE.WORLD;

    public static OtkVector3 SharedScale = new OtkVector3(1000f);
    public static bool SharedScale_One_Per_Frame = false;

    public static void InitMoveList()
    {
        IsEnableOptionList = new bool[(int)MoveType.Count];
        IsEnableOptionList[0] = true; // sempre true

        MoveList = new ManipulationTarget[(int)MoveType.Count];

        MoveList[(int)MoveType.Disable] = new ManipulationTarget("Disable", MoveType.Disable, MoveObjFlags.NONE, SelectedSubObjType.NONE, []);
        MoveList[(int)MoveType.NoneOperation] = new ManipulationTarget("None Operation", MoveType.NoneOperation, MoveObjFlags.NONE, SelectedSubObjType.NONE, []);

        #region basic obj

        MoveList[(int)MoveType.Obj_Move_PosXYZ] = new ManipulationTarget(
            "ANY: Squad and Vertical = Position; Gizmo = Translate;",
            MoveType.Obj_Move_PosXYZ,
            MoveObjFlags.SquareMoveObjXZ_VerticalMoveObjY_Horizontal123None,
            SelectedSubObjType.MAIN_OBJ,
            [new GizmoTarget(string.Empty, [WhatToMove.POSITION], OPERATION.TRANSLATE, false)]
            );

        MoveList[(int)MoveType.Obj_Move_PosXYZ_RotXYZ] = new ManipulationTarget(
            "ANY: Squad and Vertical = Position; Horizontal [123] = Rotation XYZ; Gizmo = Translate And Rotation;",
            MoveType.Obj_Move_PosXYZ_RotXYZ,
            MoveObjFlags.SquareMoveObjXZ_VerticalMoveObjY_Horizontal123RotationObjXYZ,
            SelectedSubObjType.MAIN_OBJ,
            [new GizmoTarget("COMBO", [WhatToMove.POSITION, WhatToMove.ANGLE], OPERATION.TRANSLATE | OPERATION.ROTATE),
            new GizmoTarget("TRANSLATE", [WhatToMove.POSITION], OPERATION.TRANSLATE),
            new GizmoTarget("ROTATE", [WhatToMove.ANGLE], OPERATION.ROTATE)]
            );

        MoveList[(int)MoveType.Obj_Move_PosXYZ_RotY] = new ManipulationTarget(
            "ANY: Squad and Vertical = Position; Horizontal [2] = Rotation Y; Gizmo = Translate And Rotation Y;",
            MoveType.Obj_Move_PosXYZ_RotY,
            MoveObjFlags.SquareMoveObjXZ_VerticalMoveObjY_Horizontal1None_Horizontal2RotationObjY_Horizontal3None,
            SelectedSubObjType.MAIN_OBJ,
            [new GizmoTarget("COMBO", [WhatToMove.POSITION, WhatToMove.ANGLE], OPERATION.TRANSLATE | OPERATION.ROTATE_Y, false),
            new GizmoTarget("TRANSLATE", [WhatToMove.POSITION], OPERATION.TRANSLATE, false),
            new GizmoTarget("ROTATE_Y", [WhatToMove.ANGLE], OPERATION.ROTATE_Y, false)]
            );

        MoveList[(int)MoveType.ETS_Obj_Move_ScaleAll_MAIN_OBJ] = new ManipulationTarget(
            "ANY: Vertical = Scale All; Horizontal [123] = Scale XYZ; Gizmo = Scale",
            MoveType.ETS_Obj_Move_ScaleAll_MAIN_OBJ,
            MoveObjFlags.SquareNone_VerticalScaleObjAll_Horizontal123ScaleObjXYZ,
            SelectedSubObjType.MAIN_OBJ,
            [new GizmoTarget(string.Empty, [WhatToMove.SCALE], OPERATION.SCALE, false, MODE.LOCAL)]
            );

        #endregion

        #region AshleyTZ

        MoveList[(int)MoveType.Ashley_CenterMainPoint_Move_PosXYZ] = new ManipulationTarget(
            "Ashley Point: Squad and Vertical = Position; Gizmo = Translate;",
            MoveType.Ashley_CenterMainPoint_Move_PosXYZ,
            MoveObjFlags.SquareMoveObjXZ_VerticalMoveObjY_Horizontal123None,
            SelectedSubObjType.MAIN_OBJ,
            [new GizmoTarget(string.Empty, [WhatToMove.POSITION], OPERATION.TRANSLATE, false)]
            , true);

        MoveList[(int)MoveType.AshleyTZ_As_Obj_Move_PosXYZ_RotY_Scale] = new ManipulationTarget(
            "AshleyZone: Squad and Vertical = Position; Horizontal[2] = Rotation Y; Horizontal[3] = Scale XZ; Gizmo = Translate, Rotation Y And Scale;",
            MoveType.AshleyTZ_As_Obj_Move_PosXYZ_RotY_Scale,
            MoveObjFlags.SquareMoveAshleyAllPointsXZ__VerticalMoveObjY_Horizontal1None__Horizontal2RotationAshleyZoneY__Horizontal3AshleyZoneScaleAll,
            SelectedSubObjType.__SECOND_OBJ,
            [new GizmoTarget("COMBO", [WhatToMove.POSITION, WhatToMove.ANGLE, WhatToMove.SCALE], OPERATION.TRANSLATE | OPERATION.ROTATE_Y | OPERATION.SCALE_X | OPERATION.SCALE_Z | OPERATION.SCALE_Y, false),
            new GizmoTarget("TRANSLATE",[WhatToMove.POSITION], OPERATION.TRANSLATE, false),
            new GizmoTarget("ROTATION_Y_AND_SCALE",[WhatToMove.SCALE, WhatToMove.ANGLE], OPERATION.ROTATE_Y | OPERATION.SCALE_X | OPERATION.SCALE_Z | OPERATION.SCALE_Y, false)]
            , true);

        MoveList[(int)MoveType.AshleyTZ_Point0_Move_PosXZ] = new ManipulationTarget(
            "AshleyZone: Squad = Position For Point 0; Gizmo = Translate XZ;",
            MoveType.AshleyTZ_Point0_Move_PosXZ,
            MoveObjFlags.SquareMoveAshleyPointAnyXZ_VerticalNone_Horizontal123None,
            SelectedSubObjType.__TRIGGERZONE_CORNER_0,
            [new GizmoTarget(string.Empty, [WhatToMove.POSITION], OPERATION.TRANSLATE_X | OPERATION.TRANSLATE_Z, false)]
            , true);

        MoveList[(int)MoveType.AshleyTZ_Point1_Move_PosXZ] = new ManipulationTarget(
            "AshleyZone: Squad = Position For Point 1; Gizmo = Translate XZ;",
            MoveType.AshleyTZ_Point1_Move_PosXZ,
            MoveObjFlags.SquareMoveAshleyPointAnyXZ_VerticalNone_Horizontal123None,
            SelectedSubObjType.__TRIGGERZONE_CORNER_1,
            [new GizmoTarget(string.Empty, [WhatToMove.POSITION], OPERATION.TRANSLATE_X | OPERATION.TRANSLATE_Z, false)]
            , true);

        MoveList[(int)MoveType.AshleyTZ_Point2_Move_PosXZ] = new ManipulationTarget(
            "AshleyZone: Squad = Position For Point 2; Gizmo = Translate XZ;",
            MoveType.AshleyTZ_Point2_Move_PosXZ,
            MoveObjFlags.SquareMoveAshleyPointAnyXZ_VerticalNone_Horizontal123None,
            SelectedSubObjType.__TRIGGERZONE_CORNER_2,
            [new GizmoTarget(string.Empty, [WhatToMove.POSITION], OPERATION.TRANSLATE_X | OPERATION.TRANSLATE_Z, false)]
            , true);

        MoveList[(int)MoveType.AshleyTZ_Point3_Move_PosXZ] = new ManipulationTarget(
            "AshleyZone: Squad = Position For Point 3; Gizmo = Translate XZ;",
            MoveType.AshleyTZ_Point3_Move_PosXZ,
            MoveObjFlags.SquareMoveAshleyPointAnyXZ_VerticalNone_Horizontal123None,
            SelectedSubObjType.__TRIGGERZONE_CORNER_3,
            [new GizmoTarget(string.Empty, [WhatToMove.POSITION], OPERATION.TRANSLATE_X | OPERATION.TRANSLATE_Z, false)]
            , true);

        MoveList[(int)MoveType.AshleyTZ_PointAny_Move_PosXZ] = new ManipulationTarget(
            "AshleyZone: Squad = Position For Selecteds Points; Gizmo = Translate XZ;",
            MoveType.AshleyTZ_PointAny_Move_PosXZ,
            MoveObjFlags.SquareMoveAshleyPointAnyXZ_VerticalNone_Horizontal123None,
            SelectedSubObjType.NONE,
            [new GizmoTarget(string.Empty, [WhatToMove.POSITION], OPERATION.TRANSLATE_X | OPERATION.TRANSLATE_Z, false)]
            );

        MoveList[(int)MoveType.AshleyTZ_With_CenterMainPoint_PosXYZ] = new ManipulationTarget(
            "AshleyZone With Ashley Point: Squad and Vertical = Position; Gizmo = Translate;",
            MoveType.AshleyTZ_With_CenterMainPoint_PosXYZ,
            MoveObjFlags.SquareMoveAshleyAllPointsWithCenterPointXZ_VerticalMoveY_Horizontal123None,
            SelectedSubObjType.MAIN_OBJ | SelectedSubObjType.__SECOND_OBJ,
            [new GizmoTarget(string.Empty, [WhatToMove.POSITION], OPERATION.TRANSLATE, false)]
            , true);

        #endregion

        #region TriggerZone

        MoveList[(int)MoveType.TriggerZone_Any_As_Obj_Move_PosXYZ_Height_Scale] = new ManipulationTarget(
           "TriggerZone Any: Squad and Vertical = Position All; Horizontal[1] = Height; Horizontal[3] = Scale Sides; Gizmo = Translate And Scale;",
            MoveType.TriggerZone_Any_As_Obj_Move_PosXYZ_Height_Scale,
            MoveObjFlags.SquareMoveTriggerZoneAllPointsXZ_VerticalMoveTriggerZoneY_Horizontal1ChangeTriggerZoneHeight_Horizontal3ScaleAll,
            SelectedSubObjType.MAIN_OBJ,
            [new GizmoTarget("COMBO", [WhatToMove.POSITION, WhatToMove.SCALE], OPERATION.TRANSLATE | OPERATION.SCALE_Y | OPERATION.SCALE_Z, false),
            new GizmoTarget("TRANSLATE", [WhatToMove.POSITION], OPERATION.TRANSLATE, false),
            new GizmoTarget("SCALE_YZ", [WhatToMove.SCALE], OPERATION.SCALE_Y | OPERATION.SCALE_Z, false)]
            , true);

        MoveList[(int)MoveType.TriggerZone_4P_As_Obj_Move_PosXYZ_Height_RotY_Scale] = new ManipulationTarget(
            "TriggerZone Box: Squad and Vertical = Position All; Horizontal[1] = Height; Horizontal[2] = Rotation Y; Horizontal[3] = Scale Sides; Gizmo = Translate, Rotation Y And Scale;",
            MoveType.TriggerZone_4P_As_Obj_Move_PosXYZ_Height_RotY_Scale,
            MoveObjFlags.SquareMoveTriggerZoneAllPointsXZ_VerticalMoveTriggerZoneY_Horizontal1ChangeTriggerZoneHeight_Horizontal2RotationZoneY_Horizontal3ScaleAll,
            SelectedSubObjType.MAIN_OBJ,
            [new GizmoTarget("COMBO", [WhatToMove.POSITION, WhatToMove.ANGLE, WhatToMove.SCALE], OPERATION.TRANSLATE | OPERATION.SCALE_Y | OPERATION.SCALE_Z | OPERATION.ROTATE_Y, false),
            new GizmoTarget("TRANSLATE", [WhatToMove.POSITION], OPERATION.TRANSLATE, false),
            new GizmoTarget("ROTATION_Y_AND_SCALE_YZ", [WhatToMove.SCALE, WhatToMove.ANGLE], OPERATION.SCALE_Y | OPERATION.SCALE_Z | OPERATION.ROTATE_Y, false)]
            , true);

        MoveList[(int)MoveType.TriggerZone_Cylinder_Move_PosXYZ_HeightScaleXY] = new ManipulationTarget(
            "TriggerZone Cylinder: Squad and Vertical = Position All; Horizontal[1] = Height; Horizontal[3] = Scale Radius; Gizmo = Translate And Scale YZ",
            MoveType.TriggerZone_Cylinder_Move_PosXYZ_HeightScaleXY,
            MoveObjFlags.SquareMove_TriggerZone_Cylinder_VerticalMoveTriggerZoneY_Horizontal1ChangeTriggerZoneHeight_Horizontal3ScaleRadius,
            SelectedSubObjType.MAIN_OBJ,
            [new GizmoTarget("COMBO",[WhatToMove.POSITION, WhatToMove.SCALE], OPERATION.TRANSLATE | OPERATION.SCALE_Y | OPERATION.SCALE_Z, false),
            new GizmoTarget("TRANSLATE",[WhatToMove.POSITION], OPERATION.TRANSLATE, false),
            new GizmoTarget("SCALE_YZ",[WhatToMove.SCALE], OPERATION.SCALE_Y | OPERATION.SCALE_Z, false)]
            , true);

        MoveList[(int)MoveType.TriggerZone_Cylinder_Floor_Move_PosXYZ_HeightScaleXY] = new ManipulationTarget(
            "TriggerZone Cylinder [Floor]: Squad and Vertical = Position All; Horizontal[1] = Height; Horizontal[3] = Scale Radius; Gizmo = Translate And Scale YZ",
            MoveType.TriggerZone_Cylinder_Floor_Move_PosXYZ_HeightScaleXY,
            MoveObjFlags.SquareMove_TriggerZone_Cylinder_VerticalMoveTriggerZoneY_Horizontal1ChangeTriggerZoneHeight_Horizontal3ScaleRadius,
            SelectedSubObjType.__TRIGGERZONE_FLOOR,
            [new GizmoTarget("COMBO",[WhatToMove.POSITION, WhatToMove.SCALE], OPERATION.TRANSLATE | OPERATION.SCALE_Y | OPERATION.SCALE_Z, false),
            new GizmoTarget("TRANSLATE",[WhatToMove.POSITION], OPERATION.TRANSLATE, false),
            new GizmoTarget("SCALE_YZ",[WhatToMove.SCALE], OPERATION.SCALE_Y | OPERATION.SCALE_Z, false)]
            , true);

        MoveList[(int)MoveType.TriggerZone_Cylinder_Top_Move_PosXYZ_HeightScaleXY] = new ManipulationTarget(
            "TriggerZone Cylinder [Top]: Squad and Vertical = Position All; Horizontal[1] = Height; Horizontal[3] = Scale Radius; Gizmo = Translate And Scale YZ",
            MoveType.TriggerZone_Cylinder_Top_Move_PosXYZ_HeightScaleXY,
            MoveObjFlags.SquareMove_TriggerZone_Cylinder_VerticalMoveTriggerZoneY_Horizontal1ChangeTriggerZoneHeight_Horizontal3ScaleRadius,
            SelectedSubObjType.__TRIGGERZONE_TOP,
            [new GizmoTarget("COMBO", [WhatToMove.POSITION, WhatToMove.SCALE], OPERATION.TRANSLATE | OPERATION.SCALE_Y | OPERATION.SCALE_Z, false),
            new GizmoTarget("TRANSLATE", [WhatToMove.POSITION], OPERATION.TRANSLATE, false),
            new GizmoTarget("SCALE_YZ", [WhatToMove.SCALE], OPERATION.SCALE_Y | OPERATION.SCALE_Z, false)]
            , true);

        MoveList[(int)MoveType.TriggerZone_Point0_Move_PosXYZ_ScaleY] = new ManipulationTarget(
            "TriggerZone Point 0: Squad and Vertical = Position All; Horizontal [1] = Height; Gizmo = Translate And Scale Y",
            MoveType.TriggerZone_Point0_Move_PosXYZ_ScaleY,
            MoveObjFlags.SquareMoveTriggerZonePointAnyXZ_VerticalMoveTriggerZoneY_Horizontal1ChangeTriggerZoneHeight_Horizontal23None,
            SelectedSubObjType.__TRIGGERZONE_CORNER_0,
            [new GizmoTarget("COMBO", [WhatToMove.POSITION, WhatToMove.SCALE], OPERATION.TRANSLATE | OPERATION.SCALE_Y, false),
            new GizmoTarget("TRANSLATE", [WhatToMove.POSITION], OPERATION.TRANSLATE, false),
            new GizmoTarget("SCALE_Y", [WhatToMove.SCALE], OPERATION.SCALE_Y, false)]
            , true);

        MoveList[(int)MoveType.TriggerZone_Point1_Move_PosXYZ_ScaleY] = new ManipulationTarget(
            "TriggerZone Point 1: Squad and Vertical = Position All; Horizontal [1] = Height; Gizmo = Translate And Scale Y",
            MoveType.TriggerZone_Point1_Move_PosXYZ_ScaleY,
            MoveObjFlags.SquareMoveTriggerZonePointAnyXZ_VerticalMoveTriggerZoneY_Horizontal1ChangeTriggerZoneHeight_Horizontal23None,
            SelectedSubObjType.__TRIGGERZONE_CORNER_1,
            [new GizmoTarget("COMBO", [WhatToMove.POSITION, WhatToMove.SCALE],OPERATION.TRANSLATE | OPERATION.SCALE_Y, false),
            new GizmoTarget("TRANSLATE",[WhatToMove.POSITION], OPERATION.TRANSLATE, false),
            new GizmoTarget("SCALE_Y",[WhatToMove.SCALE], OPERATION.SCALE_Y, false)]
            , true);

        MoveList[(int)MoveType.TriggerZone_Point2_Move_PosXYZ_ScaleY] = new ManipulationTarget(
            "TriggerZone Point 2: Squad and Vertical = Position All; Horizontal [1] = Height; Gizmo = Translate And Scale Y",
            MoveType.TriggerZone_Point2_Move_PosXYZ_ScaleY,
            MoveObjFlags.SquareMoveTriggerZonePointAnyXZ_VerticalMoveTriggerZoneY_Horizontal1ChangeTriggerZoneHeight_Horizontal23None,
            SelectedSubObjType.__TRIGGERZONE_CORNER_2,
            [new GizmoTarget("COMBO",[WhatToMove.POSITION, WhatToMove.SCALE], OPERATION.TRANSLATE | OPERATION.SCALE_Y, false),
            new GizmoTarget("TRANSLATE",[WhatToMove.POSITION], OPERATION.TRANSLATE, false),
            new GizmoTarget("SCALE_Y", [WhatToMove.SCALE],OPERATION.SCALE_Y, false)]
            , true);

        MoveList[(int)MoveType.TriggerZone_Point3_Move_PosXYZ_ScaleY] = new ManipulationTarget(
            "TriggerZone Point 3: Squad and Vertical = Position All; Horizontal [1] = Height; Gizmo = Translate And Scale Y",
            MoveType.TriggerZone_Point3_Move_PosXYZ_ScaleY,
            MoveObjFlags.SquareMoveTriggerZonePointAnyXZ_VerticalMoveTriggerZoneY_Horizontal1ChangeTriggerZoneHeight_Horizontal23None,
            SelectedSubObjType.__TRIGGERZONE_CORNER_3,
            [new GizmoTarget("COMBO", [WhatToMove.POSITION, WhatToMove.SCALE],OPERATION.TRANSLATE | OPERATION.SCALE_Y, false),
            new GizmoTarget("TRANSLATE",[WhatToMove.POSITION], OPERATION.TRANSLATE, false),
            new GizmoTarget("SCALE_Y",[WhatToMove.SCALE], OPERATION.SCALE_Y, false)]
            , true);

        MoveList[(int)MoveType.TriggerZone_PointAny_Move_PosXYZ_ScaleY] = new ManipulationTarget(
            "TriggerZone Point Any: Squad and Vertical = Position All; Horizontal [1] = Height; Gizmo = Translate And Scale Y",
            MoveType.TriggerZone_PointAny_Move_PosXYZ_ScaleY,
            MoveObjFlags.SquareMoveTriggerZonePointAnyXZ_VerticalMoveTriggerZoneY_Horizontal1ChangeTriggerZoneHeight_Horizontal23None,
            SelectedSubObjType.NONE,
            [new GizmoTarget("COMBO",[WhatToMove.POSITION, WhatToMove.SCALE], OPERATION.TRANSLATE | OPERATION.SCALE_Y, false),
            new GizmoTarget("TRANSLATE",[WhatToMove.POSITION], OPERATION.TRANSLATE, false),
            new GizmoTarget("SCALE_Y", [WhatToMove.SCALE],OPERATION.SCALE_Y, false)]
            );

        MoveList[(int)MoveType.TriggerZone_Wall01_Move_PosXYZ_HeightScaleYZ] = new ManipulationTarget(
            "TriggerZone Wall 01: Squad and Vertical = Position All; Horizontal [1] = Height; Horizontal [2] = Scale Narrow Side; Horizontal [3] = Scale Front Face; Gizmo = Translate And Scale Y",
            MoveType.TriggerZone_Wall01_Move_PosXYZ_HeightScaleYZ,
            MoveObjFlags.SquareMoveTriggerZoneWallAnyXZ_VerticalMoveTriggerZoneY_Horizontal1ChangeTriggerZoneHeight_Horizontal2WallScaleNarrowSide_Horizontal3WallScaleFront,
            SelectedSubObjType.__TRIGGERZONE_WALL_01,
            [new GizmoTarget("COMBO", [WhatToMove.POSITION, WhatToMove.SCALE],OPERATION.TRANSLATE | OPERATION.SCALE_Y, false, MODE.LOCAL),
            new GizmoTarget("TRANSLATE",[WhatToMove.POSITION], OPERATION.TRANSLATE, false, MODE.LOCAL),
            new GizmoTarget("SCALE_Y",[WhatToMove.SCALE], OPERATION.SCALE_Y, false, MODE.LOCAL)]
            , true);

        MoveList[(int)MoveType.TriggerZone_Wall12_Move_PosXYZ_HeightScaleYZ] = new ManipulationTarget(
            "TriggerZone Wall 12: Squad and Vertical = Position All; Horizontal [1] = Height; Horizontal [2] = Scale Narrow Side; Horizontal [3] = Scale Front Face; Gizmo = Translate And Scale Y",
            MoveType.TriggerZone_Wall12_Move_PosXYZ_HeightScaleYZ,
            MoveObjFlags.SquareMoveTriggerZoneWallAnyXZ_VerticalMoveTriggerZoneY_Horizontal1ChangeTriggerZoneHeight_Horizontal2WallScaleNarrowSide_Horizontal3WallScaleFront,
            SelectedSubObjType.__TRIGGERZONE_WALL_12,
            [new GizmoTarget("COMBO", [WhatToMove.POSITION, WhatToMove.SCALE],OPERATION.TRANSLATE | OPERATION.SCALE_Y, false, MODE.LOCAL),
            new GizmoTarget("TRANSLATE",[WhatToMove.POSITION], OPERATION.TRANSLATE, false, MODE.LOCAL),
            new GizmoTarget("SCALE_Y",[WhatToMove.SCALE], OPERATION.SCALE_Y, false, MODE.LOCAL)]
            , true);

        MoveList[(int)MoveType.TriggerZone_Wall23_Move_PosXYZ_HeightScaleYZ] = new ManipulationTarget(
            "TriggerZone Wall 23: Squad and Vertical = Position All; Horizontal [1] = Height; Horizontal [2] = Scale Narrow Side; Horizontal [3] = Scale Front Face; Gizmo = Translate And Scale Y",
            MoveType.TriggerZone_Wall23_Move_PosXYZ_HeightScaleYZ,
            MoveObjFlags.SquareMoveTriggerZoneWallAnyXZ_VerticalMoveTriggerZoneY_Horizontal1ChangeTriggerZoneHeight_Horizontal2WallScaleNarrowSide_Horizontal3WallScaleFront,
            SelectedSubObjType.__TRIGGERZONE_WALL_23,
            [new GizmoTarget("COMBO", [WhatToMove.POSITION, WhatToMove.SCALE],OPERATION.TRANSLATE | OPERATION.SCALE_Y, false, MODE.LOCAL),
            new GizmoTarget("TRANSLATE",[WhatToMove.POSITION], OPERATION.TRANSLATE, false, MODE.LOCAL),
            new GizmoTarget("SCALE_Y",[WhatToMove.SCALE], OPERATION.SCALE_Y, false, MODE.LOCAL)]
            , true);

        MoveList[(int)MoveType.TriggerZone_Wall30_Move_PosXYZ_HeightScaleYZ] = new ManipulationTarget(
            "TriggerZone Wall 30: Squad and Vertical = Position All; Horizontal [1] = Height; Horizontal [2] = Scale Narrow Side; Horizontal [3] = Scale Front Face; Gizmo = Translate And Scale Y",
            MoveType.TriggerZone_Wall30_Move_PosXYZ_HeightScaleYZ,
            MoveObjFlags.SquareMoveTriggerZoneWallAnyXZ_VerticalMoveTriggerZoneY_Horizontal1ChangeTriggerZoneHeight_Horizontal2WallScaleNarrowSide_Horizontal3WallScaleFront,
            SelectedSubObjType.__TRIGGERZONE_WALL_30,
            [new GizmoTarget("COMBO", [WhatToMove.POSITION, WhatToMove.SCALE],OPERATION.TRANSLATE | OPERATION.SCALE_Y, false, MODE.LOCAL),
            new GizmoTarget("TRANSLATE",[WhatToMove.POSITION], OPERATION.TRANSLATE, false, MODE.LOCAL),
            new GizmoTarget("SCALE_Y",[WhatToMove.SCALE], OPERATION.SCALE_Y, false, MODE.LOCAL)]
            , true);

        MoveList[(int)MoveType.TriggerZone_WallAny_Move_PosXYZ_HeightScaleYZ] = new ManipulationTarget(
            "TriggerZone Wall Any: Squad and Vertical = Position All; Horizontal [1] = Height; Horizontal [2] = Scale Narrow Side; Horizontal [3] = Scale Front Face; Gizmo = Translate And Scale Y",
            MoveType.TriggerZone_WallAny_Move_PosXYZ_HeightScaleYZ,
            MoveObjFlags.SquareMoveTriggerZoneWallAnyXZ_VerticalMoveTriggerZoneY_Horizontal1ChangeTriggerZoneHeight_Horizontal2WallScaleNarrowSide_Horizontal3WallScaleFront,
            SelectedSubObjType.NONE,
            [new GizmoTarget("COMBO", [WhatToMove.POSITION, WhatToMove.SCALE],OPERATION.TRANSLATE | OPERATION.SCALE_Y, false, MODE.LOCAL),
            new GizmoTarget("TRANSLATE",[WhatToMove.POSITION], OPERATION.TRANSLATE, false, MODE.LOCAL),
            new GizmoTarget("SCALE_Y",[WhatToMove.SCALE], OPERATION.SCALE_Y, false, MODE.LOCAL)]
            );

        MoveList[(int)MoveType.TriggerZone_4P_Floor_Move_PosXYZ_Height_RotY_Scale] = new ManipulationTarget(
            "TriggerZone Box [Floor]: Squad and Vertical = Position All; Horizontal[1] = Height; Horizontal[2] = Rotation Y; Horizontal[3] = Scale Sides; Gizmo = Translate, Rotation Y And Scale;",
            MoveType.TriggerZone_4P_Floor_Move_PosXYZ_Height_RotY_Scale,
            MoveObjFlags.SquareMoveTriggerZoneAllPointsXZ_VerticalMoveTriggerZoneY_Horizontal1ChangeTriggerZoneHeight_Horizontal2RotationZoneY_Horizontal3ScaleAll,
            SelectedSubObjType.__TRIGGERZONE_FLOOR,
            [new GizmoTarget("COMBO", [WhatToMove.POSITION, WhatToMove.ANGLE, WhatToMove.SCALE], OPERATION.TRANSLATE | OPERATION.SCALE_Y | OPERATION.SCALE_Z | OPERATION.ROTATE_Y, false),
            new GizmoTarget("TRANSLATE", [WhatToMove.POSITION], OPERATION.TRANSLATE, false),
            new GizmoTarget("ROTATION_Y_AND_SCALE_YZ", [WhatToMove.SCALE, WhatToMove.ANGLE], OPERATION.SCALE_Y | OPERATION.SCALE_Z | OPERATION.ROTATE_Y, false)]
            , true);

        MoveList[(int)MoveType.TriggerZone_4P_Top_Move_PosXYZ_Height_RotY_Scale] = new ManipulationTarget(
            "TriggerZone Box [Top]: Squad and Vertical = Position All; Horizontal[1] = Height; Horizontal[2] = Rotation Y; Horizontal[3] = Scale Sides; Gizmo = Translate, Rotation Y And Scale;",
            MoveType.TriggerZone_4P_Top_Move_PosXYZ_Height_RotY_Scale,
            MoveObjFlags.SquareMoveTriggerZoneAllPointsXZ_VerticalMoveTriggerZoneY_Horizontal1ChangeTriggerZoneHeight_Horizontal2RotationZoneY_Horizontal3ScaleAll,
            SelectedSubObjType.__TRIGGERZONE_TOP,
            [new GizmoTarget("COMBO", [WhatToMove.POSITION, WhatToMove.ANGLE, WhatToMove.SCALE], OPERATION.TRANSLATE | OPERATION.SCALE_Y | OPERATION.SCALE_Z | OPERATION.ROTATE_Y, false),
            new GizmoTarget("TRANSLATE", [WhatToMove.POSITION], OPERATION.TRANSLATE, false),
            new GizmoTarget("ROTATION_Y_AND_SCALE_YZ", [WhatToMove.SCALE, WhatToMove.ANGLE], OPERATION.SCALE_Y | OPERATION.SCALE_Z | OPERATION.ROTATE_Y, false)]
            , true);
        #endregion

        #region combo ItemObj e QuadObj

        MoveList[(int)MoveType.Item_Obj_And_TZ_Move_PosXYZ] = new ManipulationTarget(
            "TriggerZone + Item: Squad and Vertical = Position; Gizmo = Translate;",
            MoveType.Item_Obj_And_TZ_Move_PosXYZ,
            MoveObjFlags.AllMoveXYZ_Horizontal123None,
            SelectedSubObjType.MAIN_OBJ | SelectedSubObjType.__SPECIAL_ITEM,
            [new GizmoTarget(string.Empty, [WhatToMove.POSITION], OPERATION.TRANSLATE, false)]
            , true);

        MoveList[(int)MoveType.Item_Obj_Move_PosXYZ_RotationXY] = new ManipulationTarget(
            "Item: Squad and Vertical = Position; Horizontal [12] = Rotation XY; Gizmo = Translate And Rotation XY;",
            MoveType.Item_Obj_Move_PosXYZ_RotationXY,
            MoveObjFlags.SquareMoveObjXZ_VerticalMoveObjY_Horizontal12RotationObjXY_Horizontal3None,
            SelectedSubObjType.__SPECIAL_ITEM,
            [new GizmoTarget("COMBO", [WhatToMove.POSITION, WhatToMove.ANGLE],OPERATION.TRANSLATE | OPERATION.ROTATE_X | OPERATION.ROTATE_Y, false),
            new GizmoTarget("TRANSLATE",[WhatToMove.POSITION], OPERATION.TRANSLATE, false),
            new GizmoTarget("ROTATE_XY", [WhatToMove.ANGLE], OPERATION.ROTATE_X | OPERATION.ROTATE_Y, false)]
            , true);

        MoveList[(int)MoveType.ItemAuraPos_Move_PosXYZ] = new ManipulationTarget(
            "Aura: Squad and Vertical = Position; Gizmo = Translate;",
            MoveType.ItemAuraPos_Move_PosXYZ,
            MoveObjFlags.SquareMoveObjXZ_VerticalMoveObjY_Horizontal123None,
            SelectedSubObjType.__SPECIAL_AURA,
            [new GizmoTarget(string.Empty, [WhatToMove.POSITION], OPERATION.TRANSLATE, false)]
            , true);

        MoveList[(int)MoveType.Quad_Obj_And_TZ_Move_PosXYZ] = new ManipulationTarget(
            "TriggerZone + QuadCustom: Squad and Vertical = Position; Gizmo = Translate;",
            MoveType.Quad_Obj_And_TZ_Move_PosXYZ,
            MoveObjFlags.AllMoveXYZ_Horizontal123None,
            SelectedSubObjType.MAIN_OBJ | SelectedSubObjType.__SPECIAL_ITEM,
            [new GizmoTarget(string.Empty, [WhatToMove.POSITION], OPERATION.TRANSLATE, false)]
            , true);

        MoveList[(int)MoveType.Quad_Obj_Move_PosXYZ_RotXYZ] = new ManipulationTarget(
            "QuadCustom: Squad and Vertical = Position; Horizontal [123] = Rotation XYZ; Gizmo = Translate And Rotation;",
            MoveType.Quad_Obj_Move_PosXYZ_RotXYZ,
            MoveObjFlags.SquareMoveObjXZ_VerticalMoveObjY_Horizontal123RotationObjXYZ,
            SelectedSubObjType.__SPECIAL_ITEM,
            [new GizmoTarget("COMBO", [WhatToMove.POSITION, WhatToMove.ANGLE],OPERATION.TRANSLATE | OPERATION.ROTATE),
            new GizmoTarget("TRANSLATE",[WhatToMove.POSITION], OPERATION.TRANSLATE),
            new GizmoTarget("ROTATE", [WhatToMove.ANGLE],OPERATION.ROTATE)]
            , true);

        MoveList[(int)MoveType.Combo_Obj_And_TZ_Move_PosXYZ] = new ManipulationTarget(
            "TriggerZone + Any Obj: Squad and Vertical = Position; Gizmo = Translate;",
            MoveType.Combo_Obj_And_TZ_Move_PosXYZ,
            MoveObjFlags.AllMoveXYZ_Horizontal123None,
            SelectedSubObjType.MAIN_OBJ | SelectedSubObjType.__SPECIAL_ITEM,
            [new GizmoTarget(string.Empty, [WhatToMove.POSITION], OPERATION.TRANSLATE, false)]
            , true);

        MoveList[(int)MoveType.Quad_Obj_Move_ScaleAll_SPECIAL_ITEM] = new ManipulationTarget(
            "QuadCustom: Vertical = Scale All; Horizontal [123] = Scale XYZ; Gizmo = Scale",
            MoveType.Quad_Obj_Move_ScaleAll_SPECIAL_ITEM,
            MoveObjFlags.SquareNone_VerticalScaleObjAll_Horizontal123ScaleObjXYZ,
            SelectedSubObjType.__SPECIAL_ITEM,
            [new GizmoTarget(string.Empty, [WhatToMove.SCALE], OPERATION.SCALE, false, MODE.LOCAL)]
            , true);

        #endregion

        #region LIT

        MoveList[(int)MoveType.LIT_First_Obj_Move_PosXYZ_ScaleX] = new ManipulationTarget(
            "LIT: Squad and Vertical = Position; Horizontal [1] = Scale Radius; Gizmo = Translate And Scale Radius;", 
            MoveType.LIT_First_Obj_Move_PosXYZ_ScaleX, 
            MoveObjFlags.SquareMoveObjXZ_VerticalMoveObjY_Horizontal1ScaleX_Horizontal2None_Horizontal3None,
            SelectedSubObjType.MAIN_OBJ,
            [new GizmoTarget("COMBO", [WhatToMove.POSITION, WhatToMove.SCALE], OPERATION.TRANSLATE | OPERATION.SCALE_X, false),
            new GizmoTarget("TRANSLATE", [WhatToMove.POSITION], OPERATION.TRANSLATE, false),
            new GizmoTarget("SCALE_RADIUS", [WhatToMove.SCALE], OPERATION.SCALE_X, false)]
            , true);
        
        MoveList[(int)MoveType.LIT_Spot_Obj_Move_PosXYZ_RotXYZ_ScaleXY] = new ManipulationTarget(
            "LIT SPOT: Squad and Vertical = Position; Horizontal [123] = Rotation XYZ; Gizmo = Translate, Rotation And Scale XY;", 
            MoveType.LIT_Spot_Obj_Move_PosXYZ_RotXYZ_ScaleXY, 
            MoveObjFlags.SquareMoveObjXZ_VerticalMoveObjY_Horizontal123RotationObjXYZ,
            SelectedSubObjType.MAIN_OBJ,
            [new GizmoTarget("COMBO", [WhatToMove.POSITION, WhatToMove.ANGLE, WhatToMove.SCALE], OPERATION.TRANSLATE | OPERATION.SCALE_X | OPERATION.SCALE_Y | OPERATION.ROTATE),
            new GizmoTarget("TRANSLATE", [WhatToMove.POSITION], OPERATION.TRANSLATE),
            new GizmoTarget("ROTATE_AND_SCALE_XY", [WhatToMove.ANGLE, WhatToMove.SCALE], OPERATION.SCALE_X | OPERATION.SCALE_Y | OPERATION.ROTATE)]
            , true);
        
        MoveList[(int)MoveType.LIT_Second_Obj_Move_PosXYZ] = new ManipulationTarget(
            "LIT SECOND: Squad and Vertical = Position; Gizmo = Translate;", 
            MoveType.LIT_Second_Obj_Move_PosXYZ, 
            MoveObjFlags.SquareMoveObjXZ_VerticalMoveObjY_Horizontal123None,
            SelectedSubObjType.__SECOND_OBJ,
            [new GizmoTarget(string.Empty, [WhatToMove.POSITION], OPERATION.TRANSLATE, false)]
            , true);
        
        // combo first e second lit obj
        MoveList[(int)MoveType.LIT_Combo_Obj_Move_PosXYZ] = new ManipulationTarget(
            "LIT COMBO: Squad and Vertical = Position; Gizmo = Translate;", 
            MoveType.LIT_Combo_Obj_Move_PosXYZ, 
            MoveObjFlags.SquareMoveObjXZ_VerticalMoveObjY_Horizontal123None,
            SelectedSubObjType.MAIN_OBJ | SelectedSubObjType.__SECOND_OBJ,
            [new GizmoTarget(string.Empty, [WhatToMove.POSITION], OPERATION.TRANSLATE, false)]
            , true);

        #endregion

        #region CAM

        MoveList[(int)MoveType.CAM_Table2_Move_PosXYZ_RotY_HeightScaleYZ] = new ManipulationTarget(
           "CAM TABLE2: Squad and Vertical = Position All; Horizontal[1] = Height; Horizontal[2] = Rotation Y; Horizontal[3] = Scale Sides; Gizmo = Translate, Rotation Z And Scale YZ;",
           MoveType.CAM_Table2_Move_PosXYZ_RotY_HeightScaleYZ,
           MoveObjFlags.CAM__SquareMoveObjXZ__VerticalMoveObjY__Horizontal1CAMZoneHeight__Horizontal2RotationObjY__Horizontal3CAMZoneScaleSides,
           SelectedSubObjType.MAIN_OBJ,
           [new GizmoTarget("COMBO",[WhatToMove.POSITION, WhatToMove.ANGLE, WhatToMove.SCALE], OPERATION.TRANSLATE | OPERATION.ROTATE_Y | OPERATION.SCALE_Y | OPERATION.SCALE_Z, false),
           new GizmoTarget("TRANSLATE", [WhatToMove.POSITION],OPERATION.TRANSLATE, false),
           new GizmoTarget("ROTATION_Y_AND_SCALE_YZ",[WhatToMove.SCALE, WhatToMove.ANGLE], OPERATION.ROTATE_Y | OPERATION.SCALE_Y | OPERATION.SCALE_Z, false)]
           , true);

        MoveList[(int)MoveType.CAM_TZ_Point_Move_PosXYZ] = new ManipulationTarget(
            "CAM TZ POINT: Squad and Vertical = Position; Gizmo = Translate;",
            MoveType.CAM_TZ_Point_Move_PosXYZ,
            MoveObjFlags.SquareMoveObjXZ_VerticalMoveObjY_Horizontal123None,
            SelectedSubObjType.MAIN_OBJ,
            [new GizmoTarget(string.Empty, [WhatToMove.POSITION], OPERATION.TRANSLATE, false)]
            , true);

        MoveList[(int)MoveType.CAM_TZ_Wall_Move_PosXYZ_Scale] = new ManipulationTarget(
            "CAM TZ WALL: Squad and Vertical = Position All; Horizontal[1] = Height; Gizmo = Translate And Scale Y;",
            MoveType.CAM_TZ_Wall_Move_PosXYZ_Scale,
            MoveObjFlags.CAM_ZONE_WALL__SquareMoveObjXZ__VerticalMoveObjY__Horizontal1_CAM_Zone_Height__Horizontal2None__Horizontal3None,
            SelectedSubObjType.__SECOND_OBJ,
            [new GizmoTarget("COMBO",[WhatToMove.POSITION, WhatToMove.SCALE], OPERATION.TRANSLATE | OPERATION.SCALE_Y , false, MODE.LOCAL),
            new GizmoTarget("TRANSLATE", [WhatToMove.POSITION],OPERATION.TRANSLATE, false, MODE.LOCAL),
            new GizmoTarget("SCALE_Y",[WhatToMove.SCALE], OPERATION.SCALE_Y , false, MODE.LOCAL)]
            , true);

        MoveList[(int)MoveType.CAM_Camera_Obj_Move_PosXYZ_Rot_XYZ_Scale_Z] = new ManipulationTarget(
            "CAM CAMERA: Squad and Vertical = Position; Horizontal [1] = Pitch; Horizontal [2] = Yaw; Horizontal [3] = Roll; Gizmo = Translate And Scale Z (Fov);", 
            MoveType.CAM_Camera_Obj_Move_PosXYZ_Rot_XYZ_Scale_Z,
            MoveObjFlags.SquareMoveObjXZ_VerticalMoveObjY_Horizontal123RotationObjXYZ,
            SelectedSubObjType.MAIN_OBJ,
            [new GizmoTarget("TRANSLATE", [WhatToMove.POSITION], OPERATION.TRANSLATE),
            new GizmoTarget("SCALE_Z", [WhatToMove.SCALE], OPERATION.SCALE_Z, false, MODE.LOCAL)]
            , true);
        
        MoveList[(int)MoveType.CAM_Subpart_Move_PosXYZ] = new ManipulationTarget(
            "CAM SUBPART: Squad and Vertical = Position; Gizmo = Translate;", 
            MoveType.CAM_Subpart_Move_PosXYZ,
            MoveObjFlags.SquareMoveObjXZ_VerticalMoveObjY_Horizontal123None,
            SelectedSubObjType.MAIN_OBJ,
            [new GizmoTarget(string.Empty, [WhatToMove.POSITION], OPERATION.TRANSLATE, false)]
            , true);

        #endregion

     
    }


    /// <summary>
    /// função chamada quando o usario muda de opção no comboBox na ViewportToolstrip
    /// </summary>
    public static void ChangeSelectedSubObjOnChangeOptionInViewportToolstrip(MoveType newMoveTypeSelect) 
    {
        if (MoveList[(int)newMoveTypeSelect].UseDefaultSelectObjs)
        {
            var DefaultSelectObjs = MoveList[(int)newMoveTypeSelect].DefaultSelectObjs;
            var newSub = MakeSubObjTypeArrBuffer(DefaultSelectObjs);

            foreach (var key in SceneManager.SelectedTreeView.SelectedNodes.Keys)
            {
                var cont = SceneManager.SelectedTreeView.SelectedNodes[key];

                cont.Obj.SubObjectType = DefaultSelectObjs;
                cont.Sub = newSub;
                SceneManager.SelectedTreeView.SelectedNodes[key] = cont;
            }

            var lastSelectedObj = SceneManager.SelectedTreeView.LastSelectedObj;
            if (lastSelectedObj.HasValue)
            {
                var val = lastSelectedObj.Value;
                val.SubObjectType = DefaultSelectObjs;
                SceneManager.SelectedTreeView.LastSelectedObj = val;
            }

            SceneManager.SelectedTreeView.LastSelectedSubObjType = newSub.GetLast();
        }

        Viewport3D.UpdateSceneGL();
        ViewportPanel.To_Want_Update_OrbitCamera();

        OnSelectionChanged();
    }

    private static SubObjTypeArrBuffer MakeSubObjTypeArrBuffer(SelectedSubObjType selectedSubObjs) 
    {
        SubObjTypeArrBuffer buffer = new SubObjTypeArrBuffer();

        if (selectedSubObjs.HasFlagFast(SelectedSubObjType.__TRIGGERZONE_FLOOR))
        {
            buffer.Add(SubObjType.__TRIGGERZONE_FLOOR);
        }
        if (selectedSubObjs.HasFlagFast(SelectedSubObjType.__TRIGGERZONE_TOP))
        {
            buffer.Add(SubObjType.__TRIGGERZONE_TOP);
        }
        if (selectedSubObjs.HasFlagFast(SelectedSubObjType.__TRIGGERZONE_CORNER_0))
        {
            buffer.Add(SubObjType.__TRIGGERZONE_CORNER_0);
        }
        if (selectedSubObjs.HasFlagFast(SelectedSubObjType.__TRIGGERZONE_CORNER_1))
        {
            buffer.Add(SubObjType.__TRIGGERZONE_CORNER_1);
        }
        if (selectedSubObjs.HasFlagFast(SelectedSubObjType.__TRIGGERZONE_CORNER_2))
        {
            buffer.Add(SubObjType.__TRIGGERZONE_CORNER_2);
        }
        if (selectedSubObjs.HasFlagFast(SelectedSubObjType.__TRIGGERZONE_CORNER_3))
        {
            buffer.Add(SubObjType.__TRIGGERZONE_CORNER_3);
        }
        if (selectedSubObjs.HasFlagFast(SelectedSubObjType.__TRIGGERZONE_WALL_01))
        {
            buffer.Add(SubObjType.__TRIGGERZONE_WALL_01);
        }
        if (selectedSubObjs.HasFlagFast(SelectedSubObjType.__TRIGGERZONE_WALL_12))
        {
            buffer.Add(SubObjType.__TRIGGERZONE_WALL_12);
        }
        if (selectedSubObjs.HasFlagFast(SelectedSubObjType.__TRIGGERZONE_WALL_23))
        {
            buffer.Add(SubObjType.__TRIGGERZONE_WALL_23);
        }
        if (selectedSubObjs.HasFlagFast(SelectedSubObjType.__TRIGGERZONE_WALL_30))
        {
            buffer.Add(SubObjType.__TRIGGERZONE_WALL_30);
        }
        if (selectedSubObjs.HasFlagFast(SelectedSubObjType.__SPECIAL_AURA))
        {
            buffer.Add(SubObjType.__SPECIAL_AURA);
        }
        if (selectedSubObjs.HasFlagFast(SelectedSubObjType.__SECOND_OBJ))
        {
            buffer.Add(SubObjType.__SECOND_OBJ);
        }
        if (selectedSubObjs.HasFlagFast(SelectedSubObjType.MAIN_OBJ))
        {
            buffer.Add(SubObjType.MAIN_OBJ);
        }
        if (selectedSubObjs.HasFlagFast(SelectedSubObjType.__SPECIAL_ITEM))
        {
            buffer.Add(SubObjType.__SPECIAL_ITEM);
        }

        return buffer;
    }

    /// <summary>
    /// Usado quando a seleção de node muda, para o MoveControl e Gizmo
    /// </summary>
    public static void OnSelectionChanged() 
    {
        // primeiro desativa todas as opções
        for (int i = 1; i < (int)MoveType.Count; i++)
        {
            IsEnableOptionList[i] = false;
        }

        if (SceneManager.SelectedTreeView.SelectedNodes.Count == 0)
        {
            last_combo = MoveCombo.None;
            last_capacity = MoveCapacity.None;
            last_selectedSubObjs = SelectedSubObjType.NONE;
            return;
        }

        SharedScale = new OtkVector3(1000f);

        UpdateSelection();
    }

    private static MoveCombo last_combo = MoveCombo.None;
    private static MoveCapacity last_capacity = MoveCapacity.None;
    private static SelectedSubObjType last_selectedSubObjs = SelectedSubObjType.NONE;


    private static void UpdateSelection()
    {
        const MoveCombo check_Pos_RotXYZ = MoveCombo.Node_QuadCustom_OBJ | MoveCombo.Node_ESL_Enemy | MoveCombo.Node_ETS_Etcmodel | MoveCombo.Node_EFF_Entry | MoveCombo.Node_EFF_Group | MoveCombo.Node_LIT_Type_Spot;
        const MoveCombo check_Pos_RotY = MoveCombo.Node_QuadCustom_OBJ | MoveCombo.Node_ESL_Enemy | MoveCombo.Node_ETS_Etcmodel | MoveCombo.Node_EFF_Entry | MoveCombo.Node_EFF_Group | MoveCombo.Node_LIT_Type_Spot | MoveCombo.Node_ExtraSpecial_OBJ | MoveCombo.Node_EMI | MoveCombo.Node_Special_Type_03_Item;
        const MoveCombo check_Pos = MoveCombo.Node_ESL_Enemy | MoveCombo.Node_ETS_Etcmodel | MoveCombo.Node_ExtraSpecial_OBJ | MoveCombo.Node_ESE | MoveCombo.Node_EMI | MoveCombo.Node_EFF_Entry | MoveCombo.Node_EFF_Group | MoveCombo.Node_EFF_Table9 | MoveCombo.Node_LIT_Entry | MoveCombo.Node_LIT_Type_Spot | MoveCombo.Node_LIT_Type_Parallel | MoveCombo.Node_CAM_ZONE | MoveCombo.Node_CAM_TZ_POINT | MoveCombo.Node_CAM_TZ_WALL | MoveCombo.Node_CAM_CAMERA_OBJ | MoveCombo.Node_CAM_SUBPART_POSITION | MoveCombo.Node_CAM_SUBPART_TARGET | MoveCombo.Node_QuadCustom_OBJ | MoveCombo.Node_Special_Type_03_Item | MoveCombo.TriggerZone_01 | MoveCombo.TriggerZone_02 | MoveCombo.Node_TriggerZone;

        MoveCombo combo = MoveCombo.None;
        MoveCapacity capacity = MoveCapacity.None;
        SelectedSubObjType selectedSubObjs = SelectedSubObjType.NONE;

        int nodeCount = SceneManager.SelectedTreeView.SelectedNodes.Count;
        if (nodeCount > 0)
        {
            foreach (var (Node, Obj, Sub) in SceneManager.SelectedTreeView.SelectedNodes.Values)
            {
                var parent = Node.Parent;
                if (parent is INodeMoveMethods nodeMoveMethods) 
                {
                    var flags = nodeMoveMethods.MoveMethods().ReturnMoveCapacity(Node.ObjLineRef, Obj.SubObjectType);
                    combo |= flags.combo;
                    capacity |= flags.capacity;
                    selectedSubObjs |= Obj.SubObjectType;
                }
            }

            combo -= MoveCombo.None;

            // triggerZone

            //POINT
            bool HasPoint0 = selectedSubObjs.HasFlagFast(SelectedSubObjType.__TRIGGERZONE_CORNER_0);
            bool HasPoint1 = selectedSubObjs.HasFlagFast(SelectedSubObjType.__TRIGGERZONE_CORNER_1);
            bool HasPoint2 = selectedSubObjs.HasFlagFast(SelectedSubObjType.__TRIGGERZONE_CORNER_2);
            bool HasPoint3 = selectedSubObjs.HasFlagFast(SelectedSubObjType.__TRIGGERZONE_CORNER_3);
            
            bool HasMultiPoint =
                   (HasPoint0 && HasPoint1)
                || (HasPoint0 && HasPoint2)
                || (HasPoint0 && HasPoint3)
                || (HasPoint1 && HasPoint2)
                || (HasPoint1 && HasPoint3)
                || (HasPoint2 && HasPoint3);

            if (HasMultiPoint && combo.HasAtLeastOneFlagFast(MoveCombo.Node_TriggerZone | MoveCombo.TriggerZone_01 | MoveCombo.TriggerZone_02))
            {
                capacity |= MoveCapacity.__HasTzMultiPoints;
            }

            if (HasMultiPoint && combo.HasAtLeastOneFlagFast(MoveCombo.Node_ExtraSpecial_AshleyHidingZone))
            {
                capacity |= MoveCapacity.__AshleyMultiPoint;
            }

            bool HasAnyPoint = HasPoint0 | HasPoint1 | HasPoint2 | HasPoint3;
            if (HasAnyPoint && combo.HasAtLeastOneFlagFast(MoveCombo.Node_ExtraSpecial_AshleyHidingZone) && selectedSubObjs.HasAtLeastOneFlagFast(SelectedSubObjType.__SECOND_OBJ | SelectedSubObjType.MAIN_OBJ))
            {
                capacity |= MoveCapacity.DisableMoveObject;
            }

            //WALL
            bool HasWall0 = selectedSubObjs.HasFlagFast(SelectedSubObjType.__TRIGGERZONE_WALL_01);
            bool HasWall1 = selectedSubObjs.HasFlagFast(SelectedSubObjType.__TRIGGERZONE_WALL_12);
            bool HasWall2 = selectedSubObjs.HasFlagFast(SelectedSubObjType.__TRIGGERZONE_WALL_23);
            bool HasWall3 = selectedSubObjs.HasFlagFast(SelectedSubObjType.__TRIGGERZONE_WALL_30);

            bool HasMultiWall =
                   (HasWall0 && HasWall1)
                || (HasWall0 && HasWall2)
                || (HasWall0 && HasWall3)
                || (HasWall1 && HasWall2)
                || (HasWall1 && HasWall3)
                || (HasWall2 && HasWall3);

            if (HasMultiWall)
            {
                capacity |= MoveCapacity.__HasTzMultiWall;
            }

            //--- outro

            if (combo.HasFlagFast(MoveCombo.Node_EFF_Entry | MoveCombo.Node_EFF_Group)) // pode dar incompatibilidade ao mover
            {
                combo |= MoveCombo.DisableMoveObject;
            }

            if (combo.HasFlagFast(MoveCombo.Node_Special_Type_03_Item) && selectedSubObjs.HasFlagFast(SelectedSubObjType.__SPECIAL_ITEM | SelectedSubObjType.__SPECIAL_AURA))
            {
                combo |= MoveCombo.DisableMoveObject;
            }

            if (combo.HasFlagFast(MoveCombo.Node_Special_Type_03_Item) && selectedSubObjs.HasFlagFast(SelectedSubObjType.__SPECIAL_ITEM)
                && selectedSubObjs.HasAtLeastOneFlagFast(SelectedSubObjType.Z_ANY_WALL_PARTS | SelectedSubObjType.Z_ANY_POINT_PARTS | SelectedSubObjType.__TRIGGERZONE_TOP | SelectedSubObjType.__TRIGGERZONE_FLOOR))
            {
                combo |= MoveCombo.DisableMoveObject;
            }

            if (combo.HasFlagFast(MoveCombo.Node_Special_Type_03_Item) && selectedSubObjs.HasFlagFast(SelectedSubObjType.__SPECIAL_AURA)
                && selectedSubObjs.HasAtLeastOneFlagFast(SelectedSubObjType.Z_ANY_WALL_PARTS | SelectedSubObjType.Z_ANY_POINT_PARTS | SelectedSubObjType.__TRIGGERZONE_TOP | SelectedSubObjType.__TRIGGERZONE_FLOOR | SelectedSubObjType.MAIN_OBJ))
            {
                combo |= MoveCombo.DisableMoveObject;
            }

            if (combo.HasFlagFast(MoveCombo.Node_QuadCustom_OBJ) && selectedSubObjs.HasFlagFast(SelectedSubObjType.__SPECIAL_ITEM)
                && selectedSubObjs.HasAtLeastOneFlagFast(SelectedSubObjType.Z_ANY_WALL_PARTS | SelectedSubObjType.Z_ANY_POINT_PARTS | SelectedSubObjType.__TRIGGERZONE_TOP | SelectedSubObjType.__TRIGGERZONE_FLOOR))
            {
                combo |= MoveCombo.DisableMoveObject;
            }

            if (combo.HasFlagFast(MoveCombo.Node_TriggerZone) && selectedSubObjs.HasFlagFast(SelectedSubObjType.__TRIGGERZONE_FLOOR | SelectedSubObjType.__TRIGGERZONE_TOP))
            {
                combo |= MoveCombo.DisableMoveObject;
            }

            if (combo.HasFlagFast(MoveCombo.DisableMoveObject) || capacity.HasFlagFast(MoveCapacity.DisableMoveObject))
            {
                combo = MoveCombo.DisableMoveObject;
                capacity = MoveCapacity.DisableMoveObject;
            }

        }

        //ConsoleLog.Add($"combos: {combo}, selectedObjs: {selectedSubObjs}, capacity: {capacity}");

        if (combo == MoveCombo.None || combo == MoveCombo.DisableMoveObject)
        {
            IsEnableOptionList[(int)MoveType.NoneOperation] = true;
        }
        else if (combo == MoveCombo.Node_ESL_Enemy) // Node ESL
        {
            IsEnableOptionList[(int)MoveType.Obj_Move_PosXYZ_RotXYZ] = true;
            IsEnableOptionList[(int)MoveType.Obj_Move_PosXYZ_RotY] = true;
        }
        else if (combo == MoveCombo.Node_ETS_Etcmodel) // Node ETS
        {
            IsEnableOptionList[(int)MoveType.Obj_Move_PosXYZ_RotXYZ] = true;
            IsEnableOptionList[(int)MoveType.ETS_Obj_Move_ScaleAll_MAIN_OBJ] = true;
        }
        else if (combo == MoveCombo.Node_EMI) // Node EMI
        {
            IsEnableOptionList[(int)MoveType.Obj_Move_PosXYZ_RotY] = true;
        }
        else if (combo == MoveCombo.Node_ESE) // Node ESE
        {
            IsEnableOptionList[(int)MoveType.Obj_Move_PosXYZ] = true;
        }

        //EFF
        else if (combo == MoveCombo.Node_EFF_Entry || combo == MoveCombo.Node_EFF_Group) // NODE EFF Entry // NODE EFF Group
        {
            IsEnableOptionList[(int)MoveType.Obj_Move_PosXYZ_RotXYZ] = true;
        }
        else if (combo == MoveCombo.Node_EFF_Table9)
        {
            IsEnableOptionList[(int)MoveType.Obj_Move_PosXYZ] = true;
        }

        //LIT
        else if (combo == MoveCombo.Node_LIT_Type_Spot)
        {
            IsEnableOptionList[(int)MoveType.LIT_Spot_Obj_Move_PosXYZ_RotXYZ_ScaleXY] = true;
        }
        else if (combo == MoveCombo.Node_LIT_Type_Parallel)
        {
            IsEnableOptionList[(int)MoveType.LIT_First_Obj_Move_PosXYZ_ScaleX] = true;
            IsEnableOptionList[(int)MoveType.LIT_Second_Obj_Move_PosXYZ] = true;
            IsEnableOptionList[(int)MoveType.LIT_Combo_Obj_Move_PosXYZ] = true;
        }
        else if (combo == MoveCombo.Node_LIT_Entry)
        {
            IsEnableOptionList[(int)MoveType.LIT_First_Obj_Move_PosXYZ_ScaleX] = true;
        }
        else if (combo == (MoveCombo.Node_LIT_Type_Spot | MoveCombo.Node_LIT_Entry) 
              || combo == (MoveCombo.Node_LIT_Type_Parallel | MoveCombo.Node_LIT_Entry)
              || combo == (MoveCombo.Node_LIT_Type_Parallel | MoveCombo.Node_LIT_Type_Spot)
              || combo == (MoveCombo.Node_LIT_Type_Parallel | MoveCombo.Node_LIT_Type_Spot | MoveCombo.Node_LIT_Entry)
            )
        {
            if (selectedSubObjs == SelectedSubObjType.MAIN_OBJ)
            {
                IsEnableOptionList[(int)MoveType.LIT_First_Obj_Move_PosXYZ_ScaleX] = true;
            }
            else if (selectedSubObjs.HasFlagFast(SelectedSubObjType.__SECOND_OBJ))
            {
                IsEnableOptionList[(int)MoveType.Obj_Move_PosXYZ] = true;
            }
        }


        //CAM

        else if (combo == MoveCombo.Node_CAM_ZONE)
        {
            IsEnableOptionList[(int)MoveType.CAM_Table2_Move_PosXYZ_RotY_HeightScaleYZ] = true;
        }
        else if (combo == MoveCombo.Node_CAM_TZ_POINT || combo == MoveCombo.Node_CAM_TZ_WALL)
        {
            IsEnableOptionList[(int)MoveType.CAM_TZ_Point_Move_PosXYZ] = true;
            IsEnableOptionList[(int)MoveType.CAM_TZ_Wall_Move_PosXYZ_Scale] = true;
        }
        else if (combo == MoveCombo.Node_CAM_CAMERA_OBJ)
        {
            IsEnableOptionList[(int)MoveType.CAM_Camera_Obj_Move_PosXYZ_Rot_XYZ_Scale_Z] = true;
        }
        else if (combo == MoveCombo.Node_CAM_SUBPART_POSITION
           || combo == MoveCombo.Node_CAM_SUBPART_TARGET
           || combo == (MoveCombo.Node_CAM_SUBPART_POSITION | MoveCombo.Node_CAM_SUBPART_TARGET))
        {
            IsEnableOptionList[(int)MoveType.CAM_Subpart_Move_PosXYZ] = true;
        }

        //------

        else if (combo == MoveCombo.Node_ExtraSpecial_OBJ)
        {
            IsEnableOptionList[(int)MoveType.Obj_Move_PosXYZ_RotY] = true;
        }
        else if (combo == MoveCombo.Node_ExtraSpecial_AshleyHidingZone)
        {
            IsEnableOptionList[(int)MoveType.Ashley_CenterMainPoint_Move_PosXYZ] = true;
            IsEnableOptionList[(int)MoveType.AshleyTZ_As_Obj_Move_PosXYZ_RotY_Scale] = true;
            IsEnableOptionList[(int)MoveType.AshleyTZ_With_CenterMainPoint_PosXYZ] = true;

            IsEnableOptionList[(int)MoveType.AshleyTZ_Point0_Move_PosXZ] = true;
            IsEnableOptionList[(int)MoveType.AshleyTZ_Point1_Move_PosXZ] = true;
            IsEnableOptionList[(int)MoveType.AshleyTZ_Point2_Move_PosXZ] = true;
            IsEnableOptionList[(int)MoveType.AshleyTZ_Point3_Move_PosXZ] = true;

            if (capacity.HasFlagFast(MoveCapacity.__AshleyMultiPoint))
            {
                IsEnableOptionList[(int)MoveType.AshleyTZ_PointAny_Move_PosXZ] = true;
            }

            if (selectedSubObjs.HasAtLeastOneFlagFast(SelectedSubObjType.MAIN_OBJ | SelectedSubObjType.__SECOND_OBJ) 
                && selectedSubObjs.HasAtLeastOneFlagFast(SelectedSubObjType.Z_ANY_POINT_PARTS))
            {
                IsEnableOptionList[(int)MoveType.NoneOperation] = true;
            }

        }

        else if (combo == MoveCombo.Node_Special_Type_03_Item)
        {
            IsEnableOptionList[(int)MoveType.Item_Obj_Move_PosXYZ_RotationXY] = true;
            IsEnableOptionList[(int)MoveType.ItemAuraPos_Move_PosXYZ] = true;
        }
        else if (combo == MoveCombo.Node_QuadCustom_OBJ)
        {
            IsEnableOptionList[(int)MoveType.Quad_Obj_Move_PosXYZ_RotXYZ] = true;
            IsEnableOptionList[(int)MoveType.Quad_Obj_Move_ScaleAll_SPECIAL_ITEM] = true;
        }

        else if (combo == (MoveCombo.TriggerZone_01 | MoveCombo.Node_TriggerZone))
        {
            if ((selectedSubObjs.HasFlagFast(SelectedSubObjType.MAIN_OBJ) && selectedSubObjs.HasAtLeastOneFlagFast(SelectedSubObjType.Z_ANY_WALL_PARTS))
              || (selectedSubObjs.HasFlagFast(SelectedSubObjType.__TRIGGERZONE_FLOOR) && selectedSubObjs.HasAtLeastOneFlagFast(SelectedSubObjType.Z_ANY_WALL_PARTS))
              || (selectedSubObjs.HasFlagFast(SelectedSubObjType.__TRIGGERZONE_TOP) && selectedSubObjs.HasAtLeastOneFlagFast(SelectedSubObjType.Z_ANY_WALL_PARTS))

               )
            {
                IsEnableOptionList[(int)MoveType.TriggerZone_Any_As_Obj_Move_PosXYZ_Height_Scale] = true;
            }

            IsEnableOptionList[(int)MoveType.TriggerZone_4P_As_Obj_Move_PosXYZ_Height_RotY_Scale] = true;
            IsEnableOptionList[(int)MoveType.TriggerZone_Point0_Move_PosXYZ_ScaleY] = true;
            IsEnableOptionList[(int)MoveType.TriggerZone_Point1_Move_PosXYZ_ScaleY] = true;
            IsEnableOptionList[(int)MoveType.TriggerZone_Point2_Move_PosXYZ_ScaleY] = true;
            IsEnableOptionList[(int)MoveType.TriggerZone_Point3_Move_PosXYZ_ScaleY] = true;
            IsEnableOptionList[(int)MoveType.TriggerZone_Wall01_Move_PosXYZ_HeightScaleYZ] = true;
            IsEnableOptionList[(int)MoveType.TriggerZone_Wall12_Move_PosXYZ_HeightScaleYZ] = true;
            IsEnableOptionList[(int)MoveType.TriggerZone_Wall23_Move_PosXYZ_HeightScaleYZ] = true;
            IsEnableOptionList[(int)MoveType.TriggerZone_Wall30_Move_PosXYZ_HeightScaleYZ] = true;
            IsEnableOptionList[(int)MoveType.TriggerZone_4P_Floor_Move_PosXYZ_Height_RotY_Scale] = true;
            IsEnableOptionList[(int)MoveType.TriggerZone_4P_Top_Move_PosXYZ_Height_RotY_Scale] = true;

            if (capacity.HasFlagFast(MoveCapacity.__HasTzMultiPoints))
            {
                if (capacity.HasFlagFast(MoveCapacity.__HasTzMultiWall))
                {
                    IsEnableOptionList[(int)MoveType.NoneOperation] = true;
                }
                else
                {
                    IsEnableOptionList[(int)MoveType.TriggerZone_PointAny_Move_PosXYZ_ScaleY] = true;
                }
            }

            if (capacity.HasFlagFast(MoveCapacity.__HasTzMultiWall))
            {
                if (capacity.HasFlagFast(MoveCapacity.__HasTzMultiPoints))
                {
                    IsEnableOptionList[(int)MoveType.NoneOperation] = true;
                }
                else
                {
                    IsEnableOptionList[(int)MoveType.TriggerZone_WallAny_Move_PosXYZ_HeightScaleYZ] = true;
                }

            }
        }
        else if (combo == (MoveCombo.TriggerZone_02 | MoveCombo.Node_TriggerZone))
        {
            IsEnableOptionList[(int)MoveType.TriggerZone_Cylinder_Move_PosXYZ_HeightScaleXY] = true;
            IsEnableOptionList[(int)MoveType.TriggerZone_Cylinder_Floor_Move_PosXYZ_HeightScaleXY] = true;
            IsEnableOptionList[(int)MoveType.TriggerZone_Cylinder_Top_Move_PosXYZ_HeightScaleXY] = true;
        }

        else if (combo == (MoveCombo.TriggerZone_02 | MoveCombo.TriggerZone_01 | MoveCombo.Node_TriggerZone))
        {
            IsEnableOptionList[(int)MoveType.TriggerZone_Any_As_Obj_Move_PosXYZ_Height_Scale] = true;
        }

        else if (combo == (MoveCombo.TriggerZone_01 | MoveCombo.Node_TriggerZone | MoveCombo.Node_Special_Type_03_Item))
        {
            IsEnableOptionList[(int)MoveType.TriggerZone_4P_As_Obj_Move_PosXYZ_Height_RotY_Scale] = true;

            if (nodeCount == 1)
            {
                IsEnableOptionList[(int)MoveType.TriggerZone_Point0_Move_PosXYZ_ScaleY] = true;
                IsEnableOptionList[(int)MoveType.TriggerZone_Point1_Move_PosXYZ_ScaleY] = true;
                IsEnableOptionList[(int)MoveType.TriggerZone_Point2_Move_PosXYZ_ScaleY] = true;
                IsEnableOptionList[(int)MoveType.TriggerZone_Point3_Move_PosXYZ_ScaleY] = true;
                IsEnableOptionList[(int)MoveType.TriggerZone_Wall01_Move_PosXYZ_HeightScaleYZ] = true;
                IsEnableOptionList[(int)MoveType.TriggerZone_Wall12_Move_PosXYZ_HeightScaleYZ] = true;
                IsEnableOptionList[(int)MoveType.TriggerZone_Wall23_Move_PosXYZ_HeightScaleYZ] = true;
                IsEnableOptionList[(int)MoveType.TriggerZone_Wall30_Move_PosXYZ_HeightScaleYZ] = true;
            }

            IsEnableOptionList[(int)MoveType.TriggerZone_4P_Floor_Move_PosXYZ_Height_RotY_Scale] = true;
            IsEnableOptionList[(int)MoveType.TriggerZone_4P_Top_Move_PosXYZ_Height_RotY_Scale] = true;
            IsEnableOptionList[(int)MoveType.Item_Obj_Move_PosXYZ_RotationXY] = true;
            IsEnableOptionList[(int)MoveType.ItemAuraPos_Move_PosXYZ] = true;
            IsEnableOptionList[(int)MoveType.Item_Obj_And_TZ_Move_PosXYZ] = true;

            if (capacity.HasFlagFast(MoveCapacity.__HasTzMultiPoints))
            {
                if (capacity.HasAtLeastOneFlagFast(MoveCapacity.__HasTzMultiWall | MoveCapacity.__HasSelected__SPECIAL_ITEM | MoveCapacity.__HasSelected__SPECIAL_AURA))
                {
                    IsEnableOptionList[(int)MoveType.NoneOperation] = true;
                }
                else
                {
                    IsEnableOptionList[(int)MoveType.TriggerZone_PointAny_Move_PosXYZ_ScaleY] = true;
                }
            }

            if (capacity.HasFlagFast(MoveCapacity.__HasTzMultiWall))
            {
                if (capacity.HasAtLeastOneFlagFast(MoveCapacity.__HasTzMultiPoints | MoveCapacity.__HasSelected__SPECIAL_ITEM | MoveCapacity.__HasSelected__SPECIAL_AURA))
                {
                    IsEnableOptionList[(int)MoveType.NoneOperation] = true;
                }
                else
                {
                    IsEnableOptionList[(int)MoveType.TriggerZone_WallAny_Move_PosXYZ_HeightScaleYZ] = true;
                }

            }
        }
        else if (combo == (MoveCombo.TriggerZone_02 | MoveCombo.Node_TriggerZone | MoveCombo.Node_Special_Type_03_Item))
        {
            IsEnableOptionList[(int)MoveType.TriggerZone_Cylinder_Move_PosXYZ_HeightScaleXY] = true;
            IsEnableOptionList[(int)MoveType.TriggerZone_Cylinder_Floor_Move_PosXYZ_HeightScaleXY] = true;
            IsEnableOptionList[(int)MoveType.TriggerZone_Cylinder_Top_Move_PosXYZ_HeightScaleXY] = true;
            IsEnableOptionList[(int)MoveType.Item_Obj_Move_PosXYZ_RotationXY] = true;
            IsEnableOptionList[(int)MoveType.ItemAuraPos_Move_PosXYZ] = true;
            IsEnableOptionList[(int)MoveType.Item_Obj_And_TZ_Move_PosXYZ] = true;
        }

        else if (combo == (MoveCombo.TriggerZone_02 | MoveCombo.TriggerZone_01 | MoveCombo.Node_TriggerZone | MoveCombo.Node_Special_Type_03_Item))
        {
            IsEnableOptionList[(int)MoveType.TriggerZone_Any_As_Obj_Move_PosXYZ_Height_Scale] = true;
            IsEnableOptionList[(int)MoveType.Item_Obj_Move_PosXYZ_RotationXY] = true;
            IsEnableOptionList[(int)MoveType.ItemAuraPos_Move_PosXYZ] = true;
            IsEnableOptionList[(int)MoveType.Item_Obj_And_TZ_Move_PosXYZ] = true;
        }

        else if (combo == (MoveCombo.TriggerZone_01 | MoveCombo.Node_TriggerZone | MoveCombo.Node_QuadCustom_OBJ))
        {
            IsEnableOptionList[(int)MoveType.TriggerZone_4P_As_Obj_Move_PosXYZ_Height_RotY_Scale] = true;

            if (nodeCount == 1)
            {
                IsEnableOptionList[(int)MoveType.TriggerZone_Point0_Move_PosXYZ_ScaleY] = true;
                IsEnableOptionList[(int)MoveType.TriggerZone_Point1_Move_PosXYZ_ScaleY] = true;
                IsEnableOptionList[(int)MoveType.TriggerZone_Point2_Move_PosXYZ_ScaleY] = true;
                IsEnableOptionList[(int)MoveType.TriggerZone_Point3_Move_PosXYZ_ScaleY] = true;
                IsEnableOptionList[(int)MoveType.TriggerZone_Wall01_Move_PosXYZ_HeightScaleYZ] = true;
                IsEnableOptionList[(int)MoveType.TriggerZone_Wall12_Move_PosXYZ_HeightScaleYZ] = true;
                IsEnableOptionList[(int)MoveType.TriggerZone_Wall23_Move_PosXYZ_HeightScaleYZ] = true;
                IsEnableOptionList[(int)MoveType.TriggerZone_Wall30_Move_PosXYZ_HeightScaleYZ] = true;
            }

            IsEnableOptionList[(int)MoveType.TriggerZone_4P_Floor_Move_PosXYZ_Height_RotY_Scale] = true;
            IsEnableOptionList[(int)MoveType.TriggerZone_4P_Top_Move_PosXYZ_Height_RotY_Scale] = true;
            IsEnableOptionList[(int)MoveType.Quad_Obj_Move_PosXYZ_RotXYZ] = true;
            IsEnableOptionList[(int)MoveType.Quad_Obj_Move_ScaleAll_SPECIAL_ITEM] = true;
            IsEnableOptionList[(int)MoveType.Quad_Obj_And_TZ_Move_PosXYZ] = true;

            if (capacity.HasFlagFast(MoveCapacity.__HasTzMultiPoints))
            {
                if (capacity.HasAtLeastOneFlagFast(MoveCapacity.__HasTzMultiWall | MoveCapacity.__HasSelected__SPECIAL_ITEM | MoveCapacity.__HasSelected__SPECIAL_AURA))
                {
                    IsEnableOptionList[(int)MoveType.NoneOperation] = true;
                }
                else
                {
                    IsEnableOptionList[(int)MoveType.TriggerZone_PointAny_Move_PosXYZ_ScaleY] = true;
                }
            }

            if (capacity.HasFlagFast(MoveCapacity.__HasTzMultiWall))
            {
                if (capacity.HasAtLeastOneFlagFast(MoveCapacity.__HasTzMultiPoints | MoveCapacity.__HasSelected__SPECIAL_ITEM | MoveCapacity.__HasSelected__SPECIAL_AURA))
                {
                    IsEnableOptionList[(int)MoveType.NoneOperation] = true;
                }
                else
                {
                    IsEnableOptionList[(int)MoveType.TriggerZone_WallAny_Move_PosXYZ_HeightScaleYZ] = true;
                }

            }
        }
        else if (combo == (MoveCombo.TriggerZone_02 | MoveCombo.Node_TriggerZone | MoveCombo.Node_QuadCustom_OBJ))
        {
            IsEnableOptionList[(int)MoveType.TriggerZone_Cylinder_Move_PosXYZ_HeightScaleXY] = true;
            IsEnableOptionList[(int)MoveType.TriggerZone_Cylinder_Floor_Move_PosXYZ_HeightScaleXY] = true;
            IsEnableOptionList[(int)MoveType.TriggerZone_Cylinder_Top_Move_PosXYZ_HeightScaleXY] = true;
            IsEnableOptionList[(int)MoveType.Quad_Obj_Move_PosXYZ_RotXYZ] = true;
            IsEnableOptionList[(int)MoveType.Quad_Obj_Move_ScaleAll_SPECIAL_ITEM] = true;
            IsEnableOptionList[(int)MoveType.Quad_Obj_And_TZ_Move_PosXYZ] = true;
        }

        else if (combo == (MoveCombo.TriggerZone_02 | MoveCombo.TriggerZone_01 | MoveCombo.Node_TriggerZone | MoveCombo.Node_QuadCustom_OBJ))
        {
            IsEnableOptionList[(int)MoveType.TriggerZone_Any_As_Obj_Move_PosXYZ_Height_Scale] = true;
            IsEnableOptionList[(int)MoveType.Quad_Obj_Move_PosXYZ_RotXYZ] = true;
            IsEnableOptionList[(int)MoveType.Quad_Obj_Move_ScaleAll_SPECIAL_ITEM] = true;
            IsEnableOptionList[(int)MoveType.Quad_Obj_And_TZ_Move_PosXYZ] = true;
        }

        // ETS com especial item
        else if (combo.HasFlagFast(MoveCombo.Node_ETS_Etcmodel | MoveCombo.Node_Special_Type_03_Item)
            && combo.HasAtLeastOneFlagFast(~(MoveCombo.Node_ETS_Etcmodel | MoveCombo.Node_Special_Type_03_Item | MoveCombo.Node_TriggerZone | MoveCombo.TriggerZone_01 | MoveCombo.TriggerZone_02)) == false
            && capacity.HasAtLeastOneFlagFast(
                MoveCapacity.__HasTzWithObj
              | MoveCapacity.__HasTzMultiWall
              | MoveCapacity.__HasTzMultiPoints
              | MoveCapacity.__HasTzHeight
              | MoveCapacity.__HasTzBlock
              | MoveCapacity.__HasTzFloor
              | MoveCapacity.__HasTzTop
              | MoveCapacity.__Tz_Point0
              | MoveCapacity.__Tz_Point1
              | MoveCapacity.__Tz_Point2
              | MoveCapacity.__Tz_Point3
              | MoveCapacity.__Tz_Wall01
              | MoveCapacity.__Tz_Wall12
              | MoveCapacity.__Tz_Wall23
              | MoveCapacity.__Tz_Wall30
              ) == false)
        {
            IsEnableOptionList[(int)MoveType.Obj_Move_PosXYZ_RotY] = true;
        }

        // caso for seleção de tipos diferentes,
        // basicamente so vai poder mover, e se der rotacionar

        //check_Pos_RotXYZ
        else if (combo.HasAtLeastOneFlagFast(check_Pos_RotXYZ)
             && !combo.HasAtLeastOneFlagFast(~check_Pos_RotXYZ))
        {
            IsEnableOptionList[(int)MoveType.Obj_Move_PosXYZ_RotXYZ] = true;
        }
        //check_Pos_RotY
        else if (combo.HasAtLeastOneFlagFast(check_Pos_RotY)
             && !combo.HasAtLeastOneFlagFast(~check_Pos_RotY))
        {
            IsEnableOptionList[(int)MoveType.Obj_Move_PosXYZ_RotY] = true;
        }
        //check_Pos
        else if (combo.HasAtLeastOneFlagFast(check_Pos)
             && !combo.HasAtLeastOneFlagFast(~check_Pos))
        {
            IsEnableOptionList[(int)MoveType.Obj_Move_PosXYZ] = true;
        }

        else  // anti bug
        {
            IsEnableOptionList[(int)MoveType.NoneOperation] = true;
        }

        bool hasLastSelected = false;
        if (IsEnableOptionList[(int)CurrentSelectOptionIndex])
        {
            hasLastSelected = true;
        }

        if (hasLastSelected == false) 
        {
            for (int i = 1; i < (int)MoveType.Count; i++)
            {
                if (IsEnableOptionList[i])
                {
                    CurrentSelectOptionIndex = (MoveType)i;
                    CurrentSelectGizmoTargetIndex = 0;
                    if (MoveList[i].GizmoTargets.Length > 0)
                    {
                        CurrentSelectOPERATION = MoveList[i].GizmoTargets[0].Operations;
                        CurrentSelectMODE = MoveList[i].GizmoTargets[0].FirstMODE;
                    }
                    else
                    {
                        CurrentSelectOPERATION = 0;
                        CurrentSelectMODE = 0;
                    }
                    break;
                }
            }
        }

        // seleciona a opção de acordo com os objetos selecionados:

        // Any Point
        if (selectedSubObjs.HasAtLeastOneFlagFast(SelectedSubObjType.Z_ANY_POINT_PARTS)
            && selectedSubObjs.HasAtLeastOneFlagFast(~SelectedSubObjType.Z_ANY_POINT_PARTS) == false)
        {
            SetCurrentSelectOnlyIsEnable(MoveType.AshleyTZ_PointAny_Move_PosXZ);
            SetCurrentSelectOnlyIsEnable(MoveType.TriggerZone_PointAny_Move_PosXYZ_ScaleY);

            //AshleyTZ and  TriggerZone
            if (selectedSubObjs == SelectedSubObjType.__TRIGGERZONE_CORNER_0)
            {
                SetCurrentSelectOnlyIsEnable(MoveType.AshleyTZ_Point0_Move_PosXZ);
                SetCurrentSelectOnlyIsEnable(MoveType.TriggerZone_Point0_Move_PosXYZ_ScaleY);
            }
            else if (selectedSubObjs == SelectedSubObjType.__TRIGGERZONE_CORNER_1)
            {
                SetCurrentSelectOnlyIsEnable(MoveType.AshleyTZ_Point1_Move_PosXZ);
                SetCurrentSelectOnlyIsEnable(MoveType.TriggerZone_Point1_Move_PosXYZ_ScaleY);
            }
            else if (selectedSubObjs == SelectedSubObjType.__TRIGGERZONE_CORNER_2)
            {
                SetCurrentSelectOnlyIsEnable(MoveType.AshleyTZ_Point2_Move_PosXZ);
                SetCurrentSelectOnlyIsEnable(MoveType.TriggerZone_Point2_Move_PosXYZ_ScaleY);
            }
            else if (selectedSubObjs == SelectedSubObjType.__TRIGGERZONE_CORNER_3)
            {
                SetCurrentSelectOnlyIsEnable(MoveType.AshleyTZ_Point3_Move_PosXZ);
                SetCurrentSelectOnlyIsEnable(MoveType.TriggerZone_Point3_Move_PosXYZ_ScaleY);
            }
        }

        // Any WALL
        if (selectedSubObjs.HasAtLeastOneFlagFast(SelectedSubObjType.Z_ANY_WALL_PARTS)
            && selectedSubObjs.HasAtLeastOneFlagFast(~SelectedSubObjType.Z_ANY_WALL_PARTS) == false)
        {
            SetCurrentSelectOnlyIsEnable(MoveType.TriggerZone_WallAny_Move_PosXYZ_HeightScaleYZ);

            if (selectedSubObjs == SelectedSubObjType.__TRIGGERZONE_WALL_01)
            {
                SetCurrentSelectOnlyIsEnable(MoveType.TriggerZone_Wall01_Move_PosXYZ_HeightScaleYZ);
            }
            else if (selectedSubObjs == SelectedSubObjType.__TRIGGERZONE_WALL_12)
            {
                SetCurrentSelectOnlyIsEnable(MoveType.TriggerZone_Wall12_Move_PosXYZ_HeightScaleYZ);
            }
            else if (selectedSubObjs == SelectedSubObjType.__TRIGGERZONE_WALL_23)
            {
                SetCurrentSelectOnlyIsEnable(MoveType.TriggerZone_Wall23_Move_PosXYZ_HeightScaleYZ);
            }
            else if (selectedSubObjs == SelectedSubObjType.__TRIGGERZONE_WALL_30)
            {
                SetCurrentSelectOnlyIsEnable(MoveType.TriggerZone_Wall30_Move_PosXYZ_HeightScaleYZ);
            }
        }

        // TZ MAIN or only Main OBJ
        if (selectedSubObjs.HasFlagFast(SelectedSubObjType.MAIN_OBJ)
            && selectedSubObjs.HasAtLeastOneFlagFast(~SelectedSubObjType.MAIN_OBJ) == false)
        {
            SetCurrentSelectOnlyIsEnable(MoveType.TriggerZone_4P_As_Obj_Move_PosXYZ_Height_RotY_Scale);
            SetCurrentSelectOnlyIsEnable(MoveType.TriggerZone_Cylinder_Move_PosXYZ_HeightScaleXY);
            SetCurrentSelectOnlyIsEnable(MoveType.Ashley_CenterMainPoint_Move_PosXYZ);
            SetCurrentSelectOnlyIsEnable(MoveType.LIT_First_Obj_Move_PosXYZ_ScaleX);
            SetCurrentSelectOnlyIsEnable(MoveType.CAM_TZ_Point_Move_PosXYZ);
        }


        // __TRIGGERZONE_FLOOR
        if (selectedSubObjs.HasFlagFast(SelectedSubObjType.__TRIGGERZONE_FLOOR)
            && selectedSubObjs.HasAtLeastOneFlagFast(~SelectedSubObjType.__TRIGGERZONE_FLOOR) == false)
        {
            SetCurrentSelectOnlyIsEnable(MoveType.TriggerZone_Cylinder_Floor_Move_PosXYZ_HeightScaleXY);
            SetCurrentSelectOnlyIsEnable(MoveType.TriggerZone_4P_Floor_Move_PosXYZ_Height_RotY_Scale);
        }

        // __TRIGGERZONE_HEIGHT
        if (selectedSubObjs.HasFlagFast(SelectedSubObjType.__TRIGGERZONE_TOP)
            && selectedSubObjs.HasAtLeastOneFlagFast(~SelectedSubObjType.__TRIGGERZONE_TOP) == false)
        {
            SetCurrentSelectOnlyIsEnable(MoveType.TriggerZone_Cylinder_Top_Move_PosXYZ_HeightScaleXY);
            SetCurrentSelectOnlyIsEnable(MoveType.TriggerZone_4P_Top_Move_PosXYZ_Height_RotY_Scale);
        }

        // MAIN_OBJ and any WALL
        if ((selectedSubObjs.HasFlagFast(SelectedSubObjType.MAIN_OBJ) && selectedSubObjs.HasAtLeastOneFlagFast(SelectedSubObjType.Z_ANY_WALL_PARTS) && selectedSubObjs.HasAtLeastOneFlagFast(~(SelectedSubObjType.MAIN_OBJ | SelectedSubObjType.Z_ANY_WALL_PARTS)) == false)
              || (selectedSubObjs.HasFlagFast(SelectedSubObjType.__TRIGGERZONE_FLOOR) && selectedSubObjs.HasAtLeastOneFlagFast(SelectedSubObjType.Z_ANY_WALL_PARTS) && selectedSubObjs.HasAtLeastOneFlagFast(~(SelectedSubObjType.__TRIGGERZONE_FLOOR | SelectedSubObjType.Z_ANY_WALL_PARTS)) == false)
              || (selectedSubObjs.HasFlagFast(SelectedSubObjType.__TRIGGERZONE_TOP) && selectedSubObjs.HasAtLeastOneFlagFast(SelectedSubObjType.Z_ANY_WALL_PARTS) && selectedSubObjs.HasAtLeastOneFlagFast(~(SelectedSubObjType.__TRIGGERZONE_TOP | SelectedSubObjType.Z_ANY_WALL_PARTS)) == false)
              )
        {
            SetCurrentSelectOnlyIsEnable(MoveType.TriggerZone_Any_As_Obj_Move_PosXYZ_Height_Scale);
        }

        // MAIN_OBJ + SECOND_OBJ
        if (selectedSubObjs.HasFlagFast(SelectedSubObjType.MAIN_OBJ | SelectedSubObjType.__SECOND_OBJ)
            && selectedSubObjs.HasAtLeastOneFlagFast(~(SelectedSubObjType.MAIN_OBJ | SelectedSubObjType.__SECOND_OBJ)) == false)
        {
            SetCurrentSelectOnlyIsEnable(MoveType.AshleyTZ_With_CenterMainPoint_PosXYZ);
            SetCurrentSelectOnlyIsEnable(MoveType.LIT_Combo_Obj_Move_PosXYZ);
        }

        // MAIN_OBJ + SPECIAL_ITEM
        if (selectedSubObjs.HasFlagFast(SelectedSubObjType.MAIN_OBJ | SelectedSubObjType.__SPECIAL_ITEM)
            && selectedSubObjs.HasAtLeastOneFlagFast(~(SelectedSubObjType.MAIN_OBJ | SelectedSubObjType.__SPECIAL_ITEM)) == false)
        {
            SetCurrentSelectOnlyIsEnable(MoveType.Item_Obj_And_TZ_Move_PosXYZ);
            SetCurrentSelectOnlyIsEnable(MoveType.Quad_Obj_And_TZ_Move_PosXYZ);
            SetCurrentSelectOnlyIsEnable(MoveType.Combo_Obj_And_TZ_Move_PosXYZ);

        }

        //SECOND_OBJ
        if (selectedSubObjs.HasFlagFast(SelectedSubObjType.__SECOND_OBJ)
         && selectedSubObjs.HasAtLeastOneFlagFast(~SelectedSubObjType.__SECOND_OBJ) == false)
        {
            SetCurrentSelectOnlyIsEnable(MoveType.AshleyTZ_As_Obj_Move_PosXYZ_RotY_Scale);
            SetCurrentSelectOnlyIsEnable(MoveType.LIT_Second_Obj_Move_PosXYZ);
            SetCurrentSelectOnlyIsEnable(MoveType.CAM_TZ_Wall_Move_PosXYZ_Scale);
        }

        // SPECIAL_ITEM
        if (selectedSubObjs.HasFlagFast(SelectedSubObjType.__SPECIAL_ITEM)
            && selectedSubObjs.HasAtLeastOneFlagFast(~SelectedSubObjType.__SPECIAL_ITEM) == false)
        {
            SetCurrentSelectOnlyIsEnable(MoveType.Item_Obj_Move_PosXYZ_RotationXY);
            if (CurrentSelectOptionIndex != MoveType.Quad_Obj_Move_ScaleAll_SPECIAL_ITEM)
            {
                SetCurrentSelectOnlyIsEnable(MoveType.Quad_Obj_Move_PosXYZ_RotXYZ);
            }
        }

        // AURA
        if (selectedSubObjs.HasFlagFast(SelectedSubObjType.__SPECIAL_AURA)
            && selectedSubObjs.HasAtLeastOneFlagFast(~SelectedSubObjType.__SPECIAL_AURA) == false)
        {
            SetCurrentSelectOnlyIsEnable(MoveType.ItemAuraPos_Move_PosXYZ);
        }

        SetCurrentSelectOnlyIsEnable(MoveType.NoneOperation);

        // update status
        last_combo = combo;
        last_capacity = capacity;
        last_selectedSubObjs = selectedSubObjs;
    }

    private static void SetCurrentSelectOnlyIsEnable(MoveType moveType) 
    {
        if (IsEnableOptionList[(int)moveType])
        {
            SetCurrentSelect(moveType);
        }
    }

    private static void SetCurrentSelect(MoveType moveType) 
    {
        CurrentSelectOptionIndex = moveType;
        CurrentSelectGizmoTargetIndex = 0;
        if (MoveList[(int)moveType].GizmoTargets.Length > 0)
        {
            CurrentSelectOPERATION = MoveList[(int)moveType].GizmoTargets[0].Operations;
            if (MoveList[(int)moveType].GizmoTargets[0].HasDualGismoMODE == false)
            {
                CurrentSelectMODE = MoveList[(int)moveType].GizmoTargets[0].FirstMODE;
            }
        }
        else
        {
            CurrentSelectOPERATION = 0;
            CurrentSelectMODE = 0;
        }
    }

}
