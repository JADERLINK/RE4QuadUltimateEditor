using Archives.AProject;
using GuiControl.Utility;
using ImGuiNET;
using Re4QuadLangSRC;
using Re4QuadSRC.Enums;
using RE4QuadUltimateEditor;
using SimpleEndianBinaryIO;

namespace GuiControl.Controls.SubMenuStrip
{
    public static class FileMenuStrip
    {
        public static void Draw()
        {
            //FILE BUTTON
            if (ImGui.BeginMenu(LangText.Menu_File))
            {
                // fazendo ainda
                if (ImGui.BeginMenu(LangText.Menu_File_Project))
                {
                    if (ImGui.BeginMenu(LangText.Menu_File_Project_New)) 
                    {
                        if (ImGui.MenuItem(LangText.Menu_File_Project_New_ALL))
                        {
                            ProjectManager.AddNewProject_ALL_VERSION();
                        }

                        if (ImGui.MenuItem(LangText.Menu_File_Project_New_BIG_ENDIAN))
                        {
                            ProjectManager.AddNewProject_BIG_ENDIAN();
                        }

                        if (ImGui.MenuItem(LangText.Menu_File_Project_New_V2007_PS2))
                        {
                            ProjectManager.AddNewProject_V2007_PS2();
                        }

                        if (ImGui.MenuItem(LangText.Menu_File_Project_New_UHD_VR))
                        {
                            ProjectManager.AddNewProject_UHD_VR();
                        }

                        if (ImGui.MenuItem(LangText.Menu_File_Project_New_PS4_NS))
                        {
                            ProjectManager.AddNewProject_PS4_NS();
                        }

                        ImGui.EndMenu();
                    }

                    if (ImGui.BeginMenu(LangText.Menu_File_Project_Open))
                    {
                        if (ImGui.MenuItem(LangText.Menu_File_Project_Open_BIG_ENDIAN))
                        {
                            SceneManager.MyFileManagementMenu.MenuItem_Open_Project_IDXBIG_Click();
                        }

                        if (ImGui.MenuItem(LangText.Menu_File_Project_Open_V2007_PS2))
                        {
                            SceneManager.MyFileManagementMenu.MenuItem_Open_Project_IDXJ_2007PS2_Click();
                        }

                        if (ImGui.MenuItem(LangText.Menu_File_Project_Open_UHD))
                        {
                            SceneManager.MyFileManagementMenu.MenuItem_Open_Project_IDXJ_UHD_Click();
                        }

                        if (ImGui.MenuItem(LangText.Menu_File_Project_Open_PS4_NS))
                        {
                            SceneManager.MyFileManagementMenu.MenuItem_Open_Project_IDXJ_PS4NS_Click();
                        }

                        if (ImGui.MenuItem(LangText.Menu_File_Project_Open_RE4OGVR))
                        {
                            SceneManager.MyFileManagementMenu.MenuItem_Open_Project_IDXRE4VRDAS_Click();
                        }

                        ImGui.EndMenu();
                    }
                    
                    ImGui.TextDisabled("--------------");

                    if (ImGui.BeginMenu(LangText.Menu_File_Project_SaveAllFiles))
                    {
                        if (ImGui.MenuItem(LangText.Menu_File_Project_SaveAllFiles_SelectedProject, SceneManager.SelectedProject != null))
                        {
                            SceneManager.MyFileManagementMenu.MenuItem_Project_SaveAllFiles_SelectedProject_Click();
                        }

                        if (ImGui.MenuItem(LangText.Menu_File_Project_SaveAllFiles_AllProjects, SceneManager.ProjectsDic.Count > 0 
                            || SceneManager.MyESL.FileESL != null || SceneManager.MyQuadCustom.FileQuadCustom != null))
                        {
                            SceneManager.MyFileManagementMenu.MenuItem_Project_SaveAllFiles_AllProjects_Click();
                        }

                        ImGui.EndMenu();
                    }

                    if (ImGui.BeginMenu(LangText.Menu_File_Project_Repack))
                    {
                        if (ImGui.MenuItem(LangText.Menu_File_Project_Repack_SelectedProject, SceneManager.SelectedProject != null && SceneManager.SelectedProject.ProjectType.Origin == ProjectOrigin.OpenWithSource))
                        {
                            SceneManager.MyFileManagementMenu.MenuItem_Project_Repack_SelectedProject_Click();
                        }

                        if (ImGui.MenuItem(LangText.Menu_File_Project_Repack_AllProjects, SceneManager.ProjectsDic.Count > 0))
                        {
                            SceneManager.MyFileManagementMenu.MenuItem_Project_Repack_AllProjects_Click();
                        }

                        ImGui.EndMenu();
                    }

                    ImGui.TextDisabled("--------------");

                    if (ImGui.BeginMenu(LangText.Menu_File_Project_Remove))
                    {
                        if (ImGui.MenuItem(LangText.Menu_File_Project_Remove_Selected, SceneManager.SelectedProject != null))
                        {
                            ProjectManager.RemoveSelectedProject();
                        }

                        ImGui.EndMenu();
                    }

                    ImGui.EndMenu();
                }

                ImGui.TextDisabled("--------------");

                //------------
                //NEW OPTION
                //------------
                if (ImGui.BeginMenu(LangText.Menu_File_New))
                {
                    if (SceneManager.SelectedProject == null)
                    {
                        Menu_File_New_NoneProject();
                    }
                    else if (SceneManager.SelectedProject != null)
                    {
                        if (SceneManager.SelectedProject.ProjectType.Version == ProjectVersion.ALL_VERSION)
                        {
                            Menu_File_New_ALL();
                        }
                        else if (SceneManager.SelectedProject.ProjectType.Version == ProjectVersion.BIG_ENDIAN)
                        {
                            Menu_File_New_BIG_ENDIAN();
                        }
                        else if (SceneManager.SelectedProject.ProjectType.Version == ProjectVersion.V2007_PS2)
                        {
                            Menu_File_New_2007PS2();
                        }
                        else if (SceneManager.SelectedProject.ProjectType.Version == ProjectVersion.UHD_VR)
                        {
                            Menu_File_New_UHD_VR();
                        }
                        else if (SceneManager.SelectedProject.ProjectType.Version == ProjectVersion.PS4_NS)
                        {
                            Menu_File_New_PS4_NS();
                        }
                    }

                    ImGui.EndMenu();
                }


                //------------
                //OPEN OPTION
                //------------
                if (ImGui.BeginMenu(LangText.Menu_File_Open))
                {
                    if (SceneManager.SelectedProject == null)
                    {
                        Menu_File_Open_NoneProject();
                    }
                    else if (SceneManager.SelectedProject != null)
                    {
                        if (SceneManager.SelectedProject.ProjectType.Version == ProjectVersion.ALL_VERSION)
                        {
                            Menu_File_Open_ALL();
                        }
                        else if (SceneManager.SelectedProject.ProjectType.Version == ProjectVersion.BIG_ENDIAN)
                        {
                            Menu_File_Open_BIG_ENDIAN();
                        }
                        else if (SceneManager.SelectedProject.ProjectType.Version == ProjectVersion.V2007_PS2)
                        {
                            Menu_File_Open_2007PS2();
                        }
                        else if (SceneManager.SelectedProject.ProjectType.Version == ProjectVersion.UHD_VR)
                        {
                            Menu_File_Open_UHD_VR();
                        }
                        else if (SceneManager.SelectedProject.ProjectType.Version == ProjectVersion.PS4_NS)
                        {
                            Menu_File_Open_PS4_NS();
                        }
                    }

                    ImGui.EndMenu();
                }

                ImGui.TextDisabled("--------------");

                //------------
                //SAVE OPTION
                //------------
                if (ImGui.BeginMenu(LangText.Menu_File_Save))
                {
                    #region Nomes
                    string MenuItemSaveETS_Text;
                    if (SceneManager.SelectedProject?.MyETS?.FileETS != null && SceneManager.SelectedProject.MyETS.FileETS.GetRe4Version == IsRe4Version3.V2007PS2)
                    {
                        MenuItemSaveETS_Text = (LangText.Menu_File_Save_ETS_2007PS2);
                    }
                    else if (SceneManager.SelectedProject?.MyETS?.FileETS != null && SceneManager.SelectedProject.MyETS.FileETS.GetRe4Version == IsRe4Version3.UHD_PS4NS)
                    {
                        MenuItemSaveETS_Text = (LangText.Menu_File_Save_ETS_UHD_PS4NS);
                    }
                    else if (SceneManager.SelectedProject?.MyETS?.FileETS != null && SceneManager.SelectedProject.MyETS.FileETS.GetRe4Version == IsRe4Version3.BIG_ENDIAN)
                    {
                        MenuItemSaveETS_Text = (LangText.Menu_File_SaveAs_ETS_BIG_ENDIAN);
                    }
                    else
                    {
                        MenuItemSaveETS_Text = (LangText.Menu_File_Save_ETS);
                    }

                    string MenuItemSaveITA_Text;
                    if (SceneManager.SelectedProject?.MySpecial?.FileITA != null && SceneManager.SelectedProject.MySpecial.FileITA.GetRe4Version == IsRe4Version4.PS4NS)
                    {
                        MenuItemSaveITA_Text = (LangText.Menu_File_Save_ITA_PS4NS);
                    }
                    else if (SceneManager.SelectedProject?.MySpecial?.FileITA != null && SceneManager.SelectedProject.MySpecial.FileITA.GetRe4Version == IsRe4Version4.V2007PS2)
                    {
                        MenuItemSaveITA_Text = (LangText.Menu_File_Save_ITA_2007PS2);
                    }
                    else if (SceneManager.SelectedProject?.MySpecial?.FileITA != null && SceneManager.SelectedProject.MySpecial.FileITA.GetRe4Version == IsRe4Version4.UHD)
                    {
                        MenuItemSaveITA_Text = (LangText.Menu_File_Save_ITA_UHD);
                    }
                    else if (SceneManager.SelectedProject?.MySpecial?.FileITA != null && SceneManager.SelectedProject.MySpecial.FileITA.GetRe4Version == IsRe4Version4.BIG_ENDIAN)
                    {
                        MenuItemSaveITA_Text = (LangText.Menu_File_Save_ITA_BIG_ENDIAN);
                    }
                    else
                    {
                        MenuItemSaveITA_Text = (LangText.Menu_File_Save_ITA);
                    }

                    string MenuItemSaveAEV_Text;
                    if (SceneManager.SelectedProject?.MySpecial?.FileAEV != null && SceneManager.SelectedProject.MySpecial.FileAEV.GetRe4Version == IsRe4Version4.PS4NS)
                    {
                        MenuItemSaveAEV_Text = (LangText.Menu_File_Save_AEV_PS4NS);
                    }
                    else if (SceneManager.SelectedProject?.MySpecial?.FileAEV != null && SceneManager.SelectedProject.MySpecial.FileAEV.GetRe4Version == IsRe4Version4.V2007PS2)
                    {
                        MenuItemSaveAEV_Text = (LangText.Menu_File_Save_AEV_2007PS2);
                    }
                    else if (SceneManager.SelectedProject?.MySpecial?.FileAEV != null && SceneManager.SelectedProject.MySpecial.FileAEV.GetRe4Version == IsRe4Version4.UHD)
                    {
                        MenuItemSaveAEV_Text = (LangText.Menu_File_Save_AEV_UHD);
                    }
                    else if (SceneManager.SelectedProject?.MySpecial?.FileAEV != null && SceneManager.SelectedProject.MySpecial.FileAEV.GetRe4Version == IsRe4Version4.BIG_ENDIAN)
                    {
                        MenuItemSaveAEV_Text = (LangText.Menu_File_Save_AEV_BIG_ENDIAN);
                    }
                    else
                    {
                        MenuItemSaveAEV_Text = (LangText.Menu_File_Save_AEV);
                    }

                    string MenuItemSaveEMI_Text;
                    if (SceneManager.SelectedProject?.MyEMI?.FileEMI != null && SceneManager.SelectedProject.MyEMI.FileEMI.GetRe4Version == IsRe4Version3.V2007PS2)
                    {
                        MenuItemSaveEMI_Text = (LangText.Menu_File_Save_EMI_2007PS2);
                    }
                    else if (SceneManager.SelectedProject?.MyEMI?.FileEMI != null && SceneManager.SelectedProject.MyEMI.FileEMI.GetRe4Version == IsRe4Version3.UHD_PS4NS)
                    {
                        MenuItemSaveEMI_Text = (LangText.Menu_File_Save_EMI_UHD_PS4NS);
                    }
                    else if (SceneManager.SelectedProject?.MyEMI?.FileEMI != null && SceneManager.SelectedProject.MyEMI.FileEMI.GetRe4Version == IsRe4Version3.BIG_ENDIAN)
                    {
                        MenuItemSaveEMI_Text = (LangText.Menu_File_Save_EMI_BIG_ENDIAN);
                    }
                    else
                    {
                        MenuItemSaveEMI_Text = (LangText.Menu_File_Save_EMI);
                    }

                    string MenuItemSaveESE_Text;
                    if (SceneManager.SelectedProject?.MyESE?.FileESE != null && SceneManager.SelectedProject.MyESE.FileESE.GetRe4Version == IsRe4Version3.V2007PS2)
                    {
                        MenuItemSaveESE_Text = (LangText.Menu_File_Save_ESE_2007PS2);
                    }
                    else if (SceneManager.SelectedProject?.MyESE?.FileESE != null && SceneManager.SelectedProject.MyESE.FileESE.GetRe4Version == IsRe4Version3.UHD_PS4NS)
                    {
                        MenuItemSaveESE_Text = (LangText.Menu_File_Save_ESE_UHD_PS4NS);
                    }
                    else if (SceneManager.SelectedProject?.MyESE?.FileESE != null && SceneManager.SelectedProject.MyESE.FileESE.GetRe4Version == IsRe4Version3.BIG_ENDIAN)
                    {
                        MenuItemSaveESE_Text = (LangText.Menu_File_Save_ESE_BIG_ENDIAN);
                    }
                    else
                    {
                        MenuItemSaveESE_Text = (LangText.Menu_File_Save_ESE);
                    }

                    string MenuItemSaveLIT_Text;
                    if (SceneManager.SelectedProject?.MyLIT?.FileLIT != null && SceneManager.SelectedProject.MyLIT.FileLIT.GetRe4Version == IsRe4Version3.V2007PS2)
                    {
                        MenuItemSaveLIT_Text = (LangText.Menu_File_Save_LIT_2007PS2);
                    }
                    else if (SceneManager.SelectedProject?.MyLIT?.FileLIT != null && SceneManager.SelectedProject.MyLIT.FileLIT.GetRe4Version == IsRe4Version3.UHD_PS4NS)
                    {
                        MenuItemSaveLIT_Text = (LangText.Menu_File_Save_LIT_UHD_PS4NS);
                    }
                    else if (SceneManager.SelectedProject?.MyLIT?.FileLIT != null && SceneManager.SelectedProject.MyLIT.FileLIT.GetRe4Version == IsRe4Version3.BIG_ENDIAN)
                    {
                        MenuItemSaveLIT_Text = (LangText.Menu_File_Save_LIT_BIG_ENDIAN);
                    }
                    else
                    {
                        MenuItemSaveLIT_Text = (LangText.Menu_File_Save_LIT);
                    }

                    string MenuItemSaveEFFBLOB_Text;
                    if (SceneManager.SelectedProject?.MyEFF?.FileEFF != null && SceneManager.SelectedProject.MyEFF.FileEFF.Endian == Endianness.LittleEndian)
                    {
                        MenuItemSaveEFFBLOB_Text = (LangText.Menu_File_Save_EFFBLOB_LITTLE_ENDIAN);
                    }
                    else if (SceneManager.SelectedProject?.MyEFF?.FileEFF != null && SceneManager.SelectedProject.MyEFF.FileEFF.Endian == Endianness.BigEndian)
                    {
                        MenuItemSaveEFFBLOB_Text = (LangText.Menu_File_Save_EFFBLOB_BIG_ENDIAN);
                    }
                    else
                    {
                        MenuItemSaveEFFBLOB_Text = (LangText.Menu_File_Save_EFFBLOB);
                    }

                    string MenuItemSaveESL_Text;
                    if (SceneManager.MyESL.FileESL != null && SceneManager.MyESL.FileESL.GetEndianness == Endianness.LittleEndian)
                    {
                        MenuItemSaveESL_Text = (LangText.Menu_File_Save_ESL_LITTLE_ENDIAN);
                    }
                    else if (SceneManager.MyESL.FileESL != null && SceneManager.MyESL.FileESL.GetEndianness == Endianness.BigEndian)
                    {
                        MenuItemSaveESL_Text = (LangText.Menu_File_Save_ESL_BIG_ENDIAN);
                    }
                    else
                    {
                        MenuItemSaveESL_Text = (LangText.Menu_File_Save_ESL);
                    }

                    string MenuItemSaveDSE_Text;
                    if (SceneManager.SelectedProject?.MyDSE?.FileDSE != null && SceneManager.SelectedProject.MyDSE.FileDSE.GetEndianness == Endianness.LittleEndian)
                    {
                        MenuItemSaveDSE_Text = (LangText.Menu_File_Save_DSE_LITTLE_ENDIAN);
                    }
                    else if (SceneManager.SelectedProject?.MyDSE?.FileDSE != null && SceneManager.SelectedProject.MyDSE.FileDSE.GetEndianness == Endianness.BigEndian)
                    {
                        MenuItemSaveDSE_Text = (LangText.Menu_File_Save_DSE_BIG_ENDIAN);
                    }
                    else
                    {
                        MenuItemSaveDSE_Text = (LangText.Menu_File_Save_DSE);
                    }

                    string MenuItemSaveFSE_Text;
                    if (SceneManager.SelectedProject?.MyFSE?.FileFSE != null && SceneManager.SelectedProject.MyFSE.FileFSE.GetEndianness == Endianness.LittleEndian)
                    {
                        MenuItemSaveFSE_Text = (LangText.Menu_File_Save_FSE_LITTLE_ENDIAN);
                    }
                    else if (SceneManager.SelectedProject?.MyFSE?.FileFSE != null && SceneManager.SelectedProject.MyFSE.FileFSE.GetEndianness == Endianness.BigEndian)
                    {
                        MenuItemSaveFSE_Text = (LangText.Menu_File_Save_FSE_BIG_ENDIAN);
                    }
                    else
                    {
                        MenuItemSaveFSE_Text = (LangText.Menu_File_Save_FSE);
                    }

                    string MenuItemSaveSAR_Text;
                    if (SceneManager.SelectedProject?.MySAR?.FileSAR != null && SceneManager.SelectedProject.MySAR.FileSAR.GetEndianness == Endianness.LittleEndian)
                    {
                        MenuItemSaveSAR_Text = (LangText.Menu_File_Save_SAR_LITTLE_ENDIAN);
                    }
                    else if (SceneManager.SelectedProject?.MySAR?.FileSAR != null && SceneManager.SelectedProject.MySAR.FileSAR.GetEndianness == Endianness.BigEndian)
                    {
                        MenuItemSaveSAR_Text = (LangText.Menu_File_Save_SAR_BIG_ENDIAN);
                    }
                    else
                    {
                        MenuItemSaveSAR_Text = (LangText.Menu_File_Save_SAR);
                    }

                    string MenuItemSaveEAR_Text;
                    if (SceneManager.SelectedProject?.MyEAR?.FileEAR != null && SceneManager.SelectedProject.MyEAR.FileEAR.GetEndianness == Endianness.LittleEndian)
                    {
                        MenuItemSaveEAR_Text = (LangText.Menu_File_Save_EAR_LITTLE_ENDIAN);
                    }
                    else if (SceneManager.SelectedProject?.MyEAR?.FileEAR != null && SceneManager.SelectedProject.MyEAR.FileEAR.GetEndianness == Endianness.BigEndian)
                    {
                        MenuItemSaveEAR_Text = (LangText.Menu_File_Save_EAR_BIG_ENDIAN);
                    }
                    else
                    {
                        MenuItemSaveEAR_Text = (LangText.Menu_File_Save_EAR);
                    }

                    string MenuItemSaveCAM_Text;
                    if (SceneManager.SelectedProject?.MyCAM?.FileCAM != null && SceneManager.SelectedProject.MyCAM.FileCAM.GetRe4Version == IsRe4Version4.PS4NS)
                    {
                        MenuItemSaveCAM_Text = (LangText.Menu_File_Save_CAM_PS4NS);
                    }
                    else if (SceneManager.SelectedProject?.MyCAM?.FileCAM != null && SceneManager.SelectedProject.MyCAM.FileCAM.GetRe4Version == IsRe4Version4.V2007PS2)
                    {
                        MenuItemSaveCAM_Text = (LangText.Menu_File_Save_CAM_2007PS2);
                    }
                    else if (SceneManager.SelectedProject?.MyCAM?.FileCAM != null && SceneManager.SelectedProject.MyCAM.FileCAM.GetRe4Version == IsRe4Version4.UHD)
                    {
                        MenuItemSaveCAM_Text = (LangText.Menu_File_Save_CAM_UHD);
                    }
                    else if (SceneManager.SelectedProject?.MyCAM?.FileCAM != null && SceneManager.SelectedProject.MyCAM.FileCAM.GetRe4Version == IsRe4Version4.BIG_ENDIAN)
                    {
                        MenuItemSaveCAM_Text = (LangText.Menu_File_Save_CAM_BIG_ENDIAN);
                    }
                    else
                    {
                        MenuItemSaveCAM_Text = (LangText.Menu_File_Save_CAM);
                    }

                    string MenuItemSaveBLK_Text;
                    if (SceneManager.SelectedProject?.MyBLK?.FileBLK != null && SceneManager.SelectedProject.MyBLK.FileBLK.GetRe4Version == IsRe4VersionBLK.PS4NS)
                    {
                        MenuItemSaveBLK_Text = (LangText.Menu_File_Save_BLK_PS4NS);
                    }
                    else if (SceneManager.SelectedProject?.MyBLK?.FileBLK != null && SceneManager.SelectedProject.MyBLK.FileBLK.GetRe4Version == IsRe4VersionBLK.UHD)
                    {
                        MenuItemSaveBLK_Text = (LangText.Menu_File_Save_BLK_UHD);
                    }
                    else if (SceneManager.SelectedProject?.MyBLK?.FileBLK != null && SceneManager.SelectedProject.MyBLK.FileBLK.GetRe4Version == IsRe4VersionBLK.BIG_ENDIAN)
                    {
                        MenuItemSaveBLK_Text = (LangText.Menu_File_Save_BLK_BIG_ENDIAN);
                    }
                    else
                    {
                        MenuItemSaveBLK_Text = (LangText.Menu_File_Save_BLK);
                    }
                    #endregion

                    if (ImGui.MenuItem(MenuItemSaveESL_Text, SceneManager.MyESL.FileESL != null))
                    {
                        SceneManager.MyFileManagementMenu.MenuItemSaveESL_Click();
                    }
                    if (SceneManager.SelectedProject != null)
                    {
                        if (ImGui.MenuItem(MenuItemSaveEFFBLOB_Text, SceneManager.SelectedProject?.MyEFF?.FileEFF != null))
                        {
                            SceneManager.MyFileManagementMenu.MenuItemSaveEFFBLOB_Click();
                        }
                        if (ImGui.MenuItem(MenuItemSaveDSE_Text, SceneManager.SelectedProject?.MyDSE?.FileDSE != null))
                        {
                            SceneManager.MyFileManagementMenu.MenuItemSaveDSE_Click();
                        }
                        if (ImGui.MenuItem(MenuItemSaveFSE_Text, SceneManager.SelectedProject?.MyFSE?.FileFSE != null))
                        {
                            SceneManager.MyFileManagementMenu.MenuItemSaveFSE_Click();
                        }
                        if (ImGui.MenuItem(MenuItemSaveSAR_Text, SceneManager.SelectedProject?.MySAR?.FileSAR != null))
                        {
                            SceneManager.MyFileManagementMenu.MenuItemSaveSAR_Click();
                        }
                        if (ImGui.MenuItem(MenuItemSaveEAR_Text, SceneManager.SelectedProject?.MyEAR?.FileEAR != null))
                        {
                            SceneManager.MyFileManagementMenu.MenuItemSaveEAR_Click();
                        }
                        ImGui.Separator();

                  
                        if (ImGui.MenuItem(MenuItemSaveITA_Text, SceneManager.SelectedProject?.MySpecial?.FileITA != null))
                        {
                            SceneManager.MyFileManagementMenu.MenuItemSaveITA_Click();
                        }
                        if (ImGui.MenuItem(MenuItemSaveAEV_Text, SceneManager.SelectedProject?.MySpecial?.FileAEV != null))
                        {
                            SceneManager.MyFileManagementMenu.MenuItemSaveAEV_Click();
                        }
                        if (ImGui.MenuItem(MenuItemSaveCAM_Text, SceneManager.SelectedProject?.MyCAM?.FileCAM != null))
                        {
                            SceneManager.MyFileManagementMenu.MenuItemSaveCAM_Click();
                        }
                        if (ImGui.MenuItem(MenuItemSaveBLK_Text, SceneManager.SelectedProject?.MyBLK?.FileBLK != null))
                        {
                            SceneManager.MyFileManagementMenu.MenuItemSaveBLK_Click();
                        }
                        ImGui.Separator();


                        if (ImGui.MenuItem(MenuItemSaveLIT_Text, SceneManager.SelectedProject?.MyLIT?.FileLIT != null))
                        {
                            SceneManager.MyFileManagementMenu.MenuItemSaveLIT_Click();
                        }
                        if (ImGui.MenuItem(MenuItemSaveETS_Text, SceneManager.SelectedProject?.MyETS?.FileETS != null))
                        {
                            SceneManager.MyFileManagementMenu.MenuItemSaveETS_Click();
                        }
                        if (ImGui.MenuItem(MenuItemSaveEMI_Text, SceneManager.SelectedProject?.MyEMI?.FileEMI != null))
                        {
                            SceneManager.MyFileManagementMenu.MenuItemSaveEMI_Click();
                        }
                        if (ImGui.MenuItem(MenuItemSaveESE_Text, SceneManager.SelectedProject?.MyESE?.FileESE != null))
                        {
                            SceneManager.MyFileManagementMenu.MenuItemSaveESE_Click();
                        }
                    }
                    ImGui.Separator();
                    if (ImGui.MenuItem(LangText.Menu_File_Save_QuadCustom, SceneManager.MyQuadCustom.FileQuadCustom != null))
                    {
                        SceneManager.MyFileManagementMenu.MenuItemSaveQuadCustom_Click();
                    }
                    ImGui.Separator();

                    //Directories
                    if (ImGui.BeginMenu(LangText.Menu_File_Save_Directories))
                    {
                        InfosPanel.Directories();
                        ImGui.EndMenu();
                    }

                    ImGui.EndMenu();
                }

                //------------
                //SAVE AS... OPTION
                //------------
                if (ImGui.BeginMenu(LangText.Menu_File_SaveAs))
                {
                    #region nomes
                    string MenuItemSaveAsETS_Text;
                    if (SceneManager.SelectedProject?.MyETS?.FileETS != null && SceneManager.SelectedProject.MyETS.FileETS.GetRe4Version == IsRe4Version3.V2007PS2)
                    {
                        MenuItemSaveAsETS_Text = (LangText.Menu_File_SaveAs_ETS_2007PS2);
                    }
                    else if (SceneManager.SelectedProject?.MyETS?.FileETS != null && SceneManager.SelectedProject.MyETS.FileETS.GetRe4Version == IsRe4Version3.UHD_PS4NS)
                    {
                        MenuItemSaveAsETS_Text = (LangText.Menu_File_SaveAs_ETS_UHD_PS4NS);
                    }
                    else if (SceneManager.SelectedProject?.MyETS?.FileETS != null && SceneManager.SelectedProject.MyETS.FileETS.GetRe4Version == IsRe4Version3.BIG_ENDIAN)
                    {
                        MenuItemSaveAsETS_Text = (LangText.Menu_File_SaveAs_ETS_BIG_ENDIAN);
                    }
                    else
                    {
                        MenuItemSaveAsETS_Text = (LangText.Menu_File_SaveAs_ETS);
                    }

                    string MenuItemSaveAsITA_Text;
                    if (SceneManager.SelectedProject?.MySpecial?.FileITA != null && SceneManager.SelectedProject.MySpecial.FileITA.GetRe4Version == IsRe4Version4.PS4NS)
                    {
                        MenuItemSaveAsITA_Text = (LangText.Menu_File_SaveAs_ITA_PS4NS);
                    }
                    else if (SceneManager.SelectedProject?.MySpecial?.FileITA != null && SceneManager.SelectedProject.MySpecial.FileITA.GetRe4Version == IsRe4Version4.V2007PS2)
                    {
                        MenuItemSaveAsITA_Text = (LangText.Menu_File_SaveAs_ITA_2007PS2);
                    }
                    else if (SceneManager.SelectedProject?.MySpecial?.FileITA != null && SceneManager.SelectedProject.MySpecial.FileITA.GetRe4Version == IsRe4Version4.UHD)
                    {
                        MenuItemSaveAsITA_Text = (LangText.Menu_File_SaveAs_ITA_UHD);
                    }
                    else if (SceneManager.SelectedProject?.MySpecial?.FileITA != null && SceneManager.SelectedProject.MySpecial.FileITA.GetRe4Version == IsRe4Version4.BIG_ENDIAN)
                    {
                        MenuItemSaveAsITA_Text = (LangText.Menu_File_SaveAs_ITA_BIG_ENDIAN);
                    }
                    else
                    {
                        MenuItemSaveAsITA_Text = (LangText.Menu_File_SaveAs_ITA);
                    }

                    string MenuItemSaveAsAEV_Text;
                    if (SceneManager.SelectedProject?.MySpecial?.FileAEV != null && SceneManager.SelectedProject.MySpecial.FileAEV.GetRe4Version == IsRe4Version4.PS4NS)
                    {
                        MenuItemSaveAsAEV_Text = (LangText.Menu_File_SaveAs_AEV_PS4NS);
                    }
                    else if (SceneManager.SelectedProject?.MySpecial?.FileAEV != null && SceneManager.SelectedProject.MySpecial.FileAEV.GetRe4Version == IsRe4Version4.V2007PS2)
                    {
                        MenuItemSaveAsAEV_Text = (LangText.Menu_File_SaveAs_AEV_2007PS2);
                    }
                    else if (SceneManager.SelectedProject?.MySpecial?.FileAEV != null && SceneManager.SelectedProject.MySpecial.FileAEV.GetRe4Version == IsRe4Version4.UHD)
                    {
                        MenuItemSaveAsAEV_Text = (LangText.Menu_File_SaveAs_AEV_UHD);
                    }
                    else if (SceneManager.SelectedProject?.MySpecial?.FileAEV != null && SceneManager.SelectedProject.MySpecial.FileAEV.GetRe4Version == IsRe4Version4.BIG_ENDIAN)
                    {
                        MenuItemSaveAsAEV_Text = (LangText.Menu_File_SaveAs_AEV_BIG_ENDIAN);
                    }
                    else
                    {
                        MenuItemSaveAsAEV_Text = (LangText.Menu_File_SaveAs_AEV);
                    }

                    string MenuItemSaveAsEMI_Text;
                    if (SceneManager.SelectedProject?.MyEMI?.FileEMI != null && SceneManager.SelectedProject.MyEMI.FileEMI.GetRe4Version == IsRe4Version3.V2007PS2)
                    {
                        MenuItemSaveAsEMI_Text = (LangText.Menu_File_SaveAs_EMI_2007PS2);
                    }
                    else if (SceneManager.SelectedProject?.MyEMI?.FileEMI != null && SceneManager.SelectedProject.MyEMI.FileEMI.GetRe4Version == IsRe4Version3.UHD_PS4NS)
                    {
                        MenuItemSaveAsEMI_Text = (LangText.Menu_File_SaveAs_EMI_UHD_PS4NS);
                    }
                    else if (SceneManager.SelectedProject?.MyEMI?.FileEMI != null && SceneManager.SelectedProject.MyEMI.FileEMI.GetRe4Version == IsRe4Version3.BIG_ENDIAN)
                    {
                        MenuItemSaveAsEMI_Text = (LangText.Menu_File_SaveAs_EMI_BIG_ENDIAN);
                    }
                    else
                    {
                        MenuItemSaveAsEMI_Text = (LangText.Menu_File_SaveAs_EMI);
                    }

                    string MenuItemSaveAsESE_Text;
                    if (SceneManager.SelectedProject?.MyESE?.FileESE != null && SceneManager.SelectedProject.MyESE.FileESE.GetRe4Version == IsRe4Version3.V2007PS2)
                    {
                        MenuItemSaveAsESE_Text = (LangText.Menu_File_SaveAs_ESE_2007PS2);
                    }
                    else if (SceneManager.SelectedProject?.MyESE?.FileESE != null && SceneManager.SelectedProject.MyESE.FileESE.GetRe4Version == IsRe4Version3.UHD_PS4NS)
                    {
                        MenuItemSaveAsESE_Text = (LangText.Menu_File_SaveAs_ESE_UHD_PS4NS);
                    }
                    else if (SceneManager.SelectedProject?.MyESE?.FileESE != null && SceneManager.SelectedProject.MyESE.FileESE.GetRe4Version == IsRe4Version3.BIG_ENDIAN)
                    {
                        MenuItemSaveAsESE_Text = (LangText.Menu_File_SaveAs_ESE_BIG_ENDIAN);
                    }
                    else
                    {
                        MenuItemSaveAsESE_Text = (LangText.Menu_File_SaveAs_ESE);
                    }

                    string MenuItemSaveAsLIT_Text;
                    if (SceneManager.SelectedProject?.MyLIT?.FileLIT != null && SceneManager.SelectedProject.MyLIT.FileLIT.GetRe4Version == IsRe4Version3.V2007PS2)
                    {
                        MenuItemSaveAsLIT_Text = (LangText.Menu_File_SaveAs_LIT_2007PS2);
                    }
                    else if (SceneManager.SelectedProject?.MyLIT?.FileLIT != null && SceneManager.SelectedProject.MyLIT.FileLIT.GetRe4Version == IsRe4Version3.UHD_PS4NS)
                    {
                        MenuItemSaveAsLIT_Text = (LangText.Menu_File_SaveAs_LIT_UHD_PS4NS);
                    }
                    else if (SceneManager.SelectedProject?.MyLIT?.FileLIT != null && SceneManager.SelectedProject.MyLIT.FileLIT.GetRe4Version == IsRe4Version3.BIG_ENDIAN)
                    {
                        MenuItemSaveAsLIT_Text = (LangText.Menu_File_SaveAs_LIT_BIG_ENDIAN);
                    }
                    else
                    {
                        MenuItemSaveAsLIT_Text = (LangText.Menu_File_SaveAs_LIT);
                    }

                    string MenuItemSaveAsEFFBLOB_Text;
                    if (SceneManager.SelectedProject?.MyEFF?.FileEFF != null && SceneManager.SelectedProject.MyEFF.FileEFF.Endian == Endianness.LittleEndian)
                    {
                        MenuItemSaveAsEFFBLOB_Text = (LangText.Menu_File_SaveAs_EFFBLOB_LITTLE_ENDIAN);
                    }
                    else if (SceneManager.SelectedProject?.MyEFF?.FileEFF != null && SceneManager.SelectedProject.MyEFF.FileEFF.Endian == Endianness.BigEndian)
                    {
                        MenuItemSaveAsEFFBLOB_Text = (LangText.Menu_File_SaveAs_EFFBLOB_BIG_ENDIAN);
                    }
                    else
                    {
                        MenuItemSaveAsEFFBLOB_Text = (LangText.Menu_File_SaveAs_EFFBLOB);
                    }

                    string MenuItemSaveAsESL_Text;
                    if (SceneManager.MyESL.FileESL != null && SceneManager.MyESL.FileESL.GetEndianness == Endianness.LittleEndian)
                    {
                        MenuItemSaveAsESL_Text = (LangText.Menu_File_SaveAs_ESL_LITTLE_ENDIAN);
                    }
                    else if (SceneManager.MyESL.FileESL != null && SceneManager.MyESL.FileESL.GetEndianness == Endianness.BigEndian)
                    {
                        MenuItemSaveAsESL_Text = (LangText.Menu_File_SaveAs_ESL_BIG_ENDIAN);
                    }
                    else
                    {
                        MenuItemSaveAsESL_Text = (LangText.Menu_File_SaveAs_ESL);
                    }

                    string MenuItemSaveAsDSE_Text;
                    if (SceneManager.SelectedProject?.MyDSE?.FileDSE != null && SceneManager.SelectedProject.MyDSE.FileDSE.GetEndianness == Endianness.LittleEndian)
                    {
                        MenuItemSaveAsDSE_Text = (LangText.Menu_File_SaveAs_DSE_LITTLE_ENDIAN);
                    }
                    else if (SceneManager.SelectedProject?.MyDSE?.FileDSE != null && SceneManager.SelectedProject.MyDSE.FileDSE.GetEndianness == Endianness.BigEndian)
                    {
                        MenuItemSaveAsDSE_Text = (LangText.Menu_File_SaveAs_DSE_BIG_ENDIAN);
                    }
                    else
                    {
                        MenuItemSaveAsDSE_Text = (LangText.Menu_File_SaveAs_DSE);
                    }

                    string MenuItemSaveAsFSE_Text;
                    if (SceneManager.SelectedProject?.MyFSE?.FileFSE != null && SceneManager.SelectedProject.MyFSE.FileFSE.GetEndianness == Endianness.LittleEndian)
                    {
                        MenuItemSaveAsFSE_Text = (LangText.Menu_File_SaveAs_FSE_LITTLE_ENDIAN);
                    }
                    else if (SceneManager.SelectedProject?.MyFSE?.FileFSE != null && SceneManager.SelectedProject.MyFSE.FileFSE.GetEndianness == Endianness.BigEndian)
                    {
                        MenuItemSaveAsFSE_Text = (LangText.Menu_File_SaveAs_FSE_BIG_ENDIAN);
                    }
                    else
                    {
                        MenuItemSaveAsFSE_Text = (LangText.Menu_File_SaveAs_FSE);
                    }

                    string MenuItemSaveAsSAR_Text;
                    if (SceneManager.SelectedProject?.MySAR?.FileSAR != null && SceneManager.SelectedProject.MySAR.FileSAR.GetEndianness == Endianness.LittleEndian)
                    {
                        MenuItemSaveAsSAR_Text = (LangText.Menu_File_SaveAs_SAR_LITTLE_ENDIAN);
                    }
                    else if (SceneManager.SelectedProject?.MySAR?.FileSAR != null && SceneManager.SelectedProject.MySAR.FileSAR.GetEndianness == Endianness.BigEndian)
                    {
                        MenuItemSaveAsSAR_Text = (LangText.Menu_File_SaveAs_SAR_BIG_ENDIAN);
                    }
                    else
                    {
                        MenuItemSaveAsSAR_Text = (LangText.Menu_File_SaveAs_SAR);
                    }

                    string MenuItemSaveAsEAR_Text;
                    if (SceneManager.SelectedProject?.MyEAR?.FileEAR != null && SceneManager.SelectedProject.MyEAR.FileEAR.GetEndianness == Endianness.LittleEndian)
                    {
                        MenuItemSaveAsEAR_Text = (LangText.Menu_File_SaveAs_EAR_LITTLE_ENDIAN);
                    }
                    else if (SceneManager.SelectedProject?.MyEAR?.FileEAR != null && SceneManager.SelectedProject.MyEAR.FileEAR.GetEndianness == Endianness.BigEndian)
                    {
                        MenuItemSaveAsEAR_Text = (LangText.Menu_File_SaveAs_EAR_BIG_ENDIAN);
                    }
                    else
                    {
                        MenuItemSaveAsEAR_Text = (LangText.Menu_File_SaveAs_EAR);
                    }

                    string MenuItemSaveAsCAM_Text;
                    if (SceneManager.SelectedProject?.MyCAM?.FileCAM != null && SceneManager.SelectedProject.MyCAM.FileCAM.GetRe4Version == IsRe4Version4.PS4NS)
                    {
                        MenuItemSaveAsCAM_Text = (LangText.Menu_File_SaveAs_CAM_PS4NS);
                    }
                    else if (SceneManager.SelectedProject?.MyCAM?.FileCAM != null && SceneManager.SelectedProject.MyCAM.FileCAM.GetRe4Version == IsRe4Version4.V2007PS2)
                    {
                        MenuItemSaveAsCAM_Text = (LangText.Menu_File_SaveAs_CAM_2007PS2);
                    }
                    else if (SceneManager.SelectedProject?.MyCAM?.FileCAM != null && SceneManager.SelectedProject.MyCAM.FileCAM.GetRe4Version == IsRe4Version4.UHD)
                    {
                        MenuItemSaveAsCAM_Text = (LangText.Menu_File_SaveAs_CAM_UHD);
                    }
                    else if (SceneManager.SelectedProject?.MyCAM?.FileCAM != null && SceneManager.SelectedProject.MyCAM.FileCAM.GetRe4Version == IsRe4Version4.BIG_ENDIAN)
                    {
                        MenuItemSaveAsCAM_Text = (LangText.Menu_File_SaveAs_CAM_BIG_ENDIAN);
                    }
                    else
                    {
                        MenuItemSaveAsCAM_Text = (LangText.Menu_File_SaveAs_CAM);
                    }

                    string MenuItemSaveAsBLK_Text;
                    if (SceneManager.SelectedProject?.MyBLK?.FileBLK != null && SceneManager.SelectedProject.MyBLK.FileBLK.GetRe4Version == IsRe4VersionBLK.PS4NS)
                    {
                        MenuItemSaveAsBLK_Text = (LangText.Menu_File_SaveAs_BLK_PS4NS);
                    }
                    else if (SceneManager.SelectedProject?.MyBLK?.FileBLK != null && SceneManager.SelectedProject.MyBLK.FileBLK.GetRe4Version == IsRe4VersionBLK.UHD)
                    {
                        MenuItemSaveAsBLK_Text = (LangText.Menu_File_SaveAs_BLK_UHD);
                    }
                    else if (SceneManager.SelectedProject?.MyBLK?.FileBLK != null && SceneManager.SelectedProject.MyBLK.FileBLK.GetRe4Version == IsRe4VersionBLK.BIG_ENDIAN)
                    {
                        MenuItemSaveAsBLK_Text = (LangText.Menu_File_SaveAs_BLK_BIG_ENDIAN);
                    }
                    else
                    {
                        MenuItemSaveAsBLK_Text = (LangText.Menu_File_SaveAs_BLK);
                    }
                    #endregion

                    if (ImGui.MenuItem(MenuItemSaveAsESL_Text, SceneManager.MyESL.FileESL != null))
                    {
                        SceneManager.MyFileManagementMenu.MenuItemSaveAsESL_Click();
                    }
                    if (SceneManager.SelectedProject != null)
                    {
                        if (ImGui.MenuItem(MenuItemSaveAsEFFBLOB_Text, SceneManager.SelectedProject?.MyEFF?.FileEFF != null))
                        {
                            SceneManager.MyFileManagementMenu.MenuItemSaveAsEFFBLOB_Click();
                        }
                        if (ImGui.MenuItem(MenuItemSaveAsDSE_Text, SceneManager.SelectedProject?.MyDSE?.FileDSE != null))
                        {
                            SceneManager.MyFileManagementMenu.MenuItemSaveAsDSE_Click();
                        }
                        if (ImGui.MenuItem(MenuItemSaveAsFSE_Text, SceneManager.SelectedProject?.MyFSE?.FileFSE != null))
                        {
                            SceneManager.MyFileManagementMenu.MenuItemSaveAsFSE_Click();
                        }
                        if (ImGui.MenuItem(MenuItemSaveAsSAR_Text, SceneManager.SelectedProject?.MySAR?.FileSAR != null))
                        {
                            SceneManager.MyFileManagementMenu.MenuItemSaveAsSAR_Click();
                        }
                        if (ImGui.MenuItem(MenuItemSaveAsEAR_Text, SceneManager.SelectedProject?.MyEAR?.FileEAR != null))
                        {
                            SceneManager.MyFileManagementMenu.MenuItemSaveAsEAR_Click();
                        }
                        ImGui.Separator();

                  
                        if (ImGui.MenuItem(MenuItemSaveAsITA_Text, SceneManager.SelectedProject?.MySpecial?.FileITA != null))
                        {
                            SceneManager.MyFileManagementMenu.MenuItemSaveAsITA_Click();
                        }
                        if (ImGui.MenuItem(MenuItemSaveAsAEV_Text, SceneManager.SelectedProject?.MySpecial?.FileAEV != null))
                        {
                            SceneManager.MyFileManagementMenu.MenuItemSaveAsAEV_Click();
                        }
                        if (ImGui.MenuItem(MenuItemSaveAsCAM_Text, SceneManager.SelectedProject?.MyCAM?.FileCAM != null))
                        {
                            SceneManager.MyFileManagementMenu.MenuItemSaveAsCAM_Click();
                        }
                        if (ImGui.MenuItem(MenuItemSaveAsBLK_Text, SceneManager.SelectedProject?.MyBLK?.FileBLK != null))
                        {
                            SceneManager.MyFileManagementMenu.MenuItemSaveAsBLK_Click();
                        }
                        ImGui.Separator();

                        if (ImGui.MenuItem(MenuItemSaveAsLIT_Text, SceneManager.SelectedProject?.MyLIT?.FileLIT != null))
                        {
                            SceneManager.MyFileManagementMenu.MenuItemSaveAsLIT_Click();
                        }
                        if (ImGui.MenuItem(MenuItemSaveAsETS_Text, SceneManager.SelectedProject?.MyETS?.FileETS != null))
                        {
                            SceneManager.MyFileManagementMenu.MenuItemSaveAsETS_Click();
                        }
                        if (ImGui.MenuItem(MenuItemSaveAsEMI_Text, SceneManager.SelectedProject?.MyEMI?.FileEMI != null))
                        {
                            SceneManager.MyFileManagementMenu.MenuItemSaveAsEMI_Click();
                        }
                        if (ImGui.MenuItem(MenuItemSaveAsESE_Text, SceneManager.SelectedProject?.MyESE?.FileESE != null))
                        {
                            SceneManager.MyFileManagementMenu.MenuItemSaveAsESE_Click();
                        }
                    }
                    ImGui.Separator();
                    if (ImGui.MenuItem(LangText.Menu_File_SaveAs_QuadCustom, SceneManager.MyQuadCustom.FileQuadCustom != null))
                    {
                        SceneManager.MyFileManagementMenu.MenuItemSaveAsQuadCustom_Click();
                    }

                    ImGui.EndMenu();
                }

                ImGui.TextDisabled("--------------");

                //------------
                //UNLOAD OPTION
                //------------
                if (ImGui.BeginMenu(LangText.Menu_File_Unload))
                {
                    if (ImGui.MenuItem(LangText.Menu_Unload_ESL_File, SceneManager.MyESL.FileESL != null))
                    {
                        SceneManager.MyFileManagementMenu.MenuItemClearESL_Click();
                    }
                    if (SceneManager.SelectedProject != null)
                    {
                        if (ImGui.MenuItem(LangText.Menu_Unload_EFFBLOB_File, SceneManager.SelectedProject?.MyEFF?.FileEFF != null))
                        {
                            SceneManager.MyFileManagementMenu.MenuItemClearEFFBLOB_Click();
                        }
                        if (ImGui.MenuItem(LangText.Menu_Unload_DSE_File, SceneManager.SelectedProject?.MyDSE?.FileDSE != null))
                        {
                            SceneManager.MyFileManagementMenu.MenuItemClearDSE_Click();
                        }
                        if (ImGui.MenuItem(LangText.Menu_Unload_FSE_File, SceneManager.SelectedProject?.MyFSE?.FileFSE != null))
                        {
                            SceneManager.MyFileManagementMenu.MenuItemClearFSE_Click();
                        }
                        if (ImGui.MenuItem(LangText.Menu_Unload_SAR_File, SceneManager.SelectedProject?.MySAR?.FileSAR != null))
                        {
                            SceneManager.MyFileManagementMenu.MenuItemClearSAR_Click();
                        }
                        if (ImGui.MenuItem(LangText.Menu_Unload_EAR_File, SceneManager.SelectedProject?.MyEAR?.FileEAR != null))
                        {
                            SceneManager.MyFileManagementMenu.MenuItemClearEAR_Click();
                        }
                        ImGui.Separator();

                        if (ImGui.MenuItem(LangText.Menu_Unload_ITA_File, SceneManager.SelectedProject?.MySpecial?.FileITA != null))
                        {
                            SceneManager.MyFileManagementMenu.MenuItemClearITA_Click();
                        }
                        if (ImGui.MenuItem(LangText.Menu_Unload_AEV_File, SceneManager.SelectedProject?.MySpecial?.FileAEV != null))
                        {
                            SceneManager.MyFileManagementMenu.MenuItemClearAEV_Click();
                        }
                        if (ImGui.MenuItem(LangText.Menu_Unload_CAM_File, SceneManager.SelectedProject?.MyCAM?.FileCAM != null))
                        {
                            SceneManager.MyFileManagementMenu.MenuItemClearCAM_Click();
                        }
                        if (ImGui.MenuItem(LangText.Menu_Unload_BLK_File, SceneManager.SelectedProject?.MyBLK?.FileBLK != null))
                        {
                            SceneManager.MyFileManagementMenu.MenuItemClearBLK_Click();
                        }
                        ImGui.Separator();
                        if (ImGui.MenuItem(LangText.Menu_Unload_LIT_File, SceneManager.SelectedProject?.MyLIT?.FileLIT != null))
                        {
                            SceneManager.MyFileManagementMenu.MenuItemClearLIT_Click();
                        }
                        if (ImGui.MenuItem(LangText.Menu_Unload_ETS_File, SceneManager.SelectedProject?.MyETS?.FileETS != null))
                        {
                            SceneManager.MyFileManagementMenu.MenuItemClearETS_Click();
                        }
                        if (ImGui.MenuItem(LangText.Menu_Unload_EMI_File, SceneManager.SelectedProject?.MyEMI?.FileEMI != null))
                        {
                            SceneManager.MyFileManagementMenu.MenuItemClearEMI_Click();
                        }
                        if (ImGui.MenuItem(LangText.Menu_Unload_ESE_File, SceneManager.SelectedProject?.MyESE?.FileESE != null))
                        {
                            SceneManager.MyFileManagementMenu.MenuItemClearESE_Click();
                        }
                    }
                    ImGui.Separator();
                    if (ImGui.MenuItem(LangText.Menu_Unload_QuadCustom_File, SceneManager.MyQuadCustom.FileQuadCustom != null))
                    {
                        SceneManager.MyFileManagementMenu.MenuItemClearQuadCustom_Click();
                    }

                    ImGui.EndMenu();
                }

                ImGui.TextDisabled("--------------");

                if (ImGui.MenuItem(LangText.Menu_File_Close))
                {
                    InitProg.MyMainWindow.Close();
                }

                ImGui.EndMenu();
            }
        }

