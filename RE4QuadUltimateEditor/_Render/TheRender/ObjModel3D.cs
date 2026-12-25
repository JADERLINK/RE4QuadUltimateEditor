using System;
using System.Collections.Generic;
using System.Linq;
using Re4QuadSRC;
using Re4QuadShaders;
using System.IO;
using OpenTK.Graphics.OpenGL4;
using JADERLINK_MODEL_VIEWER.src.Nodes;
using ViewerBase;
using OpenTK.Mathematics;
using SimpleEndianBinaryIO;
using Re4QuadJSON;

namespace NsTheRender
{
    public class ObjModel3D(ModelGroup modelGroup, ModelNodeGroup mng, TexturePackNodeGroup tpng)
    {
        public static bool RenderTextures = true;
        public static bool RenderWireframe = false;
        public static bool RenderNormals = false;
        public static bool RenderOnlyFrontFace = false;
        public static bool RenderVertexColor = true;
        public static bool RenderAlphaChannel = true;
        public static bool LoadTextureLinear = true;

        private BoundingBoxLimit boundingBox = new BoundingBoxLimit(Vector3.Zero, Vector3.Zero);
        private readonly Dictionary<string, PreFix> preFixs = new Dictionary<string, PreFix>();
        private string[] ObjNameOrder = [];
        private readonly Dictionary<string, SimpleTexRef> meshTexRef = new Dictionary<string, SimpleTexRef>();

        private readonly ModelGroup modelGroup = modelGroup;
        private readonly ModelNodeGroup mng = mng;
        private readonly TexturePackNodeGroup tpng = tpng;

        /// <summary>
        /// carrega obj model
        /// </summary>
        /// <param name="jsonFile">caminho completo para o arquivo json</param>
        public string LoadModelObject(string jsonFile)
        {
            ObjectModel objModel = null;
            try
            {
                objModel = ObjectModelFile.ParseFromFile(jsonFile);
            }
            catch (Exception)
            {
            }

            if (objModel is ObjectModel2007 objmodel2007)
            {
                Load2007(objmodel2007);
            }
            else if (objModel is ObjectModelUhd objmodelUhd)
            {
                LoadUHD(objmodelUhd);
            }
            else if (objModel is ObjectModelPs2 objmodelPs2)
            {
                LoadPS2(objmodelPs2);
            }
            else if (objModel is ObjectModelGcWii objmodelGcWii)
            {
                LoadGCWII(objmodelGcWii);
            }

            CalculateBoundingBoxLimit();

            return ObjNameOrder.Length > 0 ? objModel?.JsonFileName : null;
        }

        private void Load2007(ObjectModel2007 objmodel2007)
        {
            string BaseDirectory = "";
            if (DataBase.DirectoryDic.ContainsKey(objmodel2007.PathKey))
            {
                BaseDirectory = DataBase.DirectoryDic[objmodel2007.PathKey];
            }

            List<string> pmdOrder = new List<string>();

            foreach (var sub in objmodel2007.List)
            {
                string modelFullPath = Path.Combine(BaseDirectory, sub.PmdFile);
                string FileID = Path.GetFileName(sub.PmdFile).ToUpperInvariant();

                pmdOrder.Add(FileID);

                if (File.Exists(modelFullPath))
                {
                    RE4_2007_MODEL_VIEWER.src.LoadPmdModel loadPmdModel = new RE4_2007_MODEL_VIEWER.src.LoadPmdModel(modelGroup, mng, tpng);
                    loadPmdModel.LoadPMD(modelFullPath);
                    if (!preFixs.ContainsKey(FileID))
                    {
                        preFixs.Add(FileID, sub.PreFix);
                    }
                }             
            }

            List<string> ObjNameOrderList = new List<string>();

            foreach (var FileID in pmdOrder)
            {
                if (modelGroup.Objects.ContainsKey(FileID))
                {
                    ObjNameOrderList.Add(FileID);

                    foreach (var MeshName in modelGroup.Objects[FileID].MeshNames)
                    {
                        meshTexRef.Add(MeshName, new SimpleTexRef(MeshName, modelGroup));
                    }
                }
            }

            ObjNameOrder = ObjNameOrderList.ToArray();
            GC.Collect();
        }

