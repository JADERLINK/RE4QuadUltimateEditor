using Archives.AProject;
using FilePicker;
using GuiControl.Controls;
using MultiPlatformOS;
using Re4QuadLangSRC;
using Re4QuadSRC.Enums;
using SimpleEndianBinaryIO;
using System;
using System.IO;
namespace Re4QuadSRC
{
    public class FileManagementMenu
    {
        private readonly ZNativePickerDialogZ.PickerDialog.OpenFileDialog openFileDialogIDXBIG;
        private readonly ZNativePickerDialogZ.PickerDialog.OpenFileDialog openFileDialogIDXJ;
        private readonly ZNativePickerDialogZ.PickerDialog.OpenFileDialog openFileDialogIDXRE4VRDAS;

        private readonly ZNativePickerDialogZ.PickerDialog.OpenFileDialog openFileDialogAEV;
        private readonly ZNativePickerDialogZ.PickerDialog.OpenFileDialog openFileDialogBLK;
        private readonly ZNativePickerDialogZ.PickerDialog.OpenFileDialog openFileDialogCAM;
        private readonly ZNativePickerDialogZ.PickerDialog.OpenFileDialog openFileDialogDSE;
        private readonly ZNativePickerDialogZ.PickerDialog.OpenFileDialog openFileDialogEAR;
        private readonly ZNativePickerDialogZ.PickerDialog.OpenFileDialog openFileDialogEFFBLOB;
        private readonly ZNativePickerDialogZ.PickerDialog.OpenFileDialog openFileDialogEFFBLOBBIG;
        private readonly ZNativePickerDialogZ.PickerDialog.OpenFileDialog openFileDialogEMI;
        private readonly ZNativePickerDialogZ.PickerDialog.OpenFileDialog openFileDialogESE;
        private readonly ZNativePickerDialogZ.PickerDialog.OpenFileDialog openFileDialogESL;
        private readonly ZNativePickerDialogZ.PickerDialog.OpenFileDialog openFileDialogETS;
        private readonly ZNativePickerDialogZ.PickerDialog.OpenFileDialog openFileDialogFSE;
        private readonly ZNativePickerDialogZ.PickerDialog.OpenFileDialog openFileDialogITA;
        private readonly ZNativePickerDialogZ.PickerDialog.OpenFileDialog openFileDialogLIT;
        private readonly ZNativePickerDialogZ.PickerDialog.OpenFileDialog openFileDialogQuadCustom;
        private readonly ZNativePickerDialogZ.PickerDialog.OpenFileDialog openFileDialogSAR;

        private readonly ZNativePickerDialogZ.PickerDialog.SaveFileDialog saveFileDialogAEV;
        private readonly ZNativePickerDialogZ.PickerDialog.SaveFileDialog saveFileDialogBLK;
        private readonly ZNativePickerDialogZ.PickerDialog.SaveFileDialog saveFileDialogCAM;
        private readonly ZNativePickerDialogZ.PickerDialog.SaveFileDialog saveFileDialogDSE;
        private readonly ZNativePickerDialogZ.PickerDialog.SaveFileDialog saveFileDialogEAR;
        private readonly ZNativePickerDialogZ.PickerDialog.SaveFileDialog saveFileDialogEFFBLOB;
        private readonly ZNativePickerDialogZ.PickerDialog.SaveFileDialog saveFileDialogEFFBLOBBIG;
        private readonly ZNativePickerDialogZ.PickerDialog.SaveFileDialog saveFileDialogEMI;
        private readonly ZNativePickerDialogZ.PickerDialog.SaveFileDialog saveFileDialogESE;
        private readonly ZNativePickerDialogZ.PickerDialog.SaveFileDialog saveFileDialogESL;
        private readonly ZNativePickerDialogZ.PickerDialog.SaveFileDialog saveFileDialogETS;
        private readonly ZNativePickerDialogZ.PickerDialog.SaveFileDialog saveFileDialogFSE;
        private readonly ZNativePickerDialogZ.PickerDialog.SaveFileDialog saveFileDialogITA;
        private readonly ZNativePickerDialogZ.PickerDialog.SaveFileDialog saveFileDialogLIT;
        private readonly ZNativePickerDialogZ.PickerDialog.SaveFileDialog saveFileDialogQuadCustom;
        private readonly ZNativePickerDialogZ.PickerDialog.SaveFileDialog saveFileDialogSAR;

        public FileManagementMenu()
        {
            openFileDialogIDXBIG = new ZNativePickerDialogZ.PickerDialog.OpenFileDialog();
            openFileDialogIDXJ = new ZNativePickerDialogZ.PickerDialog.OpenFileDialog();
            openFileDialogIDXRE4VRDAS = new ZNativePickerDialogZ.PickerDialog.OpenFileDialog();

            openFileDialogAEV = new ZNativePickerDialogZ.PickerDialog.OpenFileDialog();
            openFileDialogBLK = new ZNativePickerDialogZ.PickerDialog.OpenFileDialog();
            openFileDialogCAM = new ZNativePickerDialogZ.PickerDialog.OpenFileDialog();
            openFileDialogDSE = new ZNativePickerDialogZ.PickerDialog.OpenFileDialog();
            openFileDialogEAR = new ZNativePickerDialogZ.PickerDialog.OpenFileDialog();
            openFileDialogEFFBLOB = new ZNativePickerDialogZ.PickerDialog.OpenFileDialog();
            openFileDialogEFFBLOBBIG = new ZNativePickerDialogZ.PickerDialog.OpenFileDialog();
            openFileDialogEMI = new ZNativePickerDialogZ.PickerDialog.OpenFileDialog();
            openFileDialogESE = new ZNativePickerDialogZ.PickerDialog.OpenFileDialog();
            openFileDialogESL = new ZNativePickerDialogZ.PickerDialog.OpenFileDialog();
            openFileDialogETS = new ZNativePickerDialogZ.PickerDialog.OpenFileDialog();
            openFileDialogFSE = new ZNativePickerDialogZ.PickerDialog.OpenFileDialog();
            openFileDialogITA = new ZNativePickerDialogZ.PickerDialog.OpenFileDialog();
            openFileDialogLIT = new ZNativePickerDialogZ.PickerDialog.OpenFileDialog();
            openFileDialogQuadCustom = new ZNativePickerDialogZ.PickerDialog.OpenFileDialog();
            openFileDialogSAR = new ZNativePickerDialogZ.PickerDialog.OpenFileDialog();

            saveFileDialogAEV = new ZNativePickerDialogZ.PickerDialog.SaveFileDialog();
            saveFileDialogBLK = new ZNativePickerDialogZ.PickerDialog.SaveFileDialog();
            saveFileDialogCAM = new ZNativePickerDialogZ.PickerDialog.SaveFileDialog();
            saveFileDialogDSE = new ZNativePickerDialogZ.PickerDialog.SaveFileDialog();
            saveFileDialogEAR = new ZNativePickerDialogZ.PickerDialog.SaveFileDialog();
            saveFileDialogEFFBLOB = new ZNativePickerDialogZ.PickerDialog.SaveFileDialog();
            saveFileDialogEFFBLOBBIG = new ZNativePickerDialogZ.PickerDialog.SaveFileDialog();
            saveFileDialogEMI = new ZNativePickerDialogZ.PickerDialog.SaveFileDialog();
            saveFileDialogESE = new ZNativePickerDialogZ.PickerDialog.SaveFileDialog();
            saveFileDialogESL = new ZNativePickerDialogZ.PickerDialog.SaveFileDialog();
            saveFileDialogETS = new ZNativePickerDialogZ.PickerDialog.SaveFileDialog();
            saveFileDialogFSE = new ZNativePickerDialogZ.PickerDialog.SaveFileDialog();
            saveFileDialogITA = new ZNativePickerDialogZ.PickerDialog.SaveFileDialog();
            saveFileDialogLIT = new ZNativePickerDialogZ.PickerDialog.SaveFileDialog();
            saveFileDialogQuadCustom = new ZNativePickerDialogZ.PickerDialog.SaveFileDialog();
            saveFileDialogSAR = new ZNativePickerDialogZ.PickerDialog.SaveFileDialog();


            this.openFileDialogIDXBIG.AddFilter("IDXBIG File", FileDialogHelper.BuildFilter("*.IDXBIG"));
            this.openFileDialogIDXBIG.Title = LangText.openFileDialogIDXBIG;

            this.openFileDialogIDXJ.AddFilter("IDXJ File", FileDialogHelper.BuildFilter("*.IDXJ"));
            this.openFileDialogIDXJ.Title = LangText.openFileDialogIDXJ;

            this.openFileDialogIDXRE4VRDAS.AddFilter("IDXRE4VRDAS File", FileDialogHelper.BuildFilter("*.IDXRE4VRDAS"));
            this.openFileDialogIDXRE4VRDAS.Title = LangText.openFileDialogIDXRE4VRDAS;

            this.openFileDialogAEV.AddFilter("AEV File", FileDialogHelper.BuildFilter("*.AEV"));
            this.openFileDialogAEV.Title = LangText.openFileDialogAEV;

            this.openFileDialogBLK.AddFilter("BLK File", FileDialogHelper.BuildFilter("*.BLK"));
            this.openFileDialogBLK.Title = LangText.openFileDialogBLK;

            this.openFileDialogCAM.AddFilter("CAM File", FileDialogHelper.BuildFilter("*.CAM"));
            this.openFileDialogCAM.Title = LangText.openFileDialogCAM;

            this.openFileDialogDSE.AddFilter("DSE File", FileDialogHelper.BuildFilter("*.DSE"));
            this.openFileDialogDSE.Title = LangText.openFileDialogDSE;

            this.openFileDialogEAR.AddFilter("EAR File", FileDialogHelper.BuildFilter("*.EAR"));
            this.openFileDialogEAR.Title = LangText.openFileDialogEAR;

            this.openFileDialogEFFBLOB.AddFilter("EFFBLOB File", FileDialogHelper.BuildFilter("*.EFFBLOB"));
            this.openFileDialogEFFBLOB.Title = LangText.openFileDialogEFFBLOB;

            this.openFileDialogEFFBLOBBIG.AddFilter("EFFBLOBBIG File", FileDialogHelper.BuildFilter("*.EFFBLOBBIG"));
            this.openFileDialogEFFBLOBBIG.Title = LangText.openFileDialogEFFBLOBBIG;

            this.openFileDialogEMI.AddFilter("EMI File", FileDialogHelper.BuildFilter("*.EMI"));
            this.openFileDialogEMI.Title = LangText.openFileDialogEMI;

            this.openFileDialogESE.AddFilter("ESE File", FileDialogHelper.BuildFilter("*.ESE"));
            this.openFileDialogESE.Title = LangText.openFileDialogESE;

            this.openFileDialogESL.AddFilter("ESL File", FileDialogHelper.BuildFilter("*.ESL"));
            this.openFileDialogESL.Title = LangText.openFileDialogESL;

            this.openFileDialogETS.AddFilter("ETS File", FileDialogHelper.BuildFilter("*.ETS"));
            this.openFileDialogETS.Title = LangText.openFileDialogETS;

            this.openFileDialogFSE.AddFilter("FSE File", FileDialogHelper.BuildFilter("*.FSE"));
            this.openFileDialogFSE.Title = LangText.openFileDialogFSE;

            this.openFileDialogITA.AddFilter("ITA File", FileDialogHelper.BuildFilter("*.ITA"));
            this.openFileDialogITA.Title = LangText.openFileDialogITA;

            this.openFileDialogLIT.AddFilter("LIT File", FileDialogHelper.BuildFilter("*.LIT"));
            this.openFileDialogLIT.Title = LangText.openFileDialogLIT;

            this.openFileDialogQuadCustom.AddFilter("QuadCustom File", FileDialogHelper.BuildFilter("*.QuadCustom"));
            this.openFileDialogQuadCustom.Title = LangText.openFileDialogQuadCustom;

            this.openFileDialogSAR.AddFilter("SAR File", FileDialogHelper.BuildFilter("*.SAR"));
            this.openFileDialogSAR.Title = LangText.openFileDialogSAR;

            this.saveFileDialogAEV.DefaultExtension = "AEV";
            this.saveFileDialogAEV.AddFilter("AEV File", FileDialogHelper.BuildFilter("*.AEV"));
            this.saveFileDialogAEV.Title = LangText.saveFileDialogAEV;

            this.saveFileDialogBLK.DefaultExtension = "BLK";
            this.saveFileDialogBLK.AddFilter("BLK File", FileDialogHelper.BuildFilter("*.BLK"));
            this.saveFileDialogBLK.Title = LangText.saveFileDialogBLK;

            this.saveFileDialogCAM.DefaultExtension = "CAM";
            this.saveFileDialogCAM.AddFilter("CAM File", FileDialogHelper.BuildFilter("*.CAM"));
            this.saveFileDialogCAM.Title = LangText.saveFileDialogCAM;

            this.saveFileDialogDSE.DefaultExtension = "DSE";
            this.saveFileDialogDSE.AddFilter("DSE File", FileDialogHelper.BuildFilter("*.DSE"));
            this.saveFileDialogDSE.Title = LangText.saveFileDialogDSE;

            this.saveFileDialogEAR.DefaultExtension = "EAR";
            this.saveFileDialogEAR.AddFilter("EAR File", FileDialogHelper.BuildFilter("*.EAR"));
            this.saveFileDialogEAR.Title = LangText.saveFileDialogEAR;

            this.saveFileDialogEFFBLOB.DefaultExtension = "EFFBLOB";
            this.saveFileDialogEFFBLOB.AddFilter("EFFBLOB File", FileDialogHelper.BuildFilter("*.EFFBLOB"));
            this.saveFileDialogEFFBLOB.Title = LangText.saveFileDialogEFFBLOB;

            this.saveFileDialogEFFBLOBBIG.DefaultExtension = "EFFBLOBBIG";
            this.saveFileDialogEFFBLOBBIG.AddFilter("EFFBLOBBIG File", FileDialogHelper.BuildFilter("*.EFFBLOBBIG"));
            this.saveFileDialogEFFBLOBBIG.Title = LangText.saveFileDialogEFFBLOBBIG;

            this.saveFileDialogEMI.DefaultExtension = "EMI";
            this.saveFileDialogEMI.AddFilter("EMI File", FileDialogHelper.BuildFilter("*.EMI"));
            this.saveFileDialogEMI.Title = LangText.saveFileDialogEMI;

            this.saveFileDialogESE.DefaultExtension = "ESE";
            this.saveFileDialogESE.AddFilter("ESE File", FileDialogHelper.BuildFilter("*.ESE"));
            this.saveFileDialogESE.Title = LangText.saveFileDialogESE;

            this.saveFileDialogESL.DefaultExtension = "ESL";
            this.saveFileDialogESL.AddFilter("ESL File", FileDialogHelper.BuildFilter("*.ESL"));
            this.saveFileDialogESL.Title = LangText.saveFileDialogESL;

            this.saveFileDialogETS.DefaultExtension = "ETS";
            this.saveFileDialogETS.AddFilter("ETS File", FileDialogHelper.BuildFilter("*.ETS"));
            this.saveFileDialogETS.Title = LangText.saveFileDialogETS;

            this.saveFileDialogFSE.DefaultExtension = "FSE";
            this.saveFileDialogFSE.AddFilter("FSE File", FileDialogHelper.BuildFilter("*.FSE"));
            this.saveFileDialogFSE.Title = LangText.saveFileDialogFSE;

            this.saveFileDialogITA.DefaultExtension = "ITA";
            this.saveFileDialogITA.AddFilter("ITA File", FileDialogHelper.BuildFilter("*.ITA"));
            this.saveFileDialogITA.Title = LangText.saveFileDialogITA;

            this.saveFileDialogLIT.DefaultExtension = "LIT";
            this.saveFileDialogLIT.AddFilter("LIT File", FileDialogHelper.BuildFilter("*.LIT"));
            this.saveFileDialogLIT.Title = LangText.saveFileDialogLIT;

            this.saveFileDialogQuadCustom.DefaultExtension = "QuadCustom";
            this.saveFileDialogQuadCustom.AddFilter("QuadCustom File", FileDialogHelper.BuildFilter("*.QuadCustom"));
            this.saveFileDialogQuadCustom.Title = LangText.saveFileDialogQuadCustom;

            this.saveFileDialogSAR.DefaultExtension = "SAR";
            this.saveFileDialogSAR.AddFilter("SAR File", FileDialogHelper.BuildFilter("*.SAR"));
            this.saveFileDialogSAR.Title = LangText.saveFileDialogSAR;

        }

