using Archives.AProject;
using Archives.Others;
using NsCamera;
using Re4QuadSRC.Enums;
using Re4QuadUtils;
using System;

namespace GuiControl.MoveCtrlAndGizmo
{
    public static class MoveObj
    {
        public static void MoveObjPositionXYZ(ref OtkVector3 refPos, float dragX, float dragY, Camera camera, MoveDirection moveDirection)
        {
            float MousePosX = dragX;
            float MousePosY = dragY;
            if (MoveObjCtrl.MoveRelativeToCamera) { MousePosY = -dragY; }

            float sensitivity = 0.001f * MoveObjCtrl.MoveSpeedMultiplier;

            OtkVector3 pos = refPos;

            if (moveDirection == MoveDirection.X)
            {
                if (MoveObjCtrl.MoveRelativeToCamera)
                {
                    pos = refPos + (camera.MoveObjRight * (MousePosX * sensitivity));
                }
                else
                {
                    pos.X = refPos.X + (MousePosX * sensitivity);
                }
            }
            else if (moveDirection == MoveDirection.Y)
            {
                pos.Y = refPos.Y + (MousePosY * sensitivity);
            }
            else if (moveDirection == MoveDirection.Z)
            {
                if (MoveObjCtrl.MoveRelativeToCamera)
                {
                    pos = refPos + (camera.MoveObjFront * (MousePosY * sensitivity));
                }
                else
                {
                    pos.Z = refPos.Z + (MousePosY * sensitivity);
                }
            }
            else if (moveDirection == (MoveDirection.X | MoveDirection.Y))
            {
                if (MoveObjCtrl.MoveRelativeToCamera)
                {
                    pos = refPos + (camera.MoveObjRight * (MousePosX * sensitivity));
                    pos.Y = refPos.Y + (MousePosY * sensitivity);
                }
                else
                {
                    pos.X = refPos.X + (MousePosX * sensitivity);
                    pos.Y = refPos.Y + (MousePosY * sensitivity);
                }
            }
            else if (moveDirection == (MoveDirection.X | MoveDirection.Z))
            {
                if (MoveObjCtrl.MoveRelativeToCamera)
                {
                    pos = refPos + (camera.MoveObjRight * (MousePosX * sensitivity)) + (camera.MoveObjFront * (MousePosY * sensitivity));
                }
                else
                {
                    pos.X = refPos.X + (MousePosX * sensitivity);
                    pos.Z = refPos.Z + (MousePosY * sensitivity);
                }
            }
            else if (moveDirection == (MoveDirection.Y | MoveDirection.Z))
            {
                if (MoveObjCtrl.MoveRelativeToCamera)
                {
                    pos = refPos + (camera.MoveObjRight * (MousePosX * sensitivity));
                    pos.Y = refPos.Y + (MousePosY * sensitivity);
                }
                else
                {
                    pos.Y = refPos.Y + (MousePosY * sensitivity);
                    pos.Z = refPos.Z + (MousePosX * sensitivity);
                }
            }

            if (MoveObjCtrl.ObjKeepOnGround && !(moveDirection == MoveDirection.Y) && SceneManager.GetSelectedRoom != null)
            {
                pos.Y = SceneManager.GetSelectedRoom.DropToGround(pos);
            }

            refPos = pos;
        }

