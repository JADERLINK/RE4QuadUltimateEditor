using System.Collections.Generic;

namespace Re4QuadLangSRC
{
    public static class LangText
    {
        // texto para as propriedades auto geradas "label" e "description"
        public static Dictionary<string, string> Property = new Dictionary<string, string>();

        #region Imgui Painels

        // sub menu Window
        public static string Window_Hierarchy = "Hierarchy";
        public static string Window_Inspector = "Inspector";
        public static string Window_Viewport = "Viewport";
        public static string Window_Console = "Console";
        public static string Window_RoomsAndProjects = "Rooms/Projects";
        public static string Window_Infos = "Infos";
        public static string Window_MoveControl = "MoveControl";
        public static string Window_FilesHeader = "FilesHeader";
        public static string Window_SelectedNodes = "SelectedNodes";

        //popups
        public static string Popup_Options = "Options";
        public static string Popup_AddNewObj = "Add New Object(s)";
        public static string Popup_DeleteSelectedObj = "Delete Selected Object(s)";
        public static string Popup_SelectRoom = "Select Room";
        public static string Popup_Search = "Search";
        public static string Popup_MessageDone = "Done";
        public static string Popup_Repacking = "Repacking Files";
        public static string Popup_MultiSelectEditor = "Multi Select Editor";
        public static string Popup_SetInAnyOffsetEditor = "Set In Any Offset Editor";
        public static string Popup_Closing = "Warning: Closing Editor";
        #endregion

        #region MENU

        // main menus
        public static string Menu_File = "File";
        public static string Menu_Edit = "Edit";
        public static string Menu_View = "View";
        public static string Menu_Window = "Window";
        public static string Menu_Misc = "Misc";
        public static string Menu_SelectRoom = "Select Room";
        public static string Menu_SelectedRoom = "Selected Room";


        // sub menu File
        public static string Menu_File_Project = "Project";
        public static string Menu_File_New = "New";
        public static string Menu_File_Open = "Open";
        public static string Menu_File_Save = "Save";
        public static string Menu_File_SaveAs = "Save as...";
        public static string Menu_File_Unload = "Unload";
        public static string Menu_File_Close = "Close";

        // sub menu Project
        public static string Menu_File_Project_New = "New Empty Project";
        public static string Menu_File_Project_New_ALL = "New Project For All Versions";
        public static string Menu_File_Project_New_BIG_ENDIAN = "New Project For Big Endian Versions";
        public static string Menu_File_Project_New_V2007_PS2 = "New Project For V2007/PS2";
        public static string Menu_File_Project_New_UHD_VR = "New Project For UHD/VR";
        public static string Menu_File_Project_New_PS4_NS = "New Project For PS4/NS";

        public static string Menu_File_Project_Open = "Open Project From";
        public static string Menu_File_Project_Open_BIG_ENDIAN = "Open Project From IDXBIG For Big Endian Versions";
        public static string Menu_File_Project_Open_V2007_PS2 = "Open Project From IDXJ For V2007/PS2";
        public static string Menu_File_Project_Open_UHD = "Open Project From IDXJ For UHD";
        public static string Menu_File_Project_Open_PS4_NS = "Open Project From IDXJ For PS4/NS";
        public static string Menu_File_Project_Open_RE4OGVR = "Open Project From IDXRE4VRDAS For RE4 OG VR";

        public static string Menu_File_Project_SaveAllFiles = "Save All Files";
        public static string Menu_File_Project_SaveAllFiles_SelectedProject = "Save All Files For Selected Project";
        public static string Menu_File_Project_SaveAllFiles_AllProjects = "Save All Files For All Projects";
        
        public static string Menu_File_Project_Repack = "Repack Project";
        public static string Menu_File_Project_Repack_SelectedProject = "Save And Repack Selected Project";
        public static string Menu_File_Project_Repack_AllProjects = "Save And Repack All Projects";

        public static string Menu_File_Project_Remove = "Remove Project";
        public static string Menu_File_Project_Remove_Selected = "Remove Selected Project";

        // sub menu New
        public static string Menu_File_New_BigEndian = "New Big Endian Files (GC/WII/X360/PS3)";
        public static string Menu_File_New_BigEndian_EFFBLOBBIG = "New Effect EFFBLOBBIG File (Big Endian)";
        public static string Menu_File_New_BigEndian_ESL = "New Enemy ESL File (Big Endian)";
        public static string Menu_File_New_BigEndian_DSE = "New Door Sound DSE File (Big Endian)";
        public static string Menu_File_New_BigEndian_FSE = "New Floor Sound FSE File (Big Endian)";
        public static string Menu_File_New_BigEndian_SAR = "New Ctrl Light Group SAR File (Big Endian)";
        public static string Menu_File_New_BigEndian_EAR = "New Ctrl Effect Group EAR File (Big Endian)";
        public static string Menu_File_New_BigEndian_ITA = "New Items ITA File (Big Endian)";
        public static string Menu_File_New_BigEndian_AEV = "New Events AEV File (Big Endian)";
        public static string Menu_File_New_BigEndian_LIT = "New Light LIT File (Big Endian)";
        public static string Menu_File_New_BigEndian_ETS = "New EtcModel ETS File (Big Endian)";
        public static string Menu_File_New_BigEndian_EMI = "New Interaction Point EMI File (Big Endian)";
        public static string Menu_File_New_BigEndian_ESE = "New Environment Sound ESE File (Big Endian)";
        public static string Menu_File_New_BigEndian_CAM = "New Camera CAM File (Big Endian)";
        public static string Menu_File_New_BigEndian_BLK = "New Block Area BLK File (Big Endian)";

        public static string Menu_File_New_LittleEndian_RE4OG = "RE4 OG UHD/VR/PS4/NS/2007/PS2 (Little Endian)";
        public static string Menu_File_New_LittleEndian_ESL = "New Enemy ESL File (Little Endian)";
        public static string Menu_File_New_LittleEndian_EFFBLOB = "New Effect EFFBLOB File (Little Endian)";
        public static string Menu_File_New_LittleEndian_DSE = "New Door Sound DSE File (Little Endian)";
        public static string Menu_File_New_LittleEndian_FSE = "New Floor Sound FSE File (Little Endian)";
        public static string Menu_File_New_LittleEndian_SAR = "New Ctrl Light Group SAR File (Little Endian)";
        public static string Menu_File_New_LittleEndian_EAR = "New Ctrl Effect Group EAR File (Little Endian)";

        public static string Menu_File_New_2007PS2 = "New 2007/PS2 Files";
        public static string Menu_File_New_2007PS2_ITA = "New Items ITA File (2007/PS2)";
        public static string Menu_File_New_2007PS2_AEV = "New Events AEV File (2007/PS2)";
        public static string Menu_File_New_2007PS2_LIT = "New Light LIT File (2007/PS2)";
        public static string Menu_File_New_2007PS2_ETS = "New EtcModel ETS File (2007/PS2)";
        public static string Menu_File_New_2007PS2_EMI = "New Interaction Point EMI File (2007/PS2)";
        public static string Menu_File_New_2007PS2_ESE = "New Environment Sound ESE File (2007/PS2)";
        public static string Menu_File_New_2007PS2_CAM = "New Camera CAM File (2007/PS2)";

        public static string Menu_File_New_UHD_ITA = "New Items ITA File (UHD/VR)";
        public static string Menu_File_New_UHD_AEV = "New Events AEV File (UHD/VR)";
        public static string Menu_File_New_UHD_CAM = "New Camera CAM File (UHD/VR)";
        public static string Menu_File_New_UHD_BLK = "New Block Area BLK File (UHD/VR)";

        public static string Menu_File_New_UHD_PS4NS_LIT = "New Light LIT File (UHD/VR/PS4/NS)";
        public static string Menu_File_New_UHD_PS4NS_ETS = "New EtcModel ETS File (UHD/VR/PS4/NS)";
        public static string Menu_File_New_UHD_PS4NS_EMI = "New Interaction Point EMI File (UHD/VR/PS4/NS)";
        public static string Menu_File_New_UHD_PS4NS_ESE = "New Environment Sound ESE File (UHD/VR/PS4/NS)";

        public static string Menu_File_New_PS4NS_ITA = "New Items ITA File (PS4/NS)";
        public static string Menu_File_New_PS4NS_AEV = "New Events AEV File (PS4/NS)";
        public static string Menu_File_New_PS4NS_CAM = "New Camera CAM File (PS4/NS)";
        public static string Menu_File_New_PS4NS_BLK = "New Block Area BLK File (PS4/NS)";

        public static string Menu_File_New_QuadCustom = "New Quad Custom File";

        // sub menu Open
        public static string Menu_File_Open_BigEndian = "Open Big Endian Files (GC/WII/X360/PS3)";
        public static string Menu_File_Open_BigEndian_ESL = "Open Enemy ESL File (Big Endian)";
        public static string Menu_File_Open_BigEndian_EFFBLOBBIG = "Open Effect EFFBLOBBIG File (Big Endian)";
        public static string Menu_File_Open_BigEndian_DSE = "Open Door Sound DSE File (Big Endian)";
        public static string Menu_File_Open_BigEndian_FSE = "Open Floor Sound FSE File (Big Endian)";
        public static string Menu_File_Open_BigEndian_SAR = "Open Ctrl Light Group SAR File (Big Endian)";
        public static string Menu_File_Open_BigEndian_EAR = "Open Ctrl Effect Group EAR File (Big Endian)";
        public static string Menu_File_Open_BigEndian_ITA = "Open Items ITA File (Big Endian)";
        public static string Menu_File_Open_BigEndian_AEV = "Open Events AEV File (Big Endian)";
        public static string Menu_File_Open_BigEndian_LIT = "Open Light LIT File (Big Endian)";
        public static string Menu_File_Open_BigEndian_ETS = "Open EtcModel ETS File (Big Endian)";
        public static string Menu_File_Open_BigEndian_EMI = "Open Interaction Point EMI File (Big Endian)";
        public static string Menu_File_Open_BigEndian_ESE = "Open Environment Sound ESE File (Big Endian)";
        public static string Menu_File_Open_BigEndian_CAM = "Open Camera CAM File (Big Endian)";
        public static string Menu_File_Open_BigEndian_BLK = "Open Block Area BLK File (Big Endian)";