        #region new menu

        private static void Menu_File_New_ALL() 
        {
            //BIG ENDIAN
            if (ImGui.BeginMenu(LangText.Menu_File_New_BigEndian))
            {
                New_BigEndianFile_ESL();
                New_BigEndianFile_Project();
                ImGui.EndMenu();
            }
            ImGui.Separator();

            //OG
            ImGui.PushFont(UtilityFont.mainFontBold);
            ImGui.TextDisabled(LangText.Menu_File_New_LittleEndian_RE4OG);
            ImGui.PopFont();
            ImGui.Separator();

            //LITTLE ENDIAN
            New_LittleEndianFile_ESL();
            New_LittleEndianFile_Project();
            ImGui.Separator();

            //V2007/PS2
            if (ImGui.BeginMenu(LangText.Menu_File_New_2007PS2))
            {
                New_2007PS2File();
                ImGui.EndMenu();
            }
            ImGui.Separator();

            //UHD/VR
            New_ITA_AEV_File_UHD();
            ImGui.Separator();

            //UHD/VR/PS4NS
            New_File_UHD_PS4NS();
            ImGui.Separator();

            //PS4NS
            New_ITA_AEV_File_PS4NS();
            ImGui.Separator();

            New_QuadCustomFile();

        }

        private static void Menu_File_New_NoneProject()
        {
            New_BigEndianFile_ESL();
            ImGui.Separator();
            New_LittleEndianFile_ESL();
            ImGui.Separator();
            New_QuadCustomFile();
        }

