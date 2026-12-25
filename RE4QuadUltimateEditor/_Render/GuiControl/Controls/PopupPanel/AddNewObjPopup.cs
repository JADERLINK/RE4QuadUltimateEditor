using Archives.AProject;
using Archives.Others;
using Archives.ZFiles;
using Archives.ZNodes;
using GuiControl.Utility;
using ImGuiNET;
using Re4QuadLangSRC;
using Re4QuadSRC;
using Re4QuadSRC.Enums;
using System.Collections.Generic;

namespace GuiControl.Controls.PopupPanel
{
    public class AddNewObjPopup
    {
        private static bool _ShowAddNewObjPopup = false;

        public static bool ShowAddNewObjPopup
        {
            get => _ShowAddNewObjPopup;
            set
            {
                _ShowAddNewObjPopup = value;
                if (value == false)
                {
                    CurrentInstance = null;
                }
            }
        }

        private static AddNewObjPopup CurrentInstance = null;

        public static void Draw()
        {
            if (ShowAddNewObjPopup)
            {
                if (CurrentInstance == null)
                {
                    CurrentInstance = new AddNewObjPopup(SceneManager.SelectedProject);
                }
                else
                {
                    CurrentInstance.RenderAddNewObjPopup();
                }
            }
        }

        // ---------------------------------------------

        private readonly ProjectContainer proj;
        private AddNewObjPopup(ProjectContainer proj)
        {
            this.proj = proj;
            InitComboBox();
        }

