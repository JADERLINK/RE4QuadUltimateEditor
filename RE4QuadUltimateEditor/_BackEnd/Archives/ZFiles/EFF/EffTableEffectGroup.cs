using AProperty.ZDatasets;
using AProperty.ZDatasets.EFF_Dataset;
using Archives.Others;
using Archives.ZFiles.common;
using Archives.ZMethods;
using Archives.ZMethodsForGL;
using Archives.ZNodes;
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
    public sealed class EffTableEffectGroup
    {
        public Dictionary<ushort, (EffTableEffectGroup_LineEntry Line, INDEX OrderID)> Table_Effect_Group { get; }
        public ushort IdForNewLine = 0;

        /// <summary>
        /// verifica qual é a tabela;
        /// </summary>
        private readonly EffectEntryTableID EffectEntryTableID;

        /// <summary>
        /// a classe pai dessa;
        /// </summary>
        private readonly ZFile_EFFBLOB_Archive Parent;

        /// <summary>
        /// representa o node que tem os ObjectNode
        /// </summary>
        private ZTreeNodeGroup NodeEFF_Table() 
        {
            return EffectEntryTableID switch
            {
                EffectEntryTableID.Table7 => Parent.MyContainer.NodeEFF_Table7_Effect_0,
                EffectEntryTableID.Table8 => Parent.MyContainer.NodeEFF_Table8_Effect_1,
                _ => null
            };
        }

        /// <summary>
        /// Endian do arquivo;
        /// </summary>
        public Endianness Endian { get => Parent.Endian; }

        public EffTableEffectGroup(ZFile_EFFBLOB_Archive parent, EffectEntryTableID effectEntryTableID)
        {
            Table_Effect_Group = [];

            Parent = parent;
            EffectEntryTableID = effectEntryTableID;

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

            MethodsForGL = new My_EFF_EffectGroup_MethodsForGL();
            MethodsForGL.GetPosition = GetPosition;
            MethodsForGL.GetAngle = GetAngle;
            MethodsForGL.GetEntryOrderID = GetEntryOrderID;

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

            AdvancedProps = new AdvancedProps_EFF_TableEffectGroup();
            _ = new Set_Base_AdvancedProps<EffTableEffectGroup_LineEntry>((ushort ID) => Table_Effect_Group[ID].Line, AdvancedProps);
            AdvancedProps.GetINDEX = GetEntryOrderID;
            AdvancedProps.GetEntryCountInGroup = GetEntryCountInGroup;
            AdvancedProps.GetEffectEntryTableID = () => effectEntryTableID;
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
        /// MethodsForGL
        /// </summary>
        public My_EFF_EffectGroup_MethodsForGL MethodsForGL { get; }

        /// <summary>
        /// classe com os metodos usado para arrumar os index (ordem) das entrys
        /// </summary>
        public NodeChangeAmountCallbackMethods ChangeAmountCallbackMethods { get; }

        public AdvancedProps_EFF_TableEffectGroup AdvancedProps { get; }


        private void OnNodeChange()
        {
            var Nodes = NodeEFF_Table().Items;
            for (int i = 0; i < Nodes.Count; i++)
            {
                ushort ObjLineRef = Nodes[i].ObjLineRef;
                SetEntryOrderID(ObjLineRef, (ushort)i);
            }
        }


        #region parte principal

        private GroupType GetGrouptype()
        {
            if (EffectEntryTableID == EffectEntryTableID.Table7)
            {
                return GroupType.EFF_Table7_Effect_0;
            }
            else if (EffectEntryTableID == EffectEntryTableID.Table8)
            {
                return GroupType.EFF_Table8_Effect_1;
            }
            else
            {
                return GroupType.NULL;
            }
        }

        private int GetEntryCountInGroup(ushort InternalID)
        {
            return Parent._TableEffectEntry.GetEntryCountInGroup(GetEntryOrderID(InternalID), EffectEntryTableID);
        }

        private void SetEntryOrderID(ushort InternalID, INDEX EntryOrderID)
        {
            var o = Table_Effect_Group[InternalID];
            o.OrderID = EntryOrderID;
            Table_Effect_Group[InternalID] = o;
        }

        private INDEX GetEntryOrderID(ushort InternalID)
        {
            return Table_Effect_Group[InternalID].OrderID;
        }

        private bool LinesContainsKey(ushort ID)
        {
            return Table_Effect_Group.ContainsKey(ID);
        }

        private INDEX GetNewValidEntryOrderID()
        {
            var elements = Table_Effect_Group.Values.Select(x => x.OrderID).ToArray();
            return elements.Length == 0 ? (ushort)0 : (ushort)(elements.Max() + 1);
        }

        public bool GetExistGroupID(INDEX groupOrderID)
        {
            foreach (var kvp in Table_Effect_Group)
            {
                if (kvp.Value.OrderID == groupOrderID)
                { 
                    return true; 
                }
            }
            return false;
        }

        public int Get_InternalID_From_GroupOrderID(INDEX groupOrderID)
        {
            foreach (var kvp in Table_Effect_Group)
            {
                if (kvp.Value.OrderID == groupOrderID)
                {  
                    return kvp.Key; // Retorna a chave do primeiro item encontrado
                }
            }

            return -1; // Caso não encontre
        }

        private void DefineNodeText(ushort ID, Utf8ToWrite text)
        {
            if (Globals.TreeNodeInHierarchy && Globals.TreeNodeRenderHexValues && LinesContainsKey(ID))
            {
                text.WriteBytesHexWithUnderline(Table_Effect_Group[ID].Line.AsSpan());
            }
            else if (LinesContainsKey(ID))
            {
                text.WriteText("(EFF "u8);

                if (EffectEntryTableID == EffectEntryTableID.Table7)
                {
                    text.WriteText("TABLE 7"u8);
                }
                else if (EffectEntryTableID == EffectEntryTableID.Table8)
                {
                    text.WriteText("TABLE 8"u8);
                }
                else    
                {
                    text.WriteText("ERROR"u8);
                }

                text.WriteText(")  GroupID: ").WriteDec(GetEntryOrderID(ID));

                var span = Table_Effect_Group[ID].Line.AsSpan();
                bool hasPosOrAngle = false;
                for (int i = 0; i < 24; i++)
                {
                    if (span[0xA + i] != 0)
                    {
                        hasPosOrAngle = true;
                        break;
                    }
                }

                if (hasPosOrAngle)
                {
                    text.WriteText("   (Has Pos Or Angle)");
                }

                text.WriteText("   {InID: "u8).WriteDec(ID).WriteText("}"u8);
            }
            else
            {
                text.WriteText("EFF TABLE EFFECT GROUP Error Internal Line ID "u8).WriteDec(ID);
            }
        }

        private void DefineFakeNodeText(ushort ID, Utf8ToWrite text)
        {
            if (Globals.TreeNodeInHierarchy && Globals.TreeNodeRenderHexValues && LinesContainsKey(ID))
            {
                text.WriteBytesHexWithUnderlineFake(Table_Effect_Group[ID].Line.AsSpan().Length);
            }
        }

        private SysVector4 GetNodeColor(ushort ID)
        {
            if (!Globals.RenderFileEFFBLOB)
            {
                return MyStyle.NodeColorHided;
            }
            else if (!Globals.EFF_RenderTable7 && EffectEntryTableID == EffectEntryTableID.Table7)
            {
                return MyStyle.NodeColorHided;
            }
            else if (!Globals.EFF_RenderTable8 && EffectEntryTableID == EffectEntryTableID.Table8)
            {
                return MyStyle.NodeColorHided;
            }
            else if (!(Globals.EFF_ShowOnlySelectedGroup == false || (Globals.EFF_ShowOnlySelectedGroup && Globals.EFF_SelectedGroup == GetEntryOrderID(ID))))
            {
                return MyStyle.NodeColorHided;
            }
            return MyStyle.NodeColorEntry;
        }

        private void RemoveLineID(ushort ID)
        {
            Table_Effect_Group.Remove(ID);
        }

        private ushort AddNewLineID(byte initType)
        {
            ushort newID = Utils.GetNewIdForNewLine(ref IdForNewLine, () => Table_Effect_Group);

            ushort newEntryOrderID = GetNewValidEntryOrderID();

            byte[] content = new byte[46];
            content[0x08] = 0xFE;
            content[0x22] = 0x10;

            Table_Effect_Group.Add(newID, (new EffTableEffectGroup_LineEntry(newID, Endian, content), newEntryOrderID));
            return newID;
        }

        #endregion

        #region propriedades

        private float ReturnPositionX(ushort ID)
        {
            return Table_Effect_Group[ID].Line.Value.Position_X__EffTableEffectGroup.GetFloat(Endian);
        }

        private float ReturnPositionY(ushort ID)
        {
            return Table_Effect_Group[ID].Line.Value.Position_Y__EffTableEffectGroup.GetFloat(Endian);
        }

        private float ReturnPositionZ(ushort ID)
        {
            return Table_Effect_Group[ID].Line.Value.Position_Z__EffTableEffectGroup.GetFloat(Endian);
        }

        private void SetPositionX(ushort ID, float value)
        {
            Table_Effect_Group[ID].Line.Value.Position_X__EffTableEffectGroup.SetFloat(value, Endian);
        }

        private void SetPositionY(ushort ID, float value)
        {
            Table_Effect_Group[ID].Line.Value.Position_Y__EffTableEffectGroup.SetFloat(value, Endian);
        }

        private void SetPositionZ(ushort ID, float value)
        {
            Table_Effect_Group[ID].Line.Value.Position_Z__EffTableEffectGroup.SetFloat(value, Endian);
        }

        private float ReturnAngleX(ushort ID)
        {
            return Table_Effect_Group[ID].Line.Value.Angle_X__EffTableEffectGroup.GetFloat(Endian);
        }

        private float ReturnAngleY(ushort ID)
        {
            return Table_Effect_Group[ID].Line.Value.Angle_Y__EffTableEffectGroup.GetFloat(Endian);
        }

        private float ReturnAngleZ(ushort ID)
        {
            return Table_Effect_Group[ID].Line.Value.Angle_Z__EffTableEffectGroup.GetFloat(Endian);
        }

        private void SetAngleX(ushort ID, float value)
        {
            Table_Effect_Group[ID].Line.Value.Angle_X__EffTableEffectGroup.SetFloat(value, Endian);
        }

        private void SetAngleY(ushort ID, float value)
        {
            Table_Effect_Group[ID].Line.Value.Angle_Y__EffTableEffectGroup.SetFloat(value, Endian);
        }

        private void SetAngleZ(ushort ID, float value)
        {
            Table_Effect_Group[ID].Line.Value.Angle_Z__EffTableEffectGroup.SetFloat(value, Endian);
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

        private OtkVector3 GetObjPostion_ToCamera(ushort ID, SubObjType SubObj)
        {
            OtkVector3 position = GetPosition(ID);
            Utils.ToCameraCheckValue(ref position);
            return position;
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
            return (MoveCombo.Node_EFF_Group, MoveCapacity.__HasPosition | MoveCapacity.__HasAngleAll | MoveCapacity.__It_is_a_OBJ_Type);
        }

        private OtkVector3 ReturnVector3ToMove(ushort ID, WhatToMove move, SubObjToEdit subObj)
        {
            if (move == WhatToMove.POSITION && subObj == SubObjToEdit.MAIN_OBJ)
            {
                OtkVector3 pos = GetPosition(ID);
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
                OtkVector3 pos = GetPosition(ID);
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
            return new EFF_TableEffectGroup_DataContent((text) => DefineNodeText(LineID, text), Table_Effect_Group[LineID].Line, AdvancedProps);
        }
    }

    public sealed unsafe class EffTableEffectGroup_LineEntry : Box<My_EFF_TableEffectGroup_LineStruct>, IZ__Line
    {
        private const int MAX_LINE_LENGTH = ZFileConsts.LineArrayLength_EFF_TableEffectGroup;

        public ushort InternalLineID { get; }

        public Endianness GetEndianness { get; }

        public unsafe EffTableEffectGroup_LineEntry(ushort InternalLineID, Endianness Endianness, ReadOnlySpan<byte> init)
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

    public class AdvancedProps_EFF_TableEffectGroup : Abstract_AdvancedProps
    {
        public Func<ushort, INDEX> GetINDEX;
        public Func<ushort, int> GetEntryCountInGroup;
        public Func<EffectEntryTableID> GetEffectEntryTableID;
    }

}
