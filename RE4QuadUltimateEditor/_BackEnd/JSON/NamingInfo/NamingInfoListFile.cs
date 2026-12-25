using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.IO;
using Re4QuadSRC;

namespace Re4QuadJSON
{
    public static class NamingInfoListFile
    {
        public static void WriteToFile(string jsonFilePath, string mainTag, NamingInfoList info)
        {
            JsonArray array = [];
            foreach (var item in info.Dic.Values)
            {
                JsonNode entry = new JsonObject
                {
                    ["HexID"] = item.HexID.ToString("X4"),
                    ["ShortName"] = item.ShortName,
                    ["LongName"] = item.LongName
                };
                array.Add(entry);
            }

            JsonObject oInfo = new JsonObject
            {
                ["ListName"] = info.ListName,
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
            return entry != null && entry?["HexID"] != null && entry?["ShortName"] != null && entry?["LongName"] != null;
        }

        public static NamingInfoList ParseFromFile(string jsonFilePath, string mainTag)
        {
            NamingInfoList namingInfoList = new NamingInfoList(Consts.NameNull, Consts.NameNull, []);

            if (File.Exists(jsonFilePath) == false) { return namingInfoList; }

            string jsonFileName = Path.GetFileName(jsonFilePath);

            string json = File.ReadAllText(jsonFilePath);
            JsonNode root = JsonNode.Parse(json);

            if (root?[mainTag] != null)
            {
                Dictionary<ushort, NamingInfo> dic = [];

                JsonNode oInfo = root[mainTag];
                string listName = oInfo["ListName"]?.ToString() ?? "";
                JsonArray array = oInfo["List"]?.AsArray();
                foreach (var entry in array ?? [])
                {
                    if (checkValidEntry(entry))
                    {
                        ushort hexID = ushort.Parse(entry["HexID"].ToString(), System.Globalization.NumberStyles.HexNumber, System.Globalization.CultureInfo.InvariantCulture);
                        string shortName = entry["ShortName"].ToString();
                        string longName = entry["LongName"].ToString();
                        NamingInfo obj = new NamingInfo(hexID, shortName, longName);
                        dic.TryAdd(hexID, obj);
                    }

                }
                namingInfoList = new NamingInfoList(jsonFileName, listName, dic);
            }
            return namingInfoList;
        }

        public static NamingInfoList ParseFromFileForOptions(string jsonFilePath, string mainTag) 
        {
            NamingInfoList namingInfoList = null;

            if (File.Exists(jsonFilePath) == false) { return namingInfoList; }

            string jsonFileName = Path.GetFileName(jsonFilePath);

            string json = File.ReadAllText(jsonFilePath);
            JsonNode root = JsonNode.Parse(json);
            if (root?[mainTag] != null)
            {
                var oInfo = root[mainTag];
                string listName = oInfo["ListName"]?.ToString() ?? "";
                namingInfoList = new NamingInfoList(jsonFileName, listName, []);
            }

            return namingInfoList;
        }
    }
}
