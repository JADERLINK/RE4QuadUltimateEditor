using System;
namespace GuiControl.MoveCtrlAndGizmo;

[Flags]
public enum MoveObjFlags : uint
{
    NONE = 0x_00_00_00_00,
        
    // Square
 
    _Square_Move_ObjXZ = 0x_00_00_00_02,
    _Square_Move_TriggerZone = 0x_00_00_00_04,
    _Square_Move_AshleyZone = 0x_00_00_00_08,
        
    // Vertical
    _Vertical_Move_ObjY = 0x_00_00_00_20,
    _Vertical_Scale_ObjAll = 0x_00_00_00_40,
    _Vertical_Move_TriggerZoneY = 0x_00_00_00_80,
        
    // Horizontal1
    _Horizontal1_None = 0x_00_00_01_00,
    _Horizontal1_Rotation_ObjX = 0x_00_00_02_00,
    _Horizontal1_Scale_ObjX = 0x_00_00_04_00,
    _Horizontal1_ChangeTriggerZoneHeight = 0x_00_00_08_00,
    _Horizontal1_CAM_Zone_Height = 0x_04_00_00_00,

    // Horizontal2
    _Horizontal2_None = 0x_00_00_10_00,
    _Horizontal2_Rotation_ObjY = 0x_00_00_20_00,
    _Horizontal2_Scale_ObjY = 0x_00_00_40_00,
    _Horizontal2_Rotation_TriggerZoneY = 0x_00_00_80_00,
    _Horizontal2_Rotation_AshleyZoneY = 0x_02_00_00_00,
    _Horizontal2_WallScaleNarrowSide = 0x_01_00_00_00,

    // Horizontal3
    _Horizontal3_None = 0x_00_01_00_00,
    _Horizontal3_Rotation_ObjZ = 0x_00_02_00_00,
    _Horizontal3_Scale_ObjZ = 0x_00_04_00_00,
    _Horizontal3_TriggerZoneScaleAll = 0x_00_08_00_00,
    _Horizontal3_AshleyZoneScaleAll = 0x_00_10_00_00,
    _Horizontal3_WallScaleFront = 0x_00_20_00_00,
    _Horizontal3_CAM_Zone_Scale_Sides = 0x_08_00_00_00,

    // addons:
    __CurrentPointSelected = 0x_00_00_00_10,
    __CurrentWallSelected = 0x_00_00_00_01,
    __AllPointsXZ = 0x_00_40_00_00,
    __AllMoveXYZ = 0x_00_80_00_00,


   
    __UNUSED_5 = 0x_10_00_00_00,
    __UNUSED_6 = 0x_20_00_00_00,
    __UNUSED_7 = 0x_40_00_00_00,
    __UNUSED_8 = 0x_80_00_00_00,

    //combos
    SquareMoveObjXZ_VerticalMoveObjY_Horizontal123None =
        _Square_Move_ObjXZ | _Vertical_Move_ObjY | _Horizontal1_None | _Horizontal2_None | _Horizontal3_None,

    SquareMoveObjXZ_VerticalMoveObjY_Horizontal123RotationObjXYZ =
        _Square_Move_ObjXZ | _Vertical_Move_ObjY | _Horizontal1_Rotation_ObjX | _Horizontal2_Rotation_ObjY | _Horizontal3_Rotation_ObjZ,

    SquareMoveObjXZ_VerticalMoveObjY_Horizontal1None_Horizontal2RotationObjY_Horizontal3None =
    _Square_Move_ObjXZ | _Vertical_Move_ObjY | _Horizontal1_None | _Horizontal2_Rotation_ObjY | _Horizontal3_None,

    SquareNone_VerticalScaleObjAll_Horizontal123ScaleObjXYZ =
        _Vertical_Scale_ObjAll | _Horizontal1_Scale_ObjX | _Horizontal2_Scale_ObjY | _Horizontal3_Scale_ObjZ,

    SquareMoveObjXZ_VerticalMoveObjY_Horizontal12RotationObjXY_Horizontal3None =
      _Square_Move_ObjXZ | _Vertical_Move_ObjY | _Horizontal1_Rotation_ObjX | _Horizontal2_Rotation_ObjY | _Horizontal3_None,

    //TriggerZone
    SquareMoveTriggerZoneAllPointsXZ_VerticalMoveTriggerZoneY_Horizontal1ChangeTriggerZoneHeight_Horizontal3ScaleAll =
        _Square_Move_TriggerZone | __AllPointsXZ | _Vertical_Move_TriggerZoneY | _Horizontal1_ChangeTriggerZoneHeight | _Horizontal2_None | _Horizontal3_TriggerZoneScaleAll,

