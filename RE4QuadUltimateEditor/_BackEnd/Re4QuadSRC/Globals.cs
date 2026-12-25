using GuiControl.Utility;
using ImGuiNET;
using Re4QuadSRC.Enums;
using Re4QuadUtils;

namespace Re4QuadSRC
{
    /// <summary>
    /// Representa todos os status (configurações/opções) do programa;
    /// </summary>
    public static class Globals
    {

        #region Configs

        // diretorios
        // diretorios Rooms
        public static string Directory_2007RE4 = string.Empty;
        public static string Directory_PS2RE4 = string.Empty;
        public static string Directory_UHDRE4 = string.Empty;
        public static string Directory_PS4NSRE4 = string.Empty;
        public static string Directory_X360RE4 = string.Empty;
        public static string Directory_PS3RE4 = string.Empty;
        public static string Directory_GCWIIRE4 = string.Empty;

        // diretorios Models
        public static string Directory_XFILE = string.Empty;
        public static string Directory_EnemiesModels = string.Empty;
        public static string Directory_EnemiesImagePack = string.Empty;
        public static string Directory_EtcModels = string.Empty;
        public static string Directory_EtcModelsImagePack = string.Empty;
        public static string Directory_ItemsModels = string.Empty;
        public static string Directory_ItemsImagePack = string.Empty;
        public static string Directory_Custom1 = string.Empty;
        public static string Directory_Custom2 = string.Empty;
        public static string Directory_Custom3 = string.Empty;

        //listagens json
        public static string JsonFile_ItemsList = Consts.DefaultItemsListFileName;
        public static string JsonFile_EtcModelsList = Consts.DefaultEtcModelsListFileName;
        public static string JsonFile_EnemiesList = Consts.DefaultEnemiesListFileName;
        public static string JsonFile_QuadCustomList = Consts.DefaultQuadCustomModelsListFileName;

        // a cor do ceu
        public static OtkColor4 SkyColor = new OtkColor4(0x94, 0xD2, 0xFF, 0xFF);

        // max fps limit
        public static ushort MaxFPS = 60; 

        // theme
        public static bool UseWhiteTheme = false;

        // camera options
        public static bool InvertMouseInputInViewport = false;
        public static bool HideCursorOnCameraMove = false;

        // lang
        public static bool LoadLangTranslation = false;
        public static string LangJsonFile = string.Empty;

        // font
        public static bool LoadCustomFont = false;
        public static string FontJsonFile = string.Empty;
        public static int FontSize = UtilityFont.DefaultFontSize;

        //exe
        public static string WineExecutable = string.Empty;
        public static string WinePrefix = string.Empty;
        public static string JADERLINK_DATUDAS_TOOL = string.Empty;
        public static string RE4_DASYZ2_TOOL = string.Empty;
        public static string RE4_VR_OG_NEWDAS_TOOL = string.Empty;
        public static string RE4_GCWII_EFF_SPLIT = string.Empty;
        public static string RE4_PS3X360_EFF_SPLIT = string.Empty;
        public static string RE4_2007PS2_EFF_SPLIT = string.Empty;
        public static string RE4_UHD_EFF_SPLIT = string.Empty;
        public static string RE4_PS4NS_EFF_SPLIT = string.Empty;

        //move WASD
        public static ImGuiKey MoveForward = ImGuiKey.W;
        public static ImGuiKey MoveBackwards = ImGuiKey.S;
        public static ImGuiKey MoveLeft = ImGuiKey.A;
        public static ImGuiKey MoveRight = ImGuiKey.D;
        public static ImGuiKey MoveUp = ImGuiKey.Space;
        public static ImGuiKey MoveDown = ImGuiKey.LeftShift;

        // backup da class config
        public static Re4QuadJSON.Configs BackupConfigs = null;

        #endregion

        #region Colors