        // triggerZone
        public static void MoveTriggerZonePositionXZ(ref MoveTriggerZone mtz, float dragX, float dragY, Camera camera, MoveDirection moveDirection, SelectedSubObjType selected, SubObjType lastSelected)
        {
            float MousePosX = dragX;
            float MousePosY = dragY;
            if (MoveObjCtrl.MoveRelativeToCamera) { MousePosY = -dragY; }

            MoveTriggerZone savedMTZ = mtz; // copia

            if (mtz.Category == TriggerZoneCategory.Category01)
            {
                if (selected.HasAtLeastOneFlagFast(SelectedSubObjType.Z_ANY_TZ_BLOCK_PARTS))
                {
                    OtkVector3 pos0 = MoveZonePosition(new OtkVector3(savedMTZ.Corner0_X, 0, savedMTZ.Corner0_Z), MousePosX, MousePosY, camera, moveDirection);
                    OtkVector3 pos1 = MoveZonePosition(new OtkVector3(savedMTZ.Corner1_X, 0, savedMTZ.Corner1_Z), MousePosX, MousePosY, camera, moveDirection);
                    OtkVector3 pos2 = MoveZonePosition(new OtkVector3(savedMTZ.Corner2_X, 0, savedMTZ.Corner2_Z), MousePosX, MousePosY, camera, moveDirection);
                    OtkVector3 pos3 = MoveZonePosition(new OtkVector3(savedMTZ.Corner3_X, 0, savedMTZ.Corner3_Z), MousePosX, MousePosY, camera, moveDirection);
                    mtz.Corner0_X = pos0.X;
                    mtz.Corner0_Z = pos0.Z;
                    mtz.Corner1_X = pos1.X;
                    mtz.Corner1_Z = pos1.Z;
                    mtz.Corner2_X = pos2.X;
                    mtz.Corner2_Z = pos2.Z;
                    mtz.Corner3_X = pos3.X;
                    mtz.Corner3_Z = pos3.Z;
                }

                if (selected.HasAtLeastOneFlagFast(SelectedSubObjType.__TRIGGERZONE_CORNER_0 | SelectedSubObjType.__TRIGGERZONE_WALL_01 | SelectedSubObjType.__TRIGGERZONE_WALL_30)) // point0
                {
                    OtkVector3 pos0 = MoveZonePosition(new OtkVector3(savedMTZ.Corner0_X, 0, savedMTZ.Corner0_Z), MousePosX, MousePosY, camera, moveDirection);
                    mtz.Corner0_X = pos0.X;
                    mtz.Corner0_Z = pos0.Z;
                }
                
                if (selected.HasAtLeastOneFlagFast(SelectedSubObjType.__TRIGGERZONE_CORNER_1 | SelectedSubObjType.__TRIGGERZONE_WALL_01 | SelectedSubObjType.__TRIGGERZONE_WALL_12)) // point1
                {
                    OtkVector3 pos1 = MoveZonePosition(new OtkVector3(savedMTZ.Corner1_X, 0, savedMTZ.Corner1_Z), MousePosX, MousePosY, camera, moveDirection);
                    mtz.Corner1_X = pos1.X;
                    mtz.Corner1_Z = pos1.Z;
                }

                if (selected.HasAtLeastOneFlagFast(SelectedSubObjType.__TRIGGERZONE_CORNER_2 | SelectedSubObjType.__TRIGGERZONE_WALL_12 | SelectedSubObjType.__TRIGGERZONE_WALL_23)) // point2
                {
                    OtkVector3 pos2 = MoveZonePosition(new OtkVector3(savedMTZ.Corner2_X, 0, savedMTZ.Corner2_Z), MousePosX, MousePosY, camera, moveDirection);
                    mtz.Corner2_X = pos2.X;
                    mtz.Corner2_Z = pos2.Z;
                }
                
                if (selected.HasAtLeastOneFlagFast(SelectedSubObjType.__TRIGGERZONE_CORNER_3 | SelectedSubObjType.__TRIGGERZONE_WALL_30 | SelectedSubObjType.__TRIGGERZONE_WALL_23)) // point3
                {
                    OtkVector3 pos3 = MoveZonePosition(new OtkVector3(savedMTZ.Corner3_X, 0, savedMTZ.Corner3_Z), MousePosX, MousePosY, camera, moveDirection);
                    mtz.Corner3_X = pos3.X;
                    mtz.Corner3_Z = pos3.Z;
                }

                if (selected.HasAtLeastOneFlagFast(SelectedSubObjType.Z_ANY_TRIGGERZONE_PARTS))
                {
                    OtkVector3 posCenter = MoveZonePosition(new OtkVector3(savedMTZ.Center_X, 0, savedMTZ.Center_Z), MousePosX, MousePosY, camera, moveDirection);
                    mtz.Center_X = posCenter.X;
                    mtz.Center_Z = posCenter.Z;
                }
            }
            else if (mtz.Category == TriggerZoneCategory.Category02)
            {
                if (selected.HasAtLeastOneFlagFast(SelectedSubObjType.MAIN_OBJ | SelectedSubObjType.__TRIGGERZONE_TOP | SelectedSubObjType.__TRIGGERZONE_FLOOR | SelectedSubObjType.__TRIGGERZONE_CORNER_0))
                {
                    OtkVector3 pos0 = MoveZonePosition(new OtkVector3(savedMTZ.Corner0_X, 0, savedMTZ.Corner0_Z), MousePosX, MousePosY, camera, moveDirection);
                    mtz.Corner0_X = pos0.X;
                    mtz.Corner0_Z = pos0.Z;

                    OtkVector3 posCenter = MoveZonePosition(new OtkVector3(savedMTZ.Center_X, 0, savedMTZ.Center_Z), MousePosX, MousePosY, camera, moveDirection);
                    mtz.Center_X = posCenter.X;
                    mtz.Center_Z = posCenter.Z;
                }
            }

            if (MoveObjCtrl.TriggerZoneKeepOnGround && !(moveDirection == MoveDirection.Y) && SceneManager.GetSelectedRoom != null
                && (mtz.Category == TriggerZoneCategory.Category01 || mtz.Category == TriggerZoneCategory.Category02))
            {
                if (lastSelected == SubObjType.__TRIGGERZONE_CORNER_0)
                {
                    mtz.FloorPosY = SceneManager.GetSelectedRoom.DropToGround(new OtkVector3(mtz.Corner0_X / 100f, savedMTZ.FloorPosY / 100f, mtz.Corner0_Z / 100f)) * 100f;
                }
                else if (lastSelected == SubObjType.__TRIGGERZONE_CORNER_1 && mtz.Category == TriggerZoneCategory.Category01)
                {
                    mtz.FloorPosY = SceneManager.GetSelectedRoom.DropToGround(new OtkVector3(mtz.Corner1_X / 100f, savedMTZ.FloorPosY / 100f, mtz.Corner1_Z / 100f)) * 100f;
                }
                else if (lastSelected == SubObjType.__TRIGGERZONE_CORNER_2 && mtz.Category == TriggerZoneCategory.Category01)
                {
                    mtz.FloorPosY = SceneManager.GetSelectedRoom.DropToGround(new OtkVector3(mtz.Corner2_X / 100f, savedMTZ.FloorPosY / 100f, mtz.Corner2_Z / 100f)) * 100f;
                }
                else if (lastSelected == SubObjType.__TRIGGERZONE_CORNER_3 && mtz.Category == TriggerZoneCategory.Category01)
                {
                    mtz.FloorPosY = SceneManager.GetSelectedRoom.DropToGround(new OtkVector3(mtz.Corner3_X / 100f, savedMTZ.FloorPosY / 100f, mtz.Corner3_Z / 100f)) * 100f;
                }

                else if(lastSelected == SubObjType.__TRIGGERZONE_WALL_01 && mtz.Category == TriggerZoneCategory.Category01)
                {
                    float cX = (mtz.Corner0_X + mtz.Corner1_X) / 2f;
                    float cZ = (mtz.Corner0_Z + mtz.Corner1_Z) / 2f;
                    mtz.FloorPosY = SceneManager.GetSelectedRoom.DropToGround(new OtkVector3(cX / 100f, savedMTZ.FloorPosY / 100f, cZ / 100f)) * 100f;
                }
                else if (lastSelected == SubObjType.__TRIGGERZONE_WALL_12 && mtz.Category == TriggerZoneCategory.Category01)
                {
                    float cX = (mtz.Corner1_X + mtz.Corner2_X) / 2f;
                    float cZ = (mtz.Corner1_Z + mtz.Corner2_Z) / 2f;
                    mtz.FloorPosY = SceneManager.GetSelectedRoom.DropToGround(new OtkVector3(cX / 100f, savedMTZ.FloorPosY / 100f, cZ / 100f)) * 100f;
                }
                else if (lastSelected == SubObjType.__TRIGGERZONE_WALL_23 && mtz.Category == TriggerZoneCategory.Category01)
                {
                    float cX = (mtz.Corner2_X + mtz.Corner3_X) / 2f;
                    float cZ = (mtz.Corner2_Z + mtz.Corner3_Z) / 2f;
                    mtz.FloorPosY = SceneManager.GetSelectedRoom.DropToGround(new OtkVector3(cX / 100f, savedMTZ.FloorPosY / 100f, cZ / 100f)) * 100f;
                }
                else if (lastSelected == SubObjType.__TRIGGERZONE_WALL_30 && mtz.Category == TriggerZoneCategory.Category01)
                {
                    float cX = (mtz.Corner3_X + mtz.Corner0_X) / 2f;
                    float cZ = (mtz.Corner3_Z + mtz.Corner0_Z) / 2f;
                    mtz.FloorPosY = SceneManager.GetSelectedRoom.DropToGround(new OtkVector3(cX / 100f, savedMTZ.FloorPosY / 100f, cZ / 100f)) * 100f;
                }

                else if (lastSelected == SubObjType.__TRIGGERZONE_TOP)
                {
                    mtz.UpdateCenterPos();
                    float newTop = SceneManager.GetSelectedRoom.DropToGround(new OtkVector3(mtz.Center_X / 100f, (savedMTZ.FloorPosY + savedMTZ.MoreHeight) / 100f, mtz.Center_Z / 100f)) * 100f;
                    mtz.MoreHeight = newTop - savedMTZ.FloorPosY;
                }
                else if(lastSelected == SubObjType.__TRIGGERZONE_FLOOR)
                {
                    mtz.UpdateCenterPos();
                    float oldUpPos = savedMTZ.FloorPosY + savedMTZ.MoreHeight;
                    mtz.FloorPosY = SceneManager.GetSelectedRoom.DropToGround(new OtkVector3(mtz.Center_X / 100f, savedMTZ.FloorPosY / 100f, mtz.Center_Z / 100f)) * 100f;
                    mtz.MoreHeight = oldUpPos - mtz.FloorPosY;
                }

                else
                {
                    mtz.UpdateCenterPos();
                    mtz.FloorPosY = SceneManager.GetSelectedRoom.DropToGround(new OtkVector3(mtz.Center_X / 100f, savedMTZ.FloorPosY / 100f, mtz.Center_Z / 100f)) * 100f;
                }
            }
        }

