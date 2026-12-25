using AProperty.ZDatasets;
using Archives.Others;
using Archives.ZFiles.common;
using Archives.ZMethods;
using Archives.ZMethodsForGL;
using Archives.ZStructs;
using GuiControl;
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
    /// Classe que representa o arquivo EMI (Interaction Point);
    /// </summary>
    public class ZFile_EMI_Archive
    {
        /// <summary>
        /// De qual versão do re4 que é o arquivo;
        /// </summary>
        public IsRe4Version3 GetRe4Version { get; }

        /// <summary>
        /// Especifica se é Big Endian ou Little Endian;
        /// </summary>
        public Endianness GetEndianness { get; }

        /// <summary>
        /// <para>aqui contem o começo do arquivo, 16 bytes para 2007PS2 e 8 bytes para UHD;</para>
        /// <para>offset 0x00 uint value usado para a quantidade de "linhas"</para>
        /// </summary>
        public byte[] StartFile;
        /// <summary>
        /// <para>aqui contem o conteudo de todos as entrys do arquivo;</para>
        /// <para>id da linha, sequencia de 64 bytes (.EMI) para re4 2007ps2;</para>
        /// <para>id da linha, sequencia de 64 bytes (.EMI) para re4 uhd;</para>
        /// </summary>
        public Dictionary<ushort, My_EMI_LineEntry> Lines { get; }

        /// <summary>
        /// Id para ser usado para adicionar novas linhas;
        /// </summary>
        public ushort IdForNewLine = 0;

        public ZFile_EMI_Archive(IsRe4Version3 version, Endianness endianness)
        {
            GetRe4Version = version;
            GetEndianness = endianness;
            StartFile = []; // nota 2007Ps2 é 16 bytes e UHD é 8 bytes
            Lines = [];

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

            MethodsForGL = new My_EMI_MethodsForGL
            {
                GetPosition = GetPosition,
                GetAngle = GetAngle
            };

            AdvancedProps = new AdvancedProps_EMI();
            _ = new Set_Base_AdvancedProps<My_EMI_LineEntry>((ushort ID) => Lines[ID], AdvancedProps);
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
        public My_EMI_MethodsForGL MethodsForGL { get; }

        /// <summary>
        /// Classe com os metodos responsaveis para adicinar e remover linhas/lines
        /// </summary>
        public NodeChangeAmountMethods ChangeAmountMethods { get; }

        /// <summary>
        /// metodo para as propriedades avançadas
        /// </summary>
        public AdvancedProps_EMI AdvancedProps { get; }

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
                if (GetRe4Version == IsRe4Version3.V2007PS2)
                {
                    text.WriteText("EMI ["u8)
                       .WriteHex(Lines[ID].Value.EMI_PS2.EMI_part1.EMI_WorkType)
                       .WriteText("][")
                       .WriteHex(Lines[ID].Value.EMI_PS2.EMI_part1.EMI_Work0)
                       .WriteText("][")
                       .WriteHex(Lines[ID].Value.EMI_PS2.EMI_part1.EMI_Work1)
                       .WriteText("][")
                       .WriteHex(Lines[ID].Value.EMI_PS2.EMI_part1.EMI_Work2)
                       .WriteText("] (")
                       .WriteIntegerDec(Lines[ID].Value.EMI_PS2.EMI_AngleY.GetFloat(GetEndianness))
                       .WriteText(")  {InID: "u8).WriteDec(ID).WriteText("}"u8);
                }
                else
                {
                    text.WriteText("EMI ["u8)
                        .WriteHex(Lines[ID].Value.EMI_UHD.EMI_part1.EMI_WorkType)
                        .WriteText("][")
                        .WriteHex(Lines[ID].Value.EMI_UHD.EMI_part1.EMI_Work0)
                        .WriteText("][")
                        .WriteHex(Lines[ID].Value.EMI_UHD.EMI_part1.EMI_Work1)
                        .WriteText("][")
                        .WriteHex(Lines[ID].Value.EMI_UHD.EMI_part1.EMI_Work2)
                        .WriteText("] (")
                        .WriteIntegerDec(Lines[ID].Value.EMI_UHD.EMI_AngleY.GetFloat(GetEndianness))
                        .WriteText(")  {InID: "u8).WriteDec(ID).WriteText("}"u8);
                }
            }
            else
            {
                text.WriteText("EMI Error Internal Line ID "u8).WriteDec(ID);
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
            if (!Globals.RenderFileEMI)
            {
                return MyStyle.NodeColorHided;
            }
            return MyStyle.NodeColorEntry;
        }

        private ushort AddNewLineID(byte initType)
        {
            ushort newID = Utils.GetNewIdForNewLine(ref IdForNewLine, () => Lines);

            byte[] content = new byte[64];

            if (GetRe4Version == IsRe4Version3.V2007PS2)
            {
                content[0x0E] = 0x80;
                content[0x0F] = 0x3F;
            }

            Lines.Add(newID, new My_EMI_LineEntry(newID, GetRe4Version, GetEndianness, content));
            return newID;
        }

        private void RemoveLineID(ushort ID)
        {
            Lines.Remove(ID);
        }

        #endregion

        #region angleY

        private float ReturnAngleY(ushort ID)
        {
            if (GetRe4Version == IsRe4Version3.V2007PS2)
            {
                return Lines[ID].Value.EMI_PS2.EMI_AngleY.GetFloat(GetEndianness);
            }
            else 
            {
                return Lines[ID].Value.EMI_UHD.EMI_AngleY.GetFloat(GetEndianness);
            }
        }

        private void SetAngleY(ushort ID, float value)
        {
            if (GetRe4Version == IsRe4Version3.V2007PS2)
            {
                Lines[ID].Value.EMI_PS2.EMI_AngleY.SetFloat(value, GetEndianness);
            }
            else
            {
                Lines[ID].Value.EMI_UHD.EMI_AngleY.SetFloat(value, GetEndianness);
            }
        }


        #endregion


        #region metodos para o GL

        private OtkVector3 GetPosition(ushort ID)
        {
            if (GetRe4Version == IsRe4Version3.V2007PS2)
            {
                return new OtkVector3(
                    Lines[ID].Value.EMI_PS2.EMI_Position.Object_Position_X.GetFloat(GetEndianness) / 100f,
                    Lines[ID].Value.EMI_PS2.EMI_Position.Object_Position_Y.GetFloat(GetEndianness) / 100f,
                    Lines[ID].Value.EMI_PS2.EMI_Position.Object_Position_Z.GetFloat(GetEndianness) / 100f);
            }
            else 
            {
                return new OtkVector3(
                    Lines[ID].Value.EMI_UHD.EMI_Position.Object_Position_X.GetFloat(GetEndianness) / 100f,
                    Lines[ID].Value.EMI_UHD.EMI_Position.Object_Position_Y.GetFloat(GetEndianness) / 100f,
                    Lines[ID].Value.EMI_UHD.EMI_Position.Object_Position_Z.GetFloat(GetEndianness) / 100f);
            }
        }

        private OtkMatrix4 GetAngle(ushort ID)
        {
            return OtkMatrix4.CreateRotationY(ReturnAngleY(ID));
        }

        #endregion


        #region metodos move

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
            return (MoveCombo.Node_EMI, MoveCapacity.__HasPosition | MoveCapacity.__HasAngleY | MoveCapacity.__It_is_a_OBJ_Type);
        }

        private OtkVector3 ReturnVector3ToMove(ushort ID, WhatToMove move, SubObjToEdit subObj)
        {
            if (move == WhatToMove.POSITION && subObj == SubObjToEdit.MAIN_OBJ)
            {
                OtkVector3 pos;
                if (GetRe4Version == IsRe4Version3.V2007PS2)
                {
                    pos = new OtkVector3(
                        Lines[ID].Value.EMI_PS2.EMI_Position.Object_Position_X.GetFloat(GetEndianness) / 100f,
                        Lines[ID].Value.EMI_PS2.EMI_Position.Object_Position_Y.GetFloat(GetEndianness) / 100f,
                        Lines[ID].Value.EMI_PS2.EMI_Position.Object_Position_Z.GetFloat(GetEndianness) / 100f);
                }
                else
                {
                    pos = new OtkVector3(
                        Lines[ID].Value.EMI_UHD.EMI_Position.Object_Position_X.GetFloat(GetEndianness) / 100f,
                        Lines[ID].Value.EMI_UHD.EMI_Position.Object_Position_Y.GetFloat(GetEndianness) / 100f,
                        Lines[ID].Value.EMI_UHD.EMI_Position.Object_Position_Z.GetFloat(GetEndianness) / 100f);
                }
                Utils.ToMoveCheckLimits(ref pos);
                return pos;

            }
            else if (move == WhatToMove.ANGLE && subObj == SubObjToEdit.MAIN_OBJ)
            {
                OtkVector3 rot = new OtkVector3(0, ReturnAngleY(ID), 0);
                Utils.ToMoveCheckLimits(ref rot);
                return rot;
            }

            return OtkVector3.Zero;
        }

        private void SetVector3ToMove(ushort ID, WhatToMove move, SelectedSubObjType subObj, bool IsRelative, OtkVector3 value)
        {
            if (move == WhatToMove.POSITION && subObj == SelectedSubObjType.MAIN_OBJ)
            {
                OtkVector3 pos;

                if (IsRelative)
                {
                    if (GetRe4Version == IsRe4Version3.V2007PS2)
                    {
                        pos = new OtkVector3(
                            Lines[ID].Value.EMI_PS2.EMI_Position.Object_Position_X.GetFloat(GetEndianness) + (value.X * 100f),
                            Lines[ID].Value.EMI_PS2.EMI_Position.Object_Position_Y.GetFloat(GetEndianness) + (value.Y * 100f),
                            Lines[ID].Value.EMI_PS2.EMI_Position.Object_Position_Z.GetFloat(GetEndianness) + (value.Z * 100f));
                    }
                    else
                    {
                        pos = new OtkVector3(
                            Lines[ID].Value.EMI_UHD.EMI_Position.Object_Position_X.GetFloat(GetEndianness) + (value.X * 100f),
                            Lines[ID].Value.EMI_UHD.EMI_Position.Object_Position_Y.GetFloat(GetEndianness) + (value.Y * 100f),
                            Lines[ID].Value.EMI_UHD.EMI_Position.Object_Position_Z.GetFloat(GetEndianness) + (value.Z * 100f));
                    }
                }
                else 
                {
                    pos = value * 100f;
                }

                if (GetRe4Version == IsRe4Version3.V2007PS2)
                {
                    Lines[ID].Value.EMI_PS2.EMI_Position.Object_Position_X.SetFloat(pos.X, GetEndianness);
                    Lines[ID].Value.EMI_PS2.EMI_Position.Object_Position_Y.SetFloat(pos.Y, GetEndianness);
                    Lines[ID].Value.EMI_PS2.EMI_Position.Object_Position_Z.SetFloat(pos.Z, GetEndianness);
                }
                else
                {
                    Lines[ID].Value.EMI_UHD.EMI_Position.Object_Position_X.SetFloat(pos.X, GetEndianness);
                    Lines[ID].Value.EMI_UHD.EMI_Position.Object_Position_Y.SetFloat(pos.Y, GetEndianness);
                    Lines[ID].Value.EMI_UHD.EMI_Position.Object_Position_Z.SetFloat(pos.Z, GetEndianness);
                }
            }
            else if (move == WhatToMove.ANGLE && subObj == SelectedSubObjType.MAIN_OBJ)
            {
                if (IsRelative)
                {
                    SetAngleY(ID, ReturnAngleY(ID) + value.Y);
                }
                else 
                {
                    SetAngleY(ID, value.Y);
                }
            }

        }

        private OtkMatrix4 ReturnMatrix4ToGizmo(ushort ID, SubObjToEdit subObj)
        {
            if (subObj == SubObjToEdit.MAIN_OBJ)
            {
                OtkVector3 pos;
                if (GetRe4Version == IsRe4Version3.V2007PS2)
                {
                    pos = new OtkVector3(
                        Lines[ID].Value.EMI_PS2.EMI_Position.Object_Position_X.GetFloat(GetEndianness) / 100f,
                        Lines[ID].Value.EMI_PS2.EMI_Position.Object_Position_Y.GetFloat(GetEndianness) / 100f,
                        Lines[ID].Value.EMI_PS2.EMI_Position.Object_Position_Z.GetFloat(GetEndianness) / 100f);
                }
                else
                {
                    pos = new OtkVector3(
                        Lines[ID].Value.EMI_UHD.EMI_Position.Object_Position_X.GetFloat(GetEndianness) / 100f,
                        Lines[ID].Value.EMI_UHD.EMI_Position.Object_Position_Y.GetFloat(GetEndianness) / 100f,
                        Lines[ID].Value.EMI_UHD.EMI_Position.Object_Position_Z.GetFloat(GetEndianness) / 100f);
                }
                Utils.ToMoveCheckLimits(ref pos);

                return OtkMatrix4.CreateTranslation(pos);
            }

            return OtkMatrix4.Identity;

        }

        #endregion


        public IsDataContent GetPropDataSource(ushort LineID)
        {
            return new My_EMI_DataContent((text) => DefineNodeText(LineID, text), Lines[LineID], AdvancedProps);
        }
    }


    public unsafe class My_EMI_LineEntry : Box<My_EMI_LineStruct>, IZ__Line
    {
        private const int MAX_LINE_LENGTH = ZFileConsts.LineArrayLength_EMI;

        public ushort InternalLineID { get; }

        public IsRe4Version3 GetRe4Version3 { get; }

        public Endianness GetEndianness { get; }

        public unsafe My_EMI_LineEntry(ushort InternalLineID, IsRe4Version3 Re4Version, Endianness Endianness, ReadOnlySpan<byte> init)
        {
            this.InternalLineID = InternalLineID;
            GetRe4Version3 = Re4Version;
            GetEndianness = Endianness;
            Z__SetLine_AnyOffset(0, init);
        }

        #region full line
        public ReadOnlySpan<byte> AsSpan()
        {
            return MemoryMarshal.CreateReadOnlySpan(ref Unsafe.AsRef(in Value.FullArray[0]), MAX_LINE_LENGTH);
        }

        public int Z__ReturnLineHasFillMe(Span<byte> fillMe)
        {
            for (int i = 0; i < MAX_LINE_LENGTH && i < fillMe.Length; i++)
            {
                fillMe[i] = Value.FullArray[i];
            }
            return MAX_LINE_LENGTH;
        }

        public byte[] Z__ReturnLineClone()
        {
            byte[] arr = new byte[MAX_LINE_LENGTH];
            for (int i = 0; i < MAX_LINE_LENGTH; i++)
            {
                arr[i] = Value.FullArray[i];
            }
            return arr;
        }

        public int Z__ReturnLine_AnyOffset(int offsetStart, Span<byte> fillMeToGet)
        {
            int counter = 0;
            for (int i = offsetStart, j = 0; i < MAX_LINE_LENGTH && i < offsetStart + fillMeToGet.Length; i++, j++)
            {
                fillMeToGet[j] = Value.FullArray[i];
                counter++;
            }
            return counter;
        }

        public int Z__SetLine_AnyOffset(int offsetStart, ReadOnlySpan<byte> contentToSet)
        {
            int counter = 0;
            for (int i = offsetStart, j = 0; i < offsetStart + contentToSet.Length && i < MAX_LINE_LENGTH; i++, j++)
            {
                Value.FullArray[i] = contentToSet[j];
                counter++;
            }
            return counter;
        }

        #endregion

    }

    public class AdvancedProps_EMI : Abstract_AdvancedProps { }

}