    SquareMoveTriggerZoneAllPointsXZ_VerticalMoveTriggerZoneY_Horizontal1ChangeTriggerZoneHeight_Horizontal2RotationZoneY_Horizontal3ScaleAll =
        _Square_Move_TriggerZone | __AllPointsXZ | _Vertical_Move_TriggerZoneY | _Horizontal1_ChangeTriggerZoneHeight | _Horizontal2_Rotation_TriggerZoneY | _Horizontal3_TriggerZoneScaleAll,

    SquareMoveTriggerZonePointAnyXZ_VerticalMoveTriggerZoneY_Horizontal1ChangeTriggerZoneHeight_Horizontal23None =
    _Square_Move_TriggerZone | __CurrentPointSelected | _Vertical_Move_TriggerZoneY | _Horizontal1_ChangeTriggerZoneHeight | _Horizontal2_None | _Horizontal3_None,

    SquareMoveTriggerZoneWallAnyXZ_VerticalMoveTriggerZoneY_Horizontal1ChangeTriggerZoneHeight_Horizontal2WallScaleNarrowSide_Horizontal3WallScaleFront =
        _Square_Move_TriggerZone | __CurrentWallSelected | _Vertical_Move_TriggerZoneY | _Horizontal1_ChangeTriggerZoneHeight | _Horizontal2_WallScaleNarrowSide | _Horizontal3_WallScaleFront,

    SquareMove_TriggerZone_Cylinder_VerticalMoveTriggerZoneY_Horizontal1ChangeTriggerZoneHeight_Horizontal3ScaleRadius =
    _Square_Move_ObjXZ | _Vertical_Move_ObjY | _Horizontal1_ChangeTriggerZoneHeight | _Horizontal2_None | _Horizontal3_TriggerZoneScaleAll,
    //--------

    //Ashley
    SquareMoveAshleyAllPointsXZ__VerticalMoveObjY_Horizontal1None__Horizontal2RotationAshleyZoneY__Horizontal3AshleyZoneScaleAll =
        _Square_Move_AshleyZone | __AllPointsXZ | _Vertical_Move_ObjY | _Horizontal2_Rotation_AshleyZoneY | _Horizontal3_AshleyZoneScaleAll,

    SquareMoveAshleyPointAnyXZ_VerticalNone_Horizontal123None =
    _Square_Move_AshleyZone | __CurrentPointSelected | _Horizontal1_None | _Horizontal2_None | _Horizontal3_None,

    SquareMoveAshleyAllPointsWithCenterPointXZ_VerticalMoveY_Horizontal123None =
        _Square_Move_AshleyZone | _Square_Move_ObjXZ | __AllPointsXZ | _Vertical_Move_ObjY | _Horizontal1_None | _Horizontal2_None | _Horizontal3_None,
    //-------

    AllMoveXYZ_Horizontal123None =
        __AllMoveXYZ | _Square_Move_TriggerZone | _Square_Move_ObjXZ | _Vertical_Move_ObjY |_Vertical_Move_TriggerZoneY | _Horizontal1_None | _Horizontal2_None | _Horizontal3_None,

    // diversos
       SquareMoveObjXZ_VerticalMoveObjY_Horizontal1ScaleX_Horizontal2None_Horizontal3None =
    _Square_Move_ObjXZ | _Vertical_Move_ObjY | _Horizontal1_Scale_ObjX | _Horizontal2_None | _Horizontal3_None,


    //CAM
    CAM__SquareMoveObjXZ__VerticalMoveObjY__Horizontal1CAMZoneHeight__Horizontal2RotationObjY__Horizontal3CAMZoneScaleSides =
    _Square_Move_ObjXZ | _Vertical_Move_ObjY | _Horizontal1_CAM_Zone_Height | _Horizontal2_Rotation_ObjY | _Horizontal3_CAM_Zone_Scale_Sides,

    CAM_ZONE_WALL__SquareMoveObjXZ__VerticalMoveObjY__Horizontal1_CAM_Zone_Height__Horizontal2None__Horizontal3None =
        _Square_Move_ObjXZ | __CurrentWallSelected | _Vertical_Move_ObjY | _Horizontal1_CAM_Zone_Height | _Horizontal2_None | _Horizontal3_None,

}