        private void LoadUHD(ObjectModelUhd objmodelUhd)
        {
            bool IsPS4NS = objmodelUhd.Type == ObjectModel.EType.PS4NS;
            Endianness endianness = Endianness.LittleEndian;
            if (objmodelUhd.Type == ObjectModel.EType.X360 || objmodelUhd.Type == ObjectModel.EType.PS3) 
            {
                endianness = Endianness.BigEndian;
            }

            string BaseDirectory = "";
            if (DataBase.DirectoryDic.ContainsKey(objmodelUhd.PathKey))
            {
                BaseDirectory = DataBase.DirectoryDic[objmodelUhd.PathKey];
            }

            List<(string FileID_BIN, string FileID_TPL)> binTplOrder = new List<(string FileID_BIN, string FileID_TPL)>();

            foreach (var sub in objmodelUhd.List)
            {
                string modelFullPath = Path.Combine(BaseDirectory, sub.UhdBinFile);
                string FileID_BIN = sub.UhdBinFile.ToUpperInvariant();

                string tplFullPath = Path.Combine(BaseDirectory, sub.UhdTplFile);
                string FileID_TPL = sub.UhdTplFile.ToUpperInvariant();

                binTplOrder.Add((FileID_BIN, FileID_TPL));

                if (File.Exists(modelFullPath))
                {
                    LoadUhdBased.src.LoadUhdBinModel loadUhdBinModel = new LoadUhdBased.src.LoadUhdBinModel(modelGroup, mng, IsPS4NS, endianness);
                    loadUhdBinModel.LoadUhdBIN(modelFullPath, FileID_BIN);
                    if (!preFixs.ContainsKey(FileID_BIN))
                    {
                        preFixs.Add(FileID_BIN, sub.PreFix);
                    }
                }

                if (File.Exists(tplFullPath))
                {
                    LoadUhdBased.src.LoadUhdTpl loadUhdTpl = new LoadUhdBased.src.LoadUhdTpl(modelGroup, mng, IsPS4NS, endianness);
                    loadUhdTpl.LoadUhdTPL(tplFullPath, FileID_TPL);
                }

            }

            //associa o TPL com o BIN
            foreach (var item in binTplOrder)
            {
                if (modelGroup.MatLinkerDic.ContainsKey(item.FileID_BIN))
                {
                    modelGroup.MatLinkerDic[item.FileID_BIN].MatTexGroupName = item.FileID_TPL;
                }  
            }

            List<string> ObjNameOrderList = new List<string>();

            foreach (var item in binTplOrder)
            {
                if (modelGroup.Objects.ContainsKey(item.FileID_BIN))
                {
                    ObjNameOrderList.Add(item.FileID_BIN);

                    foreach (var MeshName in modelGroup.Objects[item.FileID_BIN].MeshNames)
                    {
                        meshTexRef.Add(MeshName, new SimpleTexRef(MeshName, modelGroup));
                    }
                }
            }

            ObjNameOrder = ObjNameOrderList.ToArray();

            //texturas
            HashSet<string> packIds = new HashSet<string>();
            Dictionary<string, List<int>> packId_texId = new Dictionary<string, List<int>>();

            foreach (var item in binTplOrder)
            {
                if (modelGroup.MatTexGroupDic.ContainsKey(item.FileID_TPL))
                {
                    foreach (var i2 in modelGroup.MatTexGroupDic[item.FileID_TPL].MatTexDic.Values)
                    {
                        var split = i2.TextureName.Split('/');
                        string packID = split[0];
                        packIds.Add(packID);

                        int texId = int.Parse(split[1],System.Globalization.NumberStyles.Integer , System.Globalization.CultureInfo.InvariantCulture);
                        if (packId_texId.ContainsKey(packID))
                        {
                            packId_texId[packID].Add(texId);
                        }
                        else 
                        {
                            packId_texId.Add(packID,new List<int> { texId });
                        }
                    }
                }
            }

            string PackBaseDirectory = "";
            if (DataBase.DirectoryDic.ContainsKey(objmodelUhd.PackPathKey))
            {
                PackBaseDirectory = DataBase.DirectoryDic[objmodelUhd.PackPathKey];
            }

            if (endianness == Endianness.BigEndian) //X360 or PS3
            {
                bool isPs3 = objmodelUhd.Type == ObjectModel.EType.PS3;
                RE4_X360PS3_MODEL_VIEWER.src.LoadX360PS3PackCustomQuad loadPack = new RE4_X360PS3_MODEL_VIEWER.src.LoadX360PS3PackCustomQuad(modelGroup, tpng, isPs3);
                foreach (var item in packIds)
                {
                    var Packyz2Filepath = Path.Combine(PackBaseDirectory, objmodelUhd.PackFolder, item + ".pack.yz2");
                    var PackFilepath = Path.Combine(PackBaseDirectory, objmodelUhd.PackFolder, item + ".pack");

                    if (File.Exists(PackFilepath))
                    {
                        loadPack.LoadPack(PackFilepath, packId_texId[item].ToArray());
                    }
                    else if (File.Exists(Packyz2Filepath))
                    {
                        loadPack.LoadPack(Packyz2Filepath, packId_texId[item].ToArray());
                    }
                    
                }
            }
            else if (IsPS4NS == false) // UHD
            {
                RE4_UHD_MODEL_VIEWER.src.LoadUhdPackCustomQuad loadUhdPack = new RE4_UHD_MODEL_VIEWER.src.LoadUhdPackCustomQuad(modelGroup, tpng);
                foreach (var item in packIds)
                {
                    var Packyz2Filepath = Path.Combine(PackBaseDirectory, objmodelUhd.PackFolder, item + ".pack.yz2");
                    var PackFilepath = Path.Combine(PackBaseDirectory, objmodelUhd.PackFolder, item + ".pack");

                    if (File.Exists(Packyz2Filepath))
                    {
                        loadUhdPack.LoadPack(Packyz2Filepath, packId_texId[item].ToArray());
                    }
                    else if (File.Exists(PackFilepath))
                    {
                        loadUhdPack.LoadPack(PackFilepath, packId_texId[item].ToArray());
                    }
                }
            }
            else // PS4NS
            {
                RE4_PS4NS_MODEL_VIEWER.src.LoadPs4NsPackCustomQuad loadPack = new RE4_PS4NS_MODEL_VIEWER.src.LoadPs4NsPackCustomQuad(modelGroup, tpng);
                foreach (var item in packIds)
                {
                    var PackFilepath = Path.Combine(PackBaseDirectory, objmodelUhd.PackFolder, item + ".pack");
                    if (File.Exists(PackFilepath))
                    {
                        loadPack.LoadPack(PackFilepath, packId_texId[item].ToArray());
                    }
                }
            }
            GC.Collect();
        }