        public static SysVector4 NodeColorESL = NumericsExtensions.ColorToSysVector4(new OtkColor4(192, 0, 0, 255));
        public static SysVector4 NodeColorETS = NumericsExtensions.ColorToSysVector4(new OtkColor4(143, 0, 0, 255));
        public static SysVector4 NodeColorITA = NumericsExtensions.ColorToSysVector4(new OtkColor4(0, 0, 236, 255));
        public static SysVector4 NodeColorAEV = NumericsExtensions.ColorToSysVector4(new OtkColor4(0, 192, 0, 255));
        public static SysVector4 NodeColorEXTRAS = NumericsExtensions.ColorToSysVector4(new OtkColor4(0x62, 0x76, 0x7E, 0xFF));
        public static SysVector4 NodeColorDSE = NumericsExtensions.ColorToSysVector4(new OtkColor4(192, 192, 0, 255));
        public static SysVector4 NodeColorEMI = NumericsExtensions.ColorToSysVector4(OtkColor4.Goldenrod);
        public static SysVector4 NodeColorSAR = NumericsExtensions.ColorToSysVector4(new OtkColor4(0, 192, 192, 255)); 
        public static SysVector4 NodeColorEAR = NumericsExtensions.ColorToSysVector4(OtkColor4.DodgerBlue);
        public static SysVector4 NodeColorESE = NumericsExtensions.ColorToSysVector4(OtkColor4.Violet);
        public static SysVector4 NodeColorFSE = NumericsExtensions.ColorToSysVector4(new OtkColor4(161, 192, 192, 255));
        public static SysVector4 NodeColorLIT_GROUPS = NumericsExtensions.ColorToSysVector4(OtkColor4.DarkSlateGray);
        public static SysVector4 NodeColorLIT_ENTRYS = NumericsExtensions.ColorToSysVector4(OtkColor4.DarkSlateGray);
        public static SysVector4 NodeColorQuadCustom = NumericsExtensions.ColorToSysVector4(OtkColor4.DimGray);

        public static SysVector4 NodeColorCAM_Table1 = NumericsExtensions.ColorToSysVector4(OtkColor4.DarkSlateGray);
        public static SysVector4 NodeColorCAM_Table2 = NumericsExtensions.ColorToSysVector4(OtkColor4.MediumOrchid);
        public static SysVector4 NodeColorCAM_Table3 = NumericsExtensions.ColorToSysVector4(OtkColor4.LightSalmon);
        public static SysVector4 NodeColorCAM_Table4 = NumericsExtensions.ColorToSysVector4(OtkColor4.DarkSlateGray);

        public static SysVector4 NodeColorBLK = NumericsExtensions.ColorToSysVector4(OtkColor4.Tan);

        public static SysVector4 NodeColorEFF_Table0 = NumericsExtensions.ColorToSysVector4(OtkColor4.DarkSlateGray);
        public static SysVector4 NodeColorEFF_Table1 = NumericsExtensions.ColorToSysVector4(OtkColor4.DarkSlateGray);
        public static SysVector4 NodeColorEFF_Table2 = NumericsExtensions.ColorToSysVector4(OtkColor4.DarkSlateGray);
        public static SysVector4 NodeColorEFF_Table3 = NumericsExtensions.ColorToSysVector4(OtkColor4.DarkSlateGray);
        public static SysVector4 NodeColorEFF_Table4 = NumericsExtensions.ColorToSysVector4(OtkColor4.DarkSlateGray);
        public static SysVector4 NodeColorEFF_Table6 = NumericsExtensions.ColorToSysVector4(OtkColor4.DarkSlateGray);
        public static SysVector4 NodeColorEFF_Table7_Effect_0 = NumericsExtensions.ColorToSysVector4(OtkColor4.Teal);
        public static SysVector4 NodeColorEFF_Table8_Effect_1 = NumericsExtensions.ColorToSysVector4(OtkColor4.SeaGreen);
        public static SysVector4 NodeColorEFF_EffectEntry = NumericsExtensions.ColorToSysVector4(OtkColor4.DarkSlateGray);
        public static SysVector4 NodeColorEFF_Table9 = NumericsExtensions.ColorToSysVector4(OtkColor4.DarkViolet);

