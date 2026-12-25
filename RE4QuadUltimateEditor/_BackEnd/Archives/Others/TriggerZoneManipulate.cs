using Archives.ZMethods;
using Archives.ZStructs;
using GuiControl.MoveCtrlAndGizmo;
using Re4QuadSRC;
using Re4QuadSRC.Enums;
using Re4QuadUtils;
using SimpleEndianBinaryIO;
using System;

namespace Archives.Others
{
    public static class TriggerZoneManipulate
    {
        public static unsafe TriggerZoneCategory GetSpecialZoneCategory(TriggerZoneStruct* triggerZone)
        {
            byte Category = triggerZone->TriggerZone_Category;
            if (Category < 3)
            {
                return (TriggerZoneCategory)Category;
            }
            return TriggerZoneCategory.AnotherValue;
        }

        /// <summary>
        /// <para>Ordem dos valores na matrix</para>
        /// <para>[0] x = Corner0.x, y = TrueY, z = Corner0.z, w = ?</para>
        /// <para>[1] x = Corner1.x, y = MoreHeight, z = Corner1.z, w = ?</para>
        /// <para>[2] x = Corner2.x, y = CircleRadius, z = Corner2.z, w = ?</para>
        /// <para>[3] x = Corner3.x, y = MoreHeight + TrueY, z = Corner3.z, w = ?</para>
        /// </summary>
        public static unsafe OtkMatrix4 GetTriggerZoneMatrix4(TriggerZoneStruct* triggerZone, Endianness endianness)
        {
               return new OtkMatrix4(
               triggerZone->TriggerZone_Corner0_X.GetFloat(endianness) / 100f,
               triggerZone->TriggerZone_Floor_Pos_Y.GetFloat(endianness) / 100f,
               triggerZone->TriggerZone_Corner0_Z.GetFloat(endianness) / 100f,
               0f,
               triggerZone->TriggerZone_Corner1_X.GetFloat(endianness) / 100f,
               triggerZone->TriggerZone_More_Height.GetFloat(endianness) / 100f,
               triggerZone->TriggerZone_Corner1_Z.GetFloat(endianness) / 100f,
               0f,
               triggerZone->TriggerZone_Corner2_X.GetFloat(endianness) / 100f,
               triggerZone->TriggerZone_Circle_Radius.GetFloat(endianness) / 100f,
               triggerZone->TriggerZone_Corner2_Z.GetFloat(endianness) / 100f,
               0f,
              triggerZone->TriggerZone_Corner3_X.GetFloat(endianness) / 100f,
               (triggerZone->TriggerZone_More_Height.GetFloat(endianness) + triggerZone->TriggerZone_Floor_Pos_Y.GetFloat(endianness)) / 100f,
               triggerZone->TriggerZone_Corner3_Z.GetFloat(endianness) / 100f,
               0f);
        }

        public static unsafe OtkVector3 GetTriggerZonePos_ToCamera(TriggerZoneStruct* triggerZone, Endianness endianness, SubObjType SubObj)
        {
            var mtz = ReturnMoveTriggerZone(triggerZone, endianness);
            bool validCat = mtz.Category == TriggerZoneCategory.Category01 || mtz.Category == TriggerZoneCategory.Category02;

            if (SubObj == SubObjType.__TRIGGERZONE_WALL_01 && mtz.Category == TriggerZoneCategory.Category01)
            {
                float cX = (mtz.Corner0_X + mtz.Corner1_X) / 2f;
                float cZ = (mtz.Corner0_Z + mtz.Corner1_Z) / 2f;
                return new OtkVector3(cX / 100f, mtz.FloorPosY / 100f, cZ / 100f);
            }
            else if (SubObj == SubObjType.__TRIGGERZONE_WALL_12 && mtz.Category == TriggerZoneCategory.Category01)
            {
                float cX = (mtz.Corner1_X + mtz.Corner2_X) / 2f;
                float cZ = (mtz.Corner1_Z + mtz.Corner2_Z) / 2f;
                return new OtkVector3(cX / 100f, mtz.FloorPosY / 100f, cZ / 100f);
            }
            else if (SubObj == SubObjType.__TRIGGERZONE_WALL_23 && mtz.Category == TriggerZoneCategory.Category01)
            {
                float cX = (mtz.Corner2_X + mtz.Corner3_X) / 2f;
                float cZ = (mtz.Corner2_Z + mtz.Corner3_Z) / 2f;
                return new OtkVector3(cX / 100f, mtz.FloorPosY / 100f, cZ / 100f);
            }
            else if (SubObj == SubObjType.__TRIGGERZONE_WALL_30 && mtz.Category == TriggerZoneCategory.Category01)
            {
                float cX = (mtz.Corner3_X + mtz.Corner0_X) / 2f;
                float cZ = (mtz.Corner3_Z + mtz.Corner0_Z) / 2f;
                return new OtkVector3(cX / 100f, mtz.FloorPosY / 100f, cZ / 100f);
            }


            else if (SubObj == SubObjType.__TRIGGERZONE_CORNER_0 && validCat)
            {
                return new OtkVector3(mtz.Corner0_X / 100f, mtz.FloorPosY / 100f, mtz.Corner0_Z / 100f);
            }
            else if (SubObj == SubObjType.__TRIGGERZONE_CORNER_1 && mtz.Category == TriggerZoneCategory.Category01)
            {
                return new OtkVector3(mtz.Corner1_X / 100f, mtz.FloorPosY / 100f, mtz.Corner1_Z / 100f);
            }
            else if (SubObj == SubObjType.__TRIGGERZONE_CORNER_2 && mtz.Category == TriggerZoneCategory.Category01)
            {
                return new OtkVector3(mtz.Corner2_X / 100f, mtz.FloorPosY / 100f, mtz.Corner2_Z / 100f);
            }
            else if (SubObj == SubObjType.__TRIGGERZONE_CORNER_3 && mtz.Category == TriggerZoneCategory.Category01)
            {
                return new OtkVector3(mtz.Corner3_X / 100f, mtz.FloorPosY / 100f, mtz.Corner3_Z / 100f);
            }


            else if (SubObj == SubObjType.__TRIGGERZONE_TOP && validCat)
            {
                return new OtkVector3(mtz.Center_X / 100f, (mtz.FloorPosY + mtz.MoreHeight) / 100f, mtz.Center_Z / 100f);
            }
            else if (SubObj == SubObjType.__TRIGGERZONE_FLOOR && validCat)
            {
                return new OtkVector3(mtz.Center_X / 100f, mtz.FloorPosY / 100f, mtz.Center_Z / 100f); ;
            }

            // main OBJ
            return new OtkVector3(mtz.Center_X / 100f, mtz.Center_Y / 100f, mtz.Center_Z / 100f);
        }