        private static void Want_Update_SceneGL_MoveObjSelection_OrbitCamera() 
        {
            Viewport3D.UpdateSceneGL();
            ViewportPanel.To_Want_Update_MoveObjSelection();
            ViewportPanel.To_Want_Update_OrbitCamera();
        }

        #pragma warning disable CA1822

        #region  project salve and repack

        public void MenuItem_Project_SaveAllFiles_SelectedProject_Click()
        {
            if (SceneManager.MyESL?.FileESL != null) { Save_ESL(SceneManager.FilePathESL); }
            if (SceneManager.MyQuadCustom?.FileQuadCustom != null) { Save_QuadCustom(SceneManager.FilePathQuadCustom); }
           
            if (SceneManager.SelectedProject != null)
            {
                ConsoleLog.Add(LangText.ConsoleLog_SaveAllFiles_Start + " " + SceneManager.SelectedProject?.ProjectName ?? "", LogType.NORMAL);
                Save_ALL_Files_ANY_Project(SceneManager.SelectedProject);
                ConsoleLog.Add(LangText.ConsoleLog_SaveAllFiles_End + " " + SceneManager.SelectedProject?.ProjectName ?? "", LogType.NORMAL);
            }

        }

        public void MenuItem_Project_SaveAllFiles_AllProjects_Click()
        {
            if (SceneManager.MyESL?.FileESL != null) { Save_ESL(SceneManager.FilePathESL); }
            if (SceneManager.MyQuadCustom?.FileQuadCustom != null) { Save_QuadCustom(SceneManager.FilePathQuadCustom); }

            foreach (var project in SceneManager.ProjectsDic.Values)
            {
                ConsoleLog.Add(LangText.ConsoleLog_SaveAllFiles_Start + " " + SceneManager.SelectedProject?.ProjectName ?? "", LogType.NORMAL);
                Save_ALL_Files_ANY_Project(project);
                ConsoleLog.Add(LangText.ConsoleLog_SaveAllFiles_End + " " + SceneManager.SelectedProject?.ProjectName ?? "", LogType.NORMAL);
            }
        }

        public void MenuItem_Project_Repack_SelectedProject_Click()
        {
            MenuItem_Project_SaveAllFiles_SelectedProject_Click();
            MultiFileManager.Project_Repack_SelectedProject();
        }

        public void MenuItem_Project_Repack_AllProjects_Click()
        {
            MenuItem_Project_SaveAllFiles_AllProjects_Click();
            MultiFileManager.Project_Repack_AllProjects();
        }


        #endregion

        #region open Project from IDX*

        public void MenuItem_Open_Project_IDXBIG_Click()
        {
            UseFilePicker.OpenFileDialog(openFileDialogIDXBIG, openFileDialogIDX_FileOk, (openFileDialogIDXBIG, ProjectVersion.BIG_ENDIAN));
        }

        public void MenuItem_Open_Project_IDXJ_2007PS2_Click()
        {
            UseFilePicker.OpenFileDialog(openFileDialogIDXJ, openFileDialogIDX_FileOk, (openFileDialogIDXJ, ProjectVersion.V2007_PS2));
        }

        public void MenuItem_Open_Project_IDXJ_UHD_Click()
        {
            UseFilePicker.OpenFileDialog(openFileDialogIDXJ, openFileDialogIDX_FileOk, (openFileDialogIDXJ, ProjectVersion.UHD_VR));
        }

        public void MenuItem_Open_Project_IDXJ_PS4NS_Click()
        {
            UseFilePicker.OpenFileDialog(openFileDialogIDXJ, openFileDialogIDX_FileOk, (openFileDialogIDXJ, ProjectVersion.PS4_NS));
        }

        public void MenuItem_Open_Project_IDXRE4VRDAS_Click()
        {
            UseFilePicker.OpenFileDialog(openFileDialogIDXRE4VRDAS, openFileDialogIDX_FileOk, (openFileDialogIDXRE4VRDAS, ProjectVersion.UHD_VR));
        }

        private void openFileDialogIDX_FileOk((ZNativePickerDialogZ.PickerDialog.OpenFileDialog openFileDialogIDX, ProjectVersion Version) data)
        {
            string FileName = data.openFileDialogIDX.FileName;
            data.openFileDialogIDX.InitialDirectory = Path.GetDirectoryName(FileName);
            data.openFileDialogIDX.FileName = null;

            SceneManager.TreeViewUpdateSelectedsClear();
            Want_Update_SceneGL_MoveObjSelection_OrbitCamera();

            ConsoleLog.Add($"{LangText.ConsoleLog_Opening_Project} {Path.GetFileName(FileName)}", LogType.NORMAL);

            FileInfo fileInfo;
            try
            {
                fileInfo = new FileInfo(FileName);
            }
            catch (Exception ex)
            {
                ConsoleLog.Add(ex);
                ConsoleLog.Add(LangText.ConsoleLog_Opening_Project_Error, LogType.ERROR);
                return;
            }

            if (fileInfo.Exists == false)
            {
                ConsoleLog.Add(LangText.ConsoleLog_Opening_Project_Not_Exist, LogType.ERROR);
                return;
            }

            if (fileInfo == null) { return; }

            if (fileInfo.Length > 0x1000000)
            {
                ConsoleLog.Add(LangText.ConsoleLog_File16MB, LogType.WARNING);
                ConsoleLog.Add(LangText.ConsoleLog_Opening_Project_Error, LogType.ERROR);
                return;
            }
            else if (fileInfo.Length == 0)
            {
                ConsoleLog.Add(LangText.ConsoleLog_File0MB, LogType.WARNING);
                ConsoleLog.Add(LangText.ConsoleLog_Opening_Project_Error, LogType.ERROR);
                return;
            }


            StreamReader file;
            try
            {
                file = fileInfo.OpenText();
            }
            catch (Exception ex)
            {
                ConsoleLog.Add(ex);
                ConsoleLog.Add(LangText.ConsoleLog_Opening_Project_Error, LogType.ERROR);
                return;
            }

            if (file == null) { return; }

            try
            {
                MultiFileManager.OpenFileIDX(fileInfo, file, data.Version);
                ConsoleLog.Add(LangText.ConsoleLog_Opening_Project_Sucess, LogType.INFO);
            }
            catch (Exception ex)
            {
                ConsoleLog.Add(ex);
                ConsoleLog.Add(LangText.ConsoleLog_Opening_Project_Error, LogType.ERROR);
                return;
            }
            finally
            {
                file.Close();
            }

        }

        #endregion

        #region Gerenciamento de arquivos //new

        public void MenuItemNewESL_Click()
        {
            SceneManager.TreeViewUpdateSelectedsClear();
            FileManager.NewFileESL(Endianness.LittleEndian);
            SceneManager.FilePathESL = null;
            Want_Update_SceneGL_MoveObjSelection_OrbitCamera();
        }

        public void MenuItemNewESL_BIG_Click()
        {
            SceneManager.TreeViewUpdateSelectedsClear();
            FileManager.NewFileESL(Endianness.BigEndian);
            SceneManager.FilePathESL = null;
            Want_Update_SceneGL_MoveObjSelection_OrbitCamera();
        }

        public void MenuItemNewETS_2007_PS2_Click()
        {
            SceneManager.TreeViewUpdateSelectedsClear();
            FileManager.NewFileETS(SceneManager.SelectedProject, IsRe4Version3.V2007PS2);
            SceneManager.SelectedProject.FilePathETS = null;
            Want_Update_SceneGL_MoveObjSelection_OrbitCamera();
        }

        public void MenuItemNewETS_UHD_PS4NS_Click()
        {
            SceneManager.TreeViewUpdateSelectedsClear();
            FileManager.NewFileETS(SceneManager.SelectedProject, IsRe4Version3.UHD_PS4NS);
            SceneManager.SelectedProject.FilePathETS = null;
            Want_Update_SceneGL_MoveObjSelection_OrbitCamera();
        }

        public void MenuItemNewETS_BIG_Click()
        {
            SceneManager.TreeViewUpdateSelectedsClear();
            FileManager.NewFileETS(SceneManager.SelectedProject, IsRe4Version3.BIG_ENDIAN);
            SceneManager.SelectedProject.FilePathETS = null;
            Want_Update_SceneGL_MoveObjSelection_OrbitCamera();
        }

        public void MenuItemNewITA_2007_PS2_Click()
        {
            SceneManager.TreeViewUpdateSelectedsClear();
            FileManager.NewFileITA(SceneManager.SelectedProject, IsRe4Version4.V2007PS2);
            SceneManager.SelectedProject.FilePathITA = null;
            Want_Update_SceneGL_MoveObjSelection_OrbitCamera();
        }

        public void MenuItemNewITA_UHD_Click()
        {
            SceneManager.TreeViewUpdateSelectedsClear();
            FileManager.NewFileITA(SceneManager.SelectedProject, IsRe4Version4.UHD);
            SceneManager.SelectedProject.FilePathITA = null;
            Want_Update_SceneGL_MoveObjSelection_OrbitCamera();
        }

        public void MenuItemNewITA_PS4NS_Click()
        {
            SceneManager.TreeViewUpdateSelectedsClear();
            FileManager.NewFileITA(SceneManager.SelectedProject, IsRe4Version4.PS4NS);
            SceneManager.SelectedProject.FilePathITA = null;
            Want_Update_SceneGL_MoveObjSelection_OrbitCamera();
        }

        public void MenuItemNewITA_BIG_Click()
        {
            SceneManager.TreeViewUpdateSelectedsClear();
            FileManager.NewFileITA(SceneManager.SelectedProject, IsRe4Version4.BIG_ENDIAN);
            SceneManager.SelectedProject.FilePathITA = null;
            Want_Update_SceneGL_MoveObjSelection_OrbitCamera();
        }

        public void MenuItemNewAEV_2007_PS2_Click()
        {
            SceneManager.TreeViewUpdateSelectedsClear();
            FileManager.NewFileAEV(SceneManager.SelectedProject, IsRe4Version4.V2007PS2);
            SceneManager.SelectedProject.FilePathAEV = null;
            Want_Update_SceneGL_MoveObjSelection_OrbitCamera();
        }

        public void MenuItemNewAEV_UHD_Click()
        {
            SceneManager.TreeViewUpdateSelectedsClear();
            FileManager.NewFileAEV(SceneManager.SelectedProject, IsRe4Version4.UHD);
            SceneManager.SelectedProject.FilePathAEV = null;
            Want_Update_SceneGL_MoveObjSelection_OrbitCamera();
        }

        public void MenuItemNewAEV_PS4NS_Click()
        {
            SceneManager.TreeViewUpdateSelectedsClear();
            FileManager.NewFileAEV(SceneManager.SelectedProject, IsRe4Version4.PS4NS);
            SceneManager.SelectedProject.FilePathAEV = null;
            Want_Update_SceneGL_MoveObjSelection_OrbitCamera();
        }

        public void MenuItemNewAEV_BIG_Click()
        {
            SceneManager.TreeViewUpdateSelectedsClear();
            FileManager.NewFileAEV(SceneManager.SelectedProject, IsRe4Version4.BIG_ENDIAN);
            SceneManager.SelectedProject.FilePathAEV = null;
            Want_Update_SceneGL_MoveObjSelection_OrbitCamera();
        }


        public void MenuItemNewDSE_Click()
        {
            SceneManager.TreeViewUpdateSelectedsClear();
            FileManager.NewFileDSE(SceneManager.SelectedProject, Endianness.LittleEndian);
            SceneManager.SelectedProject.FilePathDSE = null;
            Want_Update_SceneGL_MoveObjSelection_OrbitCamera();
        }

        public void MenuItemNewDSE_BIG_Click()
        {
            SceneManager.TreeViewUpdateSelectedsClear();
            FileManager.NewFileDSE(SceneManager.SelectedProject, Endianness.BigEndian);
            SceneManager.SelectedProject.FilePathDSE = null;
            Want_Update_SceneGL_MoveObjSelection_OrbitCamera();
        }

        public void MenuItemNewFSE_Click()
        {
            SceneManager.TreeViewUpdateSelectedsClear();
            FileManager.NewFileFSE(SceneManager.SelectedProject, Endianness.LittleEndian);
            SceneManager.SelectedProject.FilePathFSE = null;
            Want_Update_SceneGL_MoveObjSelection_OrbitCamera();
        }

        public void MenuItemNewFSE_BIG_Click()
        {
            SceneManager.TreeViewUpdateSelectedsClear();
            FileManager.NewFileFSE(SceneManager.SelectedProject, Endianness.BigEndian);
            SceneManager.SelectedProject.FilePathFSE = null;
            Want_Update_SceneGL_MoveObjSelection_OrbitCamera();
        }

        public void MenuItemNewSAR_Click()
        {
            SceneManager.TreeViewUpdateSelectedsClear();
            FileManager.NewFileSAR(SceneManager.SelectedProject, Endianness.LittleEndian);
            SceneManager.SelectedProject.FilePathSAR = null;
            Want_Update_SceneGL_MoveObjSelection_OrbitCamera();
        }

        public void MenuItemNewSAR_BIG_Click()
        {
            SceneManager.TreeViewUpdateSelectedsClear();
            FileManager.NewFileSAR(SceneManager.SelectedProject, Endianness.BigEndian);
            SceneManager.SelectedProject.FilePathSAR = null;
            Want_Update_SceneGL_MoveObjSelection_OrbitCamera();
        }

        public void MenuItemNewEAR_Click()
        {
            SceneManager.TreeViewUpdateSelectedsClear();
            FileManager.NewFileEAR(SceneManager.SelectedProject, Endianness.LittleEndian);
            SceneManager.SelectedProject.FilePathEAR = null;
            Want_Update_SceneGL_MoveObjSelection_OrbitCamera();
        }

        public void MenuItemNewEAR_BIG_Click()
        {
            SceneManager.TreeViewUpdateSelectedsClear();
            FileManager.NewFileEAR(SceneManager.SelectedProject, Endianness.BigEndian);
            SceneManager.SelectedProject.FilePathEAR = null;
            Want_Update_SceneGL_MoveObjSelection_OrbitCamera();
        }

