using GuiControl.Controls;
using JADERLINK_MODEL_VIEWER.src.Nodes;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using Re4QuadJSON;
using Re4QuadLangSRC;
using Re4QuadShaders;
using Re4QuadSRC;
using Re4ViewerRender;
using SimpleEndianBinaryIO;
using System;
using System.Collections.Generic;
using System.IO;
using ViewerBase;

namespace NsTheRender
{
    public class RoomSelectedObj
    {
        public static bool RenderTextures = true;
        public static bool RenderWireframe = false;
        public static bool RenderNormals = false;
        public static bool RenderOnlyFrontFace = false;
        public static bool RenderVertexColor = true;
        public static bool RenderAlphaChannel = true;
        public static bool LoadTextureLinear = true;

        private readonly RoomModel roomModel;
        private readonly RoomListObj mainListobj;

        public RoomListObj GetRoomListObj() 
        {
            return mainListobj;
        }

        public RoomModel GetRoomModel() 
        {
            return roomModel;
        }

        private ModelGroup modelGroup;
        private readonly ModelNodeGroup mng;
        private readonly TexturePackNodeGroup tpng;
        private readonly ScenarioNodeGroup sng;
        private readonly RenderOrder order;
        private readonly ModelNodeOrder modelNodeOrder;
        private readonly ExtraTreatedModelContainer extraContainer;

        public RoomSelectedObj(RoomModel roomModel, RoomListObj mainListobj) 
        {
            modelGroup = new ModelGroup();
            mng = new ModelNodeGroup();
            tpng = new TexturePackNodeGroup();
            sng = new ScenarioNodeGroup();
            order = new RenderOrder();
            modelNodeOrder = new ModelNodeOrder(mng);
            extraContainer = new ExtraTreatedModelContainer(modelGroup);

            this.roomModel = roomModel;
            this.mainListobj = mainListobj;

            try
            {
                Load(roomModel);
                ConsoleLog.Add($"{LangText.SelectRoom_ConsoleLog_SuccessfullyLoadedRoom}: {roomModel.Description}");
            }
            catch (Exception ex)
            {
                ConsoleLog.Add($"{LangText.SelectRoom_ConsoleLog_ErrorLoadingRoom}: {roomModel.Description}", LogType.ERROR);
                ConsoleLog.Add(ex);
            }
        }

        private void Load(RoomModel roomModel) 
        {
            TextureRef.LoadTextureLinear = LoadTextureLinear;

            if (roomModel is RoomModel2007 roomModel2007)
            {
                Load2007(roomModel2007);
            }
            else if (roomModel is RoomModelPs2 roomModelPS2)
            {
                LoadPS2(roomModelPS2);
            }
            else if (roomModel is RoomModelR100Uhd roomModelR100Uhd)
            {
                LoadR100UHD(roomModelR100Uhd);
            }
            else if (roomModel is RoomModelUhd roomModelUhd)
            {
                LoadUHD(roomModelUhd);
            }
            else if (roomModel is RoomModelGcWii roomModelGcWii)
            {
                LoadGcWii(roomModelGcWii);
            }
            else if (roomModel is RoomModelR100GcWii roomModelR100GcWii) 
            {
                LoadR100GcWii(roomModelR100GcWii);
            }
        }

        private void Load2007(RoomModel2007 roomModel2007) 
        {
            string BaseDirectory = "";
            if (DataBase.DirectoryDic.ContainsKey(roomModel2007.PathKey))
            {
                BaseDirectory = DataBase.DirectoryDic[roomModel2007.PathKey];
            }

            string smdPath = Path.Combine(BaseDirectory, roomModel2007.SmdFile);
            string smxPath = Path.Combine(BaseDirectory, roomModel2007.SmxFile);


            RE4_2007_MODEL_VIEWER.src.LoadScenarioSMD loadScenarioSMD = new RE4_2007_MODEL_VIEWER.src.LoadScenarioSMD(modelGroup, sng);
            loadScenarioSMD.LoadScenario(smdPath);

            JADERLINK_MODEL_VIEWER.src.LoadSMX loadSMX = new JADERLINK_MODEL_VIEWER.src.LoadSMX(modelGroup, sng, Endianness.LittleEndian, true);
            loadSMX.LoadSmx(smxPath);

            // parte que carrega os pmds

            int SmdAmount = modelGroup.SmdGroup?.SmdEntries?.Count ?? 0;

            RE4_2007_MODEL_VIEWER.src.LoadPmdModel loadPmdModel = new RE4_2007_MODEL_VIEWER.src.LoadPmdModel(modelGroup, mng, tpng);
            loadPmdModel.ExternalAddTreatedModel = extraContainer.AddTreatedModel;

            for (int i = 0; i < SmdAmount; i++)
            {
                string PmdPath = Path.Combine(BaseDirectory, roomModel2007.PmdFolder, roomModel2007.PmdBaseName + "_" + i.ToString("D3") + ".pmd");
                if (File.Exists(PmdPath))
                {
                    loadPmdModel.LoadPMD(PmdPath);
                }
            }

            //ordem
            modelNodeOrder.GetNodeOrder();
            order.ToOrder(ref modelGroup, modelNodeOrder.NodeOrder);
        }