        public static unsafe MoveTriggerZone ReturnMoveTriggerZone(TriggerZoneStruct* triggerZone, Endianness endianness) 
        {
            MoveTriggerZone mtz = new MoveTriggerZone
            {
                Category = GetSpecialZoneCategory(triggerZone),
                Corner0_X = triggerZone->TriggerZone_Corner0_X.GetFloat(endianness),
                Corner0_Z = triggerZone->TriggerZone_Corner0_Z.GetFloat(endianness),
                Corner1_X = triggerZone->TriggerZone_Corner1_X.GetFloat(endianness),
                Corner1_Z = triggerZone->TriggerZone_Corner1_Z.GetFloat(endianness),
                Corner2_X = triggerZone->TriggerZone_Corner2_X.GetFloat(endianness),
                Corner2_Z = triggerZone->TriggerZone_Corner2_Z.GetFloat(endianness),
                Corner3_X = triggerZone->TriggerZone_Corner3_X.GetFloat(endianness),
                Corner3_Z = triggerZone->TriggerZone_Corner3_Z.GetFloat(endianness),

                FloorPosY = triggerZone->TriggerZone_Floor_Pos_Y.GetFloat(endianness),
                MoreHeight = triggerZone->TriggerZone_More_Height.GetFloat(endianness),

                CircleRadius = triggerZone->TriggerZone_Circle_Radius.GetFloat(endianness)
            };

            mtz.CheckLimits();
            mtz.UpdateCenterPos();

            return mtz;
        }

        public static unsafe void SetMoveMoveTriggerZone(MoveTriggerZone mtz, TriggerZoneStruct* triggerZone, Endianness endianness) 
        {
            if (GetSpecialZoneCategory(triggerZone) != mtz.Category) { return; }

            if (mtz.Category == TriggerZoneCategory.Category01 || mtz.Category == TriggerZoneCategory.Category02)
            {
                if (mtz.Category == TriggerZoneCategory.Category02)
                {
                    triggerZone->TriggerZone_Circle_Radius.SetFloat(mtz.CircleRadius, endianness);
                }

                triggerZone->TriggerZone_Floor_Pos_Y.SetFloat(mtz.FloorPosY, endianness);
                triggerZone->TriggerZone_More_Height.SetFloat(mtz.MoreHeight, endianness);

                triggerZone->TriggerZone_Corner0_X.SetFloat(mtz.Corner0_X, endianness);
                triggerZone->TriggerZone_Corner0_Z.SetFloat(mtz.Corner0_Z, endianness);

                if (mtz.Category == TriggerZoneCategory.Category01)
                {
                    triggerZone->TriggerZone_Corner1_X.SetFloat(mtz.Corner1_X, endianness);
                    triggerZone->TriggerZone_Corner1_Z.SetFloat(mtz.Corner1_Z, endianness);
                    triggerZone->TriggerZone_Corner2_X.SetFloat(mtz.Corner2_X, endianness);
                    triggerZone->TriggerZone_Corner2_Z.SetFloat(mtz.Corner2_Z, endianness);
                    triggerZone->TriggerZone_Corner3_X.SetFloat(mtz.Corner3_X, endianness);
                    triggerZone->TriggerZone_Corner3_Z.SetFloat(mtz.Corner3_Z, endianness);
                }
            }

        }

        public static SelectedSubObjType GetTriggerZoneAllowedSubObjType(TriggerZoneCategory cat)
        {
            if (cat == TriggerZoneCategory.Category02)
            {
                return SelectedSubObjType.MAIN_OBJ | SelectedSubObjType.__TRIGGERZONE_FLOOR | SelectedSubObjType.__TRIGGERZONE_TOP;
            }
            else if (cat == TriggerZoneCategory.Category01)
            {
                return SelectedSubObjType.Z_ANY_TZ_BLOCK_PARTS | SelectedSubObjType.Z_ANY_WALL_PARTS | SelectedSubObjType.Z_ANY_POINT_PARTS;
            }

            return SelectedSubObjType.NONE;
        }