        // color GL
        // cores
        public static OtkVector4 GL_ColorESL = NumericsExtensions.ColorToOtkVector4(OtkColor4.Red);
        public static OtkVector4 GL_ColorETS = NumericsExtensions.ColorToOtkVector4(OtkColor4.Maroon);
        public static OtkVector4 GL_ColorITA = NumericsExtensions.ColorToOtkVector4(OtkColor4.Blue);
        public static OtkVector4 GL_ColorAEV = NumericsExtensions.ColorToOtkVector4(OtkColor4.Lime);
        public static OtkVector4 GL_ColorEXTRAS = NumericsExtensions.ColorToOtkVector4(OtkColor4.SlateGray);
        public static OtkVector4 GL_ColorSelected = NumericsExtensions.ColorToOtkVector4(OtkColor4.Yellow);
        public static OtkVector4 GL_ColorSelectedAlt = NumericsExtensions.ColorToOtkVector4(OtkColor4.Pink);
        public static OtkVector4 GL_ColorSelectedAlt2 = NumericsExtensions.ColorToOtkVector4(OtkColor4.PaleGoldenrod);
        public static OtkVector4 GL_ColorItemTriggerZone = NumericsExtensions.ColorToOtkVector4(OtkColor4.Fuchsia);
        public static OtkVector4 GL_ColorItemTriggerZoneSelected = NumericsExtensions.ColorToOtkVector4(OtkColor4.Pink);
        public static OtkVector4 GL_ColorItemTrigggerRadius = NumericsExtensions.ColorToOtkVector4(OtkColor4.DeepPink);
        public static OtkVector4 GL_ColorItemTrigggerRadiusSelected = NumericsExtensions.ColorToOtkVector4(OtkColor4.Plum);
        public static OtkVector4 GL_ColorGrid = NumericsExtensions.ColorToOtkVector4(OtkColor4.DarkGray);

        public static OtkVector4 GL_ColorFSE = NumericsExtensions.ColorToOtkVector4(OtkColor4.LightCyan);
        public static OtkVector4 GL_ColorEAR = NumericsExtensions.ColorToOtkVector4(OtkColor4.DodgerBlue);
        public static OtkVector4 GL_ColorSAR = NumericsExtensions.ColorToOtkVector4(OtkColor4.Cyan);
        public static OtkVector4 GL_ColorEMI = NumericsExtensions.ColorToOtkVector4(OtkColor4.Goldenrod);
        public static OtkVector4 GL_ColorESE = NumericsExtensions.ColorToOtkVector4(OtkColor4.Violet);
        public static OtkVector4 GL_ColorLIT = NumericsExtensions.ColorToOtkVector4(OtkColor4.DarkSlateGray);
        public static OtkVector4 GL_ColorLIT_AltObj = NumericsExtensions.ColorToOtkVector4(OtkColor4.FloralWhite);
        public static OtkVector4 GL_ColorQuadCustom = NumericsExtensions.ColorToOtkVector4(OtkColor4.DimGray);
        public static OtkVector4 GL_ColorEFF_EffectEntry = NumericsExtensions.ColorToOtkVector4(OtkColor4.DarkSlateGray);
        public static OtkVector4 GL_ColorEFF_Table7 = NumericsExtensions.ColorToOtkVector4(OtkColor4.Teal);
        public static OtkVector4 GL_ColorEFF_Table8 = NumericsExtensions.ColorToOtkVector4(OtkColor4.SeaGreen);
        public static OtkVector4 GL_ColorEFF_Table9 = NumericsExtensions.ColorToOtkVector4(OtkColor4.DarkViolet);

        public static OtkVector4 GL_ColorCAM_TriggerZone = NumericsExtensions.ColorToOtkVector4(OtkColor4.MediumOrchid);
        public static OtkVector4 GL_ColorCAM_PyramidBase = NumericsExtensions.ColorToOtkVector4(OtkColor4.LightSalmon);
        public static OtkVector4 GL_ColorCAM_PyramidTop = NumericsExtensions.ColorToOtkVector4(OtkColor4.YellowGreen);
        public static OtkVector4 GL_ColorCAM_PosBox = NumericsExtensions.ColorToOtkVector4(OtkColor4.Tomato);
        public static OtkVector4 GL_ColorCAM_TargetBox = NumericsExtensions.ColorToOtkVector4(OtkColor4.BurlyWood);
        public static OtkVector4 GL_ColorCAM_Line = NumericsExtensions.ColorToOtkVector4(OtkColor4.Snow);