        private void LoadPS2(RoomModelPs2 roomModelPS2)
        {
            string BaseDirectory = "";
            if (DataBase.DirectoryDic.ContainsKey(roomModelPS2.PathKey))
            {
                BaseDirectory = DataBase.DirectoryDic[roomModelPS2.PathKey];
            }

            string smdPath = Path.Combine(BaseDirectory, roomModelPS2.SmdFile);
            string smxPath = Path.Combine(BaseDirectory, roomModelPS2.SmxFile);

            RE4_PS2_MODEL_VIEWER.src.LoadPs2ScenarioSMD loadScenarioSMD = new RE4_PS2_MODEL_VIEWER.src.LoadPs2ScenarioSMD(modelGroup, sng);
            loadScenarioSMD.ExternalAddTreatedModel = extraContainer.AddTreatedModel;
            loadScenarioSMD.LoadScenario(smdPath);

            JADERLINK_MODEL_VIEWER.src.LoadSMX loadSMX = new JADERLINK_MODEL_VIEWER.src.LoadSMX(modelGroup, sng, Endianness.LittleEndian, true);
            loadSMX.LoadSmx(smxPath);

            //ordem
            modelNodeOrder.GetNodeOrder();
            order.ToOrder(ref modelGroup, modelNodeOrder.NodeOrder);
        }

        private void LoadGcWii(RoomModelGcWii roomModelGcWii) 
        {
            string BaseDirectory = "";
            if (DataBase.DirectoryDic.ContainsKey(roomModelGcWii.PathKey))
            {
                BaseDirectory = DataBase.DirectoryDic[roomModelGcWii.PathKey];
            }

            string smdPath = Path.Combine(BaseDirectory, roomModelGcWii.SmdFile);
            string smxPath = Path.Combine(BaseDirectory, roomModelGcWii.SmxFile);

            RE4_GCWII_MODEL_VIEWER.src.LoadGcWiiScenarioSMD loadScenarioSMD = new RE4_GCWII_MODEL_VIEWER.src.LoadGcWiiScenarioSMD(modelGroup, sng);
            loadScenarioSMD.ExternalAddTreatedModel = extraContainer.AddTreatedModel;
            loadScenarioSMD.LoadScenario(smdPath);

            JADERLINK_MODEL_VIEWER.src.LoadSMX loadSMX = new JADERLINK_MODEL_VIEWER.src.LoadSMX(modelGroup, sng, Endianness.BigEndian, false);
            loadSMX.LoadSmx(smxPath);

            //ordem
            modelNodeOrder.GetNodeOrder();
            order.ToOrder(ref modelGroup, modelNodeOrder.NodeOrder);
        }