        private static OtkVector3 MoveZonePosition(OtkVector3 savedPos, float MousePosX, float MousePosY, Camera camera, MoveDirection moveDirection) 
        {
            OtkVector3 vec = savedPos;
            float sensitivity = 0.1f * MoveObjCtrl.MoveSpeedMultiplier;

            if (moveDirection == MoveDirection.X)
            {
                if (MoveObjCtrl.MoveRelativeToCamera)
                {
                    vec = savedPos + (camera.MoveObjRight * (MousePosX * sensitivity));
                }
                else
                {
                    vec.X = savedPos.X + (MousePosX * sensitivity);
                }
            }
            else if (moveDirection == MoveDirection.Z)
            {
                if (MoveObjCtrl.MoveRelativeToCamera)
                {
                    vec = savedPos + (camera.MoveObjFront * (MousePosY * sensitivity));
                }
                else
                {
                    vec.Z = savedPos.Z + (MousePosY * sensitivity);
                }
            }
            else if (moveDirection == (MoveDirection.X | MoveDirection.Z))
            {
                if (MoveObjCtrl.MoveRelativeToCamera)
                {
                    vec = savedPos + (camera.MoveObjRight * (MousePosX * sensitivity)) + (camera.MoveObjFront * (MousePosY * sensitivity));
                }
                else
                {
                    vec.X = savedPos.X + (MousePosX * sensitivity);
                    vec.Z = savedPos.Z + (MousePosY * sensitivity);
                }
            }
            return vec;
        }