        private static void Menu_File_New_BIG_ENDIAN()
        {
            New_BigEndianFile_ESL();
            New_BigEndianFile_Project();
            ImGui.Separator();
            New_QuadCustomFile();
        }

        private static void Menu_File_New_2007PS2() 
        {
            New_LittleEndianFile_ESL();
            New_LittleEndianFile_Project();
            ImGui.Separator();
            New_2007PS2File();
            ImGui.Separator();
            New_QuadCustomFile();
        }

        private static void Menu_File_New_UHD_VR()
        {
            New_LittleEndianFile_ESL();
            New_LittleEndianFile_Project();
            ImGui.Separator();
            New_ITA_AEV_File_UHD();
            ImGui.Separator();
            New_File_UHD_PS4NS();
            ImGui.Separator();
            New_QuadCustomFile();
        }

        private static void Menu_File_New_PS4_NS()
        {
            New_LittleEndianFile_ESL();
            New_LittleEndianFile_Project();
            ImGui.Separator();
            New_ITA_AEV_File_PS4NS();
            ImGui.Separator();
            New_File_UHD_PS4NS();
            ImGui.Separator();
            New_QuadCustomFile();
        }

        private static void New_QuadCustomFile() 
        {
            if (ImGui.MenuItem(LangText.Menu_File_New_QuadCustom))
            {
                SceneManager.MyFileManagementMenu.MenuItemNewQuadCustom_Click();
            }
        }

