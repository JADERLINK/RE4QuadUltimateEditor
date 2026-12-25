using Archives.AProject;
using Archives.Others;
using Archives.ZMethods;
using Archives.ZMethodsForGL;
using Archives.ZNodes;
using GuiControl;
using GuiControl.MoveCtrlAndGizmo;
using Re4QuadLangSRC;
using Re4QuadSRC;
using Re4QuadSRC.Enums;
using Re4QuadUtils;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace Archives.ZFiles
{
    /// <summary>
    /// Classe que contem o conteudo extra (AEV/ITA)
    /// </summary>
    public sealed class ExtraGroup
    {
        /// <summary>
        /// De qual projeto faz parte;
        /// </summary>
        private readonly ProjectContainer GetProj;

        /// <summary>
        /// listas de associações, dos objetos extras
        /// </summary>
        private readonly Dictionary<ushort, AssociationObj> AssociationList;

        /// <summary>
        /// Id para ser usado para adicionar novos links de objetos;
        /// </summary>
        private ushort IdForNewAssociation = 0;

        /// <summary>
        /// lista de associação dos eventos/itens com os inimigos/etcModel
        /// </summary>
        private readonly Dictionary<RefInteractionTypeKey, List<RefInteractionTypeValue>> RefInteractionTypeList;


        public ExtraGroup(ProjectContainer Proj)
        {
            GetProj = Proj;
            AssociationList = [];
            RefInteractionTypeList = [];

            DisplayMethods = new NodeDisplayMethods
            {
                DefineNodeText = DefineNodeText,
                DefineFakeNodeText = DefineFakeNodeText,
                GetNodeColor = GetNodeColor
            };

            MoveMethods = new NodeMoveMethods
            {
                GetObjPostion_ToCamera = GetObjPostion_ToCamera,
                GetObjAngleY_ToCamera = NodeMoveMethods.GetObjAngleY_ToCamera_Null,
                ReturnVector3ToMove = ReturnVector3ToMove,
                SetVector3ToMove = SetVector3ToMove,
                ReturnMatrix4ToGizmo = ReturnMatrix4ToGizmo,
                ReturnMoveCapacity = ReturnMoveCapacity,
                ReturnMoveTriggerZone = NodeMoveMethods.ReturnMoveTriggerZone_Null,
                SetMoveTriggerZone = NodeMoveMethods.SetMoveTriggerZone_Null,
                ReturnAllowedSubObjType = ReturnAllowedSubObjType,
            };
        }

        /// <summary>
        /// classe com os metodos responsaveis pelo oque sera exibido no node;
        /// </summary>
        public NodeDisplayMethods DisplayMethods { get; }

        /// <summary>
        ///  classe com os metodos responsaveis pela movimentação dos objetos e da camera
        /// </summary>
        public NodeMoveMethods MoveMethods { get; }

        #region DisplayMethods
        private void DefineFakeNodeText(ushort ID, Utf8ToWrite text)
        {
            // sempre uma linha
        }

        private void DefineNodeText(ushort ID, Utf8ToWrite text)
        {
            if (AssociationList.ContainsKey(ID))
            {
                ushort TrueId = AssociationList[ID].LineID;
                byte SubId = AssociationList[ID].SubObjID;

                text.WriteText("Extra: "u8);

                if (AssociationList[ID].FileFormat == SpecialFileFormat.AEV)
                {
                    TextSubPart(GetProj.MySpecial.FileAEV.Methods, TrueId, SubId, text);
                }
                else if (AssociationList[ID].FileFormat == SpecialFileFormat.ITA)
                {
                    TextSubPart(GetProj.MySpecial.FileITA.Methods, TrueId, SubId, text);
                    text.WriteText(" (From ITA)"u8);
                }
            }
            else
            {
                text.WriteText("Extras Error - Association Code "u8).WriteDec(ID);
            }
        }

        private static void TextSubPart(SpecialMethods methods, ushort ID, byte SubId, Utf8ToWrite text)
        {
            text.WriteText("["u8).WriteHex(methods.ReturnSpecialIndex(ID)).WriteText("] "u8);

            switch (methods.GetSpecialType(ID))
            {
                case SpecialType.T01_WarpDoor:
                    text.WriteText("0x"u8).WriteText(LangText.SpecialType01_WarpDoor)
                        .WriteText(" [R"u8).WriteHexX3(methods.ReturnDestinationRoom(ID)).WriteText("]"u8);
                    byte lockedDoorType = methods.ReturnLockedDoorType(ID);
                    if (lockedDoorType == 0x01)
                    {
                        text.WriteText(" {Is Locked Door (0x"u8).WriteHex(methods.ReturnLockedDoorIndex(ID)).WriteText(")}"u8);
                    }
                    else if (lockedDoorType == 0x02)
                    {
                        text.WriteText(" {Is UnLocked Door (0x"u8).WriteHex(methods.ReturnLockedDoorIndex(ID)).WriteText(")}"u8);
                    }
                    else if (lockedDoorType >= 0x03)
                    {
                        text.WriteText(" {Type ["u8).WriteHexX2(lockedDoorType).WriteText("] (0x"u8).WriteHex(methods.ReturnLockedDoorIndex(ID)).WriteText(")}"u8);
                    }
                    break;
                case SpecialType.T10_FixedLadderClimbUp:
                    text.WriteText("0x"u8).WriteText(LangText.SpecialType10_FixedLadderClimbUp)
                        .WriteText(" (Step Count: "u8).WriteDec(methods.ReturnLadderStepCount(ID)).WriteText(") Parameters: ["u8)
                        .WriteHex(methods.ReturnLadderParameter0(ID)).WriteText("] ["u8)
                        .WriteHex(methods.ReturnLadderParameter1(ID)).WriteText("] ["u8)
                        .WriteHex(methods.ReturnLadderParameter2(ID)).WriteText("] ["u8)
                        .WriteHex(methods.ReturnLadderParameter3(ID)).WriteText("]"u8);
                    break;
                case SpecialType.T12_AshleyHideCommand:
                    text.WriteText("0x"u8).WriteText(LangText.SpecialType12_AshleyHideCommand)
                        .WriteText(" ["u8).WriteHex(methods.ReturnUnknown_SP(ID)).WriteText("]"u8);
                    break;
                case SpecialType.T13_LocalTeleportation:
                    text.WriteText("0x"u8).WriteText(LangText.SpecialType13_LocalTeleportation);
                    break;
                case SpecialType.T15_AdaGrappleGun:
                    text.WriteText("0x"u8).WriteText(LangText.SpecialType15_AdaGrappleGun)
                              .WriteText("; Parameters: ["u8).WriteHex(methods.ReturnGrappleGunParameter0(ID)).WriteText("] ["u8)
                              .WriteHex(methods.ReturnGrappleGunParameter1(ID)).WriteText("] ["u8)
                              .WriteHex(methods.ReturnGrappleGunParameter2(ID)).WriteText("] ["u8)
                              .WriteHex(methods.ReturnGrappleGunParameter3(ID)).WriteText("]"u8);
                    if (SubId == 0)
                    {
                        text.WriteText(" (Firt Position)"u8);
                    }
                    else if (SubId == 1)
                    {
                        text.WriteText(" (Second Position)"u8);
                    }
                    else if (SubId == 2)
                    {
                        text.WriteText(" (Third Position)"u8);
                    }
                    break;
                default:
                    text.WriteText("0x"u8).WriteHex(methods.ReturnSpecialType(ID)).WriteText(": "u8).WriteText(LangText.SpecialTypeUnspecifiedType);
                    break;
            }
           
        }

        private SysVector4 GetNodeColor(ushort ID)
        {
            if (!Globals.RenderExtraObjs)
            {
                return MyStyle.NodeColorHided;
            }
            else if (!Globals.RenderExtraWarpDoor && AssociationList.ContainsKey(ID) && AssociationList[ID].FileFormat == SpecialFileFormat.AEV
                 && GetProj.MySpecial.FileAEV != null && GetProj.MySpecial.FileAEV.Lines.ContainsKey(AssociationList[ID].LineID) &&
                 GetProj.MySpecial.FileAEV.GetSpecialType(AssociationList[ID].LineID) == SpecialType.T01_WarpDoor)
            {
                return MyStyle.NodeColorHided;
            }
            else if (!Globals.RenderExtraWarpDoor && AssociationList.ContainsKey(ID) && AssociationList[ID].FileFormat == SpecialFileFormat.ITA
                 && GetProj.MySpecial.FileITA != null && GetProj.MySpecial.FileITA.Lines.ContainsKey(AssociationList[ID].LineID) &&
                 GetProj.MySpecial.FileITA.GetSpecialType(AssociationList[ID].LineID) == SpecialType.T01_WarpDoor)
            {
                return MyStyle.NodeColorHided;
            }

            else if (Globals.HideExtraExceptWarpDoor && AssociationList.ContainsKey(ID) && AssociationList[ID].FileFormat == SpecialFileFormat.AEV
                 && GetProj.MySpecial.FileAEV != null && GetProj.MySpecial.FileAEV.Lines.ContainsKey(AssociationList[ID].LineID) &&
                 GetProj.MySpecial.FileAEV.GetSpecialType(AssociationList[ID].LineID) != SpecialType.T01_WarpDoor)
            {
                return MyStyle.NodeColorHided;
            }
            else if (Globals.HideExtraExceptWarpDoor && AssociationList.ContainsKey(ID) && AssociationList[ID].FileFormat == SpecialFileFormat.ITA
                 && GetProj.MySpecial.FileITA != null && GetProj.MySpecial.FileITA.Lines.ContainsKey(AssociationList[ID].LineID) &&
                 GetProj.MySpecial.FileITA.GetSpecialType(AssociationList[ID].LineID) != SpecialType.T01_WarpDoor)
            {
                return MyStyle.NodeColorHided;
            }

            return MyStyle.NodeColorEntry;
        }

        #endregion


        #region MoveMethods
        private OtkVector3 GetObjPostion_ToCamera(ushort ID, SubObjType SubObj)
        {
            ushort TrueId = AssociationList[ID].LineID;
            byte SubId = AssociationList[ID].SubObjID;
            if (AssociationList[ID].FileFormat == SpecialFileFormat.AEV)
            {
                return GetObjPostion_ToCamera_SubPart(GetProj.MySpecial.NodeAEV.ExtrasMethodsForGL(), GetProj.MySpecial.FileAEV.Methods,
                    TrueId, SubId, SubObj);
            }
            else if (AssociationList[ID].FileFormat == SpecialFileFormat.ITA)
            {
                return GetObjPostion_ToCamera_SubPart(GetProj.MySpecial.NodeITA.ExtrasMethodsForGL(), GetProj.MySpecial.FileAEV.Methods,
                    TrueId, SubId, SubObj);
            }
            return OtkVector3.Zero;
        }

        private OtkVector3 GetObjPostion_ToCamera_SubPart(ExtrasMethodsForGL exMethods, SpecialMethods methods, ushort ID, byte SubId, SubObjType SubObj)
        {
            OtkVector3 position = OtkVector3.Zero;
            switch (exMethods.GetSpecialType(ID))
            {
                case SpecialType.T01_WarpDoor:
                case SpecialType.T13_LocalTeleportation:
                case SpecialType.T10_FixedLadderClimbUp:
                    position = exMethods.GetFirstPosition(ID);
                    break;
                case SpecialType.T15_AdaGrappleGun:
                    if (SubId == 0)
                    {
                        position = exMethods.GetFirstPosition(ID);
                    }
                    else if (SubId == 1)
                    {
                        position = exMethods.GetGrappleGunEndPosition(ID);
                    }
                    else if (SubId == 2)
                    {
                        position = exMethods.GetGrappleGunThirdPosition(ID);
                    }
                    break;
                case SpecialType.T12_AshleyHideCommand:
                    if (SubObj == SubObjType.__SECOND_OBJ)
                    {
                        var p0 = new OtkVector3(methods.ReturnAshleyHidingZoneCorner0_X(ID) / 100f, 0, methods.ReturnAshleyHidingZoneCorner0_Z(ID) / 100f);
                        var p1 = new OtkVector3(methods.ReturnAshleyHidingZoneCorner1_X(ID) / 100f, 0, methods.ReturnAshleyHidingZoneCorner1_Z(ID) / 100f);
                        var p2 = new OtkVector3(methods.ReturnAshleyHidingZoneCorner2_X(ID) / 100f, 0, methods.ReturnAshleyHidingZoneCorner2_Z(ID) / 100f);
                        var p3 = new OtkVector3(methods.ReturnAshleyHidingZoneCorner3_X(ID) / 100f, 0, methods.ReturnAshleyHidingZoneCorner3_Z(ID) / 100f);
                        OtkVector3 tempCenter = (p0 + p1 + p2 + p3) / 4;
                        position = new OtkVector3(tempCenter.X, methods.ReturnAshleyHidingPointY(ID) / 100f, tempCenter.Z);
                    }
                    else if (SubObj == SubObjType.__TRIGGERZONE_CORNER_0)
                    {
                        position = new OtkVector3(methods.ReturnAshleyHidingZoneCorner0_X(ID) / 100f, methods.ReturnAshleyHidingPointY(ID) / 100f, methods.ReturnAshleyHidingZoneCorner0_Z(ID) / 100f);
                    }
                    else if (SubObj == SubObjType.__TRIGGERZONE_CORNER_1)
                    {
                        position = new OtkVector3(methods.ReturnAshleyHidingZoneCorner1_X(ID) / 100f, methods.ReturnAshleyHidingPointY(ID) / 100f, methods.ReturnAshleyHidingZoneCorner1_Z(ID) / 100f);
                    }
                    else if (SubObj == SubObjType.__TRIGGERZONE_CORNER_2)
                    {
                        position = new OtkVector3(methods.ReturnAshleyHidingZoneCorner2_X(ID) / 100f, methods.ReturnAshleyHidingPointY(ID) / 100f, methods.ReturnAshleyHidingZoneCorner2_Z(ID) / 100f);
                    }
                    else if (SubObj == SubObjType.__TRIGGERZONE_CORNER_3)
                    {
                        position = new OtkVector3(methods.ReturnAshleyHidingZoneCorner3_X(ID) / 100f, methods.ReturnAshleyHidingPointY(ID) / 100f, methods.ReturnAshleyHidingZoneCorner3_Z(ID) / 100f);
                    }
                    else
                    {
                        position = exMethods.GetAshleyPoint(ID);
                    }
                    break;
            }
            Utils.ToCameraCheckValue(ref position);
            return position;
        }

        private SelectedSubObjType ReturnAllowedSubObjType(ushort ID)
        {
            ushort TrueId = AssociationList[ID].LineID;
            if (AssociationList[ID].FileFormat == SpecialFileFormat.AEV)
            {
                return ReturnAllowedSubObjType_SubPart(GetProj.MySpecial.FileAEV.Methods, TrueId);
            }
            else if (AssociationList[ID].FileFormat == SpecialFileFormat.ITA)
            {
                return ReturnAllowedSubObjType_SubPart(GetProj.MySpecial.FileITA.Methods, TrueId);
            }
            return SelectedSubObjType.NONE;
        }

        private SelectedSubObjType ReturnAllowedSubObjType_SubPart(SpecialMethods methods, ushort ID) 
        {
            return methods.GetSpecialType(ID) switch
            {
                SpecialType.T01_WarpDoor
                or SpecialType.T13_LocalTeleportation
                or SpecialType.T15_AdaGrappleGun
                or SpecialType.T10_FixedLadderClimbUp
                => SelectedSubObjType.MAIN_OBJ,
                SpecialType.T12_AshleyHideCommand => SelectedSubObjType.MAIN_OBJ | SelectedSubObjType.__SECOND_OBJ | SelectedSubObjType.Z_ANY_POINT_PARTS,
                _ => SelectedSubObjType.NONE,
            };
        }

        private (MoveCombo combo, MoveCapacity capacity) ReturnMoveCapacity(ushort ID, SelectedSubObjType selecteds)
        {
            ushort TrueId = AssociationList[ID].LineID;
            if (AssociationList[ID].FileFormat == SpecialFileFormat.AEV)
            {
                return ReturnMoveCapacity_SubPart(GetProj.MySpecial.FileAEV.Methods, TrueId, selecteds);
            }
            else if (AssociationList[ID].FileFormat == SpecialFileFormat.ITA)
            {
                return ReturnMoveCapacity_SubPart(GetProj.MySpecial.FileITA.Methods, TrueId, selecteds);
            }
            return (MoveCombo.DisableMoveObject, MoveCapacity.DisableMoveObject);
        }

        private (MoveCombo combo, MoveCapacity capacity) ReturnMoveCapacity_SubPart(SpecialMethods methods, ushort ID, SelectedSubObjType selecteds)
        {
            return methods.GetSpecialType(ID) switch
            {
                SpecialType.T01_WarpDoor
                or SpecialType.T13_LocalTeleportation
                or SpecialType.T15_AdaGrappleGun
                or SpecialType.T10_FixedLadderClimbUp
                => (MoveCombo.Node_ExtraSpecial_OBJ, MoveCapacity.__HasPosition | MoveCapacity.__HasAngleY | MoveCapacity.__It_is_a_OBJ_Type),
                SpecialType.T12_AshleyHideCommand => ReturnMoveCapacity_AshleyHideCommand(methods, ID, selecteds),
                _ => (MoveCombo.DisableMoveObject, MoveCapacity.DisableMoveObject),
            };
        }

        private (MoveCombo combo, MoveCapacity capacity) ReturnMoveCapacity_AshleyHideCommand(SpecialMethods methods, ushort ID, SelectedSubObjType selecteds) 
        {
            MoveCapacity capacity = MoveCapacity.None;

            if (selecteds.HasFlagFast(SelectedSubObjType.MAIN_OBJ))
            {
                capacity |= MoveCapacity.__HasPosition | MoveCapacity.__It_is_a_OBJ_Type;
            }

            if (selecteds.HasFlagFast(SelectedSubObjType.__SECOND_OBJ))
            {
                capacity |= MoveCapacity.__HasPositionXZ | MoveCapacity.__AshleyZoneObj;
            }

            bool HasPoint0 = false, HasPoint1 = false, HasPoint2 = false, HasPoint3 = false;
            
            if (selecteds.HasFlagFast(SelectedSubObjType.__TRIGGERZONE_CORNER_0))
            {
                capacity |= MoveCapacity.__HasPositionXZ | MoveCapacity.__AshleyPoint0;
                HasPoint0 = true;
            }

            if (selecteds.HasFlagFast(SelectedSubObjType.__TRIGGERZONE_CORNER_1))
            {
                capacity |= MoveCapacity.__HasPositionXZ | MoveCapacity.__AshleyPoint1;
                HasPoint1 = true;
            }

            if (selecteds.HasFlagFast(SelectedSubObjType.__TRIGGERZONE_CORNER_2))
            {
                capacity |= MoveCapacity.__HasPositionXZ | MoveCapacity.__AshleyPoint2;
                HasPoint2 = true;
            }

            if (selecteds.HasFlagFast(SelectedSubObjType.__TRIGGERZONE_CORNER_3))
            {
                capacity |= MoveCapacity.__HasPositionXZ | MoveCapacity.__AshleyPoint3;
                HasPoint3 = true;
            }

            bool HasAnyPoint = HasPoint0 | HasPoint1 | HasPoint2 | HasPoint3;
            bool HasMultiPoint = 
                   (HasPoint0 && HasPoint1) 
                || (HasPoint0 && HasPoint2) 
                || (HasPoint0 && HasPoint3) 
                || (HasPoint1 && HasPoint2) 
                || (HasPoint1 && HasPoint3)
                || (HasPoint2 && HasPoint3);

            if (HasMultiPoint)
            {
                capacity |= MoveCapacity.__AshleyMultiPoint;
            }

            if (selecteds.HasFlagFast(SelectedSubObjType.__SECOND_OBJ) && HasAnyPoint)
            {
                capacity |= MoveCapacity.DisableMoveObject;
            }

            if (selecteds.HasFlagFast(SelectedSubObjType.__SECOND_OBJ | SelectedSubObjType.MAIN_OBJ))
            {
                capacity |= MoveCapacity.__AshleyObjPointAndZone;
            }

            return (MoveCombo.Node_ExtraSpecial_AshleyHidingZone, capacity);
        }

        private OtkVector3 ReturnVector3ToMove(ushort ID, WhatToMove move, SubObjToEdit subObj)
        {
            if (move == WhatToMove.POSITION && subObj == SubObjToEdit.MAIN_OBJ)
            {
                return GetObjPostion_ToMove(ID);
            }
            else if (move == WhatToMove.ANGLE && subObj == SubObjToEdit.MAIN_OBJ)
            {
                return GetObjRotationAngles_ToMove(ID);
            }
            else if (GetVec3AshleyHidingZone(ID, move, subObj, out var vec3) && vec3.HasValue)
            {
                return vec3.Value;
            }

            return OtkVector3.Zero;
        }

        private void SetVector3ToMove(ushort ID, WhatToMove move, SelectedSubObjType subObj, bool IsRelative, OtkVector3 value)
        {
            if (move == WhatToMove.POSITION && subObj.HasFlagFast(SelectedSubObjType.MAIN_OBJ))
            {
                SetObjPostion_ToMove(ID, IsRelative, value);
            }
            else if (move == WhatToMove.ANGLE && subObj.HasFlagFast(SelectedSubObjType.MAIN_OBJ))
            {
                SetObjRotationAngles_ToMove(ID, IsRelative, value);
            }

            if (subObj.HasAtLeastOneFlagFast(SelectedSubObjType.Z_ANY_ASHLEYHIDINGZONE_PARTS))
            {
                SetVec3AshleyHidingZone(ID, move, subObj, IsRelative, value);
            }
        }

        private bool GetVec3AshleyHidingZone(ushort ID, WhatToMove move, SubObjToEdit subObj, out OtkVector3? vec3) 
        {
            ushort TrueId = AssociationList[ID].LineID;
            if (AssociationList[ID].FileFormat == SpecialFileFormat.AEV)
            {
                return GetVec3AshleyHidingZone_SubPart(GetProj.MySpecial.FileAEV.Methods, TrueId, move, subObj, out vec3);
            }
            else if (AssociationList[ID].FileFormat == SpecialFileFormat.ITA)
            {
                return GetVec3AshleyHidingZone_SubPart(GetProj.MySpecial.FileITA.Methods, TrueId, move, subObj, out vec3);
            }

            vec3 = null;
            return false;
        }

        private bool GetVec3AshleyHidingZone_SubPart(SpecialMethods methods, ushort ID, WhatToMove move, SubObjToEdit subObj, out OtkVector3? vec3)
        {
            if (move == WhatToMove.POSITION && subObj == SubObjToEdit.__TRIGGERZONE_CORNER_0)
            {
                var pos = new OtkVector3(methods.ReturnAshleyHidingZoneCorner0_X(ID) / 100f, methods.ReturnAshleyHidingPointY(ID) / 100f, methods.ReturnAshleyHidingZoneCorner0_Z(ID) / 100f);
                Utils.ToMoveCheckLimits(ref pos);
                vec3 = pos; return true;
            }
            else if (move == WhatToMove.POSITION && subObj == SubObjToEdit.__TRIGGERZONE_CORNER_1)
            {
                var pos = new OtkVector3(methods.ReturnAshleyHidingZoneCorner1_X(ID) / 100f, methods.ReturnAshleyHidingPointY(ID) / 100f, methods.ReturnAshleyHidingZoneCorner1_Z(ID) / 100f);
                Utils.ToMoveCheckLimits(ref pos);
                vec3 = pos; return true;
            }
            else if (move == WhatToMove.POSITION && subObj == SubObjToEdit.__TRIGGERZONE_CORNER_2)
            {
                var pos = new OtkVector3(methods.ReturnAshleyHidingZoneCorner2_X(ID) / 100f, methods.ReturnAshleyHidingPointY(ID) / 100f, methods.ReturnAshleyHidingZoneCorner2_Z(ID) / 100f);
                Utils.ToMoveCheckLimits(ref pos);
                vec3 = pos; return true;
            }
            else if (move == WhatToMove.POSITION && subObj == SubObjToEdit.__TRIGGERZONE_CORNER_3)
            {
                var pos = new OtkVector3(methods.ReturnAshleyHidingZoneCorner3_X(ID) / 100f, methods.ReturnAshleyHidingPointY(ID) / 100f, methods.ReturnAshleyHidingZoneCorner3_Z(ID) / 100f);
                Utils.ToMoveCheckLimits(ref pos);
                vec3 = pos; return true;
            }
            else if (move == WhatToMove.POSITION && subObj == SubObjToEdit.__SECOND_OBJ)
            {
                var p0 = new OtkVector3(methods.ReturnAshleyHidingZoneCorner0_X(ID) / 100f, 0, methods.ReturnAshleyHidingZoneCorner0_Z(ID) / 100f);
                var p1 = new OtkVector3(methods.ReturnAshleyHidingZoneCorner1_X(ID) / 100f, 0, methods.ReturnAshleyHidingZoneCorner1_Z(ID) / 100f);
                var p2 = new OtkVector3(methods.ReturnAshleyHidingZoneCorner2_X(ID) / 100f, 0, methods.ReturnAshleyHidingZoneCorner2_Z(ID) / 100f);
                var p3 = new OtkVector3(methods.ReturnAshleyHidingZoneCorner3_X(ID) / 100f, 0, methods.ReturnAshleyHidingZoneCorner3_Z(ID) / 100f);
                OtkVector3 tempCenter = (p0 + p1 + p2 + p3) / 4;
                OtkVector3 center = new OtkVector3(tempCenter.X, methods.ReturnAshleyHidingPointY(ID) / 100f, tempCenter.Z);
                Utils.ToMoveCheckLimits(ref center);
                vec3 = center; return true;
            }

            vec3 = null;
            return false;
        }

        private void SetVec3AshleyHidingZone(ushort ID, WhatToMove move, SelectedSubObjType subObj, bool IsRelative, OtkVector3 value) 
        {
            ushort TrueId = AssociationList[ID].LineID;
            if (AssociationList[ID].FileFormat == SpecialFileFormat.AEV)
            {
                SetVec3AshleyHidingZone_SubPart(GetProj.MySpecial.FileAEV.Methods, TrueId, move, subObj, IsRelative, value);
            }
            else if (AssociationList[ID].FileFormat == SpecialFileFormat.ITA)
            {
                SetVec3AshleyHidingZone_SubPart(GetProj.MySpecial.FileITA.Methods, TrueId, move, subObj, IsRelative, value);
            }
        }

        private void SetVec3AshleyHidingZone_SubPart(SpecialMethods methods, ushort ID, WhatToMove move, SelectedSubObjType subObj, bool IsRelative, OtkVector3 value) 
        {
            if (move == WhatToMove.POSITION)
            {
                bool hasPoint0 = subObj.HasFlagFast(SelectedSubObjType.__TRIGGERZONE_CORNER_0);
                bool hasPoint1 = subObj.HasFlagFast(SelectedSubObjType.__TRIGGERZONE_CORNER_1);
                bool hasPoint2 = subObj.HasFlagFast(SelectedSubObjType.__TRIGGERZONE_CORNER_2);
                bool hasPoint3 = subObj.HasFlagFast(SelectedSubObjType.__TRIGGERZONE_CORNER_3);
                bool hasSecondObj = subObj.HasFlagFast(SelectedSubObjType.__SECOND_OBJ);
                bool hasMainObj = subObj.HasFlagFast(SelectedSubObjType.MAIN_OBJ);

                if (hasSecondObj)
                {
                    hasPoint0 = hasPoint1 = hasPoint2 = hasPoint3 = false;
                }

                if (hasPoint0)
                {
                    OtkVector3 pos = value * 100f;
                    if (IsRelative)
                    {
                        pos = new OtkVector3(
                            methods.ReturnAshleyHidingZoneCorner0_X(ID),
                            0,
                            methods.ReturnAshleyHidingZoneCorner0_Z(ID)
                            ) + (value * 100f);
                    }

                    methods.SetAshleyHidingZoneCorner0_X(ID, pos.X);
                    methods.SetAshleyHidingZoneCorner0_Z(ID, pos.Z);
                }

                if (hasPoint1)
                {
                    OtkVector3 pos = value * 100f;
                    if (IsRelative)
                    {
                        pos = new OtkVector3(
                            methods.ReturnAshleyHidingZoneCorner1_X(ID),
                            0,
                            methods.ReturnAshleyHidingZoneCorner1_Z(ID)
                            ) + (value * 100f);
                    }

                    methods.SetAshleyHidingZoneCorner1_X(ID, pos.X);
                    methods.SetAshleyHidingZoneCorner1_Z(ID, pos.Z);
                }

                if (hasPoint2)
                {
                    OtkVector3 pos = value * 100f;
                    if (IsRelative)
                    {
                        pos = new OtkVector3(
                            methods.ReturnAshleyHidingZoneCorner2_X(ID),
                            0,
                            methods.ReturnAshleyHidingZoneCorner2_Z(ID)
                            ) + (value * 100f);
                    }

                    methods.SetAshleyHidingZoneCorner2_X(ID, pos.X);
                    methods.SetAshleyHidingZoneCorner2_Z(ID, pos.Z);
                }

                if (hasPoint3)
                {
                    OtkVector3 pos = value * 100f;
                    if (IsRelative)
                    {
                        pos = new OtkVector3(
                            methods.ReturnAshleyHidingZoneCorner3_X(ID),
                            0,
                            methods.ReturnAshleyHidingZoneCorner3_Z(ID)
                            ) + (value * 100f);
                    }

                    methods.SetAshleyHidingZoneCorner3_X(ID, pos.X);
                    methods.SetAshleyHidingZoneCorner3_Z(ID, pos.Z);
                }

                if (hasSecondObj)
                {
                    var p0 = new OtkVector3(methods.ReturnAshleyHidingZoneCorner0_X(ID), 0, methods.ReturnAshleyHidingZoneCorner0_Z(ID));
                    var p1 = new OtkVector3(methods.ReturnAshleyHidingZoneCorner1_X(ID), 0, methods.ReturnAshleyHidingZoneCorner1_Z(ID));
                    var p2 = new OtkVector3(methods.ReturnAshleyHidingZoneCorner2_X(ID), 0, methods.ReturnAshleyHidingZoneCorner2_Z(ID));
                    var p3 = new OtkVector3(methods.ReturnAshleyHidingZoneCorner3_X(ID), 0, methods.ReturnAshleyHidingZoneCorner3_Z(ID));
                    OtkVector3 oldCenter = (p0 + p1 + p2 + p3) / 4;
                    Utils.ToMoveCheckLimits(ref oldCenter);

                    OtkVector3 displacement = (value * 100f) - oldCenter;
                    if (IsRelative) { displacement = value * 100f; }

                    p0 += displacement;
                    p1 += displacement;
                    p2 += displacement;
                    p3 += displacement;

                    methods.SetAshleyHidingZoneCorner0_X(ID, p0.X);
                    methods.SetAshleyHidingZoneCorner0_Z(ID, p0.Z);
                    methods.SetAshleyHidingZoneCorner1_X(ID, p1.X);
                    methods.SetAshleyHidingZoneCorner1_Z(ID, p1.Z);
                    methods.SetAshleyHidingZoneCorner2_X(ID, p2.X);
                    methods.SetAshleyHidingZoneCorner2_Z(ID, p2.Z);
                    methods.SetAshleyHidingZoneCorner3_X(ID, p3.X);
                    methods.SetAshleyHidingZoneCorner3_Z(ID, p3.Z);
                }

                // PosY
                if ((hasSecondObj || hasPoint0 || hasPoint1 || hasPoint2 || hasPoint3) && hasMainObj == false)
                {
                    float posY = value.Y * 100f;
                    if (IsRelative)
                    {
                        posY = methods.ReturnAshleyHidingPointY(ID) + (value.Y * 100f);
                    }

                    methods.SetAshleyHidingPointY(ID, posY);
                }
            }

            else if (move == WhatToMove.ANGLE && IsRelative && subObj.HasFlagFast(SelectedSubObjType.__SECOND_OBJ) && methods.GetSpecialType(ID) == SpecialType.T12_AshleyHideCommand)
            {
                var oldPos0 = new OtkVector3(methods.ReturnAshleyHidingZoneCorner0_X(ID), 0, methods.ReturnAshleyHidingZoneCorner0_Z(ID));
                var oldPos1 = new OtkVector3(methods.ReturnAshleyHidingZoneCorner1_X(ID), 0, methods.ReturnAshleyHidingZoneCorner1_Z(ID));
                var oldPos2 = new OtkVector3(methods.ReturnAshleyHidingZoneCorner2_X(ID), 0, methods.ReturnAshleyHidingZoneCorner2_Z(ID));
                var oldPos3 = new OtkVector3(methods.ReturnAshleyHidingZoneCorner3_X(ID), 0, methods.ReturnAshleyHidingZoneCorner3_Z(ID));
                OtkVector3 oldCenter = (oldPos0 + oldPos1 + oldPos2 + oldPos3) / 4;
                Utils.ToMoveCheckLimits(ref oldCenter);

                OtkMatrix4 rotation = OtkMatrix4.CreateRotationY(value.Y);

                var pos0 = (new OtkVector4(oldPos0 - oldCenter, 1) * rotation).Xyz + oldCenter;
                var pos1 = (new OtkVector4(oldPos1 - oldCenter, 1) * rotation).Xyz + oldCenter;
                var pos2 = (new OtkVector4(oldPos2 - oldCenter, 1) * rotation).Xyz + oldCenter;
                var pos3 = (new OtkVector4(oldPos3 - oldCenter, 1) * rotation).Xyz + oldCenter;

                methods.SetAshleyHidingZoneCorner0_X(ID, pos0.X);
                methods.SetAshleyHidingZoneCorner0_Z(ID, pos0.Z);
                methods.SetAshleyHidingZoneCorner1_X(ID, pos1.X);
                methods.SetAshleyHidingZoneCorner1_Z(ID, pos1.Z);
                methods.SetAshleyHidingZoneCorner2_X(ID, pos2.X);
                methods.SetAshleyHidingZoneCorner2_Z(ID, pos2.Z);
                methods.SetAshleyHidingZoneCorner3_X(ID, pos3.X);
                methods.SetAshleyHidingZoneCorner3_Z(ID, pos3.Z);
            }

            else if (move == WhatToMove.SCALE && IsRelative && subObj.HasFlagFast(SelectedSubObjType.__SECOND_OBJ) && methods.GetSpecialType(ID) == SpecialType.T12_AshleyHideCommand)
            {
                var oldPos0 = new OtkVector3(methods.ReturnAshleyHidingZoneCorner0_X(ID), 0, methods.ReturnAshleyHidingZoneCorner0_Z(ID));
                var oldPos1 = new OtkVector3(methods.ReturnAshleyHidingZoneCorner1_X(ID), 0, methods.ReturnAshleyHidingZoneCorner1_Z(ID));
                var oldPos2 = new OtkVector3(methods.ReturnAshleyHidingZoneCorner2_X(ID), 0, methods.ReturnAshleyHidingZoneCorner2_Z(ID));
                var oldPos3 = new OtkVector3(methods.ReturnAshleyHidingZoneCorner3_X(ID), 0, methods.ReturnAshleyHidingZoneCorner3_Z(ID));

                var pos0 = oldPos0;
                var pos1 = oldPos1;
                var pos2 = oldPos2;
                var pos3 = oldPos3;

                if (value.Y != 0)
                {
                    MoveObj.MoveZoneWallScale(ref pos0, ref pos1, value.Y, oldPos0, oldPos1);
                    MoveObj.MoveZoneWallScale(ref pos1, ref pos2, value.Y, oldPos1, oldPos2);
                    MoveObj.MoveZoneWallScale(ref pos2, ref pos3, value.Y, oldPos2, oldPos3);
                    MoveObj.MoveZoneWallScale(ref pos3, ref pos0, value.Y, oldPos3, oldPos0);
                }
                else
                {
                    MoveObj.MoveZoneWallScale(ref pos0, ref pos1, value.X, oldPos0, oldPos1);
                    MoveObj.MoveZoneWallScale(ref pos1, ref pos2, value.Z, oldPos1, oldPos2);
                    MoveObj.MoveZoneWallScale(ref pos2, ref pos3, value.X, oldPos2, oldPos3);
                    MoveObj.MoveZoneWallScale(ref pos3, ref pos0, value.Z, oldPos3, oldPos0);
                }

                methods.SetAshleyHidingZoneCorner0_X(ID, pos0.X);
                methods.SetAshleyHidingZoneCorner0_Z(ID, pos0.Z);
                methods.SetAshleyHidingZoneCorner1_X(ID, pos1.X);
                methods.SetAshleyHidingZoneCorner1_Z(ID, pos1.Z);
                methods.SetAshleyHidingZoneCorner2_X(ID, pos2.X);
                methods.SetAshleyHidingZoneCorner2_Z(ID, pos2.Z);
                methods.SetAshleyHidingZoneCorner3_X(ID, pos3.X);
                methods.SetAshleyHidingZoneCorner3_Z(ID, pos3.Z);

                if (float.IsNaN(value.X) == false && float.IsInfinity(value.X) == false && MoveGizmoManager.SharedScale_One_Per_Frame == false)
                {
                    MoveGizmoManager.SharedScale.X += value.X;
                }
                if (float.IsNaN(value.Y) == false && float.IsInfinity(value.Y) == false && MoveGizmoManager.SharedScale_One_Per_Frame == false)
                {
                    MoveGizmoManager.SharedScale.Y += value.Y;
                }
                if (float.IsNaN(value.Z) == false && float.IsInfinity(value.Z) == false && MoveGizmoManager.SharedScale_One_Per_Frame == false)
                {
                    MoveGizmoManager.SharedScale.Z += value.Z;
                }
                if (MoveGizmoManager.SharedScale_One_Per_Frame == false)
                {
                    MoveGizmoManager.SharedScale_One_Per_Frame = true;
                }
            }

        }

        private OtkVector3 GetObjPostion_ToMove(ushort ID)
        {
            ushort TrueId = AssociationList[ID].LineID;
            byte SubId = AssociationList[ID].SubObjID;
            if (AssociationList[ID].FileFormat == SpecialFileFormat.AEV)
            {
                return GetObjPostion_ToMove_SubPart(GetProj.MySpecial.FileAEV.Methods, TrueId, SubId);
            }
            else if (AssociationList[ID].FileFormat == SpecialFileFormat.ITA)
            {
                return GetObjPostion_ToMove_SubPart(GetProj.MySpecial.FileITA.Methods, TrueId, SubId);
            }
            return OtkVector3.Zero;
        }

        private OtkVector3 GetObjPostion_ToMove_SubPart(SpecialMethods methods, ushort ID, byte SubId)
        {
            OtkVector3 pos = OtkVector3.Zero;
            switch (methods.GetSpecialType(ID))
            {
                case SpecialType.T01_WarpDoor:
                case SpecialType.T13_LocalTeleportation:
                case SpecialType.T10_FixedLadderClimbUp:
                    pos = new OtkVector3(methods.ReturnObjPositionX(ID) / 100f, methods.ReturnObjPositionY(ID) / 100f, methods.ReturnObjPositionZ(ID) / 100f);
                    break;
                case SpecialType.T12_AshleyHideCommand:
                    pos = new OtkVector3(methods.ReturnAshleyHidingPointX(ID) / 100f, methods.ReturnAshleyHidingPointY(ID) / 100f, methods.ReturnAshleyHidingPointZ(ID) / 100f);
                    break;
                case SpecialType.T15_AdaGrappleGun:
                    if (SubId == 0)
                    {
                        pos = new OtkVector3(methods.ReturnObjPositionX(ID) / 100f, methods.ReturnObjPositionY(ID) / 100f, methods.ReturnObjPositionZ(ID) / 100f);
                    }
                    else if (SubId == 1)
                    {
                        OtkVector3 v = methods.ReturnGrappleGunEndPointXYZ(ID);
                        pos = new OtkVector3(v.X / 100f, v.Y / 100f, v.Z / 100f);
                    }
            
                    else if (SubId == 2)
                    {
                        OtkVector3 v = methods.ReturnGrappleGunThirdPointXYZ(ID);
                        pos = new OtkVector3(v.X / 100f, v.Y / 100f, v.Z / 100f);
                    }
                    break;
            }
            Utils.ToMoveCheckLimits(ref pos);
            return pos;
        }

        private void SetObjPostion_ToMove(ushort ID, bool IsRelative, OtkVector3 value)
        {
            ushort TrueId = AssociationList[ID].LineID;
            byte SubId = AssociationList[ID].SubObjID;
            if (AssociationList[ID].FileFormat == SpecialFileFormat.AEV)
            {
                SetObjPostion_ToMove_SubPart(GetProj.MySpecial.FileAEV.Methods, TrueId, SubId, IsRelative, value);
            }
            else if (AssociationList[ID].FileFormat == SpecialFileFormat.ITA)
            {
                SetObjPostion_ToMove_SubPart(GetProj.MySpecial.FileITA.Methods, TrueId, SubId, IsRelative,value);
            }
        }

        private void SetObjPostion_ToMove_SubPart(SpecialMethods methods, ushort ID, byte SubId, bool IsRelative, OtkVector3 value)
        {
            switch (methods.GetSpecialType(ID))
            {
                case SpecialType.T01_WarpDoor:
                case SpecialType.T13_LocalTeleportation:
                case SpecialType.T10_FixedLadderClimbUp:
                    {
                        float pX;
                        float pY;
                        float pZ;

                        if (IsRelative)
                        {
                            pX = methods.ReturnObjPositionX(ID) + (value.X * 100f);
                            pY = methods.ReturnObjPositionY(ID) + (value.Y * 100f);
                            pZ = methods.ReturnObjPositionZ(ID) + (value.Z * 100f);
                        }
                        else
                        {
                            pX = value.X * 100f;
                            pY = value.Y * 100f;
                            pZ = value.Z * 100f;
                        }

                        methods.SetObjPositionX(ID, pX);
                        methods.SetObjPositionY(ID, pY);
                        methods.SetObjPositionZ(ID, pZ);
                    }
                    break;
                case SpecialType.T12_AshleyHideCommand:
                    {
                        float pX;
                        float pY;
                        float pZ;

                        if (IsRelative)
                        {
                            pX = methods.ReturnAshleyHidingPointX(ID) + (value.X * 100f);
                            pY = methods.ReturnAshleyHidingPointY(ID) + (value.Y * 100f);
                            pZ = methods.ReturnAshleyHidingPointZ(ID) + (value.Z * 100f);
                        }
                        else
                        {
                            pX = value.X * 100f;
                            pY = value.Y * 100f;
                            pZ = value.Z * 100f;
                        }

                        methods.SetAshleyHidingPointX(ID, pX);
                        methods.SetAshleyHidingPointY(ID, pY);
                        methods.SetAshleyHidingPointZ(ID, pZ);
                    }
                    break;
                case SpecialType.T15_AdaGrappleGun:
                    if (SubId == 0)
                    {
                        float pX;
                        float pY;
                        float pZ;

                        if (IsRelative)
                        {
                            pX = methods.ReturnObjPositionX(ID) + (value.X * 100f);
                            pY = methods.ReturnObjPositionY(ID) + (value.Y * 100f);
                            pZ = methods.ReturnObjPositionZ(ID) + (value.Z * 100f);
                        }
                        else
                        {
                            pX = value.X * 100f;
                            pY = value.Y * 100f;
                            pZ = value.Z * 100f;
                        }

                        methods.SetObjPositionX(ID, pX);
                        methods.SetObjPositionY(ID, pY);
                        methods.SetObjPositionZ(ID, pZ);
                    }
                    else if (SubId == 1)
                    {
                        OtkVector3 fval;
                        if (IsRelative)
                        {
                            fval = methods.ReturnGrappleGunEndPointXYZ(ID) + (value * 100f);
                        }
                        else
                        {
                            fval = value * 100f;
                        }
                        methods.SetGrappleGunEndPointXYZ(ID, fval);
                    }
                    else if (SubId == 2)
                    {
                        OtkVector3 fval;
                        if (IsRelative)
                        {
                            fval = methods.ReturnGrappleGunThirdPointXYZ(ID) + (value * 100f);
                        }
                        else
                        {
                            fval = value * 100f;
                        }
                        methods.SetGrappleGunThirdPointXYZ(ID, fval);
                    }
                    break;
            }
        }

        private OtkVector3 GetObjRotationAngles_ToMove(ushort ID)
        {
            ushort TrueId = AssociationList[ID].LineID;
            if (AssociationList[ID].FileFormat == SpecialFileFormat.AEV)
            {
                return GetObjRotarionAngles_ToMove_SubPart(GetProj.MySpecial.FileAEV.Methods, TrueId);
            }
            else if (AssociationList[ID].FileFormat == SpecialFileFormat.ITA)
            {
                return GetObjRotarionAngles_ToMove_SubPart(GetProj.MySpecial.FileITA.Methods, TrueId);
            }
            return OtkVector3.Zero;
        }

        private OtkVector3 GetObjRotarionAngles_ToMove_SubPart(SpecialMethods methods, ushort ID)
        {
            OtkVector3 angle  = OtkVector3.Zero;
            switch (methods.GetSpecialType(ID))
            {
                case SpecialType.T01_WarpDoor:
                    angle = new OtkVector3(0, methods.ReturnDestinationFacingAngle(ID), 0);
                    break;
                case SpecialType.T13_LocalTeleportation:
                case SpecialType.T10_FixedLadderClimbUp:
                    angle = new OtkVector3(0, methods.ReturnLocationAndLadderFacingAngle(ID), 0);
                    break;
                case SpecialType.T15_AdaGrappleGun:
                    angle = new OtkVector3(0, methods.ReturnGrappleGunFacingAngle(ID), 0);
                    break;
            }
            Utils.ToMoveCheckLimits(ref angle);
            return angle;
        }

        private void SetObjRotationAngles_ToMove(ushort ID, bool IsRelative, OtkVector3 value)
        {
            ushort TrueId = AssociationList[ID].LineID;
            if (AssociationList[ID].FileFormat == SpecialFileFormat.AEV)
            {
                SetObjRotarionAngles_ToMove_SubPart(GetProj.MySpecial.FileAEV.Methods, TrueId, IsRelative, value);
            }
            else if (AssociationList[ID].FileFormat == SpecialFileFormat.ITA)
            {
                SetObjRotarionAngles_ToMove_SubPart(GetProj.MySpecial.FileITA.Methods, TrueId, IsRelative, value);
            }
        }

        private void SetObjRotarionAngles_ToMove_SubPart(SpecialMethods methods, ushort ID, bool IsRelative, OtkVector3 value)
        {
            switch (methods.GetSpecialType(ID))
            {
                case SpecialType.T01_WarpDoor:
                    float Y1 = value.Y;
                    if (IsRelative)
                    {
                        Y1 = methods.ReturnDestinationFacingAngle(ID) + value.Y;
                    }
                    methods.SetDestinationFacingAngle(ID, Y1);
                    break;
                case SpecialType.T10_FixedLadderClimbUp:
                case SpecialType.T13_LocalTeleportation:
                    float Y2 = value.Y;
                    if (IsRelative)
                    {
                        Y2 = methods.ReturnLocationAndLadderFacingAngle(ID) + value.Y;
                    }
                    methods.SetLocationAndLadderFacingAngle(ID, Y2);
                    break;
                case SpecialType.T15_AdaGrappleGun:
                    float Y3 = value.Y;
                    if (IsRelative)
                    {
                        Y3 = methods.ReturnGrappleGunFacingAngle(ID) + value.Y;
                    }
                    methods.SetGrappleGunFacingAngle(ID, Y3);
                    break;
            }
        }


        private OtkMatrix4 ReturnMatrix4ToGizmo(ushort ID, SubObjToEdit subObj)
        {
            ushort TrueId = AssociationList[ID].LineID;
            byte SubId = AssociationList[ID].SubObjID;
            if (AssociationList[ID].FileFormat == SpecialFileFormat.AEV)
            {
                return ReturnMatrix4ToGizmo_SubPart(GetProj.MySpecial.FileAEV.Methods, TrueId, SubId, subObj);
            }
            else if (AssociationList[ID].FileFormat == SpecialFileFormat.ITA)
            {
                return ReturnMatrix4ToGizmo_SubPart(GetProj.MySpecial.FileITA.Methods, TrueId, SubId, subObj);
            }

            return OtkMatrix4.Identity;
        }

        private OtkMatrix4 ReturnMatrix4ToGizmo_SubPart(SpecialMethods methods, ushort ID, byte SubId, SubObjToEdit subObj) 
        {
            if (subObj == SubObjToEdit.MAIN_OBJ)
            {
                OtkVector3 pos = OtkVector3.Zero;
                switch (methods.GetSpecialType(ID))
                {
                    case SpecialType.T01_WarpDoor:
                    case SpecialType.T13_LocalTeleportation:
                    case SpecialType.T10_FixedLadderClimbUp:
                        pos = new OtkVector3(methods.ReturnObjPositionX(ID) / 100f, methods.ReturnObjPositionY(ID) / 100f, methods.ReturnObjPositionZ(ID) / 100f);
                        break;
                    case SpecialType.T12_AshleyHideCommand:
                        pos = new OtkVector3(methods.ReturnAshleyHidingPointX(ID) / 100f, methods.ReturnAshleyHidingPointY(ID) / 100f, methods.ReturnAshleyHidingPointZ(ID) / 100f);
                        break;
                    case SpecialType.T15_AdaGrappleGun:
                        if (SubId == 0)
                        {
                            pos = new OtkVector3(methods.ReturnObjPositionX(ID) / 100f, methods.ReturnObjPositionY(ID) / 100f, methods.ReturnObjPositionZ(ID) / 100f);
                        }
                        else if (SubId == 1)
                        {
                            OtkVector3 v = methods.ReturnGrappleGunEndPointXYZ(ID);
                            pos = new OtkVector3(v.X / 100f, v.Y / 100f, v.Z / 100f);
                        }

                        else if (SubId == 2)
                        {
                            OtkVector3 v = methods.ReturnGrappleGunThirdPointXYZ(ID);
                            pos = new OtkVector3(v.X / 100f, v.Y / 100f, v.Z / 100f);
                        }
                        break;
                }
                Utils.ToMoveCheckLimits(ref pos);

                return OtkMatrix4.CreateTranslation(pos);
            }

            if (methods.GetSpecialType(ID) == SpecialType.T12_AshleyHideCommand)
            {
                if (subObj == SubObjToEdit.__SECOND_OBJ)
                {
                    var p0 = new OtkVector3(methods.ReturnAshleyHidingZoneCorner0_X(ID) / 100f, 0, methods.ReturnAshleyHidingZoneCorner0_Z(ID) / 100f);
                    var p1 = new OtkVector3(methods.ReturnAshleyHidingZoneCorner1_X(ID) / 100f, 0, methods.ReturnAshleyHidingZoneCorner1_Z(ID) / 100f);
                    var p2 = new OtkVector3(methods.ReturnAshleyHidingZoneCorner2_X(ID) / 100f, 0, methods.ReturnAshleyHidingZoneCorner2_Z(ID) / 100f);
                    var p3 = new OtkVector3(methods.ReturnAshleyHidingZoneCorner3_X(ID) / 100f, 0, methods.ReturnAshleyHidingZoneCorner3_Z(ID) / 100f);
                    OtkVector3 tempCenter = (p0 + p1 + p2 + p3) / 4;
                    OtkVector3 center = new OtkVector3(tempCenter.X, methods.ReturnAshleyHidingPointY(ID) / 100f, tempCenter.Z);
                    Utils.ToMoveCheckLimits(ref center);
                    return OtkMatrix4.CreateScale(MoveGizmoManager.SharedScale) * OtkMatrix4.CreateTranslation(center);
                }
                else if (subObj == SubObjToEdit.__TRIGGERZONE_CORNER_0)
                {
                    var pos = new OtkVector3(methods.ReturnAshleyHidingZoneCorner0_X(ID) / 100f, methods.ReturnAshleyHidingPointY(ID) / 100f, methods.ReturnAshleyHidingZoneCorner0_Z(ID) / 100f);
                    Utils.ToMoveCheckLimits(ref pos);
                    return OtkMatrix4.CreateTranslation(pos);
                }
                else if (subObj == SubObjToEdit.__TRIGGERZONE_CORNER_1)
                {
                    var pos = new OtkVector3(methods.ReturnAshleyHidingZoneCorner1_X(ID) / 100f, methods.ReturnAshleyHidingPointY(ID) / 100f, methods.ReturnAshleyHidingZoneCorner1_Z(ID) / 100f);
                    Utils.ToMoveCheckLimits(ref pos);
                    return OtkMatrix4.CreateTranslation(pos);
                }
                else if (subObj == SubObjToEdit.__TRIGGERZONE_CORNER_2)
                {
                    var pos = new OtkVector3(methods.ReturnAshleyHidingZoneCorner2_X(ID) / 100f, methods.ReturnAshleyHidingPointY(ID) / 100f, methods.ReturnAshleyHidingZoneCorner2_Z(ID) / 100f);
                    Utils.ToMoveCheckLimits(ref pos);
                    return OtkMatrix4.CreateTranslation(pos);
                }
                else if (subObj == SubObjToEdit.__TRIGGERZONE_CORNER_3)
                {
                    var pos = new OtkVector3(methods.ReturnAshleyHidingZoneCorner3_X(ID) / 100f, methods.ReturnAshleyHidingPointY(ID) / 100f, methods.ReturnAshleyHidingZoneCorner3_Z(ID) / 100f);
                    Utils.ToMoveCheckLimits(ref pos);
                    return OtkMatrix4.CreateTranslation(pos);
                }
            }

            return OtkMatrix4.Identity;
        }
       
        #endregion


        #region // extra objs action

        public void ClearAll()
        {
            GetProj.MySpecial.NodeEXTRAS.Items.Clear();
            AssociationList.Clear();
            IdForNewAssociation = 0;
        }

        public void ClearITAs()
        {
            var ITAs =
               (from obj in AssociationList
                where obj.Value.FileFormat == SpecialFileFormat.ITA
                select obj).ToDictionary(k => k.Key, v => v.Value);

            foreach (var item in ITAs)
            {
                foreach (var toRemove in GetProj.MySpecial.NodeEXTRAS.Items.Where(a =>
                {
                    return a != null && a?.ObjLineRef == item.Key;
                }).ToArray())
                {
                    toRemove.Remove();
                }
                AssociationList.Remove(item.Key);
            }

        }

        public void RemoveObj(ushort ExtraID)
        {
            foreach (var toRemove in GetProj.MySpecial.NodeEXTRAS.Items.Where(a =>
            {
                return a != null && a?.ObjLineRef == ExtraID;
            }).ToArray())
            {
                toRemove.Remove();
            }
            AssociationList.Remove(ExtraID);
        }

        public void RemoveObj(ushort LineID, SpecialFileFormat FileFormat)
        {
            var r =
                 (from obj in AssociationList
                  where obj.Value.LineID == LineID && obj.Value.FileFormat == FileFormat
                  select obj).ToDictionary(k => k.Key, v => v.Value);

            foreach (var item in r)
            {
                foreach (var toRemove in GetProj.MySpecial.NodeEXTRAS.Items.Where(a =>
                {
                    return a != null && a?.ObjLineRef == item.Key;
                }).ToArray())
                {
                    toRemove.Remove();
                }
                AssociationList.Remove(item.Key);
            }
        }

        public void AddAll()
        {
            foreach (ObjectNode item in GetProj.MySpecial.NodeAEV.Items)
            {
                AddAllSubPart(item, SpecialFileFormat.AEV);
            }

            foreach (ObjectNode item in GetProj.MySpecial.NodeITA.Items)
            {
                AddAllSubPart(item, SpecialFileFormat.ITA);
            }
        }

        public void AddITAs()
        {
            foreach (ObjectNode item in GetProj.MySpecial.NodeITA.Items)
            {
                AddAllSubPart(item, SpecialFileFormat.ITA);
            }
        }

        private void AddAllSubPart(ObjectNode item, SpecialFileFormat FileFormat)
        {
            ushort ID = item.ObjLineRef;

            SpecialType type = SpecialType.UnspecifiedType;
            if (item.Parent is My_AEV_NodeGroup my_AEV)
            {
                type = my_AEV.MyContainer.FileAEV.Methods.GetSpecialType(ID);
            }
            else if (item.Parent is My_ITA_NodeGroup my_ITA)
            {
                type = my_ITA.MyContainer.FileITA.Methods.GetSpecialType(ID);
            }

            if (type == SpecialType.T01_WarpDoor
             || type == SpecialType.T13_LocalTeleportation
             || type == SpecialType.T10_FixedLadderClimbUp
             || type == SpecialType.T12_AshleyHideCommand)
            {
                AssociationObj n = new AssociationObj(FileFormat, ID, 0);
                AssociationList.Add(IdForNewAssociation, n);
                GetProj.MySpecial.NodeEXTRAS.Items.Add(AddExtraNode(IdForNewAssociation));
                IdForNewAssociation++;
            }
            else if (type == SpecialType.T15_AdaGrappleGun)
            {
                AssociationObj n0 = new AssociationObj(FileFormat, ID, 0);
                AssociationObj n1 = new AssociationObj(FileFormat, ID, 1);
                AssociationObj n2 = new AssociationObj(FileFormat, ID, 2);

                AssociationList.Add(IdForNewAssociation, n0);
                GetProj.MySpecial.NodeEXTRAS.Items.Add(AddExtraNode(IdForNewAssociation));
                IdForNewAssociation++;

                AssociationList.Add(IdForNewAssociation, n1);
                GetProj.MySpecial.NodeEXTRAS.Items.Add(AddExtraNode(IdForNewAssociation));
                IdForNewAssociation++;

                AssociationList.Add(IdForNewAssociation, n2);
                GetProj.MySpecial.NodeEXTRAS.Items.Add(AddExtraNode(IdForNewAssociation));
                IdForNewAssociation++;
            }
        }

        private ObjectNode AddExtraNode(ushort ExtraID)
        {
            ObjectNode o = ObjectNode.CreateNewInstance(GroupType.EXTRAS, ExtraID, GetProj.MySpecial.NodeEXTRAS);
            return o;
        }

        public void AddNewObj(ushort LineID, SpecialFileFormat FileFormat)
        {
            AssociationObj n = new AssociationObj(FileFormat, LineID, 0);
            AssociationList.Add(IdForNewAssociation, n);
            GetProj.MySpecial.NodeEXTRAS.Items.Add(AddExtraNode(IdForNewAssociation));
            IdForNewAssociation++;

        }

        public void AddNewObjGrappleGun(ushort LineID, SpecialFileFormat FileFormat)
        {
            AssociationObj n0 = new AssociationObj(FileFormat, LineID, 0);
            AssociationObj n1 = new AssociationObj(FileFormat, LineID, 1);
            AssociationObj n2 = new AssociationObj(FileFormat, LineID, 2);

            AssociationList.Add(IdForNewAssociation, n0);
            GetProj.MySpecial.NodeEXTRAS.Items.Add(AddExtraNode(IdForNewAssociation));
            IdForNewAssociation++;

            AssociationList.Add(IdForNewAssociation, n1);
            GetProj.MySpecial.NodeEXTRAS.Items.Add(AddExtraNode(IdForNewAssociation));
            IdForNewAssociation++;

            AssociationList.Add(IdForNewAssociation, n2);
            GetProj.MySpecial.NodeEXTRAS.Items.Add(AddExtraNode(IdForNewAssociation));
            IdForNewAssociation++;
        }

        public AssociationObj GetAssociationObj(ushort ExtraID)
        {
            if (AssociationList.ContainsKey(ExtraID))
            {
                return AssociationList[ExtraID];
            }
            return new AssociationObj(SpecialFileFormat.NULL, ushort.MaxValue, 0);
        }

        public ushort[] GetExtraIDs(ushort ID, SpecialFileFormat FileFormat)
        {
            return (from obj in AssociationList
                    where obj.Value.LineID == ID && obj.Value.FileFormat == FileFormat
                    select obj.Key).ToArray();
        }

        public void UpdateExtraNodes(ushort LineID, SpecialType NewSpecialType, SpecialFileFormat FileFormat)
        {
            RemoveObj(LineID, FileFormat);
            if (NewSpecialType == SpecialType.T01_WarpDoor
             || NewSpecialType == SpecialType.T13_LocalTeleportation
             || NewSpecialType == SpecialType.T10_FixedLadderClimbUp
             || NewSpecialType == SpecialType.T12_AshleyHideCommand)
            {
                AddNewObj(LineID, FileFormat);
            }
            else if (NewSpecialType == SpecialType.T15_AdaGrappleGun)
            {
                AddNewObjGrappleGun(LineID, FileFormat);
            }
        }

        #endregion


        #region RefInteractionType manager

        public void SetStartRefInteractionTypeContent()
        {
            RefInteractionTypeList.Clear();

            if (GetProj.MySpecial.FileAEV != null)
            {
                foreach (ushort lineID in GetProj.MySpecial.FileAEV.Lines.Keys)
                {
                    RefInteractionType objType = GetProj.MySpecial.FileAEV.Methods.GetRefInteractionType(lineID);
                    ushort objID = GetProj.MySpecial.FileAEV.Methods.ReturnRefInteractionIndex(lineID);

                    if (objType == RefInteractionType.Enemy || objType == RefInteractionType.EtcModel)
                    {
                        RefInteractionTypeListAdd(objType, objID, SpecialFileFormat.AEV, lineID);
                    }
                }
            }

            if (GetProj.MySpecial.FileITA != null)
            {
                foreach (ushort lineID in GetProj.MySpecial.FileITA.Lines.Keys)
                {
                    RefInteractionType objType = GetProj.MySpecial.FileITA.Methods.GetRefInteractionType(lineID);
                    ushort objID = GetProj.MySpecial.FileITA.Methods.ReturnRefInteractionIndex(lineID);

                    if (objType == RefInteractionType.Enemy || objType == RefInteractionType.EtcModel)
                    {
                        RefInteractionTypeListAdd(objType, objID, SpecialFileFormat.ITA, lineID);
                    }
                }

            }

        }

        public void RefInteractionTypeListAdd(RefInteractionType objType, ushort objID, SpecialFileFormat fileFormat, ushort lineID)
        {
            RefInteractionTypeKey key = new RefInteractionTypeKey(objType, objID);
            RefInteractionTypeValue value = new RefInteractionTypeValue(fileFormat, lineID);

            if (RefInteractionTypeList.ContainsKey(key))
            {
                RefInteractionTypeList[key].Add(value);
            }
            else
            {
                List<RefInteractionTypeValue> list = new List<RefInteractionTypeValue>();
                list.Add(value);
                RefInteractionTypeList.Add(key, list);
            }
        }

        public void RefInteractionTypeListRemove(RefInteractionType objType, ushort objID, SpecialFileFormat fileFormat, ushort lineID)
        {
            RefInteractionTypeKey key = new RefInteractionTypeKey(objType, objID);
            RefInteractionTypeValue value = new RefInteractionTypeValue(fileFormat, lineID);
            if (RefInteractionTypeList.ContainsKey(key))
            {
                RefInteractionTypeList[key].RemoveAll(o => o.Equals(value));
                if (RefInteractionTypeList[key].Count == 0)
                {
                    RefInteractionTypeList.Remove(key);
                }
            }
        }

        public void UpdateRefInteractionTypeList(SpecialFileFormat FileFormat, ushort lineID, RefInteractionType oldObjType, RefInteractionType newObjType, ushort objID)
        {
            RefInteractionTypeListRemove(oldObjType, objID, FileFormat, lineID);
            RefInteractionTypeListAdd(newObjType, objID, FileFormat, lineID);
        }

        public void UpdateRefInteractionTypeList(SpecialFileFormat FileFormat, ushort lineID, RefInteractionType objType, ushort oldObjID, ushort newObjID)
        {
            RefInteractionTypeListRemove(objType, oldObjID, FileFormat, lineID);
            RefInteractionTypeListAdd(objType, newObjID, FileFormat, lineID);
        }


        #endregion


        #region RefInteractionType returns

        public string AssociatedSpecialEventFromSpecialIndex(RefInteractionType objType, ushort objID)
        {
            var value = GetRefInteractionTypeValue(objType, objID);
            if (value != null && value.Count >= 1)
            {
                SpecialMethods methods = AssociatedSubPartGetSpecialMethods(value[0].FileFormat);
                string r = "0x" + methods.ReturnSpecialIndex(value[0].LineID).ToString("X2");

                for (int i = 1; i < value.Count; i++)
                {
                    SpecialMethods methodsI = AssociatedSubPartGetSpecialMethods(value[i].FileFormat);
                    r += ", 0x" + methods.ReturnSpecialIndex(value[i].LineID).ToString("X2");
                }
                return r;
            }
            return null;
        }

        public string AssociatedSpecialEventFromFile(RefInteractionType objType, ushort objID)
        {
            var value = GetRefInteractionTypeValue(objType, objID);
            if (value != null && value.Count >= 1)
            {
                string r = value[0].FileFormat.ToString();
                for (int i = 1; i < value.Count; i++)
                {
                    r += ", " + value[i].FileFormat.ToString();
                }
                return r;
            }
            return null;
        }

        public string AssociatedSpecialEventType(RefInteractionType objType, ushort objID)
        {
            var value = GetRefInteractionTypeValue(objType, objID);
            if (value != null && value.Count >= 1)
            {
                string r = "";
                SpecialType? specialType = AssociatedSubPartGetSpecialFileType(value[0].FileFormat, value[0].LineID);

                if (specialType != null && specialType != SpecialType.UnspecifiedType && ListBoxPropData.SpecialType_List.Dic.ContainsKey((SpecialType)specialType))
                {
                    r = ListBoxPropData.SpecialType_List.Dic[(SpecialType)specialType];
                }
                else
                {
                    r = LangText.SpecialTypeUnspecifiedType;
                }

                for (int i = 1; i < value.Count; i++)
                {
                    specialType = AssociatedSubPartGetSpecialFileType(value[i].FileFormat, value[i].LineID);

                    if (specialType != null && specialType != SpecialType.UnspecifiedType && ListBoxPropData.SpecialType_List.Dic.ContainsKey((SpecialType)specialType))
                    {
                        r += ", " + ListBoxPropData.SpecialType_List.Dic[(SpecialType)specialType];
                    }
                    else
                    {
                        r += ", " + LangText.SpecialTypeUnspecifiedType;
                    }

                }

                return r;
            }
            return null;
        }

        private SpecialType? AssociatedSubPartGetSpecialFileType(SpecialFileFormat fileFormat, ushort lineID)
        {
            if (fileFormat == SpecialFileFormat.ITA && GetProj.MySpecial.FileITA != null)
            {
                return GetProj.MySpecial.FileITA.Methods.GetSpecialType(lineID);
            }
            else if (fileFormat == SpecialFileFormat.AEV && GetProj.MySpecial.FileAEV != null)
            {
                return GetProj.MySpecial.FileAEV.Methods.GetSpecialType(lineID);
            }
            return null;
        }

        private SpecialMethods AssociatedSubPartGetSpecialMethods(SpecialFileFormat fileFormat)
        {
            if (fileFormat == SpecialFileFormat.ITA && GetProj.MySpecial.FileITA != null)
            {
                return GetProj.MySpecial.FileITA.Methods;
            }
            else if (fileFormat == SpecialFileFormat.AEV && GetProj.MySpecial.FileAEV != null)
            {
                return GetProj.MySpecial.FileAEV.Methods;
            }
            return null;
        }

        public bool HasAssociatedSpecialEventObj(RefInteractionType objType, ushort objID) 
        {
            RefInteractionTypeKey key = new RefInteractionTypeKey(objType, objID);
            return RefInteractionTypeList.ContainsKey(key) && RefInteractionTypeList[key].Count != 0;
        }

        public void AssociatedSpecialEventObjName(RefInteractionType objType, ushort objID, Utf8ToWrite text)
        {
            var value = GetRefInteractionTypeValue(objType, objID);
            if (value != null && value.Count >= 1)
            {
                SpecialMethods methods = AssociatedSubPartGetSpecialMethods(value[0].FileFormat);
                AssociatedSpecialEventObjNameSubPart(methods, value[0].LineID, text, value[0].FileFormat);
                for (int i = 1; i < value.Count; i++)
                {
                    SpecialMethods methodsI = AssociatedSubPartGetSpecialMethods(value[i].FileFormat);
                    text.WriteText(" / "u8);
                    AssociatedSpecialEventObjNameSubPart(methodsI, value[i].LineID, text, value[i].FileFormat);
                }
            }
        }

        private void AssociatedSpecialEventObjNameSubPart(SpecialMethods methods, ushort lineID, Utf8ToWrite text, SpecialFileFormat specialFileFormat)
        {
            text.WriteText("["u8).WriteHex(methods.ReturnSpecialIndex(lineID)).WriteText("] "u8);

            SpecialType specialType = methods.GetSpecialType(lineID);
            switch (specialType)
            {
                case SpecialType.T00_GeneralPurpose:
                    text.WriteText(LangText.SpecialType00_GeneralPurpose);
                    break;
                case SpecialType.T01_WarpDoor:
                    text.WriteText(LangText.SpecialType01_WarpDoor).WriteText(" [R"u8).WriteHexX3(methods.ReturnDestinationRoom(lineID)).WriteText("]"u8);
                    break;
                case SpecialType.T02_CutSceneEvents:
                    text.WriteText(LangText.SpecialType02_CutSceneEvents);
                    break;
                case SpecialType.T03_Items:
                    ushort itemNumber = methods.ReturnItemNumber(lineID);
                    text.WriteText("0x"u8).WriteHex(itemNumber).WriteText(": "u8);
                    if (DataBase.Naming_ItemsIDs.Dic.ContainsKey(itemNumber))
                    {
                        text.WriteText(DataBase.Naming_ItemsIDs.Dic[itemNumber].ShortName);
                    }
                    else
                    {
                        text.WriteText(LangText.ListBox_Unknown_Item);
                    }
                    break;
                case SpecialType.T04_GroupedEnemyTrigger:
                    text.WriteText(LangText.SpecialType04_GroupedEnemyTrigger).WriteText(" ["u8).WriteHex(methods.ReturnEnemyGroupOrRoomMessage(lineID)).WriteText("]"u8);
                    break;
                case SpecialType.T05_Message:
                    text.WriteText(LangText.SpecialType05_Message)
                        .WriteText(" ["u8)
                        .WriteHex(methods.ReturnMessageType(lineID)).WriteText("] ["u8)
                        .WriteHex(methods.ReturnEnemyGroupOrRoomMessage(lineID)).WriteText("] ["u8)
                        .WriteHex(methods.ReturnMessageCutSceneID(lineID)).WriteText("]"u8);
                    break;
                case SpecialType.T08_TypeWriter:
                    text.WriteText(LangText.SpecialType08_TypeWriter);
                    break;
                case SpecialType.T0A_DamagesThePlayer:
                    text.WriteText(LangText.SpecialType0A_DamagesThePlayer);
                    break;
                case SpecialType.T0B_FalseCollision:
                    text.WriteText(LangText.SpecialType0B_FalseCollision);
                    break;
                case SpecialType.T0D_FieldInfo:
                    text.WriteText(LangText.SpecialType0D_FieldInfo);
                    break;
                case SpecialType.T0E_Crouch:
                    text.WriteText(LangText.SpecialType0E_Crouch);
                    break;
                case SpecialType.T10_FixedLadderClimbUp:
                    text.WriteText(LangText.SpecialType10_FixedLadderClimbUp);
                    break;
                case SpecialType.T11_ItemDependentEvents:
                    ushort ItemDependentEventsID = (ushort)methods.ReturnNeededItemNumber(lineID);
                    text.WriteText(LangText.SpecialType11_ItemDependentEvents).WriteText(" 0x"u8).WriteHex(ItemDependentEventsID).WriteText(": "u8);
                    if (DataBase.Naming_ItemsIDs.Dic.ContainsKey(ItemDependentEventsID))
                    {
                        text.WriteText(DataBase.Naming_ItemsIDs.Dic[ItemDependentEventsID].ShortName);
                    }
                    else
                    {
                        text.WriteText(LangText.ListBox_Unknown_Item);
                    }
                    break;
                case SpecialType.T12_AshleyHideCommand:
                    text.WriteText(LangText.SpecialType12_AshleyHideCommand);
                    break;
                case SpecialType.T13_LocalTeleportation:
                    text.WriteText(LangText.SpecialType13_LocalTeleportation);
                    break;
                case SpecialType.T14_UsedForElevators:
                    text.WriteText(LangText.SpecialType14_UsedForElevators);
                    break;
                case SpecialType.T15_AdaGrappleGun:
                    text.WriteText(LangText.SpecialType15_AdaGrappleGun);
                    break;
                case SpecialType.T06_Unused:
                    text.WriteText(LangText.SpecialType06_Unused);
                    break;
                case SpecialType.T07_Unused:
                    text.WriteText(LangText.SpecialType07_Unused);
                    break;
                case SpecialType.T09_Unused:
                    text.WriteText(LangText.SpecialType09_Unused);
                    break;
                case SpecialType.T0C_Unused:
                    text.WriteText(LangText.SpecialType0C_Unused);
                    break;
                case SpecialType.T0F_Unused:
                    text.WriteText(LangText.SpecialType0F_Unused);
                    break;
                case SpecialType.UnspecifiedType:
                default:
                    text.WriteText(LangText.SpecialTypeUnspecifiedType);
                    break;
            }

            if (specialFileFormat == SpecialFileFormat.AEV)
            {
                text.WriteText(" {AEV}"u8);
            }
        }


        private List<RefInteractionTypeValue> GetRefInteractionTypeValue(RefInteractionType objType, ushort objID)
        {
            RefInteractionTypeKey key = new RefInteractionTypeKey(objType, objID);
            if (RefInteractionTypeList.ContainsKey(key) && RefInteractionTypeList[key].Count != 0)
            {
                return RefInteractionTypeList[key];
            }
            return null;
        }

        #endregion
    }


    public readonly struct AssociationObj(SpecialFileFormat FileFormat, ushort LineID, byte SubObjID = 0) : IEquatable<AssociationObj>
    {
        public readonly ushort LineID = LineID;
        public readonly SpecialFileFormat FileFormat = FileFormat;
        public readonly byte SubObjID = SubObjID;

        public readonly override bool Equals(object obj)
        {
            return obj is AssociationObj o && o.FileFormat == FileFormat && o.LineID == LineID && o.SubObjID == SubObjID;
        }

        public readonly bool Equals(AssociationObj other)
        {
            return other.FileFormat == FileFormat && other.LineID == LineID && other.SubObjID == SubObjID;
        }

        public readonly override int GetHashCode()
        {
            return (SubObjID * 0x1_00_00_00) + ((byte)FileFormat * 0x1_00_00) + LineID;
        }

        public static bool operator ==(AssociationObj left, AssociationObj right)
        {
            return left.Equals(right);
        }

        public static bool operator !=(AssociationObj left, AssociationObj right)
        {
            return !(left == right);
        }
    }

    public readonly struct RefInteractionTypeKey(RefInteractionType ObjType, ushort ObjID) : IEquatable<RefInteractionTypeKey>
    {
        public readonly RefInteractionType ObjType = ObjType;
        public readonly ushort ObjID = ObjID;

        public override readonly bool Equals(object obj)
        {
            return obj is RefInteractionTypeKey key && key.ObjID == ObjID && key.ObjType == ObjType;
        }

        public readonly bool Equals(RefInteractionTypeKey other)
        {
            return other.ObjID == ObjID && other.ObjType == ObjType;
        }

        public override readonly int GetHashCode()
        {
            return ((byte)ObjType * 0x10000) + ObjID;
        }

        public static bool operator ==(RefInteractionTypeKey left, RefInteractionTypeKey right)
        {
            return left.Equals(right);
        }

        public static bool operator !=(RefInteractionTypeKey left, RefInteractionTypeKey right)
        {
            return !(left == right);
        }
    }

    public readonly struct RefInteractionTypeValue(SpecialFileFormat FileFormat, ushort LineID) : IEquatable<RefInteractionTypeValue>
    {
        public readonly SpecialFileFormat FileFormat = FileFormat;
        public readonly ushort LineID = LineID;

        public override readonly bool Equals(object obj)
        {
            return obj is RefInteractionTypeValue key && key.LineID == LineID && key.FileFormat == FileFormat;
        }

        public readonly bool Equals(RefInteractionTypeValue other)
        {
            return other.LineID == LineID && other.FileFormat == FileFormat;
        }

        public override readonly int GetHashCode()
        {
            return ((byte)FileFormat * 0x10000) + LineID;
        }

        public static bool operator ==(RefInteractionTypeValue left, RefInteractionTypeValue right)
        {
            return left.Equals(right);
        }

        public static bool operator !=(RefInteractionTypeValue left, RefInteractionTypeValue right)
        {
            return !(left == right);
        }
    }
}