        public static void MoveZoneWallScale(ref OtkVector3 pointA, ref OtkVector3 pointB, float sensitivity, OtkVector3 oldPointA, OtkVector3 oldPointB)
        {
            OtkVector3 direction = OtkVector3.Normalize((oldPointA - oldPointB) / 100);
            float yaw = (float)MathF.Atan2(direction.Z, direction.X);
            OtkVector3 side = OtkVector3.Zero;
            side.X = (float)MathF.Cos(yaw);
            side.Z = (float)MathF.Sin(yaw);
            side = OtkVector3.Normalize(side);
            OtkVector3 front = OtkVector3.Normalize(OtkVector3.Cross(side, OtkVector3.UnitY));
            pointA += front * sensitivity;
            pointB += front * sensitivity;
        }

        public static void MoveTriggerZonePositionY(ref MoveTriggerZone mtz, float dragY, SelectedSubObjType selected)
        {
            float MousePosY = -dragY;
            float sensitivity = 0.1f * MoveObjCtrl.MoveSpeedMultiplier * MousePosY;

            if (selected.HasAtLeastOneFlagFast(SelectedSubObjType.Z_ANY_TZ_MAIN_POINTS_WALLS)
                && selected.HasAtLeastOneFlagFast(SelectedSubObjType.__TRIGGERZONE_FLOOR | SelectedSubObjType.__TRIGGERZONE_TOP) == false)
            {
                mtz.FloorPosY += sensitivity;
            }
            else if (selected.HasAtLeastOneFlagFast(SelectedSubObjType.__TRIGGERZONE_FLOOR)
                 && selected.HasAtLeastOneFlagFast(SelectedSubObjType.Z_ANY_TZ_MAIN_POINTS_WALLS | SelectedSubObjType.__TRIGGERZONE_TOP) == false)
            {
                float oldUpPos = mtz.FloorPosY + mtz.MoreHeight;
                mtz.FloorPosY += sensitivity;
                mtz.MoreHeight = oldUpPos - mtz.FloorPosY;
            }
            else if (selected.HasAtLeastOneFlagFast(SelectedSubObjType.__TRIGGERZONE_TOP)
              && selected.HasAtLeastOneFlagFast(SelectedSubObjType.Z_ANY_TZ_MAIN_POINTS_WALLS | SelectedSubObjType.__TRIGGERZONE_FLOOR) == false)
            {
                mtz.MoreHeight += sensitivity;
            }
        }