        private void LoadPS2(ObjectModelPs2 objmodelPs2)
        {
            string BaseDirectory = "";
            if (DataBase.DirectoryDic.ContainsKey(objmodelPs2.PathKey))
            {
                BaseDirectory = DataBase.DirectoryDic[objmodelPs2.PathKey];
            }

            List<(string FileID_BIN, string FileID_TPL)> binTplOrder = new List<(string FileID_BIN, string FileID_TPL)>();

            foreach (var sub in objmodelPs2.List)
            {
                string modelFullPath = Path.Combine(BaseDirectory, sub.Ps2BinFile);
                string FileID_BIN = sub.Ps2BinFile.ToUpperInvariant();

                string tplFullPath = Path.Combine(BaseDirectory, sub.Ps2TplFile);
                string FileID_TPL = sub.Ps2TplFile.ToUpperInvariant();

                binTplOrder.Add((FileID_BIN, FileID_TPL));

                if (File.Exists(modelFullPath))
                {
                    RE4_PS2_MODEL_VIEWER.src.LoadPs2BinModel loadBinModel = new RE4_PS2_MODEL_VIEWER.src.LoadPs2BinModel(modelGroup, mng);
                    loadBinModel.LoadPs2BIN(modelFullPath, FileID_BIN);
                    if (!preFixs.ContainsKey(FileID_BIN))
                    {
                        preFixs.Add(FileID_BIN, sub.PreFix);
                    }
                }

                if (File.Exists(tplFullPath))
                {
                    RE4_PS2_MODEL_VIEWER.src.LoadPs2Tpl loadTpl = new RE4_PS2_MODEL_VIEWER.src.LoadPs2Tpl(modelGroup, mng);
                    loadTpl.LoadPs2TPL(tplFullPath, FileID_TPL);

                }
            }

            //associa o TPL com o BIN
            foreach (var item in binTplOrder)
            {
                if (modelGroup.MatLinkerDic.ContainsKey(item.FileID_BIN))
                {
                    modelGroup.MatLinkerDic[item.FileID_BIN].MatTexGroupName = item.FileID_TPL;
                }
            }


            List<string> ObjNameOrderList = new List<string>();

            foreach (var item in binTplOrder)
            {
                if (modelGroup.Objects.ContainsKey(item.FileID_BIN))
                {
                    ObjNameOrderList.Add(item.FileID_BIN);

                    foreach (var MeshName in modelGroup.Objects[item.FileID_BIN].MeshNames)
                    {
                        meshTexRef.Add(MeshName, new SimpleTexRef(MeshName, modelGroup));
                    }
                }
            }


            ObjNameOrder = ObjNameOrderList.ToArray();
            GC.Collect();
        }