        private static void New_BigEndianFile_ESL() 
        {
            if (ImGui.MenuItem(LangText.Menu_File_New_BigEndian_ESL))
            {
                SceneManager.MyFileManagementMenu.MenuItemNewESL_BIG_Click();
            }
        }

        private static void New_BigEndianFile_Project() 
        {
            if (ImGui.MenuItem(LangText.Menu_File_New_BigEndian_EFFBLOBBIG))
            {
                SceneManager.MyFileManagementMenu.MenuItemNewEFFBLOBBIG_Click();
            }
            if (ImGui.MenuItem(LangText.Menu_File_New_BigEndian_DSE))
            {
                SceneManager.MyFileManagementMenu.MenuItemNewDSE_BIG_Click();
            }
            if (ImGui.MenuItem(LangText.Menu_File_New_BigEndian_FSE))
            {
                SceneManager.MyFileManagementMenu.MenuItemNewFSE_BIG_Click();
            }
            if (ImGui.MenuItem(LangText.Menu_File_New_BigEndian_SAR))
            {
                SceneManager.MyFileManagementMenu.MenuItemNewSAR_BIG_Click();
            }
            if (ImGui.MenuItem(LangText.Menu_File_New_BigEndian_EAR))
            {
                SceneManager.MyFileManagementMenu.MenuItemNewEAR_BIG_Click();
            }
            ImGui.Separator();
            if (ImGui.MenuItem(LangText.Menu_File_New_BigEndian_ITA))
            {
                SceneManager.MyFileManagementMenu.MenuItemNewITA_BIG_Click();
            }
            if (ImGui.MenuItem(LangText.Menu_File_New_BigEndian_AEV))
            {
                SceneManager.MyFileManagementMenu.MenuItemNewAEV_BIG_Click();
            }
            if (ImGui.MenuItem(LangText.Menu_File_New_BigEndian_CAM))
            {
                SceneManager.MyFileManagementMenu.MenuItemNewCAM_BIG_Click();
            }
            if (ImGui.MenuItem(LangText.Menu_File_New_BigEndian_BLK))
            {
                SceneManager.MyFileManagementMenu.MenuItemNewBLK_BIG_Click();
            }
            ImGui.Separator();
            if (ImGui.MenuItem(LangText.Menu_File_New_BigEndian_LIT))
            {
                SceneManager.MyFileManagementMenu.MenuItemNewLIT_BIG_Click();
            }
            if (ImGui.MenuItem(LangText.Menu_File_New_BigEndian_ETS))
            {
                SceneManager.MyFileManagementMenu.MenuItemNewETS_BIG_Click();
            }
            if (ImGui.MenuItem(LangText.Menu_File_New_BigEndian_EMI))
            {
                SceneManager.MyFileManagementMenu.MenuItemNewEMI_BIG_Click();
            }
            if (ImGui.MenuItem(LangText.Menu_File_New_BigEndian_ESE))
            {
                SceneManager.MyFileManagementMenu.MenuItemNewESE_BIG_Click();
            }
        }