        private void InitComboBox()
        {
            comboBoxType = [];

            if (proj?.MyETS?.FileETS != null && proj.MyETS.FileETS.Lines.Count < ZFileConsts.AmountLimit_ETS)
            {
                comboBoxType.Add(new NewEntryObjForListBox(GroupType.ETS, 0x00, LangText.AddNew_ETS));
            }
            if (proj?.MyDSE?.FileDSE != null && proj.MyDSE.FileDSE.Lines.Count < ZFileConsts.AmountLimit_DSE)
            {
                comboBoxType.Add(new NewEntryObjForListBox(GroupType.DSE, 0x00, LangText.AddNew_DSE));
            }
            if (proj?.MyFSE?.FileFSE != null && proj.MyFSE.FileFSE.Lines.Count < ZFileConsts.AmountLimit_FSE)
            {
                comboBoxType.Add(new NewEntryObjForListBox(GroupType.FSE, 0x00, LangText.AddNew_FSE));
            }
            if (proj?.MySAR?.FileSAR != null && proj.MySAR.FileSAR.Lines.Count < ZFileConsts.AmountLimit_SAR)
            {
                comboBoxType.Add(new NewEntryObjForListBox(GroupType.SAR, 0x00, LangText.AddNew_SAR));
            }
            if (proj?.MyEAR?.FileEAR != null && proj.MyEAR.FileEAR.Lines.Count < ZFileConsts.AmountLimit_EAR)
            {
                comboBoxType.Add(new NewEntryObjForListBox(GroupType.EAR, 0x00, LangText.AddNew_EAR));
            }
            if (proj?.MyESE?.FileESE != null && proj.MyESE.FileESE.Lines.Count < ZFileConsts.AmountLimit_ESE)
            {
                comboBoxType.Add(new NewEntryObjForListBox(GroupType.ESE, 0x00, LangText.AddNew_ESE));
            }
            if (proj?.MyEMI?.FileEMI != null && proj.MyEMI.FileEMI.Lines.Count < ZFileConsts.AmountLimit_EMI)
            {
                comboBoxType.Add(new NewEntryObjForListBox(GroupType.EMI, 0x00, LangText.AddNew_EMI));
            }
            if (proj?.MyLIT?.FileLIT != null && proj.MyLIT.FileLIT.LightGroups.Lines.Count < ZFileConsts.AmountLimit_LIT_Groups)
            {
                comboBoxType.Add(new NewEntryObjForListBox(GroupType.LIT_GROUPS, 0x00, LangText.AddNew_LIT_GROUPS));
            }
            if (proj?.MyLIT?.FileLIT != null && proj.MyLIT.FileLIT.LightEntrys.Lines.Count < ZFileConsts.AmountLimit_LIT_Entrys)
            {
                comboBoxType.Add(new NewEntryObjForListBox(GroupType.LIT_ENTRYS, 0x00, LangText.AddNew_LIT_ENTRYS));
            }
            if (SceneManager.MyQuadCustom.FileQuadCustom != null && SceneManager.MyQuadCustom.FileQuadCustom.Lines.Count < ZFileConsts.AmountLimit_QuadCustom)
            {
                comboBoxType.Add(new NewEntryObjForListBox(GroupType.QUAD_CUSTOM, 0x00, LangText.AddNew_QuadCustom));
            }
            if (proj?.MySpecial?.FileAEV != null && proj.MySpecial.FileAEV.Lines.Count < ZFileConsts.AmountLimit_AEV)
            {
                comboBoxType.Add(new NewEntryObjForListBox(GroupType.AEV, 0x00, $"{LangText.AddNew_AEV} 0x{LangText.SpecialType00_GeneralPurpose}"));
                comboBoxType.Add(new NewEntryObjForListBox(GroupType.AEV, 0x01, $"{LangText.AddNew_AEV} 0x{LangText.SpecialType01_WarpDoor}"));
                comboBoxType.Add(new NewEntryObjForListBox(GroupType.AEV, 0x03, $"{LangText.AddNew_AEV} 0x{LangText.SpecialType03_Items}"));
                comboBoxType.Add(new NewEntryObjForListBox(GroupType.AEV, 0x05, $"{LangText.AddNew_AEV} 0x{LangText.SpecialType05_Message}"));
                comboBoxType.Add(new NewEntryObjForListBox(GroupType.AEV, 0x08, $"{LangText.AddNew_AEV} 0x{LangText.SpecialType08_TypeWriter}"));
                comboBoxType.Add(new NewEntryObjForListBox(GroupType.AEV, 0x0B, $"{LangText.AddNew_AEV} 0x{LangText.SpecialType0B_FalseCollision}"));
                comboBoxType.Add(new NewEntryObjForListBox(GroupType.AEV, 0x10, $"{LangText.AddNew_AEV} 0x{LangText.SpecialType10_FixedLadderClimbUp}"));
                comboBoxType.Add(new NewEntryObjForListBox(GroupType.AEV, 0x13, $"{LangText.AddNew_AEV} 0x{LangText.SpecialType13_LocalTeleportation}"));
            }
            if (proj?.MySpecial?.FileITA != null && proj.MySpecial.FileITA.Lines.Count < ZFileConsts.AmountLimit_ITA)
            {
                comboBoxType.Add(new NewEntryObjForListBox(GroupType.ITA, 0x00, $"{LangText.AddNew_ITA} 0x{LangText.SpecialType00_GeneralPurpose}"));
                comboBoxType.Add(new NewEntryObjForListBox(GroupType.ITA, 0x01, $"{LangText.AddNew_ITA} 0x{LangText.SpecialType01_WarpDoor}"));
                comboBoxType.Add(new NewEntryObjForListBox(GroupType.ITA, 0x03, $"{LangText.AddNew_ITA} 0x{LangText.SpecialType03_Items}"));
                comboBoxType.Add(new NewEntryObjForListBox(GroupType.ITA, 0x05, $"{LangText.AddNew_ITA} 0x{LangText.SpecialType05_Message}"));
                comboBoxType.Add(new NewEntryObjForListBox(GroupType.ITA, 0x08, $"{LangText.AddNew_ITA} 0x{LangText.SpecialType08_TypeWriter}"));
                comboBoxType.Add(new NewEntryObjForListBox(GroupType.ITA, 0x0B, $"{LangText.AddNew_ITA} 0x{LangText.SpecialType0B_FalseCollision}"));
                comboBoxType.Add(new NewEntryObjForListBox(GroupType.ITA, 0x10, $"{LangText.AddNew_ITA} 0x{LangText.SpecialType10_FixedLadderClimbUp}"));
                comboBoxType.Add(new NewEntryObjForListBox(GroupType.ITA, 0x13, $"{LangText.AddNew_ITA} 0x{LangText.SpecialType13_LocalTeleportation}"));
            }

            if (proj?.MyEFF?.FileEFF != null)
            {
                if (proj.MyEFF.FileEFF._Table0.TableLines.Count < ZFileConsts.AmountLimit_EFF_Table0)
                {
                    comboBoxType.Add(new NewEntryObjForListBox(GroupType.EFF_Table0, 0x00, LangText.AddNew_EFF_Table0));
                }
                if (proj.MyEFF.FileEFF._Table1.TableLines.Count < ZFileConsts.AmountLimit_EFF_Table1)
                {
                    comboBoxType.Add(new NewEntryObjForListBox(GroupType.EFF_Table1, 0x00, LangText.AddNew_EFF_Table1));
                }
                if (proj.MyEFF.FileEFF._Table2.TableLines.Count < ZFileConsts.AmountLimit_EFF_Table2)
                {
                    comboBoxType.Add(new NewEntryObjForListBox(GroupType.EFF_Table2, 0x00, LangText.AddNew_EFF_Table2));
                }
                if (proj.MyEFF.FileEFF._Table3.TableLines.Count < ZFileConsts.AmountLimit_EFF_Table3)
                {
                    comboBoxType.Add(new NewEntryObjForListBox(GroupType.EFF_Table3, 0x00, LangText.AddNew_EFF_Table3));
                }
                if (proj.MyEFF.FileEFF._Table4.TableLines.Count < ZFileConsts.AmountLimit_EFF_Table4)
                {
                    comboBoxType.Add(new NewEntryObjForListBox(GroupType.EFF_Table4, 0x00, LangText.AddNew_EFF_Table4));
                }
                if (proj.MyEFF.FileEFF._Table6.TableLines.Count < ZFileConsts.AmountLimit_EFF_Table6)
                {
                    comboBoxType.Add(new NewEntryObjForListBox(GroupType.EFF_Table6, 0x00, LangText.AddNew_EFF_Table6));
                }
                if (proj.MyEFF.FileEFF._Table7_Effect0_Group.Table_Effect_Group.Count < ZFileConsts.AmountLimit_EFF_Table7and8)
                {
                    comboBoxType.Add(new NewEntryObjForListBox(GroupType.EFF_Table7_Effect_0, 0x00, LangText.AddNew_EFF_Table7));
                }
                if (proj.MyEFF.FileEFF._Table8_Effect1_Group.Table_Effect_Group.Count < ZFileConsts.AmountLimit_EFF_Table7and8)
                {
                    comboBoxType.Add(new NewEntryObjForListBox(GroupType.EFF_Table8_Effect_1, 0x00, LangText.AddNew_EFF_Table8));
                }
                if (proj.MyEFF.FileEFF._TableEffectEntry.EffectEntry.Count < ZFileConsts.AmountLimit_EFF_EffectEntry)
                {
                    comboBoxType.Add(new NewEntryObjForListBox(GroupType.EFF_EffectEntry, 0x07, LangText.AddNew_EFF_EffectEntry7));
                    comboBoxType.Add(new NewEntryObjForListBox(GroupType.EFF_EffectEntry, 0x08, LangText.AddNew_EFF_EffectEntry8));
                }
                if (proj.MyEFF.FileEFF._Table9.Table9Lines.Count < ZFileConsts.AmountLimit_EFF_Table9_entry)
                {
                    comboBoxType.Add(new NewEntryObjForListBox(GroupType.EFF_Table9, 0x00, LangText.AddNew_EFF_Table9));
                }

            }

            if (proj?.MyCAM?.FileCAM != null)
            {
                if (proj.MyCAM.FileCAM.CAM_Table1.Lines.Count < ZFileConsts.AmountLimit_CAM_Table1)
                {
                    comboBoxType.Add(new NewEntryObjForListBox(GroupType.CAM_Table1, 0x00, LangText.AddNew_CAM_Table1));
                }
                if (proj.MyCAM.FileCAM.CAM_Table2.Lines.Count < ZFileConsts.AmountLimit_CAM_Table2)
                {
                    comboBoxType.Add(new NewEntryObjForListBox(GroupType.CAM_Table2, 0x00, LangText.AddNew_CAM_Table2));
                }
                if (proj.MyCAM.FileCAM.CAM_TriggerZone_Points.Entry.Count < ZFileConsts.AmountLimit_CAM_TRIGGERZONE_POINT)
                {
                    comboBoxType.Add(new NewEntryObjForListBox(GroupType.CAM_TRIGGERZONE_POINT, 0x00, LangText.AddNew_CAM_TriggerZonePoint));
                }
                if (proj.MyCAM.FileCAM.CAM_Table3.Lines.Count < ZFileConsts.AmountLimit_CAM_Table3)
                {
                    comboBoxType.Add(new NewEntryObjForListBox(GroupType.CAM_Table3, 0x00, LangText.AddNew_CAM_Table3));
                }
                if (proj.MyCAM.FileCAM.CAM_Camera_Objects.Entry.Count < ZFileConsts.AmountLimit_CAM_CAMERA_OBJECT)
                {
                    comboBoxType.Add(new NewEntryObjForListBox(GroupType.CAM_CAMERA_OBJECT, 0x00, LangText.AddNew_CAM_Camera_Object));
                }
                if (proj.MyCAM.FileCAM.CAM_Camera_SubParts.FullListToNodes.Count < ZFileConsts.AmountLimit_CAM_SUB_OBJECT)
                {
                    comboBoxType.Add(new NewEntryObjForListBox(GroupType.CAM_SUB_OBJECT, (byte)CamSubPartOnfsetID.CamPos, LangText.AddNew_CAM_Sub_Object_Pos));
                    comboBoxType.Add(new NewEntryObjForListBox(GroupType.CAM_SUB_OBJECT, (byte)CamSubPartOnfsetID.Target, LangText.AddNew_CAM_Sub_Object_Target));
                    comboBoxType.Add(new NewEntryObjForListBox(GroupType.CAM_SUB_OBJECT, (byte)CamSubPartOnfsetID.Roll, LangText.AddNew_CAM_Sub_Object_Roll));
                    comboBoxType.Add(new NewEntryObjForListBox(GroupType.CAM_SUB_OBJECT, (byte)CamSubPartOnfsetID.Fov, LangText.AddNew_CAM_Sub_Object_Fov));
                    comboBoxType.Add(new NewEntryObjForListBox(GroupType.CAM_SUB_OBJECT, (byte)CamSubPartOnfsetID.Frame, LangText.AddNew_CAM_Sub_Object_Frame));
                }
                if (proj.MyCAM.FileCAM.CAM_Table4.Lines.Count < ZFileConsts.AmountLimit_CAM_Table4)
                {
                    comboBoxType.Add(new NewEntryObjForListBox(GroupType.CAM_Table4, 0x00, LangText.AddNew_CAM_Table4));
                }
            }

            if (proj?.MyBLK?.FileBLK != null)
            {
                if (proj.MyBLK.FileBLK.BLK_Table1.Lines.Count < ZFileConsts.AmountLimit_BLK_Table1)
                {
                    comboBoxType.Add(new NewEntryObjForListBox(GroupType.BLK_Table1, 0x00, LangText.AddNew_BLK_Table1));
                }
                if (proj.MyBLK.FileBLK.BLK_Table2.Lines.Count < ZFileConsts.AmountLimit_BLK_Table2)
                {
                    comboBoxType.Add(new NewEntryObjForListBox(GroupType.BLK_Table2, 0x00, LangText.AddNew_BLK_Table2));
                }
                if (proj.MyBLK.FileBLK.BLK_Table3.Lines.Count < ZFileConsts.AmountLimit_BLK_Table3)
                {
                    comboBoxType.Add(new NewEntryObjForListBox(GroupType.BLK_Table3, 0x00, LangText.AddNew_BLK_Table3));
                }
            }


            if (comboBoxType.Count == 0)
            {
                comboBoxType.Add(new NewEntryObjForListBox(GroupType.NULL, 0x00, LangText.AddNew_None));
                EmptyMode = true;
                Amount = 0;
            }
        }