        public static string Menu_File_Open_LittleEndian_RE4OG = "RE4 OG UHD/VR/PS4/NS/2007/PS2 (Little Endian)";
        public static string Menu_File_Open_LittleEndian_ESL = "Open Enemy ESL File (Little Endian)";
        public static string Menu_File_Open_LittleEndian_EFFBLOB = "Open Effect EFFBLOB File (Little Endian)";
        public static string Menu_File_Open_LittleEndian_DSE = "Open Door Sound DSE File (Little Endian)";
        public static string Menu_File_Open_LittleEndian_FSE = "Open Floor Sound FSE File (Little Endian)";
        public static string Menu_File_Open_LittleEndian_SAR = "Open Ctrl Light Group SAR File (Little Endian)";
        public static string Menu_File_Open_LittleEndian_EAR = "Open Ctrl Effect Group EAR File (Little Endian)";

        public static string Menu_File_Open_2007PS2 = "Open 2007/PS2 Files";
        public static string Menu_File_Open_2007PS2_ITA = "Open Items ITA File (2007/PS2)";
        public static string Menu_File_Open_2007PS2_AEV = "Open Events AEV File (2007/PS2)";
        public static string Menu_File_Open_2007PS2_LIT = "Open Light LIT File (2007/PS2)";
        public static string Menu_File_Open_2007PS2_ETS = "Open EtcModel ETS File (2007/PS2)";
        public static string Menu_File_Open_2007PS2_EMI = "Open Interaction Point EMI File (2007/PS2)";
        public static string Menu_File_Open_2007PS2_ESE = "Open Environment Sound ESE File (2007/PS2)";
        public static string Menu_File_Open_2007PS2_CAM = "Open Camera CAM File (2007/PS2)";

        public static string Menu_File_Open_UHD_ITA = "Open Items ITA File (UHD/VR)";
        public static string Menu_File_Open_UHD_AEV = "Open Events AEV File (UHD/VR)";
        public static string Menu_File_Open_UHD_CAM = "Open Camera CAM File (UHD/VR)";
        public static string Menu_File_Open_UHD_BLK = "Open Block Area BLK File (UHD/VR)";

        public static string Menu_File_Open_UHD_PS4NS_LIT = "Open Light LIT File (UHD/VR/PS4/NS)";
        public static string Menu_File_Open_UHD_PS4NS_ETS = "Open EtcModel ETS File (UHD/VR/PS4/NS)";
        public static string Menu_File_Open_UHD_PS4NS_EMI = "Open Interaction Point EMI File (UHD/VR/PS4/NS)";
        public static string Menu_File_Open_UHD_PS4NS_ESE = "Open Environment Sound ESE File (UHD/VR/PS4/NS)";

        public static string Menu_File_Open_PS4NS_ITA = "Open Items ITA File (PS4/NS)";
        public static string Menu_File_Open_PS4NS_AEV = "Open Events AEV File (PS4/NS)";
        public static string Menu_File_Open_PS4NS_CAM = "Open Camera CAM File (PS4/NS)";
        public static string Menu_File_Open_PS4NS_BLK = "Open Block Area BLK File (PS4/NS)";

        public static string Menu_File_Open_QuadCustom = "Open Quad Custom File";

        //subsubmenu Save
        public static string Menu_File_Save_ETS = "Save EtcModel ETS File";
        public static string Menu_File_Save_ETS_2007PS2 = "Save EtcModel ETS File (2007/PS2)";
        public static string Menu_File_Save_ETS_UHD_PS4NS = "Save EtcModel ETS File (UHD/VR/PS4/NS)";
        public static string Menu_File_Save_ETS_BIG_ENDIAN = "Save EtcModel ETS File (Big Endian)";

        public static string Menu_File_Save_ITA = "Save Items ITA File";
        public static string Menu_File_Save_ITA_2007PS2 = "Save Items ITA File (2007/PS2)";
        public static string Menu_File_Save_ITA_UHD = "Save Items ITA File (UHD/VR)";
        public static string Menu_File_Save_ITA_PS4NS = "Save Items ITA File (PS4/NS)";
        public static string Menu_File_Save_ITA_BIG_ENDIAN = "Save Items ITA File (Big Endian)";

        public static string Menu_File_Save_AEV = "Save Events AEV File";
        public static string Menu_File_Save_AEV_2007PS2 = "Save Events AEV File (2007/PS2)";
        public static string Menu_File_Save_AEV_UHD = "Save Events AEV File (UHD/VR)";
        public static string Menu_File_Save_AEV_PS4NS = "Save Events AEV File (PS4/NS)";
        public static string Menu_File_Save_AEV_BIG_ENDIAN = "Save Events AEV File (Big Endian)";

        public static string Menu_File_Save_EMI = "Save Interaction Point EMI File";
        public static string Menu_File_Save_EMI_2007PS2 = "Save Interaction Point EMI File (2007/PS2)";
        public static string Menu_File_Save_EMI_UHD_PS4NS = "Save Interaction Point EMI File (UHD/VR/PS4/NS)";
        public static string Menu_File_Save_EMI_BIG_ENDIAN = "Save Interaction Point EMI File (Big Endian)";

        public static string Menu_File_Save_ESE = "Save Environment Sound ESE File";
        public static string Menu_File_Save_ESE_2007PS2 = "Save Environment Sound ESE File (2007/PS2)";
        public static string Menu_File_Save_ESE_UHD_PS4NS = "Save Environment Sound ESE File (UHD/VR/PS4/NS)";
        public static string Menu_File_Save_ESE_BIG_ENDIAN = "Save Environment Sound ESE File (Big Endian)";

        public static string Menu_File_Save_LIT = "Save Light LIT File";
        public static string Menu_File_Save_LIT_2007PS2 = "Save Light LIT File (2007/PS2)";
        public static string Menu_File_Save_LIT_UHD_PS4NS = "Save Light LIT File (UHD/VR/PS4/NS)";
        public static string Menu_File_Save_LIT_BIG_ENDIAN = "Save Light LIT File (Big Endian)";

        public static string Menu_File_Save_EFFBLOB = "Save Effect EFFBLOB File";
        public static string Menu_File_Save_EFFBLOB_LITTLE_ENDIAN = "Save Effect EFFBLOB File (Little Endian)";
        public static string Menu_File_Save_EFFBLOB_BIG_ENDIAN = "Save Effect EFFBLOBBIG File (Big Endian)";

        public static string Menu_File_Save_ESL = "Save Enemy ESL File";
        public static string Menu_File_Save_ESL_LITTLE_ENDIAN = "Save Enemy ESL File (Little Endian)";
        public static string Menu_File_Save_ESL_BIG_ENDIAN = "Save Enemy ESL File (Big Endian)";

        public static string Menu_File_Save_DSE = "Save Door Sound DSE File";
        public static string Menu_File_Save_DSE_LITTLE_ENDIAN = "Save Door Sound DSE File (Little Endian)";
        public static string Menu_File_Save_DSE_BIG_ENDIAN = "Save Door Sound DSE File (Big Endian)";

        public static string Menu_File_Save_FSE = "Save Floor Sound FSE File";
        public static string Menu_File_Save_FSE_LITTLE_ENDIAN = "Save Floor Sound FSE File (Little Endian)";
        public static string Menu_File_Save_FSE_BIG_ENDIAN = "Save Floor Sound FSE File (Big Endian)";  

        public static string Menu_File_Save_SAR = "Save Ctrl Light Group SAR File";
        public static string Menu_File_Save_SAR_LITTLE_ENDIAN = "Save Ctrl Light Group SAR File (Little Endian)";
        public static string Menu_File_Save_SAR_BIG_ENDIAN = "Save Ctrl Light Group SAR File (Big Endian)";

        public static string Menu_File_Save_EAR = "Save Ctrl Effect Group EAR File";
        public static string Menu_File_Save_EAR_LITTLE_ENDIAN = "Save Ctrl Effect Group EAR File (Little Endian)";
        public static string Menu_File_Save_EAR_BIG_ENDIAN = "Save Ctrl Effect Group EAR File (Big Endian)";

        public static string Menu_File_Save_CAM = "Save Camera CAM File";
        public static string Menu_File_Save_CAM_2007PS2 = "Save Camera CAM File (2007/PS2)";
        public static string Menu_File_Save_CAM_UHD = "Save Camera CAM File (UHD/VR)";
        public static string Menu_File_Save_CAM_PS4NS = "Save Camera CAM File (PS4/NS)";
        public static string Menu_File_Save_CAM_BIG_ENDIAN = "Save Camera CAM File (Big Endian)";

        public static string Menu_File_Save_BLK = "Save Block Area BLK File";
        public static string Menu_File_Save_BLK_UHD = "Save Block Area BLK File (UHD/VR)";
        public static string Menu_File_Save_BLK_PS4NS = "Save Block Area BLK File (PS4/NS)";
        public static string Menu_File_Save_BLK_BIG_ENDIAN = "Save Block Area BLK File (Big Endian)";

        public static string Menu_File_Save_QuadCustom = "Save Quad Custom File";
        public static string Menu_File_Save_Directories = "Directories";

        // subsubmenu Save As...
        public static string Menu_File_SaveAs_ETS = "Save As EtcModel ETS File";
        public static string Menu_File_SaveAs_ETS_2007PS2 = "Save As EtcModel ETS File (2007/PS2)";
        public static string Menu_File_SaveAs_ETS_UHD_PS4NS = "Save As EtcModel ETS File (UHD/VR/PS4/NS)";
        public static string Menu_File_SaveAs_ETS_BIG_ENDIAN = "Save As EtcModel ETS File (Big Endian)";

        public static string Menu_File_SaveAs_ITA = "Save As Items ITA File";
        public static string Menu_File_SaveAs_ITA_2007PS2 = "Save As Items ITA File (2007/PS2)";
        public static string Menu_File_SaveAs_ITA_UHD = "Save As Items ITA File (UHD/VR)";
        public static string Menu_File_SaveAs_ITA_PS4NS = "Save As Items ITA File (PS4/NS)";
        public static string Menu_File_SaveAs_ITA_BIG_ENDIAN = "Save As Items ITA File (Big Endian)";

        public static string Menu_File_SaveAs_AEV = "Save As Events AEV File";
        public static string Menu_File_SaveAs_AEV_2007PS2 = "Save As Events AEV File (2007/PS2)";
        public static string Menu_File_SaveAs_AEV_UHD = "Save As Events AEV File (UHD/VR)";
        public static string Menu_File_SaveAs_AEV_PS4NS = "Save As Events AEV File (PS4/NS)";
        public static string Menu_File_SaveAs_AEV_BIG_ENDIAN = "Save As Events AEV File (Big Endian)";

