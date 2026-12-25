using Archives.Others;
using FilePicker;
using GuiControl.Utility;
using ImGuiNET;
using MainGui;
using MultiPlatformOS;
using Re4QuadJSON;
using Re4QuadLangSRC;
using Re4QuadSRC;
using Re4QuadUtils;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using ZNativePickerDialogZ.PickerDialog;

namespace GuiControl.Controls.PopupPanel
{
    public class OptionsPopup
    {
        private static bool _ShowOptionsPopup = false;

        public static bool ShowOptionsPopup
        {
            get => _ShowOptionsPopup;
            set
            {
                _ShowOptionsPopup = value;
                if (value == false)
                {
                    CurrentInstance = null;
                }
            }
        }

        private static OptionsPopup CurrentInstance = null;

        public static bool IsLoadingMode()
        {
            if (CurrentInstance != null)
            {
                return CurrentInstance.LoadingMode;
            }
            return false;
        }

        public static void Draw()
        {
            if (ShowOptionsPopup)
            {
                if (CurrentInstance == null)
                {
                    CurrentInstance = new OptionsPopup();
                }
                else
                {
                    CurrentInstance.RenderOptionsPopup();
                }
            }
        }

        //------------------------------------

        private OptionsPopup() 
        {
            Directory_2007RE4 = Globals.BackupConfigs.Directory_2007RE4;
            Directory_PS2RE4 = Globals.BackupConfigs.Directory_PS2RE4;
            Directory_UHDRE4 = Globals.BackupConfigs.Directory_UHDRE4;
            Directory_PS4NSRE4 = Globals.BackupConfigs.Directory_PS4NSRE4;
            Directory_X360RE4 = Globals.BackupConfigs.Directory_X360RE4;
            Directory_PS3RE4 = Globals.BackupConfigs.Directory_PS3RE4;
            Directory_GCWIIRE4 = Globals.BackupConfigs.Directory_GCWIIRE4;
            Directory_XFILE = Globals.BackupConfigs.Directory_XFILE;
            Directory_EnemiesModels = Globals.BackupConfigs.Directory_EnemiesModels;
            Directory_EnemiesImagePack = Globals.BackupConfigs.Directory_EnemiesImagePack;
            Directory_EtcModels = Globals.BackupConfigs.Directory_EtcModels;
            Directory_EtcModelsImagePack = Globals.BackupConfigs.Directory_EtcModelsImagePack;
            Directory_ItemsModels = Globals.BackupConfigs.Directory_ItemsModels;
            Directory_ItemsImagePack = Globals.BackupConfigs.Directory_ItemsImagePack;
            Directory_Custom1 = Globals.BackupConfigs.Directory_Custom1;
            Directory_Custom2 = Globals.BackupConfigs.Directory_Custom2;
            Directory_Custom3 = Globals.BackupConfigs.Directory_Custom3;

            JsonFile_ItemsList = Globals.BackupConfigs.JsonFile_ItemsList;
            JsonFile_EtcModelsList = Globals.BackupConfigs.JsonFile_EtcModelsList;
            JsonFile_EnemiesList = Globals.BackupConfigs.JsonFile_EnemiesList;
            JsonFile_QuadCustomList = Globals.BackupConfigs.JsonFile_QuadCustomList;

            MaxFPS = Globals.BackupConfigs.MaxFPS;
            UseWhiteTheme = Globals.BackupConfigs.UseWhiteTheme;
            InvertMouseInputInViewport = Globals.BackupConfigs.InvertMouseInputInViewport;
            HideCursorOnCameraMove = Globals.BackupConfigs.HideCursorOnCameraMove;

            LoadLangTranslation = Globals.BackupConfigs.LoadLangTranslation;
            LangJsonFile = Globals.BackupConfigs.LangJsonFile;
            LoadCustomFont = Globals.BackupConfigs.LoadCustomFont;
            FontJsonFile = Globals.BackupConfigs.FontJsonFile;
            FontSize = Globals.BackupConfigs.FontSize;

            SkyColorUI = new SysVector4(
                Globals.BackupConfigs.SkyColor.R, 
                Globals.BackupConfigs.SkyColor.G, 
                Globals.BackupConfigs.SkyColor.B, 
                Globals.BackupConfigs.SkyColor.A);

            WinePrefix = Globals.BackupConfigs.WinePrefix;
            WineExecutable = Globals.BackupConfigs.WineExecutable;
            JADERLINK_DATUDAS_TOOL = Globals.BackupConfigs.JADERLINK_DATUDAS_TOOL;
            RE4_DASYZ2_TOOL = Globals.BackupConfigs.RE4_DASYZ2_TOOL;
            RE4_VR_OG_NEWDAS_TOOL = Globals.BackupConfigs.RE4_VR_OG_NEWDAS_TOOL;
            RE4_GCWII_EFF_SPLIT = Globals.BackupConfigs.RE4_GCWII_EFF_SPLIT;
            RE4_PS3X360_EFF_SPLIT = Globals.BackupConfigs.RE4_PS3X360_EFF_SPLIT;
            RE4_2007PS2_EFF_SPLIT = Globals.BackupConfigs.RE4_2007PS2_EFF_SPLIT;
            RE4_UHD_EFF_SPLIT = Globals.BackupConfigs.RE4_UHD_EFF_SPLIT;
            RE4_PS4NS_EFF_SPLIT = Globals.BackupConfigs.RE4_PS4NS_EFF_SPLIT;

            MoveForward = Globals.BackupConfigs.MoveForward;
            MoveBackwards = Globals.BackupConfigs.MoveBackwards;
            MoveLeft = Globals.BackupConfigs.MoveLeft;
            MoveRight = Globals.BackupConfigs.MoveRight;
            MoveUp = Globals.BackupConfigs.MoveUp;
            MoveDown = Globals.BackupConfigs.MoveDown;

            //---- listagens
            EnemiesListJson = GetEnemiesListJson();
            EtcModelsListJson = GetEtcModelsListJson();
            ItemsListJson = GetItemsListJson();
            QuadCustomListJson = GetQuadCustomListJson();
            LangList = GetLangList();
            FontJsonList = GetFontList();

            EnemiesListJsonSelectedIndex = 0;
            ObjectInfoList selectedEnemiesList = EnemiesListJson.Where(x => x.JsonFileName == JsonFile_EnemiesList).FirstOrDefault();
            if (selectedEnemiesList != null)
            {
                int index = Array.IndexOf(EnemiesListJson, selectedEnemiesList);
                if (index > -1)
                {
                    EnemiesListJsonSelectedIndex = index;
                }
            }

            EtcModelsListJsonSelectedIndex = 0;
            ObjectInfoList selectedEtcModelsList = EtcModelsListJson.Where(x => x.JsonFileName == JsonFile_EtcModelsList).FirstOrDefault();
            if (selectedEtcModelsList != null)
            {
                int index = Array.IndexOf(EtcModelsListJson, selectedEtcModelsList);
                if (index > -1)
                {
                    EtcModelsListJsonSelectedIndex = index;
                }
            }

            ItemsListJsonSelectedIndex = 0;
            ObjectInfoList selectedItemsList = ItemsListJson.Where(x => x.JsonFileName == JsonFile_ItemsList).FirstOrDefault();
            if (selectedItemsList != null)
            {
                int index = Array.IndexOf(ItemsListJson, selectedItemsList);
                if (index > -1)
                {
                    ItemsListJsonSelectedIndex = index;
                }
            }

            QuadCustomListJsonSelectedIndex = 0;
            QuadCustomInfoList selectedQuadCustomList = QuadCustomListJson.Where(x => x.JsonFileName == JsonFile_QuadCustomList).FirstOrDefault();
            if (selectedQuadCustomList != null)
            {
                int index = Array.IndexOf(QuadCustomListJson, selectedQuadCustomList);
                if (index > -1)
                {
                    QuadCustomListJsonSelectedIndex = index;
                }
            }

            LangListSelectedIndex = 0;
            if (LoadLangTranslation)
            {
                LangObjForList selected = LangList.Where(x => x?.JsonFileName == LangJsonFile).FirstOrDefault();
                if (selected != null)
                {
                    int index = Array.IndexOf(LangList, selected);
                    if (index > -1)
                    {
                        LangListSelectedIndex = index;
                    }
                }
            }

            FontJsonListSelectedIndex = 0;
            if (LoadCustomFont)
            {
                FontJsonForList selected = FontJsonList.Where(x => x?.JsonFileName == FontJsonFile).FirstOrDefault();
                if (selected != null)
                {
                    int index = Array.IndexOf(FontJsonList, selected);
                    if (index > -1)
                    {
                        FontJsonListSelectedIndex = index;
                    }
                }
            }

            __Callback_Directory_2007RE4 ??= (s) => Directory_2007RE4 = s;
            __Callback_Directory_PS2RE4 ??= (s) => Directory_PS2RE4 = s;
            __Callback_Directory_UHDRE4 ??= (s) => Directory_UHDRE4 = s;
            __Callback_Directory_PS4NSRE4 ??= (s) => Directory_PS4NSRE4 = s;
            __Callback_Directory_X360RE4 ??= (s) => Directory_X360RE4 = s;
            __Callback_Directory_PS3RE4 ??= (s) => Directory_PS3RE4 = s;
            __Callback_Directory_GCWIIRE4 ??= (s) => Directory_GCWIIRE4 = s;

            __Callback_Directory_XFILE ??= (s) => Directory_XFILE = s;
            __Callback_Directory_EnemiesModels ??= (s) => Directory_EnemiesModels = s;
            __Callback_Directory_EnemiesImagePack ??= (s) => Directory_EnemiesImagePack = s;
            __Callback_Directory_EtcModels ??= (s) => Directory_EtcModels = s;
            __Callback_Directory_EtcModelsImagePack ??= (s) => Directory_EtcModelsImagePack = s;
            __Callback_Directory_ItemsModels ??= (s) => Directory_ItemsModels = s;
            __Callback_Directory_ItemsImagePack ??= (s) => Directory_ItemsImagePack = s;
            __Callback_Directory_Custom1 ??= (s) => Directory_Custom1 = s;
            __Callback_Directory_Custom2 ??= (s) => Directory_Custom2 = s;
            __Callback_Directory_Custom3 ??= (s) => Directory_Custom3 = s;

            __Callback_JADERLINK_DATUDAS_TOOL ??= (s) => JADERLINK_DATUDAS_TOOL = s;
            __Callback_RE4_DASYZ2_TOOL ??= (s) => RE4_DASYZ2_TOOL = s;
            __Callback_RE4_VR_OG_NEWDAS_TOOL ??= (s) => RE4_VR_OG_NEWDAS_TOOL = s;
            __Callback_RE4_GCWII_EFF_SPLIT ??= (s) => RE4_GCWII_EFF_SPLIT = s;
            __Callback_RE4_PS3X360_EFF_SPLIT ??= (s) => RE4_PS3X360_EFF_SPLIT = s;
            __Callback_RE4_2007PS2_EFF_SPLIT ??= (s) => RE4_2007PS2_EFF_SPLIT = s;
            __Callback_RE4_UHD_EFF_SPLIT ??= (s) => RE4_UHD_EFF_SPLIT = s;
            __Callback_RE4_PS4NS_EFF_SPLIT ??= (s) => RE4_PS4NS_EFF_SPLIT = s;

            __Callback_EnemiesListJson ??= (index) => { EnemiesListJsonSelectedIndex = index; JsonFile_EnemiesList = EnemiesListJson[index].JsonFileName; };
            __Callback_EtcModelsListJson ??= (index) => { EtcModelsListJsonSelectedIndex = index; JsonFile_EtcModelsList = EtcModelsListJson[index].JsonFileName; };
            __Callback_ItemsListJson ??= (index) => { ItemsListJsonSelectedIndex = index; JsonFile_ItemsList = ItemsListJson[index].JsonFileName; };
            __Callback_QuadCustomListJson ??= (index) => { QuadCustomListJsonSelectedIndex = index; JsonFile_QuadCustomList = QuadCustomListJson[index].JsonFileName; };


            __Callback_LangListSelectedIndex ??= (index) =>
            {
                LangListSelectedIndex = index;
                if (LangList[index] != null)
                {
                    LoadLangTranslation = true;
                    LangJsonFile = LangList[index].JsonFileName;
                }
                else
                {
                    LoadLangTranslation = false;
                    LangJsonFile = string.Empty;
                }
            };


            __Callback_FontJsonListSelectedIndex ??= (index) =>
            {
                FontJsonListSelectedIndex = index;
                if (FontJsonList[index] != null)
                {
                    LoadCustomFont = true;
                    FontJsonFile = FontJsonList[index].JsonFileName;
                }
                else
                {
                    LoadCustomFont = false;
                    FontJsonFile = string.Empty;
                }

            };



        }