        public static MoveCapacity GetTriggerZoneCapacity(SelectedSubObjType selecteds)
        {
            MoveCapacity capacity = MoveCapacity.None;

            if (selecteds.HasFlagFast(SelectedSubObjType.__TRIGGERZONE_TOP | SelectedSubObjType.__TRIGGERZONE_FLOOR)
           || (selecteds.HasFlagFast(SelectedSubObjType.MAIN_OBJ) && selecteds.HasAtLeastOneFlagFast(
                SelectedSubObjType.__TRIGGERZONE_CORNER_0
              | SelectedSubObjType.__TRIGGERZONE_CORNER_1
              | SelectedSubObjType.__TRIGGERZONE_CORNER_2
              | SelectedSubObjType.__TRIGGERZONE_CORNER_3
              | SelectedSubObjType.__TRIGGERZONE_FLOOR
              | SelectedSubObjType.__TRIGGERZONE_TOP
              | SelectedSubObjType.__TRIGGERZONE_WALL_01
              | SelectedSubObjType.__TRIGGERZONE_WALL_12
              | SelectedSubObjType.__TRIGGERZONE_WALL_23
              | SelectedSubObjType.__TRIGGERZONE_WALL_30
              ))
            || (selecteds.HasAtLeastOneFlagFast(SelectedSubObjType.__TRIGGERZONE_FLOOR
            | SelectedSubObjType.__TRIGGERZONE_TOP) && selecteds.HasAtLeastOneFlagFast(
                SelectedSubObjType.__TRIGGERZONE_CORNER_0
              | SelectedSubObjType.__TRIGGERZONE_CORNER_1
              | SelectedSubObjType.__TRIGGERZONE_CORNER_2
              | SelectedSubObjType.__TRIGGERZONE_CORNER_3
              | SelectedSubObjType.__TRIGGERZONE_WALL_01
              | SelectedSubObjType.__TRIGGERZONE_WALL_12
              | SelectedSubObjType.__TRIGGERZONE_WALL_23
              | SelectedSubObjType.__TRIGGERZONE_WALL_30
              ))
             || (selecteds.HasAtLeastOneFlagFast(
                SelectedSubObjType.__TRIGGERZONE_CORNER_0
              | SelectedSubObjType.__TRIGGERZONE_CORNER_1
              | SelectedSubObjType.__TRIGGERZONE_CORNER_2
              | SelectedSubObjType.__TRIGGERZONE_CORNER_3)
             && selecteds.HasAtLeastOneFlagFast(
                SelectedSubObjType.__TRIGGERZONE_WALL_01
              | SelectedSubObjType.__TRIGGERZONE_WALL_12
              | SelectedSubObjType.__TRIGGERZONE_WALL_23
              | SelectedSubObjType.__TRIGGERZONE_WALL_30
              ))
              )
            {
                capacity |= MoveCapacity.DisableMoveObject;
            }

            if (selecteds.HasFlagFast(SelectedSubObjType.MAIN_OBJ))
            {
                capacity |= MoveCapacity.__HasTzBlock | MoveCapacity.__HasPosition | MoveCapacity.__HasTzHeight;
            }

            if (selecteds.HasFlagFast(SelectedSubObjType.__TRIGGERZONE_TOP))
            {
                capacity |= MoveCapacity.__HasTzTop | MoveCapacity.__HasPosition | MoveCapacity.__HasTzHeight;
            }

            if (selecteds.HasFlagFast(SelectedSubObjType.__TRIGGERZONE_FLOOR))
            {
                capacity |= MoveCapacity.__HasTzFloor | MoveCapacity.__HasPosition | MoveCapacity.__HasTzHeight;
            }

            //POINT -------

            bool HasPoint0 = false, HasPoint1 = false, HasPoint2 = false, HasPoint3 = false;

            if (selecteds.HasFlagFast(SelectedSubObjType.__TRIGGERZONE_CORNER_0))
            {
                capacity |= MoveCapacity.__HasPosition | MoveCapacity.__Tz_Point0 | MoveCapacity.__HasTzHeight;
                HasPoint0 = true;
            }

            if (selecteds.HasFlagFast(SelectedSubObjType.__TRIGGERZONE_CORNER_1))
            {
                capacity |= MoveCapacity.__HasPosition | MoveCapacity.__Tz_Point1 | MoveCapacity.__HasTzHeight;
                HasPoint1 = true;
            }

            if (selecteds.HasFlagFast(SelectedSubObjType.__TRIGGERZONE_CORNER_2))
            {
                capacity |= MoveCapacity.__HasPosition | MoveCapacity.__Tz_Point2 | MoveCapacity.__HasTzHeight;
                HasPoint2 = true;
            }

            if (selecteds.HasFlagFast(SelectedSubObjType.__TRIGGERZONE_CORNER_3))
            {
                capacity |= MoveCapacity.__HasPosition | MoveCapacity.__Tz_Point3 | MoveCapacity.__HasTzHeight;
                HasPoint3 = true;
            }

            bool HasMultiPoint =
                   (HasPoint0 && HasPoint1)
                || (HasPoint0 && HasPoint2)
                || (HasPoint0 && HasPoint3)
                || (HasPoint1 && HasPoint2)
                || (HasPoint1 && HasPoint3)
                || (HasPoint2 && HasPoint3);

            if (HasMultiPoint)
            {
                capacity |= MoveCapacity.__HasTzMultiPoints;
            }

            //WALL ----------

            bool HasWall0 = false, HasWall1 = false, HasWall2 = false, HasWall3 = false;

            if (selecteds.HasFlagFast(SelectedSubObjType.__TRIGGERZONE_WALL_01))
            {
                capacity |= MoveCapacity.__HasPosition | MoveCapacity.__Tz_Wall01 | MoveCapacity.__HasTzHeight;
                HasWall0 = true;
            }

            if (selecteds.HasFlagFast(SelectedSubObjType.__TRIGGERZONE_WALL_12))
            {
                capacity |= MoveCapacity.__HasPosition | MoveCapacity.__Tz_Wall12 | MoveCapacity.__HasTzHeight;
                HasWall1 = true;
            }

            if (selecteds.HasFlagFast(SelectedSubObjType.__TRIGGERZONE_WALL_23))
            {
                capacity |= MoveCapacity.__HasPosition | MoveCapacity.__Tz_Wall23 | MoveCapacity.__HasTzHeight;
                HasWall2 = true;
            }

            if (selecteds.HasFlagFast(SelectedSubObjType.__TRIGGERZONE_WALL_30))
            {
                capacity |= MoveCapacity.__HasPosition | MoveCapacity.__Tz_Wall30 | MoveCapacity.__HasTzHeight;
                HasWall3 = true;
            }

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

            return capacity;
        }

