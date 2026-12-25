using AProperty.ZDatasets;
using Archives.Others;
using Archives.ZAttributes.SpecificProps.LIT;
using Archives.ZContainer;
using Archives.ZFiles.common;
using Archives.ZMethods;
using Archives.ZMethodsForGL;
using Archives.ZStructs;
using GuiControl;
using OpenTK.Mathematics;
using Re4QuadLangSRC;
using Re4QuadSRC;
using Re4QuadSRC.Enums;
using Re4QuadUtils;
using SimpleEndianBinaryIO;
using SimpleEndianTypes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Archives.ZFiles
{
    /// <summary>
    /// Classe que representa o arquivo .LIT (Light);
    /// </summary>
    public sealed class ZFile_LIT_Archive
    {

        public My_LIT_Container MyContainer { get; }

        /// <summary>
        /// De qual versão do re4 que é o arquivo;
        /// </summary>
        public IsRe4Version3 GetRe4Version { get; }

        /// <summary>
        /// Especifica se é Big Endian ou Little Endian;
        /// </summary>
        public Endianness GetEndianness { get; }

        /// <summary>
        /// <para>aqui contem o começo do arquivo, 2 bytes desconhecidos;</para>
        /// </summary>
        public byte[] HeaderFile;

        /// <summary>
        /// classe com o conteudo da parte dos LightGroups
        /// </summary>
        public File_LIT_LightGroups LightGroups { get; }

        /// <summary>
        /// classe com o conteudo da parte dos LightEntrys
        /// </summary>
        public File_LIT_LightEntrys LightEntrys { get; }

        public ZFile_LIT_Archive(My_LIT_Container MyContainer, IsRe4Version3 version, Endianness endianness) 
        {
            this.MyContainer = MyContainer;
            GetRe4Version = version;
            GetEndianness = endianness;
            HeaderFile = new byte[2];
            LightGroups = new File_LIT_LightGroups(this);
            LightEntrys = new File_LIT_LightEntrys(this);
        }

    }

    public sealed class File_LIT_LightGroups
    {
        /// <summary>
        /// De qual versão do re4 que é o arquivo;
        /// </summary>
        public IsRe4Version3 GetRe4Version { get => Parent.GetRe4Version; }

        /// <summary>
        /// Especifica se é Big Endian ou Little Endian;
        /// </summary>
        public Endianness GetEndianness { get => Parent.GetEndianness; }


        /// <summary>
        /// a classe pai dessa
        /// </summary>
        private readonly ZFile_LIT_Archive Parent;

        /// <summary>
        /// <para>aqui contem o conteudo de todos as LightGroups do arquivo;</para>
        /// <para>id da linha, sequencia de 100 bytes (.LIT LightGroup) para re4 2007ps2;</para>
        /// <para>id da linha, sequencia de 260 bytes (.LIT LightGroup) para re4 uhd;</para>
        /// </summary>
        public Dictionary<ushort, My_LIT_LightGroups_LineEntry> Lines { get; }

        /// <summary>
        /// define a ordem no arquivo final
        /// </summary>
        public Dictionary<ushort, INDEX> InternalID_GroupOrderID { get; }

        /// <summary>
        /// Id para ser usado para adicionar novas linhas;
        /// </summary>
        public ushort IdForNewLine = 0;

        public File_LIT_LightGroups(ZFile_LIT_Archive parent)
        {
            Parent = parent;
            Lines = [];
            InternalID_GroupOrderID = [];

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

            MoveMethods = NodeMoveMethods.GetMoveMethodNull;

            AdvancedProps = new AdvancedProps_LIT_LightGroups();
            _ = new Set_Base_AdvancedProps<My_LIT_LightGroups_LineEntry>((ushort ID) => Lines[ID], AdvancedProps);
            AdvancedProps.Adv_GetEntryCountInGroup = GetEntryCountInGroup;
            AdvancedProps.Adv_ReturnGroupOrderID = GetGroupOrderID;
            AdvancedProps.Adv_SetGroupOrderID = SetGroupOrderID;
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

        public AdvancedProps_LIT_LightGroups AdvancedProps { get; }


        #region extra

        private int GetEntryCountInGroup(ushort InternalID)
        {
            return Parent.LightEntrys.GetEntryCountInGroup(GetGroupOrderID(InternalID));
        }

        public bool GetExistGroupID(INDEX GroupOrderID) 
        {
            return InternalID_GroupOrderID.ContainsValue(GroupOrderID);
        }

        #endregion

        #region DisplayMethods
        private void DefineNodeText(ushort ID, Utf8ToWrite text)
        {
            if (Globals.TreeNodeInHierarchy && Globals.TreeNodeRenderHexValues && Lines.ContainsKey(ID))
            {
                text.WriteBytesHexWithUnderline(Lines[ID].AsSpan());
            }
            else if (Lines.ContainsKey(ID))
            {
                INDEX GroupID = InternalID_GroupOrderID[ID];
                int EntryCountInGroup = GetEntryCountInGroup(ID);

                text.WriteText("LIT LightGroup  OrderID: "u8).WriteDec(GroupID).WriteText(" / 0x"u8).WriteHexX2((ushort)GroupID);
                if (GroupID < 10)
                {
                    text.WriteText(" "u8);
                }

                text.WriteText("  (Light Count: "u8).WriteDec(EntryCountInGroup).WriteText(")"u8);
                if (EntryCountInGroup < 10)
                {
                    text.WriteText(" "u8);
                }
                text.WriteText("  {InID: "u8).WriteDec(ID).WriteText("}"u8);
            }
            else
            {
                text.WriteText("LIT LightGroup Error Internal Line ID "u8).WriteDec(ID);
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
            if (!Globals.RenderFileLIT)
            {
                return MyStyle.NodeColorHided;
            }
            else if ( ! (Globals.LIT_ShowOnlySelectedGroup == false || (Globals.LIT_ShowOnlySelectedGroup && Globals.LIT_SelectedGroup == GetGroupOrderID(ID))))
            {
                return MyStyle.NodeColorHided;
            }
            return MyStyle.NodeColorEntry;
        }
        #endregion

        #region ChangeAmountMethods

        private ushort AddNewLineID(byte initType)
        {
            ushort newID = Utils.GetNewIdForNewLine(ref IdForNewLine, () => Lines);

            ushort newGroupOrderID = GetNewValidGroupOrderID();

            byte[] content = null;
            if (GetRe4Version == IsRe4Version3.V2007PS2)
            {
                content = new byte[100];
            }
            else
            {
                content = new byte[260];
               
            }

            Lines.Add(newID, new My_LIT_LightGroups_LineEntry(newID, GetEndianness, GetRe4Version, content));
            InternalID_GroupOrderID.Add(newID, newGroupOrderID);
            return newID;
        }

        private void RemoveLineID(ushort ID)
        {
            Lines.Remove(ID);
            InternalID_GroupOrderID.Remove(ID);
        }


        private ushort GetNewValidGroupOrderID() 
        {
            ushort res = 0;
            while (true)
            {
                if (!InternalID_GroupOrderID.ContainsValue(res))
                {
                    return res;
                }
                else 
                {
                    res++;
                }
            }
        }

        #endregion

        #region GroupOrderID

        private void SetGroupOrderID(ushort InternalID, INDEX GroupOrderID)
        {
            if (GroupOrderID < ZFileConsts.AmountLimit_LIT_Groups && !InternalID_GroupOrderID.ContainsValue(GroupOrderID))
            {
                InternalID_GroupOrderID[InternalID] = GroupOrderID;
            }
        }

        private INDEX GetGroupOrderID(ushort InternalID)
        {
            return InternalID_GroupOrderID[InternalID];
        }

        #endregion

        public IsDataContent GetPropDataSource(ushort LineID)
        {
            return new My_LIT_Group_DataContent((text) => DefineNodeText(LineID, text), Lines[LineID], AdvancedProps);
        }
    }

    public sealed class File_LIT_LightEntrys
    {
        /// <summary>
        /// De qual versão do re4 que é o arquivo;
        /// </summary>
        public IsRe4Version3 GetRe4Version { get => Parent.GetRe4Version; }

        /// <summary>
        /// Especifica se é Big Endian ou Little Endian;
        /// </summary>
        public Endianness GetEndianness { get => Parent.GetEndianness; }

        /// <summary>
        /// a classe pai dessa
        /// </summary>
        private readonly ZFile_LIT_Archive Parent;

        /// <summary>
        /// <para>aqui contem o conteudo de todos as LightEntrys do arquivo;</para>
        /// <para>id da linha, sequencia de 112 bytes (.LIT LightEntry) para re4 2007ps2;</para>
        /// <para>id da linha, sequencia de 300 bytes (.LIT LightEntry) para re4 uhd;</para>
        /// </summary>
        public Dictionary<ushort, My_LIT_LightEntrys_LineEntry> Lines { get; }
        /// <summary>
        /// define a ordem e de qual grupo pertence
        /// </summary>
        public Dictionary<ushort, (INDEX EntryOrderID, INDEX GroupOrderID)> GroupConnection { get; }

        /// <summary>
        /// Id para ser usado para adicionar novas linhas;
        /// </summary>
        public ushort IdForNewLine = 0;

        public File_LIT_LightEntrys(ZFile_LIT_Archive parent) 
        {
            Parent = parent;
            Lines = [];
            GroupConnection = [];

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

            MethodsForGL = new My_LIT_Entry_MethodsForGL
            {
                GetPosition = GetPosition,
                GetRangeRadius = GetRangeRadius,
                GetGroupOrderID = GetGroupOrderID,
                GetLightColor = GetLightColor,
                GetLightParameterDirectionOrAngle = GetLightParameterDirectionOrAngle,
                GetLightParameterRange = ReturnLightParameterRange,
                GetLightType = GetLightType,
            };

            AdvancedProps = new AdvancedProps_LIT_LightEntrys();
            _ = new Set_Base_AdvancedProps<My_LIT_LightEntrys_LineEntry>((ushort ID) => Lines[ID], AdvancedProps);
            AdvancedProps.GetINDEX = GetEntryOrderID;
            AdvancedProps.Adv_ReturnGroupOrderID = GetGroupOrderID;
            AdvancedProps.Adv_SetGroupOrderID = SetGroupOrderID;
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
        /// Classe com os metodos para o GL
        /// </summary>
        public My_LIT_Entry_MethodsForGL MethodsForGL { get; }

        /// <summary>
        /// classe com os metodos usado para arrumar os index (ordem) das entrys
        /// </summary>
        public NodeChangeAmountCallbackMethods ChangeAmountCallbackMethods { get; }

        public AdvancedProps_LIT_LightEntrys AdvancedProps { get; }

        private void OnNodeChange()
        {
            // GroupID, cont
            Dictionary<INDEX, int> CountGroups = [];
            
            foreach (var node in Parent.MyContainer.NodeLIT_Entrys.Items)
            {
                ushort ObjLineRef = node.ObjLineRef;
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


        #region extra

        public int GetEntryCountInGroup(INDEX GroupOrderID)
        {
            int count = 0;

            foreach (var item in GroupConnection)
            {
                if (item.Value.GroupOrderID == GroupOrderID)
                {
                    count++;
                }
            }

            return count;
        }

        private bool GetExistGroupID(ushort InternalID) 
        {
            return Parent.LightGroups.GetExistGroupID(GetGroupOrderID(InternalID));
        }

        #endregion

        #region DisplayMethods
        private void DefineNodeText(ushort ID, Utf8ToWrite text)
        {
            if (Globals.TreeNodeInHierarchy && Globals.TreeNodeRenderHexValues && Lines.ContainsKey(ID))
            {
                text.WriteBytesHexWithUnderline(Lines[ID].AsSpan());
            }
            else if (Lines.ContainsKey(ID))
            {
                INDEX EntryOrderID = GroupConnection[ID].EntryOrderID;
                INDEX GroupOrderID = GroupConnection[ID].GroupOrderID;

                text.WriteText("LIT LightEntry  OrderID: "u8).WriteDec(EntryOrderID);
                if (EntryOrderID < 10)
                {
                    text.WriteText(" "u8);
                }
                text.WriteText("  Group: "u8).WriteDec(GroupOrderID);
                if (GroupOrderID < 10)
                {
                    text.WriteText(" "u8);
                }

                byte Light_Type = Lines[ID].Value.Metadata.Light_Type__LIT;
                byte Light_Attributes = Lines[ID].Value.Metadata.Light_Attributes__LIT;
                byte Light_Mask = Lines[ID].Value.Metadata.Light_Mask__LIT;
                byte Parent = Lines[ID].Value.Object_Settings.Parent__LIT;

                text.WriteText("  ["u8)
                    .WriteHex(Lines[ID].Value.Metadata.Light_Activated__LIT)
                    .WriteText("_"u8)
                    .WriteHex(Light_Type)
                    .WriteText("_"u8)
                    .WriteHex(Light_Attributes)
                    .WriteText("_"u8)
                    .WriteHex(Light_Mask)
                    .WriteText("]"u8);

                if (ListBoxPropData.LIT_Parameter_Type_List.Dic.TryGetValue(Light_Type, out string Parameter_Type))
                {
                    text.WriteText("  {"u8).WriteText(Parameter_Type).WriteText("}"u8);
                }

                if (ListBoxPropData.LIT_Attribute_Type_List.Dic.TryGetValue(Light_Attributes, out string Attribute_Type))
                {
                    text.WriteText("  {"u8).WriteText(Attribute_Type).WriteText("}"u8);
                }

                if (Light_Mask != 0)
                {
                    bool hasFist = false;
                    text.WriteText("  ("u8).WriteHex(Light_Mask).WriteText(": "u8);

                    if ((Light_Mask & 0x01) == 0x01)
                    {
                        text.WriteText(LangText.Bitflag_LIT_LightMask_1);
                        hasFist = true;
                    }

                    if ((Light_Mask & 0x02) == 0x02)
                    {
                        if (hasFist) { text.WriteText(" | "u8); }
                        text.WriteText(LangText.Bitflag_LIT_LightMask_2);
                        hasFist = true;
                    }

                    if ((Light_Mask & 0x04) == 0x04)
                    {
                        if (hasFist) { text.WriteText(" | "u8); }
                        text.WriteText(LangText.Bitflag_LIT_LightMask_3);
                        hasFist = true;
                    }

                    if ((Light_Mask & 0x08) == 0x08)
                    {
                        if (hasFist) { text.WriteText(" | "u8); }
                        text.WriteText(LangText.Bitflag_LIT_LightMask_4);
                        hasFist = true;
                    }

                    if ((Light_Mask & 0x10) == 0x10)
                    {
                        if (hasFist) { text.WriteText(" | "u8); }
                        text.WriteText(LangText.Bitflag_LIT_LightMask_5);
                        hasFist = true;
                    }

                    if ((Light_Mask & 0x20) == 0x20)
                    {
                        if (hasFist) { text.WriteText(" | "u8); }
                        text.WriteText(LangText.Bitflag_LIT_LightMask_6);
                        hasFist = true;
                    }

                    if ((Light_Mask & 0x40) == 0x40)
                    {
                        if (hasFist) { text.WriteText(" | "u8); }
                        text.WriteText(LangText.Bitflag_LIT_LightMask_7);
                        hasFist = true;
                    }

                    if ((Light_Mask & 0x80) == 0x80)
                    {
                        if (hasFist) { text.WriteText(" | "u8); }
                        text.WriteText(LangText.Bitflag_LIT_LightMask_8);
                        hasFist = true;
                    }

                    text.WriteText(")"u8);
                }

                if (ListBoxPropData.LIT_ObjectSettingsParent_List.Dic.TryGetValue(Parent, out string ObjectSettingsParen))
                {
                    text.WriteText("  {"u8).WriteText(ObjectSettingsParen).WriteText("}"u8);
                }

                if (!GetExistGroupID(ID))
                {
                    text.WriteText("  This group does not exist!"u8);
                }

                text.WriteText("  {InID: "u8).WriteDec(ID).WriteText("}"u8);
            }
            else
            {
                text.WriteText("LIT LightEntry Error Internal Line ID "u8).WriteDec(ID);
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
            if (!Globals.RenderFileLIT)
            {
                return MyStyle.NodeColorHided;
            }
            else if ( ! (Globals.LIT_ShowOnlySelectedGroup == false || (Globals.LIT_ShowOnlySelectedGroup && Globals.LIT_SelectedGroup == GetGroupOrderID(ID)) ))
            {
                return MyStyle.NodeColorHided;
            }
            return MyStyle.NodeColorEntry;
        }
        #endregion


        #region ChangeAmountMethods

        private ushort AddNewLineID(byte initType)
        {
            ushort newID = Utils.GetNewIdForNewLine(ref IdForNewLine, () => Lines);

            ushort newEntryOrderID = GetNewValidEntryOrderID(0);

            byte[] content = null;
            if (GetRe4Version == IsRe4Version3.V2007PS2)
            {
                content = new byte[112];
                content[0x0B] = 0x80;
            }
            else
            {
                content = new byte[300];

                content[0x17] = 0x80;

            }
          
            content[0x00] = 0x07;
            content[0x1F] = 0x03;

            Lines.Add(newID, new My_LIT_LightEntrys_LineEntry(newID, GetEndianness, GetRe4Version, content));
            GroupConnection.Add(newID, (newEntryOrderID, 0));
            return newID;
        }

        private void RemoveLineID(ushort ID)
        {
            Lines.Remove(ID);
            GroupConnection.Remove(ID);
        }

        private ushort GetNewValidEntryOrderID(INDEX GroupOrderID) 
        {
            var elements = GroupConnection.Values.Where(x => x.GroupOrderID == GroupOrderID).Select(x => x.EntryOrderID).ToArray();
            return elements.Length == 0 ? (ushort)0 : (ushort)(elements.Max() + 1);
        }

        private void SetEntryOrderID(ushort InternalID, INDEX EntryOrderID) 
        {
            var o = GroupConnection[InternalID];
            o.EntryOrderID = EntryOrderID;
            GroupConnection[InternalID] = o;
        }

        private void SetGroupOrderID(ushort InternalID, INDEX GroupOrderID) 
        {
            if (GroupOrderID < ZFileConsts.AmountLimit_LIT_Groups)
            {
                var o = GroupConnection[InternalID];
                o.GroupOrderID = GroupOrderID;
                GroupConnection[InternalID] = o;
                ChangeAmountCallbackMethods.OnMoveNode();
            }
        }

        private INDEX GetGroupOrderID(ushort InternalID) 
        {
            return GroupConnection[InternalID].GroupOrderID;
        }

        private INDEX GetEntryOrderID(ushort InternalID) 
        {
            return GroupConnection[InternalID].EntryOrderID;
        }

        #endregion


        #region Props

        private float ReturnPositionX(ushort ID)
        {
            if (GetRe4Version == IsRe4Version3.V2007PS2)
            {
                return Lines[ID].Value.Light_Definition_PS2.Position__LIT.Object_Position_X.GetFloat(GetEndianness);
            }
            else
            {
                return Lines[ID].Value.Light_Definition_UHD.Position__LIT.Object_Position_X.GetFloat(GetEndianness);
            }
        }

        private float ReturnPositionY(ushort ID)
        {
            if (GetRe4Version == IsRe4Version3.V2007PS2)
            {
                return Lines[ID].Value.Light_Definition_PS2.Position__LIT.Object_Position_Y.GetFloat(GetEndianness);
            }
            else
            {
                return Lines[ID].Value.Light_Definition_UHD.Position__LIT.Object_Position_Y.GetFloat(GetEndianness);
            }
        }

        private float ReturnPositionZ(ushort ID)
        {
            if (GetRe4Version == IsRe4Version3.V2007PS2)
            {
                return Lines[ID].Value.Light_Definition_PS2.Position__LIT.Object_Position_Z.GetFloat(GetEndianness);
            }
            else
            {
                return Lines[ID].Value.Light_Definition_UHD.Position__LIT.Object_Position_Z.GetFloat(GetEndianness);
            }
        }

        private void SetPositionX(ushort ID, float value)
        {
            if (GetRe4Version == IsRe4Version3.V2007PS2)
            {
                Lines[ID].Value.Light_Definition_PS2.Position__LIT.Object_Position_X.SetFloat(value, GetEndianness);
            }
            else
            {
                Lines[ID].Value.Light_Definition_UHD.Position__LIT.Object_Position_X.SetFloat(value, GetEndianness);
            }
        }

        private void SetPositionY(ushort ID, float value)
        {
            if (GetRe4Version == IsRe4Version3.V2007PS2)
            {
                Lines[ID].Value.Light_Definition_PS2.Position__LIT.Object_Position_Y.SetFloat(value, GetEndianness);
            }
            else
            {
                Lines[ID].Value.Light_Definition_UHD.Position__LIT.Object_Position_Y.SetFloat(value, GetEndianness);
            }
        }

        private void SetPositionZ(ushort ID, float value)
        {
            if (GetRe4Version == IsRe4Version3.V2007PS2)
            {
                 Lines[ID].Value.Light_Definition_PS2.Position__LIT.Object_Position_Z.SetFloat(value, GetEndianness);
            }
            else
            {
                 Lines[ID].Value.Light_Definition_UHD.Position__LIT.Object_Position_Z.SetFloat(value, GetEndianness);
            }
        }

        private float ReturnRangeRadius(ushort ID)
        {
            if (GetRe4Version == IsRe4Version3.V2007PS2)
            {
                return Lines[ID].Value.Light_Definition_PS2.Range_Radius__LIT.GetFloat(GetEndianness);
            }
            else
            {
                return Lines[ID].Value.Light_Definition_UHD.Range_Radius__LIT.GetFloat(GetEndianness);
            }
        }

        private void SetRangeRadius(ushort ID, float value)
        {
            if (GetRe4Version == IsRe4Version3.V2007PS2)
            {
                 Lines[ID].Value.Light_Definition_PS2.Range_Radius__LIT.SetFloat(value, GetEndianness);
            }
            else
            {
                 Lines[ID].Value.Light_Definition_UHD.Range_Radius__LIT.SetFloat(value, GetEndianness);
            }
        }

        private float ReturnIntensity(ushort ID)
        {
            if (GetRe4Version == IsRe4Version3.V2007PS2)
            {
                return Lines[ID].Value.Light_Definition_PS2.Intensity__LIT.GetFloat(GetEndianness);
            }
            else
            {
                return Lines[ID].Value.Light_Definition_UHD.Intensity__LIT.GetFloat(GetEndianness);
            }
        }

        private void SetIntensity(ushort ID, float value)
        {
            if (GetRe4Version == IsRe4Version3.V2007PS2)
            {
                Lines[ID].Value.Light_Definition_PS2.Intensity__LIT.SetFloat(value, GetEndianness);
            }
            else
            {
                Lines[ID].Value.Light_Definition_UHD.Intensity__LIT.SetFloat(value, GetEndianness);
            }
        }

        private ReadOnlySpan<byte> ReturnColorRGB(ushort ID)
        {
            if (GetRe4Version == IsRe4Version3.V2007PS2)
            {
                return Lines[ID].Value.Light_Definition_PS2.Color_RGB__LIT.GetValue();
            }
            else
            {
                return Lines[ID].Value.Light_Definition_UHD.Color_RGB__LIT.GetValue();
            }
        }

        private void SetColorRGB(ushort ID, byte[] value)
        {
            if (GetRe4Version == IsRe4Version3.V2007PS2)
            {
                 Lines[ID].Value.Light_Definition_PS2.Color_RGB__LIT.SetValue(value);
            }
            else
            {
                Lines[ID].Value.Light_Definition_UHD.Color_RGB__LIT.SetValue(value);
            }
        }

        private byte ReturnColorAlfa(ushort ID)
        {
            if (GetRe4Version == IsRe4Version3.V2007PS2)
            {
                return Lines[ID].Value.Light_Definition_PS2.Color_Alfa__LIT;
            }
            else
            {
                return Lines[ID].Value.Light_Definition_UHD.Color_Alfa__LIT;
            }
        }

        private void SetColorAlfa(ushort ID, byte value)
        {
            if (GetRe4Version == IsRe4Version3.V2007PS2)
            {
                Lines[ID].Value.Light_Definition_PS2.Color_Alfa__LIT = value;
            }
            else
            {
                Lines[ID].Value.Light_Definition_UHD.Color_Alfa__LIT = value;
            }
        }

        private float ReturnDirectionOrAngleX(ushort ID) => Lines[ID].Value.Light_Parameter_RenderMode.Direction_Or_Angle_X__LIT.GetFloat(GetEndianness);
        private float ReturnDirectionOrAngleY(ushort ID) => Lines[ID].Value.Light_Parameter_RenderMode.Direction_Or_Angle_Y__LIT.GetFloat(GetEndianness);
        private float ReturnDirectionOrAngleZ(ushort ID) => Lines[ID].Value.Light_Parameter_RenderMode.Direction_Or_Angle_Z__LIT.GetFloat(GetEndianness);

        private float ReturnLightParameterRange(ushort ID) => Lines[ID].Value.Light_Parameter_RenderMode.Range__LIT.GetFloat(GetEndianness);

        private void SetDirectionOrAngleX(ushort ID, float value) => Lines[ID].Value.Light_Parameter_RenderMode.Direction_Or_Angle_X__LIT.SetFloat(value, GetEndianness);
        private void SetDirectionOrAngleY(ushort ID, float value) => Lines[ID].Value.Light_Parameter_RenderMode.Direction_Or_Angle_Y__LIT.SetFloat(value, GetEndianness);
        private void SetDirectionOrAngleZ(ushort ID, float value) => Lines[ID].Value.Light_Parameter_RenderMode.Direction_Or_Angle_Z__LIT.SetFloat(value, GetEndianness);
        
        private void SetLightParameterRange(ushort ID, float value) => Lines[ID].Value.Light_Parameter_RenderMode.Range__LIT.SetFloat(value, GetEndianness);

        private byte GetLightType(ushort ID) => Lines[ID].Value.Metadata.Light_Type__LIT;

        #endregion


        #region metodos para o GL

        private OtkVector3 GetPosition(ushort ID)
        {
            return new OtkVector3(ReturnPositionX(ID) / 100f, ReturnPositionY(ID) / 100f, ReturnPositionZ(ID) / 100f);
        }

        private float GetRangeRadius(ushort ID) 
        {
            return ReturnRangeRadius(ID) / 100;
        }

        private OtkVector4 GetLightColor(ushort ID)
        {
            var color = ReturnColorRGB(ID);
            return new OtkVector4(color[0] / 255f, color[1] / 255f, color[2] / 255f, 1f);
        }

        private OtkVector3 GetLightParameterDirectionOrAngle(ushort ID)
        {
            return new OtkVector3(ReturnDirectionOrAngleX(ID), ReturnDirectionOrAngleY(ID), ReturnDirectionOrAngleZ(ID));
        }

        #endregion

        #region metodos move

        private OtkVector3 GetObjPostion_ToCamera(ushort ID, SubObjType SubObj)
        {
            byte LightType = GetLightType(ID);

            if (SubObj == SubObjType.__SECOND_OBJ && LightType == (byte)LIT_Subtype_Parameter.Parameter_Parallel)
            {
                OtkVector3 pos = new OtkVector3(ReturnDirectionOrAngleX(ID) / 100f, ReturnDirectionOrAngleY(ID) / 100f, ReturnDirectionOrAngleZ(ID) / 100f);
                Utils.ToMoveCheckLimits(ref pos);
                return pos;
            }

            //MAIN_OBJ
            OtkVector3 position = GetPosition(ID);
            Utils.ToCameraCheckValue(ref position);
            return position;
        }

        private SelectedSubObjType ReturnAllowedSubObjType(ushort ID)
        {
            byte LightType = GetLightType(ID);
            if (LightType == (byte)LIT_Subtype_Parameter.Parameter_Parallel)
            {
                return SelectedSubObjType.MAIN_OBJ | SelectedSubObjType.__SECOND_OBJ;
            }

            return SelectedSubObjType.MAIN_OBJ;
        }

        private (MoveCombo combo, MoveCapacity capacity) ReturnMoveCapacity(ushort ID, SelectedSubObjType selecteds)
        {
            MoveCombo combo;
            MoveCapacity capacity = MoveCapacity.None;

            byte LightType = GetLightType(ID);

            if (LightType == (byte)LIT_Subtype_Parameter.Parameter_SpotLight
             || LightType == (byte)LIT_Subtype_Parameter.Parameter_SpotQuad)
            {
                combo = MoveCombo.Node_LIT_Type_Spot;
                capacity |= MoveCapacity.__HasPosition | MoveCapacity.__HasAngleAll | MoveCapacity.__HasScaleRadius | MoveCapacity.__It_is_a_OBJ_Type;
            }
            else if (LightType == (byte)LIT_Subtype_Parameter.Parameter_Parallel)
            {
                combo = MoveCombo.Node_LIT_Type_Parallel;
                if (selecteds.HasFlagFast(SelectedSubObjType.MAIN_OBJ))
                {
                    capacity |= MoveCapacity.__HasPosition | MoveCapacity.__HasScaleRadius | MoveCapacity.__It_is_a_OBJ_Type;
                }
                if (selecteds.HasFlagFast(SelectedSubObjType.__SECOND_OBJ))
                {
                    capacity |= MoveCapacity.__HasPosition | MoveCapacity.__It_is_a_OBJ_Type | MoveCapacity.__HasSelected__SECOND_OBJ;
                }
            }
            else 
            {
                combo = MoveCombo.Node_LIT_Entry;
                capacity |= MoveCapacity.__HasPosition | MoveCapacity.__HasScaleRadius | MoveCapacity.__It_is_a_OBJ_Type;
            }

            return (combo, capacity);
        }

        private OtkVector3 ReturnVector3ToMove(ushort ID, WhatToMove move, SubObjToEdit subObj)
        {
            byte LightType = GetLightType(ID);

            if (move == WhatToMove.POSITION && subObj == SubObjToEdit.MAIN_OBJ)
            {
                OtkVector3 pos = new OtkVector3(ReturnPositionX(ID) / 100f, ReturnPositionY(ID) / 100f, ReturnPositionZ(ID) / 100f);
                Utils.ToMoveCheckLimits(ref pos);
                return pos;
            }
            else if (move == WhatToMove.POSITION && subObj == SubObjToEdit.__SECOND_OBJ
                && LightType == (byte)LIT_Subtype_Parameter.Parameter_Parallel)
            {
                OtkVector3 pos = new OtkVector3(ReturnDirectionOrAngleX(ID) / 100f, ReturnDirectionOrAngleY(ID) / 100f, ReturnDirectionOrAngleZ(ID) / 100f);
                Utils.ToMoveCheckLimits(ref pos);
                return pos;
            }
            else if (move == WhatToMove.SCALE && subObj == SubObjToEdit.MAIN_OBJ)
            {
                OtkVector3 scale = OtkVector3.One;
                scale.X = ReturnRangeRadius(ID) / 100;

                if (LightType == (byte)LIT_Subtype_Parameter.Parameter_SpotLight
                 || LightType == (byte)LIT_Subtype_Parameter.Parameter_SpotQuad)
                {
                    scale.Y = ReturnLightParameterRange(ID);
                }

                Utils.ToMoveCheckLimits(ref scale);
                return scale;
            }

            return OtkVector3.Zero;
        }

        private void SetVector3ToMove(ushort ID, WhatToMove move, SelectedSubObjType subObj, bool IsRelative, OtkVector3 value)
        {
            byte LightType = GetLightType(ID);

            if (move == WhatToMove.POSITION && subObj.HasFlagFast(SelectedSubObjType.MAIN_OBJ))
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
            else if (move == WhatToMove.SCALE && subObj.HasFlagFast(SelectedSubObjType.MAIN_OBJ))
            {
                float RangeRadius;
                if (IsRelative)
                {
                    RangeRadius = ReturnRangeRadius(ID) + value.X * 100f;
                }
                else
                {
                    RangeRadius = value.X * 100f;
                }
                SetRangeRadius(ID, RangeRadius);

                if (LightType == (byte)LIT_Subtype_Parameter.Parameter_SpotLight
                 || LightType == (byte)LIT_Subtype_Parameter.Parameter_SpotQuad)
                {
                    float LightParameterRange;
                    if (IsRelative)
                    {
                        LightParameterRange = ReturnLightParameterRange(ID) + value.Y;
                    }
                    else
                    {
                        LightParameterRange = value.Y;
                    }
                    SetLightParameterRange(ID, LightParameterRange);
                }
            }
            else if (move == WhatToMove.ANGLE && subObj.HasFlagFast(SelectedSubObjType.MAIN_OBJ) && IsRelative
                 && (LightType == (byte)LIT_Subtype_Parameter.Parameter_SpotLight
                  || LightType == (byte)LIT_Subtype_Parameter.Parameter_SpotQuad))
            {
                float X = ReturnDirectionOrAngleX(ID) + value.X;
                float Y = ReturnDirectionOrAngleY(ID) + value.Y;
                float Z = ReturnDirectionOrAngleZ(ID) + value.Z;

                SetDirectionOrAngleX(ID, X);
                SetDirectionOrAngleY(ID, Y);
                SetDirectionOrAngleZ(ID, Z);
            }


            if (move == WhatToMove.POSITION && subObj.HasFlagFast(SelectedSubObjType.__SECOND_OBJ)
                 && LightType == (byte)LIT_Subtype_Parameter.Parameter_Parallel)
            {
                float X;
                float Y;
                float Z;

                if (IsRelative)
                {
                    X = ReturnDirectionOrAngleX(ID) + (value.X * 100f);
                    Y = ReturnDirectionOrAngleY(ID) + (value.Y * 100f);
                    Z = ReturnDirectionOrAngleZ(ID) + (value.Z * 100f);
                }
                else
                {
                    X = value.X * 100f;
                    Y = value.Y * 100f;
                    Z = value.Z * 100f;
                }

                SetDirectionOrAngleX(ID, X);
                SetDirectionOrAngleY(ID, Y);
                SetDirectionOrAngleZ(ID, Z);
            }
        }

        private OtkMatrix4 ReturnMatrix4ToGizmo(ushort ID, SubObjToEdit subObj)
        {
            byte LightType = GetLightType(ID);

            if (subObj == SubObjToEdit.MAIN_OBJ && 
                (LightType == (byte)LIT_Subtype_Parameter.Parameter_SpotLight
              || LightType == (byte)LIT_Subtype_Parameter.Parameter_SpotQuad))
            {
                OtkVector3 pos = new OtkVector3(ReturnPositionX(ID) / 100f, ReturnPositionY(ID) / 100f, ReturnPositionZ(ID) / 100f);
                Utils.ToMoveCheckLimits(ref pos);

                OtkVector3 scale = OtkVector3.One;
                scale.X = ReturnRangeRadius(ID) / 100f;
                scale.Y = ReturnLightParameterRange(ID);

                if (scale.X == 0) { scale.X = 0.00001f; }
                if (scale.Y == 0) { scale.Y = 0.00001f; }

                Matrix4 altRot = OtkMatrix4.CreateRotationX(ReturnDirectionOrAngleX(ID)) 
                               * OtkMatrix4.CreateRotationY(ReturnDirectionOrAngleY(ID)) 
                               * OtkMatrix4.CreateRotationZ(ReturnDirectionOrAngleZ(ID));

                return OtkMatrix4.CreateScale(scale) * altRot * OtkMatrix4.CreateTranslation(pos);
            }
            else if (subObj == SubObjToEdit.MAIN_OBJ && LightType == (byte)LIT_Subtype_Parameter.Parameter_Parallel)
            {
                OtkVector3 pos = new OtkVector3(ReturnPositionX(ID) / 100f, ReturnPositionY(ID) / 100f, ReturnPositionZ(ID) / 100f);
                Utils.ToMoveCheckLimits(ref pos);

                OtkVector3 scale = OtkVector3.One;
                scale.X = ReturnRangeRadius(ID) / 100f;

                if (scale.X == 0) { scale.X = 0.00001f; }

                return OtkMatrix4.CreateScale(scale) * OtkMatrix4.CreateTranslation(pos);
            }
            else if (subObj == SubObjToEdit.__SECOND_OBJ && LightType == (byte)LIT_Subtype_Parameter.Parameter_Parallel)
            {
                OtkVector3 pos = new OtkVector3(ReturnDirectionOrAngleX(ID) / 100f, ReturnDirectionOrAngleY(ID) / 100f, ReturnDirectionOrAngleZ(ID) / 100f);
                Utils.ToMoveCheckLimits(ref pos);

                return OtkMatrix4.CreateTranslation(pos);
            }
            else if (subObj == SubObjToEdit.MAIN_OBJ) // outros tipos
            {
                OtkVector3 pos = new OtkVector3(ReturnPositionX(ID) / 100f, ReturnPositionY(ID) / 100f, ReturnPositionZ(ID) / 100f);
                Utils.ToMoveCheckLimits(ref pos);

                OtkVector3 scale = OtkVector3.One;
                scale.X = ReturnRangeRadius(ID) / 100f;

                if (scale.X == 0) { scale.X = 0.00001f; }

                return OtkMatrix4.CreateScale(scale) * OtkMatrix4.CreateTranslation(pos);
            }

             return OtkMatrix4.Identity;
        }


        #endregion

        public IsDataContent GetPropDataSource(ushort LineID)
        {
            return new My_LIT_Entry_DataContent((Utf8ToWrite text) => DefineNodeText(LineID, text), Lines[LineID], AdvancedProps);
        }

    }

    public sealed unsafe class My_LIT_LightGroups_LineEntry : Box<My_LIT_LightGroups_LineStruct>, IZ__Line
    {
        public ushort InternalLineID { get; }

        public Endianness GetEndianness { get; }

        public IsRe4Version3 GetRe4Version3 { get; }

        public unsafe My_LIT_LightGroups_LineEntry(ushort InternalLineID, Endianness Endianness, IsRe4Version3 Re4Version, ReadOnlySpan<byte> init)
        {
            this.InternalLineID = InternalLineID;
            GetEndianness = Endianness;
            GetRe4Version3 = Re4Version;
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
                ? ZFileConsts.LineArrayLength_LIT_LightGroups_PS2 
                : ZFileConsts.LineArrayLength_LIT_LightGroups_UHD;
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
            // o campo Light_Count__LIT é sempre zero, ele é definido corretamento ao salvar o arquivo.
            Value.Group_Start.Light_Count__LIT.SetValue(0, GetEndianness);
            return counter;
        }

        #endregion

    }

    public sealed unsafe class My_LIT_LightEntrys_LineEntry : Box<My_LIT_LightEntrys_LineStruct>, IZ__Line
    {
        public ushort InternalLineID { get; }

        public Endianness GetEndianness { get; }

        public IsRe4Version3 GetRe4Version3 { get; }

        public unsafe My_LIT_LightEntrys_LineEntry(ushort InternalLineID, Endianness Endianness, IsRe4Version3 Re4Version, ReadOnlySpan<byte> init)
        {
            this.InternalLineID = InternalLineID;
            GetEndianness = Endianness;
            GetRe4Version3 = Re4Version;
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
                ? ZFileConsts.LineArrayLength_LIT_LightEntrys_PS2 
                : ZFileConsts.LineArrayLength_LIT_LightEntrys_UHD;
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
    }

    public class AdvancedProps_LIT_LightEntrys : Abstract_AdvancedProps
    {
        public Func<ushort, INDEX> GetINDEX;

        public Func<ushort, INDEX> Adv_ReturnGroupOrderID;
        public Action<ushort, INDEX> Adv_SetGroupOrderID;
    }

    public class AdvancedProps_LIT_LightGroups : Abstract_AdvancedProps 
    {
        public Func<ushort, int> Adv_GetEntryCountInGroup;

        public Func<ushort, INDEX> Adv_ReturnGroupOrderID;
        public Action<ushort, INDEX> Adv_SetGroupOrderID;
    }
}