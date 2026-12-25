using JSON;
using OpenTK.Mathematics;
using Re4QuadSRC;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Text.Json.Nodes;
using ViewerBase;

namespace Re4QuadJSON
{
    public static class ObjectModelFile
    {
        private static string parseFromVector3(Vector3 v)
        {
            float[] xyz = { v.X, v.Y, v.Z };
            return JsonSerializer.Serialize(xyz, AppJsonContext.Default.SingleArray);
        }

        private static Vector3 parseToVector3(string json)
        {
            float[] xyz = JsonSerializer.Deserialize(json, AppJsonContext.Default.SingleArray);
            return new Vector3(xyz[0], xyz[1], xyz[2]);
        }

        private static void SetPreFix(ref JsonNode obj, PreFix prefix) 
        {
            if (prefix.Position.X != 0
                || prefix.Position.Y != 0
                || prefix.Position.Z != 0
                || prefix.Angle.X != 0
                || prefix.Angle.Y != 0
                || prefix.Angle.Z != 0
                || prefix.Scale.X != 1
                || prefix.Scale.Y != 1
                || prefix.Scale.Z != 1)
            {
                JsonObject jprefix = new JsonObject();
                jprefix["Angle"] = parseFromVector3(prefix.Angle);
                jprefix["Position"] = parseFromVector3(prefix.Position);
                jprefix["Scale"] = parseFromVector3(prefix.Scale);
                obj["PreFix"] = jprefix;
            }
        }

        public static void WriteToFile(string jsonFilePath, ObjectModel model)
        {
            JsonObject entry = new JsonObject();
            entry["PathKey"] = model.PathKey.ToLowerInvariant();
            entry["Type"] = Enum.GetName(typeof(ObjectModel.EType), model.Type);

            if (model is ObjectModel2007 model2007)
            {
                JsonArray array = new JsonArray();
                foreach (var item in model2007.List)
                {
                    JsonNode obj = new JsonObject();
                    obj["PmdFile"] = item.PmdFile;
                    SetPreFix(ref obj, item.PreFix);
                    array.Add(obj);
                }
                entry["PmdList"] = array;
            }
            else if (model is ObjectModelPs2 modelPs2) 
            {
                JsonArray array = new JsonArray();
                foreach (var item in modelPs2.List)
                {
                    JsonNode obj = new JsonObject();
                    obj["Ps2BinFile"] = item.Ps2BinFile;
                    obj["Ps2TplFile"] = item.Ps2TplFile;
                    SetPreFix(ref obj, item.PreFix);
                    array.Add(obj);
                }
                entry["Ps2ModelList"] = array;
            }
            else if (model is ObjectModelGcWii modelGcWii)
            {
                JsonArray array = new JsonArray();
                foreach (var item in modelGcWii.List)
                {
                    JsonNode obj = new JsonObject();
                    obj["GcWiiBinFile"] = item.GcWiiBinFile;
                    obj["GcWiiTplFile"] = item.GcWiiTplFile;
                    SetPreFix(ref obj, item.PreFix);
                    array.Add(obj);
                }
                entry["GcWiiModelList"] = array;
            }
            else if (model is ObjectModelUhd modelUhd)
            {
                if (modelUhd.PackPathKey != modelUhd.PathKey)
                {
                    entry["PackPathKey"] = modelUhd.PackPathKey;
                }

                entry["PackFolder"] = modelUhd.PackFolder;
                JsonArray array = new JsonArray();
                foreach (var item in modelUhd.List)
                {
                    JsonNode obj = new JsonObject();
                    obj["UhdBinFile"] = item.UhdBinFile;
                    obj["UhdTplFile"] = item.UhdTplFile;
                    SetPreFix(ref obj, item.PreFix);
                    array.Add(obj);
                }
                entry["UhdModelList"] = array;
            }

            JsonObject root = new JsonObject();
            root["ObjectModel"] = entry;

            var options = new JsonSerializerOptions { WriteIndented = true };
            File.WriteAllText(jsonFilePath, root.ToJsonString(options));
        }
                
        private static bool checkValidEntryV2007(JsonObject entry)
        {
            return (entry["PmdFile"] != null);
        }

        private static bool checkValidEntryPs2(JsonObject entry)
        {
            return (entry["Ps2BinFile"] != null && entry["Ps2TplFile"] != null);
        }

        private static bool checkValidEntryGcWii(JsonObject entry)
        {
            return (entry["GcWiiBinFile"] != null && entry["GcWiiTplFile"] != null);
        }

        private static bool checkValidEntryUhd(JsonObject entry)
        {
            return (entry["UhdBinFile"] != null && entry["UhdTplFile"] != null);
        }

        private static bool checkValidEntryPreFix(JsonObject entry)
        {
            return (entry["Angle"] != null && entry["Position"] != null && entry["Scale"] != null);
        }

        private static PreFix GetPreFix(JsonObject entry) 
        {
            PreFix prefix = new PreFix();
            prefix.Angle = new Vector3(0, 0, 0);
            prefix.Position = new Vector3(0, 0, 0);
            prefix.Scale = new Vector3(1, 1, 1);

            if (entry["PreFix"] != null)
            {
                JsonObject jprefix = (JsonObject)entry["PreFix"];
                if (checkValidEntryPreFix(jprefix))
                {
                    prefix.Angle = parseToVector3(jprefix["Angle"].ToString());
                    prefix.Position = parseToVector3(jprefix["Position"].ToString());
                    prefix.Scale = parseToVector3(jprefix["Scale"].ToString());
                }
            }
            return prefix;
        }

