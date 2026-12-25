using Archives.AProject;
using Archives.ZMethods;
using Archives.ZNodes;
using Archives.ZNodes.TreeNode;
using OpenTK.Mathematics;
using Re4QuadJSON;
using Re4QuadLangSRC;
using Re4QuadSRC.Enums;
using SimpleEndianTypes;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using ViewerBase;

namespace Re4QuadSRC
{
    /// <summary>
    /// Metodos uteis para serem usados;
    /// </summary>
    public static class Utils
    {
        //o meu maior float
        public const float MyFloatMax = 1_000_000_000_000_000_000_000_000_000f;

        /// <summary>
        /// carrega os modelos 3d dos objetos ao iniciar o programa
        /// </summary>
        public static void StartLoadObjsModels()
        {
            ViewerBase.TextureRef.LoadTextureLinear = NsTheRender.ObjModel3D.LoadTextureLinear;

            DataBase.ItemsModels = new NsTheRender.ModelGroupConteiner(Consts.ItemsModelGroupName);
            var ItemsObjModelJsonPaths = DataBase.ItemsIDs.List
                .Where(x => x.Value.ObjectModel != null && x.Value.ObjectModel.Length > 0)
                .Select(x => Path.Combine(AppContext.BaseDirectory, Consts.ItemsDirectory, DataBase.ItemsIDs.Folder, x.Value.ObjectModel))
                .ToHashSet().ToArray();
            DataBase.ItemsModels.AddModelObjects(ItemsObjModelJsonPaths);


            DataBase.EtcModels = new NsTheRender.ModelGroupConteiner(Consts.EtcModelGroupName);
            var EtcModelsObjModelJsonPaths = DataBase.EtcModelIDs.List
               .Where(x => x.Value.ObjectModel != null && x.Value.ObjectModel.Length > 0)
               .Select(x => Path.Combine(AppContext.BaseDirectory, Consts.EtcModelsDirectory, DataBase.EtcModelIDs.Folder, x.Value.ObjectModel))
               .ToHashSet().ToArray();
            DataBase.EtcModels.AddModelObjects(EtcModelsObjModelJsonPaths);


            DataBase.EnemiesModels = new NsTheRender.ModelGroupConteiner(Consts.EnemiesModelGroupName);
            var EnemiesObjModelJsonPaths = DataBase.EnemiesIDs.List
              .Where(x => x.Value.ObjectModel != null && x.Value.ObjectModel.Length > 0)
              .Select(x => Path.Combine(AppContext.BaseDirectory, Consts.EnemiesDirectory, DataBase.EnemiesIDs.Folder, x.Value.ObjectModel))
              .ToHashSet().ToArray();
            DataBase.EnemiesModels.AddModelObjects(EnemiesObjModelJsonPaths);


            DataBase.QuadCustomModels = new NsTheRender.ModelGroupConteiner(Consts.QuadCustomModelGroupName);
            var QuadCustomObjModelJsonPaths = DataBase.QuadCustomIDs.List
                .Where(x => x.Value.ObjectModel != null && x.Value.ObjectModel.Length > 0)
                .Select(x => Path.Combine(AppContext.BaseDirectory, Consts.QuadCustomDirectory, DataBase.QuadCustomIDs.Folder, x.Value.ObjectModel))
                .ToHashSet().ToArray();
            DataBase.QuadCustomModels.AddModelObjects(QuadCustomObjModelJsonPaths);



            DataBase.InternalModels = new NsTheRender.ModelGroupConteiner(Consts.InternalModelGroupName);
            var InternalObjModelJsonPaths = (new List<string> {
            Consts.ModelKeyAshleyPoint,
            Consts.ModelKeyGrappleGunPoint,
            Consts.ModelKeyLadderError,
            Consts.ModelKeyLadderObj,
            Consts.ModelKeyLadderPoint,
            Consts.ModelKeyLocalTeleportationPoint,
            Consts.ModelKeyWarpPoint,
            Consts.ModelKey_ESE_Point,
            Consts.ModelKey_EMI_Point,
            Consts.ModelKey_LIT_Point,
            Consts.ModelKey_EFF_EntryPoint,
            Consts.ModelKey_EFF_GroupPoint,
            Consts.ModelKey_EFF_Table9,
            Consts.ModelKeyQuadCustomPoint,
            Consts.ModelKey_NO_MODEL
            })
             .Select(x => Path.Combine(AppContext.BaseDirectory, Consts.InternalModelsDirectory, x)).ToHashSet().ToArray();
            DataBase.InternalModels.AddModelObjects(InternalObjModelJsonPaths);

            //int finish = 0;
        }