        private void LoadUHD(RoomModelUhd roomModelUhd)
        {
            bool IsPS4NS = roomModelUhd.Type == RoomModel.EType.PS4NS;
            Endianness endianness = Endianness.LittleEndian;
            if (roomModelUhd.Type == RoomModel.EType.X360 || roomModelUhd.Type == RoomModel.EType.PS3)
            {
                endianness = Endianness.BigEndian;
            }

            string BaseDirectory = "";
            if (DataBase.DirectoryDic.ContainsKey(roomModelUhd.PathKey))
            {
                BaseDirectory = DataBase.DirectoryDic[roomModelUhd.PathKey];
            }

            string smdPath = Path.Combine(BaseDirectory, roomModelUhd.SmdFile);
            string smxPath = Path.Combine(BaseDirectory, roomModelUhd.SmxFile);

            LoadUhdBased.src.LoadUhdScenarioSMD loadScenarioSMD = new LoadUhdBased.src.LoadUhdScenarioSMD(modelGroup, sng, IsPS4NS, endianness);
            loadScenarioSMD.ExternalAddTreatedModel = extraContainer.AddTreatedModel;
            loadScenarioSMD.LoadScenario(smdPath);

            JADERLINK_MODEL_VIEWER.src.LoadSMX loadSMX = new JADERLINK_MODEL_VIEWER.src.LoadSMX(modelGroup, sng, endianness, false);
            loadSMX.LoadSmx(smxPath);

            //texturas
            HashSet<string> packIds = new HashSet<string>();
            Dictionary<string, List<int>> packId_texId = new Dictionary<string, List<int>>();

            foreach (var i1 in modelGroup.MatTexGroupDic.Values)
            {
                foreach (var i2 in i1.MatTexDic.Values)
                {
                    var split = i2.TextureName.Split('/');
                    string packID = split[0];
                    packIds.Add(packID);

                    int texId = int.Parse(split[1], System.Globalization.NumberStyles.Integer, System.Globalization.CultureInfo.InvariantCulture);
                    if (packId_texId.ContainsKey(packID))
                    {
                        packId_texId[packID].Add(texId);
                    }
                    else
                    {
                        packId_texId.Add(packID, new List<int> { texId });
                    }
                }
            }

            if (endianness == Endianness.BigEndian) //X360 or PS3
            {
                bool isPs3 = roomModelUhd.Type == RoomModel.EType.PS3;
                RE4_X360PS3_MODEL_VIEWER.src.LoadX360PS3PackCustomQuad loadPack = new RE4_X360PS3_MODEL_VIEWER.src.LoadX360PS3PackCustomQuad(modelGroup, tpng, isPs3);
                foreach (var item in packIds)
                {
                    var Packyz2Filepath = Path.Combine(BaseDirectory, roomModelUhd.PackFolder, item + ".pack.yz2");
                    var PackFilepath = Path.Combine(BaseDirectory, roomModelUhd.PackFolder, item + ".pack");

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
                    var Packyz2Filepath = Path.Combine(BaseDirectory, roomModelUhd.PackFolder, item + ".pack.yz2");
                    var PackFilepath = Path.Combine(BaseDirectory, roomModelUhd.PackFolder, item + ".pack");

                    if (File.Exists(Packyz2Filepath))
                    {
                        loadUhdPack.LoadPack(Packyz2Filepath, packId_texId[item].ToArray());
                    }
                    if (File.Exists(PackFilepath))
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
                    var PackFilepath = Path.Combine(BaseDirectory, roomModelUhd.PackFolder, item + ".pack");
                    if (File.Exists(PackFilepath))
                    {
                        loadPack.LoadPack(PackFilepath, packId_texId[item].ToArray());
                    }
                }
            }


            //ordem
            modelNodeOrder.GetNodeOrder();
            order.ToOrder(ref modelGroup, modelNodeOrder.NodeOrder);
        }