        public static string Menu_File_SaveAs_EMI = "Save As Interaction Point EMI File";
        public static string Menu_File_SaveAs_EMI_2007PS2 = "Save As Interaction Point EMI File (2007/PS2)";
        public static string Menu_File_SaveAs_EMI_UHD_PS4NS = "Save As Interaction Point EMI File (UHD/VR/PS4/NS)";
        public static string Menu_File_SaveAs_EMI_BIG_ENDIAN = "Save As Interaction Point EMI File (Big Endian)";

        public static string Menu_File_SaveAs_ESE = "Save As Environment Sound ESE File";
        public static string Menu_File_SaveAs_ESE_2007PS2 = "Save As Environment Sound ESE File (2007/PS2)";
        public static string Menu_File_SaveAs_ESE_UHD_PS4NS = "Save As Environment Sound ESE File (UHD/VR/PS4/NS)";
        public static string Menu_File_SaveAs_ESE_BIG_ENDIAN = "Save As Environment Sound ESE File (Big Endian)";

        public static string Menu_File_SaveAs_LIT = "Save As Light LIT File";
        public static string Menu_File_SaveAs_LIT_2007PS2 = "Save As Light LIT File (2007/PS2)";
        public static string Menu_File_SaveAs_LIT_UHD_PS4NS = "Save As Light LIT File (UHD/VR/PS4/NS)";
        public static string Menu_File_SaveAs_LIT_BIG_ENDIAN = "Save As Light LIT File (Big Endian)";

        public static string Menu_File_SaveAs_EFFBLOB = "Save As Effect EFFBLOB File";
        public static string Menu_File_SaveAs_EFFBLOB_LITTLE_ENDIAN = "Save As Effect EFFBLOB File (Little Endian)";
        public static string Menu_File_SaveAs_EFFBLOB_BIG_ENDIAN = "Save As Effect EFFBLOBBIG File (Big Endian)";

        public static string Menu_File_SaveAs_ESL = "Save As Enemy ESL File";
        public static string Menu_File_SaveAs_ESL_LITTLE_ENDIAN = "Save As Enemy ESL File (Little Endian)";
        public static string Menu_File_SaveAs_ESL_BIG_ENDIAN = "Save As Enemy ESL File (Big Endian)";   

        public static string Menu_File_SaveAs_DSE = "Save As Door Sound DSE File";
        public static string Menu_File_SaveAs_DSE_LITTLE_ENDIAN = "Save As Door Sound DSE File (Little Endian)";
        public static string Menu_File_SaveAs_DSE_BIG_ENDIAN = "Save As Door Sound DSE File (Big Endian)";

        public static string Menu_File_SaveAs_FSE = "Save As Floor Sound FSE File";
        public static string Menu_File_SaveAs_FSE_LITTLE_ENDIAN = "Save As Floor Sound FSE File (Little Endian)";
        public static string Menu_File_SaveAs_FSE_BIG_ENDIAN = "Save As Floor Sound FSE File (Big Endian)";

        public static string Menu_File_SaveAs_SAR = "Save As Ctrl Light Group SAR File";
        public static string Menu_File_SaveAs_SAR_LITTLE_ENDIAN = "Save As Ctrl Light Group SAR File (Little Endian)";
        public static string Menu_File_SaveAs_SAR_BIG_ENDIAN = "Save As Ctrl Light Group SAR File (Big Endian)";

        public static string Menu_File_SaveAs_EAR = "Save As Ctrl Effect Group EAR File";
        public static string Menu_File_SaveAs_EAR_LITTLE_ENDIAN = "Save As Ctrl Effect Group EAR File (Little Endian)";
        public static string Menu_File_SaveAs_EAR_BIG_ENDIAN = "Save As Ctrl Effect Group EAR File (Big Endian)";

        public static string Menu_File_SaveAs_CAM = "Save As Camera CAM File";
        public static string Menu_File_SaveAs_CAM_2007PS2 = "Save As Camera CAM File (2007/PS2)";
        public static string Menu_File_SaveAs_CAM_UHD = "Save As Camera CAM File (UHD/VR)";
        public static string Menu_File_SaveAs_CAM_PS4NS = "Save As Camera CAM File (PS4/NS)";
        public static string Menu_File_SaveAs_CAM_BIG_ENDIAN = "Save As Camera CAM File (Big Endian)";

        public static string Menu_File_SaveAs_BLK = "Save As Block Area BLK File";
        public static string Menu_File_SaveAs_BLK_UHD = "Save As Block Area BLK File (UHD/VR)";
        public static string Menu_File_SaveAs_BLK_PS4NS = "Save As Block Area BLK File (PS4/NS)";
        public static string Menu_File_SaveAs_BLK_BIG_ENDIAN = "Save As Block Area BLK File (Big Endian)";

        public static string Menu_File_SaveAs_QuadCustom = "Save As Quad Custom File";

        // sub menu Clear
        public static string Menu_Unload_ESL_File = "Unload Enemy ESL File";
        public static string Menu_Unload_EFFBLOB_File = "Unload Effect EFFBLOB File";
        public static string Menu_Unload_DSE_File = "Unload Door Sound DSE File";
        public static string Menu_Unload_FSE_File = "Unload Floor Sound FSE File";
        public static string Menu_Unload_SAR_File = "Unload Ctrl Light Group SAR File";
        public static string Menu_Unload_EAR_File = "Unload Ctrl Effect Group EAR File";
        public static string Menu_Unload_ITA_File = "Unload Items ITA File";
        public static string Menu_Unload_AEV_File = "Unload Events AEV File";
        public static string Menu_Unload_CAM_File = "Unload Camera CAM File";
        public static string Menu_Unload_BLK_File = "Unload Block Area BLK File";
        public static string Menu_Unload_LIT_File = "Unload Light LIT File";
        public static string Menu_Unload_ETS_File = "Unload EtcModel ETS File";
        public static string Menu_Unload_EMI_File = "Unload Interaction Point EMI File";
        public static string Menu_Unload_ESE_File = "Unload Environment Sound ESE File";
        public static string Menu_Unload_QuadCustom_File = "Unload Quad Custom File";

        // sub menu Edit
        public static string Menu_Edit_AddNewObjects = "Add New Object(s)";
        public static string Menu_Edit_DeleteSelectedObjects = "Delete Selected object(s)";
        public static string Menu_Edit_MoveObjectUp = "Move Object Up";
        public static string Menu_Edit_MoveObjectDown = "Move Object Down";
        public static string Menu_Edit_InsertMode = "Insert Mode";
        public static string Menu_Edit_InsertMode_InsertInWidgeteHexNum = "Insert Mode In Hexadecimal Fields";
        public static string Menu_Edit_InsertMode_InsertInWidgetTextDec = "Insert Mode In Decimal/Text Fields";
        public static string Menu_Edit_InsertMode_Enabled = "Enabled";
        public static string Menu_Edit_InsertMode_Disabled = "Disabled";

        // sub menu View
        public static string Menu_View_Hide_Options = "Hide Options";
        public static string Menu_View_Hide_RoomModel = "Hide Room Model";
        public static string Menu_View_Hide_EnemyESL = "Hide Enemy .ESL";
        public static string Menu_View_Hide_EtcModelETS = "Hide EtcModel .ETS";
        public static string Menu_View_Hide_ItemsITA = "Hide Items .ITA";
        public static string Menu_View_Hide_EventsAEV = "Hide Events .AEV";
        public static string Menu_View_Hide_FloorSoundFSE = "Hide Floor Sound .FSE";
        public static string Menu_View_Hide_CtrlLightGroupSAR = "Hide Ctrl Light Group .SAR";
        public static string Menu_View_Hide_CtrlEffectGroupEAR = "Hide Ctrl Effect Group .EAR";
        public static string Menu_View_Hide_EnvironmentSoundESE = "Hide Environment Sound .ESE";
        public static string Menu_View_Hide_InteractionPointEMI = "Hide Interaction Point .EMI";
        public static string Menu_View_Hide_QuadCustom = "Hide QuadCustom";
        public static string Menu_View_Hide_LightLIT = "Hide Light .LIT";
        public static string Menu_View_Hide_EffectEFF = "Hide Effect .EFF";
        public static string Menu_View_Hide_CameraCAM = "Hide Camera .CAM";
        public static string Menu_View_Hide_BlockAreaBLK = "Hide Block Area .BLK";

        public static string Menu_View_Room_Options = "Room Options";
        public static string Menu_View_Room_HideTextures = "Hide Textures";
        public static string Menu_View_Room_EnableWireframe = "Enable Wireframe";
        public static string Menu_View_Room_EnableNormals = "Enable Normals";
        public static string Menu_View_Room_EnableOnlyFrontFace = "Enable Only Front Face";
        public static string Menu_View_Room_DisableVertexColor = "Disable Vertex Color";
        public static string Menu_View_Room_DisableAlphaChannel = "Disable Alpha Channel";
        public static string Menu_View_Room_TextureIsLinear = "Texture is Linear";
        public static string Menu_View_Room_TextureIsNearest = "Texture is Nearest";

        public static string Menu_View_Model_Options = "Model Options";
        public static string Menu_View_Model_HideTextures = "Hide Textures";
        public static string Menu_View_Model_EnableWireframe = "Enable Wireframe";
        public static string Menu_View_Model_EnableNormals = "Enable Normals";
        public static string Menu_View_Model_EnableOnlyFrontFace = "Enable Only Front Face";
        public static string Menu_View_Model_DisableVertexColor = "Disable Vertex Color";
        public static string Menu_View_Model_DisableAlphaChannel = "Disable Alpha Channel";
        public static string Menu_View_Model_TextureIsLinear = "Texture is Linear";
        public static string Menu_View_Model_TextureIsNearest = "Texture is Nearest";

        public static string Menu_View_Scene_Options = "Scene Options";
        public static string Menu_View_Scene_PreviousProject = "Select Previous Project";
        public static string Menu_View_Scene_NextProject = "Select Next Project";
        public static string Menu_View_Scene_PreviousLoadedRoom = "Select Previous Loaded Room";
        public static string Menu_View_Scene_NextLoadedRoom = "Select Next Loaded Room";

        public static string Menu_View_Enemy_Options = "Enemy Options";
        public static string Menu_View_Enemy_HideDisabledEnemies = "Hide Disabled Enemies";
        public static string Menu_View_Enemy_ShowOnlyDefinedRoom = "Show Only Defined Room:";
        public static string Menu_View_Enemy_AutoDefineRoom = "Auto Define Room";