        #region variaveis local do options
        private string Directory_2007RE4;
        private string Directory_PS2RE4;
        private string Directory_UHDRE4;
        private string Directory_PS4NSRE4;
        private string Directory_X360RE4;
        private string Directory_PS3RE4;
        private string Directory_GCWIIRE4;
        private string Directory_XFILE;
        private string Directory_EnemiesModels;
        private string Directory_EnemiesImagePack;
        private string Directory_EtcModels;
        private string Directory_EtcModelsImagePack;
        private string Directory_ItemsModels;
        private string Directory_ItemsImagePack;
        private string Directory_Custom1;
        private string Directory_Custom2;
        private string Directory_Custom3;

        //listagens json
        private string JsonFile_ItemsList;
        private string JsonFile_EtcModelsList;
        private string JsonFile_EnemiesList;
        private string JsonFile_QuadCustomList;

        // max fps limit
        private int MaxFPS;

        //theme
        private bool UseWhiteTheme;

        // camera options
        private bool InvertMouseInputInViewport;
        private bool HideCursorOnCameraMove;

        // lang
        private bool LoadLangTranslation;
        private string LangJsonFile;

        // font
        private bool LoadCustomFont;
        private string FontJsonFile;
        private int FontSize;

        // exe
        private string WineExecutable;
        private string WinePrefix;
        private string JADERLINK_DATUDAS_TOOL;
        private string RE4_DASYZ2_TOOL;
        private string RE4_VR_OG_NEWDAS_TOOL;
        private string RE4_GCWII_EFF_SPLIT;
        private string RE4_PS3X360_EFF_SPLIT;
        private string RE4_2007PS2_EFF_SPLIT;
        private string RE4_UHD_EFF_SPLIT;
        private string RE4_PS4NS_EFF_SPLIT;

        // Cores (ImGui usa Vector3/Vector4 normalized 0-1)
        private SysVector4 SkyColorUI;
        //-----------------------

        private bool ForceReloadModelsAndJsonFiles = false;