        private void LoadR100UHD(RoomModelR100Uhd roomModelR100Uhd)
        {
            bool IsPS4NS = roomModelR100Uhd.Type == RoomModel.EType.R100PS4NS;
            Endianness endianness = Endianness.LittleEndian;
            if (roomModelR100Uhd.Type == RoomModel.EType.R100X360 || roomModelR100Uhd.Type == RoomModel.EType.R100PS3)
            {
                endianness = Endianness.BigEndian;
            }

            string BaseDirectory = "";
            if (DataBase.DirectoryDic.ContainsKey(roomModelR100Uhd.PathKey))
            {
                BaseDirectory = DataBase.DirectoryDic[roomModelR100Uhd.PathKey];
            }

            string smdPath = Path.Combine(BaseDirectory, roomModelR100Uhd.SmdFile);
            string SharedSmd = Path.Combine(BaseDirectory, roomModelR100Uhd.SharedSmd);
            string smxPath = Path.Combine(BaseDirectory, roomModelR100Uhd.SmxFile);

            int binCount = 0;
            int smdCount = 0;
            ModelLoaderNewAge.LoadUhdR100Custom loadScenarioSMD = new ModelLoaderNewAge.LoadUhdR100Custom(modelGroup, sng, IsPS4NS, endianness);
            loadScenarioSMD.ExternalAddTreatedModel = extraContainer.AddTreatedModel;
            loadScenarioSMD.LoadScenarioShared(SharedSmd, out binCount);


            int binPos = binCount;
            int SmdPos = smdCount;
            loadScenarioSMD.LoadScenarioParts(smdPath, -1, SmdPos, binPos, out smdCount, out binCount);

            int index = 0;
            foreach (var item in roomModelR100Uhd.DatSmd)
            {
                string datSmdPath = Path.Combine(BaseDirectory, item);

                binPos += binCount;
                SmdPos += smdCount;
                loadScenarioSMD.LoadScenarioParts(datSmdPath, index, SmdPos, binPos, out smdCount, out binCount);

                index++;
            }

            JADERLINK_MODEL_VIEWER.src.LoadSMX loadSMX = new JADERLINK_MODEL_VIEWER.src.LoadSMX(modelGroup, sng, endianness, false);
            loadSMX.LoadSmx(smxPath);

            //texturas
            HashSet<string> packIds = new HashSet<string>();
            Dictionary<string, List<int>> packId_texId = new Dictionary<string, List<int>>();

            foreach (var i1 in modelGroup.MatTexGroupDic.Values)
            {
                foreach (var i2 in i1.MatTexDic.Values)
                {
                    var split = i2.TextureName.Split('/');
                    string packID = split[0];
                    packIds.Add(packID);

                    int texId = int.Parse(split[1], System.Globalization.NumberStyles.Integer, System.Globalization.CultureInfo.InvariantCulture);
                    if (packId_texId.ContainsKey(packID))
                    {
                        packId_texId[packID].Add(texId);
                    }
                    else
                    {
                        packId_texId.Add(packID, new List<int> { texId });
                    }
                }
            }

            if (endianness == Endianness.BigEndian) //X360 or PS3
            {
                bool isPs3 = roomModelR100Uhd.Type == RoomModel.EType.R100PS3;
                RE4_X360PS3_MODEL_VIEWER.src.LoadX360PS3PackCustomQuad loadPack = new RE4_X360PS3_MODEL_VIEWER.src.LoadX360PS3PackCustomQuad(modelGroup, tpng, isPs3);
                foreach (var item in packIds)
                {
                    var Packyz2Filepath = Path.Combine(BaseDirectory, roomModelR100Uhd.PackFolder, item + ".pack.yz2");
                    var PackFilepath = Path.Combine(BaseDirectory, roomModelR100Uhd.PackFolder, item + ".pack");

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
                    var Packyz2Filepath = Path.Combine(BaseDirectory, roomModelR100Uhd.PackFolder, item + ".pack.yz2");
                    var PackFilepath = Path.Combine(BaseDirectory, roomModelR100Uhd.PackFolder, item + ".pack");

                    if (File.Exists(Packyz2Filepath))
                    {
                        loadUhdPack.LoadPack(Packyz2Filepath, packId_texId[item].ToArray());
                    }
                    if (File.Exists(PackFilepath))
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
                    var PackFilepath = Path.Combine(BaseDirectory, roomModelR100Uhd.PackFolder, item + ".pack");
                    if (File.Exists(PackFilepath))
                    {
                        loadPack.LoadPack(PackFilepath, packId_texId[item].ToArray());
                    }
                }
            }


            //ordem
            modelNodeOrder.GetNodeOrder();
            order.ToOrder(ref modelGroup, modelNodeOrder.NodeOrder);
        }

        private void LoadR100GcWii(RoomModelR100GcWii roomModelR100GcWii) 
        {
            string BaseDirectory = "";
            if (DataBase.DirectoryDic.ContainsKey(roomModelR100GcWii.PathKey))
            {
                BaseDirectory = DataBase.DirectoryDic[roomModelR100GcWii.PathKey];
            }

            string smdPath = Path.Combine(BaseDirectory, roomModelR100GcWii.SmdFile);
            string SharedSmd = Path.Combine(BaseDirectory, roomModelR100GcWii.SharedSmd);
            string smxPath = Path.Combine(BaseDirectory, roomModelR100GcWii.SmxFile);

            int binCount = 0;
            int smdCount = 0;
            ModelLoaderNewAge.LoadGcWiiR100Custom loadScenarioSMD = new ModelLoaderNewAge.LoadGcWiiR100Custom(modelGroup, sng);
            loadScenarioSMD.ExternalAddTreatedModel = extraContainer.AddTreatedModel;
            loadScenarioSMD.LoadScenarioShared(SharedSmd, out binCount);


            int binPos = binCount;
            int SmdPos = smdCount;
            loadScenarioSMD.LoadScenarioParts(smdPath, -1, SmdPos, binPos, out smdCount, out binCount);

            int index = 0;
            foreach (var item in roomModelR100GcWii.DatSmd)
            {
                string datSmdPath = Path.Combine(BaseDirectory, item);

                binPos += binCount;
                SmdPos += smdCount;
                loadScenarioSMD.LoadScenarioParts(datSmdPath, index, SmdPos, binPos, out smdCount, out binCount);

                index++;
            }

            JADERLINK_MODEL_VIEWER.src.LoadSMX loadSMX = new JADERLINK_MODEL_VIEWER.src.LoadSMX(modelGroup, sng, Endianness.BigEndian, false);
            loadSMX.LoadSmx(smxPath);

            //ordem
            modelNodeOrder.GetNodeOrder();
            order.ToOrder(ref modelGroup, modelNodeOrder.NodeOrder);
        }

