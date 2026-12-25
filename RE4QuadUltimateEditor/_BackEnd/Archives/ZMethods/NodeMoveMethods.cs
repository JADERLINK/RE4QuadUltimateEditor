using Archives.Others;
using Re4QuadSRC.Enums;
using System;

namespace Archives.ZMethods
{
    public class NodeMoveMethods
    {
        /// <summary>
        /// retorna o posição do objeto para ser usada na camera orbit
        /// </summary>
        public Func<ushort, SubObjType, OtkVector3> GetObjPostion_ToCamera { get; init; }

        /// <summary>
        /// retorna o angulo do objeto para ser usada na camera orbit
        /// </summary>
        public Func<ushort, SubObjType, float> GetObjAngleY_ToCamera { get; init; }


        public Func<ushort, WhatToMove, SubObjToEdit, OtkVector3> ReturnVector3ToMove { get; init; }
        public Action<ushort, WhatToMove, SelectedSubObjType, bool, OtkVector3> SetVector3ToMove { get; init; }
        public Func<ushort, SubObjToEdit, OtkMatrix4> ReturnMatrix4ToGizmo { get; init; }
        public Func<ushort, MoveTriggerZone> ReturnMoveTriggerZone { get; init; }
        public Action<ushort, MoveTriggerZone> SetMoveTriggerZone { get; init; }
        public Func<ushort, SelectedSubObjType, (MoveCombo combo, MoveCapacity capacity)> ReturnMoveCapacity { get; init; }
        public Func<ushort, SelectedSubObjType> ReturnAllowedSubObjType { get; init; }

        #region // static null methods
        public static OtkVector3 GetObjPostion_ToCamera_Null(ushort ID, SubObjType SubObj) => OtkVector3.Zero;
        public static float GetObjAngleY_ToCamera_Null(ushort ID, SubObjType SubObj) => 0f;
        public static OtkVector3 ReturnVector3ToMove_Null(ushort ID, WhatToMove whatToMove, SubObjToEdit subObj) => OtkVector3.Zero;
        public static void SetVector3ToMove_Null(ushort ID, WhatToMove whatToMove, SelectedSubObjType subObj, bool IsRelative, OtkVector3 vec3) { }
        public static MoveTriggerZone ReturnMoveTriggerZone_Null(ushort ID) => new MoveTriggerZone { Category = TriggerZoneCategory.Disable };
        public static void SetMoveTriggerZone_Null(ushort ID, MoveTriggerZone mtz) { }
        public static (MoveCombo combo, MoveCapacity capacity) ReturnMoveCapacity_Null(ushort ID, SelectedSubObjType selecteds) => (MoveCombo.DisableMoveObject, MoveCapacity.DisableMoveObject);
        public static OtkMatrix4 ReturnMatrix4ToGizmo_Null(ushort ID, SubObjToEdit subObj) => OtkMatrix4.Identity;
        public static SelectedSubObjType ReturnAllowedSubObjType_Null(ushort ID) => SelectedSubObjType.NONE;
        public static SelectedSubObjType ReturnAllowedSubObjType_ReturnMainOBJ(ushort ID) => SelectedSubObjType.MAIN_OBJ;

        public static readonly NodeMoveMethods GetMoveMethodNull = new NodeMoveMethods
        {
            GetObjPostion_ToCamera = GetObjPostion_ToCamera_Null,
            GetObjAngleY_ToCamera = GetObjAngleY_ToCamera_Null,
            ReturnVector3ToMove = ReturnVector3ToMove_Null,
            SetVector3ToMove = SetVector3ToMove_Null,
            ReturnMatrix4ToGizmo = ReturnMatrix4ToGizmo_Null,
            ReturnMoveTriggerZone = ReturnMoveTriggerZone_Null,
            SetMoveTriggerZone = SetMoveTriggerZone_Null,
            ReturnMoveCapacity = ReturnMoveCapacity_Null,
            ReturnAllowedSubObjType = ReturnAllowedSubObjType_Null,
        };
        #endregion
    }

    public enum WhatToMove : byte
    {
        NONE = 0x00,
        POSITION = 0x01,
        ANGLE = 0x02,
        SCALE = 0x03,
    }

    public enum SubObjToEdit : byte
    {
        NONE = 0x00,
        MAIN_OBJ = 0x10,
        __TRIGGERZONE_CORNER_0 = 0x11, // TRIGGERZONE CORNER_0
        __TRIGGERZONE_CORNER_1 = 0x12, // TRIGGERZONE CORNER_1
        __TRIGGERZONE_CORNER_2 = 0x13, // TRIGGERZONE CORNER_2
        __TRIGGERZONE_CORNER_3 = 0x14, // TRIGGERZONE CORNER_3
        __TRIGGERZONE_WALL_01 = 0x15,  // TRIGGERZONE CORNER_0 + CORNER_1
        __TRIGGERZONE_WALL_12 = 0x16,  // TRIGGERZONE CORNER_1 + CORNER_2
        __TRIGGERZONE_WALL_23 = 0x17,  // TRIGGERZONE CORNER_2 + CORNER_3
        __TRIGGERZONE_WALL_30 = 0x18,  // TRIGGERZONE CORNER_3 + CORNER_0
        __TRIGGERZONE_TOP = 0x19,      // PODE SELECIONAR O TOPO DA TRIGGERZONE
        __TRIGGERZONE_FLOOR = 0x1A,    // PODE SELECIONAR O CHÃO DA TRIGGERZONE
        __SPECIAL_ITEM = 0x1B,         // REPRESENTA O OBJETO DE ITEM
        __SPECIAL_AURA = 0x1C,         // REPRESENTA A AURA DO ITEM (TEM UMA POSIÇÃO)
        __SECOND_OBJ = 0x1D,           // REPRESENTA O SEGUNDO OBJETO  // REPRESENTA O WALL QUE FICA JUNTO COM O NODE DO POINT DA TRIGGERZONE DA CAM // REPRESENTA ASHLEYZONE
        __RESERVED_E = 0x1E,
        __RESERVED_F = 0x1F,
    }

