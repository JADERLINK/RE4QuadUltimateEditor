using ImGuiNET;
using System.Text.Json;
using System.Text.Json.Nodes;
using Re4QuadSRC;
using System;
using System.Globalization;
using System.IO;

namespace Re4QuadJSON
{
    static class ConfigsFile
    {

        public static void writeConfigsFile(string filename, Configs config)
        {
            JsonObject entry = new JsonObject
            {
                ["Directory_2007RE4"] = config.Directory_2007RE4,
                ["Directory_PS2RE4"] = config.Directory_PS2RE4,
                ["Directory_UHDRE4"] = config.Directory_UHDRE4,
                ["Directory_PS4NSRE4"] = config.Directory_PS4NSRE4,
                ["Directory_X360RE4"] = config.Directory_X360RE4,
                ["Directory_PS3RE4"] = config.Directory_PS3RE4,
                ["Directory_GCWIIRE4"] = config.Directory_GCWIIRE4,

                ["Directory_XFILE"] = config.Directory_XFILE,
                ["Directory_EnemiesModels"] = config.Directory_EnemiesModels,
                ["Directory_EnemiesImagePack"] = config.Directory_EnemiesImagePack,
                ["Directory_EtcModels"] = config.Directory_EtcModels,
                ["Directory_EtcModelsImagePack"] = config.Directory_EtcModelsImagePack,
                ["Directory_ItemsModels"] = config.Directory_ItemsModels,
                ["Directory_ItemsImagePack"] = config.Directory_ItemsImagePack,
                ["Directory_Custom1"] = config.Directory_Custom1,
                ["Directory_Custom2"] = config.Directory_Custom2,
                ["Directory_Custom3"] = config.Directory_Custom3,

                ["JsonFile_EnemiesList"] = config.JsonFile_EnemiesList,
                ["JsonFile_EtcModelsList"] = config.JsonFile_EtcModelsList,
                ["JsonFile_ItemsList"] = config.JsonFile_ItemsList,
                ["JsonFile_QuadCustomList"] = config.JsonFile_QuadCustomList,


                ["SkyColor"] = config.SkyColor.ToArgb().ToString("X8", CultureInfo.InvariantCulture),
                ["MaxFPS"] = config.MaxFPS.ToString("D", CultureInfo.InvariantCulture),
                ["UseWhiteTheme"] = config.UseWhiteTheme,
                ["InvertMouseInputInViewport"] = config.InvertMouseInputInViewport,
                ["HideCursorOnCameraMove"] = config.HideCursorOnCameraMove,
                ["LoadLangTranslation"] = config.LoadLangTranslation,
                ["LangJsonFile"] = config.LangJsonFile,
                ["LoadCustomFont"] = config.LoadCustomFont,
                ["FontJsonFile"] = config.FontJsonFile,
                ["FontSize"] = config.FontSize.ToString("D", CultureInfo.InvariantCulture),

                ["MoveForward"] = Enum.GetName(config.MoveForward),
                ["MoveBackwards"] = Enum.GetName(config.MoveBackwards),
                ["MoveLeft"] = Enum.GetName(config.MoveLeft),
                ["MoveRight"] = Enum.GetName(config.MoveRight),
                ["MoveUp"] = Enum.GetName(config.MoveUp),
                ["MoveDown"] = Enum.GetName(config.MoveDown),

                ["WinePrefix_OnlyInLinux"] = config.WinePrefix,
                ["WineExecutable_OnlyInLinux"] = config.WineExecutable,
                ["JADERLINK_DATUDAS_TOOL"] = config.JADERLINK_DATUDAS_TOOL,
                ["RE4_DASYZ2_TOOL"] = config.RE4_DASYZ2_TOOL,
                ["RE4_VR_OG_NEWDAS_TOOL"] = config.RE4_VR_OG_NEWDAS_TOOL,
                ["RE4_GCWII_EFF_SPLIT"] = config.RE4_GCWII_EFF_SPLIT,
                ["RE4_PS3X360_EFF_SPLIT"] = config.RE4_PS3X360_EFF_SPLIT,
                ["RE4_2007PS2_EFF_SPLIT"] = config.RE4_2007PS2_EFF_SPLIT,
                ["RE4_UHD_EFF_SPLIT"] = config.RE4_UHD_EFF_SPLIT,
                ["RE4_PS4NS_EFF_SPLIT"] = config.RE4_PS4NS_EFF_SPLIT
            };

            JsonObject root = new JsonObject
            {
                ["RE4QuadConfigs"] = entry
            };
            try
            {
                var options = new JsonSerializerOptions { WriteIndented = true };
                File.WriteAllText(filename, root.ToJsonString(options));
            }
            catch (Exception)
            {
            }
            
        }