        /// <summary>
        /// carrega as lista de ObjInfo ao iniciar o programa
        /// </summary>
        public static void StartLoadObjsInfoLists() 
        {
            DataBase.ItemsIDs = new ObjectInfoList(Consts.NameNull, Consts.NameNull, Consts.NameNull, []);
            DataBase.EtcModelIDs = new ObjectInfoList(Consts.NameNull, Consts.NameNull, Consts.NameNull, []);
            DataBase.EnemiesIDs = new ObjectInfoList(Consts.NameNull, Consts.NameNull, Consts.NameNull, []);
            DataBase.QuadCustomIDs = new QuadCustomInfoList(Consts.NameNull, Consts.NameNull, Consts.NameNull, []);
            try { DataBase.ItemsIDs = ObjectInfoListFile.ParseFromFile(Path.Combine(AppContext.BaseDirectory, Consts.ItemsDirectory, Globals.JsonFile_ItemsList), Consts.NameItemsList); } catch (Exception){}
            try { DataBase.EtcModelIDs = ObjectInfoListFile.ParseFromFile(Path.Combine(AppContext.BaseDirectory, Consts.EtcModelsDirectory, Globals.JsonFile_EtcModelsList), Consts.NameEtcModelsList); } catch (Exception){}
            try { DataBase.EnemiesIDs = ObjectInfoListFile.ParseFromFile(Path.Combine(AppContext.BaseDirectory, Consts.EnemiesDirectory, Globals.JsonFile_EnemiesList), Consts.NameEnemiesList); } catch (Exception){}
            try { DataBase.QuadCustomIDs = QuadCustomInfoListFile.ParseFromFile(Path.Combine(AppContext.BaseDirectory, Consts.QuadCustomDirectory, Globals.JsonFile_QuadCustomList)); } catch (Exception){}

            DataBase.Naming_ItemsIDs = new NamingInfoList(Consts.NameNull, Consts.NameNull, []);
            DataBase.Naming_EtcModelIDs = new NamingInfoList(Consts.NameNull, Consts.NameNull, []);
            DataBase.Naming_EnemiesIDs = new NamingInfoList(Consts.NameNull, Consts.NameNull, []);
            try { DataBase.Naming_ItemsIDs = NamingInfoListFile.ParseFromFile(Path.Combine(AppContext.BaseDirectory, Consts.NamingItemsList_FilePath), Consts.NamingItemsList); } catch (Exception) { }
            try { DataBase.Naming_EtcModelIDs = NamingInfoListFile.ParseFromFile(Path.Combine(AppContext.BaseDirectory, Consts.NamingEtcModelsList_FilePath), Consts.NamingEtcModelsList); } catch (Exception) { }
            try { DataBase.Naming_EnemiesIDs = NamingInfoListFile.ParseFromFile(Path.Combine(AppContext.BaseDirectory, Consts.NamingEnemiesList_FilePath), Consts.NamingEnemiesList); } catch (Exception) { }

        }


