using AProperty.ZDatasets;
using AProperty.ZDatasets.BLK_Dataset;
using Archives.Others;
using Archives.ZContainer;
using Archives.ZFiles.common;
using Archives.ZMethods;
using Archives.ZMethodsForGL;
using Archives.ZStructs;
using GuiControl;
using Re4QuadSRC;
using Re4QuadSRC.Enums;
using SimpleEndianBinaryIO;
using SimpleEndianTypes;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Archives.ZFiles
{
    public sealed class ZFile_BLK_Archive
    {
        public My_BLK_Container MyContainer { get; }

        /// <summary>
        /// De qual versão do RE4 que é o arquivo;
        /// </summary>
        public IsRe4VersionBLK GetRe4Version { get; }

        /// <summary>
        /// Especifica se é Big Endian ou Little Endian;
        /// </summary>
        public Endianness GetEndianness { get; }

        /// <summary>
        /// <para>aqui contem o começo do arquivo 6 bytes fixos;</para>
        /// <para>offset 0, 1 e 2 formato do arquivo, ascii: BLK;</para>
        /// <para>offset 3 fixo: 0x00;</para>
        /// <para>offset 4 e 5: litle: 0x00 0x01 big: 0x01 0x00</para>
        /// </summary>
        public byte[] StartFile;

        public My_BLK_Table1_SubPart BLK_Table1 { get; }
        public My_BLK_Table2_SubPart BLK_Table2 { get; }
        public My_BLK_Table3_SubPart BLK_Table3 { get; }

        public ZFile_BLK_Archive(My_BLK_Container MyContainer, IsRe4VersionBLK Re4Version, Endianness Endianness)
        {
            this.MyContainer = MyContainer;
            GetRe4Version = Re4Version;
            GetEndianness = Endianness;
            StartFile = new byte[6];

            BLK_Table1 = new My_BLK_Table1_SubPart(this);
            BLK_Table2 = new My_BLK_Table2_SubPart(this);
            BLK_Table3 = new My_BLK_Table3_SubPart(this);
        }
    }

    public sealed class My_BLK_Table1_SubPart 
    {
        public ZFile_BLK_Archive BLK_Archive { get; }

        public Endianness GetEndianness { get => BLK_Archive.GetEndianness; }

        /// <summary>
        /// <para>id da linha, Conteudo Table 1</para>
        /// </summary>
        public Dictionary<ushort, (My_BLK_Table1_LineEntry Line, INDEX IndexID)> Lines { get; }

        /// <summary>
        /// Id para ser usado para adicionar novas linhas table1;
        /// </summary>
        public ushort IdForNewLine = 0;

        public My_BLK_Table1_SubPart(ZFile_BLK_Archive BLK_Archive)
        {
            this.BLK_Archive = BLK_Archive;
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

            ChangeAmountCallbackMethods = new NodeChangeAmountCallbackMethods
            {
                OnDeleteNode = OnNodeChange,
                OnMoveNode = OnNodeChange
            };

            AdvancedProps = new AdvancedProps_BLK_TABLE_1();
            _ = new Set_Base_AdvancedProps<My_BLK_Table1_LineEntry>((ushort ID) => Lines[ID].Line, AdvancedProps);
        }

        /// <summary>
        /// classe com os metodos responsaveis pelo oque sera exibido no node;
        /// </summary>
        public NodeDisplayMethods DisplayMethods { get; }

        /// <summary>
        /// Classe com os metodos responsaveis para adicinar e remover linhas/lines
        /// </summary>
        public NodeChangeAmountMethods ChangeAmountMethods { get; }

        /// <summary>
        /// classe com os metodos usado para arrumar os index (ordem) das entrys
        /// </summary>
        public NodeChangeAmountCallbackMethods ChangeAmountCallbackMethods { get; }

        /// <summary>
        /// metodo para as propriedades avançadas
        /// </summary>
        public AdvancedProps_BLK_TABLE_1 AdvancedProps { get; }

        //metodos:

        #region metodos para os Nodes

        // texto do treeNode
        private void DefineNodeText(ushort ID, Utf8ToWrite text)
        {
            if (Globals.TreeNodeInHierarchy && Globals.TreeNodeRenderHexValues && Lines.ContainsKey(ID))
            {
                text.WriteBytesHexWithUnderline(Lines[ID].Line.AsSpan());
            }
            else if (Lines.ContainsKey(ID))
            {
                text.WriteText(">:"u8)
                   .WriteHexX2((ushort)Lines[ID].IndexID)
                   .WriteText(" ["u8)
                   .WriteHex(Lines[ID].Line.Value.BLK_Table1_Flag)
                   .WriteText("]"u8);

                byte unk1 = Lines[ID].Line.Value.BLK_Table1_Unk1;
                byte unk2 = Lines[ID].Line.Value.BLK_Table1_Unk2;
                byte unk3 = Lines[ID].Line.Value.BLK_Table1_Unk3;
                if (unk1 != 0 || unk2 != 0 || unk3 != 0)
                {
                    text.WriteText("["u8)
                        .WriteHex(unk1)
                        .WriteText("]"u8);
                }
                if (unk2 != 0 || unk3 != 0)
                {
                    text.WriteText("["u8)
                        .WriteHex(unk2)
                        .WriteText("]"u8);
                }
                if (unk3 != 0)
                {
                    text.WriteText("["u8)
                        .WriteHex(unk3)
                        .WriteText("]"u8);
                }

                var span = Lines[ID].Line.AsSpan();

                bool hasConnect = false;
                int ConnectC = 0;

                for (int i = 0; i < 8; i++)
                {
                    if (span[i + 0x4] != 0xFF)
                    {
                        hasConnect = true;
                        ConnectC = i + 1;
                    }
                }

                if (hasConnect)
                {
                    text.WriteText("  Connect: "u8);

                    for (int i = 0; i < ConnectC; i++)
                    {
                        text.WriteText("["u8)
                            .WriteHex(span[i + 0x4])
                            .WriteText("]"u8);
                    }

                }

                text.WriteText("  (BLK TABLE 1)  {InID: "u8).WriteDec(ID).WriteText("}"u8);
            }
            else
            {
                text.WriteText("BLK TABLE 1 Error Internal Line ID "u8).WriteDec(ID);
            }
        }

        private void DefineFakeNodeText(ushort ID, Utf8ToWrite text)
        {
            // aqui é sempre uma linha
        }

        private SysVector4 GetNodeColor(ushort ID)
        {
            if (!Globals.RenderFileBLK)
            {
                return MyStyle.NodeColorHided;
            }
            return MyStyle.NodeColorEntry;
        }

        private ushort AddNewLineID(byte initType)
        {
            var getLines = () => Lines;
            ushort newID = Utils.GetNewIdForNewLine(ref IdForNewLine, getLines);
            INDEX newIndexID = IndexUtils.GetNewValidIndexID(Lines);

            byte[] content = new byte[12];
            content[0] = 0x01;
            for (int i = 0; i < 8; i++)
            {
                content[i + 0x4] = 0xFF;
            }
            Lines.Add(newID, (new My_BLK_Table1_LineEntry(newID, GetEndianness, content), newIndexID));
            return newID;
        }

        private void RemoveLineID(ushort ID)
        {
            Lines.Remove(ID);
        }

        private void OnNodeChange()
        {
            IndexUtils.OnNodeChange(Lines, BLK_Archive.MyContainer.NodeBLK_Table1);
        }

        #endregion


        public IsDataContent GetPropDataSource(ushort LineID)
        {
            return new My_BLK_Table1_DataContent((text) => DefineNodeText(LineID, text), Lines[LineID].Line, AdvancedProps);
        }
    }

    public sealed class My_BLK_Table2_SubPart
    {
        public ZFile_BLK_Archive BLK_Archive { get; }
        public IsRe4VersionBLK GetRe4Version { get => BLK_Archive.GetRe4Version; }
        public Endianness GetEndianness { get => BLK_Archive.GetEndianness; }

        /// <summary>
        /// <para>id da linha, Conteudo Table 2</para>
        /// </summary>
        public Dictionary<ushort, (My_BLK_Table2_LineEntry Line, INDEX IndexID)> Lines { get; }

        /// <summary>
        /// Id para ser usado para adicionar novas linhas table2;
        /// </summary>
        public ushort IdForNewLine = 0;

        public My_BLK_Table2_SubPart(ZFile_BLK_Archive BLK_Archive)
        {
            this.BLK_Archive = BLK_Archive;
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

            ChangeAmountCallbackMethods = new NodeChangeAmountCallbackMethods
            {
                OnDeleteNode = OnNodeChange,
                OnMoveNode = OnNodeChange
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

            MethodsForGL = new My_BLK_MethodsForGL
            {
                GetTriggerZoneMatrix4 = GetTriggerZoneMatrix4,
                GetZoneCategory = GetSpecialZoneCategory
            };

            AdvancedProps = new AdvancedProps_BLK_TABLE_2();
            _ = new Set_Base_AdvancedProps<My_BLK_Table2_LineEntry>((ushort ID) => Lines[ID].Line, AdvancedProps);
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
        public My_BLK_MethodsForGL MethodsForGL { get; }

        /// <summary>
        /// Classe com os metodos responsaveis para adicinar e remover linhas/lines
        /// </summary>
        public NodeChangeAmountMethods ChangeAmountMethods { get; }

        /// <summary>
        /// classe com os metodos usado para arrumar os index (ordem) das entrys
        /// </summary>
        public NodeChangeAmountCallbackMethods ChangeAmountCallbackMethods { get; }

        /// <summary>
        /// metodo para as propriedades avançadas
        /// </summary>
        public AdvancedProps_BLK_TABLE_2 AdvancedProps { get; }

        #region metodos para os Nodes

        // texto do treeNode
        private void DefineNodeText(ushort ID, Utf8ToWrite text)
        {
            if (Globals.TreeNodeInHierarchy && Globals.TreeNodeRenderHexValues && Lines.ContainsKey(ID))
            {
                text.WriteBytesHexWithUnderline(Lines[ID].Line.AsSpan());
            }
            else if (Lines.ContainsKey(ID))
            {
                text.WriteText(">:"u8)
                    .WriteHexX2((ushort)Lines[ID].IndexID).WriteText(" ["u8);

                if (GetRe4Version == IsRe4VersionBLK.PS4NS)
                {
                    text.WriteHex(Lines[ID].Line.Value.Table2_PS4NS.BLK_Area_Value.BLK_Table2_Flag)
                        .WriteText("]["u8)
                        .WriteHex(Lines[ID].Line.Value.Table2_PS4NS.BLK_Area_Value.BLK_Table2_Area_Index)
                        .WriteText("]["u8)
                        .WriteHex(Lines[ID].Line.Value.Table2_PS4NS.BLK_Area_Value.BLK_Table2_Area_No)
                        .WriteText("]["u8)
                        .WriteHex(Lines[ID].Line.Value.Table2_PS4NS.BLK_Area_Value.BLK_Table2_Area_Priority);
                }
                else 
                {
                    text.WriteHex(Lines[ID].Line.Value.Table2_UHD.BLK_Area_Value.BLK_Table2_Flag)
                        .WriteText("]["u8)
                        .WriteHex(Lines[ID].Line.Value.Table2_UHD.BLK_Area_Value.BLK_Table2_Area_Index)
                        .WriteText("]["u8)
                        .WriteHex(Lines[ID].Line.Value.Table2_UHD.BLK_Area_Value.BLK_Table2_Area_No)
                        .WriteText("]["u8)
                        .WriteHex(Lines[ID].Line.Value.Table2_UHD.BLK_Area_Value.BLK_Table2_Area_Priority);
                }

                text.WriteText("]  (BLK TABLE 2)  {InID: "u8).WriteDec(ID).WriteText("}"u8);
            }
            else
            {
                text.WriteText("BLK TABLE 2 Error Internal Line ID "u8).WriteDec(ID);
            }
        }

        private void DefineFakeNodeText(ushort ID, Utf8ToWrite text)
        {
            if (Globals.TreeNodeInHierarchy && Globals.TreeNodeRenderHexValues && Lines.ContainsKey(ID))
            {
                text.WriteBytesHexWithUnderlineFake(Lines[ID].Line.AsSpan().Length);
            }
        }

        private SysVector4 GetNodeColor(ushort ID)
        {
            if (!Globals.RenderFileBLK)
            {
                return MyStyle.NodeColorHided;
            }
            return MyStyle.NodeColorEntry;
        }

        private unsafe ushort AddNewLineID(byte initType)
        {
            ushort newID = Utils.GetNewIdForNewLine(ref IdForNewLine, () => Lines);
            INDEX newIndexID = IndexUtils.GetNewValidIndexID(Lines);

            My_BLK_Table2_Area_LineStruct lineStruct = new My_BLK_Table2_Area_LineStruct();

            if (GetRe4Version == IsRe4VersionBLK.PS4NS)
            {
                lineStruct.Table2_PS4NS.TriggerZone.Unknown_GH = 0x01; // Fixed 0x01
                lineStruct.Table2_PS4NS.TriggerZone.TriggerZone_Category = 0x01; // TriggerZone_Category 0x01
                lineStruct.Table2_PS4NS.TriggerZone.TriggerZone_More_Height.SetFloat(1000, GetEndianness); // TriggerZone_More_Height, float 1000
                lineStruct.Table2_PS4NS.TriggerZone.TriggerZone_Circle_Radius.SetFloat(750, GetEndianness); // TriggerZone_Circle_Radius, float 750
                lineStruct.Table2_PS4NS.TriggerZone.TriggerZone_Corner0_X.SetFloat(+750, GetEndianness); //TZC0.X  +
                lineStruct.Table2_PS4NS.TriggerZone.TriggerZone_Corner0_Z.SetFloat(+750, GetEndianness); //TZC0.Z  +
                lineStruct.Table2_PS4NS.TriggerZone.TriggerZone_Corner1_X.SetFloat(-750, GetEndianness); //TZC1.X  -
                lineStruct.Table2_PS4NS.TriggerZone.TriggerZone_Corner1_Z.SetFloat(+750, GetEndianness); //TZC1.Z  +
                lineStruct.Table2_PS4NS.TriggerZone.TriggerZone_Corner2_X.SetFloat(-750, GetEndianness); //TZC2.X  -
                lineStruct.Table2_PS4NS.TriggerZone.TriggerZone_Corner2_Z.SetFloat(-750, GetEndianness); //TZC2.Z  -
                lineStruct.Table2_PS4NS.TriggerZone.TriggerZone_Corner3_X.SetFloat(+750, GetEndianness); //TZC3.X  +
                lineStruct.Table2_PS4NS.TriggerZone.TriggerZone_Corner3_Z.SetFloat(-750, GetEndianness); //TZC3.Z  -
            }
            else 
            {
                lineStruct.Table2_UHD.TriggerZone.Unknown_GH = 0x01; // Fixed 0x01
                lineStruct.Table2_UHD.TriggerZone.TriggerZone_Category = 0x01; // TriggerZone_Category 0x01
                lineStruct.Table2_UHD.TriggerZone.TriggerZone_More_Height.SetFloat(1000, GetEndianness); // TriggerZone_More_Height, float 1000
                lineStruct.Table2_UHD.TriggerZone.TriggerZone_Circle_Radius.SetFloat(750, GetEndianness); // TriggerZone_Circle_Radius, float 750
                lineStruct.Table2_UHD.TriggerZone.TriggerZone_Corner0_X.SetFloat(+750, GetEndianness); //TZC0.X  +
                lineStruct.Table2_UHD.TriggerZone.TriggerZone_Corner0_Z.SetFloat(+750, GetEndianness); //TZC0.Z  +
                lineStruct.Table2_UHD.TriggerZone.TriggerZone_Corner1_X.SetFloat(-750, GetEndianness); //TZC1.X  -
                lineStruct.Table2_UHD.TriggerZone.TriggerZone_Corner1_Z.SetFloat(+750, GetEndianness); //TZC1.Z  +
                lineStruct.Table2_UHD.TriggerZone.TriggerZone_Corner2_X.SetFloat(-750, GetEndianness); //TZC2.X  -
                lineStruct.Table2_UHD.TriggerZone.TriggerZone_Corner2_Z.SetFloat(-750, GetEndianness); //TZC2.Z  -
                lineStruct.Table2_UHD.TriggerZone.TriggerZone_Corner3_X.SetFloat(+750, GetEndianness); //TZC3.X  +
                lineStruct.Table2_UHD.TriggerZone.TriggerZone_Corner3_Z.SetFloat(-750, GetEndianness); //TZC3.Z  -
            }
            var content = MemoryMarshal.CreateReadOnlySpan(ref lineStruct.FullArray[0], 64); // para PS4/NS 64, outros 56

            Lines.Add(newID, (new My_BLK_Table2_LineEntry(newID, GetEndianness, GetRe4Version, content), newIndexID));
            return newID;
        }

        private void RemoveLineID(ushort ID)
        {
            Lines.Remove(ID);
        }

        private void OnNodeChange()
        {
            IndexUtils.OnNodeChange(Lines, BLK_Archive.MyContainer.NodeBLK_Table2);
        }

        #endregion

        #region metodos move

        private OtkVector3 GetObjPostion_ToCamera(ushort ID, SubObjType SubObj)
        {
            return Lines[ID].Line.GetTriggerZonePos_ToCamera(SubObj);
        }

        private SelectedSubObjType ReturnAllowedSubObjType(ushort ID)
        {
            return TriggerZoneManipulate.GetTriggerZoneAllowedSubObjType(Lines[ID].Line.GetSpecialZoneCategory());
        }

        private (MoveCombo combo, MoveCapacity capacity) ReturnMoveCapacity(ushort ID, SelectedSubObjType selecteds)
        {
            var tzType = Lines[ID].Line.GetSpecialZoneCategory();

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
            return Lines[ID].Line.ReturnMoveTriggerZone();
        }

        private void SetMoveTriggerZone(ushort ID, MoveTriggerZone mtz)
        {
            Lines[ID].Line.SetMoveMoveTriggerZone(mtz);
        }

        private OtkVector3 ReturnVector3ToMove(ushort ID, WhatToMove move, SubObjToEdit subObj)
        {
            if (TriggerZoneManipulate.ReturnVector3ToMove(move, subObj, Lines[ID].Line.ReturnMoveTriggerZone(), out var vec3) && vec3.HasValue)
            {
                return vec3.Value;
            }

            return OtkVector3.Zero;
        }

        private void SetVector3ToMove(ushort ID, WhatToMove move, SelectedSubObjType subObj, bool IsRelative, OtkVector3 value)
        {
            var tzType = Lines[ID].Line.GetSpecialZoneCategory();
            var mtz = Lines[ID].Line.ReturnMoveTriggerZone();
            if (TriggerZoneManipulate.SetVector3ToMove(move, subObj, IsRelative, tzType, value, ref mtz))
            {
                Lines[ID].Line.SetMoveMoveTriggerZone(mtz);
            }
        }

        private OtkMatrix4 ReturnMatrix4ToGizmo(ushort ID, SubObjToEdit subObj)
        {
            if (TriggerZoneManipulate.ReturnMatrix4ToGizmo(subObj, Lines[ID].Line.ReturnMoveTriggerZone(), out var mat4) && mat4.HasValue)
            {
                return mat4.Value;
            }

            return OtkMatrix4.Identity;
        }

        #endregion

        #region TriggerZone MethodsForGL

        private TriggerZoneCategory GetSpecialZoneCategory(ushort ID)
        {
            return Lines[ID].Line.GetSpecialZoneCategory();
        }

        private OtkMatrix4 GetTriggerZoneMatrix4(ushort ID)
        {
            return Lines[ID].Line.GetTriggerZoneMatrix4();
        }

        #endregion


        public IsDataContent GetPropDataSource(ushort LineID)
        {
            return new My_BLK_Table2_DataContent((text) => DefineNodeText(LineID, text), Lines[LineID].Line, AdvancedProps);
        }
    }

    public sealed class My_BLK_Table3_SubPart
    {
        public ZFile_BLK_Archive BLK_Archive { get; }
        public Endianness GetEndianness { get => BLK_Archive.GetEndianness; }

        /// <summary>
        /// <para>id da linha, Conteudo Table 3</para>
        /// </summary>
        public Dictionary<ushort, (My_BLK_Table3_LineEntry Line, INDEX IndexID)> Lines { get; }
        /// <summary>
        /// Id para ser usado para adicionar novas linhas table3;
        /// </summary>
        public ushort IdForNewLine = 0;

        public My_BLK_Table3_SubPart(ZFile_BLK_Archive BLK_Archive)
        {
            this.BLK_Archive = BLK_Archive;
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

            ChangeAmountCallbackMethods = new NodeChangeAmountCallbackMethods
            {
                OnDeleteNode = OnNodeChange,
                OnMoveNode = OnNodeChange
            };

            AdvancedProps = new AdvancedProps_BLK_TABLE_3();
            _ = new Set_Base_AdvancedProps<My_BLK_Table3_LineEntry>((ushort ID) => Lines[ID].Line, AdvancedProps);
        }

        /// <summary>
        /// classe com os metodos responsaveis pelo oque sera exibido no node;
        /// </summary>
        public NodeDisplayMethods DisplayMethods { get; }

        /// <summary>
        /// Classe com os metodos responsaveis para adicinar e remover linhas/lines
        /// </summary>
        public NodeChangeAmountMethods ChangeAmountMethods { get; }

        /// <summary>
        /// classe com os metodos usado para arrumar os index (ordem) das entrys
        /// </summary>
        public NodeChangeAmountCallbackMethods ChangeAmountCallbackMethods { get; }

        /// <summary>
        /// metodo para as propriedades avançadas
        /// </summary>
        public AdvancedProps_BLK_TABLE_3 AdvancedProps { get; }

        //metodos:

        #region metodos para os Nodes

        // texto do treeNode
        private void DefineNodeText(ushort ID, Utf8ToWrite text)
        {
            if (Globals.TreeNodeInHierarchy && Globals.TreeNodeRenderHexValues && Lines.ContainsKey(ID))
            {
                text.WriteBytesHexWithUnderline(Lines[ID].Line.AsSpan());
            }
            else if (Lines.ContainsKey(ID))
            {
                text.WriteText(">:"u8)
                    .WriteHexX2((ushort)Lines[ID].IndexID)
                    .WriteText(" ["u8)
                    .WriteHex(Lines[ID].Line.Value.BLK_Table3_Unk0)
                    .WriteText("]["u8)
                    .WriteHex(Lines[ID].Line.Value.BLK_Table3_Link_Block)
                    .WriteText("]"u8);

                byte unk2 = Lines[ID].Line.Value.BLK_Table3_Unk2;
                byte unk3 = Lines[ID].Line.Value.BLK_Table3_Unk3;
                if (unk2 != 0 || unk3 != 0)
                {
                    text.WriteText("["u8)
                        .WriteHex(unk2)
                        .WriteText("]"u8);
                }
                if (unk3 != 0)
                {
                    text.WriteText("["u8)
                        .WriteHex(unk3)
                        .WriteText("]"u8);
                }

                var span = Lines[ID].Line.AsSpan();
                bool hasLoadBlock = false;
                bool hasUnloadBlock = false;
                int LoadBlockC = 0;
                int UnoadBlockC = 0;
                for (int i = 0; i < 8; i++)
                {
                    if (span[i + 0x4] != 0xFF)
                    {
                        hasLoadBlock = true;
                        LoadBlockC = i + 1;
                    }
                    if (span[i + 0xC] != 0xFF)
                    {
                        hasUnloadBlock = true;
                        UnoadBlockC = i + 1;
                    }
                }

                if (hasLoadBlock)
                {
                    text.WriteText("  LoadBlock: "u8);

                    for (int i = 0; i < LoadBlockC; i++)
                    {
                        text.WriteText("["u8)
                            .WriteHex(span[i + 0x4])
                            .WriteText("]"u8);
                    }
                  
                }

                if (hasUnloadBlock)
                {
                    text.WriteText("  UnloadBlock: "u8);

                    for (int i = 0; i < UnoadBlockC; i++)
                    {
                        text.WriteText("["u8)
                            .WriteHex(span[i + 0xC])
                            .WriteText("]"u8);
                    }

                }

                text.WriteText("  (BLK TABLE 3)  {InID: "u8).WriteDec(ID).WriteText("}"u8);
            }
            else
            {
                text.WriteText("BLK TABLE 3 Error Internal Line ID "u8).WriteDec(ID);
            }
        }

        private void DefineFakeNodeText(ushort ID, Utf8ToWrite text)
        {
            // aqui é sempre uma linha
        }

        private SysVector4 GetNodeColor(ushort ID)
        {
            if (!Globals.RenderFileBLK)
            {
                return MyStyle.NodeColorHided;
            }
            return MyStyle.NodeColorEntry;
        }

        private ushort AddNewLineID(byte initType)
        {
            ushort newID = Utils.GetNewIdForNewLine(ref IdForNewLine, () => Lines);
            INDEX newIndexID = IndexUtils.GetNewValidIndexID(Lines);

            byte[] content = new byte[20];
            content[0] = 0x01;
            for (int i = 0; i < 16; i++)
            {
                content[i + 4] = 0xFF;
            }
            Lines.Add(newID, (new My_BLK_Table3_LineEntry(newID, GetEndianness, content), newIndexID));
            return newID;
        }

        private void RemoveLineID(ushort ID)
        {
            Lines.Remove(ID);
        }

        private void OnNodeChange()
        {
            IndexUtils.OnNodeChange(Lines, BLK_Archive.MyContainer.NodeBLK_Table3);
        }

        #endregion

        public IsDataContent GetPropDataSource(ushort LineID)
        {
            return new My_BLK_Table3_DataContent((text) => DefineNodeText(LineID, text), Lines[LineID].Line, AdvancedProps);
        }
    }

    public sealed unsafe class My_BLK_Table1_LineEntry : Box<My_BLK_Table1_Connect_LineStruct>, IZ__Line
    {
        private const ushort MAX_LINE_LENGTH = ZFileConsts.LineArrayLength_BLK_TABLE1;

        public ushort InternalLineID { get; }

        public Endianness GetEndianness { get; }

        public unsafe My_BLK_Table1_LineEntry(ushort InternalLineID, Endianness Endianness, ReadOnlySpan<byte> init)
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
    }

    public sealed unsafe class My_BLK_Table3_LineEntry : Box<My_BLK_Table3_Link_LineStruct>, IZ__Line
    {
        private const ushort MAX_LINE_LENGTH = ZFileConsts.LineArrayLength_BLK_TABLE3;

        public ushort InternalLineID { get; }

        public Endianness GetEndianness { get; }

        public unsafe My_BLK_Table3_LineEntry(ushort InternalLineID, Endianness Endianness, ReadOnlySpan<byte> init)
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
    }

    public sealed unsafe class My_BLK_Table2_LineEntry : Box<My_BLK_Table2_Area_LineStruct>, IZ__Line
    {
        public ushort InternalLineID { get; }

        public Endianness GetEndianness { get; }

        public IsRe4VersionBLK GetRe4VersionBLK { get; }

        public unsafe My_BLK_Table2_LineEntry(ushort InternalLineID, Endianness Endianness, IsRe4VersionBLK Re4Version, ReadOnlySpan<byte> init)
        {
            this.InternalLineID = InternalLineID;
            GetEndianness = Endianness;
            GetRe4VersionBLK = Re4Version;
            Z__SetLine_AnyOffset(0, init);
        }

        #region full line

        public ReadOnlySpan<byte> AsSpan()
        {
            return MemoryMarshal.CreateReadOnlySpan(ref Unsafe.AsRef(in Value.FullArray[0]), GetMaxLineLength());
        }

        private int GetMaxLineLength()
        {
            return GetRe4VersionBLK == IsRe4VersionBLK.PS4NS 
                ? ZFileConsts.LineArrayLength_BLK_TABLE2_PS4NS 
                : ZFileConsts.LineArrayLength_BLK_TABLE2_UHDBIG;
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

        public unsafe byte[] Z__ReturnLineClone()
        {
            byte[] arr = new byte[GetMaxLineLength()];

            for (int i = 0; i < arr.Length; i++)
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

        #region MethodsForGL / MoveMethods
        public unsafe OtkMatrix4 GetTriggerZoneMatrix4()
        {
            if (GetRe4VersionBLK == IsRe4VersionBLK.PS4NS)
            {
                fixed (TriggerZoneStruct* ptr = &Value.Table2_PS4NS.TriggerZone)
                {
                    return TriggerZoneManipulate.GetTriggerZoneMatrix4(ptr, GetEndianness);
                }
            }
            else
            {
                fixed (TriggerZoneStruct* ptr = &Value.Table2_UHD.TriggerZone)
                {
                    return TriggerZoneManipulate.GetTriggerZoneMatrix4(ptr, GetEndianness);
                }
            }
        }

        public unsafe TriggerZoneCategory GetSpecialZoneCategory()
        {
            if (GetRe4VersionBLK == IsRe4VersionBLK.PS4NS)
            {
                fixed (TriggerZoneStruct* ptr = &Value.Table2_PS4NS.TriggerZone)
                {
                    return TriggerZoneManipulate.GetSpecialZoneCategory(ptr);
                }
            }
            else
            {
                fixed (TriggerZoneStruct* ptr = &Value.Table2_UHD.TriggerZone)
                {
                    return TriggerZoneManipulate.GetSpecialZoneCategory(ptr);
                }
            }
        }

        public unsafe OtkVector3 GetTriggerZonePos_ToCamera(SubObjType SubObj)
        {
            if (GetRe4VersionBLK == IsRe4VersionBLK.PS4NS)
            {
                fixed (TriggerZoneStruct* ptr = &Value.Table2_PS4NS.TriggerZone)
                {
                    return TriggerZoneManipulate.GetTriggerZonePos_ToCamera(ptr, GetEndianness, SubObj);
                }
            }
            else
            {
                fixed (TriggerZoneStruct* ptr = &Value.Table2_UHD.TriggerZone)
                {
                    return TriggerZoneManipulate.GetTriggerZonePos_ToCamera(ptr, GetEndianness, SubObj);
                }
            }
        }

        public unsafe MoveTriggerZone ReturnMoveTriggerZone()
        {
            if (GetRe4VersionBLK == IsRe4VersionBLK.PS4NS)
            {
                fixed (TriggerZoneStruct* ptr = &Value.Table2_PS4NS.TriggerZone)
                {
                    return TriggerZoneManipulate.ReturnMoveTriggerZone(ptr, GetEndianness);
                }
            }
            else
            {
                fixed (TriggerZoneStruct* ptr = &Value.Table2_UHD.TriggerZone)
                {
                    return TriggerZoneManipulate.ReturnMoveTriggerZone(ptr, GetEndianness);
                }
            }
        }

        public unsafe void SetMoveMoveTriggerZone(MoveTriggerZone mtz)
        {
            if (GetRe4VersionBLK == IsRe4VersionBLK.PS4NS)
            {
                fixed (TriggerZoneStruct* ptr = &Value.Table2_PS4NS.TriggerZone)
                {
                    TriggerZoneManipulate.SetMoveMoveTriggerZone(mtz, ptr, GetEndianness);
                }
            }
            else
            {
                fixed (TriggerZoneStruct* ptr = &Value.Table2_UHD.TriggerZone)
                {
                    TriggerZoneManipulate.SetMoveMoveTriggerZone(mtz, ptr, GetEndianness);
                }
            }
        }
        #endregion
    }

    public class AdvancedProps_BLK_TABLE_1 : Abstract_AdvancedProps { }
    public class AdvancedProps_BLK_TABLE_2 : Abstract_AdvancedProps { }
    public class AdvancedProps_BLK_TABLE_3 : Abstract_AdvancedProps { }

}