        public static bool ReturnVector3ToMove(WhatToMove move, SubObjToEdit subObj, MoveTriggerZone mtz, out OtkVector3? vec3) 
        {
            vec3 = null;

            if (mtz.Category == TriggerZoneCategory.Category01)
            {
                if (move == WhatToMove.POSITION && (subObj == SubObjToEdit.MAIN_OBJ || subObj == SubObjToEdit.__TRIGGERZONE_FLOOR))
                {
                    vec3 = new OtkVector3(mtz.Center_X / 100f, mtz.FloorPosY / 100f, mtz.Center_Z / 100f); return true;
                }
                else if (move == WhatToMove.POSITION && subObj == SubObjToEdit.__TRIGGERZONE_TOP)
                {
                    vec3 = new OtkVector3(mtz.Center_X / 100f, (mtz.FloorPosY + mtz.MoreHeight) / 100f, mtz.Center_Z / 100f); return true;
                }

                else if (move == WhatToMove.POSITION && subObj == SubObjToEdit.__TRIGGERZONE_CORNER_0)
                {
                    vec3 = new OtkVector3(mtz.Corner0_X / 100f, mtz.FloorPosY / 100f, mtz.Corner0_Z / 100f); return true;
                }
                else if (move == WhatToMove.POSITION && subObj == SubObjToEdit.__TRIGGERZONE_CORNER_1)
                {
                    vec3 = new OtkVector3(mtz.Corner1_X / 100f, mtz.FloorPosY / 100f, mtz.Corner1_Z / 100f); return true;
                }
                else if (move == WhatToMove.POSITION && subObj == SubObjToEdit.__TRIGGERZONE_CORNER_2)
                {
                    vec3 = new OtkVector3(mtz.Corner2_X / 100f, mtz.FloorPosY / 100f, mtz.Corner2_Z / 100f); return true;
                }
                else if (move == WhatToMove.POSITION && subObj == SubObjToEdit.__TRIGGERZONE_CORNER_3)
                {
                    vec3 = new OtkVector3(mtz.Corner3_X / 100f, mtz.FloorPosY / 100f, mtz.Corner3_Z / 100f); return true;
                }

                else if (move == WhatToMove.POSITION && subObj == SubObjToEdit.__TRIGGERZONE_WALL_01)
                {
                    float cX = (mtz.Corner0_X + mtz.Corner1_X) / 2f;
                    float cZ = (mtz.Corner0_Z + mtz.Corner1_Z) / 2f;
                    vec3 = new OtkVector3(cX / 100f, mtz.FloorPosY / 100f, cZ / 100f);
                    return true;
                }
                else if (move == WhatToMove.POSITION && subObj == SubObjToEdit.__TRIGGERZONE_WALL_12)
                {
                    float cX = (mtz.Corner1_X + mtz.Corner2_X) / 2f;
                    float cZ = (mtz.Corner1_Z + mtz.Corner2_Z) / 2f;
                    vec3 = new OtkVector3(cX / 100f, mtz.FloorPosY / 100f, cZ / 100f);
                    return true;
                }
                else if (move == WhatToMove.POSITION && subObj == SubObjToEdit.__TRIGGERZONE_WALL_23)
                {
                    float cX = (mtz.Corner2_X + mtz.Corner3_X) / 2f;
                    float cZ = (mtz.Corner2_Z + mtz.Corner3_Z) / 2f;
                    vec3 = new OtkVector3(cX / 100f, mtz.FloorPosY / 100f, cZ / 100f);
                    return true;
                }
                else if (move == WhatToMove.POSITION && subObj == SubObjToEdit.__TRIGGERZONE_WALL_30)
                {
                    float cX = (mtz.Corner3_X + mtz.Corner0_X) / 2f;
                    float cZ = (mtz.Corner3_Z + mtz.Corner0_Z) / 2f;
                    vec3 = new OtkVector3(cX / 100f, mtz.FloorPosY / 100f, cZ / 100f);
                    return true;
                }

                else if (move == WhatToMove.SCALE && (
                    subObj == SubObjToEdit.MAIN_OBJ
                 || subObj == SubObjToEdit.__TRIGGERZONE_FLOOR
                 || subObj == SubObjToEdit.__TRIGGERZONE_TOP
                 || subObj == SubObjToEdit.__TRIGGERZONE_CORNER_0
                 || subObj == SubObjToEdit.__TRIGGERZONE_CORNER_1
                 || subObj == SubObjToEdit.__TRIGGERZONE_CORNER_2
                 || subObj == SubObjToEdit.__TRIGGERZONE_CORNER_3 
                 || subObj == SubObjToEdit.__TRIGGERZONE_WALL_01
                 || subObj == SubObjToEdit.__TRIGGERZONE_WALL_12
                 || subObj == SubObjToEdit.__TRIGGERZONE_WALL_23
                 || subObj == SubObjToEdit.__TRIGGERZONE_WALL_30
                 ))
                {
                    vec3 = new OtkVector3(0, mtz.MoreHeight / 100f, 0); return true;
                }
            }
            else if (mtz.Category == TriggerZoneCategory.Category02)
            {
                if (move == WhatToMove.POSITION && (subObj == SubObjToEdit.MAIN_OBJ || subObj == SubObjToEdit.__TRIGGERZONE_FLOOR || subObj == SubObjToEdit.__TRIGGERZONE_CORNER_0))
                {
                    vec3 = new OtkVector3(mtz.Corner0_X / 100f, mtz.FloorPosY / 100f, mtz.Corner0_Z / 100f); return true;
                }
                else if (move == WhatToMove.POSITION && subObj == SubObjToEdit.__TRIGGERZONE_TOP)
                {
                    vec3 = new OtkVector3(mtz.Corner0_X / 100f, (mtz.FloorPosY + mtz.MoreHeight) / 100f, mtz.Corner0_Z / 100f); return true;
                }
                
                else if (move == WhatToMove.SCALE && (
                   subObj == SubObjToEdit.MAIN_OBJ
                || subObj == SubObjToEdit.__TRIGGERZONE_CORNER_0
                || subObj == SubObjToEdit.__TRIGGERZONE_FLOOR
                || subObj == SubObjToEdit.__TRIGGERZONE_TOP
                   ))
                {
                    vec3 = new OtkVector3(0, mtz.MoreHeight / 100f, mtz.CircleRadius / 100f); return true;
                }
            }

            return false;
        }