        public static void MoveTriggerZoneHeight(ref MoveTriggerZone mtz, float drag, SelectedSubObjType selected)
        {
            float sensitivity = 0.05f * MoveObjCtrl.MoveSpeedMultiplier * drag;

            if (selected.HasAtLeastOneFlagFast(SelectedSubObjType.Z_ANY_DOWN_TZ_PARTS))
            {
                mtz.MoreHeight += sensitivity;
            }
            else if (selected.HasAtLeastOneFlagFast(SelectedSubObjType.__TRIGGERZONE_TOP))
            {
                float oldMoreHeight = mtz.MoreHeight;
                float oldFloorPosY = mtz.FloorPosY;
                float oldTop = oldMoreHeight + oldFloorPosY;
                mtz.MoreHeight += sensitivity;
                mtz.FloorPosY = oldTop - mtz.MoreHeight;
            }
        }

        public static void MoveTriggerZoneRotate(ref MoveTriggerZone mtz, float drag, SelectedSubObjType selected)
        {
            if (selected.HasAtLeastOneFlagFast(SelectedSubObjType.Z_ANY_TZ_BLOCK_PARTS)
             && selected.HasAtLeastOneFlagFast(SelectedSubObjType.Z_ANY_POINT_PARTS | SelectedSubObjType.Z_ANY_WALL_PARTS) == false)
            {
                float sensitivity = 0.00002f * MoveObjCtrl.MoveSpeedMultiplier * drag;

                OtkMatrix4 rotation = OtkMatrix4.CreateRotationY(sensitivity);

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
            }
        }