        public static string Menu_View_Item_Options = "Item Options";
        public static string Menu_View_Item_PositionAtAssociatedObjectLocation = "Item Position At Associated Object Location";
        public static string Menu_View_Item_HideItemTriggerZone = "Hide Item Trigger Zone";
        public static string Menu_View_Item_HideItemTriggerRadius = "Hide Item Trigger Radius";
        public static string Menu_View_Item_HideItemAura = "Hide Item Aura";

        public static string Menu_View_Special_Options = "Special Options";
        public static string Menu_View_Special_HideSpecialTriggerZone = "Hide Special Trigger Zone";
        public static string Menu_View_Special_HideExtraObjects = "Hide Extra Objects";
        public static string Menu_View_Special_HideOnlyWarpDoor = "Hide Only Warp Door";
        public static string Menu_View_Special_HideExtraExceptWarpDoor = "Hide Extra Except Warp Door";
        public static string Menu_View_Special_UseMoreSpecialColors = "Use More Special Colors";

        public static string Menu_View_QuadCustom_Options = "QuadCustom Options";
        public static string Menu_View_QuadCustom_UseCustomColors = "Use Custom Colors";

        public static string Menu_View_Addons_Options = "Addons Options";
        public static string Menu_View_Addons_CustomSnakeInBox = "Custom Snake In Box Addon";
        public static string Menu_View_Addons_Bin32Game = "Bin32Game Code (2007)";
        public static string Menu_View_Addons_LeoLimaEditor = "LeoLimaEditor Code (UHD)";
        public static string Menu_View_Addons_AnonymousUser = "AnonymousUser Code (UHD)";
        public static string Menu_View_EtcModel_UseScale = "EtcModel Use Scale";

        public static string Menu_View_Light_Options = "Light Options";
        public static string Menu_View_Light_ShowOnlySelectedGroup = "Show Only Selected Group:";
        public static string Menu_View_Light_SelectedGroupUp = "Selected Group++";
        public static string Menu_View_Light_SelectedGroupDown = "Selected Group--";
        public static string Menu_View_Light_EnableLightDisplayColor = "Enable Light Display Color";

        public static string Menu_View_EffectOptions = "Effect Options";
        public static string Menu_View_Effect_ShowOnlySelectedGroup = "Show Only Selected Group:";
        public static string Menu_View_Effect_SelectedGroupUp = "Selected Group++";
        public static string Menu_View_Effect_SelectedGroupDown = "Selected Group--";
        public static string Menu_View_Effect_HideTable7Effect0 = "Hide Table7 Effect0";
        public static string Menu_View_Effect_HideTable8Effect1 = "Hide Table8 Effect1";
        public static string Menu_View_Effect_HideTable9 = "Hide Table9";
        public static string Menu_View_Effect_DisableGroupPosition = "Disable Group Position";

        public static string Menu_View_CamFileOptions = "CamFile Options";
        public static string Menu_View_CamFile_HideCamTriggerZone = "Hide CAM Trigger Zone";
        public static string Menu_View_CamFile_HideCamCameraObj = "Hide CAM Camera OBJ";
        public static string Menu_View_CamFile_HideCamZonePoints = "Hide CAM Zone Points";
        public static string Menu_View_CamFile_HidePosToTarget = "Hide CAM Position To Target Representation";
        public static string Menu_View_CamFile_ShowOnlySelectedGroup = "Show Only Selected Group (Table 3) Using Index:";
        public static string Menu_View_CamFile_SelectedGroupUp = "Selected Group++";
        public static string Menu_View_CamFile_SelectedGroupDown = "Selected Group--";
        public static string Menu_View_CamFile_ShowOnlySelectedOrderID = "Show Only Selected OrderID (Table 3):";
        public static string Menu_View_CamFile_SelectedOrderIdUp = "Selected OrderID++";
        public static string Menu_View_CamFile_SelectedOrderIdDown = "Selected OrderID--";



        public static string Menu_View_Viewport3d_Options = "Viewport3D Options";
        public static string Menu_View_Viewport3d_HideImGuizmo = "Hide ImGuizmo";
        public static string Menu_View_Viewport3d_HideTriggerZoneBases = "Hide Trigger Zone Bases";
        public static string Menu_View_Viewport3d_EnableTriggerZonePoints = "Enable Trigger Zone Points";
        public static string Menu_View_Viewport3d_EnableTriggerZoneWallSelection = "Enable Trigger Zone Wall Selection";

        public static string Menu_View_DisplayObjNameInHex = "Display Obj name in Hex";
        public static string Menu_View_RefreshDisplay = "Refresh Display";

        // sub menu Misc
        public static string Menu_Misc_Options = "Options";
        public static string Menu_Misc_Credits = "Credits";

        //save and open windows
        public static string openFileDialogIDXBIG = "Open Project From IDXBIG File";
        public static string openFileDialogIDXJ = "Open Project From IDXJ File";
        public static string openFileDialogIDXRE4VRDAS = "Open Project From IDXRE4VRDAS File";

        public static string openFileDialogESL = "Open Enemy ESL File";
        public static string openFileDialogETS = "Open EtcModel ETS File";
        public static string openFileDialogITA = "Open Items ITA File";
        public static string openFileDialogAEV = "Open Events AEV File";
        public static string openFileDialogBLK = "Open Block Area BLK File";
        public static string openFileDialogCAM = "Open Camera CAM File";
        public static string openFileDialogDSE = "Open Door Sound DSE File";
        public static string openFileDialogFSE = "Open Floor Sound FSE File";
        public static string openFileDialogSAR = "Open Ctrl Light Group SAR File";
        public static string openFileDialogEAR = "Open Ctrl Effect Group EAR File";
        public static string openFileDialogEMI = "Open Interaction Point EMI File";
        public static string openFileDialogESE = "Open Environment Sound ESE File";
        public static string openFileDialogLIT = "Open Light LIT File";
        public static string openFileDialogQuadCustom = "Open QuadCustom File";
        public static string openFileDialogEFFBLOB = "Open Effect EFFBLOB File";
        public static string openFileDialogEFFBLOBBIG = "Open Effect EFFBLOBBIG File";

        public static string saveFileDialogESL = "Save Enemy ESL File";
        public static string saveFileDialogETS = "Save EtcModel ETS File";
        public static string saveFileDialogITA = "Save Items ITA File";
        public static string saveFileDialogAEV = "Save Events AEV File";
        public static string saveFileDialogBLK = "Save Block Area BLK File";
        public static string saveFileDialogCAM = "Save Camera CAM File";
        public static string saveFileDialogDSE = "Save Door Sound DSE File";
        public static string saveFileDialogFSE = "Save Floor Sound FSE File";
        public static string saveFileDialogSAR = "Save Ctrl Light Group SAR File";
        public static string saveFileDialogEAR = "Save Ctrl Effect Group EAR File";
        public static string saveFileDialogEMI = "Save Interaction Point EMI File";
        public static string saveFileDialogESE = "Save Environment Sound ESE File";
        public static string saveFileDialogLIT = "Save Light LIT File";
        public static string saveFileDialogQuadCustom = "Save QuadCustom File";
        public static string saveFileDialogEFFBLOB = "Save Effect EFFBLOB File";
        public static string saveFileDialogEFFBLOBBIG = "Save Effect EFFBLOBBIG File";

        // Directory Path
        public static string DirectoryESL = "ESL File Path:";
        public static string DirectoryEFFBLOB = "EFFBLOB File Path:";
        public static string DirectoryEFFBLOBBIG = "EFFBLOBBIG File Path:";
        public static string DirectoryETS = "ETS File Path:";
        public static string DirectoryITA = "ITA File Path:";
        public static string DirectoryAEV = "AEV File Path:";
        public static string DirectoryCAM = "CAM File Path:";
        public static string DirectoryBLK = "BLK File Path:";
        public static string DirectoryDSE = "DSE File Path:";
        public static string DirectoryFSE = "FSE File Path:";
        public static string DirectorySAR = "SAR File Path:";
        public static string DirectoryEAR = "EAR File Path:";
        public static string DirectoryEMI = "EMI File Path:";
        public static string DirectoryESE = "ESE File Path:";
        public static string DirectoryLIT = "LIT File Path:";
        public static string DirectoryQuadCustom = "QuadCustom File Path:";
        public static string DirectoryIDX = "IDX File Path:";
        public static string DirectoryIDXJ = "IDXJ File Path:";
        public static string DirectoryIDXBIG = "IDXBIG File Path:";
        public static string DirectoryIDXRE4VRDAS = "IDXRE4VRDAS File Path:";
        #endregion

        #region ListBox And BitFlags Texts

        // special types
        public static string SpecialType00_GeneralPurpose = "00: General Purpose";
        public static string SpecialType01_WarpDoor = "01: Warp Door";
        public static string SpecialType02_CutSceneEvents = "02: CutScene Or Events";
        public static string SpecialType03_Items = "03: Item";
        public static string SpecialType04_GroupedEnemyTrigger = "04: Grouped Enemy Trigger";
        public static string SpecialType05_Message = "05: Message";
        public static string SpecialType06_Unused = "06: Unused";
        public static string SpecialType07_Unused = "07: Unused";
        public static string SpecialType08_TypeWriter = "08: TypeWriter";
        public static string SpecialType09_Unused = "09: Unused";
        public static string SpecialType0A_DamagesThePlayer = "0A: Damages The Player";
        public static string SpecialType0B_FalseCollision = "0B: False Collision";
        public static string SpecialType0C_Unused = "0C: Unused";
        public static string SpecialType0D_FieldInfo = "0D: FieldInfo";
        public static string SpecialType0E_Crouch = "0E: Crouch";
        public static string SpecialType0F_Unused = "0F: Unused";
        public static string SpecialType10_FixedLadderClimbUp = "10: Fixed Ladder Climb Up";
        public static string SpecialType11_ItemDependentEvents = "11: Item Dependent Events";
        public static string SpecialType12_AshleyHideCommand = "12: Ashley Hide Command";
        public static string SpecialType13_LocalTeleportation = "13: Local Teleportation";
        public static string SpecialType14_UsedForElevators = "14: Used For Elevators";
        public static string SpecialType15_AdaGrappleGun = "15: Ada Grapple Gun";
        public static string SpecialTypeUnspecifiedType = "Unspecified Type";

        // ListBox values
        public static string ListBox_FloatType_Enable = "Use Hex Float";
        public static string ListBox_FloatType_Disable = "Use Dec Float";

        public static string ListBox_Enemy_On = "ON";
        public static string ListBox_Enemy_Off = "OFF";
        public static string ListBox_Enemy_Unk = "UNK";

