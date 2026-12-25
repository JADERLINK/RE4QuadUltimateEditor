using System.Text.Json;
using System.Text.Json.Nodes;
using System.IO;

namespace Re4QuadJSON
{
    public static class RoomListObjFile
    {
        public static void WriteToFile(string jsonFilePath, RoomListObj roomlist)
        {
            JsonObject entry = new JsonObject();
            entry["Description"] = roomlist.Description;
            entry["Folder"] = roomlist.Folder;
            JsonObject root = new JsonObject();
            root["RoomList"] = entry;
            var options = new JsonSerializerOptions { WriteIndented = true };
            File.WriteAllText(jsonFilePath, root.ToJsonString(options));
        }

        private static bool checkValidEntry(JsonNode entry)
        {
            return (entry["Folder"] != null && entry["Description"] != null);
        }

        public static RoomListObj ParseFromFile(string jsonFilePath)
        {
            RoomListObj roomlist = null;

            if (!File.Exists(jsonFilePath)) { return roomlist; }

            string jsonFileName = Path.GetFileName(jsonFilePath);

            string json = File.ReadAllText(jsonFilePath);
            JsonNode root = JsonNode.Parse(json);

            if (root?["RoomList"] != null)
            {
                JsonNode entry = root["RoomList"];
                if (entry != null && checkValidEntry(entry))
                {
                    string Description = entry["Description"].ToString();
                    string Folder = entry["Folder"].ToString();

                    roomlist = new RoomListObj(jsonFileName, Folder, Description);
                }

            }

            return roomlist;
        }

    }
}