        private ObjectInfoList[] EnemiesListJson;
        private ObjectInfoList[] EtcModelsListJson;
        private ObjectInfoList[] ItemsListJson;
        private QuadCustomInfoList[] QuadCustomListJson;

        private int EnemiesListJsonSelectedIndex = 0;
        private int EtcModelsListJsonSelectedIndex = 0;
        private int ItemsListJsonSelectedIndex = 0;
        private int QuadCustomListJsonSelectedIndex = 0;

        private LangObjForList[] LangList = null;
        private int LangListSelectedIndex = 0;

        private FontJsonForList[] FontJsonList = null;
        private int FontJsonListSelectedIndex = 0;

        //--------- actions

        private Action<string> __Callback_Directory_2007RE4 = null;
        private Action<string> __Callback_Directory_PS2RE4 = null;
        private Action<string> __Callback_Directory_UHDRE4 = null;
        private Action<string> __Callback_Directory_PS4NSRE4 = null;
        private Action<string> __Callback_Directory_X360RE4 = null;
        private Action<string> __Callback_Directory_PS3RE4 = null;
        private Action<string> __Callback_Directory_GCWIIRE4 = null;

        private Action<string> __Callback_Directory_XFILE = null;
        private Action<string> __Callback_Directory_EnemiesModels = null;
        private Action<string> __Callback_Directory_EnemiesImagePack = null;
        private Action<string> __Callback_Directory_EtcModels = null;
        private Action<string> __Callback_Directory_EtcModelsImagePack = null;
        private Action<string> __Callback_Directory_ItemsModels = null;
        private Action<string> __Callback_Directory_ItemsImagePack = null;
        private Action<string> __Callback_Directory_Custom1 = null;
        private Action<string> __Callback_Directory_Custom2 = null;
        private Action<string> __Callback_Directory_Custom3 = null;

        private Action<string> __Callback_JADERLINK_DATUDAS_TOOL = null;
        private Action<string> __Callback_RE4_DASYZ2_TOOL = null;
        private Action<string> __Callback_RE4_VR_OG_NEWDAS_TOOL = null;
        private Action<string> __Callback_RE4_GCWII_EFF_SPLIT = null;
        private Action<string> __Callback_RE4_PS3X360_EFF_SPLIT = null;
        private Action<string> __Callback_RE4_2007PS2_EFF_SPLIT = null;
        private Action<string> __Callback_RE4_UHD_EFF_SPLIT = null;
        private Action<string> __Callback_RE4_PS4NS_EFF_SPLIT = null;


        private Action<int> __Callback_EnemiesListJson = null;
        private Action<int> __Callback_EtcModelsListJson = null;
        private Action<int> __Callback_ItemsListJson = null;
        private Action<int> __Callback_QuadCustomListJson = null;

        private Action<int> __Callback_LangListSelectedIndex = null;
        private Action<int> __Callback_FontJsonListSelectedIndex = null;

        #endregion


        private void RenderOptionsPopup()
        {
            TinyUtf16 refText = new TinyUtf16();

            var popupId = (refText + LangText.Popup_Options + "###Options").Text;
            if (!ImGui.IsPopupOpen(popupId)) { ImGui.OpenPopup(popupId); }

            //center window
            SysVector2 center = ImGui.GetMainViewport().GetCenter();
            ImGui.SetNextWindowPos(center, ImGuiCond.Appearing, new SysVector2(0.5f, 0.5f));


            var WindowViewport = ImGui.GetWindowViewport().Size;
            SysVector2 size = new SysVector2(UtilityFont.AverageFontWidth * 92, UtilityFont.FontSize * 33);
            if (size.X > WindowViewport.X) { size.X = WindowViewport.X - 4; }
            if (size.Y > WindowViewport.Y) { size.Y = WindowViewport.Y - 4; }

            //size
            ImGui.SetNextWindowSize(size, ImGuiCond.Always);

            bool IsOpen = true;

            ImGui.PushFont(UtilityFont.mainFontBold);
            bool IsPopupModalOpen = ImGui.BeginPopupModal(popupId, ref IsOpen, ImGuiWindowFlags.NoResize | ImGuiWindowFlags.NoSavedSettings | ImGuiWindowFlags.Modal | ImGuiWindowFlags.NoDocking);
            ImGui.PopFont();

            if (IsOpen == false && LoadingMode == false) { CloseThisPopup(); }

            if (IsPopupModalOpen)
            {
                ImGui.PushStyleColor(ImGuiCol.PopupBg, ImGui.GetStyle().Colors[(int)ImGuiCol.FrameBg]);
                if (LoadingMode)
                {
                    ImGui.PushStyleColor(ImGuiCol.Text, OtkColor4.Red.ColorToSysVector4());
                    ImGui.TextWrapped(LangText.Options_Popup_Text_WarningLoadModels);
                    ImGui.PopStyleColor();
                }
                else 
                {
                    DrawMainPopupModal();
                }
                ImGui.PopStyleColor();

                ImGui.EndPopup();
            }
        }

        private static void CloseThisPopup() 
        {
            ShowOptionsPopup = false;
            ImGui.CloseCurrentPopup();
        }

        private void DrawMainPopupModal() 
        {
            TinyUtf16 refText = new TinyUtf16();

            float footerHeight = UtilityFont.FontSize + ImGui.GetStyle().ItemSpacing.Y * 2f + ImGui.GetStyle().ItemInnerSpacing.Y * 2;
            ImGui.BeginChild("OptionsContent", new SysVector2(0, -footerHeight));
    
            if (ImGui.BeginTabBar("OptionsTabs"))
            {

                if (ImGui.BeginTabItem((refText + LangText.Options_Popup_Tab_Rooms_Directory + "###RoomsDirectory").Text))
                {
                    ImGui.SetCursorPosY(ImGui.GetCursorPosY() - 5);
                    DrawRoomsDirectoryTab();
                    ImGui.EndTabItem();
                }
                if (ImGui.BeginTabItem((refText + LangText.Options_Popup_Tab_Models_Directory + "###ModelsDirectory").Text))
                {
                    ImGui.SetCursorPosY(ImGui.GetCursorPosY() - 5);
                    DrawModelsDirectoryTab();
                    ImGui.EndTabItem();
                }
                if (ImGui.BeginTabItem((refText + LangText.Options_Popup_Tab_Lists + "###Lists").Text))
                {
                    ImGui.SetCursorPosY(ImGui.GetCursorPosY() - 5);
                    DrawListsTab();
                    ImGui.EndTabItem();
                }
                if (ImGui.BeginTabItem((refText + LangText.Options_Popup_Tab_ExternalTools + "###ExternalTools").Text))
                {
                    ImGui.SetCursorPosY(ImGui.GetCursorPosY() - 5);
                    DrawExternalToolsTab();
                    ImGui.EndTabItem();
                }
                if (ImGui.BeginTabItem((refText + LangText.Options_Popup_Tab_Controls + "###Controls").Text))
                {
                    ImGui.SetCursorPosY(ImGui.GetCursorPosY() - 5);
                    DrawControlsTab();
                    ImGui.EndTabItem();
                }
                if (ImGui.BeginTabItem((refText + LangText.Options_Popup_Tab_Other + "###Other").Text))
                {
                    ImGui.SetCursorPosY(ImGui.GetCursorPosY() - 5);
                    DrawOtherTab();
                    ImGui.EndTabItem();
                }
                ImGui.EndTabBar();

            }

            ImGui.EndChild();

            //ImGui.Separator();

            ImGui.SetCursorPosY(ImGui.GetCursorPosY() + 6);
            ImGui.Checkbox("##ForceReload", ref ForceReloadModelsAndJsonFiles);
            ImGui.SameLine();
            ImGui.AlignTextToFramePadding();
            ImGui.Text(LangText.Options_Popup_Text_Force_Reload);

            ImGui.SameLine();

            float widthNeeded = UtilityFont.AverageFontWidth * 24f;
            ImGui.SetCursorPosX(ImGui.GetWindowWidth() - widthNeeded - (ImGui.GetStyle().WindowPadding.X * 2));

            if (ImGui.Button((refText + LangText.Options_Popup_Button_OK + "###OK").Text, new SysVector2(UtilityFont.AverageFontWidth * 12, 0)))
            {
                SaveSettings();
            }

            ImGui.SameLine();

            if (ImGui.Button((refText + LangText.Options_Popup_Button_CANCEL + "###CANCEL").Text, new SysVector2(UtilityFont.AverageFontWidth * 12, 0)))
            {
                CloseThisPopup();
            }
        }

       
        private void DrawRoomsDirectoryTab()
        {
         
            ImGui.BeginChild("DirectoryContent1", SysVector2.Zero, ImGuiChildFlags.Borders);

            ImGui.Spacing();
            DrawPathWidget("2007 Directory:", ref Directory_2007RE4, ref __Callback_Directory_2007RE4);
            DrawPathWidget("PS2 Directory:", ref Directory_PS2RE4, ref __Callback_Directory_PS2RE4);
            DrawPathWidget("UHD Directory:", ref Directory_UHDRE4, ref __Callback_Directory_UHDRE4);
            DrawPathWidget("PS4/NS Directory:", ref Directory_PS4NSRE4, ref __Callback_Directory_PS4NSRE4);
            DrawPathWidget("X360 Directory:", ref Directory_X360RE4, ref __Callback_Directory_X360RE4);
            DrawPathWidget("PS3 Directory:", ref Directory_PS3RE4, ref __Callback_Directory_PS3RE4);
            DrawPathWidget("GC/WII Directory:", ref Directory_GCWIIRE4, ref __Callback_Directory_GCWIIRE4);
            ImGui.Spacing();

            ImGui.EndChild();
        }


