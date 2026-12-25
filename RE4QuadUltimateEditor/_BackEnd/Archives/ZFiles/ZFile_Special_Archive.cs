using AProperty.ZDatasets;
using Archives.AProject;
using Archives.Others;
using Archives.ZContainer;
using Archives.ZFiles.common;
using Archives.ZMethods;
using Archives.ZMethodsForGL;
using Archives.ZStructs;
using GuiControl;
using Re4QuadLangSRC;
using Re4QuadSRC;
using Re4QuadSRC.Enums;
using Re4QuadUtils;
using SimpleEndianBinaryIO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Archives.ZFiles
{
    /// <summary>
    /// Classe que representa os arquivos ITA (Items) e AEV (Events);
    /// </summary>
    public sealed class ZFile_Special_Archive
    {
        /// <summary>
        /// De qual projeto faz parte;
        /// </summary>
        public ProjectContainer GetProj { get; }

        /// <summary>
        /// De qual container faz parte;
        /// </summary>
        public My_Special_Container GetSpecialContainer { get => GetProj.MySpecial; }

        /// <summary>
        /// De qual versão do RE4 que é o arquivo;
        /// </summary>
        public IsRe4Version4 GetRe4Version { get; }

        /// <summary>
        /// Especifica se é ITA ou AEV;
        /// </summary>
        public SpecialFileFormat GetSpecialFileFormat { get; }

        /// <summary>
        /// Especifica se é Big Endian ou Little Endian;
        /// </summary>
        public Endianness GetEndianness { get; }

        /// <summary>
        /// <para>aqui contem o comeco do arquivo 16 bytes fixos;</para>
        /// <para>offset 0, 1 e 2 formato do arquivo, ascii: AEV ou ITA;</para>
        /// <para>offset 3 fixo: 0x00;</para>
        /// <para>offset 4 e 5: AEV: 0x0401 e ITA: 0x0501;</para>
        /// <para>offset 6 e 7: ushort value usado para a quantidade de "linhas";</para>
        /// </summary>
        public byte[] StartFile;

        /// <summary>
        /// <para>aqui contem o conteudo de todos os "Speciais" do arquivo;</para>
        /// </summary>
        public Dictionary<ushort, My_Special_LineEntry> Lines { get; }

        /// <summary>
        /// Id para ser usado para adicionar novas linhas;
        /// </summary>
        public ushort IdForNewLine = 0;

        /// <summary>
        /// lista de FirstIndex offset[0x36]
        /// <para>Specialindex, line</para>
        /// </summary>
        private readonly Dictionary<byte, List<ushort>> FirstIndexList;

        /// <summary>
        /// lista de SecundIndex, somente para o tipo item
        /// <para>SecundIndex, Line</para>
        /// </summary>
        private readonly Dictionary<ushort, List<ushort>> SecundIndexList;

        public ZFile_Special_Archive(ProjectContainer Proj, IsRe4Version4 Re4Version, SpecialFileFormat FileFormat, Endianness Endianness) 
        {
            GetProj = Proj;
            GetRe4Version = Re4Version;
            GetSpecialFileFormat = FileFormat;
            GetEndianness = Endianness;
            StartFile = [];
            Lines = [];

            FirstIndexList = [];
            SecundIndexList = [];

            Methods = new SpecialMethods(this);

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
                ReturnMoveTriggerZone = ReturnMoveTriggerZone,
                SetMoveTriggerZone = SetMoveTriggerZone,
                ReturnAllowedSubObjType = ReturnAllowedSubObjType,
            };

            MethodsForGL = new SpecialMethodsForGL
            {
                GetSpecialType = GetSpecialType,
                GetItemPosition = GetItemPosition,
                GetAuraPos = GetAuraPos,
                GetAuraType = Methods.ReturnItemAuraType,
                GetItemRotation = GetItemRotation,
                GetItemModelID = Methods.ReturnItemNumber,
                GetItemTrigggerRadius = GetItemTriggerRadiusToRender,
                GetTriggerZoneMatrix4 = GetTriggerZoneOtkMatrix4,
                GetZoneCategory = GetSpecialZoneCategory,
                IsType03WithUseTZ = Methods.IsType03WithUseTZ,
                //snakeSpawnAddon
                GetEndianness = () => GetEndianness,
                GetEnemyID_SnakeSpawn = Methods.GetEnemyID_SnakeSpawn,
                GetItemDrop_SnakeSpawn = Methods.GetItemDrop_SnakeSpawn
            };

            ExtrasMethodsForGL = new ExtrasMethodsForGL();
            ExtrasMethodsForGL.GetSpecialType = GetSpecialType;
            ExtrasMethodsForGL.GetFirstPosition = GetFirstPosition;
            ExtrasMethodsForGL.GetWarpRotation = GetWarpRotation;
            ExtrasMethodsForGL.GetLocationAndLadderRotation = GetLocationAndLadderRotation;
            ExtrasMethodsForGL.GetLadderStepCount = Methods.ReturnLadderStepCount;
            ExtrasMethodsForGL.GetAshleyPoint = GetAshleyPoint;
            ExtrasMethodsForGL.GetAshleyHidingZoneCornerMatrix4 = GetAshleyHidingZoneCornerOtkMatrix4;
            ExtrasMethodsForGL.GetGrappleGunEndPosition = GetGrappleGunEndPosition;
            ExtrasMethodsForGL.GetGrappleGunThirdPosition = GetGrappleGunThirdPosition;
            ExtrasMethodsForGL.GetGrappleGunFacingAngleRotation = GetGrappleGunFacingAngleRotation;
            ExtrasMethodsForGL.GetGrappleGunParameter3 = Methods.ReturnGrappleGunParameter3;

            AdvancedProps = new AdvancedProps_Special();
            AdvancedProps.Adv_ReturnLineHasFillMe = Adv_ReturnLineHasFillMe;
            AdvancedProps.Adv_ReturnLine_AnyOffset = Adv_ReturnLine_AnyOffset;
            AdvancedProps.Adv_SetLine = Adv_SetLine;
            AdvancedProps.Adv_SetLine_AnyOffset = Adv_SetLine_AnyOffset;
            AdvancedProps.Adv_ReturnSpecialType = Adv_ReturnSpecialType;
            AdvancedProps.Adv_SetSpecialType = Adv_SetSpecialType;
            AdvancedProps.Adv_ReturnSpecialIndex = Adv_ReturnSpecialIndex;
            AdvancedProps.Adv_SetSpecialIndex = Adv_SetSpecialIndex;
            AdvancedProps.Adv_ReturnRefInteractionType = Adv_ReturnRefInteractionType;
            AdvancedProps.Adv_SetRefInteractionType = Adv_SetRefInteractionType;
            AdvancedProps.Adv_ReturnRefInteractionIndex = Adv_ReturnRefInteractionIndex;
            AdvancedProps.Adv_SetRefInteractionIndex = Adv_SetRefInteractionIndex;
            AdvancedProps.Adv_ReturnSecundIndex = Adv_ReturnSecundIndex;
            AdvancedProps.Adv_SetSecundIndex = Adv_SetSecundIndex;
            AdvancedProps.Adv_GetSpecialType = GetSpecialType;
            AdvancedProps.Adv_GetRefInteractionType = GetRefInteractionType;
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
        public SpecialMethodsForGL MethodsForGL { get; }

        /// <summary>
        /// outros metodos para rederizar os objetos faltantes
        /// </summary>
        public ExtrasMethodsForGL ExtrasMethodsForGL { get; }

        /// <summary>
        /// Classe com os metodos responsaveis para adicinar e remover linhas/lines
        /// </summary>
        public NodeChangeAmountMethods ChangeAmountMethods { get; }

        /// <summary>
        /// metodo para as propriedades avançadas
        /// </summary>
        public AdvancedProps_Special AdvancedProps { get; }

        /// <summary>
        /// metodos gerais para propriedades para os nomes, etc
        /// </summary>
        public SpecialMethods Methods { get; }

        //-----------------------------------------

        #region metodos para os Nodes

        private void WriteItemAuraInNodeText(ushort ID, Utf8ToWrite text) 
        {
            byte aura = Methods.ReturnItemAuraType(ID);

            text.WriteText(" {Aura: ");

            string res = aura switch
            {
                0 => LangText.ListBox_AuraType_00,
                1 => LangText.ListBox_AuraType_01,
                2 => LangText.ListBox_AuraType_02,
                3 => LangText.ListBox_AuraType_03,
                4 => LangText.ListBox_AuraType_04,
                5 => LangText.ListBox_AuraType_05,
                6 => LangText.ListBox_AuraType_06,
                7 => LangText.ListBox_AuraType_07,
                8 => LangText.ListBox_AuraType_08,
                9 => LangText.ListBox_AuraType_09,
                _ => null
            };

            if (res != null)
            {
                text.WriteText(res);
            }
            else
            {
                text.WriteText("0x"u8).WriteHex(aura);
            }
            text.WriteText("}"u8);


        }

        private void WriteItemAmountInNodeText(ushort ID, Utf8ToWrite text) 
        {
            ushort amount = Methods.ReturnItemAmount(ID);
            text.WriteText(" (Amount: "u8);
            if (amount == 0)
            {
                text.WriteText("Default");
            }
            else
            {
                text.WriteDec(amount);
            }
            text.WriteText(")");
        }


        // texto do treeNode
        private void DefineNodeText(ushort ID, Utf8ToWrite text)
        {
            if (Globals.TreeNodeInHierarchy && Globals.TreeNodeRenderHexValues && Lines.ContainsKey(ID))
            {
                text.WriteBytesHexWithUnderline(Lines[ID].AsSpan());
            }
            else if (Lines.ContainsKey(ID))
            {
                text.WriteText("["u8).WriteHex(Adv_ReturnSpecialIndex(ID)).WriteText("] "u8);
                
                switch (GetSpecialType(ID))
                {
                    case SpecialType.T03_Items:
                        ushort itemId = Methods.ReturnItemNumber(ID);
                        ushort enemyID = Methods.GetEnemyID_SnakeSpawn(ID);

                        if (Globals.EnableCustomSnakeInBoxAddon != CustomSnakeInBoxAddon.OFF && GetEndianness == Endianness.LittleEndian
                         && itemId == 0x1000 && enemyID != 0x0000)
                        {
                            text.WriteText("["u8).WriteHex(Adv_ReturnSecundIndex(ID)).WriteText("] Enemy 0x"u8)
                               .WriteHex(enemyID).WriteText(": "u8);

                            ushort EnemyFF = (ushort)((enemyID & 0xFF00) + 0xFF);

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

                            text.WriteText(" (LIFE: "u8).WriteDec(Methods.GetLife_SnakeSpawn(ID)).WriteText(")"u8);

                            if (Globals.EnableCustomSnakeInBoxAddon == CustomSnakeInBoxAddon.Bin32Game)
                            {
                                ushort itemDrop = Methods.GetItemDrop_SnakeSpawn(ID);

                                text.WriteText(" Drop 0x"u8).WriteHex(itemDrop).WriteText(": "u8);

                                if (itemDrop == 0)
                                {
                                    text.WriteText(LangText.ListBox_Undefined_Item);
                                }
                                else if (DataBase.Naming_ItemsIDs.Dic.ContainsKey(itemDrop))
                                {
                                    text.WriteText(DataBase.Naming_ItemsIDs.Dic[itemDrop].ShortName);
                                }
                                else
                                {
                                    text.WriteText(LangText.ListBox_Unknown_Item);
                                }

                                WriteItemAmountInNodeText(ID, text);

                                WriteItemAuraInNodeText(ID, text);

                            }
                            else //  AnonymousUser / LeoLimaEditor
                            {
                                ushort GroupID = Methods.GetGroupID_SnakeSpawn(ID);
                                if (GroupID != 0)
                                {
                                    text.WriteText(" GroupID 0x"u8).WriteHex(GroupID);
                                }

                                byte EntryLink = Methods.GetAffctsTheAura_EntryLink(ID);
                                if (EntryLink != 0)
                                {
                                    text.WriteText(" EntryLink 0x"u8).WriteHex(EntryLink);
                                }
                              
                            }
                        }
                        else
                        {
                            text.WriteText("["u8).WriteHex(Adv_ReturnSecundIndex(ID)).WriteText("] 0x"u8)
                                .WriteHex(itemId).WriteText(": "u8);

                            if (DataBase.Naming_ItemsIDs.Dic.ContainsKey(itemId))
                            {
                                text.WriteText(DataBase.Naming_ItemsIDs.Dic[itemId].ShortName);
                            }
                            else
                            {
                                text.WriteText(LangText.ListBox_Unknown_Item);
                            }

                            WriteItemAmountInNodeText(ID, text);

                            WriteItemAuraInNodeText(ID, text);
                        }
                        break;
                    case SpecialType.T00_GeneralPurpose:
                        text.WriteText("0x"u8).WriteText(LangText.SpecialType00_GeneralPurpose);
                        break;
                    case SpecialType.T01_WarpDoor:
                        text.WriteText("0x"u8).WriteText(LangText.SpecialType01_WarpDoor)
                            .WriteText(" [R"u8).WriteHexX3(Methods.ReturnDestinationRoom(ID)).WriteText("]"u8);
                        byte lockedDoorType = Methods.ReturnLockedDoorType(ID);
                        if (lockedDoorType == 0x01)
                        {
                            text.WriteText(" {Is Locked Door (0x"u8).WriteHex(Methods.ReturnLockedDoorIndex(ID)).WriteText(")}"u8);
                        }
                        else if (lockedDoorType == 0x02)
                        {
                            text.WriteText(" {Is UnLocked Door (0x"u8).WriteHexX2(Methods.ReturnLockedDoorIndex(ID)).WriteText(")}"u8);
                        }
                        else if (lockedDoorType >= 0x03)
                        {
                            text.WriteText(" {Type ["u8).WriteHexX2(lockedDoorType).WriteText("] (0x"u8).WriteHex(Methods.ReturnLockedDoorIndex(ID)).WriteText(")}"u8);
                        }
                        break;
                    case SpecialType.T02_CutSceneEvents:
                        text.WriteText("0x"u8).WriteText(LangText.SpecialType02_CutSceneEvents);
                        break;
                    case SpecialType.T04_GroupedEnemyTrigger:
                        text.WriteText("0x"u8).WriteText(LangText.SpecialType04_GroupedEnemyTrigger)
                            .WriteText(" ["u8).WriteHex(Methods.ReturnEnemyGroupOrRoomMessage(ID)).WriteText("]"u8);
                        break;
                    case SpecialType.T05_Message:
                        text.WriteText("0x"u8).WriteText(LangText.SpecialType05_Message)
                            .WriteText(" ["u8)
                            .WriteHex(Methods.ReturnMessageType(ID)).WriteText("] ["u8)
                            .WriteHex(Methods.ReturnEnemyGroupOrRoomMessage(ID)).WriteText("] ["u8)
                            .WriteHex(Methods.ReturnMessageCutSceneID(ID)).WriteText("]"u8);
                        break;
                    case SpecialType.T08_TypeWriter:
                        text.WriteText("0x"u8).WriteText(LangText.SpecialType08_TypeWriter);
                        break;
                    case SpecialType.T0A_DamagesThePlayer:
                        text.WriteText("0x"u8).WriteText(LangText.SpecialType0A_DamagesThePlayer)
                            .WriteText(": Cooldown: "u8).WriteDec(Methods.ReturnDamageCooldown(ID))
                            .WriteText(" Type: 0x"u8).WriteHex(Methods.ReturnDamageType(ID))
                            .WriteText(" Flags: 0x"u8).WriteHex(Methods.ReturnDamageFlags(ID))
                            .WriteText(" Amount: "u8).WriteDec(Methods.ReturnDamageAmount(ID));
                        break;
                    case SpecialType.T0B_FalseCollision:
                        text.WriteText("0x"u8).WriteText(LangText.SpecialType0B_FalseCollision);
                        break;
                    case SpecialType.T0D_FieldInfo:
                        text.WriteText("0x"u8).WriteText(LangText.SpecialType0D_FieldInfo);
                        break;
                    case SpecialType.T0E_Crouch:
                        text.WriteText("0x"u8).WriteText(LangText.SpecialType0E_Crouch);
                        break;
                    case SpecialType.T10_FixedLadderClimbUp:
                        text.WriteText("0x"u8).WriteText(LangText.SpecialType10_FixedLadderClimbUp)
                            .WriteText(" (Step Count: "u8).WriteDec(Methods.ReturnLadderStepCount(ID)).WriteText(") Parameters: ["u8)
                            .WriteHex(Methods.ReturnLadderParameter0(ID)).WriteText("] ["u8)
                            .WriteHex(Methods.ReturnLadderParameter1(ID)).WriteText("] ["u8)
                            .WriteHex(Methods.ReturnLadderParameter2(ID)).WriteText("] ["u8)
                            .WriteHex(Methods.ReturnLadderParameter3(ID)).WriteText("]"u8);
                        break;
                    case SpecialType.T11_ItemDependentEvents:
                        ushort needitemNumber = (ushort)Methods.ReturnNeededItemNumber(ID);
                        text.WriteText("0x"u8).WriteText(LangText.SpecialType11_ItemDependentEvents).WriteText("; 0x"u8)
                            .WriteHex(needitemNumber).WriteText(": "u8);
                        if (DataBase.Naming_ItemsIDs.Dic.ContainsKey(needitemNumber))
                        {
                            text.WriteText(DataBase.Naming_ItemsIDs.Dic[needitemNumber].ShortName);
                        }
                        else
                        {
                            text.WriteText(LangText.ListBox_Unknown_Item);
                        }
                        break;
                    case SpecialType.T12_AshleyHideCommand:
                        text.WriteText("0x"u8).WriteText(LangText.SpecialType12_AshleyHideCommand)
                            .WriteText(" ["u8).WriteHex(Methods.ReturnUnknown_SP(ID)).WriteText("]"u8);
                        break;
                    case SpecialType.T13_LocalTeleportation:
                        text.WriteText("0x"u8).WriteText(LangText.SpecialType13_LocalTeleportation);
                        break;
                    case SpecialType.T14_UsedForElevators:
                        text.WriteText("0x"u8).WriteText(LangText.SpecialType14_UsedForElevators);
                        break;
                    case SpecialType.T15_AdaGrappleGun:
                        text.WriteText("0x"u8).WriteText(LangText.SpecialType15_AdaGrappleGun)
                            .WriteText("; Parameters: ["u8).WriteHex(Methods.ReturnGrappleGunParameter0(ID)).WriteText("] ["u8)
                            .WriteHex(Methods.ReturnGrappleGunParameter1(ID)).WriteText("] ["u8)
                            .WriteHex(Methods.ReturnGrappleGunParameter2(ID)).WriteText("] ["u8)
                            .WriteHex(Methods.ReturnGrappleGunParameter3(ID)).WriteText("]"u8);
                        break;
                    case SpecialType.T06_Unused:
                    case SpecialType.T07_Unused:
                    case SpecialType.T09_Unused:
                    case SpecialType.T0C_Unused:
                    case SpecialType.T0F_Unused:
                    case SpecialType.UnspecifiedType:
                    default:
                        text.WriteText("0x"u8).WriteHex(Adv_ReturnSpecialType(ID)).WriteText(": "u8).WriteText(LangText.SpecialTypeUnspecifiedType);
                        break;
                }

                if (GetRefInteractionType(ID) == RefInteractionType.Enemy)
                {
                    text.WriteText(" - Associated Enemy ID: 0x"u8).WriteHex(Adv_ReturnRefInteractionIndex(ID));
                }
                else if (GetRefInteractionType(ID) == RefInteractionType.EtcModel)
                {
                    text.WriteText(" - Associated Ets ID: 0x"u8).WriteHex(Adv_ReturnRefInteractionIndex(ID));
                }
                else if (GetRefInteractionType(ID) == RefInteractionType.EnemyPersistentlySpawn
                     && (Globals.EnableCustomSnakeInBoxAddon == CustomSnakeInBoxAddon.AnonymousUser || Globals.EnableCustomSnakeInBoxAddon == CustomSnakeInBoxAddon.LeoLimaEditor)
                     && GetEndianness == Endianness.LittleEndian && GetSpecialType(ID) == SpecialType.T03_Items && Methods.ReturnItemNumber(ID) == 0x1000)
                {
                    text.WriteText(" - Enemy Persistently Spawn: 0x"u8).WriteHex(Adv_ReturnRefInteractionIndex(ID));
                }
                
            }
            else
            {
                text.WriteText("Special Error Internal Line ID "u8).WriteDec(ID);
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
            if (!Globals.RenderItemsITA && GetSpecialFileFormat == SpecialFileFormat.ITA)
            {
                return MyStyle.NodeColorHided;
            }
            else if (!Globals.RenderEventsAEV && GetSpecialFileFormat == SpecialFileFormat.AEV)
            {
                return MyStyle.NodeColorHided;
            }
            else if (!Globals.RenderSpecialTriggerZone && Lines.ContainsKey(ID) && GetSpecialType(ID) != SpecialType.T03_Items)
            {
                return MyStyle.NodeColorHided;
            }
            return MyStyle.NodeColorEntry;
        }

        private unsafe ushort AddNewLineID(byte initType)
        {
            ushort newID = Utils.GetNewIdForNewLine(ref IdForNewLine, () => Lines);

            byte newFirstIndex = 0;
            if (FirstIndexList.Count > 0)
            {
                newFirstIndex = FirstIndexList.Max(o => o.Key);
            }
            if (newFirstIndex != byte.MaxValue)
            {
                newFirstIndex++;
            }

            ushort newSecundIndex = 0;
            if (SecundIndexList.Count > 0)
            {
                newSecundIndex = SecundIndexList.Max(o => o.Key);
            }
            if (newSecundIndex != ushort.MaxValue)
            {
                newSecundIndex++;
            }

            // content
           
            My_Special_LineStruct lineStruct = new My_Special_LineStruct();

            // First Part
            if (GetRe4Version == IsRe4Version4.BIG_ENDIAN || GetRe4Version == IsRe4Version4.UHD || GetRe4Version == IsRe4Version4.V2007PS2)
            {
                lineStruct.Special_First_Fields.TriggerZone.Unknown_GH = 0x01; // Fixed 0x01
                lineStruct.Special_First_Fields.TriggerZone.TriggerZone_Category = 0x01; // TriggerZone_Category 0x01
                lineStruct.Special_First_Fields.TriggerZone.TriggerZone_More_Height.SetFloat(1000, GetEndianness); // TriggerZone_More_Height, float 1000
                lineStruct.Special_First_Fields.TriggerZone.TriggerZone_Circle_Radius.SetFloat(750, GetEndianness); // TriggerZone_Circle_Radius, float 750
                lineStruct.Special_First_Fields.TriggerZone.TriggerZone_Corner0_X.SetFloat(+750, GetEndianness); //TZC0.X  +
                lineStruct.Special_First_Fields.TriggerZone.TriggerZone_Corner0_Z.SetFloat(+750, GetEndianness); //TZC0.Z  +
                lineStruct.Special_First_Fields.TriggerZone.TriggerZone_Corner1_X.SetFloat(-750, GetEndianness); //TZC1.X  -
                lineStruct.Special_First_Fields.TriggerZone.TriggerZone_Corner1_Z.SetFloat(+750, GetEndianness); //TZC1.Z  +
                lineStruct.Special_First_Fields.TriggerZone.TriggerZone_Corner2_X.SetFloat(-750, GetEndianness); //TZC2.X  -
                lineStruct.Special_First_Fields.TriggerZone.TriggerZone_Corner2_Z.SetFloat(-750, GetEndianness); //TZC2.Z  -
                lineStruct.Special_First_Fields.TriggerZone.TriggerZone_Corner3_X.SetFloat(+750, GetEndianness); //TZC3.X  +
                lineStruct.Special_First_Fields.TriggerZone.TriggerZone_Corner3_Z.SetFloat(-750, GetEndianness); //TZC3.Z  -
                lineStruct.Special_First_Fields.First_P2.Enable_Flag = 0x03; // Fixed 0x03 //U_KG
                lineStruct.Special_First_Fields.First_P2.Special_Type_ID = initType; //SpecialType
                lineStruct.Special_First_Fields.First_P2.Special_Index = newFirstIndex; // Index
                lineStruct.Special_First_Fields.First_P2.Hit_Type = 0x01; //U_KJ
                lineStruct.Special_First_Fields.First_P2.Trigger_Type = 0x02; //U_LI
                lineStruct.Special_First_Fields.First_P2.Target_Type = 0x01; //U_LO
                lineStruct.Special_First_Fields.First_P3.Priority = 0x02; //U_NO
                lineStruct.Special_First_Fields.First_P3.Open_Angle = 0x2D; //U_NU
            }

            if (GetRe4Version == IsRe4Version4.UHD || GetRe4Version == IsRe4Version4.BIG_ENDIAN)
            {
                if (initType == 0x03)
                {
                    lineStruct.Special_UHD.Second_Types.Type03_Items.Type03_P2.Secund_Index.SetValue(newSecundIndex, GetEndianness); 
                }
                else if (initType == 0x10)
                {
                    lineStruct.Special_UHD.Second_Types.Type10_Ladder.Part2.Ladder_Step_Count = 0x02; // tamanho
                    lineStruct.Special_UHD.Second_Types.Type10_Ladder.Part2.Ladder_Parameter_1 = 0x01; // Fixed 0x01
                }
            }
            else if (GetRe4Version == IsRe4Version4.V2007PS2)
            {
                if (initType == 0x03)
                {
                    lineStruct.Special_PS2.Second_Types.MultiType_Position.Object_Position_W.SetValue([0x3F, 0x80, 0x00, 0x00]);
                    lineStruct.Special_PS2.Second_Types.Type03_Items.Aura_Position_W.SetValue([0x3F, 0x80, 0x00, 0x00]);
                    lineStruct.Special_PS2.Second_Types.Type03_Items.Type03_P2.Secund_Index.SetValue(newSecundIndex, GetEndianness);
                }
                else if (initType == 0x10)
                {
                    lineStruct.Special_PS2.Second_Types.MultiType_Position.Object_Position_W.SetValue([0x3F, 0x80, 0x00, 0x00]);
                    lineStruct.Special_PS2.Second_Types.Type10_Ladder.Part2.Ladder_Step_Count = 0x02; // tamanho
                    lineStruct.Special_PS2.Second_Types.Type10_Ladder.Part2.Ladder_Parameter_1 = 0x01; // Fixed 0x01
                }

            }
            else if (GetRe4Version == IsRe4Version4.PS4NS)
            {
                lineStruct.Special_PS4NS.First_Fields.TriggerZone.Unknown_GH = 0x01; // Fixed 0x01
                lineStruct.Special_PS4NS.First_Fields.TriggerZone.TriggerZone_Category = 0x01; // TriggerZone_Category 0x01
                lineStruct.Special_PS4NS.First_Fields.TriggerZone.TriggerZone_More_Height.SetFloat(1000, GetEndianness); // TriggerZone_More_Height, float 1000
                lineStruct.Special_PS4NS.First_Fields.TriggerZone.TriggerZone_Circle_Radius.SetFloat(750, GetEndianness); // TriggerZone_Circle_Radius, float 750
                lineStruct.Special_PS4NS.First_Fields.TriggerZone.TriggerZone_Corner0_X.SetFloat(+750, GetEndianness); //TZC0.X  +
                lineStruct.Special_PS4NS.First_Fields.TriggerZone.TriggerZone_Corner0_Z.SetFloat(+750, GetEndianness); //TZC0.Z  +
                lineStruct.Special_PS4NS.First_Fields.TriggerZone.TriggerZone_Corner1_X.SetFloat(-750, GetEndianness); //TZC1.X  -
                lineStruct.Special_PS4NS.First_Fields.TriggerZone.TriggerZone_Corner1_Z.SetFloat(+750, GetEndianness); //TZC1.Z  +
                lineStruct.Special_PS4NS.First_Fields.TriggerZone.TriggerZone_Corner2_X.SetFloat(-750, GetEndianness); //TZC2.X  -
                lineStruct.Special_PS4NS.First_Fields.TriggerZone.TriggerZone_Corner2_Z.SetFloat(-750, GetEndianness); //TZC2.Z  -
                lineStruct.Special_PS4NS.First_Fields.TriggerZone.TriggerZone_Corner3_X.SetFloat(+750, GetEndianness); //TZC3.X  +
                lineStruct.Special_PS4NS.First_Fields.TriggerZone.TriggerZone_Corner3_Z.SetFloat(-750, GetEndianness); //TZC3.Z  -
                lineStruct.Special_PS4NS.First_Fields.First_P2.Enable_Flag = 0x03; // Fixed 0x03 //U_KG
                lineStruct.Special_PS4NS.First_Fields.First_P2.Special_Type_ID = initType; //SpecialType
                lineStruct.Special_PS4NS.First_Fields.First_P2.Special_Index = newFirstIndex; // Index
                lineStruct.Special_PS4NS.First_Fields.First_P2.Hit_Type = 0x01; //U_KJ
                lineStruct.Special_PS4NS.First_Fields.First_P2.Trigger_Type = 0x02; //U_LI
                lineStruct.Special_PS4NS.First_Fields.First_P2.Target_Type = 0x01; //U_LO
                lineStruct.Special_PS4NS.First_Fields.First_P3.Priority = 0x02; //U_NO
                lineStruct.Special_PS4NS.First_Fields.First_P3.Open_Angle = 0x2D; //U_NU

                if (initType == 0x03)
                {
                    lineStruct.Special_PS4NS.Second_Types.Type03_Items.Type03_P2.Secund_Index.SetValue(newSecundIndex, GetEndianness);
                }
                else if (initType == 0x10)
                {
                    lineStruct.Special_PS4NS.Second_Types.Type10_Ladder.Part2.Ladder_Step_Count = 0x02; // tamanho
                    lineStruct.Special_PS4NS.Second_Types.Type10_Ladder.Part2.Ladder_Parameter_1 = 0x01; // Fixed 0x01
                }
            }

            var content = MemoryMarshal.CreateReadOnlySpan(ref lineStruct.FullArray[0], 240);

            if (initType == 0x03) { AddNewSecundIndexList(newID, newSecundIndex); }
            AddNewFirstIndexList(newID, newFirstIndex);
            Lines.Add(newID, new My_Special_LineEntry(newID, GetEndianness, GetSpecialFileFormat, GetRe4Version, content));
            return newID;
        }

        private void RemoveLineID(ushort ID)
        {
            GetProj.MySpecial.Extras.RefInteractionTypeListRemove(GetRefInteractionType(ID), Adv_ReturnRefInteractionIndex(ID), GetSpecialFileFormat, ID);
            RemoveFirstIndexList(ID, Adv_ReturnSpecialIndex(ID));
            if (GetSpecialType(ID) == SpecialType.T03_Items)
            {
                RemoveSecundIndexList(ID, Adv_ReturnSecundIndex(ID));
            }
            Lines.Remove(ID);
        }

        #endregion


        #region move metodos

        private OtkVector3 GetObjPostion_ToCamera(ushort ID, SubObjType SubObj)
        {
            OtkVector3 position = OtkVector3.Zero;
            if (SubObj == SubObjType.__SPECIAL_ITEM && GetSpecialType(ID) == SpecialType.T03_Items)
            {
                position = GetItemPosition(ID);
                Utils.ToCameraCheckValue(ref position);
            }
            else if (SubObj == SubObjType.__SPECIAL_AURA && GetSpecialType(ID) == SpecialType.T03_Items)
            {
                position = GetAuraPos(ID);
                Utils.ToCameraCheckValue(ref position);
            }
            else
            {
                position = Lines[ID].Z__GetTriggerZonePos_ToCamera(SubObj);
            }
            return position;
        }

        private float GetObjAngleY_ToCamera(ushort ID, SubObjType SubObj)
        {
            float AngleY = 0f;
            if (SubObj == SubObjType.__SPECIAL_ITEM && GetSpecialType(ID) == SpecialType.T03_Items)
            {
                AngleY = Methods.ReturnItemAngleY(ID);
                Utils.ToCameraCheckValue(ref AngleY);
            }
            return AngleY;
        }

        private SelectedSubObjType ReturnAllowedSubObjType(ushort ID)
        {
            var cat = Lines[ID].Z__GetSpecialZoneCategory();
            SelectedSubObjType val = TriggerZoneManipulate.GetTriggerZoneAllowedSubObjType(cat);

            if (GetSpecialType(ID) == SpecialType.T03_Items)
            {
                val |= SelectedSubObjType.__SPECIAL_ITEM | SelectedSubObjType.__SPECIAL_AURA;
            }
            return val;
        }


        private (MoveCombo combo, MoveCapacity capacity) ReturnMoveCapacity(ushort ID, SelectedSubObjType selecteds)
        {
            MoveCombo combo = MoveCombo.None;
            MoveCapacity capacity = MoveCapacity.None;

            var tzType = Lines[ID].Z__GetSpecialZoneCategory();

            if (tzType == TriggerZoneCategory.Category01)
            {
                combo |= MoveCombo.Node_TriggerZone | MoveCombo.TriggerZone_01;
            }
            else if (tzType == TriggerZoneCategory.Category02)
            {
                combo |= MoveCombo.Node_TriggerZone | MoveCombo.TriggerZone_02;
            }

            if (GetSpecialType(ID) == SpecialType.T03_Items)
            {
                combo |= MoveCombo.Node_Special_Type_03_Item;
            }

            if (combo == MoveCombo.None)
            {
                combo = MoveCombo.DisableMoveObject;
            }

            //Capacity

            if (selecteds.HasFlagFast(SelectedSubObjType.__SPECIAL_ITEM | SelectedSubObjType.__SPECIAL_AURA))
            {
                capacity |= MoveCapacity.DisableMoveObject;
            }
            else if (selecteds.HasFlagFast(SelectedSubObjType.__SPECIAL_ITEM))
            {
                capacity |= MoveCapacity.__It_is_a_OBJ_Type | MoveCapacity.__HasPosition | MoveCapacity.__HasAngleItemType | MoveCapacity.__HasSelected__SPECIAL_ITEM;
            }
            else if (selecteds.HasFlagFast(SelectedSubObjType.__SPECIAL_AURA))
            {
                capacity |= MoveCapacity.__It_is_a_OBJ_Type | MoveCapacity.__HasPosition | MoveCapacity.__HasSelected__SPECIAL_AURA;
            }

            if (selecteds.HasAtLeastOneFlagFast(SelectedSubObjType.__SPECIAL_ITEM | SelectedSubObjType.__SPECIAL_AURA)
                && selecteds.HasAtLeastOneFlagFast(SelectedSubObjType.MAIN_OBJ
                | SelectedSubObjType.__TRIGGERZONE_CORNER_0
                | SelectedSubObjType.__TRIGGERZONE_CORNER_1
                | SelectedSubObjType.__TRIGGERZONE_CORNER_2
                | SelectedSubObjType.__TRIGGERZONE_CORNER_3
                | SelectedSubObjType.__TRIGGERZONE_FLOOR
                | SelectedSubObjType.__TRIGGERZONE_TOP
                | SelectedSubObjType.__TRIGGERZONE_WALL_01
                | SelectedSubObjType.__TRIGGERZONE_WALL_12
                | SelectedSubObjType.__TRIGGERZONE_WALL_23
                | SelectedSubObjType.__TRIGGERZONE_WALL_30
                ))
            {
                capacity |= MoveCapacity.__HasTzWithObj;
            }

            capacity |= TriggerZoneManipulate.GetTriggerZoneCapacity(selecteds);

            return (combo, capacity);
        }

        private MoveTriggerZone ReturnMoveTriggerZone(ushort ID)
        {
            return Lines[ID].Z__ReturnMoveTriggerZone();
        }

        private void SetMoveTriggerZone(ushort ID, MoveTriggerZone mtz)
        {
            Lines[ID].Z__SetMoveMoveTriggerZone(mtz);
        }

        private OtkVector3 ReturnVector3ToMove(ushort ID, WhatToMove move, SubObjToEdit subObj)
        {
            if (move == WhatToMove.POSITION && subObj == SubObjToEdit.__SPECIAL_ITEM && GetSpecialType(ID) == SpecialType.T03_Items)
            {
                OtkVector3 pos = new OtkVector3(Methods.ReturnObjPositionX(ID) / 100f, Methods.ReturnObjPositionY(ID) / 100f, Methods.ReturnObjPositionZ(ID) / 100f);
                Utils.ToMoveCheckLimits(ref pos);
                return pos;
            }
            else if (move == WhatToMove.ANGLE && subObj == SubObjToEdit.__SPECIAL_ITEM && GetSpecialType(ID) == SpecialType.T03_Items)
            {
                float AngleX = Methods.ReturnItemAngleX(ID);
                float AngleY = Methods.ReturnItemAngleY(ID);
                float AngleZ = 0;

                if (!(GetRe4Version == IsRe4Version4.V2007PS2 && GetSpecialFileFormat == SpecialFileFormat.AEV))
                {
                    AngleZ = Methods.ReturnItemAngleZ(ID);
                }

                if (AngleZ <= 0)  // se o valor for 0 ou menor (negativo) não rotaciona
                {
                    AngleX = 0;
                    AngleY = 0;
                }
                else
                {
                    Utils.ToMoveCheckLimits(ref AngleX);
                    Utils.ToMoveCheckLimits(ref AngleY);
                }

                return new OtkVector3(AngleX, AngleY, 0);
            }
            else if (move == WhatToMove.SCALE && subObj == SubObjToEdit.__SPECIAL_ITEM && GetSpecialType(ID) == SpecialType.T03_Items)
            {
                float radius = Methods.ReturnItemTriggerRadius(ID) / 100f;
                Utils.ToMoveCheckLimits(ref radius);
                return new OtkVector3(0, 0, radius);
            }
            else if (move == WhatToMove.POSITION && subObj == SubObjToEdit.__SPECIAL_AURA && GetSpecialType(ID) == SpecialType.T03_Items)
            {
                OtkVector3 pos = new OtkVector3(
                    (Methods.ReturnObjPositionX(ID) + Methods.Get_Type03_Item_Aura_Position_X(ID)) / 100f,
                    (Methods.ReturnObjPositionY(ID) + Methods.Get_Type03_Item_Aura_Position_Y(ID)) / 100f,
                    (Methods.ReturnObjPositionZ(ID) + Methods.Get_Type03_Item_Aura_Position_Z(ID)) / 100f);
                Utils.ToMoveCheckLimits(ref pos);
                return pos;
            }
            else if (TriggerZoneManipulate.ReturnVector3ToMove(move, subObj, Lines[ID].Z__ReturnMoveTriggerZone(), out var vec3) && vec3.HasValue)
            {
                return vec3.Value;
            }

            return OtkVector3.Zero;
        }

        private void SetVector3ToMove(ushort ID, WhatToMove move, SelectedSubObjType subObj, bool IsRelative, OtkVector3 value)
        {
            if (move == WhatToMove.POSITION && subObj.HasFlagFast(SelectedSubObjType.__SPECIAL_ITEM) && GetSpecialType(ID) == SpecialType.T03_Items)
            {
                float pX;
                float pY;
                float pZ;

                if (IsRelative)
                {
                    pX = Methods.ReturnObjPositionX(ID) + (value.X * 100f);
                    pY = Methods.ReturnObjPositionY(ID) + (value.Y * 100f);
                    pZ = Methods.ReturnObjPositionZ(ID) + (value.Z * 100f);
                }
                else
                {
                    pX = value.X * 100f;
                    pY = value.Y * 100f;
                    pZ = value.Z * 100f;
                }

                Methods.SetObjPositionX(ID, pX);
                Methods.SetObjPositionY(ID, pY);
                Methods.SetObjPositionZ(ID, pZ);
            }
            else if (move == WhatToMove.ANGLE && subObj.HasFlagFast(SelectedSubObjType.__SPECIAL_ITEM) && GetSpecialType(ID) == SpecialType.T03_Items)
            {
                float AngleZ = 0;

                if (!(GetRe4Version == IsRe4Version4.V2007PS2 && GetSpecialFileFormat == SpecialFileFormat.AEV))
                {
                    AngleZ = Methods.ReturnItemAngleZ(ID);
                }

                if (AngleZ > 0)
                {
                    float AngleX;
                    float AngleY;

                    if (IsRelative)
                    {
                        AngleX = Methods.ReturnItemAngleX(ID) + value.X;
                        AngleY = Methods.ReturnItemAngleY(ID) + value.Y;
                    }
                    else
                    {
                        AngleX = value.X;
                        AngleY = value.Y;
                    }

                    Methods.SetItemAngleX(ID, AngleX);
                    Methods.SetItemAngleY(ID, AngleY);
                }
            }
            else if (move == WhatToMove.SCALE && subObj.HasFlagFast(SelectedSubObjType.__SPECIAL_ITEM) && GetSpecialType(ID) == SpecialType.T03_Items)
            {
                if (IsRelative)
                {
                    float radius = Methods.ReturnItemTriggerRadius(ID) + (value.Z * 100f);
                    Methods.SetItemTriggerRadius(ID, radius);
                }
                else
                {
                    Methods.SetItemTriggerRadius(ID, value.Z * 100f);
                }
            }
            else if (move == WhatToMove.POSITION && subObj.HasFlagFast(SelectedSubObjType.__SPECIAL_AURA) && GetSpecialType(ID) == SpecialType.T03_Items)
            {
                float pX;
                float pY;
                float pZ;

                if (IsRelative)
                {
                    pX = Methods.Get_Type03_Item_Aura_Position_X(ID) + (value.X * 100f);
                    pY = Methods.Get_Type03_Item_Aura_Position_Y(ID) + (value.Y * 100f);
                    pZ = Methods.Get_Type03_Item_Aura_Position_Z(ID) + (value.Z * 100f);
                }
                else
                {
                    pX = (value.X * 100f) - Methods.ReturnObjPositionX(ID);
                    pY = (value.Y * 100f) - Methods.ReturnObjPositionY(ID);
                    pZ = (value.Z * 100f) - Methods.ReturnObjPositionZ(ID);
                }

                Methods.Set_Type03_Item_Aura_Position_X(ID, pX);
                Methods.Set_Type03_Item_Aura_Position_Y(ID, pY);
                Methods.Set_Type03_Item_Aura_Position_Z(ID, pZ);
            }

            // TriggerZone
            if (subObj.HasAtLeastOneFlagFast(SelectedSubObjType.Z_ANY_TRIGGERZONE_PARTS))
            {
                var tzType = Lines[ID].Z__GetSpecialZoneCategory();
                var mtz = Lines[ID].Z__ReturnMoveTriggerZone();
                if (TriggerZoneManipulate.SetVector3ToMove(move, subObj, IsRelative, tzType, value, ref mtz))
                {
                    Lines[ID].Z__SetMoveMoveTriggerZone(mtz);
                }
            }
          
        }

        private OtkMatrix4 ReturnMatrix4ToGizmo(ushort ID, SubObjToEdit subObj)
        {
            if (subObj == SubObjToEdit.__SPECIAL_ITEM && GetSpecialType(ID) == SpecialType.T03_Items)
            {
                OtkVector3 pos = new OtkVector3(Methods.ReturnObjPositionX(ID) / 100f, Methods.ReturnObjPositionY(ID) / 100f, Methods.ReturnObjPositionZ(ID) / 100f);
                Utils.ToMoveCheckLimits(ref pos);
                return OtkMatrix4.CreateTranslation(pos);
            }
            else if (subObj == SubObjToEdit.__SPECIAL_AURA && GetSpecialType(ID) == SpecialType.T03_Items)
            {
                OtkVector3 pos = new OtkVector3(
                    (Methods.ReturnObjPositionX(ID) + Methods.Get_Type03_Item_Aura_Position_X(ID)) / 100f, 
                    (Methods.ReturnObjPositionY(ID) + Methods.Get_Type03_Item_Aura_Position_Y(ID)) / 100f, 
                    (Methods.ReturnObjPositionZ(ID) + Methods.Get_Type03_Item_Aura_Position_Z(ID)) / 100f);
                Utils.ToMoveCheckLimits(ref pos);
                return OtkMatrix4.CreateTranslation(pos);
            }
            else if (TriggerZoneManipulate.ReturnMatrix4ToGizmo(subObj, Lines[ID].Z__ReturnMoveTriggerZone(), out var mat4) && mat4.HasValue)
            {
                return mat4.Value;
            }

            return OtkMatrix4.Identity;
        }

        #endregion


        #region AdvancedProps // metodos das propriedades

        private int Adv_ReturnLineHasFillMe(ushort ID, Span<byte> fillMe)
        {
            return Lines[ID].Z__ReturnLineHasFillMe(fillMe);
        }

        private int Adv_ReturnLine_AnyOffset(ushort ID, int offsetStart, Span<byte> destinationToGet) 
        {
            return Lines[ID].Z__ReturnLine_AnyOffset(offsetStart, destinationToGet);
        }

        private void Adv_SetLine(ushort ID, ReadOnlySpan<byte> value) 
        {
            Adv_SetLine_AnyOffset(ID, 0, value);
        }

        private int Adv_SetLine_AnyOffset(ushort ID, int offsetStart, ReadOnlySpan<byte> value)
        {
            byte oldType = Adv_ReturnSpecialType(ID);
            byte OldIndex = Adv_ReturnSpecialIndex(ID);
            ushort oldsecondIndex = Adv_ReturnSecundIndex(ID);

            RefInteractionType oldRefInteractionType = GetRefInteractionType(ID);
            ushort oldRefInteractionIndex = Adv_ReturnRefInteractionIndex(ID);

            //
            var ret = Lines[ID].Z__SetLine_AnyOffset(offsetStart, value);
            //

            if (oldType == 0x03)
            {
                RemoveSecundIndexList(ID, oldsecondIndex);
            }
            if (Adv_ReturnSpecialType(ID) == 0x03)
            {
                AddNewSecundIndexList(ID, Adv_ReturnSecundIndex(ID));
            }

            UpdateFirstIndexList(ID, OldIndex, Adv_ReturnSpecialIndex(ID));

            //
            GetProj.MySpecial.Extras.RefInteractionTypeListRemove(oldRefInteractionType, oldRefInteractionIndex, GetSpecialFileFormat, ID);
            GetProj.MySpecial.Extras.RefInteractionTypeListAdd(GetRefInteractionType(ID), Adv_ReturnRefInteractionIndex(ID), GetSpecialFileFormat, ID);

            GetProj.MySpecial.Extras.UpdateExtraNodes(ID, GetSpecialType(ID), GetSpecialFileFormat);

            return ret;
        }

        public SpecialType GetSpecialType(ushort ID)
        {
            byte Type = Adv_ReturnSpecialType(ID);
            if (Type < 0x16)
            {
                return (SpecialType)Type;
            }
            return SpecialType.UnspecifiedType;
        }

        private byte Adv_ReturnSpecialType(ushort ID)
        {
            if (GetRe4Version == IsRe4Version4.PS4NS)
            {
                return Lines[ID].Value.Special_PS4NS.First_Fields.First_P2.Special_Type_ID;
            }
            else 
            {
                return Lines[ID].Value.Special_First_Fields.First_P2.Special_Type_ID;
            }
        }

        private void Adv_SetSpecialType(ushort ID, byte value)
        {
            byte oldType = Adv_ReturnSpecialType(ID);

            if (GetRe4Version == IsRe4Version4.PS4NS)
            {
                Lines[ID].Value.Special_PS4NS.First_Fields.First_P2.Special_Type_ID = value;
            }
            else 
            {
                Lines[ID].Value.Special_First_Fields.First_P2.Special_Type_ID = value;
            }

            if (oldType == 0x03)
            {
                RemoveSecundIndexList(ID, Adv_ReturnSecundIndex(ID));
            }
            if (value == 0x03)
            {
                AddNewSecundIndexList(ID, Adv_ReturnSecundIndex(ID));
            }

            GetProj.MySpecial.Extras.UpdateExtraNodes(ID, GetSpecialType(ID), GetSpecialFileFormat);
        }

        private byte Adv_ReturnSpecialIndex(ushort ID)
        {
            if (GetRe4Version == IsRe4Version4.PS4NS)
            {
                return Lines[ID].Value.Special_PS4NS.First_Fields.First_P2.Special_Index;
            }
            else
            {
                return Lines[ID].Value.Special_First_Fields.First_P2.Special_Index;
            }
        }

        private void Adv_SetSpecialIndex(ushort ID, byte value)
        {
            byte OldIndex = Adv_ReturnSpecialIndex(ID);

            if (GetRe4Version == IsRe4Version4.PS4NS)
            {
                Lines[ID].Value.Special_PS4NS.First_Fields.First_P2.Special_Index = value;
            }
            else
            {
                Lines[ID].Value.Special_First_Fields.First_P2.Special_Index = value;
            }

            UpdateFirstIndexList(ID, OldIndex, value);
        }


        private byte Adv_ReturnRefInteractionType(ushort ID)
        {
            if (GetRe4Version == IsRe4Version4.PS4NS)
            {
                return Lines[ID].Value.Special_PS4NS.First_Fields.First_P3.Ref_Interaction_Type;
            }
            else
            {
                return Lines[ID].Value.Special_First_Fields.First_P3.Ref_Interaction_Type;
            }
        }

        public RefInteractionType GetRefInteractionType(ushort ID)
        {
            byte refInteractionType = Adv_ReturnRefInteractionType(ID);
            if (refInteractionType <= 3)
            {
                return (RefInteractionType)refInteractionType;
            }
            return RefInteractionType.AnotherValue;
        }

        private void Adv_SetRefInteractionType(ushort ID, byte value)
        {
            RefInteractionType oldvalue = GetRefInteractionType(ID);

            if (GetRe4Version == IsRe4Version4.PS4NS)
            {
                Lines[ID].Value.Special_PS4NS.First_Fields.First_P3.Ref_Interaction_Type = value;
            }
            else
            {
                Lines[ID].Value.Special_First_Fields.First_P3.Ref_Interaction_Type = value;
            }

            RefInteractionType newvalue = GetRefInteractionType(ID);
            GetProj.MySpecial.Extras.UpdateRefInteractionTypeList(GetSpecialFileFormat, ID, oldvalue, newvalue, Adv_ReturnRefInteractionIndex(ID));
        }

        private byte Adv_ReturnRefInteractionIndex(ushort ID)
        {
            if (GetRe4Version == IsRe4Version4.PS4NS)
            {
                return Lines[ID].Value.Special_PS4NS.First_Fields.First_P3.Ref_Interaction_Index;
            }
            else
            {
                return Lines[ID].Value.Special_First_Fields.First_P3.Ref_Interaction_Index;
            }
        }

        private void Adv_SetRefInteractionIndex(ushort ID, byte value)
        {
            RefInteractionType refInteractionType = GetRefInteractionType(ID);
            ushort oldRefInteractionIndex = Adv_ReturnRefInteractionIndex(ID);

            if (GetRe4Version == IsRe4Version4.PS4NS)
            {
                Lines[ID].Value.Special_PS4NS.First_Fields.First_P3.Ref_Interaction_Index = value;
            }
            else
            {
                Lines[ID].Value.Special_First_Fields.First_P3.Ref_Interaction_Index = value;
            }

            GetProj.MySpecial.Extras.UpdateRefInteractionTypeList(GetSpecialFileFormat, ID, refInteractionType, oldRefInteractionIndex, value);
        }


        private ushort Adv_ReturnSecundIndex(ushort ID) // secundIndex / Type03items
        {
            if (GetRe4Version == IsRe4Version4.PS4NS)
            {
                return Lines[ID].Value.Special_PS4NS.Second_Types.Type03_Items.Type03_P2.Secund_Index.GetValue(GetEndianness);
            }
            else if (GetRe4Version == IsRe4Version4.V2007PS2)
            {
                return Lines[ID].Value.Special_PS2.Second_Types.Type03_Items.Type03_P2.Secund_Index.GetValue(GetEndianness);
            }
            else 
            {
                return Lines[ID].Value.Special_UHD.Second_Types.Type03_Items.Type03_P2.Secund_Index.GetValue(GetEndianness);
            }
        }

        private void Adv_SetSecundIndex(ushort ID, ushort value) // secundIndex / Type03items
        {
            ushort oldIndex = Adv_ReturnSecundIndex(ID);

            if (GetRe4Version == IsRe4Version4.PS4NS)
            {
                Lines[ID].Value.Special_PS4NS.Second_Types.Type03_Items.Type03_P2.Secund_Index.SetValue(value, GetEndianness);
            }
            else if (GetRe4Version == IsRe4Version4.V2007PS2)
            {
                Lines[ID].Value.Special_PS2.Second_Types.Type03_Items.Type03_P2.Secund_Index.SetValue(value, GetEndianness);
            }
            else
            {
                Lines[ID].Value.Special_UHD.Second_Types.Type03_Items.Type03_P2.Secund_Index.SetValue(value, GetEndianness);
            }

            UpdateSecundIndexList(ID, oldIndex, value);
        }

        #endregion


        #region MethodsForGL

        private float GetItemTriggerRadiusToRender(ushort ID)
        {
            return Methods.ReturnItemTriggerRadius(ID) / 100f;
        }

        private OtkVector3 GetItemPosition(ushort ID)
        {
            if (Globals.RenderItemPositionAtAssociatedObjectLocation)
            {
                RefInteractionType refInteractionType = GetRefInteractionType(ID);
                ushort refInteractionIndex = Adv_ReturnRefInteractionIndex(ID);
                bool islinked = (Methods.ReturnItemObjectFlagUnkQR(ID) & 0x01) == 0x00;

                if (islinked && refInteractionType == RefInteractionType.Enemy && SceneManager.MyESL.FileESL != null && SceneManager.MyESL.FileESL.Lines.ContainsKey(refInteractionIndex)) // associado a inimigo
                {
                    return SceneManager.MyESL.FileESL.MethodsForGL.GetPosition(refInteractionIndex);
                }
                else if (islinked && refInteractionType == RefInteractionType.EtcModel && GetProj.MyETS.FileETS != null && GetProj.MyETS.FileETS.ETS_ID_List.ContainsKey(refInteractionIndex)
                    && GetProj.MyETS.FileETS.ETS_ID_List[refInteractionIndex].Count >= 1 && GetProj.MyETS.FileETS.Lines.ContainsKey(GetProj.MyETS.FileETS.ETS_ID_List[refInteractionIndex][0])) // associado a EtcModel
                {
                    return GetProj.MyETS.FileETS.MethodsForGL.GetPosition(GetProj.MyETS.FileETS.ETS_ID_List[refInteractionIndex][0]);
                }
            }
            return new OtkVector3(Methods.ReturnObjPositionX(ID) / 100f, Methods.ReturnObjPositionY(ID) / 100f, Methods.ReturnObjPositionZ(ID) / 100f);
        }

        private OtkMatrix4 GetItemRotation(ushort ID)
        {
            float AngleX = Methods.ReturnItemAngleX(ID);
            float AngleY = Methods.ReturnItemAngleY(ID);
            float AngleZ = 0;

            if (!(GetRe4Version == IsRe4Version4.V2007PS2 && GetSpecialFileFormat == SpecialFileFormat.AEV))
            {
                AngleZ = Methods.ReturnItemAngleZ(ID);
            }

            if (AngleZ <= 0)  // se o valor for 0 ou menor (negativo) não rotaciona
            {
                return OtkMatrix4.Identity;
            }

            OtkMatrix4 X = OtkMatrix4.CreateRotationX(AngleX);
            OtkMatrix4 Y = OtkMatrix4.CreateRotationY(AngleY);

            return X * Y;
        }

        private OtkVector3 GetAuraPos(ushort ID)
        {
            OtkVector3 itemPos = GetItemPosition(ID);
            float auraX = Methods.Get_Type03_Item_Aura_Position_X(ID) / 100f;
            float auraY = Methods.Get_Type03_Item_Aura_Position_Y(ID) / 100f;
            float auraZ = Methods.Get_Type03_Item_Aura_Position_Z(ID) / 100f;

            return new OtkVector3(itemPos.X + auraX, itemPos.Y + auraY, itemPos.Z + auraZ);
        }
        #endregion

        #region TriggerZone MethodsForGL

        private TriggerZoneCategory GetSpecialZoneCategory(ushort ID)
        {
            return Lines[ID].Z__GetSpecialZoneCategory();
        }

        private OtkMatrix4 GetTriggerZoneOtkMatrix4(ushort ID)
        {
            return Lines[ID].Z__GetTriggerZoneOtkMatrix4();
        }

        #endregion

        #region ExtraMethodsForGL

        private OtkVector3 GetFirstPosition(ushort ID)
        {
            return new OtkVector3(Methods.ReturnObjPositionX(ID) / 100f, Methods.ReturnObjPositionY(ID) / 100f, Methods.ReturnObjPositionZ(ID) / 100f);
        }

        private OtkMatrix4 GetWarpRotation(ushort ID)
        {
            return OtkMatrix4.CreateRotationY(Methods.ReturnDestinationFacingAngle(ID));
        }

        private OtkMatrix4 GetLocationAndLadderRotation(ushort ID)
        {
            return OtkMatrix4.CreateRotationY(Methods.ReturnLocationAndLadderFacingAngle(ID));
        }


        private OtkVector3 GetAshleyPoint(ushort ID)
        {
            return new OtkVector3(Methods.ReturnAshleyHidingPointX(ID) / 100f, Methods.ReturnAshleyHidingPointY(ID) / 100f, Methods.ReturnAshleyHidingPointZ(ID) / 100f);
        }

        private OtkMatrix4 GetAshleyHidingZoneCornerOtkMatrix4(ushort ID)
        {
            float Y = Methods.ReturnAshleyHidingPointY(ID) / 100f;
            return new OtkMatrix4(
                Methods.ReturnAshleyHidingZoneCorner0_X(ID) / 100f, Y, Methods.ReturnAshleyHidingZoneCorner0_Z(ID) / 100f, 0f,
                Methods.ReturnAshleyHidingZoneCorner1_X(ID) / 100f, Y, Methods.ReturnAshleyHidingZoneCorner1_Z(ID) / 100f, 0f,
                Methods.ReturnAshleyHidingZoneCorner2_X(ID) / 100f, Y, Methods.ReturnAshleyHidingZoneCorner2_Z(ID) / 100f, 0f,
                Methods.ReturnAshleyHidingZoneCorner3_X(ID) / 100f, Y, Methods.ReturnAshleyHidingZoneCorner3_Z(ID) / 100f, 0f
                );
        }

        private OtkVector3 GetGrappleGunEndPosition(ushort ID)
        {
            OtkVector3 v = Methods.ReturnGrappleGunEndPointXYZ(ID);
            return new OtkVector3(v.X / 100f, v.Y / 100f, v.Z / 100f);
        }


        private OtkVector3 GetGrappleGunThirdPosition(ushort ID)
        {
            OtkVector3 v = Methods.ReturnGrappleGunThirdPointXYZ(ID);
            return new OtkVector3(v.X / 100f, v.Y / 100f, v.Z / 100f);
        }

        private OtkMatrix4 GetGrappleGunFacingAngleRotation(ushort ID)
        {
            return OtkMatrix4.CreateRotationY(Methods.ReturnGrappleGunFacingAngle(ID));
        }

        #endregion


        #region index Manager

        //FirtIndexList
        //SecundIndexList

        public void SetStartIdexContent()
        {
            FirstIndexList.Clear();
            SecundIndexList.Clear();

            ushort[] Keys = Lines.Keys.ToArray();
            for (int i = 0; i < Keys.Length; i++)
            {
                ushort ID = Keys[i];
                byte index = Adv_ReturnSpecialIndex(ID);

                if (FirstIndexList.ContainsKey(index))
                {
                    FirstIndexList[index].Add(ID);
                }
                else
                {
                    List<ushort> internalLines = new List<ushort>();
                    internalLines.Add(ID);
                    FirstIndexList.Add(index, internalLines);
                }

                var specialType = GetSpecialType(ID);
                if (specialType == SpecialType.T03_Items)
                {
                    ushort secondIndex = Adv_ReturnSpecialIndex(ID);

                    if (SecundIndexList.ContainsKey(secondIndex))
                    {
                        SecundIndexList[secondIndex].Add(ID);
                    }
                    else
                    {
                        List<ushort> internalLines = new List<ushort>();
                        internalLines.Add(ID);
                        SecundIndexList.Add(secondIndex, internalLines);
                    }

                }

            }

        }

        private void UpdateFirstIndexList(ushort LineID, byte OldIndex, byte NewIndex)
        {
            if (FirstIndexList.ContainsKey(OldIndex) && FirstIndexList[OldIndex].Contains(LineID))
            {
                FirstIndexList[OldIndex].Remove(LineID);
                if (FirstIndexList[OldIndex].Count == 0)
                {
                    FirstIndexList.Remove(OldIndex);
                }
            }
            if (!FirstIndexList.ContainsKey(NewIndex))
            {
                var List = new List<ushort>();
                List.Add(LineID);
                FirstIndexList.Add(NewIndex, List);
            }
            else
            {
                FirstIndexList[NewIndex].Add(LineID);
            }
        }

        private void UpdateSecundIndexList(ushort LineID, ushort OldIndex, ushort NewIndex)
        {
            if (SecundIndexList.ContainsKey(OldIndex) && SecundIndexList[OldIndex].Contains(LineID))
            {
                SecundIndexList[OldIndex].Remove(LineID);
                if (SecundIndexList[OldIndex].Count == 0)
                {
                    SecundIndexList.Remove(OldIndex);
                }
            }
            if (!SecundIndexList.ContainsKey(NewIndex))
            {
                var List = new List<ushort>();
                List.Add(LineID);
                SecundIndexList.Add(NewIndex, List);
            }
            else
            {
                SecundIndexList[NewIndex].Add(LineID);
            }

        }

        private void RemoveFirstIndexList(ushort LineID, byte OldIndex)
        {
            if (FirstIndexList.ContainsKey(OldIndex) && FirstIndexList[OldIndex].Contains(LineID))
            {
                FirstIndexList[OldIndex].Remove(LineID);
                if (FirstIndexList[OldIndex].Count == 0)
                {
                    FirstIndexList.Remove(OldIndex);
                }
            }

        }

        private void RemoveSecundIndexList(ushort LineID, ushort OldIndex)
        {
            if (SecundIndexList.ContainsKey(OldIndex) && SecundIndexList[OldIndex].Contains(LineID))
            {
                SecundIndexList[OldIndex].Remove(LineID);
                if (SecundIndexList[OldIndex].Count == 0)
                {
                    SecundIndexList.Remove(OldIndex);
                }
            }

        }

        private void AddNewFirstIndexList(ushort LineID, byte NewIndex)
        {
            if (!FirstIndexList.ContainsKey(NewIndex))
            {
                var List = new List<ushort>();
                List.Add(LineID);
                FirstIndexList.Add(NewIndex, List);
            }
            else
            {
                FirstIndexList[NewIndex].Add(LineID);
            }

        }

        private void AddNewSecundIndexList(ushort LineID, ushort NewIndex)
        {
            if (!SecundIndexList.ContainsKey(NewIndex))
            {
                var List = new List<ushort>();
                List.Add(LineID);
                SecundIndexList.Add(NewIndex, List);
            }
            else
            {
                SecundIndexList[NewIndex].Add(LineID);
            }

        }

        #endregion 

 
        public IsDataContent GetPropDataSource(ushort LineID, bool IsExtra = false, ushort ExtraLineID = ushort.MaxValue)
        {
            Action<Utf8ToWrite> nodeName = (Utf8ToWrite text) => DefineNodeText(LineID, text);
            if (IsExtra) { nodeName = (Utf8ToWrite text) => GetProj.MySpecial.Extras.DisplayMethods.DefineNodeText(ExtraLineID, text); }

            Func<bool> ifEnableSnakeInBoxAddon = () => false;
            if (IsExtra == false)
            {
                ifEnableSnakeInBoxAddon = () => {
                    if (GetEndianness == Endianness.BigEndian 
                     || GetSpecialType(LineID) != SpecialType.T03_Items 
                     || Methods.ReturnItemNumber(LineID) != 0x1000 
                     || Globals.EnableCustomSnakeInBoxAddon == CustomSnakeInBoxAddon.OFF)
                    {
                        return false;
                    }
                    return true;
                };
            }

            My_Special_DataContent content = new My_Special_DataContent(nodeName, Lines[LineID], GetProj.MySpecial.Extras, AdvancedProps, IsExtra, ifEnableSnakeInBoxAddon);
            return content;
        }
    }


    public sealed unsafe class My_Special_LineEntry : Box<My_Special_LineStruct>, IZ__Line
    {
        public ushort InternalLineID { get; }
        public IsRe4Version4 GetRe4Version4 { get; }
        public SpecialFileFormat GetSpecialFileFormat { get; }
        public Endianness GetEndianness { get; }

        public unsafe My_Special_LineEntry(
            ushort InternalLineID, 
            Endianness Endianness, 
            SpecialFileFormat SpecialFileFormat, 
            IsRe4Version4 Re4Version,
           ReadOnlySpan<byte> init) 
        {
            this.InternalLineID = InternalLineID;
            GetRe4Version4 = Re4Version;
            GetSpecialFileFormat = SpecialFileFormat;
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
            if (GetRe4Version4 == IsRe4Version4.PS4NS && GetSpecialFileFormat == SpecialFileFormat.AEV)
            {
                return ZFileConsts.LineArrayLength_SPECIAL_AEV_PS4NS;
            }
            else if (GetRe4Version4 == IsRe4Version4.PS4NS && GetSpecialFileFormat == SpecialFileFormat.ITA)
            {
                return ZFileConsts.LineArrayLength_SPECIAL_ITA_PS4NS;
            }
            else if (GetRe4Version4 == IsRe4Version4.V2007PS2 && GetSpecialFileFormat == SpecialFileFormat.ITA)
            {
                return ZFileConsts.LineArrayLength_SPECIAL_ITA_2007PS2;
            }
            else if (GetRe4Version4 == IsRe4Version4.V2007PS2 && GetSpecialFileFormat == SpecialFileFormat.AEV)
            {
                return ZFileConsts.LineArrayLength_SPECIAL_AEV_2007PS2;
            }
            else
            {
                return ZFileConsts.LineArrayLength_SPECIAL_UHD_ALL;
            }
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


        //aqui obtem os valores pro GL
        //e os valores pra mover as positions.

        #region MethodsForGL / MoveMethods
        public unsafe OtkMatrix4 Z__GetTriggerZoneOtkMatrix4()
        {
            if (GetRe4Version4 == IsRe4Version4.PS4NS)
            {
                fixed (TriggerZoneStruct* ptr = &Value.Special_PS4NS.First_Fields.TriggerZone)
                {
                    return TriggerZoneManipulate.GetTriggerZoneMatrix4(ptr, GetEndianness);
                }
            }
            else
            {
                fixed (TriggerZoneStruct* ptr = &Value.Special_First_Fields.TriggerZone)
                {
                    return TriggerZoneManipulate.GetTriggerZoneMatrix4(ptr, GetEndianness);
                }
            }
        }

        public unsafe TriggerZoneCategory Z__GetSpecialZoneCategory()
        {
            if (GetRe4Version4 == IsRe4Version4.PS4NS)
            {
                fixed (TriggerZoneStruct* ptr = &Value.Special_PS4NS.First_Fields.TriggerZone)
                {
                    return TriggerZoneManipulate.GetSpecialZoneCategory(ptr);
                }
            }
            else
            {
                fixed (TriggerZoneStruct* ptr = &Value.Special_First_Fields.TriggerZone)
                {
                    return TriggerZoneManipulate.GetSpecialZoneCategory(ptr);
                }
            }
        }

        public unsafe OtkVector3 Z__GetTriggerZonePos_ToCamera(SubObjType SubObj)
        {
            if (GetRe4Version4 == IsRe4Version4.PS4NS)
            {
                fixed (TriggerZoneStruct* ptr = &Value.Special_PS4NS.First_Fields.TriggerZone)
                {
                    return TriggerZoneManipulate.GetTriggerZonePos_ToCamera(ptr, GetEndianness, SubObj);
                }
            }
            else
            {
                fixed (TriggerZoneStruct* ptr = &Value.Special_First_Fields.TriggerZone)
                {
                    return TriggerZoneManipulate.GetTriggerZonePos_ToCamera(ptr, GetEndianness, SubObj);
                }
            }
        }

        public unsafe MoveTriggerZone Z__ReturnMoveTriggerZone()
        {
            if (GetRe4Version4 == IsRe4Version4.PS4NS)
            {
                fixed (TriggerZoneStruct* ptr = &Value.Special_PS4NS.First_Fields.TriggerZone)
                {
                    return TriggerZoneManipulate.ReturnMoveTriggerZone(ptr, GetEndianness);
                }
            }
            else
            {
                fixed (TriggerZoneStruct* ptr = &Value.Special_First_Fields.TriggerZone)
                {
                    return TriggerZoneManipulate.ReturnMoveTriggerZone(ptr, GetEndianness);
                }
            }
        }

        public unsafe void Z__SetMoveMoveTriggerZone(MoveTriggerZone mtz) 
        {
            if (GetRe4Version4 == IsRe4Version4.PS4NS)
            {
                fixed (TriggerZoneStruct* ptr = &Value.Special_PS4NS.First_Fields.TriggerZone)
                {
                    TriggerZoneManipulate.SetMoveMoveTriggerZone(mtz, ptr, GetEndianness);
                }
            }
            else
            {
                fixed (TriggerZoneStruct* ptr = &Value.Special_First_Fields.TriggerZone)
                {
                    TriggerZoneManipulate.SetMoveMoveTriggerZone(mtz, ptr, GetEndianness);
                }
            }
        }

        #endregion

    }

    public class AdvancedProps_Special : Abstract_AdvancedProps
    {
        public Func<ushort, byte> Adv_ReturnSpecialType;
        public Action<ushort, byte> Adv_SetSpecialType;
        public Func<ushort, byte> Adv_ReturnSpecialIndex;
        public Action<ushort, byte> Adv_SetSpecialIndex;
        public Func<ushort, byte> Adv_ReturnRefInteractionType;
        public Action<ushort, byte> Adv_SetRefInteractionType;
        public Func<ushort, byte> Adv_ReturnRefInteractionIndex;
        public Action<ushort, byte> Adv_SetRefInteractionIndex;
        public Func<ushort, ushort> Adv_ReturnSecundIndex;
        public Action<ushort, ushort> Adv_SetSecundIndex;

        public Func<ushort, SpecialType> Adv_GetSpecialType;
        public Func<ushort, RefInteractionType> Adv_GetRefInteractionType;
    }


    public sealed unsafe class SpecialMethods(ZFile_Special_Archive SpecialGroup)
    {
        private readonly ZFile_Special_Archive SpecialGroup = SpecialGroup;

        #region variaveis principais

        public SpecialType GetSpecialType(ushort ID)
        {
            return SpecialGroup.GetSpecialType(ID);
        }

        public RefInteractionType GetRefInteractionType(ushort ID)
        {
            return SpecialGroup.GetRefInteractionType(ID);
        }

        public byte ReturnSpecialType(ushort ID)
        {
            if (SpecialGroup.GetRe4Version == IsRe4Version4.PS4NS)
            {
                return SpecialGroup.Lines[ID].Value.Special_PS4NS.First_Fields.First_P2.Special_Type_ID;
            }
            else
            {
                return SpecialGroup.Lines[ID].Value.Special_First_Fields.First_P2.Special_Type_ID;
            }
        }

        public byte ReturnSpecialIndex(ushort ID)
        {
            if (SpecialGroup.GetRe4Version == IsRe4Version4.PS4NS)
            {
                return SpecialGroup.Lines[ID].Value.Special_PS4NS.First_Fields.First_P2.Special_Index;
            }
            else
            {
                return SpecialGroup.Lines[ID].Value.Special_First_Fields.First_P2.Special_Index;
            }
        }

        public byte ReturnRefInteractionIndex(ushort ID)
        {
            if (SpecialGroup.GetRe4Version == IsRe4Version4.PS4NS)
            {
                return SpecialGroup.Lines[ID].Value.Special_PS4NS.First_Fields.First_P3.Ref_Interaction_Index;
            }
            else
            {
                return SpecialGroup.Lines[ID].Value.Special_First_Fields.First_P3.Ref_Interaction_Index;
            }
        }

        #endregion

        // special type 0x03 e classic ITA Propertys
        #region Itens Type 0x3 // Floats

        //float

        public float ReturnObjPositionX(ushort ID)
        {
            if (SpecialGroup.GetRe4Version == IsRe4Version4.PS4NS)
            {
                return SpecialGroup.Lines[ID].Value.Special_PS4NS.Second_Types.MultiType_Position.ObjectPosition.Object_Position_X.GetFloat(SpecialGroup.GetEndianness);
            }
            else if (SpecialGroup.GetRe4Version == IsRe4Version4.V2007PS2)
            {
                return SpecialGroup.Lines[ID].Value.Special_PS2.Second_Types.MultiType_Position.ObjectPosition.Object_Position_X.GetFloat(SpecialGroup.GetEndianness);
            }
            else 
            {
                return SpecialGroup.Lines[ID].Value.Special_UHD.Second_Types.MultiType_Position.ObjectPosition.Object_Position_X.GetFloat(SpecialGroup.GetEndianness);
            }
        }

        public float ReturnObjPositionY(ushort ID)
        {
            if (SpecialGroup.GetRe4Version == IsRe4Version4.PS4NS)
            {
                return SpecialGroup.Lines[ID].Value.Special_PS4NS.Second_Types.MultiType_Position.ObjectPosition.Object_Position_Y.GetFloat(SpecialGroup.GetEndianness);
            }
            else if (SpecialGroup.GetRe4Version == IsRe4Version4.V2007PS2)
            {
                return SpecialGroup.Lines[ID].Value.Special_PS2.Second_Types.MultiType_Position.ObjectPosition.Object_Position_Y.GetFloat(SpecialGroup.GetEndianness);
            }
            else
            {
                return SpecialGroup.Lines[ID].Value.Special_UHD.Second_Types.MultiType_Position.ObjectPosition.Object_Position_Y.GetFloat(SpecialGroup.GetEndianness);
            }
        }

        public float ReturnObjPositionZ(ushort ID)
        {
            if (SpecialGroup.GetRe4Version == IsRe4Version4.PS4NS)
            {
                return SpecialGroup.Lines[ID].Value.Special_PS4NS.Second_Types.MultiType_Position.ObjectPosition.Object_Position_Z.GetFloat(SpecialGroup.GetEndianness);
            }
            else if (SpecialGroup.GetRe4Version == IsRe4Version4.V2007PS2)
            {
                return SpecialGroup.Lines[ID].Value.Special_PS2.Second_Types.MultiType_Position.ObjectPosition.Object_Position_Z.GetFloat(SpecialGroup.GetEndianness);
            }
            else
            {
                return SpecialGroup.Lines[ID].Value.Special_UHD.Second_Types.MultiType_Position.ObjectPosition.Object_Position_Z.GetFloat(SpecialGroup.GetEndianness);
            }
        }

        public float ReturnItemTriggerRadius(ushort ID)
        {
            if (SpecialGroup.GetRe4Version == IsRe4Version4.PS4NS)
            {
                return SpecialGroup.Lines[ID].Value.Special_PS4NS.Second_Types.Type03_Items.Type03_P2.Item_Trigger_Radius.GetFloat(SpecialGroup.GetEndianness);
            }
            else if (SpecialGroup.GetRe4Version == IsRe4Version4.V2007PS2)
            {
                return SpecialGroup.Lines[ID].Value.Special_PS2.Second_Types.Type03_Items.Type03_P2.Item_Trigger_Radius.GetFloat(SpecialGroup.GetEndianness);
            }
            else
            {
                return SpecialGroup.Lines[ID].Value.Special_UHD.Second_Types.Type03_Items.Type03_P2.Item_Trigger_Radius.GetFloat(SpecialGroup.GetEndianness);
            }
        }

        public float ReturnItemAngleX(ushort ID)
        {
            if (SpecialGroup.GetRe4Version == IsRe4Version4.PS4NS)
            {
                return SpecialGroup.Lines[ID].Value.Special_PS4NS.Second_Types.Type03_Items.Type03_P2.Item_Rotation_Angle_X.GetFloat(SpecialGroup.GetEndianness);
            }
            else if (SpecialGroup.GetRe4Version == IsRe4Version4.V2007PS2)
            {
                return SpecialGroup.Lines[ID].Value.Special_PS2.Second_Types.Type03_Items.Type03_P2.Item_Rotation_Angle_X.GetFloat(SpecialGroup.GetEndianness);
            }
            else
            {
                return SpecialGroup.Lines[ID].Value.Special_UHD.Second_Types.Type03_Items.Type03_P2.Item_Rotation_Angle_X.GetFloat(SpecialGroup.GetEndianness);
            }
        }

        public float ReturnItemAngleY(ushort ID)
        {
            if (SpecialGroup.GetRe4Version == IsRe4Version4.PS4NS)
            {
                return SpecialGroup.Lines[ID].Value.Special_PS4NS.Second_Types.Type03_Items.Type03_P2.Item_Rotation_Angle_Y.GetFloat(SpecialGroup.GetEndianness);
            }
            else if (SpecialGroup.GetRe4Version == IsRe4Version4.V2007PS2)
            {
                return SpecialGroup.Lines[ID].Value.Special_PS2.Second_Types.Type03_Items.Type03_P2.Item_Rotation_Angle_Y.GetFloat(SpecialGroup.GetEndianness);
            }
            else
            {
                return SpecialGroup.Lines[ID].Value.Special_UHD.Second_Types.Type03_Items.Type03_P2.Item_Rotation_Angle_Y.GetFloat(SpecialGroup.GetEndianness);
            }
        }

        public float ReturnItemAngleZ(ushort ID)
        {
            if (SpecialGroup.GetRe4Version == IsRe4Version4.PS4NS)
            {
                return SpecialGroup.Lines[ID].Value.Special_PS4NS.Second_Types.Type03_Items.Type03_P2.Item_OpenAngleDegrees_Z.GetFloat(SpecialGroup.GetEndianness);
            }
            else if (SpecialGroup.GetRe4Version == IsRe4Version4.V2007PS2)
            {
                return SpecialGroup.Lines[ID].Value.Special_PS2.Second_Types.Type03_Items.Type03_P2.Item_OpenAngleDegrees_Z.GetFloat(SpecialGroup.GetEndianness);
            }
            else
            {
                return SpecialGroup.Lines[ID].Value.Special_UHD.Second_Types.Type03_Items.Type03_P2.Item_OpenAngleDegrees_Z.GetFloat(SpecialGroup.GetEndianness);
            }
        }

        public void SetObjPositionX(ushort ID, float value)
        {
            if (SpecialGroup.GetRe4Version == IsRe4Version4.PS4NS)
            {
                SpecialGroup.Lines[ID].Value.Special_PS4NS.Second_Types.MultiType_Position.ObjectPosition.Object_Position_X.SetFloat(value, SpecialGroup.GetEndianness);
            }
            else if (SpecialGroup.GetRe4Version == IsRe4Version4.V2007PS2)
            {
                SpecialGroup.Lines[ID].Value.Special_PS2.Second_Types.MultiType_Position.ObjectPosition.Object_Position_X.SetFloat(value, SpecialGroup.GetEndianness);
            }
            else
            {
                SpecialGroup.Lines[ID].Value.Special_UHD.Second_Types.MultiType_Position.ObjectPosition.Object_Position_X.SetFloat(value, SpecialGroup.GetEndianness);
            }
        }

        public void SetObjPositionY(ushort ID, float value)
        {
            if (SpecialGroup.GetRe4Version == IsRe4Version4.PS4NS)
            {
                SpecialGroup.Lines[ID].Value.Special_PS4NS.Second_Types.MultiType_Position.ObjectPosition.Object_Position_Y.SetFloat(value, SpecialGroup.GetEndianness);
            }
            else if (SpecialGroup.GetRe4Version == IsRe4Version4.V2007PS2)
            {
                SpecialGroup.Lines[ID].Value.Special_PS2.Second_Types.MultiType_Position.ObjectPosition.Object_Position_Y.SetFloat(value, SpecialGroup.GetEndianness);
            }
            else
            {
                SpecialGroup.Lines[ID].Value.Special_UHD.Second_Types.MultiType_Position.ObjectPosition.Object_Position_Y.SetFloat(value, SpecialGroup.GetEndianness);
            }
        }

        public void SetObjPositionZ(ushort ID, float value)
        {
            if (SpecialGroup.GetRe4Version == IsRe4Version4.PS4NS)
            {
                SpecialGroup.Lines[ID].Value.Special_PS4NS.Second_Types.MultiType_Position.ObjectPosition.Object_Position_Z.SetFloat(value, SpecialGroup.GetEndianness);
            }
            else if (SpecialGroup.GetRe4Version == IsRe4Version4.V2007PS2)
            {
                SpecialGroup.Lines[ID].Value.Special_PS2.Second_Types.MultiType_Position.ObjectPosition.Object_Position_Z.SetFloat(value, SpecialGroup.GetEndianness);
            }
            else
            {
                SpecialGroup.Lines[ID].Value.Special_UHD.Second_Types.MultiType_Position.ObjectPosition.Object_Position_Z.SetFloat(value, SpecialGroup.GetEndianness);
            }
        }

        public void SetItemTriggerRadius(ushort ID, float value)
        {
            if (SpecialGroup.GetRe4Version == IsRe4Version4.PS4NS)
            {
                SpecialGroup.Lines[ID].Value.Special_PS4NS.Second_Types.Type03_Items.Type03_P2.Item_Trigger_Radius.SetFloat(value, SpecialGroup.GetEndianness);
            }
            else if (SpecialGroup.GetRe4Version == IsRe4Version4.V2007PS2)
            {
                SpecialGroup.Lines[ID].Value.Special_PS2.Second_Types.Type03_Items.Type03_P2.Item_Trigger_Radius.SetFloat(value, SpecialGroup.GetEndianness);
            }
            else
            {
                SpecialGroup.Lines[ID].Value.Special_UHD.Second_Types.Type03_Items.Type03_P2.Item_Trigger_Radius.SetFloat(value, SpecialGroup.GetEndianness);
            }
        }

        public void SetItemAngleX(ushort ID, float value)
        {
            if (SpecialGroup.GetRe4Version == IsRe4Version4.PS4NS)
            {
                SpecialGroup.Lines[ID].Value.Special_PS4NS.Second_Types.Type03_Items.Type03_P2.Item_Rotation_Angle_X.SetFloat(value, SpecialGroup.GetEndianness);
            }
            else if (SpecialGroup.GetRe4Version == IsRe4Version4.V2007PS2)
            {
                SpecialGroup.Lines[ID].Value.Special_PS2.Second_Types.Type03_Items.Type03_P2.Item_Rotation_Angle_X.SetFloat(value, SpecialGroup.GetEndianness);
            }
            else
            {
                SpecialGroup.Lines[ID].Value.Special_UHD.Second_Types.Type03_Items.Type03_P2.Item_Rotation_Angle_X.SetFloat(value, SpecialGroup.GetEndianness);
            }
        }

        public void SetItemAngleY(ushort ID, float value)
        {
            if (SpecialGroup.GetRe4Version == IsRe4Version4.PS4NS)
            {
                SpecialGroup.Lines[ID].Value.Special_PS4NS.Second_Types.Type03_Items.Type03_P2.Item_Rotation_Angle_Y.SetFloat(value, SpecialGroup.GetEndianness);
            }
            else if (SpecialGroup.GetRe4Version == IsRe4Version4.V2007PS2)
            {
                SpecialGroup.Lines[ID].Value.Special_PS2.Second_Types.Type03_Items.Type03_P2.Item_Rotation_Angle_Y.SetFloat(value, SpecialGroup.GetEndianness);
            }
            else
            {
                SpecialGroup.Lines[ID].Value.Special_UHD.Second_Types.Type03_Items.Type03_P2.Item_Rotation_Angle_Y.SetFloat(value, SpecialGroup.GetEndianness);
            }
        }

        public void SetItemAngleZ(ushort ID, float value)
        {
            if (SpecialGroup.GetRe4Version == IsRe4Version4.PS4NS)
            {
                SpecialGroup.Lines[ID].Value.Special_PS4NS.Second_Types.Type03_Items.Type03_P2.Item_OpenAngleDegrees_Z.SetFloat(value, SpecialGroup.GetEndianness);
            }
            else if (SpecialGroup.GetRe4Version == IsRe4Version4.V2007PS2)
            {
                SpecialGroup.Lines[ID].Value.Special_PS2.Second_Types.Type03_Items.Type03_P2.Item_OpenAngleDegrees_Z.SetFloat(value, SpecialGroup.GetEndianness);
            }
            else
            {
                SpecialGroup.Lines[ID].Value.Special_UHD.Second_Types.Type03_Items.Type03_P2.Item_OpenAngleDegrees_Z.SetFloat(value, SpecialGroup.GetEndianness);
            }
        }

        public float Get_Type03_Item_Aura_Position_X(ushort ID) 
        {
            if (SpecialGroup.GetRe4Version == IsRe4Version4.PS4NS)
            {
                return SpecialGroup.Lines[ID].Value.Special_PS4NS.Second_Types.Type03_Items.Aura_Position.Aura_Position_X.GetFloat(SpecialGroup.GetEndianness);
            }
            else if (SpecialGroup.GetRe4Version == IsRe4Version4.V2007PS2)
            {
                return SpecialGroup.Lines[ID].Value.Special_PS2.Second_Types.Type03_Items.Aura_Position.Aura_Position_X.GetFloat(SpecialGroup.GetEndianness);
            }
            else
            {
                return SpecialGroup.Lines[ID].Value.Special_UHD.Second_Types.Type03_Items.Aura_Position.Aura_Position_X.GetFloat(SpecialGroup.GetEndianness);
            }
        }

        public float Get_Type03_Item_Aura_Position_Y(ushort ID)
        {
            if (SpecialGroup.GetRe4Version == IsRe4Version4.PS4NS)
            {
                return SpecialGroup.Lines[ID].Value.Special_PS4NS.Second_Types.Type03_Items.Aura_Position.Aura_Position_Y.GetFloat(SpecialGroup.GetEndianness);
            }
            else if (SpecialGroup.GetRe4Version == IsRe4Version4.V2007PS2)
            {
                return SpecialGroup.Lines[ID].Value.Special_PS2.Second_Types.Type03_Items.Aura_Position.Aura_Position_Y.GetFloat(SpecialGroup.GetEndianness);
            }
            else
            {
                return SpecialGroup.Lines[ID].Value.Special_UHD.Second_Types.Type03_Items.Aura_Position.Aura_Position_Y.GetFloat(SpecialGroup.GetEndianness);
            }
        }

        public float Get_Type03_Item_Aura_Position_Z(ushort ID)
        {
            if (SpecialGroup.GetRe4Version == IsRe4Version4.PS4NS)
            {
                return SpecialGroup.Lines[ID].Value.Special_PS4NS.Second_Types.Type03_Items.Aura_Position.Aura_Position_Z.GetFloat(SpecialGroup.GetEndianness);
            }
            else if (SpecialGroup.GetRe4Version == IsRe4Version4.V2007PS2)
            {
                return SpecialGroup.Lines[ID].Value.Special_PS2.Second_Types.Type03_Items.Aura_Position.Aura_Position_Z.GetFloat(SpecialGroup.GetEndianness);
            }
            else
            {
                return SpecialGroup.Lines[ID].Value.Special_UHD.Second_Types.Type03_Items.Aura_Position.Aura_Position_Z.GetFloat(SpecialGroup.GetEndianness);
            }
        }

        public void Set_Type03_Item_Aura_Position_X(ushort ID, float value)
        {
            if (SpecialGroup.GetRe4Version == IsRe4Version4.PS4NS)
            {
                SpecialGroup.Lines[ID].Value.Special_PS4NS.Second_Types.Type03_Items.Aura_Position.Aura_Position_X.SetFloat(value, SpecialGroup.GetEndianness);
            }
            else if (SpecialGroup.GetRe4Version == IsRe4Version4.V2007PS2)
            {
                SpecialGroup.Lines[ID].Value.Special_PS2.Second_Types.Type03_Items.Aura_Position.Aura_Position_X.SetFloat(value, SpecialGroup.GetEndianness);
            }
            else
            {
                SpecialGroup.Lines[ID].Value.Special_UHD.Second_Types.Type03_Items.Aura_Position.Aura_Position_X.SetFloat(value, SpecialGroup.GetEndianness);
            }
        }

        public void Set_Type03_Item_Aura_Position_Y(ushort ID, float value)
        {
            if (SpecialGroup.GetRe4Version == IsRe4Version4.PS4NS)
            {
                SpecialGroup.Lines[ID].Value.Special_PS4NS.Second_Types.Type03_Items.Aura_Position.Aura_Position_Y.SetFloat(value, SpecialGroup.GetEndianness);
            }
            else if (SpecialGroup.GetRe4Version == IsRe4Version4.V2007PS2)
            {
                SpecialGroup.Lines[ID].Value.Special_PS2.Second_Types.Type03_Items.Aura_Position.Aura_Position_Y.SetFloat(value, SpecialGroup.GetEndianness);
            }
            else
            {
                SpecialGroup.Lines[ID].Value.Special_UHD.Second_Types.Type03_Items.Aura_Position.Aura_Position_Y.SetFloat(value, SpecialGroup.GetEndianness);
            }
        }

        public void Set_Type03_Item_Aura_Position_Z(ushort ID, float value)
        {
            if (SpecialGroup.GetRe4Version == IsRe4Version4.PS4NS)
            {
                SpecialGroup.Lines[ID].Value.Special_PS4NS.Second_Types.Type03_Items.Aura_Position.Aura_Position_Z.SetFloat(value, SpecialGroup.GetEndianness);
            }
            else if (SpecialGroup.GetRe4Version == IsRe4Version4.V2007PS2)
            {
                SpecialGroup.Lines[ID].Value.Special_PS2.Second_Types.Type03_Items.Aura_Position.Aura_Position_Z.SetFloat(value, SpecialGroup.GetEndianness);
            }
            else
            {
                SpecialGroup.Lines[ID].Value.Special_UHD.Second_Types.Type03_Items.Aura_Position.Aura_Position_Z.SetFloat(value, SpecialGroup.GetEndianness);
            }
        }

        #endregion


        #region itens Type 0x3 outros

        public ushort ReturnItemNumber(ushort ID)
        {
            if (SpecialGroup.GetRe4Version == IsRe4Version4.PS4NS)
            {
                return SpecialGroup.Lines[ID].Value.Special_PS4NS.Second_Types.Type03_Items.Type03_P2.Item_Number.GetValue(SpecialGroup.GetEndianness);
            }
            else if (SpecialGroup.GetRe4Version == IsRe4Version4.V2007PS2)
            {
                return SpecialGroup.Lines[ID].Value.Special_PS2.Second_Types.Type03_Items.Type03_P2.Item_Number.GetValue(SpecialGroup.GetEndianness);
            }
            else
            {
                return SpecialGroup.Lines[ID].Value.Special_UHD.Second_Types.Type03_Items.Type03_P2.Item_Number.GetValue(SpecialGroup.GetEndianness);
            }
        }

        public ushort ReturnItemAmount(ushort ID)
        {
            if (SpecialGroup.GetRe4Version == IsRe4Version4.PS4NS)
            {
                return SpecialGroup.Lines[ID].Value.Special_PS4NS.Second_Types.Type03_Items.Type03_P2.Item_Amount.GetValue(SpecialGroup.GetEndianness);
            }
            else if (SpecialGroup.GetRe4Version == IsRe4Version4.V2007PS2)
            {
                return SpecialGroup.Lines[ID].Value.Special_PS2.Second_Types.Type03_Items.Type03_P2.Item_Amount.GetValue(SpecialGroup.GetEndianness);
            }
            else
            {
                return SpecialGroup.Lines[ID].Value.Special_UHD.Second_Types.Type03_Items.Type03_P2.Item_Amount.GetValue(SpecialGroup.GetEndianness);
            }
        }

        public byte ReturnItemAuraType(ushort ID)
        {
            if (SpecialGroup.GetRe4Version == IsRe4Version4.PS4NS)
            {
                return SpecialGroup.Lines[ID].Value.Special_PS4NS.Second_Types.Type03_Items.Type03_P2.Item_Aura_Type;
            }
            else if (SpecialGroup.GetRe4Version == IsRe4Version4.V2007PS2)
            {
                return SpecialGroup.Lines[ID].Value.Special_PS2.Second_Types.Type03_Items.Type03_P2.Item_Aura_Type;
            }
            else
            {
                return SpecialGroup.Lines[ID].Value.Special_UHD.Second_Types.Type03_Items.Type03_P2.Item_Aura_Type;
            }
        }

        public byte ReturnItemObjectFlagUnkQR(ushort ID) 
        {
            if (SpecialGroup.GetRe4Version == IsRe4Version4.PS4NS)
            {
                return SpecialGroup.Lines[ID].Value.Special_PS4NS.Second_Types.Type03_Items.Type03_P2.ItemObjectFlag_UnkQR;
            }
            else if (SpecialGroup.GetRe4Version == IsRe4Version4.V2007PS2)
            {
                return SpecialGroup.Lines[ID].Value.Special_PS2.Second_Types.Type03_Items.Type03_P2.ItemObjectFlag_UnkQR;
            }
            else
            {
                return SpecialGroup.Lines[ID].Value.Special_UHD.Second_Types.Type03_Items.Type03_P2.ItemObjectFlag_UnkQR;
            }
        }

        public bool IsType03WithUseTZ(ushort ID)
        {
            return GetSpecialType(ID) == SpecialType.T03_Items && (ReturnItemObjectFlagUnkQR(ID) & 0x02) == 0x02;
        }


        #endregion

        // referente aos types

        #region TYPE 0x04, 0x05, 0x0A and 0x11

        public uint ReturnNeededItemNumber(ushort ID) // U_HH, type 0x11
        {
            if (SpecialGroup.GetRe4Version == IsRe4Version4.PS4NS)
            {
                return SpecialGroup.Lines[ID].Value.Special_PS4NS.Second_Types.Type11_ItemDependentEvents.Needed_Item_Number.GetValue(SpecialGroup.GetEndianness);
            }
            else if (SpecialGroup.GetRe4Version == IsRe4Version4.V2007PS2)
            {
                return SpecialGroup.Lines[ID].Value.Special_PS2.Second_Types.Type11_ItemDependentEvents.Needed_Item_Number.GetValue(SpecialGroup.GetEndianness);
            }
            else
            {
                return SpecialGroup.Lines[ID].Value.Special_UHD.Second_Types.Type11_ItemDependentEvents.Needed_Item_Number.GetValue(SpecialGroup.GetEndianness);
            }
        }

        public ushort ReturnEnemyGroupOrRoomMessage(ushort ID) // EnemyGroup, RoomMessage
        {
            if (SpecialGroup.GetRe4Version == IsRe4Version4.PS4NS)
            {
                return SpecialGroup.Lines[ID].Value.Special_PS4NS.Second_Types.Type05_Message.RoomMessageNumber.GetValue(SpecialGroup.GetEndianness);
            }
            else if (SpecialGroup.GetRe4Version == IsRe4Version4.V2007PS2)
            {
                return SpecialGroup.Lines[ID].Value.Special_PS2.Second_Types.Type05_Message.RoomMessageNumber.GetValue(SpecialGroup.GetEndianness);
            }
            else
            {
                return SpecialGroup.Lines[ID].Value.Special_UHD.Second_Types.Type05_Message.RoomMessageNumber.GetValue(SpecialGroup.GetEndianness);
            }
        }

        public byte ReturnMessageCutSceneID(ushort ID) // U_HL, type 0x05
        {
            if (SpecialGroup.GetRe4Version == IsRe4Version4.PS4NS)
            {
                return SpecialGroup.Lines[ID].Value.Special_PS4NS.Second_Types.Type05_Message.CameraNumber;
            }
            else if (SpecialGroup.GetRe4Version == IsRe4Version4.V2007PS2)
            {
                return SpecialGroup.Lines[ID].Value.Special_PS2.Second_Types.Type05_Message.CameraNumber;
            }
            else
            {
                return SpecialGroup.Lines[ID].Value.Special_UHD.Second_Types.Type05_Message.CameraNumber;
            }
        }

  
        public ushort ReturnMessageType(ushort ID) // U_HM, type 0x05
        {
            if (SpecialGroup.GetRe4Version == IsRe4Version4.PS4NS)
            {
                return SpecialGroup.Lines[ID].Value.Special_PS4NS.Second_Types.Type05_Message.MessageType.GetValue(SpecialGroup.GetEndianness);
            }
            else if (SpecialGroup.GetRe4Version == IsRe4Version4.V2007PS2)
            {
                return SpecialGroup.Lines[ID].Value.Special_PS2.Second_Types.Type05_Message.MessageType.GetValue(SpecialGroup.GetEndianness);
            }
            else
            {
                return SpecialGroup.Lines[ID].Value.Special_UHD.Second_Types.Type05_Message.MessageType.GetValue(SpecialGroup.GetEndianness);
            }
        }

       
        public uint ReturnDamageAmount(ushort ID) // U_HN, type 0x0A
        {
            if (SpecialGroup.GetRe4Version == IsRe4Version4.PS4NS)
            {
                return SpecialGroup.Lines[ID].Value.Special_PS4NS.Second_Types.Type0A_Damage.Damage_Amount.GetValue(SpecialGroup.GetEndianness);
            }
            else if (SpecialGroup.GetRe4Version == IsRe4Version4.V2007PS2)
            {
                return SpecialGroup.Lines[ID].Value.Special_PS2.Second_Types.Type0A_Damage.Damage_Amount.GetValue(SpecialGroup.GetEndianness);
            }
            else
            {
                return SpecialGroup.Lines[ID].Value.Special_UHD.Second_Types.Type0A_Damage.Damage_Amount.GetValue(SpecialGroup.GetEndianness);
            }
        }

        public uint ReturnDamageCooldown(ushort ID) // U_HL[0], type 0x0A
        {
            if (SpecialGroup.GetRe4Version == IsRe4Version4.PS4NS)
            {
                return SpecialGroup.Lines[ID].Value.Special_PS4NS.Second_Types.Type0A_Damage.Damage_Cooldown.GetValue(SpecialGroup.GetEndianness);
            }
            else if (SpecialGroup.GetRe4Version == IsRe4Version4.V2007PS2)
            {
                return SpecialGroup.Lines[ID].Value.Special_PS2.Second_Types.Type0A_Damage.Damage_Cooldown.GetValue(SpecialGroup.GetEndianness);
            }
            else
            {
                return SpecialGroup.Lines[ID].Value.Special_UHD.Second_Types.Type0A_Damage.Damage_Cooldown.GetValue(SpecialGroup.GetEndianness);
            }
        }


        public byte ReturnDamageType(ushort ID) // U_HL[1], type 0x0A
        {
            if (SpecialGroup.GetRe4Version == IsRe4Version4.PS4NS)
            {
                return SpecialGroup.Lines[ID].Value.Special_PS4NS.Second_Types.Type0A_Damage.Damage_Type;
            }
            else if (SpecialGroup.GetRe4Version == IsRe4Version4.V2007PS2)
            {
                return SpecialGroup.Lines[ID].Value.Special_PS2.Second_Types.Type0A_Damage.Damage_Type;
            }
            else
            {
                return SpecialGroup.Lines[ID].Value.Special_UHD.Second_Types.Type0A_Damage.Damage_Type;
            }
        }

   
        public byte ReturnDamageFlags(ushort ID) // U_HM[0], type 0x0A
        {
            if (SpecialGroup.GetRe4Version == IsRe4Version4.PS4NS)
            {
                return SpecialGroup.Lines[ID].Value.Special_PS4NS.Second_Types.Type0A_Damage.Damage_Flags;
            }
            else if (SpecialGroup.GetRe4Version == IsRe4Version4.V2007PS2)
            {
                return SpecialGroup.Lines[ID].Value.Special_PS2.Second_Types.Type0A_Damage.Damage_Flags;
            }
            else
            {
                return SpecialGroup.Lines[ID].Value.Special_UHD.Second_Types.Type0A_Damage.Damage_Flags;
            }
        }


   
        #endregion


        #region Type 0x01
        public float ReturnDestinationFacingAngle(ushort ID)
        {
            if (SpecialGroup.GetRe4Version == IsRe4Version4.PS4NS)
            {
                return SpecialGroup.Lines[ID].Value.Special_PS4NS.Second_Types.Type01_WarpDoor.Type01_WarpDoor_P1.Destination_Facing_Angle.GetFloat(SpecialGroup.GetEndianness);
            }
            else if (SpecialGroup.GetRe4Version == IsRe4Version4.V2007PS2)
            {
                return SpecialGroup.Lines[ID].Value.Special_PS2.Second_Types.Type01_WarpDoor.Type01_WarpDoor_P1.Destination_Facing_Angle.GetFloat(SpecialGroup.GetEndianness);
            }
            else
            {
                return SpecialGroup.Lines[ID].Value.Special_UHD.Second_Types.Type01_WarpDoor.Type01_WarpDoor_P1.Destination_Facing_Angle.GetFloat(SpecialGroup.GetEndianness);
            }
        }
        public void SetDestinationFacingAngle(ushort ID, float value)
        {
            if (SpecialGroup.GetRe4Version == IsRe4Version4.PS4NS)
            {
                SpecialGroup.Lines[ID].Value.Special_PS4NS.Second_Types.Type01_WarpDoor.Type01_WarpDoor_P1.Destination_Facing_Angle.SetFloat(value, SpecialGroup.GetEndianness);
            }
            else if (SpecialGroup.GetRe4Version == IsRe4Version4.V2007PS2)
            {
                SpecialGroup.Lines[ID].Value.Special_PS2.Second_Types.Type01_WarpDoor.Type01_WarpDoor_P1.Destination_Facing_Angle.SetFloat(value, SpecialGroup.GetEndianness);
            }
            else
            {
                SpecialGroup.Lines[ID].Value.Special_UHD.Second_Types.Type01_WarpDoor.Type01_WarpDoor_P1.Destination_Facing_Angle.SetFloat(value, SpecialGroup.GetEndianness);
            }
        }


        // aqui o id da rom, não esta invertido, então eu inverto para ficar certo no ushort (atualmente usa Uint16Big)
        public ushort ReturnDestinationRoom(ushort ID) // U_RK, type 0x01
        {
            if (SpecialGroup.GetRe4Version == IsRe4Version4.PS4NS)
            {
                return SpecialGroup.Lines[ID].Value.Special_PS4NS.Second_Types.Type01_WarpDoor.Type01_WarpDoor_P1.Destination_Room.GetValue();
            }
            else if (SpecialGroup.GetRe4Version == IsRe4Version4.V2007PS2)
            {
                return SpecialGroup.Lines[ID].Value.Special_PS2.Second_Types.Type01_WarpDoor.Type01_WarpDoor_P1.Destination_Room.GetValue();
            }
            else
            {
                return SpecialGroup.Lines[ID].Value.Special_UHD.Second_Types.Type01_WarpDoor.Type01_WarpDoor_P1.Destination_Room.GetValue();
            }
        }

      

        //LockedDoorType
        public byte ReturnLockedDoorType(ushort ID)
        {
            if (SpecialGroup.GetRe4Version == IsRe4Version4.PS4NS)
            {
                return SpecialGroup.Lines[ID].Value.Special_PS4NS.Second_Types.Type01_WarpDoor.Type01_WarpDoor_P1.Locked_Door_Type;
            }
            else if (SpecialGroup.GetRe4Version == IsRe4Version4.V2007PS2)
            {
                return SpecialGroup.Lines[ID].Value.Special_PS2.Second_Types.Type01_WarpDoor.Type01_WarpDoor_P1.Locked_Door_Type;
            }
            else
            {
                return SpecialGroup.Lines[ID].Value.Special_UHD.Second_Types.Type01_WarpDoor.Type01_WarpDoor_P1.Locked_Door_Type;
            }
        }
     
        //LockedDoorIndex
        public byte ReturnLockedDoorIndex(ushort ID)
        {
            if (SpecialGroup.GetRe4Version == IsRe4Version4.PS4NS)
            {
                return SpecialGroup.Lines[ID].Value.Special_PS4NS.Second_Types.Type01_WarpDoor.Type01_WarpDoor_P1.Locked_Door_Index;
            }
            else if (SpecialGroup.GetRe4Version == IsRe4Version4.V2007PS2)
            {
                return SpecialGroup.Lines[ID].Value.Special_PS2.Second_Types.Type01_WarpDoor.Type01_WarpDoor_P1.Locked_Door_Index;
            }
            else
            {
                return SpecialGroup.Lines[ID].Value.Special_UHD.Second_Types.Type01_WarpDoor.Type01_WarpDoor_P1.Locked_Door_Index;
            }
        }
     

        #endregion


        #region Type 0x10 LadderClimbUp

        public float ReturnLocationAndLadderFacingAngle(ushort ID)
        {
            if (SpecialGroup.GetRe4Version == IsRe4Version4.PS4NS)
            {
                return SpecialGroup.Lines[ID].Value.Special_PS4NS.Second_Types.Type10_Ladder.Ladder_Facing_Angle.GetFloat(SpecialGroup.GetEndianness);
            }
            else if (SpecialGroup.GetRe4Version == IsRe4Version4.V2007PS2)
            {
                return SpecialGroup.Lines[ID].Value.Special_PS2.Second_Types.Type10_Ladder.Ladder_Facing_Angle.GetFloat(SpecialGroup.GetEndianness);
            }
            else
            {
                return SpecialGroup.Lines[ID].Value.Special_UHD.Second_Types.Type10_Ladder.Ladder_Facing_Angle.GetFloat(SpecialGroup.GetEndianness);
            }
        }
        public void SetLocationAndLadderFacingAngle(ushort ID, float value)
        {
            if (SpecialGroup.GetRe4Version == IsRe4Version4.PS4NS)
            {
                SpecialGroup.Lines[ID].Value.Special_PS4NS.Second_Types.Type10_Ladder.Ladder_Facing_Angle.SetFloat(value, SpecialGroup.GetEndianness);
            }
            else if (SpecialGroup.GetRe4Version == IsRe4Version4.V2007PS2)
            {
                SpecialGroup.Lines[ID].Value.Special_PS2.Second_Types.Type10_Ladder.Ladder_Facing_Angle.SetFloat(value, SpecialGroup.GetEndianness);
            }
            else
            {
                SpecialGroup.Lines[ID].Value.Special_UHD.Second_Types.Type10_Ladder.Ladder_Facing_Angle.SetFloat(value, SpecialGroup.GetEndianness);
            }
        }

        public sbyte ReturnLadderStepCount(ushort ID)
        {
            if (SpecialGroup.GetRe4Version == IsRe4Version4.PS4NS)
            {
                return SpecialGroup.Lines[ID].Value.Special_PS4NS.Second_Types.Type10_Ladder.Part2.Ladder_Step_Count;
            }
            else if (SpecialGroup.GetRe4Version == IsRe4Version4.V2007PS2)
            {
                return SpecialGroup.Lines[ID].Value.Special_PS2.Second_Types.Type10_Ladder.Part2.Ladder_Step_Count;
            }
            else
            {
                return SpecialGroup.Lines[ID].Value.Special_UHD.Second_Types.Type10_Ladder.Part2.Ladder_Step_Count;
            }
        }
        

        public byte ReturnLadderParameter0(ushort ID)
        {
            if (SpecialGroup.GetRe4Version == IsRe4Version4.PS4NS)
            {
                return SpecialGroup.Lines[ID].Value.Special_PS4NS.Second_Types.Type10_Ladder.Part2.Ladder_Parameter_0;
            }
            else if (SpecialGroup.GetRe4Version == IsRe4Version4.V2007PS2)
            {
                return SpecialGroup.Lines[ID].Value.Special_PS2.Second_Types.Type10_Ladder.Part2.Ladder_Parameter_0;
            }
            else
            {
                return SpecialGroup.Lines[ID].Value.Special_UHD.Second_Types.Type10_Ladder.Part2.Ladder_Parameter_0;
            }
        }
       


        public byte ReturnLadderParameter1(ushort ID)
        {
            if (SpecialGroup.GetRe4Version == IsRe4Version4.PS4NS)
            {
                return SpecialGroup.Lines[ID].Value.Special_PS4NS.Second_Types.Type10_Ladder.Part2.Ladder_Parameter_1;
            }
            else if (SpecialGroup.GetRe4Version == IsRe4Version4.V2007PS2)
            {
                return SpecialGroup.Lines[ID].Value.Special_PS2.Second_Types.Type10_Ladder.Part2.Ladder_Parameter_1;
            }
            else
            {
                return SpecialGroup.Lines[ID].Value.Special_UHD.Second_Types.Type10_Ladder.Part2.Ladder_Parameter_1;
            }
        }
      

        public byte ReturnLadderParameter2(ushort ID)
        {
            if (SpecialGroup.GetRe4Version == IsRe4Version4.PS4NS)
            {
                return SpecialGroup.Lines[ID].Value.Special_PS4NS.Second_Types.Type10_Ladder.Part2.Ladder_Parameter_2;
            }
            else if (SpecialGroup.GetRe4Version == IsRe4Version4.V2007PS2)
            {
                return SpecialGroup.Lines[ID].Value.Special_PS2.Second_Types.Type10_Ladder.Part2.Ladder_Parameter_2;
            }
            else
            {
                return SpecialGroup.Lines[ID].Value.Special_UHD.Second_Types.Type10_Ladder.Part2.Ladder_Parameter_2;
            }
        }
      
        public byte ReturnLadderParameter3(ushort ID)
        {
            if (SpecialGroup.GetRe4Version == IsRe4Version4.PS4NS)
            {
                return SpecialGroup.Lines[ID].Value.Special_PS4NS.Second_Types.Type10_Ladder.Part2.Ladder_Parameter_3;
            }
            else if (SpecialGroup.GetRe4Version == IsRe4Version4.V2007PS2)
            {
                return SpecialGroup.Lines[ID].Value.Special_PS2.Second_Types.Type10_Ladder.Part2.Ladder_Parameter_3;
            }
            else
            {
                return SpecialGroup.Lines[ID].Value.Special_UHD.Second_Types.Type10_Ladder.Part2.Ladder_Parameter_3;
            }
        }
      
        #endregion


        #region Type 0x15 GrappleGun

        // INFO
        //GrappleGunEndPoint.W = U_RI.W

        public OtkVector3 ReturnGrappleGunEndPointXYZ(ushort ID)
        {
            OtkVector3 res = OtkVector3.Zero;
            if (SpecialGroup.GetRe4Version == IsRe4Version4.PS4NS)
            {
                res.X = SpecialGroup.Lines[ID].Value.Special_PS4NS.Second_Types.Type15_AdaGrappleGun.EndPoint_X__GrappleGun.GetFloat(SpecialGroup.GetEndianness);
                res.Y = SpecialGroup.Lines[ID].Value.Special_PS4NS.Second_Types.Type15_AdaGrappleGun.EndPoint_Y__GrappleGun.GetFloat(SpecialGroup.GetEndianness);
                res.Z = SpecialGroup.Lines[ID].Value.Special_PS4NS.Second_Types.Type15_AdaGrappleGun.EndPoint_Z__GrappleGun.GetFloat(SpecialGroup.GetEndianness);
            }
            else if (SpecialGroup.GetRe4Version == IsRe4Version4.V2007PS2)
            {
                res.X = SpecialGroup.Lines[ID].Value.Special_PS2.Second_Types.Type15_AdaGrappleGun_PS2.EndPoint_X__GrappleGun.GetFloat(SpecialGroup.GetEndianness);
                res.Y = SpecialGroup.Lines[ID].Value.Special_PS2.Second_Types.Type15_AdaGrappleGun_PS2.EndPoint_Y__GrappleGun.GetFloat(SpecialGroup.GetEndianness);
                res.Z = SpecialGroup.Lines[ID].Value.Special_PS2.Second_Types.Type15_AdaGrappleGun_PS2.EndPoint_Z__GrappleGun.GetFloat(SpecialGroup.GetEndianness);
            }
            else
            {
                res.X = SpecialGroup.Lines[ID].Value.Special_UHD.Second_Types.Type15_AdaGrappleGun.EndPoint_X__GrappleGun.GetFloat(SpecialGroup.GetEndianness);
                res.Y = SpecialGroup.Lines[ID].Value.Special_UHD.Second_Types.Type15_AdaGrappleGun.EndPoint_Y__GrappleGun.GetFloat(SpecialGroup.GetEndianness);
                res.Z = SpecialGroup.Lines[ID].Value.Special_UHD.Second_Types.Type15_AdaGrappleGun.EndPoint_Z__GrappleGun.GetFloat(SpecialGroup.GetEndianness);
            }
            return res;
        }


        public void SetGrappleGunEndPointXYZ(ushort ID, OtkVector3 value)
        {
            if (SpecialGroup.GetRe4Version == IsRe4Version4.PS4NS)
            {
                SpecialGroup.Lines[ID].Value.Special_PS4NS.Second_Types.Type15_AdaGrappleGun.EndPoint_X__GrappleGun.SetFloat(value.X, SpecialGroup.GetEndianness);
                SpecialGroup.Lines[ID].Value.Special_PS4NS.Second_Types.Type15_AdaGrappleGun.EndPoint_Y__GrappleGun.SetFloat(value.Y, SpecialGroup.GetEndianness);
                SpecialGroup.Lines[ID].Value.Special_PS4NS.Second_Types.Type15_AdaGrappleGun.EndPoint_Z__GrappleGun.SetFloat(value.Z, SpecialGroup.GetEndianness);
            }
            else if (SpecialGroup.GetRe4Version == IsRe4Version4.V2007PS2)
            {
                SpecialGroup.Lines[ID].Value.Special_PS2.Second_Types.Type15_AdaGrappleGun_PS2.EndPoint_X__GrappleGun.SetFloat(value.X, SpecialGroup.GetEndianness);
                SpecialGroup.Lines[ID].Value.Special_PS2.Second_Types.Type15_AdaGrappleGun_PS2.EndPoint_Y__GrappleGun.SetFloat(value.Y, SpecialGroup.GetEndianness);
                SpecialGroup.Lines[ID].Value.Special_PS2.Second_Types.Type15_AdaGrappleGun_PS2.EndPoint_Z__GrappleGun.SetFloat(value.Z, SpecialGroup.GetEndianness);
            }
            else
            {
                SpecialGroup.Lines[ID].Value.Special_UHD.Second_Types.Type15_AdaGrappleGun.EndPoint_X__GrappleGun.SetFloat(value.X, SpecialGroup.GetEndianness);
                SpecialGroup.Lines[ID].Value.Special_UHD.Second_Types.Type15_AdaGrappleGun.EndPoint_Y__GrappleGun.SetFloat(value.Y, SpecialGroup.GetEndianness);
                SpecialGroup.Lines[ID].Value.Special_UHD.Second_Types.Type15_AdaGrappleGun.EndPoint_Z__GrappleGun.SetFloat(value.Z, SpecialGroup.GetEndianness);
            }
        }


        public OtkVector3 ReturnGrappleGunThirdPointXYZ(ushort ID)
        {
            OtkVector3 res = OtkVector3.Zero;
            if (SpecialGroup.GetRe4Version == IsRe4Version4.PS4NS)
            {
                res.X = SpecialGroup.Lines[ID].Value.Special_PS4NS.Second_Types.Type15_AdaGrappleGun.ThirdPoint_X__GrappleGun.GetFloat(SpecialGroup.GetEndianness);
                res.Y = SpecialGroup.Lines[ID].Value.Special_PS4NS.Second_Types.Type15_AdaGrappleGun.ThirdPoint_Y__GrappleGun.GetFloat(SpecialGroup.GetEndianness);
                res.Z = SpecialGroup.Lines[ID].Value.Special_PS4NS.Second_Types.Type15_AdaGrappleGun.ThirdPoint_Z__GrappleGun.GetFloat(SpecialGroup.GetEndianness);
            }
            else if (SpecialGroup.GetRe4Version == IsRe4Version4.V2007PS2)
            {
                res.X = SpecialGroup.Lines[ID].Value.Special_PS2.Second_Types.Type15_AdaGrappleGun_PS2.ThirdPoint_X__GrappleGun.GetFloat(SpecialGroup.GetEndianness);
                res.Y = SpecialGroup.Lines[ID].Value.Special_PS2.Second_Types.Type15_AdaGrappleGun_PS2.ThirdPoint_Y__GrappleGun.GetFloat(SpecialGroup.GetEndianness);
                res.Z = SpecialGroup.Lines[ID].Value.Special_PS2.Second_Types.Type15_AdaGrappleGun_PS2.ThirdPoint_Z__GrappleGun.GetFloat(SpecialGroup.GetEndianness);
            }
            else
            {
                res.X = SpecialGroup.Lines[ID].Value.Special_UHD.Second_Types.Type15_AdaGrappleGun.ThirdPoint_X__GrappleGun.GetFloat(SpecialGroup.GetEndianness);
                res.Y = SpecialGroup.Lines[ID].Value.Special_UHD.Second_Types.Type15_AdaGrappleGun.ThirdPoint_Y__GrappleGun.GetFloat(SpecialGroup.GetEndianness);
                res.Z = SpecialGroup.Lines[ID].Value.Special_UHD.Second_Types.Type15_AdaGrappleGun.ThirdPoint_Z__GrappleGun.GetFloat(SpecialGroup.GetEndianness);
            }
            return res;
        }

        public void SetGrappleGunThirdPointXYZ(ushort ID, OtkVector3 value)
        {
            if (SpecialGroup.GetRe4Version == IsRe4Version4.PS4NS)
            {
                SpecialGroup.Lines[ID].Value.Special_PS4NS.Second_Types.Type15_AdaGrappleGun.ThirdPoint_X__GrappleGun.SetFloat(value.X, SpecialGroup.GetEndianness);
                SpecialGroup.Lines[ID].Value.Special_PS4NS.Second_Types.Type15_AdaGrappleGun.ThirdPoint_Y__GrappleGun.SetFloat(value.Y, SpecialGroup.GetEndianness);
                SpecialGroup.Lines[ID].Value.Special_PS4NS.Second_Types.Type15_AdaGrappleGun.ThirdPoint_Z__GrappleGun.SetFloat(value.Z, SpecialGroup.GetEndianness);
            }
            else if (SpecialGroup.GetRe4Version == IsRe4Version4.V2007PS2)
            {
                SpecialGroup.Lines[ID].Value.Special_PS2.Second_Types.Type15_AdaGrappleGun_PS2.ThirdPoint_X__GrappleGun.SetFloat(value.X, SpecialGroup.GetEndianness);
                SpecialGroup.Lines[ID].Value.Special_PS2.Second_Types.Type15_AdaGrappleGun_PS2.ThirdPoint_Y__GrappleGun.SetFloat(value.Y, SpecialGroup.GetEndianness);
                SpecialGroup.Lines[ID].Value.Special_PS2.Second_Types.Type15_AdaGrappleGun_PS2.ThirdPoint_Z__GrappleGun.SetFloat(value.Z, SpecialGroup.GetEndianness);
            }
            else
            {
                SpecialGroup.Lines[ID].Value.Special_UHD.Second_Types.Type15_AdaGrappleGun.ThirdPoint_X__GrappleGun.SetFloat(value.X, SpecialGroup.GetEndianness);
                SpecialGroup.Lines[ID].Value.Special_UHD.Second_Types.Type15_AdaGrappleGun.ThirdPoint_Y__GrappleGun.SetFloat(value.Y, SpecialGroup.GetEndianness);
                SpecialGroup.Lines[ID].Value.Special_UHD.Second_Types.Type15_AdaGrappleGun.ThirdPoint_Z__GrappleGun.SetFloat(value.Z, SpecialGroup.GetEndianness);
            }
        }

        //GrappleGunFacingAngle
        public float ReturnGrappleGunFacingAngle(ushort ID)
        {
            if (SpecialGroup.GetRe4Version == IsRe4Version4.PS4NS)
            {
                return SpecialGroup.Lines[ID].Value.Special_PS4NS.Second_Types.Type15_AdaGrappleGun.GrappleGun_Facing_Angle.GetFloat(SpecialGroup.GetEndianness);
            }
            else if (SpecialGroup.GetRe4Version == IsRe4Version4.V2007PS2)
            {
                return SpecialGroup.Lines[ID].Value.Special_PS2.Second_Types.Type15_AdaGrappleGun_PS2.GrappleGun_Facing_Angle.GetFloat(SpecialGroup.GetEndianness);
            }
            else
            {
                return SpecialGroup.Lines[ID].Value.Special_UHD.Second_Types.Type15_AdaGrappleGun.GrappleGun_Facing_Angle.GetFloat(SpecialGroup.GetEndianness);
            }
        }
        public void SetGrappleGunFacingAngle(ushort ID, float value)
        {
            if (SpecialGroup.GetRe4Version == IsRe4Version4.PS4NS)
            {
                 SpecialGroup.Lines[ID].Value.Special_PS4NS.Second_Types.Type15_AdaGrappleGun.GrappleGun_Facing_Angle.SetFloat(value, SpecialGroup.GetEndianness);
            }
            else if (SpecialGroup.GetRe4Version == IsRe4Version4.V2007PS2)
            {
                 SpecialGroup.Lines[ID].Value.Special_PS2.Second_Types.Type15_AdaGrappleGun_PS2.GrappleGun_Facing_Angle.SetFloat(value, SpecialGroup.GetEndianness);
            }
            else
            {
                 SpecialGroup.Lines[ID].Value.Special_UHD.Second_Types.Type15_AdaGrappleGun.GrappleGun_Facing_Angle.SetFloat(value, SpecialGroup.GetEndianness);
            }
        }
 
        public byte ReturnGrappleGunParameter0(ushort ID)
        {
            if (SpecialGroup.GetRe4Version == IsRe4Version4.PS4NS)
            {
                return SpecialGroup.Lines[ID].Value.Special_PS4NS.Second_Types.Type15_AdaGrappleGun.GrappleGun_Paremeter0;
            }
            else if (SpecialGroup.GetRe4Version == IsRe4Version4.V2007PS2)
            {
                return SpecialGroup.Lines[ID].Value.Special_PS2.Second_Types.Type15_AdaGrappleGun_PS2.GrappleGun_Paremeter0;
            }
            else
            {
                return SpecialGroup.Lines[ID].Value.Special_UHD.Second_Types.Type15_AdaGrappleGun.GrappleGun_Paremeter0;
            }
        }

        public byte ReturnGrappleGunParameter1(ushort ID)
        {
            if (SpecialGroup.GetRe4Version == IsRe4Version4.PS4NS)
            {
                return SpecialGroup.Lines[ID].Value.Special_PS4NS.Second_Types.Type15_AdaGrappleGun.GrappleGun_Paremeter1;
            }
            else if (SpecialGroup.GetRe4Version == IsRe4Version4.V2007PS2)
            {
                return SpecialGroup.Lines[ID].Value.Special_PS2.Second_Types.Type15_AdaGrappleGun_PS2.GrappleGun_Paremeter1;
            }
            else
            {
                return SpecialGroup.Lines[ID].Value.Special_UHD.Second_Types.Type15_AdaGrappleGun.GrappleGun_Paremeter1;
            }
        }

        public byte ReturnGrappleGunParameter2(ushort ID)
        {
            if (SpecialGroup.GetRe4Version == IsRe4Version4.PS4NS)
            {
                return SpecialGroup.Lines[ID].Value.Special_PS4NS.Second_Types.Type15_AdaGrappleGun.GrappleGun_Paremeter2;
            }
            else if (SpecialGroup.GetRe4Version == IsRe4Version4.V2007PS2)
            {
                return SpecialGroup.Lines[ID].Value.Special_PS2.Second_Types.Type15_AdaGrappleGun_PS2.GrappleGun_Paremeter2;
            }
            else
            {
                return SpecialGroup.Lines[ID].Value.Special_UHD.Second_Types.Type15_AdaGrappleGun.GrappleGun_Paremeter2;
            }
        }


        public byte ReturnGrappleGunParameter3(ushort ID)
        {
            if (SpecialGroup.GetRe4Version == IsRe4Version4.PS4NS)
            {
                return SpecialGroup.Lines[ID].Value.Special_PS4NS.Second_Types.Type15_AdaGrappleGun.GrappleGun_Paremeter3;
            }
            else if (SpecialGroup.GetRe4Version == IsRe4Version4.V2007PS2)
            {
                return SpecialGroup.Lines[ID].Value.Special_PS2.Second_Types.Type15_AdaGrappleGun_PS2.GrappleGun_Paremeter3;
            }
            else
            {
                return SpecialGroup.Lines[ID].Value.Special_UHD.Second_Types.Type15_AdaGrappleGun.GrappleGun_Paremeter3;
            }
        }

        #endregion


        #region Type 0x12 AshleyHiding

        public byte ReturnUnknown_SP(ushort ID)
        {
            if (SpecialGroup.GetRe4Version == IsRe4Version4.PS4NS)
            {
                return SpecialGroup.Lines[ID].Value.Special_PS4NS.Second_Types.Type12_AshleyHideCommand_PS4NS.Unknown_SP;
            }
            else if (SpecialGroup.GetRe4Version == IsRe4Version4.V2007PS2)
            {
                return SpecialGroup.Lines[ID].Value.Special_PS2.Second_Types.Type12_AshleyHideCommand_PS2.Unknown_SP;
            }
            else
            {
                return SpecialGroup.Lines[ID].Value.Special_UHD.Second_Types.Type12_AshleyHideCommand_UHD.Unknown_SP;
            }
        }


        public float ReturnAshleyHidingZoneCorner0_X(ushort ID)
        {
            if (SpecialGroup.GetRe4Version == IsRe4Version4.PS4NS)
            {
                return SpecialGroup.Lines[ID].Value.Special_PS4NS.Second_Types.Type12_AshleyHideCommand_PS4NS.HidingZoneCorner0_X.GetFloat(SpecialGroup.GetEndianness);
            }
            else if (SpecialGroup.GetRe4Version == IsRe4Version4.V2007PS2)
            {
                return SpecialGroup.Lines[ID].Value.Special_PS2.Second_Types.Type12_AshleyHideCommand_PS2.HidingZoneCorner0_X.GetFloat(SpecialGroup.GetEndianness);
            }
            else
            {
                return SpecialGroup.Lines[ID].Value.Special_UHD.Second_Types.Type12_AshleyHideCommand_UHD.HidingZoneCorner0_X.GetFloat(SpecialGroup.GetEndianness);
            }
        }
        public void SetAshleyHidingZoneCorner0_X(ushort ID, float value)
        {
            if (SpecialGroup.GetRe4Version == IsRe4Version4.PS4NS)
            {
                SpecialGroup.Lines[ID].Value.Special_PS4NS.Second_Types.Type12_AshleyHideCommand_PS4NS.HidingZoneCorner0_X.SetFloat(value, SpecialGroup.GetEndianness);
            }
            else if (SpecialGroup.GetRe4Version == IsRe4Version4.V2007PS2)
            {
                SpecialGroup.Lines[ID].Value.Special_PS2.Second_Types.Type12_AshleyHideCommand_PS2.HidingZoneCorner0_X.SetFloat(value, SpecialGroup.GetEndianness);
            }
            else
            {
                SpecialGroup.Lines[ID].Value.Special_UHD.Second_Types.Type12_AshleyHideCommand_UHD.HidingZoneCorner0_X.SetFloat(value, SpecialGroup.GetEndianness);
            }
        }

        public float ReturnAshleyHidingZoneCorner0_Z(ushort ID)
        {
            if (SpecialGroup.GetRe4Version == IsRe4Version4.PS4NS)
            {
                return SpecialGroup.Lines[ID].Value.Special_PS4NS.Second_Types.Type12_AshleyHideCommand_PS4NS.HidingZoneCorner0_Z.GetFloat(SpecialGroup.GetEndianness);
            }
            else if (SpecialGroup.GetRe4Version == IsRe4Version4.V2007PS2)
            {
                return SpecialGroup.Lines[ID].Value.Special_PS2.Second_Types.Type12_AshleyHideCommand_PS2.HidingZoneCorner0_Z.GetFloat(SpecialGroup.GetEndianness);
            }
            else
            {
                return SpecialGroup.Lines[ID].Value.Special_UHD.Second_Types.Type12_AshleyHideCommand_UHD.HidingZoneCorner0_Z.GetFloat(SpecialGroup.GetEndianness);
            }
        }
        public void SetAshleyHidingZoneCorner0_Z(ushort ID, float value)
        {
            if (SpecialGroup.GetRe4Version == IsRe4Version4.PS4NS)
            {
                SpecialGroup.Lines[ID].Value.Special_PS4NS.Second_Types.Type12_AshleyHideCommand_PS4NS.HidingZoneCorner0_Z.SetFloat(value, SpecialGroup.GetEndianness);
            }
            else if (SpecialGroup.GetRe4Version == IsRe4Version4.V2007PS2)
            {
                SpecialGroup.Lines[ID].Value.Special_PS2.Second_Types.Type12_AshleyHideCommand_PS2.HidingZoneCorner0_Z.SetFloat(value, SpecialGroup.GetEndianness);
            }
            else
            {
                SpecialGroup.Lines[ID].Value.Special_UHD.Second_Types.Type12_AshleyHideCommand_UHD.HidingZoneCorner0_Z.SetFloat(value, SpecialGroup.GetEndianness);
            }
        }

        public float ReturnAshleyHidingZoneCorner1_X(ushort ID)
        {
            if (SpecialGroup.GetRe4Version == IsRe4Version4.PS4NS)
            {
                return SpecialGroup.Lines[ID].Value.Special_PS4NS.Second_Types.Type12_AshleyHideCommand_PS4NS.HidingZoneCorner1_X.GetFloat(SpecialGroup.GetEndianness);
            }
            else if (SpecialGroup.GetRe4Version == IsRe4Version4.V2007PS2)
            {
                return SpecialGroup.Lines[ID].Value.Special_PS2.Second_Types.Type12_AshleyHideCommand_PS2.HidingZoneCorner1_X.GetFloat(SpecialGroup.GetEndianness);
            }
            else
            {
                return SpecialGroup.Lines[ID].Value.Special_UHD.Second_Types.Type12_AshleyHideCommand_UHD.HidingZoneCorner1_X.GetFloat(SpecialGroup.GetEndianness);
            }
        }
        public void SetAshleyHidingZoneCorner1_X(ushort ID, float value)
        {
            if (SpecialGroup.GetRe4Version == IsRe4Version4.PS4NS)
            {
                SpecialGroup.Lines[ID].Value.Special_PS4NS.Second_Types.Type12_AshleyHideCommand_PS4NS.HidingZoneCorner1_X.SetFloat(value, SpecialGroup.GetEndianness);
            }
            else if (SpecialGroup.GetRe4Version == IsRe4Version4.V2007PS2)
            {
                SpecialGroup.Lines[ID].Value.Special_PS2.Second_Types.Type12_AshleyHideCommand_PS2.HidingZoneCorner1_X.SetFloat(value, SpecialGroup.GetEndianness);
            }
            else
            {
                SpecialGroup.Lines[ID].Value.Special_UHD.Second_Types.Type12_AshleyHideCommand_UHD.HidingZoneCorner1_X.SetFloat(value, SpecialGroup.GetEndianness);
            }
        }

        public float ReturnAshleyHidingZoneCorner1_Z(ushort ID)
        {
            if (SpecialGroup.GetRe4Version == IsRe4Version4.PS4NS)
            {
                return SpecialGroup.Lines[ID].Value.Special_PS4NS.Second_Types.Type12_AshleyHideCommand_PS4NS.HidingZoneCorner1_Z.GetFloat(SpecialGroup.GetEndianness);
            }
            else if (SpecialGroup.GetRe4Version == IsRe4Version4.V2007PS2)
            {
                return SpecialGroup.Lines[ID].Value.Special_PS2.Second_Types.Type12_AshleyHideCommand_PS2.HidingZoneCorner1_Z.GetFloat(SpecialGroup.GetEndianness);
            }
            else
            {
                return SpecialGroup.Lines[ID].Value.Special_UHD.Second_Types.Type12_AshleyHideCommand_UHD.HidingZoneCorner1_Z.GetFloat(SpecialGroup.GetEndianness);
            }
        }
        public void SetAshleyHidingZoneCorner1_Z(ushort ID, float value)
        {
            if (SpecialGroup.GetRe4Version == IsRe4Version4.PS4NS)
            {
                SpecialGroup.Lines[ID].Value.Special_PS4NS.Second_Types.Type12_AshleyHideCommand_PS4NS.HidingZoneCorner1_Z.SetFloat(value, SpecialGroup.GetEndianness);
            }
            else if (SpecialGroup.GetRe4Version == IsRe4Version4.V2007PS2)
            {
                SpecialGroup.Lines[ID].Value.Special_PS2.Second_Types.Type12_AshleyHideCommand_PS2.HidingZoneCorner1_Z.SetFloat(value, SpecialGroup.GetEndianness);
            }
            else
            {
                SpecialGroup.Lines[ID].Value.Special_UHD.Second_Types.Type12_AshleyHideCommand_UHD.HidingZoneCorner1_Z.SetFloat(value, SpecialGroup.GetEndianness);
            }
        }

        public float ReturnAshleyHidingZoneCorner2_X(ushort ID)
        {
            if (SpecialGroup.GetRe4Version == IsRe4Version4.PS4NS)
            {
                return SpecialGroup.Lines[ID].Value.Special_PS4NS.Second_Types.Type12_AshleyHideCommand_PS4NS.HidingZoneCorner2_X.GetFloat(SpecialGroup.GetEndianness);
            }
            else if (SpecialGroup.GetRe4Version == IsRe4Version4.V2007PS2)
            {
                return SpecialGroup.Lines[ID].Value.Special_PS2.Second_Types.Type12_AshleyHideCommand_PS2.HidingZoneCorner2_X.GetFloat(SpecialGroup.GetEndianness);
            }
            else
            {
                return SpecialGroup.Lines[ID].Value.Special_UHD.Second_Types.Type12_AshleyHideCommand_UHD.HidingZoneCorner2_X.GetFloat(SpecialGroup.GetEndianness);
            }
        }
        public void SetAshleyHidingZoneCorner2_X(ushort ID, float value)
        {
            if (SpecialGroup.GetRe4Version == IsRe4Version4.PS4NS)
            {
                SpecialGroup.Lines[ID].Value.Special_PS4NS.Second_Types.Type12_AshleyHideCommand_PS4NS.HidingZoneCorner2_X.SetFloat(value, SpecialGroup.GetEndianness);
            }
            else if (SpecialGroup.GetRe4Version == IsRe4Version4.V2007PS2)
            {
                SpecialGroup.Lines[ID].Value.Special_PS2.Second_Types.Type12_AshleyHideCommand_PS2.HidingZoneCorner2_X.SetFloat(value, SpecialGroup.GetEndianness);
            }
            else
            {
                SpecialGroup.Lines[ID].Value.Special_UHD.Second_Types.Type12_AshleyHideCommand_UHD.HidingZoneCorner2_X.SetFloat(value, SpecialGroup.GetEndianness);
            }
        }

        public float ReturnAshleyHidingZoneCorner2_Z(ushort ID)
        {
            if (SpecialGroup.GetRe4Version == IsRe4Version4.PS4NS)
            {
                return SpecialGroup.Lines[ID].Value.Special_PS4NS.Second_Types.Type12_AshleyHideCommand_PS4NS.HidingZoneCorner2_Z.GetFloat(SpecialGroup.GetEndianness);
            }
            else if (SpecialGroup.GetRe4Version == IsRe4Version4.V2007PS2)
            {
                return SpecialGroup.Lines[ID].Value.Special_PS2.Second_Types.Type12_AshleyHideCommand_PS2.HidingZoneCorner2_Z.GetFloat(SpecialGroup.GetEndianness);
            }
            else
            {
                return SpecialGroup.Lines[ID].Value.Special_UHD.Second_Types.Type12_AshleyHideCommand_UHD.HidingZoneCorner2_Z.GetFloat(SpecialGroup.GetEndianness);
            }
        }
        public void SetAshleyHidingZoneCorner2_Z(ushort ID, float value)
        {
            if (SpecialGroup.GetRe4Version == IsRe4Version4.PS4NS)
            {
                SpecialGroup.Lines[ID].Value.Special_PS4NS.Second_Types.Type12_AshleyHideCommand_PS4NS.HidingZoneCorner2_Z.SetFloat(value, SpecialGroup.GetEndianness);
            }
            else if (SpecialGroup.GetRe4Version == IsRe4Version4.V2007PS2)
            {
                SpecialGroup.Lines[ID].Value.Special_PS2.Second_Types.Type12_AshleyHideCommand_PS2.HidingZoneCorner2_Z.SetFloat(value, SpecialGroup.GetEndianness);
            }
            else
            {
                SpecialGroup.Lines[ID].Value.Special_UHD.Second_Types.Type12_AshleyHideCommand_UHD.HidingZoneCorner2_Z.SetFloat(value, SpecialGroup.GetEndianness);
            }
        }

        public float ReturnAshleyHidingZoneCorner3_X(ushort ID)
        {
            if (SpecialGroup.GetRe4Version == IsRe4Version4.PS4NS)
            {
                return SpecialGroup.Lines[ID].Value.Special_PS4NS.Second_Types.Type12_AshleyHideCommand_PS4NS.HidingZoneCorner3_X.GetFloat(SpecialGroup.GetEndianness);
            }
            else if (SpecialGroup.GetRe4Version == IsRe4Version4.V2007PS2)
            {
                return SpecialGroup.Lines[ID].Value.Special_PS2.Second_Types.Type12_AshleyHideCommand_PS2.HidingZoneCorner3_X.GetFloat(SpecialGroup.GetEndianness);
            }
            else
            {
                return SpecialGroup.Lines[ID].Value.Special_UHD.Second_Types.Type12_AshleyHideCommand_UHD.HidingZoneCorner3_X.GetFloat(SpecialGroup.GetEndianness);
            }
        }
        public void SetAshleyHidingZoneCorner3_X(ushort ID, float value)
        {
            if (SpecialGroup.GetRe4Version == IsRe4Version4.PS4NS)
            {
                SpecialGroup.Lines[ID].Value.Special_PS4NS.Second_Types.Type12_AshleyHideCommand_PS4NS.HidingZoneCorner3_X.SetFloat(value, SpecialGroup.GetEndianness);
            }
            else if (SpecialGroup.GetRe4Version == IsRe4Version4.V2007PS2)
            {
                SpecialGroup.Lines[ID].Value.Special_PS2.Second_Types.Type12_AshleyHideCommand_PS2.HidingZoneCorner3_X.SetFloat(value, SpecialGroup.GetEndianness);
            }
            else
            {
                SpecialGroup.Lines[ID].Value.Special_UHD.Second_Types.Type12_AshleyHideCommand_UHD.HidingZoneCorner3_X.SetFloat(value, SpecialGroup.GetEndianness);
            }
        }

        public float ReturnAshleyHidingZoneCorner3_Z(ushort ID)
        {
            if (SpecialGroup.GetRe4Version == IsRe4Version4.PS4NS)
            {
                return SpecialGroup.Lines[ID].Value.Special_PS4NS.Second_Types.Type12_AshleyHideCommand_PS4NS.HidingZoneCorner3_Z.GetFloat(SpecialGroup.GetEndianness);
            }
            else if (SpecialGroup.GetRe4Version == IsRe4Version4.V2007PS2)
            {
                return SpecialGroup.Lines[ID].Value.Special_PS2.Second_Types.Type12_AshleyHideCommand_PS2.HidingZoneCorner3_Z.GetFloat(SpecialGroup.GetEndianness);
            }
            else
            {
                return SpecialGroup.Lines[ID].Value.Special_UHD.Second_Types.Type12_AshleyHideCommand_UHD.HidingZoneCorner3_Z.GetFloat(SpecialGroup.GetEndianness);
            }
        }
        public void SetAshleyHidingZoneCorner3_Z(ushort ID, float value)
        {
            if (SpecialGroup.GetRe4Version == IsRe4Version4.PS4NS)
            {
                SpecialGroup.Lines[ID].Value.Special_PS4NS.Second_Types.Type12_AshleyHideCommand_PS4NS.HidingZoneCorner3_Z.SetFloat(value, SpecialGroup.GetEndianness);
            }
            else if (SpecialGroup.GetRe4Version == IsRe4Version4.V2007PS2)
            {
                SpecialGroup.Lines[ID].Value.Special_PS2.Second_Types.Type12_AshleyHideCommand_PS2.HidingZoneCorner3_Z.SetFloat(value, SpecialGroup.GetEndianness);
            }
            else
            {
                SpecialGroup.Lines[ID].Value.Special_UHD.Second_Types.Type12_AshleyHideCommand_UHD.HidingZoneCorner3_Z.SetFloat(value, SpecialGroup.GetEndianness);
            }
        }


        public float ReturnAshleyHidingPointX(ushort ID)
        {
            if (SpecialGroup.GetRe4Version == IsRe4Version4.PS4NS)
            {
                return SpecialGroup.Lines[ID].Value.Special_PS4NS.Second_Types.Type12_AshleyHideCommand_PS4NS.Hidingpoint_X.GetFloat(SpecialGroup.GetEndianness);
            }
            else if (SpecialGroup.GetRe4Version == IsRe4Version4.V2007PS2)
            {
                return SpecialGroup.Lines[ID].Value.Special_PS2.Second_Types.Type12_AshleyHideCommand_PS2.Hidingpoint_X.GetFloat(SpecialGroup.GetEndianness);
            }
            else
            {
                return SpecialGroup.Lines[ID].Value.Special_UHD.Second_Types.Type12_AshleyHideCommand_UHD.Hidingpoint_X.GetFloat(SpecialGroup.GetEndianness);
            }
        }
        public void SetAshleyHidingPointX(ushort ID, float value)
        {
            if (SpecialGroup.GetRe4Version == IsRe4Version4.PS4NS)
            {
                SpecialGroup.Lines[ID].Value.Special_PS4NS.Second_Types.Type12_AshleyHideCommand_PS4NS.Hidingpoint_X.SetFloat(value, SpecialGroup.GetEndianness);
            }
            else if (SpecialGroup.GetRe4Version == IsRe4Version4.V2007PS2)
            {
                SpecialGroup.Lines[ID].Value.Special_PS2.Second_Types.Type12_AshleyHideCommand_PS2.Hidingpoint_X.SetFloat(value, SpecialGroup.GetEndianness);
            }
            else
            {
                SpecialGroup.Lines[ID].Value.Special_UHD.Second_Types.Type12_AshleyHideCommand_UHD.Hidingpoint_X.SetFloat(value, SpecialGroup.GetEndianness);
            }
        }

        public float ReturnAshleyHidingPointY(ushort ID)
        {
            if (SpecialGroup.GetRe4Version == IsRe4Version4.PS4NS)
            {
                return SpecialGroup.Lines[ID].Value.Special_PS4NS.Second_Types.Type12_AshleyHideCommand_PS4NS.Hidingpoint_Y.GetFloat(SpecialGroup.GetEndianness);
            }
            else if (SpecialGroup.GetRe4Version == IsRe4Version4.V2007PS2)
            {
                return SpecialGroup.Lines[ID].Value.Special_PS2.Second_Types.Type12_AshleyHideCommand_PS2.Hidingpoint_Y.GetFloat(SpecialGroup.GetEndianness);
            }
            else
            {
                return SpecialGroup.Lines[ID].Value.Special_UHD.Second_Types.Type12_AshleyHideCommand_UHD.Hidingpoint_Y.GetFloat(SpecialGroup.GetEndianness);
            }
        }
        public void SetAshleyHidingPointY(ushort ID, float value)
        {
            if (SpecialGroup.GetRe4Version == IsRe4Version4.PS4NS)
            {
                SpecialGroup.Lines[ID].Value.Special_PS4NS.Second_Types.Type12_AshleyHideCommand_PS4NS.Hidingpoint_Y.SetFloat(value, SpecialGroup.GetEndianness);
            }
            else if (SpecialGroup.GetRe4Version == IsRe4Version4.V2007PS2)
            {
                SpecialGroup.Lines[ID].Value.Special_PS2.Second_Types.Type12_AshleyHideCommand_PS2.Hidingpoint_Y.SetFloat(value, SpecialGroup.GetEndianness);
            }
            else
            {
                SpecialGroup.Lines[ID].Value.Special_UHD.Second_Types.Type12_AshleyHideCommand_UHD.Hidingpoint_Y.SetFloat(value, SpecialGroup.GetEndianness);
            }
        }


        public float ReturnAshleyHidingPointZ(ushort ID)
        {
            if (SpecialGroup.GetRe4Version == IsRe4Version4.PS4NS)
            {
                return SpecialGroup.Lines[ID].Value.Special_PS4NS.Second_Types.Type12_AshleyHideCommand_PS4NS.Hidingpoint_Z.GetFloat(SpecialGroup.GetEndianness);
            }
            else if (SpecialGroup.GetRe4Version == IsRe4Version4.V2007PS2)
            {
                return SpecialGroup.Lines[ID].Value.Special_PS2.Second_Types.Type12_AshleyHideCommand_PS2.Hidingpoint_Z.GetFloat(SpecialGroup.GetEndianness);
            }
            else
            {
                return SpecialGroup.Lines[ID].Value.Special_UHD.Second_Types.Type12_AshleyHideCommand_UHD.Hidingpoint_Z.GetFloat(SpecialGroup.GetEndianness);
            }
        }
        public void SetAshleyHidingPointZ(ushort ID, float value)
        {
            if (SpecialGroup.GetRe4Version == IsRe4Version4.PS4NS)
            {
                SpecialGroup.Lines[ID].Value.Special_PS4NS.Second_Types.Type12_AshleyHideCommand_PS4NS.Hidingpoint_Z.SetFloat(value, SpecialGroup.GetEndianness);
            }
            else if (SpecialGroup.GetRe4Version == IsRe4Version4.V2007PS2)
            {
                SpecialGroup.Lines[ID].Value.Special_PS2.Second_Types.Type12_AshleyHideCommand_PS2.Hidingpoint_Z.SetFloat(value, SpecialGroup.GetEndianness);
            }
            else
            {
                SpecialGroup.Lines[ID].Value.Special_UHD.Second_Types.Type12_AshleyHideCommand_UHD.Hidingpoint_Z.SetFloat(value, SpecialGroup.GetEndianness);
            }
        }

        #endregion

        #region SnakeInBoxAddon

        public ushort GetEnemyID_SnakeSpawn(ushort ID) 
        {
            if (SpecialGroup.GetRe4Version == IsRe4Version4.PS4NS)
            {
                return SpecialGroup.Lines[ID].Value.Special_PS4NS.First_Fields.First_P3.SnakeSpawn.Enemy_ID__SnakeSpawn.GetValue();
            }
            else
            {
                return SpecialGroup.Lines[ID].Value.Special_First_Fields.First_P3.SnakeSpawn.Enemy_ID__SnakeSpawn.GetValue();
            }
        }

        public ushort GetItemDrop_SnakeSpawn(ushort ID)
        {
            if (SpecialGroup.GetRe4Version == IsRe4Version4.PS4NS)
            {
                return SpecialGroup.Lines[ID].Value.Special_PS4NS.First_Fields.First_P3.SnakeSpawn.Item_Drop__SnakeSpawn.GetValue(SpecialGroup.GetEndianness);
            }
            else
            {
                return SpecialGroup.Lines[ID].Value.Special_First_Fields.First_P3.SnakeSpawn.Item_Drop__SnakeSpawn.GetValue(SpecialGroup.GetEndianness);
            }
        }

        public ushort GetLife_SnakeSpawn(ushort ID)
        {
            if (SpecialGroup.GetRe4Version == IsRe4Version4.PS4NS)
            {
                return SpecialGroup.Lines[ID].Value.Special_PS4NS.First_Fields.First_P3.SnakeSpawn.Life__SnakeSpawn.GetValue(SpecialGroup.GetEndianness);
            }
            else
            {
                return SpecialGroup.Lines[ID].Value.Special_First_Fields.First_P3.SnakeSpawn.Life__SnakeSpawn.GetValue(SpecialGroup.GetEndianness);
            }
        }

        public ushort GetGroupID_SnakeSpawn(ushort ID)
        {
            if (SpecialGroup.GetRe4Version == IsRe4Version4.PS4NS)
            {
                return SpecialGroup.Lines[ID].Value.Special_PS4NS.First_Fields.First_P3.SnakeSpawn.Group_ID__SnakeSpawn.GetValue(SpecialGroup.GetEndianness);
            }
            else
            {
                return SpecialGroup.Lines[ID].Value.Special_First_Fields.First_P3.SnakeSpawn.Group_ID__SnakeSpawn.GetValue(SpecialGroup.GetEndianness);
            }
        }

        public byte GetAffctsTheAura_EntryLink(ushort ID)
        {
            if (SpecialGroup.GetRe4Version == IsRe4Version4.PS4NS)
            {
                return SpecialGroup.Lines[ID].Value.Special_PS4NS.Second_Types.Type03_Items.Type03_P2.Affects_The_Aura;
            }
            else if (SpecialGroup.GetRe4Version == IsRe4Version4.V2007PS2)
            {
                return SpecialGroup.Lines[ID].Value.Special_PS2.Second_Types.Type03_Items.Type03_P2.Affects_The_Aura;
            }
            else
            {
                return SpecialGroup.Lines[ID].Value.Special_UHD.Second_Types.Type03_Items.Type03_P2.Affects_The_Aura;
            }
        }

        #endregion
    }
}