        public void MenuItemNewEMI_2007_PS2_Click()
        {
            SceneManager.TreeViewUpdateSelectedsClear();
            FileManager.NewFileEMI(SceneManager.SelectedProject, IsRe4Version3.V2007PS2);
            SceneManager.SelectedProject.FilePathEMI = null;
            Want_Update_SceneGL_MoveObjSelection_OrbitCamera();
        }

        public void MenuItemNewEMI_UHD_PS4NS_Click()
        {
            SceneManager.TreeViewUpdateSelectedsClear();
            FileManager.NewFileEMI(SceneManager.SelectedProject, IsRe4Version3.UHD_PS4NS);
            SceneManager.SelectedProject.FilePathEMI = null;
            Want_Update_SceneGL_MoveObjSelection_OrbitCamera();
        }

        public void MenuItemNewEMI_BIG_Click()
        {
            SceneManager.TreeViewUpdateSelectedsClear();
            FileManager.NewFileEMI(SceneManager.SelectedProject, IsRe4Version3.BIG_ENDIAN);
            SceneManager.SelectedProject.FilePathEMI = null;
            Want_Update_SceneGL_MoveObjSelection_OrbitCamera();
        }

        public void MenuItemNewESE_2007_PS2_Click()
        {
            SceneManager.TreeViewUpdateSelectedsClear();
            FileManager.NewFileESE(SceneManager.SelectedProject, IsRe4Version3.V2007PS2);
            SceneManager.SelectedProject.FilePathESE = null;
            Want_Update_SceneGL_MoveObjSelection_OrbitCamera();
        }

        public void MenuItemNewESE_UHD_PS4NS_Click()
        {
            SceneManager.TreeViewUpdateSelectedsClear();
            FileManager.NewFileESE(SceneManager.SelectedProject, IsRe4Version3.UHD_PS4NS);
            SceneManager.SelectedProject.FilePathESE = null;
            Want_Update_SceneGL_MoveObjSelection_OrbitCamera();
        }

        public void MenuItemNewESE_BIG_Click()
        {
            SceneManager.TreeViewUpdateSelectedsClear();
            FileManager.NewFileESE(SceneManager.SelectedProject, IsRe4Version3.BIG_ENDIAN);
            SceneManager.SelectedProject.FilePathESE = null;
            Want_Update_SceneGL_MoveObjSelection_OrbitCamera();
        }

        public void MenuItemNewQuadCustom_Click()
        {
            SceneManager.TreeViewUpdateSelectedsClear();
            FileManager.NewFileQuadCustom();
            SceneManager.FilePathQuadCustom = null;
            Want_Update_SceneGL_MoveObjSelection_OrbitCamera();
        }

        public void MenuItemNewLIT_2007_PS2_Click()
        {
            SceneManager.TreeViewUpdateSelectedsClear();
            FileManager.NewFileLIT(SceneManager.SelectedProject, IsRe4Version3.V2007PS2);
            SceneManager.SelectedProject.FilePathLIT = null;
            Want_Update_SceneGL_MoveObjSelection_OrbitCamera();
        }

        public void MenuItemNewLIT_UHD_PS4NS_Click()
        {
            SceneManager.TreeViewUpdateSelectedsClear();
            FileManager.NewFileLIT(SceneManager.SelectedProject, IsRe4Version3.UHD_PS4NS);
            SceneManager.SelectedProject.FilePathLIT = null;
            Want_Update_SceneGL_MoveObjSelection_OrbitCamera();
        }

        public void MenuItemNewLIT_BIG_Click()
        {
            SceneManager.TreeViewUpdateSelectedsClear();
            FileManager.NewFileLIT(SceneManager.SelectedProject, IsRe4Version3.BIG_ENDIAN);
            SceneManager.SelectedProject.FilePathLIT = null;
            Want_Update_SceneGL_MoveObjSelection_OrbitCamera();
        }

        public void MenuItemNewEFFBLOB_Click()
        {
            SceneManager.TreeViewUpdateSelectedsClear();
            FileManager.NewFileEFFBLOB(SceneManager.SelectedProject, Endianness.LittleEndian);
            SceneManager.SelectedProject.FilePathEFFBLOB = null;
            Want_Update_SceneGL_MoveObjSelection_OrbitCamera();
        }

        public void MenuItemNewEFFBLOBBIG_Click()
        {
            SceneManager.TreeViewUpdateSelectedsClear();
            FileManager.NewFileEFFBLOB(SceneManager.SelectedProject, Endianness.BigEndian);
            SceneManager.SelectedProject.FilePathEFFBLOB = null;
            Want_Update_SceneGL_MoveObjSelection_OrbitCamera();
        }

        public void MenuItemNewCAM_BIG_Click()
        {
            SceneManager.TreeViewUpdateSelectedsClear();
            FileManager.NewFileCAM(SceneManager.SelectedProject, IsRe4Version4.BIG_ENDIAN);
            SceneManager.SelectedProject.FilePathCAM = null;
            Want_Update_SceneGL_MoveObjSelection_OrbitCamera();
        }

        public void MenuItemNewCAM_2007_PS2_Click()
        {
            SceneManager.TreeViewUpdateSelectedsClear();
            FileManager.NewFileCAM(SceneManager.SelectedProject, IsRe4Version4.V2007PS2);
            SceneManager.SelectedProject.FilePathCAM = null;
            Want_Update_SceneGL_MoveObjSelection_OrbitCamera();
        }

        public void MenuItemNewCAM_UHD_Click()
        {
            SceneManager.TreeViewUpdateSelectedsClear();
            FileManager.NewFileCAM(SceneManager.SelectedProject, IsRe4Version4.UHD);
            SceneManager.SelectedProject.FilePathCAM = null;
            Want_Update_SceneGL_MoveObjSelection_OrbitCamera();
        }

        public void MenuItemNewCAM_PS4NS_Click()
        {
            SceneManager.TreeViewUpdateSelectedsClear();
            FileManager.NewFileCAM(SceneManager.SelectedProject, IsRe4Version4.PS4NS);
            SceneManager.SelectedProject.FilePathCAM = null;
            Want_Update_SceneGL_MoveObjSelection_OrbitCamera();
        }

        public void MenuItemNewBLK_BIG_Click()
        {
            SceneManager.TreeViewUpdateSelectedsClear();
            FileManager.NewFileBLK(SceneManager.SelectedProject, IsRe4VersionBLK.BIG_ENDIAN);
            SceneManager.SelectedProject.FilePathBLK = null;
            Want_Update_SceneGL_MoveObjSelection_OrbitCamera();
        }

        public void MenuItemNewBLK_UHD_Click()
        {
            SceneManager.TreeViewUpdateSelectedsClear();
            FileManager.NewFileBLK(SceneManager.SelectedProject, IsRe4VersionBLK.UHD);
            SceneManager.SelectedProject.FilePathBLK = null;
            Want_Update_SceneGL_MoveObjSelection_OrbitCamera();
        }

        public void MenuItemNewBLK_PS4NS_Click()
        {
            SceneManager.TreeViewUpdateSelectedsClear();
            FileManager.NewFileBLK(SceneManager.SelectedProject, IsRe4VersionBLK.PS4NS);
            SceneManager.SelectedProject.FilePathBLK = null;
            Want_Update_SceneGL_MoveObjSelection_OrbitCamera();
        }

        #endregion

        #region Gerenciamento de arquivos //open
        public void MenuItemOpenESL_Click()
        {
            Endianness OpenIsEndian = Endianness.LittleEndian;
            UseFilePicker.OpenFileDialog(openFileDialogESL, openFileDialogESL_FileOk, OpenIsEndian);
        }

        public void MenuItemOpenESL_BIG_Click()
        {
            Endianness OpenIsEndian = Endianness.BigEndian;
            UseFilePicker.OpenFileDialog(openFileDialogESL, openFileDialogESL_FileOk, OpenIsEndian);
        }

        public void MenuItemOpenETS_2007_PS2_Click()
        {
            IsRe4Version3 OpenIsRe4Version3 = IsRe4Version3.V2007PS2;
            UseFilePicker.OpenFileDialog(openFileDialogETS, openFileDialogETS_FileOk, OpenIsRe4Version3);
        }

        public void MenuItemOpenETS_UHD_PS4NS_Click()
        {
            IsRe4Version3 OpenIsRe4Version3 = IsRe4Version3.UHD_PS4NS;
            UseFilePicker.OpenFileDialog(openFileDialogETS, openFileDialogETS_FileOk, OpenIsRe4Version3);
        }

        public void MenuItemOpenETS_BIG_Click()
        {
            IsRe4Version3 OpenIsRe4Version3 = IsRe4Version3.BIG_ENDIAN;
            UseFilePicker.OpenFileDialog(openFileDialogETS, openFileDialogETS_FileOk, OpenIsRe4Version3);
        }

        public void MenuItemOpenITA_2007_PS2_Click()
        {
            IsRe4Version4 OpenIsRe4Version4 = IsRe4Version4.V2007PS2;
            UseFilePicker.OpenFileDialog(openFileDialogITA, openFileDialogITA_FileOk, OpenIsRe4Version4);
        }

        public void MenuItemOpenITA_UHD_Click()
        {
            IsRe4Version4 OpenIsRe4Version4 = IsRe4Version4.UHD;
            UseFilePicker.OpenFileDialog(openFileDialogITA, openFileDialogITA_FileOk, OpenIsRe4Version4);
        }

        public void MenuItemOpenITA_PS4NS_Click()
        {
            IsRe4Version4 OpenIsRe4Version4 = IsRe4Version4.PS4NS;
            UseFilePicker.OpenFileDialog(openFileDialogITA, openFileDialogITA_FileOk, OpenIsRe4Version4);
        }

        public void MenuItemOpenITA_BIG_Click()
        {
            IsRe4Version4 OpenIsRe4Version4 = IsRe4Version4.BIG_ENDIAN;
            UseFilePicker.OpenFileDialog(openFileDialogITA, openFileDialogITA_FileOk, OpenIsRe4Version4);
        }

        public void MenuItemOpenAEV_2007_PS2_Click()
        {
            IsRe4Version4 OpenIsRe4Version4 = IsRe4Version4.V2007PS2;
            UseFilePicker.OpenFileDialog(openFileDialogAEV, openFileDialogAEV_FileOk, OpenIsRe4Version4);
        }

        public void MenuItemOpenAEV_UHD_Click()
        {
            IsRe4Version4 OpenIsRe4Version4 = IsRe4Version4.UHD;
            UseFilePicker.OpenFileDialog(openFileDialogAEV, openFileDialogAEV_FileOk, OpenIsRe4Version4);
        }

        public void MenuItemOpenAEV_PS4NS_Click()
        {
            IsRe4Version4 OpenIsRe4Version4 = IsRe4Version4.PS4NS;
            UseFilePicker.OpenFileDialog(openFileDialogAEV, openFileDialogAEV_FileOk, OpenIsRe4Version4);
        }

        public void MenuItemOpenAEV_BIG_Click()
        {
            IsRe4Version4 OpenIsRe4Version4 = IsRe4Version4.BIG_ENDIAN;
            UseFilePicker.OpenFileDialog(openFileDialogAEV, openFileDialogAEV_FileOk, OpenIsRe4Version4);
        }

        public void MenuItemOpenDSE_Click()
        {
            Endianness OpenIsEndian = Endianness.LittleEndian;
            UseFilePicker.OpenFileDialog(openFileDialogDSE, openFileDialogDSE_FileOk, OpenIsEndian);
        }

        public void MenuItemOpenDSE_BIG_Click()
        {
            Endianness OpenIsEndian = Endianness.BigEndian;
            UseFilePicker.OpenFileDialog(openFileDialogDSE, openFileDialogDSE_FileOk, OpenIsEndian);
        }

        public void MenuItemOpenFSE_Click()
        {
            Endianness OpenIsEndian = Endianness.LittleEndian;
            UseFilePicker.OpenFileDialog(openFileDialogFSE, openFileDialogFSE_FileOk, OpenIsEndian);
        }

        public void MenuItemOpenFSE_BIG_Click()
        {
            Endianness OpenIsEndian = Endianness.BigEndian;
            UseFilePicker.OpenFileDialog(openFileDialogFSE, openFileDialogFSE_FileOk, OpenIsEndian);
        }

        public void MenuItemOpenSAR_Click()
        {
            Endianness OpenIsEndian = Endianness.LittleEndian;
            UseFilePicker.OpenFileDialog(openFileDialogSAR, openFileDialogSAR_FileOk, OpenIsEndian);
        }

        public void MenuItemOpenSAR_BIG_Click()
        {
            Endianness OpenIsEndian = Endianness.BigEndian;
            UseFilePicker.OpenFileDialog(openFileDialogSAR, openFileDialogSAR_FileOk, OpenIsEndian);
        }

        public void MenuItemOpenEAR_Click()
        {
            Endianness OpenIsEndian = Endianness.LittleEndian;
            UseFilePicker.OpenFileDialog(openFileDialogEAR, openFileDialogEAR_FileOk, OpenIsEndian);
        }

        public void MenuItemOpenEAR_BIG_Click()
        {
            Endianness OpenIsEndian = Endianness.BigEndian;
            UseFilePicker.OpenFileDialog(openFileDialogEAR, openFileDialogEAR_FileOk, OpenIsEndian);
        }

        public void MenuItemOpenEMI_2007_PS2_Click()
        {
            IsRe4Version3 OpenIsRe4Version3 = IsRe4Version3.V2007PS2;
            UseFilePicker.OpenFileDialog(openFileDialogEMI, openFileDialogEMI_FileOk, OpenIsRe4Version3);
        }

        public void MenuItemOpenEMI_UHD_PS4NS_Click()
        {
            IsRe4Version3 OpenIsRe4Version3 = IsRe4Version3.UHD_PS4NS;
            UseFilePicker.OpenFileDialog(openFileDialogEMI, openFileDialogEMI_FileOk, OpenIsRe4Version3);
        }

        public void MenuItemOpenEMI_BIG_Click()
        {
            IsRe4Version3 OpenIsRe4Version3 = IsRe4Version3.BIG_ENDIAN;
            UseFilePicker.OpenFileDialog(openFileDialogEMI, openFileDialogEMI_FileOk, OpenIsRe4Version3);
        }

        public void MenuItemOpenESE_2007_PS2_Click()
        {
            IsRe4Version3 OpenIsRe4Version3 = IsRe4Version3.V2007PS2;
            UseFilePicker.OpenFileDialog(openFileDialogESE, openFileDialogESE_FileOk, OpenIsRe4Version3);
        }

        public void MenuItemOpenESE_UHD_PS4NS_Click()
        {
            IsRe4Version3 OpenIsRe4Version3 = IsRe4Version3.UHD_PS4NS;
            UseFilePicker.OpenFileDialog(openFileDialogESE, openFileDialogESE_FileOk, OpenIsRe4Version3);
        }

        public void MenuItemOpenESE_BIG_Click()
        {
            IsRe4Version3 OpenIsRe4Version3 = IsRe4Version3.BIG_ENDIAN;
            UseFilePicker.OpenFileDialog(openFileDialogESE, openFileDialogESE_FileOk, OpenIsRe4Version3);
        }

