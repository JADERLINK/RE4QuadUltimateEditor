using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Text.Json.Nodes;
using Re4QuadSRC;

namespace Re4QuadJSON
{
    public static class QuadCustomInfoListFile
    {
        public static void WriteToFile(string jsonFilePath, QuadCustomInfoList info)
        {
            JsonArray array = [];
            foreach (var item in info.List.Values)
            {
                JsonNode entry = new JsonObject
                {
                    ["ID"] = item.ID.ToString(),
                    ["ObjectModel"] = item.ObjectModel,
                    ["Name"] = item.Name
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
                ["QuadCustom"] = oInfo
            };

            var options = new JsonSerializerOptions { WriteIndented = true };
            File.WriteAllText(jsonFilePath, root.ToJsonString(options));
        }

        private static bool checkValidEntry(JsonNode entry)
        {
            return (entry["ID"] != null && entry["ObjectModel"] != null && entry["Name"] != null);
        }

        public static QuadCustomInfoList ParseFromFile(string jsonFilePath)
        {
            QuadCustomInfoList objectInfoList = new QuadCustomInfoList(Consts.NameNull, Consts.NameNull, Consts.NameNull, []);

            if (!File.Exists(jsonFilePath)) { return objectInfoList; }

            string jsonFileName = Path.GetFileName(jsonFilePath);

            string json = File.ReadAllText(jsonFilePath);
            JsonNode root = JsonNode.Parse(json);
            JsonNode oInfo = root?["QuadCustom"];

            if (oInfo == null ) { return objectInfoList; }

            Dictionary<uint, QuadCustomInfo> List = new Dictionary<uint, QuadCustomInfo>();

            string ListName = oInfo["ListName"].ToString();
            string Folder = oInfo["Folder"].ToString();
            JsonArray array = oInfo["List"] as JsonArray ?? [];
            foreach (JsonObject entry in array)
            {
                if (checkValidEntry(entry))
                {
                    uint ID = uint.Parse(entry["ID"].ToString(), System.Globalization.NumberStyles.Integer, System.Globalization.CultureInfo.InvariantCulture);
                    string ObjectModel = entry["ObjectModel"].ToString().ToLowerInvariant();
                    string Name = entry["Name"].ToString();
                    QuadCustomInfo obj = new QuadCustomInfo(ID, ObjectModel, Name);
                    if (!List.ContainsKey(ID))
                    {
                        List.Add(ID, obj);
                    }
                }

            }
            objectInfoList = new QuadCustomInfoList(jsonFileName, ListName, Folder, List);
            return objectInfoList;
        }

        public static QuadCustomInfoList ParseFromFileForOptions(string jsonFilePath)
        {
            QuadCustomInfoList objectInfoList = null;
            if (!File.Exists(jsonFilePath)) { return objectInfoList; }

            string jsonFileName = Path.GetFileName(jsonFilePath);

            string json = File.ReadAllText(jsonFilePath);
            JsonNode root = JsonNode.Parse(json);
            JsonNode oInfo = root?["QuadCustom"];

            if (oInfo == null) { return objectInfoList; }

            string ListName = oInfo["ListName"].ToString();
            string Folder = oInfo["Folder"].ToString();
            objectInfoList = new QuadCustomInfoList(jsonFileName, ListName, Folder, []);

            return objectInfoList;
        }
    }
}