        /// <summary>
        /// na lista de enimigos os ids vão de 0x00 a 0x4F, depois disso se repete a ordem dos inimigos, porem eles não emitem som
        /// </summary>
        public static void StartEnemyExtraSegmentList() 
        {
            if (Globals.CreateEnemyExtraSegmentList)
            {
                static void ExtraSegment(int jump, string EnemyExtraSegmentText) 
                {
                    for (ushort i = 0; i < 0x50; i++)
                    {
                        ushort originalId = (ushort)(i * 0x100);

                        var list = (from obj in DataBase.EnemiesIDs.List
                                    where obj.Key >= originalId && obj.Key <= (originalId + 0xFF)
                                    select obj.Key).ToArray();

                        if (list.Length != 0)
                        {
                            foreach (var Key in list)
                            {
                                ushort newId = (ushort)(Key + jump);
                                if (!DataBase.EnemiesIDs.List.ContainsKey(newId) && DataBase.EnemiesIDs.List.TryGetValue(Key, out ObjectInfo obj))
                                {
                                    ObjectInfo newObj = new ObjectInfo(newId, obj.ObjectModel);
                                    DataBase.EnemiesIDs.List.Add(newId, newObj);
                                }

                            }
                        }

                        var namingList = (from obj in DataBase.Naming_EnemiesIDs.Dic
                                          where obj.Key >= originalId && obj.Key <= (originalId + 0xFF)
                                          select obj.Key).ToArray();

                        if (namingList.Length != 0)
                        {
                            foreach (var Key in list)
                            {
                                ushort newId = (ushort)(Key + jump);
                                if (!DataBase.Naming_EnemiesIDs.Dic.ContainsKey(newId) && DataBase.Naming_EnemiesIDs.Dic.TryGetValue(Key, out NamingInfo obj))
                                {
                                    NamingInfo newObj = new NamingInfo(newId,
                                        $"{obj.ShortName} {EnemyExtraSegmentText}",
                                        $"{obj.LongName} {EnemyExtraSegmentText} {LangText.EnemyExtraSegmentNoSound}");
                                    DataBase.Naming_EnemiesIDs.Dic.Add(newId, newObj);
                                }

                            }
                        }

                    }
                }

                // segund ExtraSegment
                ExtraSegment(0x5000, LangText.EnemyExtraSegmentSegund);
                //third ExtraSegment
                ExtraSegment(0xA000, LangText.EnemyExtraSegmentThird);
            }
        
        }


        /// <summary>
        /// carrega a lista de PromptMessage, em  ListBoxProperty.PromptMessageList
        /// </summary>
        public static void StartLoadPromptMessageList() 
        {
            try
            {
                ListBoxPropData.Special_PromptMessage_List = PromptMessageListFile.parsePromptMessageList(Path.Combine(AppContext.BaseDirectory, Consts.PromptMessageList_FilePath));
            }
            catch (Exception)
            {
                ListBoxPropData.Special_PromptMessage_List = new ContainerForListBox<byte>("", new Dictionary<byte, string>());
            }
           
        }