        public static bool SetVector3ToMove(WhatToMove move, SelectedSubObjType subObj, bool IsRelative, TriggerZoneCategory tzType, OtkVector3 value, ref MoveTriggerZone mtz)
        {
            bool returnStatus = false;

            // Pos.Y
            if ((tzType == TriggerZoneCategory.Category01 || tzType == TriggerZoneCategory.Category02) && move == WhatToMove.POSITION)
            {
                // Move Pos.Y Down ref
                if (subObj.HasAtLeastOneFlagFast(SelectedSubObjType.Z_ANY_TZ_MAIN_POINTS_WALLS)
                    && subObj.HasAtLeastOneFlagFast(SelectedSubObjType.__TRIGGERZONE_FLOOR | SelectedSubObjType.__TRIGGERZONE_TOP) == false)
                {
                    if (IsRelative)
                    {
                        mtz.FloorPosY += (value.Y * 100f);
                    }
                    else
                    {
                        mtz.FloorPosY = (value.Y * 100f);
                    }

                    returnStatus = true;
                }

                // Move Pos.Y FLOOR ref
                else if (subObj.HasFlagFast(SelectedSubObjType.__TRIGGERZONE_FLOOR)
                    && subObj.HasAtLeastOneFlagFast(SelectedSubObjType.Z_ANY_TZ_MAIN_POINTS_WALLS | SelectedSubObjType.__TRIGGERZONE_TOP) == false)
                {
                    float oldUpPos = mtz.FloorPosY + mtz.MoreHeight;

                    if (IsRelative)
                    {
                        mtz.FloorPosY += (value.Y * 100f);
                    }
                    else
                    {
                        mtz.FloorPosY = (value.Y * 100f);
                    }

                    mtz.MoreHeight = oldUpPos - mtz.FloorPosY;

                    returnStatus = true;
                }

                // Move Pos.Y HEIGHT ref
                else if (subObj.HasFlagFast(SelectedSubObjType.__TRIGGERZONE_TOP)
                    && subObj.HasAtLeastOneFlagFast(SelectedSubObjType.Z_ANY_TZ_MAIN_POINTS_WALLS | SelectedSubObjType.__TRIGGERZONE_FLOOR) == false)
                {
                    if (IsRelative)
                    {
                        mtz.MoreHeight += (value.Y * 100f);
                    }
                    else
                    {
                        mtz.MoreHeight = (value.Y * 100f) - mtz.FloorPosY;
                    }

                    returnStatus = true;
                }
            }

            if (tzType == TriggerZoneCategory.Category01)
            {
                if (move == WhatToMove.POSITION)
                {
                    // move points como block XZ
                    if (subObj.HasAtLeastOneFlagFast(SelectedSubObjType.Z_ANY_TZ_BLOCK_PARTS))
                    {
                        SysVector3 original = new SysVector3(mtz.Center_X, 0, mtz.Center_Z);
                        SysVector3 newCenter = new SysVector3(value.X * 100f, 0, value.Z * 100f);
                        SysVector3 displacement = newCenter - original;
                        if (IsRelative)
                        {
                            displacement = newCenter;
                        }

                        mtz.Corner0_X += displacement.X;
                        mtz.Corner0_Z += displacement.Z;
                        mtz.Corner1_X += displacement.X;
                        mtz.Corner1_Z += displacement.Z;
                        mtz.Corner2_X += displacement.X;
                        mtz.Corner2_Z += displacement.Z;
                        mtz.Corner3_X += displacement.X;
                        mtz.Corner3_Z += displacement.Z;

                        returnStatus = true;
                    }

                    // MOVE OS POINTS OU OS WALL
                    else // não pode ter os tipos de block junto
                    {
                        bool hasPoint0 = subObj.HasFlagFast(SelectedSubObjType.__TRIGGERZONE_CORNER_0);
                        bool hasPoint1 = subObj.HasFlagFast(SelectedSubObjType.__TRIGGERZONE_CORNER_1);
                        bool hasPoint2 = subObj.HasFlagFast(SelectedSubObjType.__TRIGGERZONE_CORNER_2);
                        bool hasPoint3 = subObj.HasFlagFast(SelectedSubObjType.__TRIGGERZONE_CORNER_3);

                        if (subObj.HasFlagFast(SelectedSubObjType.__TRIGGERZONE_WALL_01))
                        {
                            hasPoint0 = true;
                            hasPoint1 = true;
                        }

                        if (subObj.HasFlagFast(SelectedSubObjType.__TRIGGERZONE_WALL_12))
                        {
                            hasPoint1 = true;
                            hasPoint2 = true;
                        }

                        if (subObj.HasFlagFast(SelectedSubObjType.__TRIGGERZONE_WALL_23))
                        {
                            hasPoint2 = true;
                            hasPoint3 = true;
                        }

                        if (subObj.HasFlagFast(SelectedSubObjType.__TRIGGERZONE_WALL_30))
                        {
                            hasPoint3 = true;
                            hasPoint0 = true;
                        }

                        if (IsRelative)
                        {
                            if (hasPoint0)
                            {
                                mtz.Corner0_X += (value.X * 100f);
                                mtz.Corner0_Z += (value.Z * 100f);
                                returnStatus = true;
                            }
                            if (hasPoint1)
                            {
                                mtz.Corner1_X += (value.X * 100f);
                                mtz.Corner1_Z += (value.Z * 100f);
                                returnStatus = true;
                            }
                            if (hasPoint2)
                            {
                                mtz.Corner2_X += (value.X * 100f);
                                mtz.Corner2_Z += (value.Z * 100f);
                                returnStatus = true;
                            }
                            if (hasPoint3)
                            {
                                mtz.Corner3_X += (value.X * 100f);
                                mtz.Corner3_Z += (value.Z * 100f);
                                returnStatus = true;
                            }
                        }
                        else // Absoluto
                        {
                            if (subObj == SelectedSubObjType.__TRIGGERZONE_CORNER_0)
                            {
                                mtz.Corner0_X = value.X * 100f;
                                mtz.FloorPosY = value.Y * 100f;
                                mtz.Corner0_Z = value.Z * 100f;
                                returnStatus = true;
                            }
                            else if (subObj == SelectedSubObjType.__TRIGGERZONE_CORNER_1)
                            {
                                mtz.Corner1_X = value.X * 100f;
                                mtz.FloorPosY = value.Y * 100f;
                                mtz.Corner1_Z = value.Z * 100f;
                                returnStatus = true;
                            }
                            else if (subObj == SelectedSubObjType.__TRIGGERZONE_CORNER_2)
                            {
                                mtz.Corner2_X = value.X * 100f;
                                mtz.FloorPosY = value.Y * 100f;
                                mtz.Corner2_Z = value.Z * 100f;
                                returnStatus = true;
                            }
                            else if (subObj == SelectedSubObjType.__TRIGGERZONE_CORNER_3)
                            {
                                mtz.Corner3_X = value.X * 100f;
                                mtz.FloorPosY = value.Y * 100f;
                                mtz.Corner3_Z = value.Z * 100f;
                                returnStatus = true;
                            }
                        }
                    }

                    return returnStatus;
                }

                else if (move == WhatToMove.SCALE)
                {
                    // Move MoreHeight
                    if (subObj.HasAtLeastOneFlagFast(SelectedSubObjType.Z_ANY_DOWN_TZ_PARTS)
                        && subObj.HasFlagFast(SelectedSubObjType.__TRIGGERZONE_TOP) == false)
                    {
                        if (IsRelative)
                        {
                            mtz.MoreHeight += (value.Y * 100f);
                        }
                        else
                        {
                            mtz.MoreHeight = value.Y * 100f;
                        }

                        returnStatus = true;
                    }
                    // Move Pos.Y HEIGHT ref
                    else if (subObj.HasFlagFast(SelectedSubObjType.__TRIGGERZONE_TOP)
                        && subObj.HasAtLeastOneFlagFast(SelectedSubObjType.Z_ANY_DOWN_TZ_PARTS) == false)
                    {
                        float oldMoreHeight = mtz.MoreHeight;
                        float oldFloorPosY = mtz.FloorPosY;
                        float oldTop = oldMoreHeight + oldFloorPosY;

                        if (IsRelative)
                        {
                            mtz.MoreHeight += (value.Y * 100f);
                        }
                        else
                        {
                            mtz.MoreHeight = value.Y * 100f;
                        }

                        mtz.FloorPosY = oldTop - mtz.MoreHeight;

                        returnStatus = true;
                    }

                    // Scale as block // scale.Z
                    if (subObj.HasAtLeastOneFlagFast(SelectedSubObjType.Z_ANY_TZ_BLOCK_PARTS) && IsRelative)
                    {
                        MoveTriggerZoneScale(value, ref mtz);
                        returnStatus = true;
                    }

                    return returnStatus;
                }

                else if (move == WhatToMove.ANGLE && IsRelative && subObj.HasAtLeastOneFlagFast(SelectedSubObjType.Z_ANY_TZ_BLOCK_PARTS)
                    && subObj.HasAtLeastOneFlagFast(SelectedSubObjType.Z_ANY_POINT_PARTS | SelectedSubObjType.Z_ANY_WALL_PARTS) == false)
                {
                    OtkMatrix4 rotation = OtkMatrix4.CreateRotationY(value.Y);

                    OtkVector3 savedCenter = new OtkVector3(mtz.Center_X, 0, mtz.Center_Z);
                    OtkVector3 savedPos0 = new OtkVector3(mtz.Corner0_X, 0, mtz.Corner0_Z);
                    OtkVector3 savedPos1 = new OtkVector3(mtz.Corner1_X, 0, mtz.Corner1_Z);
                    OtkVector3 savedPos2 = new OtkVector3(mtz.Corner2_X, 0, mtz.Corner2_Z);
                    OtkVector3 savedPos3 = new OtkVector3(mtz.Corner3_X, 0, mtz.Corner3_Z);

                    var pos0 = (new OtkVector4(savedPos0 - savedCenter, 1) * rotation).Xyz + savedCenter;
                    var pos1 = (new OtkVector4(savedPos1 - savedCenter, 1) * rotation).Xyz + savedCenter;
                    var pos2 = (new OtkVector4(savedPos2 - savedCenter, 1) * rotation).Xyz + savedCenter;
                    var pos3 = (new OtkVector4(savedPos3 - savedCenter, 1) * rotation).Xyz + savedCenter;

                    mtz.Corner0_X = pos0.X;
                    mtz.Corner0_Z = pos0.Z;
                    mtz.Corner1_X = pos1.X;
                    mtz.Corner1_Z = pos1.Z;
                    mtz.Corner2_X = pos2.X;
                    mtz.Corner2_Z = pos2.Z;
                    mtz.Corner3_X = pos3.X;
                    mtz.Corner3_Z = pos3.Z;

                    return true;
                }

            }
            else if (tzType == TriggerZoneCategory.Category02)
            {
                if (move == WhatToMove.POSITION)
                {
                    // pos.XZ
                    if (subObj.HasAtLeastOneFlagFast(SelectedSubObjType.Z_ANY_TZ_BLOCK_PARTS | SelectedSubObjType.__TRIGGERZONE_CORNER_0))
                    {
                        if (IsRelative)
                        {
                            mtz.Corner0_X += (value.X * 100f);
                            mtz.Corner0_Z += (value.Z * 100f);
                        }
                        else
                        {
                            mtz.Corner0_X = (value.X * 100f);
                            mtz.Corner0_Z = (value.Z * 100f);
                        }
                        returnStatus = true;
                    }

                    return returnStatus;
                }

                else if (move == WhatToMove.SCALE)
                {
                    // CircleRadius

                    if (subObj.HasAtLeastOneFlagFast(SelectedSubObjType.Z_ANY_TZ_BLOCK_PARTS | SelectedSubObjType.__TRIGGERZONE_CORNER_0))
                    {
                        if (IsRelative)
                        {
                            mtz.CircleRadius += (value.Z * 100f);
                        }
                        else
                        {
                            mtz.CircleRadius = value.Z * 100f;
                        }

                        returnStatus = true;
                    }

                    // Altura
                    if (subObj.HasAtLeastOneFlagFast( // down
                      SelectedSubObjType.MAIN_OBJ
                      | SelectedSubObjType.__TRIGGERZONE_CORNER_0
                      | SelectedSubObjType.__TRIGGERZONE_FLOOR
                      ) && subObj.HasFlagFast(SelectedSubObjType.__TRIGGERZONE_TOP) == false)
                    {
                        if (IsRelative)
                        {
                            mtz.MoreHeight += (value.Y * 100f);
                        }
                        else
                        {
                            mtz.MoreHeight = value.Y * 100f;
                        }

                        returnStatus = true;
                    }
                    else if (subObj.HasAtLeastOneFlagFast( // height
                       SelectedSubObjType.MAIN_OBJ
                       | SelectedSubObjType.__TRIGGERZONE_CORNER_0
                       | SelectedSubObjType.__TRIGGERZONE_FLOOR
                       ) == false && subObj.HasFlagFast(SelectedSubObjType.__TRIGGERZONE_TOP))
                    {
                        float oldMoreHeight = mtz.MoreHeight;
                        float oldFloorPosY = mtz.FloorPosY;
                        float oldTop = oldMoreHeight + oldFloorPosY;

                        if (IsRelative)
                        {
                            mtz.MoreHeight += (value.Y * 100f);
                        }
                        else
                        {
                            mtz.MoreHeight = value.Y * 100f;
                        }

                        mtz.FloorPosY = oldTop - mtz.MoreHeight;

                        returnStatus = true;
                    }

                    return returnStatus;
                }

            }

            return returnStatus;
        }

