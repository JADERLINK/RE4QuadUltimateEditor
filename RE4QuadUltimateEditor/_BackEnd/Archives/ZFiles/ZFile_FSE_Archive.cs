using AProperty.ZDatasets;
using Archives.Others;
using Archives.ZAttributes.SpecificProps.Category;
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
    /// Classe que representa o arquivo FSE (Floor Sound Effect);
    /// </summary>
    public sealed class ZFile_FSE_Archive
    {
        /// <summary>
        /// Especifica se é Big Endian ou Little Endian;
        /// </summary>
        public Endianness GetEndianness { get; }

        /// <summary>
        /// <para>aqui contem o comeco do arquivo 16 bytes fixos;</para>
        /// <para>offset 0, 1 e 2 formato do arquivo, ascii: FSE;</para>
        /// <para>offset 3 fixo: 0x00;</para>
        /// <para>offset 4 e 5: FSE: 0x0301</para>
        /// <para>offset 6 e 7: ushort value usado para a quantidade de "linhas";</para>
        /// <para>offset 8 desconhecido, pode ser 0x00 ou 0x01;</para>
        /// </summary>
        public byte[] StartFile;

        /// <summary>
        /// <para>aqui contem o conteudo de todos os FSE do arquivo;</para>
        /// <para>id da linha, sequencia de 132 bytes para re4 ambas as versões;</para>
        /// </summary>
        public Dictionary<ushort, My_FSE_LineEntry> Lines { get; }

        /// <summary>
        /// Id para ser usado para adicionar novas linhas;
        /// </summary>
        public ushort IdForNewLine = 0;

        public ZFile_FSE_Archive(Endianness endianness)
        {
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
                ReturnMoveTriggerZone = ReturnMoveTriggerZone,
                SetMoveTriggerZone = SetMoveTriggerZone,
                ReturnAllowedSubObjType = ReturnAllowedSubObjType,
            };


            MethodsForGL = new My_FSE_MethodsForGL
            {
                GetTriggerZoneMatrix4 = GetTriggerZoneMatrix4,
                GetZoneCategory = GetSpecialZoneCategory
            };

            AdvancedProps = new AdvancedProps_FSE();
            _ = new Set_Base_AdvancedProps<My_FSE_LineEntry>((ushort ID) => Lines[ID], AdvancedProps);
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
        public My_FSE_MethodsForGL MethodsForGL { get; }

        /// <summary>
        /// Classe com os metodos responsaveis para adicinar e remover linhas/lines
        /// </summary>
        public NodeChangeAmountMethods ChangeAmountMethods { get; }

        /// <summary>
        /// metodo para as propriedades avançadas
        /// </summary>
        public AdvancedProps_FSE AdvancedProps { get; }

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
                text.WriteText("FSE ["u8)
                      .WriteHex(Lines[ID].Value.FSE.FSE_Active)
                      .WriteText("][")
                      .WriteHex(Lines[ID].Value.FSE.FSE_FirstIndex)
                      .WriteText("][")
                      .WriteHex(Lines[ID].Value.FSE.FSE_GroupNumber)
                      .WriteText("][")
                      .WriteHex(Lines[ID].Value.FSE.FSE_Priority)
                      .WriteText("]  [");
                if (ListBoxPropData.FSE_Type_List.Dic.TryGetValue((FSE_SubType)Lines[ID].Value.FSE.FSE_Type, out string res))
                {
                    text.WriteText(res);
                }
                else
                {
                    text.WriteHex(Lines[ID].Value.FSE.FSE_Type).WriteText(": "u8);
                    text.WriteText(ListBoxPropData.FSE_Type_List.DefaultValue);
                }
                
                text.WriteText("]  {InID: "u8).WriteDec(ID).WriteText("}"u8);
            }
            else
            {
                text.WriteText("FSE Error Internal Line ID "u8).WriteDec(ID);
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
            if (!Globals.RenderFileFSE)
            {
                return MyStyle.NodeColorHided;
            }
            return MyStyle.NodeColorEntry;
        }

        private class GetFirstIndexList(ZFile_FSE_Archive fse) : IEnumerable<byte>
        {
            public IEnumerator<byte> GetEnumerator()
            {
                if (fse.Lines.Count == 0)
                {
                    yield return 0;
                }
                else
                {
                    foreach (var it in fse.Lines)
                    {
                        yield return it.Value.Value.FSE.FSE_FirstIndex;
                    }
                }
            }

            IEnumerator IEnumerable.GetEnumerator()
            {
                return GetEnumerator();
            }
        }


        private unsafe ushort AddNewLineID(byte initType)
        {
            ushort newID = Utils.GetNewIdForNewLine(ref IdForNewLine, () => Lines);

            byte newFirstIndex = new GetFirstIndexList(this).Max();

            if (newFirstIndex != byte.MaxValue)
            {
                newFirstIndex++;
            }

            My_FSE_LineStruct lineStruct = new My_FSE_LineStruct();

            lineStruct.FSE.FSE_Active = 0x03; //fcontent[0x00] // Fixed 0x03
            lineStruct.FSE.FSE_FirstIndex = newFirstIndex; //content[0x02]

            lineStruct.FSE.TriggerZone.Unknown_GH = 0x01; // Fixed 0x01
            lineStruct.FSE.TriggerZone.TriggerZone_Category = 0x01; // TriggerZone_Category 0x01
            lineStruct.FSE.TriggerZone.TriggerZone_More_Height.SetFloat(1000, GetEndianness); // TriggerZone_More_Height, float 1000
            lineStruct.FSE.TriggerZone.TriggerZone_Circle_Radius.SetFloat(750, GetEndianness); // TriggerZone_Circle_Radius, float 750
            lineStruct.FSE.TriggerZone.TriggerZone_Corner0_X.SetFloat(+750, GetEndianness); //TZC0.X  +
            lineStruct.FSE.TriggerZone.TriggerZone_Corner0_Z.SetFloat(+750, GetEndianness); //TZC0.Z  +
            lineStruct.FSE.TriggerZone.TriggerZone_Corner1_X.SetFloat(-750, GetEndianness); //TZC1.X  -
            lineStruct.FSE.TriggerZone.TriggerZone_Corner1_Z.SetFloat(+750, GetEndianness); //TZC1.Z  +
            lineStruct.FSE.TriggerZone.TriggerZone_Corner2_X.SetFloat(-750, GetEndianness); //TZC2.X  -
            lineStruct.FSE.TriggerZone.TriggerZone_Corner2_Z.SetFloat(-750, GetEndianness); //TZC2.Z  -
            lineStruct.FSE.TriggerZone.TriggerZone_Corner3_X.SetFloat(+750, GetEndianness); //TZC3.X  +
            lineStruct.FSE.TriggerZone.TriggerZone_Corner3_Z.SetFloat(-750, GetEndianness); //TZC3.Z  -

            var content = MemoryMarshal.CreateReadOnlySpan(ref lineStruct.FullArray[0], 132);

            Lines.Add(newID, new My_FSE_LineEntry(newID, GetEndianness, content));
            return newID;
        }

        private void RemoveLineID(ushort ID)
        {
            Lines.Remove(ID);
        }

        #endregion

        #region metodos move

        private OtkVector3 GetObjPostion_ToCamera(ushort ID, SubObjType SubObj)
        {
            return Lines[ID].GetTriggerZonePos_ToCamera(SubObj);
        }

        private SelectedSubObjType ReturnAllowedSubObjType(ushort ID)
        {
            return TriggerZoneManipulate.GetTriggerZoneAllowedSubObjType(Lines[ID].GetSpecialZoneCategory());
        }

        private (MoveCombo combo, MoveCapacity capacity) ReturnMoveCapacity(ushort ID, SelectedSubObjType selecteds)
        {
            var tzType = Lines[ID].GetSpecialZoneCategory();

            MoveCombo combo = MoveCombo.None;
            MoveCapacity capacity = MoveCapacity.None;

            if (tzType == TriggerZoneCategory.Category01)
            {
                combo |= MoveCombo.Node_TriggerZone | MoveCombo.TriggerZone_01;
            }
            else if (tzType == TriggerZoneCategory.Category02)
            {
                combo |= MoveCombo.Node_TriggerZone | MoveCombo.TriggerZone_02;
            }
            else
            {
                combo |= MoveCombo.DisableMoveObject;
            }

            capacity |= TriggerZoneManipulate.GetTriggerZoneCapacity(selecteds);

            return (combo, capacity);
        }

        private MoveTriggerZone ReturnMoveTriggerZone(ushort ID)
        {
            return Lines[ID].ReturnMoveTriggerZone();
        }

        private void SetMoveTriggerZone(ushort ID, MoveTriggerZone mtz)
        {
            Lines[ID].SetMoveMoveTriggerZone(mtz);
        }

        private OtkVector3 ReturnVector3ToMove(ushort ID, WhatToMove move, SubObjToEdit subObj)
        {
            if (TriggerZoneManipulate.ReturnVector3ToMove(move, subObj, Lines[ID].ReturnMoveTriggerZone(), out var vec3) && vec3.HasValue)
            {
                return vec3.Value;
            }

            return OtkVector3.Zero;
        }

        private void SetVector3ToMove(ushort ID, WhatToMove move, SelectedSubObjType subObj, bool IsRelative, OtkVector3 value)
        {
            var tzType = Lines[ID].GetSpecialZoneCategory();
            var mtz = Lines[ID].ReturnMoveTriggerZone();
            if (TriggerZoneManipulate.SetVector3ToMove(move, subObj, IsRelative, tzType, value, ref mtz))
            {
                Lines[ID].SetMoveMoveTriggerZone(mtz);
            }
        }

        private OtkMatrix4 ReturnMatrix4ToGizmo(ushort ID, SubObjToEdit subObj)
        {
            if (TriggerZoneManipulate.ReturnMatrix4ToGizmo(subObj, Lines[ID].ReturnMoveTriggerZone(), out var mat4) && mat4.HasValue)
            {
                return mat4.Value;
            }

            return OtkMatrix4.Identity;
        }

        #endregion

        #region TriggerZone MethodsForGL

        private TriggerZoneCategory GetSpecialZoneCategory(ushort ID)
        {
            return Lines[ID].GetSpecialZoneCategory();
        }

        private OtkMatrix4 GetTriggerZoneMatrix4(ushort ID)
        {
            return Lines[ID].GetTriggerZoneMatrix4();
        }

        #endregion


        public IsDataContent GetPropDataSource(ushort LineID)
        {
            return new My_FSE_DataContent((text) => DefineNodeText(LineID, text), Lines[LineID], AdvancedProps);
        }
    }

    public sealed unsafe class My_FSE_LineEntry : Box<My_FSE_LineStruct>, IZ__Line
    {
        private const int MAX_LINE_LENGTH = 132;

        public ushort InternalLineID { get; }

        public Endianness GetEndianness { get; }

        public unsafe My_FSE_LineEntry(ushort InternalLineID, Endianness Endianness, ReadOnlySpan<byte> init)
        {
            this.InternalLineID = InternalLineID;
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

        #region MethodsForGL / MoveMethods
        public unsafe OtkMatrix4 GetTriggerZoneMatrix4()
        {
            fixed (TriggerZoneStruct* ptr = &Value.FSE.TriggerZone)
            {
                return TriggerZoneManipulate.GetTriggerZoneMatrix4(ptr, GetEndianness);
            }

        }

        public unsafe TriggerZoneCategory GetSpecialZoneCategory()
        {
            fixed (TriggerZoneStruct* ptr = &Value.FSE.TriggerZone)
            {
                return TriggerZoneManipulate.GetSpecialZoneCategory(ptr);
            }
        }

        public unsafe OtkVector3 GetTriggerZonePos_ToCamera(SubObjType SubObj)
        {
            fixed (TriggerZoneStruct* ptr = &Value.FSE.TriggerZone)
            {
                return TriggerZoneManipulate.GetTriggerZonePos_ToCamera(ptr, GetEndianness, SubObj);
            }
        }

        public unsafe MoveTriggerZone ReturnMoveTriggerZone()
        {
            fixed (TriggerZoneStruct* ptr = &Value.FSE.TriggerZone)
            {
                return TriggerZoneManipulate.ReturnMoveTriggerZone(ptr, GetEndianness);
            }
        }

        public unsafe void SetMoveMoveTriggerZone(MoveTriggerZone mtz)
        {
            fixed (TriggerZoneStruct* ptr = &Value.FSE.TriggerZone)
            {
                TriggerZoneManipulate.SetMoveMoveTriggerZone(mtz, ptr, GetEndianness);
            }
        }

        #endregion


    }

    public class AdvancedProps_FSE : Abstract_AdvancedProps { }

}