        private static void New_LittleEndianFile_ESL() 
        {
            if (ImGui.MenuItem(LangText.Menu_File_New_LittleEndian_ESL))
            {
                SceneManager.MyFileManagementMenu.MenuItemNewESL_Click();
            }
        }

        private static void New_LittleEndianFile_Project() 
        {
            if (ImGui.MenuItem(LangText.Menu_File_New_LittleEndian_EFFBLOB))
            {
                SceneManager.MyFileManagementMenu.MenuItemNewEFFBLOB_Click();
            }
            if (ImGui.MenuItem(LangText.Menu_File_New_LittleEndian_DSE))
            {
                SceneManager.MyFileManagementMenu.MenuItemNewDSE_Click();
            }
            if (ImGui.MenuItem(LangText.Menu_File_New_LittleEndian_FSE))
            {
                SceneManager.MyFileManagementMenu.MenuItemNewFSE_Click();
            }
            if (ImGui.MenuItem(LangText.Menu_File_New_LittleEndian_SAR))
            {
                SceneManager.MyFileManagementMenu.MenuItemNewSAR_Click();
            }
            if (ImGui.MenuItem(LangText.Menu_File_New_LittleEndian_EAR))
            {
                SceneManager.MyFileManagementMenu.MenuItemNewEAR_Click();
            }
        }