        private List<NewEntryObjForListBox> comboBoxType = null;

        private int SelectedIndex = 0;

        private bool EmptyMode = false;

        private int Amount = 1;

        private void RenderAddNewObjPopup()
        {
            TinyUtf16 refText = new TinyUtf16();

            void CloseThisPopup() 
            {
                ShowAddNewObjPopup = false;
                ImGui.CloseCurrentPopup();
            }

            var popupId = (refText + LangText.Popup_AddNewObj + "###AddNewObj").Text;
            if (!ImGui.IsPopupOpen(popupId)) { ImGui.OpenPopup(popupId); }

            //center window
            SysVector2 center = ImGui.GetMainViewport().GetCenter();
            ImGui.SetNextWindowPos(center, ImGuiCond.Appearing, new SysVector2(0.5f, 0.5f));

            //size
            ImGui.SetNextWindowSize(new SysVector2(-1, -1), ImGuiCond.Always);

            bool IsOpen = true;

            ImGui.PushFont(UtilityFont.mainFontBold);
            bool IsPopupModalOpen = ImGui.BeginPopupModal(popupId, ref IsOpen, ImGuiWindowFlags.NoResize | ImGuiWindowFlags.NoSavedSettings | ImGuiWindowFlags.Modal);
            ImGui.PopFont();

            if (IsOpen == false) { CloseThisPopup(); }

            if (IsPopupModalOpen)
            {
                float width = UtilityFont.AverageFontWidth * 87;
                if (width > ImGui.GetWindowViewport().Size.X) { width = ImGui.GetWindowViewport().Size.X - 22; }

                ImGui.PushStyleColor(ImGuiCol.PopupBg, ImGui.GetStyle().Colors[(int)ImGuiCol.FrameBg]);

                ImGui.BeginDisabled(EmptyMode);

                ImGui.TextWrapped(LangText.AddNewObj_Popup_TypeInfo);

                ImGui.SetNextItemWidth(width);
                if (ImGui.BeginCombo("##comboBoxType", comboBoxType[SelectedIndex].ToString(), ImGuiComboFlags.HeightLarge))
                {
                    for (int n = 0; n < comboBoxType.Count; n++)
                    {
                        bool IsSelected = (SelectedIndex == n);

                        // Renderiza cada item da lista
                        if (ImGui.Selectable(comboBoxType[n].ToString(), IsSelected))
                        {
                            SelectedIndex = n;
                        }

                        // Define o foco inicial no item selecionado quando abrir o combo
                        if (IsSelected)
                        {
                            ImGui.SetItemDefaultFocus();
                        }
                    }
                    ImGui.EndCombo(); // Sempre feche o BeginCombo
                }

                ImGui.Spacing();

                var InputIntFlags = ImGuiInputTextFlags.CharsDecimal;
                if (EmptyMode)
                {
                    InputIntFlags |= ImGuiInputTextFlags.ReadOnly;
                }

                var inputIntText = (refText + LangText.AddNewObj_Popup_AmountInfo + "###AddNewObjAmount").Text;
                ImGui.SetNextItemWidth(ImGui.CalcTextSize("0000").X + (UtilityFont.FontSize + (ImGui.GetStyle().ItemInnerSpacing.X * 4)) * 2);
                if (ImGui.InputInt(inputIntText, ref Amount, 1, 10, InputIntFlags))
                {
                    if (Amount < 1)
                    {
                        Amount = 1;
                    }
                    else if (Amount > 100)
                    {
                        Amount = 100;
                    }
                }

                ImGui.SameLine();

                ImGui.PushFont(UtilityFont.mainFontBold);

                ImGui.SetCursorPosX(width - (UtilityFont.AverageFontWidth * 44f));

                if (ImGui.Button((refText + LangText.AddNewObj_Popup_OK + "###AddNewObjButtonOK").Text, new SysVector2(UtilityFont.AverageFontWidth * 22f, 0)))
                {
                    OnClickOK();
                    CloseThisPopup();
                }
                ImGui.EndDisabled();

                ImGui.SameLine();

                if (ImGui.Button((refText + LangText.AddNewObj_Popup_Cancel + "###AddNewObjButtonCancel").Text, new SysVector2(UtilityFont.AverageFontWidth * 22f, 0))
                    || (ImGui.IsKeyPressed(ImGuiKey.Escape) && ImGui.IsKeyDown(ImGuiKey.LeftShift) == false))
                {
                    CloseThisPopup();
                }

                ImGui.PopStyleColor();
                ImGui.PopFont();
                ImGui.EndPopup();
            }
        }