        /// <summary>
        /// prenche EnemiesList, EtcmodelsList, ItemsList em ListBoxProperty class
        /// </summary>
        public static void StartSetListBoxsPropertybjsInfoLists()
        {

            //ListBoxProperty.EnemiesList
            Dictionary<ushort, string> Enemies = [];
            foreach (var item in DataBase.Naming_EnemiesIDs.Dic)
            {
                if ((item.Value.HexID & 0xFF) == 0xFF) { continue; }
                Enemies.Add(item.Value.HexID, $"{item.Value.HexID:X4}: {item.Value.LongName}");
            }
            Enemies = Enemies.OrderBy(o => o.Key).ToDictionary(p => p.Key, p => p.Value);
            ListBoxPropData.Enemies_List = new ContainerForListBox<ushort>(LangText.ListBox_Unknown_Enemy, Enemies);



            //ListBoxProperty.EtcmodelsList
            Dictionary<ushort, string> EtcModels = [];
            foreach (var item in DataBase.Naming_EtcModelIDs.Dic)
            {
                if (item.Value.HexID == ushort.MaxValue) { continue; }
                EtcModels.Add(item.Value.HexID, $"{item.Value.HexID:X4}: {item.Value.LongName}");
            }
            EtcModels = EtcModels.OrderBy(o => o.Key).ToDictionary(p => p.Key, p => p.Value);
            ListBoxPropData.Etcmodels_List = new ContainerForListBox<ushort>(LangText.ListBox_Unknown_EtcModel, EtcModels);



            //ListBoxProperty.ItemsList
            Dictionary<ushort, string> Itens = [];
            foreach (var item in DataBase.Naming_ItemsIDs.Dic)
            {
                if (item.Value.HexID == ushort.MaxValue) { continue; }
                Itens.Add(item.Value.HexID, $"{item.Value.HexID:X4}: {item.Value.LongName}");
            }
            Itens = Itens.OrderBy(o => o.Key).ToDictionary(p => p.Key, p => p.Value);
            ListBoxPropData.Items_List = new ContainerForListBox<ushort>(LangText.ListBox_Unknown_Item, Itens);



            //ListBoxProperty.QuadCustomModelIDList
            Dictionary<uint, string> QuadCustom = [];
            foreach (var item in DataBase.QuadCustomIDs.List)
            {
                if (item.Value.ID == uint.MaxValue) { continue; }
                QuadCustom.Add(item.Value.ID, $"{item.Value.ID}: {item.Value.Name}");
            }
            QuadCustom = QuadCustom.OrderBy(o => o.Key).ToDictionary(p => p.Key, p => p.Value);
            ListBoxPropData.QuadCustomModelID_List = new ContainerForListBox<uint>(LangText.ListBox_Unknown_QuadCustomPoint, QuadCustom);
        }

        /// <summary>
        /// Obtem um novo ID valido para uma nova entry/Line
        /// </summary>
        public static ushort GetNewIdForNewLine<T>(ref ushort IdForNewLine, Func<Dictionary<ushort, T>> Lines) 
        {
            ushort newID = IdForNewLine;
            if (IdForNewLine == ushort.MaxValue)
            {
                ushort temp = 1;
                while (true)
                {
                    if (Lines().ContainsKey(temp) == false) { newID = temp; break; }
                    temp++;
                }
            }
            else
            {
                IdForNewLine++;
            }

            return newID;
        }

        public static float EnemyAngleToRad(short EnemyAngle)
        {
            return (MathHelper.TwoPi * EnemyAngle) / 32768;
        }

        public static short RadToEnemyAngle(float RadAngle)
        {
            float temp = (32768 * RadAngle) / MathHelper.TwoPi;
            if (temp > short.MaxValue) { temp = short.MaxValue; }
            if (temp < short.MinValue) { temp = short.MinValue; }
            return (short)temp;
        }

        public static float RadAngle1Scale(float RadAngle) 
        {
            float rad = RadAngle;
            while (rad > MathHelper.TwoPi)
            {
                rad -= MathHelper.TwoPi;
            }
            while (rad < -MathHelper.TwoPi)
            {
                rad += MathHelper.TwoPi;
            }
            return rad;
        }

        public static SpecialFileFormat GroupTypeToSpecialFileFormat(GroupType group) 
        {
            switch (group)
            {
                case GroupType.ITA:
                    return SpecialFileFormat.ITA;
                case GroupType.AEV:
                    return SpecialFileFormat.AEV;
            }
            return SpecialFileFormat.NULL;
        }

        public static void ToMoveCheckLimits(ref float value)
        {
            if (float.IsNaN(value) || float.IsInfinity(value)) { value = 0; }
            if (value > MyFloatMax) { value = MyFloatMax; }
            if (value < -MyFloatMax) { value = -MyFloatMax; }
        }