        public static string ListBox_Enable = "Enable";
        public static string ListBox_Disable = "Disable";
        public static string ListBox_Another_Value = "Another Value";
        public static string ListBox_Unknown_Enemy = "Unknown Enemy";
        public static string ListBox_Unknown_Item = "Unknown Item";
        public static string ListBox_Undefined_Item = "Undefined Item";
        public static string ListBox_Unknown_EtcModel = "Unknown EtcModel";
        public static string ListBox_Unknown_QuadCustomPoint = "Unknown Custom Model";

        public static string ListBox_TriggerZone_Category_00 = "Disable TriggerZone";
        public static string ListBox_TriggerZone_Category_01 = "TriggerZone Box (Use 4 Points)";
        public static string ListBox_TriggerZone_Category_02 = "TriggerZone Cylinder (Use 1 Point And Radius)";
        public static string ListBox_TriggerZone_Category_Another_Value = "Another Value: Disable TriggerZone";

        public static string ListBox_RefInteractionType_00 = "Unassociated Object";
        public static string ListBox_RefInteractionType_01_Enemy = "Object associated to Enemy";
        public static string ListBox_RefInteractionType_02_EtcModel = "Object associated to EtcModel";
        public static string ListBox_RefInteractionType_03_Enemy_Persistently_Spawn = "Enemy Persistently Spawn";
        public static string ListBox_RefInteractionType_Another_Value = "Another Value: Unknown";

        public static string ListBox_QuadCustomPointStatus_00 = "Disable Point";
        public static string ListBox_QuadCustomPointStatus_01 = "Use Arrow Point";
        public static string ListBox_QuadCustomPointStatus_02 = "Use Custom Model";
        public static string ListBox_QuadCustomPointStatus_Another_Value = "Another Value: Disable Point";

        public static string ListBox_ItemAuraType_00 = "No sparkle and no light column (Default)      {NONE}";
        public static string ListBox_ItemAuraType_01 = "Small glint (with sparkle)                    {KillEffect}";
        public static string ListBox_ItemAuraType_02 = "Small white/gold light column (with sparkle)  {EMDrop_W}";
        public static string ListBox_ItemAuraType_03 = "Small blue/white light column (no sparkle)    {EMDrop_B}";
        public static string ListBox_ItemAuraType_04 = "Small green light column (herbs)              {EMDrop_G}";
        public static string ListBox_ItemAuraType_05 = "Small red light column (ammo)                 {EMDrop_R}";
        public static string ListBox_ItemAuraType_06 = "Auto light column (Auto)                      {Auto}";
        public static string ListBox_ItemAuraType_07 = "BIG blue/white light column                   {EMDrop_BIG}";
        public static string ListBox_ItemAuraType_08 = "Small white key light column (with sparkle)   {EMDrop_KEY}";
        public static string ListBox_ItemAuraType_09 = "BIG yellow light column (bonus time)          {Hourglass}";
        public static string ListBox_ItemAuraType_Another_Value = "Another Value: Aka Default";

        public static string ListBox_AuraType_00 = "NONE";
        public static string ListBox_AuraType_01 = "KillEffect";
        public static string ListBox_AuraType_02 = "EMDrop_W";
        public static string ListBox_AuraType_03 = "EMDrop_B";
        public static string ListBox_AuraType_04 = "EMDrop_G";
        public static string ListBox_AuraType_05 = "EMDrop_R";
        public static string ListBox_AuraType_06 = "Auto";
        public static string ListBox_AuraType_07 = "EMDrop_BIG";
        public static string ListBox_AuraType_08 = "EMDrop_KEY";
        public static string ListBox_AuraType_09 = "Hourglass";

        public static string ListBox_MessageColor_00 = "Default or White";
        public static string ListBox_MessageColor_01 = "Green";
        public static string ListBox_MessageColor_02 = "Red";
        public static string ListBox_MessageColor_Another_Value = "Unknown Color";

        public static string ListBox_PromptMessageType_Another_Value = "\"aaa\"";

        public static string ListBox_FSE_Type_Unknown = "Unknown Type";
        public static string ListBox_FSE_Type_FootSE = "Foot SE";
        public static string ListBox_FSE_Type_BMGVolumeControl = "BMG Volume Control";
        public static string ListBox_FSE_Type_ThunderVolume = "Thunder Volume";
        public static string ListBox_FSE_Type_SEVolumeControl = "SE Volume Control";

        public static string ListBox_CAM_CameraType_00 = "Fixed";
        public static string ListBox_CAM_CameraType_01 = "Pan";
        public static string ListBox_CAM_CameraType_02 = "Track";
        public static string ListBox_CAM_CameraType_03 = "RailPan";
        public static string ListBox_CAM_CameraType_04 = "Behind";
        public static string ListBox_CAM_CameraType_05 = "Free";
        public static string ListBox_CAM_CameraType_06 = "Motion";
        public static string ListBox_CAM_CameraType_07 = "UpCut";
        public static string ListBox_CAM_CameraType_08 = "Beside";
        public static string ListBox_CAM_CameraType_Another_Value = "Unspecified Type";

        public static string ListBox_SPECIAL_Damage_Type_00 = "NoHit";
        public static string ListBox_SPECIAL_Damage_Type_01 = "Fire";
        public static string ListBox_SPECIAL_Damage_Type_02 = "Electricity";
        public static string ListBox_SPECIAL_Damage_Type_03 = "EnvLight";
        public static string ListBox_SPECIAL_Damage_Type_04 = "EnvFire";
        public static string ListBox_SPECIAL_Damage_Type_05 = "GrenadeBlast";
        public static string ListBox_SPECIAL_Damage_Type_06 = "Push";
        public static string ListBox_SPECIAL_Damage_Type_Another_Value = "Unknown Type";

        public static string ListBox_LIT_Parameter_Type_00 = "Constants";
        public static string ListBox_LIT_Parameter_Type_01 = "Linear";
        public static string ListBox_LIT_Parameter_Type_02 = "Quadratic";
        public static string ListBox_LIT_Parameter_Type_03 = "Spotlight";
        public static string ListBox_LIT_Parameter_Type_04 = "Custom";
        public static string ListBox_LIT_Parameter_Type_05 = "Parallel";
        public static string ListBox_LIT_Parameter_Type_06 = "Spot Quad";
        public static string ListBox_LIT_Parameter_Type_07 = "Local Ambient";
        public static string ListBox_LIT_Parameter_Type_Another_Value = "Unknown";

        public static string ListBox_LIT_Attribute_Type_00 = "Normal";
        public static string ListBox_LIT_Attribute_Type_01 = "Flicker";
        public static string ListBox_LIT_Attribute_Type_02 = "Wave";
        public static string ListBox_LIT_Attribute_Type_03 = "Spot Rotate";
        public static string ListBox_LIT_Attribute_Type_04 = "Shadow";
        public static string ListBox_LIT_Attribute_Type_05 = "Path";
        public static string ListBox_LIT_Attribute_Type_06 = "Fade";
        public static string ListBox_LIT_Attribute_Type_07 = "Shine";
        public static string ListBox_LIT_Attribute_Type_Another_Value = "Unknown";

        public static string ListBox_LIT_ObjectSettingsParent_00 = "World";
        public static string ListBox_LIT_ObjectSettingsParent_01 = "Enemy";
        public static string ListBox_LIT_ObjectSettingsParent_02 = "SMD";
        public static string ListBox_LIT_ObjectSettingsParent_03 = "Etc Model";
        public static string ListBox_LIT_ObjectSettingsParent_04 = "Object";
        public static string ListBox_LIT_ObjectSettingsParent_Another_Value = "Unknown";

        // bitflag values:
        public static string Bitflag_None = "None";

        public static string Bitflag_CAM_AreaAttributes_1 = "Normal";
        public static string Bitflag_CAM_AreaAttributes_2 = "Battle";
        public static string Bitflag_CAM_AreaAttributes_3 = "Event";
        public static string Bitflag_CAM_AreaAttributes_4 = "Door";
        public static string Bitflag_CAM_AreaAttributes_5 = "Once";
        public static string Bitflag_CAM_AreaAttributes_6 = "Ahead";
        public static string Bitflag_CAM_AreaAttributes_7 = "Direct";
        public static string Bitflag_CAM_AreaAttributes_8 = "Dislgt";

        public static string Bitflag_CAM_CameraAttributes_1 = "Offset";
        public static string Bitflag_CAM_CameraAttributes_2 = "RailEdge";
        public static string Bitflag_CAM_CameraAttributes_3 = "Rail1Way";
        public static string Bitflag_CAM_CameraAttributes_4 = "BesideForward";
        public static string Bitflag_CAM_CameraAttributes_5 = "Unused 5";
        public static string Bitflag_CAM_CameraAttributes_6 = "Unused 6";
        public static string Bitflag_CAM_CameraAttributes_7 = "Unused 7";
        public static string Bitflag_CAM_CameraAttributes_8 = "Unused 8";

        public static string Bitflag_CAM_CameraAttributesBeside_1 = "Offset";
        public static string Bitflag_CAM_CameraAttributesBeside_2 = "RailEdge";
        public static string Bitflag_CAM_CameraAttributesBeside_3 = "Rail1Way";
        public static string Bitflag_CAM_CameraAttributesBeside_4 = "QFpsBoth";
        public static string Bitflag_CAM_CameraAttributesBeside_5 = "QFpsReady";
        public static string Bitflag_CAM_CameraAttributesBeside_6 = "Unused 6";
        public static string Bitflag_CAM_CameraAttributesBeside_7 = "Unused 7";
        public static string Bitflag_CAM_CameraAttributesBeside_8 = "Unused 8";

        public static string Bitflag_CAM_CharacterTarget_1 = "Leon";
        public static string Bitflag_CAM_CharacterTarget_2 = "LeonAshley";
        public static string Bitflag_CAM_CharacterTarget_3 = "Ashley";
        public static string Bitflag_CAM_CharacterTarget_4 = "Ada";
        public static string Bitflag_CAM_CharacterTarget_5 = "Wesker";
        public static string Bitflag_CAM_CharacterTarget_6 = "Hunk";
        public static string Bitflag_CAM_CharacterTarget_7 = "Klauser";
        public static string Bitflag_CAM_CharacterTarget_8 = "Unused 8";