        private static void New_2007PS2File() 
        {
            if (ImGui.MenuItem(LangText.Menu_File_New_2007PS2_ITA))
            {
                SceneManager.MyFileManagementMenu.MenuItemNewITA_2007_PS2_Click();
            }
            if (ImGui.MenuItem(LangText.Menu_File_New_2007PS2_AEV))
            {
                SceneManager.MyFileManagementMenu.MenuItemNewAEV_2007_PS2_Click();
            }
            if (ImGui.MenuItem(LangText.Menu_File_New_2007PS2_CAM))
            {
                SceneManager.MyFileManagementMenu.MenuItemNewCAM_2007_PS2_Click();
            }
            ImGui.Separator();
            if (ImGui.MenuItem(LangText.Menu_File_New_2007PS2_LIT))
            {
                SceneManager.MyFileManagementMenu.MenuItemNewLIT_2007_PS2_Click();
            }
            if (ImGui.MenuItem(LangText.Menu_File_New_2007PS2_ETS))
            {
                SceneManager.MyFileManagementMenu.MenuItemNewETS_2007_PS2_Click();
            }
            if (ImGui.MenuItem(LangText.Menu_File_New_2007PS2_EMI))
            {
                SceneManager.MyFileManagementMenu.MenuItemNewEMI_2007_PS2_Click();
            }
            if (ImGui.MenuItem(LangText.Menu_File_New_2007PS2_ESE))
            {
                SceneManager.MyFileManagementMenu.MenuItemNewESE_2007_PS2_Click();
            }
        }