        public static void ToMoveCheckLimits(ref Vector3 vec)
        {
            if (float.IsNaN(vec.X) || float.IsInfinity(vec.X)) { vec.X = 0; }
            if (float.IsNaN(vec.Y) || float.IsInfinity(vec.Y)) { vec.Y = 0; }
            if (float.IsNaN(vec.Z) || float.IsInfinity(vec.Z)) { vec.Z = 0; }
            if (vec.X > MyFloatMax) { vec.X = MyFloatMax; }
            if (vec.X < -MyFloatMax) { vec.X = -MyFloatMax; }
            if (vec.Y > MyFloatMax) { vec.Y = MyFloatMax; }
            if (vec.Y < -MyFloatMax) { vec.Y = -MyFloatMax; }
            if (vec.Z > MyFloatMax) { vec.Z = MyFloatMax; }
            if (vec.Z < -MyFloatMax) { vec.Z = -MyFloatMax; }
        }

        public static void ToCameraCheckValue(ref float value)
        {
            if (float.IsNaN(value) || float.IsInfinity(value)) { value = 0; }
        }

        public static void ToCameraCheckValue(ref Vector3 vec) 
        {
            if (float.IsNaN(vec.X) || float.IsInfinity(vec.X)) { vec.X = 0; }
            if (float.IsNaN(vec.Y) || float.IsInfinity(vec.Y)) { vec.Y = 0; }
            if (float.IsNaN(vec.Z) || float.IsInfinity(vec.Z)) { vec.Z = 0; }
        }

        /// <summary>
        /// Recarrega os arquivos Json e seus textos;
        /// </summary>
        public static void ReloadJsonFiles() 
        {
            StartLoadObjsInfoLists();
            StartEnemyExtraSegmentList();
            StartSetListBoxsPropertybjsInfoLists();
            StartLoadPromptMessageList();
        }

        public static void StartReloadDirectoryDic()
        {
            DataBase.DirectoryDic = new Dictionary<string, string>
            {
                { "", "" },
                { "app", AppContext.BaseDirectory },
                { "xfile", Globals.Directory_XFILE },
                { "2007re4", Globals.Directory_2007RE4 },
                { "ps2re4", Globals.Directory_PS2RE4 },
                { "uhdre4", Globals.Directory_UHDRE4 },
                { "ps4nsre4", Globals.Directory_PS4NSRE4 },
                { "x360re4", Globals.Directory_X360RE4 },
                { "ps3re4", Globals.Directory_PS3RE4 },
                { "gcwiire4", Globals.Directory_GCWIIRE4 },
                { "enemiesmodels", Globals.Directory_EnemiesModels },
                { "enemiesimagepack", Globals.Directory_EnemiesImagePack },
                { "etcmodels", Globals.Directory_EtcModels },
                { "etcmodelsimagepack", Globals.Directory_EtcModelsImagePack },
                { "itemsmodels", Globals.Directory_ItemsModels },
                { "itemsimagepack", Globals.Directory_ItemsImagePack },
                { "custom1", Globals.Directory_Custom1 },
                { "custom2", Globals.Directory_Custom2 },
                { "custom3", Globals.Directory_Custom3 }
            };
        }

        public static string FixPath(string path)
        {
            return path != null && path.Length > 0 ? path.Replace('\\', Path.AltDirectorySeparatorChar).Replace('/', Path.AltDirectorySeparatorChar) : "";
        }

        /// <summary>
        /// Recarrega os modelos 3d;
        /// </summary>
        public static void ReloadModels()
        {
            DataBase.InternalModels?.ClearGL();
            DataBase.ItemsModels?.ClearGL();
            DataBase.EtcModels?.ClearGL();
            DataBase.EnemiesModels?.ClearGL();
            DataBase.QuadCustomModels?.ClearGL();
            GlBufferManager.ProcessUnloadActions();
            StartLoadObjsModels();
            GlBufferManager.ProcessUnloadActions();
            GC.Collect();
        }