        private void LoadGCWII(ObjectModelGcWii objmodelGcWii) 
        {
            string BaseDirectory = "";
            if (DataBase.DirectoryDic.ContainsKey(objmodelGcWii.PathKey))
            {
                BaseDirectory = DataBase.DirectoryDic[objmodelGcWii.PathKey];
            }

            List<(string FileID_BIN, string FileID_TPL)> binTplOrder = new List<(string FileID_BIN, string FileID_TPL)>();

            foreach (var sub in objmodelGcWii.List)
            {
                string modelFullPath = Path.Combine(BaseDirectory, sub.GcWiiBinFile);
                string FileID_BIN = sub.GcWiiBinFile.ToUpperInvariant();

                string tplFullPath = Path.Combine(BaseDirectory, sub.GcWiiTplFile);
                string FileID_TPL = sub.GcWiiTplFile.ToUpperInvariant();

                binTplOrder.Add((FileID_BIN, FileID_TPL));

                if (File.Exists(modelFullPath))
                {
                    RE4_GCWII_MODEL_VIEWER.src.LoadGcWiiBinModel loadBinModel = new RE4_GCWII_MODEL_VIEWER.src.LoadGcWiiBinModel(modelGroup, mng);
                    loadBinModel.LoadGcWiiBIN(modelFullPath, FileID_BIN);
                    if (!preFixs.ContainsKey(FileID_BIN))
                    {
                        preFixs.Add(FileID_BIN, sub.PreFix);
                    }
                }

                // TPL AQUI, QUANDO TIVER
            }

            //associa o TPL com o BIN
            foreach (var item in binTplOrder)
            {
                if (modelGroup.MatLinkerDic.ContainsKey(item.FileID_BIN))
                {
                    modelGroup.MatLinkerDic[item.FileID_BIN].MatTexGroupName = item.FileID_TPL;
                }
            }


            List<string> ObjNameOrderList = new List<string>();

            foreach (var item in binTplOrder)
            {
                if (modelGroup.Objects.ContainsKey(item.FileID_BIN))
                {
                    ObjNameOrderList.Add(item.FileID_BIN);

                    foreach (var MeshName in modelGroup.Objects[item.FileID_BIN].MeshNames)
                    {
                        meshTexRef.Add(MeshName, new SimpleTexRef(MeshName, modelGroup));
                    }
                }
            }


            ObjNameOrder = ObjNameOrderList.ToArray();
            GC.Collect();
        }

        public static void PreRender() 
        {
            if (RenderWireframe)
            {
                GL.Disable(EnableCap.CullFace);
                GL.CullFace(TriangleFace.FrontAndBack);
                GL.PolygonMode(TriangleFace.FrontAndBack, PolygonMode.Line);
            }
            else
            {
                GL.PolygonMode(TriangleFace.FrontAndBack, PolygonMode.Fill);

                if (RenderOnlyFrontFace)
                {
                    GL.Enable(EnableCap.CullFace);
                    GL.CullFace(TriangleFace.Front);
                }
                else
                {
                    GL.CullFace(TriangleFace.FrontAndBack);
                    GL.Disable(EnableCap.CullFace);
                }
            }

            GL.FrontFace(FrontFaceDirection.Cw);

            GL.Enable(EnableCap.Blend);
            GL.BlendFuncSeparate(BlendingFactorSrc.SrcAlpha, BlendingFactorDest.OneMinusSrcAlpha, BlendingFactorSrc.One, BlendingFactorDest.OneMinusSrcAlpha);
        }

