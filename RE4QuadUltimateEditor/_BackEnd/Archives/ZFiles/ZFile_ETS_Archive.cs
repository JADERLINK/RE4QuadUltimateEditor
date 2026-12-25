using AProperty.ZDatasets;
using Archives.AProject;
using Archives.Others;
using Archives.ZFiles.common;
using Archives.ZMethods;
using Archives.ZMethodsForGL;
using Archives.ZStructs;
using GuiControl;
using Re4QuadLangSRC;
using Re4QuadSRC;
using Re4QuadSRC.Enums;
using SimpleEndianBinaryIO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Archives.ZFiles
{
    /// <summary>
    /// Classe que representa o arquivo ETS (EtcModel);
    /// </summary>
    public sealed class ZFile_ETS_Archive
    {
        /// <summary>
        /// De qual projeto faz parte;
        /// </summary>
        public ProjectContainer GetProj { get; }

        /// <summary>
        /// De qual versão do re4 que é o arquivo;
        /// </summary>
        public IsRe4Version3 GetRe4Version { get; }

        /// <summary>
        /// Especifica se é Big Endian ou Little Endian;
        /// </summary>
        public Endianness GetEndianness { get; }

        /// <summary>
        /// <para>aqui contem o começo do arquivo 16 bytes fixos;</para>
        /// <para>sendo que os primeiros 2 bytes define a quantidade de "linhas" no arquivo;</para>
        /// </summary>
        public byte[] StartFile;

        /// <summary>
        /// <para>aqui contem o conteudo de todos os ETS do arquivo;</para>
        /// <para>id da linha, sequencia de 64 bytes para re4 2007ps2;</para>
        /// <para>id da linha, sequencia de 40 bytes para re4 uhd;</para>
        /// </summary>
        public Dictionary<ushort, My_ETS_LineEntry> Lines { get; }

        /// <summary>
        /// Id para ser usado para adicionar novas linhas;
        /// </summary>
        public ushort IdForNewLine = 0;

        /// <summary>
        /// ETS_ID, lineID; lista com os ids ets usado para associação com os itens
        /// </summary>
        public Dictionary<ushort, List<ushort>> ETS_ID_List { get; }


        public ZFile_ETS_Archive(ProjectContainer Proj, IsRe4Version3 Re4Version, Endianness Endianness) 
        {
            GetProj = Proj;
            GetRe4Version = Re4Version;
            GetEndianness = Endianness;

            StartFile = new byte[16];
            Lines = [];
            ETS_ID_List = [];

            DisplayMethods = new NodeDisplayMethods
            {
                DefineNodeText = DefineNodeText,
                DefineFakeNodeText = DefineFakeNodeText,
                GetNodeColor = GetNodeColor
            };

            ChangeAmountMethods = new NodeChangeAmountMethods
            {
                AddNewLineID = AddNewLineID,
                RemoveLineID = RemoveLineID
            };

            MoveMethods = new NodeMoveMethods
            {
                GetObjPostion_ToCamera = GetObjPostion_ToCamera,
                GetObjAngleY_ToCamera = GetObjAngleY_ToCamera,
                ReturnVector3ToMove = ReturnVector3ToMove,
                SetVector3ToMove = SetVector3ToMove,
                ReturnMatrix4ToGizmo = ReturnMatrix4ToGizmo,
                ReturnMoveCapacity = ReturnMoveCapacity,
                ReturnMoveTriggerZone = NodeMoveMethods.ReturnMoveTriggerZone_Null,
                SetMoveTriggerZone = NodeMoveMethods.SetMoveTriggerZone_Null,
                ReturnAllowedSubObjType = NodeMoveMethods.ReturnAllowedSubObjType_ReturnMainOBJ,
            };

            MethodsForGL = new My_ETS_MethodsForGL
            {
                GetEtcModelID = ReturnEtcModelID,
                GetScale = GetScale,
                GetAngle = GetAngle,
                GetPosition = GetPosition
            };

            AdvancedProps = new AdvancedProps_ETS();
            AdvancedProps.Adv_ReturnLineHasFillMe = Adv_ReturnLineHasFillMe;
            AdvancedProps.Adv_SetLine = Adv_SetLine;
            AdvancedProps.Adv_SetLine_AnyOffset = Adv_SetLine_AnyOffset;
            AdvancedProps.Adv_ReturnLine_AnyOffset = Adv_ReturnLine_AnyOffset;
            AdvancedProps.Adv_Return_ETS_ID = Adv_Return_ETS_ID;
            AdvancedProps.Adv_Set_ETS_ID = Adv_Set_ETS_ID;
        }

        /// <summary>
        /// classe com os metodos responsaveis pelo oque sera exibido no node;
        /// </summary>
        public NodeDisplayMethods DisplayMethods { get; }

        /// <summary>
        /// Classe com os metodos para o GL
        /// </summary>
        public My_ETS_MethodsForGL MethodsForGL { get; }

        /// <summary>
        ///  classe com os metodos responsaveis pela movimentação dos objetos e da camera
        /// </summary>
        public NodeMoveMethods MoveMethods { get; }

        /// <summary>
        /// Classe com os metodos responsaveis para adicinar e remover linhas/lines
        /// </summary>
        public NodeChangeAmountMethods ChangeAmountMethods { get; }

        /// <summary>
        /// metodo para as propriedades avançadas
        /// </summary>
        public AdvancedProps_ETS AdvancedProps { get; }

        //metodos:

        #region metodos para os Nodes

        // texto do treeNode
        private void DefineNodeText(ushort ID, Utf8ToWrite text)
        {
            if (Globals.TreeNodeInHierarchy && Globals.TreeNodeRenderHexValues && Lines.ContainsKey(ID))
            {
                text.WriteBytesHexWithUnderline(Lines[ID].AsSpan());
            }
            else if (Lines.ContainsKey(ID))
            {
                ushort ETS_ID = Adv_Return_ETS_ID(ID);
                ushort EtcModelID = ReturnEtcModelID(ID);

                text.WriteText("["u8).WriteHex(ETS_ID).WriteText("] 0x"u8).WriteHex(EtcModelID).WriteText(": "u8);

                if (DataBase.Naming_EtcModelIDs.Dic.ContainsKey(EtcModelID) && EtcModelID != 0xFFFF)
                {
                    text.WriteText(DataBase.Naming_EtcModelIDs.Dic[EtcModelID].ShortName);
                }
                else
                {
                    text.WriteText(LangText.ListBox_Unknown_EtcModel);
                }

                if (ETS_ID_List.TryGetValue(ETS_ID, out List<ushort> vList) && vList?.Count > 0 
                   && GetProj.MySpecial.Extras.HasAssociatedSpecialEventObj(RefInteractionType.EtcModel, ETS_ID))
                {
                    if (vList[0] == ID)
                    {
                        text.WriteText(" | Associated = "u8);
                        GetProj.MySpecial.Extras.AssociatedSpecialEventObjName(RefInteractionType.EtcModel, ETS_ID, text);
                    }
                    else 
                    {
                        text.WriteText(" | ETS ID duplicated with associated Special"u8);
                    }
                }
            }
            else
            {
                text.WriteText("ETS Error Internal Line ID "u8).WriteDec(ID);
            }
        }

        private void DefineFakeNodeText(ushort ID, Utf8ToWrite text)
        {
            if (Globals.TreeNodeInHierarchy && Globals.TreeNodeRenderHexValues && Lines.ContainsKey(ID))
            {
                text.WriteBytesHexWithUnderlineFake(Lines[ID].AsSpan().Length);
            }
        }

        private SysVector4 GetNodeColor(ushort ID)
        {
            if (!Globals.RenderEtcmodelETS)
            {
                return MyStyle.NodeColorHided;
            }
            return MyStyle.NodeColorEntry;
        }

        private unsafe ushort AddNewLineID(byte initType)
        {
            ushort newID = Utils.GetNewIdForNewLine(ref IdForNewLine, () => Lines);

            ushort newETS_ID = 0;
            if (ETS_ID_List.Count > 0)
            {
                newETS_ID = ETS_ID_List.Max(o => o.Key);
            }
            if (newETS_ID != ushort.MaxValue)
            {
                newETS_ID++;
            }


            My_ETS_LineStruct lineStruct = new My_ETS_LineStruct();
         
            if (GetRe4Version == IsRe4Version3.V2007PS2)
            {
                lineStruct.ETS_PS2.First.ETS_ID.SetValue(newETS_ID, GetEndianness);
                lineStruct.ETS_PS2.First.EtcModel_ID.SetValue(1, GetEndianness); //crate

                lineStruct.ETS_PS2.ETCM_Unused_Scale.ETCM_Unused_Scale_X.SetFloat(1f, GetEndianness);
                lineStruct.ETS_PS2.ETCM_Unused_Scale.ETCM_Unused_Scale_Y.SetFloat(1f, GetEndianness);
                lineStruct.ETS_PS2.ETCM_Unused_Scale.ETCM_Unused_Scale_Z.SetFloat(1f, GetEndianness);
            }
            else
            {
                lineStruct.ETS_UHD.First.ETS_ID.SetValue(newETS_ID, GetEndianness);
                lineStruct.ETS_UHD.First.EtcModel_ID.SetValue(1, GetEndianness); //crate

                lineStruct.ETS_UHD.ETCM_Unused_Scale.ETCM_Unused_Scale_X.SetFloat(1f, GetEndianness);
                lineStruct.ETS_UHD.ETCM_Unused_Scale.ETCM_Unused_Scale_Y.SetFloat(1f, GetEndianness);
                lineStruct.ETS_UHD.ETCM_Unused_Scale.ETCM_Unused_Scale_Z.SetFloat(1f, GetEndianness);
            }

            var content = MemoryMarshal.CreateReadOnlySpan(ref lineStruct.FullArray[0], 64);

            AddNewETS_ID_List(newID, newETS_ID);
            Lines.Add(newID, new My_ETS_LineEntry(newID, GetRe4Version, GetEndianness, content));
            return newID;
        }

        private void RemoveLineID(ushort ID)
        {
            RemoveETS_ID_List(ID, Adv_Return_ETS_ID(ID));
            Lines.Remove(ID);
        }


        #endregion


        #region metodos para ToMove

        private OtkVector3 GetObjPostion_ToCamera(ushort ID, SubObjType SubObj)
        {
            OtkVector3 position = GetPosition(ID);
            Utils.ToCameraCheckValue(ref position);
            return position;
        }

        private float GetObjAngleY_ToCamera(ushort ID, SubObjType SubObj)
        {
            float AngleY = ReturnAngleY(ID);
            Utils.ToCameraCheckValue(ref AngleY);
            return AngleY;
        }

        private (MoveCombo combo, MoveCapacity capacity) ReturnMoveCapacity(ushort ID, SelectedSubObjType selecteds)
        {
            return (MoveCombo.Node_ETS_Etcmodel, MoveCapacity.__HasPosition | MoveCapacity.__HasAngleAll | MoveCapacity.__HasScaleAll | MoveCapacity.__It_is_a_OBJ_Type);
        }

        private OtkVector3 ReturnVector3ToMove(ushort ID, WhatToMove move, SubObjToEdit subObj)
        {
            if (move == WhatToMove.POSITION && subObj == SubObjToEdit.MAIN_OBJ)
            {
                OtkVector3 pos = new OtkVector3(ReturnPositionX(ID) / 100f, ReturnPositionY(ID) / 100f, ReturnPositionZ(ID) / 100f);
                Utils.ToMoveCheckLimits(ref pos);
                return pos;
            }
            else if (move == WhatToMove.ANGLE && subObj == SubObjToEdit.MAIN_OBJ)
            {
                OtkVector3 rot = new OtkVector3(ReturnAngleX(ID), ReturnAngleY(ID), ReturnAngleZ(ID));
                Utils.ToMoveCheckLimits(ref rot);
                return rot;
            }
            else if (move == WhatToMove.SCALE && subObj == SubObjToEdit.MAIN_OBJ)
            {
                OtkVector3 scale = new OtkVector3(ReturnScaleX(ID), ReturnScaleY(ID), ReturnScaleZ(ID));
                Utils.ToMoveCheckLimits(ref scale);
                return scale;
            }

            return OtkVector3.Zero;
        }

        private void SetVector3ToMove(ushort ID, WhatToMove move, SelectedSubObjType subObj, bool IsRelative, OtkVector3 value)
        {
            if (move == WhatToMove.POSITION && subObj == SelectedSubObjType.MAIN_OBJ)
            {
                float X;
                float Y;
                float Z;

                if (IsRelative)
                {
                    X = ReturnPositionX(ID) + (value.X * 100f);
                    Y = ReturnPositionY(ID) + (value.Y * 100f);
                    Z = ReturnPositionZ(ID) + (value.Z * 100f);
                }
                else 
                {
                    X = value.X * 100f;
                    Y = value.Y * 100f;
                    Z = value.Z * 100f;
                }

                SetPositionX(ID, X);
                SetPositionY(ID, Y);
                SetPositionZ(ID, Z);
            }
            else if (move == WhatToMove.ANGLE && subObj == SelectedSubObjType.MAIN_OBJ)
            {
                float X;
                float Y;
                float Z;

                if (IsRelative)
                {
                    X = ReturnAngleX(ID) + value.X;
                    Y = ReturnAngleY(ID) + value.Y;
                    Z = ReturnAngleZ(ID) + value.Z;
                }
                else
                {
                    X = value.X;
                    Y = value.Y;
                    Z = value.Z;
                }

                SetAngleX(ID, X);
                SetAngleY(ID, Y);
                SetAngleZ(ID, Z);
            }
            else if (move == WhatToMove.SCALE && subObj == SelectedSubObjType.MAIN_OBJ)
            {
                float X;
                float Y;
                float Z;

                if (IsRelative)
                {
                    X = ReturnScaleX(ID) + value.X;
                    Y = ReturnScaleY(ID) + value.Y;
                    Z = ReturnScaleZ(ID) + value.Z;
                }
                else
                {
                    X = value.X;
                    Y = value.Y;
                    Z = value.Z;
                }

                SetScaleX(ID, X);
                SetScaleY(ID, Y);
                SetScaleZ(ID, Z);
            }
        }

        private OtkMatrix4 ReturnMatrix4ToGizmo(ushort ID, SubObjToEdit subObj) 
        {
            if (subObj == SubObjToEdit.MAIN_OBJ)
            {
                OtkVector3 pos = new OtkVector3(ReturnPositionX(ID) / 100f, ReturnPositionY(ID) / 100f, ReturnPositionZ(ID) / 100f);
                Utils.ToMoveCheckLimits(ref pos);
                OtkVector3 rot = new OtkVector3(ReturnAngleX(ID), ReturnAngleY(ID), ReturnAngleZ(ID));
                Utils.ToMoveCheckLimits(ref rot);
                OtkVector3 scale = new OtkVector3(ReturnScaleX(ID), ReturnScaleY(ID), ReturnScaleZ(ID));
                Utils.ToMoveCheckLimits(ref scale);

                return OtkMatrix4.CreateScale(scale) * 
                       OtkMatrix4.CreateRotationX(rot.X) * OtkMatrix4.CreateRotationY(rot.Y) * OtkMatrix4.CreateRotationZ(rot.Z) *
                       OtkMatrix4.CreateTranslation(pos);
            }

            return OtkMatrix4.Identity;
        }

        #endregion


        #region metodos para o GL

        private OtkVector3 GetScale(ushort ID)
        {
            if (!Globals.RenderEtcmodelUsingScale)
            {
                return OtkVector3.One;
            }
            return new OtkVector3(ReturnScaleX(ID), ReturnScaleY(ID), ReturnScaleZ(ID)); // O JOGO NÃO RECONHECEU A ESCALA
        }


        private OtkVector3 GetPosition(ushort ID)
        {
            return new OtkVector3(ReturnPositionX(ID) / 100f, ReturnPositionY(ID) / 100f, ReturnPositionZ(ID) / 100f);
        }

        private OtkMatrix4 GetAngle(ushort ID)
        {
            //ordem correta: XYZ
            return OtkMatrix4.CreateRotationX(ReturnAngleX(ID)) * OtkMatrix4.CreateRotationY(ReturnAngleY(ID)) * OtkMatrix4.CreateRotationZ(ReturnAngleZ(ID)); // OK
        }


        #endregion


        #region ETS_ID_List 
        public void CreateNewETS_ID_List()
        {
            ETS_ID_List.Clear();
            foreach (var lineID in Lines.Keys)
            {
                if (!ETS_ID_List.ContainsKey(Adv_Return_ETS_ID(lineID)))
                {
                    var List = new List<ushort>();
                    List.Add(lineID);
                    ETS_ID_List.Add(Adv_Return_ETS_ID(lineID), List);
                }
                else
                {
                    ETS_ID_List[Adv_Return_ETS_ID(lineID)].Add(lineID);
                }
            }
        }

        private void UpdateETS_ID_List(ushort LineID, ushort OldETS_ID, ushort NewETS_ID)
        {
            if (ETS_ID_List.ContainsKey(OldETS_ID) && ETS_ID_List[OldETS_ID].Contains(LineID))
            {
                ETS_ID_List[OldETS_ID].Remove(LineID);
                if (ETS_ID_List[OldETS_ID].Count == 0)
                {
                    ETS_ID_List.Remove(OldETS_ID);
                }
            }
            if (!ETS_ID_List.ContainsKey(NewETS_ID))
            {
                var List = new List<ushort>();
                List.Add(LineID);
                ETS_ID_List.Add(NewETS_ID, List);
            }
            else
            {
                ETS_ID_List[NewETS_ID].Add(LineID);
            }

        }

        private void RemoveETS_ID_List(ushort LineID, ushort OldETS_ID)
        {
            if (ETS_ID_List.ContainsKey(OldETS_ID) && ETS_ID_List[OldETS_ID].Contains(LineID))
            {
                ETS_ID_List[OldETS_ID].Remove(LineID);
                if (ETS_ID_List[OldETS_ID].Count == 0)
                {
                    ETS_ID_List.Remove(OldETS_ID);
                }
            }

        }

        private void AddNewETS_ID_List(ushort LineID, ushort NewETS_ID)
        {
            if (!ETS_ID_List.ContainsKey(NewETS_ID))
            {
                var List = new List<ushort>();
                List.Add(LineID);
                ETS_ID_List.Add(NewETS_ID, List);
            }
            else
            {
                ETS_ID_List[NewETS_ID].Add(LineID);
            }

        }

        #endregion


        #region AdvancedProps

        private int Adv_ReturnLineHasFillMe(ushort ID, Span<byte> fillMe)
        {
            return Lines[ID].Z__ReturnLineHasFillMe(fillMe);
        }

        private int Adv_ReturnLine_AnyOffset(ushort ID, int offsetStart, Span<byte> destinationToGet) 
        {
            return Lines[ID].Z__ReturnLine_AnyOffset(offsetStart, destinationToGet);
        }

        private void Adv_SetLine(ushort ID, ReadOnlySpan<byte> value)
        {
            Adv_SetLine_AnyOffset(ID, 0, value);
        }

        private int Adv_SetLine_AnyOffset(ushort ID, int offsetStart, ReadOnlySpan<byte> value) 
        {
            ushort OldEtsID = Adv_Return_ETS_ID(ID);

            var ret = Lines[ID].Z__SetLine_AnyOffset(offsetStart, value);

            UpdateETS_ID_List(ID, OldEtsID, Adv_Return_ETS_ID(ID));

            return ret;
        }

        private ushort Adv_Return_ETS_ID(ushort ID)
        {
            if (GetRe4Version == IsRe4Version3.V2007PS2)
            {
                return Lines[ID].Value.ETS_PS2.First.ETS_ID.GetValue(GetEndianness);
            }
            else
            {
                return Lines[ID].Value.ETS_UHD.First.ETS_ID.GetValue(GetEndianness);
            }
        }

        private void Adv_Set_ETS_ID(ushort ID, ushort value)
        {
            ushort OldEtsID = Adv_Return_ETS_ID(ID);

            if (GetRe4Version == IsRe4Version3.V2007PS2)
            {
                Lines[ID].Value.ETS_PS2.First.ETS_ID.SetValue(value, GetEndianness);
            }
            else
            {
                Lines[ID].Value.ETS_UHD.First.ETS_ID.SetValue(value, GetEndianness);
            }

            UpdateETS_ID_List(ID, OldEtsID, value);
        }

        #endregion


        #region metodos das propriedades / used for MethodsForGL / MoveMethods


        private ushort ReturnEtcModelID(ushort ID)
        {
            if (GetRe4Version == IsRe4Version3.V2007PS2)
            {
                return Lines[ID].Value.ETS_PS2.First.EtcModel_ID.GetValue(GetEndianness);
            }
            else
            {
                return Lines[ID].Value.ETS_UHD.First.EtcModel_ID.GetValue(GetEndianness);
            }
        }

        private float ReturnScaleX(ushort ID)
        {
            if (GetRe4Version == IsRe4Version3.V2007PS2)
            {
                return Lines[ID].Value.ETS_PS2.ETCM_Unused_Scale.ETCM_Unused_Scale_X.GetFloat(GetEndianness);
            }
            else
            {
                return Lines[ID].Value.ETS_UHD.ETCM_Unused_Scale.ETCM_Unused_Scale_X.GetFloat(GetEndianness);
            }
        }

        private float ReturnScaleY(ushort ID)
        {
            if (GetRe4Version == IsRe4Version3.V2007PS2)
            {
                return Lines[ID].Value.ETS_PS2.ETCM_Unused_Scale.ETCM_Unused_Scale_Y.GetFloat(GetEndianness);
            }
            else
            {
                return Lines[ID].Value.ETS_UHD.ETCM_Unused_Scale.ETCM_Unused_Scale_Y.GetFloat(GetEndianness);
            }
        }

        private float ReturnScaleZ(ushort ID)
        {
            if (GetRe4Version == IsRe4Version3.V2007PS2)
            {
                return Lines[ID].Value.ETS_PS2.ETCM_Unused_Scale.ETCM_Unused_Scale_Z.GetFloat(GetEndianness);
            }
            else
            {
                return Lines[ID].Value.ETS_UHD.ETCM_Unused_Scale.ETCM_Unused_Scale_Z.GetFloat(GetEndianness);
            }
        }

        private float ReturnAngleX(ushort ID)
        {
            return Lines[ID].Value.AngleForAll.ETCM_Angle_X.GetFloat(GetEndianness);
        }

        private float ReturnAngleY(ushort ID)
        {
            return Lines[ID].Value.AngleForAll.ETCM_Angle_Y.GetFloat(GetEndianness);
        }

        private float ReturnAngleZ(ushort ID)
        {
            return Lines[ID].Value.AngleForAll.ETCM_Angle_Z.GetFloat(GetEndianness);
        }

        private float ReturnPositionX(ushort ID)
        {
            if (GetRe4Version == IsRe4Version3.V2007PS2)
            {
                return Lines[ID].Value.ETS_PS2.ObjectPosition.Object_Position_X.GetFloat(GetEndianness);
            }
            else
            {
                return Lines[ID].Value.ETS_UHD.ObjectPosition.Object_Position_X.GetFloat(GetEndianness);
            }
        }

        private float ReturnPositionY(ushort ID)
        {
            if (GetRe4Version == IsRe4Version3.V2007PS2)
            {
                return Lines[ID].Value.ETS_PS2.ObjectPosition.Object_Position_Y.GetFloat(GetEndianness);
            }
            else
            {
                return Lines[ID].Value.ETS_UHD.ObjectPosition.Object_Position_Y.GetFloat(GetEndianness);
            }
        }

        private float ReturnPositionZ(ushort ID)
        {
            if (GetRe4Version == IsRe4Version3.V2007PS2)
            {
                return Lines[ID].Value.ETS_PS2.ObjectPosition.Object_Position_Z.GetFloat(GetEndianness);
            }
            else
            {
                return Lines[ID].Value.ETS_UHD.ObjectPosition.Object_Position_Z.GetFloat(GetEndianness);
            }
        }

        // sets

        private void SetScaleX(ushort ID, float value)
        {
            if (GetRe4Version == IsRe4Version3.V2007PS2)
            {
                Lines[ID].Value.ETS_PS2.ETCM_Unused_Scale.ETCM_Unused_Scale_X.SetFloat(value, GetEndianness);
            }
            else
            {
                Lines[ID].Value.ETS_UHD.ETCM_Unused_Scale.ETCM_Unused_Scale_X.SetFloat(value, GetEndianness);
            }
        }

        private void SetScaleY(ushort ID, float value)
        {
            if (GetRe4Version == IsRe4Version3.V2007PS2)
            {
                Lines[ID].Value.ETS_PS2.ETCM_Unused_Scale.ETCM_Unused_Scale_Y.SetFloat(value, GetEndianness);
            }
            else
            {
                Lines[ID].Value.ETS_UHD.ETCM_Unused_Scale.ETCM_Unused_Scale_Y.SetFloat(value, GetEndianness);
            }
        }

        private void SetScaleZ(ushort ID, float value)
        {
            if (GetRe4Version == IsRe4Version3.V2007PS2)
            {
                Lines[ID].Value.ETS_PS2.ETCM_Unused_Scale.ETCM_Unused_Scale_Z.SetFloat(value, GetEndianness);
            }
            else
            {
                Lines[ID].Value.ETS_UHD.ETCM_Unused_Scale.ETCM_Unused_Scale_Z.SetFloat(value, GetEndianness);
            }
        }

        private void SetAngleX(ushort ID, float value)
        {
            Lines[ID].Value.AngleForAll.ETCM_Angle_X.SetFloat(value, GetEndianness);
        }

        private void SetAngleY(ushort ID, float value)
        {
            Lines[ID].Value.AngleForAll.ETCM_Angle_Y.SetFloat(value, GetEndianness);
        }

        private void SetAngleZ(ushort ID, float value)
        {
            Lines[ID].Value.AngleForAll.ETCM_Angle_Z.SetFloat(value, GetEndianness);
        }

        private void SetPositionX(ushort ID, float value)
        {
            if (GetRe4Version == IsRe4Version3.V2007PS2)
            {
                Lines[ID].Value.ETS_PS2.ObjectPosition.Object_Position_X.SetFloat(value, GetEndianness);
            }
            else
            {
                Lines[ID].Value.ETS_UHD.ObjectPosition.Object_Position_X.SetFloat(value, GetEndianness);
            }
        }

        private void SetPositionY(ushort ID, float value)
        {
            if (GetRe4Version == IsRe4Version3.V2007PS2)
            {
                Lines[ID].Value.ETS_PS2.ObjectPosition.Object_Position_Y.SetFloat(value, GetEndianness);
            }
            else
            {
                Lines[ID].Value.ETS_UHD.ObjectPosition.Object_Position_Y.SetFloat(value, GetEndianness);
            }
        }

        private void SetPositionZ(ushort ID, float value)
        {
            if (GetRe4Version == IsRe4Version3.V2007PS2)
            {
                Lines[ID].Value.ETS_PS2.ObjectPosition.Object_Position_Z.SetFloat(value, GetEndianness);
            }
            else
            {
                Lines[ID].Value.ETS_UHD.ObjectPosition.Object_Position_Z.SetFloat(value, GetEndianness);
            }
        }

        #endregion



        public IsDataContent GetPropDataSource(ushort LineID)
        {
            return new My_ETS_DataContent((text) => DefineNodeText(LineID, text), Lines[LineID], AdvancedProps);
        }
    }



    public sealed unsafe class My_ETS_LineEntry : Box<My_ETS_LineStruct>, IZ__Line
    {
        public ushort InternalLineID { get; }

        public IsRe4Version3 GetRe4Version3 { get; }

        public Endianness GetEndianness { get; }

        public unsafe My_ETS_LineEntry(ushort InternalLineID, IsRe4Version3 Re4Version, Endianness Endianness, ReadOnlySpan<byte> init)
        {
            this.InternalLineID = InternalLineID;
            GetRe4Version3 = Re4Version;
            GetEndianness = Endianness;
            Z__SetLine_AnyOffset(0, init);
        }

        #region full line

        public ReadOnlySpan<byte> AsSpan()
        {
            return MemoryMarshal.CreateReadOnlySpan(ref Unsafe.AsRef(in Value.FullArray[0]), GetMaxLineLength());
        }

        private int GetMaxLineLength() 
        {
           return GetRe4Version3 == IsRe4Version3.V2007PS2 
                ? ZFileConsts.LineArrayLength_ETS_PS2 
                : ZFileConsts.LineArrayLength_ETS_UHD;
        }

        public int Z__ReturnLineHasFillMe(Span<byte> fillMe)
        {
            int max = GetMaxLineLength();
            for (int i = 0; i < max && i < fillMe.Length; i++)
            {
                fillMe[i] = Value.FullArray[i];
            }
            return max;
        }

        public byte[] Z__ReturnLineClone()
        {
            int max = GetMaxLineLength();
            byte[] arr = new byte[max];
            for (int i = 0; i < max; i++)
            {
                arr[i] = Value.FullArray[i];
            }
            return arr;
        }

        public int Z__ReturnLine_AnyOffset(int offsetStart, Span<byte> fillMeToGet)
        {
            int max = GetMaxLineLength();
            int counter = 0;
            for (int i = offsetStart, j = 0; i < max && i < offsetStart + fillMeToGet.Length; i++, j++)
            {
                fillMeToGet[j] = Value.FullArray[i];
                counter++;
            }
            return counter;
        }

        public int Z__SetLine_AnyOffset(int offsetStart, ReadOnlySpan<byte> contentToSet)
        {
            int max = GetMaxLineLength();
            int counter = 0;
            for (int i = offsetStart, j = 0; i < offsetStart + contentToSet.Length && i < max; i++, j++)
            {
                Value.FullArray[i] = contentToSet[j];
                counter++;
            }
            return counter;
        }

        #endregion

    }

    public class AdvancedProps_ETS : Abstract_AdvancedProps
    {
        public Func<ushort, ushort> Adv_Return_ETS_ID;
        public Action<ushort, ushort> Adv_Set_ETS_ID;
    }
}