        public static void MoveTriggerZoneScale(ref MoveTriggerZone mtz, float drag, SelectedSubObjType selected)
        {
            if (selected.HasAtLeastOneFlagFast(SelectedSubObjType.Z_ANY_TZ_BLOCK_PARTS))
            {
                if (mtz.Category == TriggerZoneCategory.Category01)
                {
                    float sensitivity = 0.1f * MoveObjCtrl.MoveSpeedMultiplier * drag;

                    OtkVector3 savedPos0 = new OtkVector3(mtz.Corner0_X, 0, mtz.Corner0_Z);
                    OtkVector3 savedPos1 = new OtkVector3(mtz.Corner1_X, 0, mtz.Corner1_Z);
                    OtkVector3 savedPos2 = new OtkVector3(mtz.Corner2_X, 0, mtz.Corner2_Z);
                    OtkVector3 savedPos3 = new OtkVector3(mtz.Corner3_X, 0, mtz.Corner3_Z);

                    var pos0 = savedPos0;
                    var pos1 = savedPos1;
                    var pos2 = savedPos2;
                    var pos3 = savedPos3;

                    MoveZoneWallScale(ref pos0, ref pos1, sensitivity, savedPos0, savedPos1);
                    MoveZoneWallScale(ref pos1, ref pos2, sensitivity, savedPos1, savedPos2);
                    MoveZoneWallScale(ref pos2, ref pos3, sensitivity, savedPos2, savedPos3);
                    MoveZoneWallScale(ref pos3, ref pos0, sensitivity, savedPos3, savedPos0);

                    mtz.Corner0_X = pos0.X;
                    mtz.Corner0_Z = pos0.Z;
                    mtz.Corner1_X = pos1.X;
                    mtz.Corner1_Z = pos1.Z;
                    mtz.Corner2_X = pos2.X;
                    mtz.Corner2_Z = pos2.Z;
                    mtz.Corner3_X = pos3.X;
                    mtz.Corner3_Z = pos3.Z;
                }
                else if (mtz.Category == TriggerZoneCategory.Category02)
                {
                    float sensitivity = 0.01f * MoveObjCtrl.MoveSpeedMultiplier * drag;
                    mtz.CircleRadius += sensitivity;
                }
            }
        }

        public static void Move_TZ_Wall_ScaleFrontFace(ref MoveTriggerZone mtz, float drag, SelectedSubObjType selected) 
        {
            if (selected.HasAtLeastOneFlagFast(~SelectedSubObjType.Z_ANY_WALL_PARTS)) { return; }

            float sensitivity = 0.1f * MoveObjCtrl.MoveSpeedMultiplier * drag;

            OtkVector3 savedPos0 = new OtkVector3(mtz.Corner0_X, 0, mtz.Corner0_Z);
            OtkVector3 savedPos1 = new OtkVector3(mtz.Corner1_X, 0, mtz.Corner1_Z);
            OtkVector3 savedPos2 = new OtkVector3(mtz.Corner2_X, 0, mtz.Corner2_Z);
            OtkVector3 savedPos3 = new OtkVector3(mtz.Corner3_X, 0, mtz.Corner3_Z);

            var pos0 = savedPos0;
            var pos1 = savedPos1;
            var pos2 = savedPos2;
            var pos3 = savedPos3;

            if (selected.HasFlagFast(SelectedSubObjType.__TRIGGERZONE_WALL_01))
            {
                MoveZoneWallScale(ref pos0, ref pos1, sensitivity, savedPos0, savedPos1);
            }

            if (selected.HasFlagFast(SelectedSubObjType.__TRIGGERZONE_WALL_12))
            {
                MoveZoneWallScale(ref pos1, ref pos2, sensitivity, savedPos1, savedPos2);
            }

            if (selected.HasFlagFast(SelectedSubObjType.__TRIGGERZONE_WALL_23))
            {
                MoveZoneWallScale(ref pos2, ref pos3, sensitivity, savedPos2, savedPos3);
            }

            if (selected.HasFlagFast(SelectedSubObjType.__TRIGGERZONE_WALL_30))
            {
                MoveZoneWallScale(ref pos3, ref pos0, sensitivity, savedPos3, savedPos0);
            }

            mtz.Corner0_X = pos0.X;
            mtz.Corner0_Z = pos0.Z;
            mtz.Corner1_X = pos1.X;
            mtz.Corner1_Z = pos1.Z;
            mtz.Corner2_X = pos2.X;
            mtz.Corner2_Z = pos2.Z;
            mtz.Corner3_X = pos3.X;
            mtz.Corner3_Z = pos3.Z;
        }