        private void OnClickOK()
        {
            NewEntryObjForListBox gt = comboBoxType[SelectedIndex];

            if (gt.ID == GroupType.ETS)
            {
                List<ObjectNode> nodes = new List<ObjectNode>();
                for (int i = 0; i < Amount; i++)
                {
                    if (proj.MyETS.NodeETS.Items.Count + nodes.Count < ZFileConsts.AmountLimit_ETS)
                    {
                        ushort NewId = proj.MyETS.NodeETS.ChangeAmountMethods().AddNewLineID(gt.InitType);
                        ObjectNode o = ObjectNode.CreateNewInstance(GroupType.ETS, NewId, proj.MyETS.NodeETS);
                        nodes.Add(o);
                    }
                    else
                    {
                        break;
                    }
                }
                proj.MyETS.NodeETS.Items.AddRange(nodes);
            }

            else if (gt.ID == GroupType.ITA)
            {
                List<ObjectNode> nodes = new List<ObjectNode>();
                for (ushort i = 0; i < Amount; i++)
                {
                    if (proj.MySpecial.NodeITA.Items.Count + nodes.Count < ZFileConsts.AmountLimit_ITA)
                    {
                        ushort NewId = proj.MySpecial.NodeITA.ChangeAmountMethods().AddNewLineID(gt.InitType);
                        ObjectNode o = ObjectNode.CreateNewInstance(GroupType.ITA, NewId, proj.MySpecial.NodeITA);
                        nodes.Add(o);

                        proj.MySpecial.Extras.UpdateExtraNodes(NewId, proj.MySpecial.FileITA.GetSpecialType(NewId), SpecialFileFormat.ITA);
                    }
                    else
                    {
                        break;
                    }
                }
                proj.MySpecial.NodeITA.Items.AddRange(nodes);
            }

            else if (gt.ID == GroupType.AEV)
            {
                List<ObjectNode> nodes = new List<ObjectNode>();
                for (ushort i = 0; i < Amount; i++)
                {
                    if (proj.MySpecial.NodeAEV.Items.Count + nodes.Count < ZFileConsts.AmountLimit_AEV)
                    {
                        ushort NewId = proj.MySpecial.NodeAEV.ChangeAmountMethods().AddNewLineID(gt.InitType);
                        ObjectNode o = ObjectNode.CreateNewInstance(GroupType.AEV, NewId, proj.MySpecial.NodeAEV);
                        nodes.Add(o);

                        proj.MySpecial.Extras.UpdateExtraNodes(NewId, proj.MySpecial.FileAEV.GetSpecialType(NewId), SpecialFileFormat.AEV);
                    }
                    else
                    {
                        break;
                    }
                }
                proj.MySpecial.NodeAEV.Items.AddRange(nodes);
            }

            else if (gt.ID == GroupType.DSE)
            {
                List<ObjectNode> nodes = new List<ObjectNode>();
                for (int i = 0; i < Amount; i++)
                {
                    if (proj.MyDSE.NodeDSE.Items.Count + nodes.Count < ZFileConsts.AmountLimit_DSE)
                    {
                        ushort NewId = proj.MyDSE.NodeDSE.ChangeAmountMethods().AddNewLineID(gt.InitType);
                        ObjectNode o = ObjectNode.CreateNewInstance(GroupType.DSE, NewId, proj.MyDSE.NodeDSE);
                        nodes.Add(o);
                    }
                    else
                    {
                        break;
                    }
                }
                proj.MyDSE.NodeDSE.Items.AddRange(nodes);
            }

            else if (gt.ID == GroupType.FSE)
            {
                List<ObjectNode> nodes = new List<ObjectNode>();
                for (ushort i = 0; i < Amount; i++)
                {
                    if (proj.MyFSE.NodeFSE.Items.Count + nodes.Count < ZFileConsts.AmountLimit_FSE)
                    {
                        ushort NewId = proj.MyFSE.NodeFSE.ChangeAmountMethods().AddNewLineID(gt.InitType);
                        ObjectNode o = ObjectNode.CreateNewInstance(GroupType.FSE, NewId, proj.MyFSE.NodeFSE);
                        nodes.Add(o);
                    }
                    else
                    {
                        break;
                    }
                }
                proj.MyFSE.NodeFSE.Items.AddRange(nodes);
            }

            else if (gt.ID == GroupType.SAR)
            {
                List<ObjectNode> nodes = new List<ObjectNode>();
                for (ushort i = 0; i < Amount; i++)
                {
                    if (proj.MySAR.NodeSAR.Items.Count + nodes.Count < ZFileConsts.AmountLimit_SAR)
                    {
                        ushort NewId = proj.MySAR.NodeSAR.ChangeAmountMethods().AddNewLineID(gt.InitType);
                        ObjectNode o = ObjectNode.CreateNewInstance(GroupType.SAR, NewId, proj.MySAR.NodeSAR);
                        nodes.Add(o);
                    }
                    else
                    {
                        break;
                    }
                }
                proj.MySAR.NodeSAR.Items.AddRange(nodes);
            }

            else if (gt.ID == GroupType.EAR)
            {
                List<ObjectNode> nodes = new List<ObjectNode>();
                for (ushort i = 0; i < Amount; i++)
                {
                    if (proj.MyEAR.NodeEAR.Items.Count + nodes.Count < ZFileConsts.AmountLimit_EAR)
                    {
                        ushort NewId = proj.MyEAR.NodeEAR.ChangeAmountMethods().AddNewLineID(gt.InitType);
                        ObjectNode o = ObjectNode.CreateNewInstance(GroupType.EAR, NewId, proj.MyEAR.NodeEAR);
                        nodes.Add(o);
                    }
                    else
                    {
                        break;
                    }
                }
                proj.MyEAR.NodeEAR.Items.AddRange(nodes);
            }

            else if (gt.ID == GroupType.ESE)
            {
                List<ObjectNode> nodes = new List<ObjectNode>();
                for (ushort i = 0; i < Amount; i++)
                {
                    if (proj.MyESE.NodeESE.Items.Count + nodes.Count < ZFileConsts.AmountLimit_ESE)
                    {
                        ushort NewId = proj.MyESE.NodeESE.ChangeAmountMethods().AddNewLineID(gt.InitType);
                        ObjectNode o = ObjectNode.CreateNewInstance(GroupType.ESE, NewId, proj.MyESE.NodeESE);
                        nodes.Add(o);
                    }
                    else
                    {
                        break;
                    }
                }
                proj.MyESE.NodeESE.Items.AddRange(nodes);
            }

            else if (gt.ID == GroupType.EMI)
            {
                List<ObjectNode> nodes = new List<ObjectNode>();
                for (ushort i = 0; i < Amount; i++)
                {
                    if (proj.MyEMI.NodeEMI.Items.Count + nodes.Count < ZFileConsts.AmountLimit_EMI)
                    {
                        ushort NewId = proj.MyEMI.NodeEMI.ChangeAmountMethods().AddNewLineID(gt.InitType);
                        ObjectNode o = ObjectNode.CreateNewInstance(GroupType.EMI, NewId, proj.MyEMI.NodeEMI);
                        nodes.Add(o);
                    }
                    else
                    {
                        break;
                    }
                }
                proj.MyEMI.NodeEMI.Items.AddRange(nodes);
            }

            else if (gt.ID == GroupType.QUAD_CUSTOM)
            {
                List<ObjectNode> nodes = new List<ObjectNode>();
                for (ushort i = 0; i < Amount; i++)
                {
                    if (SceneManager.MyQuadCustom.NodeQuadCustom.Items.Count + nodes.Count < ZFileConsts.AmountLimit_QuadCustom)
                    {
                        ushort NewId = SceneManager.MyQuadCustom.NodeQuadCustom.ChangeAmountMethods().AddNewLineID(gt.InitType);
                        ObjectNode o = ObjectNode.CreateNewInstance(GroupType.QUAD_CUSTOM, NewId, SceneManager.MyQuadCustom.NodeQuadCustom);
                        nodes.Add(o);
                    }
                    else
                    {
                        break;
                    }
                }
                SceneManager.MyQuadCustom.NodeQuadCustom.Items.AddRange(nodes);
            }

            else if (gt.ID == GroupType.LIT_GROUPS)
            {
                List<ObjectNode> nodes = new List<ObjectNode>();
                for (ushort i = 0; i < Amount; i++)
                {
                    if (proj.MyLIT.NodeLIT_Groups.Items.Count + nodes.Count < ZFileConsts.AmountLimit_LIT_Groups)
                    {
                        ushort NewId = proj.MyLIT.NodeLIT_Groups.ChangeAmountMethods().AddNewLineID(gt.InitType);
                        ObjectNode o = ObjectNode.CreateNewInstance(GroupType.LIT_GROUPS, NewId, proj.MyLIT.NodeLIT_Groups);
                        nodes.Add(o);
                    }
                    else
                    {
                        break;
                    }
                }
                proj.MyLIT.NodeLIT_Groups.Items.AddRange(nodes);
            }

            else if (gt.ID == GroupType.LIT_ENTRYS)
            {
                List<ObjectNode> nodes = new List<ObjectNode>();
                for (ushort i = 0; i < Amount; i++)
                {
                    if (proj.MyLIT.NodeLIT_Entrys.Items.Count + nodes.Count < ZFileConsts.AmountLimit_LIT_Entrys)
                    {
                        ushort NewId = proj.MyLIT.NodeLIT_Entrys.ChangeAmountMethods().AddNewLineID(gt.InitType);
                        ObjectNode o = ObjectNode.CreateNewInstance(GroupType.LIT_ENTRYS, NewId, proj.MyLIT.NodeLIT_Entrys);
                        nodes.Add(o);
                    }
                    else
                    {
                        break;
                    }
                }
                proj.MyLIT.NodeLIT_Entrys.Items.AddRange(nodes);
            }

            else if (gt.ID == GroupType.EFF_Table0)
            {
                List<ObjectNode> nodes = new List<ObjectNode>();
                for (ushort i = 0; i < Amount; i++)
                {
                    if (proj.MyEFF.NodeEFF_Table0.Items.Count + nodes.Count < ZFileConsts.AmountLimit_EFF_Table0)
                    {
                        ushort NewId = proj.MyEFF.NodeEFF_Table0.ChangeAmountMethods().AddNewLineID(gt.InitType);
                        ObjectNode o = ObjectNode.CreateNewInstance(GroupType.EFF_Table0, NewId, proj.MyEFF.NodeEFF_Table0);
                        nodes.Add(o);
                    }
                    else
                    {
                        break;
                    }
                }
                proj.MyEFF.NodeEFF_Table0.Items.AddRange(nodes);
            }

            else if (gt.ID == GroupType.EFF_Table1)
            {
                List<ObjectNode> nodes = new List<ObjectNode>();
                for (ushort i = 0; i < Amount; i++)
                {
                    if (proj.MyEFF.NodeEFF_Table1.Items.Count + nodes.Count < ZFileConsts.AmountLimit_EFF_Table1)
                    {
                        ushort NewId = proj.MyEFF.NodeEFF_Table1.ChangeAmountMethods().AddNewLineID(gt.InitType);
                        ObjectNode o = ObjectNode.CreateNewInstance(GroupType.EFF_Table1, NewId, proj.MyEFF.NodeEFF_Table1);
                        nodes.Add(o);
                    }
                    else
                    {
                        break;
                    }
                }
                proj.MyEFF.NodeEFF_Table1.Items.AddRange(nodes);
            }

            else if (gt.ID == GroupType.EFF_Table2)
            {
                List<ObjectNode> nodes = new List<ObjectNode>();
                for (ushort i = 0; i < Amount; i++)
                {
                    if (proj.MyEFF.NodeEFF_Table2.Items.Count + nodes.Count < ZFileConsts.AmountLimit_EFF_Table2)
                    {
                        ushort NewId = proj.MyEFF.NodeEFF_Table2.ChangeAmountMethods().AddNewLineID(gt.InitType);
                        ObjectNode o = ObjectNode.CreateNewInstance(GroupType.EFF_Table2, NewId, proj.MyEFF.NodeEFF_Table2);
                        nodes.Add(o);
                    }
                    else
                    {
                        break;
                    }
                }
                proj.MyEFF.NodeEFF_Table2.Items.AddRange(nodes);
            }

            else if (gt.ID == GroupType.EFF_Table3)
            {
                List<ObjectNode> nodes = new List<ObjectNode>();
                for (ushort i = 0; i < Amount; i++)
                {
                    if (proj.MyEFF.NodeEFF_Table3.Items.Count + nodes.Count < ZFileConsts.AmountLimit_EFF_Table3)
                    {
                        ushort NewId = proj.MyEFF.NodeEFF_Table3.ChangeAmountMethods().AddNewLineID(gt.InitType);
                        ObjectNode o = ObjectNode.CreateNewInstance(GroupType.EFF_Table3, NewId, proj.MyEFF.NodeEFF_Table3);
                        nodes.Add(o);
                    }
                    else
                    {
                        break;
                    }
                }
                proj.MyEFF.NodeEFF_Table3.Items.AddRange(nodes);
            }

            else if (gt.ID == GroupType.EFF_Table4)
            {
                List<ObjectNode> nodes = new List<ObjectNode>();
                for (ushort i = 0; i < Amount; i++)
                {
                    if (proj.MyEFF.NodeEFF_Table4.Items.Count + nodes.Count < ZFileConsts.AmountLimit_EFF_Table4)
                    {
                        ushort NewId = proj.MyEFF.NodeEFF_Table4.ChangeAmountMethods().AddNewLineID(gt.InitType);
                        ObjectNode o = ObjectNode.CreateNewInstance(GroupType.EFF_Table4, NewId, proj.MyEFF.NodeEFF_Table4);
                        nodes.Add(o);
                    }
                    else
                    {
                        break;
                    }
                }
                proj.MyEFF.NodeEFF_Table4.Items.AddRange(nodes);
            }

            else if (gt.ID == GroupType.EFF_Table6)
            {
                List<ObjectNode> nodes = new List<ObjectNode>();
                for (ushort i = 0; i < Amount; i++)
                {
                    if (proj.MyEFF.NodeEFF_Table6.Items.Count + nodes.Count < ZFileConsts.AmountLimit_EFF_Table6)
                    {
                        ushort NewId = proj.MyEFF.NodeEFF_Table6.ChangeAmountMethods().AddNewLineID(gt.InitType);
                        ObjectNode o = ObjectNode.CreateNewInstance(GroupType.EFF_Table6, NewId, proj.MyEFF.NodeEFF_Table6);
                        nodes.Add(o);
                    }
                    else
                    {
                        break;
                    }
                }
                proj.MyEFF.NodeEFF_Table6.Items.AddRange(nodes);
            }

            else if (gt.ID == GroupType.EFF_Table9)
            {
                List<ObjectNode> nodes = new List<ObjectNode>();
                for (ushort i = 0; i < Amount; i++)
                {
                    if (proj.MyEFF.NodeEFF_Table9.Items.Count + nodes.Count < ZFileConsts.AmountLimit_EFF_Table9_entry)
                    {
                        ushort NewId = proj.MyEFF.NodeEFF_Table9.ChangeAmountMethods().AddNewLineID(gt.InitType);
                        ObjectNode o = ObjectNode.CreateNewInstance(GroupType.EFF_Table9, NewId, proj.MyEFF.NodeEFF_Table9);
                        nodes.Add(o);
                    }
                    else
                    {
                        break;
                    }
                }
                proj.MyEFF.NodeEFF_Table9.Items.AddRange(nodes);
            }

            else if (gt.ID == GroupType.EFF_Table7_Effect_0)
            {
                List<ObjectNode> nodes = new List<ObjectNode>();
                for (ushort i = 0; i < Amount; i++)
                {
                    if (proj.MyEFF.NodeEFF_Table7_Effect_0.Items.Count + nodes.Count < ZFileConsts.AmountLimit_EFF_Table7and8)
                    {
                        ushort NewId = proj.MyEFF.NodeEFF_Table7_Effect_0.ChangeAmountMethods().AddNewLineID(gt.InitType);
                        ObjectNode o = ObjectNode.CreateNewInstance(GroupType.EFF_Table7_Effect_0, NewId, proj.MyEFF.NodeEFF_Table7_Effect_0);
                        nodes.Add(o);
                    }
                    else
                    {
                        break;
                    }
                }
                proj.MyEFF.NodeEFF_Table7_Effect_0.Items.AddRange(nodes);
            }

            else if (gt.ID == GroupType.EFF_Table8_Effect_1)
            {
                List<ObjectNode> nodes = new List<ObjectNode>();
                for (ushort i = 0; i < Amount; i++)
                {
                    if (proj.MyEFF.NodeEFF_Table8_Effect_1.Items.Count + nodes.Count < ZFileConsts.AmountLimit_EFF_Table7and8)
                    {
                        ushort NewId = proj.MyEFF.NodeEFF_Table8_Effect_1.ChangeAmountMethods().AddNewLineID(gt.InitType);
                        ObjectNode o = ObjectNode.CreateNewInstance(GroupType.EFF_Table8_Effect_1, NewId, proj.MyEFF.NodeEFF_Table8_Effect_1);
                        nodes.Add(o);
                    }
                    else
                    {
                        break;
                    }
                }
                proj.MyEFF.NodeEFF_Table8_Effect_1.Items.AddRange(nodes);
            }

            else if (gt.ID == GroupType.EFF_EffectEntry)
            {
                List<ObjectNode> nodes = new List<ObjectNode>();
                for (ushort i = 0; i < Amount; i++)
                {
                    if (proj.MyEFF.NodeEFF_EffectEntry.Items.Count + nodes.Count < ZFileConsts.AmountLimit_EFF_EffectEntry)
                    {
                        ushort NewId = proj.MyEFF.NodeEFF_EffectEntry.ChangeAmountMethods().AddNewLineID(gt.InitType);
                        ObjectNode o = ObjectNode.CreateNewInstance(GroupType.EFF_EffectEntry, NewId, proj.MyEFF.NodeEFF_EffectEntry);
                        nodes.Add(o);
                    }
                    else
                    {
                        break;
                    }
                }
                proj.MyEFF.NodeEFF_EffectEntry.Items.AddRange(nodes);
            }

            else if (gt.ID == GroupType.BLK_Table1) 
            {
                List<ObjectNode> nodes = new List<ObjectNode>();
                for (ushort i = 0; i < Amount; i++)
                {
                    if (proj.MyBLK.NodeBLK_Table1.Items.Count + nodes.Count < ZFileConsts.AmountLimit_BLK_Table1)
                    {
                        ushort NewId = proj.MyBLK.NodeBLK_Table1.ChangeAmountMethods().AddNewLineID(gt.InitType);
                        ObjectNode o = ObjectNode.CreateNewInstance(GroupType.BLK_Table1, NewId, proj.MyBLK.NodeBLK_Table1);
                        nodes.Add(o);
                    }
                    else
                    {
                        break;
                    }
                }
                proj.MyBLK.NodeBLK_Table1.Items.AddRange(nodes);
            }

            else if (gt.ID == GroupType.BLK_Table2)
            {
                List<ObjectNode> nodes = new List<ObjectNode>();
                for (ushort i = 0; i < Amount; i++)
                {
                    if (proj.MyBLK.NodeBLK_Table2.Items.Count + nodes.Count < ZFileConsts.AmountLimit_BLK_Table2)
                    {
                        ushort NewId = proj.MyBLK.NodeBLK_Table2.ChangeAmountMethods().AddNewLineID(gt.InitType);
                        ObjectNode o = ObjectNode.CreateNewInstance(GroupType.BLK_Table2, NewId, proj.MyBLK.NodeBLK_Table2);
                        nodes.Add(o);
                    }
                    else
                    {
                        break;
                    }
                }
                proj.MyBLK.NodeBLK_Table2.Items.AddRange(nodes);
            }

            else if (gt.ID == GroupType.BLK_Table3)
            {
                List<ObjectNode> nodes = new List<ObjectNode>();
                for (ushort i = 0; i < Amount; i++)
                {
                    if (proj.MyBLK.NodeBLK_Table3.Items.Count + nodes.Count < ZFileConsts.AmountLimit_BLK_Table3)
                    {
                        ushort NewId = proj.MyBLK.NodeBLK_Table3.ChangeAmountMethods().AddNewLineID(gt.InitType);
                        ObjectNode o = ObjectNode.CreateNewInstance(GroupType.BLK_Table3, NewId, proj.MyBLK.NodeBLK_Table3);
                        nodes.Add(o);
                    }
                    else
                    {
                        break;
                    }
                }
                proj.MyBLK.NodeBLK_Table3.Items.AddRange(nodes);
            }

            else if (gt.ID == GroupType.CAM_Table1)
            {
                List<ObjectNode> nodes = new List<ObjectNode>();
                for (ushort i = 0; i < Amount; i++)
                {
                    if (proj.MyCAM.NodeCAM_Table1.Items.Count + nodes.Count < ZFileConsts.AmountLimit_CAM_Table1)
                    {
                        ushort NewId = proj.MyCAM.NodeCAM_Table1.ChangeAmountMethods().AddNewLineID(gt.InitType);
                        ObjectNode o = ObjectNode.CreateNewInstance(GroupType.CAM_Table1, NewId, proj.MyCAM.NodeCAM_Table1);
                        nodes.Add(o);
                    }
                    else
                    {
                        break;
                    }
                }
                proj.MyCAM.NodeCAM_Table1.Items.AddRange(nodes);
            }

            else if (gt.ID == GroupType.CAM_Table2)
            {
                List<ObjectNode> nodes = new List<ObjectNode>();
                for (ushort i = 0; i < Amount; i++)
                {
                    if (proj.MyCAM.NodeCAM_Table2.Items.Count + nodes.Count < ZFileConsts.AmountLimit_CAM_Table2)
                    {
                        ushort NewId = proj.MyCAM.NodeCAM_Table2.ChangeAmountMethods().AddNewLineID(gt.InitType);
                        ObjectNode o = ObjectNode.CreateNewInstance(GroupType.CAM_Table2, NewId, proj.MyCAM.NodeCAM_Table2);
                        nodes.Add(o);
                    }
                    else
                    {
                        break;
                    }
                }
                proj.MyCAM.NodeCAM_Table2.Items.AddRange(nodes);
            }

            else if (gt.ID == GroupType.CAM_TRIGGERZONE_POINT)
            {
                List<ObjectNode> nodes = new List<ObjectNode>();
                for (ushort i = 0; i < Amount; i++)
                {
                    if (proj.MyCAM.NodeCAM_TriggerZonePoints.Items.Count + nodes.Count < ZFileConsts.AmountLimit_CAM_TRIGGERZONE_POINT)
                    {
                        ushort NewId = proj.MyCAM.NodeCAM_TriggerZonePoints.ChangeAmountMethods().AddNewLineID(gt.InitType);
                        ObjectNode o = ObjectNode.CreateNewInstance(GroupType.CAM_TRIGGERZONE_POINT, NewId, proj.MyCAM.NodeCAM_TriggerZonePoints);
                        nodes.Add(o);
                    }
                    else
                    {
                        break;
                    }
                }
                proj.MyCAM.NodeCAM_TriggerZonePoints.Items.AddRange(nodes);
            }

            else if (gt.ID == GroupType.CAM_Table3)
            {
                List<ObjectNode> nodes = new List<ObjectNode>();
                for (ushort i = 0; i < Amount; i++)
                {
                    if (proj.MyCAM.NodeCAM_Table3.Items.Count + nodes.Count < ZFileConsts.AmountLimit_CAM_Table3)
                    {
                        ushort NewId = proj.MyCAM.NodeCAM_Table3.ChangeAmountMethods().AddNewLineID(gt.InitType);
                        ObjectNode o = ObjectNode.CreateNewInstance(GroupType.CAM_Table3, NewId, proj.MyCAM.NodeCAM_Table3);
                        nodes.Add(o);
                    }
                    else
                    {
                        break;
                    }
                }
                proj.MyCAM.NodeCAM_Table3.Items.AddRange(nodes);
            }

            else if (gt.ID == GroupType.CAM_CAMERA_OBJECT)
            {
                List<ObjectNode> nodes = new List<ObjectNode>();
                for (ushort i = 0; i < Amount; i++)
                {
                    if (proj.MyCAM.NodeCAM_Camera_Objects.Items.Count + nodes.Count < ZFileConsts.AmountLimit_CAM_CAMERA_OBJECT)
                    {
                        ushort NewId = proj.MyCAM.NodeCAM_Camera_Objects.ChangeAmountMethods().AddNewLineID(gt.InitType);
                        ObjectNode o = ObjectNode.CreateNewInstance(GroupType.CAM_CAMERA_OBJECT, NewId, proj.MyCAM.NodeCAM_Camera_Objects);
                        nodes.Add(o);
                    }
                    else
                    {
                        break;
                    }
                }
                proj.MyCAM.NodeCAM_Camera_Objects.Items.AddRange(nodes);
            }

            else if (gt.ID == GroupType.CAM_SUB_OBJECT)
            {
                List<ObjectNode> nodes = new List<ObjectNode>();
                for (ushort i = 0; i < Amount; i++)
                {
                    if (proj.MyCAM.NodeCAM_Sub_Objects.Items.Count + nodes.Count < ZFileConsts.AmountLimit_CAM_SUB_OBJECT)
                    {
                        ushort NewId = proj.MyCAM.NodeCAM_Sub_Objects.ChangeAmountMethods().AddNewLineID(gt.InitType);
                        ObjectNode o = ObjectNode.CreateNewInstance(GroupType.CAM_SUB_OBJECT, NewId, proj.MyCAM.NodeCAM_Sub_Objects);
                        nodes.Add(o);
                    }
                    else
                    {
                        break;
                    }
                }
                proj.MyCAM.NodeCAM_Sub_Objects.Items.AddRange(nodes);
            }

            else if (gt.ID == GroupType.CAM_Table4)
            {
                List<ObjectNode> nodes = new List<ObjectNode>();
                for (ushort i = 0; i < Amount; i++)
                {
                    if (proj.MyCAM.NodeCAM_Table4.Items.Count + nodes.Count < ZFileConsts.AmountLimit_CAM_Table4)
                    {
                        ushort NewId = proj.MyCAM.NodeCAM_Table4.ChangeAmountMethods().AddNewLineID(gt.InitType);
                        ObjectNode o = ObjectNode.CreateNewInstance(GroupType.CAM_Table4, NewId, proj.MyCAM.NodeCAM_Table4);
                        nodes.Add(o);
                    }
                    else
                    {
                        break;
                    }
                }
                proj.MyCAM.NodeCAM_Table4.Items.AddRange(nodes);
            }

            Viewport3D.UpdateSceneGL();
        }
    }
}