        public static OtkVector4 GL_ColorBLK = NumericsExtensions.ColorToOtkVector4(OtkColor4.Linen);

        public static OtkVector4 GL_ColorCAM_Point = NumericsExtensions.ColorToOtkVector4(OtkColor4.LimeGreen);
        public static OtkVector4 GL_ColorCAM_Point2 = NumericsExtensions.ColorToOtkVector4(OtkColor4.Lime);
        public static OtkVector4 GL_Color_Point_Selected = NumericsExtensions.ColorToOtkVector4(OtkColor4.Yellow);
        public static OtkVector4 GL_Color_Point_Selected2 = NumericsExtensions.ColorToOtkVector4(OtkColor4.LightYellow);

        public static OtkVector4 GL_Color_Point_Any = NumericsExtensions.ColorToOtkVector4(OtkColor4.DimGray);
        public static OtkVector4 GL_Color_Point_Any2 = NumericsExtensions.ColorToOtkVector4(OtkColor4.LightGray);

        public static OtkVector4 GL_Color_Wall_Selected = NumericsExtensions.ColorToOtkVector4(OtkColor4.Gold);
        public static OtkVector4 GL_ColorCAM_Wall_Selected = NumericsExtensions.ColorToOtkVector4(OtkColor4.Pink);

        // more Colors
        public static OtkVector4 GL_MoreColor_T00_GeneralPurpose = NumericsExtensions.ColorToOtkVector4(OtkColor4.Green);
        public static OtkVector4 GL_MoreColor_T01_DoorWarp = NumericsExtensions.ColorToOtkVector4(OtkColor4.DarkOrange);
        public static OtkVector4 GL_MoreColor_T02_CutSceneEvents = NumericsExtensions.ColorToOtkVector4(OtkColor4.Olive);
        public static OtkVector4 GL_MoreColor_T04_GroupedEnemyTrigger = NumericsExtensions.ColorToOtkVector4(OtkColor4.Sienna);
        public static OtkVector4 GL_MoreColor_T05_Message = NumericsExtensions.ColorToOtkVector4(OtkColor4.MediumPurple);
        public static OtkVector4 GL_MoreColor_T08_TypeWriter = NumericsExtensions.ColorToOtkVector4(OtkColor4.Indigo);
        public static OtkVector4 GL_MoreColor_T0A_DamagesThePlayer = NumericsExtensions.ColorToOtkVector4(OtkColor4.LightSteelBlue);
        public static OtkVector4 GL_MoreColor_T0B_FalseCollision = NumericsExtensions.ColorToOtkVector4(OtkColor4.Crimson);
        public static OtkVector4 GL_MoreColor_T0D_FieldInfo = NumericsExtensions.ColorToOtkVector4(OtkColor4.DarkSeaGreen);
        public static OtkVector4 GL_MoreColor_T0E_Crouch = NumericsExtensions.ColorToOtkVector4(OtkColor4.BlanchedAlmond);
        public static OtkVector4 GL_MoreColor_T10_FixedLadderClimbUp = NumericsExtensions.ColorToOtkVector4(OtkColor4.SteelBlue);
        public static OtkVector4 GL_MoreColor_T11_ItemDependentEvents = NumericsExtensions.ColorToOtkVector4(OtkColor4.DarkViolet);
        public static OtkVector4 GL_MoreColor_T12_AshleyHideCommand = NumericsExtensions.ColorToOtkVector4(OtkColor4.Lavender);
        public static OtkVector4 GL_MoreColor_T13_LocalTeleportation = NumericsExtensions.ColorToOtkVector4(OtkColor4.DarkSalmon);
        public static OtkVector4 GL_MoreColor_T14_UsedForElevators = NumericsExtensions.ColorToOtkVector4(OtkColor4.YellowGreen);
        public static OtkVector4 GL_MoreColor_T15_AdaGrappleGun = NumericsExtensions.ColorToOtkVector4(OtkColor4.Navy);

