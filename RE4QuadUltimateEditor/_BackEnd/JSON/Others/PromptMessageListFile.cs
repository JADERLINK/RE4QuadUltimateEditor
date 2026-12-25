using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Text.Json.Nodes;
using Re4QuadSRC;
using Re4QuadLangSRC;

namespace Re4QuadJSON
{
    static class PromptMessageListFile
    {
        public static void writePromptMessageFile(string filename, Dictionary<byte, string> list)
        {
            JsonObject jList = new JsonObject();
            foreach (var item in list)
            {
                jList[item.Key.ToString("X2")] = item.Value.Replace(item.Key.ToString("X2") + ": ", "");
            }
            JsonObject root = new JsonObject();
            root["PromptMessageList"] = jList;

            var options = new JsonSerializerOptions { WriteIndented = true };
            File.WriteAllText(filename, root.ToJsonString(options));
        }

        public static ContainerForListBox<byte> parsePromptMessageList(string filename)
        {
            Dictionary<byte, string> r = new Dictionary<byte, string>();

            if (File.Exists(filename))
            {
                string json = null;
                JsonNode root = null;

                try { json = File.ReadAllText(filename); } catch (Exception) { }
                try { root = JsonNode.Parse(json); } catch (Exception) { }

                if (root != null && root["PromptMessageList"] != null)
                {
                    JsonNode jList = root["PromptMessageList"];
                    for (int i = 0; i <= byte.MaxValue; i++)
                    {
                        if (jList[i.ToString("X2")] != null)
                        {
                            string Value = jList[i.ToString("X2")].ToString();
                            r.Add((byte)i,  i.ToString("X2") + ": " + Value);
                        }
                    }
                }
            }

            return new ContainerForListBox<byte>(LangText.ListBox_PromptMessageType_Another_Value, r);
        }
    }
}