        public static string Bitflag_CAM_AreaAddress_1 = "Normal";
        public static string Bitflag_CAM_AreaAddress_2 = "High";
        public static string Bitflag_CAM_AreaAddress_3 = "Grenade";
        public static string Bitflag_CAM_AreaAddress_4 = "Unused 4";
        public static string Bitflag_CAM_AreaAddress_5 = "Unused 5";
        public static string Bitflag_CAM_AreaAddress_6 = "Unused 6";
        public static string Bitflag_CAM_AreaAddress_7 = "Unused 7";
        public static string Bitflag_CAM_AreaAddress_8 = "Unused 8";


        public static string Bitflag_Special_ItemObjectFlag_1 = "Ignore Position Auto ETS/Enemy";
        public static string Bitflag_Special_ItemObjectFlag_2 = "Use Trigger Zone";
        public static string Bitflag_Special_ItemObjectFlag_3 = "See Check";
        public static string Bitflag_Special_ItemObjectFlag_4 = "Runtime Only Disappear Timer Set";
        public static string Bitflag_Special_ItemObjectFlag_5 = "Drop Shoot Down And Fall";
        public static string Bitflag_Special_ItemObjectFlag_6 = "Drop Falling";
        public static string Bitflag_Special_ItemObjectFlag_7 = "Hide Set";
        public static string Bitflag_Special_ItemObjectFlag_8 = "Unused 8";

        public static string Bitflag_Special_PositionSetFlag_1 = "Enable Position Set";
        public static string Bitflag_Special_PositionSetFlag_2 = "Unused 2";
        public static string Bitflag_Special_PositionSetFlag_3 = "Unused 3";
        public static string Bitflag_Special_PositionSetFlag_4 = "Unused 4";
        public static string Bitflag_Special_PositionSetFlag_5 = "Unused 5";
        public static string Bitflag_Special_PositionSetFlag_6 = "Unused 6";
        public static string Bitflag_Special_PositionSetFlag_7 = "Unused 7";
        public static string Bitflag_Special_PositionSetFlag_8 = "Unused 8";

        public static string Bitflag_Special_Hit_Type_1 = "Under";
        public static string Bitflag_Special_Hit_Type_2 = "Front";
        public static string Bitflag_Special_Hit_Type_3 = "UnderAngle";
        public static string Bitflag_Special_Hit_Type_4 = "FrontAngle";
        public static string Bitflag_Special_Hit_Type_5 = "Unused 5";
        public static string Bitflag_Special_Hit_Type_6 = "Unused 6";
        public static string Bitflag_Special_Hit_Type_7 = "Unused 7";
        public static string Bitflag_Special_Hit_Type_8 = "Unused 8";

        public static string Bitflag_Special_Trigger_Type_1 = "Auto";
        public static string Bitflag_Special_Trigger_Type_2 = "Manual";
        public static string Bitflag_Special_Trigger_Type_3 = "SemiAuto";
        public static string Bitflag_Special_Trigger_Type_4 = "ActionButton";
        public static string Bitflag_Special_Trigger_Type_5 = "Unused 5";
        public static string Bitflag_Special_Trigger_Type_6 = "Unused 6";
        public static string Bitflag_Special_Trigger_Type_7 = "Unused 7";
        public static string Bitflag_Special_Trigger_Type_8 = "OneTime";

        public static string Bitflag_Special_Target_Type_1 = "Player";
        public static string Bitflag_Special_Target_Type_2 = "Enemy";
        public static string Bitflag_Special_Target_Type_3 = "Object";
        public static string Bitflag_Special_Target_Type_4 = "Ashley";
        public static string Bitflag_Special_Target_Type_5 = "Unused 5";
        public static string Bitflag_Special_Target_Type_6 = "Unused 6";
        public static string Bitflag_Special_Target_Type_7 = "Unused 7";
        public static string Bitflag_Special_Target_Type_8 = "Unused 8";

        public static string Bitflag_Special_Damage_Flags_1 = "DamageDie";
        public static string Bitflag_Special_Damage_Flags_2 = "DamageAngleSet";
        public static string Bitflag_Special_Damage_Flags_3 = "Unused 3";
        public static string Bitflag_Special_Damage_Flags_4 = "Unused 4";
        public static string Bitflag_Special_Damage_Flags_5 = "Unused 5";
        public static string Bitflag_Special_Damage_Flags_6 = "Unused 6";
        public static string Bitflag_Special_Damage_Flags_7 = "Unused 7";
        public static string Bitflag_Special_Damage_Flags_8 = "Unused 8";

        public static string Bitflag_LIT_LightMask_1 = "Player";
        public static string Bitflag_LIT_LightMask_2 = "Enemy";
        public static string Bitflag_LIT_LightMask_3 = "Object";
        public static string Bitflag_LIT_LightMask_4 = "Effect";
        public static string Bitflag_LIT_LightMask_5 = "Ambient";
        public static string Bitflag_LIT_LightMask_6 = "Item";
        public static string Bitflag_LIT_LightMask_7 = "SubCharacter";
        public static string Bitflag_LIT_LightMask_8 = "Thermo";

        public static string Bitflag_LIT_ObjectSettingsAttributes_1 = "Ignore Tuning";
        public static string Bitflag_LIT_ObjectSettingsAttributes_2 = "Electric Light";
        public static string Bitflag_LIT_ObjectSettingsAttributes_3 = "Flashlight";
        public static string Bitflag_LIT_ObjectSettingsAttributes_4 = "Unused 4";
        public static string Bitflag_LIT_ObjectSettingsAttributes_5 = "Unused 5";
        public static string Bitflag_LIT_ObjectSettingsAttributes_6 = "Unused 6";
        public static string Bitflag_LIT_ObjectSettingsAttributes_7 = "Unused 7";
        public static string Bitflag_LIT_ObjectSettingsAttributes_8 = "Unused 8";
        #endregion;

        #region StartTexts

        // nodes names
        public static string Node_ProjectsList = "Projects List";
        public static string Node_RoomList = "Rooms List";

        public static string Node_ESL = "Enemies (ESL)";
        public static string Node_ETS = "EtcModels (ETS)";
        public static string Node_ITA = "Items (ITA)";
        public static string Node_AEV = "Events (AEV)";
        public static string Node_EXTRAS = "Extras";
        public static string Node_DSE = "Door Sound (DSE)";
        public static string Node_EMI = "Interaction Point (EMI)";
        public static string Node_SAR = "Ctrl Light Group (SAR)";
        public static string Node_EAR = "Ctrl Effect Group (EAR)";
        public static string Node_ESE = "Environment Sound (ESE)";
        public static string Node_FSE = "Floor Sound (FSE)";
        public static string Node_LIT_GROUPS = "Light Groups (LIT)";
        public static string Node_LIT_ENTRYS = "Light Entries (LIT)";
        public static string Node_CAM_Table1 = "Cut Info (CAM Table 1)";
        public static string Node_CAM_Table2 = "Area Data (CAM Table 2)";
        public static string Node_CAM_TriggerZonePoints = "TriggerZone Points (CAM)";
        public static string Node_CAM_Table3 = "Camera Data (CAM Table 3)";
        public static string Node_CAM_Camera_Objects = "Camera Objects (CAM)";
        public static string Node_CAM_Sub_Objects = "Sub Objects (CAM)";
        public static string Node_CAM_Table4 = "Lerp Data (CAM Table 4)";
        public static string Node_BLK_Table1 = "Table 1 Connect (BLK)";
        public static string Node_BLK_Table2 = "Table 2 Block Area (BLK)";
        public static string Node_BLK_Table3 = "Table 3 Link (BLK)";
        public static string Node_QuadCustom = "Quad Custom";

        public static string Node_EFF_Table0 = "Table 0 TPL Texture IDs (EFF)";
        public static string Node_EFF_Table1 = "Table 1 Ref Effect 0 (EFF)";
        public static string Node_EFF_Table2 = "Table 2 EAR Links (EFF)";
        public static string Node_EFF_Table3 = "Table 3 Effect Path IDs (EFF)";
        public static string Node_EFF_Table4 = "Table 4 BIN Model IDs (EFF)";
        public static string Node_EFF_Table6 = "Table 6 TextureData (EFF)";
        public static string Node_EFF_Table7_Effect_0 = "Table 7 Effect 0 Group (EFF)";
        public static string Node_EFF_Table8_Effect_1 = "Table 8 Effect 1 Group (EFF)";
        public static string Node_EFF_EffectEntry = "EffectEntry (EFF)";
        public static string Node_EFF_Table9 = "Table 9 Paths Entry (EFF)";

        public static string AddNew_None = "None";
        public static string AddNew_ETS = "Add new EtcModel ETS object";
        public static string AddNew_DSE = "Add new Door Sound DSE object";
        public static string AddNew_FSE = "Add new Floor Sound FSE object";
        public static string AddNew_SAR = "Add new Ctrl Light Group SAR object";
        public static string AddNew_EAR = "Add new Ctrl Effect Group EAR object";
        public static string AddNew_ESE = "Add new Environment Sound ESE object";
        public static string AddNew_EMI = "Add new Interaction Point EMI object";
        public static string AddNew_QuadCustom = "Add new Quad Custom object";
        public static string AddNew_ITA = "Add new Item ITA object";
        public static string AddNew_AEV = "Add new Event AEV object";

        public static string AddNew_LIT_ENTRYS = "Add new Light Entry LIT object";
        public static string AddNew_LIT_GROUPS = "Add new Light Group LIT object";

        public static string AddNew_EFF_Table0 = "Add new Table0 EFF object";
        public static string AddNew_EFF_Table1 = "Add new Table1 EFF object";
        public static string AddNew_EFF_Table2 = "Add new Table2 EFF object";
        public static string AddNew_EFF_Table3 = "Add new Table3 EFF object";
        public static string AddNew_EFF_Table4 = "Add new Table4 EFF object";
        public static string AddNew_EFF_Table6 = "Add new Table6 EFF object";
        public static string AddNew_EFF_Table7 = "Add new Table7 Effect0 EFF object";
        public static string AddNew_EFF_Table8 = "Add new Table8 Effect1 EFF object";
        public static string AddNew_EFF_Table9 = "Add new Table9 EFF object";
        public static string AddNew_EFF_EffectEntry7 = "Add new EffectEntry EFF object (To Table7 Effect0)";
        public static string AddNew_EFF_EffectEntry8 = "Add new EffectEntry EFF object (To Table8 Effect1)";

        public static string AddNew_BLK_Table1 = "Add new Table1 (Connect) BLK object";
        public static string AddNew_BLK_Table2 = "Add new Table2 (Block Area) BLK object";
        public static string AddNew_BLK_Table3 = "Add new Table3 (Link) BLK object";