        private static void New_ITA_AEV_File_UHD() 
        {
            if (ImGui.MenuItem(LangText.Menu_File_New_UHD_ITA))
            {
                SceneManager.MyFileManagementMenu.MenuItemNewITA_UHD_Click();
            }
            if (ImGui.MenuItem(LangText.Menu_File_New_UHD_AEV))
            {
                SceneManager.MyFileManagementMenu.MenuItemNewAEV_UHD_Click();
            }
            if (ImGui.MenuItem(LangText.Menu_File_New_UHD_CAM))
            {
                SceneManager.MyFileManagementMenu.MenuItemNewCAM_UHD_Click();
            }
            if (ImGui.MenuItem(LangText.Menu_File_New_UHD_BLK))
            {
                SceneManager.MyFileManagementMenu.MenuItemNewBLK_UHD_Click();
            }
        }

        private static void New_File_UHD_PS4NS() 
        {
            if (ImGui.MenuItem(LangText.Menu_File_New_UHD_PS4NS_LIT))
            {
                SceneManager.MyFileManagementMenu.MenuItemNewLIT_UHD_PS4NS_Click();
            }
            if (ImGui.MenuItem(LangText.Menu_File_New_UHD_PS4NS_ETS))
            {
                SceneManager.MyFileManagementMenu.MenuItemNewETS_UHD_PS4NS_Click();
            }
            if (ImGui.MenuItem(LangText.Menu_File_New_UHD_PS4NS_EMI))
            {
                SceneManager.MyFileManagementMenu.MenuItemNewEMI_UHD_PS4NS_Click();
            }
            if (ImGui.MenuItem(LangText.Menu_File_New_UHD_PS4NS_ESE))
            {
                SceneManager.MyFileManagementMenu.MenuItemNewESE_UHD_PS4NS_Click();
            }
        }

        private static void New_ITA_AEV_File_PS4NS()
        {
            if (ImGui.MenuItem(LangText.Menu_File_New_PS4NS_ITA))
            {
                SceneManager.MyFileManagementMenu.MenuItemNewITA_PS4NS_Click();
            }
            if (ImGui.MenuItem(LangText.Menu_File_New_PS4NS_AEV))
            {
                SceneManager.MyFileManagementMenu.MenuItemNewAEV_PS4NS_Click();
            }
            if (ImGui.MenuItem(LangText.Menu_File_New_PS4NS_CAM))
            {
                SceneManager.MyFileManagementMenu.MenuItemNewCAM_PS4NS_Click();
            }
            if (ImGui.MenuItem(LangText.Menu_File_New_PS4NS_BLK))
            {
                SceneManager.MyFileManagementMenu.MenuItemNewBLK_PS4NS_Click();
            }
        }

        #endregion

        #region open menu

        private static void Menu_File_Open_ALL() 
        {
            //BIG ENDIAN
            if (ImGui.BeginMenu(LangText.Menu_File_Open_BigEndian))
            {
                Open_BigEndianFile_ESL();
                Open_BigEndianFile_Project();
                ImGui.EndMenu();
            }
            ImGui.Separator();

            //OG
            ImGui.PushFont(UtilityFont.mainFontBold);
            ImGui.TextDisabled(LangText.Menu_File_Open_LittleEndian_RE4OG);
            ImGui.PopFont();
            ImGui.Separator();

            //LITTLE ENDIAN
            Open_LittleEndianFile_ESL();
            Open_LittleEndianFile_Project();
            ImGui.Separator();

            //V2007/PS2
            if (ImGui.BeginMenu(LangText.Menu_File_Open_2007PS2))
            {
                Open_2007PS2File();
                ImGui.EndMenu();
            }
            ImGui.Separator();

            //UHD/VR
            Open_ITA_AEV_File_UHD();
            ImGui.Separator();

            //UHD/VR/PS4NS
            Open_File_UHD_PS4NS();
            ImGui.Separator();

            //PS4NS
            Open_ITA_AEV_File_PS4NS();
            ImGui.Separator();

            Open_QuadCustomFile();
        }

        private static void Menu_File_Open_NoneProject()
        {
            Open_BigEndianFile_ESL();
            ImGui.Separator();
            Open_LittleEndianFile_ESL();
            ImGui.Separator();
            Open_QuadCustomFile();
        }

        private static void Menu_File_Open_BIG_ENDIAN()
        {
            Open_BigEndianFile_ESL();
            Open_BigEndianFile_Project();
            ImGui.Separator();
            Open_QuadCustomFile();
        }

        private static void Menu_File_Open_2007PS2()
        {
            Open_LittleEndianFile_ESL();
            Open_LittleEndianFile_Project();
            ImGui.Separator();
            Open_2007PS2File();
            ImGui.Separator();
            Open_QuadCustomFile();
        }

        private static void Menu_File_Open_UHD_VR()
        {
            Open_LittleEndianFile_ESL();
            Open_LittleEndianFile_Project();
            ImGui.Separator();
            Open_ITA_AEV_File_UHD();
            ImGui.Separator();
            Open_File_UHD_PS4NS();
            ImGui.Separator();
            Open_QuadCustomFile();
        }

