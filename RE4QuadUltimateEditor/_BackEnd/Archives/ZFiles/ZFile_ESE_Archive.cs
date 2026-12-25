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
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Archives.ZFiles
{
    /// <summary>
    /// Classe que representa o arquivo ESE (Environment Sound Effect);
    /// </summary>
    public sealed class ZFile_ESE_Archive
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
        /// <para>aqui contem o comeco do arquivo 16 bytes fixos;</para>
        /// <para>offset 0, 1 e 2 formato do arquivo, ascii: ESE;</para>
        /// <para>offset 3 fixo: 0x00;</para>
        /// <para>offset 4 e 5: ESE: 0x0001;</para>
        /// <para>offset 6 e 7: ushort value usado para a quantidade de "linhas";</para>
        /// </summary>
        public byte[] StartFile;
        /// <summary>
        /// <para>aqui contem o conteudo de todos as entrys do arquivo;</para>
        /// <para>id da linha, sequencia de 48 bytes (.ESE) para re4 2007ps2;</para>
        /// <para>id da linha, sequencia de 44 bytes (.ESE) para re4 uhd/big/ps4ns;</para>
        /// </summary>
        public Dictionary<ushort, My_ESE_LineEntry> Lines { get; }


        /// <summary>
        /// Id para ser usado para adicionar novas linhas;
        /// </summary>
        public ushort IdForNewLine = 0;

        public ZFile_ESE_Archive(IsRe4Version3 version, Endianness endianness)
        {
            GetRe4Version = version;
            GetEndianness = endianness;
            StartFile = new byte[16];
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
                GetObjAngleY_ToCamera = NodeMoveMethods.GetObjAngleY_ToCamera_Null,
                ReturnVector3ToMove = ReturnVector3ToMove,
                SetVector3ToMove = SetVector3ToMove,
                ReturnMatrix4ToGizmo = ReturnMatrix4ToGizmo,
                ReturnMoveCapacity = ReturnMoveCapacity,
                ReturnMoveTriggerZone = NodeMoveMethods.ReturnMoveTriggerZone_Null,
                SetMoveTriggerZone = NodeMoveMethods.SetMoveTriggerZone_Null,
                ReturnAllowedSubObjType = NodeMoveMethods.ReturnAllowedSubObjType_ReturnMainOBJ,
            };
            

            MethodsForGL = new My_ESE_MethodsForGL();
            MethodsForGL.GetPosition = GetPosition;

            AdvancedProps = new AdvancedProps_ESE();
            _ = new Set_Base_AdvancedProps<My_ESE_LineEntry>((ushort ID) => Lines[ID], AdvancedProps);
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
        public My_ESE_MethodsForGL MethodsForGL { get; }

        /// <summary>
        /// Classe com os metodos responsaveis para adicinar e remover linhas/lines
        /// </summary>
        public NodeChangeAmountMethods ChangeAmountMethods { get; }

        /// <summary>
        /// metodo para as propriedades avançadas
        /// </summary>
        public AdvancedProps_ESE AdvancedProps { get; }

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
                    text.WriteText("ESE ["u8)
                        .WriteHex(Lines[ID].Value.ESE_PS2.ESE_Part1.ESE_Enable)
                        .WriteText("][")
                        .WriteHex(Lines[ID].Value.ESE_PS2.ESE_Part1.ESE_FirstIndex)
                        .WriteText("][")
                        .WriteHexX2(Lines[ID].Value.ESE_PS2.ESE_Part1.ESE_Flag_If_No_Set_Pos.GetValue(GetEndianness))
                        .WriteText("]  [")
                        .WriteHexX2(Lines[ID].Value.ESE_PS2.ESE_Part2.ESE_Sound_Effect_Block.GetValue(GetEndianness))
                        .WriteText("][")
                        .WriteHexX4(Lines[ID].Value.ESE_PS2.ESE_Part2.ESE_Sound_Effect_Number_ID.GetValue(GetEndianness))
                        .WriteText("](")
                        .WriteDec(Lines[ID].Value.ESE_PS2.ESE_Part2.ESE_Interval.GetValue(GetEndianness))
                        .WriteText(")(")
                        .WriteDec(Lines[ID].Value.ESE_PS2.ESE_Part2.ESE_Delay_Wait_Time.GetValue(GetEndianness))
                        .WriteText(")(")
                        .WriteDec(Lines[ID].Value.ESE_PS2.ESE_Part2.ESE_Call_Number.GetValue(GetEndianness))
                        .WriteText(")(")
                        .WriteDec(Lines[ID].Value.ESE_PS2.ESE_Part2.ESE_Random_Base_Value.GetValue(GetEndianness))
                        .WriteText(")(")
                        .WriteDec(Lines[ID].Value.ESE_PS2.ESE_Part2.ESE_Random_Max_Interval.GetValue(GetEndianness))
                        .WriteText(")  {InID: "u8).WriteDec(ID).WriteText("}"u8);
                }
                else
                {
                    text.WriteText("ESE ["u8)
                        .WriteHex(Lines[ID].Value.ESE_UHD.ESE_Part1.ESE_Enable)
                        .WriteText("][")
                        .WriteHex(Lines[ID].Value.ESE_UHD.ESE_Part1.ESE_FirstIndex)
                        .WriteText("][")
                        .WriteHexX2(Lines[ID].Value.ESE_UHD.ESE_Part1.ESE_Flag_If_No_Set_Pos.GetValue(GetEndianness))
                        .WriteText("]  [")
                        .WriteHexX2(Lines[ID].Value.ESE_UHD.ESE_Part2.ESE_Sound_Effect_Block.GetValue(GetEndianness))
                        .WriteText("][")
                        .WriteHexX4(Lines[ID].Value.ESE_UHD.ESE_Part2.ESE_Sound_Effect_Number_ID.GetValue(GetEndianness))
                        .WriteText("](")
                        .WriteDec(Lines[ID].Value.ESE_UHD.ESE_Part2.ESE_Interval.GetValue(GetEndianness))
                        .WriteText(")(")
                        .WriteDec(Lines[ID].Value.ESE_UHD.ESE_Part2.ESE_Delay_Wait_Time.GetValue(GetEndianness))
                        .WriteText(")(")
                        .WriteDec(Lines[ID].Value.ESE_UHD.ESE_Part2.ESE_Call_Number.GetValue(GetEndianness))
                        .WriteText(")(")
                        .WriteDec(Lines[ID].Value.ESE_UHD.ESE_Part2.ESE_Random_Base_Value.GetValue(GetEndianness))
                        .WriteText(")(")
                        .WriteDec(Lines[ID].Value.ESE_UHD.ESE_Part2.ESE_Random_Max_Interval.GetValue(GetEndianness))
                        .WriteText(")  {InID: "u8).WriteDec(ID).WriteText("}"u8);
                }
            }
            else
            {
                text.WriteText("ESE Error Internal Line ID "u8).WriteDec(ID);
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
            if (!Globals.RenderFileESE)
            {
                return MyStyle.NodeColorHided;
            }
            return MyStyle.NodeColorEntry;
        }

        private class GetFirstIndexList(ZFile_ESE_Archive ese) : IEnumerable<byte>
        {
            public IEnumerator<byte> GetEnumerator()
            {
                if (ese.Lines.Count == 0)
                {
                    yield return 0;
                }
                else if (ese.GetRe4Version == IsRe4Version3.V2007PS2)
                {
                    foreach (var it in ese.Lines)
                    {
                        yield return it.Value.Value.ESE_PS2.ESE_Part1.ESE_FirstIndex;
                    }
                }
                else 
                {
                    foreach (var it in ese.Lines)
                    {
                        yield return it.Value.Value.ESE_UHD.ESE_Part1.ESE_FirstIndex;
                    }
                }
            }

            IEnumerator IEnumerable.GetEnumerator()
            {
                return GetEnumerator();
            }
        }

        private ushort AddNewLineID(byte initType)
        {
            ushort newID = Utils.GetNewIdForNewLine(ref IdForNewLine, () => Lines);

            byte newFirstIndex = new GetFirstIndexList(this).Max();

            if (newFirstIndex != byte.MaxValue)
            {
                newFirstIndex++;
            }

            byte[] content = null;
            if (GetRe4Version == IsRe4Version3.V2007PS2)
            {
                content = new byte[48];

                content[0x10] = 0x03; //fixed 0x03
                content[0x11] = newFirstIndex;

                content[0x0C] = 0x3F;
                content[0x0D] = 0x80;
            }
            else
            {
                content = new byte[44];

                content[0x00] = 0x03; //fixed 0x03
                content[0x01] = newFirstIndex;
            }

            Lines.Add(newID, new My_ESE_LineEntry(newID, GetRe4Version, GetEndianness, content));
            return newID;
        }

        private void RemoveLineID(ushort ID)
        {
            Lines.Remove(ID);
        }

        #endregion

        #region position

        private float ReturnPositionX(ushort ID)
        {
            if (GetRe4Version == IsRe4Version3.V2007PS2)
            {
                return Lines[ID].Value.ESE_PS2.ESE_Position.Object_Position_X.GetFloat(GetEndianness);
            }
            else
            {
                return Lines[ID].Value.ESE_UHD.ESE_Position.Object_Position_X.GetFloat(GetEndianness);
            }
        }

        private float ReturnPositionY(ushort ID)
        {
            if (GetRe4Version == IsRe4Version3.V2007PS2)
            {
                return Lines[ID].Value.ESE_PS2.ESE_Position.Object_Position_Y.GetFloat(GetEndianness);
            }
            else
            {
                return Lines[ID].Value.ESE_UHD.ESE_Position.Object_Position_Y.GetFloat(GetEndianness);
            }
        }

        private float ReturnPositionZ(ushort ID)
        {
            if (GetRe4Version == IsRe4Version3.V2007PS2)
            {
                return Lines[ID].Value.ESE_PS2.ESE_Position.Object_Position_Z.GetFloat(GetEndianness);
            }
            else
            {
                return Lines[ID].Value.ESE_UHD.ESE_Position.Object_Position_Z.GetFloat(GetEndianness);
            }
        }

        private void SetPositionX(ushort ID, float value)
        {
            if (GetRe4Version == IsRe4Version3.V2007PS2)
            {
                Lines[ID].Value.ESE_PS2.ESE_Position.Object_Position_X.SetFloat(value, GetEndianness);
            }
            else
            {
                Lines[ID].Value.ESE_UHD.ESE_Position.Object_Position_X.SetFloat(value, GetEndianness);
            }
        }

        private void SetPositionY(ushort ID, float value)
        {
            if (GetRe4Version == IsRe4Version3.V2007PS2)
            {
                Lines[ID].Value.ESE_PS2.ESE_Position.Object_Position_Y.SetFloat(value, GetEndianness);
            }
            else
            {
                Lines[ID].Value.ESE_UHD.ESE_Position.Object_Position_Y.SetFloat(value, GetEndianness);
            }
        }

        private void SetPositionZ(ushort ID, float value)
        {
            if (GetRe4Version == IsRe4Version3.V2007PS2)
            {
                Lines[ID].Value.ESE_PS2.ESE_Position.Object_Position_Z.SetFloat(value, GetEndianness);
            }
            else
            {
                Lines[ID].Value.ESE_UHD.ESE_Position.Object_Position_Z.SetFloat(value, GetEndianness);
            }
        }

        #endregion


        #region metodos para o GL

        private OtkVector3 GetPosition(ushort ID)
        {
            return new OtkVector3(ReturnPositionX(ID) / 100f, ReturnPositionY(ID) / 100f, ReturnPositionZ(ID) / 100f);
        }

        #endregion


        #region metodos move

        private OtkVector3 GetObjPostion_ToCamera(ushort ID, SubObjType SubObj)
        {
            OtkVector3 position = GetPosition(ID);
            Utils.ToCameraCheckValue(ref position);
            return position;
        }

        private (MoveCombo combo, MoveCapacity capacity) ReturnMoveCapacity(ushort ID, SelectedSubObjType selecteds)
        {
            return (MoveCombo.Node_ESE, MoveCapacity.__HasPosition | MoveCapacity.__It_is_a_OBJ_Type);
        }

        private OtkVector3 ReturnVector3ToMove(ushort ID, WhatToMove move, SubObjToEdit subObj)
        {
            if (move == WhatToMove.POSITION && subObj == SubObjToEdit.MAIN_OBJ)
            {
                OtkVector3 pos = new OtkVector3(ReturnPositionX(ID) / 100f, ReturnPositionY(ID) / 100f, ReturnPositionZ(ID) / 100f);
                Utils.ToMoveCheckLimits(ref pos);
                return pos;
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
        }

        private OtkMatrix4 ReturnMatrix4ToGizmo(ushort ID, SubObjToEdit subObj)
        {
            if (subObj == SubObjToEdit.MAIN_OBJ)
            {
                OtkVector3 pos = new OtkVector3(ReturnPositionX(ID) / 100f, ReturnPositionY(ID) / 100f, ReturnPositionZ(ID) / 100f);
                Utils.ToMoveCheckLimits(ref pos);
                return OtkMatrix4.CreateTranslation(pos);
            }

            return OtkMatrix4.Identity;
        }


        #endregion


        public IsDataContent GetPropDataSource(ushort LineID)
        {
            return new My_ESE_DataContent((text) => DefineNodeText(LineID, text), Lines[LineID], AdvancedProps);
        }
    }

    public sealed unsafe class My_ESE_LineEntry : Box<My_ESE_LineStruct>, IZ__Line
    {
        public ushort InternalLineID { get; }

        public IsRe4Version3 GetRe4Version3 { get; }

        public Endianness GetEndianness { get; }

        public unsafe My_ESE_LineEntry(ushort InternalLineID, IsRe4Version3 Re4Version, Endianness Endianness, ReadOnlySpan<byte> init)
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
                ? ZFileConsts.LineArrayLength_ESE_PS2 
                : ZFileConsts.LineArrayLength_ESE_UHD;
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


    public class AdvancedProps_ESE : Abstract_AdvancedProps {}
}