        public static void Move_TZ_Wall_ScaleNarrowSide(ref MoveTriggerZone mtz, float drag, SelectedSubObjType selected)
        {
            if (selected.HasAtLeastOneFlagFast(~SelectedSubObjType.Z_ANY_WALL_PARTS)) { return; }

            float sensitivity = 0.05f * MoveObjCtrl.MoveSpeedMultiplier * -drag;

            if (selected.HasFlagFast(SelectedSubObjType.__TRIGGERZONE_WALL_01))
            {
                AdjustByDistance(ref mtz.Corner0_X, ref mtz.Corner0_Z, ref mtz.Corner1_X, ref mtz.Corner1_Z, sensitivity);
            }

            if (selected.HasFlagFast(SelectedSubObjType.__TRIGGERZONE_WALL_12))
            {
                AdjustByDistance(ref mtz.Corner1_X, ref mtz.Corner1_Z, ref mtz.Corner2_X, ref mtz.Corner2_Z, sensitivity);
            }

            if (selected.HasFlagFast(SelectedSubObjType.__TRIGGERZONE_WALL_23))
            {
                AdjustByDistance(ref mtz.Corner2_X, ref mtz.Corner2_Z, ref mtz.Corner3_X, ref mtz.Corner3_Z, sensitivity);
            }

            if (selected.HasFlagFast(SelectedSubObjType.__TRIGGERZONE_WALL_30))
            {
                AdjustByDistance(ref mtz.Corner3_X, ref mtz.Corner3_Z, ref mtz.Corner0_X, ref mtz.Corner0_Z, sensitivity);
            }
        }

        private static void AdjustByDistance(ref float aX, ref float aZ, ref float bX, ref float bZ, float delta)
        {
            float minDistance = 10f;

            float dx = bX - aX;
            float dz = bZ - aZ;
            float dist = MathF.Sqrt(dx * dx + dz * dz);

            // Evita divisão por zero quando A e B estão no mesmo ponto
            if (dist < 1e-6f) { return; }

            float ux = dx / dist;
            float uz = dz / dist;

            // Quanto cada ponto pode avançar para dentro sem ultrapassar a distância mínima
            // (cada ponto contribui com metade da mudança de distância)
            float maxApproximationPerPoint = MathF.Max(0f, (dist - minDistance) * 0.5f);

            // Se delta > 0 aproxima os pontos, limitamos para não passar de maxApproximationPerPoint.
            // Se delta < 0 afasta os pontos, mantemos o valor normalmente.
            float effectiveDisplacement = delta > 0f
                ? MathF.Min(delta, maxApproximationPerPoint)
                : delta;

            float naX = aX + ux * effectiveDisplacement;
            float naZ = aZ + uz * effectiveDisplacement;

            float nbX = bX - ux * effectiveDisplacement;
            float nbZ = bZ - uz * effectiveDisplacement;

            // Garantia extra: verifica se o sentido de A -> B não foi invertido
            float ndx = nbX - naX;
            float ndz = nbZ - naZ;
            float scalarProduct = dx * ndx + dz * ndz;

            if (scalarProduct <= 0f) { return; }

            aX = naX;
            aZ = naZ;
            bX = nbX;
            bZ = nbZ;
        }

    }
}
