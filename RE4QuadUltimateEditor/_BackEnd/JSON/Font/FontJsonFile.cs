using JSON;
using System;
using System.IO;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Re4QuadJSON
{
    public static class FontJsonFile
    {
        public static void WriteToLangFile(string fileNameToWrite, FontJsonForList fontJson)
        {
            string UshortGlyphRanges = JsonSerializer.Serialize(fontJson.UshortGlyphRanges, AppJsonContext.Default.UInt16Array);

            JsonObject entry = new JsonObject
            {
                ["MainFont"] = fontJson.MainFontName,
                ["BoldFont"] = fontJson.BoldFontName,
                ["TextGlyphRanges"] = fontJson.TextGlyphRanges,
                ["UshortGlyphRanges"] = UshortGlyphRanges
            };

            JsonObject root = new JsonObject
            {
                ["RE4QuadFont"] = entry
            };

            var options = new JsonSerializerOptions { WriteIndented = true };
            try { File.WriteAllText(fileNameToWrite, root.ToJsonString(options)); } catch (Exception) { }
        }

        public static FontJsonForList ParseFromFileForList(string fileFullPath)
        {
            FontJsonForList obj = null;

            if (File.Exists(fileFullPath) == false) { return obj; }

            string json = null;
            JsonNode root = null;

            try { json = File.ReadAllText(fileFullPath); } catch (Exception) { }
            try { root = JsonNode.Parse(json); } catch (Exception) { }

            if (root != null && root?["RE4QuadFont"] != null)
            {
                try
                {
                    string fileName = Path.GetFileName(fileFullPath);

                    JsonNode oFont = root["RE4QuadFont"];

                    string mainFont = oFont?["MainFont"]?.ToString() ?? "";
                    string boldFont = oFont?["BoldFont"]?.ToString() ?? "";
                    string textGlyphRanges = oFont?["TextGlyphRanges"]?.ToString() ?? "";

                    ushort[] ushortGlyphRanges = [];

                    var glyphNode = oFont["UshortGlyphRanges"];
                    if (glyphNode != null)
                    {
                        string internalJson = glyphNode.GetValue<string>();
                        ushortGlyphRanges = JsonSerializer.Deserialize(internalJson, AppJsonContext.Default.UInt16Array) ?? [];
                    }

                    obj = new FontJsonForList(mainFont, boldFont, fileName, textGlyphRanges, ushortGlyphRanges);
                }
                catch (Exception)
                {
                }

            }
            
            return obj;
        }
    }
}