        public static void PreRenderStep2() 
        {
            DataShader.Shader_ObjModel.Use();

            if (RenderNormals)
            {
                DataShader.Shader_ObjModel.SetInt("EnableNormals", 1);
            }
            else
            {
                DataShader.Shader_ObjModel.SetInt("EnableNormals", 0);
            }

            if (RenderVertexColor)
            {
                DataShader.Shader_ObjModel.SetInt("EnableVertexColors", 1);
            }
            else
            {
                DataShader.Shader_ObjModel.SetInt("EnableVertexColors", 0);
            }

            if (RenderAlphaChannel)
            {
                DataShader.Shader_ObjModel.SetInt("EnableAlphaChannel", 1);
            }
            else
            {
                DataShader.Shader_ObjModel.SetInt("EnableAlphaChannel", 0);
            }
        }

        public static void PreRenderStep3()
        {
            DataShader.Shader_ObjModelPlus.Use();

            if (RenderNormals)
            {
                DataShader.Shader_ObjModelPlus.SetInt("EnableNormals", 1);
            }
            else
            {
                DataShader.Shader_ObjModelPlus.SetInt("EnableNormals", 0);
            }

            if (RenderVertexColor)
            {
                DataShader.Shader_ObjModelPlus.SetInt("EnableVertexColors", 1);
            }
            else
            {
                DataShader.Shader_ObjModelPlus.SetInt("EnableVertexColors", 0);
            }

            if (RenderAlphaChannel)
            {
                DataShader.Shader_ObjModelPlus.SetInt("EnableAlphaChannel", 1);
            }
            else
            {
                DataShader.Shader_ObjModelPlus.SetInt("EnableAlphaChannel", 0);
            }
        }

        public void Render(RspFix obj)
        {
            DataShader.Shader_ObjModel.Use();
            DataShader.Shader_ObjModel.SetVector4("matColor", Vector4.One);

            DataShader.WhiteTexture.Use(TextureUnit.Texture0);
            DataShader.WhiteTexture.Use(TextureUnit.Texture1);

            DataShader.Shader_ObjModel.SetMatrix4("RspFixRotation", obj.Rotation);
            DataShader.Shader_ObjModel.SetVector3("RspFixScale", obj.Scale);
            DataShader.Shader_ObjModel.SetVector3("RspFixPosition", obj.Position);

            //lista de modelos
            foreach (var modelID in ObjNameOrder)
            {
                //modelo
                if (preFixs.ContainsKey(modelID))
                {
                    DataShader.Shader_ObjModel.SetMatrix4("mRotation", preFixs[modelID].GetRotation());
                    DataShader.Shader_ObjModel.SetVector3("mScale", preFixs[modelID].Scale);
                    DataShader.Shader_ObjModel.SetVector3("mPosition", preFixs[modelID].Position);
                }
                else
                {
                    DataShader.Shader_ObjModel.SetMatrix4("mRotation", Matrix4.Identity);
                    DataShader.Shader_ObjModel.SetVector3("mScale", Vector3.One);
                    DataShader.Shader_ObjModel.SetVector3("mPosition", Vector3.Zero);
                }

                foreach (var item in modelGroup.Objects[modelID].MeshNames)
                {
                    //chamadas da textura
                    var mesh = modelGroup.MeshParts[item];
                    var material = modelGroup.MaterialGroupDic[modelID].MaterialsDic[mesh.MaterialRef];

                    if (RenderTextures)
                    {
                        DataShader.Shader_ObjModel.SetVector4("matColor", material.MatColor);
                        DataShader.WhiteTexture.Use(TextureUnit.Texture0);
                        DataShader.WhiteTexture.Use(TextureUnit.Texture1);
                        meshTexRef[item]?.SetTex();
                    }

                    mesh.Render();
                }
            }

        }