        private static void Menu_File_Open_PS4_NS()
        {
            Open_LittleEndianFile_ESL();
            Open_LittleEndianFile_Project();
            ImGui.Separator();
            Open_ITA_AEV_File_PS4NS();
            ImGui.Separator();
            Open_File_UHD_PS4NS();
            ImGui.Separator();
            Open_QuadCustomFile();
        }

        private static void Open_QuadCustomFile() 
        {
            if (ImGui.MenuItem(LangText.Menu_File_Open_QuadCustom))
            {
                SceneManager.MyFileManagementMenu.MenuItemOpenQuadCustom_Click();
            }
        }

        private static void Open_BigEndianFile_ESL() 
        {
            if (ImGui.MenuItem(LangText.Menu_File_Open_BigEndian_ESL))
            {
                SceneManager.MyFileManagementMenu.MenuItemOpenESL_BIG_Click();
            }
        }

        private static void Open_BigEndianFile_Project()
        {
            if (ImGui.MenuItem(LangText.Menu_File_Open_BigEndian_EFFBLOBBIG))
            {
                SceneManager.MyFileManagementMenu.MenuItemOpenEFFBLOBBIG_Click();
            }
            if (ImGui.MenuItem(LangText.Menu_File_Open_BigEndian_DSE))
            {
                SceneManager.MyFileManagementMenu.MenuItemOpenDSE_BIG_Click();
            }
            if (ImGui.MenuItem(LangText.Menu_File_Open_BigEndian_FSE))
            {
                SceneManager.MyFileManagementMenu.MenuItemOpenFSE_BIG_Click();
            }
            if (ImGui.MenuItem(LangText.Menu_File_Open_BigEndian_SAR))
            {
                SceneManager.MyFileManagementMenu.MenuItemOpenSAR_BIG_Click();
            }
            if (ImGui.MenuItem(LangText.Menu_File_Open_BigEndian_EAR))
            {
                SceneManager.MyFileManagementMenu.MenuItemOpenEAR_BIG_Click();
            }
            ImGui.Separator();
            if (ImGui.MenuItem(LangText.Menu_File_Open_BigEndian_ITA))
            {
                SceneManager.MyFileManagementMenu.MenuItemOpenITA_BIG_Click();
            }
            if (ImGui.MenuItem(LangText.Menu_File_Open_BigEndian_AEV))
            {
                SceneManager.MyFileManagementMenu.MenuItemOpenAEV_BIG_Click();
            }
            if (ImGui.MenuItem(LangText.Menu_File_Open_BigEndian_CAM))
            {
                SceneManager.MyFileManagementMenu.MenuItemOpenCAM_BIG_Click();
            }
            if (ImGui.MenuItem(LangText.Menu_File_Open_BigEndian_BLK))
            {
                SceneManager.MyFileManagementMenu.MenuItemOpenBLK_BIG_Click();
            }
            ImGui.Separator();
            if (ImGui.MenuItem(LangText.Menu_File_Open_BigEndian_LIT))
            {
                SceneManager.MyFileManagementMenu.MenuItemOpenLIT_BIG_Click();
            }
            if (ImGui.MenuItem(LangText.Menu_File_Open_BigEndian_ETS))
            {
                SceneManager.MyFileManagementMenu.MenuItemOpenETS_BIG_Click();
            }
            if (ImGui.MenuItem(LangText.Menu_File_Open_BigEndian_EMI))
            {
                SceneManager.MyFileManagementMenu.MenuItemOpenEMI_BIG_Click();
            }
            if (ImGui.MenuItem(LangText.Menu_File_Open_BigEndian_ESE))
            {
                SceneManager.MyFileManagementMenu.MenuItemOpenESE_BIG_Click();
            }
        }

        private static void Open_LittleEndianFile_ESL() 
        {
            if (ImGui.MenuItem(LangText.Menu_File_Open_LittleEndian_ESL))
            {
                SceneManager.MyFileManagementMenu.MenuItemOpenESL_Click();
            }
        }

        private static void Open_LittleEndianFile_Project() 
        {
            if (ImGui.MenuItem(LangText.Menu_File_Open_LittleEndian_EFFBLOB))
            {
                SceneManager.MyFileManagementMenu.MenuItemOpenEFFBLOB_Click();
            }
            if (ImGui.MenuItem(LangText.Menu_File_Open_LittleEndian_DSE))
            {
                SceneManager.MyFileManagementMenu.MenuItemOpenDSE_Click();
            }
            if (ImGui.MenuItem(LangText.Menu_File_Open_LittleEndian_FSE))
            {
                SceneManager.MyFileManagementMenu.MenuItemOpenFSE_Click();
            }
            if (ImGui.MenuItem(LangText.Menu_File_Open_LittleEndian_SAR))
            {
                SceneManager.MyFileManagementMenu.MenuItemOpenSAR_Click();
            }
            if (ImGui.MenuItem(LangText.Menu_File_Open_LittleEndian_EAR))
            {
                SceneManager.MyFileManagementMenu.MenuItemOpenEAR_Click();
            }
        }

        private static void Open_2007PS2File() 
        {
            if (ImGui.MenuItem(LangText.Menu_File_Open_2007PS2_ITA))
            {
                SceneManager.MyFileManagementMenu.MenuItemOpenITA_2007_PS2_Click();
            }
            if (ImGui.MenuItem(LangText.Menu_File_Open_2007PS2_AEV))
            {
                SceneManager.MyFileManagementMenu.MenuItemOpenAEV_2007_PS2_Click();
            }
            if (ImGui.MenuItem(LangText.Menu_File_Open_2007PS2_CAM))
            {
                SceneManager.MyFileManagementMenu.MenuItemOpenCAM_2007_PS2_Click();
            }
            ImGui.Separator();
            if (ImGui.MenuItem(LangText.Menu_File_Open_2007PS2_LIT))
            {
                SceneManager.MyFileManagementMenu.MenuItemOpenLIT_2007_PS2_Click();
            }
            if (ImGui.MenuItem(LangText.Menu_File_Open_2007PS2_ETS))
            {
                SceneManager.MyFileManagementMenu.MenuItemOpenETS_2007_PS2_Click();
            }
            if (ImGui.MenuItem(LangText.Menu_File_Open_2007PS2_EMI))
            {
                SceneManager.MyFileManagementMenu.MenuItemOpenEMI_2007_PS2_Click();
            }
            if (ImGui.MenuItem(LangText.Menu_File_Open_2007PS2_ESE))
            {
                SceneManager.MyFileManagementMenu.MenuItemOpenESE_2007_PS2_Click();
            }
        }

        private static void Open_ITA_AEV_File_UHD() 
        {
            if (ImGui.MenuItem(LangText.Menu_File_Open_UHD_ITA))
            {
                SceneManager.MyFileManagementMenu.MenuItemOpenITA_UHD_Click();
            }
            if (ImGui.MenuItem(LangText.Menu_File_Open_UHD_AEV))
            {
                SceneManager.MyFileManagementMenu.MenuItemOpenAEV_UHD_Click();
            }
            if (ImGui.MenuItem(LangText.Menu_File_Open_UHD_CAM))
            {
                SceneManager.MyFileManagementMenu.MenuItemOpenCAM_UHD_Click();
            }
            if (ImGui.MenuItem(LangText.Menu_File_Open_UHD_BLK))
            {
                SceneManager.MyFileManagementMenu.MenuItemOpenBLK_UHD_Click();
            }
        }

        private static void Open_File_UHD_PS4NS() 
        {
            if (ImGui.MenuItem(LangText.Menu_File_Open_UHD_PS4NS_LIT))
            {
                SceneManager.MyFileManagementMenu.MenuItemOpenLIT_UHD_PS4NS_Click();
            }
            if (ImGui.MenuItem(LangText.Menu_File_Open_UHD_PS4NS_ETS))
            {
                SceneManager.MyFileManagementMenu.MenuItemOpenETS_UHD_PS4NS_Click();
            }
            if (ImGui.MenuItem(LangText.Menu_File_Open_UHD_PS4NS_EMI))
            {
                SceneManager.MyFileManagementMenu.MenuItemOpenEMI_UHD_PS4NS_Click();
            }
            if (ImGui.MenuItem(LangText.Menu_File_Open_UHD_PS4NS_ESE))
            {
                SceneManager.MyFileManagementMenu.MenuItemOpenESE_UHD_PS4NS_Click();
            }
        }

        private static void Open_ITA_AEV_File_PS4NS() 
        {
            if (ImGui.MenuItem(LangText.Menu_File_Open_PS4NS_ITA))
            {
                SceneManager.MyFileManagementMenu.MenuItemOpenITA_PS4NS_Click();
            }
            if (ImGui.MenuItem(LangText.Menu_File_Open_PS4NS_AEV))
            {
                SceneManager.MyFileManagementMenu.MenuItemOpenAEV_PS4NS_Click();
            }
            if (ImGui.MenuItem(LangText.Menu_File_Open_PS4NS_CAM))
            {
                SceneManager.MyFileManagementMenu.MenuItemOpenCAM_PS4NS_Click();
            }
            if (ImGui.MenuItem(LangText.Menu_File_Open_PS4NS_BLK))
            {
                SceneManager.MyFileManagementMenu.MenuItemOpenBLK_PS4NS_Click();
            }
        }

        #endregion

    }
}