        private static void MoveTriggerZoneScale(OtkVector3 value, ref MoveTriggerZone mtz) 
        {
            OtkVector3 p1 = new OtkVector3(mtz.Corner0_X, 0, mtz.Corner0_Z);
            OtkVector3 p2 = new OtkVector3(mtz.Corner1_X, 0, mtz.Corner1_Z);
            OtkVector3 p3 = new OtkVector3(mtz.Corner2_X, 0, mtz.Corner2_Z);
            OtkVector3 p4 = new OtkVector3(mtz.Corner3_X, 0, mtz.Corner3_Z);

            var savedP1 = p1;
            var savedP2 = p2;
            var savedP3 = p3;
            var savedP4 = p4;

            MoveObj.MoveZoneWallScale(ref p1, ref p2, value.Z, savedP1, savedP2);
            MoveObj.MoveZoneWallScale(ref p2, ref p3, value.Z, savedP2, savedP3);
            MoveObj.MoveZoneWallScale(ref p3, ref p4, value.Z, savedP3, savedP4);
            MoveObj.MoveZoneWallScale(ref p4, ref p1, value.Z, savedP4, savedP1);

            mtz.Corner0_X = p1.X;
            mtz.Corner0_Z = p1.Z;
            mtz.Corner1_X = p2.X;
            mtz.Corner1_Z = p2.Z;
            mtz.Corner2_X = p3.X;
            mtz.Corner2_Z = p3.Z;
            mtz.Corner3_X = p4.X;
            mtz.Corner3_Z = p4.Z;

            if (float.IsNaN(value.Z) == false && float.IsInfinity(value.Z) == false && MoveGizmoManager.SharedScale_One_Per_Frame == false)
            {
                MoveGizmoManager.SharedScale.Z += value.Z;
                MoveGizmoManager.SharedScale_One_Per_Frame = true;
            }
        }