        private void DrawModelsDirectoryTab()
        {

            ImGui.BeginChild("DirectoryContent2", SysVector2.Zero, ImGuiChildFlags.Borders);

            ImGui.Spacing();
            DrawPathWidget("XFILE Directory:", ref Directory_XFILE, ref __Callback_Directory_XFILE);

            DrawPathWidget("Enemies Models Directory:", ref Directory_EnemiesModels, ref __Callback_Directory_EnemiesModels);
            DrawPathWidget("Enemies ImagePack Directory:", ref Directory_EnemiesImagePack, ref __Callback_Directory_EnemiesImagePack);
            DrawPathWidget("EtcModels Directory:", ref Directory_EtcModels, ref __Callback_Directory_EtcModels);
            DrawPathWidget("EtcModels ImagePack Directory:", ref Directory_EtcModelsImagePack, ref __Callback_Directory_EtcModelsImagePack);
            DrawPathWidget("Items Model Directory:", ref Directory_ItemsModels, ref __Callback_Directory_ItemsModels);
            DrawPathWidget("Items ImagePack Directory:", ref Directory_ItemsImagePack, ref __Callback_Directory_ItemsImagePack);

            DrawPathWidget("Custom1 Directory:", ref Directory_Custom1, ref __Callback_Directory_Custom1);
            DrawPathWidget("Custom2 Directory:", ref Directory_Custom2, ref __Callback_Directory_Custom2);
            DrawPathWidget("Custom3 Directory:", ref Directory_Custom3, ref __Callback_Directory_Custom3);
            ImGui.Spacing();

            ImGui.EndChild();
        }


        private void DrawExternalToolsTab()
        {
         
            ImGui.BeginChild("ExternalTools", SysVector2.Zero, ImGuiChildFlags.Borders);

            if (PlatformUtils.GetPlaformOS == PlaformOS.Linux)
            {
                ImGui.PushFont(UtilityFont.mainFontBold); ImGui.Text(LangText.Options_Popup_Text_WinePrefix); ImGui.PopFont();
                ImGui.SetNextItemWidth(-1);
                ImGuiExtensions.CustomInputText("##WinePrefix", ref WinePrefix);
                ImGui.PushFont(UtilityFont.mainFontBold); ImGui.Text(LangText.Options_Popup_Text_WineExecutable); ImGui.PopFont();
                ImGui.SetNextItemWidth(-1);
                ImGuiExtensions.CustomInputText("##WineExecutable", ref WineExecutable);

                ImGui.Spacing();
                ImGui.Separator();
                ImGui.Spacing();
            }

            DrawExeWidget("JADERLINK_DATUDAS_TOOL.exe [RE4 OG 2007/PS2/UHD/PS4/NS]", ref JADERLINK_DATUDAS_TOOL, ref __Callback_JADERLINK_DATUDAS_TOOL);
            DrawExeWidget("RE4_DASYZ2_TOOL.exe [RE4 OG GC/WII/X360/PS3]", ref RE4_DASYZ2_TOOL, ref __Callback_RE4_DASYZ2_TOOL);
            DrawExeWidget("RE4_VR_OG_NEWDAS_TOOL.exe [RE4 OG VR]", ref RE4_VR_OG_NEWDAS_TOOL, ref __Callback_RE4_VR_OG_NEWDAS_TOOL);
            
            ImGui.Spacing();
            ImGui.Separator();
            ImGui.Spacing();

            DrawExeWidget("RE4_UHD_EFF_SPLIT.exe", ref RE4_UHD_EFF_SPLIT, ref __Callback_RE4_UHD_EFF_SPLIT);
            DrawExeWidget("RE4_PS4NS_EFF_SPLIT.exe", ref RE4_PS4NS_EFF_SPLIT, ref __Callback_RE4_PS4NS_EFF_SPLIT);
            DrawExeWidget("RE4_2007PS2_EFF_SPLIT.exe", ref RE4_2007PS2_EFF_SPLIT, ref __Callback_RE4_2007PS2_EFF_SPLIT);
            DrawExeWidget("RE4_GCWII_EFF_SPLIT.exe", ref RE4_GCWII_EFF_SPLIT, ref __Callback_RE4_GCWII_EFF_SPLIT);
            DrawExeWidget("RE4_PS3X360_EFF_SPLIT.exe", ref RE4_PS3X360_EFF_SPLIT, ref __Callback_RE4_PS3X360_EFF_SPLIT);
           
            ImGui.Spacing();
            ImGui.EndChild();
        }


        private void DrawPathWidget(ReadOnlySpan<char> name, ref string gameDirectory, ref Action<string> callback)
        {
            TinyUtf16 refText = new TinyUtf16();

            ImGui.PushID(name);
            ImGui.PushFont(UtilityFont.mainFontBold);
            ImGui.TextUnformatted(name);
            ImGui.PopFont();
            float buttonWidth = ImGui.CalcTextSize("...").X + ImGui.GetStyle().ItemInnerSpacing.X;
            float spacing = ImGui.GetStyle().ItemSpacing.X;

            ImGui.SetNextItemWidth(ImGui.GetContentRegionAvail().X - buttonWidth - spacing);

            ReadOnlySpan<char> inputLabel = (refText + "##pathWidget_" + name).Text;
            ImGuiExtensions.CustomInputText(inputLabel, ref gameDirectory);
            ImGui.SameLine();


            if (ImGui.Button("...", new SysVector2(buttonWidth, 0)))
            {
                var _callback = callback;

                FolderBrowserDialog fbd = new FolderBrowserDialog { Title = $"{LangText.Options_Popup_Text_ChooseDirectory} {name.ToString()}" };
                if (Directory.Exists(gameDirectory))
                {
                    fbd.InitialDirectory = gameDirectory;
                    fbd.SelectedPath = gameDirectory;
                }
                else
                {
                    fbd.InitialDirectory = AppContext.BaseDirectory;
                    fbd.SelectedPath = AppContext.BaseDirectory;
                }

                UseFilePicker.FolderBrowserDialog(fbd, () => { _callback(fbd.SelectedPath ?? ""); });
            }

            ImGui.PopID();
        }

