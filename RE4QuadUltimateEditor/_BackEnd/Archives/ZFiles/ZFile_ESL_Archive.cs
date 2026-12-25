using AProperty.ZDatasets;
using Archives.AProject;
using Archives.Others;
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
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Archives.ZFiles
{
    /// <summary>
    /// Classe que representa o arquivo ESL (Inimigos);
    /// </summary>
    public sealed class ZFile_ESL_Archive
    {
        /// <summary>
        /// Especifica se é Big Endian ou Little Endian;
        /// </summary>
        public Endianness GetEndianness { get; }

        /// <summary>
        /// <para>aqui contem o conteudo de todos os inimigos do arquivo;</para>
        /// <para>id da linha, sequencia de 32 bytes (para ambas as versões);</para>
        /// </summary>
        public Dictionary<ushort, My_ESL_LineEntry> Lines { get; }

        /// <summary>
        /// aqui contem o resto do arquivo, a parte não usada
        /// </summary>
        public byte[] EndFile;

        public ZFile_ESL_Archive(Endianness endianness) 
        {
            GetEndianness = endianness;
            Lines = [];
            EndFile = [];

            DisplayMethods = new NodeDisplayMethods
            {
                DefineNodeText = DefineNodeText,
                DefineFakeNodeText = DefineFakeNodeText,
                GetNodeColor = GetNodeColor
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

            MethodsForGL = new My_ESL_MethodsForGL
            {
                GetEnemyModelID = ReturnEnemyID,
                GetPosition = GetPosition,
                GetRotation = GetRotation,
                GetEnemyRoom = ReturnRoomID,
                GetEnableState = ReturnOffset0x00Enable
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

        /// <summary>
        /// Classe com os metodos para o GL
        /// </summary>
        public My_ESL_MethodsForGL MethodsForGL { get; }

        // metodos:

        #region metodos para os Nodes Display

        // texto do treeNode
        private void DefineNodeText(ushort ID, Utf8ToWrite text) 
        {
            if (Globals.TreeNodeInHierarchy && Globals.TreeNodeRenderHexValues && Lines.ContainsKey(ID))
            {
                text.WriteText("["u8).WriteHexX2(ID).WriteText("] "u8).WriteBytesHexWithUnderline(Lines[ID].AsSpan());
            }
            else if (Lines.ContainsKey(ID))
            {
                byte enable = ReturnOffset0x00Enable(ID);

                text.WriteText("["u8).WriteHexX2(ID).WriteText("] R"u8).WriteHexX3(ReturnRoomID(ID)).WriteText(" | 0x"u8).WriteHex(enable).WriteText(": "u8);

                if (enable == 0)
                {
                    text.WriteText(LangText.ListBox_Enemy_Off);
                }
                else if (enable == 1)
                {
                    text.WriteText(LangText.ListBox_Enemy_On);
                }
                else
                {
                    text.WriteText(LangText.ListBox_Enemy_Unk);
                }

                ushort enemyID = ReturnEnemyID(ID);
                ushort EnemyFF = (ushort)((enemyID & 0xFF00) + 0xFF);

                text.WriteText(" | 0x"u8).WriteHex(enemyID).WriteText(": "u8);

                if (DataBase.Naming_EnemiesIDs.Dic.ContainsKey(enemyID) && (enemyID & 0xFF) != 0xFF)
                {
                    text.WriteText(DataBase.Naming_EnemiesIDs.Dic[enemyID].ShortName);
                }
                else if (DataBase.Naming_EnemiesIDs.Dic.ContainsKey(EnemyFF) && EnemyFF != 0xFFFF)
                {
                    text.WriteText(DataBase.Naming_EnemiesIDs.Dic[EnemyFF].ShortName);
                }
                else
                {
                    text.WriteText(LangText.ListBox_Unknown_Enemy);
                }

                text.WriteText(" (LIFE: "u8).WriteDec(Lines[ID].Value.ESL_LIFE__HX08.GetValue(GetEndianness)).WriteText(")"u8);

                if (SceneManager.SelectedProject?.MySpecial?.Extras?.HasAssociatedSpecialEventObj(RefInteractionType.Enemy, ID) ?? false)
                {
                    text.WriteText("   Associated = "u8);
                    SceneManager.SelectedProject?.MySpecial?.Extras?.AssociatedSpecialEventObjName(RefInteractionType.Enemy, ID, text);
                }

                text.WriteText("   ["u8).WriteBytesHexWithUnderline(Lines[ID].AsSpan()).WriteText("]"u8);
            }
            else
            {
                text.WriteText("ESL Error Internal Line ID "u8).WriteDec(ID);
            }

        }

        private void DefineFakeNodeText(ushort ID, Utf8ToWrite text)
        {
            // aqui sempre é uma linha
        }

        private SysVector4 GetNodeColor(ushort ID)
        {
            if (!Globals.RenderEnemyESL)
            {
                return MyStyle.NodeColorHided;
            }
            else if (!Globals.RenderDisabledEnemy && Lines.ContainsKey(ID) && ReturnOffset0x00Enable(ID) == 00)
            {
                return MyStyle.NodeColorHided;
            }
            if (!Globals.RenderDontShowOnlyDefinedRoom && Lines.ContainsKey(ID) && ReturnRoomID(ID) != Globals.RenderEnemyFromDefinedRoom)
            {
                return MyStyle.NodeColorHided;
            }
            return MyStyle.NodeColorEntry;
        }

        #endregion



        #region metodos para os MoveMethods
        private OtkVector3 GetObjPostion_ToCamera(ushort ID, SubObjType SubObj)
        {
            return GetPosition(ID);
        }

        private float GetObjAngleY_ToCamera(ushort ID, SubObjType SubObj)
        {
            return Utils.EnemyAngleToRad(ReturnRotationY(ID));
        }

        private (MoveCombo combo, MoveCapacity capacity) ReturnMoveCapacity(ushort ID, SelectedSubObjType selecteds)
        {
            return (MoveCombo.Node_ESL_Enemy, MoveCapacity.__HasPosition | MoveCapacity.__HasAngleAll | MoveCapacity.__It_is_a_OBJ_Type);
        }

        private OtkVector3 ReturnVector3ToMove(ushort ID, WhatToMove move, SubObjToEdit subObj)
        {
            if (move == WhatToMove.POSITION && subObj == SubObjToEdit.MAIN_OBJ)
            {
                return new OtkVector3(ReturnPositionX(ID) / 10f, ReturnPositionY(ID) / 10f, ReturnPositionZ(ID) / 10f);
            }
            else if (move == WhatToMove.ANGLE && subObj == SubObjToEdit.MAIN_OBJ)
            {
                return new OtkVector3(Utils.EnemyAngleToRad(ReturnRotationX(ID)), Utils.EnemyAngleToRad(ReturnRotationY(ID)), Utils.EnemyAngleToRad(ReturnRotationZ(ID)));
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
                    X = ReturnPositionX(ID) + float.Floor(value.X * 10f);
                    Y = ReturnPositionY(ID) + float.Floor(value.Y * 10f);
                    Z = ReturnPositionZ(ID) + float.Floor(value.Z * 10f);
                }
                else
                {
                    X = value.X * 10f;
                    Y = value.Y * 10f;
                    Z = value.Z * 10f;
                }
              
                if (X > short.MaxValue) { X = short.MaxValue; }
                if (X < short.MinValue) { X = short.MinValue; }
                if (Y > short.MaxValue) { Y = short.MaxValue; }
                if (Y < short.MinValue) { Y = short.MinValue; }
                if (Z > short.MaxValue) { Z = short.MaxValue; }
                if (Z < short.MinValue) { Z = short.MinValue; }
                short sX = (short)X;
                short sY = (short)Y;
                short sZ = (short)Z;
                SetPositionX(ID, sX);
                SetPositionY(ID, sY);
                SetPositionZ(ID, sZ);
            }
            else if (move == WhatToMove.ANGLE && subObj == SelectedSubObjType.MAIN_OBJ)
            {
                float angleX;
                float angleY;
                float angleZ;

                if (IsRelative)
                {
                    angleX = Utils.EnemyAngleToRad(ReturnRotationX(ID)) + value.X;
                    angleY = Utils.EnemyAngleToRad(ReturnRotationY(ID)) + value.Y;
                    angleZ = Utils.EnemyAngleToRad(ReturnRotationZ(ID)) + value.Z;
                }
                else 
                {
                    angleX = value.X;
                    angleY = value.Y;
                    angleZ = value.Z;
                }

                short rX = Utils.RadToEnemyAngle(Utils.RadAngle1Scale(angleX));
                short rY = Utils.RadToEnemyAngle(Utils.RadAngle1Scale(angleY));
                short rZ = Utils.RadToEnemyAngle(Utils.RadAngle1Scale(angleZ));
                SetRotationX(ID, rX);
                SetRotationY(ID, rY);
                SetRotationZ(ID, rZ);
            }
        }

        private OtkMatrix4 ReturnMatrix4ToGizmo(ushort ID, SubObjToEdit subObj)
        {
            if (subObj == SubObjToEdit.MAIN_OBJ)
            {
                return OtkMatrix4.CreateRotationX(Utils.EnemyAngleToRad(ReturnRotationX(ID)))
                     * OtkMatrix4.CreateRotationY(Utils.EnemyAngleToRad(ReturnRotationY(ID)))
                     * OtkMatrix4.CreateRotationZ(Utils.EnemyAngleToRad(ReturnRotationZ(ID)))
                     * OtkMatrix4.CreateTranslation(new OtkVector3(ReturnPositionX(ID) / 10f, ReturnPositionY(ID) / 10f, ReturnPositionZ(ID) / 10f));
            }

            return OtkMatrix4.Identity;
        }

        #endregion


        #region metodos das propriedades
        private byte ReturnOffset0x00Enable(ushort ID)
        {
            return Lines[ID].Value.ESL_ENABLE_APPEAR_HX00;
        }
        private ushort ReturnEnemyID(ushort ID)
        {
            return Lines[ID].Value.ESL_ENEMY_ID__HX01.GetValue();
        }

        private short ReturnPositionX(ushort ID)
        {
            return Lines[ID].Value.ESL_Position_X.GetValue(GetEndianness);
        }
        private void SetPositionX(ushort ID, short value)
        {
            Lines[ID].Value.ESL_Position_X.SetValue(value, GetEndianness);
        }

        private short ReturnPositionY(ushort ID)
        {
            return Lines[ID].Value.ESL_Position_Y.GetValue(GetEndianness);
        }
        private void SetPositionY(ushort ID, short value)
        {
            Lines[ID].Value.ESL_Position_Y.SetValue(value, GetEndianness);
        }


        private short ReturnPositionZ(ushort ID)
        {
            return Lines[ID].Value.ESL_Position_Z.GetValue(GetEndianness);
        }
        private void SetPositionZ(ushort ID, short value)
        {
            Lines[ID].Value.ESL_Position_Z.SetValue(value, GetEndianness);
        }


        private short ReturnRotationX(ushort ID)
        {
            return Lines[ID].Value.ESL_Rotation_X.GetValue(GetEndianness);
        }
        private void SetRotationX(ushort ID, short value)
        {
            Lines[ID].Value.ESL_Rotation_X.SetValue(value, GetEndianness);
        }

        private short ReturnRotationY(ushort ID)
        {
            return Lines[ID].Value.ESL_Rotation_Y.GetValue(GetEndianness);
        }
        private void SetRotationY(ushort ID, short value)
        {
            Lines[ID].Value.ESL_Rotation_Y.SetValue(value, GetEndianness);
        }

        private short ReturnRotationZ(ushort ID)
        {
            return Lines[ID].Value.ESL_Rotation_Z.GetValue(GetEndianness);
        }
        private void SetRotationZ(ushort ID, short value)
        {
            Lines[ID].Value.ESL_Rotation_Z.SetValue(value, GetEndianness);
        }

        private ushort ReturnRoomID(ushort ID)
        {
            return Lines[ID].Value.ESL_ROOM_ID__HX18.GetValue(GetEndianness);
        }

        #endregion


        #region metodos para o GL

        OtkVector3 GetPosition(ushort ID)
        {
            return new OtkVector3(ReturnPositionX(ID) / 10f, ReturnPositionY(ID) / 10f, ReturnPositionZ(ID) / 10f);
        }

        OtkMatrix4 GetRotation(ushort ID)
        {
            //ordem correta: XYZ
            return OtkMatrix4.CreateRotationX(Utils.EnemyAngleToRad(ReturnRotationX(ID))) * OtkMatrix4.CreateRotationY(Utils.EnemyAngleToRad(ReturnRotationY(ID))) * OtkMatrix4.CreateRotationZ(Utils.EnemyAngleToRad(ReturnRotationZ(ID)));
        }

        #endregion

        public IsDataContent GetPropDataSource(ushort LineID)
        {
            return new My_ESL_Data_Content((text) => DefineNodeText(LineID, text), Lines[LineID]);
        }

    }

    public sealed unsafe class My_ESL_LineEntry : Box<My_ESL_LineStruct>
    {
        public ushort InternalLineID { get; }

        public Endianness GetEndianness { get; }

        public unsafe My_ESL_LineEntry(ushort InternalLineID, Endianness Endianness, ReadOnlySpan<byte> init)
        {
            this.InternalLineID = InternalLineID;
            GetEndianness = Endianness;
            SetLine(init);
        }

        public  ReadOnlySpan<byte> AsSpan()
        {
            return MemoryMarshal.CreateReadOnlySpan(ref Unsafe.AsRef(in Value.FullArray[0]), ZFileConsts.LineArrayLength_ESL);
        }

        public int ReturnLineHasFillMe(Span<byte> fillMe)
        {
            for (int i = 0; i < ZFileConsts.LineArrayLength_ESL && i < fillMe.Length; i++)
            {
                fillMe[i] = Value.FullArray[i];
            }
            return ZFileConsts.LineArrayLength_ESL;
        }

        public byte[] ReturnLineClone()
        {
            byte[] arr = new byte[ZFileConsts.LineArrayLength_ESL];
            for (int i = 0; i < ZFileConsts.LineArrayLength_ESL; i++)
            {
                arr[i] = Value.FullArray[i];
            }
            return arr;
        }

        public void SetLine(ReadOnlySpan<byte> contentToSet)
        {
            SetLine_AnyOffset(0, contentToSet);
        }
           
        public int SetLine_AnyOffset(int offsetStart, ReadOnlySpan<byte> contentToSet)
        {
            int counter = 0;
            for (int i = offsetStart, j = 0; i < offsetStart + contentToSet.Length && i < ZFileConsts.LineArrayLength_ESL; i++, j++)
            {
                Value.FullArray[i] = contentToSet[j];
                counter++;
            }
            return counter;
        }

        public int ReturnLine_AnyOffset(int offsetStart, Span<byte> fillMeToGet) 
        {
            int counter = 0;
            for (int i = offsetStart, j = 0; i < offsetStart + fillMeToGet.Length && i < ZFileConsts.LineArrayLength_ESL; i++, j++)
            {
                fillMeToGet[j] = Value.FullArray[i];
                counter++;
            }
            return counter;
        }
    }

}
