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

    public sealed class EffTableEffectEntry
    {
        public Dictionary<ushort, (EffTableEffectEntry_LineEntry Line, INDEX EntryOrderID, INDEX GroupOrderID, EffectEntryTableID TableID)> EffectEntry { get; }
        public ushort IdForNewLine = 0;

        /// <summary>
        /// a classe pai dessa;
        /// </summary>
        private readonly ZFile_EFFBLOB_Archive Parent;

        /// <summary>
        /// Endian do arquivo;
        /// </summary>
        public Endianness Endian { get => Parent.Endian; }

        public EffTableEffectEntry(ZFile_EFFBLOB_Archive parent)
        {
            EffectEntry = [];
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

            MethodsForGL = new My_EFF_EffectEntry_MethodsForGL
            {
                GetPosition = GetPosition,
                GetAngle = GetAngle,
                GetGroupOrderID = GetGroupOrderID,
                GetTableID = GetEffectEntryTableID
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

            AdvancedProps = new AdvancedProps_EFF_TableEffectEntry();
            _ = new Set_Base_AdvancedProps<EffTableEffectEntry_LineEntry>((ushort ID) => EffectEntry[ID].Line, AdvancedProps);
            AdvancedProps.GetINDEX = GetEntryOrderID;
            AdvancedProps.ReturnGroupID = GetGroupOrderID;
            AdvancedProps.SetGroupID = SetGroupOrderID;
            AdvancedProps.ReturnTableID = GetTableID;
            AdvancedProps.SetTableID = SetTableID;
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
        /// MethodsForGL
        /// </summary>
        public My_EFF_EffectEntry_MethodsForGL MethodsForGL { get; }

        /// <summary>
        ///  classe com os metodos responsaveis pela movimentação dos objetos e da camera
        /// </summary>
        public NodeMoveMethods MoveMethods { get; }

        /// <summary>
        /// classe com os metodos usado para arrumar os index (ordem) das entrys
        /// </summary>
        public NodeChangeAmountCallbackMethods ChangeAmountCallbackMethods { get; }


        public AdvancedProps_EFF_TableEffectEntry AdvancedProps { get; }

        private void OnNodeChange()
        {
            // GroupID, cont
            Dictionary<(EffectEntryTableID table, INDEX group), int> CountGroups = [];
            var Nodes = Parent.MyContainer.NodeEFF_EffectEntry.Items;

            for (int i = 0; i < Nodes.Count; i++)
            {
                ushort ObjLineRef = Nodes[i].ObjLineRef;
                ushort Group = GetGroupOrderID(ObjLineRef);
                EffectEntryTableID Table = GetEffectEntryTableID(ObjLineRef);

                if (CountGroups.ContainsKey((Table, Group)))
                {
                    int newValue = CountGroups[(Table, Group)];
                    CountGroups[(Table, Group)]++;
                    SetEntryOrderID(ObjLineRef, (ushort)newValue);
                }
                else
                {
                    CountGroups.Add((Table, Group), 1);
                    SetEntryOrderID(ObjLineRef, 0);
                }
            }
        }


        #region parte principal

        private bool LinesContainsKey(ushort ID)
        {
            return EffectEntry.ContainsKey(ID);
        }

        private void SetEntryOrderID(ushort InternalID, INDEX EntryOrderID)
        {
            var o = EffectEntry[InternalID];
            o.EntryOrderID = EntryOrderID;
            EffectEntry[InternalID] = o;
        }

        private INDEX GetEntryOrderID(ushort InternalID)
        {
            return EffectEntry[InternalID].EntryOrderID;
        }

        private INDEX GetGroupOrderID(ushort InternalID)
        {
            return EffectEntry[InternalID].GroupOrderID;
        }

        private void SetGroupOrderID(ushort InternalID, INDEX GroupOrderID)
        {
            if (GroupOrderID < ZFileConsts.AmountLimit_EFF_Table7and8)
            {
                var o = EffectEntry[InternalID];
                o.GroupOrderID = GroupOrderID;
                EffectEntry[InternalID] = o;
                ChangeAmountCallbackMethods.OnMoveNode();
            }
        }

        private byte GetTableID(ushort ID)
        {
            return (byte)EffectEntry[ID].TableID;
        }

        private void SetTableID(ushort ID, byte value)
        {
            if (value == 8 || value == 7)
            {
                var o = EffectEntry[ID];
                o.TableID = (EffectEntryTableID)value;
                EffectEntry[ID] = o;
                ChangeAmountCallbackMethods.OnMoveNode();
            }
        }

        private ushort GetNewValidEntryOrderID(INDEX GroupOrderID, EffectEntryTableID table)
        {
            var elements = EffectEntry.Values.Where(x => x.GroupOrderID == GroupOrderID && x.TableID == table).Select(x => x.EntryOrderID).ToArray();
            return elements.Length == 0 ? (ushort)0 : (ushort)(elements.Max() + 1);
        }

        private EffectEntryTableID GetEffectEntryTableID(ushort ID)
        {
            return EffectEntry[ID].TableID;
        }


        private bool GetExistGroupID(ushort InternalID)
        {
            EffectEntryTableID tableID = GetEffectEntryTableID(InternalID);
            if (Parent._TableEffectGroups.ContainsKey(tableID))
            {
                return Parent._TableEffectGroups[tableID].GetExistGroupID(GetGroupOrderID(InternalID));
            }
            return false;
        }

        public int GetEntryCountInGroup(INDEX GroupOrderID, EffectEntryTableID TableID)
        {
            int count = 0;

            foreach (var item in EffectEntry)
            {
                if (item.Value.GroupOrderID == GroupOrderID && item.Value.TableID == TableID)
                {
                    count++;
                }
            }

            return count;
        }

        private void DefineNodeText(ushort ID, Utf8ToWrite text)
        {
            if (Globals.TreeNodeInHierarchy && Globals.TreeNodeRenderHexValues && LinesContainsKey(ID))
            {
                text.WriteBytesHexWithUnderline(EffectEntry[ID].Line.AsSpan());
            }
            else if (LinesContainsKey(ID))
            {
                INDEX EntryOrderID = GetEntryOrderID(ID);
                INDEX GroupOrderID = GetGroupOrderID(ID);

                text.WriteText("(EFFECT ENTRY)"u8)
                    .WriteText("  OrderID: "u8).WriteDec(EntryOrderID);
                if (EntryOrderID < 10) {text.WriteText(" "u8); }
                text.WriteText("  GroupID: "u8).WriteDec(GroupOrderID);
                if (GroupOrderID < 10) { text.WriteText(" "u8); }

                if (GetEffectEntryTableID(ID) == EffectEntryTableID.Table7)
                {
                    text.WriteText("  TABLE7 EFFECT0"u8);
                }
                else if (GetEffectEntryTableID(ID) == EffectEntryTableID.Table8)
                {
                    text.WriteText("  TABLE8 EFFECT1"u8);
                }
                else
                {
                    text.WriteText("  ERROR"u8);
                }

                byte EspID = EffectEntry[ID].Line.Value.ESP_ID__EffectEntry;
                byte TexID = EffectEntry[ID].Line.Value.Texture_ID__EffectEntry;
                uint Flags = EffectEntry[ID].Line.Value.Flags__EffectEntry.GetValue(Endian);

                text.WriteText("  EspID: 0x"u8).WriteHex(EspID).WriteText("  TexID: 0x"u8).WriteHex(TexID).WriteText("  Flags: 0x").WriteHex(Flags);

                if (!GetExistGroupID(ID))
                {
                    text.WriteText("  This group does not exist!"u8);
                }
                
                text.WriteText("   {InID: "u8).WriteDec(ID).WriteText("}"u8);
            }
            else
            {
                text.WriteText("EFF TABLE EFFECT ENTRY Error Internal Line ID "u8).WriteDec(ID);
            }

        }

        private void DefineFakeNodeText(ushort ID, Utf8ToWrite text)
        {
            if (Globals.TreeNodeInHierarchy && Globals.TreeNodeRenderHexValues && LinesContainsKey(ID))
            {
                text.WriteBytesHexWithUnderlineFake(EffectEntry[ID].Line.AsSpan().Length);
            }
        }

        private SysVector4 GetNodeColor(ushort ID)
        {
            if (!Globals.RenderFileEFFBLOB)
            {
                return MyStyle.NodeColorHided;
            }
            else if (!Globals.EFF_RenderTable7 && GetEffectEntryTableID(ID) == EffectEntryTableID.Table7)
            {
                return MyStyle.NodeColorHided;
            }
            else if (!Globals.EFF_RenderTable8 && GetEffectEntryTableID(ID) == EffectEntryTableID.Table8)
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
            EffectEntry.Remove(ID);
        }

        private ushort AddNewLineID(byte initType)
        {
            ushort newID = Utils.GetNewIdForNewLine(ref IdForNewLine, () => EffectEntry);

            ushort newEntryOrderID = GetNewValidEntryOrderID(0, (EffectEntryTableID)initType);

            byte[] content = new byte[300];

            EffectEntry.Add(newID, (new EffTableEffectEntry_LineEntry(newID, Endian, content), newEntryOrderID, 0, (EffectEntryTableID)initType));
            return newID;
        }

        #endregion

        #region propriedades

        private float ReturnPositionX(ushort ID)
        {
            return EffectEntry[ID].Line.Value.EffEntry_Position_X__EffectEntry.GetFloat(Endian);
        }

        private float ReturnPositionY(ushort ID)
        {
            return EffectEntry[ID].Line.Value.EffEntry_Position_Y__EffectEntry.GetFloat(Endian);
        }

        private float ReturnPositionZ(ushort ID)
        {
            return EffectEntry[ID].Line.Value.EffEntry_Position_Z__EffectEntry.GetFloat(Endian);
        }

        private void SetPositionX(ushort ID, float value)
        {
            EffectEntry[ID].Line.Value.EffEntry_Position_X__EffectEntry.SetFloat(value, Endian);
        }

        private void SetPositionY(ushort ID, float value)
        {
            EffectEntry[ID].Line.Value.EffEntry_Position_Y__EffectEntry.SetFloat(value, Endian);
        }

        private void SetPositionZ(ushort ID, float value)
        {
            EffectEntry[ID].Line.Value.EffEntry_Position_Z__EffectEntry.SetFloat(value, Endian);
        }

        private float ReturnAngleX(ushort ID)
        {
            return EffectEntry[ID].Line.Value.Rotation_X__EffectEntry.GetFloat(Endian);
        }

        private float ReturnAngleY(ushort ID)
        {
            return EffectEntry[ID].Line.Value.Rotation_Y__EffectEntry.GetFloat(Endian);
        }

        private float ReturnAngleZ(ushort ID)
        {
            return EffectEntry[ID].Line.Value.Rotation_Z__EffectEntry.GetFloat(Endian);
        }

        private void SetAngleX(ushort ID, float value)
        {
            EffectEntry[ID].Line.Value.Rotation_X__EffectEntry.SetFloat(value, Endian);
        }

        private void SetAngleY(ushort ID, float value)
        {
            EffectEntry[ID].Line.Value.Rotation_Y__EffectEntry.SetFloat(value, Endian);
        }

        private void SetAngleZ(ushort ID, float value)
        {
            EffectEntry[ID].Line.Value.Rotation_Z__EffectEntry.SetFloat(value, Endian);
        }

        #endregion

        #region parte MethodsForGL
        private OtkMatrix4 GetAngle(ushort ID)
        {
            return OtkMatrix4.CreateRotationX(OtkMath.DegreesToRadians(ReturnAngleX(ID))) * OtkMatrix4.CreateRotationY(OtkMath.DegreesToRadians(ReturnAngleY(ID))) * OtkMatrix4.CreateRotationZ(OtkMath.DegreesToRadians(ReturnAngleZ(ID)));
        }

        private OtkVector3 GetPosition(ushort ID)
        {
            return new OtkVector3(ReturnPositionX(ID) / 100f, ReturnPositionY(ID) / 100f, ReturnPositionZ(ID) / 100f);
        }

        #endregion

        #region metodos move

        private OtkVector3 CustomGetPosition(ushort InternalID) 
        {
            EffectEntryTableID tableID = GetEffectEntryTableID(InternalID);
            EffTableEffectGroup tableGroup = null;
            if (Parent._TableEffectGroups.TryGetValue(tableID, out EffTableEffectGroup value))
            {
                tableGroup = value;
            }

            OtkVector3 GroupPos = OtkVector3.Zero;
            OtkMatrix4 GroupRot = OtkMatrix4.Identity;

            if (Globals.EFF_Use_Group_Position && tableGroup != null)
            {
                int possibleID = tableGroup.Get_InternalID_From_GroupOrderID(GetGroupOrderID(InternalID));
                if (possibleID != -1)
                {
                    ushort inID = (ushort)possibleID;
                    GroupPos = tableGroup.MethodsForGL.GetPosition(inID);
                    GroupRot = tableGroup.MethodsForGL.GetAngle(inID);
                }
            }

            OtkVector4 position = new OtkVector4(GetPosition(InternalID));
            position *= GroupRot;
            position += new OtkVector4(GroupPos);
            OtkVector3 pos = position.Xyz;
            return pos;
        }

        private OtkVector3 GetObjPostion_ToCamera(ushort InternalID, SubObjType SubObj)
        {
            OtkVector3 pos = CustomGetPosition(InternalID);
            Utils.ToCameraCheckValue(ref pos);
            return pos;
        }

        private float GetObjAngleY_ToCamera(ushort ID, SubObjType SubObj)
        {
            float AngleY = OtkMath.DegreesToRadians(ReturnAngleY(ID));
            Utils.ToCameraCheckValue(ref AngleY);
            return AngleY;
        }

        private SelectedSubObjType ReturnAllowedSubObjType(ushort ID)
        {
            return SelectedSubObjType.MAIN_OBJ;
        }

        private (MoveCombo combo, MoveCapacity capacity) ReturnMoveCapacity(ushort ID, SelectedSubObjType selecteds)
        {
            return (MoveCombo.Node_EFF_Entry, MoveCapacity.__HasPosition | MoveCapacity.__HasAngleAll | MoveCapacity.__It_is_a_OBJ_Type);
        }

        private OtkVector3 ReturnVector3ToMove(ushort ID, WhatToMove move, SubObjToEdit subObj)
        {
            if (move == WhatToMove.POSITION && subObj == SubObjToEdit.MAIN_OBJ)
            {
                // desconsidera a flag Globals.EFF_Use_Group_Position
                OtkVector3 pos = new OtkVector3(ReturnPositionX(ID) / 100f, ReturnPositionY(ID) / 100f, ReturnPositionZ(ID) / 100f);
                Utils.ToMoveCheckLimits(ref pos);
                return pos;
            }
            else if (move == WhatToMove.ANGLE && subObj == SubObjToEdit.MAIN_OBJ)
            {
                OtkVector3 rot = new OtkVector3(
                    OtkMath.DegreesToRadians(ReturnAngleX(ID)), 
                    OtkMath.DegreesToRadians(ReturnAngleY(ID)), 
                    OtkMath.DegreesToRadians(ReturnAngleZ(ID)));
                Utils.ToMoveCheckLimits(ref rot);
                return rot;
            }

            return OtkVector3.Zero;
        }

        private void SetVector3ToMove(ushort ID, WhatToMove move, SelectedSubObjType subObj, bool IsRelative, OtkVector3 value)
        {
            if (move == WhatToMove.POSITION && subObj == SelectedSubObjType.MAIN_OBJ)
            {
                // desconsidera a flag Globals.EFF_Use_Group_Position
                float X;
                float Y;
                float Z;

                if (IsRelative) // pro gizmo funciona pois ele so add a diferença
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
                    X = OtkMath.DegreesToRadians(ReturnAngleX(ID)) + value.X;
                    Y = OtkMath.DegreesToRadians(ReturnAngleY(ID)) + value.Y;
                    Z = OtkMath.DegreesToRadians(ReturnAngleZ(ID)) + value.Z;
                }
                else
                {
                    X = value.X;
                    Y = value.Y;
                    Z = value.Z;
                }

                float XDegrees = OtkMath.Clamp(OtkMath.RadiansToDegrees(X), -360, 360);
                float YDegrees = OtkMath.Clamp(OtkMath.RadiansToDegrees(Y), -360, 360);
                float ZDegrees = OtkMath.Clamp(OtkMath.RadiansToDegrees(Z), -360, 360);

                if (XDegrees == 360 || XDegrees == -360) { XDegrees = 0; }
                if (YDegrees == 360 || YDegrees == -360) { YDegrees = 0; }
                if (ZDegrees == 360 || ZDegrees == -360) { ZDegrees = 0; }

                SetAngleX(ID, XDegrees);
                SetAngleY(ID, YDegrees);
                SetAngleZ(ID, ZDegrees);
            }
        
        }

        private OtkMatrix4 ReturnMatrix4ToGizmo(ushort ID, SubObjToEdit subObj)
        {
            if (subObj == SubObjToEdit.MAIN_OBJ)
            {
                OtkVector3 pos = CustomGetPosition(ID);
                Utils.ToMoveCheckLimits(ref pos);
                OtkVector3 rot = new OtkVector3(
                   OtkMath.DegreesToRadians(ReturnAngleX(ID)),
                   OtkMath.DegreesToRadians(ReturnAngleY(ID)),
                   OtkMath.DegreesToRadians(ReturnAngleZ(ID)));
                Utils.ToMoveCheckLimits(ref rot);

                return OtkMatrix4.CreateRotationX(rot.X) * OtkMatrix4.CreateRotationY(rot.Y) * OtkMatrix4.CreateRotationZ(rot.Z) *
                       OtkMatrix4.CreateTranslation(pos);
            }

            return OtkMatrix4.Identity;
        }

        #endregion


        public IsDataContent GetPropDataSource(ushort LineID)
        {
            return new EFF_TableEffectEntry_DataContent((text) => DefineNodeText(LineID, text), EffectEntry[LineID].Line, AdvancedProps);
        }
    }

    public sealed unsafe class EffTableEffectEntry_LineEntry : Box<My_EFF_TableEffectEntry_LineStruct>, IZ__Line
    {
        private const int MAX_LINE_LENGTH = ZFileConsts.LineArrayLength_EFF_TableEffectEntry;

        public ushort InternalLineID { get; }

        public Endianness GetEndianness { get; }

        public unsafe EffTableEffectEntry_LineEntry(ushort InternalLineID, Endianness Endianness, ReadOnlySpan<byte> init)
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

    public class AdvancedProps_EFF_TableEffectEntry : Abstract_AdvancedProps
    {
        public Func<ushort, INDEX> GetINDEX;

        public Func<ushort, INDEX> ReturnGroupID;
        public Action<ushort, INDEX> SetGroupID;

        public Func<ushort, byte> ReturnTableID;
        public Action<ushort, byte> SetTableID;
    }
}