        #endregion

        #region Menu options

        //insert mode options
        public static bool InsertInWidgetHexNum = true;
        public static bool InsertInWidgetTextDec = false;

        // se pode renderizar o modelo 3d da room
        public static bool RenderRoom = true;

        public static bool RenderEnemyESL = true;
        public static bool RenderEtcmodelETS = true;
        public static bool RenderItemsITA = true;
        public static bool RenderEventsAEV = true;
        public static bool RenderFileFSE = true;
        public static bool RenderFileSAR = true;
        public static bool RenderFileEAR = true;
        public static bool RenderFileEMI = true;
        public static bool RenderFileESE = true;
        public static bool RenderFileQuadCustom = true;
        public static bool RenderFileLIT = true;
        public static bool RenderFileEFFBLOB = true;
        public static bool RenderFileCAM = true;
        public static bool RenderFileBLK = true;

        //enemy renders
        public static bool RenderDisabledEnemy = true;
        public static bool RenderDontShowOnlyDefinedRoom = true;
        public static ushort RenderEnemyFromDefinedRoom = 0x0000;
        public static bool AutoDefinedRoom = true;

        // items render
        public static bool RenderItemTriggerZone = true;
        public static bool RenderItemPositionAtAssociatedObjectLocation = false;
        public static bool RenderItemTriggerRadius = true;
        public static bool RenderItemAura = true;

        //special render
        public static bool RenderSpecialTriggerZone = true;
        public static bool RenderExtraObjs = true;
        public static bool UseMoreSpecialColors = false;
        public static bool RenderExtraWarpDoor = true;
        public static bool HideExtraExceptWarpDoor = false;

        //QuadCustom
        public static bool UseMoreQuadCustomColors = false;

        //Addons
        public static CustomSnakeInBoxAddon EnableCustomSnakeInBoxAddon = CustomSnakeInBoxAddon.OFF;

        //Etcmodel
        public static bool RenderEtcmodelUsingScale = false;

        // about TreeNode
        public static bool TreeNodeRenderHexValues = false;
        public static bool TreeNodeInHierarchy = false;

        // opção que muda no propetyGrid
        public static bool PropertyGridUseHexFloat = false;

        //light
        public static bool LIT_ShowOnlySelectedGroup = false;
        public static ushort LIT_SelectedGroup = 0;
        public static bool LIT_EnableLightColor = false;

        //Effect
        public static bool EFF_ShowOnlySelectedGroup = false;
        public static ushort EFF_SelectedGroup = 0;
        public static bool EFF_RenderTable7 = true;
        public static bool EFF_RenderTable8 = true;
        public static bool EFF_RenderTable9 = true;
        public static bool EFF_Use_Group_Position = true;

        //CamFile
        public static bool RenderCamTriggerZone = true;
        public static bool RenderCamCameraObj = true;
        public static bool RenderCamPosToTargetRep = true;
        public static bool RenderCamZonePoints = true;

        public static bool CAM_TABLE3_ShowOnlySelectedGroup = false;
        public static ushort CAM_TABLE3_SelectedGroup_ByIndex = 0;

        public static bool CAM_TABLE3_ShowOnlySelectedOrderID = false;
        public static ushort CAM_TABLE3_SelectedOrderID = 0;

        //viewport
        public static bool HideImGuizmo = false;

        public static bool RenderTriggerZonePoints = false;
        public static bool RenderTriggerZoneBases = true;
        public static bool EnableTriggerZoneWallSelection = false;

        // debug flag
        public static bool RenderSelectViewer = false;
        #endregion

        //opção de lista de inimigos extra sets.
        public static bool CreateEnemyExtraSegmentList = true;

        //cam grid
        public static bool CamGridEnable = false;
        public static int CamGridvalue = 100;

    }
}