        public static bool ReturnMatrix4ToGizmo(SubObjToEdit subObj, MoveTriggerZone mtz, out OtkMatrix4? matrix4) 
        {
            if (mtz.Category == TriggerZoneCategory.Category02)
            {
                if (subObj == SubObjToEdit.MAIN_OBJ || subObj == SubObjToEdit.__TRIGGERZONE_FLOOR || subObj == SubObjToEdit.__TRIGGERZONE_CORNER_0)
                {
                    OtkVector3 scale = OtkVector3.One;
                    scale.X = 1f;
                    scale.Y = mtz.MoreHeight / 100f;
                    scale.Z = mtz.CircleRadius / 100f;

                    matrix4 = OtkMatrix4.CreateScale(scale) * OtkMatrix4.CreateTranslation(new OtkVector3(mtz.Corner0_X / 100f, mtz.FloorPosY / 100f, mtz.Corner0_Z / 100f));
                    return true;
                }
                else if (subObj == SubObjToEdit.__TRIGGERZONE_TOP)
                {
                    OtkVector3 scale = OtkVector3.One;
                    scale.X = 1f;
                    scale.Y = mtz.MoreHeight / 100f;
                    scale.Z = mtz.CircleRadius / 100f;
                    matrix4 = OtkMatrix4.CreateScale(scale) * OtkMatrix4.CreateTranslation(new OtkVector3(mtz.Corner0_X / 100f, (mtz.FloorPosY + mtz.MoreHeight) / 100f, mtz.Corner0_Z / 100f));
                    return true;
                }

            }

            else if (mtz.Category == TriggerZoneCategory.Category01)
            {
                if (subObj == SubObjToEdit.MAIN_OBJ || subObj == SubObjToEdit.__TRIGGERZONE_FLOOR)
                {
                    OtkVector3 scale = OtkVector3.One;
                    scale.X = 1f;
                    scale.Y = mtz.MoreHeight / 100f;
                    scale.Z = MoveGizmoManager.SharedScale.Z;

                    matrix4 = OtkMatrix4.CreateScale(scale) * OtkMatrix4.CreateTranslation(new OtkVector3(mtz.Center_X / 100f, mtz.FloorPosY / 100f, mtz.Center_Z / 100f));
                    return true;
                }
                else if (subObj == SubObjToEdit.__TRIGGERZONE_TOP)
                {
                    OtkVector3 scale = OtkVector3.One;
                    scale.X = 1f;
                    scale.Y = mtz.MoreHeight / 100f;
                    scale.Z = MoveGizmoManager.SharedScale.Z;

                    matrix4 = OtkMatrix4.CreateScale(scale) * OtkMatrix4.CreateTranslation(new OtkVector3(mtz.Center_X / 100f, (mtz.FloorPosY + mtz.MoreHeight) / 100f, mtz.Center_Z / 100f));
                    return true;
                }
                else if (subObj == SubObjToEdit.__TRIGGERZONE_CORNER_0)
                {
                    OtkVector3 scale = OtkVector3.One;
                    scale.Y = mtz.MoreHeight / 100f;
                    matrix4 = OtkMatrix4.CreateScale(scale) * OtkMatrix4.CreateTranslation(new OtkVector3(mtz.Corner0_X / 100f, mtz.FloorPosY / 100f, mtz.Corner0_Z / 100f));
                    return true;
                }
                else if (subObj == SubObjToEdit.__TRIGGERZONE_CORNER_1)
                {
                    OtkVector3 scale = OtkVector3.One;
                    scale.Y = mtz.MoreHeight / 100f;
                    matrix4 = OtkMatrix4.CreateScale(scale) * OtkMatrix4.CreateTranslation(new OtkVector3(mtz.Corner1_X / 100f, mtz.FloorPosY / 100f, mtz.Corner1_Z / 100f));
                    return true;
                }
                else if (subObj == SubObjToEdit.__TRIGGERZONE_CORNER_2)
                {
                    OtkVector3 scale = OtkVector3.One;
                    scale.Y = mtz.MoreHeight / 100f;
                    matrix4 = OtkMatrix4.CreateScale(scale) * OtkMatrix4.CreateTranslation(new OtkVector3(mtz.Corner2_X / 100f, mtz.FloorPosY / 100f, mtz.Corner2_Z / 100f));
                    return true;
                }
                else if (subObj == SubObjToEdit.__TRIGGERZONE_CORNER_3)
                {
                    OtkVector3 scale = OtkVector3.One;
                    scale.Y = mtz.MoreHeight / 100f;
                    matrix4 = OtkMatrix4.CreateScale(scale) * OtkMatrix4.CreateTranslation(new OtkVector3(mtz.Corner3_X / 100f, mtz.FloorPosY / 100f, mtz.Corner3_Z / 100f));
                    return true;
                }
                else if (subObj == SubObjToEdit.__TRIGGERZONE_WALL_01)
                {
                    float cX = (mtz.Corner0_X + mtz.Corner1_X) / 2f;
                    float cZ = (mtz.Corner0_Z + mtz.Corner1_Z) / 2f;
                    var center = new OtkVector3(cX / 100f, mtz.FloorPosY / 100f, cZ / 100f);

                    float dx = (mtz.Corner1_X - mtz.Corner0_X) / 100f;
                    float dz = (mtz.Corner1_Z - mtz.Corner0_Z) / 100f;
                    float dist = MathF.Abs(MathF.Sqrt(dx * dx + dz * dz));

                    OtkVector3 scale = OtkVector3.One;
                    scale.Y = mtz.MoreHeight / 100f;
                    scale.Z = dist;

                    var rot = CreatePerpendicularYRotationMatrix(mtz.Corner0_X, mtz.Corner0_Z, mtz.Corner1_X, mtz.Corner1_Z);
                    matrix4 = OtkMatrix4.CreateScale(scale) * rot * OtkMatrix4.CreateTranslation(center);
                    return true;
                }
                else if (subObj == SubObjToEdit.__TRIGGERZONE_WALL_12)
                {
                    float cX = (mtz.Corner1_X + mtz.Corner2_X) / 2f;
                    float cZ = (mtz.Corner1_Z + mtz.Corner2_Z) / 2f;
                    var center = new OtkVector3(cX / 100f, mtz.FloorPosY / 100f, cZ / 100f);

                    float dx = (mtz.Corner2_X - mtz.Corner1_X) / 100f;
                    float dz = (mtz.Corner2_Z - mtz.Corner1_Z) / 100f;
                    float dist = MathF.Abs(MathF.Sqrt(dx * dx + dz * dz));

                    OtkVector3 scale = OtkVector3.One;
                    scale.Y = mtz.MoreHeight / 100f;
                    scale.Z = dist;

                    var rot = CreatePerpendicularYRotationMatrix(mtz.Corner1_X, mtz.Corner1_Z, mtz.Corner2_X, mtz.Corner2_Z);
                    matrix4 = OtkMatrix4.CreateScale(scale) * rot * OtkMatrix4.CreateTranslation(center);
                    return true;
                }
                else if (subObj == SubObjToEdit.__TRIGGERZONE_WALL_23)
                {
                    float cX = (mtz.Corner2_X + mtz.Corner3_X) / 2f;
                    float cZ = (mtz.Corner2_Z + mtz.Corner3_Z) / 2f;
                    var center = new OtkVector3(cX / 100f, mtz.FloorPosY / 100f, cZ / 100f);

                    float dx = (mtz.Corner3_X - mtz.Corner2_X) / 100f;
                    float dz = (mtz.Corner3_Z - mtz.Corner2_Z) / 100f;
                    float dist = MathF.Abs(MathF.Sqrt(dx * dx + dz * dz));

                    OtkVector3 scale = OtkVector3.One;
                    scale.Y = mtz.MoreHeight / 100f;
                    scale.Z = dist;

                    var rot = CreatePerpendicularYRotationMatrix(mtz.Corner2_X, mtz.Corner2_Z, mtz.Corner3_X, mtz.Corner3_Z);
                    matrix4 = OtkMatrix4.CreateScale(scale) * rot * OtkMatrix4.CreateTranslation(center);
                    return true;
                }
                else if (subObj == SubObjToEdit.__TRIGGERZONE_WALL_30)
                {
                    float cX = (mtz.Corner3_X + mtz.Corner0_X) / 2f;
                    float cZ = (mtz.Corner3_Z + mtz.Corner0_Z) / 2f;
                    var center = new OtkVector3(cX / 100f, mtz.FloorPosY / 100f, cZ / 100f);

                    float dx = (mtz.Corner0_X - mtz.Corner3_X) / 100f;
                    float dz = (mtz.Corner0_Z - mtz.Corner3_Z) / 100f;
                    float dist = MathF.Abs(MathF.Sqrt(dx * dx + dz * dz));

                    OtkVector3 scale = OtkVector3.One;
                    scale.Y = mtz.MoreHeight / 100f;
                    scale.Z = dist;

                    var rot = CreatePerpendicularYRotationMatrix(mtz.Corner3_X, mtz.Corner3_Z, mtz.Corner0_X, mtz.Corner0_Z);
                    matrix4 = OtkMatrix4.CreateScale(scale) * rot * OtkMatrix4.CreateTranslation(center);
                    return true;
                }

            }

            matrix4 = null;
            return false;
        }

 
        public static OtkMatrix4 CreatePerpendicularYRotationMatrix(
        float aX, float aZ,
        float bX, float bZ)
        {
            float dx = bX - aX;
            float dz = bZ - aZ;

            if (MathF.Abs(dx) < 1e-6f && MathF.Abs(dz) < 1e-6f) { return OtkMatrix4.Identity; }

            // Ângulo da reta no plano XZ (em radianos)
            float lineAngleRad = MathF.Atan2(dx, dz);

            return OtkMatrix4.CreateRotationY(lineAngleRad);
        }

    }

