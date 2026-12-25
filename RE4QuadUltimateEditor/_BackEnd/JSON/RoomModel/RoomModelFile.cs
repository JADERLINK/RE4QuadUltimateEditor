using JSON;
using Re4QuadSRC;
using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Re4QuadJSON
{
    public static class RoomModelFile
    {
        public static void WriteToFile(string jsonFilePath, RoomModel roomModel)
        {
            JsonObject entry = new JsonObject();
            entry["Type"] = Enum.GetName(typeof(RoomModel.EType), roomModel.Type);
            entry["PathKey"] = roomModel.PathKey.ToLowerInvariant();
            entry["HexID"] = roomModel.HexID.ToString("X4");
            entry["Description"] = roomModel.Description;
            entry["SmdFile"] = roomModel.SmdFile;
            entry["SmxFile"] = roomModel.SmxFile;

            if (roomModel is RoomModel2007 model2007)
            {
                entry["PmdFolder"] = model2007.PmdFolder;
                entry["PmdBaseName"] = model2007.PmdBaseName;
            }
            else if (roomModel is RoomModelR100Uhd modelR100Uhd)
            {
                entry["PackFolder"] = modelR100Uhd.PackFolder;
                entry["SharedSmd"] = modelR100Uhd.SharedSmd;
                entry["DatSmd"] = JsonSerializer.SerializeToNode(modelR100Uhd.DatSmd, AppJsonContext.Default.StringArray);
            }
            else if (roomModel is RoomModelUhd modelUhd)
            {
                entry["PackFolder"] = modelUhd.PackFolder;
            }
            else if (roomModel is RoomModelR100GcWii modelR100GcWii) 
            {
                entry["SharedSmd"] = modelR100GcWii.SharedSmd;
                entry["DatSmd"] = JsonSerializer.SerializeToNode(modelR100GcWii.DatSmd, AppJsonContext.Default.StringArray);
            }

            JsonObject root = new JsonObject();
            root["RoomModel"] = entry;

            var options = new JsonSerializerOptions { WriteIndented = true };
            File.WriteAllText(jsonFilePath, root.ToJsonString(options));
        }

        private static bool checkValidEntry(JsonNode entry)
        {
            return (entry["HexID"] != null && entry["Description"] != null && entry["Type"] != null
                 && entry["PathKey"] != null && entry["SmdFile"] != null);
        }

        public static RoomModel ParseFromFile(string jsonFilePath)
        {
            if (!File.Exists(jsonFilePath)) return null;

            string json = File.ReadAllText(jsonFilePath);
            JsonNode root = JsonNode.Parse(json);
            JsonNode entry = root?["RoomModel"];

            if (entry == null || checkValidEntry(entry) == false) { return null; };

            RoomModel roomModel = null;

            string jsonFileName = Path.GetFileName(jsonFilePath);

            ushort hexID = ushort.Parse(entry["HexID"].ToString(), System.Globalization.NumberStyles.HexNumber, System.Globalization.CultureInfo.InvariantCulture);
            string description = entry["Description"].ToString();
            string pathKey = entry["PathKey"].ToString().ToLowerInvariant();
            string smdFile = Utils.FixPath(entry["SmdFile"]?.ToString());
            string smxFile = Utils.FixPath(entry["SmxFile"]?.ToString() ?? "");
            if (!Enum.TryParse(entry["Type"]?.ToString(), out RoomModel.EType type)) { type = RoomModel.EType.NULL; }

            switch (type)
            {
                case RoomModel.EType.PS2:
                    {
                        roomModel = new RoomModelPs2(jsonFileName, hexID, description, pathKey, type, smdFile, smxFile);
                    }
                    break;
                case RoomModel.EType.GCWII:
                    {
                        roomModel = new RoomModelGcWii(jsonFileName, hexID, description, pathKey, type, smdFile, smxFile);
                    }
                    break;
                case RoomModel.EType.V2007:
                    {
                        string pmdFolder = Utils.FixPath(entry["PmdFolder"]?.ToString() ?? "");
                        string pmdBaseName = Utils.FixPath(entry["PmdBaseName"]?.ToString() ?? "");
                        roomModel = new RoomModel2007(jsonFileName, hexID, description, pathKey, type, smdFile, smxFile, pmdFolder, pmdBaseName);
                    }
                    break;
                case RoomModel.EType.X360:
                case RoomModel.EType.PS3:
                case RoomModel.EType.PS4NS:
                case RoomModel.EType.UHD:
                    {
                        string packFolder = Utils.FixPath(entry["PackFolder"]?.ToString() ?? "");
                        roomModel = new RoomModelUhd(jsonFileName, hexID, description, pathKey, type, smdFile, smxFile, packFolder);
                    }
                    break;
                case RoomModel.EType.R100X360:
                case RoomModel.EType.R100PS3:
                case RoomModel.EType.R100PS4NS:
                case RoomModel.EType.R100UHD:
                    {
                        string packFolder = Utils.FixPath(entry["PackFolder"]?.ToString() ?? "");
                        string sharedSmd = Utils.FixPath(entry["SharedSmd"]?.ToString() ?? "");
                        string[] datSmd = entry["DatSmd"]?.Deserialize(AppJsonContext.Default.StringArray)?.Select(Utils.FixPath).ToArray() ?? [];
                        roomModel = new RoomModelR100Uhd(jsonFileName, hexID, description, pathKey, type, smdFile, smxFile, packFolder, sharedSmd, datSmd);
                    }
                    break;
                case RoomModel.EType.R100GCWII:
                    {
                        string sharedSmd = Utils.FixPath(entry["SharedSmd"]?.ToString() ?? "");
                        string[] datSmd = entry["DatSmd"]?.Deserialize(AppJsonContext.Default.StringArray)?.Select(Utils.FixPath).ToArray() ?? [];
                        roomModel = new RoomModelR100GcWii(jsonFileName, hexID, description, pathKey, type, smdFile, smxFile, sharedSmd, datSmd);
                    }
                    break;
            }

            return roomModel;
        }

    }
}