        public static void ChangeTextureTypeFromModels()
        {
            DataBase.InternalModels?.ChangeTextureType();
            DataBase.ItemsModels?.ChangeTextureType();
            DataBase.EtcModels?.ChangeTextureType();
            DataBase.EnemiesModels?.ChangeTextureType();
            DataBase.QuadCustomModels?.ChangeTextureType();
        }

        public static void ChangeTextureTypeFromRooms() 
        {
            foreach (var item in SceneManager.RoomsArray)
            {
                item?.SelectedRoom?.ChangeTextureType();
            }      
        }

        public static void SetValueToEnemyFromDefinedRoom() 
        {
            if (Globals.AutoDefinedRoom)
            {
                if (SceneManager.GetSelectedRoom != null)
                {
                    Globals.RenderEnemyFromDefinedRoom = SceneManager.GetSelectedRoom.GetRoomId();
                }
                else
                {
                    Globals.RenderEnemyFromDefinedRoom = 0;
                }
            }
        }

        /// <summary>
        /// carrega o conteudo da tradução selecionada.
        /// </summary>
        public static void StartLoadLangFile() 
        {
            if (Globals.LoadLangTranslation)
            {
                string path = Path.Combine(AppContext.BaseDirectory, Consts.LangDirectory, Globals.LangJsonFile ?? "");
                if (File.Exists(path))
                {
                    LangFile.ParseFromFileLang(path);
                }
            }
       
        }

   
        public static (ItemNode node, SelectedObject? obj, SubObjType? sub) GetNodeToSelect(RgbaPixel pixel)
        {
            ushort LineID = pixel.LineID;
            byte group = pixel.GroupID;

            //quits at null selection
            if (group == (byte)GroupType.END_BACKGROUND || group == (byte)GroupType.NULL) { return (null, null, null); }

            //general method to search in list
            ItemNode FindInGroup(MasterNode nodeGroup){
                return nodeGroup.Items.FirstOrDefault(x => x.ObjLineRef == LineID);
            }

            byte UpNible = (byte)(group & 0xF0);

            if (UpNible == 0x00 || UpNible == 0x10)
            {
                var OBJ = new SelectedObject(SelectedSubObjType.MAIN_OBJ, (GroupType)group, LineID);
                var SUB = SubObjType.MAIN_OBJ;

                switch ((GroupType)group)
                {
                    case GroupType.ESL:
                        return (FindInGroup(SceneManager.MyESL.NodeESL), OBJ, SUB);
                    case GroupType.ETS:
                        return (FindInGroup(SceneManager.SelectedProject.MyETS.NodeETS), OBJ, SUB);
                    case GroupType.EMI:
                        return (FindInGroup(SceneManager.SelectedProject.MyEMI.NodeEMI), OBJ, SUB);
                    case GroupType.ESE:
                        return (FindInGroup(SceneManager.SelectedProject.MyESE.NodeESE), OBJ, SUB);
                    case GroupType.EFF_Table9:
                        return (FindInGroup(SceneManager.SelectedProject.MyEFF.NodeEFF_Table9), OBJ, SUB);
                    case GroupType.EFF_Table7_Effect_0:
                        return (FindInGroup(SceneManager.SelectedProject.MyEFF.NodeEFF_Table7_Effect_0), OBJ, SUB);
                    case GroupType.EFF_Table8_Effect_1:
                        return (FindInGroup(SceneManager.SelectedProject.MyEFF.NodeEFF_Table8_Effect_1), OBJ, SUB);
                    case GroupType.LIT_ENTRYS:
                        return (FindInGroup(SceneManager.SelectedProject.MyLIT.NodeLIT_Entrys), OBJ, SUB);
                    case GroupType.EXTRAS:
                        return (FindInGroup(SceneManager.SelectedProject.MySpecial.NodeEXTRAS), OBJ, SUB);
                    case GroupType.CAM_TRIGGERZONE_POINT:
                        return (FindInGroup(SceneManager.SelectedProject.MyCAM.NodeCAM_TriggerZonePoints), new SelectedObject(SelectedSubObjType.MAIN_OBJ, GroupType.CAM_TRIGGERZONE_POINT, LineID), SubObjType.MAIN_OBJ);
                    case GroupType.CAM_TRIGGERZONE_WALL:
                        return (FindInGroup(SceneManager.SelectedProject.MyCAM.NodeCAM_TriggerZonePoints), new SelectedObject(SelectedSubObjType.__SECOND_OBJ, GroupType.CAM_TRIGGERZONE_POINT, LineID), SubObjType.__SECOND_OBJ);
                    case GroupType.CAM_Table2:
                        return (FindInGroup(SceneManager.SelectedProject.MyCAM.NodeCAM_Table2), OBJ, SUB);
                    case GroupType.CAM_CAMERA_OBJECT:
                        return (FindInGroup(SceneManager.SelectedProject.MyCAM.NodeCAM_Camera_Objects), OBJ, SUB);
                    case GroupType.CAM_SUB_OBJECT:
                        return (FindInGroup(SceneManager.SelectedProject.MyCAM.NodeCAM_Sub_Objects), OBJ, SUB);
                    case GroupType.ASHLEYZONE:
                        return (FindInGroup(SceneManager.SelectedProject.MySpecial.NodeEXTRAS), new SelectedObject(SelectedSubObjType.__SECOND_OBJ, GroupType.EXTRAS, LineID), SubObjType.__SECOND_OBJ);
                }

            }
            else if (UpNible != 0xF0)
            {
                byte DownNible = (byte)(group & 0x0F);

                var OBJ = new SelectedObject(SubObjType_To_SelectedObjectType((SubObjType)DownNible), (GroupType)UpNible, LineID);
                var SUB = (SubObjType)DownNible;

                switch ((GroupType)UpNible)
                {
                    case GroupType.ITA:
                        return (FindInGroup(SceneManager.SelectedProject.MySpecial.NodeITA), OBJ, SUB);
                    case GroupType.AEV:
                        return (FindInGroup(SceneManager.SelectedProject.MySpecial.NodeAEV), OBJ, SUB);
                    case GroupType.QUAD_CUSTOM:
                        return (FindInGroup(SceneManager.MyQuadCustom.NodeQuadCustom), OBJ, SUB);
                    case GroupType.FSE:
                        return (FindInGroup(SceneManager.SelectedProject.MyFSE.NodeFSE), OBJ, SUB);
                    case GroupType.EAR:
                        return (FindInGroup(SceneManager.SelectedProject.MyEAR.NodeEAR), OBJ, SUB);
                    case GroupType.SAR:
                        return (FindInGroup(SceneManager.SelectedProject.MySAR.NodeSAR), OBJ, SUB);
                    case GroupType.BLK_Table2:
                        return (FindInGroup(SceneManager.SelectedProject.MyBLK.NodeBLK_Table2), OBJ, SUB);
                    case GroupType.EFF_EffectEntry:
                        return (FindInGroup(SceneManager.SelectedProject.MyEFF.NodeEFF_EffectEntry), OBJ, SUB);
                    case GroupType.CAM_Table3:
                        return (FindInGroup(SceneManager.SelectedProject.MyCAM.NodeCAM_Table3), OBJ, SUB);
                }

            }

            return (null, null, null);
        }