        private void DrawExeWidget(ReadOnlySpan<char> name, ref string exePath, ref Action<string> callback)
        {
            TinyUtf16 refText = new TinyUtf16();

            ImGui.PushID(name);
            ImGui.PushFont(UtilityFont.mainFontBold);
            ImGui.TextUnformatted(name);
            ImGui.PopFont();
            float buttonWidth = ImGui.CalcTextSize("...").X + ImGui.GetStyle().ItemInnerSpacing.X;
            float spacing = ImGui.GetStyle().ItemSpacing.X;

            ImGui.SetNextItemWidth(ImGui.GetContentRegionAvail().X - buttonWidth - spacing);

            ReadOnlySpan<char> inputLabel = (refText + "##pathWidget_" + name).Text;
            ImGuiExtensions.CustomInputText(inputLabel, ref exePath);
            ImGui.SameLine();


            if (ImGui.Button("...", new SysVector2(buttonWidth, 0)))
            {
                var _callback = callback;

                OpenFileDialog openFileDialog = new OpenFileDialog();
                openFileDialog.AddFilter("EXE File", FileDialogHelper.BuildFilter("*.EXE"));
                openFileDialog.Title = $"{LangText.Options_Popup_openFileDialogEXE}: {name.ToString()}";
                openFileDialog.FileName = exePath;
                openFileDialog.InitialDirectory = Path.GetDirectoryName(exePath);
                UseFilePicker.OpenFileDialog(openFileDialog, () => { _callback(openFileDialog.FileName); });
            }

            ImGui.PopID();
        }


        private void DrawListsTab()
        {
          
            ImGui.BeginChild("DrawListsTab", SysVector2.Zero, ImGuiChildFlags.Borders);

            ImGui.Spacing();

            ImGui.PushFont(UtilityFont.mainFontBold); ImGui.Text("Enemies:"); ImGui.PopFont();
            RenderListComboBox("##EnemiesList", "Error", EnemiesListJson, EnemiesListJsonSelectedIndex, ref __Callback_EnemiesListJson);

            ImGui.PushFont(UtilityFont.mainFontBold); ImGui.Text("EtcModels:"); ImGui.PopFont();
            RenderListComboBox("##EtcModelsList", "Error", EtcModelsListJson, EtcModelsListJsonSelectedIndex, ref __Callback_EtcModelsListJson);

            ImGui.PushFont(UtilityFont.mainFontBold); ImGui.Text("Items:"); ImGui.PopFont();
            RenderListComboBox("##ItemsList", "Error", ItemsListJson, ItemsListJsonSelectedIndex, ref __Callback_ItemsListJson);

            ImGui.PushFont(UtilityFont.mainFontBold); ImGui.Text("QuadCustom:"); ImGui.PopFont();
            RenderListComboBox("##QuadCustomList", "Error", QuadCustomListJson, QuadCustomListJsonSelectedIndex, ref __Callback_QuadCustomListJson);

            ImGui.Spacing();

            ImGui.EndChild();
        }

        private void RenderListComboBox<T>(ReadOnlySpan<char> comboID, ReadOnlySpan<char> Label, T[] List, int Selectedindex, ref Action<int> callback) 
        {
            ImGui.SetNextItemWidth(-1);
            if (ImGui.BeginCombo(comboID, List[Selectedindex]?.ToString() ?? Label, ImGuiComboFlags.HeightLarge))
            {
                for (int n = 0; n < List.Length; n++)
                {
                    bool IsSelected = (Selectedindex == n);

                    // Renderiza cada item da lista
                    if (ImGui.Selectable(List[n]?.ToString() ?? Label, IsSelected))
                    {
                        callback(n);
                    }

                    // Define o foco inicial no item selecionado quando abrir o combo
                    if (IsSelected)
                    {
                        ImGui.SetItemDefaultFocus();
                    }
                }
                ImGui.EndCombo(); // Sempre feche o BeginCombo
            }
        }


        //keybind detection
        static bool waitingForKey = false;
        static Action<ImGuiKey> activeSetter = null;

        static ImGuiKey MoveForward = ImGuiKey.W;
        static ImGuiKey MoveBackwards = ImGuiKey.S;
        static ImGuiKey MoveLeft = ImGuiKey.A;
        static ImGuiKey MoveRight = ImGuiKey.D;
        static ImGuiKey MoveUp = ImGuiKey.Space;
        static ImGuiKey MoveDown = ImGuiKey.LeftShift;

        private void DrawControlsTab()
        {
            ImGui.BeginChild("DrawControlsTab", SysVector2.Zero, ImGuiChildFlags.Borders);

            ImGui.TextDisabled(LangText.Options_Popup_Text_Controls);

            ImGui.Spacing();
            ImGui.Separator();
            ImGui.Spacing();

            ImGui.Checkbox(LangText.Options_Popup_Text_InvertMouse, ref InvertMouseInputInViewport);
            ImGui.Checkbox(LangText.Options_Popup_Text_HideCursor, ref HideCursorOnCameraMove);

            ImGui.Spacing();
            ImGui.Separator();
            ImGui.Spacing();
            ImGui.TextDisabled(LangText.Options_Popup_Text_WASD_remap);
            ImGui.Spacing();

            if (ImGui.BeginTable("##table_wasd_keymap", 2, ImGuiTableFlags.BordersH | ImGuiTableFlags.NoSavedSettings))
            {
                DrawKeymapWidget(LangText.Options_Popup_Text_Forward, MoveForward, k => MoveForward = k);
                DrawKeymapWidget(LangText.Options_Popup_Text_Backwards, MoveBackwards, k => MoveBackwards = k);
                DrawKeymapWidget(LangText.Options_Popup_Text_Left, MoveLeft, k => MoveLeft = k);
                DrawKeymapWidget(LangText.Options_Popup_Text_Right, MoveRight, k => MoveRight = k);
                DrawKeymapWidget(LangText.Options_Popup_Text_Up, MoveUp, k => MoveUp = k);
                DrawKeymapWidget(LangText.Options_Popup_Text_Down, MoveDown, k => MoveDown = k);
                ImGui.EndTable();
            }
            ImGui.Spacing();
            if (ImGui.Button(LangText.Options_Popup_Text_Reset_WASD_remap))
            {
                MoveForward = ImGuiKey.W;
                MoveBackwards = ImGuiKey.S;
                MoveLeft = ImGuiKey.A;
                MoveRight = ImGuiKey.D;
                MoveUp = ImGuiKey.Space;
                MoveDown = ImGuiKey.LeftShift;
            }


            CaptureKey();

            ImGui.Spacing();
            ImGui.EndChild();
        }

