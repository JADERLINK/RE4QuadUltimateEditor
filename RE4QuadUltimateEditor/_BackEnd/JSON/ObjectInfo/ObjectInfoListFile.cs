using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.IO;
using Re4QuadSRC;

namespace Re4QuadJSON
{
    public static class ObjectInfoListFile
    {
        public static void WriteToFile(string jsonFilePath, string mainTag, ObjectInfoList info)
        {
            JsonArray array = [];
            foreach (var item in info.List.Values)
            {
                JsonNode entry = new JsonObject
                {
                    ["HexID"] = item.HexID.ToString("X4"),
                    ["ObjectModel"] = item.ObjectModel
                };
                array.Add(entry);
            }

            JsonObject oInfo = new JsonObject
            {
                ["ListName"] = info.ListName,
                ["Folder"] = info.Folder,
                ["List"] = array
            };

            JsonObject root = new JsonObject
            {
                [mainTag] = oInfo
            };

            var options = new JsonSerializerOptions { WriteIndented = true };
            File.WriteAllText(jsonFilePath, root.ToJsonString(options));
        }

        private static bool checkValidEntry(JsonNode entry)
        {
            return entry != null && entry["HexID"] != null && entry["ObjectModel"] != null;
        }

        public static ObjectInfoList ParseFromFile(string jsonFilePath, string mainTag)
        {
            ObjectInfoList objectInfoList = new ObjectInfoList(Consts.NameNull, Consts.NameNull, Consts.NameNull, []);

            if (File.Exists(jsonFilePath) == false) { return objectInfoList; }

            string jsonFileName = Path.GetFileName(jsonFilePath);

            string json = File.ReadAllText(jsonFilePath);
            JsonNode root = JsonNode.Parse(json);

            if (root?[mainTag] != null)
            {
                Dictionary<ushort, ObjectInfo> listDict = [];

                JsonNode oInfo = root[mainTag];
                string listName = oInfo["ListName"]?.ToString() ?? "";
                string folder = oInfo["Folder"]?.ToString() ?? "";
                JsonArray array = oInfo["List"]?.AsArray();
                foreach (var entry in array ?? [])
                {
                    if (checkValidEntry(entry))
                    {
                        ushort hexID = ushort.Parse(entry["HexID"].ToString(), System.Globalization.NumberStyles.HexNumber, System.Globalization.CultureInfo.InvariantCulture);
                        string objectModel = entry["ObjectModel"].ToString();
                        ObjectInfo obj = new ObjectInfo(hexID, objectModel);
                        listDict.TryAdd(hexID, obj);
                    }

                }
                objectInfoList = new ObjectInfoList(jsonFileName, listName, folder, listDict);
            }
            return objectInfoList;
        }

        public static ObjectInfoList ParseFromFileForOptions(string jsonFilePath, string mainTag) 
        {
            ObjectInfoList objectInfoList = null;

            if (File.Exists(jsonFilePath) == false) { return objectInfoList; }

            string jsonFileName = Path.GetFileName(jsonFilePath);

            string json = File.ReadAllText(jsonFilePath);
            JsonNode root = JsonNode.Parse(json);
            if (root?[mainTag] != null)
            {
                var oInfo = root[mainTag];
                string listName = oInfo["ListName"]?.ToString() ?? "";
                string folder = oInfo["Folder"]?.ToString() ?? "";
                objectInfoList = new ObjectInfoList(jsonFileName, listName, folder, []);
            }

            return objectInfoList;
        }
    }
}
