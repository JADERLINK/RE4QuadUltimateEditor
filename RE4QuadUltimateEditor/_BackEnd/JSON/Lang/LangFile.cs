using System.Text.Json;
using System.Text.Json.Nodes;
using Re4QuadLangSRC;
using System;
using System.IO;
using System.Linq;
using System.Reflection;

namespace Re4QuadJSON
{
    public class LangFile
    {
        public static void WriteToLangFile(string fileNameToWrite)
        {
            JsonObject langTextNode = new JsonObject();

            var myType = typeof(LangText);

            var fields = myType.GetFields(BindingFlags.Static | BindingFlags.Public).Where(f => f.FieldType == typeof(string));

            foreach (var field in fields)
            {
                var value = field.GetValue(null);
                langTextNode[field.Name] = value?.ToString() ?? "";
            }

            foreach (var it in LangText.Property)
            {
                langTextNode[it.Key] = it.Value ?? "";
            }

            JsonObject entry = new JsonObject
            {
                ["LangName"] = "English (From Json File)",
                ["LangText"] = langTextNode
            };

            JsonObject root = new JsonObject
            {
                ["RE4QuadLang"] = entry
            };

            var options = new JsonSerializerOptions { WriteIndented = true };
            try { File.WriteAllText(fileNameToWrite, root.ToJsonString(options)); } catch (Exception) { }
        }


        public static LangObjForList ParseFromFileForList(string fileFullPath)
        {
            LangObjForList obj = null;
            if (File.Exists(fileFullPath) == false) { return obj; }

            string json = null;
            JsonNode root = null;

            try { json = File.ReadAllText(fileFullPath); } catch (Exception) { }
            try { root = JsonNode.Parse(json); } catch (Exception) { }

            if (root != null && root["RE4QuadLang"] != null)
            {
                try
                {
                    string fileName = new FileInfo(fileFullPath).Name;
                    JsonNode oLang = root["RE4QuadLang"];
                    string langName = oLang["LangName"]?.ToString() ?? "Null";

                    obj = new LangObjForList(langName, fileName);
                }
                catch (Exception)
                {
                }

            }

            return obj;
        }


        public static void ParseFromFileLang(string fileFullPath)
        {
            if (File.Exists(fileFullPath) == false) { return; }

            string json = null;
            JsonNode root = null;

            try { json = File.ReadAllText(fileFullPath); } catch (Exception) { }
            try { root = JsonNode.Parse(json); } catch (Exception) { }

            if (root != null && root["RE4QuadLang"] != null)
            {
                if (root?["RE4QuadLang"]?["LangText"] is JsonObject eLangJSON)
                {
                    var myType = typeof(LangText);

                    foreach (var item in eLangJSON)
                    {
                        var key = item.Key;
                        var value = item.Value?.ToString() ?? "";

                        if (key.StartsWith("Property"))
                        {
                            if (string.IsNullOrWhiteSpace(value) == false)
                            {
                                LangText.Property[key] = value;
                            }
                        }
                        else
                        {
                            var field = myType.GetField(key, BindingFlags.Static | BindingFlags.Public);
                            if (field != null)
                            {
                                field.SetValue(null, value);
                            }
                        }

                    }
                }

            }
        }

    }
}