        public static ObjectModel ParseFromFile(string jsonFilePath)
        {
            if (!File.Exists(jsonFilePath)) { return null; }

            string json = File.ReadAllText(jsonFilePath);
            JsonNode root = JsonNode.Parse(json);

            var oObjectModel = root?["ObjectModel"];
            if (oObjectModel == null) { return null; }

            ObjectModel m = null;

            string pathKey = oObjectModel["PathKey"]?.ToString().ToLowerInvariant() ?? "";
            string typeStr = oObjectModel["Type"]?.ToString() ?? "NULL";

            if (!Enum.TryParse(typeStr, out ObjectModel.EType type)) { type = ObjectModel.EType.NULL; }

            string jsonFileName = Path.GetFileName(jsonFilePath);

            switch (type)
            {
                case ObjectModel.EType.V2007:
                    {
                        List<PmdSub> list = new List<PmdSub>();
                        if (oObjectModel["PmdList"] != null)
                        {
                            JsonArray array = oObjectModel["PmdList"] as JsonArray ?? [];
                            foreach (JsonObject entry in array)
                            {
                                if (checkValidEntryV2007(entry))
                                {
                                    string PmdFile = Utils.FixPath(entry["PmdFile"].ToString());
                                    PreFix prefix = GetPreFix(entry);
                                    PmdSub sub = new PmdSub(PmdFile, prefix);
                                    list.Add(sub);
                                }
                            }
                        }
                        ObjectModel2007 model2007 = new ObjectModel2007(jsonFileName, type, pathKey, list.ToArray());
                        m = model2007;
                    }
                    break;
                case ObjectModel.EType.PS2:
                    {
                        List<Ps2Sub> list = new List<Ps2Sub>();
                        if (oObjectModel["Ps2ModelList"] != null)
                        {
                            JsonArray array = oObjectModel["Ps2ModelList"] as JsonArray ?? [];
                            foreach (JsonObject entry in array)
                            {
                                if (checkValidEntryPs2(entry))
                                {
                                    string Ps2BinFile = Utils.FixPath(entry["Ps2BinFile"].ToString());
                                    string Ps2TplFile = Utils.FixPath(entry["Ps2TplFile"].ToString());
                                    PreFix prefix = GetPreFix(entry);
                                    Ps2Sub sub = new Ps2Sub(Ps2BinFile, Ps2TplFile, prefix);
                                    list.Add(sub);
                                }
                            }
                        }
                        ObjectModelPs2 modelPs2 = new ObjectModelPs2(jsonFileName, type, pathKey, list.ToArray());
                        m = modelPs2;
                    }
                    break;
                case ObjectModel.EType.GCWII:
                    {
                        List<GcWiiSub> list = new List<GcWiiSub>();
                        if (oObjectModel["GcWiiModelList"] != null)
                        {
                            JsonArray array = oObjectModel["GcWiiModelList"] as JsonArray ?? [];
                            foreach (JsonObject entry in array)
                            {
                                if (checkValidEntryGcWii(entry))
                                {
                                    string GcWiiBinFile = Utils.FixPath(entry["GcWiiBinFile"].ToString());
                                    string GcWiiTplFile = Utils.FixPath(entry["GcWiiTplFile"].ToString());
                                    PreFix prefix = GetPreFix(entry);
                                    GcWiiSub sub = new GcWiiSub(GcWiiBinFile, GcWiiTplFile, prefix);
                                    list.Add(sub);
                                }
                            }
                        }
                        ObjectModelGcWii modelGcWii = new ObjectModelGcWii(jsonFileName, type, pathKey, list.ToArray());
                        m = modelGcWii;
                    }
                    break;
                case ObjectModel.EType.X360:
                case ObjectModel.EType.PS3:
                case ObjectModel.EType.PS4NS:
                case ObjectModel.EType.UHD:
                    {
                        string PackPathKey = pathKey;
                        if (oObjectModel["PackPathKey"] != null)
                        {
                            PackPathKey = oObjectModel["PackPathKey"].ToString();
                        }

                        string PackFolder = "";
                        if (oObjectModel["PackFolder"] != null)
                        {
                            PackFolder = Utils.FixPath(oObjectModel["PackFolder"].ToString());
                        }

                        List<UhdSub> list = new List<UhdSub>();
                        if (oObjectModel["UhdModelList"] != null)
                        {
                            JsonArray array = oObjectModel["UhdModelList"] as JsonArray ?? [];
                            foreach (JsonObject entry in array)
                            {
                                if (checkValidEntryUhd(entry))
                                {
                                    string UhdBinFile = Utils.FixPath(entry["UhdBinFile"].ToString());
                                    string UhdTplFile = Utils.FixPath(entry["UhdTplFile"].ToString());
                                    PreFix prefix = GetPreFix(entry);
                                    UhdSub sub = new UhdSub(UhdBinFile, UhdTplFile, prefix);
                                    list.Add(sub);
                                }
                            }
                        }
                        ObjectModelUhd modelUhd = new ObjectModelUhd(jsonFileName, type, pathKey, PackPathKey, PackFolder, list.ToArray());
                        m = modelUhd;
                    }
                    break;
                case ObjectModel.EType.NULL:
                default:
                    break;
            }

            return m;
        }

    }
}