        public static SelectedSubObjType SubObjType_To_SelectedObjectType(SubObjType groupSubType) 
        {
            return groupSubType switch
            {
                SubObjType.__TRIGGERZONE_CORNER_0 => SelectedSubObjType.__TRIGGERZONE_CORNER_0,
                SubObjType.__TRIGGERZONE_CORNER_1 => SelectedSubObjType.__TRIGGERZONE_CORNER_1,
                SubObjType.__TRIGGERZONE_CORNER_2 => SelectedSubObjType.__TRIGGERZONE_CORNER_2,
                SubObjType.__TRIGGERZONE_CORNER_3 => SelectedSubObjType.__TRIGGERZONE_CORNER_3,
                SubObjType.__TRIGGERZONE_WALL_01 => SelectedSubObjType.__TRIGGERZONE_WALL_01,
                SubObjType.__TRIGGERZONE_WALL_12 => SelectedSubObjType.__TRIGGERZONE_WALL_12,
                SubObjType.__TRIGGERZONE_WALL_23 => SelectedSubObjType.__TRIGGERZONE_WALL_23,
                SubObjType.__TRIGGERZONE_WALL_30 => SelectedSubObjType.__TRIGGERZONE_WALL_30,
                SubObjType.__TRIGGERZONE_TOP => SelectedSubObjType.__TRIGGERZONE_TOP,
                SubObjType.__TRIGGERZONE_FLOOR => SelectedSubObjType.__TRIGGERZONE_FLOOR,
                SubObjType.__SPECIAL_ITEM => SelectedSubObjType.__SPECIAL_ITEM,
                SubObjType.__SPECIAL_AURA => SelectedSubObjType.__SPECIAL_AURA,
                SubObjType.__SECOND_OBJ => SelectedSubObjType.__SECOND_OBJ,
                SubObjType.__RESERVED_E => SelectedSubObjType.__RESERVED_E,
                SubObjType.__RESERVED_F => SelectedSubObjType.__RESERVED_F,
                SubObjType.MAIN_OBJ => SelectedSubObjType.MAIN_OBJ,
                _ => SelectedSubObjType.NONE,
            };
        }

