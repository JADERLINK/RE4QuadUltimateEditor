using AProperty.ZDatasets;
using AProperty.ZDatasets.EFF_Dataset;
using Archives.Others;
using Archives.ZFiles.common;
using Archives.ZMethods;
using Archives.ZMethodsForGL;
using Archives.ZStructs.EFF;
using GuiControl;
using Re4QuadSRC;
using Re4QuadSRC.Enums;
using SimpleEndianBinaryIO;
using SimpleEndianTypes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Archives.ZFiles.EFF
{

    public sealed class EffTable9
    {
        public Dictionary<ushort, (EffTable9_LineEntry Line, INDEX EntryOrderID, INDEX GroupOrderID)> Table9Lines { get; }
        public ushort IdForNewLine = 0;

        /// <summary>
        /// A classe pai dessa;
        /// </summary>
        private readonly ZFile_EFFBLOB_Archive Parent;

        /// <summary>
        /// Endian do arquivo;
        /// </summary>
        public Endianness Endian { get => Parent.Endian; }

        public EffTable9(ZFile_EFFBLOB_Archive Parent)
        {
            Table9Lines = [];

            this.Parent = Parent;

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

            MethodsForGL = new My_EFF_Table9Entry_MethodsForGL
            {
                GetPosition = GetPosition,
                GetGroupOrderID = GetGroupOrderID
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

            AdvancedProps = new AdvancedProps_EFF_TABLE_9();
            _ = new Set_Base_AdvancedProps<EffTable9_LineEntry>((ushort ID) => Table9Lines[ID].Line, AdvancedProps);
            AdvancedProps.GetINDEX = GetEntryOrderID;
            AdvancedProps.ReturnGroupID = GetGroupOrderID;
            AdvancedProps.SetGroupID = SetGroupOrderID;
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
        ///  classe com os metodos responsaveis pela movimentação dos objetos e da camera
        /// </summary>
        public NodeMoveMethods MoveMethods { get; }

        /// <summary>
        /// classe com os metodos usado para arrumar os index (ordem) das entrys
        /// </summary>
        public NodeChangeAmountCallbackMethods ChangeAmountCallbackMethods { get; }

        /// <summary>
        /// MethodsForGL
        /// </summary>
        public My_EFF_Table9Entry_MethodsForGL MethodsForGL { get; }

        public AdvancedProps_EFF_TABLE_9 AdvancedProps { get; }

        #region parte principal

        private void OnNodeChange()
        {
            // GroupID, cont
            Dictionary<INDEX, int> CountGroups = [];
            var Nodes = Parent.MyContainer.NodeEFF_Table9.Items;

            for (int i = 0; i < Nodes.Count; i++)
            {
                ushort ObjLineRef = Nodes[i].ObjLineRef;
                INDEX Group = GetGroupOrderID(ObjLineRef);

                if (CountGroups.ContainsKey(Group))
                {
                    int newValue = CountGroups[Group];
                    CountGroups[Group]++;
                    SetEntryOrderID(ObjLineRef, (ushort)newValue);
                }
                else
                {
                    CountGroups.Add(Group, 1);
                    SetEntryOrderID(ObjLineRef, 0);
                }
            }
        }


        private bool LinesContainsKey(ushort ID)
        {
            return Table9Lines.ContainsKey(ID);
        }

        private void SetEntryOrderID(ushort InternalID, INDEX EntryOrderID)
        {
            if (Table9Lines.ContainsKey(InternalID))
            {
                var o = Table9Lines[InternalID];
                o.EntryOrderID = EntryOrderID;
                Table9Lines[InternalID] = o;
            }            
        }

        private INDEX GetEntryOrderID(ushort InternalID)
        {
            return Table9Lines[InternalID].EntryOrderID;
        }

        private INDEX GetGroupOrderID(ushort InternalID)
        {
            return Table9Lines[InternalID].GroupOrderID;
        }

        private void SetGroupOrderID(ushort InternalID, INDEX GroupOrderID)
        {
            if (GroupOrderID < ZFileConsts.AmountLimit_EFF_Table9_Group && Table9Lines.ContainsKey(InternalID))
            {
                var o = Table9Lines[InternalID];
                o.GroupOrderID = GroupOrderID;
                Table9Lines[InternalID] = o;
                OnNodeChange();
            }
        }


        private ushort GetNewValidEntryOrderID(ushort GroupOrderID)
        {
            var elements = Table9Lines.Values.Where(x => x.GroupOrderID == GroupOrderID).Select(x => x.EntryOrderID).ToArray();
            return elements.Length == 0 ? (ushort)0 : (ushort)(elements.Max() + 1);
        }

        private void DefineNodeText(ushort ID, Utf8ToWrite text)
        {
            if (Globals.TreeNodeInHierarchy && Globals.TreeNodeRenderHexValues && LinesContainsKey(ID))
            {
                text.WriteBytesHexWithUnderline(Table9Lines[ID].Line.AsSpan());
            }
            else if (LinesContainsKey(ID))
            {

                text.WriteText("(EFF TABLE 9)  OrderID: "u8).WriteDec(GetEntryOrderID(ID))
                    .WriteText("  GroupID: "u8).WriteDec(GetGroupOrderID(ID))
                    .WriteText("   {InID: "u8).WriteDec(ID).WriteText("}"u8);
            }
            else
            {
                text.WriteText("EFF TABLE 9 Error Internal Line ID "u8).WriteDec(ID);
            }
        }

        private void DefineFakeNodeText(ushort ID, Utf8ToWrite text)
        {
            if (Globals.TreeNodeInHierarchy && Globals.TreeNodeRenderHexValues && LinesContainsKey(ID))
            {
                text.WriteBytesHexWithUnderlineFake(Table9Lines[ID].Line.AsSpan().Length);
            }
        }

        private SysVector4 GetNodeColor(ushort ID)
        {
            if (!Globals.RenderFileEFFBLOB)
            {
                return MyStyle.NodeColorHided;
            }
            else if (!Globals.EFF_RenderTable9)
            {
                return MyStyle.NodeColorHided;
            }
            else if (!(Globals.EFF_ShowOnlySelectedGroup == false || (Globals.EFF_ShowOnlySelectedGroup && Globals.EFF_SelectedGroup == GetGroupOrderID(ID))))
            {
                return MyStyle.NodeColorHided;
            }
            return MyStyle.NodeColorEntry;
        }

        private void RemoveLineID(ushort ID)
        {
            Table9Lines.Remove(ID);
        }

        private ushort AddNewLineID(byte initType)
        {
            ushort newID = Utils.GetNewIdForNewLine(ref IdForNewLine, () => Table9Lines);

            ushort newEntryOrderID = GetNewValidEntryOrderID(0);

            byte[] content = new byte[40];

            Table9Lines.Add(newID, (new EffTable9_LineEntry(newID, Endian, content), newEntryOrderID, 0));
            return newID;
        }

        #endregion

        #region propriedades

        private float ReturnPositionX(ushort ID)
        {
            return Table9Lines[ID].Line.Value.Position__EffTable9.Object_Position_X.GetFloat(Endian);
        }

        private float ReturnPositionY(ushort ID)
        {
            return Table9Lines[ID].Line.Value.Position__EffTable9.Object_Position_Y.GetFloat(Endian);
        }

        private float ReturnPositionZ(ushort ID)
        {
            return Table9Lines[ID].Line.Value.Position__EffTable9.Object_Position_Z.GetFloat(Endian);
        }

        private void SetPositionX(ushort ID, float value)
        {
            Table9Lines[ID].Line.Value.Position__EffTable9.Object_Position_X.SetFloat(value, Endian);
        }

        private void SetPositionY(ushort ID, float value)
        {
            Table9Lines[ID].Line.Value.Position__EffTable9.Object_Position_Y.SetFloat(value, Endian);
        }

        private void SetPositionZ(ushort ID, float value)
        {
            Table9Lines[ID].Line.Value.Position__EffTable9.Object_Position_Z.SetFloat(value, Endian);
        }

        #endregion

        #region parte MethodsForGL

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
            return (MoveCombo.Node_EFF_Table9, MoveCapacity.__HasPosition | MoveCapacity.__It_is_a_OBJ_Type);
        }

        private OtkVector3 ReturnVector3ToMove(ushort ID, WhatToMove move, SubObjToEdit subObj) 
        {
            if (subObj == SubObjToEdit.MAIN_OBJ && move == WhatToMove.POSITION)
            {
                OtkVector3 position = GetPosition(ID);
                Utils.ToMoveCheckLimits(ref position);
                return position;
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
                OtkVector3 pos = GetPosition(ID);
                Utils.ToMoveCheckLimits(ref pos);

                return OtkMatrix4.CreateTranslation(pos);
            }

            return OtkMatrix4.Identity;
        }

        #endregion


        public IsDataContent GetPropDataSource(ushort LineID)
        {
            return new EFF_Table9_DataContent((text) => DefineNodeText(LineID, text), Table9Lines[LineID].Line, AdvancedProps);
        }
    }

    public sealed unsafe class EffTable9_LineEntry : Box<My_EFF_Table9_LineStruct>, IZ__Line
    {
        private const int MAX_LINE_LENGTH = ZFileConsts.LineArrayLength_EFF_TABLE_9;

        public ushort InternalLineID { get; }

        public Endianness GetEndianness { get; }

        public unsafe EffTable9_LineEntry(ushort InternalLineID, Endianness Endianness, ReadOnlySpan<byte> init)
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


    public class AdvancedProps_EFF_TABLE_9 : Abstract_AdvancedProps 
    {
        public Func<ushort, INDEX> GetINDEX;

        public Func<ushort, INDEX> ReturnGroupID;
        public Action<ushort, INDEX> SetGroupID;
    }
}