        public void ClearGL() 
        {
            foreach (NodeItem i in mng.Nodes.List)
            {
                i.Responsibility.ReleaseResponsibilities();
            }

            foreach (NodeItem i in tpng.Nodes.List)
            {
                i.Responsibility.ReleaseResponsibilities();
            }

            foreach (NodeItem i in sng.Nodes.List)
            {
                i.Responsibility.ReleaseResponsibilities();
            }
        }

        public void Render_Solid() 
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

            DataShader.Shader_RoomSelectMode.Use();
            DataShader.Shader_RoomSelectMode.SetVector4("mColor", new Vector4(0, 0, 0, 1));
            DataShader.Shader_RoomSelectMode.SetMatrix4("mRotation", Matrix4.Identity);
            DataShader.Shader_RoomSelectMode.SetVector3("mScale", Vector3.One);
            DataShader.Shader_RoomSelectMode.SetVector3("mPosition", Vector3.Zero);

            //lista de modelos
            foreach (var item in order.MeshOrder)
            {
                //chamadas da textura
                var mesh = modelGroup.MeshParts[item.mesh];

                if (RenderWireframe == false && RenderOnlyFrontFace == true)
                {
                    if (item.smxEntry.FaceCulling == SmxFaceCulling.OnlyBack)
                    {
                        GL.Enable(EnableCap.CullFace);
                        GL.CullFace(TriangleFace.Back);
                    }
                    else if (item.smxEntry.FaceCulling == SmxFaceCulling.FrontAndBack)
                    {
                        GL.CullFace(TriangleFace.FrontAndBack);
                        GL.Disable(EnableCap.CullFace);
                    }
                    else // only front
                    {
                        GL.Enable(EnableCap.CullFace);
                        GL.CullFace(TriangleFace.Front);
                    }
                }

                //modelo
                DataShader.Shader_RoomSelectMode.SetMatrix4("mRotation", item.smdEntry.Fix.GetRotation());
                DataShader.Shader_RoomSelectMode.SetVector3("mScale", item.smdEntry.Fix.Scale);
                DataShader.Shader_RoomSelectMode.SetVector3("mPosition", item.smdEntry.Fix.Position);
                mesh.Render();
            }


        }

        public void Render()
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

            DataShader.Shader_Room.Use();
            DataShader.Shader_Room.SetMatrix4("mRotation", Matrix4.Identity);
            DataShader.Shader_Room.SetVector3("mScale", Vector3.One);
            DataShader.Shader_Room.SetVector3("mPosition", Vector3.Zero);
            DataShader.Shader_Room.SetVector4("matColor", Vector4.One);

            if (RenderNormals)
            {
                DataShader.Shader_Room.SetInt("EnableNormals", 1);
            }
            else
            {
                DataShader.Shader_Room.SetInt("EnableNormals", 0);
            }

            if (RenderVertexColor)
            {
                DataShader.Shader_Room.SetInt("EnableVertexColors", 1);
            }
            else
            {
                DataShader.Shader_Room.SetInt("EnableVertexColors", 0);
            }

            if (RenderAlphaChannel)
            {
                DataShader.Shader_Room.SetInt("EnableAlphaChannel", 1);
            }
            else
            {
                DataShader.Shader_Room.SetInt("EnableAlphaChannel", 0);
            }

            GL.Enable(EnableCap.Blend);
            GL.BlendFuncSeparate(BlendingFactorSrc.SrcAlpha, BlendingFactorDest.OneMinusSrcAlpha, BlendingFactorSrc.One, BlendingFactorDest.OneMinusSrcAlpha);

            //tex
            DataShader.WhiteTexture.Use(TextureUnit.Texture0);
            DataShader.WhiteTexture.Use(TextureUnit.Texture1);