        void CaptureKey(){
            if (!waitingForKey || activeSetter == null) { return; }

            for (ImGuiKey k = ImGuiKey.NamedKey_BEGIN; k < ImGuiKey.NamedKey_END; k++){
                if (ImGui.IsKeyPressed(k)){
                    if (k != ImGuiKey.Escape)
                    { 
                        activeSetter(k);
                    }

                    waitingForKey = false;
                    activeSetter = null;
                    break;
                }
            }
        }



        void DrawKeymapWidget(string name, ImGuiKey currentKey, Action<ImGuiKey> setter)
        {
            ImGui.TableNextRow();

            ImGui.TableSetColumnIndex(0);
            ImGui.TextUnformatted(name);

            ImGui.TableSetColumnIndex(1);

            // texto visível ANTES do ##
            if (ImGuiExtensions.KeyBinderButton(waitingForKey, activeSetter == setter, currentKey, name, new SysVector2(-1, 0)))
            {
                waitingForKey = true;
                activeSetter = setter;
            }
        }

        private static class ImGuiExtensions
        {
            private const int buf_size = 8192;
            [ThreadStatic]
            private static Utf8ToWrite _label;
            [ThreadStatic]
            private static Utf8ToWrite _textEdit;

            public unsafe static bool CustomInputText(ReadOnlySpan<char> label, ref string value) 
            {
                _label ??= new Utf8ToWrite(512);
                _textEdit ??= new Utf8ToWrite(buf_size);

                _label.Clear();
                _label.WriteText(label);

                _textEdit.Clear();
                _textEdit.WriteText(value);

                if (ImGuiNative.igInputText(_label.GetPtr(), _textEdit.GetPtr(), buf_size, ImGuiInputTextFlags.None, null, null) != 0)
                {
                    int i = 0;
                    for (; i < buf_size; i++)
                    {
                        if (_textEdit.GetPtr()[i] == 0)
                        {
                            break;
                        }
                    }

                    value = new string((sbyte*)_textEdit.GetPtr(), 0, i, System.Text.Encoding.UTF8); 
                }
                return false;
            }


            [ThreadStatic]
            private static char[] t_buffer;

            /// <summary>
            /// Renderiza um ImGui.Button formatado sem alocar nenhuma string na Heap.
            /// </summary>
            public static bool KeyBinderButton(
                bool waitingForKey,
                bool isActiveSetter,
                ImGuiKey currentKey,
                string name,
                SysVector2 size)
            {
                // 1. Garante um buffer estático por thread (zero alocação a cada frame)
                t_buffer ??= new char[512];
                Span<char> span = t_buffer;

                // 2. Monta o texto diretamente no buffer de memória
                var handler = new DefaultInterpolatedStringHandler(256, 0, CultureInfo.InvariantCulture, span);

                if (waitingForKey && isActiveSetter)
                {
                    handler.AppendLiteral("...");
                }
                else
                {
                    // Formata o Enum diretamente sem .ToString()
                    // Obs: ImGuiKey já é gravado em texto no handler
                    handler.AppendFormatted(currentKey);
                }

                // Adiciona a tag oculta do ImGui para diferenciar os IDs dos botões
                handler.AppendLiteral("##key_");
                handler.AppendLiteral(name);

                ReadOnlySpan<char> fullBuffer = handler.Text;

                // 3. Remove "ImGuiKey_" se ele estiver no início da parte visível
                if (fullBuffer.StartsWith("ImGuiKey_"))
                {
                    fullBuffer = fullBuffer.Slice("ImGuiKey_".Length);
                }

                // 4. Passa o ReadOnlySpan<char> diretamente para a API do ImGui
                return ImGui.Button(fullBuffer, size);
            }
        }


        private void DrawOtherTab()
        {
          
            TinyUtf16 refText = new TinyUtf16();

            ImGui.BeginChild("DrawOtherTab", SysVector2.Zero, ImGuiChildFlags.Borders);

            ImGui.TextDisabled(LangText.Options_Popup_Text_GeneralSettings);

            ImGui.Spacing();
            ImGui.Separator();
            ImGui.Spacing();

            ImGui.Text(LangText.Options_Popup_Text_Colors);
            ImGui.Spacing();
            ImGui.ColorEdit4(LangText.Options_Popup_ColorEdit_SkyboxColor, ref SkyColorUI);

            if (ImGui.Button(LangText.Options_Popup_Button_SetColorBlue, new SysVector2(UtilityFont.AverageFontWidth * 20f, 0)))
            {
                SkyColorUI = (0xFF, 0x94, 0xD2, 0xFF).ColorToSysVector4();
            }

            ImGui.SameLine();
            if (ImGui.Button(LangText.Options_Popup_Button_SetColorGrey, new SysVector2(UtilityFont.AverageFontWidth * 20f, 0)))
            {
                SkyColorUI = new SysVector4(0.25f, 0.25f, 0.25f, 1f);
            }

            ImGui.SameLine();
            if (ImGui.Button(LangText.Options_Popup_Button_SetColorBlack, new SysVector2(UtilityFont.AverageFontWidth * 21.43f, 0)))
            {
                SkyColorUI = new SysVector4(0f, 0f, 0f, 1f);
            }

            ImGui.SameLine();
            if (ImGui.Button(LangText.Options_Popup_Button_SetColorTransparent, new SysVector2(UtilityFont.AverageFontWidth * 22.86f, 0)))
            {
                SkyColorUI = new SysVector4(0f, 0f, 0f, 0f);
            }

            ImGui.Spacing();
            ImGui.Separator();
            ImGui.Spacing();

            ImGui.TextDisabled(LangText.Options_Popup_Text_AllSettingsAboveRequireEditorRestart);
            ImGui.Spacing();
            ImGui.Separator();

            ImGui.Text(LangText.Options_Popup_Text_Theme);
            ImGui.Checkbox(LangText.Options_Popup_Checkbox_UseWhiteTheme, ref UseWhiteTheme);

            ImGui.Text(LangText.Options_Popup_Text_Language);
            RenderListComboBox("##Language", (refText + LangText.Options_Popup_Text_DefaultLang + "##Language").Text, 
                LangList, LangListSelectedIndex,  ref __Callback_LangListSelectedIndex);
        
            ImGui.Text(LangText.Options_Popup_Text_Font);
            RenderListComboBox("##Font", (refText + LangText.Options_Popup_Text_DefaultFont + "##Font").Text, 
                FontJsonList, FontJsonListSelectedIndex, ref __Callback_FontJsonListSelectedIndex);

            ImGui.Text(LangText.Options_Popup_Text_FontSize);
            ImGui.SetNextItemWidth(-1);
            if (ImGui.InputInt("##FontSize", ref FontSize, 1, 10, ImGuiInputTextFlags.CharsDecimal))
            {
                if (FontSize < 1 || FontSize > 100)
                {
                    FontSize = UtilityFont.DefaultFontSize;
                }
            }
            if (ImGui.Button(LangText.Options_Popup_Text_ResetFontSize, SysVector2.Zero))
            {
                FontSize = UtilityFont.DefaultFontSize;
            }


            ImGui.Text(LangText.Options_Popup_Text_MaxFPS);
            ImGui.SetNextItemWidth(-1);
            if (ImGui.InputInt("##MaxFPS", ref MaxFPS, 1, 10, ImGuiInputTextFlags.CharsDecimal))
            {
                MaxFPS = Math.Clamp(MaxFPS, 0, 500);
            }

            ImGui.Spacing();
            ImGui.EndChild();
        }

