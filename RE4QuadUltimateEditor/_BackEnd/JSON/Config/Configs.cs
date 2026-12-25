using GuiControl.Utility;
using ImGuiNET;
using Re4QuadSRC;
using System;
using System.IO;

namespace Re4QuadJSON
{
    /// <summary>
    /// Representa o arquivo de configurações json, nas quais são replicadas na classe Globals;
    /// </summary>
    public class Configs
    {
        // diretorios
        // diretorios Rooms
        public string Directory_2007RE4 { get; set; }
        public string Directory_PS2RE4 { get; set; }
        public string Directory_UHDRE4 { get; set; }
        public string Directory_PS4NSRE4 { get; set; }
        public string Directory_X360RE4 { get; set; }
        public string Directory_PS3RE4 { get; set; }
        public string Directory_GCWIIRE4 { get; set; }

        // diretorios Models
        public string Directory_XFILE { get; set; }
        public string Directory_EnemiesModels { get; set; }
        public string Directory_EnemiesImagePack { get; set; }
        public string Directory_EtcModels { get; set; }
        public string Directory_EtcModelsImagePack { get; set; }
        public string Directory_ItemsModels { get; set; }
        public string Directory_ItemsImagePack { get; set; }
        public string Directory_Custom1 { get; set; }
        public string Directory_Custom2 { get; set; }
        public string Directory_Custom3 { get; set; }


        //listagens json
        public string JsonFile_ItemsList { get; set; }
        public string JsonFile_EtcModelsList { get; set; }
        public string JsonFile_EnemiesList { get; set; }
        public string JsonFile_QuadCustomList { get; set; }

        // sky color
        public OtkColor4 SkyColor { get; set; }

        // maxFps
        public ushort MaxFPS { get; set; }

        //theme
        public bool UseWhiteTheme { get; set; }

        // camera options
        public bool InvertMouseInputInViewport { get; set; }
        public bool HideCursorOnCameraMove { get; set; }

        // lang
        public bool LoadLangTranslation { get; set; }
        public string LangJsonFile { get; set; }

        // font
        public bool LoadCustomFont { get; set; }
        public string FontJsonFile { get; set; }
        public int FontSize { get; set; }

        //exe
        public string WinePrefix { get; set; }
        public string WineExecutable { get; set; }
        public string JADERLINK_DATUDAS_TOOL { get; set; }
        public string RE4_DASYZ2_TOOL { get; set; }
        public string RE4_VR_OG_NEWDAS_TOOL { get; set; }
        public string RE4_GCWII_EFF_SPLIT { get; set; }
        public string RE4_PS3X360_EFF_SPLIT { get; set; }
        public string RE4_2007PS2_EFF_SPLIT { get; set; }
        public string RE4_UHD_EFF_SPLIT { get; set; }
        public string RE4_PS4NS_EFF_SPLIT { get; set; }

        //move WASD
        public ImGuiKey MoveForward { get; set; }
        public ImGuiKey MoveBackwards { get; set; }
        public ImGuiKey MoveLeft { get; set; }
        public ImGuiKey MoveRight { get; set; }
        public ImGuiKey MoveUp { get; set; }
        public ImGuiKey MoveDown { get; set; }

        /// <summary>
        /// define as configs padrões 
        /// </summary>
        /// <returns></returns>
        public static Configs GetDefaultConfigs()
        {
            Configs configs = new()
            {
                Directory_2007RE4 = "",
                Directory_PS2RE4 = "",
                Directory_UHDRE4 = "",
                Directory_PS4NSRE4 = "",
                Directory_X360RE4 = "",
                Directory_PS3RE4 = "",
                Directory_GCWIIRE4 = "",

                Directory_XFILE = "",
                Directory_EnemiesModels = "",
                Directory_EnemiesImagePack = "",
                Directory_EtcModels = "",
                Directory_EtcModelsImagePack = "",
                Directory_ItemsModels = "",
                Directory_ItemsImagePack = "",
                Directory_Custom1 = "",
                Directory_Custom2 = "",
                Directory_Custom3 = "",

                JsonFile_EnemiesList = Consts.DefaultEnemiesListFileName,
                JsonFile_EtcModelsList = Consts.DefaultEtcModelsListFileName,
                JsonFile_ItemsList = Consts.DefaultItemsListFileName,
                JsonFile_QuadCustomList = Consts.DefaultQuadCustomModelsListFileName,

                SkyColor = new OtkColor4(0x94, 0xD2, 0xFF, 0xFF),

                MaxFPS = 60,
                UseWhiteTheme = false,

                InvertMouseInputInViewport = false,
                HideCursorOnCameraMove = false,

                LoadLangTranslation = false,
                LangJsonFile = "",

                LoadCustomFont = false,
                FontJsonFile = "",
                FontSize = UtilityFont.DefaultFontSize,

                WinePrefix = "~/.wine",
                WineExecutable = "wine",
                JADERLINK_DATUDAS_TOOL = "",
                RE4_DASYZ2_TOOL = "",
                RE4_VR_OG_NEWDAS_TOOL = "",
                RE4_GCWII_EFF_SPLIT = "",
                RE4_PS3X360_EFF_SPLIT = "",
                RE4_2007PS2_EFF_SPLIT = "",
                RE4_UHD_EFF_SPLIT = "",
                RE4_PS4NS_EFF_SPLIT = "",

                MoveForward = ImGuiKey.W,
                MoveBackwards = ImGuiKey.S,
                MoveLeft = ImGuiKey.A,
                MoveRight = ImGuiKey.D,
                MoveUp = ImGuiKey.Space,
                MoveDown = ImGuiKey.LeftShift
            };

            return configs;
        }