            //lista de modelos
            foreach (var item in order.MeshOrder)
            {
                //chamadas da textura
                var mesh = modelGroup.MeshParts[item.mesh];
                var modelID = mesh.RefModelID;
                var material = modelGroup.MaterialGroupDic[modelID].MaterialsDic[mesh.MaterialRef];

                if (RenderTextures)
                {
                    DataShader.Shader_Room.SetVector4("matColor", material.MatColor);

                    DataShader.WhiteTexture.Use(TextureUnit.Texture0);
                    DataShader.WhiteTexture.Use(TextureUnit.Texture1);
                    {
                        var matTexGroupName = modelGroup.MatLinkerDic[modelID].MatTexGroupName;
                        if (modelGroup.MatTexGroupDic.ContainsKey(matTexGroupName))
                        {
                            var MatTexGroup = modelGroup.MatTexGroupDic[matTexGroupName];

                            if (MatTexGroup.MatTexDic.ContainsKey(material.DiffuseMatTex))
                            {
                                var matTex = MatTexGroup.MatTexDic[material.DiffuseMatTex];
                                if (modelGroup.TextureRefDic.ContainsKey(matTex.TextureName))
                                {
                                    var texture = modelGroup.TextureRefDic[matTex.TextureName];
                                    texture.Use(TextureUnit.Texture0);
                                }
                            }

                            if (material.AsAlphaTex)
                            {
                                if (MatTexGroup.MatTexDic.ContainsKey(material.AlphaMatTex))
                                {
                                    var matTex = MatTexGroup.MatTexDic[material.AlphaMatTex];
                                    if (modelGroup.TextureRefDic.ContainsKey(matTex.TextureName))
                                    {
                                        var texture = modelGroup.TextureRefDic[matTex.TextureName];
                                        texture.Use(TextureUnit.Texture1);
                                    }
                                }
                            }

                        }
                    }

                }

                if (RenderWireframe == false && RenderOnlyFrontFace == true)
                {
                    if (item.smxEntry.FaceCulling == SmxFaceCulling.OnlyBack)
                    {
                        GL.Enable(EnableCap.CullFace);
                        GL.CullFace(TriangleFace.Back);
                    }
                    else if (item.smxEntry.FaceCulling == SmxFaceCulling.FrontAndBack)
                    {
                        GL.CullFace(TriangleFace.FrontAndBack);
                        GL.Disable(EnableCap.CullFace);
                    }
                    else // only front
                    {
                        GL.Enable(EnableCap.CullFace);
                        GL.CullFace(TriangleFace.Front);
                    }
                }

                //modelo
                DataShader.Shader_Room.SetMatrix4("mRotation", item.smdEntry.Fix.GetRotation());
                DataShader.Shader_Room.SetVector3("mScale", item.smdEntry.Fix.Scale);
                DataShader.Shader_Room.SetVector3("mPosition", item.smdEntry.Fix.Position);
                mesh.Render();
            }