        private void SaveSettings()
        {
            Globals.Directory_2007RE4 = Utils.FixPath(Directory_2007RE4);
            Globals.Directory_PS2RE4 = Utils.FixPath(Directory_PS2RE4);
            Globals.Directory_UHDRE4 = Utils.FixPath(Directory_UHDRE4);
            Globals.Directory_PS4NSRE4 = Utils.FixPath(Directory_PS4NSRE4);
            Globals.Directory_X360RE4 = Utils.FixPath(Directory_X360RE4);
            Globals.Directory_PS3RE4 = Utils.FixPath(Directory_PS3RE4);
            Globals.Directory_GCWIIRE4 = Utils.FixPath(Directory_GCWIIRE4);
            Globals.Directory_XFILE = Utils.FixPath(Directory_XFILE);
            Globals.Directory_EnemiesModels = Utils.FixPath(Directory_EnemiesModels);
            Globals.Directory_EnemiesImagePack = Utils.FixPath(Directory_EnemiesImagePack);
            Globals.Directory_EtcModels = Utils.FixPath(Directory_EtcModels);
            Globals.Directory_EtcModelsImagePack = Utils.FixPath(Directory_EtcModelsImagePack);
            Globals.Directory_ItemsModels = Utils.FixPath(Directory_ItemsModels);
            Globals.Directory_ItemsImagePack = Utils.FixPath(Directory_ItemsImagePack);
            Globals.Directory_Custom1 = Utils.FixPath(Directory_Custom1);
            Globals.Directory_Custom2 = Utils.FixPath(Directory_Custom2);
            Globals.Directory_Custom3 = Utils.FixPath(Directory_Custom3);

            Utils.StartReloadDirectoryDic();

            Globals.JsonFile_ItemsList = JsonFile_ItemsList;
            Globals.JsonFile_EtcModelsList = JsonFile_EtcModelsList;
            Globals.JsonFile_EnemiesList = JsonFile_EnemiesList;
            Globals.JsonFile_QuadCustomList = JsonFile_QuadCustomList;

            Globals.SkyColor = new OtkColor4(SkyColorUI.X, SkyColorUI.Y, SkyColorUI.Z, SkyColorUI.W);

            Globals.InvertMouseInputInViewport = InvertMouseInputInViewport;
            EditorInput.SetInvertMouseInputInViewport();
            Globals.HideCursorOnCameraMove = HideCursorOnCameraMove;

            //---
            Globals.WinePrefix = WinePrefix;
            Globals.WineExecutable = WineExecutable;
            Globals.JADERLINK_DATUDAS_TOOL = JADERLINK_DATUDAS_TOOL;
            Globals.RE4_DASYZ2_TOOL = RE4_DASYZ2_TOOL;
            Globals.RE4_VR_OG_NEWDAS_TOOL = RE4_VR_OG_NEWDAS_TOOL;
            Globals.RE4_GCWII_EFF_SPLIT = RE4_GCWII_EFF_SPLIT;
            Globals.RE4_PS3X360_EFF_SPLIT = RE4_PS3X360_EFF_SPLIT;
            Globals.RE4_2007PS2_EFF_SPLIT = RE4_2007PS2_EFF_SPLIT;
            Globals.RE4_UHD_EFF_SPLIT = RE4_UHD_EFF_SPLIT;
            Globals.RE4_PS4NS_EFF_SPLIT = RE4_PS4NS_EFF_SPLIT;

            Globals.MoveForward = MoveForward;
            Globals.MoveBackwards = MoveBackwards;
            Globals.MoveLeft = MoveLeft;
            Globals.MoveRight = MoveRight;
            Globals.MoveUp = MoveUp;
            Globals.MoveDown = MoveDown;


            // backup
            Globals.BackupConfigs.Directory_2007RE4 = Globals.Directory_2007RE4;
            Globals.BackupConfigs.Directory_PS2RE4 = Globals.Directory_PS2RE4;
            Globals.BackupConfigs.Directory_UHDRE4 = Globals.Directory_UHDRE4;
            Globals.BackupConfigs.Directory_PS4NSRE4 = Globals.Directory_PS4NSRE4;
            Globals.BackupConfigs.Directory_X360RE4 = Globals.Directory_X360RE4;
            Globals.BackupConfigs.Directory_PS3RE4 = Globals.Directory_PS3RE4;
            Globals.BackupConfigs.Directory_GCWIIRE4 = Globals.Directory_GCWIIRE4;
            Globals.BackupConfigs.Directory_XFILE = Globals.Directory_XFILE;
            Globals.BackupConfigs.Directory_EnemiesModels = Globals.Directory_EnemiesModels;
            Globals.BackupConfigs.Directory_EnemiesImagePack = Globals.Directory_EnemiesImagePack;
            Globals.BackupConfigs.Directory_EtcModels = Globals.Directory_EtcModels;
            Globals.BackupConfigs.Directory_EtcModelsImagePack = Globals.Directory_EtcModelsImagePack;
            Globals.BackupConfigs.Directory_ItemsModels = Globals.Directory_ItemsModels;
            Globals.BackupConfigs.Directory_ItemsImagePack = Globals.Directory_ItemsImagePack;
            Globals.BackupConfigs.Directory_Custom1 = Globals.Directory_Custom1;
            Globals.BackupConfigs.Directory_Custom2 = Globals.Directory_Custom2;
            Globals.BackupConfigs.Directory_Custom3 = Globals.Directory_Custom3;

            Globals.BackupConfigs.JsonFile_EnemiesList = Globals.JsonFile_EnemiesList;
            Globals.BackupConfigs.JsonFile_EtcModelsList = Globals.JsonFile_EtcModelsList;
            Globals.BackupConfigs.JsonFile_ItemsList = Globals.JsonFile_ItemsList;
            Globals.BackupConfigs.JsonFile_QuadCustomList = Globals.JsonFile_QuadCustomList;

            Globals.BackupConfigs.SkyColor = Globals.SkyColor;

            Globals.BackupConfigs.InvertMouseInputInViewport = Globals.InvertMouseInputInViewport;
            Globals.BackupConfigs.HideCursorOnCameraMove = Globals.HideCursorOnCameraMove;

            Globals.BackupConfigs.WinePrefix = Globals.WinePrefix;
            Globals.BackupConfigs.WineExecutable = Globals.WineExecutable;
            Globals.BackupConfigs.JADERLINK_DATUDAS_TOOL = Globals.JADERLINK_DATUDAS_TOOL;
            Globals.BackupConfigs.RE4_DASYZ2_TOOL = Globals.RE4_DASYZ2_TOOL;
            Globals.BackupConfigs.RE4_VR_OG_NEWDAS_TOOL = Globals.RE4_VR_OG_NEWDAS_TOOL;
            Globals.BackupConfigs.RE4_GCWII_EFF_SPLIT = Globals.RE4_GCWII_EFF_SPLIT;
            Globals.BackupConfigs.RE4_PS3X360_EFF_SPLIT = Globals.RE4_PS3X360_EFF_SPLIT;
            Globals.BackupConfigs.RE4_2007PS2_EFF_SPLIT = Globals.RE4_2007PS2_EFF_SPLIT;
            Globals.BackupConfigs.RE4_UHD_EFF_SPLIT = Globals.RE4_UHD_EFF_SPLIT;
            Globals.BackupConfigs.RE4_PS4NS_EFF_SPLIT = Globals.RE4_PS4NS_EFF_SPLIT;

            Globals.BackupConfigs.MoveForward = Globals.MoveForward;
            Globals.BackupConfigs.MoveBackwards = Globals.MoveBackwards;
            Globals.BackupConfigs.MoveLeft = Globals.MoveLeft;
            Globals.BackupConfigs.MoveRight = Globals.MoveRight;
            Globals.BackupConfigs.MoveUp = Globals.MoveUp;
            Globals.BackupConfigs.MoveDown = Globals.MoveDown;


            // somente faz efeito ao Resetar o programa
            Globals.BackupConfigs.MaxFPS = (ushort)MaxFPS;
            Globals.BackupConfigs.UseWhiteTheme = UseWhiteTheme;
            Globals.BackupConfigs.LoadLangTranslation = LoadLangTranslation;
            Globals.BackupConfigs.LangJsonFile = LangJsonFile;
            Globals.BackupConfigs.LoadCustomFont = LoadCustomFont;
            Globals.BackupConfigs.FontJsonFile = FontJsonFile;
            Globals.BackupConfigs.FontSize = FontSize;

            //--------------------------
            try { ConfigsFile.writeConfigsFile(Consts.ConfigsFileName, Globals.BackupConfigs); } catch (Exception) { }
            ManageImguiINI.WriteNewImguiINI();

            // ativa flag LoadingMode, e recarrega modelos/jsons
            if (ForceReloadModelsAndJsonFiles)
            {
                OnForceReloadModelsAndJsonFiles();
            }
            else // se não so fecha
            {
                Viewport3D.UpdateSceneGL();
                CloseThisPopup();
            }
        }