        public void Render(RspFix entry, RspFix group)
        {
            DataShader.Shader_ObjModelPlus.Use();
            DataShader.Shader_ObjModelPlus.SetVector4("matColor", Vector4.One);

            DataShader.WhiteTexture.Use(TextureUnit.Texture0);
            DataShader.WhiteTexture.Use(TextureUnit.Texture1);

            DataShader.Shader_ObjModelPlus.SetMatrix4("RspFixRotation", entry.Rotation);
            DataShader.Shader_ObjModelPlus.SetVector3("RspFixScale", entry.Scale);
            DataShader.Shader_ObjModelPlus.SetVector3("RspFixPosition", entry.Position);

            DataShader.Shader_ObjModelPlus.SetMatrix4("RspFix2Rotation", group.Rotation);
            DataShader.Shader_ObjModelPlus.SetVector3("RspFix2Scale", group.Scale);
            DataShader.Shader_ObjModelPlus.SetVector3("RspFix2Position", group.Position);

            //lista de modelos
            foreach (var modelID in ObjNameOrder)
            {
                //modelo
                if (preFixs.ContainsKey(modelID))
                {
                    DataShader.Shader_ObjModelPlus.SetMatrix4("mRotation", preFixs[modelID].GetRotation());
                    DataShader.Shader_ObjModelPlus.SetVector3("mScale", preFixs[modelID].Scale);
                    DataShader.Shader_ObjModelPlus.SetVector3("mPosition", preFixs[modelID].Position);
                }
                else
                {
                    DataShader.Shader_ObjModelPlus.SetMatrix4("mRotation", Matrix4.Identity);
                    DataShader.Shader_ObjModelPlus.SetVector3("mScale", Vector3.One);
                    DataShader.Shader_ObjModelPlus.SetVector3("mPosition", Vector3.Zero);
                }

                foreach (var item in modelGroup.Objects[modelID].MeshNames)
                {
                    //chamadas da textura
                    var mesh = modelGroup.MeshParts[item];
                    var material = modelGroup.MaterialGroupDic[modelID].MaterialsDic[mesh.MaterialRef];

                    if (RenderTextures)
                    {
                        DataShader.Shader_ObjModelPlus.SetVector4("matColor", material.MatColor);
                        DataShader.WhiteTexture.Use(TextureUnit.Texture0);
                        DataShader.WhiteTexture.Use(TextureUnit.Texture1);
                        meshTexRef[item]?.SetTex();
                    }

                    mesh.Render();
                }
            }

        }

        public static void PosRender() 
        {
            GL.Disable(EnableCap.Blend);
        }