    public struct MoveTriggerZone
    {
        public float Corner0_X; //CirclePos_X
        public float Corner0_Z; //CirclePos_Z
        public float Corner1_X;
        public float Corner1_Z;
        public float Corner2_X;
        public float Corner2_Z;
        public float Corner3_X;
        public float Corner3_Z;
        public float Center_X;
        public float Center_Y;
        public float Center_Z;
        public float FloorPosY;
        public float MoreHeight;
        public float CircleRadius;

        public TriggerZoneCategory Category { get; init; }

        public void CheckLimits() 
        {
            Utils.ToMoveCheckLimits(ref Corner0_X);
            Utils.ToMoveCheckLimits(ref Corner0_Z);
            Utils.ToMoveCheckLimits(ref Corner1_X);
            Utils.ToMoveCheckLimits(ref Corner1_Z);
            Utils.ToMoveCheckLimits(ref Corner2_X);
            Utils.ToMoveCheckLimits(ref Corner2_Z);
            Utils.ToMoveCheckLimits(ref Corner3_X);
            Utils.ToMoveCheckLimits(ref Corner3_Z);
            Utils.ToMoveCheckLimits(ref Center_X);
            Utils.ToMoveCheckLimits(ref Center_Y);
            Utils.ToMoveCheckLimits(ref Center_Z);
            Utils.ToMoveCheckLimits(ref FloorPosY);
            Utils.ToMoveCheckLimits(ref MoreHeight);
            Utils.ToMoveCheckLimits(ref CircleRadius);
        }

        public void UpdateCenterPos() 
        {
            if (Category == TriggerZoneCategory.Category01)
            {
                Center_X = (Corner0_X + Corner1_X + Corner2_X + Corner3_X) / 4;
                Center_Z = (Corner0_Z + Corner1_Z + Corner2_Z + Corner3_Z) / 4;
            }
            else if (Category == TriggerZoneCategory.Category02)
            {
                Center_X = Corner0_X;
                Center_Z = Corner0_Z;
            }
            else 
            {
                Center_X = 0;
                Center_Z = 0;
            }


            if (Category == TriggerZoneCategory.Category01 || Category == TriggerZoneCategory.Category02)
            {
                float Ymin = FloorPosY;
                float Ymax = (FloorPosY + MoreHeight);
                if (Ymax < Ymin)
                {
                    (Ymax, Ymin) = (Ymin, Ymax);
                }
                Center_Y = Ymin + ((Ymax - Ymin) / 2);
            }
            else 
            {
                Center_Y = 0;
            }
        }

    
    }
}