        public void MenuItemOpenQuadCustom_Click()
        {
            UseFilePicker.OpenFileDialog(openFileDialogQuadCustom, openFileDialogQuadCustom_FileOk);
        }

        public void MenuItemOpenLIT_2007_PS2_Click()
        {
            IsRe4Version3 OpenIsRe4Version3 = IsRe4Version3.V2007PS2;
            UseFilePicker.OpenFileDialog(openFileDialogLIT, openFileDialogLIT_FileOk, OpenIsRe4Version3);
        }

        public void MenuItemOpenLIT_UHD_PS4NS_Click()
        {
            IsRe4Version3 OpenIsRe4Version3 = IsRe4Version3.UHD_PS4NS;
            UseFilePicker.OpenFileDialog(openFileDialogLIT, openFileDialogLIT_FileOk, OpenIsRe4Version3);
        }

        public void MenuItemOpenLIT_BIG_Click()
        {
            IsRe4Version3 OpenIsRe4Version3 = IsRe4Version3.BIG_ENDIAN;
            UseFilePicker.OpenFileDialog(openFileDialogLIT, openFileDialogLIT_FileOk, OpenIsRe4Version3);
        }


        public void MenuItemOpenEFFBLOB_Click()
        {
            UseFilePicker.OpenFileDialog(openFileDialogEFFBLOB, openFileDialogEFFBLOB_FileOk);
        }

        public void MenuItemOpenEFFBLOBBIG_Click()
        {
            UseFilePicker.OpenFileDialog(openFileDialogEFFBLOBBIG, openFileDialogEFFBLOBBIG_FileOk);
        }

        public void MenuItemOpenCAM_BIG_Click()
        {
            IsRe4Version4 OpenIsRe4Version4 = IsRe4Version4.BIG_ENDIAN;
            UseFilePicker.OpenFileDialog(openFileDialogCAM, openFileDialogCAM_FileOk, OpenIsRe4Version4);
        }

        public void MenuItemOpenCAM_2007_PS2_Click()
        {
            IsRe4Version4 OpenIsRe4Version4 = IsRe4Version4.V2007PS2;
            UseFilePicker.OpenFileDialog(openFileDialogCAM, openFileDialogCAM_FileOk, OpenIsRe4Version4);
        }

        public void MenuItemOpenCAM_UHD_Click()
        {
            IsRe4Version4 OpenIsRe4Version4 = IsRe4Version4.UHD;
            UseFilePicker.OpenFileDialog(openFileDialogCAM, openFileDialogCAM_FileOk, OpenIsRe4Version4);
        }

        public void MenuItemOpenCAM_PS4NS_Click()
        {
            IsRe4Version4 OpenIsRe4Version4 = IsRe4Version4.PS4NS;
            UseFilePicker.OpenFileDialog(openFileDialogCAM, openFileDialogCAM_FileOk, OpenIsRe4Version4);
        }

        public void MenuItemOpenBLK_BIG_Click()
        {
            IsRe4VersionBLK OpenIsRe4VersionBLK = IsRe4VersionBLK.BIG_ENDIAN;
            UseFilePicker.OpenFileDialog(openFileDialogBLK, openFileDialogBLK_FileOk, OpenIsRe4VersionBLK);
        }

        public void MenuItemOpenBLK_UHD_Click()
        {
            IsRe4VersionBLK OpenIsRe4VersionBLK = IsRe4VersionBLK.UHD;
            UseFilePicker.OpenFileDialog(openFileDialogBLK, openFileDialogBLK_FileOk, OpenIsRe4VersionBLK);
        }

        public void MenuItemOpenBLK_PS4NS_Click()
        {
            IsRe4VersionBLK OpenIsRe4VersionBLK = IsRe4VersionBLK.PS4NS;
            UseFilePicker.OpenFileDialog(openFileDialogBLK, openFileDialogBLK_FileOk, OpenIsRe4VersionBLK);
        }

        #endregion

        #region Gerenciamento de arquivos //openFileDialog
        
        private void openFileDialogESL_FileOk(Endianness OpenIsEndian)
        {
            string FileName = openFileDialogESL.FileName;
            openFileDialogESL.InitialDirectory = Path.GetDirectoryName(FileName);
            openFileDialogESL.FileName = null;

            SceneManager.TreeViewUpdateSelectedsClear();
            Want_Update_SceneGL_MoveObjSelection_OrbitCamera();

            Open_ESL(FileName, OpenIsEndian);
        }

        private void openFileDialogETS_FileOk(IsRe4Version3 OpenIsRe4Version3)
        {
            string FileName = openFileDialogETS.FileName;
            openFileDialogETS.InitialDirectory = Path.GetDirectoryName(FileName);
            openFileDialogETS.FileName = null;

            SceneManager.TreeViewUpdateSelectedsClear();
            Want_Update_SceneGL_MoveObjSelection_OrbitCamera();

            Open_ETS(FileName, SceneManager.SelectedProject, OpenIsRe4Version3);
        }

        private void openFileDialogITA_FileOk(IsRe4Version4 OpenIsRe4Version4)
        {
            string FileName = openFileDialogITA.FileName;
            openFileDialogITA.InitialDirectory = Path.GetDirectoryName(FileName);
            openFileDialogITA.FileName = null;

            SceneManager.TreeViewUpdateSelectedsClear();
            Want_Update_SceneGL_MoveObjSelection_OrbitCamera();

            Open_ITA(FileName, SceneManager.SelectedProject, OpenIsRe4Version4);
        }

        private void openFileDialogAEV_FileOk(IsRe4Version4 OpenIsRe4Version4)
        {
            string FileName = openFileDialogAEV.FileName;
            openFileDialogAEV.InitialDirectory = Path.GetDirectoryName(FileName);
            openFileDialogAEV.FileName = null;

            SceneManager.TreeViewUpdateSelectedsClear();
            Want_Update_SceneGL_MoveObjSelection_OrbitCamera();

            Open_AEV(FileName, SceneManager.SelectedProject, OpenIsRe4Version4);
        }
       
        private void openFileDialogDSE_FileOk(Endianness OpenIsEndian)
        {
            string FileName = openFileDialogDSE.FileName;
            openFileDialogDSE.InitialDirectory = Path.GetDirectoryName(FileName);
            openFileDialogDSE.FileName = null;

            SceneManager.TreeViewUpdateSelectedsClear();
            Want_Update_SceneGL_MoveObjSelection_OrbitCamera();

            Open_DSE(FileName, SceneManager.SelectedProject, OpenIsEndian);
        }
        
        private void openFileDialogFSE_FileOk(Endianness OpenIsEndian)
        {
            string FileName = openFileDialogFSE.FileName;
            openFileDialogFSE.InitialDirectory = Path.GetDirectoryName(FileName);
            openFileDialogFSE.FileName = null;

            SceneManager.TreeViewUpdateSelectedsClear();
            Want_Update_SceneGL_MoveObjSelection_OrbitCamera();

            Open_FSE(FileName, SceneManager.SelectedProject, OpenIsEndian);
        }
      
        private void openFileDialogSAR_FileOk(Endianness OpenIsEndian)
        {
            string FileName = openFileDialogSAR.FileName;
            openFileDialogSAR.InitialDirectory = Path.GetDirectoryName(FileName);
            openFileDialogSAR.FileName = null;

            SceneManager.TreeViewUpdateSelectedsClear();
            Want_Update_SceneGL_MoveObjSelection_OrbitCamera();

            Open_SAR(FileName, SceneManager.SelectedProject, OpenIsEndian);
        }

        private void openFileDialogEAR_FileOk(Endianness OpenIsEndian)
        {
            string FileName = openFileDialogEAR.FileName;
            openFileDialogEAR.InitialDirectory = Path.GetDirectoryName(FileName);
            openFileDialogEAR.FileName = null;

            SceneManager.TreeViewUpdateSelectedsClear();
            Want_Update_SceneGL_MoveObjSelection_OrbitCamera();

            Open_EAR(FileName, SceneManager.SelectedProject, OpenIsEndian);
        }

        private void openFileDialogEMI_FileOk(IsRe4Version3 OpenIsRe4Version3)
        {
            string FileName = openFileDialogEMI.FileName;
            openFileDialogEMI.InitialDirectory = Path.GetDirectoryName(FileName);
            openFileDialogEMI.FileName = null;

            SceneManager.TreeViewUpdateSelectedsClear();
            Want_Update_SceneGL_MoveObjSelection_OrbitCamera();

            Open_EMI(FileName, SceneManager.SelectedProject, OpenIsRe4Version3);
        }

        private void openFileDialogESE_FileOk(IsRe4Version3 OpenIsRe4Version3)
        {
            string FileName = openFileDialogESE.FileName;
            openFileDialogESE.InitialDirectory = Path.GetDirectoryName(FileName);
            openFileDialogESE.FileName = null;

            SceneManager.TreeViewUpdateSelectedsClear();
            Want_Update_SceneGL_MoveObjSelection_OrbitCamera();

            Open_ESE(FileName, SceneManager.SelectedProject, OpenIsRe4Version3);
        }

        private void openFileDialogQuadCustom_FileOk()
        {
            string FileName = openFileDialogQuadCustom.FileName;
            openFileDialogQuadCustom.InitialDirectory = Path.GetDirectoryName(FileName);
            openFileDialogQuadCustom.FileName = null;

            SceneManager.TreeViewUpdateSelectedsClear();
            Want_Update_SceneGL_MoveObjSelection_OrbitCamera();

            Open_QUADCUSTOM(FileName);
        }

        private void openFileDialogLIT_FileOk(IsRe4Version3 OpenIsRe4Version3)
        {
            string FileName = openFileDialogLIT.FileName;
            openFileDialogLIT.InitialDirectory = Path.GetDirectoryName(FileName);
            openFileDialogLIT.FileName = null;

            SceneManager.TreeViewUpdateSelectedsClear();
            Want_Update_SceneGL_MoveObjSelection_OrbitCamera();

            Open_LIT(FileName, SceneManager.SelectedProject, OpenIsRe4Version3);
        }

        private void openFileDialogEFFBLOB_FileOk()
        {
            string FileName = openFileDialogEFFBLOB.FileName;
            openFileDialogEFFBLOB.InitialDirectory = Path.GetDirectoryName(FileName);
            openFileDialogEFFBLOB.FileName = null;

            SceneManager.TreeViewUpdateSelectedsClear();
            Want_Update_SceneGL_MoveObjSelection_OrbitCamera();

            Open_EFFBLOB(FileName, SceneManager.SelectedProject);
        }
        
        private void openFileDialogEFFBLOBBIG_FileOk()
        {
            string FileName = openFileDialogEFFBLOBBIG.FileName;
            openFileDialogEFFBLOBBIG.InitialDirectory = Path.GetDirectoryName(FileName);
            openFileDialogEFFBLOBBIG.FileName = null;

            SceneManager.TreeViewUpdateSelectedsClear();
            Want_Update_SceneGL_MoveObjSelection_OrbitCamera();

            Open_EFFBLOBBIG(FileName, SceneManager.SelectedProject);
        }

        private void openFileDialogCAM_FileOk(IsRe4Version4 OpenIsRe4Version4)
        {
            string FileName = openFileDialogCAM.FileName;
            openFileDialogCAM.InitialDirectory = Path.GetDirectoryName(FileName);
            openFileDialogCAM.FileName = null;

            SceneManager.TreeViewUpdateSelectedsClear();
            Want_Update_SceneGL_MoveObjSelection_OrbitCamera();

            Open_CAM(FileName, SceneManager.SelectedProject, OpenIsRe4Version4);
        }

        private void openFileDialogBLK_FileOk(IsRe4VersionBLK OpenIsRe4VersionBLK)
        {
            string FileName = openFileDialogBLK.FileName;
            openFileDialogBLK.InitialDirectory = Path.GetDirectoryName(FileName);
            openFileDialogBLK.FileName = null;

            SceneManager.TreeViewUpdateSelectedsClear();
            Want_Update_SceneGL_MoveObjSelection_OrbitCamera();

            Open_BLK(FileName, SceneManager.SelectedProject, OpenIsRe4VersionBLK);
        }

        #endregion

        #region Open method

        private static void Open_QUADCUSTOM(string fileFullPath) 
        {
            const string EXT = "QUADCUSTOM";
            ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT.Replace("{EXT}", EXT) + " " + Path.GetFileName(fileFullPath), LogType.NORMAL);

            FileInfo fileInfo;
            try
            {
                fileInfo = new FileInfo(fileFullPath);
            }
            catch (Exception ex)
            {
                ConsoleLog.Add(ex);
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Error.Replace("{EXT}", EXT), LogType.ERROR);
                return;
            }