        public static string AddNew_CAM_Table1 = "Add new Table1 (Cut Info) CAM entry";
        public static string AddNew_CAM_Table2 = "Add new Table2 (Area Data) CAM entry";
        public static string AddNew_CAM_Table3 = "Add new Table3 (Camera Data) CAM entry";
        public static string AddNew_CAM_Table4 = "Add new Table4 (Lerp Data) CAM entry";
        public static string AddNew_CAM_TriggerZonePoint = "Add new Trigger Zone Point CAM entry";
        public static string AddNew_CAM_Camera_Object = "Add new Camera Object CAM entry";
        public static string AddNew_CAM_Sub_Object_Pos = "Add new SubObj (CamPos) CAM entry";
        public static string AddNew_CAM_Sub_Object_Target = "Add new SubObj (Target) CAM entry";
        public static string AddNew_CAM_Sub_Object_Roll = "Add new SubObj (Roll) CAM entry";
        public static string AddNew_CAM_Sub_Object_Fov = "Add new SubObj (Fov) CAM entry";
        public static string AddNew_CAM_Sub_Object_Frame = "Add new SubObj (Frame) CAM entry";


        //-------------------------

        public static string Text_No_object_selected = "No object selected.";
        public static string Text_No_node_selected = "No node selected.";
        public static string Text_No_project_selected = "No project selected.";

        public static string Text_InfosPanel_Project_Name = "Project Name:";
        public static string Text_InfosPanel_Project_Type = "Project Type:";
        public static string Text_InfosPanel_Directories = "Directories:";

        public static string Text_ViewportToolstrip_No_selection = "No selection.";
        public static string Text_ViewportToolstrip_Camera_Mode = "Camera Mode";
        public static string Text_ViewportToolstrip_Speed = "Speed";
        public static string Text_ViewportToolstrip_CAMERA_MENU = "[CAMERA MENU]";


        public static string ConsoleLog_Clear = "Clear Console";
        public static string ConsoleLog_ErrorTitle = "Error:";
        public static string ConsoleLog_ExceptionTitle = "Exception:";
        public static string ConsoleLog_File16MB = "Warning: Files bigger than 16Mb cannot be opened!";
        public static string ConsoleLog_File0MB = "Warning: Files without content cannot be opened!";
        public static string ConsoleLog_16Bytes = "Warning: Files smaller than 16 bytes cannot be opened!";
        public static string ConsoleLog_File4Bytes = "Warning: Files smaller than 4 bytes cannot be opened!";

        public static string ConsoleLog_Opening_EXT = "INFO: Opening {EXT} file:";
        public static string ConsoleLog_Opening_EXT_Sucess = "INFO: The {EXT} file opened successfully.";
        public static string ConsoleLog_Opening_EXT_Error = "ERROR: The {EXT} file could not be opened; an error occurred during the opening process.";
        public static string ConsoleLog_Opening_EXT_Not_Exist = "ERROR: The {EXT} file does not exist.";

        public static string ConsoleLog_Opening_Project = "INFO: Opening project file:";
        public static string ConsoleLog_Opening_Project_Sucess = "INFO: The project file opened successfully.";
        public static string ConsoleLog_Opening_Project_Error = "ERROR: The project file could not be opened; an error occurred during the opening process.";
        public static string ConsoleLog_Opening_Project_Not_Exist = "ERROR: The project file does not exist.";

        public static string ConsoleLog_Saving_EXT = "INFO: Saving {EXT} file:";
        public static string ConsoleLog_Saving_EXT_Sucess = "INFO: The {EXT} file saved successfully.";
        public static string ConsoleLog_Saving_EXT_Error = "ERROR: The {EXT} file could not be saved; an error occurred during the saving process.";
        public static string ConsoleLog_Saving_EXT_Warning = "WARNING: Opening Save File Dialog For {EXT} file.";

        public static string ConsoleLog_SaveAllFiles_Start = "INFO: Started saving all files from:";
        public static string ConsoleLog_SaveAllFiles_End = "INFO: Ended saving all files from:";

        public static string Closing_Popup_Text = "Any unsaved changes will be lost.\r\nWould you really like to close the program?";
        public static string Closing_Popup_Yes = "Yes";
        public static string Closing_Popup_Cancel = "Cancel";

        public static string DeleteObj_Popup_Text = "Selected objects will be deleted = are you sure?\r\nThe action cannot be undone!";
        public static string DeleteObj_Popup_OK = "OK";
        public static string DeleteObj_Popup_Cancel = "Cancel";

        // SelectRoom
        public static string NoneRoom = "None";
        public static string EmptyRoom = "Empty Room";
        public static string SelectRoom_Popup_Info = "After click \"LOAD\" = wait for the room to be loaded.";
        public static string SelectRoom_Popup_SelectAList = "Select a List:";
        public static string SelectRoom_Popup_SelectARoom = "Select a Room:";
        public static string SelectRoom_Popup_Load = "LOAD";
        public static string SelectRoom_Popup_Cancel = "CANCEL";
        public static string SelectRoom_ConsoleLog_SuccessfullyLoadedRoom = "Successfully Loaded Room";
        public static string SelectRoom_ConsoleLog_ErrorLoadingRoom = "Error Loading Room";

        // enemy groups
        public static string EnemyExtraSegmentSegund = "{Segund Segment}";
        public static string EnemyExtraSegmentThird = "{Third Segment}";
        public static string EnemyExtraSegmentNoSound = "[No Sound]";

        // cameraMove
        public static string CameraMode_Fly = "Fly";
        public static string CameraMode_Orbit = "Orbit";
        public static string CameraMode_Top = "Top";
        public static string CameraMode_Bottom = "Bottom";
        public static string CameraMode_Left = "Left";
        public static string CameraMode_Right = "Right";
        public static string CameraMode_Front = "Front";
        public static string CameraMode_Back = "Back";

        // objectMove
        public static string MoveControl_Text_Speed = "Speed:";
        public static string MoveControl_Button_DropToGround = "Drop to ground";
        public static string MoveControl_CheckBox_ObjKeepOnGround = "Obj keep on ground";
        public static string MoveControl_CheckBox_TriggerZoneKeepOnGround = "TriggerZone keep on ground";
        public static string MoveControl_CheckBox_LockMoveSquareHorizontal = "Lock move square horizontal";
        public static string MoveControl_CheckBox_LockMoveSquareVertical = "Lock move square vertical";
        public static string MoveControl_CheckBox_MoveRelativeCam = "Move relative to camera";

        //SearchPopup
        public static string SearchPopup_Filter_Mode = "Filter Mode";
        public static string SearchPopup_SELECT_THIS = "SELECT THIS";
        public static string SearchPopup_CANCEL = "CANCEL";

        //MessageDonePopup
        public static string MessageDonePopup_CLOSE = "CLOSE";

        //AddNewObjForm
        public static string AddNewObj_Popup_Cancel = "CANCEL";
        public static string AddNewObj_Popup_OK = "OK";
        public static string AddNewObj_Popup_AmountInfo = "<- Amount to be added";
        public static string AddNewObj_Popup_TypeInfo = "Select the type of object to be added:";

        // sub menu camera
        public static string CameraMenu_Text_CameraSpeed = "Camera Speed:";
        public static string CameraMenu_Text_MouseSensitivity = "Mouse Sensitivity:";
        public static string CameraMenu_Text_FOV = "FOV: (Default 60)";
        public static string CameraMenu_Text_CameraMode = "Camera Mode:";
        public static string CameraMenu_Text_CameraPosition = "Camera Position:";
        public static string CameraMenu_Text_CameraYawPitch = "Camera Yaw/Pitch in Degrees:";
        public static string CameraMenu_Text_ResetCamera = "Reset Camera";
        public static string CameraMenu_Text_Grid = "Grid";

        //popup repacking
        public static string Repacking_popup_Button_Done = "Done";
        public static string Repacking_popup_Button_Wait = "Wait until the repack is complete.";
        public static string Repacking_popup_Text_Preparing_to_repack_the_project = "Preparing to repack the project:";
        public static string Repacking_popup_Text_Projects_of_the_type_NewEmptyProject_cannot_be_repacked = "Projects of the type \"New Empty Project\" cannot be repacked.";
        public static string Repacking_popup_Text_The_program_does_not_exist = "The program {PROGRAM} does not exist.";
        public static string Repacking_popup_Text_Without_this_program = "Without this program, it's not possible to repack this project. The repack for this project has been cancelled:";
        public static string Repacking_popup_Text_Repack_completed_successfully = "Repack completed successfully; Project name:";
        public static string Repacking_popup_Text_Wine_file_does_not_exist = "The Wine file does not exist; The repack was not performed; WineExecutable:";
        public static string Repacking_popup_Text_WinePrefix_directory_does_not_exist = "The WinePrefix directory does not exist; The repack was not performed; WinePrefix:";
        public static string Repacking_popup_Text_WinePrefix_directory_not_valid_Wine_directory = "The WinePrefix directory is not a valid Wine directory; The repack was not performed; WinePrefix:";
        public static string Repacking_popup_Text_Error_while_running = "Error while running:";
        public static string Repacking_popup_Text_Error_retrieving_the_file_for_the_EFF_repack = "Error retrieving the file for the EFF repack:";