    [Flags]
    public enum MoveCombo : uint 
    {
        None = 0x_00_00_00_00,
        DisableMoveObject = 0x_00_00_00_01,

        Node_ESL_Enemy = 0x00_00_00_02,
        Node_ETS_Etcmodel = 0x00_00_00_04,
        Node_ExtraSpecial_OBJ = 0x00_00_00_08,
        Node_ExtraSpecial_AshleyHidingZone = 0x00_00_00_10,

        Node_ESE = 0x00_00_00_20,
        Node_EMI = 0x00_00_00_40,

        Node_EFF_Entry = 0x00_00_00_80,
        Node_EFF_Group = 0x00_00_01_00,
        Node_EFF_Table9 = 0x00_00_02_00,

        Node_LIT_Entry = 0x00_00_04_00,
        Node_LIT_Type_Spot = 0x00_00_08_00,
        Node_LIT_Type_Parallel = 0x00_00_10_00,

        Node_CAM_ZONE = 0x00_00_20_00, //Area Data (CAM table 2)
        Node_CAM_TZ_POINT = 0x00_00_40_00, // TriggerZone Points (CAM)
        Node_CAM_TZ_WALL = 0x_00_00_80_00, // TriggerZone Points (CAM) Wall OBJ
        Node_CAM_TABLE3 = 0x00_01_00_00, //Camera Data (CAM Table 3) // Atualmente não usado
        Node_CAM_CAMERA_OBJ = 0x00_02_00_00, //Camera Objects (CAM)
        Node_CAM_SUBPART_POSITION = 0x00_04_00_00, //Sub Objects (CAM) -> OBJ POSITION
        Node_CAM_SUBPART_TARGET = 0x00_08_00_00, // Sub Objects (CAM) -> OBJ TARGET

        Reserved1 = 0x_00_10_00_00,
        Reserved2 = 0x_00_20_00_00,
        Reserved3 = 0x_00_40_00_00,
        Reserved4 = 0x_00_80_00_00,
        Reserved5 = 0x_01_00_00_00,
        Reserved6 = 0x_02_00_00_00,
        Reserved7 = 0x_04_00_00_00,

        Node_QuadCustom_OBJ = 0x08_00_00_00,

        Node_Special_Type_03_Item = 0x10_00_00_00,
        TriggerZone_01 = 0x20_00_00_00,
        TriggerZone_02 = 0x40_00_00_00,
        Node_TriggerZone = 0x80_00_00_00,
    }


    [Flags]
    public enum MoveCapacity : ulong
    {
        None = 0x_00_00_00_00,
        DisableMoveObject = 0x_00_00_00_01,

        __It_is_a_OBJ_Type = 0x20_00,
        __HasPosition = 0x00_08,
        __HasScaleAll = 0x00_40,
        __HasAngleItemType = 0x08_00,
        __HasAngleAll = 0x00_20,
        __HasAngleY = 0x00_10,

        //----- Ashley zone --//
        __HasPositionXZ = 0x01_00,
        __AshleyPoint0 = 0x00_00_40_00__00_00_00_00,
        __AshleyPoint1 = 0x00_00_80_00__00_00_00_00,
        __AshleyPoint2 = 0x00_40_00_00__00_00_00_00,
        __AshleyPoint3 = 0x00_80_00_00__00_00_00_00,
        __AshleyMultiPoint = 0x00_00_00_10__00_00_00_00,
        __AshleyZoneObj = 0x40_00,
        __AshleyObjPointAndZone = 0x10_00,
        //--------------------//

        //LIT
        __HasScaleRadius = 0x00_00_00_01__00_00_00_00,

        //CAM
        __CAM_ZONE = 0x04_00_00_00,

        //TZ
        __HasTzMultiWall = 0x00_00_01_00__00_00_00_00,
        __HasTzMultiPoints = 0x00_00_02_00__00_00_00_00,
        __HasTzBlock = 0x00_00_00_20__00_00_00_00,
        __HasTzWithObj = 0x00_80,
        __HasTzFloor = 0x00_00_00_40__00_00_00_00,
        __HasTzTop = 0x00_00_00_80__00_00_00_00,
        __HasTzHeight = 0x00_00_04_00__00_00_00_00,

        __Tz_Point0 = 0x10_00_00_00,
        __Tz_Point1 = 0x20_00_00_00,
        __Tz_Point2 = 0x40_00_00_00,
        __Tz_Point3 = 0x80_00_00_00,

        __Tz_Wall01 = 0x00_01_00_00__00_00_00_00,
        __Tz_Wall12 = 0x00_02_00_00__00_00_00_00,
        __Tz_Wall23 = 0x00_04_00_00__00_00_00_00,
        __Tz_Wall30 = 0x00_08_00_00__00_00_00_00,

        //HasSelected
        __HasSelected__SPECIAL_ITEM = 0x00_20_00_00__00_00_00_00,
        __HasSelected__SPECIAL_AURA = 0x00_10_00_00__00_00_00_00,
        __HasSelected__SECOND_OBJ = 0x00_00_20_00__00_00_00_00,
    }
}