            if (fileInfo.Exists == false)
            {
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Not_Exist.Replace("{EXT}", EXT), LogType.ERROR);
                return;
            }

            if (fileInfo == null) { return; }

            if (fileInfo.Length > 0x1000000)
            {
                ConsoleLog.Add(LangText.ConsoleLog_File16MB, LogType.WARNING);
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Error.Replace("{EXT}", EXT), LogType.ERROR);
                return;
            }
            else if (fileInfo.Length == 0)
            {
                ConsoleLog.Add(LangText.ConsoleLog_File0MB, LogType.WARNING);
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Error.Replace("{EXT}", EXT), LogType.ERROR);
                return;
            }

            FileStream file;
            try
            {
                file = fileInfo.OpenRead();
            }
            catch (Exception ex)
            {
                ConsoleLog.Add(ex);
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Error.Replace("{EXT}", EXT), LogType.ERROR);
                return;
            }

            if (file == null) { return; }

            try
            {
                FileManager.LoadFileQuadCustom(file);
                SceneManager.FilePathQuadCustom = fileFullPath;
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Sucess.Replace("{EXT}", EXT), LogType.INFO);
            }
            catch (Exception ex)
            {
                FileManager.ClearQuadCustom();
                SceneManager.FilePathQuadCustom = null;
                ConsoleLog.Add(ex);
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Error.Replace("{EXT}", EXT), LogType.ERROR);
                return;
            }
            finally
            {
                file.Close();
            }

        }

        private static void Open_ESL(string fileFullPath, Endianness OpenIsEndian) 
        {
            const string EXT = "ESL";
            ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT.Replace("{EXT}", EXT) + " " + Path.GetFileName(fileFullPath), LogType.NORMAL);

            FileInfo fileInfo;
            try
            {
                fileInfo = new FileInfo(fileFullPath);
            }
            catch (Exception ex)
            {
                ConsoleLog.Add(ex);
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Error.Replace("{EXT}", EXT), LogType.ERROR);
                return;
            }

            if (fileInfo.Exists == false)
            {
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Not_Exist.Replace("{EXT}", EXT), LogType.ERROR);
                return;
            }

            if (fileInfo == null) { return; }

            if (fileInfo.Length > 0x1000000)
            {
                ConsoleLog.Add(LangText.ConsoleLog_File16MB, LogType.WARNING);
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Error.Replace("{EXT}", EXT), LogType.ERROR);
                return;
            }
            else if (fileInfo.Length == 0)
            {
                ConsoleLog.Add(LangText.ConsoleLog_File0MB, LogType.WARNING);
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Error.Replace("{EXT}", EXT), LogType.ERROR);
                return;
            }

            FileStream file;
            try
            {
                file = fileInfo.OpenRead();
            }
            catch (Exception ex)
            {
                ConsoleLog.Add(ex);
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Error.Replace("{EXT}", EXT), LogType.ERROR);
                return;
            }

            if (file == null) { return; }

            try
            {
                FileManager.LoadFileESL(file, OpenIsEndian);
                SceneManager.FilePathESL = fileFullPath;
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Sucess.Replace("{EXT}", EXT), LogType.INFO);
            }
            catch (Exception ex)
            {
                FileManager.ClearESL();
                SceneManager.FilePathESL = null;
                ConsoleLog.Add(ex);
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Error.Replace("{EXT}", EXT), LogType.ERROR);
                return;
            }
            finally
            {
                file.Close();
            }
        }

        public static void Open_ETS(string fileFullPath, ProjectContainer project, IsRe4Version3 OpenIsRe4Version3)
        {
            const string EXT = "ETS";
            ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT.Replace("{EXT}", EXT) + " " + Path.GetFileName(fileFullPath), LogType.NORMAL);

            FileInfo fileInfo;
            try
            {
                fileInfo = new FileInfo(fileFullPath);
            }
            catch (Exception ex)
            {
                ConsoleLog.Add(ex);
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Error.Replace("{EXT}", EXT), LogType.ERROR);
                return;
            }

            if (fileInfo.Exists == false)
            {
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Not_Exist.Replace("{EXT}", EXT), LogType.ERROR);
                return;
            }

            if (fileInfo == null) { return; }

            if (fileInfo.Length > 0x1000000)
            {
                ConsoleLog.Add(LangText.ConsoleLog_File16MB, LogType.WARNING);
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Error.Replace("{EXT}", EXT), LogType.ERROR);
                return;
            }
            else if (fileInfo.Length == 0)
            {
                ConsoleLog.Add(LangText.ConsoleLog_File0MB, LogType.WARNING);
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Error.Replace("{EXT}", EXT), LogType.ERROR);
                return;
            }
            else if (fileInfo.Length < 16)
            {
                ConsoleLog.Add(LangText.ConsoleLog_16Bytes, LogType.WARNING);
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Error.Replace("{EXT}", EXT), LogType.ERROR);
                return;
            }

            FileStream file;
            try
            {
                file = fileInfo.OpenRead();
            }
            catch (Exception ex)
            {
                ConsoleLog.Add(ex);
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Error.Replace("{EXT}", EXT), LogType.ERROR);
                return;
            }

            if (file == null) { return; }

            try
            {
                FileManager.LoadFileETS(project, file, OpenIsRe4Version3);
                project.FilePathETS = fileInfo.FullName;
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Sucess.Replace("{EXT}", EXT), LogType.INFO);
            }
            catch (Exception ex)
            {
                FileManager.ClearETS(project);
                project.FilePathETS = null;
                ConsoleLog.Add(ex);
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Error.Replace("{EXT}", EXT), LogType.ERROR);
                return;
            }
            finally
            {
                file.Close();
            }

        }

        public static void Open_ITA(string fileFullPath, ProjectContainer project, IsRe4Version4 OpenIsRe4Version4)
        {
            const string EXT = "ITA";
            ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT.Replace("{EXT}", EXT) + " " + Path.GetFileName(fileFullPath), LogType.NORMAL);

            FileInfo fileInfo;
            try
            {
                fileInfo = new FileInfo(fileFullPath);
            }
            catch (Exception ex)
            {
                ConsoleLog.Add(ex);
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Error.Replace("{EXT}", EXT), LogType.ERROR);
                return;
            }

            if (fileInfo.Exists == false)
            {
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Not_Exist.Replace("{EXT}", EXT), LogType.ERROR);
                return;
            }

            if (fileInfo == null) { return; }

            if (fileInfo.Length > 0x1000000)
            {
                ConsoleLog.Add(LangText.ConsoleLog_File16MB, LogType.WARNING);
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Error.Replace("{EXT}", EXT), LogType.ERROR);
                return;
            }
            else if (fileInfo.Length == 0)
            {
                ConsoleLog.Add(LangText.ConsoleLog_File0MB, LogType.WARNING);
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Error.Replace("{EXT}", EXT), LogType.ERROR);
                return;
            }
            else if (fileInfo.Length < 16)
            {
                ConsoleLog.Add(LangText.ConsoleLog_16Bytes, LogType.WARNING);
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Error.Replace("{EXT}", EXT), LogType.ERROR);
                return;
            }

            FileStream file;
            try
            {
                file = fileInfo.OpenRead();
            }
            catch (Exception ex)
            {
                ConsoleLog.Add(ex);
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Error.Replace("{EXT}", EXT), LogType.ERROR);
                return;
            }

            if (file == null) { return; }

            try
            {
                FileManager.LoadFileITA(project, file, OpenIsRe4Version4);
                project.FilePathITA = fileInfo.FullName;
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Sucess.Replace("{EXT}", EXT), LogType.INFO);
            }
            catch (Exception ex)
            {
                FileManager.ClearITA(project);
                project.FilePathITA = null;
                ConsoleLog.Add(ex);
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Error.Replace("{EXT}", EXT), LogType.ERROR);
                return;
            }
            finally
            {
                file.Close();
            }

        }

        public static void Open_AEV(string fileFullPath, ProjectContainer project, IsRe4Version4 OpenIsRe4Version4)
        {
            const string EXT = "AEV";
            ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT.Replace("{EXT}", EXT) + " " + Path.GetFileName(fileFullPath), LogType.NORMAL);

            FileInfo fileInfo;
            try
            {
                fileInfo = new FileInfo(fileFullPath);
            }
            catch (Exception ex)
            {
                ConsoleLog.Add(ex);
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Error.Replace("{EXT}", EXT), LogType.ERROR);
                return;
            }

            if (fileInfo.Exists == false)
            {
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Not_Exist.Replace("{EXT}", EXT), LogType.ERROR);
                return;
            }

            if (fileInfo == null) { return; }

            if (fileInfo.Length > 0x1000000)
            {
                ConsoleLog.Add(LangText.ConsoleLog_File16MB, LogType.WARNING);
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Error.Replace("{EXT}", EXT), LogType.ERROR);
                return;
            }
            else if (fileInfo.Length == 0)
            {
                ConsoleLog.Add(LangText.ConsoleLog_File0MB, LogType.WARNING);
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Error.Replace("{EXT}", EXT), LogType.ERROR);
                return;
            }
            else if (fileInfo.Length < 16)
            {
                ConsoleLog.Add(LangText.ConsoleLog_16Bytes, LogType.WARNING);
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Error.Replace("{EXT}", EXT), LogType.ERROR);
                return;
            }

            FileStream file;
            try
            {
                file = fileInfo.OpenRead();
            }
            catch (Exception ex)
            {
                ConsoleLog.Add(ex);
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Error.Replace("{EXT}", EXT), LogType.ERROR);
                return;
            }

            if (file == null) { return; }

            try
            {
                FileManager.LoadFileAEV(project, file, OpenIsRe4Version4);
                project.FilePathAEV = fileInfo.FullName;
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Sucess.Replace("{EXT}", EXT), LogType.INFO);
            }
            catch (Exception ex)
            {
                FileManager.ClearAEV(project);
                project.FilePathAEV = null;
                ConsoleLog.Add(ex);
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Error.Replace("{EXT}", EXT), LogType.ERROR);
                return;
            }
            finally
            {
                file.Close();
            }

        }

        public static void Open_DSE(string fileFullPath, ProjectContainer project, Endianness OpenIsEndian)
        {
            const string EXT = "DSE";
            ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT.Replace("{EXT}", EXT) + " " + Path.GetFileName(fileFullPath), LogType.NORMAL);

            FileInfo fileInfo;
            try
            {
                fileInfo = new FileInfo(fileFullPath);
            }
            catch (Exception ex)
            {
                ConsoleLog.Add(ex);
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Error.Replace("{EXT}", EXT), LogType.ERROR);
                return;
            }

            if (fileInfo.Exists == false)
            {
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Not_Exist.Replace("{EXT}", EXT), LogType.ERROR);
                return;
            }

            if (fileInfo == null) { return; }

            if (fileInfo.Length > 0x1000000)
            {
                ConsoleLog.Add(LangText.ConsoleLog_File16MB, LogType.WARNING);
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Error.Replace("{EXT}", EXT), LogType.ERROR);
                return;
            }
            else if (fileInfo.Length == 0)
            {
                ConsoleLog.Add(LangText.ConsoleLog_File0MB, LogType.WARNING);
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Error.Replace("{EXT}", EXT), LogType.ERROR);
                return;
            }
            else if (fileInfo.Length < 4)
            {
                ConsoleLog.Add(LangText.ConsoleLog_File4Bytes, LogType.WARNING);
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Error.Replace("{EXT}", EXT), LogType.ERROR);
                return;
            }

            FileStream file;
            try
            {
                file = fileInfo.OpenRead();
            }
            catch (Exception ex)
            {
                ConsoleLog.Add(ex);
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Error.Replace("{EXT}", EXT), LogType.ERROR);
                return;
            }

            if (file == null) { return; }

            try
            {
                FileManager.LoadFileDSE(project, file, OpenIsEndian);
                project.FilePathDSE = fileInfo.FullName;
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Sucess.Replace("{EXT}", EXT), LogType.INFO);
            }
            catch (Exception ex)
            {
                FileManager.ClearDSE(project);
                project.FilePathDSE = null;
                ConsoleLog.Add(ex);
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Error.Replace("{EXT}", EXT), LogType.ERROR);
                return;
            }
            finally
            {
                file.Close();
            }
        }

        public static void Open_FSE(string fileFullPath, ProjectContainer project, Endianness OpenIsEndian)
        {
            const string EXT = "FSE";
            ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT.Replace("{EXT}", EXT) + " " + Path.GetFileName(fileFullPath), LogType.NORMAL);

            FileInfo fileInfo;
            try
            {
                fileInfo = new FileInfo(fileFullPath);
            }
            catch (Exception ex)
            {
                ConsoleLog.Add(ex);
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Error.Replace("{EXT}", EXT), LogType.ERROR);
                return;
            }

            if (fileInfo.Exists == false)
            {
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Not_Exist.Replace("{EXT}", EXT), LogType.ERROR);
                return;
            }

            if (fileInfo == null) { return; }

            if (fileInfo.Length > 0x1000000)
            {
                ConsoleLog.Add(LangText.ConsoleLog_File16MB, LogType.WARNING);
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Error.Replace("{EXT}", EXT), LogType.ERROR);
                return;
            }
            else if (fileInfo.Length == 0)
            {
                ConsoleLog.Add(LangText.ConsoleLog_File0MB, LogType.WARNING);
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Error.Replace("{EXT}", EXT), LogType.ERROR);
                return;
            }
            else if (fileInfo.Length < 16)
            {
                ConsoleLog.Add(LangText.ConsoleLog_16Bytes, LogType.WARNING);
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Error.Replace("{EXT}", EXT), LogType.ERROR);
                return;
            }

            FileStream file;
            try
            {
                file = fileInfo.OpenRead();
            }
            catch (Exception ex)
            {
                ConsoleLog.Add(ex);
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Error.Replace("{EXT}", EXT), LogType.ERROR);
                return;
            }

            if (file == null) { return; }

            try
            {
                FileManager.LoadFileFSE(project, file, OpenIsEndian);
                project.FilePathFSE = fileInfo.FullName;
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Sucess.Replace("{EXT}", EXT), LogType.INFO);
            }
            catch (Exception ex)
            {
                FileManager.ClearFSE(project);
                project.FilePathFSE = null;
                ConsoleLog.Add(ex);
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Error.Replace("{EXT}", EXT), LogType.ERROR);
                return;
            }
            finally
            {
                file.Close();
            }
        }

        public static void Open_SAR(string fileFullPath, ProjectContainer project, Endianness OpenIsEndian)
        {
            const string EXT = "SAR";
            ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT.Replace("{EXT}", EXT) + " " + Path.GetFileName(fileFullPath), LogType.NORMAL);

            FileInfo fileInfo;
            try
            {
                fileInfo = new FileInfo(fileFullPath);
            }
            catch (Exception ex)
            {
                ConsoleLog.Add(ex);
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Error.Replace("{EXT}", EXT), LogType.ERROR);
                return;
            }

            if (fileInfo.Exists == false)
            {
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Not_Exist.Replace("{EXT}", EXT), LogType.ERROR);
                return;
            }

            if (fileInfo == null) { return; }

            if (fileInfo.Length > 0x1000000)
            {
                ConsoleLog.Add(LangText.ConsoleLog_File16MB, LogType.WARNING);
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Error.Replace("{EXT}", EXT), LogType.ERROR);
                return;
            }
            else if (fileInfo.Length == 0)
            {
                ConsoleLog.Add(LangText.ConsoleLog_File0MB, LogType.WARNING);
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Error.Replace("{EXT}", EXT), LogType.ERROR);
                return;
            }
            else if (fileInfo.Length < 16)
            {
                ConsoleLog.Add(LangText.ConsoleLog_16Bytes, LogType.WARNING);
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Error.Replace("{EXT}", EXT), LogType.ERROR);
                return;
            }

            FileStream file;
            try
            {
                file = fileInfo.OpenRead();
            }
            catch (Exception ex)
            {
                ConsoleLog.Add(ex);
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Error.Replace("{EXT}", EXT), LogType.ERROR);
                return;
            }

            if (file == null) { return; }

            try
            {
                FileManager.LoadFileSAR(project, file, OpenIsEndian);
                project.FilePathSAR = fileInfo.FullName;
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Sucess.Replace("{EXT}", EXT), LogType.INFO);
            }
            catch (Exception ex)
            {
                FileManager.ClearSAR(project);
                project.FilePathSAR = null;
                ConsoleLog.Add(ex);
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Error.Replace("{EXT}", EXT), LogType.ERROR);
                return;
            }
            finally
            {
                file.Close();
            }

        }

        public static void Open_EAR(string fileFullPath, ProjectContainer project, Endianness OpenIsEndian)
        {
            const string EXT = "EAR";
            ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT.Replace("{EXT}", EXT) + " " + Path.GetFileName(fileFullPath), LogType.NORMAL);

            FileInfo fileInfo;
            try
            {
                fileInfo = new FileInfo(fileFullPath);
            }
            catch (Exception ex)
            {
                ConsoleLog.Add(ex);
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Error.Replace("{EXT}", EXT), LogType.ERROR);
                return;
            }

            if (fileInfo.Exists == false)
            {
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Not_Exist.Replace("{EXT}", EXT), LogType.ERROR);
                return;
            }

            if (fileInfo == null) { return; }

            if (fileInfo.Length > 0x1000000)
            {
                ConsoleLog.Add(LangText.ConsoleLog_File16MB, LogType.WARNING);
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Error.Replace("{EXT}", EXT), LogType.ERROR);
                return;
            }
            else if (fileInfo.Length == 0)
            {
                ConsoleLog.Add(LangText.ConsoleLog_File0MB, LogType.WARNING);
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Error.Replace("{EXT}", EXT), LogType.ERROR);
                return;
            }
            else if (fileInfo.Length < 16)
            {
                ConsoleLog.Add(LangText.ConsoleLog_16Bytes, LogType.WARNING);
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Error.Replace("{EXT}", EXT), LogType.ERROR);
                return;
            }

            FileStream file;
            try
            {
                file = fileInfo.OpenRead();
            }
            catch (Exception ex)
            {
                ConsoleLog.Add(ex);
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Error.Replace("{EXT}", EXT), LogType.ERROR);
                return;
            }

            if (file == null) { return; }

            try
            {
                FileManager.LoadFileEAR(project, file, OpenIsEndian);
                project.FilePathEAR = fileInfo.FullName;
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Sucess.Replace("{EXT}", EXT), LogType.INFO);
            }
            catch (Exception ex)
            {
                FileManager.ClearEAR(project);
                project.FilePathEAR = null;
                ConsoleLog.Add(ex);
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Error.Replace("{EXT}", EXT), LogType.ERROR);
                return;
            }
            finally
            {
                file.Close();
            }

        }

        public static void Open_EMI(string fileFullPath, ProjectContainer project, IsRe4Version3 OpenIsRe4Version3)
        {
            const string EXT = "EMI";
            ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT.Replace("{EXT}", EXT) + " " + Path.GetFileName(fileFullPath), LogType.NORMAL);

            FileInfo fileInfo;
            try
            {
                fileInfo = new FileInfo(fileFullPath);
            }
            catch (Exception ex)
            {
                ConsoleLog.Add(ex);
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Error.Replace("{EXT}", EXT), LogType.ERROR);
                return;
            }

            if (fileInfo.Exists == false)
            {
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Not_Exist.Replace("{EXT}", EXT), LogType.ERROR);
                return;
            }

            if (fileInfo == null) { return; }

            if (fileInfo.Length > 0x1000000)
            {
                ConsoleLog.Add(LangText.ConsoleLog_File16MB, LogType.WARNING);
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Error.Replace("{EXT}", EXT), LogType.ERROR);
                return;
            }
            else if (fileInfo.Length == 0)
            {
                ConsoleLog.Add(LangText.ConsoleLog_File0MB, LogType.WARNING);
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Error.Replace("{EXT}", EXT), LogType.ERROR);
                return;
            }
            else if (fileInfo.Length < 4)
            {
                ConsoleLog.Add(LangText.ConsoleLog_File4Bytes, LogType.WARNING);
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Error.Replace("{EXT}", EXT), LogType.ERROR);
                return;
            }

            FileStream file;
            try
            {
                file = fileInfo.OpenRead();
            }
            catch (Exception ex)
            {
                ConsoleLog.Add(ex);
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Error.Replace("{EXT}", EXT), LogType.ERROR);
                return;
            }

            if (file == null) { return; }

            try
            {
                FileManager.LoadFileEMI(project, file, OpenIsRe4Version3);
                project.FilePathEMI = fileInfo.FullName;
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Sucess.Replace("{EXT}", EXT), LogType.INFO);
            }
            catch (Exception ex)
            {
                FileManager.ClearEMI(project);
                project.FilePathEMI = null;
                ConsoleLog.Add(ex);
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Error.Replace("{EXT}", EXT), LogType.ERROR);
                return;
            }
            finally
            {
                file.Close();
            }

        }

        public static void Open_ESE(string fileFullPath, ProjectContainer project, IsRe4Version3 OpenIsRe4Version3)
        {
            const string EXT = "ESE";
            ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT.Replace("{EXT}", EXT) + " " + Path.GetFileName(fileFullPath), LogType.NORMAL);

            FileInfo fileInfo;
            try
            {
                fileInfo = new FileInfo(fileFullPath);
            }
            catch (Exception ex)
            {
                ConsoleLog.Add(ex);
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Error.Replace("{EXT}", EXT), LogType.ERROR);
                return;
            }

            if (fileInfo.Exists == false)
            {
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Not_Exist.Replace("{EXT}", EXT), LogType.ERROR);
                return;
            }

            if (fileInfo == null) { return; }

            if (fileInfo.Length > 0x1000000)
            {
                ConsoleLog.Add(LangText.ConsoleLog_File16MB, LogType.WARNING);
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Error.Replace("{EXT}", EXT), LogType.ERROR);
                return;
            }
            else if (fileInfo.Length == 0)
            {
                ConsoleLog.Add(LangText.ConsoleLog_File0MB, LogType.WARNING);
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Error.Replace("{EXT}", EXT), LogType.ERROR);
                return;
            }
            else if (fileInfo.Length < 16)
            {
                ConsoleLog.Add(LangText.ConsoleLog_16Bytes, LogType.WARNING);
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Error.Replace("{EXT}", EXT), LogType.ERROR);
                return;
            }

            FileStream file;
            try
            {
                file = fileInfo.OpenRead();
            }
            catch (Exception ex)
            {
                ConsoleLog.Add(ex);
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Error.Replace("{EXT}", EXT), LogType.ERROR);
                return;
            }

            if (file == null) { return; }

            try
            {
                FileManager.LoadFileESE(project, file, OpenIsRe4Version3);
                project.FilePathESE = fileInfo.FullName;
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Sucess.Replace("{EXT}", EXT), LogType.INFO);
            }
            catch (Exception ex)
            {
                FileManager.ClearESE(project);
                project.FilePathESE = null;
                ConsoleLog.Add(ex);
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Error.Replace("{EXT}", EXT), LogType.ERROR);
                return;
            }
            finally
            {
                file.Close();
            }

        }

        public static void Open_LIT(string fileFullPath, ProjectContainer project, IsRe4Version3 OpenIsRe4Version3)
        {
            const string EXT = "LIT";
            ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT.Replace("{EXT}", EXT) + " " + Path.GetFileName(fileFullPath), LogType.NORMAL);

            FileInfo fileInfo;
            try
            {
                fileInfo = new FileInfo(fileFullPath);
            }
            catch (Exception ex)
            {
                ConsoleLog.Add(ex);
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Error.Replace("{EXT}", EXT), LogType.ERROR);
                return;
            }

            if (fileInfo.Exists == false)
            {
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Not_Exist.Replace("{EXT}", EXT), LogType.ERROR);
                return;
            }

            if (fileInfo == null) { return; }

            if (fileInfo.Length > 0x1000000)
            {
                ConsoleLog.Add(LangText.ConsoleLog_File16MB, LogType.WARNING);
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Error.Replace("{EXT}", EXT), LogType.ERROR);
                return;
            }
            else if (fileInfo.Length == 0)
            {
                ConsoleLog.Add(LangText.ConsoleLog_File0MB, LogType.WARNING);
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Error.Replace("{EXT}", EXT), LogType.ERROR);
                return;
            }
            else if (fileInfo.Length < 4)
            {
                ConsoleLog.Add(LangText.ConsoleLog_File4Bytes, LogType.WARNING);
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Error.Replace("{EXT}", EXT), LogType.ERROR);
                return;
            }

            FileStream file;
            try
            {
                file = fileInfo.OpenRead();
            }
            catch (Exception ex)
            {
                ConsoleLog.Add(ex);
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Error.Replace("{EXT}", EXT), LogType.ERROR);
                return;
            }

            if (file == null) { return; }

            try
            {
                FileManager.LoadFileLIT(project, file, OpenIsRe4Version3);
                project.FilePathLIT = fileInfo.FullName;
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Sucess.Replace("{EXT}", EXT), LogType.INFO);
            }
            catch (Exception ex)
            {
                FileManager.ClearLIT(project);
                project.FilePathLIT = null;
                ConsoleLog.Add(ex);
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Error.Replace("{EXT}", EXT), LogType.ERROR);
                return;
            }
            finally
            {
                file.Close();

            }

        }

        public static void Open_EFFBLOB(string fileFullPath, ProjectContainer project)
        {
            const string EXT = "EFFBLOB";
            ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT.Replace("{EXT}", EXT) + " " + Path.GetFileName(fileFullPath), LogType.NORMAL);

            FileInfo fileInfo;
            try
            {
                fileInfo = new FileInfo(fileFullPath);
            }
            catch (Exception ex)
            {
                ConsoleLog.Add(ex);
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Error.Replace("{EXT}", EXT), LogType.ERROR);
                return;
            }

            if (fileInfo.Exists == false)
            {
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Not_Exist.Replace("{EXT}", EXT), LogType.ERROR);
                return;
            }

            if (fileInfo == null) { return; }

            if (fileInfo.Length > 0x1000000)
            {
                ConsoleLog.Add(LangText.ConsoleLog_File16MB, LogType.WARNING);
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Error.Replace("{EXT}", EXT), LogType.ERROR);
                return;
            }
            else if (fileInfo.Length == 0)
            {
                ConsoleLog.Add(LangText.ConsoleLog_File0MB, LogType.WARNING);
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Error.Replace("{EXT}", EXT), LogType.ERROR);
                return;
            }
            else if (fileInfo.Length < 16)
            {
                ConsoleLog.Add(LangText.ConsoleLog_16Bytes, LogType.WARNING);
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Error.Replace("{EXT}", EXT), LogType.ERROR);
                return;
            }

            FileStream file;
            try
            {
                file = fileInfo.OpenRead();
            }
            catch (Exception ex)
            {
                ConsoleLog.Add(ex);
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Error.Replace("{EXT}", EXT), LogType.ERROR);
                return;
            }

            if (file == null) { return; }

            try
            {
                FileManager.LoadFileEFFBLOB(project, file, Endianness.LittleEndian);
                project.FilePathEFFBLOB = fileInfo.FullName;
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Sucess.Replace("{EXT}", EXT), LogType.INFO);
            }
            catch (Exception ex)
            {
                FileManager.ClearEFFBLOB(project);
                project.FilePathEFFBLOB = null;
                ConsoleLog.Add(ex);
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Error.Replace("{EXT}", EXT), LogType.ERROR);
                return;
            }
            finally
            {
                file.Close();
            }

        }

        public static void Open_EFFBLOBBIG(string fileFullPath, ProjectContainer project)
        {
            const string EXT = "EFFBLOBBIG";
            ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT.Replace("{EXT}", EXT) + " " + Path.GetFileName(fileFullPath), LogType.NORMAL);

            FileInfo fileInfo;
            try
            {
                fileInfo = new FileInfo(fileFullPath);
            }
            catch (Exception ex)
            {
                ConsoleLog.Add(ex);
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Error.Replace("{EXT}", EXT), LogType.ERROR);
                return;
            }

            if (fileInfo.Exists == false)
            {
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Not_Exist.Replace("{EXT}", EXT), LogType.ERROR);
                return;
            }

            if (fileInfo == null) { return; }

            if (fileInfo.Length > 0x1000000)
            {
                ConsoleLog.Add(LangText.ConsoleLog_File16MB, LogType.WARNING);
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Error.Replace("{EXT}", EXT), LogType.ERROR);
                return;
            }
            else if (fileInfo.Length == 0)
            {
                ConsoleLog.Add(LangText.ConsoleLog_File0MB, LogType.WARNING);
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Error.Replace("{EXT}", EXT), LogType.ERROR);
                return;
            }
            else if (fileInfo.Length < 16)
            {
                ConsoleLog.Add(LangText.ConsoleLog_16Bytes, LogType.WARNING);
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Error.Replace("{EXT}", EXT), LogType.ERROR);
                return;
            }

            FileStream file;
            try
            {
                file = fileInfo.OpenRead();
            }
            catch (Exception ex)
            {
                ConsoleLog.Add(ex);
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Error.Replace("{EXT}", EXT), LogType.ERROR);
                return;
            }

            if (file == null) { return; }

            try
            {
                FileManager.LoadFileEFFBLOB(project, file, Endianness.BigEndian);
                project.FilePathEFFBLOB = fileInfo.FullName;
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Sucess.Replace("{EXT}", EXT), LogType.INFO);
            }
            catch (Exception ex)
            {
                FileManager.ClearEFFBLOB(project);
                project.FilePathEFFBLOB = null;
                ConsoleLog.Add(ex);
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Error.Replace("{EXT}", EXT), LogType.ERROR);
                return;
            }
            finally
            {
                file.Close();
            }

        }

        public static void Open_CAM(string fileFullPath, ProjectContainer project, IsRe4Version4 OpenIsRe4Version4)
        {
            const string EXT = "CAM";
            ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT.Replace("{EXT}", EXT) + " " + Path.GetFileName(fileFullPath), LogType.NORMAL);

            FileInfo fileInfo;
            try
            {
                fileInfo = new FileInfo(fileFullPath);
            }
            catch (Exception ex)
            {
                ConsoleLog.Add(ex);
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Error.Replace("{EXT}", EXT), LogType.ERROR);
                return;
            }

            if (fileInfo.Exists == false)
            {
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Not_Exist.Replace("{EXT}", EXT), LogType.ERROR);
                return;
            }

            if (fileInfo == null) { return; }

            if (fileInfo.Length > 0x1000000)
            {
                ConsoleLog.Add(LangText.ConsoleLog_File16MB, LogType.WARNING);
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Error.Replace("{EXT}", EXT), LogType.ERROR);
                return;
            }
            else if (fileInfo.Length == 0)
            {
                ConsoleLog.Add(LangText.ConsoleLog_File0MB, LogType.WARNING);
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Error.Replace("{EXT}", EXT), LogType.ERROR);
                return;
            }
            else if (fileInfo.Length < 16)
            {
                ConsoleLog.Add(LangText.ConsoleLog_16Bytes, LogType.WARNING);
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Error.Replace("{EXT}", EXT), LogType.ERROR);
                return;
            }

            FileStream file;
            try
            {
                file = fileInfo.OpenRead();
            }
            catch (Exception ex)
            {
                ConsoleLog.Add(ex);
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Error.Replace("{EXT}", EXT), LogType.ERROR);
                return;
            }

            if (file == null) { return; }

            try
            {
                FileManager.LoadFileCAM(project, file, 0, OpenIsRe4Version4);
                project.FilePathCAM = fileInfo.FullName;
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Sucess.Replace("{EXT}", EXT), LogType.INFO);
            }
            catch (Exception ex)
            {
                FileManager.ClearCAM(project);
                project.FilePathCAM = null;
                ConsoleLog.Add(ex);
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Error.Replace("{EXT}", EXT), LogType.ERROR);
                return;
            }
            finally
            {
                file.Close();
            }

        }

        public static void Open_BLK(string fileFullPath, ProjectContainer project, IsRe4VersionBLK OpenIsRe4VersionBLK)
        {
            const string EXT = "BLK";
            ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT.Replace("{EXT}", EXT) + " " + Path.GetFileName(fileFullPath), LogType.NORMAL);

            FileInfo fileInfo;
            try
            {
                fileInfo = new FileInfo(fileFullPath);
            }
            catch (Exception ex)
            {
                ConsoleLog.Add(ex);
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Error.Replace("{EXT}", EXT), LogType.ERROR);
                return;
            }

            if (fileInfo.Exists == false)
            {
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Not_Exist.Replace("{EXT}", EXT), LogType.ERROR);
                return;
            }

            if (fileInfo == null) { return; }

            if (fileInfo.Length > 0x1000000)
            {
                ConsoleLog.Add(LangText.ConsoleLog_File16MB, LogType.WARNING);
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Error.Replace("{EXT}", EXT), LogType.ERROR);
                return;
            }
            else if (fileInfo.Length == 0)
            {
                ConsoleLog.Add(LangText.ConsoleLog_File0MB, LogType.WARNING);
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Error.Replace("{EXT}", EXT), LogType.ERROR);
                return;
            }
            else if (fileInfo.Length < 16)
            {
                ConsoleLog.Add(LangText.ConsoleLog_16Bytes, LogType.WARNING);
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Error.Replace("{EXT}", EXT), LogType.ERROR);
                return;
            }

            FileStream file;
            try
            {
                file = fileInfo.OpenRead();
            }
            catch (Exception ex)
            {
                ConsoleLog.Add(ex);
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Error.Replace("{EXT}", EXT), LogType.ERROR);
                return;
            }

            if (file == null) { return; }

            try
            {
                FileManager.LoadFileBLK(project, file, 0, OpenIsRe4VersionBLK);
                project.FilePathBLK = fileInfo.FullName;
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Sucess.Replace("{EXT}", EXT), LogType.INFO);
            }
            catch (Exception ex)
            {
                FileManager.ClearBLK(project);
                project.FilePathBLK = null;
                ConsoleLog.Add(ex);
                ConsoleLog.Add(LangText.ConsoleLog_Opening_EXT_Error.Replace("{EXT}", EXT), LogType.ERROR);
                return;
            }
            finally
            {
                file.Close();
            }

        }

        #endregion

        #region Gerenciamento de arquivos //Unload

        public void MenuItemClearESL_Click()
        {
            SceneManager.TreeViewUpdateSelectedsClear();
            FileManager.ClearESL();
            SceneManager.FilePathESL = null;
            Want_Update_SceneGL_MoveObjSelection_OrbitCamera();
        }

        public void MenuItemClearETS_Click()
        {
            SceneManager.TreeViewUpdateSelectedsClear();
            FileManager.ClearETS(SceneManager.SelectedProject);
            SceneManager.SelectedProject.FilePathETS = null;
            Want_Update_SceneGL_MoveObjSelection_OrbitCamera();
        }

        public void MenuItemClearITA_Click()
        {
            SceneManager.TreeViewUpdateSelectedsClear();
            FileManager.ClearITA(SceneManager.SelectedProject);
            SceneManager.SelectedProject.FilePathITA = null;
            Want_Update_SceneGL_MoveObjSelection_OrbitCamera();
        }

        public void MenuItemClearAEV_Click()
        {
            SceneManager.TreeViewUpdateSelectedsClear();
            FileManager.ClearAEV(SceneManager.SelectedProject);
            SceneManager.SelectedProject.FilePathAEV = null;
            Want_Update_SceneGL_MoveObjSelection_OrbitCamera();
        }

        public void MenuItemClearDSE_Click()
        {
            SceneManager.TreeViewUpdateSelectedsClear();
            FileManager.ClearDSE(SceneManager.SelectedProject);
            SceneManager.SelectedProject.FilePathDSE = null;
            Want_Update_SceneGL_MoveObjSelection_OrbitCamera();
        }

        public void MenuItemClearFSE_Click()
        {
            SceneManager.TreeViewUpdateSelectedsClear();
            FileManager.ClearFSE(SceneManager.SelectedProject);
            SceneManager.SelectedProject.FilePathFSE = null;
            Want_Update_SceneGL_MoveObjSelection_OrbitCamera();
        }

        public void MenuItemClearSAR_Click()
        {
            SceneManager.TreeViewUpdateSelectedsClear();
            FileManager.ClearSAR(SceneManager.SelectedProject);
            SceneManager.SelectedProject.FilePathSAR = null;
            Want_Update_SceneGL_MoveObjSelection_OrbitCamera();
        }

        public void MenuItemClearEAR_Click()
        {
            SceneManager.TreeViewUpdateSelectedsClear();
            FileManager.ClearEAR(SceneManager.SelectedProject);
            SceneManager.SelectedProject.FilePathEAR = null;
            Want_Update_SceneGL_MoveObjSelection_OrbitCamera();
        }

        public void MenuItemClearEMI_Click()
        {
            SceneManager.TreeViewUpdateSelectedsClear();
            FileManager.ClearEMI(SceneManager.SelectedProject);
            SceneManager.SelectedProject.FilePathEMI = null;
            Want_Update_SceneGL_MoveObjSelection_OrbitCamera();
        }

        public void MenuItemClearESE_Click()
        {
            SceneManager.TreeViewUpdateSelectedsClear();
            FileManager.ClearESE(SceneManager.SelectedProject);
            SceneManager.SelectedProject.FilePathESE = null;
            Want_Update_SceneGL_MoveObjSelection_OrbitCamera();
        }

        public void MenuItemClearQuadCustom_Click()
        {
            SceneManager.TreeViewUpdateSelectedsClear();
            FileManager.ClearQuadCustom();
            SceneManager.FilePathQuadCustom = null;
            Want_Update_SceneGL_MoveObjSelection_OrbitCamera();
        }

        public void MenuItemClearLIT_Click()
        {
            SceneManager.TreeViewUpdateSelectedsClear();
            FileManager.ClearLIT(SceneManager.SelectedProject);
            SceneManager.SelectedProject.FilePathLIT = null;
            Want_Update_SceneGL_MoveObjSelection_OrbitCamera();
        }

        public void MenuItemClearEFFBLOB_Click()
        {
            SceneManager.TreeViewUpdateSelectedsClear();
            FileManager.ClearEFFBLOB(SceneManager.SelectedProject);
            SceneManager.SelectedProject.FilePathEFFBLOB = null;
            Want_Update_SceneGL_MoveObjSelection_OrbitCamera();
        }

        public void MenuItemClearCAM_Click()
        {
            SceneManager.TreeViewUpdateSelectedsClear();
            FileManager.ClearCAM(SceneManager.SelectedProject);
            SceneManager.SelectedProject.FilePathCAM = null;
            Want_Update_SceneGL_MoveObjSelection_OrbitCamera();
        }
        public void MenuItemClearBLK_Click()
        {
            SceneManager.TreeViewUpdateSelectedsClear();
            FileManager.ClearBLK(SceneManager.SelectedProject);
            SceneManager.SelectedProject.FilePathBLK = null;
            Want_Update_SceneGL_MoveObjSelection_OrbitCamera();
        }

        #endregion

        #region Gerenciamento de arquivos //Save As..

        public void MenuItemSaveAsESL_Click()
        {
            saveFileDialogESL.FileName = SceneManager.FilePathESL;
            saveFileDialogESL.InitialDirectory = Path.GetDirectoryName(SceneManager.FilePathESL);
            UseFilePicker.SaveFileDialog(saveFileDialogESL, saveFileDialogESL_FileOk);
        }


        public void MenuItemSaveAsETS_Click()
        {
            saveFileDialogETS.FileName = SceneManager.SelectedProject.FilePathETS;
            saveFileDialogETS.InitialDirectory = Path.GetDirectoryName(SceneManager.SelectedProject.FilePathETS);
            UseFilePicker.SaveFileDialog(saveFileDialogETS, saveFileDialogETS_FileOk);
        }

        public void MenuItemSaveAsITA_Click()
        {
            saveFileDialogITA.FileName = SceneManager.SelectedProject.FilePathITA;
            saveFileDialogITA.InitialDirectory = Path.GetDirectoryName(SceneManager.SelectedProject.FilePathITA);
            UseFilePicker.SaveFileDialog(saveFileDialogITA, saveFileDialogITA_FileOk);
        }

        public void MenuItemSaveAsAEV_Click()
        {
            saveFileDialogAEV.FileName = SceneManager.SelectedProject.FilePathAEV;
            saveFileDialogAEV.InitialDirectory = Path.GetDirectoryName(SceneManager.SelectedProject.FilePathAEV);
            UseFilePicker.SaveFileDialog(saveFileDialogAEV, saveFileDialogAEV_FileOk);
        }

        public void MenuItemSaveAsDSE_Click()
        {
            saveFileDialogDSE.FileName = SceneManager.SelectedProject.FilePathDSE;
            saveFileDialogDSE.InitialDirectory = Path.GetDirectoryName(SceneManager.SelectedProject.FilePathDSE);
            UseFilePicker.SaveFileDialog(saveFileDialogDSE, saveFileDialogDSE_FileOk);
        }

        public void MenuItemSaveAsFSE_Click()
        {
            saveFileDialogFSE.FileName = SceneManager.SelectedProject.FilePathFSE;
            saveFileDialogFSE.InitialDirectory = Path.GetDirectoryName(SceneManager.SelectedProject.FilePathFSE);
            UseFilePicker.SaveFileDialog(saveFileDialogFSE, saveFileDialogFSE_FileOk);
        }

        public void MenuItemSaveAsSAR_Click()
        {
            saveFileDialogSAR.FileName = SceneManager.SelectedProject.FilePathSAR;
            saveFileDialogSAR.InitialDirectory = Path.GetDirectoryName(SceneManager.SelectedProject.FilePathSAR);
            UseFilePicker.SaveFileDialog(saveFileDialogSAR, saveFileDialogSAR_FileOk);
        }

        public void MenuItemSaveAsEAR_Click()
        {
            saveFileDialogEAR.FileName = SceneManager.SelectedProject.FilePathEAR;
            saveFileDialogEAR.InitialDirectory = Path.GetDirectoryName(SceneManager.SelectedProject.FilePathEAR);
            UseFilePicker.SaveFileDialog(saveFileDialogEAR, saveFileDialogEAR_FileOk);
        }

        public void MenuItemSaveAsEMI_Click()
        {
            saveFileDialogEMI.FileName = SceneManager.SelectedProject.FilePathEMI;
            saveFileDialogEMI.InitialDirectory = Path.GetDirectoryName(SceneManager.SelectedProject.FilePathEMI);
            UseFilePicker.SaveFileDialog(saveFileDialogEMI, saveFileDialogEMI_FileOk);
        }

        public void MenuItemSaveAsESE_Click()
        {
            saveFileDialogESE.FileName = SceneManager.SelectedProject.FilePathESE;
            saveFileDialogESE.InitialDirectory = Path.GetDirectoryName(SceneManager.SelectedProject.FilePathESE);
            UseFilePicker.SaveFileDialog(saveFileDialogESE, saveFileDialogESE_FileOk);
        }

        public void MenuItemSaveAsQuadCustom_Click()
        {
            saveFileDialogQuadCustom.FileName = SceneManager.FilePathQuadCustom;
            saveFileDialogQuadCustom.InitialDirectory = Path.GetDirectoryName(SceneManager.FilePathQuadCustom);
            UseFilePicker.SaveFileDialog(saveFileDialogQuadCustom, saveFileDialogQuadCustom_FileOk);
        }

        public void MenuItemSaveAsLIT_Click()
        {
            saveFileDialogLIT.FileName = SceneManager.SelectedProject.FilePathLIT;
            saveFileDialogLIT.InitialDirectory = Path.GetDirectoryName(SceneManager.SelectedProject.FilePathLIT);
            UseFilePicker.SaveFileDialog(saveFileDialogLIT, saveFileDialogLIT_FileOk);
        }

        public void MenuItemSaveAsCAM_Click()
        {
            saveFileDialogCAM.FileName = SceneManager.SelectedProject.FilePathCAM;
            saveFileDialogCAM.InitialDirectory = Path.GetDirectoryName(SceneManager.SelectedProject.FilePathCAM);
            UseFilePicker.SaveFileDialog(saveFileDialogCAM, saveFileDialogCAM_FileOk);
        }

        public void MenuItemSaveAsBLK_Click()
        {
            saveFileDialogBLK.FileName = SceneManager.SelectedProject.FilePathBLK;
            saveFileDialogBLK.InitialDirectory = Path.GetDirectoryName(SceneManager.SelectedProject.FilePathBLK);
            UseFilePicker.SaveFileDialog(saveFileDialogBLK, saveFileDialogBLK_FileOk);
        }

        public void MenuItemSaveAsEFFBLOB_Click()
        {
            if (SceneManager.SelectedProject.MyEFF.FileEFF.Endian == Endianness.LittleEndian)
            {
                saveFileDialogEFFBLOB.FileName = SceneManager.SelectedProject.FilePathEFFBLOB;
                saveFileDialogEFFBLOB.InitialDirectory = Path.GetDirectoryName(SceneManager.SelectedProject.FilePathEFFBLOB);
                UseFilePicker.SaveFileDialog(saveFileDialogEFFBLOB, saveFileDialogEFFBLOB_FileOk);
            }
            else
            {
                saveFileDialogEFFBLOBBIG.FileName = SceneManager.SelectedProject.FilePathEFFBLOB;
                saveFileDialogEFFBLOBBIG.InitialDirectory = Path.GetDirectoryName(SceneManager.SelectedProject.FilePathEFFBLOB);
                UseFilePicker.SaveFileDialog(saveFileDialogEFFBLOBBIG, saveFileDialogEFFBLOBBIG_FileOk);
            }
        }


        private void saveFileDialogESL_FileOk()
        {
            if (Save_ESL(saveFileDialogESL.FileName))
            {
                SceneManager.FilePathESL = saveFileDialogESL.FileName;
            }
            saveFileDialogESL.FileName = null;
        }

        private void saveFileDialogETS_FileOk()
        {
            if (Save_ANY_File_Project("ETS", saveFileDialogETS.FileName, SceneManager.SelectedProject, FileManager.SaveFileETS))
            {
                SceneManager.SelectedProject.FilePathETS = saveFileDialogETS.FileName;
            }
            saveFileDialogETS.FileName = null;
        }

        private void saveFileDialogITA_FileOk()
        {
            if (Save_ANY_File_Project("ITA", saveFileDialogITA.FileName, SceneManager.SelectedProject, FileManager.SaveFileITA))
            {
                SceneManager.SelectedProject.FilePathITA = saveFileDialogITA.FileName;
            }
            saveFileDialogITA.FileName = null;
        }

        private void saveFileDialogAEV_FileOk()
        {
            if (Save_ANY_File_Project("AEV", saveFileDialogAEV.FileName, SceneManager.SelectedProject, FileManager.SaveFileAEV))
            {
                SceneManager.SelectedProject.FilePathAEV = saveFileDialogAEV.FileName;
            }
            saveFileDialogAEV.FileName = null;
        }

        private void saveFileDialogDSE_FileOk()
        {
            if (Save_ANY_File_Project("DSE", saveFileDialogDSE.FileName, SceneManager.SelectedProject, FileManager.SaveFileDSE))
            {
                SceneManager.SelectedProject.FilePathDSE = saveFileDialogDSE.FileName;
            }
            saveFileDialogDSE.FileName = null;
        }

        private void saveFileDialogFSE_FileOk()
        {
            if (Save_ANY_File_Project("FSE", saveFileDialogFSE.FileName, SceneManager.SelectedProject, FileManager.SaveFileFSE))
            {
                SceneManager.SelectedProject.FilePathFSE = saveFileDialogFSE.FileName;
            }
            saveFileDialogFSE.FileName = null;
        }

        private void saveFileDialogSAR_FileOk()
        {
            if (Save_ANY_File_Project("SAR", saveFileDialogSAR.FileName, SceneManager.SelectedProject, FileManager.SaveFileSAR))
            {
                SceneManager.SelectedProject.FilePathSAR = saveFileDialogSAR.FileName;
            }
            saveFileDialogSAR.FileName = null;
        }

        private void saveFileDialogEAR_FileOk()
        {
            if (Save_ANY_File_Project("EAR", saveFileDialogEAR.FileName, SceneManager.SelectedProject, FileManager.SaveFileEAR))
            {
                SceneManager.SelectedProject.FilePathEAR = saveFileDialogEAR.FileName;
            }
            saveFileDialogEAR.FileName = null;
        }

        private void saveFileDialogEMI_FileOk()
        {
            if (Save_ANY_File_Project("EMI", saveFileDialogEMI.FileName, SceneManager.SelectedProject, FileManager.SaveFileEMI))
            {
                SceneManager.SelectedProject.FilePathEMI = saveFileDialogEMI.FileName;
            }
            saveFileDialogEMI.FileName = null;
        }

        private void saveFileDialogESE_FileOk()
        {
            if (Save_ANY_File_Project("ESE", saveFileDialogESE.FileName, SceneManager.SelectedProject, FileManager.SaveFileESE))
            {
                SceneManager.SelectedProject.FilePathESE = saveFileDialogESE.FileName;
            }
            saveFileDialogESE.FileName = null;
        }

        private void saveFileDialogQuadCustom_FileOk()
        {
            if (Save_QuadCustom(saveFileDialogQuadCustom.FileName))
            {
                SceneManager.FilePathQuadCustom = saveFileDialogQuadCustom.FileName;
            }
            saveFileDialogQuadCustom.FileName = null;
        }

        private void saveFileDialogLIT_FileOk()
        {
            if (Save_ANY_File_Project("LIT", saveFileDialogLIT.FileName, SceneManager.SelectedProject, FileManager.SaveFileLIT))
            {
                SceneManager.SelectedProject.FilePathLIT = saveFileDialogLIT.FileName;
            }
            saveFileDialogLIT.FileName = null;
        }

        private void saveFileDialogEFFBLOB_FileOk()
        {
            if (Save_ANY_File_Project("EFFBLOB", saveFileDialogEFFBLOB.FileName, SceneManager.SelectedProject, FileManager.SaveFileEFFBLOB))
            {
                SceneManager.SelectedProject.FilePathEFFBLOB = saveFileDialogEFFBLOB.FileName;
            }
            saveFileDialogEFFBLOB.FileName = null;
        }

        private void saveFileDialogEFFBLOBBIG_FileOk()
        {
            if (Save_ANY_File_Project("EFFBLOBBIG", saveFileDialogEFFBLOBBIG.FileName, SceneManager.SelectedProject, FileManager.SaveFileEFFBLOB))
            {
                SceneManager.SelectedProject.FilePathEFFBLOB = saveFileDialogEFFBLOBBIG.FileName;
            }
            saveFileDialogEFFBLOBBIG.FileName = null;
        }

        private void saveFileDialogCAM_FileOk()
        {
            if (Save_ANY_File_Project("CAM", saveFileDialogCAM.FileName, SceneManager.SelectedProject, FileManager.SaveFileCAM))
            {
                SceneManager.SelectedProject.FilePathCAM = saveFileDialogCAM.FileName;
            }
            saveFileDialogCAM.FileName = null;
        }

        private void saveFileDialogBLK_FileOk()
        {
            if (Save_ANY_File_Project("BLK", saveFileDialogBLK.FileName, SceneManager.SelectedProject, FileManager.SaveFileBLK))
            {
                SceneManager.SelectedProject.FilePathBLK = saveFileDialogBLK.FileName;
            }
            saveFileDialogBLK.FileName = null;
        }

        #endregion

        #region Gerenciamento de arquivos //Save

        public void MenuItemSaveESL_Click()
        {
            Save_ESL(SceneManager.FilePathESL, MenuItemSaveAsESL_Click);
        }

        public void MenuItemSaveETS_Click()
        {
            Save_ANY_File_Project("ETS", SceneManager.SelectedProject.FilePathETS, SceneManager.SelectedProject, FileManager.SaveFileETS, MenuItemSaveAsETS_Click);
        }

        public void MenuItemSaveITA_Click()
        {
            Save_ANY_File_Project("ITA", SceneManager.SelectedProject.FilePathITA, SceneManager.SelectedProject, FileManager.SaveFileITA, MenuItemSaveAsITA_Click);
        }

        public void MenuItemSaveAEV_Click()
        {
            Save_ANY_File_Project("AEV", SceneManager.SelectedProject.FilePathAEV, SceneManager.SelectedProject, FileManager.SaveFileAEV, MenuItemSaveAsAEV_Click);
        }

        public void MenuItemSaveDSE_Click()
        {
            Save_ANY_File_Project("DSE", SceneManager.SelectedProject.FilePathDSE, SceneManager.SelectedProject, FileManager.SaveFileDSE, MenuItemSaveAsDSE_Click);
        }

        public void MenuItemSaveFSE_Click()
        {
            Save_ANY_File_Project("FSE", SceneManager.SelectedProject.FilePathFSE, SceneManager.SelectedProject, FileManager.SaveFileFSE, MenuItemSaveAsFSE_Click);
        }

        public void MenuItemSaveSAR_Click()
        {
            Save_ANY_File_Project("SAR", SceneManager.SelectedProject.FilePathSAR, SceneManager.SelectedProject, FileManager.SaveFileSAR, MenuItemSaveAsSAR_Click);
        }

        public void MenuItemSaveEAR_Click()
        {
            Save_ANY_File_Project("EAR", SceneManager.SelectedProject.FilePathEAR, SceneManager.SelectedProject, FileManager.SaveFileEAR, MenuItemSaveAsEAR_Click);
        }

        public void MenuItemSaveEMI_Click()
        {
            Save_ANY_File_Project("EMI", SceneManager.SelectedProject.FilePathEMI, SceneManager.SelectedProject, FileManager.SaveFileEMI, MenuItemSaveAsEMI_Click);
        }

        public void MenuItemSaveESE_Click()
        {
            Save_ANY_File_Project("ESE", SceneManager.SelectedProject.FilePathESE, SceneManager.SelectedProject, FileManager.SaveFileESE, MenuItemSaveAsESE_Click);
        }

        public void MenuItemSaveQuadCustom_Click()
        {
            Save_QuadCustom(SceneManager.FilePathQuadCustom, MenuItemSaveAsQuadCustom_Click);
        }

        public void MenuItemSaveLIT_Click()
        {
            Save_ANY_File_Project("LIT", SceneManager.SelectedProject.FilePathLIT, SceneManager.SelectedProject, FileManager.SaveFileLIT, MenuItemSaveAsLIT_Click);
        }

        public void MenuItemSaveEFFBLOB_Click()
        {
            if (SceneManager.SelectedProject?.MyEFF?.FileEFF?.Endian == Endianness.BigEndian)
            {
                Save_ANY_File_Project("EFFBLOBBIG", SceneManager.SelectedProject.FilePathEFFBLOB, SceneManager.SelectedProject, FileManager.SaveFileEFFBLOB, MenuItemSaveAsEFFBLOB_Click);
            }
            else 
            {
                Save_ANY_File_Project("EFFBLOB", SceneManager.SelectedProject.FilePathEFFBLOB, SceneManager.SelectedProject, FileManager.SaveFileEFFBLOB, MenuItemSaveAsEFFBLOB_Click);
            }
        }

        public void MenuItemSaveCAM_Click()
        {
            Save_ANY_File_Project("CAM", SceneManager.SelectedProject.FilePathCAM, SceneManager.SelectedProject, FileManager.SaveFileCAM, MenuItemSaveAsCAM_Click);
        }
        public void MenuItemSaveBLK_Click()
        {
            Save_ANY_File_Project("BLK", SceneManager.SelectedProject.FilePathBLK, SceneManager.SelectedProject, FileManager.SaveFileBLK, MenuItemSaveAsBLK_Click);
        }

        #endregion

        #region Save method

        private static bool Save_ESL(string fileFullPath, Action EnableOpenSaveFileDialogInCaseOfError = null) 
        {
            const string EXT = "ESL";
            ConsoleLog.Add(LangText.ConsoleLog_Saving_EXT.Replace("{EXT}", EXT) + " " + Path.GetFileName(fileFullPath), LogType.NORMAL);

            FileInfo file;
            FileStream stream;
            try
            {
                file = new FileInfo(fileFullPath);
                stream = file.Create();
            }
            catch (Exception ex)
            {
                ConsoleLog.Add(ex);
                ConsoleLog.Add(LangText.ConsoleLog_Saving_EXT_Error.Replace("{EXT}", EXT), LogType.ERROR);
                if (EnableOpenSaveFileDialogInCaseOfError != null)
                {
                    ConsoleLog.Add(LangText.ConsoleLog_Saving_EXT_Warning.Replace("{EXT}", EXT), LogType.WARNING);
                    EnableOpenSaveFileDialogInCaseOfError?.Invoke();
                }
                return false;
            }

            if (file == null || stream == null)
            {
                return false;
            }

            try
            {
                FileManager.SaveFileESL(stream);
                ConsoleLog.Add(LangText.ConsoleLog_Saving_EXT_Sucess.Replace("{EXT}", EXT), LogType.INFO);
                return true;
            }
            catch (Exception ex)
            {
                ConsoleLog.Add(ex);
                ConsoleLog.Add(LangText.ConsoleLog_Saving_EXT_Error.Replace("{EXT}", EXT), LogType.ERROR);
                return false;
            }
            finally
            {
                stream.Close();
            }
        }

        private static bool Save_QuadCustom(string fileFullPath, Action EnableOpenSaveFileDialogInCaseOfError = null)
        {
            const string EXT = "QUADCUSTOM";
            ConsoleLog.Add(LangText.ConsoleLog_Saving_EXT.Replace("{EXT}", EXT) + " " + Path.GetFileName(fileFullPath), LogType.NORMAL);

            FileInfo file;
            FileStream stream;
            try
            {
                file = new FileInfo(fileFullPath);
                stream = file.Create();
            }
            catch (Exception ex)
            {
                ConsoleLog.Add(ex);
                ConsoleLog.Add(LangText.ConsoleLog_Saving_EXT_Error.Replace("{EXT}", EXT), LogType.ERROR);
                if (EnableOpenSaveFileDialogInCaseOfError != null)
                {
                    ConsoleLog.Add(LangText.ConsoleLog_Saving_EXT_Warning.Replace("{EXT}", EXT), LogType.WARNING);
                    EnableOpenSaveFileDialogInCaseOfError?.Invoke();
                }
                return false;
            }

            if (file == null || stream == null)
            {
                return false;
            }

            try
            {
                FileManager.SaveFileQuadCustom(stream);
                ConsoleLog.Add(LangText.ConsoleLog_Saving_EXT_Sucess.Replace("{EXT}", EXT), LogType.INFO);
                return true;
            }
            catch (Exception ex)
            {
                ConsoleLog.Add(ex);
                ConsoleLog.Add(LangText.ConsoleLog_Saving_EXT_Error.Replace("{EXT}", EXT), LogType.ERROR);
                return false;
            }
            finally
            {
                stream.Close();
            }

        }

        private static bool Save_ANY_File_Project(string EXT, string fileFullPath, ProjectContainer project, Action<ProjectContainer, Stream, long> SaveFileEXT, Action EnableOpenSaveFileDialogInCaseOfError = null)
        {
            ConsoleLog.Add(LangText.ConsoleLog_Saving_EXT.Replace("{EXT}", EXT) + " " + Path.GetFileName(fileFullPath), LogType.NORMAL);

            FileInfo file;
            FileStream stream;
            try
            {
                file = new FileInfo(fileFullPath);
                stream = file.Create();
            }
            catch (Exception ex)
            {
                ConsoleLog.Add(ex);
                ConsoleLog.Add(LangText.ConsoleLog_Saving_EXT_Error.Replace("{EXT}", EXT), LogType.ERROR);
                if (EnableOpenSaveFileDialogInCaseOfError != null)
                {
                    ConsoleLog.Add(LangText.ConsoleLog_Saving_EXT_Warning.Replace("{EXT}", EXT), LogType.WARNING);
                    EnableOpenSaveFileDialogInCaseOfError?.Invoke();
                }
                return false;
            }

            if (file == null || stream == null)
            {
                return false;
            }

            try
            {
                SaveFileEXT(project, stream, 0);
                ConsoleLog.Add(LangText.ConsoleLog_Saving_EXT_Sucess.Replace("{EXT}", EXT), LogType.INFO);
                return true;
            }
            catch (Exception ex)
            {
                ConsoleLog.Add(ex);
                ConsoleLog.Add(LangText.ConsoleLog_Saving_EXT_Error.Replace("{EXT}", EXT), LogType.ERROR);
                return false;
            }
            finally
            {
                stream.Close();
            }
        }

        private static void Save_ALL_Files_ANY_Project(ProjectContainer project) 
        {

            if (project?.MyETS?.FileETS != null) { Save_ANY_File_Project("ETS", project.FilePathETS, project, FileManager.SaveFileETS); }
            if (project?.MySpecial?.FileITA != null) { Save_ANY_File_Project("ITA", project.FilePathITA, project, FileManager.SaveFileITA); }
            if (project?.MySpecial?.FileAEV != null) { Save_ANY_File_Project("AEV", project.FilePathAEV, project, FileManager.SaveFileAEV); }
            if (project?.MyDSE?.FileDSE != null) { Save_ANY_File_Project("DSE", project.FilePathDSE, project, FileManager.SaveFileDSE); }
            if (project?.MyFSE?.FileFSE != null) { Save_ANY_File_Project("FSE", project.FilePathFSE, project, FileManager.SaveFileFSE); }
            if (project?.MySAR?.FileSAR != null) { Save_ANY_File_Project("SAR", project.FilePathSAR, project, FileManager.SaveFileSAR); }
            if (project?.MyEAR?.FileEAR != null) { Save_ANY_File_Project("EAR", project.FilePathEAR, project, FileManager.SaveFileEAR); }
            if (project?.MyEMI?.FileEMI != null) { Save_ANY_File_Project("EMI", project.FilePathEMI, project, FileManager.SaveFileEMI); }
            if (project?.MyESE?.FileESE != null) { Save_ANY_File_Project("ESE", project.FilePathESE, project, FileManager.SaveFileESE); }
            if (project?.MyLIT?.FileLIT != null) { Save_ANY_File_Project("LIT", project.FilePathLIT, project, FileManager.SaveFileLIT); }
            if (project?.MyCAM?.FileCAM != null) { Save_ANY_File_Project("CAM", project.FilePathCAM, project, FileManager.SaveFileCAM); }
            if (project?.MyBLK?.FileBLK != null) { Save_ANY_File_Project("BLK", project.FilePathBLK, project, FileManager.SaveFileBLK); }
            if (project?.MyEFF?.FileEFF != null && project?.MyEFF?.FileEFF?.Endian == Endianness.BigEndian)
            { Save_ANY_File_Project("EFFBLOBBIG", project.FilePathEFFBLOB, project, FileManager.SaveFileEFFBLOB); }
            else if (project?.MyEFF?.FileEFF != null && project?.MyEFF?.FileEFF?.Endian == Endianness.LittleEndian)
            { Save_ANY_File_Project("EFFBLOB", project.FilePathEFFBLOB, project, FileManager.SaveFileEFFBLOB); }

        }


        #endregion
    }
}