        /// <summary>
        /// metodo que tem como função carregar as cofigurações ao carregar;
        /// </summary>
        public static void StartLoadConfigs()
        {
            Configs configs = GetDefaultConfigs();

            if (File.Exists(Consts.ConfigsFileName))
            {
                // para caso o arquivo não consiga ser lido
                try { configs = ConfigsFile.parseConfigs(Consts.ConfigsFileName); } catch (Exception) { }
            }
            else
            {
                // para caso o arquivo não consiga ser gravado
                try { ConfigsFile.writeConfigsFile(Consts.ConfigsFileName, GetDefaultConfigs()); } catch (Exception) { }
            }

            Globals.BackupConfigs = configs;

            Globals.Directory_2007RE4 = configs.Directory_2007RE4;
            Globals.Directory_PS2RE4 = configs.Directory_PS2RE4;
            Globals.Directory_UHDRE4 = configs.Directory_UHDRE4;
            Globals.Directory_PS4NSRE4 = configs.Directory_PS4NSRE4;
            Globals.Directory_X360RE4 = configs.Directory_X360RE4;
            Globals.Directory_PS3RE4 = configs.Directory_PS3RE4;
            Globals.Directory_GCWIIRE4 = configs.Directory_GCWIIRE4;

            Globals.Directory_XFILE = configs.Directory_XFILE;
            Globals.Directory_EnemiesModels = configs.Directory_EnemiesModels;
            Globals.Directory_EnemiesImagePack = configs.Directory_EnemiesImagePack;
            Globals.Directory_EtcModels = configs.Directory_EtcModels;
            Globals.Directory_EtcModelsImagePack = configs.Directory_EtcModelsImagePack;
            Globals.Directory_ItemsModels = configs.Directory_ItemsModels;
            Globals.Directory_ItemsImagePack = configs.Directory_ItemsImagePack;
            Globals.Directory_Custom1 = configs.Directory_Custom1;
            Globals.Directory_Custom2 = configs.Directory_Custom2;
            Globals.Directory_Custom3 = configs.Directory_Custom3;

            Globals.JsonFile_EnemiesList = configs.JsonFile_EnemiesList;
            Globals.JsonFile_EtcModelsList = configs.JsonFile_EtcModelsList;
            Globals.JsonFile_ItemsList = configs.JsonFile_ItemsList;
            Globals.JsonFile_QuadCustomList = configs.JsonFile_QuadCustomList;

            Globals.SkyColor = configs.SkyColor;

            Globals.MaxFPS = configs.MaxFPS;
            Globals.UseWhiteTheme = configs.UseWhiteTheme;

            Globals.InvertMouseInputInViewport = configs.InvertMouseInputInViewport;
            Globals.HideCursorOnCameraMove = configs.HideCursorOnCameraMove;

            Globals.LoadLangTranslation = configs.LoadLangTranslation;
            Globals.LoadCustomFont = configs.LoadCustomFont;
            Globals.LangJsonFile = configs.LangJsonFile;
            Globals.FontJsonFile = configs.FontJsonFile;
            Globals.FontSize = configs.FontSize;

            Globals.WineExecutable = configs.WineExecutable;
            Globals.WinePrefix = configs.WinePrefix;
            Globals.JADERLINK_DATUDAS_TOOL = configs.JADERLINK_DATUDAS_TOOL;
            Globals.RE4_DASYZ2_TOOL = configs.RE4_DASYZ2_TOOL;
            Globals.RE4_VR_OG_NEWDAS_TOOL = configs.RE4_VR_OG_NEWDAS_TOOL;
            Globals.RE4_GCWII_EFF_SPLIT = configs.RE4_GCWII_EFF_SPLIT;
            Globals.RE4_PS3X360_EFF_SPLIT = configs.RE4_PS3X360_EFF_SPLIT;
            Globals.RE4_2007PS2_EFF_SPLIT = configs.RE4_2007PS2_EFF_SPLIT;
            Globals.RE4_UHD_EFF_SPLIT = configs.RE4_UHD_EFF_SPLIT;
            Globals.RE4_PS4NS_EFF_SPLIT = configs.RE4_PS4NS_EFF_SPLIT;

            Globals.MoveForward = configs.MoveForward;
            Globals.MoveBackwards = configs.MoveBackwards;
            Globals.MoveLeft = configs.MoveLeft;
            Globals.MoveRight = configs.MoveRight;
            Globals.MoveUp = configs.MoveUp;
            Globals.MoveDown = configs.MoveDown;
        }
    }
}