        private bool LoadingMode = false;

        private int jumpCount = 0;

        private void OnForceReloadModelsAndJsonFiles()
        {
            LoadingMode = true;

            Action action = () =>
            {
                //-----------------
                Utils.ReloadJsonFiles();
                Utils.ReloadModels();

                Viewport3D.UpdateSceneGL();

                CloseThisPopup();
            };

            void act()
            {
                if (jumpCount < 3)
                {
                    jumpCount++;
                    MainWindow.ProcessActions.Enqueue(act);
                    return;
                }

                MainWindow.ProcessActions.Enqueue(action);
            }

            MainWindow.ProcessActions.Enqueue(act);
        }

        #region getLists
        private LangObjForList[] GetLangList()
        {
            List<LangObjForList> list = new List<LangObjForList>();

            string directory = Path.Combine(AppContext.BaseDirectory, Consts.LangDirectory);

            string[] Files = Array.Empty<string>();

            if (Directory.Exists(directory))
            {
                Files = Directory.GetFiles(directory, "*.json");
            }

            list.Add(null); // default lang

            for (int i = 0; i < Files.Length; i++)
            {
                try
                {
                    var file = LangFile.ParseFromFileForList(Files[i]);
                    if (file != null && !list.Contains(file))
                    {
                        list.Add(file);
                    }
                }
                catch (Exception)
                {
                }
            }

            return list.ToArray();
        }

        private FontJsonForList[] GetFontList()
        {
            List<FontJsonForList> list = new List<FontJsonForList>();

            string directory = Path.Combine(AppContext.BaseDirectory, Consts.FontDirectory);

            string[] Files = Array.Empty<string>();

            if (Directory.Exists(directory))
            {
                Files = Directory.GetFiles(directory, "*.json");
            }

            list.Add(null); // default font

            for (int i = 0; i < Files.Length; i++)
            {
                try
                {
                    var file = Re4QuadJSON.FontJsonFile.ParseFromFileForList(Files[i]);
                    if (file != null && !list.Contains(file))
                    {
                        list.Add(file);
                    }
                }
                catch (Exception)
                {
                }
            }

            return list.ToArray();
        }

        private ObjectInfoList[] GetEnemiesListJson()
        {
            List<ObjectInfoList> lists = new List<ObjectInfoList>();

            string directory = Path.Combine(AppContext.BaseDirectory, Consts.EnemiesDirectory);

            string[] Files = Array.Empty<string>();

            if (Directory.Exists(directory))
            {
                Files = Directory.GetFiles(directory, "*.json");
            }

            for (int i = 0; i < Files.Length; i++)
            {
                try
                {
                    var file = ObjectInfoListFile.ParseFromFileForOptions(Files[i], Consts.NameEnemiesList);
                    if (file != null && !lists.Contains(file))
                    {
                        lists.Add(file);
                    }
                }
                catch (Exception)
                {
                }
            }

            ObjectInfoList _default = new ObjectInfoList(Consts.DefaultEnemiesListFileName, "Default List", "null", []);
            if (_default != null && !lists.Contains(_default))
            {
                lists.Add(_default);
            }

            return lists.ToArray();
        }

        private ObjectInfoList[] GetEtcModelsListJson()
        {
            List<ObjectInfoList> lists = new List<ObjectInfoList>();

            string directory = Path.Combine(AppContext.BaseDirectory, Consts.EtcModelsDirectory);

            string[] Files = Array.Empty<string>();

            if (Directory.Exists(directory))
            {
                Files = Directory.GetFiles(directory, "*.json");
            }

            for (int i = 0; i < Files.Length; i++)
            {
                try
                {
                    var file = ObjectInfoListFile.ParseFromFileForOptions(Files[i], Consts.NameEtcModelsList);
                    if (file != null && !lists.Contains(file))
                    {
                        lists.Add(file);
                    }
                }
                catch (Exception)
                {
                }
            }

            ObjectInfoList _default = new ObjectInfoList(Consts.DefaultEtcModelsListFileName, "Default List", "null", []);
            if (_default != null && !lists.Contains(_default))
            {
                lists.Add(_default);
            }

            return lists.ToArray();
        }

        private ObjectInfoList[] GetItemsListJson()
        {
            List<ObjectInfoList> lists = new List<ObjectInfoList>();

            string directory = Path.Combine(AppContext.BaseDirectory, Consts.ItemsDirectory);

            string[] Files = Array.Empty<string>();

            if (Directory.Exists(directory))
            {
                Files = Directory.GetFiles(directory, "*.json");
            }

            for (int i = 0; i < Files.Length; i++)
            {
                try
                {
                    var file = ObjectInfoListFile.ParseFromFileForOptions(Files[i], Consts.NameItemsList);
                    if (file != null && !lists.Contains(file))
                    {
                        lists.Add(file);
                    }
                }
                catch (Exception)
                {
                }
            }

            ObjectInfoList _default = new ObjectInfoList(Consts.DefaultItemsListFileName, "Default List", "null", []);
            if (_default != null && !lists.Contains(_default))
            {
                lists.Add(_default);
            }

            return lists.ToArray();
        }

        private QuadCustomInfoList[] GetQuadCustomListJson()
        {
            List<QuadCustomInfoList> lists = new List<QuadCustomInfoList>();

            string directory = Path.Combine(AppContext.BaseDirectory, Consts.QuadCustomDirectory);

            string[] Files = Array.Empty<string>();

            if (Directory.Exists(directory))
            {
                Files = Directory.GetFiles(directory, "*.json");
            }

            for (int i = 0; i < Files.Length; i++)
            {
                try
                {
                    var file = QuadCustomInfoListFile.ParseFromFileForOptions(Files[i]);
                    if (file != null && !lists.Contains(file))
                    {
                        lists.Add(file);
                    }
                }
                catch (Exception)
                {
                }
            }

            QuadCustomInfoList _default = new QuadCustomInfoList(Consts.DefaultQuadCustomModelsListFileName, "Default List", "null", []);
            if (_default != null && !lists.Contains(_default))
            {
                lists.Add(_default);
            }

            return lists.ToArray();
        }

        #endregion
    }
}