        public static Configs parseConfigs(string filename)
        {
            Configs config = Configs.GetDefaultConfigs();
            if (File.Exists(filename) == false) { return config; }

            string json = null;
            JsonNode root = null;

            try { json = File.ReadAllText(filename); } catch (Exception) { }
            try { root = JsonNode.Parse(json); } catch (Exception) { }

            if (root != null && root?["RE4QuadConfigs"] != null)
            {
                JsonNode oConfigs = root["RE4QuadConfigs"];

                config.Directory_2007RE4 = Utils.FixPath(oConfigs?["Directory_2007RE4"]?.ToString());
                config.Directory_PS2RE4 = Utils.FixPath(oConfigs?["Directory_PS2RE4"]?.ToString());
                config.Directory_UHDRE4 = Utils.FixPath(oConfigs?["Directory_UHDRE4"]?.ToString());
                config.Directory_PS4NSRE4 = Utils.FixPath(oConfigs?["Directory_PS4NSRE4"]?.ToString());
                config.Directory_X360RE4 = Utils.FixPath(oConfigs?["Directory_X360RE4"]?.ToString());
                config.Directory_PS3RE4 = Utils.FixPath(oConfigs?["Directory_PS3RE4"]?.ToString());
                config.Directory_GCWIIRE4 = Utils.FixPath(oConfigs?["Directory_GCWIIRE4"]?.ToString());

                config.Directory_XFILE = Utils.FixPath(oConfigs?["Directory_XFILE"]?.ToString());
                config.Directory_EnemiesModels = Utils.FixPath(oConfigs?["Directory_EnemiesModels"]?.ToString());
                config.Directory_EnemiesImagePack = Utils.FixPath(oConfigs?["Directory_EnemiesImagePack"]?.ToString());
                config.Directory_EtcModels = Utils.FixPath(oConfigs?["Directory_EtcModels"]?.ToString());
                config.Directory_EtcModelsImagePack = Utils.FixPath(oConfigs?["Directory_EtcModelsImagePack"]?.ToString());
                config.Directory_ItemsModels = Utils.FixPath(oConfigs?["Directory_ItemsModels"]?.ToString());
                config.Directory_ItemsImagePack = Utils.FixPath(oConfigs?["Directory_ItemsImagePack"]?.ToString());
                config.Directory_Custom1 = Utils.FixPath(oConfigs?["Directory_Custom1"]?.ToString());
                config.Directory_Custom2 = Utils.FixPath(oConfigs?["Directory_Custom2"]?.ToString());
                config.Directory_Custom3 = Utils.FixPath(oConfigs?["Directory_Custom3"]?.ToString());

                config.WinePrefix = oConfigs?["WinePrefix_OnlyInLinux"]?.ToString() ?? "";
                config.WineExecutable = oConfigs?["WineExecutable_OnlyInLinux"]?.ToString() ?? "";

                config.JADERLINK_DATUDAS_TOOL = Utils.FixPath(oConfigs?["JADERLINK_DATUDAS_TOOL"]?.ToString());
                config.RE4_DASYZ2_TOOL = Utils.FixPath(oConfigs?["RE4_DASYZ2_TOOL"]?.ToString());
                config.RE4_VR_OG_NEWDAS_TOOL = Utils.FixPath(oConfigs?["RE4_VR_OG_NEWDAS_TOOL"]?.ToString());
                config.RE4_GCWII_EFF_SPLIT = Utils.FixPath(oConfigs?["RE4_GCWII_EFF_SPLIT"]?.ToString());
                config.RE4_PS3X360_EFF_SPLIT = Utils.FixPath(oConfigs?["RE4_PS3X360_EFF_SPLIT"]?.ToString());
                config.RE4_2007PS2_EFF_SPLIT = Utils.FixPath(oConfigs?["RE4_2007PS2_EFF_SPLIT"]?.ToString());
                config.RE4_UHD_EFF_SPLIT = Utils.FixPath(oConfigs?["RE4_UHD_EFF_SPLIT"]?.ToString());
                config.RE4_PS4NS_EFF_SPLIT = Utils.FixPath(oConfigs?["RE4_PS4NS_EFF_SPLIT"]?.ToString());


                config.JsonFile_EnemiesList = oConfigs?["JsonFile_EnemiesList"]?.ToString() ?? Consts.DefaultEnemiesListFileName;
                config.JsonFile_EtcModelsList = oConfigs?["JsonFile_EtcModelsList"]?.ToString() ?? Consts.DefaultEtcModelsListFileName;
                config.JsonFile_ItemsList = oConfigs?["JsonFile_ItemsList"]?.ToString() ?? Consts.DefaultItemsListFileName;
                config.JsonFile_QuadCustomList = oConfigs?["JsonFile_QuadCustomList"]?.ToString() ?? Consts.DefaultQuadCustomModelsListFileName;

                if (oConfigs["SkyColor"] != null)
                {
                    try
                    {
                        config.SkyColor = FromArgb(uint.Parse(oConfigs["SkyColor"].ToString(), NumberStyles.HexNumber, CultureInfo.InvariantCulture));
                    }
                    catch (Exception)
                    {
                    }
                }

                if (oConfigs["MaxFPS"] != null)
                {
                    try
                    {
                        config.MaxFPS = ushort.Parse(oConfigs["MaxFPS"].ToString(), NumberStyles.Integer, CultureInfo.InvariantCulture);
                        if (config.MaxFPS > 500)
                        {
                            config.MaxFPS = 500;
                        }
                    }
                    catch (Exception)
                    {
                    }
                }

                if (oConfigs["UseWhiteTheme"] != null)
                {
                    try
                    {
                        config.UseWhiteTheme = bool.Parse(oConfigs["UseWhiteTheme"].ToString());
                    }
                    catch (Exception)
                    {
                    }
                }

                if (oConfigs["InvertMouseInputInViewport"] != null)
                {
                    try
                    {
                        config.InvertMouseInputInViewport = bool.Parse(oConfigs["InvertMouseInputInViewport"].ToString());
                    }
                    catch (Exception)
                    {
                    }
                }

                if (oConfigs["HideCursorOnCameraMove"] != null)
                {
                    try
                    {
                        config.HideCursorOnCameraMove = bool.Parse(oConfigs["HideCursorOnCameraMove"].ToString());
                    }
                    catch (Exception)
                    {
                    }
                }


                if (oConfigs["LoadLangTranslation"] != null)
                {
                    try
                    {
                        config.LoadLangTranslation = bool.Parse(oConfigs["LoadLangTranslation"].ToString());
                    }
                    catch (Exception)
                    {
                    }

                }

                if (oConfigs["LangJsonFile"] != null)
                {
                    try
                    {
                        config.LangJsonFile = oConfigs["LangJsonFile"].ToString();
                    }
                    catch (Exception)
                    {
                    }
                }


                if (oConfigs["LoadCustomFont"] != null)
                {
                    try
                    {
                        config.LoadCustomFont = bool.Parse(oConfigs["LoadCustomFont"].ToString());
                    }
                    catch (Exception)
                    {
                    }

                }

                if (oConfigs["FontJsonFile"] != null)
                {
                    try
                    {
                        config.FontJsonFile = oConfigs["FontJsonFile"].ToString();
                    }
                    catch (Exception)
                    {
                    }

                }

                if (oConfigs["FontSize"] != null)
                {
                    try
                    {
                        config.FontSize = int.Parse(oConfigs["FontSize"].ToString(), NumberStyles.Integer, CultureInfo.InvariantCulture);
                        if (config.FontSize < 1 || config.FontSize > 100)
                        {
                            config.FontSize = GuiControl.Utility.UtilityFont.DefaultFontSize;
                        }
                    }
                    catch (Exception)
                    {
                    }
                }

                try { config.MoveForward = Enum.Parse<ImGuiKey>(oConfigs?["MoveForward"]?.ToString() ?? "W"); } catch (Exception) { }
                try { config.MoveBackwards = Enum.Parse<ImGuiKey>(oConfigs?["MoveBackwards"]?.ToString() ?? "S"); } catch (Exception) { }
                try { config.MoveLeft = Enum.Parse<ImGuiKey>(oConfigs?["MoveLeft"]?.ToString() ?? "A"); } catch (Exception) { }
                try { config.MoveRight = Enum.Parse<ImGuiKey>(oConfigs?["MoveRight"]?.ToString() ?? "D"); } catch (Exception) { }
                try { config.MoveUp = Enum.Parse<ImGuiKey>(oConfigs?["MoveUp"]?.ToString() ?? "Space"); } catch (Exception) { }
                try { config.MoveDown = Enum.Parse<ImGuiKey>(oConfigs?["MoveDown"]?.ToString() ?? "LeftShift"); } catch (Exception) { }

            }

            return config;
        }

        private static OtkColor4 FromArgb(uint val) 
        {
            byte A = (byte)((val >> 24) & 0xFF);
            byte R = (byte)((val >> 16) & 0xFF);
            byte G = (byte)((val >> 8) & 0xFF);
            byte B = (byte)(val & 0xFF);
            return new OtkColor4(R, G, B, A);
        }

    }
}