        public static SubObjToEdit SubObjType_To_SubObjToEdit(SubObjType groupSubType)
        {
            return groupSubType switch
            {
                SubObjType.__TRIGGERZONE_CORNER_0 => SubObjToEdit.__TRIGGERZONE_CORNER_0,
                SubObjType.__TRIGGERZONE_CORNER_1 => SubObjToEdit.__TRIGGERZONE_CORNER_1,
                SubObjType.__TRIGGERZONE_CORNER_2 => SubObjToEdit.__TRIGGERZONE_CORNER_2,
                SubObjType.__TRIGGERZONE_CORNER_3 => SubObjToEdit.__TRIGGERZONE_CORNER_3,
                SubObjType.__TRIGGERZONE_WALL_01 => SubObjToEdit.__TRIGGERZONE_WALL_01,
                SubObjType.__TRIGGERZONE_WALL_12 => SubObjToEdit.__TRIGGERZONE_WALL_12,
                SubObjType.__TRIGGERZONE_WALL_23 => SubObjToEdit.__TRIGGERZONE_WALL_23,
                SubObjType.__TRIGGERZONE_WALL_30 => SubObjToEdit.__TRIGGERZONE_WALL_30,
                SubObjType.__TRIGGERZONE_TOP => SubObjToEdit.__TRIGGERZONE_TOP,
                SubObjType.__TRIGGERZONE_FLOOR => SubObjToEdit.__TRIGGERZONE_FLOOR,
                SubObjType.__SPECIAL_ITEM => SubObjToEdit.__SPECIAL_ITEM,
                SubObjType.__SPECIAL_AURA => SubObjToEdit.__SPECIAL_AURA,
                SubObjType.__SECOND_OBJ => SubObjToEdit.__SECOND_OBJ,
                SubObjType.__RESERVED_E => SubObjToEdit.__RESERVED_E,
                SubObjType.__RESERVED_F => SubObjToEdit.__RESERVED_F,
                SubObjType.MAIN_OBJ => SubObjToEdit.MAIN_OBJ,
                _ => SubObjToEdit.NONE,
            };
        }

    }

}