        private void CalculateBoundingBoxLimit() 
        {
            PreFix nullPreFix = new PreFix();
            nullPreFix.Angle = Vector3.Zero;
            nullPreFix.Position = Vector3.Zero;
            nullPreFix.Scale = Vector3.One;

            Dictionary<Boundary, Vector3> boundary = new Dictionary<Boundary, Vector3>();
            if (ObjNameOrder.Length > 0)
            {
                var first = modelGroup.Objects.Where(x => x.Key == ObjNameOrder[0]).FirstOrDefault();
                var prefix = preFixs.TryGetValue(first.Key, out PreFix value1) ? value1 : nullPreFix;
                var max = ((new Vector4(first.Value.MaxBoundary, 1) * prefix.GetRotation()) * new Vector4(prefix.Scale, 1)) + new Vector4(prefix.Position, 0);
                var min = ((new Vector4(first.Value.MinBoundary, 1) * prefix.GetRotation()) * new Vector4(prefix.Scale, 1)) + new Vector4(prefix.Position, 0);

                if (max.X < min.X)
                {
                    float temp = max.X;
                    max.X = min.X;
                    min.X = temp;
                }

                if (max.Y < min.Y)
                {
                    float temp = max.Y;
                    max.Y = min.Y;
                    min.Y = temp;
                }

                if (max.Z < min.Z)
                {
                    float temp = max.Z;
                    max.Z = min.Z;
                    min.Z = temp;
                }

                boundary.Add(Boundary.max, max.Xyz);
                boundary.Add(Boundary.min, min.Xyz);

                foreach (var objName in ObjNameOrder)
                {
                    var second = modelGroup.Objects.Where(x => x.Key == objName).FirstOrDefault();
                    var sprefix = preFixs.TryGetValue(second.Key, out PreFix value2) ? value2 : nullPreFix;
                    var smax = ((new Vector4(second.Value.MaxBoundary, 1) * sprefix.GetRotation()) * new Vector4(sprefix.Scale, 1)) + new Vector4(sprefix.Position, 0);
                    var smin = ((new Vector4(second.Value.MinBoundary, 1) * sprefix.GetRotation()) * new Vector4(sprefix.Scale, 1)) + new Vector4(sprefix.Position, 0);

                    if (smax.X < smin.X)
                    {
                        float temp = smax.X;
                        smax.X = smin.X;
                        smin.X = temp;
                    }

                    if (smax.Y < smin.Y)
                    {
                        float temp = smax.Y;
                        smax.Y = smin.Y;
                        smin.Y = temp;
                    }

                    if (smax.Z < smin.Z)
                    {
                        float temp = smax.Z;
                        smax.Z = smin.Z;
                        smin.Z = temp;
                    }

                    //max
                    if (boundary[Boundary.max].X < smax.X)
                    {
                        var v = boundary[Boundary.max];
                        v.X = smax.X;
                        boundary[Boundary.max] = v;
                    }

                    if (boundary[Boundary.max].Y < smax.Y)
                    {
                        var v = boundary[Boundary.max];
                        v.Y = smax.Y;
                        boundary[Boundary.max] = v;
                    }

                    if (boundary[Boundary.max].Z < smax.Z)
                    {
                        var v = boundary[Boundary.max];
                        v.Z = smax.Z;
                        boundary[Boundary.max] = v;
                    }

                    //min
                    if (boundary[Boundary.min].X > smin.X)
                    {
                        var v = boundary[Boundary.min];
                        v.X = smin.X;
                        boundary[Boundary.min] = v;
                    }

                    if (boundary[Boundary.min].Y > smin.Y)
                    {
                        var v = boundary[Boundary.min];
                        v.Y = smin.Y;
                        boundary[Boundary.min] = v;
                    }

                    if (boundary[Boundary.min].Z > smin.Z)
                    {
                        var v = boundary[Boundary.min];
                        v.Z = smin.Z;
                        boundary[Boundary.min] = v;
                    }

                }
            }
            else 
            {
                boundary.Add(Boundary.max, Vector3.One);
                boundary.Add(Boundary.min, -Vector3.One);
            }

            boundingBox = new BoundingBoxLimit(boundary[Boundary.min], boundary[Boundary.max]);
        }

        public BoundingBoxLimit GetBoundingBoxLimit() 
        {
            return boundingBox;
        }

        private class SimpleTexRef
        {
            private readonly string MainTex = null;
            private readonly string AlfaTex = null;
            private readonly ModelGroup modelGroup;

            public SimpleTexRef(string meshName, ModelGroup modelGroup)
            {
                this.modelGroup = modelGroup;
                var mesh = modelGroup.MeshParts[meshName];
                var material = modelGroup.MaterialGroupDic[mesh.RefModelID].MaterialsDic[mesh.MaterialRef];
                var matTexGroupName = modelGroup.MatLinkerDic[mesh.RefModelID].MatTexGroupName;

                if (modelGroup.MatTexGroupDic.ContainsKey(matTexGroupName))
                {
                    var MatTexGroup = modelGroup.MatTexGroupDic[matTexGroupName];
                    if (MatTexGroup.MatTexDic.ContainsKey(material.DiffuseMatTex))
                    {
                        var matTex = MatTexGroup.MatTexDic[material.DiffuseMatTex];
                        MainTex = matTex.TextureName;
                    }

                    if (material.AsAlphaTex)
                    {
                        if (MatTexGroup.MatTexDic.ContainsKey(material.AlphaMatTex))
                        {
                            var matTex = MatTexGroup.MatTexDic[material.AlphaMatTex];
                            AlfaTex = matTex.TextureName;
                        }
                    }

                }

            }

            public void SetTex() 
            {
                if (MainTex != null && modelGroup.TextureRefDic.ContainsKey(MainTex))
                {
                    modelGroup.TextureRefDic[MainTex].Use(TextureUnit.Texture0);
                }

                if (AlfaTex != null && modelGroup.TextureRefDic.ContainsKey(AlfaTex))
                {
                    modelGroup.TextureRefDic[AlfaTex].Use(TextureUnit.Texture1);
                }
            }

        }
    }
}