            GL.Disable(EnableCap.Blend);
        }

        public float DropToGround(Vector3 pos) 
        {
            return extraContainer.DropToGround(pos);
        }

        public ushort GetRoomId() 
        {
            return roomModel.HexID;
        }

        public void ChangeTextureType()
        {
            if (modelGroup?.TextureRefDic?.Values != null)
            {
                if (LoadTextureLinear)
                {
                    foreach (var item in modelGroup?.TextureRefDic?.Values)
                    {
                        item.SetLinear();
                    }
                }
                else
                {
                    foreach (var item in modelGroup?.TextureRefDic?.Values)
                    {
                        item.SetNearest();
                    }
                }
            }  
        }


        private sealed class ExtraTreatedModelContainer(ModelGroup modelGroup)
        {
            private readonly ModelGroup modelGroup = modelGroup;
            private readonly Dictionary<string, TreatedModel> treatedModels = new();
            private readonly Dictionary<int, CachedEntryTransform> transformCache = new();

            private readonly struct TransformSignature : IEquatable<TransformSignature>
            {
                public readonly Vector3 Position;
                public readonly Vector3 Scale;
                public readonly Vector3 Angle;

                public TransformSignature(PreFix fix)
                {
                    Position = fix.Position;
                    Scale = fix.Scale;
                    Angle = fix.Angle;
                }

                public bool Equals(TransformSignature other) =>
                    Position == other.Position && Scale == other.Scale && Angle == other.Angle;

                public override bool Equals(object obj) => obj is TransformSignature other && Equals(other);

                public override int GetHashCode() => HashCode.Combine(Position, Scale, Angle);
            }

            private sealed class CachedEntryTransform
            {
                public string ModelId = string.Empty;
                public TransformSignature Signature;
                public Matrix4 Rotation;
                public Vector3 Scale;
                public Vector3 Position;
                public Vector3 MinWorld;
                public Vector3 MaxWorld;
                public Vector3[] MeshMinWorld = [];
                public Vector3[] MeshMaxWorld = [];
            }

            public void AddTreatedModel(TreatedModel treatedModel)
            {
                if (treatedModel is null || string.IsNullOrEmpty(treatedModel.ModelID)) { return; }

                treatedModels.TryAdd(treatedModel.ModelID, treatedModel);
            }


            #region DropToGround
            public float DropToGround(Vector3 pos)
            {
                var entries = modelGroup?.SmdGroup?.SmdEntries;
                var binList = modelGroup?.ScenarioBinList;

                if (entries is null || binList is null || entries.Count == 0 || treatedModels.Count == 0)
                    return pos.Y;

                bool hasHit = false;
                float bestY = pos.Y;
                float bestScore = float.MaxValue;

                const float belowTolerance = 0.5f;
                const float ceilingLimit = 100.0f;

                Vector2 posXz = pos.Xz;

                foreach (var kvp in entries)
                {
                    SmdEntry entry = kvp.Value;
                    if (entry?.Fix is null)
                        continue;

                    int binId = entry.BIN_ID;
                    if (!binList.TryGetValue(binId, out string modelId) || string.IsNullOrEmpty(modelId))
                        continue;

                    if (!treatedModels.TryGetValue(modelId, out TreatedModel treated) || treated.Meshes is null)
                        continue;

                    CachedEntryTransform cached = GetOrUpdateCache(kvp.Key, entry.Fix, treated);

                    if (!ContainsXz(posXz, cached.MinWorld, cached.MaxWorld))
                        continue;

                    int meshCount = treated.Meshes.Count;
                    for (int im = 0; im < meshCount; im++)
                    {
                        if (im >= cached.MeshMinWorld.Length)
                            break;

                        if (!ContainsXz(posXz, cached.MeshMinWorld[im], cached.MeshMaxWorld[im]))
                            continue;

                        MeshPart mesh = treated.Meshes[im];
                        uint[] indexes = mesh.Indexes;
                        float[] vertices = mesh.Vertex;

                        if (indexes is null || vertices is null || vertices.Length < 3)
                            continue;

                        int indexLimit = Math.Min(mesh.IndexesLength, indexes.Length);
                        indexLimit -= indexLimit % 3;
                        if (indexLimit <= 0)
                            continue;

                        int numVertices = vertices.Length / 12;
                        if (numVertices <= 0)
                            continue;

                        for (int j = 0; j < indexLimit; j += 3)
                        {
                            uint i1 = indexes[j];
                            uint i2 = indexes[j + 1];
                            uint i3 = indexes[j + 2];

                            if (i1 >= numVertices || i2 >= numVertices || i3 >= numVertices)
                                continue;

                            int v1 = (int)(i1 * 12);
                            int v2 = (int)(i2 * 12);
                            int v3 = (int)(i3 * 12);

                            if (v1 + 2 >= vertices.Length || v2 + 2 >= vertices.Length || v3 + 2 >= vertices.Length)
                                continue;

                            Vector3 a = ApplyTransformations(vertices[v1], vertices[v1 + 1], vertices[v1 + 2], cached);
                            Vector3 b = ApplyTransformations(vertices[v2], vertices[v2 + 1], vertices[v2 + 2], cached);
                            Vector3 c = ApplyTransformations(vertices[v3], vertices[v3 + 1], vertices[v3 + 2], cached);

                            if (!PointInTriangle(posXz, a.Xz, b.Xz, c.Xz))
                                continue;

                            if (!TryBarryCentricY(a, b, c, pos.X, pos.Z, out float hitY))
                                continue;

                            if (hitY > pos.Y + ceilingLimit)
                                continue;

                            float diff = MathF.Abs(pos.Y - hitY);
                            // Prefere piso no nível ou logo abaixo do objeto antes de aceitar um teto próximo.
                            float score = hitY <= pos.Y + belowTolerance ? diff * 0.5f : diff;

                            if (!hasHit || score < bestScore)
                            {
                                hasHit = true;
                                bestScore = score;
                                bestY = hitY;
                            }
                        }
                    }
                }

                return hasHit ? bestY : pos.Y;
            }

            private CachedEntryTransform GetOrUpdateCache(int entryKey, PreFix fix, TreatedModel treated)
            {
                var sig = new TransformSignature(fix);

                if (transformCache.TryGetValue(entryKey, out CachedEntryTransform existing)
                    && existing.ModelId == treated.ModelID
                    && existing.Signature.Equals(sig))
                {
                    return existing;
                }

                Matrix4 rot = fix.GetRotation();
                Vector3 scale = fix.Scale;
                Vector3 pos = fix.Position;

                ComputeTransformedAabb(treated.MinBoundary, treated.MaxBoundary, rot, scale, pos, out Vector3 minWorld, out Vector3 maxWorld);

                int meshCount = treated.Meshes.Count;
                var meshMin = new Vector3[meshCount];
                var meshMax = new Vector3[meshCount];

                for (int i = 0; i < meshCount; i++)
                {
                    MeshPart mesh = treated.Meshes[i];
                    ComputeTransformedAabb(mesh.MinBoundary, mesh.MaxBoundary, rot, scale, pos, out meshMin[i], out meshMax[i]);
                }

                var created = new CachedEntryTransform
                {
                    ModelId = treated.ModelID,
                    Signature = sig,
                    Rotation = rot,
                    Scale = scale,
                    Position = pos,
                    MinWorld = minWorld,
                    MaxWorld = maxWorld,
                    MeshMinWorld = meshMin,
                    MeshMaxWorld = meshMax
                };

                transformCache[entryKey] = created;
                return created;
            }

            private static void ComputeTransformedAabb(
                Vector3 min,
                Vector3 max,
                Matrix4 rotation,
                Vector3 scale,
                Vector3 position,
                out Vector3 outMin,
                out Vector3 outMax)
            {
                outMin = new Vector3(float.PositiveInfinity);
                outMax = new Vector3(float.NegativeInfinity);

                for (int ix = 0; ix < 2; ix++)
                {
                    float x = ix == 0 ? min.X : max.X;
                    for (int iy = 0; iy < 2; iy++)
                    {
                        float y = iy == 0 ? min.Y : max.Y;
                        for (int iz = 0; iz < 2; iz++)
                        {
                            float z = iz == 0 ? min.Z : max.Z;
                            Vector3 corner = ApplyTransformations(x, y, z, rotation, scale, position);
                            outMin = Vector3.ComponentMin(outMin, corner);
                            outMax = Vector3.ComponentMax(outMax, corner);
                        }
                    }
                }
            }

            private static bool ContainsXz(Vector2 p, Vector3 min, Vector3 max) =>
                p.X >= min.X && p.X <= max.X && p.Y >= min.Z && p.Y <= max.Z;

            private static Vector3 ApplyTransformations(float x, float y, float z, CachedEntryTransform cached) =>
                ApplyTransformations(x, y, z, cached.Rotation, cached.Scale, cached.Position);

            private static Vector3 ApplyTransformations(float x, float y, float z, Matrix4 rotation, Vector3 scale, Vector3 position)
            {
                Vector4 temp = new Vector4(x, y, z, 1.0f);
                temp *= rotation;
                return new Vector3(
                    temp.X * scale.X + position.X,
                    temp.Y * scale.Y + position.Y,
                    temp.Z * scale.Z + position.Z);
            }

            private static bool PointInTriangle(Vector2 p, Vector2 p0, Vector2 p1, Vector2 p2)
            {
                float s = p0.Y * p2.X - p0.X * p2.Y + (p2.Y - p0.Y) * p.X + (p0.X - p2.X) * p.Y;
                float t = p0.X * p1.Y - p0.Y * p1.X + (p0.Y - p1.Y) * p.X + (p1.X - p0.X) * p.Y;

                if ((s < 0f) != (t < 0f))
                    return false;

                float area = -p1.Y * p2.X + p0.Y * (p2.X - p1.X) + p0.X * (p1.Y - p2.Y) + p1.X * p2.Y;
                if (area < 0.0f)
                {
                    s = -s;
                    t = -t;
                    area = -area;
                }

                const float eps = 1e-6f;
                return s >= -eps && t >= -eps && (s + t) <= area + eps;
            }

            private static bool TryBarryCentricY(Vector3 p1, Vector3 p2, Vector3 p3, float x, float z, out float y)
            {
                float det = (p2.Z - p3.Z) * (p1.X - p3.X) + (p3.X - p2.X) * (p1.Z - p3.Z);
                if (MathF.Abs(det) < 1e-6f)
                {
                    y = 0f;
                    return false;
                }

                float invDet = 1.0f / det;
                float l1 = ((p2.Z - p3.Z) * (x - p3.X) + (p3.X - p2.X) * (z - p3.Z)) * invDet;
                float l2 = ((p3.Z - p1.Z) * (x - p3.X) + (p1.X - p3.X) * (z - p3.Z)) * invDet;
                float l3 = 1.0f - l1 - l2;

                y = l1 * p1.Y + l2 * p2.Y + l3 * p3.Y;
                return float.IsFinite(y);
            }
            #endregion
        }
    }
}
