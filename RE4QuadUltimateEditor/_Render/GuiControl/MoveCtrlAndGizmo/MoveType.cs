namespace GuiControl.MoveCtrlAndGizmo;

public enum MoveType : byte
{
    Disable,
    NoneOperation,
    
    Obj_Move_PosXYZ,
    Obj_Move_PosXYZ_RotY,
    Obj_Move_PosXYZ_RotXYZ,

    Ashley_CenterMainPoint_Move_PosXYZ, // Main Obj
    AshleyTZ_As_Obj_Move_PosXYZ_RotY_Scale, // Second Obj
    AshleyTZ_Point0_Move_PosXZ,
    AshleyTZ_Point1_Move_PosXZ,
    AshleyTZ_Point2_Move_PosXZ,
    AshleyTZ_Point3_Move_PosXZ,
    AshleyTZ_PointAny_Move_PosXZ,
    AshleyTZ_With_CenterMainPoint_PosXYZ, // Main Obj + Second Obj

    TriggerZone_Any_As_Obj_Move_PosXYZ_Height_Scale,
    TriggerZone_4P_As_Obj_Move_PosXYZ_Height_RotY_Scale,
    TriggerZone_Cylinder_Move_PosXYZ_HeightScaleXY,
    TriggerZone_Cylinder_Floor_Move_PosXYZ_HeightScaleXY,
    TriggerZone_Cylinder_Top_Move_PosXYZ_HeightScaleXY,
    TriggerZone_Point0_Move_PosXYZ_ScaleY,
    TriggerZone_Point1_Move_PosXYZ_ScaleY,
    TriggerZone_Point2_Move_PosXYZ_ScaleY,
    TriggerZone_Point3_Move_PosXYZ_ScaleY,
    TriggerZone_PointAny_Move_PosXYZ_ScaleY,
    TriggerZone_Wall01_Move_PosXYZ_HeightScaleYZ,
    TriggerZone_Wall12_Move_PosXYZ_HeightScaleYZ,
    TriggerZone_Wall23_Move_PosXYZ_HeightScaleYZ,
    TriggerZone_Wall30_Move_PosXYZ_HeightScaleYZ,
    TriggerZone_WallAny_Move_PosXYZ_HeightScaleYZ,
    TriggerZone_4P_Floor_Move_PosXYZ_Height_RotY_Scale,
    TriggerZone_4P_Top_Move_PosXYZ_Height_RotY_Scale,

    Item_Obj_And_TZ_Move_PosXYZ,
    Item_Obj_Move_PosXYZ_RotationXY,
    ItemAuraPos_Move_PosXYZ,

    Quad_Obj_And_TZ_Move_PosXYZ,
    Quad_Obj_Move_PosXYZ_RotXYZ,

    Combo_Obj_And_TZ_Move_PosXYZ,

    ETS_Obj_Move_ScaleAll_MAIN_OBJ, //ETS
    Quad_Obj_Move_ScaleAll_SPECIAL_ITEM, //QuadCustom

    CAM_Table2_Move_PosXYZ_RotY_HeightScaleYZ,
    CAM_TZ_Point_Move_PosXYZ,
    CAM_TZ_Wall_Move_PosXYZ_Scale,
    CAM_Camera_Obj_Move_PosXYZ_Rot_XYZ_Scale_Z,
    CAM_Subpart_Move_PosXYZ,

    LIT_First_Obj_Move_PosXYZ_ScaleX,
    LIT_Spot_Obj_Move_PosXYZ_RotXYZ_ScaleXY,
    LIT_Second_Obj_Move_PosXYZ,
    LIT_Combo_Obj_Move_PosXYZ,

    Count, //representa a quantidade
}