        // popup options
        public static string Options_Popup_Text_WarningLoadModels = "Warning: Files stored on the HD (hard drive) may take much longer to load. Please wait until the options popup closes.";
        public static string Options_Popup_Tab_Rooms_Directory = "Rooms Directory";
        public static string Options_Popup_Tab_Models_Directory = "Models Directory";
        public static string Options_Popup_Tab_Lists = "Lists";
        public static string Options_Popup_Tab_ExternalTools = "External Tools";
        public static string Options_Popup_Tab_Controls = "Controls";
        public static string Options_Popup_Tab_Other = "Other";
        public static string Options_Popup_Text_Force_Reload = "Force Reload Models And Json Files.";
        public static string Options_Popup_Button_OK = "OK";
        public static string Options_Popup_Button_CANCEL = "CANCEL";
        public static string Options_Popup_Text_WinePrefix = "WinePrefix: [Only in Linux]";
        public static string Options_Popup_Text_WineExecutable = "Wine Executable Command: [Only in Linux]";
        public static string Options_Popup_Text_ChooseDirectory = "Choose a directory for";
        public static string Options_Popup_openFileDialogEXE = "Choose a EXE for";
        public static string Options_Popup_Text_Controls = "Controls:";
        public static string Options_Popup_Text_InvertMouse = "Invert mouse input in Viewport";
        public static string Options_Popup_Text_HideCursor = "Hide cursor on camera move";
        public static string Options_Popup_Text_WASD_remap = "WASD remap:";
        public static string Options_Popup_Text_Forward = "Forward (W)";
        public static string Options_Popup_Text_Backwards = "Backwards (S)";
        public static string Options_Popup_Text_Left = "Left (A)";
        public static string Options_Popup_Text_Right = "Right (D)";
        public static string Options_Popup_Text_Up = "Up (Space)";
        public static string Options_Popup_Text_Down = "Down (LeftShift)";
        public static string Options_Popup_Text_Reset_WASD_remap = "Reset WASD remap";
        public static string Options_Popup_Text_GeneralSettings = "General Settings:";
        public static string Options_Popup_Text_Colors = "Colors:";
        public static string Options_Popup_ColorEdit_SkyboxColor = "Skybox Color";
        public static string Options_Popup_Button_SetColorBlue = "Set Color Blue";
        public static string Options_Popup_Button_SetColorGrey = "Set Color Grey";
        public static string Options_Popup_Button_SetColorBlack = "Set Color Black";
        public static string Options_Popup_Button_SetColorTransparent = "Set Color Transparent";
        public static string Options_Popup_Text_AllSettingsAboveRequireEditorRestart = "All settings above require Editor Restart!";
        public static string Options_Popup_Text_Theme = "Theme:";
        public static string Options_Popup_Checkbox_UseWhiteTheme = "Use White Theme";
        public static string Options_Popup_Text_Language = "Language:";
        public static string Options_Popup_Text_DefaultLang = "Use Default Lang";
        public static string Options_Popup_Text_Font = "Font:";
        public static string Options_Popup_Text_DefaultFont = "Use Default Font";
        public static string Options_Popup_Text_FontSize = "Font Size:";
        public static string Options_Popup_Text_ResetFontSize = "Reset Font Size";
        public static string Options_Popup_Text_MaxFPS = "Max FPS Limit: (0 is unlimited)";

        //SetInAnyOffsetEditorPopup
        public static string SetInAnyOffsetEditorPopup_Text_SelectEndianType = "Select Endian Type:";
        public static string SetInAnyOffsetEditorPopup_Text_SelectValueType = "Select Value Type:";
        public static string SetInAnyOffsetEditorPopup_Text_ByteArrayLength = "Length:";
        public static string SetInAnyOffsetEditorPopup_Text_OffsetDisplayMode = "Offset Display Mode:";
        public static string SetInAnyOffsetEditorPopup_Text_ValueToSet = "Value To Set:";
        public static string SetInAnyOffsetEditorPopup_Text_StartOffsetToSet = "Start Offset To Set:";
        public static string SetInAnyOffsetEditorPopup_Text_Progressively_add = "Progressively add";
        public static string SetInAnyOffsetEditorPopup_Text_Current_value_plus_value_to_add = "Current value plus value to add";
        public static string SetInAnyOffsetEditorPopup_Text_Value_to_be_added = "Value to be added:";
        public static string SetInAnyOffsetEditorPopup_Text_SetValue = "Set Value";
        public static string SetInAnyOffsetEditorPopup_Text_Close = "Close";
        public static string SetInAnyOffsetEditorPopup_TextEntries_changed = "Entries changed.";

        //MultiSelectEditorPopup
        public static string MultiSelectEditorPopup_Text_Choose_the_property_to_be_edited = "Choose the property to be edited:";
        public static string MultiSelectEditorPopup_Text_Property_description = "Property description:";
        public static string MultiSelectEditorPopup_Text_Hexadecimal_editor_mode = "Hexadecimal editor mode:";
        public static string MultiSelectEditorPopup_Text_Decimal_editor_mode = "Decimal editor mode:";
        public static string MultiSelectEditorPopup_Text_Progressively_add = "Progressively add";
        public static string MultiSelectEditorPopup_Text_Current_value_plus_value_to_add = "Current value plus value to add";
        public static string MultiSelectEditorPopup_Text_Value_to_be_added = "Value to be added:";
        public static string MultiSelectEditorPopup_Text_SetValue = "Set Value";
        public static string MultiSelectEditorPopup_Text_Close = "Close";
        public static string MultiSelectEditorPopup_TextEntries_changed = "Entries changed.";

        // outros

        public static string SelectedNodesText = "Selected Nodes:";
        public static string SelectedNodesCount = "Selected Nodes Count:";

        public static string CAM_Table1and2_Warning = "Warning: The Table 1 and Table 2 must have the same number of entries.";
        public static string FilesHeaderPanel_WarningText = "This feature is not implemented in this version of the program;\nit will be implemented in a future update.";

        #endregion

        #region Property Texts

        public static string Prop_AdvancedOptions_Category = "Advanced Options";
        public static string Prop_AdvancedOptionsToMultiSelectedNodes = "Advanced Options To Multi Selected Nodes:";
        public static string Prop_Button_Text_MoveCameraToSelectedObj = "Move Camera To Selected Object";
        public static string Prop_Button_Text_OpenMultiSelectEditor = "Open Multi Select Editor";
        public static string Prop_Button_Text_OpenSetInAnyOffsetEditor = "Open Set In Any Offset Editor";

        public static string Prop_FloatType_Category = "Float Type";
        public static string Prop_FloatType_DisplayName = "Float Type";
        public static string Prop_FloatType_Description = "Changes the display mode of float type fields.";

        public static string Prop_InternalLineID_Category = "Internal Line ID";
        public static string Prop_InternalLineID_DisplayName = "Internal Line ID";
        public static string Prop_InternalLineID_Description = "It is the internal ID of the selected line (Does not correspond to the file save order).";

        public static string Prop_InID_With_OrderID_Category = "Internal Line ID And Entry Order ID";
        public static string Prop_IndexOrderID_DisplayName = "Entry Order ID";
        public static string Prop_IndexOrderID_Description = "Indicates the line's position in the file.";

        public static string Prop_EffTable9_GroupID_Category = "Group Order ID";
        public static string Prop_EffTable9_GroupID_DisplayName = "Group Order ID [Dec] (Ushort)";
        public static string Prop_EffTable9_GroupID_Description = "It represents which group this object belongs to.";

        public static string Prop_Eff_Order_Category = "Order Category";
        public static string Prop_Eff_GroupOrderID_DisplayName = "Group Order ID";
        public static string Prop_Eff_GroupOrderID_Description = "It represents which group this object belongs to.";
        public static string Prop_Eff_EntryCount_DisplayName = "Entry Count";
        public static string Prop_Eff_EntryCount_Description = "Number of entries in this group.";

        public static string Prop_Eff_EditableGroupOrderID_DisplayName = "Group Order ID [Dec] (Ushort)";
        public static string Prop_Eff_EditableGroupOrderID_Description = "It represents which group this object belongs to.";
        public static string Prop_Eff_EditableTableID_DisplayName = "Table ID [Dec] (Byte)";
        public static string Prop_Eff_EditableTableID_Description = "It represents which Table this object belongs to.";

        public static string Prop_LIT_Order_Category = "Order Category";
        public static string Prop_LIT_EditableGroupOrderID_DisplayName = "Group Order ID [Dec] (Ushort)";
        public static string Prop_LIT_EditableGroupOrderID_Description = "It represents which group this object belongs to.";

        public static string Prop_QuadCustom_ObjectName_Category = "Object Name";
        public static string Prop_QuadCustom_ObjectName_DisplayName = "Object Name (String)";
        public static string Prop_QuadCustom_ObjectName_Description = "Here, you can give your object a name.";


        public static string Prop_Enemy_Order_Category = "Order";
        public static string Prop_Enemy_OrderID_DisplayName = "Order ID";
        public static string Prop_Enemy_OrderID_Description = "Unique identifier (index) for enemy, stores line position within the file.";

        public static string Prop_LineArray_Category = "All bytes of the line";
        public static string Prop_LineArray_DisplayName = "Line Array";
        public static string Prop_LineArray_Description = "Warning: Be careful when editing, as it may shift the byte positions.";

        public static string Prop_Category_TriggerZone = "Trigger Zone";
        public static string Prop_Category_SpecialType = "Special Type";
        public static string Prop_Category_SpecialGeneral = "Special General";
        public static string Prop_Category_SnakeInBoxAddon = "Snake In Box Addon";

        public static string Prop_Category_Enemy = "Enemy";
        public static string Prop_Category_ETCM_Indexs = "ETCModel";
        public static string Prop_Category_ETCM_Position = "Position [XYZ]";
        public static string Prop_Category_ETCM_Angle = "Angle [XYZ]";
        public static string Prop_Category_ETCM_Unused_Scale = "Unused Scale [XYZ]";
        public static string Prop_Category_ETCM_Unused_Values = "Unused Values";
        public static string Prop_Category_UNK_VALUES = "Unknown Values";
        public static string Prop_Category_PADDING = "Paddding Fields";
     

        public static string Prop_Category_QuadCustomColor = "Color";
        public static string Prop_Category_QuadCustomPosition = "Point Position";
        public static string Prop_Category_QuadCustomPosition1div100 = "Point Position 1/100";
        public static string Prop_Category_QuadCustomAngle = "Point Angle";
        public static string Prop_Category_QuadCustomScale = "Point Scale";
        public static string Prop_Category_QuadCustomInfo = "Point Info";
        public static string Prop_Category_QuadCustom_PartOfBytes = "Part of the bytes of the line";
        public static string Prop_Category_QuadCustom_TriggerZoneArray = "TriggerZone Array";
        public static string Prop_Category_QuadCustom_PositionArray = "Position Array";
        public static string Prop_Category_QuadCustom_AngleArray = "Angle Array";
        public static string Prop_Category_QuadCustom_ScaleArray = "Scale Array";


        public static string Prop_LIT_Entry_Light_Metadata = "Light Metadata";
        public static string Prop_LIT_Entry_Light_Definition = "Light Definition";
        public static string Prop_LIT_Entry_Object_Settings = "Object Settings";
        public static string Prop_LIT_Entry_Light_Parameter = "Light Parameter";
        public static string Prop_LIT_Entry_Light_Attribute = "Light Attribute";

        public static string Prop_Category_ReferenceTables = "Reference Tables";
        public static string Prop_Category_ReferencesForTable3 = "References For Table 3";
        public static string Prop_Category_CAM_SubPart_OnfsetID = "OnfsetID";
        public static string Prop_Category_CAM_Obj_OnfsetsIDs = "Onfsets IDs";
        public static string Prop_Category_ReferenceForTable3 = "Reference For Table 3";

        #endregion
    }
}