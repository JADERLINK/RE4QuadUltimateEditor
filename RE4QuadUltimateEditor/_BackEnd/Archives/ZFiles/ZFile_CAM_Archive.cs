using AProperty.ZDatasets;
using AProperty.ZDatasets.CAM_Dataset;
using Archives.AProject;
using Archives.Others;
using Archives.ZContainer;
using Archives.ZFiles.common;
using Archives.ZMethods;
using Archives.ZMethodsForGL;
using Archives.ZStructs;
using GuiControl;
using GuiControl.MoveCtrlAndGizmo;
using Re4QuadLangSRC;
using Re4QuadSRC;
using Re4QuadSRC.Enums;
using Re4QuadUtils;
using SimpleEndianBinaryIO;
using SimpleEndianTypes;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Archives.ZFiles
{
    public sealed class ZFile_CAM_Archive
    {
        public My_CAM_Container MyContainer { get; }

        /// <summary>
        /// De qual versão do RE4 que é o arquivo;
        /// </summary>
        public IsRe4Version4 GetRe4Version { get; }

        /// <summary>
        /// Especifica se é Big Endian ou Little Endian;
        /// </summary>
        public Endianness GetEndianness { get; }


        /// <summary>
        /// <para>aqui contem o começo do arquivo 16 bytes fixos;</para>
        /// <para>offset 0, 1, 2 e 3 formato do arquivo, ascii: B404, B403, EMPT;</para>
        /// <para>offset 4: uint8_t nCdat;   // Number of Camera data || table 3</para>
        /// <para>offset 5: uint8_t nAdat;   // Number of Area data   || table 1 e table 2</para>
        /// <para>offset 6: uint8_t nLdat;   // Number of Lerp data   || table 4</para>
        /// <para>offset 7 a 15: u8 padding[9];</para>
        /// </summary>
        public Header_CAM_File StartFile;

        public My_CAM_Table1_FilePart CAM_Table1 { get; }
        public My_CAM_Table2_FilePart CAM_Table2 { get; }
        public My_CAM_Table3_FilePart CAM_Table3 { get; }
        public My_CAM_Table4_FilePart CAM_Table4 { get; }
        public My_CAM_TriggerZone_Points CAM_TriggerZone_Points { get; }
        public My_CAM_Camera_Objects CAM_Camera_Objects { get; }
        public My_CAM_Camera_SubParts CAM_Camera_SubParts { get; }

        public ZFile_CAM_Archive(My_CAM_Container MyContainer, IsRe4Version4 Re4Version, Endianness Endianness)
        {
            this.MyContainer = MyContainer;
            GetRe4Version = Re4Version;
            GetEndianness = Endianness;
            StartFile = new Header_CAM_File();

            CAM_Table1 = new My_CAM_Table1_FilePart(this);
            CAM_Table2 = new My_CAM_Table2_FilePart(this);
            CAM_Table3 = new My_CAM_Table3_FilePart(this);
            CAM_Table4 = new My_CAM_Table4_FilePart(this);
            CAM_TriggerZone_Points = new My_CAM_TriggerZone_Points(this);
            CAM_Camera_Objects = new My_CAM_Camera_Objects(this);
            CAM_Camera_SubParts = new My_CAM_Camera_SubParts(this);

            CAM_Table1.AdvancedProps.ToLabelTable2Text = CAM_Table2.DisplayMethods.DefineNodeText;
            CAM_Table1.AdvancedProps.ToLabelTable3Text = CAM_Table3.DisplayMethods.DefineNodeText;
            CAM_Camera_Objects.AdvancedProps.ToLabelTable3Text = CAM_Table3.DisplayMethods.DefineNodeText;
        }

    }



    public sealed class My_CAM_Table1_FilePart 
    {
        private readonly ZFile_CAM_Archive Parent;

        public IsRe4Version4 GetRe4Version { get => Parent.GetRe4Version; }
        public Endianness GetEndianness { get => Parent.GetEndianness; }

        /// <summary>
        /// <para>InternalID, (Conteudo Table 1, IndexID)</para>
        /// </summary>
        public Dictionary<ushort, (My_CAM_Table1_LineEntry Line, INDEX IndexID)> Lines { get; }
        
        /// <summary>
        /// Id para ser usado para adicionar novas linhas table1;
        /// </summary>
        public ushort IdForNewLine = 1;

        public My_CAM_Table1_FilePart(ZFile_CAM_Archive parent)
        {
            Parent = parent;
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

            AdvancedProps = new AdvancedProps_CAM_Table1();
            _ = new Set_Base_AdvancedProps<My_CAM_Table1_LineEntry>((ushort ID) => Lines[ID].Line, AdvancedProps);
            AdvancedProps.Return_AreaDataID_EntryIndex = Return_AreaDataID_EntryIndex;
            AdvancedProps.Return_CameraDataID_EntryIndex = Return_CameraDataID_EntryIndex;
            AdvancedProps.Set_AreaDataID_EntryIndex = Set_AreaDataID_EntryIndex;
            AdvancedProps.Set_CameraDataID_EntryIndex = Set_CameraDataID_EntryIndex;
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
        public AdvancedProps_CAM_Table1 AdvancedProps { get; }

        //metodos:
        #region metodos para os Nodes

        private unsafe void DefineNodeText(ushort ID, Utf8ToWrite text)
        {
            if (Globals.TreeNodeInHierarchy && Globals.TreeNodeRenderHexValues && Lines.ContainsKey(ID))
            {
                text.WriteBytesHexWithUnderline(Lines[ID].Line.AsSpan());
            }
            else if (Lines.ContainsKey(ID))
            {
                text.WriteText(">:"u8)
                .WriteDec(Lines[ID].IndexID)
                .WriteText("  Dummy: \""u8);

                fixed (byte* ptr = &Lines[ID].Line.Value.Dummy_Padding__CAM_Table1[0]) 
                {
                    ReadOnlySpan<byte> source = new ReadOnlySpan<byte>(ptr, 7);
                    Span<byte> dest = stackalloc byte[15]; // 7 * 2 + 1
                    int len = ConvertASCII.Ascii_To_Utf8_Title(source, dest);
                    text.WriteText(dest.Slice(0, len));
                }

                byte AreaAtt = Lines[ID].Line.Value.AreaAttributes__CAM_Table1;

                  text.WriteText("\"  [0x"u8)
                  .WriteHex(AreaAtt)
                  .WriteText(": "u8);

                bool hasFirst = false;
                foreach (var item in BitflagPropData.ValidFlagslist)
                {
                    if ((AreaAtt & item) == item)
                    {
                        if (hasFirst)
                        {
                            text.WriteText(" | "u8);
                            hasFirst = false;
                        }

                        text.WriteText(BitflagPropData.CAM_AreaAttributes_DIC[item]());
                        hasFirst = true;
                    }
                }
                if (AreaAtt == 0x00)
                {
                    text.WriteText(LangText.Bitflag_None);
                }
                else 
                {
                }

                ushort AreaDataID = Lines[ID].Line.AreaDataLineID;
                ushort CameraDataID = Lines[ID].Line.CameraDataLineID;

                text.WriteText("]  AreaDataID: "u8).WriteDec(AreaDataID);
                if (Parent.CAM_Table2.Lines.ContainsKey(AreaDataID))
                {
                    text.WriteText(" (I_"u8).WriteDec(Parent.CAM_Table2.Lines[AreaDataID].IndexID).WriteText(")"u8);
                }

                text.WriteText("  CameraDataID: "u8).WriteDec(CameraDataID);
                if (Parent.CAM_Table3.Lines.ContainsKey(CameraDataID))
                {
                    text.WriteText(" (I_"u8).WriteDec(Parent.CAM_Table3.Lines[CameraDataID].IndexID).WriteText(")"u8);
                }

                text.WriteText("   (CAM TABLE 1)  {InID: "u8).WriteDec(ID).WriteText("}"u8);
            }
            else
            {
                text.WriteText("CAM TABLE 1 Error Internal Line ID "u8).WriteDec(ID);
            }
        }

        private void DefineFakeNodeText(ushort ID, Utf8ToWrite text)
        {
            // aqui é sempre uma linha
        }

        private SysVector4 GetNodeColor(ushort ID)
        {
            if (!Globals.RenderFileCAM)
            {
                return MyStyle.NodeColorHided;
            }
            return MyStyle.NodeColorEntry;
        }

        private ushort AddNewLineID(byte initType)
        {
            ushort newID = Utils.GetNewIdForNewLine(ref IdForNewLine, () => Lines);
            INDEX newIndexID = IndexUtils.GetNewValidIndexID(Lines);

            byte[] content = [];
            Lines.Add(newID, (new My_CAM_Table1_LineEntry(newID, GetEndianness, GetRe4Version, content), newIndexID ));
            return newID;
        }

        private void RemoveLineID(ushort ID)
        {
            Lines.Remove(ID);
        }

        private void OnNodeChange()
        {
            IndexUtils.OnNodeChange(Lines, Parent.MyContainer.NodeCAM_Table1);
        }

        #endregion

        #region Adv props

        private INDEX? Return_AreaDataID_EntryIndex(ushort InternalID)
        {
            if (Lines.ContainsKey(InternalID) && Parent.CAM_Table2.Lines.ContainsKey(Lines[InternalID].Line.AreaDataLineID))
            {
                return Parent.CAM_Table2.Lines[Lines[InternalID].Line.AreaDataLineID].IndexID;
            }
            return null;
        }

        private void Set_AreaDataID_EntryIndex(ushort InternalID, INDEX? newIndex)
        {
            if (newIndex.HasValue && Lines.ContainsKey(InternalID) && Parent.MyContainer.NodeCAM_Table2.Items.Count > newIndex.Value)
            {
                Lines[InternalID].Line.AreaDataLineID = Parent.MyContainer.NodeCAM_Table2.Items[newIndex.Value].ObjLineRef;
            }
        }

        private INDEX? Return_CameraDataID_EntryIndex(ushort InternalID)
        {
            if (Lines.ContainsKey(InternalID) && Parent.CAM_Table3.Lines.ContainsKey(Lines[InternalID].Line.CameraDataLineID))
            {
                return Parent.CAM_Table3.Lines[Lines[InternalID].Line.CameraDataLineID].IndexID;
            }
            return null;
        }

        private void Set_CameraDataID_EntryIndex(ushort InternalID, INDEX? newIndex)
        {
            if (newIndex.HasValue && Lines.ContainsKey(InternalID) && Parent.MyContainer.NodeCAM_Table3.Items.Count > newIndex.Value)
            {
                Lines[InternalID].Line.CameraDataLineID = Parent.MyContainer.NodeCAM_Table3.Items[newIndex.Value].ObjLineRef;
            }
        }

        #endregion

        public IsDataContent GetPropDataSource(ushort LineID)
        {
            return new My_CAM_Table1_DataContent(text => DefineNodeText(LineID, text), Lines[LineID].Line, AdvancedProps);
        }
    }

    public sealed unsafe class My_CAM_Table1_LineEntry : Box<My_CAM_Table1_CamCuts_LineStruct>, IZ__Line
    {
        private const ushort LINE_LENGTH = ZFileConsts.LineArrayLength_CAM_TABLE_1;

        public ushort InternalLineID { get; }

        public Endianness GetEndianness { get; }

        public IsRe4Version4 GetRe4Version4 { get; }


        public ushort AreaDataLineID;
        public ushort CameraDataLineID;
        

        public unsafe My_CAM_Table1_LineEntry(ushort InternalLineID, Endianness Endianness, IsRe4Version4 Re4Version, ReadOnlySpan<byte> init)
        {
            this.InternalLineID = InternalLineID;
            GetEndianness = Endianness;
            GetRe4Version4 = Re4Version;
            Z__SetLine_AnyOffset(0, init);
        }

        #region full line

        public ReadOnlySpan<byte> AsSpan()
        {
            return MemoryMarshal.CreateReadOnlySpan(ref Unsafe.AsRef(in Value.FullArray[0]), LINE_LENGTH);
        }

        public int Z__ReturnLineHasFillMe(Span<byte> fillMe)
        {
            for (int i = 0; i < LINE_LENGTH && i < fillMe.Length; i++)
            {
                fillMe[i] = Value.FullArray[i];
            }
            return LINE_LENGTH;
        }

        public byte[] Z__ReturnLineClone()
        {
            byte[] arr = new byte[LINE_LENGTH];
            for (int i = 0; i < LINE_LENGTH; i++)
            {
                arr[i] = Value.FullArray[i];
            }
            return arr;
        }

        public int Z__ReturnLine_AnyOffset(int offsetStart, Span<byte> fillMeToGet)
        {
            int counter = 0;
            for (int i = offsetStart, j = 0; i < LINE_LENGTH && i < offsetStart + fillMeToGet.Length; i++, j++)
            {
                fillMeToGet[j] = Value.FullArray[i];
                counter++;
            }
            return counter;
        }

        public int Z__SetLine_AnyOffset(int offsetStart, ReadOnlySpan<byte> contentToSet)
        {
            int counter = 0;
            for (int i = offsetStart, j = 0; i < offsetStart + contentToSet.Length && i < LINE_LENGTH; i++, j++)
            {
                Value.FullArray[i] = contentToSet[j];
                counter++;
            }
            return counter;
        }

        #endregion
    }

 
    public sealed class My_CAM_Table2_FilePart
    {
        private readonly ZFile_CAM_Archive Parent;
        
        public IsRe4Version4 GetRe4Version { get => Parent.GetRe4Version; }
        public Endianness GetEndianness { get => Parent.GetEndianness; }

        /// <summary>
        /// <para>InternalID, (Conteudo Table 2, IndexID)</para>
        /// </summary>
        public Dictionary<ushort/*InternalID*/, (My_CAM_Table2_LineEntry Line, INDEX IndexID)> Lines { get; }

        /// <summary>
        /// Dictionary|ONFSETID/*Vertices_OnfsetID*/, List|ushort|/*Table2_InternalID_List*/| usado para saber quais Lines usam um Vertices_OnfsetID expecifico
        /// </summary>
        public Dictionary<ONFSETID/*Vertices_OnfsetID*/, List<ushort>/*Table2_InternalID_List*/> InvDic { get; }

        /// <summary>
        /// Id para ser usado para adicionar novas linhas table2;
        /// </summary>
        public ushort IdForNewLine = 1;

        public My_CAM_Table2_FilePart(ZFile_CAM_Archive parent)
        {
            Parent = parent;
            Lines = [];
            InvDic = [];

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

            AdvancedProps = new AdvancedProps_CAM_Table2();
            _ = new Set_Base_AdvancedProps<My_CAM_Table2_LineEntry>((ushort ID) => Lines[ID].Line, AdvancedProps);
            AdvancedProps.GetVerticesCountToDisplay = GetVerticesCountToDisplay;
            AdvancedProps.Return_Vertices_OnfsetID = Return_Vertices_OnfsetID;
            AdvancedProps.Set_Vertices_OnfsetID = Set_Vertices_OnfsetID;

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

            MethodsForGL = new My_CAM_Table2_MethodsForGL
            {
                VerticesCount = VerticesCount,
                PointPositionGL = PointPositionGL,
                WallPositionGL = WallPositionGL,
                WallDownPartGL = WallDownPartGL,
                WallUpPartGL = WallUpPartGL,
                GetVecOnfsetID = GetVecOnfsetID,
            };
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
        public AdvancedProps_CAM_Table2 AdvancedProps { get; }

        /// <summary>
        ///  classe com os metodos responsaveis pela movimentação dos objetos e da camera
        /// </summary>
        public NodeMoveMethods MoveMethods { get; }

        /// <summary>
        /// Metodos para o GL
        /// </summary>
        public My_CAM_Table2_MethodsForGL MethodsForGL { get; }

        //metodos:

        #region metodos para os Nodes

        // texto do treeNode
        private unsafe void DefineNodeText(ushort ID, Utf8ToWrite text)
        {
            if (Globals.TreeNodeInHierarchy && Globals.TreeNodeRenderHexValues && Lines.ContainsKey(ID))
            {
                text.WriteBytesHexWithUnderline(Lines[ID].Line.AsSpan());
            }
            else if (Lines.ContainsKey(ID))
            {
                text.WriteText(">:"u8).WriteDec(Lines[ID].IndexID)
                    .WriteText("  ["u8).WriteHex(Lines[ID].Line.Value.Enabled__CAM_Table2)
                    .WriteText("]["u8).WriteHex(Lines[ID].Line.Value.Number_Index__CAM_Table2)
                    .WriteText("]["u8).WriteHex(Lines[ID].Line.Value.Suffix__CAM_Table2);

                byte AreaAtt = Lines[ID].Line.Value.AreaAttributes__CAM_Table2;

                text.WriteText("]  [0x"u8)
                .WriteHex(AreaAtt)
                .WriteText(": "u8);

                {

                    bool hasFirst = false;
                    foreach (var item in BitflagPropData.ValidFlagslist)
                    {
                        if ((AreaAtt & item) == item)
                        {
                            if (hasFirst)
                            {
                                text.WriteText(" | "u8);
                                hasFirst = false;
                            }

                            text.WriteText(BitflagPropData.CAM_AreaAttributes_DIC[item]());
                            hasFirst = true;
                        }
                    }
                    if (AreaAtt == 0x00)
                    {
                        text.WriteText(LangText.Bitflag_None);
                    }
                    else
                    {
                    }

                }


                text.WriteText("] ("u8).WriteFloatR(Lines[ID].Line.Value.Direction__CAM_Table2.GetFloat(GetEndianness));

                byte CharaTar = Lines[ID].Line.Value.CharacterTarget_Type__CAM_Table2;

                text.WriteText(")  [0x"u8)
                .WriteHex(CharaTar)
                .WriteText(": "u8);

                {

                    bool hasFirst = false;
                    foreach (var item in BitflagPropData.ValidFlagslist)
                    {
                        if ((CharaTar & item) == item)
                        {
                            if (hasFirst)
                            {
                                text.WriteText(" | "u8);
                                hasFirst = false;
                            }

                            text.WriteText(BitflagPropData.CAM_CharacterTarget_DIC[item]());
                            hasFirst = true;
                        }
                    }
                    if (CharaTar == 0x00)
                    {
                        text.WriteText(LangText.Bitflag_None);
                    }
                    else
                    {
                    }

                }

                text.WriteText("]  ["u8).WriteHex(Lines[ID].Line.Value.AreaAddress_Type__CAM_Table2);

                text.WriteText("]  VecOnfsetID: "u8).WriteDec(Lines[ID].Line.Vertices_OnfsetID);

                int? vcount = GetVerticesCountToDisplay(Lines[ID].Line.Vertices_OnfsetID);

                text.WriteText("  VecCount: "u8);
                if (vcount.HasValue)
                {
                    text.WriteDec(vcount.Value);
                }
                else 
                {
                    text.WriteText("?"u8);
                }

                text.WriteText("  (CAM TABLE 2)  {InID: "u8).WriteDec(ID).WriteText("}"u8)
                    .WriteText("  Dummy: \""u8);

                fixed (byte* ptr = &Lines[ID].Line.Value.Dummy_Padding__CAM_Table2[0])
                {
                    ReadOnlySpan<byte> source = new ReadOnlySpan<byte>(ptr, 22);
                    Span<byte> dest = stackalloc byte[43]; // 22 * 2 + 1
                    int len = ConvertASCII.Ascii_To_Utf8_Title(source, dest);
                    text.WriteText(dest.Slice(0, len));
                }

            }
            else
            {
                text.WriteText("CAM TABLE 2 Error Internal Line ID "u8).WriteDec(ID);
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
            if (!Globals.RenderFileCAM || !Globals.RenderCamTriggerZone)
            {
                return MyStyle.NodeColorHided;
            }
            return MyStyle.NodeColorEntry;
        }

        private class GetFirstIndexList(My_CAM_Table2_FilePart table2) : IEnumerable<byte>
        {
            public IEnumerator<byte> GetEnumerator()
            {
                if (table2.Lines.Count == 0)
                {
                    yield return 0;
                }
                else
                {
                    foreach (var it in table2.Lines)
                    {
                        yield return (byte)it.Value.Line.Value.Number_Index__CAM_Table2;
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
            INDEX newIndexID = IndexUtils.GetNewValidIndexID(Lines);

            byte newFirstIndex = new GetFirstIndexList(this).Max();

            if (newFirstIndex != byte.MaxValue)
            {
                newFirstIndex++;
            }

            My_CAM_Table2_AreaData_LineStruct lineStruct = new My_CAM_Table2_AreaData_LineStruct();
            lineStruct.Enabled__CAM_Table2 = 0x01;
            lineStruct.Number_Index__CAM_Table2 = (sbyte)newFirstIndex;
            lineStruct.AreaAddress_Type__CAM_Table2 = 0xFF;

            var content = MemoryMarshal.CreateReadOnlySpan(ref lineStruct.FullArray[0], 40);

            Lines.Add(newID, (new My_CAM_Table2_LineEntry(newID, GetEndianness, GetRe4Version, content), newIndexID));
            if (InvDic.ContainsKey(0))
            {
                InvDic[0].Add(newID);
            }
            else
            {
                InvDic[0] = [newID];
            }
            return newID;
        }

        private void RemoveLineID(ushort ID)
        {
            ONFSETID? onfsetID = Lines?[ID].Line.Vertices_OnfsetID;
            if (onfsetID.HasValue && InvDic.ContainsKey(onfsetID.Value))
            {
                InvDic[onfsetID.Value].Remove(ID);
                if (InvDic[onfsetID.Value].Count == 0)
                {
                    InvDic.Remove(onfsetID.Value);
                }
            }
            Lines.Remove(ID);

        }

        private void OnNodeChange()
        {
            IndexUtils.OnNodeChange(Lines, Parent.MyContainer.NodeCAM_Table2);
        }

        #endregion

        #region adv props
        private int? GetVerticesCountToDisplay(ONFSETID Vertices_OnfsetID) 
        {
            if (Vertices_OnfsetID == 0) { return null; }

            if (Parent.CAM_TriggerZone_Points.InvDic.TryGetValue(Vertices_OnfsetID, out var value))
            {
                return value.Count;
            }
            return null;
        }

        private ONFSETID Return_Vertices_OnfsetID(ushort InternalID) 
        {
            return Lines[InternalID].Line.Vertices_OnfsetID;
        }

        private void Set_Vertices_OnfsetID(ushort InternalID, ONFSETID New_Vertices_OnfsetID)
        {
            ONFSETID oldValue = Lines[InternalID].Line.Vertices_OnfsetID;
            Lines[InternalID].Line.Vertices_OnfsetID = New_Vertices_OnfsetID;

            if (InvDic.ContainsKey(oldValue))
            {
                InvDic[oldValue].Remove(InternalID);
                if (InvDic[oldValue].Count == 0)
                {
                    InvDic.Remove(oldValue);
                }
            }

            if (InvDic.ContainsKey(New_Vertices_OnfsetID))
            {
                InvDic[New_Vertices_OnfsetID].Add(InternalID);
            }
            else
            {
                InvDic[New_Vertices_OnfsetID] = [InternalID];
            }
        }

        #endregion

        #region metodos para o GL

        private ONFSETID GetVecOnfsetID(ushort InternalID)
        {
            return Lines[InternalID].Line.Vertices_OnfsetID;
        }

        private int VerticesCount(ushort InternalID) 
        {
            if (Lines[InternalID].Line.Vertices_OnfsetID == 0) { return 0; }

            if (Parent.CAM_TriggerZone_Points.InvDic.TryGetValue(Lines[InternalID].Line.Vertices_OnfsetID, out var value))
            {
                return value.Count;
            }
            return 0;
        }

        private OtkVector3 PointPositionGL(ushort InternalID, int Index) 
        {
            if (Parent.CAM_TriggerZone_Points.InvDic.TryGetValue(Lines[InternalID].Line.Vertices_OnfsetID, out var value) && value.Count > Index)
            {
                var (X, Y, Z) = Parent.CAM_TriggerZone_Points.Vertices[value[Index]];
                return new OtkVector3(X / 100f, Y / 100f, Z / 100f);
            }
            return OtkVector3.Zero;
        }

        private (OtkVector3 max, OtkVector3 min) ParcialWallPositionGL(List<ushort> PList, int Index, float Ymin, float Ymax)
        {
            var v1 = Parent.CAM_TriggerZone_Points.Vertices[PList[Index]];
            var v2 = Parent.CAM_TriggerZone_Points.Vertices[PList[0]];
            if (Index + 1 < PList.Count)
            {
                v2 = Parent.CAM_TriggerZone_Points.Vertices[PList[Index + 1]];
            }
            OtkVector3 min = new OtkVector3(v1.X / 100f, Ymin / 100f, v1.Z / 100f);
            OtkVector3 max = new OtkVector3(v2.X / 100f, Ymax / 100f, v2.Z / 100f);

            return (max, min);
        }

        private (OtkVector3 max, OtkVector3 min) WallPositionGL(ushort InternalID, int Index) 
        {
            float Ymin = Lines[InternalID].Line.Value.Floor__CAM_Table2.GetFloat(GetEndianness);
            float Ymax = Lines[InternalID].Line.Value.Floor__CAM_Table2.GetFloat(GetEndianness) + Lines[InternalID].Line.Value.Height__CAM_Table2.GetFloat(GetEndianness);

            if (Parent.CAM_TriggerZone_Points.InvDic.TryGetValue(Lines[InternalID].Line.Vertices_OnfsetID, out var value))
            {
                return ParcialWallPositionGL(value, Index, Ymin, Ymax);
            }

            return (OtkVector3.Zero, OtkVector3.Zero);
        }

        private (OtkVector3 max, OtkVector3 min) WallDownPartGL(ushort InternalID, int Index)
        {
            float Ymin = Lines[InternalID].Line.Value.Floor__CAM_Table2.GetFloat(GetEndianness);
            float Ymax = Lines[InternalID].Line.Value.Floor__CAM_Table2.GetFloat(GetEndianness) + (Lines[InternalID].Line.Value.Height__CAM_Table2.GetFloat(GetEndianness) / 2);

            if (Parent.CAM_TriggerZone_Points.InvDic.TryGetValue(Lines[InternalID].Line.Vertices_OnfsetID, out var value))
            {
                return ParcialWallPositionGL(value, Index, Ymin, Ymax);
            }

            return (OtkVector3.Zero, OtkVector3.Zero);
        }

        private (OtkVector3 max, OtkVector3 min) WallUpPartGL(ushort InternalID, int Index)
        {
            float Ymin = Lines[InternalID].Line.Value.Floor__CAM_Table2.GetFloat(GetEndianness) + (Lines[InternalID].Line.Value.Height__CAM_Table2.GetFloat(GetEndianness) / 2f);
            float Ymax = Lines[InternalID].Line.Value.Floor__CAM_Table2.GetFloat(GetEndianness) + Lines[InternalID].Line.Value.Height__CAM_Table2.GetFloat(GetEndianness);

            if (Parent.CAM_TriggerZone_Points.InvDic.TryGetValue(Lines[InternalID].Line.Vertices_OnfsetID, out var value))
            {
                return ParcialWallPositionGL(value, Index, Ymin, Ymax);
            }

            return (OtkVector3.Zero, OtkVector3.Zero);
        }

        #endregion

        #region motodos para o move control
        private OtkVector3 GetObjPostion_ToCamera(ushort ID, SubObjType SubObj)
        {
            if (SubObj == SubObjType.MAIN_OBJ)
            {
                var count = VerticesCount(ID);
                OtkVector3 center = OtkVector3.Zero;
                for (int i = 0; i < count; i++)
                {
                    center += PointPositionGL(ID, i);
                }
                center /= count;
                center.Y = Lines[ID].Line.Value.Floor__CAM_Table2.GetFloat(GetEndianness) / 100f; // floor
                Utils.ToCameraCheckValue(ref center);
                return center;
            }
            return OtkVector3.Zero;
        }

        private SelectedSubObjType ReturnAllowedSubObjType(ushort ID)
        {
            return SelectedSubObjType.MAIN_OBJ;
        }

        private (MoveCombo combo, MoveCapacity capacity) ReturnMoveCapacity(ushort ID, SelectedSubObjType selecteds)
        {
            return (MoveCombo.Node_CAM_ZONE, MoveCapacity.__HasPosition | MoveCapacity.__HasTzHeight | MoveCapacity.__CAM_ZONE);
        }

        private OtkVector3 ReturnVector3ToMove(ushort ID, WhatToMove move, SubObjToEdit subObj)
        {
            if (move == WhatToMove.POSITION && subObj == SubObjToEdit.MAIN_OBJ)
            {
                var count = VerticesCount(ID);
                OtkVector3 center = OtkVector3.Zero;
                for (int i = 0; i < count; i++)
                {
                    center += PointPositionGL(ID, i);
                }
                center /= count;
                center.Y = Lines[ID].Line.Value.Floor__CAM_Table2.GetFloat(GetEndianness) / 100f; // floor
                Utils.ToMoveCheckLimits(ref center);
                return center;
            }

            return OtkVector3.Zero;
        }

        private void SetVector3ToMove(ushort ID, WhatToMove move, SelectedSubObjType subObj, bool IsRelative, OtkVector3 value)
        {
            bool enable = true;

            if (Lines[ID].Line.Vertices_OnfsetID == 0 || InvDic.ContainsKey(Lines[ID].Line.Vertices_OnfsetID) == false)
            {
                enable = false;
            }
            else if (InvDic.ContainsKey(Lines[ID].Line.Vertices_OnfsetID) && InvDic[Lines[ID].Line.Vertices_OnfsetID].Count > 1)
            {
                int hashCount = 0;
                bool isFirst = false;
                bool isThisTheFist = false;
                for (int i = 0; i < InvDic[Lines[ID].Line.Vertices_OnfsetID].Count; i++)
                {
                    ushort inID = InvDic[Lines[ID].Line.Vertices_OnfsetID][i];
                    int hash = (int)(((uint)GroupType.CAM_Table2 * 0x10000) + inID);
                    if (SceneManager.SelectedTreeView.SelectedNodes.ContainsKey(hash))
                    {
                        hashCount++;
                        if (isFirst == false)
                        {
                            if (inID == ID)
                            {
                                isThisTheFist = true;
                            }
                            isFirst = true;
                        }
                    }
                }
                enable = hashCount < 2; // se tiver dois ou mais selecionado pode dar problema
                if (isThisTheFist)
                {
                    enable = true;
                }

            }

            if (move == WhatToMove.POSITION && subObj == SelectedSubObjType.MAIN_OBJ)
            {
                if (enable && Parent.CAM_TriggerZone_Points.InvDic.ContainsKey(Lines[ID].Line.Vertices_OnfsetID) && Lines[ID].Line.Vertices_OnfsetID != 0)
                {
                    OtkVector3 oldCenter = OtkVector3.Zero;
                    if (IsRelative == false)
                    {
                        var count = VerticesCount(ID);
                        for (int i = 0; i < count; i++)
                        {
                            oldCenter += PointPositionGL(ID, i);
                        }
                        oldCenter /= count;
                        oldCenter.Y = Lines[ID].Line.Value.Floor__CAM_Table2.GetFloat(GetEndianness) / 100f; //floor
                        Utils.ToMoveCheckLimits(ref oldCenter);
                    }

                    var list = Parent.CAM_TriggerZone_Points.InvDic[Lines[ID].Line.Vertices_OnfsetID];

                    for (int index = 0; index < list.Count; index++)
                    {
                        if (Parent.CAM_TriggerZone_Points.Vertices.ContainsKey(list[index]))
                        {
                            var pos = Parent.CAM_TriggerZone_Points.Vertices[list[index]];

                            if (IsRelative)
                            {
                                pos.X += (value.X * 100f);
                                pos.Y += (value.Y * 100f);
                                pos.Z += (value.Z * 100f);
                            }
                            else 
                            {
                                OtkVector3 relativePos = value - oldCenter;
                                pos.X += (relativePos.X * 100f);
                                pos.Y += (relativePos.Y * 100f);
                                pos.Z += (relativePos.Z * 100f);
                            }

                            Parent.CAM_TriggerZone_Points.Vertices[list[index]] = pos;
                        }
                    }
                }

                // posY
                float floor;
                if (IsRelative)
                {
                    floor = Lines[ID].Line.Value.Floor__CAM_Table2.GetFloat(GetEndianness) + (value.Y * 100f);
                }
                else
                {
                    floor = (value.Y * 100f);
                }
                Utils.ToMoveCheckLimits(ref floor);
                Lines[ID].Line.Value.Floor__CAM_Table2.SetFloat(floor, GetEndianness);

            }

            else if (move == WhatToMove.SCALE && subObj == SelectedSubObjType.MAIN_OBJ && IsRelative)
            {
                //height
                if (value.Y != 0)
                {
                    float height = Lines[ID].Line.Value.Height__CAM_Table2.GetFloat(GetEndianness) + (value.Y * 100f);
                    Lines[ID].Line.Value.Height__CAM_Table2.SetFloat(height, GetEndianness);
                }
                
                // sides
                if (value.Z != 0 && enable)
                {
                    float sensitivity = -value.Z;

                    Parent.CAM_TriggerZone_Points.InvDic.TryGetValue(Lines[ID].Line.Vertices_OnfsetID, out var list); 

                    bool isInvalid = list?.Count < 3;
                    if (list == null) { isInvalid = true; }
                    if (Lines[ID].Line.Vertices_OnfsetID == 0) { isInvalid = true; }

                    for (int index = 1; index < list?.Count; index++)
                    {
                        if (Parent.CAM_TriggerZone_Points.Vertices.ContainsKey(list[index]) == false)
                        {
                            isInvalid = true;
                            break;
                        }
                    }

                    if (isInvalid == false)
                    {
                        OtkVector3 tempPos = Parent.CAM_TriggerZone_Points.Vertices[list[0]];
                        OtkVector3 pos0 = tempPos;

                        for (int index = 1; index < list.Count; index++)
                        {
                            OtkVector3 currentpos0 = Parent.CAM_TriggerZone_Points.Vertices[list[index -1]];
                            OtkVector3 currentpos1 = Parent.CAM_TriggerZone_Points.Vertices[list[index]];
                            OtkVector3 savedPos = currentpos1;

                            MoveObj.MoveZoneWallScale(ref currentpos0, ref currentpos1, sensitivity, tempPos, currentpos1);

                            Utils.ToMoveCheckLimits(ref currentpos1);
                            Utils.ToMoveCheckLimits(ref currentpos0);

                            Parent.CAM_TriggerZone_Points.Vertices[list[index]] = (currentpos1.X, currentpos1.Y, currentpos1.Z);
                            Parent.CAM_TriggerZone_Points.Vertices[list[index - 1]] = (currentpos0.X, currentpos0.Y, currentpos0.Z);

                            tempPos = savedPos;
                        }

                        OtkVector3 lastpos0 = Parent.CAM_TriggerZone_Points.Vertices[list[0]];
                        OtkVector3 lastposLast = Parent.CAM_TriggerZone_Points.Vertices[list[^1]];

                        MoveObj.MoveZoneWallScale(ref lastposLast, ref lastpos0, sensitivity, tempPos, pos0);
                        
                        Utils.ToMoveCheckLimits(ref lastposLast);
                        Utils.ToMoveCheckLimits(ref lastpos0);

                        Parent.CAM_TriggerZone_Points.Vertices[list[^1]] = (lastposLast.X, lastposLast.Y, lastposLast.Z);
                        Parent.CAM_TriggerZone_Points.Vertices[list[0]] = (lastpos0.X, lastpos0.Y, lastpos0.Z);
                    }

                    if (float.IsNaN(value.Z) == false && float.IsInfinity(value.Z) == false && MoveGizmoManager.SharedScale_One_Per_Frame == false)
                    {
                        MoveGizmoManager.SharedScale.Z += value.Z;
                        MoveGizmoManager.SharedScale_One_Per_Frame = true;
                    }
                }

            }

            else if (move == WhatToMove.ANGLE && subObj == SelectedSubObjType.MAIN_OBJ && IsRelative)
            {
                if (enable && Parent.CAM_TriggerZone_Points.InvDic.ContainsKey(Lines[ID].Line.Vertices_OnfsetID) && Lines[ID].Line.Vertices_OnfsetID != 0)
                {
                    OtkMatrix4 rotation = OtkMatrix4.CreateRotationY(value.Y);

                    OtkVector3 savedCenter = OtkVector3.Zero;
                    var count = VerticesCount(ID);
                    for (int i = 0; i < count; i++)
                    {
                        savedCenter += PointPositionGL(ID, i);
                    }
                    savedCenter /= count;
                    savedCenter *= 100f;
                    Utils.ToMoveCheckLimits(ref savedCenter);

                    var list = Parent.CAM_TriggerZone_Points.InvDic[Lines[ID].Line.Vertices_OnfsetID];

                    for (int index = 0; index < list.Count; index++)
                    {
                        if (Parent.CAM_TriggerZone_Points.Vertices.ContainsKey(list[index]))
                        {
                            var pos = Parent.CAM_TriggerZone_Points.Vertices[list[index]];

                            var newpos = (new OtkVector4(pos - savedCenter, 1) * rotation).Xyz + savedCenter;

                            Utils.ToMoveCheckLimits(ref newpos);

                            Parent.CAM_TriggerZone_Points.Vertices[list[index]] = (newpos.X, pos.Y, newpos.Z);
                        }
                    }
                }

            }

        }

        private OtkMatrix4 ReturnMatrix4ToGizmo(ushort ID, SubObjToEdit subObj) 
        {
            if (subObj == SubObjToEdit.MAIN_OBJ)
            {
                var count = VerticesCount(ID);
                OtkVector3 center = OtkVector3.Zero;
                for (int i = 0; i < count; i++)
                {
                    center += PointPositionGL(ID, i);
                }
                center /= count;
                center.Y = Lines[ID].Line.Value.Floor__CAM_Table2.GetFloat(GetEndianness) / 100f; //floor
                Utils.ToMoveCheckLimits(ref center);

                OtkVector3 scale = OtkVector3.One;
                scale.Y = Lines[ID].Line.Value.Height__CAM_Table2.GetFloat(GetEndianness) / 100f;
                scale.Z = MoveGizmoManager.SharedScale.Z;
                Utils.ToMoveCheckLimits(ref scale);

                return OtkMatrix4.CreateScale(scale) * OtkMatrix4.CreateTranslation(center);
            }

            return OtkMatrix4.Identity;
        }

        #endregion

        public IsDataContent GetPropDataSource(ushort LineID)
        {
            return new My_CAM_Table2_DataContent((text) => DefineNodeText(LineID, text), Lines[LineID].Line, AdvancedProps);
        }
    }

    public sealed unsafe class My_CAM_Table2_LineEntry : Box<My_CAM_Table2_AreaData_LineStruct>, IZ__Line
    {
        private const int LINE_LENGTH = ZFileConsts.LineArrayLength_CAM_TABLE_2;

        public ushort InternalLineID { get; }

        public Endianness GetEndianness { get; }

        public IsRe4Version4 GetRe4Version4 { get; }

        public ONFSETID Vertices_OnfsetID;

        public unsafe My_CAM_Table2_LineEntry(ushort InternalLineID, Endianness Endianness, IsRe4Version4 Re4Version, ReadOnlySpan<byte> init)
        {
            this.InternalLineID = InternalLineID;
            GetEndianness = Endianness;
            GetRe4Version4 = Re4Version;
            Z__SetLine_AnyOffset(0, init);
        }

        #region full line

        public ReadOnlySpan<byte> AsSpan()
        {
            return MemoryMarshal.CreateReadOnlySpan(ref Unsafe.AsRef(in Value.FullArray[0]), LINE_LENGTH);
        }

        public int Z__ReturnLineHasFillMe(Span<byte> fillMe)
        {
            for (int i = 0; i < LINE_LENGTH && i < fillMe.Length; i++)
            {
                fillMe[i] = Value.FullArray[i];
            }
            return LINE_LENGTH;
        }

        public byte[] Z__ReturnLineClone()
        {
            byte[] arr = new byte[LINE_LENGTH];
            for (int i = 0; i < LINE_LENGTH; i++)
            {
                arr[i] = Value.FullArray[i];
            }
            return arr;
        }

        public int Z__ReturnLine_AnyOffset(int offsetStart, Span<byte> fillMeToGet)
        {
            int counter = 0;
            for (int i = offsetStart, j = 0; i < LINE_LENGTH && i < offsetStart + fillMeToGet.Length; i++, j++)
            {
                fillMeToGet[j] = Value.FullArray[i];
                counter++;
            }
            return counter;
        }

        public int Z__SetLine_AnyOffset(int offsetStart, ReadOnlySpan<byte> contentToSet)
        {
            int counter = 0;
            for (int i = offsetStart, j = 0; i < offsetStart + contentToSet.Length && i < LINE_LENGTH; i++, j++)
            {
                Value.FullArray[i] = contentToSet[j];
                counter++;
            }
            return counter;
        }

        #endregion
    }


    public sealed class My_CAM_TriggerZone_Points 
    {

        private readonly ZFile_CAM_Archive Parent;

        public IsRe4Version4 GetRe4Version { get => Parent.GetRe4Version; }
        public Endianness GetEndianness { get => Parent.GetEndianness; }

        /// <summary>
        /// Dictionary|ushort/*PointInternalID*/, (ONFSETID VerticesOnfSetID, int Index)| Entry
        /// </summary>
        public Dictionary<ushort/*PointInternalID*/, (ONFSETID VerticesOnfSetID, int Index)> Entry { get; }

        /// <summary>
        /// Dictionary|ONFSETID/*VerticesOnfSetID*/, List|ushort|/*VerticesList*/| InvDic
        /// </summary>
        public Dictionary<ONFSETID/*VerticesOnfSetID*/, List<ushort>/*VerticesList*/> InvDic { get; }

        /// <summary>
        /// Dictionary|ushort/*PointInternalID*/, (float X, float Y, float Z)| Vertices
        /// </summary>
        public Dictionary<ushort/*PointInternalID*/, (float X, float Y, float Z)> Vertices { get; }


        /// <summary>
        /// Id para ser usado para adicionar novas linhas;
        /// </summary>
        public ushort IdForNewLine = 1;

        public My_CAM_TriggerZone_Points(ZFile_CAM_Archive parent)
        {
            Parent = parent;
            Entry = [];
            InvDic = [];
            Vertices = [];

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
                ReturnAllowedSubObjType = ReturnAllowedSubObjType,
            };

            ChangeAmountCallbackMethods = new NodeChangeAmountCallbackMethods
            {
                OnDeleteNode = OnNodeChange,
                OnMoveNode = OnNodeChange
            };

            MethodsForGL = new My_CAM_TriggerZone_Points_MethodsForGL
            {
                GetPointInternalID = GetPointInternalID,
                GetPointNodeHashCodeID = GetPointNodeHashCodeID,
                GetPointPositionGL = GetPointPositionGL,
            };

            AdvancedProps = new AdvancedProps_CAM_TRIGGERZONE_POINT();
            _ = new Set_None_AdvancedProps(AdvancedProps);
            AdvancedProps.ReturnX = ReturnX;
            AdvancedProps.ReturnY = ReturnY;
            AdvancedProps.ReturnZ = ReturnZ;
            AdvancedProps.SetX = SetX;
            AdvancedProps.SetY = SetY;
            AdvancedProps.SetZ = SetZ;
            AdvancedProps.ReturnVerticesOnfSetID = ReturnVerticesOnfSetID;
            AdvancedProps.SetVerticesOnfSetID = SetVerticesOnfSetID;
            AdvancedProps.ReturnEntryIndex = ReturnEntryIndex;
        }


        /// <summary>
        /// classe com os metodos responsaveis pelo oque sera exibido no node;
        /// </summary>
        public NodeDisplayMethods DisplayMethods { get; private set; }

        /// <summary>
        ///  classe com os metodos responsaveis pela movimentação dos objetos e da camera
        /// </summary>
        public NodeMoveMethods MoveMethods { get; private set; }

        /// <summary>
        /// Classe com os metodos responsaveis para adicinar e remover linhas/lines
        /// </summary>
        public NodeChangeAmountMethods ChangeAmountMethods { get; private set; }

        /// <summary>
        /// classe com os metodos usado para arrumar os index (ordem) das entrys
        /// </summary>
        public NodeChangeAmountCallbackMethods ChangeAmountCallbackMethods { get; }

        /// <summary>
        /// Metodos para o GL
        /// </summary>
        public My_CAM_TriggerZone_Points_MethodsForGL MethodsForGL { get; private set; }

        /// <summary>
        /// metodo para as propriedades avançadas
        /// </summary>
        public AdvancedProps_CAM_TRIGGERZONE_POINT AdvancedProps { get; }


        #region metodos para os Nodes

        // texto do treeNode
        private void DefineNodeText(ushort ID, Utf8ToWrite text)
        {
            if (Entry.ContainsKey(ID))
            {
                text.WriteText("CAM TriggerZone Point ("u8)
                    .WriteDec(Entry[ID].VerticesOnfSetID)
                    .WriteText(" / "u8)
                    .WriteDec(Entry[ID].Index)
                    .WriteText(")  {InID: "u8)
                    .WriteDec(ID)
                    .WriteText("}  (x: "u8)
                    .WriteFloatR(Vertices[ID].X)
                    .WriteText(", y: ")
                    .WriteFloatR(Vertices[ID].Y)
                    .WriteText(", z: ")
                    .WriteFloatR(Vertices[ID].Z)
                    .WriteText(")"u8);
            }
            else
            {
                text.WriteText("CAM TriggerZone Point Error Internal Line ID "u8).WriteDec(ID);
            }
        }

        private void DefineFakeNodeText(ushort ID, Utf8ToWrite text)
        {
            // aqui é sempre uma linha
        }

        private SysVector4 GetNodeColor(ushort ID)
        {
            if (!Globals.RenderFileCAM || !Globals.RenderCamTriggerZone)
            {
                return MyStyle.NodeColorHided;
            }
            return MyStyle.NodeColorEntry;
        }

        private ushort AddNewLineID(byte initType)
        {
            ushort newID = Utils.GetNewIdForNewLine(ref IdForNewLine, () => Entry);

            Vertices.Add(newID, (0,0,0));

            ONFSETID OnfID = 0;

            if (InvDic.ContainsKey(OnfID) == false)
            {
                InvDic.Add(OnfID, []);
            }

            InvDic[OnfID].Add(newID);
            int index = InvDic[OnfID].IndexOf(newID);

            Entry.Add(newID, (OnfID, index));

            return newID;
        }

        private void RemoveLineID(ushort ID)
        {
            Vertices.Remove(ID);
            var cont = Entry[ID];
            Entry.Remove(ID);
            InvDic[cont.VerticesOnfSetID].Remove(ID);
            if (InvDic[cont.VerticesOnfSetID].Count == 0)
            {
                InvDic.Remove(cont.VerticesOnfSetID);
            }
        }

        #endregion

        #region metodos para o GL

        private OtkVector3 GetPointPositionGL(ushort PointInternalID) 
        {
            return ((OtkVector3)Vertices[PointInternalID]) / 100f;
        }

        private ushort GetPointInternalID(ONFSETID VerticesOnfSetID, int Index) 
        {
            if (InvDic.TryGetValue(VerticesOnfSetID, out var value) && value.Count > Index)
            {
                return value[Index];
            }

            return 0;
        }

        private int GetPointNodeHashCodeID(ONFSETID VerticesOnfSetID, int Index)
        {
            if (InvDic.TryGetValue(VerticesOnfSetID, out var value) && value.Count > Index)
            {
                return (int)(((uint)GroupType.CAM_TRIGGERZONE_POINT * 0x10000) + value[Index]);
            }

            return 0;
        }

        private int GetPointNodeHashCodeID(ushort PointInternalID)
        {
            return (int)(((uint)GroupType.CAM_TRIGGERZONE_POINT * 0x10000) + PointInternalID);
        }

        #endregion

        #region motodos para o move control
        private OtkVector3 GetObjPostion_ToCamera(ushort ID, SubObjType SubObj)
        {
            if (SubObj == SubObjType.MAIN_OBJ)
            {
                OtkVector3 pos = new OtkVector3(Vertices[ID].X / 100f, Vertices[ID].Y / 100f, Vertices[ID].Z / 100f);
                Utils.ToCameraCheckValue(ref pos);
                return pos;
            }
            else if (SubObj == SubObjType.__SECOND_OBJ)
            {
                OtkVector3 pos = OtkVector3.Zero;

                var entry = Entry[ID];
                if (InvDic.TryGetValue(entry.VerticesOnfSetID, out var list))
                {
                    int nextIndex = 0;

                    if (list.Count > entry.Index + 1)
                    {
                        nextIndex = entry.Index + 1;
                    }
                    // else if (entry.Index + 1 == list.Count) // continua 0

                    Vertices.TryGetValue(list[entry.Index], out var pos0);
                    Vertices.TryGetValue(list[nextIndex], out var pos1);

                    pos = ((OtkVector3)pos0 + (OtkVector3)pos1) / 2f / 100f;
                    Utils.ToCameraCheckValue(ref pos);
                }

                return pos;
            }

            return OtkVector3.Zero;
        }

        private SelectedSubObjType ReturnAllowedSubObjType(ushort ID)
        {
            //     main Obj = TZ Point           second Obj = TZ Wall
            return SelectedSubObjType.MAIN_OBJ | SelectedSubObjType.__SECOND_OBJ;
        }

        private (MoveCombo combo, MoveCapacity capacity) ReturnMoveCapacity(ushort ID, SelectedSubObjType selecteds)
        {
            MoveCombo combo;
            MoveCapacity capacity;

            if (selecteds.HasFlagFast(SelectedSubObjType.MAIN_OBJ | SelectedSubObjType.__SECOND_OBJ))
            {
                combo = MoveCombo.DisableMoveObject;
                capacity = MoveCapacity.DisableMoveObject;
            }
            else if (selecteds.HasFlagFast(SelectedSubObjType.MAIN_OBJ))
            {
                combo = MoveCombo.Node_CAM_TZ_POINT;
                capacity = MoveCapacity.__HasPosition | MoveCapacity.__It_is_a_OBJ_Type;
            }
            else if (selecteds.HasFlagFast(SelectedSubObjType.__SECOND_OBJ))
            {
                combo = MoveCombo.Node_CAM_TZ_WALL;
                capacity = MoveCapacity.__HasPosition | MoveCapacity.__HasTzHeight | MoveCapacity.__CAM_ZONE;
            }
            else 
            {
                combo = MoveCombo.DisableMoveObject;
                capacity = MoveCapacity.DisableMoveObject;
            }

            return (combo, capacity);
        }

        private OtkVector3 ReturnVector3ToMove(ushort ID, WhatToMove move, SubObjToEdit subObj)
        {
            if (move == WhatToMove.POSITION && subObj == SubObjToEdit.MAIN_OBJ)
            {
                OtkVector3 pos = new OtkVector3(Vertices[ID].X / 100f, Vertices[ID].Y / 100f, Vertices[ID].Z / 100f);
                Utils.ToMoveCheckLimits(ref pos);
                return pos;
            }
            else if (move == WhatToMove.POSITION && subObj == SubObjToEdit.__SECOND_OBJ)
            {
                OtkVector3 pos = OtkVector3.Zero;

                var entry = Entry[ID];
                if (InvDic.TryGetValue(entry.VerticesOnfSetID, out var list))
                {
                    int nextIndex = 0;

                    if (list.Count > entry.Index + 1)
                    {
                        nextIndex = entry.Index + 1;
                    }
                    // else if (entry.Index + 1 == list.Count) // continua 0

                    Vertices.TryGetValue(list[entry.Index], out var pos0);
                    Vertices.TryGetValue(list[nextIndex], out var pos1);

                    pos = ((OtkVector3)pos0 + (OtkVector3)pos1) / 2f / 100f;
                    Utils.ToMoveCheckLimits(ref pos);
                }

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
                    X = Vertices[ID].X + (value.X * 100f);
                    Y = Vertices[ID].Y + (value.Y * 100f);
                    Z = Vertices[ID].Z + (value.Z * 100f);
                }
                else
                {
                    X = value.X * 100f;
                    Y = value.Y * 100f;
                    Z = value.Z * 100f;
                }

                Utils.ToMoveCheckLimits(ref X);
                Utils.ToMoveCheckLimits(ref Y);
                Utils.ToMoveCheckLimits(ref Z);

                Vertices[ID] = (X, Y, Z);
            }
        
            else if (move == WhatToMove.POSITION && subObj == SelectedSubObjType.__SECOND_OBJ)
            {
                (float X, float Y, float Z) pos0 = (0, 0, 0);
                (float X, float Y, float Z) pos1 = (0, 0, 0);

                var entry = Entry[ID];

                if (InvDic.TryGetValue(entry.VerticesOnfSetID, out var list))
                {
                    int nextIndex = 0;

                    if (list.Count > entry.Index + 1)
                    {
                        nextIndex = entry.Index + 1;
                    }
                    // else if (entry.Index + 1 == list.Count) // continua 0

                    Vertices.TryGetValue(list[entry.Index], out pos0);
                    Vertices.TryGetValue(list[nextIndex], out pos1);

                    OtkVector3 res0;
                    OtkVector3 res1;

                    if (IsRelative)
                    {
                        res0 = (OtkVector3)pos0 + (value * 100f);
                        res1 = (OtkVector3)pos1 + (value * 100f);
                    }
                    else
                    {
                        OtkVector3 pos = ((OtkVector3)pos0 + (OtkVector3)pos1) / 2f;
                        Utils.ToMoveCheckLimits(ref pos);
                        OtkVector3 relativePos = (value * 100f) - pos;
                        res0 = (OtkVector3)pos0 + relativePos;
                        res1 = (OtkVector3)pos1 + relativePos;
                    }

                    Utils.ToMoveCheckLimits(ref res0);
                    Vertices[list[entry.Index]] = (res0.X, res0.Y, res0.Z);

                    var nextPointNodeHashCodeID = GetPointNodeHashCodeID(entry.VerticesOnfSetID, nextIndex);
                    if (SceneManager.SelectedTreeView.SelectedNodes.ContainsKey(nextPointNodeHashCodeID) == false)
                    {
                        Utils.ToMoveCheckLimits(ref res1);
                        Vertices[list[nextIndex]] = (res1.X, res1.Y, res1.Z);
                    }
                }

                //-----------------------

                if (Parent.CAM_Table2.InvDic.ContainsKey(entry.VerticesOnfSetID))
                {
                    InvDic.TryGetValue(entry.VerticesOnfSetID, out var pointsList);

                    bool enable;
                    {
                        int hashCount = 0;
                        bool isFirst = false;
                        bool isThisTheFist = false;
                        for (int i = 0; i < pointsList.Count; i++)
                        {
                            ushort inID = pointsList[i];
                            int hash = GetPointNodeHashCodeID(inID);
                            if (SceneManager.SelectedTreeView.SelectedNodes.ContainsKey(hash))
                            {
                                hashCount++;
                                if (isFirst == false)
                                {
                                    if (inID == ID)
                                    {
                                        isThisTheFist = true;
                                    }
                                    isFirst = true;
                                }
                            }
                        }
                        enable = hashCount < 2; // se tiver dois ou mais selecionado pode dar problema
                        if (isThisTheFist)
                        {
                            enable = true;
                        }

                    }

                    if (enable)
                    {
                        var invlist = Parent.CAM_Table2.InvDic[entry.VerticesOnfSetID];

                        for (int i = 0; i < invlist.Count; i++)
                        {
                            if (Parent.CAM_Table2.Lines.ContainsKey(invlist[i]))
                            {
                                float floor;
                                if (IsRelative)
                                {
                                    floor = Parent.CAM_Table2.Lines[invlist[i]].Line.Value.Floor__CAM_Table2.GetFloat(GetEndianness) + (value.Y * 100f);
                                }
                                else
                                {
                                    OtkVector3 pos = ((OtkVector3)pos0 + (OtkVector3)pos1) / 2f;
                                    Utils.ToMoveCheckLimits(ref pos);
                                    OtkVector3 relativePos = (value * 100f) - pos;
                                    floor = Parent.CAM_Table2.Lines[invlist[i]].Line.Value.Floor__CAM_Table2.GetFloat(GetEndianness) + relativePos.Y;
                                }

                                Utils.ToMoveCheckLimits(ref floor);
                                Parent.CAM_Table2.Lines[invlist[i]].Line.Value.Floor__CAM_Table2.SetFloat(floor, GetEndianness);
                            }

                        }
                    }

                }


            }

            else if (move == WhatToMove.SCALE && IsRelative && subObj == SelectedSubObjType.__SECOND_OBJ)
            {
                var entry = Entry[ID];

                InvDic.TryGetValue(entry.VerticesOnfSetID, out var pointsList);

                bool enable;
                {
                    int hashCount = 0;
                    bool isFirst = false;
                    bool isThisTheFist = false;
                    for (int i = 0; i < pointsList?.Count; i++)
                    {
                        ushort inID = pointsList?[i] ?? 0;
                        int hash = GetPointNodeHashCodeID(inID);
                        if (SceneManager.SelectedTreeView.SelectedNodes.ContainsKey(hash))
                        {
                            hashCount++;
                            if (isFirst == false)
                            {
                                if (inID == ID)
                                {
                                    isThisTheFist = true;
                                }
                                isFirst = true;
                            }
                        }
                    }
                    enable = hashCount < 2; // se tiver dois ou mais selecionado pode dar problema
                    if (isThisTheFist)
                    {
                        enable = true;
                    }

                }

                if (enable && Parent.CAM_Table2.InvDic.ContainsKey(entry.VerticesOnfSetID))
                {
                    var invlist = Parent.CAM_Table2.InvDic[entry.VerticesOnfSetID];

                    for (int i = 0; i < invlist.Count; i++)
                    {
                        if (Parent.CAM_Table2.Lines.ContainsKey(invlist[i]))
                        {
                            float height = Parent.CAM_Table2.Lines[invlist[i]].Line.Value.Height__CAM_Table2.GetFloat(GetEndianness) + (value.Y * 100f);
                            Utils.ToMoveCheckLimits(ref height);
                            Parent.CAM_Table2.Lines[invlist[i]].Line.Value.Height__CAM_Table2.SetFloat(height, GetEndianness);
                        }
                    }
                }
            }
        }

        private OtkMatrix4 ReturnMatrix4ToGizmo(ushort ID, SubObjToEdit subObj)
        {
            if (subObj == SubObjToEdit.MAIN_OBJ)
            {
                OtkVector3 pos = new OtkVector3(Vertices[ID].X / 100f, Vertices[ID].Y / 100f, Vertices[ID].Z / 100f);
                Utils.ToMoveCheckLimits(ref pos);
                return OtkMatrix4.CreateTranslation(pos);
            }
            else if (subObj == SubObjToEdit.__SECOND_OBJ)
            {
                OtkVector3 pos = OtkVector3.Zero;
                OtkVector3 scale = OtkVector3.One;
                OtkMatrix4 rot = OtkMatrix4.Identity;

                var entry = Entry[ID];

                if (InvDic.TryGetValue(entry.VerticesOnfSetID, out var list))
                {
                    int nextIndex = 0;

                    if (list.Count > entry.Index + 1)
                    {
                        nextIndex = entry.Index + 1;
                    }
                    // else if (entry.Index + 1 == list.Count) // continua 0

                    Vertices.TryGetValue(list[entry.Index], out var pos0);
                    Vertices.TryGetValue(list[nextIndex], out var pos1);

                    pos = ((OtkVector3)pos0 + (OtkVector3)pos1) / 2f / 100f;
                    Utils.ToMoveCheckLimits(ref pos);

                    if (Parent.CAM_Table2.InvDic.ContainsKey(entry.VerticesOnfSetID)
                       && Parent.CAM_Table2.InvDic[entry.VerticesOnfSetID].Count > 0
                       && Parent.CAM_Table2.Lines.ContainsKey(Parent.CAM_Table2.InvDic[entry.VerticesOnfSetID][0]))
                    {
                        scale.Y = Parent.CAM_Table2.Lines[Parent.CAM_Table2.InvDic[entry.VerticesOnfSetID][0]].Line.Value.Height__CAM_Table2.GetFloat(GetEndianness) / 100f;
                        Utils.ToMoveCheckLimits(ref scale);
                    }

                    rot = TriggerZoneManipulate.CreatePerpendicularYRotationMatrix(pos0.X, pos0.Z, pos1.X, pos1.Z);
                }

                return OtkMatrix4.CreateScale(scale) * rot * OtkMatrix4.CreateTranslation(pos);
            }
            return OtkMatrix4.Identity;
        }


        #endregion

        #region metodos que arrumam o index

        private void OnNodeChange()
        {
            foreach (var item in InvDic)
            {
                item.Value.Clear();
            }

            foreach (var item in Parent.MyContainer.NodeCAM_TriggerZonePoints.Items)
            {
                ushort key = item.ObjLineRef;
                if (Entry.ContainsKey(key) == false) { continue; }

                if (InvDic.ContainsKey(Entry[key].VerticesOnfSetID) == false)
                {
                    InvDic.Add(Entry[key].VerticesOnfSetID, new List<ushort>());
                }

                InvDic[Entry[key].VerticesOnfSetID].Add(key);
                int index = InvDic[Entry[key].VerticesOnfSetID].IndexOf(key);
                var cont = Entry[key];
                cont.Index = index;
                Entry[key] = cont;
            }
        }

        #endregion

        #region Adv

        private float ReturnX(ushort PointInternalID) { return Vertices[PointInternalID].X; }
        private float ReturnY(ushort PointInternalID) { return Vertices[PointInternalID].Y; }
        private float ReturnZ(ushort PointInternalID) { return Vertices[PointInternalID].Z; }

        private void SetX(ushort PointInternalID, float value) { var vec = Vertices[PointInternalID]; vec.X = value; Vertices[PointInternalID] = vec; }
        private void SetY(ushort PointInternalID, float value) { var vec = Vertices[PointInternalID]; vec.Y = value; Vertices[PointInternalID] = vec; }
        private void SetZ(ushort PointInternalID, float value) { var vec = Vertices[PointInternalID]; vec.Z = value; Vertices[PointInternalID] = vec; }

        private ONFSETID ReturnVerticesOnfSetID(ushort PointInternalID) { return Entry[PointInternalID].VerticesOnfSetID; }
        private void SetVerticesOnfSetID(ushort PointInternalID, ONFSETID verticesOnfSetID) 
        { 
            var entry = Entry[PointInternalID];
            ONFSETID oldOnfId = entry.VerticesOnfSetID;
            entry.VerticesOnfSetID = verticesOnfSetID; 
            Entry[PointInternalID] = entry;

            InvDic[oldOnfId].Remove(PointInternalID);
            if (InvDic[oldOnfId].Count == 0)
            {
                InvDic.Remove(oldOnfId);
            }

            OnNodeChange();
        }

        private int ReturnEntryIndex(ushort PointInternalID) { return Entry[PointInternalID].Index; }

        #endregion
        public IsDataContent GetPropDataSource(ushort LineID)
        {
            return new My_CAM_TRIGGERZONE_POINT_DataContent((text) => DefineNodeText(LineID, text), GetRe4Version, GetEndianness, LineID, AdvancedProps);
        }
    }


    public sealed class My_CAM_Table3_FilePart
    {
        private readonly ZFile_CAM_Archive Parent;
        public IsRe4Version4 GetRe4Version { get => Parent.GetRe4Version; }
        public Endianness GetEndianness { get => Parent.GetEndianness; }

        /// <summary>
        /// <para>InternalID, (Conteudo Table 3, IndexID)</para>
        /// </summary>
        public Dictionary<ushort, (My_CAM_Table3_LineEntry Line, INDEX IndexID)> Lines { get; }

        /// <summary>
        /// Id para ser usado para adicionar novas linhas table3;
        /// </summary>
        public ushort IdForNewLine = 1;

        public My_CAM_Table3_FilePart(ZFile_CAM_Archive parent)
        {
            Parent = parent;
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

            AdvancedProps = new AdvancedProps_CAM_Table3();
            AdvancedProps.Adv_ReturnLineHasFillMe = GAMB_ReturnLineHasFillMe;
            AdvancedProps.Adv_SetLine = GAMB_SetLine;
            AdvancedProps.Adv_SetLine_AnyOffset = GAMB_SetLine_AnyOffset;
            AdvancedProps.Adv_ReturnLine_AnyOffset = GAMB_ReturnLine_AnyOffset;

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
                ReturnAllowedSubObjType = ReturnAllowedSubObjType,
            };
            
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
        public AdvancedProps_CAM_Table3 AdvancedProps { get; }

        /// <summary>
        ///  classe com os metodos responsaveis pela movimentação dos objetos e da camera
        /// </summary>
        public NodeMoveMethods MoveMethods { get; }

        #region metodos para os Nodes

        // texto do treeNode
        private void DefineNodeText(ushort ID, Utf8ToWrite text)
        {
            if (Globals.TreeNodeInHierarchy && Globals.TreeNodeRenderHexValues && Lines.ContainsKey(ID))
            {
                Span<byte> buffer = stackalloc byte[40];
                int len = Lines[ID].Line.GAMB__ReturnLineHasFillMe(buffer);
                ReadOnlySpan<byte> hexText = buffer.Slice(0, len);
                text.WriteBytesHexWithUnderline(hexText);
            }
            else if (Lines.ContainsKey(ID))
            {
                text.WriteText(">:"u8).WriteDec(Lines[ID].IndexID)
                    .WriteText("  ["u8)
                    .WriteHex(Lines[ID].Line.Value.Enabled__CAM_Table_3)
                    .WriteText("]["u8)
                    .WriteHex(Lines[ID].Line.Value.Number_Index__CAM_Table_3)
                    .WriteText("] [0x"u8);

                byte CameraType = Lines[ID].Line.Value.CameraType__CAM_Table_3;

                if (ListBoxPropData.CAM_CameraType_List.Dic.TryGetValue(CameraType, out string val))
                {
                    text.WriteText(val);
                }
                else 
                {
                    text.WriteHex(CameraType).WriteText(": "u8).WriteText(ListBoxPropData.CAM_CameraType_List.DefaultValue);
                }

                byte attr = Lines[ID].Line.Value.Attribute__CAM_Table_3;

                text.WriteText("] [0x"u8)
                    .WriteHex(attr)
                    .WriteText(": "u8);


                {

                    bool hasFirst = false;
                    foreach (var item in BitflagPropData.ValidFlagslist)
                    {
                        if ((attr & item) == item)
                        {
                            if (hasFirst)
                            {
                                text.WriteText(" | "u8);
                                hasFirst = false;
                            }

                            if (CameraType == 0x08) //Beside
                            {
                                text.WriteText(BitflagPropData.CAM_CameraAttributesBeside_DIC[item]());
                            }
                            else 
                            {
                                text.WriteText(BitflagPropData.CAM_CameraAttributes_DIC[item]());
                            }
                            
                            hasFirst = true;
                        }
                    }
                    if (attr == 0x00)
                    {
                        text.WriteText(LangText.Bitflag_None);
                    }
                    else
                    {
                    }

                }

                text.WriteText("]  | Campos: O_"u8).WriteDec(Lines[ID].Line.CamPos_Arr_OnfsetID)
                    .WriteText(" | Target: O_"u8).WriteDec(Lines[ID].Line.Target_Arr_OnfsetID)
                    .WriteText(" | Roll: O_"u8).WriteDec(Lines[ID].Line.Roll_Arr_OnfsetID)
                    .WriteText(" | Fov: O_"u8).WriteDec(Lines[ID].Line.Fov_Arr_OnfsetID);

                if (CameraType == 6 || CameraType == 7)
                {
                    text.WriteText(" | Frame: O_"u8).WriteDec(Lines[ID].Line.Frame_Arr_OnfsetID);
                }

                text.WriteText(" |  (CAM TABLE 3)  {InID: "u8).WriteDec(ID).WriteText("}"u8);
            }
            else
            {
                text.WriteText("CAM TABLE 3 Error Internal Line ID "u8).WriteDec(ID);
            }
        }

        private void DefineFakeNodeText(ushort ID, Utf8ToWrite text)
        {
            if (Globals.TreeNodeInHierarchy && Globals.TreeNodeRenderHexValues && Lines.ContainsKey(ID))
            {
                int fullLineLen = GetRe4Version == IsRe4Version4.PS4NS ? ZFileConsts.LineArrayLength_CAM_TABLE_3_FULL_PS4NS : ZFileConsts.LineArrayLength_CAM_TABLE_3_FULL_UHD;
                text.WriteBytesHexWithUnderlineFake(fullLineLen);
            }
        }

        private SysVector4 GetNodeColor(ushort ID)
        {
            if (!Globals.RenderFileCAM || !Globals.RenderCamCameraObj)
            {
                return MyStyle.NodeColorHided;
            }
            else if (Globals.CAM_TABLE3_ShowOnlySelectedGroup && Lines[ID].IndexID != Globals.CAM_TABLE3_SelectedGroup_ByIndex)
            {
                return MyStyle.NodeColorHided;
            }
            return MyStyle.NodeColorEntry;
        }


        private class GetFirstIndexList(My_CAM_Table3_FilePart table3) : IEnumerable<byte>
        {
            public IEnumerator<byte> GetEnumerator()
            {
                if (table3.Lines.Count == 0)
                {
                    yield return 0;
                }
                else
                {
                    foreach (var it in table3.Lines)
                    {
                        yield return (byte)it.Value.Line.Value.Number_Index__CAM_Table_3;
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
            INDEX newIndexID = IndexUtils.GetNewValidIndexID(Lines);

            byte newFirstIndex = new GetFirstIndexList(this).Max();

            if (newFirstIndex != byte.MaxValue)
            {
                newFirstIndex++;
            }

            My_CAM_Table3_CameraData_LineStruct lineStruct = new My_CAM_Table3_CameraData_LineStruct();
            lineStruct.Enabled__CAM_Table_3 = 0x01;
            lineStruct.Number_Index__CAM_Table_3 = (sbyte)newFirstIndex;
            lineStruct.Vec3f_Y__CAM_Table_3.SetFloat(1000f, GetEndianness);

            var content = MemoryMarshal.CreateReadOnlySpan(ref lineStruct.Array[0], 16);

            var lineEntry = new My_CAM_Table3_LineEntry(newID, GetEndianness, GetRe4Version, content);

            Lines.Add(newID, (lineEntry, newIndexID));
            return newID;
        }

        private void RemoveLineID(ushort ID)
        {
            Lines.Remove(ID);
        }

        private void OnNodeChange()
        {
            IndexUtils.OnNodeChange(Lines, Parent.MyContainer.NodeCAM_Table3);
        }

        #endregion

        #region AdvancedProps

        private int GAMB_ReturnLineHasFillMe(ushort ID, Span<byte> fillMe)
        {
            return Lines[ID].Line.GAMB__ReturnLineHasFillMe(fillMe);
        }

        private int GAMB_ReturnLine_AnyOffset(ushort ID, int offsetStart, Span<byte> destinationToGet)
        {
            return Lines[ID].Line.GAMB__ReturnLine_AnyOffset(offsetStart, destinationToGet);
        }

        private void GAMB_SetLine(ushort ID, ReadOnlySpan<byte> value)
        {
            GAMB_SetLine_AnyOffset(ID, 0, value);
        }

        private int GAMB_SetLine_AnyOffset(ushort ID, int offsetStart, ReadOnlySpan<byte> value)
        {
            return Lines[ID].Line.GAMB__SetLine_AnyOffset(offsetStart, value);
        }


        #endregion

        #region move control

        private OtkVector3 GetObjPostion_ToCamera(ushort ID, SubObjType SubObj)
        {
            return OtkVector3.Zero; // não tem movimentação atualmente
        }
        private float GetObjAngleY_ToCamera(ushort ID, SubObjType SubObj)
        {
            return 0;
        }

        private SelectedSubObjType ReturnAllowedSubObjType(ushort ID)
        {
            return SelectedSubObjType.NONE;
        }

        private (MoveCombo combo, MoveCapacity capacity) ReturnMoveCapacity(ushort ID, SelectedSubObjType selecteds)
        {
            return (MoveCombo.Node_CAM_TABLE3, MoveCapacity.DisableMoveObject); // não tem movimentação atualmente
        }


        private OtkVector3 ReturnVector3ToMove(ushort ID, WhatToMove move, SubObjToEdit subObj)
        {
            return OtkVector3.Zero;
        }

        private void SetVector3ToMove(ushort ID, WhatToMove move, SelectedSubObjType subObj, bool IsRelative, OtkVector3 value)
        {
        }

        private OtkMatrix4 ReturnMatrix4ToGizmo(ushort ID, SubObjToEdit subObj)
        {
            return OtkMatrix4.Identity;
        }


        #endregion

        public IsDataContent GetPropDataSource(ushort LineID)
        {
            return new My_CAM_Table3_DataContent((text) => DefineNodeText(LineID, text), Lines[LineID].Line, AdvancedProps);
        }
    }

    public sealed unsafe class My_CAM_Table3_LineEntry : Box<My_CAM_Table3_CameraData_LineStruct>
    {
        private const int LINE_LENGTH = ZFileConsts.LineArrayLength_CAM_TABLE_3;

        public ushort InternalLineID { get; }

        public Endianness GetEndianness { get; }

        public IsRe4Version4 GetRe4Version4 { get; }

        public Box<My_CAM_Table3_Frame> Frame_Offset_Garbage_Data { get; }

        public Box<My_CAM_Table3_Union> FloorRatio_Or_Target { get; }

        public ONFSETID Frame_Arr_OnfsetID;
        public ONFSETID CamPos_Arr_OnfsetID;
        public ONFSETID Target_Arr_OnfsetID;
        public ONFSETID Roll_Arr_OnfsetID;
        public ONFSETID Fov_Arr_OnfsetID;

        public unsafe My_CAM_Table3_LineEntry(ushort InternalLineID, Endianness Endianness, IsRe4Version4 Re4Version, ReadOnlySpan<byte> init)
        {
            this.InternalLineID = InternalLineID;
            GetEndianness = Endianness;
            GetRe4Version4 = Re4Version;
            Z__SetLine_AnyOffset(0, init);
            Frame_Offset_Garbage_Data = new Box<My_CAM_Table3_Frame>();
            FloorRatio_Or_Target = new Box<My_CAM_Table3_Union>();
        }

        #region full line

        public ReadOnlySpan<byte> AsSpan()
        {
            return MemoryMarshal.CreateReadOnlySpan(ref Unsafe.AsRef(in Value.Array[0]), LINE_LENGTH);
        }

        public int Z__ReturnLineHasFillMe(Span<byte> fillMe)
        {
            for (int i = 0; i < LINE_LENGTH && i < fillMe.Length; i++)
            {
                fillMe[i] = Value.Array[i];
            }
            return LINE_LENGTH;
        }

        public byte[] Z__ReturnLineClone()
        {
            byte[] arr = new byte[LINE_LENGTH];
            for (int i = 0; i < LINE_LENGTH; i++)
            {
                arr[i] = Value.Array[i];
            }
            return arr;
        }

        public int Z__ReturnLine_AnyOffset(int offsetStart, Span<byte> fillMeToGet)
        {
            int counter = 0;
            for (int i = offsetStart, j = 0; i < LINE_LENGTH && i < offsetStart + fillMeToGet.Length; i++, j++)
            {
                fillMeToGet[j] = Value.Array[i];
                counter++;
            }
            return counter;
        }

        public int Z__SetLine_AnyOffset(int offsetStart, ReadOnlySpan<byte> contentToSet)
        {
            int counter = 0;
            for (int i = offsetStart, j = 0; i < offsetStart + contentToSet.Length && i < LINE_LENGTH; i++, j++)
            {
                Value.Array[i] = contentToSet[j];
                counter++;
            }
            return counter;
        }

        #endregion


        #region fake full line (realFullLine)

        public int GAMB__ReturnLineHasFillMe(Span<byte> fillMe)
        {
            for (int i = 0; i < LINE_LENGTH && i < fillMe.Length; i++)
            {
                fillMe[i] = Value.Array[i];
            }

            int Frame_Len = GetRe4Version4 == IsRe4Version4.PS4NS ? 8 : 4;

            for (int i = 0, j = 0x10; i < Frame_Len && j < fillMe.Length; i++, j++)
            {
                fillMe[j] = Frame_Offset_Garbage_Data.Value.Arr[i];
            }

            int unionStart = GetRe4Version4 == IsRe4Version4.PS4NS ? 0x18 : 0x14;

            for (int i = 0, j = unionStart; i < 12 && j < fillMe.Length; i++, j++)
            {
                fillMe[j] = FloorRatio_Or_Target.Value.Arr[i];
            }

            return GetRe4Version4 == IsRe4Version4.PS4NS ? ZFileConsts.LineArrayLength_CAM_TABLE_3_FULL_PS4NS : ZFileConsts.LineArrayLength_CAM_TABLE_3_FULL_UHD;
        }

        public int GAMB__ReturnLine_AnyOffset(int offsetStart, Span<byte> fillMeToGet)
        {
            int counter = 0;
            int fullLineLen = GetRe4Version4 == IsRe4Version4.PS4NS ? ZFileConsts.LineArrayLength_CAM_TABLE_3_FULL_PS4NS : ZFileConsts.LineArrayLength_CAM_TABLE_3_FULL_UHD;
            int unionStart = GetRe4Version4 == IsRe4Version4.PS4NS ? 0x18 : 0x14;

            int c1 = offsetStart - 0x10;
            int c2 = offsetStart - unionStart;
            for (int i = offsetStart; i < fullLineLen && i < offsetStart + fillMeToGet.Length; i++)
            {
                if (i < 0x10 && i > -1)
                {
                    fillMeToGet[counter] = Value.Array[i];
                    counter++;
                }
                else if (i > 0x0F && i < unionStart && c1 > -1)
                {
                    fillMeToGet[counter] = Frame_Offset_Garbage_Data.Value.Arr[c1];
                    c1++;
                    counter++;
                }
                else if (i >= unionStart && c2 > -1) 
                {
                    fillMeToGet[counter] = FloorRatio_Or_Target.Value.Arr[c2];
                    c2++;
                    counter++;
                }
            }

            return counter;
        }

        public int GAMB__SetLine_AnyOffset(int offsetStart, ReadOnlySpan<byte> contentToSet)
        {
            int counter = 0;
            int fullLineLen = GetRe4Version4 == IsRe4Version4.PS4NS ? ZFileConsts.LineArrayLength_CAM_TABLE_3_FULL_PS4NS : ZFileConsts.LineArrayLength_CAM_TABLE_3_FULL_UHD;
            int unionStart = GetRe4Version4 == IsRe4Version4.PS4NS ? 0x18 : 0x14;

            int c1 = offsetStart - 0x10;
            int c2 = offsetStart - unionStart;
            for (int i = offsetStart; i < fullLineLen && i < offsetStart + contentToSet.Length; i++)
            {
                if (i < 0x10 && i > -1)
                {
                    Value.Array[i] = contentToSet[counter];
                    counter++;
                }
                else if (i > 0x0F && i < unionStart && c1 > -1)
                {
                    Frame_Offset_Garbage_Data.Value.Arr[c1] = contentToSet[counter];
                    c1++;
                    counter++;
                }
                else if (i >= unionStart && c2 > -1)
                {
                    FloorRatio_Or_Target.Value.Arr[c2] = contentToSet[counter];
                    c2++;
                    counter++;
                }
            }

            return counter;
        }


        #endregion
    }


    public sealed class My_CAM_Camera_Objects
    {
        private readonly ZFile_CAM_Archive Parent;
        public IsRe4Version4 GetRe4Version { get => Parent.GetRe4Version; }
        public Endianness GetEndianness { get => Parent.GetEndianness; }

        /// <summary>
        /// Dictionary|ushort /*InternalID*/, (ushort Could_Table3_InternalID, INDEX Index)| Entry
        /// </summary>
        public Dictionary<ushort /*InternalID*/, (ushort Could_Table3_InternalID, INDEX Index)> Entry { get; } = [];

        /// <summary>
        /// Dictionary|ushort /*Could_Table3_InternalID*/, List|ushort| /*Entry_InternalID_List*/| InvDic
        /// </summary>
        public Dictionary<ushort /*Could_Table3_InternalID*/, List<ushort> /*Entry_InternalID_List*/> InvDic { get; } = [];

        /// <summary>
        /// Id para ser usado para adicionar novas linhas;
        /// </summary>
        public ushort IdForNewLine = 1;

        public My_CAM_Camera_Objects(ZFile_CAM_Archive parent)
        {
            Parent = parent;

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
                GetObjAngleY_ToCamera = GetObjAngleY_ToCamera,
                ReturnVector3ToMove = ReturnVector3ToMove,
                SetVector3ToMove = SetVector3ToMove,
                ReturnMatrix4ToGizmo = ReturnMatrix4ToGizmo,
                ReturnMoveCapacity = ReturnMoveCapacity,
                ReturnMoveTriggerZone = NodeMoveMethods.ReturnMoveTriggerZone_Null,
                SetMoveTriggerZone = NodeMoveMethods.SetMoveTriggerZone_Null,
                ReturnAllowedSubObjType = ReturnAllowedSubObjType,
            };

            MethodsForGL = new My_CAM_Camera_Objects_MethodsForGL 
            {
                 GetCameraFullRepToGL = GetCameraFullRepToGL,
                 ReturnTable3EntryHashtableID = ReturnTable3EntryHashtableID,
                 ReturnTable3IndexID = ReturnTable3IndexID,
                 ReturnCamObjectIndexOrderID = ReturnCamObjectIndexOrderID,
            };

            AdvancedProps = new AdvancedProps_CAM_OBJ();
            _ = new Set_None_AdvancedProps(AdvancedProps);
            AdvancedProps.Get_CamPos_Arr_OnfsetID = Get_CamPos_Arr_OnfsetID;
            AdvancedProps.Get_Target_Arr_OnfsetID = Get_Target_Arr_OnfsetID;
            AdvancedProps.Get_Roll_Arr_OnfsetID = Get_Roll_Arr_OnfsetID;
            AdvancedProps.Get_Fov_Arr_OnfsetID = Get_Fov_Arr_OnfsetID;
            AdvancedProps.Get_Frame_Arr_OnfsetID = Get_Frame_Arr_OnfsetID;
            AdvancedProps.Get_Is_Frame_Visible = Get_Is_Frame_Visible;

            AdvancedProps.Return_CameraDataID = Return_CameraDataID;
            AdvancedProps.Set_CameraDataID = Set_CameraDataID;
            AdvancedProps.Return_CameraDataID_EntryIndex = Return_CameraDataID_EntryIndex;
            AdvancedProps.Set_CameraDataID_EntryIndex = Set_CameraDataID_EntryIndex;

            AdvancedProps.WhatIsTheError_CamPos = WhatIsTheError_CamPos;
            AdvancedProps.WhatIsTheError_Target = WhatIsTheError_Target;
            AdvancedProps.WhatIsTheError_Roll = WhatIsTheError_Roll;
            AdvancedProps.WhatIsTheError_Fov = WhatIsTheError_Fov;
            AdvancedProps.WhatIsTheError_Frame = WhatIsTheError_Frame;
            AdvancedProps.IsValidCamPos = IsValidCamPos;
            AdvancedProps.IsValidTarget = IsValidTarget;
            AdvancedProps.IsValidRoll = IsValidRoll;
            AdvancedProps.IsValidFov = IsValidFov;
            AdvancedProps.IsValidFrame = IsValidFrame;

            AdvancedProps.ReturnPosX = ReturnPosX;
            AdvancedProps.ReturnPosY = ReturnPosY;
            AdvancedProps.ReturnPosZ = ReturnPosZ;
            AdvancedProps.ReturnPosW = ReturnPosW;
            AdvancedProps.ReturnTargetX = ReturnTargetX;
            AdvancedProps.ReturnTargetY = ReturnTargetY;
            AdvancedProps.ReturnTargetZ = ReturnTargetZ;
            AdvancedProps.ReturnTargetW = ReturnTargetW;
            AdvancedProps.SetPosX = SetPosX;
            AdvancedProps.SetPosY = SetPosY;
            AdvancedProps.SetPosZ = SetPosZ;
            AdvancedProps.SetPosW = SetPosW;
            AdvancedProps.SetTargetX = SetTargetX;
            AdvancedProps.SetTargetY = SetTargetY;
            AdvancedProps.SetTargetZ = SetTargetZ;
            AdvancedProps.SetTargetW = SetTargetW;
            AdvancedProps.ReturnRoll = ReturnRoll;
            AdvancedProps.SetRoll = SetRoll;
            AdvancedProps.ReturnFov = ReturnFov;
            AdvancedProps.SetFov = SetFov;
            AdvancedProps.ReturnFrame = ReturnFrame;
            AdvancedProps.SetFrame = SetFrame;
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
        public AdvancedProps_CAM_OBJ AdvancedProps { get; }

        public My_CAM_Camera_Objects_MethodsForGL MethodsForGL { get; }

        //metodos:

        #region metodos para os Nodes

        // texto do treeNode
        private void DefineNodeText(ushort ID, Utf8ToWrite text)
        {
            if (Entry.ContainsKey(ID))
            {
                text.WriteText("CAM Camera Object (G_"u8).WriteDec(Entry[ID].Could_Table3_InternalID)
                .WriteText(" / I_"u8).WriteDec(Entry[ID].Index).WriteText(")  | Table 3 Index >:"u8);
                if (Parent.CAM_Table3.Lines.TryGetValue(Entry[ID].Could_Table3_InternalID, out (My_CAM_Table3_LineEntry Line, INDEX IndexID) value))
                {
                    byte CameraType = value.Line.Value.CameraType__CAM_Table_3;

                    text.WriteDec(value.IndexID)
                        .WriteText(" | Campos: O_"u8).WriteDec(value.Line.CamPos_Arr_OnfsetID)
                        .WriteText(" | Target: O_"u8).WriteDec(value.Line.Target_Arr_OnfsetID)
                        .WriteText(" | Roll: O_"u8).WriteDec(value.Line.Roll_Arr_OnfsetID)
                        .WriteText(" | Fov: O_"u8).WriteDec(value.Line.Fov_Arr_OnfsetID);

                    if (CameraType == 6 || CameraType == 7)
                    {
                        text.WriteText(" | Frame: O_"u8).WriteDec(value.Line.Frame_Arr_OnfsetID);
                    }
                }
                else 
                {
                    text.WriteText("Error"u8);
                }

                text.WriteText(" |  {InID: "u8).WriteDec(ID).WriteText("}"u8);
            }
            else 
            {
                text.WriteText("CAM Camera Object Error Internal Line ID "u8).WriteDec(ID);
            }
        }

        private void DefineFakeNodeText(ushort ID, Utf8ToWrite text)
        {
           // aqui é sempre uma linha
        }

        private SysVector4 GetNodeColor(ushort ID)
        {
            if (!Globals.RenderFileCAM || !Globals.RenderCamCameraObj)
            {
                return MyStyle.NodeColorHided;
            }
            else if (Globals.CAM_TABLE3_ShowOnlySelectedGroup
                && Parent.CAM_Table3.Lines.TryGetValue(Entry[ID].Could_Table3_InternalID, out (My_CAM_Table3_LineEntry Line, INDEX IndexID) value) 
                && value.IndexID != Globals.CAM_TABLE3_SelectedGroup_ByIndex)
            {
                return MyStyle.NodeColorHided;
            }

            if (Globals.CAM_TABLE3_ShowOnlySelectedOrderID && Entry[ID].Index != Globals.CAM_TABLE3_SelectedOrderID)
            {
                return MyStyle.NodeColorHided;
            }

            return MyStyle.NodeColorEntry;
        }

        private ushort AddNewLineID(byte initType)
        {
            ushort newID = Utils.GetNewIdForNewLine(ref IdForNewLine, () => Entry);

            ushort Could_Table3 = 0;

            if (InvDic.ContainsKey(Could_Table3) == false)
            {
                InvDic.Add(Could_Table3, []);
            }

            InvDic[Could_Table3].Add(newID);
            int index = InvDic[Could_Table3].IndexOf(newID);

            Entry.Add(newID, (Could_Table3, (INDEX)index));

            return newID;
        }

        private void RemoveLineID(ushort ID)
        {
            var cont = Entry[ID];
            Entry.Remove(ID);
            InvDic[cont.Could_Table3_InternalID].Remove(ID);
            if (InvDic[cont.Could_Table3_InternalID].Count == 0)
            {
                InvDic.Remove(cont.Could_Table3_InternalID);
            }
        }

        private void OnNodeChange()
        {
            foreach (var item in InvDic)
            {
                item.Value.Clear();
            }

            foreach (var item in Parent.MyContainer.NodeCAM_Camera_Objects.Items)
            {
                ushort key = item.ObjLineRef;
                if (Entry.ContainsKey(key) == false) { continue; }

                if (InvDic.ContainsKey(Entry[key].Could_Table3_InternalID) == false)
                {
                    InvDic.Add(Entry[key].Could_Table3_InternalID, new List<ushort>());
                }

                InvDic[Entry[key].Could_Table3_InternalID].Add(key);
                int index = InvDic[Entry[key].Could_Table3_InternalID].IndexOf(key);
                var cont = Entry[key];
                cont.Index = (ushort)index;
                Entry[key] = cont;
            }

        }


        #endregion

        #region adv
        private ushort Return_CameraDataID(ushort InternalID) 
        {
            return Entry.TryGetValue(InternalID, out var value) ? value.Could_Table3_InternalID : (ushort)0;
        }

        private void Set_CameraDataID(ushort InternalID, ushort value) 
        {
            var val = Entry[InternalID];
            ushort old_Could_Table3 = val.Could_Table3_InternalID;
            val.Could_Table3_InternalID = value;
            Entry[InternalID] = val;

            InvDic[old_Could_Table3].Remove(InternalID);
            if (InvDic[old_Could_Table3].Count == 0)
            {
                InvDic.Remove(old_Could_Table3);
            }
            OnNodeChange();
        }

        private INDEX? Return_CameraDataID_EntryIndex(ushort InternalID)
        {
            if (Entry.TryGetValue(InternalID, out var value) && Parent.CAM_Table3.Lines.ContainsKey(value.Could_Table3_InternalID))
            {
                return Parent.CAM_Table3.Lines[value.Could_Table3_InternalID].IndexID;
            }
            return null;
        }

        private void Set_CameraDataID_EntryIndex(ushort InternalID, INDEX? newIndex)
        {
            if (newIndex.HasValue && Entry.ContainsKey(InternalID) && Parent.MyContainer.NodeCAM_Table3.Items.Count > newIndex.Value)
            {
                var val = Entry[InternalID];
                ushort old_Could_Table3 = val.Could_Table3_InternalID;
                val.Could_Table3_InternalID = Parent.MyContainer.NodeCAM_Table3.Items[newIndex.Value].ObjLineRef;
                Entry[InternalID] = val;

                InvDic[old_Could_Table3].Remove(InternalID);
                if (InvDic[old_Could_Table3].Count == 0)
                {
                    InvDic.Remove(old_Could_Table3);
                }

                OnNodeChange();
            }
        }

        //------------------

        private ONFSETID? Get_CamPos_Arr_OnfsetID(ushort InternalID)
        {
            if (Entry.TryGetValue(InternalID, out var val) && Parent.CAM_Table3.Lines.TryGetValue(val.Could_Table3_InternalID, out var value))
            {
                return value.Line.CamPos_Arr_OnfsetID;
            }
            return null;
        }

        private ONFSETID? Get_Target_Arr_OnfsetID(ushort InternalID)
        {
            if (Entry.TryGetValue(InternalID, out var val) && Parent.CAM_Table3.Lines.TryGetValue(val.Could_Table3_InternalID, out var value))
            {
                return value.Line.Target_Arr_OnfsetID;
            }
            return null;
        }

        private ONFSETID? Get_Roll_Arr_OnfsetID(ushort InternalID)
        {
            if (Entry.TryGetValue(InternalID, out var val) && Parent.CAM_Table3.Lines.TryGetValue(val.Could_Table3_InternalID, out var value))
            {
                return value.Line.Roll_Arr_OnfsetID;
            }
            return null;
        }

        private ONFSETID? Get_Fov_Arr_OnfsetID(ushort InternalID)
        {
            if (Entry.TryGetValue(InternalID, out var val) && Parent.CAM_Table3.Lines.TryGetValue(val.Could_Table3_InternalID, out var value))
            {
                return value.Line.Fov_Arr_OnfsetID;
            }
            return null;
        }

        private ONFSETID? Get_Frame_Arr_OnfsetID(ushort InternalID)
        {
            if (Entry.TryGetValue(InternalID, out var val) && Parent.CAM_Table3.Lines.TryGetValue(val.Could_Table3_InternalID, out var value))
            {
                byte CameraType = value.Line.Value.CameraType__CAM_Table_3;
                if (CameraType == 6 || CameraType == 7) 
                {
                    return value.Line.Frame_Arr_OnfsetID;
                }
            }
            return null;
        }

        private bool Get_Is_Frame_Visible(ushort InternalID) 
        {
            if (Entry.TryGetValue(InternalID, out var val) && Parent.CAM_Table3.Lines.TryGetValue(val.Could_Table3_InternalID, out var value))
            {
                byte CameraType = value.Line.Value.CameraType__CAM_Table_3;
                if (CameraType == 6 || CameraType == 7)
                {
                    return true;
                }
            }
            return false;
        }

        //=============

        private bool IsValidCamPos(ushort InternalID) 
        {
            if (Entry.TryGetValue(InternalID, out var val)
                   && Parent.CAM_Table3.Lines.TryGetValue(val.Could_Table3_InternalID, out var val2) && val2.Line.CamPos_Arr_OnfsetID != 0
                   && Parent.CAM_Camera_SubParts.OnfsetID_Arr.TryGetValue(val2.Line.CamPos_Arr_OnfsetID, out var val3) && val3.SharedInID_Arr.Count > val.Index
                   && Parent.CAM_Camera_SubParts.CameraPosition_Arr.ContainsKey(val3.SharedInID_Arr[val.Index]))
            {
                return true;
            }
            return false;
        }

        private bool IsValidTarget(ushort InternalID)
        {
            if (Entry.TryGetValue(InternalID, out var val)
                   && Parent.CAM_Table3.Lines.TryGetValue(val.Could_Table3_InternalID, out var val2) && val2.Line.Target_Arr_OnfsetID != 0
                   && Parent.CAM_Camera_SubParts.OnfsetID_Arr.TryGetValue(val2.Line.Target_Arr_OnfsetID, out var val3) && val3.SharedInID_Arr.Count > val.Index
                   && Parent.CAM_Camera_SubParts.Target_Arr.ContainsKey(val3.SharedInID_Arr[val.Index]))
            {
                return true;
            }
            return false;
        }

        private bool IsValidRoll(ushort InternalID)
        {
            if (Entry.TryGetValue(InternalID, out var val)
                   && Parent.CAM_Table3.Lines.TryGetValue(val.Could_Table3_InternalID, out var val2) && val2.Line.Roll_Arr_OnfsetID != 0
                   && Parent.CAM_Camera_SubParts.OnfsetID_Arr.TryGetValue(val2.Line.Roll_Arr_OnfsetID, out var val3) && val3.SharedInID_Arr.Count > val.Index
                   && Parent.CAM_Camera_SubParts.Roll_Arr.ContainsKey(val3.SharedInID_Arr[val.Index]))
            {
                return true;
            }
            return false;
        }

        private bool IsValidFov(ushort InternalID)
        {
            if (Entry.TryGetValue(InternalID, out var val)
                   && Parent.CAM_Table3.Lines.TryGetValue(val.Could_Table3_InternalID, out var val2) && val2.Line.Fov_Arr_OnfsetID != 0
                   && Parent.CAM_Camera_SubParts.OnfsetID_Arr.TryGetValue(val2.Line.Fov_Arr_OnfsetID, out var val3) && val3.SharedInID_Arr.Count > val.Index
                   && Parent.CAM_Camera_SubParts.Fov_Arr.ContainsKey(val3.SharedInID_Arr[val.Index]))
            {
                return true;
            }
            return false;
        }

        private bool IsValidFrame(ushort InternalID)
        {
            if (Get_Is_Frame_Visible(InternalID) && Entry.TryGetValue(InternalID, out var val)
                && Parent.CAM_Table3.Lines.TryGetValue(val.Could_Table3_InternalID, out var val2) && val2.Line.Frame_Arr_OnfsetID != 0
                && Parent.CAM_Camera_SubParts.OnfsetID_Arr.TryGetValue(val2.Line.Frame_Arr_OnfsetID, out var val3) && val3.SharedInID_Arr.Count > val.Index
                && Parent.CAM_Camera_SubParts.Frame_Arr.ContainsKey(val3.SharedInID_Arr[val.Index]))
            {
                return true;
            }
            return false;
        }

        private Cam_Object_ErrorType WhatIsTheError_CamPos(ushort InternalID) 
        {
            if (Entry.ContainsKey(InternalID) == false)
            {
                return Cam_Object_ErrorType.InvalidInternalID;
            }

            if (Parent.CAM_Table3.Lines.ContainsKey(Entry[InternalID].Could_Table3_InternalID) == false)
            {
                return Cam_Object_ErrorType.InvalidCameraDataID;
            }

            if (Parent.CAM_Camera_SubParts.OnfsetID_Arr.ContainsKey(Parent.CAM_Table3.Lines[Entry[InternalID].Could_Table3_InternalID].Line.CamPos_Arr_OnfsetID) == false
                || Parent.CAM_Table3.Lines[Entry[InternalID].Could_Table3_InternalID].Line.CamPos_Arr_OnfsetID == 0)
            {
                return Cam_Object_ErrorType.InvalidOnfsetID;
            }

            if (Parent.CAM_Camera_SubParts.OnfsetID_Arr[Parent.CAM_Table3.Lines[Entry[InternalID].Could_Table3_InternalID].Line.CamPos_Arr_OnfsetID].SharedInID_Arr.Count <= Entry[InternalID].Index)
            {
                return Cam_Object_ErrorType.InvalidIndex;
            }

            if (Parent.CAM_Camera_SubParts.CameraPosition_Arr.ContainsKey(Parent.CAM_Camera_SubParts.OnfsetID_Arr[Parent.CAM_Table3.Lines[Entry[InternalID].Could_Table3_InternalID].Line.CamPos_Arr_OnfsetID].SharedInID_Arr[Entry[InternalID].Index]) == false)
            {
                return Cam_Object_ErrorType.InvalidSharedID;
            }

            return Cam_Object_ErrorType.NoError;
        }

        private Cam_Object_ErrorType WhatIsTheError_Target(ushort InternalID)
        {
            if (Entry.ContainsKey(InternalID) == false)
            {
                return Cam_Object_ErrorType.InvalidInternalID;
            }

            if (Parent.CAM_Table3.Lines.ContainsKey(Entry[InternalID].Could_Table3_InternalID) == false)
            {
                return Cam_Object_ErrorType.InvalidCameraDataID;
            }

            if (Parent.CAM_Camera_SubParts.OnfsetID_Arr.ContainsKey(Parent.CAM_Table3.Lines[Entry[InternalID].Could_Table3_InternalID].Line.Target_Arr_OnfsetID) == false
                || Parent.CAM_Table3.Lines[Entry[InternalID].Could_Table3_InternalID].Line.Target_Arr_OnfsetID == 0)
            {
                return Cam_Object_ErrorType.InvalidOnfsetID;
            }

            if (Parent.CAM_Camera_SubParts.OnfsetID_Arr[Parent.CAM_Table3.Lines[Entry[InternalID].Could_Table3_InternalID].Line.Target_Arr_OnfsetID].SharedInID_Arr.Count <= Entry[InternalID].Index)
            {
                return Cam_Object_ErrorType.InvalidIndex;
            }

            if (Parent.CAM_Camera_SubParts.Target_Arr.ContainsKey(Parent.CAM_Camera_SubParts.OnfsetID_Arr[Parent.CAM_Table3.Lines[Entry[InternalID].Could_Table3_InternalID].Line.Target_Arr_OnfsetID].SharedInID_Arr[Entry[InternalID].Index]) == false)
            {
                return Cam_Object_ErrorType.InvalidSharedID;
            }

            return Cam_Object_ErrorType.NoError;
        }

        private Cam_Object_ErrorType WhatIsTheError_Roll(ushort InternalID)
        {
            if (Entry.ContainsKey(InternalID) == false)
            {
                return Cam_Object_ErrorType.InvalidInternalID;
            }

            if (Parent.CAM_Table3.Lines.ContainsKey(Entry[InternalID].Could_Table3_InternalID) == false)
            {
                return Cam_Object_ErrorType.InvalidCameraDataID;
            }

            if (Parent.CAM_Camera_SubParts.OnfsetID_Arr.ContainsKey(Parent.CAM_Table3.Lines[Entry[InternalID].Could_Table3_InternalID].Line.Roll_Arr_OnfsetID) == false
                || Parent.CAM_Table3.Lines[Entry[InternalID].Could_Table3_InternalID].Line.Roll_Arr_OnfsetID == 0)
            {
                return Cam_Object_ErrorType.InvalidOnfsetID;
            }

            if (Parent.CAM_Camera_SubParts.OnfsetID_Arr[Parent.CAM_Table3.Lines[Entry[InternalID].Could_Table3_InternalID].Line.Roll_Arr_OnfsetID].SharedInID_Arr.Count <= Entry[InternalID].Index)
            {
                return Cam_Object_ErrorType.InvalidIndex;
            }

            if (Parent.CAM_Camera_SubParts.Roll_Arr.ContainsKey(Parent.CAM_Camera_SubParts.OnfsetID_Arr[Parent.CAM_Table3.Lines[Entry[InternalID].Could_Table3_InternalID].Line.Roll_Arr_OnfsetID].SharedInID_Arr[Entry[InternalID].Index]) == false)
            {
                return Cam_Object_ErrorType.InvalidSharedID;
            }

            return Cam_Object_ErrorType.NoError;
        }

        private Cam_Object_ErrorType WhatIsTheError_Fov(ushort InternalID)
        {
            if (Entry.ContainsKey(InternalID) == false)
            {
                return Cam_Object_ErrorType.InvalidInternalID;
            }

            if (Parent.CAM_Table3.Lines.ContainsKey(Entry[InternalID].Could_Table3_InternalID) == false)
            {
                return Cam_Object_ErrorType.InvalidCameraDataID;
            }

            if (Parent.CAM_Camera_SubParts.OnfsetID_Arr.ContainsKey(Parent.CAM_Table3.Lines[Entry[InternalID].Could_Table3_InternalID].Line.Fov_Arr_OnfsetID) == false
                || Parent.CAM_Table3.Lines[Entry[InternalID].Could_Table3_InternalID].Line.Fov_Arr_OnfsetID == 0)
            {
                return Cam_Object_ErrorType.InvalidOnfsetID;
            }

            if (Parent.CAM_Camera_SubParts.OnfsetID_Arr[Parent.CAM_Table3.Lines[Entry[InternalID].Could_Table3_InternalID].Line.Fov_Arr_OnfsetID].SharedInID_Arr.Count <= Entry[InternalID].Index)
            {
                return Cam_Object_ErrorType.InvalidIndex;
            }

            if (Parent.CAM_Camera_SubParts.Fov_Arr.ContainsKey(Parent.CAM_Camera_SubParts.OnfsetID_Arr[Parent.CAM_Table3.Lines[Entry[InternalID].Could_Table3_InternalID].Line.Fov_Arr_OnfsetID].SharedInID_Arr[Entry[InternalID].Index]) == false)
            {
                return Cam_Object_ErrorType.InvalidSharedID;
            }

            return Cam_Object_ErrorType.NoError;
        }

        private Cam_Object_ErrorType WhatIsTheError_Frame(ushort InternalID)
        {
            if (Entry.ContainsKey(InternalID) == false)
            {
                return Cam_Object_ErrorType.InvalidInternalID;
            }

            if (Parent.CAM_Table3.Lines.ContainsKey(Entry[InternalID].Could_Table3_InternalID) == false)
            {
                return Cam_Object_ErrorType.InvalidCameraDataID;
            }

            if (Parent.CAM_Camera_SubParts.OnfsetID_Arr.ContainsKey(Parent.CAM_Table3.Lines[Entry[InternalID].Could_Table3_InternalID].Line.Frame_Arr_OnfsetID) == false
                || Parent.CAM_Table3.Lines[Entry[InternalID].Could_Table3_InternalID].Line.Frame_Arr_OnfsetID == 0)
            {
                return Cam_Object_ErrorType.InvalidOnfsetID;
            }

            if (Parent.CAM_Camera_SubParts.OnfsetID_Arr[Parent.CAM_Table3.Lines[Entry[InternalID].Could_Table3_InternalID].Line.Frame_Arr_OnfsetID].SharedInID_Arr.Count <= Entry[InternalID].Index)
            {
                return Cam_Object_ErrorType.InvalidIndex;
            }

            if (Parent.CAM_Camera_SubParts.Frame_Arr.ContainsKey(Parent.CAM_Camera_SubParts.OnfsetID_Arr[Parent.CAM_Table3.Lines[Entry[InternalID].Could_Table3_InternalID].Line.Frame_Arr_OnfsetID].SharedInID_Arr[Entry[InternalID].Index]) == false)
            {
                return Cam_Object_ErrorType.InvalidSharedID;
            }

            return Cam_Object_ErrorType.NoError;
        }

        //--------------------------

        private float ReturnPosX(ushort InternalID)
        {
            if (Entry.TryGetValue(InternalID, out var val) 
                && Parent.CAM_Table3.Lines.TryGetValue(val.Could_Table3_InternalID, out var val2) && val2.Line.CamPos_Arr_OnfsetID != 0
                && Parent.CAM_Camera_SubParts.OnfsetID_Arr.TryGetValue(val2.Line.CamPos_Arr_OnfsetID, out var val3) && val3.SharedInID_Arr.Count > val.Index
                && Parent.CAM_Camera_SubParts.CameraPosition_Arr.TryGetValue(val3.SharedInID_Arr[val.Index], out var value))
            {
                return value.x;
            }
            return 0;
        }

        private float ReturnPosY(ushort InternalID)
        {
            if (Entry.TryGetValue(InternalID, out var val)
                && Parent.CAM_Table3.Lines.TryGetValue(val.Could_Table3_InternalID, out var val2) && val2.Line.CamPos_Arr_OnfsetID != 0
                && Parent.CAM_Camera_SubParts.OnfsetID_Arr.TryGetValue(val2.Line.CamPos_Arr_OnfsetID, out var val3) && val3.SharedInID_Arr.Count > val.Index
                && Parent.CAM_Camera_SubParts.CameraPosition_Arr.TryGetValue(val3.SharedInID_Arr[val.Index], out var value))
            {
                return value.y;
            }
            return 0;
        }

        private float ReturnPosZ(ushort InternalID)
        {
            if (Entry.TryGetValue(InternalID, out var val)
                && Parent.CAM_Table3.Lines.TryGetValue(val.Could_Table3_InternalID, out var val2) && val2.Line.CamPos_Arr_OnfsetID != 0
                && Parent.CAM_Camera_SubParts.OnfsetID_Arr.TryGetValue(val2.Line.CamPos_Arr_OnfsetID, out var val3) && val3.SharedInID_Arr.Count > val.Index
                && Parent.CAM_Camera_SubParts.CameraPosition_Arr.TryGetValue(val3.SharedInID_Arr[val.Index], out var value))
            {
                return value.z;
            }
            return 0;
        }


        private uint ReturnPosW(ushort InternalID)
        {
            if (Entry.TryGetValue(InternalID, out var val)
                && Parent.CAM_Table3.Lines.TryGetValue(val.Could_Table3_InternalID, out var val2) && val2.Line.CamPos_Arr_OnfsetID != 0
                && Parent.CAM_Camera_SubParts.OnfsetID_Arr.TryGetValue(val2.Line.CamPos_Arr_OnfsetID, out var val3) && val3.SharedInID_Arr.Count > val.Index
                && Parent.CAM_Camera_SubParts.CameraPosition_Arr.TryGetValue(val3.SharedInID_Arr[val.Index], out var value))
            {
                return value.w;
            }
            return 0;
        }

        private void SetPosX(ushort InternalID, float value)
        {
            if (Entry.TryGetValue(InternalID, out var val)
                && Parent.CAM_Table3.Lines.TryGetValue(val.Could_Table3_InternalID, out var val2) && val2.Line.CamPos_Arr_OnfsetID != 0
                && Parent.CAM_Camera_SubParts.OnfsetID_Arr.TryGetValue(val2.Line.CamPos_Arr_OnfsetID, out var val3) && val3.SharedInID_Arr.Count > val.Index
                && Parent.CAM_Camera_SubParts.CameraPosition_Arr.TryGetValue(val3.SharedInID_Arr[val.Index], out var oldvalue))
            {
                oldvalue.x = value;
                Parent.CAM_Camera_SubParts.CameraPosition_Arr[val3.SharedInID_Arr[val.Index]] = oldvalue;
            }
        }

        private void SetPosY(ushort InternalID, float value)
        {
            if (Entry.TryGetValue(InternalID, out var val)
                && Parent.CAM_Table3.Lines.TryGetValue(val.Could_Table3_InternalID, out var val2) && val2.Line.CamPos_Arr_OnfsetID != 0
                && Parent.CAM_Camera_SubParts.OnfsetID_Arr.TryGetValue(val2.Line.CamPos_Arr_OnfsetID, out var val3) && val3.SharedInID_Arr.Count > val.Index
                && Parent.CAM_Camera_SubParts.CameraPosition_Arr.TryGetValue(val3.SharedInID_Arr[val.Index], out var oldvalue))
            {
                oldvalue.y = value;
                Parent.CAM_Camera_SubParts.CameraPosition_Arr[val3.SharedInID_Arr[val.Index]] = oldvalue;
            }
        }

        private void SetPosZ(ushort InternalID, float value)
        {
            if (Entry.TryGetValue(InternalID, out var val)
                && Parent.CAM_Table3.Lines.TryGetValue(val.Could_Table3_InternalID, out var val2) && val2.Line.CamPos_Arr_OnfsetID != 0
                && Parent.CAM_Camera_SubParts.OnfsetID_Arr.TryGetValue(val2.Line.CamPos_Arr_OnfsetID, out var val3) && val3.SharedInID_Arr.Count > val.Index
                && Parent.CAM_Camera_SubParts.CameraPosition_Arr.TryGetValue(val3.SharedInID_Arr[val.Index], out var oldvalue))
            {
                oldvalue.z = value;
                Parent.CAM_Camera_SubParts.CameraPosition_Arr[val3.SharedInID_Arr[val.Index]] = oldvalue;
            }
        }

        private void SetPosW(ushort InternalID, uint value)
        {
            if (Entry.TryGetValue(InternalID, out var val)
                && Parent.CAM_Table3.Lines.TryGetValue(val.Could_Table3_InternalID, out var val2) && val2.Line.CamPos_Arr_OnfsetID != 0
                && Parent.CAM_Camera_SubParts.OnfsetID_Arr.TryGetValue(val2.Line.CamPos_Arr_OnfsetID, out var val3) && val3.SharedInID_Arr.Count > val.Index
                && Parent.CAM_Camera_SubParts.CameraPosition_Arr.TryGetValue(val3.SharedInID_Arr[val.Index], out var oldvalue))
            {
                oldvalue.w = value;
                Parent.CAM_Camera_SubParts.CameraPosition_Arr[val3.SharedInID_Arr[val.Index]] = oldvalue;
            }
        }

        //--------------------------

        private float ReturnTargetX(ushort InternalID)
        {
            if (Entry.TryGetValue(InternalID, out var val)
                && Parent.CAM_Table3.Lines.TryGetValue(val.Could_Table3_InternalID, out var val2) && val2.Line.Target_Arr_OnfsetID != 0
                && Parent.CAM_Camera_SubParts.OnfsetID_Arr.TryGetValue(val2.Line.Target_Arr_OnfsetID, out var val3) && val3.SharedInID_Arr.Count > val.Index
                && Parent.CAM_Camera_SubParts.Target_Arr.TryGetValue(val3.SharedInID_Arr[val.Index], out var value))
            {
                return value.x;
            }
            return 0;
        }

        private float ReturnTargetY(ushort InternalID)
        {
            if (Entry.TryGetValue(InternalID, out var val)
                && Parent.CAM_Table3.Lines.TryGetValue(val.Could_Table3_InternalID, out var val2) && val2.Line.Target_Arr_OnfsetID != 0
                && Parent.CAM_Camera_SubParts.OnfsetID_Arr.TryGetValue(val2.Line.Target_Arr_OnfsetID, out var val3) && val3.SharedInID_Arr.Count > val.Index
                && Parent.CAM_Camera_SubParts.Target_Arr.TryGetValue(val3.SharedInID_Arr[val.Index], out var value))
            {
                return value.y;
            }
            return 0;
        }

        private float ReturnTargetZ(ushort InternalID)
        {
            if (Entry.TryGetValue(InternalID, out var val)
                && Parent.CAM_Table3.Lines.TryGetValue(val.Could_Table3_InternalID, out var val2) && val2.Line.Target_Arr_OnfsetID != 0
                && Parent.CAM_Camera_SubParts.OnfsetID_Arr.TryGetValue(val2.Line.Target_Arr_OnfsetID, out var val3) && val3.SharedInID_Arr.Count > val.Index
                && Parent.CAM_Camera_SubParts.Target_Arr.TryGetValue(val3.SharedInID_Arr[val.Index], out var value))
            {
                return value.z;
            }
            return 0;
        }

        private uint ReturnTargetW(ushort InternalID)
        {
            if (Entry.TryGetValue(InternalID, out var val)
                && Parent.CAM_Table3.Lines.TryGetValue(val.Could_Table3_InternalID, out var val2) && val2.Line.Target_Arr_OnfsetID != 0
                && Parent.CAM_Camera_SubParts.OnfsetID_Arr.TryGetValue(val2.Line.Target_Arr_OnfsetID, out var val3) && val3.SharedInID_Arr.Count > val.Index
                && Parent.CAM_Camera_SubParts.Target_Arr.TryGetValue(val3.SharedInID_Arr[val.Index], out var value))
            {
                return value.w;
            }
            return 0;
        }

        private void SetTargetX(ushort InternalID, float value)
        {
            if (Entry.TryGetValue(InternalID, out var val)
                && Parent.CAM_Table3.Lines.TryGetValue(val.Could_Table3_InternalID, out var val2) && val2.Line.Target_Arr_OnfsetID != 0
                && Parent.CAM_Camera_SubParts.OnfsetID_Arr.TryGetValue(val2.Line.Target_Arr_OnfsetID, out var val3) && val3.SharedInID_Arr.Count > val.Index
                && Parent.CAM_Camera_SubParts.Target_Arr.TryGetValue(val3.SharedInID_Arr[val.Index], out var oldvalue))
            {
                oldvalue.x = value;
                Parent.CAM_Camera_SubParts.Target_Arr[val3.SharedInID_Arr[val.Index]] = oldvalue;
            }
        }

        private void SetTargetY(ushort InternalID, float value)
        {
            if (Entry.TryGetValue(InternalID, out var val)
                && Parent.CAM_Table3.Lines.TryGetValue(val.Could_Table3_InternalID, out var val2) && val2.Line.Target_Arr_OnfsetID != 0
                && Parent.CAM_Camera_SubParts.OnfsetID_Arr.TryGetValue(val2.Line.Target_Arr_OnfsetID, out var val3) && val3.SharedInID_Arr.Count > val.Index
                && Parent.CAM_Camera_SubParts.Target_Arr.TryGetValue(val3.SharedInID_Arr[val.Index], out var oldvalue))
            {
                oldvalue.y = value;
                Parent.CAM_Camera_SubParts.Target_Arr[val3.SharedInID_Arr[val.Index]] = oldvalue;
            }
        }

        private void SetTargetZ(ushort InternalID, float value)
        {
            if (Entry.TryGetValue(InternalID, out var val)
                && Parent.CAM_Table3.Lines.TryGetValue(val.Could_Table3_InternalID, out var val2) && val2.Line.Target_Arr_OnfsetID != 0
                && Parent.CAM_Camera_SubParts.OnfsetID_Arr.TryGetValue(val2.Line.Target_Arr_OnfsetID, out var val3) && val3.SharedInID_Arr.Count > val.Index
                && Parent.CAM_Camera_SubParts.Target_Arr.TryGetValue(val3.SharedInID_Arr[val.Index], out var oldvalue))
            {
                oldvalue.z = value;
                Parent.CAM_Camera_SubParts.Target_Arr[val3.SharedInID_Arr[val.Index]] = oldvalue;
            }
        }

        private void SetTargetW(ushort InternalID, uint value)
        {
            if (Entry.TryGetValue(InternalID, out var val)
                && Parent.CAM_Table3.Lines.TryGetValue(val.Could_Table3_InternalID, out var val2) && val2.Line.Target_Arr_OnfsetID != 0
                && Parent.CAM_Camera_SubParts.OnfsetID_Arr.TryGetValue(val2.Line.Target_Arr_OnfsetID, out var val3) && val3.SharedInID_Arr.Count > val.Index
                && Parent.CAM_Camera_SubParts.Target_Arr.TryGetValue(val3.SharedInID_Arr[val.Index], out var oldvalue))
            {
                oldvalue.w = value;
                Parent.CAM_Camera_SubParts.Target_Arr[val3.SharedInID_Arr[val.Index]] = oldvalue;
            }
        }

        //--------------------------

        private float ReturnRoll(ushort InternalID)
        {
            if (Entry.TryGetValue(InternalID, out var val)
                && Parent.CAM_Table3.Lines.TryGetValue(val.Could_Table3_InternalID, out var val2) && val2.Line.Roll_Arr_OnfsetID != 0
                && Parent.CAM_Camera_SubParts.OnfsetID_Arr.TryGetValue(val2.Line.Roll_Arr_OnfsetID, out var val3) && val3.SharedInID_Arr.Count > val.Index
                && Parent.CAM_Camera_SubParts.Roll_Arr.TryGetValue(val3.SharedInID_Arr[val.Index], out var value))
            {
                return value;
            }
            return 0;
        }

        private float ReturnFov(ushort InternalID)
        {
            if (Entry.TryGetValue(InternalID, out var val)
                && Parent.CAM_Table3.Lines.TryGetValue(val.Could_Table3_InternalID, out var val2) && val2.Line.Fov_Arr_OnfsetID != 0
                && Parent.CAM_Camera_SubParts.OnfsetID_Arr.TryGetValue(val2.Line.Fov_Arr_OnfsetID, out var val3) && val3.SharedInID_Arr.Count > val.Index
                && Parent.CAM_Camera_SubParts.Fov_Arr.TryGetValue(val3.SharedInID_Arr[val.Index], out var value))
            {
                return value;
            }
            return 0;
        }

        private void SetRoll(ushort InternalID, float value)
        {
            if (Entry.TryGetValue(InternalID, out var val)
                && Parent.CAM_Table3.Lines.TryGetValue(val.Could_Table3_InternalID, out var val2) && val2.Line.Roll_Arr_OnfsetID != 0
                && Parent.CAM_Camera_SubParts.OnfsetID_Arr.TryGetValue(val2.Line.Roll_Arr_OnfsetID, out var val3) && val3.SharedInID_Arr.Count > val.Index
                && Parent.CAM_Camera_SubParts.Roll_Arr.ContainsKey(val3.SharedInID_Arr[val.Index]))
            {
                Parent.CAM_Camera_SubParts.Roll_Arr[val3.SharedInID_Arr[val.Index]] = value;
            }
        }

        private void SetFov(ushort InternalID, float value)
        {
            if (Entry.TryGetValue(InternalID, out var val)
                && Parent.CAM_Table3.Lines.TryGetValue(val.Could_Table3_InternalID, out var val2) && val2.Line.Fov_Arr_OnfsetID != 0
                && Parent.CAM_Camera_SubParts.OnfsetID_Arr.TryGetValue(val2.Line.Fov_Arr_OnfsetID, out var val3) && val3.SharedInID_Arr.Count > val.Index
                && Parent.CAM_Camera_SubParts.Fov_Arr.ContainsKey(val3.SharedInID_Arr[val.Index]))
            {
                Parent.CAM_Camera_SubParts.Fov_Arr[val3.SharedInID_Arr[val.Index]] = value;
            }
        }

        //--------------------------

        private short ReturnFrame(ushort InternalID)
        {
            if (Get_Is_Frame_Visible(InternalID) && Entry.TryGetValue(InternalID, out var val)
                && Parent.CAM_Table3.Lines.TryGetValue(val.Could_Table3_InternalID, out var val2) && val2.Line.Frame_Arr_OnfsetID != 0
                && Parent.CAM_Camera_SubParts.OnfsetID_Arr.TryGetValue(val2.Line.Frame_Arr_OnfsetID, out var val3) && val3.SharedInID_Arr.Count > val.Index
                && Parent.CAM_Camera_SubParts.Frame_Arr.TryGetValue(val3.SharedInID_Arr[val.Index], out var value))
            {
                return value;
            }
            return 0;
        }

        private void SetFrame(ushort InternalID, short value)
        {
            if (Get_Is_Frame_Visible(InternalID) && Entry.TryGetValue(InternalID, out var val)
                && Parent.CAM_Table3.Lines.TryGetValue(val.Could_Table3_InternalID, out var val2) && val2.Line.Frame_Arr_OnfsetID != 0
                && Parent.CAM_Camera_SubParts.OnfsetID_Arr.TryGetValue(val2.Line.Frame_Arr_OnfsetID, out var val3) && val3.SharedInID_Arr.Count > val.Index
                && Parent.CAM_Camera_SubParts.Frame_Arr.ContainsKey(val3.SharedInID_Arr[val.Index]))
            {
                Parent.CAM_Camera_SubParts.Frame_Arr[val3.SharedInID_Arr[val.Index]] = value;
            }
        }

        #endregion

        #region metodos para o GL

        private CAM_OBJ_DATA_REP GetCameraFullRepToGL(ushort CamObject_InternalID) 
        {
            CAM_OBJ_DATA_REP rep = new CAM_OBJ_DATA_REP();

            var sub = Get_Cam_Sub_Data_Rep(CamObject_InternalID);
            rep.Could_Table3_InternalID = sub.Could_Table3_InternalID;
            rep.IndexCameraObject = sub.IndexCameraObject;
            rep.IndexTable3 = sub.IndexTable3;
            rep.CanRenderPyramid = sub.positionExist;
            rep.positionID = sub.positionID;
            rep.targetID = sub.targetID;

            var v = GetCompleteCameraRepresentation(sub.vPos, sub.vTarget, sub.roll, sub.fovy);

            rep.CanRenderThinBoxLine = v.CanRenderThinBoxLine;
            rep.Pyramid = v.Pyramid;
            rep.Tritop = v.Tritop;
            rep.ThinBoxLineP1 = v.ThinBoxP1;
            rep.ThinBoxLineT2 = v.ThinBoxT2;
            rep.PosPointMatrix = v.PosPointMatrix;
            rep.PosBoxMatrix = v.PosBoxMatrix;
            rep.TargetPointMatrix = v.TargetPointMatrix;
            rep.TargetBoxMatrix = v.TargetBoxMatrix;

            return rep;
        }

        private CAM_SUB_DATA_REP Get_Cam_Sub_Data_Rep(ushort CamObject_InternalID) 
        {
            CAM_SUB_DATA_REP rep = new CAM_SUB_DATA_REP();

            if (Entry.ContainsKey(CamObject_InternalID))
            {
                (ushort Could_Table3_InternalID, INDEX IndexCameraObject) = Entry[CamObject_InternalID];
                rep.Could_Table3_InternalID = Could_Table3_InternalID;
                rep.IndexCameraObject = IndexCameraObject;

                ONFSETID Position_Arr_OnfsetID = 0;
                ONFSETID Target_Arr_OnfsetID = 0;
                ONFSETID Fov_Arr_OnfsetID = 0;
                ONFSETID Roll_Arr_OnfsetID = 0;

                if (Parent.CAM_Table3.Lines.TryGetValue(Could_Table3_InternalID, out (My_CAM_Table3_LineEntry Line, INDEX IndexTable3) t3value))
                {
                    rep.IndexTable3 = t3value.IndexTable3;
                    Position_Arr_OnfsetID = t3value.Line.CamPos_Arr_OnfsetID;
                    Target_Arr_OnfsetID = t3value.Line.Target_Arr_OnfsetID;
                    Fov_Arr_OnfsetID = t3value.Line.Fov_Arr_OnfsetID;
                    Roll_Arr_OnfsetID = t3value.Line.Roll_Arr_OnfsetID;
                }

                ushort getSubPartId(ushort Arr_OnfsetID)
                {
                    if (Parent.CAM_Camera_SubParts.OnfsetID_Arr.TryGetValue(Arr_OnfsetID, out (CamSubPartOnfsetID OnfsetType, List<ushort> SharedInID_Arr) value)
                        && value.SharedInID_Arr.Count > IndexCameraObject)
                    {
                        return value.SharedInID_Arr[IndexCameraObject];
                    }
                    return 0;
                }

                ushort positionID = getSubPartId(Position_Arr_OnfsetID);
                ushort targetID = getSubPartId(Target_Arr_OnfsetID);
                ushort fovyID = getSubPartId(Fov_Arr_OnfsetID);
                ushort rollID = getSubPartId(Roll_Arr_OnfsetID);

                rep.positionID = positionID;
                rep.targetID = targetID;
                rep.fovyID = fovyID;
                rep.rollID = rollID;

                rep.positionExist = Parent.CAM_Camera_SubParts.CameraPosition_Arr.TryGetValue(positionID, out var pos);
                rep.targetExist = Parent.CAM_Camera_SubParts.Target_Arr.TryGetValue(targetID, out var target);
                bool fovyExist = Parent.CAM_Camera_SubParts.Fov_Arr.TryGetValue(fovyID, out var fovy);
                bool rollExist = Parent.CAM_Camera_SubParts.Roll_Arr.TryGetValue(rollID, out var roll);

                rep.fovy = fovy;
                rep.roll = roll;

                rep.vPos = new OtkVector3(pos.x / 100f, pos.y / 100f, pos.z / 100f);
                rep.vTarget = new OtkVector3(target.x / 100f, target.y / 100f, target.z / 100f);

            }

            return rep;
        }

        private static (
        OtkMatrix4 Pyramid,
        OtkMatrix3 Tritop,
        OtkMatrix4 ThinBoxP1,
        OtkMatrix4 ThinBoxT2,
        bool CanRenderThinBoxLine,
        OtkMatrix4 PosPointMatrix,
        OtkMatrix4 TargetPointMatrix,
        OtkMatrix4 PosBoxMatrix,
        OtkMatrix4 TargetBoxMatrix
        ) GetCompleteCameraRepresentation(
        OtkVector3 pos,
        OtkVector3 target,
        float rollDegrees,
        float fovyDegrees,
        float scaleDist = 7f,
        float aspectRatio = 16.0f / 9.0f,
        float thickness = 0.03f,
        float cubeScale = 0.2f
        )
        {
            // ==========================================
            // 1. ORIENTAÇÃO BASE COMPARTILHADA (Substitui redundâncias)
            // ==========================================
            OtkVector3 dir = target - pos;
            bool canRenderThinBox = dir.LengthSquared >= 0.0001f;

            // 1. Direção frontal (Forward)
            OtkVector3 forward = canRenderThinBox ? OtkVector3.Normalize(dir) : new OtkVector3(0, 0, -1);

            // 2. Definir um vetor 'Up' temporário do mundo com segurança contra Gimbal Lock
            // Se a câmera estiver olhando perfeitamente para cima ou para baixo (paralela ao eixo Y),
            // trocamos o vetor de referência global temporário para evitar divisão por zero/colapso.
            OtkVector3 worldUp = new OtkVector3(0.0f, 1.0f, 0.0f);
            if (MathF.Abs(OtkVector3.Dot(forward, worldUp)) > 0.99f)
            {
                worldUp = new OtkVector3(0.0f, 0.0f, 1.0f); // Usa o eixo Z como referência se estiver olhando verticalmente
            }

            // 3. Calcular o vetor Right provisório e o Up local da câmera antes do Roll
            OtkVector3 right = OtkVector3.Normalize(OtkVector3.Cross(forward, worldUp));
            OtkVector3 up = OtkVector3.Normalize(OtkVector3.Cross(right, forward));

            // 4. Aplicar o Roll (rotação em torno do eixo forward)
            if (MathF.Abs(rollDegrees) > 0.001f)
            {
                OtkMatrix4 rollRot = OtkMatrix4.CreateFromAxisAngle(forward, OtkMath.DegreesToRadians(rollDegrees));
                OtkVector4 rotatedUp = rollRot * new OtkVector4(up, 0.0f);
                up = new OtkVector3(rotatedUp.X, rotatedUp.Y, rotatedUp.Z);

                // Recalcula o right mantendo a ortogonalidade perfeita após o roll
                right = OtkVector3.Normalize(OtkVector3.Cross(forward, up));
            }

            // ==========================================
            // 2. GERAÇÃO DA PIRÂMIDE E INDICADOR DE TOPO
            // ==========================================
            // 5. Dimensões do plano do Frustum
            float limitedfov = MathF.Abs(fovyDegrees);
            if (limitedfov > 200) { limitedfov = 200; }
            else if (limitedfov < 20) { limitedfov = 20; }

            float halfH = scaleDist * OtkMath.DegreesToRadians(limitedfov) / 2.0f;
            float halfW = halfH * aspectRatio;

            // Centro do plano frontal
            OtkVector3 center = pos + forward * scaleDist * (OtkMath.DegreesToRadians(fovyDegrees + 3));

            // 6. As 4 Quinas calculadas corretamente usando o Up e o Right reais da câmera
            OtkVector3 topLeft = center + (up * halfH) - (right * halfW);
            OtkVector3 topRight = center + (up * halfH) + (right * halfW);
            OtkVector3 bottomLeft = center - (up * halfH) - (right * halfW);
            OtkVector3 bottomRight = center - (up * halfH) + (right * halfW);

            var pyramid = new OtkMatrix4(
                topLeft.X, topLeft.Y, topLeft.Z, pos.X,
                bottomLeft.X, bottomLeft.Y, bottomLeft.Z, pos.Y,
                bottomRight.X, bottomRight.Y, bottomRight.Z, pos.Z,
                topRight.X, topRight.Y, topRight.Z, 0
            );

            // --- INDICADOR DE TOPO (Triângulo para mostrar o lado superior/Roll) ---
            OtkVector3 topCenter = ((topLeft + topRight) * 0.5f) + (up * 0.05f);
            float indicatorSize = halfW * 0.5f; // Tamanho proporcional à largura da câmera

            // Os 3 vértices do triângulo indicador
            OtkVector3 triLeft = topCenter - (right * indicatorSize);
            OtkVector3 triRight = topCenter + (right * indicatorSize);
            OtkVector3 triTip = topCenter + (up * (indicatorSize * 0.5f)); // A ponta aponta para cima

            var tritop = new OtkMatrix3(triLeft, triRight, triTip);


            // ==========================================
            // 3. GERAÇÃO DO THIN BOX LINE (LINHA SÓLIDA)
            // ==========================================
            OtkMatrix4 thinBoxP1 = OtkMatrix4.Zero;
            OtkMatrix4 thinBoxT2 = OtkMatrix4.Zero;

            if (canRenderThinBox)
            {
                OtkVector3 thickRight = right * thickness;
                OtkVector3 thickUp = up * thickness;

                // 3. Os 4 vértices na base (ao redor de 'pos')
                OtkVector3 v0 = pos - thickRight - thickUp; // Inferior Esquerda
                OtkVector3 v1 = pos + thickRight - thickUp; // Inferior Direita
                OtkVector3 v2 = pos + thickRight + thickUp; // Superior Direita
                OtkVector3 v3 = pos - thickRight + thickUp; // Superior Esquerda

                // 4. Os 4 vértices no topo (ao redor de 'target')
                OtkVector3 v4 = target - thickRight - thickUp; // Inferior Esquerda (Alvo)
                OtkVector3 v5 = target + thickRight - thickUp; // Inferior Direita (Alvo)
                OtkVector3 v6 = target + thickRight + thickUp; // Superior Direita (Alvo)
                OtkVector3 v7 = target - thickRight + thickUp; // Superior Esquerda (Alvo)

                thinBoxP1 = new OtkMatrix4(
                    new OtkVector4(v0, 0),
                    new OtkVector4(v1, 0),
                    new OtkVector4(v2, 0),
                    new OtkVector4(v3, 0)
                );
                thinBoxT2 = new OtkMatrix4(
                    new OtkVector4(v4, 0),
                    new OtkVector4(v5, 0),
                    new OtkVector4(v6, 0),
                    new OtkVector4(v7, 0)
                );
            }


            // ==========================================
            // 4. MATRIZES DOS CUBOS (POSITION E TARGET)
            // ==========================================
            // 1. MATRIZ DO CUBO DA CÂMERA (POSITION)
            // Monta a matriz de rotação da câmera 
            // (Assumindo que o cubo padrão olha para -Z localmente)
            OtkMatrix4 rotCam = new OtkMatrix4(
                new OtkVector4(right, 0.0f),
                new OtkVector4(up, 0.0f),
                new OtkVector4(-forward, 0.0f),
                new OtkVector4(0.0f, 0.0f, 0.0f, 1.0f)
            );

            // Matriz Model final para o cubo da posição (Escala * Rotação * Translação)
            OtkMatrix4 posPointMatrix = OtkMatrix4.CreateScale(cubeScale * 1.2f) * rotCam * OtkMatrix4.CreateTranslation(pos);
            OtkMatrix4 posBoxMatrix = OtkMatrix4.CreateScale(cubeScale * 2f) * rotCam * OtkMatrix4.CreateTranslation(pos);


            // 2. MATRIZ DO CUBO DO ALVO (TARGET)
            // O cubo do target olha de volta para a câmera para ficarem "espelhados"
            OtkVector3 forwardTarget = canRenderThinBox ? OtkVector3.Normalize(pos - target) : new OtkVector3(0, 0, 1);
            OtkVector3 worldUpTarget = new OtkVector3(0.0f, 1.0f, 0.0f);
            if (MathF.Abs(OtkVector3.Dot(forwardTarget, worldUpTarget)) > 0.99f)
            {
                worldUpTarget = new OtkVector3(0.0f, 0.0f, 1.0f);
            }
            OtkVector3 rightTarget = OtkVector3.Normalize(OtkVector3.Cross(forwardTarget, worldUpTarget));
            OtkVector3 upTarget = OtkVector3.Normalize(OtkVector3.Cross(rightTarget, forwardTarget));

            OtkMatrix4 rotTarget = new OtkMatrix4(
                new OtkVector4(rightTarget, 0.0f),
                new OtkVector4(upTarget, 0.0f),
                new OtkVector4(-forwardTarget, 0.0f),
                new OtkVector4(0.0f, 0.0f, 0.0f, 1.0f)
            );

            // Matriz Model final para o cubo do alvo
            OtkMatrix4 targetPointMatrix = OtkMatrix4.CreateScale(cubeScale * 0.7f * 1.2f) * rotTarget * OtkMatrix4.CreateTranslation(target);
            OtkMatrix4 targetBoxMatrix = OtkMatrix4.CreateScale(cubeScale * 0.7f * 2f) * rotTarget * OtkMatrix4.CreateTranslation(target);


            return (pyramid, tritop, thinBoxP1, thinBoxT2, canRenderThinBox, posPointMatrix, targetPointMatrix, posBoxMatrix, targetBoxMatrix);
        }

        private INDEX ReturnTable3IndexID(ushort CamObject_InternalID)
        {
            if (Parent.CAM_Table3.Lines.TryGetValue(Entry[CamObject_InternalID].Could_Table3_InternalID, out var value))
            {
                return value.IndexID;
            }
            return 0xFFFF;
        }

        private INDEX ReturnCamObjectIndexOrderID(ushort CamObject_InternalID)
        {
            return Entry[CamObject_InternalID].Index;
        }

        private int ReturnTable3EntryHashtableID(ushort CamObject_InternalID)
        {
            return (int)(((uint)GroupType.CAM_Table3 * 0x10000) + Entry[CamObject_InternalID].Could_Table3_InternalID);
        }

        #endregion

        #region move control

        private OtkVector3 GetObjPostion_ToCamera(ushort CamObject_InternalID, SubObjType SubObj)
        {
            if (SubObj == SubObjType.MAIN_OBJ && Entry.ContainsKey(CamObject_InternalID))
            {
                (ushort Could_Table3_InternalID, INDEX IndexCameraObject) = Entry[CamObject_InternalID];

                ONFSETID Position_Arr_OnfsetID = 0;

                if (Parent.CAM_Table3.Lines.TryGetValue(Could_Table3_InternalID, out (My_CAM_Table3_LineEntry Line, INDEX IndexTable3) t3value))
                {
                    Position_Arr_OnfsetID = t3value.Line.CamPos_Arr_OnfsetID;
                }

                ushort getSubPartId(ushort Arr_OnfsetID)
                {
                    if (Parent.CAM_Camera_SubParts.OnfsetID_Arr.TryGetValue(Arr_OnfsetID, out (CamSubPartOnfsetID OnfsetType, List<ushort> SharedInID_Arr) value)
                        && value.SharedInID_Arr.Count > IndexCameraObject)
                    {
                        return value.SharedInID_Arr[IndexCameraObject];
                    }
                    return 0;
                }

                ushort positionID = getSubPartId(Position_Arr_OnfsetID);

                bool positionExist = Parent.CAM_Camera_SubParts.CameraPosition_Arr.TryGetValue(positionID, out var pos);

                OtkVector3 vPos = new OtkVector3(pos.x / 100f, pos.y / 100f, pos.z / 100f);
                Utils.ToCameraCheckValue(ref vPos);
                return vPos;
            }

            return OtkVector3.Zero;
        }
        private float GetObjAngleY_ToCamera(ushort CamObject_InternalID, SubObjType SubObj)
        {
            return 0;
        }

        private SelectedSubObjType ReturnAllowedSubObjType(ushort ID)
        {
            return SelectedSubObjType.MAIN_OBJ;
        }

        private (MoveCombo combo, MoveCapacity capacity) ReturnMoveCapacity(ushort CamObject_InternalID, SelectedSubObjType selecteds)
        {
            return (MoveCombo.Node_CAM_CAMERA_OBJ, MoveCapacity.__HasPosition | MoveCapacity.__HasAngleAll | MoveCapacity.__It_is_a_OBJ_Type);
        }

        private OtkVector3 ReturnVector3ToMove(ushort CamObject_InternalID, WhatToMove move, SubObjToEdit subObj)
        {
            if (move == WhatToMove.POSITION && subObj == SubObjToEdit.MAIN_OBJ && Entry.ContainsKey(CamObject_InternalID))
            {
                (ushort Could_Table3_InternalID, INDEX IndexCameraObject) = Entry[CamObject_InternalID];

                ONFSETID Position_Arr_OnfsetID = 0;

                if (Parent.CAM_Table3.Lines.TryGetValue(Could_Table3_InternalID, out (My_CAM_Table3_LineEntry Line, INDEX IndexTable3) t3value))
                {
                    Position_Arr_OnfsetID = t3value.Line.CamPos_Arr_OnfsetID;
                }

                ushort getSubPartId(ushort Arr_OnfsetID)
                {
                    if (Parent.CAM_Camera_SubParts.OnfsetID_Arr.TryGetValue(Arr_OnfsetID, out (CamSubPartOnfsetID OnfsetType, List<ushort> SharedInID_Arr) value)
                        && value.SharedInID_Arr.Count > IndexCameraObject)
                    {
                        return value.SharedInID_Arr[IndexCameraObject];
                    }
                    return 0;
                }

                ushort positionID = getSubPartId(Position_Arr_OnfsetID);

                bool positionExist = Parent.CAM_Camera_SubParts.CameraPosition_Arr.TryGetValue(positionID, out var pos);

                OtkVector3 vPos = new OtkVector3(pos.x / 100f, pos.y / 100f, pos.z / 100f);
                Utils.ToMoveCheckLimits(ref vPos);
                return vPos;
            }

            return OtkVector3.Zero;
        }

        private void SetVector3ToMove(ushort CamObject_InternalID, WhatToMove move, SelectedSubObjType subObj, bool IsRelative, OtkVector3 value)
        {
            if (move == WhatToMove.POSITION && subObj == SelectedSubObjType.MAIN_OBJ && Entry.ContainsKey(CamObject_InternalID))
            {
                (ushort Could_Table3_InternalID, INDEX IndexCameraObject) = Entry[CamObject_InternalID];

                ONFSETID Position_Arr_OnfsetID = 0;

                if (Parent.CAM_Table3.Lines.TryGetValue(Could_Table3_InternalID, out (My_CAM_Table3_LineEntry Line, INDEX IndexTable3) t3value))
                {
                    Position_Arr_OnfsetID = t3value.Line.CamPos_Arr_OnfsetID;
                }

                ushort getSubPartId(ushort Arr_OnfsetID)
                {
                    if (Parent.CAM_Camera_SubParts.OnfsetID_Arr.TryGetValue(Arr_OnfsetID, out (CamSubPartOnfsetID OnfsetType, List<ushort> SharedInID_Arr) value)
                        && value.SharedInID_Arr.Count > IndexCameraObject)
                    {
                        return value.SharedInID_Arr[IndexCameraObject];
                    }
                    return 0;
                }

                ushort positionID = getSubPartId(Position_Arr_OnfsetID);

                bool positionExist = Parent.CAM_Camera_SubParts.CameraPosition_Arr.TryGetValue(positionID, out var pos);

                OtkVector3 vPos = new OtkVector3(pos.x, pos.y, pos.z);

                if (IsRelative)
                {
                    vPos += (value * 100f);
                }
                else 
                {
                    vPos = (value * 100f);
                }

                Utils.ToMoveCheckLimits(ref vPos);

                if (positionExist)
                {
                    Parent.CAM_Camera_SubParts.CameraPosition_Arr[positionID] = (vPos.X, vPos.Y, vPos.Z, pos.w);
                }
            }
            
            else if (move == WhatToMove.SCALE && subObj == SelectedSubObjType.MAIN_OBJ && IsRelative && Entry.ContainsKey(CamObject_InternalID))
            {
                (ushort Could_Table3_InternalID, INDEX IndexCameraObject) = Entry[CamObject_InternalID];

                ONFSETID Fov_Arr_OnfsetID = 0;

                if (Parent.CAM_Table3.Lines.TryGetValue(Could_Table3_InternalID, out (My_CAM_Table3_LineEntry Line, INDEX IndexTable3) t3value))
                {
                    Fov_Arr_OnfsetID = t3value.Line.Fov_Arr_OnfsetID;
                }

                ushort getSubPartId(ushort Arr_OnfsetID)
                {
                    if (Parent.CAM_Camera_SubParts.OnfsetID_Arr.TryGetValue(Arr_OnfsetID, out (CamSubPartOnfsetID OnfsetType, List<ushort> SharedInID_Arr) value)
                        && value.SharedInID_Arr.Count > IndexCameraObject)
                    {
                        return value.SharedInID_Arr[IndexCameraObject];
                    }
                    return 0;
                }
                ushort fovyID = getSubPartId(Fov_Arr_OnfsetID);

                bool fovyExist = Parent.CAM_Camera_SubParts.Fov_Arr.TryGetValue(fovyID, out var fovy);
                fovy += value.Z;
                Utils.ToMoveCheckLimits(ref fovy);

                if (fovyExist) 
                {
                    Parent.CAM_Camera_SubParts.Fov_Arr[fovyID] = fovy;
                }

            }

            else if (move == WhatToMove.ANGLE && subObj == SelectedSubObjType.MAIN_OBJ && IsRelative && Entry.ContainsKey(CamObject_InternalID))
            {
                (ushort Could_Table3_InternalID, INDEX IndexCameraObject) = Entry[CamObject_InternalID];

                ONFSETID Position_Arr_OnfsetID = 0;
                ONFSETID Target_Arr_OnfsetID = 0;
                ONFSETID Roll_Arr_OnfsetID = 0;

                if (Parent.CAM_Table3.Lines.TryGetValue(Could_Table3_InternalID, out (My_CAM_Table3_LineEntry Line, INDEX IndexTable3) t3value))
                {
                    Position_Arr_OnfsetID = t3value.Line.CamPos_Arr_OnfsetID;
                    Target_Arr_OnfsetID = t3value.Line.Target_Arr_OnfsetID;
                    Roll_Arr_OnfsetID = t3value.Line.Roll_Arr_OnfsetID;
                }

                ushort getSubPartId(ushort Arr_OnfsetID)
                {
                    if (Parent.CAM_Camera_SubParts.OnfsetID_Arr.TryGetValue(Arr_OnfsetID, out (CamSubPartOnfsetID OnfsetType, List<ushort> SharedInID_Arr) value)
                        && value.SharedInID_Arr.Count > IndexCameraObject)
                    {
                        return value.SharedInID_Arr[IndexCameraObject];
                    }
                    return 0;
                }

                //-----------------

                if (value.Z != 0)
                {
                    ushort rollID = getSubPartId(Roll_Arr_OnfsetID);
                    bool rollExist = Parent.CAM_Camera_SubParts.Roll_Arr.TryGetValue(rollID, out var roll);

                    float newRollDegrees = OtkMath.RadiansToDegrees(OtkMath.DegreesToRadians(roll) + value.Z);
                    Utils.ToMoveCheckLimits(ref newRollDegrees);
                    if (rollExist)
                    {
                        Parent.CAM_Camera_SubParts.Roll_Arr[rollID] = newRollDegrees;
                    }
                }
                else if (value.Y != 0 || value.X != 0)
                {
                    ushort positionID = getSubPartId(Position_Arr_OnfsetID);
                    ushort targetID = getSubPartId(Target_Arr_OnfsetID);

                    bool positionExist = Parent.CAM_Camera_SubParts.CameraPosition_Arr.TryGetValue(positionID, out var pos);
                    bool targetExist = Parent.CAM_Camera_SubParts.Target_Arr.TryGetValue(targetID, out var target);

                    OtkVector3 vPos = new OtkVector3(pos.x, pos.y, pos.z);
                    OtkVector3 vTarget = new OtkVector3(target.x, target.y, target.z);

                    var newTarget = UpdateTargetFromEulerDelta(vPos, vTarget, value);
                    Utils.ToMoveCheckLimits(ref newTarget);
                    if (positionExist && targetExist)
                    {
                        Parent.CAM_Camera_SubParts.Target_Arr[targetID] = (newTarget.X, newTarget.Y, newTarget.Z, target.w);
                    }
                }
               
            }

        }

        private OtkMatrix4 ReturnMatrix4ToGizmo(ushort CamObject_InternalID, SubObjToEdit subObj)
        {
            if (subObj == SubObjToEdit.MAIN_OBJ && Entry.ContainsKey(CamObject_InternalID))
            {
                (ushort Could_Table3_InternalID, INDEX IndexCameraObject) = Entry[CamObject_InternalID];

                ONFSETID Position_Arr_OnfsetID = 0;
                ONFSETID Target_Arr_OnfsetID = 0;
                ONFSETID Fov_Arr_OnfsetID = 0;
                ONFSETID Roll_Arr_OnfsetID = 0;

                if (Parent.CAM_Table3.Lines.TryGetValue(Could_Table3_InternalID, out (My_CAM_Table3_LineEntry Line, INDEX IndexTable3) t3value))
                {
                    Position_Arr_OnfsetID = t3value.Line.CamPos_Arr_OnfsetID;
                    Target_Arr_OnfsetID = t3value.Line.Target_Arr_OnfsetID;
                    Fov_Arr_OnfsetID = t3value.Line.Fov_Arr_OnfsetID;
                    Roll_Arr_OnfsetID = t3value.Line.Roll_Arr_OnfsetID;
                }

                ushort getSubPartId(ushort Arr_OnfsetID)
                {
                    if (Parent.CAM_Camera_SubParts.OnfsetID_Arr.TryGetValue(Arr_OnfsetID, out (CamSubPartOnfsetID OnfsetType, List<ushort> SharedInID_Arr) value)
                        && value.SharedInID_Arr.Count > IndexCameraObject)
                    {
                        return value.SharedInID_Arr[IndexCameraObject];
                    }
                    return 0;
                }

                ushort positionID = getSubPartId(Position_Arr_OnfsetID);
                ushort targetID = getSubPartId(Target_Arr_OnfsetID);
                ushort fovyID = getSubPartId(Fov_Arr_OnfsetID);
                ushort rollID = getSubPartId(Roll_Arr_OnfsetID);

                bool positionExist = Parent.CAM_Camera_SubParts.CameraPosition_Arr.TryGetValue(positionID, out var pos);
                bool targetExist = Parent.CAM_Camera_SubParts.Target_Arr.TryGetValue(targetID, out var target);
                bool fovyExist = Parent.CAM_Camera_SubParts.Fov_Arr.TryGetValue(fovyID, out var fovy);
                bool rollExist = Parent.CAM_Camera_SubParts.Roll_Arr.TryGetValue(rollID, out var roll);

                OtkVector3 vPos = new OtkVector3(pos.x / 100f, pos.y / 100f, pos.z / 100f);
                OtkVector3 vTarget = new OtkVector3(target.x / 100f, target.y / 100f, target.z / 100f);

                Utils.ToMoveCheckLimits(ref vPos);
                Utils.ToMoveCheckLimits(ref vTarget);
                Utils.ToMoveCheckLimits(ref fovy);
                Utils.ToMoveCheckLimits(ref roll);

                OtkMatrix4 rot = ToCameraModelOtkMatrixRotation(vPos, vTarget, roll);

                OtkVector3 scale = OtkVector3.One;
                scale.Z = fovy;

                return OtkMatrix4.CreateScale(scale) * rot * OtkMatrix4.CreateTranslation(vPos);
            }

            return OtkMatrix4.Identity;
        }

        private static OtkMatrix4 ToCameraModelOtkMatrixRotation(OtkVector3 pos, OtkVector3 target, float rollDegrees)
        {
            OtkVector3 dir = target - pos;
            bool hasDirection = dir.LengthSquared >= 0.0001f;

            // Direção de visão (se target == pos, usa -Z como fallback)
            OtkVector3 forward = hasDirection ? OtkVector3.Normalize(dir) : new OtkVector3(0.0f, 0.0f, -1.0f);

            // Referência Up segura contra alinhamento vertical
            OtkVector3 worldUp = new OtkVector3(0.0f, 1.0f, 0.0f);
            if (MathF.Abs(OtkVector3.Dot(forward, worldUp)) > 0.99f)
            {
                worldUp = new OtkVector3(0.0f, 0.0f, 1.0f);
            }

            OtkVector3 right = OtkVector3.Normalize(OtkVector3.Cross(forward, worldUp));
            OtkVector3 up = OtkVector3.Normalize(OtkVector3.Cross(right, forward));

            // Aplica o Roll em torno do eixo forward
            if (MathF.Abs(rollDegrees) > 0.001f)
            {
                OtkMatrix4 rollRot = OtkMatrix4.CreateFromAxisAngle(forward, OtkMath.DegreesToRadians(rollDegrees));
                OtkVector4 rotatedUp = rollRot * new OtkVector4(up, 0.0f);
                up = OtkVector3.Normalize(new OtkVector3(rotatedUp.X, rotatedUp.Y, rotatedUp.Z));
                right = OtkVector3.Normalize(OtkVector3.Cross(forward, up));
            }

            // Eixos locais da câmera: X = right, Y = up, Z = -forward (frente em -Z)
            // Na construção por colunas de OtkMatrix4 no OpenTK:
            OtkMatrix4 rotation = new OtkMatrix4(
                new OtkVector4(right, 0.0f),
                new OtkVector4(up, 0.0f),
                new OtkVector4(-forward, 0.0f),
                new OtkVector4(0.0f, 0.0f, 0.0f, 1.0f)
            );

            return rotation;
        }

        public static OtkVector3 UpdateTargetFromEulerDelta(
        OtkVector3 pos,
        OtkVector3 currentTarget,
        OtkVector3 deltaPitchYawRollRadians, // X = pitch (rad), Y = yaw (rad), Z = roll (rad)
        float minPitchDegrees = -89.9f,
        float maxPitchDegrees = 89.9f,
        float defaultTargetDistance = 6.0f)
        {
            OtkVector3 offset = currentTarget - pos;
            float radius = offset.Length;

            if (radius < 0.0001f)
            {
                offset = new OtkVector3(0.0f, 0.0f, -defaultTargetDistance);
                radius = defaultTargetDistance;
            }

            OtkVector3 dir = offset / radius;

            // 1. Pitch e Yaw atuais em radianos a partir de (currentTarget - pos)
            float pitchRad = MathF.Asin(Math.Clamp(dir.Y, -1.0f, 1.0f));
            float yawRad = MathF.Atan2(dir.X, -dir.Z);

            // 2. Aplica delta de pitch (travado) e delta de yaw (360° livre)
            pitchRad = Math.Clamp(
                pitchRad + deltaPitchYawRollRadians.X,
                OtkMath.DegreesToRadians(minPitchDegrees),
                OtkMath.DegreesToRadians(maxPitchDegrees));
            yawRad += deltaPitchYawRollRadians.Y;

            // 3. Reconstrói a direção e o novo target mantendo a distância
            float cosPitch = MathF.Cos(pitchRad);
            OtkVector3 newDir = OtkVector3.Normalize(new OtkVector3(
                cosPitch * MathF.Sin(yawRad),
                MathF.Sin(pitchRad),
                -cosPitch * MathF.Cos(yawRad)));

            return pos + newDir * radius;
        }


        #endregion

        public IsDataContent GetPropDataSource(ushort LineID)
        {
            return new My_CAM_CAMERA_OBJECT_DataContent((Utf8ToWrite text) => DefineNodeText(LineID, text), GetRe4Version, GetEndianness, LineID, AdvancedProps);
        }
    }

    public sealed class My_CAM_Camera_SubParts
    {
        private readonly ZFile_CAM_Archive Parent;
        public IsRe4Version4 GetRe4Version { get => Parent.GetRe4Version; }
        public Endianness GetEndianness { get => Parent.GetEndianness; }

        public ushort IdForNewLine = 1;

        public Dictionary<ushort /*SharedInID*/, (CamSubPartOnfsetID OnfsetType, ONFSETID OnfsetID, INDEX Index)> FullListToNodes { get; } = [];

        public Dictionary<ONFSETID /*OnfsetID*/, (CamSubPartOnfsetID OnfsetType, List<ushort> SharedInID_Arr)> OnfsetID_Arr { get; } = [];



        // CamSubPartGroupID.Frame, value
        public Dictionary<ushort /*SharedInID*/, short /*Frame*/> Frame_Arr { get; } = [];

        // CamSubPartGroupID.CamPos, value
        public Dictionary<ushort /*SharedInID*/, (float x, float y, float z, uint w)> CameraPosition_Arr { get; } = [];

        // CamSubPartGroupID.Target, value
        public Dictionary<ushort /*SharedInID*/, (float x, float y, float z, uint w)> Target_Arr { get; } = [];

        // CamSubPartGroupID.Roll, value
        public Dictionary<ushort /*SharedInID*/, float /*Roll*/> Roll_Arr { get; } = [];

        // CamSubPartGroupID.Fov, value
        public Dictionary<ushort /*SharedInID*/, float /*Fov*/> Fov_Arr { get; } = [];

 

        public My_CAM_Camera_SubParts(ZFile_CAM_Archive parent)
        {
            Parent = parent;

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
                ReturnMoveTriggerZone = NodeMoveMethods.ReturnMoveTriggerZone_Null,
                SetMoveTriggerZone = NodeMoveMethods.SetMoveTriggerZone_Null,
                ReturnAllowedSubObjType = ReturnAllowedSubObjType,
            };

            MethodsForGL = new My_CAM_Sub_Parts_MethodsForGL
            { 
                GetHasPosToGL = GetHasPosToGL,
                GetSubObjPosToGL = GetSubObjPosToGL,
                GetCamSubPartOnfsetID = GetCamSubPartOnfsetID,
            };

            AdvancedProps = new AdvancedProps_CAM_SUB_PART();
            _ = new Set_None_AdvancedProps(AdvancedProps);
            AdvancedProps.GetCamSubPartOnfsetID = GetCamSubPartOnfsetID;
            AdvancedProps.ReturnOnfsetID = ReturnOnfsetID;
            AdvancedProps.SetOnfsetID = SetOnfsetID;
            AdvancedProps.ReturnPosX = ReturnPosX;
            AdvancedProps.ReturnPosY = ReturnPosY;
            AdvancedProps.ReturnPosZ = ReturnPosZ;
            AdvancedProps.ReturnPosW = ReturnPosW;
            AdvancedProps.ReturnTargetX = ReturnTargetX;
            AdvancedProps.ReturnTargetY = ReturnTargetY;
            AdvancedProps.ReturnTargetZ = ReturnTargetZ;
            AdvancedProps.ReturnTargetW = ReturnTargetW;
            AdvancedProps.SetPosX = SetPosX;
            AdvancedProps.SetPosY = SetPosY;
            AdvancedProps.SetPosZ = SetPosZ;
            AdvancedProps.SetPosW = SetPosW;
            AdvancedProps.SetTargetX = SetTargetX;
            AdvancedProps.SetTargetY = SetTargetY;
            AdvancedProps.SetTargetZ = SetTargetZ;
            AdvancedProps.SetTargetW = SetTargetW;
            AdvancedProps.ReturnRoll = ReturnRoll;
            AdvancedProps.SetRoll = SetRoll;
            AdvancedProps.ReturnFov = ReturnFov;
            AdvancedProps.SetFov = SetFov;
            AdvancedProps.ReturnFrame = ReturnFrame;
            AdvancedProps.SetFrame = SetFrame;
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
        public AdvancedProps_CAM_SUB_PART AdvancedProps { get; }


        public My_CAM_Sub_Parts_MethodsForGL MethodsForGL { get; }


        //metodos:

        #region metodos para os Nodes

        // texto do treeNode
        private void DefineNodeText(ushort ID, Utf8ToWrite text)
        {
            if (FullListToNodes.ContainsKey(ID))
            {
                CamSubPartOnfsetID OnfsetType = FullListToNodes[ID].OnfsetType;

                var type = OnfsetType switch
                {
                    CamSubPartOnfsetID.Frame => "Frame"u8,
                    CamSubPartOnfsetID.CamPos => "CamPos"u8,
                    CamSubPartOnfsetID.Target => "Target"u8,
                    CamSubPartOnfsetID.Roll => "Roll"u8,
                    CamSubPartOnfsetID.Fov => "Fov"u8,
                   _ => "Null"u8
                };

                text.WriteText("CAM Sub Object ("u8).WriteText(type)
                .WriteText(" / O_"u8).WriteDec(FullListToNodes[ID].OnfsetID)
                .WriteText(" / I_"u8).WriteDec(FullListToNodes[ID].Index).WriteText(")  "u8);

                switch (OnfsetType)
                {
                    case CamSubPartOnfsetID.Frame:
                        text.WriteText("Frame: "u8).WriteDec(Frame_Arr[ID]);
                        break;
                    case CamSubPartOnfsetID.CamPos:
                        text.WriteText("|CamPos| (x: "u8).WriteFloatR(CameraPosition_Arr[ID].x).WriteText(", y: ").WriteFloatR(CameraPosition_Arr[ID].y).WriteText(", z: ").WriteFloatR(CameraPosition_Arr[ID].z).WriteText(")"u8);
                        break;
                    case CamSubPartOnfsetID.Target:
                        text.WriteText("|Target| (x: "u8).WriteFloatR(Target_Arr[ID].x).WriteText(", y: ").WriteFloatR(Target_Arr[ID].y).WriteText(", z: ").WriteFloatR(Target_Arr[ID].z).WriteText(")"u8);
                        break;
                    case CamSubPartOnfsetID.Roll:
                        text.WriteText("Roll: "u8).WriteFloatR(Roll_Arr[ID]);
                        break;
                    case CamSubPartOnfsetID.Fov:
                        text.WriteText("Fov: "u8).WriteFloatR(Fov_Arr[ID]);
                        break;
                    default:
                        text.WriteText("Undefined Type!"u8);
                        break;
                }

                text.WriteText("   { InID: "u8).WriteDec(ID).WriteText("}"u8);
            }
            else
            {
                text.WriteText("CAM Camera Object Error Internal Line ID "u8).WriteDec(ID);
            }
        }

        private void DefineFakeNodeText(ushort ID, Utf8ToWrite text)
        {
           // aqui é sempre uma linha
        }

        private SysVector4 GetNodeColor(ushort ID)
        {
            if (!Globals.RenderFileCAM || !Globals.RenderCamCameraObj)
            {
                return MyStyle.NodeColorHided;
            }
            
            return MyStyle.NodeColorEntry;
        }

        private ushort AddNewLineID(byte initType)
        {
            CamSubPartOnfsetID camSubPartOnfsetID = (CamSubPartOnfsetID)initType;

            ushort newID = Utils.GetNewIdForNewLine(ref IdForNewLine, () => FullListToNodes);

            ONFSETID OnfID = 0;

            if (OnfsetID_Arr.ContainsKey(OnfID) == false)
            {
                OnfsetID_Arr.Add(OnfID, (CamSubPartOnfsetID.NULL, []));
            }

            OnfsetID_Arr[OnfID].SharedInID_Arr.Add(newID);
            int index = OnfsetID_Arr[OnfID].SharedInID_Arr.IndexOf(newID);

            FullListToNodes.Add(newID, (camSubPartOnfsetID, OnfID, (INDEX)index));
            switch (camSubPartOnfsetID)
            {
                case CamSubPartOnfsetID.Frame:
                    Frame_Arr.Add(newID, 0);
                    break;
                case CamSubPartOnfsetID.CamPos:
                    CameraPosition_Arr.Add(newID, (0,0,0,0));
                    break;
                case CamSubPartOnfsetID.Target:
                    Target_Arr.Add(newID, (0, 0, 0, 0));
                    break;
                case CamSubPartOnfsetID.Roll:
                    Roll_Arr.Add(newID, 0);
                    break;
                case CamSubPartOnfsetID.Fov:
                    Fov_Arr.Add(newID, 0);
                    break;
            }

            return newID;
        }

        private void RemoveLineID(ushort ID)
        {
            var old = FullListToNodes[ID];
            FullListToNodes.Remove(ID);
            OnfsetID_Arr[old.OnfsetID].SharedInID_Arr.Remove(ID);
            if (OnfsetID_Arr[old.OnfsetID].SharedInID_Arr.Count == 0)
            {
                OnfsetID_Arr.Remove(old.OnfsetID);
            }

            switch (old.OnfsetType)
            {
                case CamSubPartOnfsetID.Frame:
                    Frame_Arr.Remove(ID);
                    break;
                case CamSubPartOnfsetID.CamPos:
                    CameraPosition_Arr.Remove(ID);
                    break;
                case CamSubPartOnfsetID.Target:
                    Target_Arr.Remove(ID);
                    break;
                case CamSubPartOnfsetID.Roll:
                    Roll_Arr.Remove(ID);
                    break;
                case CamSubPartOnfsetID.Fov:
                    Fov_Arr.Remove(ID);
                    break;
            }

        }

        private void OnNodeChange()
        {
            foreach (var item in OnfsetID_Arr)
            {
                item.Value.SharedInID_Arr.Clear();
            }

            foreach (var item in Parent.MyContainer.NodeCAM_Sub_Objects.Items)
            {
                ushort key = item.ObjLineRef;
                if (FullListToNodes.ContainsKey(key) == false) { continue; }

                if (OnfsetID_Arr.ContainsKey(FullListToNodes[key].OnfsetID) == false)
                {
                    OnfsetID_Arr.Add(FullListToNodes[key].OnfsetID, (FullListToNodes[key].OnfsetType, new List<ushort>()));
                }

                OnfsetID_Arr[FullListToNodes[key].OnfsetID].SharedInID_Arr.Add(key);
                int index = OnfsetID_Arr[FullListToNodes[key].OnfsetID].SharedInID_Arr.IndexOf(key);
                var cont = FullListToNodes[key];
                cont.Index = (INDEX)index;
                FullListToNodes[key] = cont;
            }
        }

        #endregion

        #region adv metodos

        private CamSubPartOnfsetID GetCamSubPartOnfsetID(ushort SharedInID) => FullListToNodes.ContainsKey(SharedInID) ? FullListToNodes[SharedInID].OnfsetType : CamSubPartOnfsetID.NULL;

        private ONFSETID ReturnOnfsetID(ushort SharedInID) => FullListToNodes.ContainsKey(SharedInID) ? FullListToNodes[SharedInID].OnfsetID : (ushort)0;

        private void SetOnfsetID(ushort SharedInID, ONFSETID NewOnfsetID)
        {
            var cont = FullListToNodes[SharedInID];

            if (OnfsetID_Arr.ContainsKey(NewOnfsetID))
            {
                //caso já existir tem que verificar se é do mesmo tipo, se não for retorna e impede a mudança;

                var currentType = OnfsetID_Arr[NewOnfsetID].OnfsetType;
                if (cont.OnfsetType != currentType && NewOnfsetID != 0) // se for zero pode misturar
                {
                    return;
                }
            }
            else //NewOnfsetID caso o novo onfset não exista
            {
                OnfsetID_Arr.Add(NewOnfsetID, (cont.OnfsetType, []));
            }

            // remove old
            if (OnfsetID_Arr.ContainsKey(cont.OnfsetID))
            {
                OnfsetID_Arr[cont.OnfsetID].SharedInID_Arr.Remove(SharedInID);
                if (OnfsetID_Arr[cont.OnfsetID].SharedInID_Arr.Count == 0)
                {
                    OnfsetID_Arr.Remove(cont.OnfsetID);
                }
            }

            cont.OnfsetID = NewOnfsetID;
            cont.Index = 0;
            FullListToNodes[SharedInID] = cont;

            // nota no OnNodeChange é arrumado o OnfsetID_Arr e os indexs no FullListToNodes

            OnNodeChange(); // para corrigir os index
        }

        private float ReturnPosX(ushort SharedInID) => CameraPosition_Arr.ContainsKey(SharedInID) ? CameraPosition_Arr[SharedInID].x : 0;
        private float ReturnPosY(ushort SharedInID) => CameraPosition_Arr.ContainsKey(SharedInID) ? CameraPosition_Arr[SharedInID].y : 0;
        private float ReturnPosZ(ushort SharedInID) => CameraPosition_Arr.ContainsKey(SharedInID) ? CameraPosition_Arr[SharedInID].z : 0;
        private uint ReturnPosW(ushort SharedInID) => CameraPosition_Arr.ContainsKey(SharedInID) ? CameraPosition_Arr[SharedInID].w : 0;

        private float ReturnTargetX(ushort SharedInID) => Target_Arr.ContainsKey(SharedInID) ? Target_Arr[SharedInID].x : 0;
        private float ReturnTargetY(ushort SharedInID) => Target_Arr.ContainsKey(SharedInID) ? Target_Arr[SharedInID].y : 0;
        private float ReturnTargetZ(ushort SharedInID) => Target_Arr.ContainsKey(SharedInID) ? Target_Arr[SharedInID].z : 0;
        private uint ReturnTargetW(ushort SharedInID) => Target_Arr.ContainsKey(SharedInID) ? Target_Arr[SharedInID].w : 0;

        private float ReturnRoll(ushort SharedInID) => Roll_Arr.ContainsKey(SharedInID) ? Roll_Arr[SharedInID] : 0;
        private float ReturnFov(ushort SharedInID) => Fov_Arr.ContainsKey(SharedInID) ? Fov_Arr[SharedInID] : 0;
        private short ReturnFrame(ushort SharedInID) => Frame_Arr.ContainsKey(SharedInID) ? Frame_Arr[SharedInID] : (short)0;

        private void SetPosX(ushort SharedInID, float value) { if (CameraPosition_Arr.ContainsKey(SharedInID)) { var st = CameraPosition_Arr[SharedInID]; st.x = value; CameraPosition_Arr[SharedInID] = st; } }
        private void SetPosY(ushort SharedInID, float value) { if (CameraPosition_Arr.ContainsKey(SharedInID)) { var st = CameraPosition_Arr[SharedInID]; st.y = value; CameraPosition_Arr[SharedInID] = st; } }
        private void SetPosZ(ushort SharedInID, float value) { if (CameraPosition_Arr.ContainsKey(SharedInID)) { var st = CameraPosition_Arr[SharedInID]; st.z = value; CameraPosition_Arr[SharedInID] = st; } }
        private void SetPosW(ushort SharedInID, uint value) { if (CameraPosition_Arr.ContainsKey(SharedInID)) { var st = CameraPosition_Arr[SharedInID]; st.w = value; CameraPosition_Arr[SharedInID] = st; } }

        private void SetTargetX(ushort SharedInID, float value) { if (Target_Arr.ContainsKey(SharedInID)) { var st = Target_Arr[SharedInID]; st.x = value; Target_Arr[SharedInID] = st; } }
        private void SetTargetY(ushort SharedInID, float value) { if (Target_Arr.ContainsKey(SharedInID)) { var st = Target_Arr[SharedInID]; st.y = value; Target_Arr[SharedInID] = st; } }
        private void SetTargetZ(ushort SharedInID, float value) { if (Target_Arr.ContainsKey(SharedInID)) { var st = Target_Arr[SharedInID]; st.z = value; Target_Arr[SharedInID] = st; } }
        private void SetTargetW(ushort SharedInID, uint value) { if (Target_Arr.ContainsKey(SharedInID)) { var st = Target_Arr[SharedInID]; st.w = value; Target_Arr[SharedInID] = st; } }

        private void SetRoll(ushort SharedInID, float value) { if (Roll_Arr.ContainsKey(SharedInID)) { Roll_Arr[SharedInID] = value; } }
        private void SetFov(ushort SharedInID, float value) { if (Fov_Arr.ContainsKey(SharedInID)) { Fov_Arr[SharedInID] = value; } }
        private void SetFrame(ushort SharedInID, short value) { if (Frame_Arr.ContainsKey(SharedInID)) { Frame_Arr[SharedInID] = value; } }

        #endregion

        #region metodos GL

        private OtkVector3 GetSubObjPosToGL(ushort SharedInID) 
        {
            if (FullListToNodes.TryGetValue(SharedInID, out var val1) && val1.OnfsetType == CamSubPartOnfsetID.CamPos)
            {
                var pos = CameraPosition_Arr[SharedInID];
                OtkVector3 vpos = new OtkVector3(pos.x / 100f, pos.y / 100f, pos.z / 100f);
                Utils.ToMoveCheckLimits(ref vpos);
                return vpos;
            }
            else if (FullListToNodes.TryGetValue(SharedInID, out var val2) && val2.OnfsetType == CamSubPartOnfsetID.Target)
            {
                var target = Target_Arr[SharedInID];
                OtkVector3 vtarget = new OtkVector3(target.x / 100f, target.y / 100f, target.z / 100f);
                Utils.ToMoveCheckLimits(ref vtarget);
                return vtarget;
            }
            return OtkVector3.Zero;
        }

        private bool GetHasPosToGL(ushort SharedInID) 
        {
            if (FullListToNodes.TryGetValue(SharedInID, out var val) 
            && (val.OnfsetType == CamSubPartOnfsetID.CamPos || val.OnfsetType == CamSubPartOnfsetID.Target))
            {
                return true;
            }
            return false;
        }

        #endregion

        #region move control

        private OtkVector3 GetObjPostion_ToCamera(ushort SharedInID, SubObjType SubObj)
        {
            if (SubObj == SubObjType.MAIN_OBJ && FullListToNodes.TryGetValue(SharedInID, out var val1) && val1.OnfsetType == CamSubPartOnfsetID.CamPos)
            {
                var pos = CameraPosition_Arr[SharedInID];
                OtkVector3 vpos = new OtkVector3(pos.x / 100f, pos.y / 100f, pos.z / 100f);
                Utils.ToCameraCheckValue(ref vpos);
                return vpos;
            }
            else if (SubObj == SubObjType.MAIN_OBJ && FullListToNodes.TryGetValue(SharedInID, out var val2) && val2.OnfsetType == CamSubPartOnfsetID.Target)
            {
                var target = Target_Arr[SharedInID];
                OtkVector3 vtarget = new OtkVector3(target.x / 100f, target.y / 100f, target.z / 100f);
                Utils.ToCameraCheckValue(ref vtarget);
                return vtarget;
            }

            return OtkVector3.Zero;
        }

        private SelectedSubObjType ReturnAllowedSubObjType(ushort SharedInID)
        {
            if (FullListToNodes.TryGetValue(SharedInID, out var val)
            && (val.OnfsetType == CamSubPartOnfsetID.CamPos || val.OnfsetType == CamSubPartOnfsetID.Target))
            {
                return SelectedSubObjType.MAIN_OBJ;
            }
            return SelectedSubObjType.NONE;
        }

        private (MoveCombo combo, MoveCapacity capacity) ReturnMoveCapacity(ushort SharedInID, SelectedSubObjType selecteds)
        {
            if (FullListToNodes.TryGetValue(SharedInID, out var val1) && val1.OnfsetType == CamSubPartOnfsetID.CamPos)
            {
                return (MoveCombo.Node_CAM_SUBPART_POSITION, MoveCapacity.__HasPosition | MoveCapacity.__It_is_a_OBJ_Type);
            }
            else if (FullListToNodes.TryGetValue(SharedInID, out var val2) && val2.OnfsetType == CamSubPartOnfsetID.Target)
            {
                return (MoveCombo.Node_CAM_SUBPART_TARGET, MoveCapacity.__HasPosition | MoveCapacity.__It_is_a_OBJ_Type);
            }

            return (MoveCombo.DisableMoveObject, MoveCapacity.DisableMoveObject);
        }


        private OtkVector3 ReturnVector3ToMove(ushort SharedInID, WhatToMove move, SubObjToEdit subObj)
        {
            if (move == WhatToMove.POSITION && subObj == SubObjToEdit.MAIN_OBJ && FullListToNodes.TryGetValue(SharedInID, out var val1) && val1.OnfsetType == CamSubPartOnfsetID.CamPos)
            {
                var pos = CameraPosition_Arr[SharedInID];
                OtkVector3 vpos = new OtkVector3(pos.x / 100f, pos.y / 100f, pos.z / 100f);
                Utils.ToMoveCheckLimits(ref vpos);
                return vpos;
            }
            else if (move == WhatToMove.POSITION && subObj == SubObjToEdit.MAIN_OBJ && FullListToNodes.TryGetValue(SharedInID, out var val2) && val2.OnfsetType == CamSubPartOnfsetID.Target)
            {
                var target = Target_Arr[SharedInID];
                OtkVector3 vtarget = new OtkVector3(target.x / 100f, target.y / 100f, target.z / 100f);
                Utils.ToMoveCheckLimits(ref vtarget);
                return vtarget;
            }
            return OtkVector3.Zero;
        }

        private void SetVector3ToMove(ushort SharedInID, WhatToMove move, SelectedSubObjType subObj, bool IsRelative, OtkVector3 value)
        {
            if (move == WhatToMove.POSITION && subObj == SelectedSubObjType.MAIN_OBJ && FullListToNodes.TryGetValue(SharedInID, out var val1) && val1.OnfsetType == CamSubPartOnfsetID.CamPos)
            {
                var pos = CameraPosition_Arr[SharedInID];
                OtkVector3 vpos = new OtkVector3(pos.x, pos.y, pos.z);

                if (IsRelative)
                {
                    vpos += (value * 100f);
                }
                else 
                {
                    vpos = (value * 100f);
                }
                Utils.ToMoveCheckLimits(ref vpos);
                CameraPosition_Arr[SharedInID] = (vpos.X, vpos.Y, vpos.Z, pos.w);
            }
            else if (move == WhatToMove.POSITION && subObj == SelectedSubObjType.MAIN_OBJ && FullListToNodes.TryGetValue(SharedInID, out var val2) && val2.OnfsetType == CamSubPartOnfsetID.Target)
            {
                var target = Target_Arr[SharedInID];
                OtkVector3 vtarget = new OtkVector3(target.x, target.y, target.z);

                if (IsRelative)
                {
                    vtarget += (value * 100f);
                }
                else
                {
                    vtarget = (value * 100f);
                }
                Utils.ToMoveCheckLimits(ref vtarget);
                Target_Arr[SharedInID] = (vtarget.X, vtarget.Y, vtarget.Z, target.w);
            }
        }

        private OtkMatrix4 ReturnMatrix4ToGizmo(ushort SharedInID, SubObjToEdit subObj)
        {
            if (subObj == SubObjToEdit.MAIN_OBJ && FullListToNodes.TryGetValue(SharedInID, out var val1) && val1.OnfsetType == CamSubPartOnfsetID.CamPos)
            {
                var pos = CameraPosition_Arr[SharedInID];
                OtkVector3 vpos = new OtkVector3(pos.x / 100f, pos.y / 100f, pos.z / 100f);
                Utils.ToMoveCheckLimits(ref vpos);
                return OtkMatrix4.CreateTranslation(vpos);
            }
            else if (subObj == SubObjToEdit.MAIN_OBJ && FullListToNodes.TryGetValue(SharedInID, out var val2) && val2.OnfsetType == CamSubPartOnfsetID.Target)
            {
                var target = Target_Arr[SharedInID];
                OtkVector3 vtarget = new OtkVector3(target.x / 100f, target.y / 100f, target.z / 100f);
                Utils.ToMoveCheckLimits(ref vtarget);
                return OtkMatrix4.CreateTranslation(vtarget);
            }

            return OtkMatrix4.Identity;
        }



        #endregion

        public IsDataContent GetPropDataSource(ushort LineID)
        {
            return new My_CAM_SUB_OBJECT_DataContent((text) => DefineNodeText(LineID, text), GetRe4Version, GetEndianness, LineID, AdvancedProps);
        }

    }


    public sealed class My_CAM_Table4_FilePart
    {
        private readonly ZFile_CAM_Archive Parent;
        public IsRe4Version4 GetRe4Version { get => Parent.GetRe4Version; }
        public Endianness GetEndianness { get => Parent.GetEndianness; }

        /// <summary>
        /// <para>InternalID, (Conteudo Table 4, IndexID)</para>
        /// </summary>
        public Dictionary<ushort, (My_CAM_Table4_LineEntry Line, INDEX IndexID)> Lines { get; }
        
        /// <summary>
        /// Id para ser usado para adicionar novas linhas table4;
        /// </summary>
        public ushort IdForNewLine = 1;

        public My_CAM_Table4_FilePart(ZFile_CAM_Archive parent)
        {
            Parent = parent;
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

            AdvancedProps = new AdvancedProps_CAM_Table4();
            _ = new Set_Base_AdvancedProps<My_CAM_Table4_LineEntry>((ushort ID) => Lines[ID].Line, AdvancedProps);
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
        public AdvancedProps_CAM_Table4 AdvancedProps { get; }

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
                text.WriteText(">:"u8).WriteDec(Lines[ID].IndexID)
                    .WriteText("  ["u8)
                    .WriteHex(Lines[ID].Line.Value.Enabled__CAM_Table_LerpData)
                    .WriteText("]["u8)
                    .WriteHex(Lines[ID].Line.Value.Source_Number__CAM_Table_LerpData)
                    .WriteText("]["u8)
                    .WriteHex(Lines[ID].Line.Value.Source_Suffix__CAM_Table_LerpData)
                    .WriteText("]["u8)
                    .WriteHex(Lines[ID].Line.Value.Destination_Number__CAM_Table_LerpData)
                    .WriteText("]["u8)
                    .WriteHex(Lines[ID].Line.Value.Destination_Suffix__CAM_Table_LerpData)
                    .WriteText("]["u8)
                    .WriteHex(Lines[ID].Line.Value.Attributes__CAM_Table_LerpData)
                    .WriteText("]("u8)
                    .WriteDec(Lines[ID].Line.Value.Interpolate_Frame__CAM_Table_LerpData.GetValue(GetEndianness))
                    .WriteText(")   (CAM TABLE 4)  {InID: "u8).WriteDec(ID).WriteText("}"u8);
            }
            else
            {
                text.WriteText("CAM TABLE 4 Error Internal Line ID "u8).WriteDec(ID);
            }
        }

        private void DefineFakeNodeText(ushort ID, Utf8ToWrite text)
        {
            // aqui é sempre uma linha
        }

        private SysVector4 GetNodeColor(ushort ID)
        {
            if (!Globals.RenderFileCAM)
            {
                return MyStyle.NodeColorHided;
            }
            return MyStyle.NodeColorEntry;
        }

        private ushort AddNewLineID(byte initType)
        {
            ushort newID = Utils.GetNewIdForNewLine(ref IdForNewLine, () => Lines);
            INDEX newIndexID = IndexUtils.GetNewValidIndexID(Lines);

            byte[] content = [];
            Lines.Add(newID, (new My_CAM_Table4_LineEntry(newID, GetEndianness, GetRe4Version, content), newIndexID));
            return newID;
        }

        private void RemoveLineID(ushort ID)
        {
            Lines.Remove(ID);
        }

        private void OnNodeChange()
        {
            IndexUtils.OnNodeChange(Lines, Parent.MyContainer.NodeCAM_Table4);
        }

        #endregion

        public IsDataContent GetPropDataSource(ushort LineID)
        {
            return new My_CAM_Table4_DataContent((text) => DefineNodeText(LineID, text), Lines[LineID].Line, AdvancedProps);
        }
    }

    public sealed unsafe class My_CAM_Table4_LineEntry : Box<My_CAM_Table4_LerpData_LineStruct>, IZ__Line
    {
        private const int LINE_LENGTH = ZFileConsts.LineArrayLength_CAM_TABLE_4;

        public ushort InternalLineID { get; }

        public Endianness GetEndianness { get; }

        public IsRe4Version4 GetRe4Version4 { get; }

        public unsafe My_CAM_Table4_LineEntry(ushort InternalLineID, Endianness Endianness, IsRe4Version4 Re4Version, ReadOnlySpan<byte> init)
        {
            this.InternalLineID = InternalLineID;
            GetEndianness = Endianness;
            GetRe4Version4 = Re4Version;
            Z__SetLine_AnyOffset(0, init);
        }

        #region full line

        public ReadOnlySpan<byte> AsSpan()
        {
            return MemoryMarshal.CreateReadOnlySpan(ref Unsafe.AsRef(in Value.FullArray[0]), LINE_LENGTH);
        }

        public int Z__ReturnLineHasFillMe(Span<byte> fillMe)
        {
            for (int i = 0; i < LINE_LENGTH && i < fillMe.Length; i++)
            {
                fillMe[i] = Value.FullArray[i];
            }
            return LINE_LENGTH;
        }

        public byte[] Z__ReturnLineClone()
        {
            byte[] arr = new byte[LINE_LENGTH];
            for (int i = 0; i < LINE_LENGTH; i++)
            {
                arr[i] = Value.FullArray[i];
            }
            return arr;
        }

        public int Z__ReturnLine_AnyOffset(int offsetStart, Span<byte> fillMeToGet)
        {
            int counter = 0;
            for (int i = offsetStart, j = 0; i < LINE_LENGTH && i < offsetStart + fillMeToGet.Length; i++, j++)
            {
                fillMeToGet[j] = Value.FullArray[i];
                counter++;
            }
            return counter;
        }

        public int Z__SetLine_AnyOffset(int offsetStart, ReadOnlySpan<byte> contentToSet)
        {
            int counter = 0;
            for (int i = offsetStart, j = 0; i < offsetStart + contentToSet.Length && i < LINE_LENGTH; i++, j++)
            {
                Value.FullArray[i] = contentToSet[j];
                counter++;
            }
            return counter;
        }

        #endregion
    }


    public class AdvancedProps_CAM_Table1 : Abstract_AdvancedProps 
    {
        public Func<ushort, INDEX?> Return_AreaDataID_EntryIndex;
        public Action<ushort, INDEX?> Set_AreaDataID_EntryIndex;
        public Func<ushort, INDEX?> Return_CameraDataID_EntryIndex;
        public Action<ushort, INDEX?> Set_CameraDataID_EntryIndex;

        public DefineText ToLabelTable2Text;
        public DefineText ToLabelTable3Text;
    }

    public class AdvancedProps_CAM_Table2 : Abstract_AdvancedProps 
    {
        public Func<ONFSETID, int?> GetVerticesCountToDisplay;

        public Func<ushort, ONFSETID> Return_Vertices_OnfsetID;
        public Action<ushort, ONFSETID> Set_Vertices_OnfsetID;
    }

    public class AdvancedProps_CAM_TRIGGERZONE_POINT : Abstract_AdvancedProps
    {
        public Func<ushort, float> ReturnX;
        public Action<ushort, float> SetX;
        public Func<ushort, float> ReturnY;
        public Action<ushort, float> SetY;
        public Func<ushort, float> ReturnZ;
        public Action<ushort, float> SetZ;

        public Func<ushort, ONFSETID> ReturnVerticesOnfSetID;
        public Action<ushort, ONFSETID> SetVerticesOnfSetID;

        public Func<ushort, int> ReturnEntryIndex;
    }

    public class AdvancedProps_CAM_Table3 : Abstract_AdvancedProps { }

    public class AdvancedProps_CAM_Table4 : Abstract_AdvancedProps { }

    public class AdvancedProps_CAM_OBJ : Abstract_AdvancedProps
    {
        public Func<ushort, ONFSETID?> Get_CamPos_Arr_OnfsetID;
        public Func<ushort, ONFSETID?> Get_Target_Arr_OnfsetID;
        public Func<ushort, ONFSETID?> Get_Roll_Arr_OnfsetID;
        public Func<ushort, ONFSETID?> Get_Fov_Arr_OnfsetID;
        public Func<ushort, ONFSETID?> Get_Frame_Arr_OnfsetID;
        public Func<ushort, bool> Get_Is_Frame_Visible;

        public Func<ushort, ushort> Return_CameraDataID;
        public Action<ushort, ushort> Set_CameraDataID;
        public Func<ushort, INDEX?> Return_CameraDataID_EntryIndex;
        public Action<ushort, INDEX?> Set_CameraDataID_EntryIndex;

        public DefineText ToLabelTable3Text;

        public Func<ushort, Cam_Object_ErrorType> WhatIsTheError_CamPos;
        public Func<ushort, Cam_Object_ErrorType> WhatIsTheError_Target;
        public Func<ushort, Cam_Object_ErrorType> WhatIsTheError_Roll;
        public Func<ushort, Cam_Object_ErrorType> WhatIsTheError_Fov;
        public Func<ushort, Cam_Object_ErrorType> WhatIsTheError_Frame;
        public Func<ushort, bool> IsValidCamPos;
        public Func<ushort, bool> IsValidTarget;
        public Func<ushort, bool> IsValidRoll;
        public Func<ushort, bool> IsValidFov;
        public Func<ushort, bool> IsValidFrame;

        public Func<ushort, float> ReturnPosX;
        public Action<ushort, float> SetPosX;
        public Func<ushort, float> ReturnPosY;
        public Action<ushort, float> SetPosY;
        public Func<ushort, float> ReturnPosZ;
        public Action<ushort, float> SetPosZ;
        public Func<ushort, uint> ReturnPosW;
        public Action<ushort, uint> SetPosW;

        public Func<ushort, float> ReturnTargetX;
        public Action<ushort, float> SetTargetX;
        public Func<ushort, float> ReturnTargetY;
        public Action<ushort, float> SetTargetY;
        public Func<ushort, float> ReturnTargetZ;
        public Action<ushort, float> SetTargetZ;
        public Func<ushort, uint> ReturnTargetW;
        public Action<ushort, uint> SetTargetW;

        public Func<ushort, float> ReturnRoll;
        public Action<ushort, float> SetRoll;

        public Func<ushort, float> ReturnFov;
        public Action<ushort, float> SetFov;

        public Func<ushort, short> ReturnFrame;
        public Action<ushort, short> SetFrame;
    }

    public class AdvancedProps_CAM_SUB_PART : Abstract_AdvancedProps
    {
        public Func<ushort, CamSubPartOnfsetID> GetCamSubPartOnfsetID;

        public Func<ushort, ONFSETID> ReturnOnfsetID;
        public Action<ushort, ONFSETID> SetOnfsetID;

        public Func<ushort, float> ReturnPosX;
        public Action<ushort, float> SetPosX;
        public Func<ushort, float> ReturnPosY;
        public Action<ushort, float> SetPosY;
        public Func<ushort, float> ReturnPosZ;
        public Action<ushort, float> SetPosZ;
        public Func<ushort, uint> ReturnPosW;
        public Action<ushort, uint> SetPosW;

        public Func<ushort, float> ReturnTargetX;
        public Action<ushort, float> SetTargetX;
        public Func<ushort, float> ReturnTargetY;
        public Action<ushort, float> SetTargetY;
        public Func<ushort, float> ReturnTargetZ;
        public Action<ushort, float> SetTargetZ;
        public Func<ushort, uint> ReturnTargetW;
        public Action<ushort, uint> SetTargetW;

        public Func<ushort, float> ReturnRoll;
        public Action<ushort, float> SetRoll;

        public Func<ushort, float> ReturnFov;
        public Action<ushort, float> SetFov;

        public Func<ushort, short> ReturnFrame;
        public Action<ushort, short> SetFrame;
    }


    public enum CamSubPartOnfsetID : byte
    {
        NULL = 0x00,
        Frame = 0x01,
        CamPos = 0x02,
        Target = 0x03,
        Roll = 0x04,
        Fov = 0x05,
    }

    public enum Cam_Object_ErrorType : byte 
    {
        NoError,
        InvalidInternalID,
        InvalidSharedID,
        InvalidIndex,
        InvalidOnfsetID,
        InvalidCameraDataID,
    }
}
